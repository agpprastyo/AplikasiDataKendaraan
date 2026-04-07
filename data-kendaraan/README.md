# Data Kendaraan

Aplikasi ASP.NET Core MVC untuk manajemen data kendaraan.

## Brief Compliance Checklist

### ✅ Tech Stack
- **Front End**: HTML5, CSS3, JavaScript (jQuery, Bootstrap 5)
- **Back End**: C# ASP.NET Core 10
- **Database**: SQLite dengan Entity Framework Core (Code-First)

### ✅ Field Implementasi
| Field | Tipe | Constraint | Status |
|-------|------|-----------|--------|
| Nomor Registrasi | Text | Primary Key, Mandatory | ✅ |
| Nama Pemilik | Text | Mandatory | ✅ |
| Alamat | Text Area | Optional | ✅ |
| Merk Kendaraan | Text | Optional | ✅ |
| Tahun Pembuatan | Numeric | 4 digit (Range 1000-9999) | ✅ |
| Kapasitas Silinder | Numeric | Optional | ✅ |
| Warna Kendaraan | Dropdown | ['Merah','Hitam','Biru','Abu-Abu'] | ✅ |
| Bahan Bakar | Text | Optional | ✅ |

### ✅ Fitur Aplikasi
- **Monitoring Page**: Tabel daftar kendaraan dengan kolom aksi (Detail, Edit, Delete)
- **Search**: Non-case-sensitive search pada Nomor Registrasi dan Nama Pemilik dengan realtime debounce
- **Add Data**: Form tambah kendaraan dengan validasi
- **Edit Data**: Form edit kendaraan dengan validasi
- **Detail**: Halaman read-only detail kendaraan
- **Delete**: Konfirmasi hapus dengan modal + alert dialog

## Status Saat Ini
- Phase 1 selesai: keputusan arsitektur dan alignment struktur.
- Phase 2 selesai: data layer EF Core + SQLite + migrasi awal.
- Phase 3 selesai: backend MVC CRUD + search + basic Razor views kendaraan.
- Phase 4 selesai: UI list kendaraan dipoles + konfirmasi delete via modal Bootstrap/jQuery.
- Phase 5 selesai: stabilisasi feedback pengguna, fallback not-found terkontrol, dan seed data opsional.
- Improvement selesai: compliance terhadap brief requirement (route, search, dropdown, konfirmasi, label).

## Fitur Stabilisasi
- Flash message global via `TempData` untuk sukses/peringatan setelah aksi CRUD.
- Fallback ID tidak valid/tidak ditemukan diarahkan ke `Index` dengan warning.
- Seed data opsional saat startup melalui konfigurasi `SeedData:Enabled`.
- Empty state tabel lebih kontekstual untuk kondisi tanpa data vs hasil pencarian kosong.
- Label form human-readable (e.g., "Merk Kendaraan" bukan "MerkKendaraan").
- Validasi input dengan feedback error yang jelas.

## Endpoint Utama Kendaraan
- `GET /` (default ke `Kendaraan/Index`)
- `GET /Kendaraan`
- `GET /Kendaraan/Create`
- `POST /Kendaraan/Create`
- `GET /Kendaraan/Detail/{id}`
- `GET /Kendaraan/Edit/{id}`
- `POST /Kendaraan/Edit/{id}`
- `POST /Kendaraan/Delete`

## Prasyarat
- .NET SDK 10 (`dotnet --version`)

## Menjalankan Proyek
```bash
dotnet restore
dotnet build
dotnet run
```

## Migrasi Database (EF Core)
Tool EF dipasang sebagai local tool (`dotnet-tools.json`).

```bash
dotnet tool restore
dotnet tool run dotnet-ef migrations list
dotnet tool run dotnet-ef database update
```

## Struktur Data Layer
- `Models/Kendaraan.cs`
- `Data/ApplicationDbContext.cs`
- `Migrations/`
- `DataKendaraan.db`

## Deliverable
- Source code lengkap di `data-kendaraan/`
- Database schema via migrations di `data-kendaraan/Migrations/`
- Dokumentasi phase dan improvement di `data-kendaraan/design/`
- README ini sebagai panduan setup dan jalankan aplikasi

