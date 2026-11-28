Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcCustomers
    Inherits System.Windows.Forms.UserControl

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
        Me.pnlToolbar = New Global.RentFlow.RoundedPanel()
        Me.flpTombolAksi = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnTambahPelanggan = New Global.RentFlow.RoundedButton()
        Me.btnEditPelanggan = New Global.RentFlow.RoundedButton()
        Me.btnHapusPelanggan = New Global.RentFlow.RoundedButton()
        Me.btnRefreshPelanggan = New Global.RentFlow.RoundedButton()
        Me.flpFilterKiri = New System.Windows.Forms.FlowLayoutPanel()
        Me.txtCariPelanggan = New Global.RentFlow.ModernTextBox()
        Me.pnlSpacer = New System.Windows.Forms.Panel()
        Me.pnlDetailPelanggan = New Global.RentFlow.RoundedPanel()
        Me.btnDetailIdentitas = New Global.RentFlow.RoundedButton()
        Me.lblDetailAlamat = New System.Windows.Forms.Label()
        Me.lblDetailEmail = New System.Windows.Forms.Label()
        Me.pnlPemisahDetail = New System.Windows.Forms.Panel()
        Me.pnlInfoPelangganContainer = New Global.RentFlow.RoundedPanel()
        Me.tblInfoPelanggan = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlInfoTelepon = New System.Windows.Forms.Panel()
        Me.lblNilaiTelepon = New System.Windows.Forms.Label()
        Me.lblCaptionTelepon = New System.Windows.Forms.Label()
        Me.pnlPemisahInfo = New System.Windows.Forms.Panel()
        Me.pnlInfoTotalSewa = New System.Windows.Forms.Panel()
        Me.lblNilaiTotalSewa = New System.Windows.Forms.Label()
        Me.lblCaptionTotalSewa = New System.Windows.Forms.Label()
        Me.lblDetailNikSim = New System.Windows.Forms.Label()
        Me.lblDetailNamaPelanggan = New System.Windows.Forms.Label()
        Me.pnlBingkaiIdentitas = New Global.RentFlow.RoundedPanel()
        Me.picPreviewIdentitas = New System.Windows.Forms.PictureBox()
        Me.lblJudulDetailPelanggan = New System.Windows.Forms.Label()
        Me.pnlSpacerKanan = New System.Windows.Forms.Panel()
        Me.pnlGridContainer = New Global.RentFlow.RoundedPanel()
        Me.dgvPelanggan = New System.Windows.Forms.DataGridView()
        Me.pnlToolbar.SuspendLayout()
        Me.flpTombolAksi.SuspendLayout()
        Me.flpFilterKiri.SuspendLayout()
        Me.pnlDetailPelanggan.SuspendLayout()
        Me.pnlInfoPelangganContainer.SuspendLayout()
        Me.tblInfoPelanggan.SuspendLayout()
        Me.pnlInfoTelepon.SuspendLayout()
        Me.pnlInfoTotalSewa.SuspendLayout()
        Me.pnlBingkaiIdentitas.SuspendLayout()
        CType(Me.picPreviewIdentitas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlGridContainer.SuspendLayout()
        CType(Me.dgvPelanggan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlToolbar
        '
        Me.pnlToolbar.AccentLeftWidth = 0
        Me.pnlToolbar.BackColor = System.Drawing.Color.White
        Me.pnlToolbar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlToolbar.BorderThickness = 1
        Me.pnlToolbar.Controls.Add(Me.flpTombolAksi)
        Me.pnlToolbar.Controls.Add(Me.flpFilterKiri)
        Me.pnlToolbar.CornerRadius = 12
        Me.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlToolbar.Location = New System.Drawing.Point(0, 0)
        Me.pnlToolbar.Name = "pnlToolbar"
        Me.pnlToolbar.Padding = New System.Windows.Forms.Padding(12, 6, 12, 6)
        Me.pnlToolbar.Size = New System.Drawing.Size(980, 58)
        Me.pnlToolbar.TabIndex = 0
        '
        'flpFilterKiri
        '
        Me.flpFilterKiri.AutoSize = True
        Me.flpFilterKiri.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpFilterKiri.BackColor = System.Drawing.Color.White
        Me.flpFilterKiri.Controls.Add(Me.txtCariPelanggan)
        Me.flpFilterKiri.Dock = System.Windows.Forms.DockStyle.Left
        Me.flpFilterKiri.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
        Me.flpFilterKiri.Location = New System.Drawing.Point(12, 6)
        Me.flpFilterKiri.Margin = New System.Windows.Forms.Padding(0)
        Me.flpFilterKiri.Name = "flpFilterKiri"
        Me.flpFilterKiri.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.flpFilterKiri.Size = New System.Drawing.Size(290, 46)
        Me.flpFilterKiri.TabIndex = 0
        Me.flpFilterKiri.WrapContents = False
        '
        'txtCariPelanggan
        '
        Me.txtCariPelanggan.BackColor = System.Drawing.Color.White
        Me.txtCariPelanggan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtCariPelanggan.CornerRadius = 8
        Me.txtCariPelanggan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtCariPelanggan.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCariPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtCariPelanggan.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass
        Me.txtCariPelanggan.IconColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.txtCariPelanggan.Location = New System.Drawing.Point(0, 7)
        Me.txtCariPelanggan.Margin = New System.Windows.Forms.Padding(0, 1, 0, 0)
        Me.txtCariPelanggan.Name = "txtCariPelanggan"
        Me.txtCariPelanggan.PlaceholderText = "NIK/SIM, nama lengkap, atau no telepon..."
        Me.txtCariPelanggan.Size = New System.Drawing.Size(285, 32)
        Me.txtCariPelanggan.TabIndex = 0
        '
        'flpTombolAksi
        '
        Me.flpTombolAksi.AutoSize = True
        Me.flpTombolAksi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpTombolAksi.BackColor = System.Drawing.Color.White
        Me.flpTombolAksi.Controls.Add(Me.btnTambahPelanggan)
        Me.flpTombolAksi.Controls.Add(Me.btnEditPelanggan)
        Me.flpTombolAksi.Controls.Add(Me.btnHapusPelanggan)
        Me.flpTombolAksi.Controls.Add(Me.btnRefreshPelanggan)
        Me.flpTombolAksi.Dock = System.Windows.Forms.DockStyle.Right
        Me.flpTombolAksi.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
        Me.flpTombolAksi.Location = New System.Drawing.Point(572, 6)
        Me.flpTombolAksi.Margin = New System.Windows.Forms.Padding(0)
        Me.flpTombolAksi.Name = "flpTombolAksi"
        Me.flpTombolAksi.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.flpTombolAksi.Size = New System.Drawing.Size(394, 46)
        Me.flpTombolAksi.TabIndex = 1
        Me.flpTombolAksi.WrapContents = False
        '
        'btnTambahPelanggan
        '
        Me.btnTambahPelanggan.AutoSize = False
        Me.btnTambahPelanggan.BackColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnTambahPelanggan.BorderColor = System.Drawing.Color.Transparent
        Me.btnTambahPelanggan.BorderThickness = 0
        Me.btnTambahPelanggan.CornerRadius = 8
        Me.btnTambahPelanggan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambahPelanggan.FlatAppearance.BorderSize = 0
        Me.btnTambahPelanggan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambahPelanggan.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnTambahPelanggan.ForeColor = System.Drawing.Color.White
        Me.btnTambahPelanggan.IconChar = FontAwesome.Sharp.IconChar.UserPlus
        Me.btnTambahPelanggan.IconColor = System.Drawing.Color.White
        Me.btnTambahPelanggan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnTambahPelanggan.IconSize = 14
        Me.btnTambahPelanggan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTambahPelanggan.Location = New System.Drawing.Point(4, 6)
        Me.btnTambahPelanggan.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnTambahPelanggan.Name = "btnTambahPelanggan"
        Me.btnTambahPelanggan.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnTambahPelanggan.Size = New System.Drawing.Size(102, 34)
        Me.btnTambahPelanggan.TabIndex = 0
        Me.btnTambahPelanggan.Text = " Tambah"
        Me.btnTambahPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnTambahPelanggan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnTambahPelanggan.UseVisualStyleBackColor = False
        '
        'btnEditPelanggan
        '
        Me.btnEditPelanggan.AutoSize = False
        Me.btnEditPelanggan.BackColor = System.Drawing.Color.White
        Me.btnEditPelanggan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnEditPelanggan.BorderThickness = 1
        Me.btnEditPelanggan.CornerRadius = 8
        Me.btnEditPelanggan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEditPelanggan.FlatAppearance.BorderSize = 0
        Me.btnEditPelanggan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEditPelanggan.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnEditPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnEditPelanggan.IconChar = FontAwesome.Sharp.IconChar.UserPen
        Me.btnEditPelanggan.IconColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnEditPelanggan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnEditPelanggan.IconSize = 14
        Me.btnEditPelanggan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnEditPelanggan.Location = New System.Drawing.Point(110, 6)
        Me.btnEditPelanggan.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnEditPelanggan.Name = "btnEditPelanggan"
        Me.btnEditPelanggan.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnEditPelanggan.Size = New System.Drawing.Size(86, 34)
        Me.btnEditPelanggan.TabIndex = 1
        Me.btnEditPelanggan.Text = " Edit"
        Me.btnEditPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnEditPelanggan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnEditPelanggan.UseVisualStyleBackColor = False
        '
        'btnHapusPelanggan
        '
        Me.btnHapusPelanggan.AutoSize = False
        Me.btnHapusPelanggan.BackColor = System.Drawing.Color.White
        Me.btnHapusPelanggan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(194, Byte), Integer), CType(CType(194, Byte), Integer))
        Me.btnHapusPelanggan.BorderThickness = 1
        Me.btnHapusPelanggan.CornerRadius = 8
        Me.btnHapusPelanggan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHapusPelanggan.FlatAppearance.BorderSize = 0
        Me.btnHapusPelanggan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapusPelanggan.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnHapusPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.btnHapusPelanggan.IconChar = FontAwesome.Sharp.IconChar.Trash
        Me.btnHapusPelanggan.IconColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.btnHapusPelanggan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnHapusPelanggan.IconSize = 14
        Me.btnHapusPelanggan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnHapusPelanggan.Location = New System.Drawing.Point(200, 6)
        Me.btnHapusPelanggan.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnHapusPelanggan.Name = "btnHapusPelanggan"
        Me.btnHapusPelanggan.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnHapusPelanggan.Size = New System.Drawing.Size(94, 34)
        Me.btnHapusPelanggan.TabIndex = 2
        Me.btnHapusPelanggan.Text = " Hapus"
        Me.btnHapusPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnHapusPelanggan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnHapusPelanggan.UseVisualStyleBackColor = False
        '
        'btnRefreshPelanggan
        '
        Me.btnRefreshPelanggan.AutoSize = False
        Me.btnRefreshPelanggan.BackColor = System.Drawing.Color.White
        Me.btnRefreshPelanggan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnRefreshPelanggan.BorderThickness = 1
        Me.btnRefreshPelanggan.CornerRadius = 8
        Me.btnRefreshPelanggan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefreshPelanggan.FlatAppearance.BorderSize = 0
        Me.btnRefreshPelanggan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefreshPelanggan.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnRefreshPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.btnRefreshPelanggan.IconChar = FontAwesome.Sharp.IconChar.ArrowsRotate
        Me.btnRefreshPelanggan.IconColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.btnRefreshPelanggan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnRefreshPelanggan.IconSize = 14
        Me.btnRefreshPelanggan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefreshPelanggan.Location = New System.Drawing.Point(298, 6)
        Me.btnRefreshPelanggan.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnRefreshPelanggan.Name = "btnRefreshPelanggan"
        Me.btnRefreshPelanggan.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnRefreshPelanggan.Size = New System.Drawing.Size(96, 34)
        Me.btnRefreshPelanggan.TabIndex = 3
        Me.btnRefreshPelanggan.Text = " Refresh"
        Me.btnRefreshPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnRefreshPelanggan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnRefreshPelanggan.UseVisualStyleBackColor = False
        '
        'pnlSpacer
        '
        Me.pnlSpacer.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSpacer.Location = New System.Drawing.Point(0, 58)
        Me.pnlSpacer.Name = "pnlSpacer"
        Me.pnlSpacer.Size = New System.Drawing.Size(980, 12)
        Me.pnlSpacer.TabIndex = 1
        '
        'pnlDetailPelanggan
        '
        Me.pnlDetailPelanggan.AccentLeftWidth = 0
        Me.pnlDetailPelanggan.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlDetailPelanggan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlDetailPelanggan.BorderThickness = 1
        Me.pnlDetailPelanggan.Controls.Add(Me.btnDetailIdentitas)
        Me.pnlDetailPelanggan.Controls.Add(Me.lblDetailAlamat)
        Me.pnlDetailPelanggan.Controls.Add(Me.lblDetailEmail)
        Me.pnlDetailPelanggan.Controls.Add(Me.pnlPemisahDetail)
        Me.pnlDetailPelanggan.Controls.Add(Me.pnlInfoPelangganContainer)
        Me.pnlDetailPelanggan.Controls.Add(Me.lblDetailNikSim)
        Me.pnlDetailPelanggan.Controls.Add(Me.lblDetailNamaPelanggan)
        Me.pnlDetailPelanggan.Controls.Add(Me.pnlBingkaiIdentitas)
        Me.pnlDetailPelanggan.Controls.Add(Me.lblJudulDetailPelanggan)
        Me.pnlDetailPelanggan.CornerRadius = 12
        Me.pnlDetailPelanggan.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlDetailPelanggan.Location = New System.Drawing.Point(704, 70)
        Me.pnlDetailPelanggan.Name = "pnlDetailPelanggan"
        Me.pnlDetailPelanggan.Padding = New System.Windows.Forms.Padding(14)
        Me.pnlDetailPelanggan.Size = New System.Drawing.Size(276, 550)
        Me.pnlDetailPelanggan.TabIndex = 2
        '
        'lblJudulDetailPelanggan
        '
        Me.lblJudulDetailPelanggan.AutoSize = True
        Me.lblJudulDetailPelanggan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblJudulDetailPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.lblJudulDetailPelanggan.Location = New System.Drawing.Point(14, 12)
        Me.lblJudulDetailPelanggan.Name = "lblJudulDetailPelanggan"
        Me.lblJudulDetailPelanggan.Size = New System.Drawing.Size(124, 17)
        Me.lblJudulDetailPelanggan.TabIndex = 0
        Me.lblJudulDetailPelanggan.Text = "Pratinjau Identitas"
        '
        'pnlBingkaiIdentitas
        '
        Me.pnlBingkaiIdentitas.AccentLeftWidth = 0
        Me.pnlBingkaiIdentitas.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.pnlBingkaiIdentitas.BorderColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlBingkaiIdentitas.BorderThickness = 1
        Me.pnlBingkaiIdentitas.Controls.Add(Me.picPreviewIdentitas)
        Me.pnlBingkaiIdentitas.CornerRadius = 10
        Me.pnlBingkaiIdentitas.Location = New System.Drawing.Point(14, 38)
        Me.pnlBingkaiIdentitas.Name = "pnlBingkaiIdentitas"
        Me.pnlBingkaiIdentitas.Padding = New System.Windows.Forms.Padding(2)
        Me.pnlBingkaiIdentitas.Size = New System.Drawing.Size(248, 148)
        Me.pnlBingkaiIdentitas.TabIndex = 1
        '
        'picPreviewIdentitas
        '
        Me.picPreviewIdentitas.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.picPreviewIdentitas.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picPreviewIdentitas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picPreviewIdentitas.Location = New System.Drawing.Point(2, 2)
        Me.picPreviewIdentitas.Name = "picPreviewIdentitas"
        Me.picPreviewIdentitas.Size = New System.Drawing.Size(244, 144)
        Me.picPreviewIdentitas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picPreviewIdentitas.TabIndex = 0
        Me.picPreviewIdentitas.TabStop = False
        '
        'lblDetailNamaPelanggan
        '
        Me.lblDetailNamaPelanggan.AutoEllipsis = True
        Me.lblDetailNamaPelanggan.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblDetailNamaPelanggan.ForeColor = System.Drawing.Color.White
        Me.lblDetailNamaPelanggan.Location = New System.Drawing.Point(14, 194)
        Me.lblDetailNamaPelanggan.Name = "lblDetailNamaPelanggan"
        Me.lblDetailNamaPelanggan.Size = New System.Drawing.Size(248, 23)
        Me.lblDetailNamaPelanggan.TabIndex = 2
        Me.lblDetailNamaPelanggan.Text = "Pilih pelanggan"
        '
        'lblDetailNikSim
        '
        Me.lblDetailNikSim.AutoEllipsis = True
        Me.lblDetailNikSim.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Regular)
        Me.lblDetailNikSim.ForeColor = System.Drawing.Color.FromArgb(CType(CType(184, Byte), Integer), CType(CType(171, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblDetailNikSim.Location = New System.Drawing.Point(14, 218)
        Me.lblDetailNikSim.Name = "lblDetailNikSim"
        Me.lblDetailNikSim.Size = New System.Drawing.Size(248, 18)
        Me.lblDetailNikSim.TabIndex = 3
        Me.lblDetailNikSim.Text = "NIK/SIM: -"
        '
        'pnlInfoPelangganContainer
        '
        Me.pnlInfoPelangganContainer.AccentLeftWidth = 0
        Me.pnlInfoPelangganContainer.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.pnlInfoPelangganContainer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlInfoPelangganContainer.BorderThickness = 1
        Me.pnlInfoPelangganContainer.Controls.Add(Me.tblInfoPelanggan)
        Me.pnlInfoPelangganContainer.CornerRadius = 8
        Me.pnlInfoPelangganContainer.Location = New System.Drawing.Point(14, 244)
        Me.pnlInfoPelangganContainer.Name = "pnlInfoPelangganContainer"
        Me.pnlInfoPelangganContainer.Padding = New System.Windows.Forms.Padding(2)
        Me.pnlInfoPelangganContainer.Size = New System.Drawing.Size(248, 48)
        Me.pnlInfoPelangganContainer.TabIndex = 4
        '
        'tblInfoPelanggan
        '
        Me.tblInfoPelanggan.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.tblInfoPelanggan.ColumnCount = 3
        Me.tblInfoPelanggan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.0!))
        Me.tblInfoPelanggan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 1.0!))
        Me.tblInfoPelanggan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42.0!))
        Me.tblInfoPelanggan.Controls.Add(Me.pnlInfoTelepon, 0, 0)
        Me.tblInfoPelanggan.Controls.Add(Me.pnlPemisahInfo, 1, 0)
        Me.tblInfoPelanggan.Controls.Add(Me.pnlInfoTotalSewa, 2, 0)
        Me.tblInfoPelanggan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblInfoPelanggan.Location = New System.Drawing.Point(2, 2)
        Me.tblInfoPelanggan.Name = "tblInfoPelanggan"
        Me.tblInfoPelanggan.RowCount = 1
        Me.tblInfoPelanggan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblInfoPelanggan.Size = New System.Drawing.Size(244, 44)
        Me.tblInfoPelanggan.TabIndex = 0
        '
        'pnlInfoTelepon
        '
        Me.pnlInfoTelepon.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.pnlInfoTelepon.Controls.Add(Me.lblNilaiTelepon)
        Me.pnlInfoTelepon.Controls.Add(Me.lblCaptionTelepon)
        Me.pnlInfoTelepon.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlInfoTelepon.Location = New System.Drawing.Point(0, 0)
        Me.pnlInfoTelepon.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlInfoTelepon.Name = "pnlInfoTelepon"
        Me.pnlInfoTelepon.Size = New System.Drawing.Size(141, 44)
        Me.pnlInfoTelepon.TabIndex = 0
        '
        'lblCaptionTelepon
        '
        Me.lblCaptionTelepon.BackColor = System.Drawing.Color.Transparent
        Me.lblCaptionTelepon.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblCaptionTelepon.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Regular)
        Me.lblCaptionTelepon.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblCaptionTelepon.Location = New System.Drawing.Point(0, 0)
        Me.lblCaptionTelepon.Name = "lblCaptionTelepon"
        Me.lblCaptionTelepon.Size = New System.Drawing.Size(141, 17)
        Me.lblCaptionTelepon.TabIndex = 0
        Me.lblCaptionTelepon.Text = "No. Telepon"
        Me.lblCaptionTelepon.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'lblNilaiTelepon
        '
        Me.lblNilaiTelepon.AutoEllipsis = True
        Me.lblNilaiTelepon.BackColor = System.Drawing.Color.Transparent
        Me.lblNilaiTelepon.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNilaiTelepon.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblNilaiTelepon.ForeColor = System.Drawing.Color.White
        Me.lblNilaiTelepon.Location = New System.Drawing.Point(0, 17)
        Me.lblNilaiTelepon.Name = "lblNilaiTelepon"
        Me.lblNilaiTelepon.Size = New System.Drawing.Size(141, 27)
        Me.lblNilaiTelepon.TabIndex = 1
        Me.lblNilaiTelepon.Text = "-"
        Me.lblNilaiTelepon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlPemisahInfo
        '
        Me.pnlPemisahInfo.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlPemisahInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPemisahInfo.Location = New System.Drawing.Point(141, 8)
        Me.pnlPemisahInfo.Margin = New System.Windows.Forms.Padding(0, 8, 0, 8)
        Me.pnlPemisahInfo.Name = "pnlPemisahInfo"
        Me.pnlPemisahInfo.Size = New System.Drawing.Size(1, 28)
        Me.pnlPemisahInfo.TabIndex = 1
        '
        'pnlInfoTotalSewa
        '
        Me.pnlInfoTotalSewa.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.pnlInfoTotalSewa.Controls.Add(Me.lblNilaiTotalSewa)
        Me.pnlInfoTotalSewa.Controls.Add(Me.lblCaptionTotalSewa)
        Me.pnlInfoTotalSewa.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlInfoTotalSewa.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlInfoTotalSewa.Location = New System.Drawing.Point(142, 0)
        Me.pnlInfoTotalSewa.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlInfoTotalSewa.Name = "pnlInfoTotalSewa"
        Me.pnlInfoTotalSewa.Size = New System.Drawing.Size(102, 44)
        Me.pnlInfoTotalSewa.TabIndex = 2
        '
        'lblCaptionTotalSewa
        '
        Me.lblCaptionTotalSewa.BackColor = System.Drawing.Color.Transparent
        Me.lblCaptionTotalSewa.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCaptionTotalSewa.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblCaptionTotalSewa.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Regular)
        Me.lblCaptionTotalSewa.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblCaptionTotalSewa.Location = New System.Drawing.Point(0, 0)
        Me.lblCaptionTotalSewa.Name = "lblCaptionTotalSewa"
        Me.lblCaptionTotalSewa.Size = New System.Drawing.Size(102, 17)
        Me.lblCaptionTotalSewa.TabIndex = 0
        Me.lblCaptionTotalSewa.Text = "Riwayat Sewa"
        Me.lblCaptionTotalSewa.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'lblNilaiTotalSewa
        '
        Me.lblNilaiTotalSewa.BackColor = System.Drawing.Color.Transparent
        Me.lblNilaiTotalSewa.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblNilaiTotalSewa.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNilaiTotalSewa.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblNilaiTotalSewa.ForeColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblNilaiTotalSewa.Location = New System.Drawing.Point(0, 17)
        Me.lblNilaiTotalSewa.Name = "lblNilaiTotalSewa"
        Me.lblNilaiTotalSewa.Size = New System.Drawing.Size(102, 27)
        Me.lblNilaiTotalSewa.TabIndex = 1
        Me.lblNilaiTotalSewa.Text = "-"
        Me.lblNilaiTotalSewa.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlPemisahDetail
        '
        Me.pnlPemisahDetail.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlPemisahDetail.Location = New System.Drawing.Point(14, 300)
        Me.pnlPemisahDetail.Name = "pnlPemisahDetail"
        Me.pnlPemisahDetail.Size = New System.Drawing.Size(248, 1)
        Me.pnlPemisahDetail.TabIndex = 5
        '
        'lblDetailEmail
        '
        Me.lblDetailEmail.AutoEllipsis = True
        Me.lblDetailEmail.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblDetailEmail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.lblDetailEmail.Location = New System.Drawing.Point(14, 308)
        Me.lblDetailEmail.Name = "lblDetailEmail"
        Me.lblDetailEmail.Size = New System.Drawing.Size(248, 18)
        Me.lblDetailEmail.TabIndex = 6
        Me.lblDetailEmail.Text = "Email: -"
        '
        'lblDetailAlamat
        '
        Me.lblDetailAlamat.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDetailAlamat.AutoEllipsis = True
        Me.lblDetailAlamat.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular)
        Me.lblDetailAlamat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblDetailAlamat.Location = New System.Drawing.Point(14, 329)
        Me.lblDetailAlamat.Name = "lblDetailAlamat"
        Me.lblDetailAlamat.Size = New System.Drawing.Size(248, 162)
        Me.lblDetailAlamat.TabIndex = 7
        Me.lblDetailAlamat.Text = "Alamat: -"
        '
        'btnDetailIdentitas
        '
        Me.btnDetailIdentitas.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDetailIdentitas.AutoSize = False
        Me.btnDetailIdentitas.BackColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnDetailIdentitas.BorderColor = System.Drawing.Color.Transparent
        Me.btnDetailIdentitas.BorderThickness = 0
        Me.btnDetailIdentitas.CornerRadius = 8
        Me.btnDetailIdentitas.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDetailIdentitas.FlatAppearance.BorderSize = 0
        Me.btnDetailIdentitas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDetailIdentitas.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDetailIdentitas.ForeColor = System.Drawing.Color.White
        Me.btnDetailIdentitas.IconChar = FontAwesome.Sharp.IconChar.Expand
        Me.btnDetailIdentitas.IconColor = System.Drawing.Color.White
        Me.btnDetailIdentitas.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnDetailIdentitas.IconSize = 14
        Me.btnDetailIdentitas.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDetailIdentitas.Location = New System.Drawing.Point(14, 500)
        Me.btnDetailIdentitas.Name = "btnDetailIdentitas"
        Me.btnDetailIdentitas.Padding = New System.Windows.Forms.Padding(56, 0, 0, 0)
        Me.btnDetailIdentitas.Size = New System.Drawing.Size(248, 36)
        Me.btnDetailIdentitas.TabIndex = 8
        Me.btnDetailIdentitas.Text = " Perbesar KTP/SIM"
        Me.btnDetailIdentitas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDetailIdentitas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnDetailIdentitas.UseVisualStyleBackColor = False
        '
        'pnlSpacerKanan
        '
        Me.pnlSpacerKanan.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.pnlSpacerKanan.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlSpacerKanan.Location = New System.Drawing.Point(692, 70)
        Me.pnlSpacerKanan.Name = "pnlSpacerKanan"
        Me.pnlSpacerKanan.Size = New System.Drawing.Size(12, 550)
        Me.pnlSpacerKanan.TabIndex = 3
        '
        'pnlGridContainer
        '
        Me.pnlGridContainer.AccentLeftWidth = 0
        Me.pnlGridContainer.BackColor = System.Drawing.Color.White
        Me.pnlGridContainer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlGridContainer.BorderThickness = 1
        Me.pnlGridContainer.Controls.Add(Me.dgvPelanggan)
        Me.pnlGridContainer.CornerRadius = 12
        Me.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGridContainer.Location = New System.Drawing.Point(0, 70)
        Me.pnlGridContainer.Name = "pnlGridContainer"
        Me.pnlGridContainer.Padding = New System.Windows.Forms.Padding(14)
        Me.pnlGridContainer.Size = New System.Drawing.Size(692, 550)
        Me.pnlGridContainer.TabIndex = 4
        '
        'dgvPelanggan
        '
        Me.dgvPelanggan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPelanggan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvPelanggan.Location = New System.Drawing.Point(14, 14)
        Me.dgvPelanggan.Name = "dgvPelanggan"
        Me.dgvPelanggan.ShowCellToolTips = True
        Me.dgvPelanggan.Size = New System.Drawing.Size(685, 522)
        Me.dgvPelanggan.TabIndex = 0
        '
        'UcCustomers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.Controls.Add(Me.pnlGridContainer)
        Me.Controls.Add(Me.pnlSpacerKanan)
        Me.Controls.Add(Me.pnlDetailPelanggan)
        Me.Controls.Add(Me.pnlSpacer)
        Me.Controls.Add(Me.pnlToolbar)
        Me.Name = "UcCustomers"
        Me.Size = New System.Drawing.Size(980, 620)
        Me.pnlToolbar.ResumeLayout(False)
        Me.pnlToolbar.PerformLayout()
        Me.flpTombolAksi.ResumeLayout(False)
        Me.flpFilterKiri.ResumeLayout(False)
        Me.flpFilterKiri.PerformLayout()
        Me.pnlDetailPelanggan.ResumeLayout(False)
        Me.pnlDetailPelanggan.PerformLayout()
        Me.pnlInfoPelangganContainer.ResumeLayout(False)
        Me.tblInfoPelanggan.ResumeLayout(False)
        Me.pnlInfoTelepon.ResumeLayout(False)
        Me.pnlInfoTotalSewa.ResumeLayout(False)
        Me.pnlBingkaiIdentitas.ResumeLayout(False)
        CType(Me.picPreviewIdentitas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlGridContainer.ResumeLayout(False)
        CType(Me.dgvPelanggan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlToolbar As Global.RentFlow.RoundedPanel
    Friend WithEvents flpFilterKiri As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents flpTombolAksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents txtCariPelanggan As Global.RentFlow.ModernTextBox
    Friend WithEvents btnRefreshPelanggan As Global.RentFlow.RoundedButton
    Friend WithEvents btnHapusPelanggan As Global.RentFlow.RoundedButton
    Friend WithEvents btnEditPelanggan As Global.RentFlow.RoundedButton
    Friend WithEvents btnTambahPelanggan As Global.RentFlow.RoundedButton
    Friend WithEvents pnlSpacer As System.Windows.Forms.Panel
    Friend WithEvents pnlDetailPelanggan As Global.RentFlow.RoundedPanel
    Friend WithEvents lblJudulDetailPelanggan As System.Windows.Forms.Label
    Friend WithEvents pnlBingkaiIdentitas As Global.RentFlow.RoundedPanel
    Friend WithEvents picPreviewIdentitas As System.Windows.Forms.PictureBox
    Friend WithEvents lblDetailNamaPelanggan As System.Windows.Forms.Label
    Friend WithEvents lblDetailNikSim As System.Windows.Forms.Label
    Friend WithEvents pnlInfoPelangganContainer As Global.RentFlow.RoundedPanel
    Friend WithEvents tblInfoPelanggan As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlInfoTelepon As System.Windows.Forms.Panel
    Friend WithEvents lblCaptionTelepon As System.Windows.Forms.Label
    Friend WithEvents lblNilaiTelepon As System.Windows.Forms.Label
    Friend WithEvents pnlPemisahInfo As System.Windows.Forms.Panel
    Friend WithEvents pnlInfoTotalSewa As System.Windows.Forms.Panel
    Friend WithEvents lblCaptionTotalSewa As System.Windows.Forms.Label
    Friend WithEvents lblNilaiTotalSewa As System.Windows.Forms.Label
    Friend WithEvents pnlPemisahDetail As System.Windows.Forms.Panel
    Friend WithEvents lblDetailEmail As System.Windows.Forms.Label
    Friend WithEvents lblDetailAlamat As System.Windows.Forms.Label
    Friend WithEvents btnDetailIdentitas As Global.RentFlow.RoundedButton
    Friend WithEvents pnlSpacerKanan As System.Windows.Forms.Panel
    Friend WithEvents pnlGridContainer As Global.RentFlow.RoundedPanel
    Friend WithEvents dgvPelanggan As System.Windows.Forms.DataGridView

End Class
