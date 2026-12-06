# LESSONS.md — Catatan Teknis, WSL/Windows Quirks, & Koordinasi Agen

Dokumen ini mencatat akar masalah dan aturan pencegahan agar agen berikutnya tidak mengulangi kesalahan yang sama.

---

## 1. WSL + Windows `dotnet build` Path & Quoting Quirk
- **Masalah**: Menjalankan `cmd.exe /c "dotnet build \"D:\\...\\SIPELA.vbproj\""` dari WSL memicu `MSBUILD : error MSB1008: Only one project can be specified` karena spasi pada path (`Kuliah UPNVJT\Semester 3\...`) terpecah oleh lapisan quoting `bash` + `cmd.exe`.
- **Masalah terkait**: Menulis `SIPELA\SIPELA.vbproj` tanpa escape di `bash` menghilangkan backslash (`SIPELASIPELA.vbproj` -> `MSB1009`).
- **Pencegahan**: Set `workdir` (atau `cd`) langsung ke root repo/worktree lalu jalankan `cmd.exe /c dotnet build SIPELA/SIPELA.vbproj --nologo -v q` menggunakan *forward slash*.

## 2. Line Endings (CRLF vs LF) antara Windows & WSL Git
- **Masalah**: Indeks Git (`HEAD`) menyimpan seluruh file teks sebagai `LF` (`i/lf`), tetapi editor/Visual Studio di Windows kadang menyimpan ulang file sebagai `CRLF` (`w/crlf`), menghasilkan 24 file berstatus *modified* di `git status` meski `git diff --ignore-all-space` kosong.
- **Pencegahan**: Selalu cek `git diff --ignore-all-space --stat` sebelum merencanakan merge/revisi; bersihkan noise pure-CRLF dengan `git checkout -- <file>` hanya setelah memverifikasi `--ignore-all-space` kosong.

## 3. MCP `pdfcraft` Sandbox Path di Windows
- **Masalah**: `pdfcraft` menolak path `/mnt/d/...` maupun `D:\...` dengan pesan `outside the allowed directory \\?\C:\Users\maman`.
- **Pencegahan**: Jika perlu membaca PDF dari direktori kerja `D:\` via `pdfcraft`, salin sementara ke `%LOCALAPPDATA%\Temp` (`/mnt/c/Users/<user>/AppData/Local/Temp/`), ekstrak dengan `pdfcraft`, lalu hapus file sementara tersebut.

## 4. WinForms Lifecycle & Null-Safety Bug yang Ditemukan saat Audit Week 15
- **`frmLogin_Load` tidak re-fire saat Logout**: `frmLogin` menggunakan pola `Me.Hide()` -> `Me.Show()` di `MenuUtama_FormClosed`. Mengandalkan `frmLogin_Load` atau `CheckedChanged` untuk mereset field tidak cukup — reset (`txtUsername`, `txtPassword`, `lblStatus`, `chkShowPass`, dan `txtPassword.UseSystemPasswordChar = True` secara eksplisit) harus dijalankan di `MenuUtama_FormClosed` (dibagikan lewat `ResetFormLogin()`).
- **Pembatalan slot `aktif = NULL` vs `Convert.ToBoolean(DBNull)`**: Constraint `UNIQUE (id_lapangan, tanggal_main, jam_mulai, aktif)` hanya mengizinkan pembatalan berulang untuk slot yang sama jika `aktif` diset `NULL` (bukan `FALSE`). Saat `aktif = NULL`, setiap pembacaan `reader("aktif")` di VB.NET (seperti `frmPemesanan.vb:756`) wajib memakai `IsDBNull(reader("aktif"))` sebelum `Convert.ToBoolean()`.

## 5. Multi-Agent Coordination (`ORCHESTRATION.md` + `herdr`)
- **Herdr alternate-screen output**: `herdr agent read` pada TUI OpenCode dapat memotong output panjang atau gagal (`agent_not_idle`) saat worker masih berpikir. Gunakan `herdr agent wait` sebelum `read`, dan gunakan fallback penulisan ringkasan ke `/tmp/opencode/*.md` hanya jika output read terpotong.
- **Worktree isolation**: Hindari menyunting `.ai/STATUS.md` dari dalam branch worker jika ingin merge tanpa konflik; kumpulkan laporan di `/tmp/opencode/` atau output sesi lalu Planner yang menggabungkan pembaruan ke `.ai/STATUS.md` dan `.ai/IMPLEMENTATION-PLAN.md`.
- **Test tool vs WinForms**: `ORCHESTRATION.md` menyebut Playwright/Brave DevTools secara umum untuk aplikasi web; untuk proyek desktop WinForms (`.NET 10`), verifikasi menggunakan `cmd.exe /c dotnet build` + skenario uji manual UI pada aplikasi Windows Forms.
