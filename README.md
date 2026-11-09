# NN SHOPP COMPANY LTD

An ASP.NET Core MVC demonstration storefront for browsing products, managing a shopping cart, and placing orders.

## Requirements

- .NET 10 SDK

## Run locally

From this directory, run:

```powershell
dotnet restore
dotnet run
```

Open the local address printed by `dotnet run`. The application creates `nnshop.db` and adds sample products on its first run. The database is local and is excluded from Git.

## Included functionality

- Product catalogue with search and category filtering
- Session-based shopping cart with quantity changes and removal
- Checkout form with server-side validation
- SQLite persistence for products and orders
- Stock validation and stock reduction when an order is placed
- Order confirmation with a reference number

## Project documentation

The functional requirements document is included as [NN_SHOPP_Functional_Requirements.pdf](./NN_SHOPP_Functional_Requirements.pdf).

## Demo limitations

This is a class-project starter, not a production shop. It has no customer accounts, staff/admin screens, online payment processing, delivery integration, or automated email. The catalogue is seeded with sample products. Confirm the currency, product catalogue, and Lab 2 assignment requirements before treating this as the final submission.

## Push to GitHub

After Git is installed and a personal GitHub repository has been created, open PowerShell in this directory and follow GitHub's instructions to add that repository as the `origin` remote. Review the files before pushing; do not commit credentials, private customer data, or the local database file.
