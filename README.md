# SIPELA — Sistem Informasi Pemesanan Lapangan Arung Futsal

> **Tugas Kelompok (Group Assignment) — Week 13: SHA-256, RBAC, & Dashboard Integration**  
> **Mata Kuliah**: Pemrograman Desktop (Semester 3)  
> **Dosen Pengampu**: Tri Luhur Indayanti Sugata, S.ST, M.IM.  
> **Program Studi**: Sistem Informasi / Informatika, UPN "Veteran" Jawa Timur  

---

## 👥 Anggota Kelompok
1. **Dhiaurrahman Rabbani Harianto** (NPM: 25082010042)
2. **Helder Abel Freitas** (NPM: 25082010277)
3. **Ifaliantsoa Shearia Yiska F.** (NPM: 25082010278)

---

## 📌 Ringkasan Proyek & Pemenuhan Tugas Week 13

**SIPELA** (Sistem Informasi Pemesanan Lapangan Arung Futsal) adalah aplikasi desktop berbasis **VB.NET Windows Forms (.NET 10)** dan **MySQL** untuk mengelola master data, pemesanan multi-slot, pembayaran DP/pelunasan, pelaporan bisnis, serta dashboard analitik Arung Futsal (jam operasional 08.00–00.00).

Pada penugasan **Week 13 (SHA-256, RBAC, & Dashboard Integration)**, kelompok kami telah mengimplementasikan integrasi keamanan dan dashboard utama sesuai modul:

| Kriteria Modul Week 13 | Implementasi pada SIPELA | Lokasi Berkas |
|:---|:---|:---|
| **1. Sentralisasi SHA-256 & Login Upgrade** | Fungsi `HashSHA256()` dipusatkan di `ModSecurity.vb` (dipakai oleh `frmLogin` & `frmMasterUsers`), disertai CheckBox `chkShowPass` (*Tampilkan Password*) pada `frmLogin`. | `SIPELA/Modules/ModSecurity.vb`, `frmLogin.vb`, `frmMasterUsers.vb` |
| **2. Parameterized Queries & Audit Keamanan** | Seluruh perintah SQL (`SELECT`, `INSERT`, `UPDATE`, `DELETE`) menggunakan *Parameterized Queries* (`@param`) dan dibungkus `Try...Catch` agar tahan SQL Injection & tidak *crash*. | `frmLogin.vb`, `frmMasterLapangan.vb`, `frmPemesanan.vb`, `frmLaporan.vb` |
| **3. Role-Based Access Control (RBAC)** | `ApplyRoleAccess()` mengatur visibilitas menu sidebar: **Owner** mengakses semua modul (Dashboard, Master Lapangan, Master Users, Pemesanan, Laporan + Ringkasan Bulanan); **Admin** hanya Dashboard & Pemesanan. Guard `ModSesi.IsOwner` juga dipasang di form khusus Owner. | `frmMenuUtama.vb`, `frmMasterLapangan.vb`, `frmLaporan.vb` |
| **4. Flat-UI Main Dashboard & Live KPI** | `frmMenuUtama` di-upgrade ke Flat-UI (Sidebar `#1B365D`, Header Putih, Workspace `#F5F7FA`) dengan 2 kartu KPI hari ini (**Total Pemesanan Hari Ini** & **Total Pendapatan Hari Ini**). | `SIPELA/Forms/frmMenuUtama.vb` & `frmMenuUtama.Designer.vb` |
| **5. Column Chart & Integrasi Modul** | Grafik kolom **Top 5 Lapangan Terlaris** menggunakan NuGet `WinForms.DataVisualization` (`chrSalesTrend`), auto-refresh setelah menutup dialog form, serta akses langsung ke Master, Pemesanan, dan Laporan Bulanan (`frmLaporan`). | `SIPELA/SIPELA.vbproj`, `frmMenuUtama.vb` |

---

## 🛠️ Persyaratan Sistem & Tech Stack

| Komponen | Spesifikasi / Kebutuhan |
|:---|:---|
| **Sistem Operasi** | Windows 10 / Windows 11 |
| **Framework** | .NET 10.0 Windows Forms (`net10.0-windows`) |
| **Bahasa Pemrograman** | Visual Basic .NET (VB.NET) |
| **Database Server** | MySQL Server 8.0+ / MariaDB (Port default `3306`) |
| **Database Driver** | `MySql.Data` (Connector/NET v26.10.0 via NuGet) |
| **Charting** | `WinForms.DataVisualization` (via NuGet) |
| **Reporting & Export** | `System.Drawing.Printing.PrintDocument` + `PrintPreviewDialog` + Native UTF-8 BOM CSV |

---

## 🚀 Panduan Menjalankan Aplikasi

### 1. Persiapan Database MySQL
Pastikan service MySQL berjalan di `localhost:3306`, lalu import skrip database:
```bash
mysql -u root -p < "Database/arung_futsal.sql"
```

### 2. Kompilasi dan Jalankan
```powershell
dotnet build SIPELA\SIPELA.vbproj
dotnet run --project SIPELA\SIPELA.vbproj
```
Atau buka `SIPELA\SIPELA.slnx` di **Visual Studio** lalu tekan **F5**.

### 🔑 Akun Demo Pengujian
| Role | Username | Password | Hak Akses (RBAC Week 13) |
|:---|:---|:---|:---|
| **Owner** | `owner` | `owner123` | Akses Penuh: Dashboard (KPI & Chart), Master Lapangan, Master Users, Transaksi Pemesanan, **Laporan Pendapatan & Okupansi Bulanan**, dan Logout |
| **Admin** | `admin` | `admin123` | Akses Terbatas: Dashboard (KPI & Chart), Transaksi Pemesanan, dan Logout *(Master Lapangan, Master Users, & Laporan disembunyikan)* |

---

## 📹 PANDUAN & SKRIP VIDEO DEMONSTRASI (FOKUS WEEK 13)

> [!IMPORTANT]
> Ketentuan video demonstrasi Week 13:
> - **Fokus materi**: Implementasi **SHA-256 (`ModSecurity`), SQL Injection Defense, RBAC, dan Flat-UI Dashboard Integration** (serta akses Laporan Bulanan).
> - **Durasi target**: Singkat & padat (~3 hingga 3,5 menit, maksimal 5 menit).
> - **Ketentuan kamera**: Seluruh anggota kelompok (**Dhiar, Helder, Yiska**) **wajib on-cam**.
> - **Penyampaian Yiska**: Dalam **Bahasa Inggris** (*English*) karena merupakan mahasiswa internasional.

---

### ⏱️ Timeline Pembagian Tugas Video

| No | Pembicara | Alokasi Waktu | Fokus Materi (Week 13: Security, RBAC, & Dashboard) |
|:---:|:---|:---:|:---|
| **1** | **Dhiaurrahman Rabbani (Dhiar)** | `00:00 - 01:10`<br>*(1m 10s)* | Pembukaan, `ModSecurity.vb` (SHA-256), `chkShowPass` di `frmLogin`, serta uji *Invalid Password* & *SQL Injection Defense* (`' OR '1'='1`). |
| **2** | **Helder Abel Freitas (Helder)** | `01:10 - 02:20`<br>*(1m 10s)* | Demo **Flat-UI Dashboard & RBAC** (`frmMenuUtama`): perbandingan login **Admin** (hanya Dashboard & Pemesanan) vs **Owner** (semua menu tampil) & *Safe Logout*. |
| **3** | **Ifaliantsoa Shearia Yiska (Yiska)** | `02:20 - 03:30`<br>*(1m 10s)* | Demo **Live KPI Cards, Chart, & Monthly Report** *(in English)*: KPI hari ini, Column Chart Top 5 Lapangan, auto-refresh setelah transaksi, Laporan Bulanan (`frmLaporan`), & Closing. |

```mermaid
flowchart LR
    subgraph G1["1. Dhiar (00:00 - 01:10)"]
        D1["ModSecurity SHA-256 & Show Pass"] --> D2["Uji Invalid Login & SQL Injection"]
    end

    subgraph G2["2. Helder (01:10 - 02:20)"]
        H1["Flat-UI Dashboard & Sidebar"] --> H2["RBAC Admin vs Owner & Logout"]
    end

    subgraph G3["3. Yiska (02:20 - 03:30)"]
        Y1["KPI Cards & Top 5 Chart Refresh"] --> Y2["Monthly Report & Closing"]
    end

    G1 --> G2 --> G3
```

---

### 🎬 Skrip Percakapan Video (Ringkas & Padat)

#### BAGIAN 1: SENTRALISASI SHA-256, SHOW PASSWORD, & SQL INJECTION DEFENSE
**Pembicara**: **Dhiaurrahman Rabbani Harianto (Dhiar)**  
**Durasi**: `00:00 - 01:10` (1 menit 10 detik)  
**Tampilan Layar**: On-cam Dhiar + Kode `ModSecurity.vb` & `frmLogin.vb` + Demo Login (`chkShowPass`, salah password, `' OR '1'='1`).

* **(00:00 - 00:30) [Pembukaan & `ModSecurity.vb`]**
  > *"Halo Bu Tri Luhur dan rekan-rekan. Kami dari Kelompok Internasional Pemrograman Desktop: saya Dhiaurrahman Rabbani, Helder Abel Freitas, dan Ifaliantsoa Shearia Yiska.*  
  > *Pada video Week 13 ini, kami mendemonstrasikan integrasi keamanan **SHA-256**, **Parameterized Queries**, **RBAC**, dan **Flat-UI Main Dashboard** pada aplikasi **SIPELA**.*  
  > *Pertama, fungsi hashing SHA-256 kini dipusatkan di `ModSecurity.HashSHA256` dan digunakan oleh `frmLogin` serta `frmMasterUsers`."*

* **(00:30 - 01:10) [Demo `chkShowPass`, Invalid Login, & SQL Injection Defense]**
  > *(Demo centang `Tampilkan Password`, masukkan password salah, lalu masukkan `' OR '1'='1`)*  
  > *"Di form Login, kami menambahkan checkbox **Tampilkan Password** (`chkShowPass`). Jika password salah dimasukkan, sistem menolaknya dengan aman. Dan saat kita uji input SQL Injection `' OR '1'='1`, autentikasi tetap ditolak karena seluruh query memakai **Parameterized Queries** (`@user`). Selanjutnya, demo RBAC dan Dashboard akan dijelaskan oleh Helder."*

---

#### BAGIAN 2: FLAT-UI DASHBOARD & ROLE-BASED ACCESS CONTROL (RBAC)
**Pembicara**: **Helder Abel Freitas (Helder)**  
**Durasi**: `01:10 - 02:20` (1 menit 10 detik)  
**Tampilan Layar**: On-cam Helder + Login `admin` vs `owner` di `frmMenuUtama`.

* **(01:10 - 01:45) [Demo Login Admin (RBAC Terbatas)]**
  > *(Login sebagai `admin` / `admin123`)*  
  > *"Terima kasih Dhiar. Saya Helder Abel Freitas. Sekarang kita lihat tampilan baru **Flat-UI Dashboard** pada `frmMenuUtama` dengan Sidebar navigasi kiri, Header user aktif di atas, dan area KPI di tengah.*  
  > *Saat login sebagai **Admin**, header menampilkan `Role: Admin`. Sesuai aturan RBAC Week 13, tombol **Master Lapangan**, **Master Users**, dan **Laporan** otomatis disembunyikan (`Visible = False`), sehingga Admin hanya bisa mengakses **Dashboard** dan **Transaksi Pemesanan**."*

* **(01:45 - 02:20) [Demo Safe Logout & Login Owner (Akses Penuh)]**
  > *(Klik Logout -> Konfirmasi Ya -> Login sebagai `owner` / `owner123`)*  
  > *"Kita klik **Logout** yang akan membersihkan sesi dan kembali ke `frmLogin` tanpa menutup aplikasi. Sekarang kita login sebagai **Owner** — header berubah menjadi `Role: Owner`, dan seluruh menu sidebar (**Master Lapangan**, **Master Users**, **Pemesanan**, dan **Laporan**) langsung tampil lengkap. Selanjutnya, demo Live KPI, Grafik, dan Laporan Bulanan akan dibawakan oleh Yiska in English."*

---

#### BAGIAN 3: LIVE KPI, COLUMN CHART, MONTHLY REPORT, & CLOSING (ENGLISH SCRIPT)
**Speaker**: **Ifaliantsoa Shearia Yiska F. (Yiska)**  
**Duration**: `02:20 - 03:30` (1 minute 10 seconds)  
**On-Screen Display**: On-cam Yiska + Dashboard KPI & Chart + `frmPemesanan` (input order baru) + `frmLaporan` (Tab 2 Ringkasan Bulanan).

* **(02:20 - 03:05) [Live KPI Cards, Top 5 Chart, Auto-Refresh, & Monthly Report]**
  > *(Show KPI cards & `chrSalesTrend`, open `frmPemesanan` to create a booking, close it to show auto-refresh, then open `frmLaporan` Tab 2)*  
  > *"Thank you Helder. Hello everyone, I am Ifaliantsoa Shearia Yiska. On the Dashboard canvas, SIPELA displays two live KPI cards for today's activity—**Total Pemesanan Hari Ini** and **Total Pendapatan Hari Ini**—alongside a **Top 5 Lapangan Terlaris** column chart powered by `WinForms.DataVisualization`.*  
  > *When we record a new booking in **Pemesanan** and return to the Dashboard, both KPI cards and the bar chart refresh automatically.*  
  > *Additionally, Owners can open **Laporan** from the sidebar to view detailed transactions and the **Ringkasan Bulanan & Okupansi** tab."*

* **(03:05 - 03:30) [Week 13 Summary & Closing]**
  > *(Show all 3 members on camera)*  
  > *"To summarize Week 13, SIPELA now integrates centralized SHA-256 authentication, SQL Injection defense, strict Owner vs. Admin RBAC, and a live Flat-UI Dashboard with analytical charting.*  
  > *Thank you very much for watching!"*

---

## 📁 Struktur Berkas Proyek

```
SIPELA-Sistem-Informasi-Pemesanan-Arung-Futsal/
├── .ai/                                  # Dokumentasi Desain & Rencana (AI Workspace)
│   ├── APP-FLOW.md                       # Diagram alur aplikasi (Week 10–12)
│   ├── DESIGN.md                         # Spesifikasi detail UI & properti kontrol
│   ├── IMPLEMENTATION-PLAN.md            # Rencana implementasi 10 fase (Week 10–12)
│   ├── PRD.md                            # Product Requirements Document
│   └── TRD.md                            # Technical Requirements Document
├── Database/
│   ├── arung_futsal.sql                  # Skrip database MySQL lengkap (tabel, SP, views, seed)
│   └── migration_jenis_lantai.sql        # Skrip migrasi tabel master jenis_lantai
├── SIPELA/                               # Folder Solusi VB.NET Windows Forms
│   ├── SIPELA.slnx                       # File Solution Visual Studio
│   ├── SIPELA.vbproj                     # Project File (.NET 10 WinForms)
│   ├── ApplicationEvents.vb              # Event startup aplikasi
│   ├── Forms/                            # Form Antarmuka Pengguna (Designer-ready)
│   │   ├── frmLogin.{vb,Designer.vb,resx}
│   │   ├── frmMenuUtama.{vb,Designer.vb,resx}
│   │   ├── frmMasterLapangan.{vb,Designer.vb,resx}
│   │   ├── frmMasterUsers.{vb,Designer.vb,resx}
│   │   ├── frmPemesanan.{vb,Designer.vb,resx}
│   │   └── frmLaporan.{vb,Designer.vb,resx}
│   ├── Modules/                          # Modul Logika Bisnis & Koneksi
│   │   ├── ModAutoNumber.vb              # Penomoran otomatis atomik via SP & MySqlTransaction
│   │   ├── ModErrorHandler.vb            # Penanganan error & logger
│   │   ├── ModKoneksi.vb                 # Koneksi database MySQL reusable
│   │   ├── ModSecurity.vb                # Sentralisasi hash SHA-256 (HashSHA256)
│   │   ├── ModSesi.vb                    # State sesi & role pengguna aktif
│   │   └── ModUIHelper.vb                # Icon tombol 16×16 & perataan UI
│   ├── Resources/Icons/                  # Asset Icon 16×16 px untuk tombol CRUD
│   └── My Project/
│       ├── Application.Designer.vb       # Startup form (frmLogin)
│       └── Application.myapp
├── AGENTS.md                             # Pedoman aturan agen pengembang
└── README.md                             # Dokumentasi proyek & skrip video demo Week 13
```
