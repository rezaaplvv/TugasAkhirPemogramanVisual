Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcVehicles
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
        Me.flpFilterKiri = New System.Windows.Forms.FlowLayoutPanel()
        Me.txtCariKendaraan = New Global.RentFlow.ModernTextBox()
        Me.lblFilterKategori = New System.Windows.Forms.Label()
        Me.cboFilterKategori = New Global.RentFlow.ModernComboBox()
        Me.lblFilterStatus = New System.Windows.Forms.Label()
        Me.cboFilterStatus = New Global.RentFlow.ModernComboBox()
        Me.flpTombolAksi = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnTambahKendaraan = New Global.RentFlow.RoundedButton()
        Me.btnEditKendaraan = New Global.RentFlow.RoundedButton()
        Me.btnHapusKendaraan = New Global.RentFlow.RoundedButton()
        Me.btnRefreshKendaraan = New Global.RentFlow.RoundedButton()
        Me.pnlSpacer = New System.Windows.Forms.Panel()
        Me.pnlDetailKendaraan = New Global.RentFlow.RoundedPanel()
        Me.lblRiwayatUnit = New System.Windows.Forms.Label()
        Me.btnDetailFoto = New Global.RentFlow.RoundedButton()
        Me.lblSatuanTarif = New System.Windows.Forms.Label()
        Me.lblDetailTarif = New System.Windows.Forms.Label()
        Me.pnlPemisahDetail = New System.Windows.Forms.Panel()
        Me.pnlSpecContainer = New Global.RentFlow.RoundedPanel()
        Me.tblSpecUnit = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlSpecTahun = New System.Windows.Forms.Panel()
        Me.lblNilaiSpecTahun = New System.Windows.Forms.Label()
        Me.lblCaptionSpecTahun = New System.Windows.Forms.Label()
        Me.pnlPemisahSpec1 = New System.Windows.Forms.Panel()
        Me.pnlSpecTransmisi = New System.Windows.Forms.Panel()
        Me.lblNilaiSpecTransmisi = New System.Windows.Forms.Label()
        Me.lblCaptionSpecTransmisi = New System.Windows.Forms.Label()
        Me.pnlPemisahSpec2 = New System.Windows.Forms.Panel()
        Me.pnlSpecDenda = New System.Windows.Forms.Panel()
        Me.lblNilaiSpecDenda = New System.Windows.Forms.Label()
        Me.lblCaptionSpecDenda = New System.Windows.Forms.Label()
        Me.lblDetailPlatKategori = New System.Windows.Forms.Label()
        Me.lblDetailNamaUnit = New System.Windows.Forms.Label()
        Me.pnlBingkaiFoto = New Global.RentFlow.RoundedPanel()
        Me.picPreviewKendaraan = New System.Windows.Forms.PictureBox()
        Me.lblJudulDetail = New System.Windows.Forms.Label()
        Me.pnlSpacerKanan = New System.Windows.Forms.Panel()
        Me.pnlGridContainer = New Global.RentFlow.RoundedPanel()
        Me.dgvKendaraan = New System.Windows.Forms.DataGridView()
        Me.pnlToolbar.SuspendLayout()
        Me.flpFilterKiri.SuspendLayout()
        Me.flpTombolAksi.SuspendLayout()
        Me.pnlDetailKendaraan.SuspendLayout()
        Me.pnlSpecContainer.SuspendLayout()
        Me.tblSpecUnit.SuspendLayout()
        Me.pnlSpecTahun.SuspendLayout()
        Me.pnlSpecTransmisi.SuspendLayout()
        Me.pnlSpecDenda.SuspendLayout()
        Me.pnlBingkaiFoto.SuspendLayout()
        CType(Me.picPreviewKendaraan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlGridContainer.SuspendLayout()
        CType(Me.dgvKendaraan, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.flpFilterKiri.Controls.Add(Me.txtCariKendaraan)
        Me.flpFilterKiri.Controls.Add(Me.lblFilterKategori)
        Me.flpFilterKiri.Controls.Add(Me.cboFilterKategori)
        Me.flpFilterKiri.Controls.Add(Me.lblFilterStatus)
        Me.flpFilterKiri.Controls.Add(Me.cboFilterStatus)
        Me.flpFilterKiri.Dock = System.Windows.Forms.DockStyle.Left
        Me.flpFilterKiri.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
        Me.flpFilterKiri.Location = New System.Drawing.Point(12, 6)
        Me.flpFilterKiri.Margin = New System.Windows.Forms.Padding(0)
        Me.flpFilterKiri.Name = "flpFilterKiri"
        Me.flpFilterKiri.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.flpFilterKiri.Size = New System.Drawing.Size(486, 46)
        Me.flpFilterKiri.TabIndex = 0
        Me.flpFilterKiri.WrapContents = False
        '
        'txtCariKendaraan
        '
        Me.txtCariKendaraan.BackColor = System.Drawing.Color.White
        Me.txtCariKendaraan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtCariKendaraan.CornerRadius = 8
        Me.txtCariKendaraan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtCariKendaraan.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCariKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtCariKendaraan.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass
        Me.txtCariKendaraan.IconColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.txtCariKendaraan.Location = New System.Drawing.Point(0, 7)
        Me.txtCariKendaraan.Margin = New System.Windows.Forms.Padding(0, 1, 10, 0)
        Me.txtCariKendaraan.Name = "txtCariKendaraan"
        Me.txtCariKendaraan.PlaceholderText = "Plat, merek, model..."
        Me.txtCariKendaraan.Size = New System.Drawing.Size(175, 32)
        Me.txtCariKendaraan.TabIndex = 0
        '
        'lblFilterKategori
        '
        Me.lblFilterKategori.AutoSize = True
        Me.lblFilterKategori.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFilterKategori.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblFilterKategori.Location = New System.Drawing.Point(197, 14)
        Me.lblFilterKategori.Margin = New System.Windows.Forms.Padding(0, 8, 4, 0)
        Me.lblFilterKategori.Name = "lblFilterKategori"
        Me.lblFilterKategori.Size = New System.Drawing.Size(57, 15)
        Me.lblFilterKategori.TabIndex = 2
        Me.lblFilterKategori.Text = "Kategori:"
        '
        'cboFilterKategori
        '
        Me.cboFilterKategori.BackColor = System.Drawing.Color.White
        Me.cboFilterKategori.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.cboFilterKategori.CornerRadius = 8
        Me.cboFilterKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFilterKategori.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboFilterKategori.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cboFilterKategori.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboFilterKategori.FormattingEnabled = True
        Me.cboFilterKategori.Items.AddRange(New Object() {"Semua", "MPV", "SUV", "City Car", "Motor"})
        Me.cboFilterKategori.Location = New System.Drawing.Point(258, 7)
        Me.cboFilterKategori.Margin = New System.Windows.Forms.Padding(0, 1, 10, 0)
        Me.cboFilterKategori.Name = "cboFilterKategori"
        Me.cboFilterKategori.Size = New System.Drawing.Size(102, 32)
        Me.cboFilterKategori.TabIndex = 2
        '
        'lblFilterStatus
        '
        Me.lblFilterStatus.AutoSize = True
        Me.lblFilterStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFilterStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblFilterStatus.Location = New System.Drawing.Point(370, 14)
        Me.lblFilterStatus.Margin = New System.Windows.Forms.Padding(0, 8, 4, 0)
        Me.lblFilterStatus.Name = "lblFilterStatus"
        Me.lblFilterStatus.Size = New System.Drawing.Size(44, 15)
        Me.lblFilterStatus.TabIndex = 3
        Me.lblFilterStatus.Text = "Status:"
        '
        'cboFilterStatus
        '
        Me.cboFilterStatus.BackColor = System.Drawing.Color.White
        Me.cboFilterStatus.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.cboFilterStatus.CornerRadius = 8
        Me.cboFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFilterStatus.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboFilterStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cboFilterStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboFilterStatus.FormattingEnabled = True
        Me.cboFilterStatus.Items.AddRange(New Object() {"Semua", "Available", "Reserved", "Rented", "Maintenance"})
        Me.cboFilterStatus.Location = New System.Drawing.Point(418, 7)
        Me.cboFilterStatus.Margin = New System.Windows.Forms.Padding(0, 1, 0, 0)
        Me.cboFilterStatus.Name = "cboFilterStatus"
        Me.cboFilterStatus.Size = New System.Drawing.Size(102, 32)
        Me.cboFilterStatus.TabIndex = 4
        '
        'flpTombolAksi
        '
        Me.flpTombolAksi.AutoSize = True
        Me.flpTombolAksi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpTombolAksi.BackColor = System.Drawing.Color.White
        Me.flpTombolAksi.Controls.Add(Me.btnTambahKendaraan)
        Me.flpTombolAksi.Controls.Add(Me.btnEditKendaraan)
        Me.flpTombolAksi.Controls.Add(Me.btnHapusKendaraan)
        Me.flpTombolAksi.Controls.Add(Me.btnRefreshKendaraan)
        Me.flpTombolAksi.Dock = System.Windows.Forms.DockStyle.Right
        Me.flpTombolAksi.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
        Me.flpTombolAksi.Location = New System.Drawing.Point(574, 6)
        Me.flpTombolAksi.Margin = New System.Windows.Forms.Padding(0)
        Me.flpTombolAksi.Name = "flpTombolAksi"
        Me.flpTombolAksi.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.flpTombolAksi.Size = New System.Drawing.Size(394, 46)
        Me.flpTombolAksi.TabIndex = 1
        Me.flpTombolAksi.WrapContents = False
        '
        'btnTambahKendaraan
        '
        Me.btnTambahKendaraan.AutoSize = False
        Me.btnTambahKendaraan.BackColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnTambahKendaraan.BorderColor = System.Drawing.Color.Transparent
        Me.btnTambahKendaraan.BorderThickness = 0
        Me.btnTambahKendaraan.CornerRadius = 8
        Me.btnTambahKendaraan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambahKendaraan.FlatAppearance.BorderSize = 0
        Me.btnTambahKendaraan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambahKendaraan.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnTambahKendaraan.ForeColor = System.Drawing.Color.White
        Me.btnTambahKendaraan.IconChar = FontAwesome.Sharp.IconChar.Plus
        Me.btnTambahKendaraan.IconColor = System.Drawing.Color.White
        Me.btnTambahKendaraan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnTambahKendaraan.IconSize = 15
        Me.btnTambahKendaraan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTambahKendaraan.Location = New System.Drawing.Point(4, 6)
        Me.btnTambahKendaraan.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnTambahKendaraan.Name = "btnTambahKendaraan"
        Me.btnTambahKendaraan.Padding = New System.Windows.Forms.Padding(8, 0, 2, 0)
        Me.btnTambahKendaraan.Size = New System.Drawing.Size(102, 34)
        Me.btnTambahKendaraan.TabIndex = 0
        Me.btnTambahKendaraan.Text = " Tambah"
        Me.btnTambahKendaraan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnTambahKendaraan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnTambahKendaraan.UseVisualStyleBackColor = False
        '
        'btnEditKendaraan
        '
        Me.btnEditKendaraan.AutoSize = False
        Me.btnEditKendaraan.BackColor = System.Drawing.Color.White
        Me.btnEditKendaraan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnEditKendaraan.BorderThickness = 1
        Me.btnEditKendaraan.CornerRadius = 8
        Me.btnEditKendaraan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEditKendaraan.FlatAppearance.BorderSize = 0
        Me.btnEditKendaraan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEditKendaraan.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnEditKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnEditKendaraan.IconChar = FontAwesome.Sharp.IconChar.PenToSquare
        Me.btnEditKendaraan.IconColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnEditKendaraan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnEditKendaraan.IconSize = 15
        Me.btnEditKendaraan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnEditKendaraan.Location = New System.Drawing.Point(110, 6)
        Me.btnEditKendaraan.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnEditKendaraan.Name = "btnEditKendaraan"
        Me.btnEditKendaraan.Padding = New System.Windows.Forms.Padding(8, 0, 2, 0)
        Me.btnEditKendaraan.Size = New System.Drawing.Size(86, 34)
        Me.btnEditKendaraan.TabIndex = 1
        Me.btnEditKendaraan.Text = " Edit"
        Me.btnEditKendaraan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnEditKendaraan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnEditKendaraan.UseVisualStyleBackColor = False
        '
        'btnHapusKendaraan
        '
        Me.btnHapusKendaraan.AutoSize = False
        Me.btnHapusKendaraan.BackColor = System.Drawing.Color.White
        Me.btnHapusKendaraan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(194, Byte), Integer), CType(CType(194, Byte), Integer))
        Me.btnHapusKendaraan.BorderThickness = 1
        Me.btnHapusKendaraan.CornerRadius = 8
        Me.btnHapusKendaraan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHapusKendaraan.FlatAppearance.BorderSize = 0
        Me.btnHapusKendaraan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapusKendaraan.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnHapusKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.btnHapusKendaraan.IconChar = FontAwesome.Sharp.IconChar.Trash
        Me.btnHapusKendaraan.IconColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.btnHapusKendaraan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnHapusKendaraan.IconSize = 15
        Me.btnHapusKendaraan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnHapusKendaraan.Location = New System.Drawing.Point(200, 6)
        Me.btnHapusKendaraan.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnHapusKendaraan.Name = "btnHapusKendaraan"
        Me.btnHapusKendaraan.Padding = New System.Windows.Forms.Padding(8, 0, 2, 0)
        Me.btnHapusKendaraan.Size = New System.Drawing.Size(94, 34)
        Me.btnHapusKendaraan.TabIndex = 2
        Me.btnHapusKendaraan.Text = " Hapus"
        Me.btnHapusKendaraan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnHapusKendaraan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnHapusKendaraan.UseVisualStyleBackColor = False
        '
        'btnRefreshKendaraan
        '
        Me.btnRefreshKendaraan.AutoSize = False
        Me.btnRefreshKendaraan.BackColor = System.Drawing.Color.White
        Me.btnRefreshKendaraan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnRefreshKendaraan.BorderThickness = 1
        Me.btnRefreshKendaraan.CornerRadius = 8
        Me.btnRefreshKendaraan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefreshKendaraan.FlatAppearance.BorderSize = 0
        Me.btnRefreshKendaraan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefreshKendaraan.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnRefreshKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.btnRefreshKendaraan.IconChar = FontAwesome.Sharp.IconChar.ArrowsRotate
        Me.btnRefreshKendaraan.IconColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.btnRefreshKendaraan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnRefreshKendaraan.IconSize = 15
        Me.btnRefreshKendaraan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefreshKendaraan.Location = New System.Drawing.Point(298, 6)
        Me.btnRefreshKendaraan.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnRefreshKendaraan.Name = "btnRefreshKendaraan"
        Me.btnRefreshKendaraan.Padding = New System.Windows.Forms.Padding(8, 0, 2, 0)
        Me.btnRefreshKendaraan.Size = New System.Drawing.Size(96, 34)
        Me.btnRefreshKendaraan.TabIndex = 3
        Me.btnRefreshKendaraan.Text = " Refresh"
        Me.btnRefreshKendaraan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnRefreshKendaraan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnRefreshKendaraan.UseVisualStyleBackColor = False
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
        'pnlDetailKendaraan
        '
        Me.pnlDetailKendaraan.AccentLeftWidth = 0
        Me.pnlDetailKendaraan.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlDetailKendaraan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlDetailKendaraan.BorderThickness = 1
        Me.pnlDetailKendaraan.Controls.Add(Me.btnDetailFoto)
        Me.pnlDetailKendaraan.Controls.Add(Me.lblSatuanTarif)
        Me.pnlDetailKendaraan.Controls.Add(Me.lblDetailTarif)
        Me.pnlDetailKendaraan.Controls.Add(Me.pnlPemisahDetail)
        Me.pnlDetailKendaraan.Controls.Add(Me.pnlSpecContainer)
        Me.pnlDetailKendaraan.Controls.Add(Me.lblDetailPlatKategori)
        Me.pnlDetailKendaraan.Controls.Add(Me.lblDetailNamaUnit)
        Me.pnlDetailKendaraan.Controls.Add(Me.pnlBingkaiFoto)
        Me.pnlDetailKendaraan.Controls.Add(Me.lblRiwayatUnit)
        Me.pnlDetailKendaraan.Controls.Add(Me.lblJudulDetail)
        Me.pnlDetailKendaraan.CornerRadius = 12
        Me.pnlDetailKendaraan.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlDetailKendaraan.Location = New System.Drawing.Point(704, 70)
        Me.pnlDetailKendaraan.Name = "pnlDetailKendaraan"
        Me.pnlDetailKendaraan.Padding = New System.Windows.Forms.Padding(14)
        Me.pnlDetailKendaraan.Size = New System.Drawing.Size(276, 550)
        Me.pnlDetailKendaraan.TabIndex = 2
        '
        'lblJudulDetail
        '
        Me.lblJudulDetail.AutoSize = True
        Me.lblJudulDetail.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblJudulDetail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.lblJudulDetail.Location = New System.Drawing.Point(14, 12)
        Me.lblJudulDetail.Name = "lblJudulDetail"
        Me.lblJudulDetail.Size = New System.Drawing.Size(134, 17)
        Me.lblJudulDetail.TabIndex = 0
        Me.lblJudulDetail.Text = "Pratinjau Kendaraan"
        '
        'lblRiwayatUnit
        '
        Me.lblRiwayatUnit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblRiwayatUnit.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblRiwayatUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblRiwayatUnit.Location = New System.Drawing.Point(162, 13)
        Me.lblRiwayatUnit.Name = "lblRiwayatUnit"
        Me.lblRiwayatUnit.Size = New System.Drawing.Size(100, 16)
        Me.lblRiwayatUnit.TabIndex = 9
        Me.lblRiwayatUnit.Text = "Riwayat Sewa"
        Me.lblRiwayatUnit.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblRiwayatUnit.Visible = False
        '
        'pnlBingkaiFoto
        '
        Me.pnlBingkaiFoto.AccentLeftWidth = 0
        Me.pnlBingkaiFoto.BackColor = System.Drawing.Color.White
        Me.pnlBingkaiFoto.BorderColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlBingkaiFoto.BorderThickness = 1
        Me.pnlBingkaiFoto.Controls.Add(Me.picPreviewKendaraan)
        Me.pnlBingkaiFoto.CornerRadius = 10
        Me.pnlBingkaiFoto.Location = New System.Drawing.Point(14, 38)
        Me.pnlBingkaiFoto.Name = "pnlBingkaiFoto"
        Me.pnlBingkaiFoto.Padding = New System.Windows.Forms.Padding(2)
        Me.pnlBingkaiFoto.Size = New System.Drawing.Size(248, 178)
        Me.pnlBingkaiFoto.TabIndex = 1
        '
        'picPreviewKendaraan
        '
        Me.picPreviewKendaraan.BackColor = System.Drawing.Color.White
        Me.picPreviewKendaraan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picPreviewKendaraan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picPreviewKendaraan.Location = New System.Drawing.Point(2, 2)
        Me.picPreviewKendaraan.Name = "picPreviewKendaraan"
        Me.picPreviewKendaraan.Size = New System.Drawing.Size(244, 174)
        Me.picPreviewKendaraan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picPreviewKendaraan.TabIndex = 0
        Me.picPreviewKendaraan.TabStop = False
        '
        'lblDetailNamaUnit
        '
        Me.lblDetailNamaUnit.AutoEllipsis = True
        Me.lblDetailNamaUnit.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblDetailNamaUnit.ForeColor = System.Drawing.Color.White
        Me.lblDetailNamaUnit.Location = New System.Drawing.Point(14, 224)
        Me.lblDetailNamaUnit.Name = "lblDetailNamaUnit"
        Me.lblDetailNamaUnit.Size = New System.Drawing.Size(248, 23)
        Me.lblDetailNamaUnit.TabIndex = 2
        Me.lblDetailNamaUnit.Text = "Pilih kendaraan"
        '
        'lblDetailPlatKategori
        '
        Me.lblDetailPlatKategori.AutoEllipsis = True
        Me.lblDetailPlatKategori.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Regular)
        Me.lblDetailPlatKategori.ForeColor = System.Drawing.Color.FromArgb(CType(CType(184, Byte), Integer), CType(CType(171, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblDetailPlatKategori.Location = New System.Drawing.Point(14, 248)
        Me.lblDetailPlatKategori.Name = "lblDetailPlatKategori"
        Me.lblDetailPlatKategori.Size = New System.Drawing.Size(248, 18)
        Me.lblDetailPlatKategori.TabIndex = 3
        Me.lblDetailPlatKategori.Text = "-"
        '
        'pnlSpecContainer
        '
        Me.pnlSpecContainer.AccentLeftWidth = 0
        Me.pnlSpecContainer.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.pnlSpecContainer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlSpecContainer.BorderThickness = 1
        Me.pnlSpecContainer.Controls.Add(Me.tblSpecUnit)
        Me.pnlSpecContainer.CornerRadius = 8
        Me.pnlSpecContainer.Location = New System.Drawing.Point(14, 274)
        Me.pnlSpecContainer.Name = "pnlSpecContainer"
        Me.pnlSpecContainer.Padding = New System.Windows.Forms.Padding(2)
        Me.pnlSpecContainer.Size = New System.Drawing.Size(248, 48)
        Me.pnlSpecContainer.TabIndex = 4
        '
        'tblSpecUnit
        '
        Me.tblSpecUnit.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.tblSpecUnit.ColumnCount = 5
        Me.tblSpecUnit.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tblSpecUnit.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 1.0!))
        Me.tblSpecUnit.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tblSpecUnit.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 1.0!))
        Me.tblSpecUnit.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.tblSpecUnit.Controls.Add(Me.pnlSpecTahun, 0, 0)
        Me.tblSpecUnit.Controls.Add(Me.pnlPemisahSpec1, 1, 0)
        Me.tblSpecUnit.Controls.Add(Me.pnlSpecTransmisi, 2, 0)
        Me.tblSpecUnit.Controls.Add(Me.pnlPemisahSpec2, 3, 0)
        Me.tblSpecUnit.Controls.Add(Me.pnlSpecDenda, 4, 0)
        Me.tblSpecUnit.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblSpecUnit.Location = New System.Drawing.Point(2, 2)
        Me.tblSpecUnit.Name = "tblSpecUnit"
        Me.tblSpecUnit.RowCount = 1
        Me.tblSpecUnit.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblSpecUnit.Size = New System.Drawing.Size(244, 44)
        Me.tblSpecUnit.TabIndex = 0
        '
        'pnlSpecTahun
        '
        Me.pnlSpecTahun.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.pnlSpecTahun.Controls.Add(Me.lblNilaiSpecTahun)
        Me.pnlSpecTahun.Controls.Add(Me.lblCaptionSpecTahun)
        Me.pnlSpecTahun.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlSpecTahun.Location = New System.Drawing.Point(0, 0)
        Me.pnlSpecTahun.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlSpecTahun.Name = "pnlSpecTahun"
        Me.pnlSpecTahun.Size = New System.Drawing.Size(80, 44)
        Me.pnlSpecTahun.TabIndex = 0
        '
        'lblCaptionSpecTahun
        '
        Me.lblCaptionSpecTahun.BackColor = System.Drawing.Color.Transparent
        Me.lblCaptionSpecTahun.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblCaptionSpecTahun.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Regular)
        Me.lblCaptionSpecTahun.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblCaptionSpecTahun.Location = New System.Drawing.Point(0, 0)
        Me.lblCaptionSpecTahun.Name = "lblCaptionSpecTahun"
        Me.lblCaptionSpecTahun.Size = New System.Drawing.Size(80, 17)
        Me.lblCaptionSpecTahun.TabIndex = 0
        Me.lblCaptionSpecTahun.Text = "Tahun"
        Me.lblCaptionSpecTahun.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'lblNilaiSpecTahun
        '
        Me.lblNilaiSpecTahun.BackColor = System.Drawing.Color.Transparent
        Me.lblNilaiSpecTahun.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNilaiSpecTahun.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblNilaiSpecTahun.ForeColor = System.Drawing.Color.White
        Me.lblNilaiSpecTahun.Location = New System.Drawing.Point(0, 17)
        Me.lblNilaiSpecTahun.Name = "lblNilaiSpecTahun"
        Me.lblNilaiSpecTahun.Size = New System.Drawing.Size(80, 27)
        Me.lblNilaiSpecTahun.TabIndex = 1
        Me.lblNilaiSpecTahun.Text = "-"
        Me.lblNilaiSpecTahun.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlPemisahSpec1
        '
        Me.pnlPemisahSpec1.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlPemisahSpec1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPemisahSpec1.Location = New System.Drawing.Point(80, 8)
        Me.pnlPemisahSpec1.Margin = New System.Windows.Forms.Padding(0, 8, 0, 8)
        Me.pnlPemisahSpec1.Name = "pnlPemisahSpec1"
        Me.pnlPemisahSpec1.Size = New System.Drawing.Size(1, 28)
        Me.pnlPemisahSpec1.TabIndex = 1
        '
        'pnlSpecTransmisi
        '
        Me.pnlSpecTransmisi.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.pnlSpecTransmisi.Controls.Add(Me.lblNilaiSpecTransmisi)
        Me.pnlSpecTransmisi.Controls.Add(Me.lblCaptionSpecTransmisi)
        Me.pnlSpecTransmisi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlSpecTransmisi.Location = New System.Drawing.Point(81, 0)
        Me.pnlSpecTransmisi.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlSpecTransmisi.Name = "pnlSpecTransmisi"
        Me.pnlSpecTransmisi.Size = New System.Drawing.Size(80, 44)
        Me.pnlSpecTransmisi.TabIndex = 2
        '
        'lblCaptionSpecTransmisi
        '
        Me.lblCaptionSpecTransmisi.BackColor = System.Drawing.Color.Transparent
        Me.lblCaptionSpecTransmisi.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblCaptionSpecTransmisi.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Regular)
        Me.lblCaptionSpecTransmisi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblCaptionSpecTransmisi.Location = New System.Drawing.Point(0, 0)
        Me.lblCaptionSpecTransmisi.Name = "lblCaptionSpecTransmisi"
        Me.lblCaptionSpecTransmisi.Size = New System.Drawing.Size(80, 17)
        Me.lblCaptionSpecTransmisi.TabIndex = 0
        Me.lblCaptionSpecTransmisi.Text = "Transmisi"
        Me.lblCaptionSpecTransmisi.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'lblNilaiSpecTransmisi
        '
        Me.lblNilaiSpecTransmisi.BackColor = System.Drawing.Color.Transparent
        Me.lblNilaiSpecTransmisi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNilaiSpecTransmisi.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblNilaiSpecTransmisi.ForeColor = System.Drawing.Color.White
        Me.lblNilaiSpecTransmisi.Location = New System.Drawing.Point(0, 17)
        Me.lblNilaiSpecTransmisi.Name = "lblNilaiSpecTransmisi"
        Me.lblNilaiSpecTransmisi.Size = New System.Drawing.Size(80, 27)
        Me.lblNilaiSpecTransmisi.TabIndex = 1
        Me.lblNilaiSpecTransmisi.Text = "-"
        Me.lblNilaiSpecTransmisi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlPemisahSpec2
        '
        Me.pnlPemisahSpec2.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlPemisahSpec2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPemisahSpec2.Location = New System.Drawing.Point(161, 8)
        Me.pnlPemisahSpec2.Margin = New System.Windows.Forms.Padding(0, 8, 0, 8)
        Me.pnlPemisahSpec2.Name = "pnlPemisahSpec2"
        Me.pnlPemisahSpec2.Size = New System.Drawing.Size(1, 28)
        Me.pnlPemisahSpec2.TabIndex = 3
        '
        'pnlSpecDenda
        '
        Me.pnlSpecDenda.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.pnlSpecDenda.Controls.Add(Me.lblNilaiSpecDenda)
        Me.pnlSpecDenda.Controls.Add(Me.lblCaptionSpecDenda)
        Me.pnlSpecDenda.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlSpecDenda.Location = New System.Drawing.Point(162, 0)
        Me.pnlSpecDenda.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlSpecDenda.Name = "pnlSpecDenda"
        Me.pnlSpecDenda.Size = New System.Drawing.Size(82, 44)
        Me.pnlSpecDenda.TabIndex = 4
        '
        'lblCaptionSpecDenda
        '
        Me.lblCaptionSpecDenda.BackColor = System.Drawing.Color.Transparent
        Me.lblCaptionSpecDenda.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblCaptionSpecDenda.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Regular)
        Me.lblCaptionSpecDenda.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblCaptionSpecDenda.Location = New System.Drawing.Point(0, 0)
        Me.lblCaptionSpecDenda.Name = "lblCaptionSpecDenda"
        Me.lblCaptionSpecDenda.Size = New System.Drawing.Size(82, 17)
        Me.lblCaptionSpecDenda.TabIndex = 0
        Me.lblCaptionSpecDenda.Text = "Denda/Hr"
        Me.lblCaptionSpecDenda.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'lblNilaiSpecDenda
        '
        Me.lblNilaiSpecDenda.BackColor = System.Drawing.Color.Transparent
        Me.lblNilaiSpecDenda.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNilaiSpecDenda.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblNilaiSpecDenda.ForeColor = System.Drawing.Color.White
        Me.lblNilaiSpecDenda.Location = New System.Drawing.Point(0, 17)
        Me.lblNilaiSpecDenda.Name = "lblNilaiSpecDenda"
        Me.lblNilaiSpecDenda.Size = New System.Drawing.Size(82, 27)
        Me.lblNilaiSpecDenda.TabIndex = 1
        Me.lblNilaiSpecDenda.Text = "-"
        Me.lblNilaiSpecDenda.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlPemisahDetail
        '
        Me.pnlPemisahDetail.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlPemisahDetail.Location = New System.Drawing.Point(14, 330)
        Me.pnlPemisahDetail.Name = "pnlPemisahDetail"
        Me.pnlPemisahDetail.Size = New System.Drawing.Size(248, 1)
        Me.pnlPemisahDetail.TabIndex = 5
        '
        'lblDetailTarif
        '
        Me.lblDetailTarif.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblDetailTarif.ForeColor = System.Drawing.Color.White
        Me.lblDetailTarif.Location = New System.Drawing.Point(14, 338)
        Me.lblDetailTarif.Name = "lblDetailTarif"
        Me.lblDetailTarif.Size = New System.Drawing.Size(188, 28)
        Me.lblDetailTarif.TabIndex = 6
        Me.lblDetailTarif.Text = "Rp 0"
        '
        'lblSatuanTarif
        '
        Me.lblSatuanTarif.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular)
        Me.lblSatuanTarif.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblSatuanTarif.Location = New System.Drawing.Point(202, 343)
        Me.lblSatuanTarif.Name = "lblSatuanTarif"
        Me.lblSatuanTarif.Size = New System.Drawing.Size(60, 20)
        Me.lblSatuanTarif.TabIndex = 7
        Me.lblSatuanTarif.Text = "/ hari"
        Me.lblSatuanTarif.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnDetailFoto
        '
        Me.btnDetailFoto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDetailFoto.AutoSize = False
        Me.btnDetailFoto.BackColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnDetailFoto.BorderColor = System.Drawing.Color.Transparent
        Me.btnDetailFoto.BorderThickness = 0
        Me.btnDetailFoto.CornerRadius = 8
        Me.btnDetailFoto.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDetailFoto.FlatAppearance.BorderSize = 0
        Me.btnDetailFoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDetailFoto.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDetailFoto.ForeColor = System.Drawing.Color.White
        Me.btnDetailFoto.IconChar = FontAwesome.Sharp.IconChar.Expand
        Me.btnDetailFoto.IconColor = System.Drawing.Color.White
        Me.btnDetailFoto.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnDetailFoto.IconSize = 14
        Me.btnDetailFoto.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDetailFoto.Location = New System.Drawing.Point(14, 500)
        Me.btnDetailFoto.Name = "btnDetailFoto"
        Me.btnDetailFoto.Padding = New System.Windows.Forms.Padding(70, 0, 0, 0)
        Me.btnDetailFoto.Size = New System.Drawing.Size(248, 36)
        Me.btnDetailFoto.TabIndex = 8
        Me.btnDetailFoto.Text = " Perbesar Foto"
        Me.btnDetailFoto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDetailFoto.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnDetailFoto.UseVisualStyleBackColor = False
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
        Me.pnlGridContainer.Controls.Add(Me.dgvKendaraan)
        Me.pnlGridContainer.CornerRadius = 12
        Me.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGridContainer.Location = New System.Drawing.Point(0, 70)
        Me.pnlGridContainer.Name = "pnlGridContainer"
        Me.pnlGridContainer.Padding = New System.Windows.Forms.Padding(14)
        Me.pnlGridContainer.Size = New System.Drawing.Size(692, 550)
        Me.pnlGridContainer.TabIndex = 4
        '
        'dgvKendaraan
        '
        Me.dgvKendaraan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvKendaraan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvKendaraan.Location = New System.Drawing.Point(14, 14)
        Me.dgvKendaraan.Name = "dgvKendaraan"
        Me.dgvKendaraan.ShowCellToolTips = True
        Me.dgvKendaraan.Size = New System.Drawing.Size(685, 522)
        Me.dgvKendaraan.TabIndex = 0
        '
        'UcVehicles
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.Controls.Add(Me.pnlGridContainer)
        Me.Controls.Add(Me.pnlSpacerKanan)
        Me.Controls.Add(Me.pnlDetailKendaraan)
        Me.Controls.Add(Me.pnlSpacer)
        Me.Controls.Add(Me.pnlToolbar)
        Me.Name = "UcVehicles"
        Me.Size = New System.Drawing.Size(980, 620)
        Me.pnlToolbar.ResumeLayout(False)
        Me.pnlToolbar.PerformLayout()
        Me.flpFilterKiri.ResumeLayout(False)
        Me.flpFilterKiri.PerformLayout()
        Me.flpTombolAksi.ResumeLayout(False)
        Me.pnlDetailKendaraan.ResumeLayout(False)
        Me.pnlDetailKendaraan.PerformLayout()
        Me.pnlSpecContainer.ResumeLayout(False)
        Me.tblSpecUnit.ResumeLayout(False)
        Me.pnlSpecTahun.ResumeLayout(False)
        Me.pnlSpecTransmisi.ResumeLayout(False)
        Me.pnlSpecDenda.ResumeLayout(False)
        Me.pnlBingkaiFoto.ResumeLayout(False)
        CType(Me.picPreviewKendaraan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlGridContainer.ResumeLayout(False)
        CType(Me.dgvKendaraan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlToolbar As Global.RentFlow.RoundedPanel
    Friend WithEvents flpFilterKiri As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents flpTombolAksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents txtCariKendaraan As Global.RentFlow.ModernTextBox
    Friend WithEvents lblFilterKategori As System.Windows.Forms.Label
    Friend WithEvents cboFilterKategori As Global.RentFlow.ModernComboBox
    Friend WithEvents lblFilterStatus As System.Windows.Forms.Label
    Friend WithEvents cboFilterStatus As Global.RentFlow.ModernComboBox
    Friend WithEvents btnRefreshKendaraan As Global.RentFlow.RoundedButton
    Friend WithEvents btnHapusKendaraan As Global.RentFlow.RoundedButton
    Friend WithEvents btnEditKendaraan As Global.RentFlow.RoundedButton
    Friend WithEvents btnTambahKendaraan As Global.RentFlow.RoundedButton
    Friend WithEvents pnlSpacer As System.Windows.Forms.Panel
    Friend WithEvents pnlDetailKendaraan As Global.RentFlow.RoundedPanel
    Friend WithEvents lblJudulDetail As System.Windows.Forms.Label
    Friend WithEvents lblRiwayatUnit As System.Windows.Forms.Label
    Friend WithEvents pnlBingkaiFoto As Global.RentFlow.RoundedPanel
    Friend WithEvents picPreviewKendaraan As System.Windows.Forms.PictureBox
    Friend WithEvents lblDetailNamaUnit As System.Windows.Forms.Label
    Friend WithEvents lblDetailPlatKategori As System.Windows.Forms.Label
    Friend WithEvents pnlSpecContainer As Global.RentFlow.RoundedPanel
    Friend WithEvents tblSpecUnit As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlSpecTahun As System.Windows.Forms.Panel
    Friend WithEvents lblCaptionSpecTahun As System.Windows.Forms.Label
    Friend WithEvents lblNilaiSpecTahun As System.Windows.Forms.Label
    Friend WithEvents pnlPemisahSpec1 As System.Windows.Forms.Panel
    Friend WithEvents pnlSpecTransmisi As System.Windows.Forms.Panel
    Friend WithEvents lblCaptionSpecTransmisi As System.Windows.Forms.Label
    Friend WithEvents lblNilaiSpecTransmisi As System.Windows.Forms.Label
    Friend WithEvents pnlPemisahSpec2 As System.Windows.Forms.Panel
    Friend WithEvents pnlSpecDenda As System.Windows.Forms.Panel
    Friend WithEvents lblCaptionSpecDenda As System.Windows.Forms.Label
    Friend WithEvents lblNilaiSpecDenda As System.Windows.Forms.Label
    Friend WithEvents pnlPemisahDetail As System.Windows.Forms.Panel
    Friend WithEvents lblDetailTarif As System.Windows.Forms.Label
    Friend WithEvents lblSatuanTarif As System.Windows.Forms.Label
    Friend WithEvents btnDetailFoto As Global.RentFlow.RoundedButton
    Friend WithEvents pnlSpacerKanan As System.Windows.Forms.Panel
    Friend WithEvents pnlGridContainer As Global.RentFlow.RoundedPanel
    Friend WithEvents dgvKendaraan As System.Windows.Forms.DataGridView

End Class
