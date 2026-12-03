using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NNShop.Data;
using NNShop.Models;

namespace NNShop.Controllers;

[AutoValidateAntiforgeryToken]
public class ProductsController(ShopDbContext database) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? category)
    {
        var products = database.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            products = products.Where(product => product.Name.Contains(search) || product.Description.Contains(search));
        if (!string.IsNullOrWhiteSpace(category))
            products = products.Where(product => product.Category == category);
        ViewBag.Search = search;
        ViewBag.Category = category;
        ViewBag.Categories = await database.Products.AsNoTracking().Select(product => product.Category).Distinct().OrderBy(value => value).ToListAsync();
        return View(await products.OrderBy(product => product.Name).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var product = await database.Products.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id);
        return product is null ? NotFound() : View(product);
    }

    [HttpGet]
    public IActionResult Create() => View(new Product());

    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        Normalize(product);
        await AddDuplicateErrorAsync(product);
        if (!ModelState.IsValid) return View(product);
        database.Products.Add(product);
        await database.SaveChangesAsync();
        TempData["SuccessMessage"] = $"{product.Name} was added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await database.Products.FindAsync(id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Product product)
    {
        if (id != product.Id) return BadRequest();
        Normalize(product);
        await AddDuplicateErrorAsync(product, id);
        if (!ModelState.IsValid) return View(product);
        var savedProduct = await database.Products.FindAsync(id);
        if (savedProduct is null) return NotFound();
        savedProduct.Name = product.Name;
        savedProduct.Description = product.Description;
        savedProduct.Category = product.Category;
        savedProduct.Price = product.Price;
        savedProduct.Stock = product.Stock;
        try
        {
            await database.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{savedProduct.Name} was updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "The product could not be updated. Please try again.");
            return View(product);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await database.Products.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await database.Products.FindAsync(id);
        if (product is null) return NotFound();
        try
        {
            database.Products.Remove(product);
            await database.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{product.Name} was deleted successfully.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = "This product cannot be deleted because it appears in an existing order.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task AddDuplicateErrorAsync(Product product, int? excludedId = null)
    {
        var duplicate = await database.Products.AnyAsync(item => item.Name == product.Name && (!excludedId.HasValue || item.Id != excludedId.Value));
        if (duplicate) ModelState.AddModelError(nameof(Product.Name), "A product with this name already exists.");
    }

    private static void Normalize(Product product)
    {
        product.Name = product.Name.Trim();
        product.Description = product.Description.Trim();
        product.Category = product.Category.Trim();
    }
}
