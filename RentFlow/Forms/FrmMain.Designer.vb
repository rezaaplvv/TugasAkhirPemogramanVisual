Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMain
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
        Me.components = New System.ComponentModel.Container()
        Me.mnuUtama = New System.Windows.Forms.MenuStrip()
        Me.mnuNavigasi = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuItemDashboard = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuItemKendaraan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuItemPelanggan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuItemSopir = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuItemTransaksi = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuItemJadwal = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuItemOperasional = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuItemLaporan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuItemPromo = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuKeamanan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuItemKunciAplikasi = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuItemLogout = New System.Windows.Forms.ToolStripMenuItem()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.pnlIndikatorAktif = New System.Windows.Forms.Panel()
        Me.pnlBrand = New System.Windows.Forms.Panel()
        Me.picBrandLogo = New System.Windows.Forms.PictureBox()
        Me.lblBrandTitle = New System.Windows.Forms.Label()
        Me.pnlUserInfo = New System.Windows.Forms.Panel()
        Me.picUserAvatar = New System.Windows.Forms.PictureBox()
        Me.lblNamaUser = New System.Windows.Forms.Label()
        Me.lblRoleUser = New System.Windows.Forms.Label()
        Me.btnMenuDashboard = New FontAwesome.Sharp.IconButton()
        Me.btnMenuKendaraan = New FontAwesome.Sharp.IconButton()
        Me.btnMenuPelanggan = New FontAwesome.Sharp.IconButton()
        Me.btnMenuSopir = New FontAwesome.Sharp.IconButton()
        Me.btnMenuTransaksi = New FontAwesome.Sharp.IconButton()
        Me.btnMenuJadwal = New FontAwesome.Sharp.IconButton()
        Me.btnMenuOperasional = New FontAwesome.Sharp.IconButton()
        Me.btnMenuLaporan = New FontAwesome.Sharp.IconButton()
        Me.btnMenuPengguna = New FontAwesome.Sharp.IconButton()
        Me.btnMenuPromo = New FontAwesome.Sharp.IconButton()
        Me.btnLogout = New FontAwesome.Sharp.IconButton()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblJudulHalaman = New System.Windows.Forms.Label()
        Me.lblSubjudulHalaman = New System.Windows.Forms.Label()
        Me.lblJamOperasional = New System.Windows.Forms.Label()
        Me.pnlHeaderBorder = New System.Windows.Forms.Panel()
        Me.stsBawah = New System.Windows.Forms.StatusStrip()
        Me.lblStatusDb = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblPemisahStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblInfoShift = New System.Windows.Forms.ToolStripStatusLabel()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.tmrJam = New System.Windows.Forms.Timer(Me.components)
        Me.mnuUtama.SuspendLayout()
        Me.pnlSidebar.SuspendLayout()
        Me.pnlBrand.SuspendLayout()
        CType(Me.picBrandLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlUserInfo.SuspendLayout()
        CType(Me.picUserAvatar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeader.SuspendLayout()
        Me.stsBawah.SuspendLayout()
        Me.SuspendLayout()
        '
        'mnuUtama
        '
        Me.mnuUtama.BackColor = System.Drawing.Color.White
        Me.mnuUtama.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.mnuUtama.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuNavigasi, Me.mnuKeamanan})
        Me.mnuUtama.Location = New System.Drawing.Point(0, 0)
        Me.mnuUtama.Name = "mnuUtama"
        Me.mnuUtama.Size = New System.Drawing.Size(1264, 24)
        Me.mnuUtama.TabIndex = 0
        Me.mnuUtama.Text = "Menu Utama"
        '
        'mnuNavigasi
        '
        Me.mnuNavigasi.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuItemDashboard, Me.mnuItemKendaraan, Me.mnuItemPelanggan, Me.mnuItemSopir, Me.mnuItemTransaksi, Me.mnuItemJadwal, Me.mnuItemOperasional, Me.mnuItemLaporan, Me.mnuItemPromo})
        Me.mnuNavigasi.Name = "mnuNavigasi"
        Me.mnuNavigasi.Size = New System.Drawing.Size(64, 20)
        Me.mnuNavigasi.Text = "&Navigasi"
        '
        'mnuItemDashboard
        '
        Me.mnuItemDashboard.Name = "mnuItemDashboard"
        Me.mnuItemDashboard.ShortcutKeys = System.Windows.Forms.Keys.F1
        Me.mnuItemDashboard.Size = New System.Drawing.Size(173, 22)
        Me.mnuItemDashboard.Text = "Dashboard"
        '
        'mnuItemKendaraan
        '
        Me.mnuItemKendaraan.Name = "mnuItemKendaraan"
        Me.mnuItemKendaraan.ShortcutKeys = System.Windows.Forms.Keys.F2
        Me.mnuItemKendaraan.Size = New System.Drawing.Size(173, 22)
        Me.mnuItemKendaraan.Text = "Kendaraan"
        '
        'mnuItemPelanggan
        '
        Me.mnuItemPelanggan.Name = "mnuItemPelanggan"
        Me.mnuItemPelanggan.ShortcutKeys = System.Windows.Forms.Keys.F3
        Me.mnuItemPelanggan.Size = New System.Drawing.Size(173, 22)
        Me.mnuItemPelanggan.Text = "Pelanggan"
        '
        'mnuItemSopir
        '
        Me.mnuItemSopir.Name = "mnuItemSopir"
        Me.mnuItemSopir.ShortcutKeys = System.Windows.Forms.Keys.F8
        Me.mnuItemSopir.Size = New System.Drawing.Size(173, 22)
        Me.mnuItemSopir.Text = "Sopir"
        '
        'mnuItemTransaksi
        '
        Me.mnuItemTransaksi.Name = "mnuItemTransaksi"
        Me.mnuItemTransaksi.ShortcutKeys = System.Windows.Forms.Keys.F4
        Me.mnuItemTransaksi.Size = New System.Drawing.Size(173, 22)
        Me.mnuItemTransaksi.Text = "Transaksi Sewa"
        '
        'mnuItemJadwal
        '
        Me.mnuItemJadwal.Name = "mnuItemJadwal"
        Me.mnuItemJadwal.ShortcutKeys = System.Windows.Forms.Keys.F5
        Me.mnuItemJadwal.Size = New System.Drawing.Size(173, 22)
        Me.mnuItemJadwal.Text = "Jadwal Armada"
        '
        'mnuItemOperasional
        '
        Me.mnuItemOperasional.Name = "mnuItemOperasional"
        Me.mnuItemOperasional.ShortcutKeys = System.Windows.Forms.Keys.F6
        Me.mnuItemOperasional.Size = New System.Drawing.Size(173, 22)
        Me.mnuItemOperasional.Text = "Operasional"
        '
        'mnuItemLaporan
        '
        Me.mnuItemLaporan.Name = "mnuItemLaporan"
        Me.mnuItemLaporan.ShortcutKeys = System.Windows.Forms.Keys.F7
        Me.mnuItemLaporan.Size = New System.Drawing.Size(173, 22)
        Me.mnuItemLaporan.Text = "Laporan"
        '
        'mnuItemPromo
        '
        Me.mnuItemPromo.Name = "mnuItemPromo"
        Me.mnuItemPromo.ShortcutKeys = System.Windows.Forms.Keys.F9
        Me.mnuItemPromo.Size = New System.Drawing.Size(173, 22)
        Me.mnuItemPromo.Text = "Kode Promo"
        '
        'mnuKeamanan
        '
        Me.mnuKeamanan.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuItemKunciAplikasi, Me.mnuItemLogout})
        Me.mnuKeamanan.Name = "mnuKeamanan"
        Me.mnuKeamanan.Size = New System.Drawing.Size(75, 20)
        Me.mnuKeamanan.Text = "&Keamanan"
        '
        'mnuItemKunciAplikasi
        '
        Me.mnuItemKunciAplikasi.Name = "mnuItemKunciAplikasi"
        Me.mnuItemKunciAplikasi.ShortcutKeys = CType(((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Alt) Or System.Windows.Forms.Keys.L), System.Windows.Forms.Keys)
        Me.mnuItemKunciAplikasi.Size = New System.Drawing.Size(214, 22)
        Me.mnuItemKunciAplikasi.Text = "Kunci Aplikasi"
        '
        'mnuItemLogout
        '
        Me.mnuItemLogout.Name = "mnuItemLogout"
        Me.mnuItemLogout.Size = New System.Drawing.Size(214, 22)
        Me.mnuItemLogout.Text = "Logout"
        '
        'pnlSidebar
        '
        Me.pnlSidebar.AutoScroll = True
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlSidebar.Controls.Add(Me.pnlIndikatorAktif)
        Me.pnlSidebar.Controls.Add(Me.pnlBrand)
        Me.pnlSidebar.Controls.Add(Me.pnlUserInfo)
        Me.pnlSidebar.Controls.Add(Me.btnMenuDashboard)
        Me.pnlSidebar.Controls.Add(Me.btnMenuKendaraan)
        Me.pnlSidebar.Controls.Add(Me.btnMenuPelanggan)
        Me.pnlSidebar.Controls.Add(Me.btnMenuSopir)
        Me.pnlSidebar.Controls.Add(Me.btnMenuTransaksi)
        Me.pnlSidebar.Controls.Add(Me.btnMenuJadwal)
        Me.pnlSidebar.Controls.Add(Me.btnMenuOperasional)
        Me.pnlSidebar.Controls.Add(Me.btnMenuLaporan)
        Me.pnlSidebar.Controls.Add(Me.btnMenuPengguna)
        Me.pnlSidebar.Controls.Add(Me.btnMenuPromo)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 24)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(240, 675)
        Me.pnlSidebar.TabIndex = 1
        '
        'pnlIndikatorAktif
        '
        Me.pnlIndikatorAktif.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.pnlIndikatorAktif.Location = New System.Drawing.Point(0, 140)
        Me.pnlIndikatorAktif.Name = "pnlIndikatorAktif"
        Me.pnlIndikatorAktif.Size = New System.Drawing.Size(4, 46)
        Me.pnlIndikatorAktif.TabIndex = 0
        '
        'pnlBrand
        '
        Me.pnlBrand.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlBrand.Controls.Add(Me.picBrandLogo)
        Me.pnlBrand.Controls.Add(Me.lblBrandTitle)
        Me.pnlBrand.Location = New System.Drawing.Point(0, 0)
        Me.pnlBrand.Name = "pnlBrand"
        Me.pnlBrand.Size = New System.Drawing.Size(240, 64)
        Me.pnlBrand.TabIndex = 1
        '
        'picBrandLogo
        '
        Me.picBrandLogo.BackColor = System.Drawing.Color.Transparent
        Me.picBrandLogo.Location = New System.Drawing.Point(18, 13)
        Me.picBrandLogo.Name = "picBrandLogo"
        Me.picBrandLogo.Size = New System.Drawing.Size(38, 38)
        Me.picBrandLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picBrandLogo.TabIndex = 0
        Me.picBrandLogo.TabStop = False
        '
        'lblBrandTitle
        '
        Me.lblBrandTitle.AutoSize = True
        Me.lblBrandTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblBrandTitle.ForeColor = System.Drawing.Color.White
        Me.lblBrandTitle.Location = New System.Drawing.Point(62, 16)
        Me.lblBrandTitle.Name = "lblBrandTitle"
        Me.lblBrandTitle.Size = New System.Drawing.Size(107, 30)
        Me.lblBrandTitle.TabIndex = 1
        Me.lblBrandTitle.Text = "RentFlow"
        '
        'pnlUserInfo
        '
        Me.pnlUserInfo.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.pnlUserInfo.Controls.Add(Me.btnLogout)
        Me.pnlUserInfo.Controls.Add(Me.picUserAvatar)
        Me.pnlUserInfo.Controls.Add(Me.lblNamaUser)
        Me.pnlUserInfo.Controls.Add(Me.lblRoleUser)
        Me.pnlUserInfo.Location = New System.Drawing.Point(0, 64)
        Me.pnlUserInfo.Name = "pnlUserInfo"
        Me.pnlUserInfo.Size = New System.Drawing.Size(240, 64)
        Me.pnlUserInfo.TabIndex = 2
        '
        'picUserAvatar
        '
        Me.picUserAvatar.BackColor = System.Drawing.Color.Transparent
        Me.picUserAvatar.Location = New System.Drawing.Point(18, 13)
        Me.picUserAvatar.Name = "picUserAvatar"
        Me.picUserAvatar.Size = New System.Drawing.Size(38, 38)
        Me.picUserAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picUserAvatar.TabIndex = 0
        Me.picUserAvatar.TabStop = False
        '
        'lblNamaUser
        '
        Me.lblNamaUser.AutoEllipsis = True
        Me.lblNamaUser.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblNamaUser.ForeColor = System.Drawing.Color.White
        Me.lblNamaUser.Location = New System.Drawing.Point(62, 12)
        Me.lblNamaUser.Name = "lblNamaUser"
        Me.lblNamaUser.Size = New System.Drawing.Size(124, 20)
        Me.lblNamaUser.TabIndex = 1
        Me.lblNamaUser.Text = "Administrator"
        '
        'lblRoleUser
        '
        Me.lblRoleUser.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblRoleUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblRoleUser.Location = New System.Drawing.Point(62, 34)
        Me.lblRoleUser.Name = "lblRoleUser"
        Me.lblRoleUser.Size = New System.Drawing.Size(124, 18)
        Me.lblRoleUser.TabIndex = 2
        Me.lblRoleUser.Text = "Admin"
        '
        'btnMenuDashboard
        '
        Me.btnMenuDashboard.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnMenuDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuDashboard.FlatAppearance.BorderSize = 0
        Me.btnMenuDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuDashboard.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnMenuDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuDashboard.IconChar = FontAwesome.Sharp.IconChar.ChartPie
        Me.btnMenuDashboard.IconColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuDashboard.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnMenuDashboard.IconSize = 20
        Me.btnMenuDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuDashboard.Location = New System.Drawing.Point(0, 140)
        Me.btnMenuDashboard.Name = "btnMenuDashboard"
        Me.btnMenuDashboard.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuDashboard.Size = New System.Drawing.Size(240, 46)
        Me.btnMenuDashboard.TabIndex = 3
        Me.btnMenuDashboard.Text = "   Dashboard"
        Me.btnMenuDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnMenuDashboard.UseVisualStyleBackColor = False
        '
        'btnMenuKendaraan
        '
        Me.btnMenuKendaraan.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnMenuKendaraan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuKendaraan.FlatAppearance.BorderSize = 0
        Me.btnMenuKendaraan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuKendaraan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnMenuKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuKendaraan.IconChar = FontAwesome.Sharp.IconChar.Car
        Me.btnMenuKendaraan.IconColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuKendaraan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnMenuKendaraan.IconSize = 20
        Me.btnMenuKendaraan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuKendaraan.Location = New System.Drawing.Point(0, 186)
        Me.btnMenuKendaraan.Name = "btnMenuKendaraan"
        Me.btnMenuKendaraan.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuKendaraan.Size = New System.Drawing.Size(240, 46)
        Me.btnMenuKendaraan.TabIndex = 4
        Me.btnMenuKendaraan.Text = "   Kendaraan"
        Me.btnMenuKendaraan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuKendaraan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnMenuKendaraan.UseVisualStyleBackColor = False
        '
        'btnMenuPelanggan
        '
        Me.btnMenuPelanggan.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnMenuPelanggan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuPelanggan.FlatAppearance.BorderSize = 0
        Me.btnMenuPelanggan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuPelanggan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnMenuPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuPelanggan.IconChar = FontAwesome.Sharp.IconChar.Users
        Me.btnMenuPelanggan.IconColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuPelanggan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnMenuPelanggan.IconSize = 20
        Me.btnMenuPelanggan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuPelanggan.Location = New System.Drawing.Point(0, 232)
        Me.btnMenuPelanggan.Name = "btnMenuPelanggan"
        Me.btnMenuPelanggan.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuPelanggan.Size = New System.Drawing.Size(240, 46)
        Me.btnMenuPelanggan.TabIndex = 5
        Me.btnMenuPelanggan.Text = "   Pelanggan"
        Me.btnMenuPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuPelanggan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnMenuPelanggan.UseVisualStyleBackColor = False
        '
        'btnMenuSopir
        '
        Me.btnMenuSopir.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnMenuSopir.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuSopir.FlatAppearance.BorderSize = 0
        Me.btnMenuSopir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuSopir.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnMenuSopir.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuSopir.IconChar = FontAwesome.Sharp.IconChar.IdCard
        Me.btnMenuSopir.IconColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuSopir.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnMenuSopir.IconSize = 20
        Me.btnMenuSopir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuSopir.Location = New System.Drawing.Point(0, 278)
        Me.btnMenuSopir.Name = "btnMenuSopir"
        Me.btnMenuSopir.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuSopir.Size = New System.Drawing.Size(240, 46)
        Me.btnMenuSopir.TabIndex = 6
        Me.btnMenuSopir.Text = "   Sopir"
        Me.btnMenuSopir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuSopir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnMenuSopir.UseVisualStyleBackColor = False
        '
        'btnMenuTransaksi
        '
        Me.btnMenuTransaksi.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnMenuTransaksi.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuTransaksi.FlatAppearance.BorderSize = 0
        Me.btnMenuTransaksi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuTransaksi.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnMenuTransaksi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuTransaksi.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar
        Me.btnMenuTransaksi.IconColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuTransaksi.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnMenuTransaksi.IconSize = 20
        Me.btnMenuTransaksi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuTransaksi.Location = New System.Drawing.Point(0, 324)
        Me.btnMenuTransaksi.Name = "btnMenuTransaksi"
        Me.btnMenuTransaksi.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuTransaksi.Size = New System.Drawing.Size(240, 46)
        Me.btnMenuTransaksi.TabIndex = 7
        Me.btnMenuTransaksi.Text = "   Transaksi Sewa"
        Me.btnMenuTransaksi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuTransaksi.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnMenuTransaksi.UseVisualStyleBackColor = False
        '
        'btnMenuJadwal
        '
        Me.btnMenuJadwal.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnMenuJadwal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuJadwal.FlatAppearance.BorderSize = 0
        Me.btnMenuJadwal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuJadwal.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnMenuJadwal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuJadwal.IconChar = FontAwesome.Sharp.IconChar.CalendarDays
        Me.btnMenuJadwal.IconColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuJadwal.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnMenuJadwal.IconSize = 20
        Me.btnMenuJadwal.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuJadwal.Location = New System.Drawing.Point(0, 370)
        Me.btnMenuJadwal.Name = "btnMenuJadwal"
        Me.btnMenuJadwal.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuJadwal.Size = New System.Drawing.Size(240, 46)
        Me.btnMenuJadwal.TabIndex = 8
        Me.btnMenuJadwal.Text = "   Jadwal Armada"
        Me.btnMenuJadwal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuJadwal.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnMenuJadwal.UseVisualStyleBackColor = False
        '
        'btnMenuOperasional
        '
        Me.btnMenuOperasional.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnMenuOperasional.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuOperasional.FlatAppearance.BorderSize = 0
        Me.btnMenuOperasional.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuOperasional.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnMenuOperasional.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuOperasional.IconChar = FontAwesome.Sharp.IconChar.ScrewdriverWrench
        Me.btnMenuOperasional.IconColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuOperasional.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnMenuOperasional.IconSize = 20
        Me.btnMenuOperasional.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuOperasional.Location = New System.Drawing.Point(0, 416)
        Me.btnMenuOperasional.Name = "btnMenuOperasional"
        Me.btnMenuOperasional.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuOperasional.Size = New System.Drawing.Size(240, 46)
        Me.btnMenuOperasional.TabIndex = 9
        Me.btnMenuOperasional.Text = "   Operasional"
        Me.btnMenuOperasional.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuOperasional.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnMenuOperasional.UseVisualStyleBackColor = False
        '
        'btnMenuLaporan
        '
        Me.btnMenuLaporan.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnMenuLaporan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuLaporan.FlatAppearance.BorderSize = 0
        Me.btnMenuLaporan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuLaporan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnMenuLaporan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuLaporan.IconChar = FontAwesome.Sharp.IconChar.ChartLine
        Me.btnMenuLaporan.IconColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuLaporan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnMenuLaporan.IconSize = 20
        Me.btnMenuLaporan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuLaporan.Location = New System.Drawing.Point(0, 462)
        Me.btnMenuLaporan.Name = "btnMenuLaporan"
        Me.btnMenuLaporan.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuLaporan.Size = New System.Drawing.Size(240, 46)
        Me.btnMenuLaporan.TabIndex = 10
        Me.btnMenuLaporan.Text = "   Laporan"
        Me.btnMenuLaporan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuLaporan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnMenuLaporan.UseVisualStyleBackColor = False
        '
        'btnMenuPengguna
        '
        Me.btnMenuPengguna.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnMenuPengguna.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuPengguna.FlatAppearance.BorderSize = 0
        Me.btnMenuPengguna.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuPengguna.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnMenuPengguna.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuPengguna.IconChar = FontAwesome.Sharp.IconChar.UserShield
        Me.btnMenuPengguna.IconColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuPengguna.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnMenuPengguna.IconSize = 20
        Me.btnMenuPengguna.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuPengguna.Location = New System.Drawing.Point(0, 508)
        Me.btnMenuPengguna.Name = "btnMenuPengguna"
        Me.btnMenuPengguna.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuPengguna.Size = New System.Drawing.Size(240, 46)
        Me.btnMenuPengguna.TabIndex = 11
        Me.btnMenuPengguna.Text = "   Pengguna"
        Me.btnMenuPengguna.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuPengguna.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnMenuPengguna.UseVisualStyleBackColor = False
        '
        'btnMenuPromo
        '
        Me.btnMenuPromo.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnMenuPromo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuPromo.FlatAppearance.BorderSize = 0
        Me.btnMenuPromo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuPromo.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnMenuPromo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuPromo.IconChar = FontAwesome.Sharp.IconChar.Tags
        Me.btnMenuPromo.IconColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.btnMenuPromo.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnMenuPromo.IconSize = 20
        Me.btnMenuPromo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuPromo.Location = New System.Drawing.Point(0, 554)
        Me.btnMenuPromo.Name = "btnMenuPromo"
        Me.btnMenuPromo.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuPromo.Size = New System.Drawing.Size(240, 46)
        Me.btnMenuPromo.TabIndex = 12
        Me.btnMenuPromo.Text = "   Kode Promo"
        Me.btnMenuPromo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuPromo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnMenuPromo.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnLogout.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnLogout.IconChar = FontAwesome.Sharp.IconChar.RightFromBracket
        Me.btnLogout.IconColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnLogout.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnLogout.IconSize = 17
        Me.btnLogout.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnLogout.Location = New System.Drawing.Point(192, 14)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Padding = New System.Windows.Forms.Padding(0)
        Me.btnLogout.Size = New System.Drawing.Size(36, 36)
        Me.btnLogout.TabIndex = 3
        Me.btnLogout.Text = ""
        Me.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.White
        Me.pnlHeader.Controls.Add(Me.lblSubjudulHalaman)
        Me.pnlHeader.Controls.Add(Me.lblJudulHalaman)
        Me.pnlHeader.Controls.Add(Me.lblJamOperasional)
        Me.pnlHeader.Controls.Add(Me.pnlHeaderBorder)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(240, 24)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1024, 68)
        Me.pnlHeader.TabIndex = 2
        '
        'lblJudulHalaman
        '
        Me.lblJudulHalaman.AutoSize = True
        Me.lblJudulHalaman.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudulHalaman.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblJudulHalaman.Location = New System.Drawing.Point(24, 10)
        Me.lblJudulHalaman.Name = "lblJudulHalaman"
        Me.lblJudulHalaman.Size = New System.Drawing.Size(111, 28)
        Me.lblJudulHalaman.TabIndex = 0
        Me.lblJudulHalaman.Text = "Dashboard"
        Me.lblJudulHalaman.UseMnemonic = False
        '
        'lblSubjudulHalaman
        '
        Me.lblSubjudulHalaman.AutoSize = True
        Me.lblSubjudulHalaman.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblSubjudulHalaman.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblSubjudulHalaman.Location = New System.Drawing.Point(26, 40)
        Me.lblSubjudulHalaman.Name = "lblSubjudulHalaman"
        Me.lblSubjudulHalaman.Size = New System.Drawing.Size(392, 15)
        Me.lblSubjudulHalaman.TabIndex = 3
        Me.lblSubjudulHalaman.Text = "Ringkasan ketersediaan armada, grafik pendapatan, dan jadwal pengembalian aktif"
        Me.lblSubjudulHalaman.UseMnemonic = False
        '
        'lblJamOperasional
        '
        Me.lblJamOperasional.Dock = System.Windows.Forms.DockStyle.Right
        Me.lblJamOperasional.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJamOperasional.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblJamOperasional.Location = New System.Drawing.Point(714, 0)
        Me.lblJamOperasional.Name = "lblJamOperasional"
        Me.lblJamOperasional.Padding = New System.Windows.Forms.Padding(0, 0, 24, 0)
        Me.lblJamOperasional.Size = New System.Drawing.Size(310, 67)
        Me.lblJamOperasional.TabIndex = 1
        Me.lblJamOperasional.Text = "00:00:00"
        Me.lblJamOperasional.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnlHeaderBorder
        '
        Me.pnlHeaderBorder.BackColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlHeaderBorder.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlHeaderBorder.Location = New System.Drawing.Point(0, 67)
        Me.pnlHeaderBorder.Name = "pnlHeaderBorder"
        Me.pnlHeaderBorder.Size = New System.Drawing.Size(1024, 1)
        Me.pnlHeaderBorder.TabIndex = 2
        '
        'stsBawah
        '
        Me.stsBawah.BackColor = System.Drawing.Color.White
        Me.stsBawah.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblStatusDb, Me.lblPemisahStatus, Me.lblInfoShift})
        Me.stsBawah.Location = New System.Drawing.Point(0, 699)
        Me.stsBawah.Name = "stsBawah"
        Me.stsBawah.Size = New System.Drawing.Size(1264, 22)
        Me.stsBawah.TabIndex = 3
        Me.stsBawah.Text = "StatusStrip"
        '
        'lblStatusDb
        '
        Me.lblStatusDb.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatusDb.ForeColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.lblStatusDb.Name = "lblStatusDb"
        Me.lblStatusDb.Size = New System.Drawing.Size(203, 17)
        Me.lblStatusDb.Text = "Terhubung ke Supabase PostgreSQL"
        '
        'lblPemisahStatus
        '
        Me.lblPemisahStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.lblPemisahStatus.Name = "lblPemisahStatus"
        Me.lblPemisahStatus.Size = New System.Drawing.Size(14, 17)
        Me.lblPemisahStatus.Text = "|"
        '
        'lblInfoShift
        '
        Me.lblInfoShift.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular)
        Me.lblInfoShift.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblInfoShift.Name = "lblInfoShift"
        Me.lblInfoShift.Size = New System.Drawing.Size(102, 17)
        Me.lblInfoShift.Text = "Shift Operasional"
        '
        'pnlContent
        '
        Me.pnlContent.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(240, 84)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Padding = New System.Windows.Forms.Padding(24)
        Me.pnlContent.Size = New System.Drawing.Size(1024, 615)
        Me.pnlContent.TabIndex = 4
        '
        'tmrJam
        '
        Me.tmrJam.Enabled = True
        Me.tmrJam.Interval = 1000
        '
        'FrmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1264, 721)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.stsBawah)
        Me.Controls.Add(Me.mnuUtama)
        Me.MainMenuStrip = Me.mnuUtama
        Me.MinimumSize = New System.Drawing.Size(860, 520)
        Me.Name = "FrmMain"
        Me.Size = New System.Drawing.Size(1280, 760)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "RentFlow - Sistem Manajemen Rental Kendaraan"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.mnuUtama.ResumeLayout(False)
        Me.mnuUtama.PerformLayout()
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlBrand.ResumeLayout(False)
        Me.pnlBrand.PerformLayout()
        CType(Me.picBrandLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlUserInfo.ResumeLayout(False)
        CType(Me.picUserAvatar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.stsBawah.ResumeLayout(False)
        Me.stsBawah.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents mnuUtama As System.Windows.Forms.MenuStrip
    Friend WithEvents mnuNavigasi As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuItemDashboard As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuItemKendaraan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuItemPelanggan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuItemSopir As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuItemTransaksi As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuItemJadwal As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuItemOperasional As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuItemLaporan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuItemPromo As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuKeamanan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuItemKunciAplikasi As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuItemLogout As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents pnlSidebar As System.Windows.Forms.Panel
    Friend WithEvents pnlIndikatorAktif As System.Windows.Forms.Panel
    Friend WithEvents pnlBrand As System.Windows.Forms.Panel
    Friend WithEvents picBrandLogo As System.Windows.Forms.PictureBox
    Friend WithEvents lblBrandTitle As System.Windows.Forms.Label
    Friend WithEvents pnlUserInfo As System.Windows.Forms.Panel
    Friend WithEvents picUserAvatar As System.Windows.Forms.PictureBox
    Friend WithEvents lblNamaUser As System.Windows.Forms.Label
    Friend WithEvents lblRoleUser As System.Windows.Forms.Label
    Friend WithEvents btnMenuDashboard As FontAwesome.Sharp.IconButton
    Friend WithEvents btnMenuKendaraan As FontAwesome.Sharp.IconButton
    Friend WithEvents btnMenuPelanggan As FontAwesome.Sharp.IconButton
    Friend WithEvents btnMenuSopir As FontAwesome.Sharp.IconButton
    Friend WithEvents btnMenuTransaksi As FontAwesome.Sharp.IconButton
    Friend WithEvents btnMenuJadwal As FontAwesome.Sharp.IconButton
    Friend WithEvents btnMenuOperasional As FontAwesome.Sharp.IconButton
    Friend WithEvents btnMenuLaporan As FontAwesome.Sharp.IconButton
    Friend WithEvents btnMenuPengguna As FontAwesome.Sharp.IconButton
    Friend WithEvents btnMenuPromo As FontAwesome.Sharp.IconButton
    Friend WithEvents btnLogout As FontAwesome.Sharp.IconButton
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudulHalaman As System.Windows.Forms.Label
    Friend WithEvents lblSubjudulHalaman As System.Windows.Forms.Label
    Friend WithEvents lblJamOperasional As System.Windows.Forms.Label
    Friend WithEvents pnlHeaderBorder As System.Windows.Forms.Panel
    Friend WithEvents stsBawah As System.Windows.Forms.StatusStrip
    Friend WithEvents lblStatusDb As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblPemisahStatus As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblInfoShift As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents tmrJam As System.Windows.Forms.Timer

End Class

