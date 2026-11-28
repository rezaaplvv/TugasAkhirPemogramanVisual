Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcReports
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
        Me.btnTampilkanLaporan = New Global.RentFlow.RoundedButton()
        Me.btnExportExcel = New Global.RentFlow.RoundedButton()
        Me.flpFilterKiri = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblJenisLaporan = New System.Windows.Forms.Label()
        Me.cboJenisLaporan = New Global.RentFlow.ModernComboBox()
        Me.lblDari = New System.Windows.Forms.Label()
        Me.pnlDariTanggal = New Global.RentFlow.RoundedPanel()
        Me.pnlClipDari = New System.Windows.Forms.Panel()
        Me.dtpDariTanggal = New System.Windows.Forms.DateTimePicker()
        Me.lblSampai = New System.Windows.Forms.Label()
        Me.pnlSampaiTanggal = New Global.RentFlow.RoundedPanel()
        Me.pnlClipSampai = New System.Windows.Forms.Panel()
        Me.dtpSampaiTanggal = New System.Windows.Forms.DateTimePicker()
        Me.pnlSpacerAtas = New System.Windows.Forms.Panel()
        Me.tlpRingkasanLaporan = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlKartuPemasukan = New Global.RentFlow.RoundedPanel()
        Me.pnlIkonPemasukan = New Global.RentFlow.RoundedPanel()
        Me.picPemasukan = New FontAwesome.Sharp.IconPictureBox()
        Me.lblSubPemasukan = New System.Windows.Forms.Label()
        Me.lblTotalPemasukan = New System.Windows.Forms.Label()
        Me.lblJudulPemasukan = New System.Windows.Forms.Label()
        Me.pnlKartuPengeluaran = New Global.RentFlow.RoundedPanel()
        Me.pnlIkonPengeluaran = New Global.RentFlow.RoundedPanel()
        Me.picPengeluaran = New FontAwesome.Sharp.IconPictureBox()
        Me.lblSubPengeluaran = New System.Windows.Forms.Label()
        Me.lblTotalPengeluaran = New System.Windows.Forms.Label()
        Me.lblJudulPengeluaran = New System.Windows.Forms.Label()
        Me.pnlKartuLabaBersih = New Global.RentFlow.RoundedPanel()
        Me.pnlIkonLabaBersih = New Global.RentFlow.RoundedPanel()
        Me.picLabaBersih = New FontAwesome.Sharp.IconPictureBox()
        Me.lblSubLabaBersih = New System.Windows.Forms.Label()
        Me.lblLabaBersih = New System.Windows.Forms.Label()
        Me.lblJudulLabaBersih = New System.Windows.Forms.Label()
        Me.pnlGridContainer = New Global.RentFlow.RoundedPanel()
        Me.dgvLaporan = New System.Windows.Forms.DataGridView()
        Me.pnlHeaderTabelLaporan = New System.Windows.Forms.Panel()
        Me.lblRingkasanTabel = New System.Windows.Forms.Label()
        Me.lblJudulTabelLaporan = New System.Windows.Forms.Label()
        Me.picJudulTabelLaporan = New FontAwesome.Sharp.IconPictureBox()
        Me.sfdExcel = New System.Windows.Forms.SaveFileDialog()
        Me.pnlToolbar.SuspendLayout()
        Me.flpTombolAksi.SuspendLayout()
        Me.flpFilterKiri.SuspendLayout()
        Me.pnlDariTanggal.SuspendLayout()
        Me.pnlClipDari.SuspendLayout()
        Me.pnlSampaiTanggal.SuspendLayout()
        Me.pnlClipSampai.SuspendLayout()
        Me.tlpRingkasanLaporan.SuspendLayout()
        Me.pnlKartuPemasukan.SuspendLayout()
        Me.pnlIkonPemasukan.SuspendLayout()
        CType(Me.picPemasukan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlKartuPengeluaran.SuspendLayout()
        Me.pnlIkonPengeluaran.SuspendLayout()
        CType(Me.picPengeluaran, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlKartuLabaBersih.SuspendLayout()
        Me.pnlIkonLabaBersih.SuspendLayout()
        CType(Me.picLabaBersih, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlGridContainer.SuspendLayout()
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeaderTabelLaporan.SuspendLayout()
        CType(Me.picJudulTabelLaporan, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.flpFilterKiri.Controls.Add(Me.lblJenisLaporan)
        Me.flpFilterKiri.Controls.Add(Me.cboJenisLaporan)
        Me.flpFilterKiri.Controls.Add(Me.lblDari)
        Me.flpFilterKiri.Controls.Add(Me.pnlDariTanggal)
        Me.flpFilterKiri.Controls.Add(Me.lblSampai)
        Me.flpFilterKiri.Controls.Add(Me.pnlSampaiTanggal)
        Me.flpFilterKiri.Dock = System.Windows.Forms.DockStyle.Left
        Me.flpFilterKiri.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
        Me.flpFilterKiri.Location = New System.Drawing.Point(12, 6)
        Me.flpFilterKiri.Margin = New System.Windows.Forms.Padding(0)
        Me.flpFilterKiri.Name = "flpFilterKiri"
        Me.flpFilterKiri.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.flpFilterKiri.Size = New System.Drawing.Size(618, 46)
        Me.flpFilterKiri.TabIndex = 0
        Me.flpFilterKiri.WrapContents = False
        '
        'lblJenisLaporan
        '
        Me.lblJenisLaporan.AutoSize = True
        Me.lblJenisLaporan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJenisLaporan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblJenisLaporan.Location = New System.Drawing.Point(0, 14)
        Me.lblJenisLaporan.Margin = New System.Windows.Forms.Padding(0, 8, 4, 0)
        Me.lblJenisLaporan.Name = "lblJenisLaporan"
        Me.lblJenisLaporan.Size = New System.Drawing.Size(54, 15)
        Me.lblJenisLaporan.TabIndex = 0
        Me.lblJenisLaporan.Text = "Laporan:"
        '
        'cboJenisLaporan
        '
        Me.cboJenisLaporan.BackColor = System.Drawing.Color.White
        Me.cboJenisLaporan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.cboJenisLaporan.CornerRadius = 8
        Me.cboJenisLaporan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboJenisLaporan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboJenisLaporan.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cboJenisLaporan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboJenisLaporan.FormattingEnabled = True
        Me.cboJenisLaporan.Items.AddRange(New Object() {"Rekap Pendapatan Sewa", "Rekap Pengeluaran & Servis", "Rekap Keterlambatan & Denda"})
        Me.cboJenisLaporan.Location = New System.Drawing.Point(58, 7)
        Me.cboJenisLaporan.Margin = New System.Windows.Forms.Padding(0, 1, 10, 0)
        Me.cboJenisLaporan.Name = "cboJenisLaporan"
        Me.cboJenisLaporan.Size = New System.Drawing.Size(202, 32)
        Me.cboJenisLaporan.TabIndex = 1
        '
        'lblDari
        '
        Me.lblDari.AutoSize = True
        Me.lblDari.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDari.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblDari.Location = New System.Drawing.Point(270, 14)
        Me.lblDari.Margin = New System.Windows.Forms.Padding(0, 8, 4, 0)
        Me.lblDari.Name = "lblDari"
        Me.lblDari.Size = New System.Drawing.Size(32, 15)
        Me.lblDari.TabIndex = 2
        Me.lblDari.Text = "Dari:"
        '
        'pnlDariTanggal
        '
        Me.pnlDariTanggal.AccentLeftWidth = 0
        Me.pnlDariTanggal.BackColor = System.Drawing.Color.White
        Me.pnlDariTanggal.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlDariTanggal.BorderThickness = 1
        Me.pnlDariTanggal.Controls.Add(Me.pnlClipDari)
        Me.pnlDariTanggal.CornerRadius = 8
        Me.pnlDariTanggal.Location = New System.Drawing.Point(306, 7)
        Me.pnlDariTanggal.Margin = New System.Windows.Forms.Padding(0, 1, 10, 0)
        Me.pnlDariTanggal.Name = "pnlDariTanggal"
        Me.pnlDariTanggal.Size = New System.Drawing.Size(124, 32)
        Me.pnlDariTanggal.TabIndex = 3
        '
        'pnlClipDari
        '
        Me.pnlClipDari.BackColor = System.Drawing.Color.White
        Me.pnlClipDari.Controls.Add(Me.dtpDariTanggal)
        Me.pnlClipDari.Location = New System.Drawing.Point(6, 6)
        Me.pnlClipDari.Name = "pnlClipDari"
        Me.pnlClipDari.Size = New System.Drawing.Size(112, 20)
        Me.pnlClipDari.TabIndex = 0
        '
        'dtpDariTanggal
        '
        Me.dtpDariTanggal.CalendarForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.dtpDariTanggal.CalendarTitleBackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.dtpDariTanggal.CalendarTitleForeColor = System.Drawing.Color.White
        Me.dtpDariTanggal.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.dtpDariTanggal.CustomFormat = "dd/MM/yyyy"
        Me.dtpDariTanggal.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpDariTanggal.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDariTanggal.Location = New System.Drawing.Point(-2, -2)
        Me.dtpDariTanggal.Name = "dtpDariTanggal"
        Me.dtpDariTanggal.Size = New System.Drawing.Size(116, 23)
        Me.dtpDariTanggal.TabIndex = 0
        '
        'lblSampai
        '
        Me.lblSampai.AutoSize = True
        Me.lblSampai.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSampai.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblSampai.Location = New System.Drawing.Point(440, 14)
        Me.lblSampai.Margin = New System.Windows.Forms.Padding(0, 8, 4, 0)
        Me.lblSampai.Name = "lblSampai"
        Me.lblSampai.Size = New System.Drawing.Size(50, 15)
        Me.lblSampai.TabIndex = 4
        Me.lblSampai.Text = "Sampai:"
        '
        'pnlSampaiTanggal
        '
        Me.pnlSampaiTanggal.AccentLeftWidth = 0
        Me.pnlSampaiTanggal.BackColor = System.Drawing.Color.White
        Me.pnlSampaiTanggal.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlSampaiTanggal.BorderThickness = 1
        Me.pnlSampaiTanggal.Controls.Add(Me.pnlClipSampai)
        Me.pnlSampaiTanggal.CornerRadius = 8
        Me.pnlSampaiTanggal.Location = New System.Drawing.Point(494, 7)
        Me.pnlSampaiTanggal.Margin = New System.Windows.Forms.Padding(0, 1, 0, 0)
        Me.pnlSampaiTanggal.Name = "pnlSampaiTanggal"
        Me.pnlSampaiTanggal.Size = New System.Drawing.Size(124, 32)
        Me.pnlSampaiTanggal.TabIndex = 5
        '
        'pnlClipSampai
        '
        Me.pnlClipSampai.BackColor = System.Drawing.Color.White
        Me.pnlClipSampai.Controls.Add(Me.dtpSampaiTanggal)
        Me.pnlClipSampai.Location = New System.Drawing.Point(6, 6)
        Me.pnlClipSampai.Name = "pnlClipSampai"
        Me.pnlClipSampai.Size = New System.Drawing.Size(112, 20)
        Me.pnlClipSampai.TabIndex = 0
        '
        'dtpSampaiTanggal
        '
        Me.dtpSampaiTanggal.CalendarForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.dtpSampaiTanggal.CalendarTitleBackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.dtpSampaiTanggal.CalendarTitleForeColor = System.Drawing.Color.White
        Me.dtpSampaiTanggal.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.dtpSampaiTanggal.CustomFormat = "dd/MM/yyyy"
        Me.dtpSampaiTanggal.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpSampaiTanggal.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpSampaiTanggal.Location = New System.Drawing.Point(-2, -2)
        Me.dtpSampaiTanggal.Name = "dtpSampaiTanggal"
        Me.dtpSampaiTanggal.Size = New System.Drawing.Size(116, 23)
        Me.dtpSampaiTanggal.TabIndex = 0
        '
        'flpTombolAksi
        '
        Me.flpTombolAksi.AutoSize = True
        Me.flpTombolAksi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpTombolAksi.BackColor = System.Drawing.Color.White
        Me.flpTombolAksi.Controls.Add(Me.btnTampilkanLaporan)
        Me.flpTombolAksi.Controls.Add(Me.btnExportExcel)
        Me.flpTombolAksi.Dock = System.Windows.Forms.DockStyle.Right
        Me.flpTombolAksi.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
        Me.flpTombolAksi.Location = New System.Drawing.Point(718, 6)
        Me.flpTombolAksi.Margin = New System.Windows.Forms.Padding(0)
        Me.flpTombolAksi.Name = "flpTombolAksi"
        Me.flpTombolAksi.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.flpTombolAksi.Size = New System.Drawing.Size(248, 44)
        Me.flpTombolAksi.TabIndex = 1
        Me.flpTombolAksi.WrapContents = False
        '
        'btnTampilkanLaporan
        '
        Me.btnTampilkanLaporan.AutoSize = False
        Me.btnTampilkanLaporan.BackColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnTampilkanLaporan.BorderColor = System.Drawing.Color.Transparent
        Me.btnTampilkanLaporan.BorderThickness = 0
        Me.btnTampilkanLaporan.CornerRadius = 8
        Me.btnTampilkanLaporan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTampilkanLaporan.FlatAppearance.BorderSize = 0
        Me.btnTampilkanLaporan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTampilkanLaporan.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnTampilkanLaporan.ForeColor = System.Drawing.Color.White
        Me.btnTampilkanLaporan.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlassChart
        Me.btnTampilkanLaporan.IconColor = System.Drawing.Color.White
        Me.btnTampilkanLaporan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnTampilkanLaporan.IconSize = 14
        Me.btnTampilkanLaporan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTampilkanLaporan.Location = New System.Drawing.Point(4, 6)
        Me.btnTampilkanLaporan.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnTampilkanLaporan.Name = "btnTampilkanLaporan"
        Me.btnTampilkanLaporan.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnTampilkanLaporan.Size = New System.Drawing.Size(115, 34)
        Me.btnTampilkanLaporan.TabIndex = 0
        Me.btnTampilkanLaporan.Text = " Tampilkan"
        Me.btnTampilkanLaporan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnTampilkanLaporan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnTampilkanLaporan.UseVisualStyleBackColor = False
        '
        'btnExportExcel
        '
        Me.btnExportExcel.AutoSize = False
        Me.btnExportExcel.BackColor = System.Drawing.Color.White
        Me.btnExportExcel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(198, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(206, Byte), Integer))
        Me.btnExportExcel.BorderThickness = 1
        Me.btnExportExcel.CornerRadius = 8
        Me.btnExportExcel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExportExcel.FlatAppearance.BorderSize = 0
        Me.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExportExcel.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnExportExcel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.btnExportExcel.IconChar = FontAwesome.Sharp.IconChar.FileExcel
        Me.btnExportExcel.IconColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.btnExportExcel.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnExportExcel.IconSize = 14
        Me.btnExportExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnExportExcel.Location = New System.Drawing.Point(123, 6)
        Me.btnExportExcel.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnExportExcel.Name = "btnExportExcel"
        Me.btnExportExcel.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnExportExcel.Size = New System.Drawing.Size(125, 34)
        Me.btnExportExcel.TabIndex = 1
        Me.btnExportExcel.Text = " Export Excel"
        Me.btnExportExcel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnExportExcel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnExportExcel.UseVisualStyleBackColor = False
        '
        'pnlSpacerAtas
        '
        Me.pnlSpacerAtas.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.pnlSpacerAtas.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSpacerAtas.Location = New System.Drawing.Point(0, 58)
        Me.pnlSpacerAtas.Name = "pnlSpacerAtas"
        Me.pnlSpacerAtas.Size = New System.Drawing.Size(980, 10)
        Me.pnlSpacerAtas.TabIndex = 1
        '
        'tlpRingkasanLaporan
        '
        Me.tlpRingkasanLaporan.ColumnCount = 3
        Me.tlpRingkasanLaporan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpRingkasanLaporan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpRingkasanLaporan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpRingkasanLaporan.Controls.Add(Me.pnlKartuPemasukan, 0, 0)
        Me.tlpRingkasanLaporan.Controls.Add(Me.pnlKartuPengeluaran, 1, 0)
        Me.tlpRingkasanLaporan.Controls.Add(Me.pnlKartuLabaBersih, 2, 0)
        Me.tlpRingkasanLaporan.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpRingkasanLaporan.Location = New System.Drawing.Point(0, 68)
        Me.tlpRingkasanLaporan.Name = "tlpRingkasanLaporan"
        Me.tlpRingkasanLaporan.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.tlpRingkasanLaporan.RowCount = 1
        Me.tlpRingkasanLaporan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpRingkasanLaporan.Size = New System.Drawing.Size(980, 104)
        Me.tlpRingkasanLaporan.TabIndex = 2
        '
        'pnlKartuPemasukan
        '
        Me.pnlKartuPemasukan.AccentLeftWidth = 0
        Me.pnlKartuPemasukan.BackColor = System.Drawing.Color.White
        Me.pnlKartuPemasukan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlKartuPemasukan.BorderThickness = 1
        Me.pnlKartuPemasukan.Controls.Add(Me.pnlIkonPemasukan)
        Me.pnlKartuPemasukan.Controls.Add(Me.lblSubPemasukan)
        Me.pnlKartuPemasukan.Controls.Add(Me.lblTotalPemasukan)
        Me.pnlKartuPemasukan.Controls.Add(Me.lblJudulPemasukan)
        Me.pnlKartuPemasukan.CornerRadius = 12
        Me.pnlKartuPemasukan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKartuPemasukan.Location = New System.Drawing.Point(0, 0)
        Me.pnlKartuPemasukan.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
        Me.pnlKartuPemasukan.Name = "pnlKartuPemasukan"
        Me.pnlKartuPemasukan.Size = New System.Drawing.Size(318, 94)
        Me.pnlKartuPemasukan.TabIndex = 0
        '
        'pnlIkonPemasukan
        '
        Me.pnlIkonPemasukan.AccentLeftWidth = 0
        Me.pnlIkonPemasukan.BackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.pnlIkonPemasukan.BorderThickness = 0
        Me.pnlIkonPemasukan.Controls.Add(Me.picPemasukan)
        Me.pnlIkonPemasukan.CornerRadius = 19
        Me.pnlIkonPemasukan.Location = New System.Drawing.Point(14, 28)
        Me.pnlIkonPemasukan.Name = "pnlIkonPemasukan"
        Me.pnlIkonPemasukan.Size = New System.Drawing.Size(38, 38)
        Me.pnlIkonPemasukan.TabIndex = 3
        '
        'picPemasukan
        '
        Me.picPemasukan.BackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.picPemasukan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.picPemasukan.IconChar = FontAwesome.Sharp.IconChar.SackDollar
        Me.picPemasukan.IconColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.picPemasukan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.picPemasukan.IconSize = 18
        Me.picPemasukan.Location = New System.Drawing.Point(10, 10)
        Me.picPemasukan.Name = "picPemasukan"
        Me.picPemasukan.Size = New System.Drawing.Size(18, 18)
        Me.picPemasukan.TabIndex = 0
        Me.picPemasukan.TabStop = False
        '
        'lblSubPemasukan
        '
        Me.lblSubPemasukan.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSubPemasukan.AutoEllipsis = True
        Me.lblSubPemasukan.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblSubPemasukan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblSubPemasukan.Location = New System.Drawing.Point(62, 66)
        Me.lblSubPemasukan.Name = "lblSubPemasukan"
        Me.lblSubPemasukan.Size = New System.Drawing.Size(242, 16)
        Me.lblSubPemasukan.TabIndex = 2
        Me.lblSubPemasukan.Text = "0 pembayaran tercatat"
        '
        'lblTotalPemasukan
        '
        Me.lblTotalPemasukan.AutoSize = True
        Me.lblTotalPemasukan.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalPemasukan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.lblTotalPemasukan.Location = New System.Drawing.Point(62, 31)
        Me.lblTotalPemasukan.Name = "lblTotalPemasukan"
        Me.lblTotalPemasukan.Size = New System.Drawing.Size(58, 30)
        Me.lblTotalPemasukan.TabIndex = 1
        Me.lblTotalPemasukan.Text = "Rp 0"
        '
        'lblJudulPemasukan
        '
        Me.lblJudulPemasukan.AutoSize = True
        Me.lblJudulPemasukan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulPemasukan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblJudulPemasukan.Location = New System.Drawing.Point(62, 11)
        Me.lblJudulPemasukan.Name = "lblJudulPemasukan"
        Me.lblJudulPemasukan.Size = New System.Drawing.Size(156, 15)
        Me.lblJudulPemasukan.TabIndex = 0
        Me.lblJudulPemasukan.Text = "Total Pemasukan (Periode)"
        '
        'pnlKartuPengeluaran
        '
        Me.pnlKartuPengeluaran.AccentLeftWidth = 0
        Me.pnlKartuPengeluaran.BackColor = System.Drawing.Color.White
        Me.pnlKartuPengeluaran.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlKartuPengeluaran.BorderThickness = 1
        Me.pnlKartuPengeluaran.Controls.Add(Me.pnlIkonPengeluaran)
        Me.pnlKartuPengeluaran.Controls.Add(Me.lblSubPengeluaran)
        Me.pnlKartuPengeluaran.Controls.Add(Me.lblTotalPengeluaran)
        Me.pnlKartuPengeluaran.Controls.Add(Me.lblJudulPengeluaran)
        Me.pnlKartuPengeluaran.CornerRadius = 12
        Me.pnlKartuPengeluaran.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKartuPengeluaran.Location = New System.Drawing.Point(330, 0)
        Me.pnlKartuPengeluaran.Margin = New System.Windows.Forms.Padding(4, 0, 8, 0)
        Me.pnlKartuPengeluaran.Name = "pnlKartuPengeluaran"
        Me.pnlKartuPengeluaran.Size = New System.Drawing.Size(314, 94)
        Me.pnlKartuPengeluaran.TabIndex = 1
        '
        'pnlIkonPengeluaran
        '
        Me.pnlIkonPengeluaran.AccentLeftWidth = 0
        Me.pnlIkonPengeluaran.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pnlIkonPengeluaran.BorderThickness = 0
        Me.pnlIkonPengeluaran.Controls.Add(Me.picPengeluaran)
        Me.pnlIkonPengeluaran.CornerRadius = 19
        Me.pnlIkonPengeluaran.Location = New System.Drawing.Point(14, 28)
        Me.pnlIkonPengeluaran.Name = "pnlIkonPengeluaran"
        Me.pnlIkonPengeluaran.Size = New System.Drawing.Size(38, 38)
        Me.pnlIkonPengeluaran.TabIndex = 3
        '
        'picPengeluaran
        '
        Me.picPengeluaran.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.picPengeluaran.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.picPengeluaran.IconChar = FontAwesome.Sharp.IconChar.ScrewdriverWrench
        Me.picPengeluaran.IconColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.picPengeluaran.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.picPengeluaran.IconSize = 18
        Me.picPengeluaran.Location = New System.Drawing.Point(10, 10)
        Me.picPengeluaran.Name = "picPengeluaran"
        Me.picPengeluaran.Size = New System.Drawing.Size(18, 18)
        Me.picPengeluaran.TabIndex = 0
        Me.picPengeluaran.TabStop = False
        '
        'lblSubPengeluaran
        '
        Me.lblSubPengeluaran.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSubPengeluaran.AutoEllipsis = True
        Me.lblSubPengeluaran.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblSubPengeluaran.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblSubPengeluaran.Location = New System.Drawing.Point(62, 66)
        Me.lblSubPengeluaran.Name = "lblSubPengeluaran"
        Me.lblSubPengeluaran.Size = New System.Drawing.Size(238, 16)
        Me.lblSubPengeluaran.TabIndex = 2
        Me.lblSubPengeluaran.Text = "0 catatan biaya operasional"
        '
        'lblTotalPengeluaran
        '
        Me.lblTotalPengeluaran.AutoSize = True
        Me.lblTotalPengeluaran.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalPengeluaran.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.lblTotalPengeluaran.Location = New System.Drawing.Point(62, 31)
        Me.lblTotalPengeluaran.Name = "lblTotalPengeluaran"
        Me.lblTotalPengeluaran.Size = New System.Drawing.Size(58, 30)
        Me.lblTotalPengeluaran.TabIndex = 1
        Me.lblTotalPengeluaran.Text = "Rp 0"
        '
        'lblJudulPengeluaran
        '
        Me.lblJudulPengeluaran.AutoSize = True
        Me.lblJudulPengeluaran.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulPengeluaran.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblJudulPengeluaran.Location = New System.Drawing.Point(62, 11)
        Me.lblJudulPengeluaran.Name = "lblJudulPengeluaran"
        Me.lblJudulPengeluaran.Size = New System.Drawing.Size(164, 15)
        Me.lblJudulPengeluaran.TabIndex = 0
        Me.lblJudulPengeluaran.Text = "Total Pengeluaran & Servis"
        Me.lblJudulPengeluaran.UseMnemonic = False
        '
        'pnlKartuLabaBersih
        '
        Me.pnlKartuLabaBersih.AccentLeftWidth = 0
        Me.pnlKartuLabaBersih.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlKartuLabaBersih.BorderColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlKartuLabaBersih.BorderThickness = 1
        Me.pnlKartuLabaBersih.Controls.Add(Me.pnlIkonLabaBersih)
        Me.pnlKartuLabaBersih.Controls.Add(Me.lblSubLabaBersih)
        Me.pnlKartuLabaBersih.Controls.Add(Me.lblLabaBersih)
        Me.pnlKartuLabaBersih.Controls.Add(Me.lblJudulLabaBersih)
        Me.pnlKartuLabaBersih.CornerRadius = 12
        Me.pnlKartuLabaBersih.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKartuLabaBersih.Location = New System.Drawing.Point(656, 0)
        Me.pnlKartuLabaBersih.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.pnlKartuLabaBersih.Name = "pnlKartuLabaBersih"
        Me.pnlKartuLabaBersih.Size = New System.Drawing.Size(324, 94)
        Me.pnlKartuLabaBersih.TabIndex = 2
        '
        'pnlIkonLabaBersih
        '
        Me.pnlIkonLabaBersih.AccentLeftWidth = 0
        Me.pnlIkonLabaBersih.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.pnlIkonLabaBersih.BorderThickness = 0
        Me.pnlIkonLabaBersih.Controls.Add(Me.picLabaBersih)
        Me.pnlIkonLabaBersih.CornerRadius = 19
        Me.pnlIkonLabaBersih.Location = New System.Drawing.Point(14, 28)
        Me.pnlIkonLabaBersih.Name = "pnlIkonLabaBersih"
        Me.pnlIkonLabaBersih.Size = New System.Drawing.Size(38, 38)
        Me.pnlIkonLabaBersih.TabIndex = 3
        '
        'picLabaBersih
        '
        Me.picLabaBersih.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.picLabaBersih.ForeColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.picLabaBersih.IconChar = FontAwesome.Sharp.IconChar.ChartLine
        Me.picLabaBersih.IconColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.picLabaBersih.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.picLabaBersih.IconSize = 18
        Me.picLabaBersih.Location = New System.Drawing.Point(10, 10)
        Me.picLabaBersih.Name = "picLabaBersih"
        Me.picLabaBersih.Size = New System.Drawing.Size(18, 18)
        Me.picLabaBersih.TabIndex = 0
        Me.picLabaBersih.TabStop = False
        '
        'lblSubLabaBersih
        '
        Me.lblSubLabaBersih.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSubLabaBersih.AutoEllipsis = True
        Me.lblSubLabaBersih.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblSubLabaBersih.ForeColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblSubLabaBersih.Location = New System.Drawing.Point(62, 66)
        Me.lblSubLabaBersih.Name = "lblSubLabaBersih"
        Me.lblSubLabaBersih.Size = New System.Drawing.Size(248, 16)
        Me.lblSubLabaBersih.TabIndex = 2
        Me.lblSubLabaBersih.Text = "Margin bersih: 0%"
        '
        'lblLabaBersih
        '
        Me.lblLabaBersih.AutoSize = True
        Me.lblLabaBersih.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblLabaBersih.ForeColor = System.Drawing.Color.White
        Me.lblLabaBersih.Location = New System.Drawing.Point(62, 31)
        Me.lblLabaBersih.Name = "lblLabaBersih"
        Me.lblLabaBersih.Size = New System.Drawing.Size(58, 30)
        Me.lblLabaBersih.TabIndex = 1
        Me.lblLabaBersih.Text = "Rp 0"
        '
        'lblJudulLabaBersih
        '
        Me.lblJudulLabaBersih.AutoSize = True
        Me.lblJudulLabaBersih.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulLabaBersih.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.lblJudulLabaBersih.Location = New System.Drawing.Point(62, 11)
        Me.lblJudulLabaBersih.Name = "lblJudulLabaBersih"
        Me.lblJudulLabaBersih.Size = New System.Drawing.Size(173, 15)
        Me.lblJudulLabaBersih.TabIndex = 0
        Me.lblJudulLabaBersih.Text = "Laba Bersih (Pemasukan - Biaya)"
        '
        'pnlGridContainer
        '
        Me.pnlGridContainer.AccentLeftWidth = 0
        Me.pnlGridContainer.BackColor = System.Drawing.Color.White
        Me.pnlGridContainer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlGridContainer.BorderThickness = 1
        Me.pnlGridContainer.Controls.Add(Me.dgvLaporan)
        Me.pnlGridContainer.Controls.Add(Me.pnlHeaderTabelLaporan)
        Me.pnlGridContainer.CornerRadius = 12
        Me.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGridContainer.Location = New System.Drawing.Point(0, 172)
        Me.pnlGridContainer.Name = "pnlGridContainer"
        Me.pnlGridContainer.Padding = New System.Windows.Forms.Padding(16, 10, 16, 12)
        Me.pnlGridContainer.Size = New System.Drawing.Size(980, 448)
        Me.pnlGridContainer.TabIndex = 3
        '
        'dgvLaporan
        '
        Me.dgvLaporan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLaporan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvLaporan.Location = New System.Drawing.Point(16, 44)
        Me.dgvLaporan.Name = "dgvLaporan"
        Me.dgvLaporan.ShowCellToolTips = True
        Me.dgvLaporan.Size = New System.Drawing.Size(948, 392)
        Me.dgvLaporan.TabIndex = 1
        '
        'pnlHeaderTabelLaporan
        '
        Me.pnlHeaderTabelLaporan.BackColor = System.Drawing.Color.White
        Me.pnlHeaderTabelLaporan.Controls.Add(Me.lblRingkasanTabel)
        Me.pnlHeaderTabelLaporan.Controls.Add(Me.lblJudulTabelLaporan)
        Me.pnlHeaderTabelLaporan.Controls.Add(Me.picJudulTabelLaporan)
        Me.pnlHeaderTabelLaporan.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeaderTabelLaporan.Location = New System.Drawing.Point(16, 10)
        Me.pnlHeaderTabelLaporan.Name = "pnlHeaderTabelLaporan"
        Me.pnlHeaderTabelLaporan.Padding = New System.Windows.Forms.Padding(0, 0, 0, 6)
        Me.pnlHeaderTabelLaporan.Size = New System.Drawing.Size(948, 34)
        Me.pnlHeaderTabelLaporan.TabIndex = 0
        '
        'lblRingkasanTabel
        '
        Me.lblRingkasanTabel.AutoSize = True
        Me.lblRingkasanTabel.Dock = System.Windows.Forms.DockStyle.Right
        Me.lblRingkasanTabel.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblRingkasanTabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblRingkasanTabel.Location = New System.Drawing.Point(715, 0)
        Me.lblRingkasanTabel.Name = "lblRingkasanTabel"
        Me.lblRingkasanTabel.Padding = New System.Windows.Forms.Padding(0, 0, 0, 4)
        Me.lblRingkasanTabel.Size = New System.Drawing.Size(233, 28)
        Me.lblRingkasanTabel.TabIndex = 2
        Me.lblRingkasanTabel.Text = "Menampilkan 0 data  |  Total tabel: Rp 0"
        Me.lblRingkasanTabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblJudulTabelLaporan
        '
        Me.lblJudulTabelLaporan.AutoSize = True
        Me.lblJudulTabelLaporan.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudulTabelLaporan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblJudulTabelLaporan.Location = New System.Drawing.Point(24, 3)
        Me.lblJudulTabelLaporan.Name = "lblJudulTabelLaporan"
        Me.lblJudulTabelLaporan.Size = New System.Drawing.Size(202, 19)
        Me.lblJudulTabelLaporan.TabIndex = 1
        Me.lblJudulTabelLaporan.Text = "Rincian Rekap Pendapatan Sewa"
        Me.lblJudulTabelLaporan.UseMnemonic = False
        '
        'picJudulTabelLaporan
        '
        Me.picJudulTabelLaporan.BackColor = System.Drawing.Color.White
        Me.picJudulTabelLaporan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.picJudulTabelLaporan.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar
        Me.picJudulTabelLaporan.IconColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.picJudulTabelLaporan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.picJudulTabelLaporan.IconSize = 16
        Me.picJudulTabelLaporan.Location = New System.Drawing.Point(0, 4)
        Me.picJudulTabelLaporan.Name = "picJudulTabelLaporan"
        Me.picJudulTabelLaporan.Size = New System.Drawing.Size(18, 18)
        Me.picJudulTabelLaporan.TabIndex = 0
        Me.picJudulTabelLaporan.TabStop = False
        '
        'sfdExcel
        '
        Me.sfdExcel.Filter = "Excel Workbook|*.xlsx"
        Me.sfdExcel.Title = "Simpan Laporan Excel RentFlow"
        '
        'UcReports
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.Controls.Add(Me.pnlGridContainer)
        Me.Controls.Add(Me.tlpRingkasanLaporan)
        Me.Controls.Add(Me.pnlSpacerAtas)
        Me.Controls.Add(Me.pnlToolbar)
        Me.Name = "UcReports"
        Me.Size = New System.Drawing.Size(980, 620)
        Me.pnlToolbar.ResumeLayout(False)
        Me.pnlToolbar.PerformLayout()
        Me.flpTombolAksi.ResumeLayout(False)
        Me.flpFilterKiri.ResumeLayout(False)
        Me.flpFilterKiri.PerformLayout()
        Me.pnlDariTanggal.ResumeLayout(False)
        Me.pnlClipDari.ResumeLayout(False)
        Me.pnlSampaiTanggal.ResumeLayout(False)
        Me.pnlClipSampai.ResumeLayout(False)
        Me.tlpRingkasanLaporan.ResumeLayout(False)
        Me.pnlKartuPemasukan.ResumeLayout(False)
        Me.pnlKartuPemasukan.PerformLayout()
        Me.pnlIkonPemasukan.ResumeLayout(False)
        CType(Me.picPemasukan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlKartuPengeluaran.ResumeLayout(False)
        Me.pnlKartuPengeluaran.PerformLayout()
        Me.pnlIkonPengeluaran.ResumeLayout(False)
        CType(Me.picPengeluaran, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlKartuLabaBersih.ResumeLayout(False)
        Me.pnlKartuLabaBersih.PerformLayout()
        Me.pnlIkonLabaBersih.ResumeLayout(False)
        CType(Me.picLabaBersih, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlGridContainer.ResumeLayout(False)
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHeaderTabelLaporan.ResumeLayout(False)
        Me.pnlHeaderTabelLaporan.PerformLayout()
        CType(Me.picJudulTabelLaporan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlToolbar As Global.RentFlow.RoundedPanel
    Friend WithEvents flpFilterKiri As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents flpTombolAksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnTampilkanLaporan As Global.RentFlow.RoundedButton
    Friend WithEvents btnExportExcel As Global.RentFlow.RoundedButton
    Friend WithEvents pnlSampaiTanggal As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlClipSampai As System.Windows.Forms.Panel
    Friend WithEvents dtpSampaiTanggal As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSampai As System.Windows.Forms.Label
    Friend WithEvents pnlDariTanggal As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlClipDari As System.Windows.Forms.Panel
    Friend WithEvents dtpDariTanggal As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblDari As System.Windows.Forms.Label
    Friend WithEvents cboJenisLaporan As Global.RentFlow.ModernComboBox
    Friend WithEvents lblJenisLaporan As System.Windows.Forms.Label
    Friend WithEvents pnlSpacerAtas As System.Windows.Forms.Panel
    Friend WithEvents tlpRingkasanLaporan As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlKartuPemasukan As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonPemasukan As Global.RentFlow.RoundedPanel
    Friend WithEvents picPemasukan As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubPemasukan As System.Windows.Forms.Label
    Friend WithEvents lblTotalPemasukan As System.Windows.Forms.Label
    Friend WithEvents lblJudulPemasukan As System.Windows.Forms.Label
    Friend WithEvents pnlKartuPengeluaran As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonPengeluaran As Global.RentFlow.RoundedPanel
    Friend WithEvents picPengeluaran As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubPengeluaran As System.Windows.Forms.Label
    Friend WithEvents lblTotalPengeluaran As System.Windows.Forms.Label
    Friend WithEvents lblJudulPengeluaran As System.Windows.Forms.Label
    Friend WithEvents pnlKartuLabaBersih As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonLabaBersih As Global.RentFlow.RoundedPanel
    Friend WithEvents picLabaBersih As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubLabaBersih As System.Windows.Forms.Label
    Friend WithEvents lblLabaBersih As System.Windows.Forms.Label
    Friend WithEvents lblJudulLabaBersih As System.Windows.Forms.Label
    Friend WithEvents pnlGridContainer As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlHeaderTabelLaporan As System.Windows.Forms.Panel
    Friend WithEvents picJudulTabelLaporan As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblJudulTabelLaporan As System.Windows.Forms.Label
    Friend WithEvents lblRingkasanTabel As System.Windows.Forms.Label
    Friend WithEvents dgvLaporan As System.Windows.Forms.DataGridView
    Friend WithEvents sfdExcel As System.Windows.Forms.SaveFileDialog

End Class
