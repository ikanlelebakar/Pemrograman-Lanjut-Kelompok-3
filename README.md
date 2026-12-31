# ProjekPL-Gabungan (Caffeku POS)

Aplikasi desktop Point of Sale (POS) dan manajemen inventori kafe berbasis **C# WinForms (.NET Framework 4.7.2)** dengan database **SQLite**.

## Akun Login

| Peran | Nama | Username | Password |
| --- | --- | --- | --- |
| Admin | Budi Santoso | `admin` | `admin123` |
| Kasir | Siti Rahmawati | `siti` | `siti123` |

---

## Cara Menggunakan Projek

### Prasyarat

- Windows 10 / 11
- Visual Studio (dengan workload **.NET desktop development**)
- **.NET Framework 4.7.2** Developer Pack

### Menjalankan Aplikasi

1. Clone atau unduh repositori ini.
2. Buka file solusi `ProjekPL-Gabungan.slnx` menggunakan Visual Studio.
3. Jika paket NuGet belum terpasang, klik kanan solusi lalu pilih **Restore NuGet Packages** (`Guna.UI2.WinForms` dan `System.Data.SQLite.Core`).
4. Pilih konfigurasi `Debug` atau `Release`, lalu tekan **F5** (atau **Ctrl + F5**) untuk membangun dan menjalankan aplikasi.
   - Database `ProjekPL-Gabungan/Database/caffeku.db` beserta aset produk di `ProjekPL-Gabungan/Assets/Products/` otomatis disalin ke folder output saat build.

### Alur Penggunaan

- **Login sebagai Admin (`admin` / `admin123`)**
  - **Dashboard**: memantau ringkasan penjualan, produk, dan stok.
  - **Tambah Kasir**: menambah, mengubah, atau menonaktifkan akun pengguna (`Admin` / `Cashier`).
  - **Tambah Produk**: mengelola data menu, kategori, harga, stok, dan mengunggah foto produk (`.jpg`/`.png`, maks. 2 MB).
  - **Riwayat Stok**: mencatat barang masuk/keluar serta melihat histori mutasi stok.
- **Login sebagai Kasir (`siti` / `siti123`)**
  - **Halaman Kasir**: memilih menu, mengatur varian (ukuran cup, es, gula), memproses pembayaran (`Tunai` / `QRIS`), dan mencetak struk.
  - **Riwayat Kasir**: melihat daftar transaksi, detail pesanan, cetak ulang struk, atau membatalkan transaksi.

---

## Diagram Sistem

### Arsitektur Aplikasi

![Arsitektur Sistem Aplikasi POS Caffeku](ProjekPL-Gabungan/docs/diagrams/caffeku-architecture-dark.png)

> Versi interaktif: [caffeku-architecture-dark.html](ProjekPL-Gabungan/docs/diagrams/caffeku-architecture-dark.html)

### Skema Database (ERD)

![Skema Fisik Inti POS dan Inventori Caffeku](ProjekPL-Gabungan/docs/diagrams/caffeku-db-schema-dark.png)

> Versi interaktif: [caffeku-db-schema-dark.html](ProjekPL-Gabungan/docs/diagrams/caffeku-db-schema-dark.html)

### Flowchart Aplikasi

![Alur Navigasi dan Transaksi Aplikasi Caffeku](ProjekPL-Gabungan/docs/diagrams/caffeku-flowchart-dark.png)

> Versi interaktif: [caffeku-flowchart-dark.html](ProjekPL-Gabungan/docs/diagrams/caffeku-flowchart-dark.html)

---

## Screenshot Halaman

### Halaman Login

![Halaman Login](docs/form/formLogin.png)

### Menu Admin

#### Dashboard Admin

![Dashboard Admin](docs/form/formDashboard.png)

#### Tambah Kasir

![Tambah Kasir](docs/form/formTambahKasir.png)

#### Tambah Produk

![Tambah Produk](docs/form/formTambahProduk.png)

#### Riwayat Stok / Produk

![Riwayat Produk](docs/form/formRiwayatProduk.png)

### Menu Kasir

#### Halaman Kasir

![Halaman Kasir](docs/form/formKasir.png)

#### Riwayat Kasir

![Riwayat Kasir](docs/form/formRiwayatKasir.png)
