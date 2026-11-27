Option Strict On
Option Explicit On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Windows.Forms.DataVisualization.Charting
Imports MySql.Data.MySqlClient

Namespace Forms

    Partial Public Class frmMenuUtama
        Inherits System.Windows.Forms.Form

        Private _logoutDiproses As Boolean = False

        Private Sub frmMenuUtama_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            If Not ModSesi.IsLoggedIn Then
                ModErrorHandler.TampilkanPeringatan("Sesi tidak valid. Silakan login kembali.", "Akses Ditolak")
                Me.Close()
                Return
            End If

            lblUserInfo.Text = String.Format("User: {0} | Role: {1}", ModSesi.NamaLengkap, ModSesi.Role)
            lblPageTitle.Text = "Dashboard"
            ApplyRoleAccess()
            AturMenuAktif(btnNavDashboard)
            KonfigurasiChart()
            LoadDashboardMetrics()
        End Sub

        ''' <summary>
        ''' Inisialisasi ChartArea, Series, dan Title di runtime agar Designer.vb tetap bersih dari With...End With.
        ''' </summary>
        Private Sub KonfigurasiChart()
            chrSalesTrend.ChartAreas.Clear()
            chrSalesTrend.Series.Clear()
            chrSalesTrend.Titles.Clear()

            Dim area As New ChartArea("AreaUtama")
            area.BackColor = Color.White
            area.AxisX.Title = "Lapangan"
            area.AxisY.Title = "Jumlah Slot"
            area.AxisY.Minimum = 0.0R
            area.AxisX.MajorGrid.Enabled = False
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(232, 236, 241)
            area.AxisX.LabelStyle.Font = New Font("Segoe UI", 8.5!, FontStyle.Regular, GraphicsUnit.Point)
            area.AxisY.LabelStyle.Font = New Font("Segoe UI", 8.5!, FontStyle.Regular, GraphicsUnit.Point)
            area.AxisY.LabelStyle.Format = "N0"
            chrSalesTrend.ChartAreas.Add(area)

            Dim series As New Series("SeriesTopLapangan")
            series.ChartArea = "AreaUtama"
            series.ChartType = SeriesChartType.Column
            series.Color = Color.FromArgb(46, 134, 171)
            series.BorderWidth = 0
            series.IsValueShownAsLabel = True
            series.LabelFormat = "N0"
            series.Font = New Font("Segoe UI", 8.0!, FontStyle.Bold, GraphicsUnit.Point)
            chrSalesTrend.Series.Add(series)

            Dim judul As New Title("Top 5 Lapangan Terlaris")
            judul.Name = "JudulChart"
            judul.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold, GraphicsUnit.Point)
            judul.ForeColor = Color.FromArgb(27, 54, 93)
            chrSalesTrend.Titles.Add(judul)
        End Sub

        ''' <summary>
        ''' RBAC Week 13: Owner melihat semua menu; Admin hanya Dashboard + Pemesanan.
        ''' </summary>
        Private Sub ApplyRoleAccess()
            btnNavDashboard.Visible = True
            btnNavPemesanan.Visible = True
            btnLogout.Visible = True

            If ModSesi.IsOwner Then
                btnNavMasterLapangan.Visible = True
                btnNavMasterUsers.Visible = True
                btnNavLaporan.Visible = True
            Else
                btnNavMasterLapangan.Visible = False
                btnNavMasterUsers.Visible = False
                btnNavLaporan.Visible = False
            End If
        End Sub

        Private Sub AturMenuAktif(aktif As Button)
            For Each btn As Button In New Button() {
                btnNavDashboard,
                btnNavMasterLapangan,
                btnNavMasterUsers,
                btnNavPemesanan,
                btnNavLaporan
            }
                btn.BackColor = If(btn Is aktif,
                                   Color.FromArgb(39, 82, 137),
                                   Color.FromArgb(36, 74, 124))
            Next
        End Sub

        Private Sub TampilkanDashboard()
            lblPageTitle.Text = "Dashboard"
            AturMenuAktif(btnNavDashboard)
            LoadDashboardMetrics()
        End Sub

        Private Sub BukaDialog(Of TForm As {Form, New})(judul As String, menu As Button)
            lblPageTitle.Text = judul
            AturMenuAktif(menu)

            Using dialog As New TForm()
                dialog.StartPosition = FormStartPosition.CenterParent
                dialog.ShowDialog(Me)
            End Using

            LoadDashboardMetrics()
        End Sub

        Private Sub btnNavDashboard_Click(sender As Object, e As EventArgs) Handles btnNavDashboard.Click
            TampilkanDashboard()
        End Sub

        Private Sub btnNavMasterLapangan_Click(sender As Object, e As EventArgs) Handles btnNavMasterLapangan.Click
            BukaDialog(Of frmMasterLapangan)("Master Lapangan", btnNavMasterLapangan)
        End Sub

        Private Sub btnNavMasterUsers_Click(sender As Object, e As EventArgs) Handles btnNavMasterUsers.Click
            BukaDialog(Of frmMasterUsers)("Master Users", btnNavMasterUsers)
        End Sub

        Private Sub btnNavPemesanan_Click(sender As Object, e As EventArgs) Handles btnNavPemesanan.Click
            BukaDialog(Of frmPemesanan)("Pemesanan", btnNavPemesanan)
        End Sub

        Private Sub btnNavLaporan_Click(sender As Object, e As EventArgs) Handles btnNavLaporan.Click
            If Not ModSesi.IsOwner Then
                ModErrorHandler.TampilkanPeringatan(
                    "Menu Laporan Pendapatan & Okupansi hanya dapat diakses oleh Owner.",
                    "Akses Ditolak"
                )
                Return
            End If

            BukaDialog(Of frmLaporan)("Laporan", btnNavLaporan)
        End Sub

        ''' <summary>
        ''' Refresh KPI + chart. Dipanggil saat Load, klik Dashboard, dan setelah dialog ditutup.
        ''' </summary>
        Private Sub LoadDashboardMetrics()
            If Not ModSesi.IsLoggedIn Then Return

            MuatKpiHariIni()
            MuatGrafikTopLapangan()
        End Sub

        Private Sub MuatKpiHariIni()
            Try
                Dim totalTrx As Integer
                Dim totalPendapatan As Decimal

                Using conn As MySqlConnection = ModKoneksi.BukaKoneksi()
                    Using cmd As New MySqlCommand(
                        "SELECT COUNT(*) FROM pemesanan WHERE DATE(waktu_dibuat) = CURDATE()", conn)
                        totalTrx = Convert.ToInt32(cmd.ExecuteScalar())
                    End Using

                    Using cmd As New MySqlCommand(
                        "SELECT COALESCE(SUM(jumlah_bayar), 0) FROM pembayaran WHERE DATE(waktu_bayar) = CURDATE()", conn)
                        totalPendapatan = Convert.ToDecimal(cmd.ExecuteScalar())
                    End Using
                End Using

                lblTotalTrx.Text = totalTrx.ToString("N0")
                lblTotalRevenue.Text = String.Format("Rp {0:N0}", totalPendapatan)
            Catch ex As Exception
                lblTotalTrx.Text = "0"
                lblTotalRevenue.Text = "Rp 0"
                ModErrorHandler.LogError(ex, "Gagal memuat KPI dashboard")
            End Try
        End Sub

        Private Sub MuatGrafikTopLapangan()
            Const sql As String =
                "SELECT l.nama_lapangan, COUNT(*) AS total_slot " &
                "FROM detail_pemesanan dp " &
                "INNER JOIN lapangan l ON dp.id_lapangan = l.id_lapangan " &
                "WHERE dp.aktif = TRUE AND l.is_active = TRUE " &
                "GROUP BY l.id_lapangan, l.nama_lapangan " &
                "ORDER BY total_slot DESC " &
                "LIMIT 5"

            Dim series As Series = chrSalesTrend.Series("SeriesTopLapangan")
            Dim judul As String = "Top 5 Lapangan Terlaris"
            series.Points.Clear()

            Try
                Using conn As MySqlConnection = ModKoneksi.BukaKoneksi()
                    Using cmd As New MySqlCommand(sql, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                series.Points.AddXY(
                                    Convert.ToString(reader("nama_lapangan")),
                                    Convert.ToDouble(reader("total_slot"))
                                )
                            End While
                        End Using
                    End Using
                End Using

                If series.Points.Count = 0 Then judul &= " (Belum ada data)"
            Catch ex As Exception
                series.Points.Clear()
                judul &= " (Data tidak tersedia)"
                ModErrorHandler.LogError(ex, "Gagal memuat grafik Top 5 Lapangan")
            Finally
                chrSalesTrend.Titles("JudulChart").Text = judul
            End Try
        End Sub

        Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
            If Not ModErrorHandler.Konfirmasi("Apakah Anda yakin ingin keluar dari sistem?", "Konfirmasi Logout") Then
                Return
            End If

            _logoutDiproses = True
            ModSesi.Logout()
            Me.Close()
        End Sub

        Private Sub frmMenuUtama_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
            ' frmLogin menampilkan ulang login lewat event FormClosed; cukup tutup form ini.
            If Not _logoutDiproses Then ModSesi.Logout()
        End Sub

    End Class

End Namespace
