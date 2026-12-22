# ECommerce Session 7

Standalone ASP.NET Core API solution for the supplied Session 7 material. It includes the previous catalog and Identity foundation, plus the order query and delivery method endpoints shown in the two provided Session 7 videos.

## Included in this folder

- Domain entities for orders, order items, addresses, and delivery methods.
- Generic repository specification support, including order lookup by authenticated user's email and descending order date.
- Order service and DTO mappings.
- `GET /api/orders`, `GET /api/orders/{id:guid}`, and `GET /api/orders/deliveryMethods`.
- An EF Core migration that creates order/delivery tables and seeds four delivery methods.
- Existing product catalog and Identity code copied into this separate solution folder.

## Open and run

1. Open `ECommerceSession07.sln` in Visual Studio 2022.
2. Set `ECommerce.API` as the startup project and run the HTTPS profile.
3. The API uses SQL Server LocalDB by default. Change the connection strings in `ECommerce.API/appsettings.json` if needed.

The three order endpoints are marked `[Authorize]`, matching the supplied videos. The submitted Session 7 files contained only Parts 04 and 05, so they do not include the earlier order creation or JWT authentication setup. Consequently, these endpoints need the session's authentication configuration and a valid authenticated email claim before they can be called successfully. The included clips also do not show order creation or test code, so those were not invented here.

## Database migration

Startup applies migrations through the existing application startup extension. The order migration is `OrdersAndDeliveryMethods` in `ECommerce.InfraStructure/Data/Migrations`.
