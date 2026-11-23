# NN SHOP COMPANY LTD

A database-backed Windows Forms desktop application for browsing products, managing a shopping cart, placing orders, and maintaining a product catalogue. The application follows an MVC-style separation: Forms are the views, `ShopController` coordinates user actions, and the EF Core models/context provide the data layer.

## Requirements

- Windows with the .NET 10 SDK

## Run locally

From this directory, run:

```powershell
dotnet restore
dotnet run
```

The application creates `nnshop.db` beside the executable and seeds the catalogue with sample products on first run. The local SQLite database is excluded from Git.

## Included functionality

- Product catalogue with search and category filtering
- SQLite persistence through Entity Framework Core
- Shopping cart with quantity changes, removal, and stock validation
- Checkout form with customer and delivery validation
- Transactional order creation with stock reduction
- Order history and order detail display
- Product administration with create, edit, and delete operations

## MVC structure

- `Models/` contains products, carts, checkout data, and orders.
- `Views/` contains the Windows Forms screens.
- `Controllers/ShopController.cs` coordinates view actions and database operations.
- `Data/` contains the EF Core context and database initializer.

## Push to GitHub

After creating a personal GitHub repository, add it as the `origin` remote and push the project using GitHub's instructions. Review the files before pushing; do not commit credentials, private customer data, or the local database file.
