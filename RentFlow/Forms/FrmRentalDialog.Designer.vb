Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmRentalDialog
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
        Me.lblKodeSewa = New System.Windows.Forms.Label()
        Me.lblJudulDialog = New System.Windows.Forms.Label()
        Me.lblPelanggan = New System.Windows.Forms.Label()
        Me.txtCariPelangganSewa = New Global.RentFlow.ModernTextBox()
        Me.btnTambahPelangganCepat = New Global.RentFlow.RoundedButton()
        Me.cboPelanggan = New Global.RentFlow.ModernComboBox()
        Me.lblJaminan = New System.Windows.Forms.Label()
        Me.cboJaminan = New Global.RentFlow.ModernComboBox()
        Me.lblKendaraan = New System.Windows.Forms.Label()
        Me.cboKendaraan = New Global.RentFlow.ModernComboBox()
        Me.lblTanggalMulai = New System.Windows.Forms.Label()
        Me.dtpTanggalMulai = New System.Windows.Forms.DateTimePicker()
        Me.lblTanggalSelesai = New System.Windows.Forms.Label()
        Me.dtpTanggalSelesai = New System.Windows.Forms.DateTimePicker()
        Me.chkPakaiSopir = New System.Windows.Forms.CheckBox()
        Me.cboSopir = New Global.RentFlow.ModernComboBox()
        Me.lblKodePromo = New System.Windows.Forms.Label()
        Me.txtKodePromo = New Global.RentFlow.ModernTextBox()
        Me.btnTerapkanPromo = New Global.RentFlow.RoundedButton()
        Me.lblStatusPromo = New System.Windows.Forms.Label()
        Me.lblCatatan = New System.Windows.Forms.Label()
        Me.txtCatatan = New Global.RentFlow.ModernTextBox()
        Me.pnlPemisahKolom = New System.Windows.Forms.Panel()
        Me.pnlRingkasanBiaya = New Global.RentFlow.RoundedPanel()
        Me.lblJudulRingkasan = New System.Windows.Forms.Label()
        Me.lblCaptionDurasi = New System.Windows.Forms.Label()
        Me.lblDurasiHari = New System.Windows.Forms.Label()
        Me.lblCaptionTarif = New System.Windows.Forms.Label()
        Me.lblTarifHarian = New System.Windows.Forms.Label()
        Me.lblCaptionSopir = New System.Windows.Forms.Label()
        Me.lblTarifSopir = New System.Windows.Forms.Label()
        Me.lblCaptionDiskon = New System.Windows.Forms.Label()
        Me.lblDiskonPromo = New System.Windows.Forms.Label()
        Me.pnlPemisahRingkasan = New System.Windows.Forms.Panel()
        Me.lblCaptionTotal = New System.Windows.Forms.Label()
        Me.lblTotalBiaya = New System.Windows.Forms.Label()
        Me.lblCaptionSisa = New System.Windows.Forms.Label()
        Me.lblSisaTagihan = New System.Windows.Forms.Label()
        Me.lblJumlahDp = New System.Windows.Forms.Label()
        Me.txtJumlahDp = New Global.RentFlow.ModernTextBox()
        Me.btnDpSetengah = New Global.RentFlow.RoundedButton()
        Me.btnDpLunas = New Global.RentFlow.RoundedButton()
        Me.lblMetodeBayar = New System.Windows.Forms.Label()
        Me.cboMetodeBayar = New Global.RentFlow.ModernComboBox()
        Me.lblInfoStatusBayar = New System.Windows.Forms.Label()
        Me.btnSimpan = New Global.RentFlow.RoundedButton()
        Me.btnBatal = New Global.RentFlow.RoundedButton()
        Me.errRental = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlHeader.SuspendLayout()
        Me.pnlRingkasanBiaya.SuspendLayout()
        CType(Me.errRental, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblKodeSewa)
        Me.pnlHeader.Controls.Add(Me.lblJudulDialog)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(780, 58)
        Me.pnlHeader.TabIndex = 0
        '
        'lblKodeSewa
        '
        Me.lblKodeSewa.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblKodeSewa.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblKodeSewa.ForeColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblKodeSewa.Location = New System.Drawing.Point(550, 17)
        Me.lblKodeSewa.Name = "lblKodeSewa"
        Me.lblKodeSewa.Size = New System.Drawing.Size(206, 24)
        Me.lblKodeSewa.TabIndex = 1
        Me.lblKodeSewa.Text = "RNT-202611-001"
        Me.lblKodeSewa.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblJudulDialog
        '
        Me.lblJudulDialog.AutoSize = True
        Me.lblJudulDialog.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulDialog.ForeColor = System.Drawing.Color.White
        Me.lblJudulDialog.Location = New System.Drawing.Point(24, 16)
        Me.lblJudulDialog.Name = "lblJudulDialog"
        Me.lblJudulDialog.Size = New System.Drawing.Size(261, 25)
        Me.lblJudulDialog.TabIndex = 0
        Me.lblJudulDialog.Text = "Transaksi Penyewaan Baru"
        '
        'lblPelanggan
        '
        Me.lblPelanggan.AutoSize = True
        Me.lblPelanggan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblPelanggan.Location = New System.Drawing.Point(24, 68)
        Me.lblPelanggan.Name = "lblPelanggan"
        Me.lblPelanggan.Size = New System.Drawing.Size(173, 17)
        Me.lblPelanggan.TabIndex = 1
        Me.lblPelanggan.Text = "Pilih Pelanggan (Cari / +) *"
        '
        'txtCariPelangganSewa
        '
        Me.txtCariPelangganSewa.BackColor = System.Drawing.Color.White
        Me.txtCariPelangganSewa.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtCariPelangganSewa.CornerRadius = 8
        Me.txtCariPelangganSewa.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtCariPelangganSewa.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCariPelangganSewa.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtCariPelangganSewa.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass
        Me.txtCariPelangganSewa.IconColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.txtCariPelangganSewa.Location = New System.Drawing.Point(24, 88)
        Me.txtCariPelangganSewa.MaxLength = 80
        Me.txtCariPelangganSewa.Name = "txtCariPelangganSewa"
        Me.txtCariPelangganSewa.PlaceholderText = "Ketik nama atau no. telepon/WA pelanggan..."
        Me.txtCariPelangganSewa.Size = New System.Drawing.Size(354, 30)
        Me.txtCariPelangganSewa.TabIndex = 2
        '
        'btnTambahPelangganCepat
        '
        Me.btnTambahPelangganCepat.AutoSize = False
        Me.btnTambahPelangganCepat.BackColor = System.Drawing.Color.White
        Me.btnTambahPelangganCepat.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnTambahPelangganCepat.BorderThickness = 1
        Me.btnTambahPelangganCepat.CornerRadius = 8
        Me.btnTambahPelangganCepat.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambahPelangganCepat.FlatAppearance.BorderSize = 0
        Me.btnTambahPelangganCepat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambahPelangganCepat.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnTambahPelangganCepat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnTambahPelangganCepat.IconChar = FontAwesome.Sharp.IconChar.UserPlus
        Me.btnTambahPelangganCepat.IconColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnTambahPelangganCepat.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnTambahPelangganCepat.IconSize = 15
        Me.btnTambahPelangganCepat.Location = New System.Drawing.Point(386, 88)
        Me.btnTambahPelangganCepat.Name = "btnTambahPelangganCepat"
        Me.btnTambahPelangganCepat.Size = New System.Drawing.Size(38, 30)
        Me.btnTambahPelangganCepat.TabIndex = 3
        Me.btnTambahPelangganCepat.Text = ""
        Me.btnTambahPelangganCepat.UseVisualStyleBackColor = False
        '
        'cboPelanggan
        '
        Me.cboPelanggan.BackColor = System.Drawing.Color.White
        Me.cboPelanggan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cboPelanggan.CornerRadius = 8
        Me.cboPelanggan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPelanggan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboPelanggan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cboPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboPelanggan.FormattingEnabled = True
        Me.cboPelanggan.Location = New System.Drawing.Point(24, 122)
        Me.cboPelanggan.Name = "cboPelanggan"
        Me.cboPelanggan.Size = New System.Drawing.Size(400, 32)
        Me.cboPelanggan.TabIndex = 4
        '
        'lblJaminan
        '
        Me.lblJaminan.AutoSize = True
        Me.lblJaminan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblJaminan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblJaminan.Location = New System.Drawing.Point(24, 162)
        Me.lblJaminan.Name = "lblJaminan"
        Me.lblJaminan.Size = New System.Drawing.Size(222, 17)
        Me.lblJaminan.TabIndex = 5
        Me.lblJaminan.Text = "Jaminan / Verifikasi Fisik (di Toko) *"
        '
        'cboJaminan
        '
        Me.cboJaminan.BackColor = System.Drawing.Color.White
        Me.cboJaminan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cboJaminan.CornerRadius = 8
        Me.cboJaminan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboJaminan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboJaminan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cboJaminan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboJaminan.FormattingEnabled = True
        Me.cboJaminan.Items.AddRange(New Object() {"KTP Asli (Dititipkan di Toko)", "SIM A Asli (Dititipkan di Toko)", "Deposit Tunai", "Sudah Diverifikasi Tatap Muka"})
        Me.cboJaminan.Location = New System.Drawing.Point(24, 182)
        Me.cboJaminan.Name = "cboJaminan"
        Me.cboJaminan.Size = New System.Drawing.Size(400, 32)
        Me.cboJaminan.TabIndex = 6
        '
        'lblKendaraan
        '
        Me.lblKendaraan.AutoSize = True
        Me.lblKendaraan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblKendaraan.Location = New System.Drawing.Point(24, 222)
        Me.lblKendaraan.Name = "lblKendaraan"
        Me.lblKendaraan.Size = New System.Drawing.Size(144, 17)
        Me.lblKendaraan.TabIndex = 7
        Me.lblKendaraan.Text = "Pilih Unit Kendaraan *"
        '
        'cboKendaraan
        '
        Me.cboKendaraan.BackColor = System.Drawing.Color.White
        Me.cboKendaraan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cboKendaraan.CornerRadius = 8
        Me.cboKendaraan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboKendaraan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboKendaraan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cboKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboKendaraan.FormattingEnabled = True
        Me.cboKendaraan.Location = New System.Drawing.Point(24, 242)
        Me.cboKendaraan.Name = "cboKendaraan"
        Me.cboKendaraan.Size = New System.Drawing.Size(400, 32)
        Me.cboKendaraan.TabIndex = 8
        '
        'lblTanggalMulai
        '
        Me.lblTanggalMulai.AutoSize = True
        Me.lblTanggalMulai.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTanggalMulai.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblTanggalMulai.Location = New System.Drawing.Point(24, 282)
        Me.lblTanggalMulai.Name = "lblTanggalMulai"
        Me.lblTanggalMulai.Size = New System.Drawing.Size(136, 17)
        Me.lblTanggalMulai.TabIndex = 9
        Me.lblTanggalMulai.Text = "Tanggal Mulai Sewa *"
        '
        'dtpTanggalMulai
        '
        Me.dtpTanggalMulai.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpTanggalMulai.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTanggalMulai.Location = New System.Drawing.Point(24, 302)
        Me.dtpTanggalMulai.Name = "dtpTanggalMulai"
        Me.dtpTanggalMulai.Size = New System.Drawing.Size(190, 24)
        Me.dtpTanggalMulai.TabIndex = 10
        '
        'lblTanggalSelesai
        '
        Me.lblTanggalSelesai.AutoSize = True
        Me.lblTanggalSelesai.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTanggalSelesai.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblTanggalSelesai.Location = New System.Drawing.Point(234, 282)
        Me.lblTanggalSelesai.Name = "lblTanggalSelesai"
        Me.lblTanggalSelesai.Size = New System.Drawing.Size(166, 17)
        Me.lblTanggalSelesai.TabIndex = 11
        Me.lblTanggalSelesai.Text = "Tanggal Rencana Kembali *"
        '
        'dtpTanggalSelesai
        '
        Me.dtpTanggalSelesai.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpTanggalSelesai.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTanggalSelesai.Location = New System.Drawing.Point(234, 302)
        Me.dtpTanggalSelesai.Name = "dtpTanggalSelesai"
        Me.dtpTanggalSelesai.Size = New System.Drawing.Size(190, 24)
        Me.dtpTanggalSelesai.TabIndex = 12
        '
        'chkPakaiSopir
        '
        Me.chkPakaiSopir.AutoSize = True
        Me.chkPakaiSopir.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkPakaiSopir.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.chkPakaiSopir.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.chkPakaiSopir.Location = New System.Drawing.Point(24, 336)
        Me.chkPakaiSopir.Name = "chkPakaiSopir"
        Me.chkPakaiSopir.Size = New System.Drawing.Size(218, 21)
        Me.chkPakaiSopir.TabIndex = 13
        Me.chkPakaiSopir.Text = "Gunakan Jasa Sopir (+ Tarif/Hari)"
        Me.chkPakaiSopir.UseVisualStyleBackColor = True
        '
        'cboSopir
        '
        Me.cboSopir.BackColor = System.Drawing.Color.White
        Me.cboSopir.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cboSopir.CornerRadius = 8
        Me.cboSopir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSopir.Enabled = False
        Me.cboSopir.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboSopir.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cboSopir.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboSopir.FormattingEnabled = True
        Me.cboSopir.Location = New System.Drawing.Point(24, 360)
        Me.cboSopir.Name = "cboSopir"
        Me.cboSopir.Size = New System.Drawing.Size(400, 32)
        Me.cboSopir.TabIndex = 14
        '
        'lblKodePromo
        '
        Me.lblKodePromo.AutoSize = True
        Me.lblKodePromo.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblKodePromo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblKodePromo.Location = New System.Drawing.Point(24, 400)
        Me.lblKodePromo.Name = "lblKodePromo"
        Me.lblKodePromo.Size = New System.Drawing.Size(141, 17)
        Me.lblKodePromo.TabIndex = 15
        Me.lblKodePromo.Text = "Kode Promo (Opsional)"
        '
        'txtKodePromo
        '
        Me.txtKodePromo.BackColor = System.Drawing.Color.White
        Me.txtKodePromo.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtKodePromo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtKodePromo.CornerRadius = 8
        Me.txtKodePromo.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtKodePromo.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.txtKodePromo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtKodePromo.Location = New System.Drawing.Point(24, 420)
        Me.txtKodePromo.MaxLength = 40
        Me.txtKodePromo.Name = "txtKodePromo"
        Me.txtKodePromo.PlaceholderText = "Contoh: HEMAT10 / POTONG50"
        Me.txtKodePromo.Size = New System.Drawing.Size(296, 32)
        Me.txtKodePromo.TabIndex = 16
        '
        'btnTerapkanPromo
        '
        Me.btnTerapkanPromo.AutoSize = False
        Me.btnTerapkanPromo.BackColor = System.Drawing.Color.White
        Me.btnTerapkanPromo.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnTerapkanPromo.BorderThickness = 1
        Me.btnTerapkanPromo.CornerRadius = 8
        Me.btnTerapkanPromo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTerapkanPromo.FlatAppearance.BorderSize = 0
        Me.btnTerapkanPromo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTerapkanPromo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnTerapkanPromo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnTerapkanPromo.IconChar = FontAwesome.Sharp.IconChar.Tag
        Me.btnTerapkanPromo.IconColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnTerapkanPromo.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnTerapkanPromo.IconSize = 14
        Me.btnTerapkanPromo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTerapkanPromo.Location = New System.Drawing.Point(328, 420)
        Me.btnTerapkanPromo.Name = "btnTerapkanPromo"
        Me.btnTerapkanPromo.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.btnTerapkanPromo.Size = New System.Drawing.Size(96, 32)
        Me.btnTerapkanPromo.TabIndex = 17
        Me.btnTerapkanPromo.Text = "  Pakai"
        Me.btnTerapkanPromo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTerapkanPromo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnTerapkanPromo.UseVisualStyleBackColor = False
        '
        'lblStatusPromo
        '
        Me.lblStatusPromo.AutoEllipsis = True
        Me.lblStatusPromo.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblStatusPromo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblStatusPromo.Location = New System.Drawing.Point(24, 454)
        Me.lblStatusPromo.Name = "lblStatusPromo"
        Me.lblStatusPromo.Size = New System.Drawing.Size(400, 16)
        Me.lblStatusPromo.TabIndex = 18
        Me.lblStatusPromo.Text = "Kosongkan jika tidak menggunakan kode promo"
        '
        'lblCatatan
        '
        Me.lblCatatan.AutoSize = True
        Me.lblCatatan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblCatatan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblCatatan.Location = New System.Drawing.Point(24, 476)
        Me.lblCatatan.Name = "lblCatatan"
        Me.lblCatatan.Size = New System.Drawing.Size(92, 17)
        Me.lblCatatan.TabIndex = 19
        Me.lblCatatan.Text = "Catatan Sewa"
        '
        'txtCatatan
        '
        Me.txtCatatan.BackColor = System.Drawing.Color.White
        Me.txtCatatan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtCatatan.CornerRadius = 8
        Me.txtCatatan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtCatatan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtCatatan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtCatatan.Location = New System.Drawing.Point(24, 496)
        Me.txtCatatan.Multiline = True
        Me.txtCatatan.Name = "txtCatatan"
        Me.txtCatatan.Size = New System.Drawing.Size(400, 50)
        Me.txtCatatan.TabIndex = 20
        '
        'pnlPemisahKolom
        '
        Me.pnlPemisahKolom.BackColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pnlPemisahKolom.Location = New System.Drawing.Point(438, 70)
        Me.pnlPemisahKolom.Name = "pnlPemisahKolom"
        Me.pnlPemisahKolom.Size = New System.Drawing.Size(1, 476)
        Me.pnlPemisahKolom.TabIndex = 27
        '
        'pnlRingkasanBiaya
        '
        Me.pnlRingkasanBiaya.AccentLeftColor = System.Drawing.Color.Transparent
        Me.pnlRingkasanBiaya.AccentLeftWidth = 0
        Me.pnlRingkasanBiaya.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlRingkasanBiaya.BorderColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlRingkasanBiaya.BorderThickness = 0
        Me.pnlRingkasanBiaya.Controls.Add(Me.lblJudulRingkasan)
        Me.pnlRingkasanBiaya.Controls.Add(Me.lblCaptionDurasi)
        Me.pnlRingkasanBiaya.Controls.Add(Me.lblDurasiHari)
        Me.pnlRingkasanBiaya.Controls.Add(Me.lblCaptionTarif)
        Me.pnlRingkasanBiaya.Controls.Add(Me.lblTarifHarian)
        Me.pnlRingkasanBiaya.Controls.Add(Me.lblCaptionSopir)
        Me.pnlRingkasanBiaya.Controls.Add(Me.lblTarifSopir)
        Me.pnlRingkasanBiaya.Controls.Add(Me.lblCaptionDiskon)
        Me.pnlRingkasanBiaya.Controls.Add(Me.lblDiskonPromo)
        Me.pnlRingkasanBiaya.Controls.Add(Me.pnlPemisahRingkasan)
        Me.pnlRingkasanBiaya.Controls.Add(Me.lblCaptionTotal)
        Me.pnlRingkasanBiaya.Controls.Add(Me.lblTotalBiaya)
        Me.pnlRingkasanBiaya.Controls.Add(Me.lblCaptionSisa)
        Me.pnlRingkasanBiaya.Controls.Add(Me.lblSisaTagihan)
        Me.pnlRingkasanBiaya.CornerRadius = 12
        Me.pnlRingkasanBiaya.Location = New System.Drawing.Point(454, 70)
        Me.pnlRingkasanBiaya.Name = "pnlRingkasanBiaya"
        Me.pnlRingkasanBiaya.Size = New System.Drawing.Size(302, 232)
        Me.pnlRingkasanBiaya.TabIndex = 21
        '
        'lblJudulRingkasan
        '
        Me.lblJudulRingkasan.AutoSize = True
        Me.lblJudulRingkasan.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulRingkasan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblJudulRingkasan.Location = New System.Drawing.Point(18, 12)
        Me.lblJudulRingkasan.Name = "lblJudulRingkasan"
        Me.lblJudulRingkasan.Size = New System.Drawing.Size(111, 13)
        Me.lblJudulRingkasan.TabIndex = 0
        Me.lblJudulRingkasan.Text = "RINGKASAN BIAYA"
        '
        'lblCaptionDurasi
        '
        Me.lblCaptionDurasi.AutoSize = True
        Me.lblCaptionDurasi.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCaptionDurasi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblCaptionDurasi.Location = New System.Drawing.Point(18, 38)
        Me.lblCaptionDurasi.Name = "lblCaptionDurasi"
        Me.lblCaptionDurasi.Size = New System.Drawing.Size(74, 15)
        Me.lblCaptionDurasi.TabIndex = 1
        Me.lblCaptionDurasi.Text = "Durasi Sewa"
        '
        'lblDurasiHari
        '
        Me.lblDurasiHari.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblDurasiHari.ForeColor = System.Drawing.Color.White
        Me.lblDurasiHari.Location = New System.Drawing.Point(148, 36)
        Me.lblDurasiHari.Name = "lblDurasiHari"
        Me.lblDurasiHari.Size = New System.Drawing.Size(138, 20)
        Me.lblDurasiHari.TabIndex = 2
        Me.lblDurasiHari.Text = "1 Hari"
        Me.lblDurasiHari.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblCaptionTarif
        '
        Me.lblCaptionTarif.AutoSize = True
        Me.lblCaptionTarif.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCaptionTarif.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblCaptionTarif.Location = New System.Drawing.Point(18, 64)
        Me.lblCaptionTarif.Name = "lblCaptionTarif"
        Me.lblCaptionTarif.Size = New System.Drawing.Size(89, 15)
        Me.lblCaptionTarif.TabIndex = 3
        Me.lblCaptionTarif.Text = "Tarif Unit / Hari"
        '
        'lblTarifHarian
        '
        Me.lblTarifHarian.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTarifHarian.ForeColor = System.Drawing.Color.White
        Me.lblTarifHarian.Location = New System.Drawing.Point(148, 62)
        Me.lblTarifHarian.Name = "lblTarifHarian"
        Me.lblTarifHarian.Size = New System.Drawing.Size(138, 20)
        Me.lblTarifHarian.TabIndex = 4
        Me.lblTarifHarian.Text = "Rp 0"
        Me.lblTarifHarian.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblCaptionSopir
        '
        Me.lblCaptionSopir.AutoSize = True
        Me.lblCaptionSopir.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCaptionSopir.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblCaptionSopir.Location = New System.Drawing.Point(18, 90)
        Me.lblCaptionSopir.Name = "lblCaptionSopir"
        Me.lblCaptionSopir.Size = New System.Drawing.Size(91, 15)
        Me.lblCaptionSopir.TabIndex = 5
        Me.lblCaptionSopir.Text = "Jasa Sopir / Hari"
        '
        'lblTarifSopir
        '
        Me.lblTarifSopir.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTarifSopir.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblTarifSopir.Location = New System.Drawing.Point(148, 88)
        Me.lblTarifSopir.Name = "lblTarifSopir"
        Me.lblTarifSopir.Size = New System.Drawing.Size(138, 20)
        Me.lblTarifSopir.TabIndex = 6
        Me.lblTarifSopir.Text = "Lepas Kunci"
        Me.lblTarifSopir.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblCaptionDiskon
        '
        Me.lblCaptionDiskon.AutoSize = True
        Me.lblCaptionDiskon.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCaptionDiskon.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblCaptionDiskon.Location = New System.Drawing.Point(18, 116)
        Me.lblCaptionDiskon.Name = "lblCaptionDiskon"
        Me.lblCaptionDiskon.Size = New System.Drawing.Size(81, 15)
        Me.lblCaptionDiskon.TabIndex = 7
        Me.lblCaptionDiskon.Text = "Diskon Promo"
        '
        'lblDiskonPromo
        '
        Me.lblDiskonPromo.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblDiskonPromo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblDiskonPromo.Location = New System.Drawing.Point(148, 114)
        Me.lblDiskonPromo.Name = "lblDiskonPromo"
        Me.lblDiskonPromo.Size = New System.Drawing.Size(138, 20)
        Me.lblDiskonPromo.TabIndex = 8
        Me.lblDiskonPromo.Text = "-"
        Me.lblDiskonPromo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnlPemisahRingkasan
        '
        Me.pnlPemisahRingkasan.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlPemisahRingkasan.Location = New System.Drawing.Point(18, 146)
        Me.pnlPemisahRingkasan.Name = "pnlPemisahRingkasan"
        Me.pnlPemisahRingkasan.Size = New System.Drawing.Size(268, 1)
        Me.pnlPemisahRingkasan.TabIndex = 9
        '
        'lblCaptionTotal
        '
        Me.lblCaptionTotal.AutoSize = True
        Me.lblCaptionTotal.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblCaptionTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.lblCaptionTotal.Location = New System.Drawing.Point(18, 160)
        Me.lblCaptionTotal.Name = "lblCaptionTotal"
        Me.lblCaptionTotal.Size = New System.Drawing.Size(76, 17)
        Me.lblCaptionTotal.TabIndex = 10
        Me.lblCaptionTotal.Text = "Total Biaya"
        '
        'lblTotalBiaya
        '
        Me.lblTotalBiaya.Font = New System.Drawing.Font("Segoe UI", 12.5!, System.Drawing.FontStyle.Bold)
        Me.lblTotalBiaya.ForeColor = System.Drawing.Color.White
        Me.lblTotalBiaya.Location = New System.Drawing.Point(124, 156)
        Me.lblTotalBiaya.Name = "lblTotalBiaya"
        Me.lblTotalBiaya.Size = New System.Drawing.Size(162, 26)
        Me.lblTotalBiaya.TabIndex = 11
        Me.lblTotalBiaya.Text = "Rp 0"
        Me.lblTotalBiaya.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblCaptionSisa
        '
        Me.lblCaptionSisa.AutoSize = True
        Me.lblCaptionSisa.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblCaptionSisa.ForeColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.lblCaptionSisa.Location = New System.Drawing.Point(18, 194)
        Me.lblCaptionSisa.Name = "lblCaptionSisa"
        Me.lblCaptionSisa.Size = New System.Drawing.Size(85, 17)
        Me.lblCaptionSisa.TabIndex = 12
        Me.lblCaptionSisa.Text = "Sisa Tagihan"
        '
        'lblSisaTagihan
        '
        Me.lblSisaTagihan.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblSisaTagihan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblSisaTagihan.Location = New System.Drawing.Point(124, 190)
        Me.lblSisaTagihan.Name = "lblSisaTagihan"
        Me.lblSisaTagihan.Size = New System.Drawing.Size(162, 26)
        Me.lblSisaTagihan.TabIndex = 13
        Me.lblSisaTagihan.Text = "Rp 0"
        Me.lblSisaTagihan.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblJumlahDp
        '
        Me.lblJumlahDp.AutoSize = True
        Me.lblJumlahDp.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblJumlahDp.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblJumlahDp.Location = New System.Drawing.Point(454, 320)
        Me.lblJumlahDp.Name = "lblJumlahDp"
        Me.lblJumlahDp.Size = New System.Drawing.Size(173, 17)
        Me.lblJumlahDp.TabIndex = 22
        Me.lblJumlahDp.Text = "Pembayaran Awal / DP (Rp)"
        '
        'txtJumlahDp
        '
        Me.txtJumlahDp.BackColor = System.Drawing.Color.White
        Me.txtJumlahDp.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtJumlahDp.CornerRadius = 8
        Me.txtJumlahDp.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtJumlahDp.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtJumlahDp.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtJumlahDp.Location = New System.Drawing.Point(454, 342)
        Me.txtJumlahDp.Name = "txtJumlahDp"
        Me.txtJumlahDp.Size = New System.Drawing.Size(158, 32)
        Me.txtJumlahDp.TabIndex = 23
        Me.txtJumlahDp.Text = "0"
        '
        'btnDpSetengah
        '
        Me.btnDpSetengah.AutoSize = False
        Me.btnDpSetengah.BackColor = System.Drawing.Color.White
        Me.btnDpSetengah.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnDpSetengah.BorderThickness = 1
        Me.btnDpSetengah.CornerRadius = 8
        Me.btnDpSetengah.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDpSetengah.FlatAppearance.BorderSize = 0
        Me.btnDpSetengah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDpSetengah.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnDpSetengah.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnDpSetengah.Location = New System.Drawing.Point(618, 342)
        Me.btnDpSetengah.Name = "btnDpSetengah"
        Me.btnDpSetengah.Size = New System.Drawing.Size(68, 32)
        Me.btnDpSetengah.TabIndex = 24
        Me.btnDpSetengah.Text = "DP 50%"
        Me.btnDpSetengah.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnDpSetengah.UseVisualStyleBackColor = False
        '
        'btnDpLunas
        '
        Me.btnDpLunas.AutoSize = False
        Me.btnDpLunas.BackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.btnDpLunas.BorderColor = System.Drawing.Color.FromArgb(CType(CType(198, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(206, Byte), Integer))
        Me.btnDpLunas.BorderThickness = 1
        Me.btnDpLunas.CornerRadius = 8
        Me.btnDpLunas.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDpLunas.FlatAppearance.BorderSize = 0
        Me.btnDpLunas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDpLunas.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnDpLunas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.btnDpLunas.Location = New System.Drawing.Point(692, 342)
        Me.btnDpLunas.Name = "btnDpLunas"
        Me.btnDpLunas.Size = New System.Drawing.Size(64, 32)
        Me.btnDpLunas.TabIndex = 25
        Me.btnDpLunas.Text = "Lunas"
        Me.btnDpLunas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnDpLunas.UseVisualStyleBackColor = False
        '
        'lblMetodeBayar
        '
        Me.lblMetodeBayar.AutoSize = True
        Me.lblMetodeBayar.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblMetodeBayar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblMetodeBayar.Location = New System.Drawing.Point(454, 386)
        Me.lblMetodeBayar.Name = "lblMetodeBayar"
        Me.lblMetodeBayar.Size = New System.Drawing.Size(141, 17)
        Me.lblMetodeBayar.TabIndex = 26
        Me.lblMetodeBayar.Text = "Metode Pembayaran *"
        '
        'cboMetodeBayar
        '
        Me.cboMetodeBayar.BackColor = System.Drawing.Color.White
        Me.cboMetodeBayar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.cboMetodeBayar.CornerRadius = 8
        Me.cboMetodeBayar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMetodeBayar.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboMetodeBayar.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cboMetodeBayar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboMetodeBayar.FormattingEnabled = True
        Me.cboMetodeBayar.Items.AddRange(New Object() {"Cash", "Transfer Bank", "QRIS"})
        Me.cboMetodeBayar.Location = New System.Drawing.Point(454, 408)
        Me.cboMetodeBayar.Name = "cboMetodeBayar"
        Me.cboMetodeBayar.Size = New System.Drawing.Size(302, 32)
        Me.cboMetodeBayar.TabIndex = 27
        '
        'lblInfoStatusBayar
        '
        Me.lblInfoStatusBayar.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular)
        Me.lblInfoStatusBayar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblInfoStatusBayar.Location = New System.Drawing.Point(454, 448)
        Me.lblInfoStatusBayar.Name = "lblInfoStatusBayar"
        Me.lblInfoStatusBayar.Size = New System.Drawing.Size(302, 36)
        Me.lblInfoStatusBayar.TabIndex = 28
        Me.lblInfoStatusBayar.Text = "Tanpa DP: seluruh biaya menjadi Sisa Tagihan."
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
        Me.btnSimpan.Location = New System.Drawing.Point(506, 506)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Padding = New System.Windows.Forms.Padding(18, 0, 0, 0)
        Me.btnSimpan.Size = New System.Drawing.Size(136, 40)
        Me.btnSimpan.TabIndex = 26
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
        Me.btnBatal.Location = New System.Drawing.Point(650, 506)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnBatal.Size = New System.Drawing.Size(106, 40)
        Me.btnBatal.TabIndex = 27
        Me.btnBatal.Text = "  Batal"
        Me.btnBatal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBatal.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnBatal.UseVisualStyleBackColor = False
        '
        'errRental
        '
        Me.errRental.ContainerControl = Me
        '
        'FrmRentalDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(780, 564)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.lblInfoStatusBayar)
        Me.Controls.Add(Me.cboMetodeBayar)
        Me.Controls.Add(Me.lblMetodeBayar)
        Me.Controls.Add(Me.btnDpLunas)
        Me.Controls.Add(Me.btnDpSetengah)
        Me.Controls.Add(Me.txtJumlahDp)
        Me.Controls.Add(Me.lblJumlahDp)
        Me.Controls.Add(Me.pnlRingkasanBiaya)
        Me.Controls.Add(Me.pnlPemisahKolom)
        Me.Controls.Add(Me.txtCatatan)
        Me.Controls.Add(Me.lblCatatan)
        Me.Controls.Add(Me.lblStatusPromo)
        Me.Controls.Add(Me.btnTerapkanPromo)
        Me.Controls.Add(Me.txtKodePromo)
        Me.Controls.Add(Me.lblKodePromo)
        Me.Controls.Add(Me.cboSopir)
        Me.Controls.Add(Me.chkPakaiSopir)
        Me.Controls.Add(Me.dtpTanggalSelesai)
        Me.Controls.Add(Me.lblTanggalSelesai)
        Me.Controls.Add(Me.dtpTanggalMulai)
        Me.Controls.Add(Me.lblTanggalMulai)
        Me.Controls.Add(Me.cboKendaraan)
        Me.Controls.Add(Me.lblKendaraan)
        Me.Controls.Add(Me.cboJaminan)
        Me.Controls.Add(Me.lblJaminan)
        Me.Controls.Add(Me.btnTambahPelangganCepat)
        Me.Controls.Add(Me.cboPelanggan)
        Me.Controls.Add(Me.txtCariPelangganSewa)
        Me.Controls.Add(Me.lblPelanggan)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmRentalDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Transaksi Sewa / Reservasi Baru"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlRingkasanBiaya.ResumeLayout(False)
        Me.pnlRingkasanBiaya.PerformLayout()
        CType(Me.errRental, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblKodeSewa As System.Windows.Forms.Label
    Friend WithEvents lblJudulDialog As System.Windows.Forms.Label
    Friend WithEvents lblPelanggan As System.Windows.Forms.Label
    Friend WithEvents txtCariPelangganSewa As Global.RentFlow.ModernTextBox
    Friend WithEvents cboPelanggan As Global.RentFlow.ModernComboBox
    Friend WithEvents btnTambahPelangganCepat As Global.RentFlow.RoundedButton
    Friend WithEvents lblJaminan As System.Windows.Forms.Label
    Friend WithEvents cboJaminan As Global.RentFlow.ModernComboBox
    Friend WithEvents lblKendaraan As System.Windows.Forms.Label
    Friend WithEvents cboKendaraan As Global.RentFlow.ModernComboBox
    Friend WithEvents lblTanggalMulai As System.Windows.Forms.Label
    Friend WithEvents dtpTanggalMulai As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblTanggalSelesai As System.Windows.Forms.Label
    Friend WithEvents dtpTanggalSelesai As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkPakaiSopir As System.Windows.Forms.CheckBox
    Friend WithEvents cboSopir As Global.RentFlow.ModernComboBox
    Friend WithEvents lblKodePromo As System.Windows.Forms.Label
    Friend WithEvents txtKodePromo As Global.RentFlow.ModernTextBox
    Friend WithEvents btnTerapkanPromo As Global.RentFlow.RoundedButton
    Friend WithEvents lblStatusPromo As System.Windows.Forms.Label
    Friend WithEvents lblCatatan As System.Windows.Forms.Label
    Friend WithEvents txtCatatan As Global.RentFlow.ModernTextBox
    Friend WithEvents pnlPemisahKolom As System.Windows.Forms.Panel
    Friend WithEvents pnlRingkasanBiaya As Global.RentFlow.RoundedPanel
    Friend WithEvents lblJudulRingkasan As System.Windows.Forms.Label
    Friend WithEvents lblCaptionDurasi As System.Windows.Forms.Label
    Friend WithEvents lblDurasiHari As System.Windows.Forms.Label
    Friend WithEvents lblCaptionTarif As System.Windows.Forms.Label
    Friend WithEvents lblTarifHarian As System.Windows.Forms.Label
    Friend WithEvents lblCaptionSopir As System.Windows.Forms.Label
    Friend WithEvents lblTarifSopir As System.Windows.Forms.Label
    Friend WithEvents lblCaptionDiskon As System.Windows.Forms.Label
    Friend WithEvents lblDiskonPromo As System.Windows.Forms.Label
    Friend WithEvents pnlPemisahRingkasan As System.Windows.Forms.Panel
    Friend WithEvents lblCaptionTotal As System.Windows.Forms.Label
    Friend WithEvents lblTotalBiaya As System.Windows.Forms.Label
    Friend WithEvents lblCaptionSisa As System.Windows.Forms.Label
    Friend WithEvents lblSisaTagihan As System.Windows.Forms.Label
    Friend WithEvents lblJumlahDp As System.Windows.Forms.Label
    Friend WithEvents txtJumlahDp As Global.RentFlow.ModernTextBox
    Friend WithEvents btnDpSetengah As Global.RentFlow.RoundedButton
    Friend WithEvents btnDpLunas As Global.RentFlow.RoundedButton
    Friend WithEvents lblMetodeBayar As System.Windows.Forms.Label
    Friend WithEvents cboMetodeBayar As Global.RentFlow.ModernComboBox
    Friend WithEvents lblInfoStatusBayar As System.Windows.Forms.Label
    Friend WithEvents btnSimpan As Global.RentFlow.RoundedButton
    Friend WithEvents btnBatal As Global.RentFlow.RoundedButton
    Friend WithEvents errRental As System.Windows.Forms.ErrorProvider

End Class
