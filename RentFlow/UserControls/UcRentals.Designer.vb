Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcRentals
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UcRentals))
        pnlToolbar = New RoundedPanel()
        flpTombolAksi = New FlowLayoutPanel()
        btnSewaBaru = New RoundedButton()
        btnProsesKembali = New RoundedButton()
        btnPerpanjangSewa = New RoundedButton()
        btnBayarSisa = New RoundedButton()
        btnCetakDokumen = New RoundedButton()
        btnBatalkanSewa = New RoundedButton()
        btnRefreshSewa = New RoundedButton()
        flpFilterKiri = New FlowLayoutPanel()
        txtCariSewa = New ModernTextBox()
        cboFilterStatusSewa = New ModernComboBox()
        pnlSpacer = New Panel()
        pnlGridContainer = New RoundedPanel()
        dgvTransaksi = New DataGridView()
        pnlHeaderTabelSewa = New Panel()
        lblRingkasanSewa = New Label()
        lblJudulTabelSewa = New Label()
        picJudulTabelSewa = New FontAwesome.Sharp.IconPictureBox()
        cmsCetakDokumen = New ContextMenuStrip(components)
        mnuCetakStruk = New ToolStripMenuItem()
        mnuCetakBast = New ToolStripMenuItem()
        cmsKlikKananTransaksi = New ContextMenuStrip(components)
        mnuCtxAmbilUnit = New ToolStripMenuItem()
        mnuCtxProsesKembali = New ToolStripMenuItem()
        mnuCtxPerpanjangSewa = New ToolStripMenuItem()
        mnuCtxBayarSisa = New ToolStripMenuItem()
        mnuCtxWhatsApp = New ToolStripMenuItem()
        mnuCtxBatalkanSewa = New ToolStripMenuItem()
        mnuCtxSep = New ToolStripSeparator()
        mnuCtxCetakStruk = New ToolStripMenuItem()
        mnuCtxCetakBast = New ToolStripMenuItem()
        mnuCtxRefresh = New ToolStripMenuItem()
        prdStruk = New Printing.PrintDocument()
        ppdStruk = New PrintPreviewDialog()
        pnlToolbar.SuspendLayout()
        flpTombolAksi.SuspendLayout()
        flpFilterKiri.SuspendLayout()
        pnlGridContainer.SuspendLayout()
        CType(dgvTransaksi, ComponentModel.ISupportInitialize).BeginInit()
        pnlHeaderTabelSewa.SuspendLayout()
        CType(picJudulTabelSewa, ComponentModel.ISupportInitialize).BeginInit()
        cmsCetakDokumen.SuspendLayout()
        cmsKlikKananTransaksi.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlToolbar
        ' 
        pnlToolbar.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlToolbar.BackColor = Color.White
        pnlToolbar.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlToolbar.Controls.Add(flpTombolAksi)
        pnlToolbar.Controls.Add(flpFilterKiri)
        pnlToolbar.Dock = DockStyle.Top
        pnlToolbar.Location = New Point(0, 0)
        pnlToolbar.Name = "pnlToolbar"
        pnlToolbar.Padding = New Padding(12, 6, 12, 6)
        pnlToolbar.Size = New Size(980, 58)
        pnlToolbar.TabIndex = 0
        ' 
        ' flpTombolAksi
        ' 
        flpTombolAksi.AutoSize = True
        flpTombolAksi.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpTombolAksi.BackColor = Color.White
        flpTombolAksi.Controls.Add(btnSewaBaru)
        flpTombolAksi.Controls.Add(btnProsesKembali)
        flpTombolAksi.Controls.Add(btnPerpanjangSewa)
        flpTombolAksi.Controls.Add(btnBayarSisa)
        flpTombolAksi.Controls.Add(btnCetakDokumen)
        flpTombolAksi.Controls.Add(btnBatalkanSewa)
        flpTombolAksi.Controls.Add(btnRefreshSewa)
        flpTombolAksi.Dock = DockStyle.Right
        flpTombolAksi.Location = New Point(304, 6)
        flpTombolAksi.Margin = New Padding(0)
        flpTombolAksi.Name = "flpTombolAksi"
        flpTombolAksi.Padding = New Padding(0, 6, 0, 0)
        flpTombolAksi.Size = New Size(664, 46)
        flpTombolAksi.TabIndex = 1
        flpTombolAksi.WrapContents = False
        ' 
        ' btnSewaBaru
        ' 
        btnSewaBaru.BackColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        btnSewaBaru.BorderColor = Color.Transparent
        btnSewaBaru.Cursor = Cursors.Hand
        btnSewaBaru.FlatAppearance.BorderSize = 0
        btnSewaBaru.FlatStyle = FlatStyle.Flat
        btnSewaBaru.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnSewaBaru.ForeColor = Color.White
        btnSewaBaru.IconChar = FontAwesome.Sharp.IconChar.Add
        btnSewaBaru.IconColor = Color.White
        btnSewaBaru.IconFont = FontAwesome.Sharp.IconFont.Auto
        btnSewaBaru.IconSize = 14
        btnSewaBaru.ImageAlign = ContentAlignment.MiddleLeft
        btnSewaBaru.Location = New Point(4, 6)
        btnSewaBaru.Margin = New Padding(4, 0, 0, 0)
        btnSewaBaru.Name = "btnSewaBaru"
        btnSewaBaru.Padding = New Padding(8, 0, 2, 0)
        btnSewaBaru.Size = New Size(104, 34)
        btnSewaBaru.TabIndex = 0
        btnSewaBaru.Text = " Sewa Baru"
        btnSewaBaru.TextImageRelation = TextImageRelation.ImageBeforeText
        btnSewaBaru.UseVisualStyleBackColor = False
        ' 
        ' btnProsesKembali
        ' 
        btnProsesKembali.BackColor = Color.White
        btnProsesKembali.BorderColor = Color.FromArgb(CByte(198), CByte(223), CByte(206))
        btnProsesKembali.BorderThickness = 1
        btnProsesKembali.Cursor = Cursors.Hand
        btnProsesKembali.FlatAppearance.BorderSize = 0
        btnProsesKembali.FlatStyle = FlatStyle.Flat
        btnProsesKembali.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnProsesKembali.ForeColor = Color.FromArgb(CByte(22), CByte(101), CByte(52))
        btnProsesKembali.IconChar = FontAwesome.Sharp.IconChar.RotateBack
        btnProsesKembali.IconColor = Color.FromArgb(CByte(22), CByte(101), CByte(52))
        btnProsesKembali.IconFont = FontAwesome.Sharp.IconFont.Auto
        btnProsesKembali.IconSize = 14
        btnProsesKembali.ImageAlign = ContentAlignment.MiddleLeft
        btnProsesKembali.Location = New Point(112, 6)
        btnProsesKembali.Margin = New Padding(4, 0, 0, 0)
        btnProsesKembali.Name = "btnProsesKembali"
        btnProsesKembali.Padding = New Padding(8, 0, 2, 0)
        btnProsesKembali.Size = New Size(128, 34)
        btnProsesKembali.TabIndex = 1
        btnProsesKembali.Text = " Proses Kembali"
        btnProsesKembali.TextImageRelation = TextImageRelation.ImageBeforeText
        btnProsesKembali.UseVisualStyleBackColor = False
        ' 
        ' btnPerpanjangSewa
        ' 
        btnPerpanjangSewa.BackColor = Color.White
        btnPerpanjangSewa.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        btnPerpanjangSewa.BorderThickness = 1
        btnPerpanjangSewa.Cursor = Cursors.Hand
        btnPerpanjangSewa.FlatAppearance.BorderSize = 0
        btnPerpanjangSewa.FlatStyle = FlatStyle.Flat
        btnPerpanjangSewa.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnPerpanjangSewa.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        btnPerpanjangSewa.IconChar = FontAwesome.Sharp.IconChar.CalendarPlus
        btnPerpanjangSewa.IconColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        btnPerpanjangSewa.IconFont = FontAwesome.Sharp.IconFont.Auto
        btnPerpanjangSewa.IconSize = 14
        btnPerpanjangSewa.ImageAlign = ContentAlignment.MiddleLeft
        btnPerpanjangSewa.Location = New Point(244, 6)
        btnPerpanjangSewa.Margin = New Padding(4, 0, 0, 0)
        btnPerpanjangSewa.Name = "btnPerpanjangSewa"
        btnPerpanjangSewa.Padding = New Padding(8, 0, 4, 0)
        btnPerpanjangSewa.Size = New Size(108, 34)
        btnPerpanjangSewa.TabIndex = 2
        btnPerpanjangSewa.Text = " Perpanjang"
        btnPerpanjangSewa.TextImageRelation = TextImageRelation.ImageBeforeText
        btnPerpanjangSewa.UseVisualStyleBackColor = False
        ' 
        ' btnBayarSisa
        ' 
        btnBayarSisa.BackColor = Color.White
        btnBayarSisa.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        btnBayarSisa.BorderThickness = 1
        btnBayarSisa.Cursor = Cursors.Hand
        btnBayarSisa.FlatAppearance.BorderSize = 0
        btnBayarSisa.FlatStyle = FlatStyle.Flat
        btnBayarSisa.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnBayarSisa.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        btnBayarSisa.IconChar = FontAwesome.Sharp.IconChar.SackDollar
        btnBayarSisa.IconColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        btnBayarSisa.IconFont = FontAwesome.Sharp.IconFont.Auto
        btnBayarSisa.IconSize = 14
        btnBayarSisa.ImageAlign = ContentAlignment.MiddleLeft
        btnBayarSisa.Location = New Point(356, 6)
        btnBayarSisa.Margin = New Padding(4, 0, 0, 0)
        btnBayarSisa.Name = "btnBayarSisa"
        btnBayarSisa.Padding = New Padding(8, 0, 4, 0)
        btnBayarSisa.Size = New Size(122, 34)
        btnBayarSisa.TabIndex = 3
        btnBayarSisa.Text = " Bayar Sisa"
        btnBayarSisa.TextImageRelation = TextImageRelation.ImageBeforeText
        btnBayarSisa.UseVisualStyleBackColor = False
        ' 
        ' btnCetakDokumen
        ' 
        btnCetakDokumen.BackColor = Color.White
        btnCetakDokumen.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        btnCetakDokumen.BorderThickness = 1
        btnCetakDokumen.Cursor = Cursors.Hand
        btnCetakDokumen.FlatAppearance.BorderSize = 0
        btnCetakDokumen.FlatStyle = FlatStyle.Flat
        btnCetakDokumen.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnCetakDokumen.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        btnCetakDokumen.IconChar = FontAwesome.Sharp.IconChar.Print
        btnCetakDokumen.IconColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        btnCetakDokumen.IconFont = FontAwesome.Sharp.IconFont.Auto
        btnCetakDokumen.IconSize = 14
        btnCetakDokumen.ImageAlign = ContentAlignment.MiddleLeft
        btnCetakDokumen.Location = New Point(482, 6)
        btnCetakDokumen.Margin = New Padding(4, 0, 0, 0)
        btnCetakDokumen.Name = "btnCetakDokumen"
        btnCetakDokumen.Padding = New Padding(8, 0, 4, 0)
        btnCetakDokumen.Size = New Size(86, 34)
        btnCetakDokumen.TabIndex = 4
        btnCetakDokumen.Text = " Cetak"
        btnCetakDokumen.TextImageRelation = TextImageRelation.ImageBeforeText
        btnCetakDokumen.UseVisualStyleBackColor = False
        ' 
        ' btnBatalkanSewa
        ' 
        btnBatalkanSewa.BackColor = Color.White
        btnBatalkanSewa.BorderColor = Color.FromArgb(CByte(232), CByte(194), CByte(194))
        btnBatalkanSewa.BorderThickness = 1
        btnBatalkanSewa.Cursor = Cursors.Hand
        btnBatalkanSewa.FlatAppearance.BorderSize = 0
        btnBatalkanSewa.FlatStyle = FlatStyle.Flat
        btnBatalkanSewa.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnBatalkanSewa.ForeColor = Color.FromArgb(CByte(153), CByte(27), CByte(27))
        btnBatalkanSewa.IconChar = FontAwesome.Sharp.IconChar.Cancel
        btnBatalkanSewa.IconColor = Color.FromArgb(CByte(153), CByte(27), CByte(27))
        btnBatalkanSewa.IconFont = FontAwesome.Sharp.IconFont.Auto
        btnBatalkanSewa.IconSize = 14
        btnBatalkanSewa.ImageAlign = ContentAlignment.MiddleLeft
        btnBatalkanSewa.Location = New Point(572, 6)
        btnBatalkanSewa.Margin = New Padding(4, 0, 0, 0)
        btnBatalkanSewa.Name = "btnBatalkanSewa"
        btnBatalkanSewa.Padding = New Padding(8, 0, 4, 0)
        btnBatalkanSewa.Size = New Size(92, 34)
        btnBatalkanSewa.TabIndex = 5
        btnBatalkanSewa.Text = " Batalkan"
        btnBatalkanSewa.TextImageRelation = TextImageRelation.ImageBeforeText
        btnBatalkanSewa.UseVisualStyleBackColor = False
        ' 
        ' btnRefreshSewa
        ' 
        btnRefreshSewa.AutoSize = False
        btnRefreshSewa.BackColor = Color.White
        btnRefreshSewa.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        btnRefreshSewa.BorderThickness = 1
        btnRefreshSewa.CornerRadius = 8
        btnRefreshSewa.Cursor = Cursors.Hand
        btnRefreshSewa.FlatAppearance.BorderSize = 0
        btnRefreshSewa.FlatStyle = FlatStyle.Flat
        btnRefreshSewa.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnRefreshSewa.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        btnRefreshSewa.IconChar = FontAwesome.Sharp.IconChar.ArrowsRotate
        btnRefreshSewa.IconColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        btnRefreshSewa.IconFont = FontAwesome.Sharp.IconFont.Auto
        btnRefreshSewa.IconSize = 14
        btnRefreshSewa.ImageAlign = ContentAlignment.MiddleLeft
        btnRefreshSewa.Location = New Point(668, 6)
        btnRefreshSewa.Margin = New Padding(4, 0, 0, 0)
        btnRefreshSewa.Name = "btnRefreshSewa"
        btnRefreshSewa.Padding = New Padding(8, 0, 2, 0)
        btnRefreshSewa.Size = New Size(94, 34)
        btnRefreshSewa.TabIndex = 6
        btnRefreshSewa.Text = " Refresh"
        btnRefreshSewa.TextAlign = ContentAlignment.MiddleCenter
        btnRefreshSewa.TextImageRelation = TextImageRelation.ImageBeforeText
        btnRefreshSewa.UseVisualStyleBackColor = False
        ' 
        ' flpFilterKiri
        ' 
        flpFilterKiri.AutoSize = True
        flpFilterKiri.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpFilterKiri.BackColor = Color.White
        flpFilterKiri.Controls.Add(txtCariSewa)
        flpFilterKiri.Controls.Add(cboFilterStatusSewa)
        flpFilterKiri.Dock = DockStyle.Left
        flpFilterKiri.Location = New Point(12, 6)
        flpFilterKiri.Margin = New Padding(0)
        flpFilterKiri.Name = "flpFilterKiri"
        flpFilterKiri.Padding = New Padding(0, 6, 0, 0)
        flpFilterKiri.Size = New Size(270, 46)
        flpFilterKiri.TabIndex = 0
        flpFilterKiri.WrapContents = False
        ' 
        ' txtCariSewa
        ' 
        txtCariSewa.BackColor = Color.White
        txtCariSewa.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        txtCariSewa.FocusBorderColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        txtCariSewa.Font = New Font("Segoe UI", 9.0F)
        txtCariSewa.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        txtCariSewa.IconChar = FontAwesome.Sharp.IconChar.Search
        txtCariSewa.IconColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        txtCariSewa.Location = New Point(0, 7)
        txtCariSewa.Margin = New Padding(0, 1, 6, 0)
        txtCariSewa.MinimumSize = New Size(60, 30)
        txtCariSewa.Name = "txtCariSewa"
        txtCariSewa.PlaceholderText = "Kode, pelanggan, plat..."
        txtCariSewa.Size = New Size(156, 32)
        txtCariSewa.TabIndex = 0
        ' 
        ' cboFilterStatusSewa
        ' 
        cboFilterStatusSewa.BackColor = Color.White
        cboFilterStatusSewa.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        cboFilterStatusSewa.FocusBorderColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        cboFilterStatusSewa.Font = New Font("Segoe UI", 9.0F)
        cboFilterStatusSewa.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        cboFilterStatusSewa.Items.AddRange(New Object() {"Semua Status", "Active", "Reserved", "Completed", "Cancelled"})
        cboFilterStatusSewa.Location = New Point(162, 7)
        cboFilterStatusSewa.Margin = New Padding(0, 1, 0, 0)
        cboFilterStatusSewa.MinimumSize = New Size(60, 28)
        cboFilterStatusSewa.Name = "cboFilterStatusSewa"
        cboFilterStatusSewa.Size = New Size(108, 32)
        cboFilterStatusSewa.TabIndex = 1
        ' 
        ' pnlSpacer
        ' 
        pnlSpacer.BackColor = Color.FromArgb(CByte(247), CByte(243), CByte(236))
        pnlSpacer.Dock = DockStyle.Top
        pnlSpacer.Location = New Point(0, 58)
        pnlSpacer.Name = "pnlSpacer"
        pnlSpacer.Size = New Size(980, 12)
        pnlSpacer.TabIndex = 1
        ' 
        ' pnlGridContainer
        ' 
        pnlGridContainer.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlGridContainer.BackColor = Color.White
        pnlGridContainer.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlGridContainer.Controls.Add(dgvTransaksi)
        pnlGridContainer.Controls.Add(pnlHeaderTabelSewa)
        pnlGridContainer.Dock = DockStyle.Fill
        pnlGridContainer.Location = New Point(0, 70)
        pnlGridContainer.Name = "pnlGridContainer"
        pnlGridContainer.Padding = New Padding(16, 10, 16, 12)
        pnlGridContainer.Size = New Size(980, 550)
        pnlGridContainer.TabIndex = 2
        ' 
        ' dgvTransaksi
        ' 
        dgvTransaksi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTransaksi.Dock = DockStyle.Fill
        dgvTransaksi.Location = New Point(16, 44)
        dgvTransaksi.Name = "dgvTransaksi"
        dgvTransaksi.Size = New Size(948, 494)
        dgvTransaksi.TabIndex = 1
        ' 
        ' pnlHeaderTabelSewa
        ' 
        pnlHeaderTabelSewa.BackColor = Color.White
        pnlHeaderTabelSewa.Controls.Add(lblRingkasanSewa)
        pnlHeaderTabelSewa.Controls.Add(lblJudulTabelSewa)
        pnlHeaderTabelSewa.Controls.Add(picJudulTabelSewa)
        pnlHeaderTabelSewa.Dock = DockStyle.Top
        pnlHeaderTabelSewa.Location = New Point(16, 10)
        pnlHeaderTabelSewa.Name = "pnlHeaderTabelSewa"
        pnlHeaderTabelSewa.Padding = New Padding(0, 0, 0, 6)
        pnlHeaderTabelSewa.Size = New Size(948, 34)
        pnlHeaderTabelSewa.TabIndex = 0
        ' 
        ' lblRingkasanSewa
        ' 
        lblRingkasanSewa.AutoSize = True
        lblRingkasanSewa.Dock = DockStyle.Right
        lblRingkasanSewa.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblRingkasanSewa.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblRingkasanSewa.Location = New Point(740, 0)
        lblRingkasanSewa.Name = "lblRingkasanSewa"
        lblRingkasanSewa.Padding = New Padding(0, 0, 0, 4)
        lblRingkasanSewa.Size = New Size(208, 19)
        lblRingkasanSewa.TabIndex = 2
        lblRingkasanSewa.Text = "0 transaksi  |  Aktif: 0  |  Terlambat: 0"
        lblRingkasanSewa.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' lblJudulTabelSewa
        ' 
        lblJudulTabelSewa.AutoSize = True
        lblJudulTabelSewa.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblJudulTabelSewa.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        lblJudulTabelSewa.Location = New Point(24, 3)
        lblJudulTabelSewa.Name = "lblJudulTabelSewa"
        lblJudulTabelSewa.Size = New Size(155, 19)
        lblJudulTabelSewa.TabIndex = 1
        lblJudulTabelSewa.Text = "Daftar Transaksi Sewa"
        ' 
        ' picJudulTabelSewa
        ' 
        picJudulTabelSewa.BackColor = Color.White
        picJudulTabelSewa.ForeColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        picJudulTabelSewa.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar
        picJudulTabelSewa.IconColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        picJudulTabelSewa.IconFont = FontAwesome.Sharp.IconFont.Auto
        picJudulTabelSewa.IconSize = 18
        picJudulTabelSewa.Location = New Point(0, 4)
        picJudulTabelSewa.Name = "picJudulTabelSewa"
        picJudulTabelSewa.Size = New Size(18, 18)
        picJudulTabelSewa.TabIndex = 0
        picJudulTabelSewa.TabStop = False
        ' 
        ' cmsCetakDokumen
        ' 
        cmsCetakDokumen.BackColor = Color.White
        cmsCetakDokumen.Font = New Font("Segoe UI", 9.0F)
        cmsCetakDokumen.Items.AddRange(New ToolStripItem() {mnuCetakStruk, mnuCetakBast})
        cmsCetakDokumen.Name = "cmsCetakDokumen"
        cmsCetakDokumen.ShowImageMargin = False
        cmsCetakDokumen.Size = New Size(204, 48)
        ' 
        ' mnuCetakStruk
        ' 
        mnuCetakStruk.Name = "mnuCetakStruk"
        mnuCetakStruk.Size = New Size(203, 22)
        mnuCetakStruk.Text = "Cetak Struk / Kuitansi"
        ' 
        ' mnuCetakBast
        ' 
        mnuCetakBast.Name = "mnuCetakBast"
        mnuCetakBast.Size = New Size(203, 22)
        mnuCetakBast.Text = "Cetak Surat Perjanjian (BAST)"
        ' 
        ' cmsKlikKananTransaksi
        ' 
        cmsKlikKananTransaksi.BackColor = Color.White
        cmsKlikKananTransaksi.Font = New Font("Segoe UI", 9.0F)
        cmsKlikKananTransaksi.Items.AddRange(New ToolStripItem() {mnuCtxAmbilUnit, mnuCtxProsesKembali, mnuCtxPerpanjangSewa, mnuCtxBayarSisa, mnuCtxWhatsApp, mnuCtxBatalkanSewa, mnuCtxSep, mnuCtxCetakStruk, mnuCtxCetakBast, mnuCtxRefresh})
        cmsKlikKananTransaksi.Name = "cmsKlikKananTransaksi"
        cmsKlikKananTransaksi.ShowImageMargin = False
        cmsKlikKananTransaksi.Size = New Size(228, 208)
        ' 
        ' mnuCtxAmbilUnit
        ' 
        mnuCtxAmbilUnit.Name = "mnuCtxAmbilUnit"
        mnuCtxAmbilUnit.Size = New Size(227, 22)
        mnuCtxAmbilUnit.Text = "Konfirmasi Ambil Unit (Booking)"
        ' 
        ' mnuCtxProsesKembali
        ' 
        mnuCtxProsesKembali.Name = "mnuCtxProsesKembali"
        mnuCtxProsesKembali.Size = New Size(227, 22)
        mnuCtxProsesKembali.Text = "Proses Pengembalian Unit"
        ' 
        ' mnuCtxPerpanjangSewa
        ' 
        mnuCtxPerpanjangSewa.Name = "mnuCtxPerpanjangSewa"
        mnuCtxPerpanjangSewa.Size = New Size(227, 22)
        mnuCtxPerpanjangSewa.Text = "Perpanjang Masa Sewa"
        ' 
        ' mnuCtxBayarSisa
        ' 
        mnuCtxBayarSisa.Name = "mnuCtxBayarSisa"
        mnuCtxBayarSisa.Size = New Size(227, 22)
        mnuCtxBayarSisa.Text = "Bayar Sisa && Riwayat Pembayaran"
        ' 
        ' mnuCtxWhatsApp
        ' 
        mnuCtxWhatsApp.Name = "mnuCtxWhatsApp"
        mnuCtxWhatsApp.Size = New Size(227, 22)
        mnuCtxWhatsApp.Text = "Kirim Pengingat / Info WhatsApp"
        ' 
        ' mnuCtxBatalkanSewa
        ' 
        mnuCtxBatalkanSewa.ForeColor = Color.FromArgb(CByte(153), CByte(27), CByte(27))
        mnuCtxBatalkanSewa.Name = "mnuCtxBatalkanSewa"
        mnuCtxBatalkanSewa.Size = New Size(227, 22)
        mnuCtxBatalkanSewa.Text = "Batalkan Sewa / Reservasi"
        ' 
        ' mnuCtxSep
        ' 
        mnuCtxSep.Name = "mnuCtxSep"
        mnuCtxSep.Size = New Size(224, 6)
        ' 
        ' mnuCtxCetakStruk
        ' 
        mnuCtxCetakStruk.Name = "mnuCtxCetakStruk"
        mnuCtxCetakStruk.Size = New Size(227, 22)
        mnuCtxCetakStruk.Text = "Cetak Struk / Kuitansi"
        ' 
        ' mnuCtxCetakBast
        ' 
        mnuCtxCetakBast.Name = "mnuCtxCetakBast"
        mnuCtxCetakBast.Size = New Size(227, 22)
        mnuCtxCetakBast.Text = "Cetak Surat Perjanjian (BAST)"
        ' 
        ' mnuCtxRefresh
        ' 
        mnuCtxRefresh.Name = "mnuCtxRefresh"
        mnuCtxRefresh.Size = New Size(227, 22)
        mnuCtxRefresh.Text = "Muat Ulang Data (Refresh)"
        ' 
        ' prdStruk
        ' 
        prdStruk.DocumentName = "Struk Transaksi RentFlow"
        ' 
        ' ppdStruk
        ' 
        ppdStruk.AutoScrollMargin = New Size(0, 0)
        ppdStruk.AutoScrollMinSize = New Size(0, 0)
        ppdStruk.ClientSize = New Size(800, 600)
        ppdStruk.Document = prdStruk
        ppdStruk.Enabled = True
        ppdStruk.Icon = CType(resources.GetObject("ppdStruk.Icon"), Icon)
        ppdStruk.Name = "ppdStruk"
        ppdStruk.Visible = False
        ' 
        ' UcRentals
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(247), CByte(243), CByte(236))
        Controls.Add(pnlGridContainer)
        Controls.Add(pnlSpacer)
        Controls.Add(pnlToolbar)
        Name = "UcRentals"
        Size = New Size(980, 620)
        pnlToolbar.ResumeLayout(False)
        pnlToolbar.PerformLayout()
        flpTombolAksi.ResumeLayout(False)
        flpFilterKiri.ResumeLayout(False)
        pnlGridContainer.ResumeLayout(False)
        CType(dgvTransaksi, ComponentModel.ISupportInitialize).EndInit()
        pnlHeaderTabelSewa.ResumeLayout(False)
        pnlHeaderTabelSewa.PerformLayout()
        CType(picJudulTabelSewa, ComponentModel.ISupportInitialize).EndInit()
        cmsCetakDokumen.ResumeLayout(False)
        cmsKlikKananTransaksi.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlToolbar As Global.RentFlow.RoundedPanel
    Friend WithEvents flpFilterKiri As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents flpTombolAksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents txtCariSewa As Global.RentFlow.ModernTextBox
    Friend WithEvents cboFilterStatusSewa As Global.RentFlow.ModernComboBox
    Friend WithEvents btnSewaBaru As Global.RentFlow.RoundedButton
    Friend WithEvents btnProsesKembali As Global.RentFlow.RoundedButton
    Friend WithEvents btnBayarSisa As Global.RentFlow.RoundedButton
    Friend WithEvents btnPerpanjangSewa As Global.RentFlow.RoundedButton
    Friend WithEvents btnCetakDokumen As Global.RentFlow.RoundedButton
    Friend WithEvents btnBatalkanSewa As Global.RentFlow.RoundedButton
    Friend WithEvents btnRefreshSewa As Global.RentFlow.RoundedButton
    Friend WithEvents cmsCetakDokumen As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents mnuCetakStruk As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCetakBast As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cmsKlikKananTransaksi As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents mnuCtxAmbilUnit As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCtxProsesKembali As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCtxPerpanjangSewa As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCtxBayarSisa As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCtxWhatsApp As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCtxBatalkanSewa As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCtxSep As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuCtxCetakStruk As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCtxCetakBast As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCtxRefresh As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents pnlSpacer As System.Windows.Forms.Panel
    Friend WithEvents pnlGridContainer As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlHeaderTabelSewa As System.Windows.Forms.Panel
    Friend WithEvents picJudulTabelSewa As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblJudulTabelSewa As System.Windows.Forms.Label
    Friend WithEvents lblRingkasanSewa As System.Windows.Forms.Label
    Friend WithEvents dgvTransaksi As System.Windows.Forms.DataGridView
    Friend WithEvents prdStruk As System.Drawing.Printing.PrintDocument
    Friend WithEvents ppdStruk As System.Windows.Forms.PrintPreviewDialog

End Class
