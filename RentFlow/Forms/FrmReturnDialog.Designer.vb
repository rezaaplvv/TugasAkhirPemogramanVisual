Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReturnDialog
    Inherits System.Windows.Forms.Form

    Public Sub New()
        MyBase.New()
        InitializeComponent()
    End Sub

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
        Me.pnlInfoSewa = New Global.RentFlow.RoundedPanel()
        Me.lblSisaTagihanAwal = New System.Windows.Forms.Label()
        Me.lblCaptionSisaAwal = New System.Windows.Forms.Label()
        Me.lblDendaPerHari = New System.Windows.Forms.Label()
        Me.lblCaptionDendaHari = New System.Windows.Forms.Label()
        Me.lblRencanaKembali = New System.Windows.Forms.Label()
        Me.lblCaptionRencana = New System.Windows.Forms.Label()
        Me.lblInfoKendaraan = New System.Windows.Forms.Label()
        Me.lblCaptionKendaraan = New System.Windows.Forms.Label()
        Me.lblInfoPelanggan = New System.Windows.Forms.Label()
        Me.lblCaptionPelanggan = New System.Windows.Forms.Label()
        Me.lblTanggalAktual = New System.Windows.Forms.Label()
        Me.dtpTanggalKembaliAktual = New System.Windows.Forms.DateTimePicker()
        Me.lblBiayaKerusakan = New System.Windows.Forms.Label()
        Me.txtBiayaKerusakan = New Global.RentFlow.ModernTextBox()
        Me.lblKondisiKendaraan = New System.Windows.Forms.Label()
        Me.txtKondisiKendaraan = New Global.RentFlow.ModernTextBox()
        Me.lblMetodeBayar = New System.Windows.Forms.Label()
        Me.cboMetodeBayar = New Global.RentFlow.ModernComboBox()
        Me.lblCatatan = New System.Windows.Forms.Label()
        Me.txtCatatan = New Global.RentFlow.ModernTextBox()
        Me.pnlRingkasanAkhir = New Global.RentFlow.RoundedPanel()
        Me.lblTotalPelunasan = New System.Windows.Forms.Label()
        Me.lblCaptionTotalPelunasan = New System.Windows.Forms.Label()
        Me.lblTotalDenda = New System.Windows.Forms.Label()
        Me.lblCaptionTotalDenda = New System.Windows.Forms.Label()
        Me.lblJumlahHariTelat = New System.Windows.Forms.Label()
        Me.lblCaptionHariTelat = New System.Windows.Forms.Label()
        Me.btnProsesKembali = New Global.RentFlow.RoundedButton()
        Me.btnBatal = New Global.RentFlow.RoundedButton()
        Me.errReturn = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlHeader.SuspendLayout()
        Me.pnlInfoSewa.SuspendLayout()
        Me.pnlRingkasanAkhir.SuspendLayout()
        CType(Me.errReturn, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.pnlHeader.Size = New System.Drawing.Size(560, 56)
        Me.pnlHeader.TabIndex = 0
        '
        'lblKodeSewa
        '
        Me.lblKodeSewa.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblKodeSewa.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblKodeSewa.ForeColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblKodeSewa.Location = New System.Drawing.Point(344, 16)
        Me.lblKodeSewa.Name = "lblKodeSewa"
        Me.lblKodeSewa.Size = New System.Drawing.Size(192, 24)
        Me.lblKodeSewa.TabIndex = 1
        Me.lblKodeSewa.Text = "RNT-202611-001"
        Me.lblKodeSewa.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblJudulDialog
        '
        Me.lblJudulDialog.AutoSize = True
        Me.lblJudulDialog.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulDialog.ForeColor = System.Drawing.Color.White
        Me.lblJudulDialog.Location = New System.Drawing.Point(22, 15)
        Me.lblJudulDialog.Name = "lblJudulDialog"
        Me.lblJudulDialog.Size = New System.Drawing.Size(277, 25)
        Me.lblJudulDialog.TabIndex = 0
        Me.lblJudulDialog.Text = "Pengembalian Unit & Pelunasan"
        Me.lblJudulDialog.UseMnemonic = False
        '
        'pnlInfoSewa
        '
        Me.pnlInfoSewa.AccentLeftWidth = 0
        Me.pnlInfoSewa.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.pnlInfoSewa.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlInfoSewa.BorderThickness = 1
        Me.pnlInfoSewa.Controls.Add(Me.lblSisaTagihanAwal)
        Me.pnlInfoSewa.Controls.Add(Me.lblCaptionSisaAwal)
        Me.pnlInfoSewa.Controls.Add(Me.lblDendaPerHari)
        Me.pnlInfoSewa.Controls.Add(Me.lblCaptionDendaHari)
        Me.pnlInfoSewa.Controls.Add(Me.lblRencanaKembali)
        Me.pnlInfoSewa.Controls.Add(Me.lblCaptionRencana)
        Me.pnlInfoSewa.Controls.Add(Me.lblInfoKendaraan)
        Me.pnlInfoSewa.Controls.Add(Me.lblCaptionKendaraan)
        Me.pnlInfoSewa.Controls.Add(Me.lblInfoPelanggan)
        Me.pnlInfoSewa.Controls.Add(Me.lblCaptionPelanggan)
        Me.pnlInfoSewa.CornerRadius = 10
        Me.pnlInfoSewa.Location = New System.Drawing.Point(24, 72)
        Me.pnlInfoSewa.Name = "pnlInfoSewa"
        Me.pnlInfoSewa.Size = New System.Drawing.Size(512, 118)
        Me.pnlInfoSewa.TabIndex = 1
        '
        'lblCaptionPelanggan
        '
        Me.lblCaptionPelanggan.AutoSize = True
        Me.lblCaptionPelanggan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCaptionPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblCaptionPelanggan.Location = New System.Drawing.Point(14, 12)
        Me.lblCaptionPelanggan.Name = "lblCaptionPelanggan"
        Me.lblCaptionPelanggan.Size = New System.Drawing.Size(67, 15)
        Me.lblCaptionPelanggan.TabIndex = 0
        Me.lblCaptionPelanggan.Text = "Pelanggan:"
        '
        'lblInfoPelanggan
        '
        Me.lblInfoPelanggan.AutoSize = True
        Me.lblInfoPelanggan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblInfoPelanggan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblInfoPelanggan.Location = New System.Drawing.Point(108, 11)
        Me.lblInfoPelanggan.Name = "lblInfoPelanggan"
        Me.lblInfoPelanggan.Size = New System.Drawing.Size(14, 17)
        Me.lblInfoPelanggan.TabIndex = 1
        Me.lblInfoPelanggan.Text = "-"
        '
        'lblCaptionKendaraan
        '
        Me.lblCaptionKendaraan.AutoSize = True
        Me.lblCaptionKendaraan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCaptionKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblCaptionKendaraan.Location = New System.Drawing.Point(14, 38)
        Me.lblCaptionKendaraan.Name = "lblCaptionKendaraan"
        Me.lblCaptionKendaraan.Size = New System.Drawing.Size(68, 15)
        Me.lblCaptionKendaraan.TabIndex = 2
        Me.lblCaptionKendaraan.Text = "Kendaraan:"
        '
        'lblInfoKendaraan
        '
        Me.lblInfoKendaraan.AutoSize = True
        Me.lblInfoKendaraan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblInfoKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblInfoKendaraan.Location = New System.Drawing.Point(108, 37)
        Me.lblInfoKendaraan.Name = "lblInfoKendaraan"
        Me.lblInfoKendaraan.Size = New System.Drawing.Size(14, 17)
        Me.lblInfoKendaraan.TabIndex = 3
        Me.lblInfoKendaraan.Text = "-"
        '
        'lblCaptionRencana
        '
        Me.lblCaptionRencana.AutoSize = True
        Me.lblCaptionRencana.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCaptionRencana.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblCaptionRencana.Location = New System.Drawing.Point(14, 64)
        Me.lblCaptionRencana.Name = "lblCaptionRencana"
        Me.lblCaptionRencana.Size = New System.Drawing.Size(92, 15)
        Me.lblCaptionRencana.TabIndex = 4
        Me.lblCaptionRencana.Text = "Jadwal Kembali:"
        '
        'lblRencanaKembali
        '
        Me.lblRencanaKembali.AutoSize = True
        Me.lblRencanaKembali.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblRencanaKembali.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblRencanaKembali.Location = New System.Drawing.Point(108, 63)
        Me.lblRencanaKembali.Name = "lblRencanaKembali"
        Me.lblRencanaKembali.Size = New System.Drawing.Size(14, 17)
        Me.lblRencanaKembali.TabIndex = 5
        Me.lblRencanaKembali.Text = "-"
        '
        'lblCaptionDendaHari
        '
        Me.lblCaptionDendaHari.AutoSize = True
        Me.lblCaptionDendaHari.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCaptionDendaHari.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblCaptionDendaHari.Location = New System.Drawing.Point(254, 64)
        Me.lblCaptionDendaHari.Name = "lblCaptionDendaHari"
        Me.lblCaptionDendaHari.Size = New System.Drawing.Size(80, 15)
        Me.lblCaptionDendaHari.TabIndex = 6
        Me.lblCaptionDendaHari.Text = "Denda / Hari:"
        '
        'lblDendaPerHari
        '
        Me.lblDendaPerHari.AutoSize = True
        Me.lblDendaPerHari.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblDendaPerHari.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.lblDendaPerHari.Location = New System.Drawing.Point(350, 63)
        Me.lblDendaPerHari.Name = "lblDendaPerHari"
        Me.lblDendaPerHari.Size = New System.Drawing.Size(35, 17)
        Me.lblDendaPerHari.TabIndex = 7
        Me.lblDendaPerHari.Text = "Rp 0"
        '
        'lblCaptionSisaAwal
        '
        Me.lblCaptionSisaAwal.AutoSize = True
        Me.lblCaptionSisaAwal.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCaptionSisaAwal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblCaptionSisaAwal.Location = New System.Drawing.Point(14, 90)
        Me.lblCaptionSisaAwal.Name = "lblCaptionSisaAwal"
        Me.lblCaptionSisaAwal.Size = New System.Drawing.Size(79, 15)
        Me.lblCaptionSisaAwal.TabIndex = 8
        Me.lblCaptionSisaAwal.Text = "Sisa Tagihan:"
        '
        'lblSisaTagihanAwal
        '
        Me.lblSisaTagihanAwal.AutoSize = True
        Me.lblSisaTagihanAwal.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSisaTagihanAwal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(6, Byte), Integer))
        Me.lblSisaTagihanAwal.Location = New System.Drawing.Point(108, 89)
        Me.lblSisaTagihanAwal.Name = "lblSisaTagihanAwal"
        Me.lblSisaTagihanAwal.Size = New System.Drawing.Size(35, 17)
        Me.lblSisaTagihanAwal.TabIndex = 9
        Me.lblSisaTagihanAwal.Text = "Rp 0"
        '
        'lblTanggalAktual
        '
        Me.lblTanggalAktual.AutoSize = True
        Me.lblTanggalAktual.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTanggalAktual.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblTanggalAktual.Location = New System.Drawing.Point(24, 204)
        Me.lblTanggalAktual.Name = "lblTanggalAktual"
        Me.lblTanggalAktual.Size = New System.Drawing.Size(164, 17)
        Me.lblTanggalAktual.TabIndex = 2
        Me.lblTanggalAktual.Text = "Tanggal Kembali Aktual *"
        '
        'dtpTanggalKembaliAktual
        '
        Me.dtpTanggalKembaliAktual.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpTanggalKembaliAktual.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTanggalKembaliAktual.Location = New System.Drawing.Point(24, 229)
        Me.dtpTanggalKembaliAktual.Name = "dtpTanggalKembaliAktual"
        Me.dtpTanggalKembaliAktual.Size = New System.Drawing.Size(244, 25)
        Me.dtpTanggalKembaliAktual.TabIndex = 3
        '
        'lblBiayaKerusakan
        '
        Me.lblBiayaKerusakan.AutoSize = True
        Me.lblBiayaKerusakan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblBiayaKerusakan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblBiayaKerusakan.Location = New System.Drawing.Point(292, 204)
        Me.lblBiayaKerusakan.Name = "lblBiayaKerusakan"
        Me.lblBiayaKerusakan.Size = New System.Drawing.Size(201, 17)
        Me.lblBiayaKerusakan.TabIndex = 4
        Me.lblBiayaKerusakan.Text = "Biaya Kerusakan / Tambahan (Rp)"
        '
        'txtBiayaKerusakan
        '
        Me.txtBiayaKerusakan.BackColor = System.Drawing.Color.White
        Me.txtBiayaKerusakan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtBiayaKerusakan.CornerRadius = 8
        Me.txtBiayaKerusakan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtBiayaKerusakan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtBiayaKerusakan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtBiayaKerusakan.Location = New System.Drawing.Point(292, 226)
        Me.txtBiayaKerusakan.Name = "txtBiayaKerusakan"
        Me.txtBiayaKerusakan.Size = New System.Drawing.Size(244, 32)
        Me.txtBiayaKerusakan.TabIndex = 5
        Me.txtBiayaKerusakan.Text = "0"
        '
        'lblKondisiKendaraan
        '
        Me.lblKondisiKendaraan.AutoSize = True
        Me.lblKondisiKendaraan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblKondisiKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblKondisiKendaraan.Location = New System.Drawing.Point(24, 264)
        Me.lblKondisiKendaraan.Name = "lblKondisiKendaraan"
        Me.lblKondisiKendaraan.Size = New System.Drawing.Size(173, 17)
        Me.lblKondisiKendaraan.TabIndex = 6
        Me.lblKondisiKendaraan.Text = "Kondisi Kendaraan Saat Ini *"
        '
        'txtKondisiKendaraan
        '
        Me.txtKondisiKendaraan.BackColor = System.Drawing.Color.White
        Me.txtKondisiKendaraan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtKondisiKendaraan.CornerRadius = 8
        Me.txtKondisiKendaraan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtKondisiKendaraan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtKondisiKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtKondisiKendaraan.Location = New System.Drawing.Point(24, 286)
        Me.txtKondisiKendaraan.Name = "txtKondisiKendaraan"
        Me.txtKondisiKendaraan.Size = New System.Drawing.Size(244, 32)
        Me.txtKondisiKendaraan.TabIndex = 7
        Me.txtKondisiKendaraan.Text = "Baik / Normal"
        '
        'lblMetodeBayar
        '
        Me.lblMetodeBayar.AutoSize = True
        Me.lblMetodeBayar.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblMetodeBayar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblMetodeBayar.Location = New System.Drawing.Point(292, 264)
        Me.lblMetodeBayar.Name = "lblMetodeBayar"
        Me.lblMetodeBayar.Size = New System.Drawing.Size(188, 17)
        Me.lblMetodeBayar.TabIndex = 8
        Me.lblMetodeBayar.Text = "Metode Pembayaran Pelunasan *"
        '
        'cboMetodeBayar
        '
        Me.cboMetodeBayar.BackColor = System.Drawing.Color.White
        Me.cboMetodeBayar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.cboMetodeBayar.CornerRadius = 8
        Me.cboMetodeBayar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMetodeBayar.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboMetodeBayar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboMetodeBayar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboMetodeBayar.FormattingEnabled = True
        Me.cboMetodeBayar.Items.AddRange(New Object() {"Cash", "Transfer Bank", "QRIS"})
        Me.cboMetodeBayar.Location = New System.Drawing.Point(292, 286)
        Me.cboMetodeBayar.Name = "cboMetodeBayar"
        Me.cboMetodeBayar.Size = New System.Drawing.Size(244, 32)
        Me.cboMetodeBayar.TabIndex = 9
        '
        'lblCatatan
        '
        Me.lblCatatan.AutoSize = True
        Me.lblCatatan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblCatatan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblCatatan.Location = New System.Drawing.Point(24, 324)
        Me.lblCatatan.Name = "lblCatatan"
        Me.lblCatatan.Size = New System.Drawing.Size(144, 17)
        Me.lblCatatan.TabIndex = 10
        Me.lblCatatan.Text = "Catatan Pengembalian"
        '
        'txtCatatan
        '
        Me.txtCatatan.BackColor = System.Drawing.Color.White
        Me.txtCatatan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtCatatan.CornerRadius = 8
        Me.txtCatatan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtCatatan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtCatatan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtCatatan.Location = New System.Drawing.Point(24, 346)
        Me.txtCatatan.Multiline = True
        Me.txtCatatan.Name = "txtCatatan"
        Me.txtCatatan.Size = New System.Drawing.Size(512, 48)
        Me.txtCatatan.TabIndex = 11
        '
        'pnlRingkasanAkhir
        '
        Me.pnlRingkasanAkhir.AccentLeftColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.pnlRingkasanAkhir.AccentLeftWidth = 4
        Me.pnlRingkasanAkhir.BackColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.pnlRingkasanAkhir.BorderColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(172, Byte), Integer))
        Me.pnlRingkasanAkhir.BorderThickness = 1
        Me.pnlRingkasanAkhir.Controls.Add(Me.lblTotalPelunasan)
        Me.pnlRingkasanAkhir.Controls.Add(Me.lblCaptionTotalPelunasan)
        Me.pnlRingkasanAkhir.Controls.Add(Me.lblTotalDenda)
        Me.pnlRingkasanAkhir.Controls.Add(Me.lblCaptionTotalDenda)
        Me.pnlRingkasanAkhir.Controls.Add(Me.lblJumlahHariTelat)
        Me.pnlRingkasanAkhir.Controls.Add(Me.lblCaptionHariTelat)
        Me.pnlRingkasanAkhir.CornerRadius = 10
        Me.pnlRingkasanAkhir.Location = New System.Drawing.Point(24, 408)
        Me.pnlRingkasanAkhir.Name = "pnlRingkasanAkhir"
        Me.pnlRingkasanAkhir.Size = New System.Drawing.Size(512, 92)
        Me.pnlRingkasanAkhir.TabIndex = 12
        '
        'lblCaptionHariTelat
        '
        Me.lblCaptionHariTelat.AutoSize = True
        Me.lblCaptionHariTelat.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCaptionHariTelat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblCaptionHariTelat.Location = New System.Drawing.Point(16, 14)
        Me.lblCaptionHariTelat.Name = "lblCaptionHariTelat"
        Me.lblCaptionHariTelat.Size = New System.Drawing.Size(92, 15)
        Me.lblCaptionHariTelat.TabIndex = 0
        Me.lblCaptionHariTelat.Text = "Keterlambatan:"
        '
        'lblJumlahHariTelat
        '
        Me.lblJumlahHariTelat.AutoSize = True
        Me.lblJumlahHariTelat.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJumlahHariTelat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblJumlahHariTelat.Location = New System.Drawing.Point(124, 12)
        Me.lblJumlahHariTelat.Name = "lblJumlahHariTelat"
        Me.lblJumlahHariTelat.Size = New System.Drawing.Size(45, 19)
        Me.lblJumlahHariTelat.TabIndex = 1
        Me.lblJumlahHariTelat.Text = "0 Hari"
        '
        'lblCaptionTotalDenda
        '
        Me.lblCaptionTotalDenda.AutoSize = True
        Me.lblCaptionTotalDenda.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCaptionTotalDenda.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblCaptionTotalDenda.Location = New System.Drawing.Point(16, 50)
        Me.lblCaptionTotalDenda.Name = "lblCaptionTotalDenda"
        Me.lblCaptionTotalDenda.Size = New System.Drawing.Size(76, 15)
        Me.lblCaptionTotalDenda.TabIndex = 2
        Me.lblCaptionTotalDenda.Text = "Total Denda:"
        '
        'lblTotalDenda
        '
        Me.lblTotalDenda.AutoSize = True
        Me.lblTotalDenda.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalDenda.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.lblTotalDenda.Location = New System.Drawing.Point(124, 48)
        Me.lblTotalDenda.Name = "lblTotalDenda"
        Me.lblTotalDenda.Size = New System.Drawing.Size(37, 19)
        Me.lblTotalDenda.TabIndex = 3
        Me.lblTotalDenda.Text = "Rp 0"
        '
        'lblCaptionTotalPelunasan
        '
        Me.lblCaptionTotalPelunasan.AutoSize = True
        Me.lblCaptionTotalPelunasan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblCaptionTotalPelunasan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblCaptionTotalPelunasan.Location = New System.Drawing.Point(254, 14)
        Me.lblCaptionTotalPelunasan.Name = "lblCaptionTotalPelunasan"
        Me.lblCaptionTotalPelunasan.Size = New System.Drawing.Size(173, 17)
        Me.lblCaptionTotalPelunasan.TabIndex = 4
        Me.lblCaptionTotalPelunasan.Text = "Total Pelunasan Saat Ini:"
        '
        'lblTotalPelunasan
        '
        Me.lblTotalPelunasan.AutoSize = True
        Me.lblTotalPelunasan.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalPelunasan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.lblTotalPelunasan.Location = New System.Drawing.Point(254, 42)
        Me.lblTotalPelunasan.Name = "lblTotalPelunasan"
        Me.lblTotalPelunasan.Size = New System.Drawing.Size(58, 25)
        Me.lblTotalPelunasan.TabIndex = 5
        Me.lblTotalPelunasan.Text = "Rp 0"
        '
        'btnProsesKembali
        '
        Me.btnProsesKembali.AutoSize = False
        Me.btnProsesKembali.BackColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnProsesKembali.BorderColor = System.Drawing.Color.Transparent
        Me.btnProsesKembali.BorderThickness = 0
        Me.btnProsesKembali.CornerRadius = 8
        Me.btnProsesKembali.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnProsesKembali.FlatAppearance.BorderSize = 0
        Me.btnProsesKembali.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnProsesKembali.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnProsesKembali.ForeColor = System.Drawing.Color.White
        Me.btnProsesKembali.IconChar = FontAwesome.Sharp.IconChar.CircleCheck
        Me.btnProsesKembali.IconColor = System.Drawing.Color.White
        Me.btnProsesKembali.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnProsesKembali.IconSize = 18
        Me.btnProsesKembali.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnProsesKembali.Location = New System.Drawing.Point(206, 516)
        Me.btnProsesKembali.Name = "btnProsesKembali"
        Me.btnProsesKembali.Padding = New System.Windows.Forms.Padding(12, 0, 6, 0)
        Me.btnProsesKembali.Size = New System.Drawing.Size(216, 40)
        Me.btnProsesKembali.TabIndex = 13
        Me.btnProsesKembali.Text = " Proses Pengembalian"
        Me.btnProsesKembali.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnProsesKembali.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnProsesKembali.UseVisualStyleBackColor = False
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
        Me.btnBatal.Location = New System.Drawing.Point(430, 516)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnBatal.Size = New System.Drawing.Size(106, 40)
        Me.btnBatal.TabIndex = 14
        Me.btnBatal.Text = "  Batal"
        Me.btnBatal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBatal.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnBatal.UseVisualStyleBackColor = False
        '
        'errReturn
        '
        Me.errReturn.ContainerControl = Me
        '
        'FrmReturnDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(560, 574)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnProsesKembali)
        Me.Controls.Add(Me.pnlRingkasanAkhir)
        Me.Controls.Add(Me.txtCatatan)
        Me.Controls.Add(Me.lblCatatan)
        Me.Controls.Add(Me.cboMetodeBayar)
        Me.Controls.Add(Me.lblMetodeBayar)
        Me.Controls.Add(Me.txtKondisiKendaraan)
        Me.Controls.Add(Me.lblKondisiKendaraan)
        Me.Controls.Add(Me.txtBiayaKerusakan)
        Me.Controls.Add(Me.lblBiayaKerusakan)
        Me.Controls.Add(Me.dtpTanggalKembaliAktual)
        Me.Controls.Add(Me.lblTanggalAktual)
        Me.Controls.Add(Me.pnlInfoSewa)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmReturnDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Pengembalian Unit & Pelunasan"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlInfoSewa.ResumeLayout(False)
        Me.pnlInfoSewa.PerformLayout()
        Me.pnlRingkasanAkhir.ResumeLayout(False)
        Me.pnlRingkasanAkhir.PerformLayout()
        CType(Me.errReturn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblKodeSewa As System.Windows.Forms.Label
    Friend WithEvents lblJudulDialog As System.Windows.Forms.Label
    Friend WithEvents pnlInfoSewa As Global.RentFlow.RoundedPanel
    Friend WithEvents lblCaptionPelanggan As System.Windows.Forms.Label
    Friend WithEvents lblInfoPelanggan As System.Windows.Forms.Label
    Friend WithEvents lblCaptionKendaraan As System.Windows.Forms.Label
    Friend WithEvents lblInfoKendaraan As System.Windows.Forms.Label
    Friend WithEvents lblCaptionRencana As System.Windows.Forms.Label
    Friend WithEvents lblRencanaKembali As System.Windows.Forms.Label
    Friend WithEvents lblCaptionDendaHari As System.Windows.Forms.Label
    Friend WithEvents lblDendaPerHari As System.Windows.Forms.Label
    Friend WithEvents lblCaptionSisaAwal As System.Windows.Forms.Label
    Friend WithEvents lblSisaTagihanAwal As System.Windows.Forms.Label
    Friend WithEvents lblTanggalAktual As System.Windows.Forms.Label
    Friend WithEvents dtpTanggalKembaliAktual As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblBiayaKerusakan As System.Windows.Forms.Label
    Friend WithEvents txtBiayaKerusakan As Global.RentFlow.ModernTextBox
    Friend WithEvents lblKondisiKendaraan As System.Windows.Forms.Label
    Friend WithEvents txtKondisiKendaraan As Global.RentFlow.ModernTextBox
    Friend WithEvents lblMetodeBayar As System.Windows.Forms.Label
    Friend WithEvents cboMetodeBayar As Global.RentFlow.ModernComboBox
    Friend WithEvents lblCatatan As System.Windows.Forms.Label
    Friend WithEvents txtCatatan As Global.RentFlow.ModernTextBox
    Friend WithEvents pnlRingkasanAkhir As Global.RentFlow.RoundedPanel
    Friend WithEvents lblCaptionHariTelat As System.Windows.Forms.Label
    Friend WithEvents lblJumlahHariTelat As System.Windows.Forms.Label
    Friend WithEvents lblCaptionTotalDenda As System.Windows.Forms.Label
    Friend WithEvents lblTotalDenda As System.Windows.Forms.Label
    Friend WithEvents lblCaptionTotalPelunasan As System.Windows.Forms.Label
    Friend WithEvents lblTotalPelunasan As System.Windows.Forms.Label
    Friend WithEvents btnProsesKembali As Global.RentFlow.RoundedButton
    Friend WithEvents btnBatal As Global.RentFlow.RoundedButton
    Friend WithEvents errReturn As System.Windows.Forms.ErrorProvider

End Class
