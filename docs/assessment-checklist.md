# PROG6 Assessment Checklist

## Rubric coverage

| Rubric item | Implemented in |
| --- | --- |
| ASP.NET website secured with MS Identity Framework | `Program.cs`, `Areas/Identity`, `Security/AppRoles.cs`, `Security/AppClaims.cs`, role-based controllers |
| Authentication and authorization with roles | `AppRoles.Administrator`, `AppRoles.Customer`, `[Authorize(Roles = ...)]` |
| Claims for loyalty card | `AppClaims.LoyaltyCard`, `IdentitySeeder`, `LoyaltyCardService`, booking wizard invoice calculation |
| User input validation | Domain model attributes, `FutureDateAttribute`, `ProfileViewModel`, `SelectTicketViewModel`, register input model |
| C# code testing | `Tests` pricing and validation tests |
| Modular Microsoft web app structure | Domain library, repositories, services, EF configuration classes, controllers, viewmodels |
| Discount Strategy Pattern | `IDiscountStrategy`, `BookingPriceCalculator`, four strategy classes |

## Technical requirements

| Requirement | Status |
| --- | --- |
| ASP.NET Core MVC | `Web` |
| Entity Framework Code First | `ApplicationDbContext`, migrations |
| XAMPP MySQL/MariaDB storage | Pomelo MySQL provider, `DefaultConnection` in `appsettings.json` |
| Migrations | `Web/Migrations` |
| Seed data | `CatalogSeedData`, `IdentitySeeder` |
| LINQ queries | repositories and services |
| Model classes in separate class library | `Domain` |
| ViewModels between models and views | `Web/ViewModels` |
| Repository Pattern | `Web/Repositories` |
| No cascade delete | `ModelBuilderExtensions.DisableCascadeDelete()` |

## Database normalization checks

- Many-to-many data is normalized through `PackageItems` and `BookingItems`.
- Identity login data stays in `AspNetUsers`; customer profile data stays in `Customers`.
- Extra unique constraints prevent duplicate catalog records:
  - festival name plus start date
  - package name per festival
  - item name per item type
  - customer email
- Calculated historical booking total is stored only as `TotalPricePaid`, because the assignment requires an invoice/payment snapshot.
