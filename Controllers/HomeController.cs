using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NNShop.Data;
using NNShop.Models;

namespace NNShop.Controllers;

public class HomeController(ShopDbContext database) : Controller
{
    public async Task<IActionResult> Index(string? search, string? category)
    {
        var products = database.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            products = products.Where(product => product.Name.Contains(search) || product.Description.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            products = products.Where(product => product.Category == category);
        }

        ViewBag.Search = search;
        ViewBag.Category = category;
        ViewBag.Categories = await database.Products
            .AsNoTracking()
            .Select(product => product.Category)
            .Distinct()
            .OrderBy(value => value)
            .ToListAsync();

        return View(await products.OrderBy(product => product.Name).ToListAsync());
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
