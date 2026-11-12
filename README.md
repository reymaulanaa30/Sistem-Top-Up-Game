# TopupDist — Website Topup Game & Voucher Digital (Sistem Terdistribusi)

Proyek Tugas Mata Kuliah **Sistem Terdistribusi** menggunakan **C#**, **.NET 8.0**, **REST API**, dan **ASP.NET Core MVC** di **Visual Studio 2026**.

## Status Pengerjaan: Minggu 1 & Minggu 2 Selesai

### Struktur Solution (`TopupDist.sln`)
- **BuildingBlocks**
  - `TopupDist.Contracts` — DTO & Integration Event bersama antar microservice.
  - `TopupDist.Common` — `CorrelationIdMiddleware`, `GlobalExceptionMiddleware`, `CorrelationIdDelegatingHandler`, `SimpleJwtAuthHandler`, dan `HttpRetryHelper`.
- **Services (Database-per-Service)**
  - `AuthService.API` (`http://localhost:5101`) — Registrasi, Login, JWT Token, Seed Admin & Customer (`TopupDist_AuthDb`).
  - `CatalogService.API` (`http://localhost:5102`) — Katalog Game & Voucher + `IMemoryCache` + Seed 5 Game/Voucher (`TopupDist_CatalogDb`).
  - `OrderService.API` (`http://localhost:5103`) — Checkout Order, validasi `Idempotency-Key`, validasi harga ke `CatalogService` (`TopupDist_OrderDb`).
  - `PaymentService.API` (`http://localhost:5104`) — Desain DB `TopupDist_PaymentDb` (Minggu 1 ready, Webhook Simulator di Minggu 3).
  - `FulfillmentService.API` (`http://localhost:5105`) — Desain DB `TopupDist_FulfillmentDb` + Seed Voucher (`Minggu 1 ready`, Mock Provider & Polly di Minggu 3).
- **Web Frontend**
  - `TopupDist.WebUI` (`http://localhost:5000`) — ASP.NET Core MVC (.NET 8.0).

## Cara Menjalankan di Visual Studio 2026
1. Buka `TopupDist.sln` di **Visual Studio 2026**.
2. Pastikan SQL Server LocalDB `(localdb)\mssqllocaldb` aktif (atau sesuaikan `ConnectionStrings:DefaultConnection` di masing-masing `appsettings.json`).
3. Klik kanan Solution -> **Configure Startup Projects...** -> pilih **Multiple startup projects**.
4. Set `Start` untuk:
   - `AuthService.API`
   - `CatalogService.API`
   - `OrderService.API`
   - `TopupDist.WebUI`
5. Tekan **F5** (atau **Ctrl+F5**). Buka `http://localhost:5000`.

### Akun Demo (Auto-Seeded)
- **Customer:** `user@topupdist.local` / `User123!`
- **Admin:** `admin@topupdist.local` / `Admin123!`

