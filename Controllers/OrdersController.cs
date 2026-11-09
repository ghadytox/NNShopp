using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NNShop.Data;
using NNShop.Models;
using NNShop.Services;

namespace NNShop.Controllers;

[AutoValidateAntiforgeryToken]
public class OrdersController(ShopDbContext database, CartService cartService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        if (!cartService.GetItems(HttpContext.Session).Any())
        {
            return RedirectToAction("Index", "Cart");
        }

        await SetCartForViewAsync();
        return View(new CheckoutViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutViewModel checkout)
    {
        var quantities = cartService.GetItems(HttpContext.Session);
        if (quantities.Count == 0)
        {
            return RedirectToAction("Index", "Cart");
        }

        await using var transaction = await database.Database.BeginTransactionAsync();
        var products = await database.Products
            .Where(product => quantities.Keys.Contains(product.Id))
            .ToDictionaryAsync(product => product.Id);

        foreach (var (productId, quantity) in quantities)
        {
            if (!products.TryGetValue(productId, out var product) || quantity <= 0 || quantity > product.Stock)
            {
                ModelState.AddModelError(string.Empty, "One or more products are no longer available in the requested quantity. Please review your cart.");
                await transaction.RollbackAsync();
                await SetCartForViewAsync();
                return View(checkout);
            }
        }

        if (!ModelState.IsValid)
        {
            await transaction.RollbackAsync();
            await SetCartForViewAsync();
            return View(checkout);
        }

        var order = new ShopOrder
        {
            OrderNumber = $"NN-{RandomNumberGenerator.GetHexString(6).ToUpperInvariant()}",
            CustomerName = checkout.CustomerName.Trim(),
            Email = checkout.Email.Trim(),
            DeliveryAddress = checkout.DeliveryAddress.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            Status = "Placed",
            Items = quantities.Select(entry =>
            {
                var product = products[entry.Key];
                product.Stock -= entry.Value;
                return new ShopOrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = entry.Value,
                    UnitPrice = product.Price
                };
            }).ToList()
        };
        order.Total = order.Items.Sum(item => item.UnitPrice * item.Quantity);

        database.Orders.Add(order);
        await database.SaveChangesAsync();
        await transaction.CommitAsync();
        cartService.Clear(HttpContext.Session);

        return RedirectToAction(nameof(Confirmation), new { orderNumber = order.OrderNumber });
    }

    [HttpGet]
    public async Task<IActionResult> Confirmation(string orderNumber)
    {
        if (string.IsNullOrWhiteSpace(orderNumber))
        {
            return NotFound();
        }

        var order = await database.Orders
            .Include(savedOrder => savedOrder.Items)
            .SingleOrDefaultAsync(savedOrder => savedOrder.OrderNumber == orderNumber);
        return order is null ? NotFound() : View(order);
    }

    private async Task SetCartForViewAsync()
    {
        var quantities = cartService.GetItems(HttpContext.Session);
        var products = await database.Products
            .Where(product => quantities.Keys.Contains(product.Id))
            .ToDictionaryAsync(product => product.Id);

        ViewBag.CartLines = quantities
            .Where(entry => products.ContainsKey(entry.Key))
            .Select(entry => new CartLineViewModel
            {
                Product = products[entry.Key],
                Quantity = entry.Value
            })
            .ToList();
    }
}
