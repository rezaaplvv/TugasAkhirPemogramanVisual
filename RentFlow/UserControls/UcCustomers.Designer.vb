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
        Me.components = New System.ComponentModel.Container()
        Me.pnlToolbar = New Global.RentFlow.RoundedPanel()
        Me.flpTombolAksi = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnTambahPelanggan = New Global.RentFlow.RoundedButton()
        Me.btnEditPelanggan = New Global.RentFlow.RoundedButton()
        Me.btnHapusPelanggan = New Global.RentFlow.RoundedButton()
        Me.btnLihatRiwayat = New Global.RentFlow.RoundedButton()
        Me.btnChatPromoWa = New Global.RentFlow.RoundedButton()
        Me.btnRefreshPelanggan = New Global.RentFlow.RoundedButton()
        Me.flpFilterKiri = New System.Windows.Forms.FlowLayoutPanel()
        Me.txtCariPelanggan = New Global.RentFlow.ModernTextBox()
        Me.cboFilterPelanggan = New Global.RentFlow.ModernComboBox()
        Me.pnlSpacer = New System.Windows.Forms.Panel()
        Me.pnlGridContainer = New Global.RentFlow.RoundedPanel()
        Me.dgvPelanggan = New System.Windows.Forms.DataGridView()
        Me.pnlHeaderTabelPelanggan = New System.Windows.Forms.Panel()
        Me.lblRingkasanPelanggan = New System.Windows.Forms.Label()
        Me.lblJudulTabelPelanggan = New System.Windows.Forms.Label()
        Me.picJudulTabelPelanggan = New FontAwesome.Sharp.IconPictureBox()
        Me.cmsKlikKananPelanggan = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.mnuCtxEditPelanggan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCtxRiwayatSewa = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCtxChatPromoWa = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCtxSep = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuCtxRefresh = New System.Windows.Forms.ToolStripMenuItem()
        Me.pnlToolbar.SuspendLayout()
        Me.flpTombolAksi.SuspendLayout()
        Me.flpFilterKiri.SuspendLayout()
        Me.pnlGridContainer.SuspendLayout()
        CType(Me.dgvPelanggan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeaderTabelPelanggan.SuspendLayout()
        CType(Me.picJudulTabelPelanggan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.cmsKlikKananPelanggan.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlToolbar
        '
        Me.pnlToolbar.AccentLeftWidth = 0
        Me.pnlToolbar.BackColor = System.Drawing.Color.White
        Me.pnlToolbar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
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
        Me.flpFilterKiri.Controls.Add(Me.cboFilterPelanggan)
        Me.flpFilterKiri.Dock = System.Windows.Forms.DockStyle.Left
        Me.flpFilterKiri.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
        Me.flpFilterKiri.Location = New System.Drawing.Point(12, 6)
        Me.flpFilterKiri.Margin = New System.Windows.Forms.Padding(0)
        Me.flpFilterKiri.Name = "flpFilterKiri"
        Me.flpFilterKiri.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.flpFilterKiri.Size = New System.Drawing.Size(384, 46)
        Me.flpFilterKiri.TabIndex = 0
        Me.flpFilterKiri.WrapContents = False
        '
        'txtCariPelanggan
        '
        Me.txtCariPelanggan.BackColor = System.Drawing.Color.White
        Me.txtCariPelanggan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtCariPelanggan.CornerRadius = 8
        Me.txtCariPelanggan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtCariPelanggan.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCariPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtCariPelanggan.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass
        Me.txtCariPelanggan.IconColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.txtCariPelanggan.Location = New System.Drawing.Point(0, 7)
        Me.txtCariPelanggan.Margin = New System.Windows.Forms.Padding(0, 1, 8, 0)
        Me.txtCariPelanggan.Name = "txtCariPelanggan"
        Me.txtCariPelanggan.PlaceholderText = "Nama, telepon/WA, email, alamat..."
        Me.txtCariPelanggan.Size = New System.Drawing.Size(220, 32)
        Me.txtCariPelanggan.TabIndex = 0
        '
        'cboFilterPelanggan
        '
        Me.cboFilterPelanggan.BackColor = System.Drawing.Color.White
        Me.cboFilterPelanggan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cboFilterPelanggan.CornerRadius = 8
        Me.cboFilterPelanggan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFilterPelanggan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboFilterPelanggan.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cboFilterPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboFilterPelanggan.FormattingEnabled = True
        Me.cboFilterPelanggan.Items.AddRange(New Object() {"Semua Pelanggan", "Pernah Menyewa", "Belum Pernah Sewa"})
        Me.cboFilterPelanggan.Location = New System.Drawing.Point(228, 7)
        Me.cboFilterPelanggan.Margin = New System.Windows.Forms.Padding(0, 1, 0, 0)
        Me.cboFilterPelanggan.Name = "cboFilterPelanggan"
        Me.cboFilterPelanggan.Size = New System.Drawing.Size(156, 32)
        Me.cboFilterPelanggan.TabIndex = 1
        '
        'flpTombolAksi
        '
        Me.flpTombolAksi.AutoSize = True
        Me.flpTombolAksi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpTombolAksi.BackColor = System.Drawing.Color.White
        Me.flpTombolAksi.Controls.Add(Me.btnTambahPelanggan)
        Me.flpTombolAksi.Controls.Add(Me.btnEditPelanggan)
        Me.flpTombolAksi.Controls.Add(Me.btnHapusPelanggan)
        Me.flpTombolAksi.Controls.Add(Me.btnLihatRiwayat)
        Me.flpTombolAksi.Controls.Add(Me.btnChatPromoWa)
        Me.flpTombolAksi.Controls.Add(Me.btnRefreshPelanggan)
        Me.flpTombolAksi.Dock = System.Windows.Forms.DockStyle.Right
        Me.flpTombolAksi.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
        Me.flpTombolAksi.Location = New System.Drawing.Point(412, 6)
        Me.flpTombolAksi.Margin = New System.Windows.Forms.Padding(0)
        Me.flpTombolAksi.Name = "flpTombolAksi"
        Me.flpTombolAksi.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.flpTombolAksi.Size = New System.Drawing.Size(556, 46)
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
        Me.btnTambahPelanggan.Size = New System.Drawing.Size(96, 34)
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
        Me.btnEditPelanggan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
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
        Me.btnEditPelanggan.Location = New System.Drawing.Point(104, 6)
        Me.btnEditPelanggan.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnEditPelanggan.Name = "btnEditPelanggan"
        Me.btnEditPelanggan.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnEditPelanggan.Size = New System.Drawing.Size(76, 34)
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
        Me.btnHapusPelanggan.Location = New System.Drawing.Point(184, 6)
        Me.btnHapusPelanggan.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnHapusPelanggan.Name = "btnHapusPelanggan"
        Me.btnHapusPelanggan.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnHapusPelanggan.Size = New System.Drawing.Size(86, 34)
        Me.btnHapusPelanggan.TabIndex = 2
        Me.btnHapusPelanggan.Text = " Hapus"
        Me.btnHapusPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnHapusPelanggan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnHapusPelanggan.UseVisualStyleBackColor = False
        '
        'btnLihatRiwayat
        '
        Me.btnLihatRiwayat.AutoSize = False
        Me.btnLihatRiwayat.BackColor = System.Drawing.Color.White
        Me.btnLihatRiwayat.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnLihatRiwayat.BorderThickness = 1
        Me.btnLihatRiwayat.CornerRadius = 8
        Me.btnLihatRiwayat.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLihatRiwayat.FlatAppearance.BorderSize = 0
        Me.btnLihatRiwayat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLihatRiwayat.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnLihatRiwayat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnLihatRiwayat.IconChar = FontAwesome.Sharp.IconChar.ClockRotateLeft
        Me.btnLihatRiwayat.IconColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnLihatRiwayat.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnLihatRiwayat.IconSize = 14
        Me.btnLihatRiwayat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLihatRiwayat.Location = New System.Drawing.Point(274, 6)
        Me.btnLihatRiwayat.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnLihatRiwayat.Name = "btnLihatRiwayat"
        Me.btnLihatRiwayat.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnLihatRiwayat.Size = New System.Drawing.Size(94, 34)
        Me.btnLihatRiwayat.TabIndex = 3
        Me.btnLihatRiwayat.Text = " Riwayat"
        Me.btnLihatRiwayat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnLihatRiwayat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnLihatRiwayat.UseVisualStyleBackColor = False
        '
        'btnChatPromoWa
        '
        Me.btnChatPromoWa.AutoSize = False
        Me.btnChatPromoWa.BackColor = System.Drawing.Color.White
        Me.btnChatPromoWa.BorderColor = System.Drawing.Color.FromArgb(CType(CType(198, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(206, Byte), Integer))
        Me.btnChatPromoWa.BorderThickness = 1
        Me.btnChatPromoWa.CornerRadius = 8
        Me.btnChatPromoWa.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnChatPromoWa.FlatAppearance.BorderSize = 0
        Me.btnChatPromoWa.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChatPromoWa.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnChatPromoWa.ForeColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.btnChatPromoWa.IconChar = FontAwesome.Sharp.IconChar.CommentDots
        Me.btnChatPromoWa.IconColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.btnChatPromoWa.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnChatPromoWa.IconSize = 14
        Me.btnChatPromoWa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnChatPromoWa.Location = New System.Drawing.Point(372, 6)
        Me.btnChatPromoWa.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnChatPromoWa.Name = "btnChatPromoWa"
        Me.btnChatPromoWa.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnChatPromoWa.Size = New System.Drawing.Size(96, 34)
        Me.btnChatPromoWa.TabIndex = 4
        Me.btnChatPromoWa.Text = " Chat WA"
        Me.btnChatPromoWa.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnChatPromoWa.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnChatPromoWa.UseVisualStyleBackColor = False
        '
        'btnRefreshPelanggan
        '
        Me.btnRefreshPelanggan.AutoSize = False
        Me.btnRefreshPelanggan.BackColor = System.Drawing.Color.White
        Me.btnRefreshPelanggan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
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
        Me.btnRefreshPelanggan.Location = New System.Drawing.Point(472, 6)
        Me.btnRefreshPelanggan.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnRefreshPelanggan.Name = "btnRefreshPelanggan"
        Me.btnRefreshPelanggan.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnRefreshPelanggan.Size = New System.Drawing.Size(88, 34)
        Me.btnRefreshPelanggan.TabIndex = 5
        Me.btnRefreshPelanggan.Text = " Refresh"
        Me.btnRefreshPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnRefreshPelanggan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnRefreshPelanggan.UseVisualStyleBackColor = False
        '
        'pnlSpacer
        '
        Me.pnlSpacer.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSpacer.Location = New System.Drawing.Point(0, 58)
        Me.pnlSpacer.Name = "pnlSpacer"
        Me.pnlSpacer.Size = New System.Drawing.Size(980, 12)
        Me.pnlSpacer.TabIndex = 1
        '
        'pnlGridContainer
        '
        Me.pnlGridContainer.AccentLeftWidth = 0
        Me.pnlGridContainer.BackColor = System.Drawing.Color.White
        Me.pnlGridContainer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pnlGridContainer.BorderThickness = 1
        Me.pnlGridContainer.Controls.Add(Me.dgvPelanggan)
        Me.pnlGridContainer.Controls.Add(Me.pnlHeaderTabelPelanggan)
        Me.pnlGridContainer.CornerRadius = 12
        Me.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGridContainer.Location = New System.Drawing.Point(0, 70)
        Me.pnlGridContainer.Name = "pnlGridContainer"
        Me.pnlGridContainer.Padding = New System.Windows.Forms.Padding(16, 12, 16, 14)
        Me.pnlGridContainer.Size = New System.Drawing.Size(980, 550)
        Me.pnlGridContainer.TabIndex = 2
        '
        'pnlHeaderTabelPelanggan
        '
        Me.pnlHeaderTabelPelanggan.BackColor = System.Drawing.Color.White
        Me.pnlHeaderTabelPelanggan.Controls.Add(Me.lblRingkasanPelanggan)
        Me.pnlHeaderTabelPelanggan.Controls.Add(Me.lblJudulTabelPelanggan)
        Me.pnlHeaderTabelPelanggan.Controls.Add(Me.picJudulTabelPelanggan)
        Me.pnlHeaderTabelPelanggan.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeaderTabelPelanggan.Location = New System.Drawing.Point(16, 12)
        Me.pnlHeaderTabelPelanggan.Name = "pnlHeaderTabelPelanggan"
        Me.pnlHeaderTabelPelanggan.Padding = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.pnlHeaderTabelPelanggan.Size = New System.Drawing.Size(948, 36)
        Me.pnlHeaderTabelPelanggan.TabIndex = 0
        '
        'picJudulTabelPelanggan
        '
        Me.picJudulTabelPelanggan.BackColor = System.Drawing.Color.White
        Me.picJudulTabelPelanggan.IconChar = FontAwesome.Sharp.IconChar.Users
        Me.picJudulTabelPelanggan.IconColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.picJudulTabelPelanggan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.picJudulTabelPelanggan.IconSize = 18
        Me.picJudulTabelPelanggan.Location = New System.Drawing.Point(0, 4)
        Me.picJudulTabelPelanggan.Name = "picJudulTabelPelanggan"
        Me.picJudulTabelPelanggan.Size = New System.Drawing.Size(18, 18)
        Me.picJudulTabelPelanggan.TabIndex = 0
        Me.picJudulTabelPelanggan.TabStop = False
        '
        'lblJudulTabelPelanggan
        '
        Me.lblJudulTabelPelanggan.AutoSize = True
        Me.lblJudulTabelPelanggan.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblJudulTabelPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblJudulTabelPelanggan.Location = New System.Drawing.Point(24, 3)
        Me.lblJudulTabelPelanggan.Name = "lblJudulTabelPelanggan"
        Me.lblJudulTabelPelanggan.Size = New System.Drawing.Size(124, 19)
        Me.lblJudulTabelPelanggan.TabIndex = 1
        Me.lblJudulTabelPelanggan.Text = "Daftar Pelanggan"
        Me.lblJudulTabelPelanggan.UseMnemonic = False
        '
        'lblRingkasanPelanggan
        '
        Me.lblRingkasanPelanggan.Dock = System.Windows.Forms.DockStyle.Right
        Me.lblRingkasanPelanggan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblRingkasanPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblRingkasanPelanggan.Location = New System.Drawing.Point(488, 0)
        Me.lblRingkasanPelanggan.Name = "lblRingkasanPelanggan"
        Me.lblRingkasanPelanggan.Size = New System.Drawing.Size(460, 28)
        Me.lblRingkasanPelanggan.TabIndex = 2
        Me.lblRingkasanPelanggan.Text = "0 pelanggan"
        Me.lblRingkasanPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblRingkasanPelanggan.UseMnemonic = False
        '
        'dgvPelanggan
        '
        Me.dgvPelanggan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPelanggan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvPelanggan.Location = New System.Drawing.Point(16, 48)
        Me.dgvPelanggan.Name = "dgvPelanggan"
        Me.dgvPelanggan.ShowCellToolTips = True
        Me.dgvPelanggan.Size = New System.Drawing.Size(948, 488)
        Me.dgvPelanggan.TabIndex = 1
        '
        'cmsKlikKananPelanggan
        '
        Me.cmsKlikKananPelanggan.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuCtxEditPelanggan, Me.mnuCtxRiwayatSewa, Me.mnuCtxChatPromoWa, Me.mnuCtxSep, Me.mnuCtxRefresh})
        Me.cmsKlikKananPelanggan.Name = "cmsKlikKananPelanggan"
        Me.cmsKlikKananPelanggan.Size = New System.Drawing.Size(210, 98)
        '
        'mnuCtxEditPelanggan
        '
        Me.mnuCtxEditPelanggan.Name = "mnuCtxEditPelanggan"
        Me.mnuCtxEditPelanggan.Size = New System.Drawing.Size(209, 22)
        Me.mnuCtxEditPelanggan.Text = "Edit Data Pelanggan"
        '
        'mnuCtxRiwayatSewa
        '
        Me.mnuCtxRiwayatSewa.Name = "mnuCtxRiwayatSewa"
        Me.mnuCtxRiwayatSewa.Size = New System.Drawing.Size(209, 22)
        Me.mnuCtxRiwayatSewa.Text = "Lihat Riwayat Sewa"
        '
        'mnuCtxChatPromoWa
        '
        Me.mnuCtxChatPromoWa.Name = "mnuCtxChatPromoWa"
        Me.mnuCtxChatPromoWa.Size = New System.Drawing.Size(209, 22)
        Me.mnuCtxChatPromoWa.Text = "Chat Promo WhatsApp"
        '
        'mnuCtxSep
        '
        Me.mnuCtxSep.Name = "mnuCtxSep"
        Me.mnuCtxSep.Size = New System.Drawing.Size(206, 6)
        '
        'mnuCtxRefresh
        '
        Me.mnuCtxRefresh.Name = "mnuCtxRefresh"
        Me.mnuCtxRefresh.Size = New System.Drawing.Size(209, 22)
        Me.mnuCtxRefresh.Text = "Refresh Daftar"
        '
        'UcCustomers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.Controls.Add(Me.pnlGridContainer)
        Me.Controls.Add(Me.pnlSpacer)
        Me.Controls.Add(Me.pnlToolbar)
        Me.Name = "UcCustomers"
        Me.Size = New System.Drawing.Size(980, 620)
        Me.pnlToolbar.ResumeLayout(False)
        Me.pnlToolbar.PerformLayout()
        Me.flpTombolAksi.ResumeLayout(False)
        Me.flpFilterKiri.ResumeLayout(False)
        Me.flpFilterKiri.PerformLayout()
        Me.pnlGridContainer.ResumeLayout(False)
        CType(Me.dgvPelanggan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHeaderTabelPelanggan.ResumeLayout(False)
        Me.pnlHeaderTabelPelanggan.PerformLayout()
        CType(Me.picJudulTabelPelanggan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.cmsKlikKananPelanggan.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlToolbar As Global.RentFlow.RoundedPanel
    Friend WithEvents flpFilterKiri As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents flpTombolAksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents txtCariPelanggan As Global.RentFlow.ModernTextBox
    Friend WithEvents cboFilterPelanggan As Global.RentFlow.ModernComboBox
    Friend WithEvents btnTambahPelanggan As Global.RentFlow.RoundedButton
    Friend WithEvents btnEditPelanggan As Global.RentFlow.RoundedButton
    Friend WithEvents btnHapusPelanggan As Global.RentFlow.RoundedButton
    Friend WithEvents btnLihatRiwayat As Global.RentFlow.RoundedButton
    Friend WithEvents btnChatPromoWa As Global.RentFlow.RoundedButton
    Friend WithEvents btnRefreshPelanggan As Global.RentFlow.RoundedButton
    Friend WithEvents pnlSpacer As System.Windows.Forms.Panel
    Friend WithEvents pnlGridContainer As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlHeaderTabelPelanggan As System.Windows.Forms.Panel
    Friend WithEvents picJudulTabelPelanggan As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblJudulTabelPelanggan As System.Windows.Forms.Label
    Friend WithEvents lblRingkasanPelanggan As System.Windows.Forms.Label
    Friend WithEvents dgvPelanggan As System.Windows.Forms.DataGridView
    Friend WithEvents cmsKlikKananPelanggan As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents mnuCtxEditPelanggan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCtxRiwayatSewa As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCtxChatPromoWa As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCtxSep As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuCtxRefresh As System.Windows.Forms.ToolStripMenuItem

End Class
