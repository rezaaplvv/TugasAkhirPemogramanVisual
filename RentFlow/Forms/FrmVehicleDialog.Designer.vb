Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmVehicleDialog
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
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblJudulDialog = New System.Windows.Forms.Label()
        Me.lblPlatNomor = New System.Windows.Forms.Label()
        Me.txtPlatNomor = New Global.RentFlow.ModernTextBox()
        Me.lblKategori = New System.Windows.Forms.Label()
        Me.cboKategori = New Global.RentFlow.ModernComboBox()
        Me.lblMerek = New System.Windows.Forms.Label()
        Me.txtMerek = New Global.RentFlow.ModernTextBox()
        Me.lblModel = New System.Windows.Forms.Label()
        Me.txtModel = New Global.RentFlow.ModernTextBox()
        Me.lblTahun = New System.Windows.Forms.Label()
        Me.nudTahun = New System.Windows.Forms.NumericUpDown()
        Me.lblTransmisi = New System.Windows.Forms.Label()
        Me.cboTransmisi = New Global.RentFlow.ModernComboBox()
        Me.lblTarifHarian = New System.Windows.Forms.Label()
        Me.txtTarifHarian = New Global.RentFlow.ModernTextBox()
        Me.lblDendaPerHari = New System.Windows.Forms.Label()
        Me.txtDendaPerHari = New Global.RentFlow.ModernTextBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.cboStatus = New Global.RentFlow.ModernComboBox()
        Me.lblCatatan = New System.Windows.Forms.Label()
        Me.txtCatatan = New Global.RentFlow.ModernTextBox()
        Me.lblFotoKendaraan = New System.Windows.Forms.Label()
        Me.picFotoKendaraan = New System.Windows.Forms.PictureBox()
        Me.btnPilihFoto = New Global.RentFlow.RoundedButton()
        Me.btnHapusFoto = New Global.RentFlow.RoundedButton()
        Me.btnSimpan = New Global.RentFlow.RoundedButton()
        Me.btnBatal = New Global.RentFlow.RoundedButton()
        Me.errVehicle = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.ofdGambar = New System.Windows.Forms.OpenFileDialog()
        Me.pnlHeader.SuspendLayout()
        CType(Me.nudTahun, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picFotoKendaraan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.errVehicle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblJudulDialog)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(760, 54)
        Me.pnlHeader.TabIndex = 0
        '
        'lblJudulDialog
        '
        Me.lblJudulDialog.AutoSize = True
        Me.lblJudulDialog.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudulDialog.ForeColor = System.Drawing.Color.White
        Me.lblJudulDialog.Location = New System.Drawing.Point(22, 14)
        Me.lblJudulDialog.Name = "lblJudulDialog"
        Me.lblJudulDialog.Size = New System.Drawing.Size(171, 25)
        Me.lblJudulDialog.TabIndex = 0
        Me.lblJudulDialog.Text = "Tambah Kendaraan"
        '
        'lblPlatNomor
        '
        Me.lblPlatNomor.AutoSize = True
        Me.lblPlatNomor.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblPlatNomor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblPlatNomor.Location = New System.Drawing.Point(24, 72)
        Me.lblPlatNomor.Name = "lblPlatNomor"
        Me.lblPlatNomor.Size = New System.Drawing.Size(81, 17)
        Me.lblPlatNomor.TabIndex = 1
        Me.lblPlatNomor.Text = "Plat Nomor *"
        '
        'txtPlatNomor
        '
        Me.txtPlatNomor.BackColor = System.Drawing.Color.White
        Me.txtPlatNomor.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtPlatNomor.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPlatNomor.CornerRadius = 8
        Me.txtPlatNomor.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtPlatNomor.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtPlatNomor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtPlatNomor.Location = New System.Drawing.Point(24, 94)
        Me.txtPlatNomor.MaxLength = 20
        Me.txtPlatNomor.Name = "txtPlatNomor"
        Me.txtPlatNomor.Size = New System.Drawing.Size(210, 32)
        Me.txtPlatNomor.TabIndex = 2
        '
        'lblKategori
        '
        Me.lblKategori.AutoSize = True
        Me.lblKategori.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblKategori.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblKategori.Location = New System.Drawing.Point(264, 72)
        Me.lblKategori.Name = "lblKategori"
        Me.lblKategori.Size = New System.Drawing.Size(69, 17)
        Me.lblKategori.TabIndex = 3
        Me.lblKategori.Text = "Kategori *"
        '
        'cboKategori
        '
        Me.cboKategori.BackColor = System.Drawing.Color.White
        Me.cboKategori.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.cboKategori.CornerRadius = 8
        Me.cboKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboKategori.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboKategori.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboKategori.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboKategori.FormattingEnabled = True
        Me.cboKategori.Items.AddRange(New Object() {"MPV", "SUV", "City Car", "Motor"})
        Me.cboKategori.Location = New System.Drawing.Point(264, 94)
        Me.cboKategori.Name = "cboKategori"
        Me.cboKategori.Size = New System.Drawing.Size(210, 32)
        Me.cboKategori.TabIndex = 4
        '
        'lblMerek
        '
        Me.lblMerek.AutoSize = True
        Me.lblMerek.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblMerek.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblMerek.Location = New System.Drawing.Point(24, 134)
        Me.lblMerek.Name = "lblMerek"
        Me.lblMerek.Size = New System.Drawing.Size(55, 17)
        Me.lblMerek.TabIndex = 5
        Me.lblMerek.Text = "Merek *"
        '
        'txtMerek
        '
        Me.txtMerek.BackColor = System.Drawing.Color.White
        Me.txtMerek.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtMerek.CornerRadius = 8
        Me.txtMerek.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtMerek.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtMerek.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtMerek.Location = New System.Drawing.Point(24, 156)
        Me.txtMerek.MaxLength = 50
        Me.txtMerek.Name = "txtMerek"
        Me.txtMerek.Size = New System.Drawing.Size(210, 32)
        Me.txtMerek.TabIndex = 6
        '
        'lblModel
        '
        Me.lblModel.AutoSize = True
        Me.lblModel.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblModel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblModel.Location = New System.Drawing.Point(264, 134)
        Me.lblModel.Name = "lblModel"
        Me.lblModel.Size = New System.Drawing.Size(113, 17)
        Me.lblModel.TabIndex = 7
        Me.lblModel.Text = "Model / Nama *"
        '
        'txtModel
        '
        Me.txtModel.BackColor = System.Drawing.Color.White
        Me.txtModel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtModel.CornerRadius = 8
        Me.txtModel.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtModel.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtModel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtModel.Location = New System.Drawing.Point(264, 156)
        Me.txtModel.MaxLength = 80
        Me.txtModel.Name = "txtModel"
        Me.txtModel.Size = New System.Drawing.Size(210, 32)
        Me.txtModel.TabIndex = 8
        '
        'lblTahun
        '
        Me.lblTahun.AutoSize = True
        Me.lblTahun.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTahun.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblTahun.Location = New System.Drawing.Point(24, 196)
        Me.lblTahun.Name = "lblTahun"
        Me.lblTahun.Size = New System.Drawing.Size(118, 17)
        Me.lblTahun.TabIndex = 9
        Me.lblTahun.Text = "Tahun Pembuatan *"
        '
        'nudTahun
        '
        Me.nudTahun.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.nudTahun.Location = New System.Drawing.Point(24, 218)
        Me.nudTahun.Maximum = New Decimal(New Integer() {2030, 0, 0, 0})
        Me.nudTahun.Minimum = New Decimal(New Integer() {2005, 0, 0, 0})
        Me.nudTahun.Name = "nudTahun"
        Me.nudTahun.Size = New System.Drawing.Size(210, 25)
        Me.nudTahun.TabIndex = 10
        Me.nudTahun.Value = New Decimal(New Integer() {2024, 0, 0, 0})
        '
        'lblTransmisi
        '
        Me.lblTransmisi.AutoSize = True
        Me.lblTransmisi.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTransmisi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblTransmisi.Location = New System.Drawing.Point(264, 196)
        Me.lblTransmisi.Name = "lblTransmisi"
        Me.lblTransmisi.Size = New System.Drawing.Size(74, 17)
        Me.lblTransmisi.TabIndex = 11
        Me.lblTransmisi.Text = "Transmisi *"
        '
        'cboTransmisi
        '
        Me.cboTransmisi.BackColor = System.Drawing.Color.White
        Me.cboTransmisi.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.cboTransmisi.CornerRadius = 8
        Me.cboTransmisi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTransmisi.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboTransmisi.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboTransmisi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboTransmisi.FormattingEnabled = True
        Me.cboTransmisi.Items.AddRange(New Object() {"Matic", "Manual"})
        Me.cboTransmisi.Location = New System.Drawing.Point(264, 216)
        Me.cboTransmisi.Name = "cboTransmisi"
        Me.cboTransmisi.Size = New System.Drawing.Size(210, 32)
        Me.cboTransmisi.TabIndex = 12
        '
        'lblTarifHarian
        '
        Me.lblTarifHarian.AutoSize = True
        Me.lblTarifHarian.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTarifHarian.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblTarifHarian.Location = New System.Drawing.Point(24, 258)
        Me.lblTarifHarian.Name = "lblTarifHarian"
        Me.lblTarifHarian.Size = New System.Drawing.Size(119, 17)
        Me.lblTarifHarian.TabIndex = 13
        Me.lblTarifHarian.Text = "Tarif Harian (Rp) *"
        '
        'txtTarifHarian
        '
        Me.txtTarifHarian.BackColor = System.Drawing.Color.White
        Me.txtTarifHarian.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtTarifHarian.CornerRadius = 8
        Me.txtTarifHarian.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtTarifHarian.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtTarifHarian.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtTarifHarian.Location = New System.Drawing.Point(24, 280)
        Me.txtTarifHarian.Name = "txtTarifHarian"
        Me.txtTarifHarian.Size = New System.Drawing.Size(210, 32)
        Me.txtTarifHarian.TabIndex = 14
        '
        'lblDendaPerHari
        '
        Me.lblDendaPerHari.AutoSize = True
        Me.lblDendaPerHari.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblDendaPerHari.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblDendaPerHari.Location = New System.Drawing.Point(264, 258)
        Me.lblDendaPerHari.Name = "lblDendaPerHari"
        Me.lblDendaPerHari.Size = New System.Drawing.Size(134, 17)
        Me.lblDendaPerHari.TabIndex = 15
        Me.lblDendaPerHari.Text = "Denda / Hari (Rp) *"
        '
        'txtDendaPerHari
        '
        Me.txtDendaPerHari.BackColor = System.Drawing.Color.White
        Me.txtDendaPerHari.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtDendaPerHari.CornerRadius = 8
        Me.txtDendaPerHari.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtDendaPerHari.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtDendaPerHari.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtDendaPerHari.Location = New System.Drawing.Point(264, 280)
        Me.txtDendaPerHari.Name = "txtDendaPerHari"
        Me.txtDendaPerHari.Size = New System.Drawing.Size(210, 32)
        Me.txtDendaPerHari.TabIndex = 16
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblStatus.Location = New System.Drawing.Point(24, 320)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(96, 17)
        Me.lblStatus.TabIndex = 17
        Me.lblStatus.Text = "Status Unit *"
        '
        'cboStatus
        '
        Me.cboStatus.BackColor = System.Drawing.Color.White
        Me.cboStatus.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.cboStatus.CornerRadius = 8
        Me.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStatus.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboStatus.FormattingEnabled = True
        Me.cboStatus.Items.AddRange(New Object() {"Available", "Maintenance"})
        Me.cboStatus.Location = New System.Drawing.Point(24, 342)
        Me.cboStatus.Name = "cboStatus"
        Me.cboStatus.Size = New System.Drawing.Size(210, 32)
        Me.cboStatus.TabIndex = 18
        '
        'lblCatatan
        '
        Me.lblCatatan.AutoSize = True
        Me.lblCatatan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblCatatan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblCatatan.Location = New System.Drawing.Point(24, 382)
        Me.lblCatatan.Name = "lblCatatan"
        Me.lblCatatan.Size = New System.Drawing.Size(121, 17)
        Me.lblCatatan.TabIndex = 19
        Me.lblCatatan.Text = "Catatan Tambahan"
        '
        'txtCatatan
        '
        Me.txtCatatan.BackColor = System.Drawing.Color.White
        Me.txtCatatan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtCatatan.CornerRadius = 8
        Me.txtCatatan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtCatatan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtCatatan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtCatatan.Location = New System.Drawing.Point(24, 404)
        Me.txtCatatan.Multiline = True
        Me.txtCatatan.Name = "txtCatatan"
        Me.txtCatatan.Size = New System.Drawing.Size(450, 64)
        Me.txtCatatan.TabIndex = 20
        '
        'lblFotoKendaraan
        '
        Me.lblFotoKendaraan.AutoSize = True
        Me.lblFotoKendaraan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblFotoKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblFotoKendaraan.Location = New System.Drawing.Point(504, 72)
        Me.lblFotoKendaraan.Name = "lblFotoKendaraan"
        Me.lblFotoKendaraan.Size = New System.Drawing.Size(171, 17)
        Me.lblFotoKendaraan.TabIndex = 21
        Me.lblFotoKendaraan.Text = "Foto Kendaraan (Opsional)"
        '
        'picFotoKendaraan
        '
        Me.picFotoKendaraan.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.picFotoKendaraan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picFotoKendaraan.Location = New System.Drawing.Point(504, 94)
        Me.picFotoKendaraan.Name = "picFotoKendaraan"
        Me.picFotoKendaraan.Size = New System.Drawing.Size(232, 174)
        Me.picFotoKendaraan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picFotoKendaraan.TabIndex = 22
        Me.picFotoKendaraan.TabStop = False
        '
        'btnPilihFoto
        '
        Me.btnPilihFoto.BackColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnPilihFoto.BorderColor = System.Drawing.Color.Transparent
        Me.btnPilihFoto.BorderThickness = 0
        Me.btnPilihFoto.CornerRadius = 8
        Me.btnPilihFoto.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPilihFoto.FlatAppearance.BorderSize = 0
        Me.btnPilihFoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPilihFoto.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnPilihFoto.ForeColor = System.Drawing.Color.White
        Me.btnPilihFoto.IconChar = FontAwesome.Sharp.IconChar.Upload
        Me.btnPilihFoto.IconColor = System.Drawing.Color.White
        Me.btnPilihFoto.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnPilihFoto.IconSize = 15
        Me.btnPilihFoto.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPilihFoto.Location = New System.Drawing.Point(504, 278)
        Me.btnPilihFoto.Name = "btnPilihFoto"
        Me.btnPilihFoto.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.btnPilihFoto.Size = New System.Drawing.Size(112, 34)
        Me.btnPilihFoto.TabIndex = 23
        Me.btnPilihFoto.Text = " Pilih Foto"
        Me.btnPilihFoto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPilihFoto.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnPilihFoto.UseVisualStyleBackColor = False
        '
        'btnHapusFoto
        '
        Me.btnHapusFoto.BackColor = System.Drawing.Color.White
        Me.btnHapusFoto.BorderColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(194, Byte), Integer), CType(CType(194, Byte), Integer))
        Me.btnHapusFoto.BorderThickness = 1
        Me.btnHapusFoto.CornerRadius = 8
        Me.btnHapusFoto.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHapusFoto.FlatAppearance.BorderSize = 0
        Me.btnHapusFoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapusFoto.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnHapusFoto.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.btnHapusFoto.IconChar = FontAwesome.Sharp.IconChar.Trash
        Me.btnHapusFoto.IconColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.btnHapusFoto.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnHapusFoto.IconSize = 15
        Me.btnHapusFoto.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnHapusFoto.Location = New System.Drawing.Point(624, 278)
        Me.btnHapusFoto.Name = "btnHapusFoto"
        Me.btnHapusFoto.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.btnHapusFoto.Size = New System.Drawing.Size(112, 34)
        Me.btnHapusFoto.TabIndex = 24
        Me.btnHapusFoto.Text = " Hapus Foto"
        Me.btnHapusFoto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnHapusFoto.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnHapusFoto.UseVisualStyleBackColor = False
        '
        'btnSimpan
        '
        Me.btnSimpan.BackColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnSimpan.BorderColor = System.Drawing.Color.Transparent
        Me.btnSimpan.BorderThickness = 0
        Me.btnSimpan.CornerRadius = 8
        Me.btnSimpan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpan.FlatAppearance.BorderSize = 0
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpan.ForeColor = System.Drawing.Color.White
        Me.btnSimpan.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk
        Me.btnSimpan.IconColor = System.Drawing.Color.White
        Me.btnSimpan.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnSimpan.IconSize = 18
        Me.btnSimpan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSimpan.Location = New System.Drawing.Point(504, 490)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnSimpan.Size = New System.Drawing.Size(118, 38)
        Me.btnSimpan.TabIndex = 25
        Me.btnSimpan.Text = "  Simpan"
        Me.btnSimpan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSimpan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnSimpan.UseVisualStyleBackColor = False
        '
        'btnBatal
        '
        Me.btnBatal.BackColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.btnBatal.BorderColor = System.Drawing.Color.Transparent
        Me.btnBatal.BorderThickness = 0
        Me.btnBatal.CornerRadius = 8
        Me.btnBatal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatal.FlatAppearance.BorderSize = 0
        Me.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatal.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnBatal.ForeColor = System.Drawing.Color.White
        Me.btnBatal.IconChar = FontAwesome.Sharp.IconChar.Xmark
        Me.btnBatal.IconColor = System.Drawing.Color.White
        Me.btnBatal.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnBatal.IconSize = 18
        Me.btnBatal.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBatal.Location = New System.Drawing.Point(630, 490)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnBatal.Size = New System.Drawing.Size(106, 38)
        Me.btnBatal.TabIndex = 26
        Me.btnBatal.Text = "  Batal"
        Me.btnBatal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBatal.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnBatal.UseVisualStyleBackColor = False
        '
        'errVehicle
        '
        Me.errVehicle.ContainerControl = Me
        '
        'ofdGambar
        '
        Me.ofdGambar.Filter = "File Gambar|*.jpg;*.jpeg;*.png"
        Me.ofdGambar.Title = "Pilih Foto Kendaraan"
        '
        'FrmVehicleDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(760, 548)
        Me.Controls.Add(Me.btnHapusFoto)
        Me.Controls.Add(Me.btnPilihFoto)
        Me.Controls.Add(Me.picFotoKendaraan)
        Me.Controls.Add(Me.lblFotoKendaraan)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.txtCatatan)
        Me.Controls.Add(Me.lblCatatan)
        Me.Controls.Add(Me.cboStatus)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.txtDendaPerHari)
        Me.Controls.Add(Me.lblDendaPerHari)
        Me.Controls.Add(Me.txtTarifHarian)
        Me.Controls.Add(Me.lblTarifHarian)
        Me.Controls.Add(Me.cboTransmisi)
        Me.Controls.Add(Me.lblTransmisi)
        Me.Controls.Add(Me.nudTahun)
        Me.Controls.Add(Me.lblTahun)
        Me.Controls.Add(Me.txtModel)
        Me.Controls.Add(Me.lblModel)
        Me.Controls.Add(Me.txtMerek)
        Me.Controls.Add(Me.lblMerek)
        Me.Controls.Add(Me.cboKategori)
        Me.Controls.Add(Me.lblKategori)
        Me.Controls.Add(Me.txtPlatNomor)
        Me.Controls.Add(Me.lblPlatNomor)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmVehicleDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Form Kendaraan"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.nudTahun, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picFotoKendaraan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.errVehicle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudulDialog As System.Windows.Forms.Label
    Friend WithEvents lblPlatNomor As System.Windows.Forms.Label
    Friend WithEvents txtPlatNomor As Global.RentFlow.ModernTextBox
    Friend WithEvents lblKategori As System.Windows.Forms.Label
    Friend WithEvents cboKategori As Global.RentFlow.ModernComboBox
    Friend WithEvents lblMerek As System.Windows.Forms.Label
    Friend WithEvents txtMerek As Global.RentFlow.ModernTextBox
    Friend WithEvents lblModel As System.Windows.Forms.Label
    Friend WithEvents txtModel As Global.RentFlow.ModernTextBox
    Friend WithEvents lblTahun As System.Windows.Forms.Label
    Friend WithEvents nudTahun As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblTransmisi As System.Windows.Forms.Label
    Friend WithEvents cboTransmisi As Global.RentFlow.ModernComboBox
    Friend WithEvents lblTarifHarian As System.Windows.Forms.Label
    Friend WithEvents txtTarifHarian As Global.RentFlow.ModernTextBox
    Friend WithEvents lblDendaPerHari As System.Windows.Forms.Label
    Friend WithEvents txtDendaPerHari As Global.RentFlow.ModernTextBox
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents cboStatus As Global.RentFlow.ModernComboBox
    Friend WithEvents lblCatatan As System.Windows.Forms.Label
    Friend WithEvents txtCatatan As Global.RentFlow.ModernTextBox
    Friend WithEvents lblFotoKendaraan As System.Windows.Forms.Label
    Friend WithEvents picFotoKendaraan As System.Windows.Forms.PictureBox
    Friend WithEvents btnPilihFoto As Global.RentFlow.RoundedButton
    Friend WithEvents btnHapusFoto As Global.RentFlow.RoundedButton
    Friend WithEvents btnSimpan As Global.RentFlow.RoundedButton
    Friend WithEvents btnBatal As Global.RentFlow.RoundedButton
    Friend WithEvents errVehicle As System.Windows.Forms.ErrorProvider
    Friend WithEvents ofdGambar As System.Windows.Forms.OpenFileDialog

End Class
