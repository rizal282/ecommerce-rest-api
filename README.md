# ModularCommerceApi

Contoh REST API sederhana dengan C# dan ASP.NET Core 8.

## Struktur Folder

```text
src/
  AppModules.cs
  infrastructure/
    database/    -> DbContext, konfigurasi PostgreSQL, dan migrations
    cache/       -> konfigurasi Redis dan helper distributed cache
  modules/
    product/
      routes       -> mapping endpoint product
      services     -> interface dan business logic product
      controllers  -> handler request/response product
      models       -> model dan request DTO product
    customer/
    cart/
    checkout/
    inventory/
    shipping/
    category/
    discount/
    review/
    order/
    notification/
    security/
    payment/
```

## Menjalankan API

Pastikan PostgreSQL dan Redis sudah berjalan, lalu sesuaikan connection string di `appsettings.Development.json`.

```powershell
dotnet tool restore
dotnet ef database update
dotnet run
```

API akan berjalan sesuai URL yang tampil di terminal, misalnya `http://localhost:5000`.

## Schema Database

Setiap module disiapkan dengan schema PostgreSQL terpisah:

```text
cart
category
checkout
customer
discount
inventory
notification
order
payment
product
review
security
shipping
```

Tabel product saat ini berada di schema `product`, yaitu `product.products`.

## Endpoint

| Method | URL | Keterangan |
| --- | --- | --- |
| GET | `/api/products` | Ambil semua produk |
| GET | `/api/products/{id}` | Ambil produk berdasarkan id |
| POST | `/api/products` | Tambah produk |
| PUT | `/api/products/{id}` | Ubah produk |
| DELETE | `/api/products/{id}` | Hapus produk |
| GET | `/api/customers` | Info module customer |
| GET | `/api/carts` | Info module cart |
| GET | `/api/checkout` | Info module checkout |
| GET | `/api/inventory` | Info module inventory |
| GET | `/api/shipping` | Info module shipping |
| GET | `/api/categories` | Info module category |
| GET | `/api/discounts` | Info module discount |
| GET | `/api/reviews` | Info module review |

## Contoh JSON untuk POST/PUT

```json
{
  "name": "Laptop Stand",
  "price": 225000,
  "stock": 10
}
```
