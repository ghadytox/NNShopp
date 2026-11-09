using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NNShop.Data;
using NNShop.Models;
using NNShop.Services;

namespace NNShop.Controllers;

[AutoValidateAntiforgeryToken]
public class CartController(ShopDbContext database, CartService cartService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var lines = await GetCartLinesAsync();
        return View(new CartViewModel
        {
            Items = lines,
            Total = lines.Sum(line => line.LineTotal)
        });
    }

    [HttpPost]
    public async Task<IActionResult> Add(int productId)
    {
        var product = await database.Products.FindAsync(productId);
        if (product is null)
        {
            return NotFound();
        }

        var items = cartService.GetItems(HttpContext.Session);
        var quantity = items.GetValueOrDefault(productId) + 1;
        if (quantity > product.Stock)
        {
            TempData["CartMessage"] = "The requested quantity is not available.";
            return RedirectToAction("Index", "Home");
        }

        cartService.SetQuantity(HttpContext.Session, productId, quantity);
        TempData["CartMessage"] = $"{product.Name} was added to your cart.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        if (quantity < 0)
        {
            return BadRequest();
        }

        if (quantity > 0)
        {
            var product = await database.Products.FindAsync(productId);
            if (product is null)
            {
                return NotFound();
            }

            if (quantity > product.Stock)
            {
                TempData["CartMessage"] = $"Only {product.Stock} of {product.Name} are available.";
                return RedirectToAction(nameof(Index));
            }
        }

        cartService.SetQuantity(HttpContext.Session, productId, quantity);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        cartService.SetQuantity(HttpContext.Session, productId, 0);
        return RedirectToAction(nameof(Index));
    }

    private async Task<List<CartLineViewModel>> GetCartLinesAsync()
    {
        var quantities = cartService.GetItems(HttpContext.Session);
        var products = await database.Products
            .Where(product => quantities.Keys.Contains(product.Id))
            .ToDictionaryAsync(product => product.Id);

        return quantities
            .Where(entry => products.ContainsKey(entry.Key))
            .Select(entry => new CartLineViewModel
            {
                Product = products[entry.Key],
                Quantity = entry.Value
            })
            .ToList();
    }
}
