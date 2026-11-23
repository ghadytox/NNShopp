using Microsoft.EntityFrameworkCore;
using NNShop.Controllers;
using NNShop.Data;
using NNShop.Views;

namespace NNShop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var databasePath = Path.Combine(AppContext.BaseDirectory, "nnshop.db");
        var options = new DbContextOptionsBuilder<ShopDbContext>()
            .UseSqlite($"Data Source={databasePath}")
            .Options;

        using var database = new ShopDbContext(options);
        DatabaseInitializer.Initialize(database);

        var controller = new ShopController(database);
        Application.Run(new MainForm(controller));
    }
}
