Namespace Forms

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class frmMenuUtama
        Inherits System.Windows.Forms.Form

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then
                    components.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        Private components As System.ComponentModel.IContainer

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.pnlWorkspace = New System.Windows.Forms.Panel()
            Me.tblWorkspace = New System.Windows.Forms.TableLayoutPanel()
            Me.pnlCardTrx = New System.Windows.Forms.Panel()
            Me.lblCaptionTrx = New System.Windows.Forms.Label()
            Me.lblTotalTrx = New System.Windows.Forms.Label()
            Me.pnlCardRev = New System.Windows.Forms.Panel()
            Me.lblCaptionRev = New System.Windows.Forms.Label()
            Me.lblTotalRevenue = New System.Windows.Forms.Label()
            Me.pnlChartBox = New System.Windows.Forms.Panel()
            Me.chrSalesTrend = New System.Windows.Forms.DataVisualization.Charting.Chart()
            Me.pnlSidebar = New System.Windows.Forms.Panel()
            Me.flpNav = New System.Windows.Forms.FlowLayoutPanel()
            Me.lblSidebarBrand = New System.Windows.Forms.Label()
            Me.btnNavDashboard = New System.Windows.Forms.Button()
            Me.btnNavMasterLapangan = New System.Windows.Forms.Button()
            Me.btnNavMasterUsers = New System.Windows.Forms.Button()
            Me.btnNavPemesanan = New System.Windows.Forms.Button()
            Me.btnNavLaporan = New System.Windows.Forms.Button()
            Me.btnLogout = New System.Windows.Forms.Button()
            Me.pnlHeader = New System.Windows.Forms.Panel()
            Me.lblPageTitle = New System.Windows.Forms.Label()
            Me.lblUserInfo = New System.Windows.Forms.Label()
            Me.pnlWorkspace.SuspendLayout()
            Me.tblWorkspace.SuspendLayout()
            Me.pnlCardTrx.SuspendLayout()
            Me.pnlCardRev.SuspendLayout()
            Me.pnlChartBox.SuspendLayout()
            Me.pnlSidebar.SuspendLayout()
            Me.flpNav.SuspendLayout()
            Me.pnlHeader.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlWorkspace
            '
            Me.pnlWorkspace.BackColor = System.Drawing.Color.FromArgb(245, 247, 250)
            Me.pnlWorkspace.Controls.Add(Me.tblWorkspace)
            Me.pnlWorkspace.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlWorkspace.Location = New System.Drawing.Point(230, 64)
            Me.pnlWorkspace.Name = "pnlWorkspace"
            Me.pnlWorkspace.Size = New System.Drawing.Size(970, 656)
            Me.pnlWorkspace.TabIndex = 0
            '
            'tblWorkspace
            '
            Me.tblWorkspace.BackColor = System.Drawing.Color.FromArgb(245, 247, 250)
            Me.tblWorkspace.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.None
            Me.tblWorkspace.ColumnCount = 2
            Me.tblWorkspace.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblWorkspace.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblWorkspace.Controls.Add(Me.pnlCardTrx, 0, 0)
            Me.tblWorkspace.Controls.Add(Me.pnlCardRev, 1, 0)
            Me.tblWorkspace.Controls.Add(Me.pnlChartBox, 0, 1)
            Me.tblWorkspace.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tblWorkspace.Location = New System.Drawing.Point(0, 0)
            Me.tblWorkspace.Name = "tblWorkspace"
            Me.tblWorkspace.Padding = New System.Windows.Forms.Padding(20)
            Me.tblWorkspace.RowCount = 2
            Me.tblWorkspace.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 132.0!))
            Me.tblWorkspace.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblWorkspace.Size = New System.Drawing.Size(970, 656)
            Me.tblWorkspace.TabIndex = 0
            Me.tblWorkspace.SetColumnSpan(Me.pnlChartBox, 2)
            '
            'pnlCardTrx
            '
            Me.pnlCardTrx.BackColor = System.Drawing.Color.White
            Me.pnlCardTrx.Controls.Add(Me.lblCaptionTrx)
            Me.pnlCardTrx.Controls.Add(Me.lblTotalTrx)
            Me.pnlCardTrx.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlCardTrx.Location = New System.Drawing.Point(28, 28)
            Me.pnlCardTrx.Margin = New System.Windows.Forms.Padding(8)
            Me.pnlCardTrx.Name = "pnlCardTrx"
            Me.pnlCardTrx.Padding = New System.Windows.Forms.Padding(16, 14, 16, 14)
            Me.pnlCardTrx.Size = New System.Drawing.Size(443, 116)
            Me.pnlCardTrx.TabIndex = 0
            '
            'lblCaptionTrx
            '
            Me.lblCaptionTrx.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.lblCaptionTrx.AutoSize = False
            Me.lblCaptionTrx.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.lblCaptionTrx.ForeColor = System.Drawing.Color.FromArgb(95, 105, 120)
            Me.lblCaptionTrx.Location = New System.Drawing.Point(16, 14)
            Me.lblCaptionTrx.Name = "lblCaptionTrx"
            Me.lblCaptionTrx.Size = New System.Drawing.Size(400, 22)
            Me.lblCaptionTrx.TabIndex = 0
            Me.lblCaptionTrx.Text = "TOTAL PEMESANAN HARI INI"
            Me.lblCaptionTrx.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblTotalTrx
            '
            Me.lblTotalTrx.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.lblTotalTrx.AutoSize = False
            Me.lblTotalTrx.Font = New System.Drawing.Font("Segoe UI", 27.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.lblTotalTrx.ForeColor = System.Drawing.Color.FromArgb(27, 54, 93)
            Me.lblTotalTrx.Location = New System.Drawing.Point(16, 46)
            Me.lblTotalTrx.Name = "lblTotalTrx"
            Me.lblTotalTrx.Size = New System.Drawing.Size(400, 52)
            Me.lblTotalTrx.TabIndex = 1
            Me.lblTotalTrx.Text = "0"
            Me.lblTotalTrx.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'pnlCardRev
            '
            Me.pnlCardRev.BackColor = System.Drawing.Color.White
            Me.pnlCardRev.Controls.Add(Me.lblCaptionRev)
            Me.pnlCardRev.Controls.Add(Me.lblTotalRevenue)
            Me.pnlCardRev.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlCardRev.Location = New System.Drawing.Point(487, 28)
            Me.pnlCardRev.Margin = New System.Windows.Forms.Padding(8)
            Me.pnlCardRev.Name = "pnlCardRev"
            Me.pnlCardRev.Padding = New System.Windows.Forms.Padding(16, 14, 16, 14)
            Me.pnlCardRev.Size = New System.Drawing.Size(443, 116)
            Me.pnlCardRev.TabIndex = 1
            '
            'lblCaptionRev
            '
            Me.lblCaptionRev.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.lblCaptionRev.AutoSize = False
            Me.lblCaptionRev.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.lblCaptionRev.ForeColor = System.Drawing.Color.FromArgb(95, 105, 120)
            Me.lblCaptionRev.Location = New System.Drawing.Point(16, 14)
            Me.lblCaptionRev.Name = "lblCaptionRev"
            Me.lblCaptionRev.Size = New System.Drawing.Size(400, 22)
            Me.lblCaptionRev.TabIndex = 0
            Me.lblCaptionRev.Text = "TOTAL PENDAPATAN HARI INI"
            Me.lblCaptionRev.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblTotalRevenue
            '
            Me.lblTotalRevenue.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.lblTotalRevenue.AutoSize = False
            Me.lblTotalRevenue.Font = New System.Drawing.Font("Segoe UI", 27.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.lblTotalRevenue.ForeColor = System.Drawing.Color.FromArgb(31, 145, 106)
            Me.lblTotalRevenue.Location = New System.Drawing.Point(16, 46)
            Me.lblTotalRevenue.Name = "lblTotalRevenue"
            Me.lblTotalRevenue.Size = New System.Drawing.Size(400, 52)
            Me.lblTotalRevenue.TabIndex = 1
            Me.lblTotalRevenue.Text = "Rp 0"
            Me.lblTotalRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'pnlChartBox
            '
            Me.pnlChartBox.BackColor = System.Drawing.Color.White
            Me.pnlChartBox.Controls.Add(Me.chrSalesTrend)
            Me.pnlChartBox.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlChartBox.Location = New System.Drawing.Point(28, 168)
            Me.pnlChartBox.Margin = New System.Windows.Forms.Padding(8)
            Me.pnlChartBox.Name = "pnlChartBox"
            Me.pnlChartBox.Padding = New System.Windows.Forms.Padding(8)
            Me.pnlChartBox.Size = New System.Drawing.Size(902, 460)
            Me.pnlChartBox.TabIndex = 2
            '
            'chrSalesTrend
            '
            Me.chrSalesTrend.BackColor = System.Drawing.Color.White
            Me.chrSalesTrend.Dock = System.Windows.Forms.DockStyle.Fill
            Me.chrSalesTrend.AccessibleName = "Grafik Top 5 Lapangan Terlaris"
            Me.chrSalesTrend.AccessibleDescription = "Grafik kolom jumlah slot terjual per lapangan. Ringkasan data tersedia pada teks tepat di bawah grafik."
            Me.chrSalesTrend.Location = New System.Drawing.Point(8, 8)
            Me.chrSalesTrend.Name = "chrSalesTrend"
            Me.chrSalesTrend.Size = New System.Drawing.Size(886, 444)
            Me.chrSalesTrend.TabIndex = 0
            '
            'pnlSidebar
            '
            Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(27, 54, 93)
            Me.pnlSidebar.Controls.Add(Me.flpNav)
            Me.pnlSidebar.Controls.Add(Me.btnLogout)
            Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
            Me.pnlSidebar.Location = New System.Drawing.Point(0, 64)
            Me.pnlSidebar.Name = "pnlSidebar"
            Me.pnlSidebar.Size = New System.Drawing.Size(230, 656)
            Me.pnlSidebar.TabIndex = 1
            '
            'flpNav
            '
            Me.flpNav.BackColor = System.Drawing.Color.Transparent
            Me.flpNav.Controls.Add(Me.lblSidebarBrand)
            Me.flpNav.Controls.Add(Me.btnNavDashboard)
            Me.flpNav.Controls.Add(Me.btnNavMasterLapangan)
            Me.flpNav.Controls.Add(Me.btnNavMasterUsers)
            Me.flpNav.Controls.Add(Me.btnNavPemesanan)
            Me.flpNav.Controls.Add(Me.btnNavLaporan)
            Me.flpNav.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flpNav.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.flpNav.Location = New System.Drawing.Point(0, 0)
            Me.flpNav.Name = "flpNav"
            Me.flpNav.Padding = New System.Windows.Forms.Padding(12, 16, 12, 12)
            Me.flpNav.Size = New System.Drawing.Size(230, 608)
            Me.flpNav.TabIndex = 0
            Me.flpNav.WrapContents = False
            '
            'lblSidebarBrand
            '
            Me.lblSidebarBrand.AutoSize = False
            Me.lblSidebarBrand.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.lblSidebarBrand.ForeColor = System.Drawing.Color.White
            Me.lblSidebarBrand.Location = New System.Drawing.Point(12, 16)
            Me.lblSidebarBrand.Margin = New System.Windows.Forms.Padding(0, 0, 0, 16)
            Me.lblSidebarBrand.Name = "lblSidebarBrand"
            Me.lblSidebarBrand.Size = New System.Drawing.Size(202, 48)
            Me.lblSidebarBrand.TabIndex = 0
            Me.lblSidebarBrand.Text = "SIPELA"
            Me.lblSidebarBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnNavDashboard
            '
            Me.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(39, 82, 137)
            Me.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnNavDashboard.FlatAppearance.BorderSize = 0
            Me.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnNavDashboard.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.btnNavDashboard.ForeColor = System.Drawing.Color.White
            Me.btnNavDashboard.Location = New System.Drawing.Point(12, 80)
            Me.btnNavDashboard.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.btnNavDashboard.Name = "btnNavDashboard"
            Me.btnNavDashboard.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
            Me.btnNavDashboard.Size = New System.Drawing.Size(202, 46)
            Me.btnNavDashboard.TabIndex = 1
            Me.btnNavDashboard.Text = "Dashboard"
            Me.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.btnNavDashboard.UseVisualStyleBackColor = False
            '
            'btnNavMasterLapangan
            '
            Me.btnNavMasterLapangan.BackColor = System.Drawing.Color.FromArgb(36, 74, 124)
            Me.btnNavMasterLapangan.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnNavMasterLapangan.FlatAppearance.BorderSize = 0
            Me.btnNavMasterLapangan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnNavMasterLapangan.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.btnNavMasterLapangan.ForeColor = System.Drawing.Color.White
            Me.btnNavMasterLapangan.Location = New System.Drawing.Point(12, 134)
            Me.btnNavMasterLapangan.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.btnNavMasterLapangan.Name = "btnNavMasterLapangan"
            Me.btnNavMasterLapangan.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
            Me.btnNavMasterLapangan.Size = New System.Drawing.Size(202, 46)
            Me.btnNavMasterLapangan.TabIndex = 2
            Me.btnNavMasterLapangan.Text = "Master Lapangan"
            Me.btnNavMasterLapangan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.btnNavMasterLapangan.UseVisualStyleBackColor = False
            '
            'btnNavMasterUsers
            '
            Me.btnNavMasterUsers.BackColor = System.Drawing.Color.FromArgb(36, 74, 124)
            Me.btnNavMasterUsers.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnNavMasterUsers.FlatAppearance.BorderSize = 0
            Me.btnNavMasterUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnNavMasterUsers.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.btnNavMasterUsers.ForeColor = System.Drawing.Color.White
            Me.btnNavMasterUsers.Location = New System.Drawing.Point(12, 188)
            Me.btnNavMasterUsers.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.btnNavMasterUsers.Name = "btnNavMasterUsers"
            Me.btnNavMasterUsers.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
            Me.btnNavMasterUsers.Size = New System.Drawing.Size(202, 46)
            Me.btnNavMasterUsers.TabIndex = 3
            Me.btnNavMasterUsers.Text = "Master Users"
            Me.btnNavMasterUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.btnNavMasterUsers.UseVisualStyleBackColor = False
            '
            'btnNavPemesanan
            '
            Me.btnNavPemesanan.BackColor = System.Drawing.Color.FromArgb(36, 74, 124)
            Me.btnNavPemesanan.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnNavPemesanan.FlatAppearance.BorderSize = 0
            Me.btnNavPemesanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnNavPemesanan.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.btnNavPemesanan.ForeColor = System.Drawing.Color.White
            Me.btnNavPemesanan.Location = New System.Drawing.Point(12, 242)
            Me.btnNavPemesanan.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.btnNavPemesanan.Name = "btnNavPemesanan"
            Me.btnNavPemesanan.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
            Me.btnNavPemesanan.Size = New System.Drawing.Size(202, 46)
            Me.btnNavPemesanan.TabIndex = 4
            Me.btnNavPemesanan.Text = "Pemesanan"
            Me.btnNavPemesanan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.btnNavPemesanan.UseVisualStyleBackColor = False
            '
            'btnNavLaporan
            '
            Me.btnNavLaporan.BackColor = System.Drawing.Color.FromArgb(36, 74, 124)
            Me.btnNavLaporan.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnNavLaporan.FlatAppearance.BorderSize = 0
            Me.btnNavLaporan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnNavLaporan.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.btnNavLaporan.ForeColor = System.Drawing.Color.White
            Me.btnNavLaporan.Location = New System.Drawing.Point(12, 296)
            Me.btnNavLaporan.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.btnNavLaporan.Name = "btnNavLaporan"
            Me.btnNavLaporan.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
            Me.btnNavLaporan.Size = New System.Drawing.Size(202, 46)
            Me.btnNavLaporan.TabIndex = 5
            Me.btnNavLaporan.Text = "Laporan"
            Me.btnNavLaporan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.btnNavLaporan.UseVisualStyleBackColor = False
            '
            'btnLogout
            '
            Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(192, 57, 43)
            Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.btnLogout.FlatAppearance.BorderSize = 0
            Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.btnLogout.ForeColor = System.Drawing.Color.White
            Me.btnLogout.Location = New System.Drawing.Point(12, 596)
            Me.btnLogout.Margin = New System.Windows.Forms.Padding(12, 12, 12, 12)
            Me.btnLogout.Name = "btnLogout"
            Me.btnLogout.Size = New System.Drawing.Size(206, 48)
            Me.btnLogout.TabIndex = 1
            Me.btnLogout.Text = "Logout"
            Me.btnLogout.UseVisualStyleBackColor = False
            '
            'pnlHeader
            '
            Me.pnlHeader.BackColor = System.Drawing.Color.White
            Me.pnlHeader.Controls.Add(Me.lblPageTitle)
            Me.pnlHeader.Controls.Add(Me.lblUserInfo)
            Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
            Me.pnlHeader.Name = "pnlHeader"
            Me.pnlHeader.Size = New System.Drawing.Size(1200, 64)
            Me.pnlHeader.TabIndex = 2
            '
            'lblPageTitle
            '
            Me.lblPageTitle.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.lblPageTitle.AutoSize = False
            Me.lblPageTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(27, 54, 93)
            Me.lblPageTitle.Location = New System.Drawing.Point(24, 12)
            Me.lblPageTitle.Name = "lblPageTitle"
            Me.lblPageTitle.Size = New System.Drawing.Size(420, 40)
            Me.lblPageTitle.TabIndex = 0
            Me.lblPageTitle.Text = "Dashboard"
            Me.lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblUserInfo
            '
            Me.lblUserInfo.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            Me.lblUserInfo.AutoSize = False
            Me.lblUserInfo.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(95, 105, 120)
            Me.lblUserInfo.Location = New System.Drawing.Point(890, 12)
            Me.lblUserInfo.Name = "lblUserInfo"
            Me.lblUserInfo.Size = New System.Drawing.Size(286, 40)
            Me.lblUserInfo.TabIndex = 1
            Me.lblUserInfo.Text = "User:  | Role: "
            Me.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'frmMenuUtama
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.BackColor = System.Drawing.Color.FromArgb(245, 247, 250)
            Me.ClientSize = New System.Drawing.Size(1200, 720)
            Me.Controls.Add(Me.pnlWorkspace)
            Me.Controls.Add(Me.pnlSidebar)
            Me.Controls.Add(Me.pnlHeader)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable
            Me.MinimumSize = New System.Drawing.Size(1000, 650)
            Me.Name = "frmMenuUtama"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "SIPELA - Dashboard"
            Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
            Me.pnlWorkspace.ResumeLayout(False)
            Me.tblWorkspace.ResumeLayout(False)
            Me.pnlCardTrx.ResumeLayout(False)
            Me.pnlCardRev.ResumeLayout(False)
            Me.pnlChartBox.ResumeLayout(False)
            Me.pnlSidebar.ResumeLayout(False)
            Me.flpNav.ResumeLayout(False)
            Me.pnlHeader.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents pnlWorkspace As System.Windows.Forms.Panel
        Friend WithEvents tblWorkspace As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents pnlCardTrx As System.Windows.Forms.Panel
        Friend WithEvents lblCaptionTrx As System.Windows.Forms.Label
        Friend WithEvents lblTotalTrx As System.Windows.Forms.Label
        Friend WithEvents pnlCardRev As System.Windows.Forms.Panel
        Friend WithEvents lblCaptionRev As System.Windows.Forms.Label
        Friend WithEvents lblTotalRevenue As System.Windows.Forms.Label
        Friend WithEvents pnlChartBox As System.Windows.Forms.Panel
        Friend WithEvents chrSalesTrend As System.Windows.Forms.DataVisualization.Charting.Chart
        Friend WithEvents pnlSidebar As System.Windows.Forms.Panel
        Friend WithEvents flpNav As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents lblSidebarBrand As System.Windows.Forms.Label
        Friend WithEvents btnNavDashboard As System.Windows.Forms.Button
        Friend WithEvents btnNavMasterLapangan As System.Windows.Forms.Button
        Friend WithEvents btnNavMasterUsers As System.Windows.Forms.Button
        Friend WithEvents btnNavPemesanan As System.Windows.Forms.Button
        Friend WithEvents btnNavLaporan As System.Windows.Forms.Button
        Friend WithEvents btnLogout As System.Windows.Forms.Button
        Friend WithEvents pnlHeader As System.Windows.Forms.Panel
        Friend WithEvents lblPageTitle As System.Windows.Forms.Label
        Friend WithEvents lblUserInfo As System.Windows.Forms.Label
    End Class

End Namespace
