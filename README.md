# eshop.backend-netcore

REST API for the eShop demo, built with .NET 10 Minimal API and Entity Framework Core.
It has the same endpoints as [eshop.backend-nodejs](https://github.com/ianSuCode/eshop.backend-nodejs), so both frontends work with it:
[eshop.frontend-react](https://github.com/ianSuCode/eshop.frontend-react) and
[eshop.frontend-vue3](https://github.com/ianSuCode/eshop.frontend-vue3).

- **Three-tier architecture**: Eshop.Api (startup project), Eshop.Data, Eshop.Domain
- **Repository / Unit of Work** pattern
- **Entity Framework Core** with **SQLite** by default (no setup), or **SQL Server** when you set a connection string
- **JWT** authentication, **roles and permissions** (only `Admin` can use `/api/admin/*`)
- **Seed data**: created automatically on the first start; `Eshop.Seed` resets it

```mermaid
graph TD;
    Eshop.Api-->Eshop.Domain;
    Eshop.Api-->Eshop.Data;
    Eshop.Data-->Eshop.Domain;
    Eshop.Seed-->Eshop.Data;
```

## Quick start

With the [.NET 10 SDK](https://dotnet.microsoft.com/download):

```bash
cd Eshop.Api
dotnet run
```

The API listens on http://localhost:8000 and creates `eshop.db` (SQLite) with sample data on the first start.
Sign in as **iansucode@mail.com** / **0000** (admin).

### Everything in Docker

```bash
docker compose up --build
```

| Service | URL |
| --- | --- |
| React frontend | http://localhost:5173 |
| Vue 3 frontend | http://localhost:5174 |
| API | http://localhost:8000/api/hello |

The frontends are built straight from their GitHub repositories. Data is kept in a Docker volume; `docker compose down -v` starts over.

## Configuration

Settings are in `Eshop.Api/appsettings.json` and can be overridden with environment variables (`__` for nesting):

| Setting | Default | Notes |
| --- | --- | --- |
| `ConnectionStrings:Sqlite` | `Data Source=eshop.db` | Used when no SQL Server connection is set |
| `ConnectionStrings:SqlServer` | empty | e.g. `Server=localhost;Database=Eshop;User Id=sa;Password=...;TrustServerCertificate=True` |
| `Jwt:Key` | a local development key | At least 32 characters; change it for anything real |
| `Jwt:Issuer` | `JwtAuthDemo` | Token issuer and audience |

## Reset the sample data

```bash
cd Eshop.Seed
dotnet run
```

This empties the database the API uses and inserts the sample categories, products and admin user again.

## API

| Method | Path | Auth | Description |
| --- | --- | --- | --- |
| POST | `/api/auth/login` | | Returns `accessToken` and `userInfo` |
| GET | `/api/auth/user-info/{token}` | | User info for a valid token |
| POST | `/api/user` | | Sign up (`email`, `password`) |
| GET | `/api/category` | | All categories |
| GET | `/api/product?categoryId=` | | Products, optionally by category |
| GET | `/api/product/{id}` | | One product |
| GET / POST | `/api/cart` | User | Cart items / add or update (`productId`, `count`) |
| DELETE | `/api/cart/remove/{productId}` | User | Remove one item |
| DELETE | `/api/cart/clear` | User | Empty the cart |
| GET / POST | `/api/order` | User | My orders / order cart items (body: array of product ids) |
| GET | `/api/admin/user` | Admin | All users with their orders |
| PATCH | `/api/admin/user/active` | Admin | `{ id, active }` |
| DELETE | `/api/admin/user/{id}` | Admin | Delete a user, their cart and orders |
| GET | `/api/admin/order` | Admin | All orders grouped by user |
| PATCH | `/api/admin/order/change-state` | Admin | `{ id, state }` (`new`, `processing`, `shipping`, `done`, `cancel`) |
| DELETE | `/api/admin/order/{id}` | Admin | Delete an order |
