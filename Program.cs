using Microsoft.EntityFrameworkCore;
using NNShop.Data;
using NNShop.Models;
using NNShop.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ShopDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ShopDatabase")));
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(2);
});
builder.Services.AddScoped<CartService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<ShopDbContext>();
    await database.Database.EnsureCreatedAsync();

    if (!await database.Products.AnyAsync())
    {
        database.Products.AddRange(
            new Product { Name = "Everyday Backpack", Description = "A practical bag for work, school, and day trips.", Category = "Accessories", Price = 34.99m, Stock = 12 },
            new Product { Name = "Classic Water Bottle", Description = "Reusable stainless-steel bottle for everyday hydration.", Category = "Home", Price = 18.50m, Stock = 20 },
            new Product { Name = "Wireless Headphones", Description = "Comfortable over-ear headphones for music and calls.", Category = "Electronics", Price = 59.00m, Stock = 8 },
            new Product { Name = "Desk Lamp", Description = "A clean, adjustable lamp for your reading or work space.", Category = "Home", Price = 27.25m, Stock = 10 },
            new Product { Name = "Cotton T-Shirt", Description = "A soft cotton crew-neck shirt for everyday wear.", Category = "Clothing", Price = 16.00m, Stock = 25 },
            new Product { Name = "Travel Mug", Description = "A reusable insulated mug for drinks on the go.", Category = "Home", Price = 14.75m, Stock = 15 });
        await database.SaveChangesAsync();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
