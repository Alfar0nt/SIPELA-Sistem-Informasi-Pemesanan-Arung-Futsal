Option Strict On
Option Explicit On

Imports System
Imports System.Drawing
Imports System.Collections.Generic
Imports System.Text
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports System.Windows.Forms.DataVisualization.Charting
Imports MySql.Data.MySqlClient

Namespace Forms

    Partial Public Class frmMenuUtama
        Inherits System.Windows.Forms.Form

        Private _logoutDiproses As Boolean = False
        Private _isDashboardLoading As Boolean
        Private ReadOnly _dashboardLoading As New Label()
        Private ReadOnly _topLapanganText As New Label()
        Private ReadOnly _chartLayout As New TableLayoutPanel()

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
            _dashboardLoading.AutoSize = False
            _dashboardLoading.Dock = DockStyle.Fill
            _dashboardLoading.TextAlign = ContentAlignment.MiddleCenter
            _dashboardLoading.BackColor = Color.FromArgb(245, 247, 250)
            _dashboardLoading.ForeColor = Color.FromArgb(95, 105, 120)
            _dashboardLoading.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular, GraphicsUnit.Point)
            _dashboardLoading.Visible = False
            _dashboardLoading.AccessibleName = "Status pemuatan dashboard"
            _dashboardLoading.AccessibleRole = AccessibleRole.StatusBar
            pnlWorkspace.Controls.Add(_dashboardLoading)
            _dashboardLoading.BringToFront()

            _topLapanganText.AutoSize = False
            _topLapanganText.Dock = DockStyle.Fill
            _topLapanganText.Padding = New Padding(8, 4, 8, 4)
            _topLapanganText.AutoEllipsis = False
            _topLapanganText.ForeColor = Color.FromArgb(95, 105, 120)
            _topLapanganText.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular, GraphicsUnit.Point)
            _topLapanganText.AccessibleName = "Ringkasan Top 5 Lapangan Terlaris"
            _topLapanganText.AccessibleRole = AccessibleRole.StaticText
            _topLapanganText.Text = "Data Top 5 belum dimuat."
            _chartLayout.Dock = DockStyle.Fill
            _chartLayout.ColumnCount = 1
            _chartLayout.RowCount = 2
            _chartLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            _chartLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 96.0!))
            _chartLayout.Controls.Add(chrSalesTrend, 0, 0)
            _chartLayout.Controls.Add(_topLapanganText, 0, 1)
            pnlChartBox.Controls.Add(_chartLayout)
            _chartLayout.BringToFront()
            chrSalesTrend.AccessibleName = "Grafik Top 5 Lapangan Terlaris"
            chrSalesTrend.AccessibleDescription = "Grafik kolom jumlah slot terjual per lapangan. Ringkasan data tersedia pada teks tepat di bawah grafik."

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
                Dim isActive As Boolean = (btn Is aktif)
                btn.BackColor = If(isActive, Color.FromArgb(39, 82, 137), Color.FromArgb(36, 74, 124))
                btn.FlatAppearance.BorderSize = If(isActive, 2, 0)
                btn.FlatAppearance.BorderColor = Color.White
                btn.FlatAppearance.MouseOverBackColor = If(isActive, Color.FromArgb(49, 91, 143), Color.FromArgb(47, 87, 137))
                btn.FlatAppearance.MouseDownBackColor = If(isActive, Color.FromArgb(31, 66, 112), Color.FromArgb(29, 61, 103))
                btn.Text = If(isActive, "● " & NamaMenu(btn), NamaMenu(btn))
                btn.AccessibleName = NamaMenu(btn)
                btn.AccessibleDescription = If(isActive, "Menu aktif", "Buka menu " & NamaMenu(btn))
            Next
        End Sub

        Private Shared Function NamaMenu(btn As Button) As String
            Select Case btn.Name
                Case "btnNavDashboard" : Return "Dashboard"
                Case "btnNavMasterLapangan" : Return "Master Lapangan"
                Case "btnNavMasterUsers" : Return "Master Users"
                Case "btnNavPemesanan" : Return "Pemesanan"
                Case Else : Return "Laporan"
            End Select
        End Function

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

            lblPageTitle.Text = "Dashboard"
            AturMenuAktif(btnNavDashboard)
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
        Private Async Sub LoadDashboardMetrics()
            If Not ModSesi.IsLoggedIn OrElse Me.IsDisposed OrElse _dashboardLoading.IsDisposed OrElse _isDashboardLoading Then Return

            _isDashboardLoading = True
            _dashboardLoading.Text = "Memuat data dashboard..."
            _dashboardLoading.Visible = True
            _dashboardLoading.BringToFront()
            chrSalesTrend.Enabled = False
            lblTotalTrx.Text = "Memuat..."
            lblTotalRevenue.Text = "Memuat..."
            chrSalesTrend.Series("SeriesTopLapangan").Points.Clear()
            _topLapanganText.Text = "Memuat data Top 5 lapangan..."
            chrSalesTrend.AccessibleDescription = _topLapanganText.Text
            chrSalesTrend.Titles("JudulChart").Text = "Memuat Top 5 Lapangan Terlaris"

            Try
                Dim kpi As Tuple(Of Integer, Decimal) = Await Task.Run(Function() AmbilKpiHariIni())
                If Me.IsDisposed OrElse Me.Disposing Then Return
                lblTotalTrx.Text = kpi.Item1.ToString("N0")
                lblTotalRevenue.Text = String.Format("Rp {0:N0}", kpi.Item2)
            Catch ex As Exception
                If Me.IsDisposed OrElse Me.Disposing Then Return
                lblTotalTrx.Text = "Tidak tersedia"
                lblTotalRevenue.Text = "Tidak tersedia"
                ModErrorHandler.LogError(ex, "Gagal memuat KPI dashboard")
            End Try

            Try
                Dim dataTop As List(Of KeyValuePair(Of String, Integer)) = Await Task.Run(Function() AmbilDataTopLapangan())
                If Me.IsDisposed OrElse Me.Disposing Then Return
                TampilkanDataTopLapangan(dataTop, Nothing)
            Catch ex As Exception
                If Me.IsDisposed OrElse Me.Disposing Then Return
                TampilkanDataTopLapangan(Nothing, ex)
                ModErrorHandler.LogError(ex, "Gagal memuat grafik Top 5 Lapangan")
            Finally
                If Not Me.IsDisposed AndAlso Not Me.Disposing AndAlso Not _dashboardLoading.IsDisposed Then
                    _dashboardLoading.Visible = False
                    chrSalesTrend.Enabled = True
                    _isDashboardLoading = False
                End If
            End Try
        End Sub

        Private Function AmbilKpiHariIni() As Tuple(Of Integer, Decimal)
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

            Return Tuple.Create(totalTrx, totalPendapatan)
        End Function

        Private Function AmbilDataTopLapangan() As List(Of KeyValuePair(Of String, Integer))
            Const sql As String =
                "SELECT l.nama_lapangan, COUNT(*) AS total_slot " &
                "FROM detail_pemesanan dp " &
                "INNER JOIN lapangan l ON dp.id_lapangan = l.id_lapangan " &
                "WHERE dp.aktif = TRUE AND l.is_active = TRUE " &
                "GROUP BY l.id_lapangan, l.nama_lapangan " &
                "ORDER BY total_slot DESC " &
                "LIMIT 5"

            Dim hasil As New List(Of KeyValuePair(Of String, Integer))()
            Using conn As MySqlConnection = ModKoneksi.BukaKoneksi()
                Using cmd As New MySqlCommand(sql, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            hasil.Add(New KeyValuePair(Of String, Integer)(
                                Convert.ToString(reader("nama_lapangan")),
                                Convert.ToInt32(reader("total_slot"))
                            ))
                        End While
                    End Using
                End Using
            End Using
            Return hasil
        End Function

        Private Sub TampilkanDataTopLapangan(data As List(Of KeyValuePair(Of String, Integer)), ex As Exception)
            Dim series As Series = chrSalesTrend.Series("SeriesTopLapangan")
            series.Points.Clear()

            If ex IsNot Nothing Then
                _topLapanganText.Text = "Data Top 5 tidak tersedia. Pilih Dashboard untuk mencoba lagi."
                chrSalesTrend.AccessibleDescription = _topLapanganText.Text
                chrSalesTrend.Titles("JudulChart").Text = "Top 5 Lapangan Terlaris (Data tidak tersedia)"
                Return
            End If

            For Each item As KeyValuePair(Of String, Integer) In data
                series.Points.AddXY(item.Key, item.Value)
            Next

            If data.Count = 0 Then
                _topLapanganText.Text = "Belum ada data slot lapangan."
                chrSalesTrend.Titles("JudulChart").Text = "Top 5 Lapangan Terlaris (Belum ada data)"
            Else
                Dim ringkasan As New StringBuilder("Peringkat lapangan berdasarkan jumlah slot: ")
                For i As Integer = 0 To data.Count - 1
                    If i > 0 Then ringkasan.AppendLine()
                    ringkasan.AppendFormat("{0}. {1}: {2:N0} slot", i + 1, data(i).Key, data(i).Value)
                Next
                _topLapanganText.Text = ringkasan.ToString()
                chrSalesTrend.Titles("JudulChart").Text = "Top 5 Lapangan Terlaris"
            End If
            chrSalesTrend.AccessibleDescription = _topLapanganText.Text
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
