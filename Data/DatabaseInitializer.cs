using NNShop.Models;

namespace NNShop.Data;

public static class DatabaseInitializer
{
    public static void Initialize(ShopDbContext database)
    {
        database.Database.EnsureCreated();

        if (database.Products.Any())
        {
            return;
        }

        database.Products.AddRange(
            new Product { Name = "Everyday Backpack", Description = "A practical bag for work, school, and day trips.", Category = "Accessories", Price = 34.99m, Stock = 12 },
            new Product { Name = "Classic Water Bottle", Description = "Reusable stainless-steel bottle for everyday hydration.", Category = "Home", Price = 18.50m, Stock = 20 },
            new Product { Name = "Wireless Headphones", Description = "Comfortable over-ear headphones for music and calls.", Category = "Electronics", Price = 59.00m, Stock = 8 },
            new Product { Name = "Desk Lamp", Description = "A clean, adjustable lamp for your reading or work space.", Category = "Home", Price = 27.25m, Stock = 10 },
            new Product { Name = "Cotton T-Shirt", Description = "A soft cotton crew-neck shirt for everyday wear.", Category = "Clothing", Price = 16.00m, Stock = 25 },
            new Product { Name = "Travel Mug", Description = "A reusable insulated mug for drinks on the go.", Category = "Home", Price = 14.75m, Stock = 15 });
        database.SaveChanges();
    }
}
