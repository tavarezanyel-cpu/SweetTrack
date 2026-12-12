# SweetTrack System - Order Control for Bakeries

Order management system for a bakery. Final project: database connection, layered separation and distributed architecture.

## Architecture

```
WinForms client  --HTTP/JSON-->  REST API  -->  Application  -->  Persistence  -->  SQL Server
 (presentation)                  (service)      (business)        (data access)
                          Domain (entities) and Contracts (DTOs) are shared
```

| Project | Layer | Responsibility |
|---|---|---|
| `BakeryOrderControl.Domain` | Domain | Entities, abstract classes, constructors, business rules |
| `BakeryOrderControl.Contracts` | Contracts | DTOs shared by the API and the client |
| `BakeryOrderControl.Application` | Business | Services, validations, repository interfaces |
| `BakeryOrderControl.Persistence` | Data | EF Core + SQL Server, repositories |
| `BakeryOrderControl.Api` | Service | ASP.NET Core Web API (Swagger included) |
| `BakeryOrderControl.WinForms` | Presentation | Windows Forms client (one window with a side menu); only references Contracts |

## OOP concepts in the code

| Concept | Where |
|---|---|
| Normal classes | `Customer`, `Order`, `OrderItem` |
| Constructors | Every entity: empty, partial and full constructors |
| Abstract classes / methods | `Person` (`GetSummary`), `Product` (`CalculatePrice`, `GetDetails`), `FlavoredProduct`, `BaseCrudPage<T>` in the client |
| Inheritance / polymorphism | Two levels: `Product` > `FlavoredProduct` > `Cake`, `Cupcake`, `Pastry`; and `Product` > `Cookie`, `Bread`, `Drink`. Each category has its own `CalculatePrice()` rule. `Customer` extends `Person` |
| Overloading | `Order.AddItem(product)` / `AddItem(product, qty)`; `OrderService.FindAsync(int / string / DateTime)` |
| Optimization | `async/await`, `AsNoTracking`, DB indexes, one query for all products of an order, split queries, filters executed in SQL |

## Product categories and price rules

| Category | Extra data | Price rule |
|---|---|---|
| Cake | servings, flavor | base price covers 8 servings, each extra serving adds RD$ 5 |
| Cupcake | pieces, flavor | base price x pieces |
| Cookie | units | base price (per dozen) x units / 12 |
| Bread | grams | base price (per 500 g) x grams / 500 |
| Pastry | filling | flat price |
| Drink | milliliters | base price (per 250 ml) x milliliters / 250 |

## How to use the program

One window with a side menu: Home, Customers, Products and Orders. The "Back to Home" button returns to the start page.
In Orders > New order, type a name, an ID or a phone number to find the customer, type a name or an ID to find a product, and add it to the order.
The first run creates the database `SweetTrackDb` and loads a sample catalog of products.

## How to run

1. Visual Studio with the ".NET desktop development" and "ASP.NET and web development" workloads, the .NET 10 SDK and SQL Server (LocalDB or Express).
2. Edit `ConnectionStrings:BakeryDb` in `src/BakeryOrderControl.Api/appsettings.json` if you do not use LocalDB (for example `Server=localhost\SQLEXPRESS;Database=SweetTrackDb;Trusted_Connection=True;TrustServerCertificate=True`).
3. Right click the solution > Configure Startup Projects > Multiple startup projects: `BakeryOrderControl.Api` (Start) first, then `BakeryOrderControl.WinForms` (Start).
4. Press F5 (or Ctrl+F5 to run without the debugger, which is faster). The database and its tables are created automatically on the first run. Swagger: http://localhost:5080/swagger
5. To use another API address, set the `BAKERY_API_URL` environment variable.

## Pictures of the application

The title bars and the side menu use `src/BakeryOrderControl.WinForms/Assets/banner.png` (wide picture) and `logo.png` (small picture).
Replace them with your own bakery photos (png or jpg, same file names) and run again; no code changes are needed.
The colors of the whole application are defined in `Theme.cs`.
