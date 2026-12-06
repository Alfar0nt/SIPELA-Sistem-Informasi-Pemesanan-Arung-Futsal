# DESIGN — UI Design Specification

> **Versi**: 1.4 — Week 10–13 + Fase 12 (Checklist Week 15 & Target Video Week 14)  
> **Tanggal**: 6 Desember 2026  
> **Style**: Sederhana / Standard Windows Forms

---

## 1. Prinsip Desain

- **Sederhana dan fungsional** — prioritas pada keterbacaan dan kemudahan penggunaan
- **Konsisten** — semua form menggunakan layout dan gaya yang sama
- **Standard Windows Forms** — menggunakan kontrol bawaan tanpa custom styling berlebihan
- **Responsive labels** — label dan pesan error dalam Bahasa Indonesia

---

## 2. Palet Warna (Minimal)

| Elemen | Warna | Hex |
|--------|-------|-----|
| Form Background | Control (default) | `SystemColors.Control` |
| Panel Header | Dark Slate Blue | `#483D8B` |
| Header Text | White | `#FFFFFF` |
| Button Primary (Simpan) | Medium Sea Green | `#3CB371` |
| Button Edit (Ubah) | Steel Blue | `#4682B4` |
| Button Danger (Nonaktifkan) | Indian Red | `#CD5C5C` |
| Button Clear (Bersihkan) | Gray | `#808080` |
| Button Login | Dark Slate Blue | `#483D8B` |
| DataGridView Header | Dark Slate Blue | `#483D8B` |
| DataGridView Alternating Row | Lavender | `#E6E6FA` |

---

## 3. Form Specifications

### 3.1 `frmLogin`

```
┌─────────────────────────────────────┐
│         ██████████████████          │  ← Panel Header
│           SIPELA Login              │     Dark Slate Blue bg
│    Sistem Pemesanan Lapangan        │     White text
│         Arung Futsal                │
│         ██████████████████          │
│                                     │
│     Username: [________________]    │  ← TextBox txtUsername
│                                     │
│     Password: [________________]    │  ← TextBox txtPassword
│     [ ] Tampilkan Password          │  ← CheckBox chkShowPass
│              [    LOGIN    ]        │  ← Button btnLogin
│                                     │
│     Status: ____________________    │  ← Label lblStatus
│                                     │     (pesan error merah)
└─────────────────────────────────────┘
```

| Property | Value |
|----------|-------|
| Size | 400 × 350 |
| StartPosition | CenterScreen |
| FormBorderStyle | FixedDialog |
| MaximizeBox | False |
| MinimizeBox | False |
| AcceptButton | btnLogin |

### 3.2 `frmMenuUtama` (Flat-UI Main Dashboard — Week 13)

- **Layout 3 Region Docked** (`WindowState = Maximized`):
  - **`pnlSidebar`** (`Dock = Left`, `Width = 230`, `BackColor = #1B365D`): berisi `btnNavDashboard`, `btnNavMasterLapangan`, `btnNavMasterUsers`, `btnNavPemesanan`, `btnNavLaporan` (mengakses Tab 1 Transaksi & Tab 2 Ringkasan Bulanan/Okupansi), serta `btnLogout` (`Dock = Bottom`). Tombol placeholder (`btnPembayaran`, `btnJadwal`) dihapus.
  - **`pnlHeader`** (`Dock = Top`, `Height = 64`, `BackColor = White`): menampilkan `lblPageTitle` di kiri dan `lblUserInfo` (`User: {NamaLengkap} | Role: {Role}`) di kanan.
  - **`pnlWorkspace`** (`Dock = Fill`, `BackColor = #F5F7FA`):
    - 2 KPI Summary Cards: `pnlCardTrx` (`lblTotalTrx` — Total Pemesanan Hari Ini, mengecualikan status `Kedaluwarsa`) dan `pnlCardRev` (`lblTotalRevenue` — Total Pendapatan Hari Ini / arus kas masuk pembayaran).
    - `pnlChartBox` berisi `chrSalesTrend` (`WinForms.DataVisualization` Column Chart — Top 5 Lapangan Terlaris), dengan konfigurasi `ChartArea`/`Series`/`Title` di `KonfigurasiChart()` (runtime `frmMenuUtama.vb`) agar `Designer.vb` bebas `With...End With`.
- **RBAC**: `Owner` melihat semua menu (`Visible = True`); `Admin` hanya melihat `btnNavDashboard` & `btnNavPemesanan` (`btnNavMasterLapangan`, `btnNavMasterUsers`, `btnNavLaporan` -> `Visible = False`).

### 3.3 `frmMasterLapangan`

```
┌────────────────────────────────────────────────────────────────────┐
│ ┌────────────────────────────────────────────────────────────────┐ │
│ │  Master Data Lapangan                                         │ │ ← Panel Header
│ └────────────────────────────────────────────────────────────────┘ │
│                                                                    │
│  ┌─ Input ─────────────────────────────┐  ┌─ Data ──────────────┐ │
│  │                                     │  │                     │ │
│  │  ID:             [____] (read-only) │  │  ┌─ DataGridView ─┐ │ │
│  │                                     │  │  │ ID | Nama | ... │ │ │
│  │  Nama Lapangan:  [________________]│  │  │  1 | Lap A | ...│ │ │
│  │                                     │  │  │  2 | Lap B | ...│ │ │
│  │  Jenis Lantai:   [________________]│  │  │  3 | Lap C | ...│ │ │
│  │                                     │  │  │                 │ │ │
│  │  Harga per Jam:  [▲ 100,000     ▼] │  │  │                 │ │ │
│  │                                     │  │  │                 │ │ │
│  │  Status:         [✓ Aktif]         │  │  └─────────────────┘ │ │
│  │                                     │  │                     │ │
│  │  [Simpan] [Ubah] [Nonaktifkan]     │  │  Cari: [________]   │ │
│  │  [Bersihkan]                        │  │                     │ │
│  │                                     │  │                     │ │
│  └─────────────────────────────────────┘  └─────────────────────┘ │
│                                                                    │
│  [← Kembali ke Menu]                                              │
└────────────────────────────────────────────────────────────────────┘
```

| Property | Value |
|----------|-------|
| Size | 900 × 550 |
| StartPosition | CenterScreen |
| FormBorderStyle | FixedSingle |
| MaximizeBox | False |

#### Kontrol Detail

| Nama di Form | Toolbox | Properties Name | Keterangan |
|-------------|---------|-----------------|------------|
| ID (read-only) | TextBox | txtIdLapangan | ReadOnly = True |
| Nama Lapangan | TextBox | txtNamaLapangan | MaxLength = 50 |
| Jenis Lantai | ComboBox | cmbJenisLantai | DropDownList, Data dari tabel `jenis_lantai` |
| Harga per Jam | NumericUpDown | numHargaPerJam | Min=0, Max=MaxValue, ThousandsSeparator=True |
| Status Aktif | CheckBox | chkAktif | Checked = True (default) |
| Insert | Button | btnSimpan | BackColor = MediumSeaGreen, Icon 16×16 |
| Update | Button | btnUbah | BackColor = SteelBlue, Icon 16×16 |
| Nonaktifkan | Button | btnHapus | BackColor = DarkOrange, Icon 16×16 (Soft Delete) |
| Delete | Button | btnHapusPermanen | BackColor = Crimson, Icon 16×16 (Hard Delete) |
| Clear | Button | btnBersihkan | BackColor = Gray, Icon 16×16 |
| Daftar Lapangan | DataGridView | dgvLapangan | ReadOnly, FullRowSelect |
| Pencarian | TextBox | txtCari | — |
| Kembali | Button | btnKembali | — |

### 3.4 `frmMasterUsers`

```
┌────────────────────────────────────────────────────────────────────┐
│ ┌────────────────────────────────────────────────────────────────┐ │
│ │  Master Data Users                                            │ │ ← Panel Header
│ └────────────────────────────────────────────────────────────────┘ │
│                                                                    │
│  ┌─ Input ─────────────────────────────┐  ┌─ Data ──────────────┐ │
│  │                                     │  │                     │ │
│  │  ID:             [____] (read-only) │  │  ┌─ DataGridView ─┐ │ │
│  │                                     │  │  │ ID|User|Nama|..│ │ │
│  │  Username:       [________________]│  │  │  1|owner|Own..|.│ │ │
│  │                                     │  │  │  2|admin|Adm..|.│ │ │
│  │  Password:       [________________]│  │  │                 │ │ │
│  │  (kosongkan jika tidak diubah)      │  │  │                 │ │ │
│  │                                     │  │  │                 │ │ │
│  │  Nama Lengkap:   [________________]│  │  └─────────────────┘ │ │
│  │                                     │  │                     │ │
│  │  Role:           [▼ Admin/Owner  ]  │  │  Cari: [________]   │ │
│  │                                     │  │                     │ │
│  │  [Simpan] [Ubah] [Nonaktifkan]     │  │                     │ │
│  │  [Bersihkan]                        │  │                     │ │
│  │                                     │  │                     │ │
│  └─────────────────────────────────────┘  └─────────────────────┘ │
│                                                                    │
│  [← Kembali ke Menu]                                              │
└────────────────────────────────────────────────────────────────────┘
```

| Property | Value |
|----------|-------|
| Size | 900 × 550 |
| StartPosition | CenterScreen |
| FormBorderStyle | FixedSingle |
| MaximizeBox | False |

#### Kontrol Detail

| Nama di Form | Toolbox | Properties Name | Keterangan |
|-------------|---------|-----------------|------------|
| ID (read-only) | TextBox | txtIdUser | ReadOnly = True |
| Username | TextBox | txtUsername | MaxLength = 50 |
| Password | TextBox | txtPassword | PasswordChar = "*", MaxLength = 50 |
| Hint password | Label | lblPasswordHint | ForeColor = Gray, kecil |
| Nama Lengkap | TextBox | txtNamaLengkap | MaxLength = 100 |
| Role | ComboBox | cmbRole | DropDownList, Items: Admin, Owner |
| Insert | Button | btnSimpan | BackColor = MediumSeaGreen, Icon 16×16 |
| Update | Button | btnUbah | BackColor = SteelBlue, Icon 16×16 |
| Nonaktifkan | Button | btnHapus | BackColor = DarkOrange, Icon 16×16 (Soft Delete) |
| Delete | Button | btnHapusPermanen | BackColor = Crimson, Icon 16×16 (Hard Delete) |
| Clear | Button | btnBersihkan | BackColor = Gray, Icon 16×16 |
| Daftar Users | DataGridView | dgvUsers | ReadOnly, FullRowSelect |
| Pencarian | TextBox | txtCari | — |
| Kembali | Button | btnKembali | — |

### 3.4 `frmPemesanan` (Form Transaksi Master-Detail Week 11)

| Property | Value |
|----------|-------|
| Size | 984 × 661 |
| StartPosition | CenterParent |
| FormBorderStyle | Sizable / CenterParent |
| MaximizeBox | True |

#### Kontrol Detail Tab 1 — Input Pemesanan Baru (Create: Master-Detail)
| Nama di Form | Toolbox | Properties Name | Keterangan |
|-------------|---------|-----------------|------------|
| Kode Booking | TextBox | `txtKodeBooking` | ReadOnly = True, auto-generated format `BKG-YYYYMMDD-XXXX` |
| Tanggal Pesan | DateTimePicker | `dtpTanggalPesan` | Enabled = False (Current Date) |
| Kasir Penanggung Jawab | ComboBox | `cboKasir` | DropDownList, data master dari tabel `users` (`id_user`, `nama_lengkap`), default user aktif |
| Nama Pemesan | TextBox | `txtNamaPemesan` | MaxLength = 100, Wajib diisi |
| No. Telepon / WhatsApp | TextBox | `txtNoTelepon` | MaxLength = 15, Wajib diisi |
| Catatan Tambahan | TextBox | `txtCatatan` | Multiline = True, MaxLength = 255 |
| Opsi DP Terbayar | CheckBox | `chkDpTerbayar` | Checked = True, langsung catat transaksi DP di `pembayaran` |
| Metode Bayar DP | ComboBox | `cboMetodeBayar` | DropDownList (Tunai, QRIS, Transfer) |
| Pilih Lapangan | ComboBox | `cboLapangan` | DropDownList, data master dari tabel `lapangan` (`is_active = TRUE`) |
| Tanggal Main | DateTimePicker | `dtpTanggalMain` | Format Short, MinDate = Today |
| Jam Main Operasional | ComboBox | `cboJamMulai` | DropDownList (08:00 - 09:00 s.d. 23:00 - 00:00) |
| Tarif / Jam | TextBox | `txtTarif` | ReadOnly = True, format Rupiah N0 |
| Subtotal | TextBox | `txtSubtotal` | ReadOnly = True, format Rupiah N0 |
| Tambah Slot | Button | `btnAddSlot` | Icon 16x16 px `insert.png`, validasi anti double-booking keranjang & database |
| Clear Slot | Button | `btnClearSlot` | Icon 16x16 px `clear.png`, reset input slot |
| Grid Detail Slot (Keranjang) | DataGridView | `dgvDetail` | Menampilkan multi-slot dipesan + kolom button Hapus per baris |
| Grand Total | Label | `lblGrandTotal` | Akumulasi total sewa semua slot secara realtime |
| Estimasi DP (30%) | Label | `lblEstimasiDP` | Perhitungan otomatis 30% dari Grand Total |
| Order Baru | Button | `btnNewOrder` | Icon 16x16 px `clear.png`, reset seluruh form |
| Simpan Order | Button | `btnSaveOrder` | Icon 16x16 px `insert.png`, simpan atomik via `MySqlTransaction` |

#### Kontrol Detail Tab 2 — Daftar & Riwayat Pemesanan (Read, Update, Delete)
| Nama di Form | Toolbox | Properties Name | Keterangan |
|-------------|---------|-----------------|------------|
| Cari Booking | TextBox | `txtCariBooking` | Filter realtime: kode booking, nama pemesan, no telp, kasir |
| Filter Status | ComboBox | `cboFilterStatus` | DropDownList: Semua Status, Menunggu DP, DP Terbayar, Lunas, Kedaluwarsa |
| Cari | Button | `btnCari` | Trigger filter |
| Grid Riwayat Pemesanan | DataGridView | `dgvRiwayat` | ReadOnly = True, FullRowSelect, formatted currency & date |
| Segarkan Data | Button | `btnRefresh` | Icon 16x16 px `clear.png` |
| Lihat Detail Slot | Button | `btnLihatDetail` | Icon 16x16 px `update.png`, rincian dialog slot terpilih |
| Ubah Status / Pelunasan | Button | `btnUbahStatus` | Icon 16x16 px `update.png`, transisi status & pembayaran pelunasan |
| Batalkan / Hapus Booking | Button | `btnBatalkanBooking` | Icon 16x16 px `delete.png`, soft cancel & pembebasan slot jadwal |

---

### 3.5 `frmLaporan` (Form Laporan Pendapatan, Transaksi, & Okupansi — Week 12, Khusus Owner)

| Property | Value |
|----------|-------|
| Size | 1060 × 680 |
| StartPosition | CenterParent |
| Hak Akses | Khusus **Owner** (`ModSesi.IsOwner`) |

#### Kontrol Detail Tab 1 — Laporan Transaksi & Pendapatan
| Nama di Form | Toolbox | Properties Name | Keterangan |
|-------------|---------|-----------------|------------|
| Filter Berdasarkan | ComboBox | `cboJenisTanggal` | DropDownList: Tanggal Main, Tanggal Pesan |
| Tanggal Awal | DateTimePicker | `dtpDari` | Format Short, validasi `dtpDari <= dtpSampai` |
| Tanggal Akhir | DateTimePicker | `dtpSampai` | Format Short |
| Filter Lapangan | ComboBox | `cboLapangan` | DropDownList dinamis dari tabel `lapangan` (+ Semua Lapangan) |
| Filter Status | ComboBox | `cboStatus` | DropDownList: Semua Status, Menunggu DP, DP Terbayar, Lunas, Kedaluwarsa |
| Pencarian | TextBox | `txtCari` | Filter kode booking, nama pemesan, telepon, kasir |
| Tampilkan Data | Button | `btnTampilkan` | Jalankan query relasional & hitung agregasi |
| Reset Filter | Button | `btnResetFilter` | Kembalikan filter ke default bulan berjalan |
| 5 Kartu Ringkasan | Label | `lblTotalBooking`, `lblTotalSlot`, `lblGrandTotalSewa`, `lblTotalBayarMasuk`, `lblSisaBelumLunas` | Metrik agregasi bebas double-counting & null-safe |
| Grid Laporan Relasional | DataGridView | `dgvLaporan` | ReadOnly, FullRowSelect, format Rupiah N0 & tanggal |
| Export CSV / Excel | Button | `btnExportCsv` | Ekspor UTF-8 BOM CSV + metadata & ringkasan agregasi |
| Cetak / PDF Laporan | Button | `btnCetakLaporan` | PrintPreviewDialog Landscape multi-halaman (bisa Save as PDF) |
| Cetak Struk Booking | Button | `btnCetakStruk` | PrintPreviewDialog Portrait invoice dinamis per `kode_booking` |
| Kembali | Button | `btnTutup` | Tutup form |

#### Kontrol Detail Tab 2 — Ringkasan Bulanan & Okupansi
| Nama di Form | Toolbox | Properties Name | Keterangan |
|-------------|---------|-----------------|------------|
| Pilih Tahun | ComboBox | `cboTahun` | DropDownList: Semua Tahun + tahun dari data |
| Muat Ulang Ringkasan | Button | `btnRefreshBulanan` | Muat View `v_laporan_bulanan` (+ fallback query) |
| 4 Kartu Ringkasan Bulanan | Label | `lblBlnTotalPendapatan`, `lblBlnTotalTransaksi`, `lblBlnTotalSlot`, `lblBlnRataOkupansi` | Agregasi seluruh periode yang ditampilkan |
| Grid Bulanan & Okupansi | DataGridView | `dgvBulanan` | Periode, Total Pendapatan, Transaksi, Slot Terisi, Kapasitas, Okupansi (%) |
| Export CSV Bulanan | Button | `btnExportBulananCsv` | Ekspor ringkasan bulanan ke CSV Excel-ready |
| Cetak / PDF Ringkasan | Button | `btnCetakBulanan` | PrintPreviewDialog Portrait ringkasan bulanan & okupansi |

---

## 4. Aturan DataGridView (Semua Form)

| Property | Value |
|----------|-------|
| ReadOnly | True |
| AllowUserToAddRows | False |
| AllowUserToDeleteRows | False |
| MultiSelect | False |
| SelectionMode | FullRowSelect |
| AutoSizeColumnsMode | Fill |
| RowHeadersVisible | False |
| ColumnHeadersDefaultCellStyle.BackColor | DarkSlateBlue |
| ColumnHeadersDefaultCellStyle.ForeColor | White |
| ColumnHeadersDefaultCellStyle.Font | Bold |
| AlternatingRowsDefaultCellStyle.BackColor | Lavender |

---

## 5. Aturan Tombol

| State | Simpan | Ubah | Nonaktifkan | Bersihkan |
|-------|--------|------|-------------|-----------|
| Mode Tambah (default) | ✅ Enabled | ❌ Disabled | ❌ Disabled | ✅ Enabled |
| Mode Edit (row diklik) | ❌ Disabled | ✅ Enabled | ✅ Enabled | ✅ Enabled |

