using System.Net.Mail;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using NNShop.Data;
using NNShop.Models;

namespace NNShop.Controllers;

public sealed class ShopController
{
    private readonly ShopDbContext database;
    private readonly Dictionary<int, int> cart = [];

    public ShopController(ShopDbContext database)
    {
        this.database = database;
    }

    public IReadOnlyList<Product> GetProducts(string? search = null, string? category = null)
    {
        var query = database.Products.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(product => product.Name.Contains(search) || product.Description.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(category) && category != "All categories")
        {
            query = query.Where(product => product.Category == category);
        }

        return query.OrderBy(product => product.Name).ToList();
    }

    public IReadOnlyList<string> GetCategories() => database.Products.AsNoTracking()
        .Select(product => product.Category).Distinct().OrderBy(category => category).ToList();

    public IReadOnlyList<CartLineViewModel> GetCartLines()
    {
        var products = database.Products.Where(product => cart.Keys.Contains(product.Id))
            .ToDictionary(product => product.Id);
        return cart.Where(item => products.ContainsKey(item.Key))
            .Select(item => new CartLineViewModel { Product = products[item.Key], Quantity = item.Value }).ToList();
    }

    public decimal GetCartTotal() => GetCartLines().Sum(line => line.LineTotal);

    public void AddToCart(int productId)
    {
        var product = database.Products.Find(productId) ?? throw new InvalidOperationException("The selected product no longer exists.");
        var quantity = cart.GetValueOrDefault(productId) + 1;
        SetQuantity(productId, quantity);
    }

    public void SetQuantity(int productId, int quantity)
    {
        if (quantity < 0)
        {
            throw new InvalidOperationException("Quantity cannot be negative.");
        }

        if (quantity == 0)
        {
            cart.Remove(productId);
            return;
        }

        var product = database.Products.Find(productId) ?? throw new InvalidOperationException("The selected product no longer exists.");
        if (quantity > product.Stock)
        {
            throw new InvalidOperationException($"Only {product.Stock} of {product.Name} are available.");
        }

        cart[productId] = quantity;
    }

    public void RemoveFromCart(int productId) => cart.Remove(productId);

    public ShopOrder PlaceOrder(CheckoutViewModel checkout)
    {
        ValidateCheckout(checkout);
        if (cart.Count == 0)
        {
            throw new InvalidOperationException("Add at least one product to the cart before checking out.");
        }

        using var transaction = database.Database.BeginTransaction();
        var products = database.Products.Where(product => cart.Keys.Contains(product.Id)).ToDictionary(product => product.Id);
        foreach (var item in cart)
        {
            if (!products.TryGetValue(item.Key, out var product) || item.Value > product.Stock)
            {
                throw new InvalidOperationException("A product in your cart is no longer available in the requested quantity.");
            }
        }

        var order = new ShopOrder
        {
            OrderNumber = $"NN-{RandomNumberGenerator.GetHexString(6).ToUpperInvariant()}",
            CustomerName = checkout.CustomerName.Trim(), Email = checkout.Email.Trim(),
            DeliveryAddress = checkout.DeliveryAddress.Trim(), CreatedAtUtc = DateTime.UtcNow,
            Status = "Placed",
            Items = cart.Select(item =>
            {
                var product = products[item.Key];
                product.Stock -= item.Value;
                return new ShopOrderItem { ProductId = product.Id, ProductName = product.Name, Quantity = item.Value, UnitPrice = product.Price };
            }).ToList()
        };
        order.Total = order.Items.Sum(item => item.UnitPrice * item.Quantity);
        database.Orders.Add(order);
        database.SaveChanges();
        transaction.Commit();
        cart.Clear();
        return order;
    }

    public IReadOnlyList<ShopOrder> GetOrders() => database.Orders.Include(order => order.Items)
        .AsNoTracking().OrderByDescending(order => order.CreatedAtUtc).ToList();

    public void SaveProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name) || string.IsNullOrWhiteSpace(product.Category) || product.Price < 0 || product.Stock < 0)
        {
            throw new InvalidOperationException("Name and category are required. Price and stock cannot be negative.");
        }

        if (product.Id == 0)
        {
            database.Products.Add(product);
        }
        else
        {
            var saved = database.Products.Find(product.Id) ?? throw new InvalidOperationException("The product no longer exists.");
            saved.Name = product.Name.Trim(); saved.Description = product.Description.Trim(); saved.Category = product.Category.Trim();
            saved.Price = product.Price; saved.Stock = product.Stock;
        }
        database.SaveChanges();
    }

    public void DeleteProduct(int productId)
    {
        var product = database.Products.Find(productId);
        if (product is null) return;
        database.Products.Remove(product);
        database.SaveChanges();
        cart.Remove(productId);
    }

    private static void ValidateCheckout(CheckoutViewModel checkout)
    {
        if (string.IsNullOrWhiteSpace(checkout.CustomerName) || checkout.CustomerName.Length > 100)
            throw new InvalidOperationException("Enter a valid full name.");
        if (string.IsNullOrWhiteSpace(checkout.Email) || checkout.Email.Length > 254)
            throw new InvalidOperationException("Enter a valid email address.");
        try { _ = new MailAddress(checkout.Email); }
        catch (FormatException) { throw new InvalidOperationException("Enter a valid email address."); }
        if (string.IsNullOrWhiteSpace(checkout.DeliveryAddress) || checkout.DeliveryAddress.Length > 300)
            throw new InvalidOperationException("Enter a delivery address.");
    }
}
