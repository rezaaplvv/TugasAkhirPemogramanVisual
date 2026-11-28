Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcDashboard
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
        Me.tlpKartuStatistik = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlKartuTotalUnit = New Global.RentFlow.RoundedPanel()
        Me.pnlIkonTotalUnit = New Global.RentFlow.RoundedPanel()
        Me.picTotalUnit = New FontAwesome.Sharp.IconPictureBox()
        Me.lblSubTotalUnit = New System.Windows.Forms.Label()
        Me.lblNilaiTotalUnit = New System.Windows.Forms.Label()
        Me.lblJudulTotalUnit = New System.Windows.Forms.Label()
        Me.pnlKartuTersedia = New Global.RentFlow.RoundedPanel()
        Me.pnlIkonTersedia = New Global.RentFlow.RoundedPanel()
        Me.picTersedia = New FontAwesome.Sharp.IconPictureBox()
        Me.lblSubTersedia = New System.Windows.Forms.Label()
        Me.lblNilaiTersedia = New System.Windows.Forms.Label()
        Me.lblJudulTersedia = New System.Windows.Forms.Label()
        Me.pnlKartuDisewa = New Global.RentFlow.RoundedPanel()
        Me.pnlIkonDisewa = New Global.RentFlow.RoundedPanel()
        Me.picDisewa = New FontAwesome.Sharp.IconPictureBox()
        Me.lblSubDisewa = New System.Windows.Forms.Label()
        Me.lblNilaiDisewa = New System.Windows.Forms.Label()
        Me.lblJudulDisewa = New System.Windows.Forms.Label()
        Me.pnlKartuPendapatan = New Global.RentFlow.RoundedPanel()
        Me.pnlIkonPendapatan = New Global.RentFlow.RoundedPanel()
        Me.picPendapatan = New FontAwesome.Sharp.IconPictureBox()
        Me.lblSubPendapatan = New System.Windows.Forms.Label()
        Me.lblNilaiPendapatan = New System.Windows.Forms.Label()
        Me.lblJudulPendapatan = New System.Windows.Forms.Label()
        Me.pnlGrafikContainer = New Global.RentFlow.RoundedPanel()
        Me.pnlGrafik = New Global.RentFlow.RoundedPanel()
        Me.pnlHeaderGrafik = New System.Windows.Forms.Panel()
        Me.lblRingkasanGrafik = New System.Windows.Forms.Label()
        Me.lblJudulGrafik = New System.Windows.Forms.Label()
        Me.picJudulGrafik = New FontAwesome.Sharp.IconPictureBox()
        Me.pnlSpacerTengah = New System.Windows.Forms.Panel()
        Me.pnlTabelAktif = New Global.RentFlow.RoundedPanel()
        Me.dgvTransaksiAktif = New System.Windows.Forms.DataGridView()
        Me.pnlHeaderTabelAktif = New System.Windows.Forms.Panel()
        Me.btnRefreshDashboard = New Global.RentFlow.RoundedButton()
        Me.pnlBadgeTerlambat = New Global.RentFlow.RoundedPanel()
        Me.lblBadgeTerlambat = New System.Windows.Forms.Label()
        Me.lblJudulTabelAktif = New System.Windows.Forms.Label()
        Me.picJudulTabelAktif = New FontAwesome.Sharp.IconPictureBox()
        Me.tlpKartuStatistik.SuspendLayout()
        Me.pnlKartuTotalUnit.SuspendLayout()
        Me.pnlIkonTotalUnit.SuspendLayout()
        CType(Me.picTotalUnit, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlKartuTersedia.SuspendLayout()
        Me.pnlIkonTersedia.SuspendLayout()
        CType(Me.picTersedia, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlKartuDisewa.SuspendLayout()
        Me.pnlIkonDisewa.SuspendLayout()
        CType(Me.picDisewa, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlKartuPendapatan.SuspendLayout()
        Me.pnlIkonPendapatan.SuspendLayout()
        CType(Me.picPendapatan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlGrafikContainer.SuspendLayout()
        Me.pnlHeaderGrafik.SuspendLayout()
        CType(Me.picJudulGrafik, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTabelAktif.SuspendLayout()
        CType(Me.dgvTransaksiAktif, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeaderTabelAktif.SuspendLayout()
        Me.pnlBadgeTerlambat.SuspendLayout()
        CType(Me.picJudulTabelAktif, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tlpKartuStatistik
        '
        Me.tlpKartuStatistik.ColumnCount = 4
        Me.tlpKartuStatistik.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKartuStatistik.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKartuStatistik.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKartuStatistik.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKartuStatistik.Controls.Add(Me.pnlKartuTotalUnit, 0, 0)
        Me.tlpKartuStatistik.Controls.Add(Me.pnlKartuTersedia, 1, 0)
        Me.tlpKartuStatistik.Controls.Add(Me.pnlKartuDisewa, 2, 0)
        Me.tlpKartuStatistik.Controls.Add(Me.pnlKartuPendapatan, 3, 0)
        Me.tlpKartuStatistik.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpKartuStatistik.Location = New System.Drawing.Point(0, 0)
        Me.tlpKartuStatistik.Name = "tlpKartuStatistik"
        Me.tlpKartuStatistik.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.tlpKartuStatistik.RowCount = 1
        Me.tlpKartuStatistik.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpKartuStatistik.Size = New System.Drawing.Size(980, 104)
        Me.tlpKartuStatistik.TabIndex = 0
        '
        'pnlKartuTotalUnit
        '
        Me.pnlKartuTotalUnit.AccentLeftWidth = 0
        Me.pnlKartuTotalUnit.BackColor = System.Drawing.Color.White
        Me.pnlKartuTotalUnit.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlKartuTotalUnit.BorderThickness = 1
        Me.pnlKartuTotalUnit.Controls.Add(Me.pnlIkonTotalUnit)
        Me.pnlKartuTotalUnit.Controls.Add(Me.lblSubTotalUnit)
        Me.pnlKartuTotalUnit.Controls.Add(Me.lblNilaiTotalUnit)
        Me.pnlKartuTotalUnit.Controls.Add(Me.lblJudulTotalUnit)
        Me.pnlKartuTotalUnit.CornerRadius = 12
        Me.pnlKartuTotalUnit.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKartuTotalUnit.Location = New System.Drawing.Point(0, 0)
        Me.pnlKartuTotalUnit.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
        Me.pnlKartuTotalUnit.Name = "pnlKartuTotalUnit"
        Me.pnlKartuTotalUnit.Size = New System.Drawing.Size(237, 94)
        Me.pnlKartuTotalUnit.TabIndex = 0
        '
        'pnlIkonTotalUnit
        '
        Me.pnlIkonTotalUnit.AccentLeftWidth = 0
        Me.pnlIkonTotalUnit.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.pnlIkonTotalUnit.BorderThickness = 0
        Me.pnlIkonTotalUnit.Controls.Add(Me.picTotalUnit)
        Me.pnlIkonTotalUnit.CornerRadius = 19
        Me.pnlIkonTotalUnit.Location = New System.Drawing.Point(12, 28)
        Me.pnlIkonTotalUnit.Name = "pnlIkonTotalUnit"
        Me.pnlIkonTotalUnit.Size = New System.Drawing.Size(38, 38)
        Me.pnlIkonTotalUnit.TabIndex = 3
        '
        'picTotalUnit
        '
        Me.picTotalUnit.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.picTotalUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.picTotalUnit.IconChar = FontAwesome.Sharp.IconChar.Car
        Me.picTotalUnit.IconColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.picTotalUnit.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.picTotalUnit.IconSize = 18
        Me.picTotalUnit.Location = New System.Drawing.Point(10, 10)
        Me.picTotalUnit.Name = "picTotalUnit"
        Me.picTotalUnit.Size = New System.Drawing.Size(18, 18)
        Me.picTotalUnit.TabIndex = 0
        Me.picTotalUnit.TabStop = False
        '
        'lblSubTotalUnit
        '
        Me.lblSubTotalUnit.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSubTotalUnit.AutoEllipsis = True
        Me.lblSubTotalUnit.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular)
        Me.lblSubTotalUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblSubTotalUnit.Location = New System.Drawing.Point(58, 66)
        Me.lblSubTotalUnit.Name = "lblSubTotalUnit"
        Me.lblSubTotalUnit.Size = New System.Drawing.Size(168, 16)
        Me.lblSubTotalUnit.TabIndex = 2
        Me.lblSubTotalUnit.Text = "Total unit terdaftar"
        '
        'lblNilaiTotalUnit
        '
        Me.lblNilaiTotalUnit.AutoSize = True
        Me.lblNilaiTotalUnit.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblNilaiTotalUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblNilaiTotalUnit.Location = New System.Drawing.Point(58, 30)
        Me.lblNilaiTotalUnit.Name = "lblNilaiTotalUnit"
        Me.lblNilaiTotalUnit.Size = New System.Drawing.Size(27, 31)
        Me.lblNilaiTotalUnit.TabIndex = 1
        Me.lblNilaiTotalUnit.Text = "0"
        '
        'lblJudulTotalUnit
        '
        Me.lblJudulTotalUnit.AutoSize = True
        Me.lblJudulTotalUnit.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudulTotalUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblJudulTotalUnit.Location = New System.Drawing.Point(58, 11)
        Me.lblJudulTotalUnit.Name = "lblJudulTotalUnit"
        Me.lblJudulTotalUnit.Size = New System.Drawing.Size(86, 15)
        Me.lblJudulTotalUnit.TabIndex = 0
        Me.lblJudulTotalUnit.Text = "Total Armada"
        '
        'pnlKartuTersedia
        '
        Me.pnlKartuTersedia.AccentLeftWidth = 0
        Me.pnlKartuTersedia.BackColor = System.Drawing.Color.White
        Me.pnlKartuTersedia.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlKartuTersedia.BorderThickness = 1
        Me.pnlKartuTersedia.Controls.Add(Me.pnlIkonTersedia)
        Me.pnlKartuTersedia.Controls.Add(Me.lblSubTersedia)
        Me.pnlKartuTersedia.Controls.Add(Me.lblNilaiTersedia)
        Me.pnlKartuTersedia.Controls.Add(Me.lblJudulTersedia)
        Me.pnlKartuTersedia.CornerRadius = 12
        Me.pnlKartuTersedia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKartuTersedia.Location = New System.Drawing.Point(249, 0)
        Me.pnlKartuTersedia.Margin = New System.Windows.Forms.Padding(4, 0, 8, 0)
        Me.pnlKartuTersedia.Name = "pnlKartuTersedia"
        Me.pnlKartuTersedia.Size = New System.Drawing.Size(233, 94)
        Me.pnlKartuTersedia.TabIndex = 1
        '
        'pnlIkonTersedia
        '
        Me.pnlIkonTersedia.AccentLeftWidth = 0
        Me.pnlIkonTersedia.BackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.pnlIkonTersedia.BorderThickness = 0
        Me.pnlIkonTersedia.Controls.Add(Me.picTersedia)
        Me.pnlIkonTersedia.CornerRadius = 19
        Me.pnlIkonTersedia.Location = New System.Drawing.Point(12, 28)
        Me.pnlIkonTersedia.Name = "pnlIkonTersedia"
        Me.pnlIkonTersedia.Size = New System.Drawing.Size(38, 38)
        Me.pnlIkonTersedia.TabIndex = 3
        '
        'picTersedia
        '
        Me.picTersedia.BackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.picTersedia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.picTersedia.IconChar = FontAwesome.Sharp.IconChar.CircleCheck
        Me.picTersedia.IconColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.picTersedia.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.picTersedia.IconSize = 18
        Me.picTersedia.Location = New System.Drawing.Point(10, 10)
        Me.picTersedia.Name = "picTersedia"
        Me.picTersedia.Size = New System.Drawing.Size(18, 18)
        Me.picTersedia.TabIndex = 0
        Me.picTersedia.TabStop = False
        '
        'lblSubTersedia
        '
        Me.lblSubTersedia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSubTersedia.AutoEllipsis = True
        Me.lblSubTersedia.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular)
        Me.lblSubTersedia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblSubTersedia.Location = New System.Drawing.Point(58, 66)
        Me.lblSubTersedia.Name = "lblSubTersedia"
        Me.lblSubTersedia.Size = New System.Drawing.Size(164, 16)
        Me.lblSubTersedia.TabIndex = 2
        Me.lblSubTersedia.Text = "Siap disewakan hari ini"
        '
        'lblNilaiTersedia
        '
        Me.lblNilaiTersedia.AutoSize = True
        Me.lblNilaiTersedia.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblNilaiTersedia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.lblNilaiTersedia.Location = New System.Drawing.Point(58, 30)
        Me.lblNilaiTersedia.Name = "lblNilaiTersedia"
        Me.lblNilaiTersedia.Size = New System.Drawing.Size(27, 31)
        Me.lblNilaiTersedia.TabIndex = 1
        Me.lblNilaiTersedia.Text = "0"
        '
        'lblJudulTersedia
        '
        Me.lblJudulTersedia.AutoSize = True
        Me.lblJudulTersedia.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudulTersedia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblJudulTersedia.Location = New System.Drawing.Point(58, 11)
        Me.lblJudulTersedia.Name = "lblJudulTersedia"
        Me.lblJudulTersedia.Size = New System.Drawing.Size(83, 15)
        Me.lblJudulTersedia.TabIndex = 0
        Me.lblJudulTersedia.Text = "Unit Tersedia"
        '
        'pnlKartuDisewa
        '
        Me.pnlKartuDisewa.AccentLeftWidth = 0
        Me.pnlKartuDisewa.BackColor = System.Drawing.Color.White
        Me.pnlKartuDisewa.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlKartuDisewa.BorderThickness = 1
        Me.pnlKartuDisewa.Controls.Add(Me.pnlIkonDisewa)
        Me.pnlKartuDisewa.Controls.Add(Me.lblSubDisewa)
        Me.pnlKartuDisewa.Controls.Add(Me.lblNilaiDisewa)
        Me.pnlKartuDisewa.Controls.Add(Me.lblJudulDisewa)
        Me.pnlKartuDisewa.CornerRadius = 12
        Me.pnlKartuDisewa.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKartuDisewa.Location = New System.Drawing.Point(494, 0)
        Me.pnlKartuDisewa.Margin = New System.Windows.Forms.Padding(4, 0, 8, 0)
        Me.pnlKartuDisewa.Name = "pnlKartuDisewa"
        Me.pnlKartuDisewa.Size = New System.Drawing.Size(233, 94)
        Me.pnlKartuDisewa.TabIndex = 2
        '
        'pnlIkonDisewa
        '
        Me.pnlIkonDisewa.AccentLeftWidth = 0
        Me.pnlIkonDisewa.BackColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.pnlIkonDisewa.BorderThickness = 0
        Me.pnlIkonDisewa.Controls.Add(Me.picDisewa)
        Me.pnlIkonDisewa.CornerRadius = 19
        Me.pnlIkonDisewa.Location = New System.Drawing.Point(12, 28)
        Me.pnlIkonDisewa.Name = "pnlIkonDisewa"
        Me.pnlIkonDisewa.Size = New System.Drawing.Size(38, 38)
        Me.pnlIkonDisewa.TabIndex = 3
        '
        'picDisewa
        '
        Me.picDisewa.BackColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.picDisewa.ForeColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.picDisewa.IconChar = FontAwesome.Sharp.IconChar.Key
        Me.picDisewa.IconColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.picDisewa.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.picDisewa.IconSize = 18
        Me.picDisewa.Location = New System.Drawing.Point(10, 10)
        Me.picDisewa.Name = "picDisewa"
        Me.picDisewa.Size = New System.Drawing.Size(18, 18)
        Me.picDisewa.TabIndex = 0
        Me.picDisewa.TabStop = False
        '
        'lblSubDisewa
        '
        Me.lblSubDisewa.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSubDisewa.AutoEllipsis = True
        Me.lblSubDisewa.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular)
        Me.lblSubDisewa.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblSubDisewa.Location = New System.Drawing.Point(58, 66)
        Me.lblSubDisewa.Name = "lblSubDisewa"
        Me.lblSubDisewa.Size = New System.Drawing.Size(164, 16)
        Me.lblSubDisewa.TabIndex = 2
        Me.lblSubDisewa.Text = "Proses sewa aktif"
        '
        'lblNilaiDisewa
        '
        Me.lblNilaiDisewa.AutoSize = True
        Me.lblNilaiDisewa.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblNilaiDisewa.ForeColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.lblNilaiDisewa.Location = New System.Drawing.Point(58, 30)
        Me.lblNilaiDisewa.Name = "lblNilaiDisewa"
        Me.lblNilaiDisewa.Size = New System.Drawing.Size(27, 31)
        Me.lblNilaiDisewa.TabIndex = 1
        Me.lblNilaiDisewa.Text = "0"
        '
        'lblJudulDisewa
        '
        Me.lblJudulDisewa.AutoSize = True
        Me.lblJudulDisewa.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudulDisewa.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblJudulDisewa.Location = New System.Drawing.Point(58, 11)
        Me.lblJudulDisewa.Name = "lblJudulDisewa"
        Me.lblJudulDisewa.Size = New System.Drawing.Size(92, 15)
        Me.lblJudulDisewa.TabIndex = 0
        Me.lblJudulDisewa.Text = "Sedang Disewa"
        '
        'pnlKartuPendapatan
        '
        Me.pnlKartuPendapatan.AccentLeftWidth = 0
        Me.pnlKartuPendapatan.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlKartuPendapatan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlKartuPendapatan.BorderThickness = 1
        Me.pnlKartuPendapatan.Controls.Add(Me.pnlIkonPendapatan)
        Me.pnlKartuPendapatan.Controls.Add(Me.lblSubPendapatan)
        Me.pnlKartuPendapatan.Controls.Add(Me.lblNilaiPendapatan)
        Me.pnlKartuPendapatan.Controls.Add(Me.lblJudulPendapatan)
        Me.pnlKartuPendapatan.CornerRadius = 12
        Me.pnlKartuPendapatan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKartuPendapatan.Location = New System.Drawing.Point(739, 0)
        Me.pnlKartuPendapatan.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.pnlKartuPendapatan.Name = "pnlKartuPendapatan"
        Me.pnlKartuPendapatan.Size = New System.Drawing.Size(241, 94)
        Me.pnlKartuPendapatan.TabIndex = 3
        '
        'pnlIkonPendapatan
        '
        Me.pnlIkonPendapatan.AccentLeftWidth = 0
        Me.pnlIkonPendapatan.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.pnlIkonPendapatan.BorderThickness = 0
        Me.pnlIkonPendapatan.Controls.Add(Me.picPendapatan)
        Me.pnlIkonPendapatan.CornerRadius = 19
        Me.pnlIkonPendapatan.Location = New System.Drawing.Point(12, 28)
        Me.pnlIkonPendapatan.Name = "pnlIkonPendapatan"
        Me.pnlIkonPendapatan.Size = New System.Drawing.Size(38, 38)
        Me.pnlIkonPendapatan.TabIndex = 3
        '
        'picPendapatan
        '
        Me.picPendapatan.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(22, Byte), Integer))
        Me.picPendapatan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.picPendapatan.IconChar = FontAwesome.Sharp.IconChar.SackDollar
        Me.picPendapatan.IconColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.picPendapatan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.picPendapatan.IconSize = 18
        Me.picPendapatan.Location = New System.Drawing.Point(10, 10)
        Me.picPendapatan.Name = "picPendapatan"
        Me.picPendapatan.Size = New System.Drawing.Size(18, 18)
        Me.picPendapatan.TabIndex = 0
        Me.picPendapatan.TabStop = False
        '
        'lblSubPendapatan
        '
        Me.lblSubPendapatan.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSubPendapatan.AutoEllipsis = True
        Me.lblSubPendapatan.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular)
        Me.lblSubPendapatan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblSubPendapatan.Location = New System.Drawing.Point(58, 66)
        Me.lblSubPendapatan.Name = "lblSubPendapatan"
        Me.lblSubPendapatan.Size = New System.Drawing.Size(172, 16)
        Me.lblSubPendapatan.TabIndex = 2
        Me.lblSubPendapatan.Text = "Akumulasi bulan berjalan"
        '
        'lblNilaiPendapatan
        '
        Me.lblNilaiPendapatan.AutoSize = True
        Me.lblNilaiPendapatan.Font = New System.Drawing.Font("Segoe UI", 14.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblNilaiPendapatan.ForeColor = System.Drawing.Color.White
        Me.lblNilaiPendapatan.Location = New System.Drawing.Point(58, 33)
        Me.lblNilaiPendapatan.Name = "lblNilaiPendapatan"
        Me.lblNilaiPendapatan.Size = New System.Drawing.Size(53, 27)
        Me.lblNilaiPendapatan.TabIndex = 1
        Me.lblNilaiPendapatan.Text = "Rp 0"
        '
        'lblJudulPendapatan
        '
        Me.lblJudulPendapatan.AutoSize = True
        Me.lblJudulPendapatan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudulPendapatan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.lblJudulPendapatan.Location = New System.Drawing.Point(58, 11)
        Me.lblJudulPendapatan.Name = "lblJudulPendapatan"
        Me.lblJudulPendapatan.Size = New System.Drawing.Size(128, 15)
        Me.lblJudulPendapatan.TabIndex = 0
        Me.lblJudulPendapatan.Text = "Pendapatan Bulan Ini"
        '
        'pnlGrafikContainer
        '
        Me.pnlGrafikContainer.AccentLeftWidth = 0
        Me.pnlGrafikContainer.BackColor = System.Drawing.Color.White
        Me.pnlGrafikContainer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlGrafikContainer.BorderThickness = 1
        Me.pnlGrafikContainer.Controls.Add(Me.pnlGrafik)
        Me.pnlGrafikContainer.Controls.Add(Me.pnlHeaderGrafik)
        Me.pnlGrafikContainer.CornerRadius = 12
        Me.pnlGrafikContainer.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlGrafikContainer.Location = New System.Drawing.Point(0, 104)
        Me.pnlGrafikContainer.Name = "pnlGrafikContainer"
        Me.pnlGrafikContainer.Padding = New System.Windows.Forms.Padding(16, 10, 16, 10)
        Me.pnlGrafikContainer.Size = New System.Drawing.Size(980, 256)
        Me.pnlGrafikContainer.TabIndex = 1
        '
        'pnlGrafik
        '
        Me.pnlGrafik.AccentLeftWidth = 0
        Me.pnlGrafik.BackColor = System.Drawing.Color.White
        Me.pnlGrafik.BorderThickness = 0
        Me.pnlGrafik.CornerRadius = 0
        Me.pnlGrafik.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGrafik.Location = New System.Drawing.Point(16, 36)
        Me.pnlGrafik.Name = "pnlGrafik"
        Me.pnlGrafik.Size = New System.Drawing.Size(948, 210)
        Me.pnlGrafik.TabIndex = 1
        '
        'pnlHeaderGrafik
        '
        Me.pnlHeaderGrafik.BackColor = System.Drawing.Color.White
        Me.pnlHeaderGrafik.Controls.Add(Me.lblRingkasanGrafik)
        Me.pnlHeaderGrafik.Controls.Add(Me.lblJudulGrafik)
        Me.pnlHeaderGrafik.Controls.Add(Me.picJudulGrafik)
        Me.pnlHeaderGrafik.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeaderGrafik.Location = New System.Drawing.Point(16, 10)
        Me.pnlHeaderGrafik.Name = "pnlHeaderGrafik"
        Me.pnlHeaderGrafik.Size = New System.Drawing.Size(948, 26)
        Me.pnlHeaderGrafik.TabIndex = 0
        '
        'lblRingkasanGrafik
        '
        Me.lblRingkasanGrafik.AutoSize = True
        Me.lblRingkasanGrafik.Dock = System.Windows.Forms.DockStyle.Right
        Me.lblRingkasanGrafik.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblRingkasanGrafik.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblRingkasanGrafik.Location = New System.Drawing.Point(717, 0)
        Me.lblRingkasanGrafik.Name = "lblRingkasanGrafik"
        Me.lblRingkasanGrafik.Padding = New System.Windows.Forms.Padding(0, 2, 0, 0)
        Me.lblRingkasanGrafik.Size = New System.Drawing.Size(231, 26)
        Me.lblRingkasanGrafik.TabIndex = 2
        Me.lblRingkasanGrafik.Text = "Total 6 Bulan: Rp 0  |  Rata-rata: Rp 0/bln"
        Me.lblRingkasanGrafik.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblJudulGrafik
        '
        Me.lblJudulGrafik.AutoSize = True
        Me.lblJudulGrafik.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudulGrafik.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblJudulGrafik.Location = New System.Drawing.Point(24, 2)
        Me.lblJudulGrafik.Name = "lblJudulGrafik"
        Me.lblJudulGrafik.Size = New System.Drawing.Size(361, 19)
        Me.lblJudulGrafik.TabIndex = 1
        Me.lblJudulGrafik.Text = "Grafik Pendapatan Sewa Bulanan (6 Bulan Terakhir)"
        '
        'picJudulGrafik
        '
        Me.picJudulGrafik.BackColor = System.Drawing.Color.White
        Me.picJudulGrafik.ForeColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.picJudulGrafik.IconChar = FontAwesome.Sharp.IconChar.ChartLine
        Me.picJudulGrafik.IconColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.picJudulGrafik.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.picJudulGrafik.IconSize = 16
        Me.picJudulGrafik.Location = New System.Drawing.Point(0, 3)
        Me.picJudulGrafik.Name = "picJudulGrafik"
        Me.picJudulGrafik.Size = New System.Drawing.Size(18, 18)
        Me.picJudulGrafik.TabIndex = 0
        Me.picJudulGrafik.TabStop = False
        '
        'pnlSpacerTengah
        '
        Me.pnlSpacerTengah.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.pnlSpacerTengah.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSpacerTengah.Location = New System.Drawing.Point(0, 360)
        Me.pnlSpacerTengah.Name = "pnlSpacerTengah"
        Me.pnlSpacerTengah.Size = New System.Drawing.Size(980, 12)
        Me.pnlSpacerTengah.TabIndex = 2
        '
        'pnlTabelAktif
        '
        Me.pnlTabelAktif.AccentLeftWidth = 0
        Me.pnlTabelAktif.BackColor = System.Drawing.Color.White
        Me.pnlTabelAktif.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlTabelAktif.BorderThickness = 1
        Me.pnlTabelAktif.Controls.Add(Me.dgvTransaksiAktif)
        Me.pnlTabelAktif.Controls.Add(Me.pnlHeaderTabelAktif)
        Me.pnlTabelAktif.CornerRadius = 12
        Me.pnlTabelAktif.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTabelAktif.Location = New System.Drawing.Point(0, 372)
        Me.pnlTabelAktif.Name = "pnlTabelAktif"
        Me.pnlTabelAktif.Padding = New System.Windows.Forms.Padding(16, 10, 16, 12)
        Me.pnlTabelAktif.Size = New System.Drawing.Size(980, 380)
        Me.pnlTabelAktif.TabIndex = 3
        '
        'dgvTransaksiAktif
        '
        Me.dgvTransaksiAktif.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTransaksiAktif.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvTransaksiAktif.Location = New System.Drawing.Point(16, 46)
        Me.dgvTransaksiAktif.Name = "dgvTransaksiAktif"
        Me.dgvTransaksiAktif.Size = New System.Drawing.Size(948, 322)
        Me.dgvTransaksiAktif.TabIndex = 1
        '
        'pnlHeaderTabelAktif
        '
        Me.pnlHeaderTabelAktif.BackColor = System.Drawing.Color.White
        Me.pnlHeaderTabelAktif.Controls.Add(Me.btnRefreshDashboard)
        Me.pnlHeaderTabelAktif.Controls.Add(Me.pnlBadgeTerlambat)
        Me.pnlHeaderTabelAktif.Controls.Add(Me.lblJudulTabelAktif)
        Me.pnlHeaderTabelAktif.Controls.Add(Me.picJudulTabelAktif)
        Me.pnlHeaderTabelAktif.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeaderTabelAktif.Location = New System.Drawing.Point(16, 10)
        Me.pnlHeaderTabelAktif.Name = "pnlHeaderTabelAktif"
        Me.pnlHeaderTabelAktif.Padding = New System.Windows.Forms.Padding(0, 0, 0, 6)
        Me.pnlHeaderTabelAktif.Size = New System.Drawing.Size(948, 36)
        Me.pnlHeaderTabelAktif.TabIndex = 0
        '
        'btnRefreshDashboard
        '
        Me.btnRefreshDashboard.AutoSize = False
        Me.btnRefreshDashboard.BackColor = System.Drawing.Color.White
        Me.btnRefreshDashboard.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnRefreshDashboard.BorderThickness = 1
        Me.btnRefreshDashboard.CornerRadius = 8
        Me.btnRefreshDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefreshDashboard.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnRefreshDashboard.FlatAppearance.BorderSize = 0
        Me.btnRefreshDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefreshDashboard.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnRefreshDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.btnRefreshDashboard.IconChar = FontAwesome.Sharp.IconChar.ArrowsRotate
        Me.btnRefreshDashboard.IconColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.btnRefreshDashboard.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnRefreshDashboard.IconSize = 14
        Me.btnRefreshDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefreshDashboard.Location = New System.Drawing.Point(854, 0)
        Me.btnRefreshDashboard.Name = "btnRefreshDashboard"
        Me.btnRefreshDashboard.Padding = New System.Windows.Forms.Padding(8, 0, 2, 0)
        Me.btnRefreshDashboard.Size = New System.Drawing.Size(94, 30)
        Me.btnRefreshDashboard.TabIndex = 3
        Me.btnRefreshDashboard.Text = " Refresh"
        Me.btnRefreshDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnRefreshDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnRefreshDashboard.UseVisualStyleBackColor = False
        '
        'pnlBadgeTerlambat
        '
        Me.pnlBadgeTerlambat.AccentLeftWidth = 0
        Me.pnlBadgeTerlambat.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.pnlBadgeTerlambat.BorderColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(194, Byte), Integer), CType(CType(194, Byte), Integer))
        Me.pnlBadgeTerlambat.BorderThickness = 1
        Me.pnlBadgeTerlambat.Controls.Add(Me.lblBadgeTerlambat)
        Me.pnlBadgeTerlambat.CornerRadius = 11
        Me.pnlBadgeTerlambat.Location = New System.Drawing.Point(312, 3)
        Me.pnlBadgeTerlambat.Name = "pnlBadgeTerlambat"
        Me.pnlBadgeTerlambat.Size = New System.Drawing.Size(96, 22)
        Me.pnlBadgeTerlambat.TabIndex = 2
        Me.pnlBadgeTerlambat.Visible = False
        '
        'lblBadgeTerlambat
        '
        Me.lblBadgeTerlambat.BackColor = System.Drawing.Color.Transparent
        Me.lblBadgeTerlambat.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblBadgeTerlambat.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblBadgeTerlambat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.lblBadgeTerlambat.Location = New System.Drawing.Point(0, 0)
        Me.lblBadgeTerlambat.Name = "lblBadgeTerlambat"
        Me.lblBadgeTerlambat.Size = New System.Drawing.Size(96, 22)
        Me.lblBadgeTerlambat.TabIndex = 0
        Me.lblBadgeTerlambat.Text = "0 Terlambat"
        Me.lblBadgeTerlambat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblJudulTabelAktif
        '
        Me.lblJudulTabelAktif.AutoSize = True
        Me.lblJudulTabelAktif.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudulTabelAktif.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblJudulTabelAktif.Location = New System.Drawing.Point(24, 4)
        Me.lblJudulTabelAktif.Name = "lblJudulTabelAktif"
        Me.lblJudulTabelAktif.Size = New System.Drawing.Size(264, 19)
        Me.lblJudulTabelAktif.TabIndex = 1
        Me.lblJudulTabelAktif.Text = "Transaksi Aktif & Jadwal Pengembalian"
        Me.lblJudulTabelAktif.UseMnemonic = False
        '
        'picJudulTabelAktif
        '
        Me.picJudulTabelAktif.BackColor = System.Drawing.Color.White
        Me.picJudulTabelAktif.ForeColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.picJudulTabelAktif.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar
        Me.picJudulTabelAktif.IconColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.picJudulTabelAktif.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.picJudulTabelAktif.IconSize = 16
        Me.picJudulTabelAktif.Location = New System.Drawing.Point(0, 5)
        Me.picJudulTabelAktif.Name = "picJudulTabelAktif"
        Me.picJudulTabelAktif.Size = New System.Drawing.Size(18, 18)
        Me.picJudulTabelAktif.TabIndex = 0
        Me.picJudulTabelAktif.TabStop = False
        '
        'UcDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.Controls.Add(Me.pnlTabelAktif)
        Me.Controls.Add(Me.pnlSpacerTengah)
        Me.Controls.Add(Me.pnlGrafikContainer)
        Me.Controls.Add(Me.tlpKartuStatistik)
        Me.Name = "UcDashboard"
        Me.Size = New System.Drawing.Size(980, 620)
        Me.tlpKartuStatistik.ResumeLayout(False)
        Me.pnlKartuTotalUnit.ResumeLayout(False)
        Me.pnlKartuTotalUnit.PerformLayout()
        Me.pnlIkonTotalUnit.ResumeLayout(False)
        CType(Me.picTotalUnit, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlKartuTersedia.ResumeLayout(False)
        Me.pnlKartuTersedia.PerformLayout()
        Me.pnlIkonTersedia.ResumeLayout(False)
        CType(Me.picTersedia, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlKartuDisewa.ResumeLayout(False)
        Me.pnlKartuDisewa.PerformLayout()
        Me.pnlIkonDisewa.ResumeLayout(False)
        CType(Me.picDisewa, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlKartuPendapatan.ResumeLayout(False)
        Me.pnlKartuPendapatan.PerformLayout()
        Me.pnlIkonPendapatan.ResumeLayout(False)
        CType(Me.picPendapatan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlGrafikContainer.ResumeLayout(False)
        Me.pnlHeaderGrafik.ResumeLayout(False)
        Me.pnlHeaderGrafik.PerformLayout()
        CType(Me.picJudulGrafik, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTabelAktif.ResumeLayout(False)
        CType(Me.dgvTransaksiAktif, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHeaderTabelAktif.ResumeLayout(False)
        Me.pnlHeaderTabelAktif.PerformLayout()
        Me.pnlBadgeTerlambat.ResumeLayout(False)
        CType(Me.picJudulTabelAktif, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents tlpKartuStatistik As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlKartuTotalUnit As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonTotalUnit As Global.RentFlow.RoundedPanel
    Friend WithEvents picTotalUnit As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubTotalUnit As System.Windows.Forms.Label
    Friend WithEvents lblNilaiTotalUnit As System.Windows.Forms.Label
    Friend WithEvents lblJudulTotalUnit As System.Windows.Forms.Label
    Friend WithEvents pnlKartuTersedia As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonTersedia As Global.RentFlow.RoundedPanel
    Friend WithEvents picTersedia As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubTersedia As System.Windows.Forms.Label
    Friend WithEvents lblNilaiTersedia As System.Windows.Forms.Label
    Friend WithEvents lblJudulTersedia As System.Windows.Forms.Label
    Friend WithEvents pnlKartuDisewa As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonDisewa As Global.RentFlow.RoundedPanel
    Friend WithEvents picDisewa As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubDisewa As System.Windows.Forms.Label
    Friend WithEvents lblNilaiDisewa As System.Windows.Forms.Label
    Friend WithEvents lblJudulDisewa As System.Windows.Forms.Label
    Friend WithEvents pnlKartuPendapatan As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonPendapatan As Global.RentFlow.RoundedPanel
    Friend WithEvents picPendapatan As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubPendapatan As System.Windows.Forms.Label
    Friend WithEvents lblNilaiPendapatan As System.Windows.Forms.Label
    Friend WithEvents lblJudulPendapatan As System.Windows.Forms.Label
    Friend WithEvents pnlGrafikContainer As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlGrafik As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlHeaderGrafik As System.Windows.Forms.Panel
    Friend WithEvents picJudulGrafik As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblJudulGrafik As System.Windows.Forms.Label
    Friend WithEvents lblRingkasanGrafik As System.Windows.Forms.Label
    Friend WithEvents pnlSpacerTengah As System.Windows.Forms.Panel
    Friend WithEvents pnlTabelAktif As Global.RentFlow.RoundedPanel
    Friend WithEvents dgvTransaksiAktif As System.Windows.Forms.DataGridView
    Friend WithEvents pnlHeaderTabelAktif As System.Windows.Forms.Panel
    Friend WithEvents picJudulTabelAktif As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents pnlBadgeTerlambat As Global.RentFlow.RoundedPanel
    Friend WithEvents lblBadgeTerlambat As System.Windows.Forms.Label
    Friend WithEvents btnRefreshDashboard As Global.RentFlow.RoundedButton
    Friend WithEvents lblJudulTabelAktif As System.Windows.Forms.Label

End Class
