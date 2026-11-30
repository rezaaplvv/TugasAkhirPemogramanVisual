# RentFlow — Sistem Informasi Manajemen Penyewaan & Operasional Armada Kendaraan

**RentFlow** adalah aplikasi desktop berbasis **Windows Forms (.NET 10, Visual Basic .NET)** yang dirancang untuk mengelola operasional bisnis penyewaan kendaraan secara terpadu, mulai dari katalog armada, penjadwalan visual, pencatatan transaksi sewa, manajemen sopir dan voucher promo, pemeliharaan rutin kendaraan, hingga pelaporan keuangan.

Aplikasi ini menerapkan arsitektur keamanan modern berbasis **Supabase Cloud** (**Supabase Auth JWT**, **PostgREST Data API**, **Row Level Security / RLS**, **PostgreSQL Stored Procedures / RPC**, serta **Supabase Edge Functions**), sehingga aplikasi desktop klien berjalan sepenuhnya melalui HTTPS menggunakan *Publishable Key* dan token sesi pengguna tanpa menyimpan kredensial database (`connection string` PostgreSQL) maupun `service_role` key di dalam kode sumber atau file *executable*.

---

## Fitur Utama

1. **Dashboard Eksekutif & Analitik Real-Time**
   - Ringkasan indikator kinerja utama (total unit armada, unit tersedia, unit sedang disewa, unit dalam perawatan, serta perbandingan pendapatan bulan berjalan terhadap bulan sebelumnya).
   - Grafik tren pendapatan bulanan dan daftar pemantauan transaksi aktif beserta status jatuh tempo pengembalian.

2. **Manajemen Armada Kendaraan (`Vehicles`)**
   - Pengelolaan data unit kendaraan meliputi nomor polisi, merek, model, kategori, tahun pembuatan, jenis transmisi (`Manual` / `Matic`), tarif sewa harian, tarif denda keterlambatan harian, foto kendaraan, serta status ketersediaan (`Available`, `Reserved`, `Rented`, `Maintenance`).
   - Riwayat penyewaan lengkap per unit kendaraan.

3. **Manajemen Profil Pelanggan & CRM / Marketing (`Customers` — *Zero Sensitive ID Storage*)**
   - Pengelolaan profil pelanggan murni untuk kebutuhan layanan dan *Customer Relationship Management* (nama lengkap, nomor telepon/WhatsApp dengan validasi anti-duplikat, email, alamat domisili, total frekuensi sewa, serta tanggal terakhir menyewa).
   - **Prinsip *Zero Sensitive ID Storage*:** Aplikasi dan basis data sama sekali tidak meminta maupun menyimpan data sensitif berupa NIK ataupun foto KTP/SIM pelanggan. Sebagai gantinya, verifikasi identitas dilakukan secara fisik di toko pada saat pembuatan transaksi sewa.
   - Fitur penyaringan segmen pelanggan (`Semua Pelanggan`, `Pernah Menyewa`, `Belum Pernah Sewa`), kartu profil & segmen loyalitas pelanggan, pemantauan riwayat transaksi per pelanggan, serta tombol pintas **Chat Promo WhatsApp** untuk mengirimkan penawaran promo secara langsung.

4. **Manajemen Sopir (`Drivers`) & Kode Promo (`Promos`)**
   - Pengelolaan data sopir (nomor SIM, tarif harian sopir, dan sinkronisasi status otomatis antara `Available`, `On Duty`, dan `Inactive`).
   - Pengelolaan program promosi dan voucher diskon baik bertipe persentase (`Persen`) maupun potongan langsung (`Nominal`) lengkap dengan validasi masa berlaku dan durasi sewa minimum.

5. **Siklus Transaksi Penyewaan Terpadu (`Rentals`, `Payments`, `Returns`)**
   - Pencarian cepat pelanggan berdasarkan nama atau nomor telepon/WA saat pembuatan transaksi, dilengkapi tombol tambah pelanggan cepat (*quick add*) dengan *auto-prefill* nama/nomor telepon.
   - Pencatatan jenis **Jaminan / Verifikasi Fisik (di Toko)** pada setiap kontrak sewa (`KTP Asli (Dititipkan di Toko)`, `SIM A Asli (Dititipkan di Toko)`, `Deposit Tunai`, atau `Sudah Diverifikasi Tatap Muka`) yang otomatis tercetak pada Struk, Berita Acara Serah Terima (BAST), dan ditampilkan kembali sebagai pengingat bagi petugas saat proses pengembalian unit.
   - Pembuatan kontrak sewa baru dengan pengecekan bentrok jadwal kendaraan dan sopir secara otomatis pada rentang tanggal yang dipilih.
   - Perhitungan otomatis biaya sewa unit, jasa sopir, potongan kode promo, uang muka (*down payment*), dan sisa tagihan.
   - Pencatatan pembayaran bertahap (`DP`, `Pelunasan`, `Denda & Tambahan`) menggunakan metode pembayaran `Cash`, `Transfer Bank`, atau `QRIS`.
   - Fitur perpanjangan durasi sewa (*extend rental*), proses pengembalian unit (*return*) beserta kalkulasi otomatis keterlambatan dan biaya kerusakan, pencetakan struk/nota transaksi dan BAST, serta integrasi pengiriman ringkasan tagihan melalui WhatsApp.

6. **Kalender Jadwal Armada Visual (`Fleet Schedule`)**
   - Visualisasi matriks jadwal pemakaian seluruh unit kendaraan secara kronologis untuk memudahkan perencanaan ketersediaan unit dan mencegah tumpang tindih pemesanan.

7. **Biaya Operasional & Pemeliharaan Kendaraan (`Operational Expenses`)**
   - Pencatatan pengeluaran kategori `Servis Kendaraan` dan `Operasional Kantor`.
   - Sinkronisasi otomatis status unit kendaraan ke `Maintenance` saat servis berstatus `Dalam Proses`, serta pengembalian status unit ke `Available` ketika servis dinyatakan `Selesai`.

8. **Laporan Keuangan & Ekspor Multi-Format (`Reports`)**
   - Rekapitulasi pemasukan sewa, pengeluaran servis/operasional, serta keterlambatan dan denda berdasarkan rentang tanggal.
   - Dukungan ekspor laporan ke dokumen **Microsoft Excel (`.xlsx`)** menggunakan *ClosedXML*, file **CSV (`.csv`)**, serta pencetakan laporan langsung.

9. **Manajemen Pengguna Berbasis Peran (`Admin` & `Petugas`)**
   - Pemisahan hak akses antara peran **Admin** (akses penuh termasuk manajemen pengguna, katalog master, penghapusan transaksi, dan laporan keuangan) dan **Petugas** (fokus pada operasional penyewaan harian, pelanggan, jadwal armada, dan pengembalian).

---

## Arsitektur Keamanan

RentFlow memisahkan lapisan antarmuka desktop dari lapisan penyimpanan data melalui mekanisme keamanan berlapis di Supabase:

```text
+-----------------------------------------------------------------------+
|                Aplikasi Desktop RentFlow (WinForms .NET 10)           |
|          Hanya menggunakan SUPABASE_URL + SUPABASE_PUBLISHABLE_KEY    |
+-----------------------------------+-----------------------------------+
                                    | HTTPS (Bearer JWT Sesi User)
          +-------------------------+-------------------------+
          |                         |                         |
          v                         v                         v
+-------------------+   +-----------------------+   +-------------------+
|   Supabase Auth   |   |  PostgREST Data API   |   |   Edge Function   |
|  (/auth/v1/token) |   |   (/rest/v1/rpc/*)    |   |  (manage-users)   |
+-------------------+   +-----------+-----------+   +---------+---------+
                                    |                         |
                                    v                         |
                        +-----------------------+             |
                        | PostgreSQL + RLS (9)  |<------------+
                        |   & Stored Proc RPC   |
                        +-----------------------+
```

1. **Autentikasi Berbasis JWT (`Supabase Auth`)**
   - Pengguna masuk menggunakan email atau *username* (otomatis dinormalisasi oleh sistem) melalui endpoint REST `/auth/v1/token?grant_type=password`.
   - Token JWT (`access_token`) yang diperoleh disimpan di memori sesi aplikasi (`ModSession`) dan dikirimkan sebagai header `Authorization: Bearer <token>` pada setiap pemanggilan API berikutnya.

2. **Row Level Security (RLS) pada 9 Tabel Utama**
   - Seluruh akses langsung dari peran `anon` dicabut (`REVOKE ALL`).
   - RLS diaktifkan secara penuh pada ke-9 tabel basis data:
     1. `public.users`
     2. `public.vehicles`
     3. `public.customers`
     4. `public.drivers`
     5. `public.promos`
     6. `public.rentals`
     7. `public.payments`
     8. `public.returns`
     9. `public.operational_expenses`
   - Setiap kebijakan (*policy*) RLS memverifikasi identitas pemanggil melalui `auth.uid()` serta memastikan status akun aktif (`is_active = TRUE`) dan kesesuaian peran (`Admin` atau `Petugas`).

3. **Enkapsulasi Logika Bisnis melalui RPC (`PostgreSQL Functions`) & *Zero Sensitive ID Storage***
   - Seluruh operasi baca/tulis dari aplikasi desktop dieksekusi melalui endpoint `/rest/v1/rpc/<nama_fungsi>` di modul `SupabaseApi.vb`.
   - Fungsi-fungsi RPC melakukan validasi hak akses (`fn_require_active_user()` / `fn_require_admin()`), menjaga atomisitas transaksi lintas tabel (seperti pembuatan sewa sekaligus pencatatan DP, pencatatan jaminan fisik `collateral_type`, dan perubahan status unit), serta menerapkan kebijakan *Zero Sensitive ID Storage* dengan meniadakan penyimpanan NIK dan foto kartu identitas di basis data.

4. **Supabase Edge Function (`manage-users`)**
   - Pembuatan akun petugas baru dan pembaruan kredensial/kata sandi oleh Administrator ditangani oleh Edge Function `manage-users` yang berjalan di lingkungan server Deno Supabase.
   - Fungsi ini memverifikasi token JWT pemanggil dan memastikan pemanggil adalah **Admin aktif** di tabel `public.users` sebelum menggunakan hak administratif Supabase Auth di sisi server.

---

## Struktur Folder Proyek

```text
RentFlow/
├── RentFlow.slnx                          # File Solution Visual Studio (.NET 10)
├── README.md                              # Dokumentasi proyek
├── .gitignore                             # Konfigurasi pengabaian file Git
├── RentFlow/                              # Proyek utama VB.NET Windows Forms
│   ├── RentFlow.vbproj                    # Konfigurasi project & paket NuGet
│   ├── RentFlow.ico                       # Ikon aplikasi
│   ├── ApplicationEvents.vb               # Entry point (Sub Main) & inisialisasi aplikasi
│   ├── Assets/                            # Aset gambar & ilustrasi antarmuka (Embedded Resource)
│   ├── Controls/                          # Komponen UI kustom (ModernComboBox, ModernTextBox, RoundedButton, RoundedPanel)
│   ├── Forms/                             # Form utama (FrmLogin, FrmMain) & dialog transaksi/master data
│   ├── Models/                            # Kelas model entitas data
│   ├── Modules/                           # Modul konfigurasi, klien REST/RPC Supabase, sesi, tema, dan helper
│   │   ├── AppConfig.vb                   # Konfigurasi Project URL & Publishable Key Supabase
│   │   ├── SupabaseApi.vb                 # Klien HTTP untuk Supabase Auth, RPC PostgREST, dan Edge Function
│   │   ├── ModSession.vb                  # Penyimpanan sesi pengguna aktif di memori
│   │   ├── ModTheme.vb                    # Standarisasi tema visual & komponen DataGridView
│   │   └── ModHelper.vb                   # Utilitas konversi tipe data, format mata uang, dan gambar Base64
│   ├── My Project/                        # Properti proyek & profil publikasi (FolderProfile.pubxml)
│   └── UserControls/                      # Modul halaman tampilan utama (Dashboard, Armada, Pelanggan, Transaksi, dll.)
└── supabase/                              # Skrip backend & keamanan Supabase
    ├── siapkan-database-rls.sql           # Skrip SQL lengkap: skema, trigger Auth, RLS 9 tabel, dan seluruh fungsi RPC
    └── functions/
        └── manage-users/
            └── index.ts                   # Supabase Edge Function untuk manajemen akun pengguna oleh Admin
```

---

## Panduan Setup & Menjalankan Proyek

### 1. Prasyarat Sistem
- Sistem Operasi **Windows 10 / Windows 11 (64-bit)**.
- **.NET 10 SDK** (untuk kompilasi dari kode sumber) dan **Visual Studio 2022 / 2026** dengan beban kerja *.NET Desktop Development*.
- Proyek aktif di **Supabase** (https://supabase.com).

### 2. Persiapan Database & RLS di Supabase
1. Buka **Supabase Dashboard** proyek Anda, lalu masuk ke menu **SQL Editor**.
2. Buat *query* baru, salin seluruh isi file [`supabase/siapkan-database-rls.sql`](supabase/siapkan-database-rls.sql), lalu klik **Run**.
   - Skrip ini bersifat *idempotent* (aman dijalankan ulang) dan akan menyiapkan struktur tabel, trigger sinkronisasi `auth.users` ke `public.users`, mengaktifkan **Row Level Security (RLS)** pada ke-9 tabel, serta mendaftarkan seluruh fungsi **RPC** yang dibutuhkan aplikasi.
3. Masuk ke menu **Authentication -> Providers -> Email**, lalu pastikan opsi **Confirm email** dimatikan (*disabled*) apabila Anda ingin akun baru langsung aktif tanpa verifikasi kotak masuk email.
4. Masuk ke menu **Authentication -> Users**, lalu buat akun Administrator awal dengan alamat email `admin@rentflow.com` beserta kata sandi pilihan Anda (centang *Auto Confirm User*). Trigger basis data akan otomatis menautkan akun tersebut sebagai **Admin** aktif di tabel `public.users`.

### 3. Deploy Edge Function `manage-users` (Opsional / Direkomendasikan)
Agar Administrator dapat menambah pengguna baru atau memperbarui kata sandi petugas langsung dari dalam aplikasi desktop:
1. Buka **Supabase Dashboard -> Edge Functions -> Deploy a new function**.
2. Beri nama fungsi **`manage-users`**, lalu tempelkan kode dari [`supabase/functions/manage-users/index.ts`](supabase/functions/manage-users/index.ts).
3. Pada pengaturan fungsi `manage-users`, nonaktifkan opsi *Verify JWT with legacy secret* karena verifikasi token sesi sudah ditangani secara langsung terhadap Supabase Auth di dalam kode fungsi.

### 4. Konfigurasi Koneksi Aplikasi Klien
Aplikasi hanya membutuhkan **Project URL** dan **Publishable Key (`anon` / `sb_publishable_...`)** dari menu **Project Settings -> API** di Supabase Dashboard.

Anda dapat mengatur konfigurasi melalui salah satu cara berikut:
- **Melalui Environment Variables (Direkomendasikan):**
  ```powershell
  $env:SUPABASE_URL = "https://<project-ref>.supabase.co"
  $env:SUPABASE_PUBLISHABLE_KEY = "sb_publishable_..."
  ```
- **Melalui Kode Konfigurasi:**
  Perbarui nilai konstanta `DefaultProjectUrl` dan `DefaultPublishableKey` pada file [`RentFlow/Modules/AppConfig.vb`](RentFlow/Modules/AppConfig.vb).

> **Catatan Keamanan:** Jangan pernah memasukkan *Database Password* PostgreSQL maupun `service_role` / `secret` key ke dalam `AppConfig.vb` atau repositori kode.

### 5. Menjalankan & Mempublikasikan Aplikasi
- **Menjalankan lewat CLI (.NET SDK):**
  ```powershell
  dotnet build RentFlow.slnx -c Release
  dotnet run --project RentFlow\RentFlow.vbproj
  ```
- **Membuat Paket Rilis Mandiri (`Self-Contained OneFile | win-x64`):**
  ```powershell
  dotnet publish "RentFlow\RentFlow.vbproj" -c Release -p:PublishProfile=FolderProfile -p:DebugType=none -p:DebugSymbols=false
  ```
  Hasil publikasi mandiri dalam bentuk **1 file executable tunggal (`RentFlow.exe`)** yang dapat dijalankan langsung di PC Windows 64-bit tanpa instalasi runtime .NET terpisah akan tersedia di direktori:
  `RentFlow\bin\Release\net10.0-windows\publish\win-x64\RentFlow.exe`

