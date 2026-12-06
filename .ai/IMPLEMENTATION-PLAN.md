# IMPLEMENTATION-PLAN — Rencana Implementasi

> **Versi**: 1.4 — Week 10–13 + Fase 12 Revisi Checklist Week 15 & Target Video Week 14  
> **Tanggal**: 6 Desember 2026  
> **Status**: Selesai Diimplementasikan (Fase 1–12 Terverifikasi `dotnet build` — 0 Warning, 0 Error)

---

## Ringkasan

Total **12 fase**, diurutkan berdasarkan dependensi. Fase 1 s.d. 11 (Week 10–13) dan **Fase 12** (revisi & pemenuhan **Week 15 Final Project Checklist** + target **Week 14** dengan 3 Worker paralel) telah selesai diimplementasikan, diintegrasikan ke `main`, dan diverifikasi lolos `dotnet build` tanpa error maupun warning.

---

## Fase 1: Project Setup

**Tujuan**: Buat project VB.NET Windows Forms .NET 10

| # | Task | Detail | Status | File Output |
|---|------|--------|--------|-------------|
| 1.1 | Buat solution dan project | Solusi & WinForms .NET 10 VB.NET | [x] Selesai | `SIPELA/SIPELA.slnx`, `SIPELA/SIPELA.vbproj` |
| 1.2 | Buat folder struktur | Buat `Forms/`, `Modules/` di dalam folder project | [x] Selesai | Folder `Forms/`, `Modules/` |
| 1.3 | Konfigurasi `.vbproj` | Target `net10.0-windows`, `WinExe`, `UseWindowsForms` | [x] Selesai | `SIPELA/SIPELA.vbproj` |

**Checkpoint**: `dotnet build` berhasil tanpa error. [x]

---

## Fase 2: Database — SQL Script

**Tujuan**: Buat skrip SQL lengkap untuk database `arung_futsal`

| # | Task | Detail | Status | File Output |
|---|------|--------|--------|-------------|
| 2.1 | CREATE DATABASE | `CREATE DATABASE IF NOT EXISTS arung_futsal` | [x] Selesai | `Database/arung_futsal.sql` |
| 2.2 | Tabel `users` | Lengkap dengan PK, UNIQUE, DEFAULT, CHECK | [x] Selesai | ↑ |
| 2.3 | Tabel `lapangan` | Lengkap dengan PK, UNIQUE, DEFAULT, CHECK | [x] Selesai | ↑ |
| 2.4 | Tabel `pemesanan` | Lengkap dengan FK, ENUM, CHECK | [x] Selesai | ↑ |
| 2.5 | Tabel `detail_pemesanan` | Lengkap dengan FK, UNIQUE composite slot, CHECK | [x] Selesai | ↑ |
| 2.6 | Tabel `pembayaran` | Lengkap dengan FK, UNIQUE composite, ENUM, CHECK | [x] Selesai | ↑ |
| 2.7 | Tabel `penomoran` | Composite PK, DEFAULT | [x] Selesai | ↑ |
| 2.8 | Stored Procedure `sp_nomor_berikutnya` | INSERT ON DUPLICATE KEY UPDATE, atomik | [x] Selesai | ↑ |
| 2.9 | Stored Procedure `sp_kedaluwarsakan_pemesanan` | Update status expired | [x] Selesai | ↑ |
| 2.10 | Views (4 views) | `v_jadwal_lapangan`, `v_pendapatan_bulanan`, `v_okupansi_bulanan`, `v_laporan_bulanan` | [x] Selesai | ↑ |
| 2.11 | Sample Data | 2 users (owner, admin hash SHA-256) + 3 lapangan dummy | [x] Selesai | ↑ |

**Checkpoint**: Skrip SQL siap dijalankan oleh pengguna di MySQL server lokal. [x]

---

## Fase 3: NuGet Package

**Tujuan**: Install MySql.Data connector

| # | Task | Detail | Status | File Output |
|---|------|--------|--------|-------------|
| 3.1 | Install `MySql.Data` | Terpasang `MySql.Data` v26.10.0 pada `SIPELA.vbproj` | [x] Selesai | `SIPELA/SIPELA.vbproj` |

**Checkpoint**: `dotnet build` berhasil dengan `MySql.Data` terpasang. [x]

---

## Fase 4: Modules — Business Logic Layer

**Tujuan**: Buat 4 module pendukung

| # | Task | Detail | Status | File Output |
|---|------|--------|--------|-------------|
| 4.1 | `ModKoneksi.vb` | Connection string, `BukaKoneksi()`, `TestKoneksi()`, error handling koneksi | [x] Selesai | `SIPELA/Modules/ModKoneksi.vb` |
| 4.2 | `ModSesi.vb` | Property: IdUser, Username, NamaLengkap, Role. Method: Logout() | [x] Selesai | `SIPELA/Modules/ModSesi.vb` |
| 4.3 | `ModErrorHandler.vb` | `TampilkanError()`, `TampilkanPeringatan()`, `TampilkanInfo()`, `Konfirmasi()`, logging ke file | [x] Selesai | `SIPELA/Modules/ModErrorHandler.vb` |
| 4.4 | `ModAutoNumber.vb` | `AmbilNomorBerikutnya()` memanggil `sp_nomor_berikutnya`, `BuatKodeOtomatis()` | [x] Selesai | `SIPELA/Modules/ModAutoNumber.vb` |

**Checkpoint**: `dotnet build` berhasil dan modul siap diakses dari seluruh form. [x]

---

## Fase 5: Form Login (`frmLogin`)

**Tujuan**: Form autentikasi dengan SHA-256 hashing dan proteksi brute force

| # | Task | Detail | Status | File Output |
|---|------|--------|--------|-------------|
| 5.1 | Designer | Layout 420×345, TextBox user & pass, btnLogin, btnKeluar, lblStatus | [x] Selesai | `SIPELA/Forms/frmLogin.Designer.vb` |
| 5.2 | Logic — Validasi field | Cek username dan password tidak kosong | [x] Selesai | `SIPELA/Forms/frmLogin.vb` |
| 5.3 | Logic — Query user | SELECT by username, cek is_active, cek terkunci_sampai | [x] Selesai | ↑ |
| 5.4 | Logic — Hash & compare | SHA-256 hash password input, bandingkan dengan password_hash di DB | [x] Selesai | ↑ |
| 5.5 | Logic — Gagal login | Increment gagal_login, kunci akun 15 menit jika 5x gagal | [x] Selesai | ↑ |
| 5.6 | Logic — Berhasil | Reset gagal_login, set ModSesi, hide login, show frmMenuUtama | [x] Selesai | ↑ |
| 5.7 | Set sebagai startup form | Diatur di `Application.myapp` dan `Application.Designer.vb` | [x] Selesai | `SIPELA/My Project/Application.Designer.vb` |

**Checkpoint**: Autentikasi dan alur form login berhasil diimplementasikan. [x]

---

## Fase 6: Form Menu Utama (`frmMenuUtama`)

**Tujuan**: Navigasi utama dengan role-based access

| # | Task | Detail | Status | File Output |
|---|------|--------|--------|-------------|
| 6.1 | Designer | Layout 720×510, Panel header & footer, 6 tombol menu card, tombol Logout | [x] Selesai | `SIPELA/Forms/frmMenuUtama.Designer.vb` |
| 6.2 | Logic — Load | Tampilkan nama + role dari ModSesi. Enable/disable menu sesuai role | [x] Selesai | `SIPELA/Forms/frmMenuUtama.vb` |
| 6.3 | Logic — Navigasi | Klik Master Lapangan → buka `frmMasterLapangan`. Klik Master Users → buka `frmMasterUsers` | [x] Selesai | ↑ |
| 6.4 | Logic — Future menus | Tombol Pemesanan, Pembayaran, Jadwal, Laporan diberi notifikasi "Fitur Mendatang" | [x] Selesai | ↑ |
| 6.5 | Logic — Logout | Konfirmasi logout → ModSesi.Logout() → close menu → kembali ke `frmLogin` | [x] Selesai | ↑ |

**Checkpoint**: Role-based access control menu utama berhasil diimplementasikan. [x]

---

## Fase 7: Form Master Lapangan (`frmMasterLapangan`)

**Tujuan**: CRUD lapangan dengan DataGridView, ComboBox terhubung database, validasi, soft & hard delete, dan icon tombol

| # | Task | Detail | Status | File Output |
|---|------|--------|--------|-------------|
| 7.1 | Designer | Layout 940×600, Panel input kiri + DataGridView kanan, 5 button aksi (Insert, Update, Nonaktifkan, Delete, Clear), search bar | [x] Selesai | `SIPELA/Forms/frmMasterLapangan.Designer.vb` |
| 7.2 | Logic — Load | Muat DataGridView dari MySQL, set default input, format angka mata uang | [x] Selesai | `SIPELA/Forms/frmMasterLapangan.vb` |
| 7.3 | Logic — ComboBox DB | Muat data jenis lantai dinamis dari tabel `jenis_lantai` di database | [x] Selesai | ↑ |
| 7.4 | Logic — Create | Validasi → Cek duplikasi nama → INSERT → refresh DataGridView → reset | [x] Selesai | ↑ |
| 7.5 | Logic — Read | Klik baris di DataGridView → populate data ke form input → masuk mode Ubah | [x] Selesai | ↑ |
| 7.6 | Logic — Update | Validasi → Cek duplikasi jika ganti nama → UPDATE → refresh DataGridView | [x] Selesai | ↑ |
| 7.7 | Logic — Soft Delete | Konfirmasi → UPDATE `is_active = FALSE` → refresh DataGridView | [x] Selesai | ↑ |
| 7.8 | Logic — Hard Delete | Konfirmasi Warning → Cek FK `detail_pemesanan` → DELETE FROM → refresh | [x] Selesai | ↑ |
| 7.9 | Logic — Bersihkan | Reset field → mode Tambah (Insert enabled, Update/Delete/Nonaktifkan disabled) | [x] Selesai | ↑ |
| 7.10 | Logic — Cari | Filter DataView realtime berdasarkan keyword nama/jenis/status | [x] Selesai | ↑ |
| 7.11 | Logic — Validasi | Nama wajib, jenis lantai wajib, harga > 0, nama unik | [x] Selesai | ↑ |
| 7.12 | Logic — Button Styles | Terapkan icon 16x16 PNG, MiddleCenter, MiddleRight, ImageBeforeText via `ModUIHelper` | [x] Selesai | ↑ |
| 7.13 | Logic — Kembali | Tutup dialog form → kembali ke `frmMenuUtama` | [x] Selesai | ↑ |

**Checkpoint**: CRUD Master Lapangan lengkap dengan validasi, ComboBox DB, hard/soft delete, dan DataGridView berhasil dikompilasi. [x]

---

## Fase 8: Form Master Users (`frmMasterUsers`)

**Tujuan**: CRUD user dengan DataGridView, ComboBox role, SHA-256, soft & hard delete, icon tombol, validasi

| # | Task | Detail | Status | File Output |
|---|------|--------|--------|-------------|
| 8.1 | Designer | Layout 950×635, GroupBox input user + DataGridView, ComboBox role, 5 button aksi | [x] Selesai | `SIPELA/Forms/frmMasterUsers.Designer.vb` |
| 8.2 | Logic — Load | Muat data pengguna, sembunyikan `password_hash`, isi opsi ComboBox role | [x] Selesai | `SIPELA/Forms/frmMasterUsers.vb` |
| 8.3 | Logic — Create | Validasi → Hash SHA-256 password → INSERT → refresh DataGridView | [x] Selesai | ↑ |
| 8.4 | Logic — Read | Klik baris → populate data (password dikosongkan untuk keamanan) → mode Ubah | [x] Selesai | ↑ |
| 8.5 | Logic — Update | Validasi → Hash password baru jika diisi / pertahankan hash lama jika kosong → UPDATE | [x] Selesai | ↑ |
| 8.6 | Logic — Soft Delete | Cek bukan user yang sedang aktif login → konfirmasi → UPDATE `is_active = FALSE` | [x] Selesai | ↑ |
| 8.7 | Logic — Hard Delete | Cek bukan user aktif → Cek FK pemesanan/pembayaran → DELETE FROM | [x] Selesai | ↑ |
| 8.8 | Logic — Bersihkan | Reset semua field → mode Tambah | [x] Selesai | ↑ |
| 8.9 | Logic — Cari | Filter realtime DataView berdasarkan username, nama lengkap, atau role | [x] Selesai | ↑ |
| 8.10 | Logic — Validasi | Username min 4 karakter & unik, password min 6 karakter, nama lengkap wajib, role wajib | [x] Selesai | ↑ |
| 8.11 | Logic — Button Styles | Terapkan icon 16x16 PNG, MiddleCenter, MiddleRight, ImageBeforeText via `ModUIHelper` | [x] Selesai | ↑ |
| 8.12 | Logic — Kembali | Tutup dialog form → kembali ke menu utama | [x] Selesai | ↑ |
| 8.13 | Logic — Kolom grid | Sembunyikan kolom sensitif `password_hash` dari DataGridView | [x] Selesai | ↑ |

**Checkpoint**: CRUD Master Users lengkap dengan hashing SHA-256, proteksi FK, hard/soft delete, dan icon tombol berhasil dikompilasi. [x]

## Fase 9: Transaksi Pemesanan Lapangan (Master-Detail Form) — Week 11

**Tujuan**: Mengimplementasikan Form Transaksi Pemesanan Master-Detail (`frmPemesanan`) dengan Multi-Slot, Anti Double-Booking, Perhitungan Realtime, Opsi DP Terbayar, dan Full CRUD.

| # | Task | Detail | Status | File Output |
|---|------|--------|--------|-------------|
| 9.1 | Designer `frmPemesanan` | 2 Tab (Input Create & Daftar Riwayat Read/Update/Delete), Header GroupBox, Detail Slot GroupBox, DataGridView Detail & Riwayat | [x] Selesai | `SIPELA/Forms/frmPemesanan.Designer.vb` |
| 9.2 | Atomic Auto-Numbering | Support transaksi `MySqlTransaction` dan fallback query di `ModAutoNumber.vb` | [x] Selesai | `SIPELA/Modules/ModAutoNumber.vb` |
| 9.3 | Database ComboBoxes | `cboLapangan` terhubung ke tabel `lapangan` (`is_active = TRUE`), `cboKasir` ke tabel `users` | [x] Selesai | `SIPELA/Forms/frmPemesanan.vb` |
| 9.4 | Jam Operasional 1 Jam | Pilihan 16 slot per jam dari `08:00 - 09:00` s.d. `23:00 - 00:00` | [x] Selesai | ↑ |
| 9.5 | Multi-Slot Basket & Anti Double-Booking | Validasi duplikasi slot di keranjang lokal dan query verifikasi ke database MySQL | [x] Selesai | ↑ |
| 9.6 | Automatic Calculation | Subtotal slot, Grand Total sewa, dan estimasi minimal DP (30%) terhitung otomatis | [x] Selesai | ↑ |
| 9.7 | Create (Simpan Order Atomik) | `conn.BeginTransaction()`, insert `pemesanan`, loop insert `detail_pemesanan`, insert `pembayaran` jika opsi DP dicentang | [x] Selesai | ↑ |
| 9.8 | Read (Riwayat & Detail Slot) | DataGridView riwayat pemesanan terformat rapi + tombol Lihat Detail Slot terpilih | [x] Selesai | ↑ |
| 9.9 | Update (Ubah Status & Pelunasan) | Transisi status 'Menunggu DP' -> 'DP Terbayar' / 'Lunas', catat transaksi pembayaran terkait | [x] Selesai | ↑ |
| 9.10 | Delete (Batalkan Booking) | Soft cancel booking (`status = 'Kedaluwarsa'`), nonaktifkan slot (`aktif = FALSE`) untuk membebaskan jadwal | [x] Selesai | ↑ |
| 9.11 | Button Styling | Seluruh tombol CRUD dilengkapi icon 16x16 px dan layout sesuai standar via `ModUIHelper` | [x] Selesai | ↑ |
| 9.12 | Integrasi Menu Utama | `btnPemesanan` di `frmMenuUtama` terhubung untuk membuka `frmPemesanan` | [x] Selesai | `SIPELA/Forms/frmMenuUtama.vb` |

**Checkpoint**: Form Transaksi Pemesanan Master-Detail berhasil dikompilasi dengan 0 error dan 0 warning. [x]

---

## Fase 10: Laporan Pendapatan, Transaksi, & Okupansi (`frmLaporan`) — Week 12

**Tujuan**: Mengimplementasikan Form Laporan Relasional berbasis data transaksi Week 11 dengan filter dinamis, agregasi metrik, ekspor CSV/Excel, pratinjau cetak / Save to PDF, dan pembatasan akses khusus **Owner**.

| # | Task | Detail | Status | File Output |
|---|------|--------|--------|-------------|
| 10.1 | Designer & Resource `frmLaporan` | 2 Tab (Transaksi & Pendapatan + Ringkasan Bulanan & Okupansi), 5+4 kartu ringkasan agregasi, filter lengkap, `SubType=Form` & `DependentUpon` di `.vbproj` | [x] Selesai | `SIPELA/Forms/frmLaporan.Designer.vb`, `frmLaporan.resx`, `SIPELA.vbproj` |
| 10.2 | Query Relasional & Filter | JOIN 5 tabel (`detail_pemesanan`, `pemesanan`, `lapangan`, `users`, agregasi `pembayaran`) dengan filter Jenis Tanggal, Rentang Tanggal, Lapangan, Status, dan Kata Kunci | [x] Selesai | `SIPELA/Forms/frmLaporan.vb` |
| 10.3 | Agregasi Summary Metrics | Hitung Total Booking, Total Slot Terjual, Grand Total Nilai Sewa, Total Pembayaran Masuk (bebas double-counting), dan Sisa Belum Lunas | [x] Selesai | ↑ |
| 10.4 | Ringkasan Bulanan & Okupansi | Memanfaatkan View `v_laporan_bulanan` (+ fallback query) dengan filter tahun & 4 kartu ringkasan okupansi | [x] Selesai | ↑ |
| 10.5 | Export CSV / Excel | Export UTF-8 BOM CSV (RFC 4180) lengkap dengan header filter & blok ringkasan agregasi untuk Tab 1 dan Tab 2 | [x] Selesai | ↑ |
| 10.6 | Print Preview & Cetak / PDF | `PrintDocument` + `PrintPreviewDialog` untuk 3 mode: Laporan Transaksi (Landscape multi-halaman), Struk/Invoice Booking Terpilih (Portrait dinamis), dan Ringkasan Bulanan | [x] Selesai | ↑ |
| 10.7 | Validasi & Error Handling | Validasi rentang tanggal (`Dari <= Sampai`), helper null-safe (`DBNull`), penanganan hasil kosong tanpa crash, & proteksi IOException saat export | [x] Selesai | ↑ |
| 10.8 | Integrasi Menu Utama (Owner Only) | Unmute `btnLaporan` di `frmMenuUtama`, aktifkan khusus `ModSesi.IsOwner`, plus guard role di `frmLaporan_Load` | [x] Selesai | `SIPELA/Forms/frmMenuUtama.vb`, `frmMenuUtama.Designer.vb` |

**Checkpoint**: Form Laporan Week 12 berhasil dikompilasi dengan 0 error dan 0 warning serta siap dibuka di WinForms Designer Visual Studio. [x]

---

## Fase 11: SHA-256 Centralization, RBAC, & Flat-UI Dashboard (`frmMenuUtama`) — Week 13

**Tujuan**: Sentralisasi modul SHA-256 (`ModSecurity`), upgrade `frmLogin` (`chkShowPass`), upgrade `frmMenuUtama` menjadi Flat-UI Dashboard dengan KPI & Column Chart (`WinForms.DataVisualization`), penerapan RBAC ketat sesuai modul, serta audit Parameterized Queries & Error Handling.

| # | Task | Detail | Status | File Output |
|---|------|--------|--------|-------------|
| 11.1 | `ModSecurity.vb` | Sentralisasi `HashSHA256()` & refaktor `frmLogin.vb` serta `frmMasterUsers.vb` | [x] Selesai | `SIPELA/Modules/ModSecurity.vb`, `frmLogin.vb`, `frmMasterUsers.vb` |
| 11.2 | `chkShowPass` Login | CheckBox "Tampilkan Password" pada `frmLogin` untuk toggle password mask | [x] Selesai | `SIPELA/Forms/frmLogin.Designer.vb`, `frmLogin.vb` |
| 11.3 | NuGet Charting | Tambah paket `WinForms.DataVisualization` ke `SIPELA.vbproj` | [x] Selesai | `SIPELA/SIPELA.vbproj` |
| 11.4 | Flat-UI Dashboard | Upgrade `frmMenuUtama` (Sidebar `#1B365D`, Header Putih, Workspace `#F5F7FA`, 2 KPI Cards, Column Chart Top 5 Lapangan, hapus placeholder `btnPembayaran`/`btnJadwal`, konfigurasi chart di `KonfigurasiChart()` agar Designer-safe) | [x] Selesai | `SIPELA/Forms/frmMenuUtama.Designer.vb`, `frmMenuUtama.vb` |
| 11.5 | RBAC & Guard | `ApplyRoleAccess()` (`Owner`: semua menu; `Admin`: Dashboard & Pemesanan) + guard `ModSesi.IsOwner` di `frmMasterLapangan.vb` | [x] Selesai | `SIPELA/Forms/frmMenuUtama.vb`, `frmMasterLapangan.vb` |
| 11.6 | Audit Query & Error Handling | Audit seluruh query SQL (Parameterized Queries) dan blok `Try...Catch` di form & modul inti | [x] Selesai | `frmPemesanan.vb`, `frmLaporan.vb`, `ModKoneksi.vb`, `ModAutoNumber.vb` |

**Checkpoint**: Seluruh fitur Week 13 terintegrasi, kompatibel dengan WinForms Designer Visual Studio, dan bebas konflik. [x]

---

## Dependency Graph

```mermaid
flowchart TD
    P1["[x] Fase 1: Project Setup"] --> P2["[x] Fase 2: Database SQL"]
    P1 --> P3["[x] Fase 3: NuGet MySql.Data"]
    P3 --> P4["[x] Fase 4: Modules"]
    P2 --> P4
    P4 --> P5["[x] Fase 5: frmLogin"]
    P5 --> P6["[x] Fase 6: frmMenuUtama"]
    P6 --> P7["[x] Fase 7: frmMasterLapangan"]
    P6 --> P8["[x] Fase 8: frmMasterUsers"]
    P6 --> P9["[x] Fase 9: frmPemesanan (Master-Detail)"]
    P4 --> P9
    P6 --> P10["[x] Fase 10: frmLaporan (Owner Only)"]
    P9 --> P10
```

---

## File Summary

| # | File | Fase | Status | Deskripsi |
|---|------|------|--------|-----------|
| 1 | `SIPELA/SIPELA.slnx` | 1 | [x] Selesai | Solution file |
| 2 | `SIPELA/SIPELA.vbproj` | 1 | [x] Selesai | Project file (.NET 10 WinForms + explicit Form SubType/DependentUpon) |
| 3 | `Database/arung_futsal.sql` | 2 | [x] Selesai | SQL script lengkap (7 tabel, 2 SP, 4 view, seed data) |
| 4 | `SIPELA/Modules/ModKoneksi.vb` | 4 | [x] Selesai | Database connection module (MySQL) |
| 5 | `SIPELA/Modules/ModSesi.vb` | 4 | [x] Selesai | Session management module (ID, nama, role) |
| 6 | `SIPELA/Modules/ModErrorHandler.vb` | 4 | [x] Selesai | Error handling & file logger module |
| 7 | `SIPELA/Modules/ModAutoNumber.vb` | 4 | [x] Selesai | Auto-numbering module via SP & `MySqlTransaction` |
| 8 | `SIPELA/Forms/frmLogin.vb` | 5 | [x] Selesai | Login form logic (SHA-256 & 5x brute-force lock) |
| 9 | `SIPELA/Forms/frmLogin.Designer.vb` | 5 | [x] Selesai | Login form UI designer |
| 10 | `SIPELA/Forms/frmMenuUtama.vb` | 6 | [x] Selesai | Menu form logic (role-based access: Owner & Admin) |
| 11 | `SIPELA/Forms/frmMenuUtama.Designer.vb` | 6 | [x] Selesai | Menu form UI designer |
| 12 | `SIPELA/Forms/frmMasterLapangan.vb` | 7 | [x] Selesai | Master lapangan CRUD logic & search |
| 13 | `SIPELA/Forms/frmMasterLapangan.Designer.vb` | 7 | [x] Selesai | Master lapangan UI designer |
| 14 | `SIPELA/Forms/frmMasterUsers.vb` | 8 | [x] Selesai | Master users CRUD logic, ComboBox role, & search |
| 15 | `SIPELA/Forms/frmMasterUsers.Designer.vb` | 8 | [x] Selesai | Master users UI designer |
| 16 | `SIPELA/My Project/Application.Designer.vb` | 5 | [x] Selesai | Startup form diarahkan ke `frmLogin` |
| 17 | `Database/migration_jenis_lantai.sql` | 2 | [x] Selesai | Skrip migrasi tabel master `jenis_lantai` |
| 18 | `SIPELA/Modules/ModUIHelper.vb` | 4 | [x] Selesai | Helper style tombol (icon 16×16, alignment) |
| 19 | `SIPELA/Resources/Icons/` | 4 | [x] Selesai | Icon PNG 16×16 px (insert, update, delete, clear, deactivate) |
| 20 | `SIPELA/Forms/frmPemesanan.vb` | 9 | [x] Selesai | Form transaksi Master-Detail logic, multi-slot & anti double-booking |
| 21 | `SIPELA/Forms/frmPemesanan.Designer.vb` | 9 | [x] Selesai | Form transaksi Master-Detail UI designer (2 tab: Input & Riwayat) |
| 22 | `SIPELA/Forms/frmLaporan.vb` | 10 | [x] Selesai | Form laporan relasional, agregasi, export CSV/Excel, & cetak PDF/Struk |
| 23 | `SIPELA/Forms/frmLaporan.Designer.vb` | 10 | [x] Selesai | Form laporan UI designer (2 tab: Transaksi & Ringkasan Bulanan) |
| 24 | `SIPELA/Forms/frmLaporan.resx` | 10 | [x] Selesai | Resource file untuk `frmLaporan` (Visual Studio Designer support) |

---

## Fase 12: Revisi Checklist Week 15 & Target Video Week 14 (Paralel 3 Worker)

**Tujuan**: Menutup seluruh gap hasil audit terhadap `Week 15 Final Project Checklist - English.pdf`, memverifikasi scenario uji wajib, mencatat penggantian Crystal Report → `PrintDocument` (.NET 10), dan menyiapkan materi Video Week 14 + Answer Format.

### Catatan Arsitektur & Checklist
- **D3 (Crystal Report → `PrintDocument`)**: Proyek menargetkan `.NET 10.0` (`net10.0-windows`) yang tidak didukung native Crystal Reports. Pelaporan, Struk/Invoice, dan Save-to-PDF diimplementasikan via `System.Drawing.Printing.PrintDocument` + `PrintPreviewDialog` (`frmLaporan.vb`) + ekspor UTF-8 BOM CSV. Wajib dicatat eksplisit di `README.md` & `.ai/*` agar tidak terlupa saat demo/review dosen.
- **A2 (`ModKoneksi.vb`)**: Tetap menggunakan `ModKoneksi.BukaKoneksi()` sesuai standar proyek sejak Week 10 (tanpa alias/wrapper tambahan yang tidak perlu).
- **D1 (`frmPemesanan` di Dashboard)**: Terhubung penuh melalui sidebar `btnNavPemesanan` (`BukaDialog(Of frmPemesanan)`) dengan auto-refresh KPI & chart setelah dialog ditutup.

### ## Worker 1 (`wE:p2`) — Auth, Logout, & RBAC Guard
**Scope Kepemilikan File**: `SIPELA/Forms/frmLogin.vb`, `SIPELA/Forms/frmMasterUsers.vb`

| # | Task | Detail | Status | DoD (Definition of Done) |
|---|---|---|---|---|
| 12.1 | Clear seluruh field saat Logout (**B4**) | Di `frmLogin.vb` (`MenuUtama_FormClosed` & `frmLogin_Load`, bisa via `ResetFormLogin()`), pastikan `chkShowPass.Checked = False`, `txtPassword.UseSystemPasswordChar = True` (eksplisit), `txtUsername.Clear()`, `txtPassword.Clear()`, `lblStatus.Text = String.Empty`, lalu `txtUsername.Focus()` setelah `Me.Show()`. | [x] Selesai | Setelah logout dari `frmMenuUtama`, `txtUsername`, `txtPassword`, `lblStatus` kosong, `chkShowPass` unchecked, dan `UseSystemPasswordChar = True`; fokus di `txtUsername`. Lolos `cmd.exe /c dotnet build SIPELA\SIPELA.vbproj` 0 error/0 warning. |
| 12.2 | RBAC Guard di `frmMasterUsers` (**B3**) | Di `frmMasterUsers.vb` (`frmMasterUsers_Load`, awal blok `Try` sebelum `KonfigurasiTampilan()`/`MuatDataUsers()`), tambahkan validasi `If Not ModSesi.IsLoggedIn OrElse Not ModSesi.IsOwner Then` (tampilkan peringatan + `Me.Close()` + `Return`), konsisten dengan `frmMasterLapangan.vb` dan `frmLaporan.vb`. | [x] Selesai | Non-Owner / belum login tidak dapat membuka `frmMasterUsers` dan tidak mengeksekusi query `MuatDataUsers()`. Lolos `cmd.exe /c dotnet build SIPELA\SIPELA.vbproj` 0 error/0 warning. |

### ## Worker 2 (`wE:p3`) — Transaksi Slot Sync & Validasi Input
**Scope Kepemilikan File**: `SIPELA/Forms/frmPemesanan.vb`

| # | Task | Detail | Status | DoD (Definition of Done) |
|---|---|---|---|---|
| 12.3 | Fix pelepasan slot saat pembatalan & null-safe detail (**C4**) | 1) Di `frmPemesanan.vb` (`btnBatalkanBooking_Click`), ubah `UPDATE detail_pemesanan SET aktif = FALSE` menjadi `UPDATE detail_pemesanan SET aktif = NULL`.<br>2) Di `frmPemesanan.vb:736` (`btnLihatDetail_Click`), perbaiki `Convert.ToBoolean(reader("aktif"))` menjadi null-safe `If(IsDBNull(reader("aktif")) OrElse Not Convert.ToBoolean(reader("aktif")), "Dibatalkan", "Aktif")` agar membuka detail booking batal tidak crash. | [x] Selesai | Slot batal menjadi `aktif = NULL` (bebas dipesan ulang & dibatalkan berulang tanpa bentrok `uq_slot_aktif`); klik `btnLihatDetail` pada booking yang sudah dibatalkan tidak melempar `InvalidCastException`. Lolos `cmd.exe /c dotnet build SIPELA\SIPELA.vbproj` 0 error/0 warning. |
| 12.4 | Validasi `txtNoTelepon` & slot tanggal/jam (**E1**) | 1) Di `btnSaveOrder_Click`, validasi `txtNoTelepon` dengan pola `^\+?[0-9]{8,14}$` (maks 15 karakter sesuai `VARCHAR(15)`/`MaxLength=15`).<br>2) Di `btnAddSlot_Click`, tambah guard ringan `dtpTanggalMain.Value.Date < DateTime.Today` dan `cboJamMulai.SelectedValue Is Nothing`. | [x] Selesai | Input non-digit/panjang salah pada `txtNoTelepon`, tanggal lampau, atau jam kosong ditolak via `ModErrorHandler.TampilkanPeringatan` sebelum transaksi DB. Lolos `cmd.exe /c dotnet build SIPELA\SIPELA.vbproj` 0 error/0 warning. |

### ## Worker 3 (`wE:p4`) — Dashboard KPI & Audit Laporan/Validasi
**Scope Kepemilikan File**: `SIPELA/Forms/frmMenuUtama.vb`, `SIPELA/Forms/frmLaporan.vb`

| # | Task | Detail | Status | DoD (Definition of Done) |
|---|---|---|---|---|
| 12.5 | Pengecualian `Kedaluwarsa` pada KPI Dashboard (**D2**) | 1) Di `frmMenuUtama.vb` (`MuatKpiHariIni`), ubah query `lblTotalTrx` menjadi `WHERE DATE(waktu_dibuat) = CURDATE() AND status_pemesanan <> 'Kedaluwarsa'`.<br>2) `lblTotalRevenue` tetap menghitung total arus kas masuk `pembayaran` hari ini (beri komentar singkat).<br>3) Di `MuatGrafikTopLapangan`, amankan `Finally` agar hanya set `Titles("JudulChart").Text` jika title tersedia. | [x] Selesai | Order berstatus `Kedaluwarsa` tidak dihitung di `Total Pemesanan Hari Ini`; exception grafik tidak tertutup error `Finally`. Lolos `cmd.exe /c dotnet build SIPELA\SIPELA.vbproj` 0 error/0 warning. |
| 12.6 | Perbaikan ringan & krusial `frmLaporan.vb` (**D3, E1**) | Terapkan hanya perbaikan krusial & ringan (tanpa over-engineering):<br>1) `btnCetakStruk_Click`: cek `_detailStruk.Rows.Count = 0` sebelum preview.<br>2) `CetakHalamanStrukBooking`: tampilkan `"Dibatalkan"` untuk Sisa Tagihan jika status `"Kedaluwarsa"` (bukan `"Rp 0"`).<br>3) Bungkus `StringFormat` dengan `Using` di method cetak agar tidak leak GDI.<br>4) `MuatLaporanTransaksi`: saat `dtpDari > dtpSampai`, reset tabel/tombol cetak-export agar tidak menyisakan data lama. | [x] Selesai | Seluruh 4 perbaikan ringan di `frmLaporan.vb` selesai tanpa ubah alur utama; lolos `cmd.exe /c dotnet build SIPELA\SIPELA.vbproj` 0 error/0 warning. |

### ## Planner (`wE:p1`) — Integrasi, Verifikasi, Cleanup Diff, & Dokumentasi Week 14/15
**Scope Kepemilikan File**: `.ai/*`, `README.md`, `LESSONS.md`, Git worktree & merge lokal

| # | Task | Detail | Status | DoD (Definition of Done) |
|---|---|---|---|---|
| 12.7 | Pre-Execution Critique & Worktree Setup | Kirim draft Fase 12 ke `wE:p2`–`wE:p4`, kumpulkan critique, review bersama user, lalu buat 3 Git worktree terisolasi untuk eksekusi. | [x] Selesai | Critique selesai direview & disetujui user; 3 worktree aktif bersih. |
| 12.8 | Integrasi, Build Verification, & Cleanup Line-Ending Diff | Merge lokal 3 branch worker ke target branch, jalankan `cmd.exe /c dotnet build SIPELA\SIPELA.vbproj` (0 error, 0 warning), rapikan diff CRLF/LF yang tidak bermakna sesuai arahan user, dan hapus worktree sementara. | [x] Selesai | `dotnet build` sukses 0 error/0 warning; `git status` bersih dari noise CRLF; tidak ada commit/push otomatis. |
| 12.9 | Update `README.md` & `.ai/*` (Notes + Video Week 14 + Answer Format) | Perbarui `README.md`:<br>1) Catat **Notes Penting**: `PrintDocument` + `PrintPreviewDialog` sebagai pengganti Crystal Report di `.NET 10`.<br>2) Update panduan & skrip **Video Demonstrasi Week 14** (kelompok on-cam, **Dhiar, Helder, Yiska in English**) mencakup **Answer Format**:<br>   - `[x] Crystal Report` *(via `PrintDocument` / `PrintPreviewDialog` .NET 10)*<br>   - `[x] Link full Master-Detail Transaction form into Dashboard`<br>   - `[x] Form Validation`<br>3) Update `.ai/PRD.md`, `.ai/TRD.md`, `.ai/APP-FLOW.md`, `.ai/DESIGN.md` agar konsisten, dan centang item `[x]` di `.ai/IMPLEMENTATION-PLAN.md` setelah DoD terverifikasi. | [x] Selesai | Seluruh dokumentasi sinkron dengan codebase final & checklist Week 15; seluruh task Fase 12 tercentang `[x]`. |
