# SIPELA — Sistem Informasi Pemesanan Lapangan Arung Futsal

> **Tugas Kelompok (Group Assignment) — Week 14–15: Final Project Integration, Validation, & Progress Review**  
> **Mata Kuliah**: Pemrograman Desktop (Semester 3)  
> **Dosen Pengampu**: Tri Luhur Indayanti Sugata, S.ST, M.IM.  
> **Program Studi**: Sistem Informasi / Informatika, UPN "Veteran" Jawa Timur  

---

## 👥 Anggota Kelompok
1. **Dhiaurrahman Rabbani Harianto** (NPM: 25082010042)
2. **Helder Abel Freitas** (NPM: 25082010277)
3. **Ifaliantsoa Shearia Yiska F.** (NPM: 25082010278)

---

## 📌 Ringkasan Proyek & Status Pemenuhan (Week 10–15)

**SIPELA** (Sistem Informasi Pemesanan Lapangan Arung Futsal) adalah aplikasi desktop berbasis **VB.NET Windows Forms (.NET 10)** dan **MySQL** untuk mengelola master data, pemesanan multi-slot, pembayaran DP/pelunasan, pelaporan bisnis, serta dashboard analitik Arung Futsal (jam operasional 08.00–00.00).

> [!NOTE]
> **Catatan Penting — Pengganti Crystal Report pada `.NET 10`**:  
> Aplikasi menargetkan **.NET 10.0 (`net10.0-windows`)**, sedangkan *Crystal Reports* hanya mendukung `.NET Framework 4.x` dan tidak berjalan secara native di `.NET 10`. Sesuai kesepakatan kelas/perkuliahan, seluruh pelaporan periodik, cetak struk/invoice, dan *Save to PDF* diimplementasikan melalui **`System.Drawing.Printing.PrintDocument` + `PrintPreviewDialog`** (`frmLaporan.vb`, mendukung *Microsoft Print to PDF*) beserta ekspor **UTF-8 BOM CSV**.

### ✅ Answer Format — Week 14 Completion Target

```markdown
- [x] Crystal Report *(diimplementasikan via PrintDocument + PrintPreviewDialog / Save to PDF + CSV Export di .NET 10)*
- [x] Link full Master-Detail Transaction form into Dashboard *(frmPemesanan terhubung penuh dari sidebar frmMenuUtama + auto-refresh KPI & chart)*
- [x] Form Validation *(validasi field wajib, format telepon, tanggal/jam slot, tarif > 0, anti double-booking, rentang tanggal laporan, & RBAC guard)*
```

### 📋 Ringkasan Pemenuhan Checklist Week 15

| Area Checklist Week 15 | Implementasi pada SIPELA | Lokasi Berkas |
|:---|:---|:---|
| **A. System Architecture & DB Security** | Skema relasional MySQL (`users`, `jenis_lantai`, `lapangan`, `pemesanan`, `detail_pemesanan`, `pembayaran`, `penomoran`), koneksi terpusat `ModKoneksi.BukaKoneksi()`, dan 100% *Parameterized Queries* (`@param`). | `Database/arung_futsal.sql`, `ModKoneksi.vb`, seluruh form |
| **B. Auth & RBAC (`Owner` vs `Admin`)** | Startup di `frmLogin`, SHA-256 terpusat (`ModSecurity.HashSHA256`), brute-force lock 5×/15 menit, `ApplyRoleAccess()` (`Owner`: semua menu; `Admin`: Dashboard & `frmPemesanan`), guard `ModSesi.IsOwner` di seluruh form khusus Owner (`frmMasterLapangan`, `frmMasterUsers`, `frmLaporan`), serta `ResetFormLogin()` yang membersihkan `txtUsername`, `txtPassword`, dan `chkShowPass` saat Logout. | `ModSecurity.vb`, `ModSesi.vb`, `frmLogin.vb`, `frmMenuUtama.vb`, `frmMasterUsers.vb`, `frmMasterLapangan.vb`, `frmLaporan.vb` |
| **C. Master Data & Master-Detail Sync** | Full CRUD + live refresh DataGridView di `frmMasterLapangan` & `frmMasterUsers`, auto-number atomik `BKG-YYYYMMDD-XXXX` / `PAY-YYYYMMDD-XXXX`, transaksi atomik multi-slot via `MySqlTransaction`, serta pembebasan slot pembatalan `aktif = NULL` (konsisten dengan `UNIQUE uq_slot_aktif` & null-safe detail viewer). | `ModAutoNumber.vb`, `frmMasterLapangan.vb`, `frmMasterUsers.vb`, `frmPemesanan.vb` |
| **D. Dashboard & Reporting** | Flat-UI Dashboard `frmMenuUtama` (Sidebar `#1B365D`, Header, Workspace `#F5F7FA`), 2 Live KPI hari ini (`lblTotalTrx` mengecualikan `Kedaluwarsa`; `lblTotalRevenue` arus kas pembayaran), Column Chart **Top 5 Lapangan Terlaris** (`WinForms.DataVisualization`), auto-refresh setelah dialog ditutup, serta `frmLaporan` (`PrintDocument` 3 mode + CSV UTF-8 BOM). | `frmMenuUtama.vb`, `frmLaporan.vb` |
| **E. Input Validation & Error Handling** | Validasi input kosong, format telepon (`^\+?[0-9]{8,14}$`), tanggal main `>= Today`, jam terpilih, tarif `> 0`, anti double-booking (keranjang + DB), validasi rentang tanggal laporan (`dtpDari <= dtpSampai` + reset state saat invalid), serta `Try...Catch` + `ModErrorHandler`. | `frmPemesanan.vb`, `frmLaporan.vb`, `frmMasterLapangan.vb`, `frmMasterUsers.vb`, `ModErrorHandler.vb` |

---

## 🛠️ Persyaratan Sistem & Tech Stack

| Komponen | Spesifikasi / Kebutuhan |
|:---|:---|
| **Sistem Operasi** | Windows 10 / Windows 11 |
| **Framework** | .NET 10.0 Windows Forms (`net10.0-windows`) |
| **Bahasa Pemrograman** | Visual Basic .NET (VB.NET — `Option Strict On`, `Option Explicit On`) |
| **Database Server** | MySQL Server 8.0+ / MariaDB (Port default `3306`) |
| **Database Driver** | `MySql.Data` (Connector/NET v26.10.0 via NuGet) |
| **Charting** | `WinForms.DataVisualization` (via NuGet v1.10.2) |
| **Reporting & Export** | `System.Drawing.Printing.PrintDocument` + `PrintPreviewDialog` *(pengganti Crystal Report di .NET 10)* + Native UTF-8 BOM CSV |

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
| Role | Username | Password | Hak Akses (RBAC) |
|:---|:---|:---|:---|
| **Owner** | `owner` | `owner123` | Akses Penuh: Dashboard (KPI & Chart), Master Lapangan, Master Users, Transaksi Pemesanan, **Laporan Pendapatan & Okupansi Bulanan**, dan Logout |
| **Admin** | `admin` | `admin123` | Akses Terbatas: Dashboard (KPI & Chart), Transaksi Pemesanan, dan Logout *(Master Lapangan, Master Users, & Laporan disembunyikan dan dijaga `ModSesi.IsOwner`)* |

---

## 📹 PANDUAN & SKRIP VIDEO DEMONSTRASI (TARGET WEEK 14 / CHECKLIST WEEK 15)

> [!IMPORTANT]
> Ketentuan video demonstrasi Week 14:
> - **Fokus materi**: Demo aplikasi terintegrasi memenuhi **Week 14 Completion Target** (*Crystal Report / `PrintDocument`*, *Link full Master-Detail Transaction form into Dashboard*, *Form Validation*) sekaligus 5 skenario uji **Checklist Week 15**.
> - **Durasi target**: Singkat & padat (~3,5 hingga 4 menit, maksimal 5 menit).
> - **Ketentuan kamera**: Seluruh anggota kelompok (**Dhiar, Helder, Yiska**) **wajib on-cam** (*Loom* / perekam layar sejenis).
> - **Penyampaian Yiska**: Dalam **Bahasa Inggris** (*English*) karena merupakan mahasiswa internasional.

---

### ⏱️ Timeline Pembagian Tugas Video

| No | Pembicara | Alokasi Waktu | Fokus Materi (Week 14 Target & Checklist Week 15) |
|:---:|:---|:---:|:---|
| **1** | **Dhiaurrahman Rabbani (Dhiar)** | `00:00 - 01:15`<br>*(1m 15s)* | Pembukaan, Startup `frmLogin` (SHA-256 + `chkShowPass`), uji **SQL Injection (`' OR '1'='1`)**, **Access Rights Switch** (`Admin` vs `Owner`) + **Logout Clear Fields**, serta uji **Form Validation** (Master Data duplikat/kosong). |
| **2** | **Helder Abel Freitas (Helder)** | `01:15 - 02:35`<br>*(1m 20s)* | Demo **Link full Master-Detail Transaction form into Dashboard**: buka `frmPemesanan` dari sidebar Dashboard, uji **Form Validation** (format telepon, tanggal lampau, & anti double-booking/slot conflict), simpan order multi-slot atomik, uji pembatalan slot (`aktif = NULL` + lihat detail), dan tutup form untuk **auto-refresh Live KPI & Chart**. |
| **3** | **Ifaliantsoa Shearia Yiska (Yiska)** | `02:35 - 03:50`<br>*(1m 15s)* | Demo **Crystal Report (`PrintDocument` / `PrintPreviewDialog` .NET 10)** & **Form Validation** di `frmLaporan` *(in English)*: validasi rentang tanggal, Laporan Transaksi, Struk/Invoice Booking, Ringkasan Bulanan & Okupansi, CSV Export, & Closing. |

```mermaid
flowchart LR
    subgraph G1["1. Dhiar (00:00 - 01:15)"]
        D1["Login SHA-256 & SQL Injection Test"] --> D2["RBAC Switch, Clean Logout, & Master Validation"]
    end

    subgraph G2["2. Helder (01:15 - 02:35)"]
        H1["Dashboard -> frmPemesanan & Slot Validation"] --> H2["Save Multi-Slot, Cancel Sync, & KPI Auto-Refresh"]
    end

    subgraph G3["3. Yiska (02:35 - 03:50)"]
        Y1["frmLaporan Validation & PrintDocument Preview"] --> Y2["Invoice, Monthly Occupancy, CSV, & Closing"]
    end

    G1 --> G2 --> G3
```

---

### 🎬 Skrip Percakapan Video (Ringkas & Padat)

#### BAGIAN 1: KEAMANAN LOGIN, RBAC SWITCH, CLEAN LOGOUT, & VALIDASI MASTER DATA
**Pembicara**: **Dhiaurrahman Rabbani Harianto (Dhiar)**  
**Durasi**: `00:00 - 01:15` (1 menit 15 detik)  
**Tampilan Layar**: On-cam Dhiar + Aplikasi dijalankan (F5 / `dotnet run`) → `frmLogin` (`' OR '1'='1`, login `admin`, logout, login `owner`) → `frmMasterLapangan` (uji input kosong/duplikat).

* **(00:00 - 00:30) [Pembukaan, SHA-256, & SQL Injection Test]**
  > *"Halo Bu Tri Luhur dan rekan-rekan. Kami dari Kelompok Internasional Pemrograman Desktop: saya Dhiaurrahman Rabbani, Helder Abel Freitas, dan Ifaliantsoa Shearia Yiska.*  
  > *Pada video Week 14 ini, kami mendemonstrasikan aplikasi **SIPELA** terintegrasi yang telah memenuhi target **Form Validation**, **Link Master-Detail ke Dashboard**, dan **Pelaporan `PrintDocument`**.*  
  > *Pertama saat aplikasi dijalankan, `frmLogin` tampil sebagai startup form dengan hash SHA-256 di `ModSecurity`. Ketika kami uji input SQL Injection `' OR '1'='1`, login langsung ditolak karena seluruh query memakai Parameterized Queries."*

* **(00:30 - 01:15) [RBAC Switch, Clean Logout, & Form Validation Master Data]**
  > *(Login `admin`/`admin123` -> tunjukkan menu terbatas -> Logout -> tunjukkan `txtUsername` & `txtPassword` bersih -> Login `owner`/`owner123` -> buka `frmMasterLapangan`, klik Simpan kosong/nama duplikat)*  
  > *"Saat login sebagai **Admin**, menu Master dan Laporan otomatis disembunyikan. Ketika kita **Logout**, sesi dihapus dan seluruh input `frmLogin`—termasuk username, password, dan checkbox—otomatis dibersihkan. Sekarang kita masuk sebagai **Owner**, seluruh modul tampil dan dijaga guard `ModSesi.IsOwner`. Di Master Lapangan, jika kita mencoba menyimpan field kosong, harga nol, atau nama lapangan duplikat, sistem menolaknya dengan pesan validasi. Selanjutnya demo Master-Detail & Dashboard akan dibawakan oleh Helder."*

---

#### BAGIAN 2: LINK MASTER-DETAIL KE DASHBOARD, VALIDASI TRANSAKSI, & LIVE KPI REFRESH
**Pembicara**: **Helder Abel Freitas (Helder)**  
**Durasi**: `01:15 - 02:35` (1 menit 20 detik)  
**Tampilan Layar**: On-cam Helder + Dashboard `frmMenuUtama` -> klik `Pemesanan` -> `frmPemesanan` (uji telepon invalid & bentrok slot, simpan booking baru multi-slot + DP, lihat detail/pembatalan slot) -> tutup `frmPemesanan` (KPI & Chart refresh).

* **(01:15 - 01:55) [Integrasi Dashboard → `frmPemesanan` & Form Validation]**
  > *(Dari Dashboard klik `Pemesanan`, tunjukkan kode otomatis `BKG-...`, coba nomor telepon huruf -> ditolak, lalu input nomor valid dan coba slot yang sudah terisi -> ditolak)*  
  > *"Terima kasih Dhiar. Saya Helder Abel Freitas. Dari menu sidebar Dashboard, Form Transaksi Master-Detail `frmPemesanan` sudah terhubung penuh.*  
  > *Pertama kami tunjukkan **Form Validation**: jika nomor telepon diisi huruf atau kurang dari 8 digit, sistem menolak penyimpanan sebelum menyentuh database. Dan saat kami memilih slot lapangan yang sudah terpesan aktif, validasi anti double-booking langsung memblokirnya dengan peringatan."*

* **(01:55 - 02:35) [Simpan Multi-Slot Atomik, Pembatalan Slot Sync, & Auto-Refresh Dashboard]**
  > *(Tambah slot tersedia -> centang DP Terbayar -> Simpan Order -> buka Tab Riwayat -> tunjukkan status / detail -> tutup `frmPemesanan` -> sorot KPI & Chart di Dashboard)*  
  > *"Sekarang kita simpan transaksi valid multi-slot beserta pencatatan DP otomatis (`PAY-...`) dalam satu `MySqlTransaction` atomik. Pada tab Riwayat, status transaksi, pelunasan, maupun pembatalan slot (`aktif = NULL` agar jadwal bebas kembali) dapat dipantau tanpa error. Begitu `frmPemesanan` ditutup, **Total Pemesanan Hari Ini** (yang mengecualikan status kedaluwarsa), **Total Pendapatan Hari Ini**, dan grafik **Top 5 Lapangan Terlaris** langsung ter-refresh otomatis. Selanjutnya demo pelaporan akan dibawakan oleh Yiska in English."*

---

#### BAGIAN 3: PELAPORAN (`PrintDocument` / CRYSTAL REPORT EQUIVALENT), VALIDASI FILTER, & CLOSING (ENGLISH)
**Speaker**: **Ifaliantsoa Shearia Yiska F. (Yiska)**  
**Duration**: `02:35 - 03:50` (1 minute 15 seconds)  
**On-Screen Display**: On-cam Yiska + `frmLaporan` (uji validasi `dtpDari > dtpSampai`, reset & tampilkan data, **Print Preview Laporan Transaksi**, **Print Preview Struk Booking**, Tab 2 **Ringkasan Bulanan & Okupansi**, Export CSV) + closing 3 anggota on-cam.

* **(02:35 - 03:20) [`frmLaporan` Validation, PrintDocument Preview (Crystal Report Replacement), & Monthly Summary]**
  > *(Open `Laporan` from Dashboard, set `dtpDari > dtpSampai` -> validation warning, click `Reset Filter`, click `Cetak / PDF Laporan` -> show PrintPreviewDialog, click `Cetak Struk Booking`, open Tab 2 `Ringkasan Bulanan`)*  
  > *"Thank you Helder. Hello everyone, I am Ifaliantsoa Shearia Yiska. Opening **Laporan** from the Dashboard, Owners first benefit from **Form Validation** on the date range—if the start date exceeds the end date, the form rejects the query and disables export to avoid stale data.*  
  > *Because our project runs on **.NET 10**, we implement the **Crystal Report** requirement using native `PrintDocument` and `PrintPreviewDialog` with Save-to-PDF support, plus UTF-8 BOM CSV export. Here we can preview the multi-page Transaction Report, print individual Booking Invoices showing payment history and remaining balance, and inspect the Monthly Revenue & Occupancy Summary in Tab 2."*

* **(03:20 - 03:50) [Final Checklist Summary & Closing]**
  > *(Show all 3 members on camera)*  
  > *"To summarize our Week 14 target: reporting (`PrintDocument`), full Master-Detail Dashboard integration (`frmPemesanan`), and end-to-end Form Validation are all tested and working cleanly.*  
  > *Thank you very much for watching!"*

---

## 📁 Struktur Berkas Proyek

```
SIPELA-Sistem-Informasi-Pemesanan-Arung-Futsal/
├── .ai/                                  # Dokumentasi Desain, Rencana, & Status
│   ├── APP-FLOW.md                       # Diagram alur aplikasi
│   ├── DESIGN.md                         # Spesifikasi detail UI & properti kontrol
│   ├── IMPLEMENTATION-PLAN.md            # Rencana implementasi Fase 1–12
│   ├── PRD.md                            # Product Requirements Document
│   ├── STATUS.md                         # Pelacakan eksekusi agen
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
├── LESSONS.md                            # Catatan teknis & pelajaran koordinasi
├── ORCHESTRATION.md                      # Aturan orkestrasi multi-agent Herdr
└── README.md                             # Dokumentasi proyek, notes, & skrip video demo
```
