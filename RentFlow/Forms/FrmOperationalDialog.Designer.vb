Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmOperationalDialog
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
        Me.lblKategori = New System.Windows.Forms.Label()
        Me.cboKategori = New Global.RentFlow.ModernComboBox()
        Me.lblTanggal = New System.Windows.Forms.Label()
        Me.dtpTanggal = New System.Windows.Forms.DateTimePicker()
        Me.lblKendaraan = New System.Windows.Forms.Label()
        Me.cboKendaraan = New Global.RentFlow.ModernComboBox()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.txtJudul = New Global.RentFlow.ModernTextBox()
        Me.lblVendor = New System.Windows.Forms.Label()
        Me.txtVendor = New Global.RentFlow.ModernTextBox()
        Me.lblNominal = New System.Windows.Forms.Label()
        Me.txtNominal = New Global.RentFlow.ModernTextBox()
        Me.lblStatusServis = New System.Windows.Forms.Label()
        Me.cboStatusServis = New Global.RentFlow.ModernComboBox()
        Me.lblCatatan = New System.Windows.Forms.Label()
        Me.txtCatatan = New Global.RentFlow.ModernTextBox()
        Me.btnSimpan = New Global.RentFlow.RoundedButton()
        Me.btnBatal = New Global.RentFlow.RoundedButton()
        Me.errOperational = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlHeader.SuspendLayout()
        CType(Me.errOperational, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblJudulDialog)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(520, 56)
        Me.pnlHeader.TabIndex = 0
        '
        'lblJudulDialog
        '
        Me.lblJudulDialog.AutoSize = True
        Me.lblJudulDialog.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulDialog.ForeColor = System.Drawing.Color.White
        Me.lblJudulDialog.Location = New System.Drawing.Point(22, 15)
        Me.lblJudulDialog.Name = "lblJudulDialog"
        Me.lblJudulDialog.Size = New System.Drawing.Size(305, 25)
        Me.lblJudulDialog.TabIndex = 0
        Me.lblJudulDialog.Text = "Catat Biaya Operasional & Servis"
        Me.lblJudulDialog.UseMnemonic = False
        '
        'lblKategori
        '
        Me.lblKategori.AutoSize = True
        Me.lblKategori.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblKategori.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblKategori.Location = New System.Drawing.Point(24, 72)
        Me.lblKategori.Name = "lblKategori"
        Me.lblKategori.Size = New System.Drawing.Size(141, 17)
        Me.lblKategori.TabIndex = 1
        Me.lblKategori.Text = "Kategori Pengeluaran *"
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
        Me.cboKategori.Items.AddRange(New Object() {"Servis Kendaraan", "Operasional Kantor"})
        Me.cboKategori.Location = New System.Drawing.Point(24, 94)
        Me.cboKategori.Name = "cboKategori"
        Me.cboKategori.Size = New System.Drawing.Size(224, 32)
        Me.cboKategori.TabIndex = 2
        '
        'lblTanggal
        '
        Me.lblTanggal.AutoSize = True
        Me.lblTanggal.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTanggal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblTanggal.Location = New System.Drawing.Point(272, 72)
        Me.lblTanggal.Name = "lblTanggal"
        Me.lblTanggal.Size = New System.Drawing.Size(134, 17)
        Me.lblTanggal.TabIndex = 3
        Me.lblTanggal.Text = "Tanggal Pencatatan *"
        '
        'dtpTanggal
        '
        Me.dtpTanggal.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpTanggal.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTanggal.Location = New System.Drawing.Point(272, 94)
        Me.dtpTanggal.Name = "dtpTanggal"
        Me.dtpTanggal.Size = New System.Drawing.Size(224, 25)
        Me.dtpTanggal.TabIndex = 4
        '
        'lblKendaraan
        '
        Me.lblKendaraan.AutoSize = True
        Me.lblKendaraan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblKendaraan.Location = New System.Drawing.Point(24, 132)
        Me.lblKendaraan.Name = "lblKendaraan"
        Me.lblKendaraan.Size = New System.Drawing.Size(188, 17)
        Me.lblKendaraan.TabIndex = 5
        Me.lblKendaraan.Text = "Unit Kendaraan (Khusus Servis)"
        '
        'cboKendaraan
        '
        Me.cboKendaraan.BackColor = System.Drawing.Color.White
        Me.cboKendaraan.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.cboKendaraan.CornerRadius = 8
        Me.cboKendaraan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboKendaraan.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboKendaraan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboKendaraan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboKendaraan.FormattingEnabled = True
        Me.cboKendaraan.Location = New System.Drawing.Point(24, 154)
        Me.cboKendaraan.Name = "cboKendaraan"
        Me.cboKendaraan.Size = New System.Drawing.Size(472, 32)
        Me.cboKendaraan.TabIndex = 6
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblJudul.Location = New System.Drawing.Point(24, 192)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(188, 17)
        Me.lblJudul.TabIndex = 7
        Me.lblJudul.Text = "Judul / Keterangan Pekerjaan *"
        '
        'txtJudul
        '
        Me.txtJudul.BackColor = System.Drawing.Color.White
        Me.txtJudul.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtJudul.CornerRadius = 8
        Me.txtJudul.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtJudul.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtJudul.Location = New System.Drawing.Point(24, 214)
        Me.txtJudul.MaxLength = 120
        Me.txtJudul.Name = "txtJudul"
        Me.txtJudul.PlaceholderText = "Contoh: Ganti Oli & Tune Up / Bayar Listrik Kantor"
        Me.txtJudul.Size = New System.Drawing.Size(472, 32)
        Me.txtJudul.TabIndex = 8
        '
        'lblVendor
        '
        Me.lblVendor.AutoSize = True
        Me.lblVendor.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblVendor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblVendor.Location = New System.Drawing.Point(24, 252)
        Me.lblVendor.Name = "lblVendor"
        Me.lblVendor.Size = New System.Drawing.Size(164, 17)
        Me.lblVendor.TabIndex = 9
        Me.lblVendor.Text = "Nama Bengkel / Vendor *"
        '
        'txtVendor
        '
        Me.txtVendor.BackColor = System.Drawing.Color.White
        Me.txtVendor.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtVendor.CornerRadius = 8
        Me.txtVendor.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtVendor.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtVendor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtVendor.Location = New System.Drawing.Point(24, 274)
        Me.txtVendor.MaxLength = 100
        Me.txtVendor.Name = "txtVendor"
        Me.txtVendor.Size = New System.Drawing.Size(472, 32)
        Me.txtVendor.TabIndex = 10
        '
        'lblNominal
        '
        Me.lblNominal.AutoSize = True
        Me.lblNominal.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNominal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblNominal.Location = New System.Drawing.Point(24, 312)
        Me.lblNominal.Name = "lblNominal"
        Me.lblNominal.Size = New System.Drawing.Size(134, 17)
        Me.lblNominal.TabIndex = 11
        Me.lblNominal.Text = "Nominal Biaya (Rp) *"
        '
        'txtNominal
        '
        Me.txtNominal.BackColor = System.Drawing.Color.White
        Me.txtNominal.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtNominal.CornerRadius = 8
        Me.txtNominal.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtNominal.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNominal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtNominal.Location = New System.Drawing.Point(24, 334)
        Me.txtNominal.Name = "txtNominal"
        Me.txtNominal.Size = New System.Drawing.Size(224, 32)
        Me.txtNominal.TabIndex = 12
        '
        'lblStatusServis
        '
        Me.lblStatusServis.AutoSize = True
        Me.lblStatusServis.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblStatusServis.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblStatusServis.Location = New System.Drawing.Point(272, 312)
        Me.lblStatusServis.Name = "lblStatusServis"
        Me.lblStatusServis.Size = New System.Drawing.Size(141, 17)
        Me.lblStatusServis.TabIndex = 13
        Me.lblStatusServis.Text = "Status Pengerjaan *"
        '
        'cboStatusServis
        '
        Me.cboStatusServis.BackColor = System.Drawing.Color.White
        Me.cboStatusServis.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.cboStatusServis.CornerRadius = 8
        Me.cboStatusServis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStatusServis.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboStatusServis.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboStatusServis.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboStatusServis.FormattingEnabled = True
        Me.cboStatusServis.Items.AddRange(New Object() {"Dalam Proses", "Selesai"})
        Me.cboStatusServis.Location = New System.Drawing.Point(272, 334)
        Me.cboStatusServis.Name = "cboStatusServis"
        Me.cboStatusServis.Size = New System.Drawing.Size(224, 32)
        Me.cboStatusServis.TabIndex = 14
        '
        'lblCatatan
        '
        Me.lblCatatan.AutoSize = True
        Me.lblCatatan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblCatatan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblCatatan.Location = New System.Drawing.Point(24, 372)
        Me.lblCatatan.Name = "lblCatatan"
        Me.lblCatatan.Size = New System.Drawing.Size(121, 17)
        Me.lblCatatan.TabIndex = 15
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
        Me.txtCatatan.Location = New System.Drawing.Point(24, 394)
        Me.txtCatatan.Multiline = True
        Me.txtCatatan.Name = "txtCatatan"
        Me.txtCatatan.Size = New System.Drawing.Size(472, 56)
        Me.txtCatatan.TabIndex = 16
        '
        'btnSimpan
        '
        Me.btnSimpan.AutoSize = False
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
        Me.btnSimpan.Location = New System.Drawing.Point(254, 470)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Padding = New System.Windows.Forms.Padding(14, 0, 4, 0)
        Me.btnSimpan.Size = New System.Drawing.Size(128, 38)
        Me.btnSimpan.TabIndex = 17
        Me.btnSimpan.Text = " Simpan"
        Me.btnSimpan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnSimpan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnSimpan.UseVisualStyleBackColor = False
        '
        'btnBatal
        '
        Me.btnBatal.AutoSize = False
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
        Me.btnBatal.Location = New System.Drawing.Point(390, 470)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Padding = New System.Windows.Forms.Padding(14, 0, 4, 0)
        Me.btnBatal.Size = New System.Drawing.Size(106, 38)
        Me.btnBatal.TabIndex = 18
        Me.btnBatal.Text = " Batal"
        Me.btnBatal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnBatal.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnBatal.UseVisualStyleBackColor = False
        '
        'errOperational
        '
        Me.errOperational.ContainerControl = Me
        '
        'FrmOperationalDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(520, 526)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.txtCatatan)
        Me.Controls.Add(Me.lblCatatan)
        Me.Controls.Add(Me.cboStatusServis)
        Me.Controls.Add(Me.lblStatusServis)
        Me.Controls.Add(Me.txtNominal)
        Me.Controls.Add(Me.lblNominal)
        Me.Controls.Add(Me.txtVendor)
        Me.Controls.Add(Me.lblVendor)
        Me.Controls.Add(Me.txtJudul)
        Me.Controls.Add(Me.lblJudul)
        Me.Controls.Add(Me.cboKendaraan)
        Me.Controls.Add(Me.lblKendaraan)
        Me.Controls.Add(Me.dtpTanggal)
        Me.Controls.Add(Me.lblTanggal)
        Me.Controls.Add(Me.cboKategori)
        Me.Controls.Add(Me.lblKategori)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmOperationalDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Catat Biaya Operasional & Servis"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.errOperational, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudulDialog As System.Windows.Forms.Label
    Friend WithEvents lblKategori As System.Windows.Forms.Label
    Friend WithEvents cboKategori As Global.RentFlow.ModernComboBox
    Friend WithEvents lblTanggal As System.Windows.Forms.Label
    Friend WithEvents dtpTanggal As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblKendaraan As System.Windows.Forms.Label
    Friend WithEvents cboKendaraan As Global.RentFlow.ModernComboBox
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents txtJudul As Global.RentFlow.ModernTextBox
    Friend WithEvents lblVendor As System.Windows.Forms.Label
    Friend WithEvents txtVendor As Global.RentFlow.ModernTextBox
    Friend WithEvents lblNominal As System.Windows.Forms.Label
    Friend WithEvents txtNominal As Global.RentFlow.ModernTextBox
    Friend WithEvents lblStatusServis As System.Windows.Forms.Label
    Friend WithEvents cboStatusServis As Global.RentFlow.ModernComboBox
    Friend WithEvents lblCatatan As System.Windows.Forms.Label
    Friend WithEvents txtCatatan As Global.RentFlow.ModernTextBox
    Friend WithEvents btnSimpan As Global.RentFlow.RoundedButton
    Friend WithEvents btnBatal As Global.RentFlow.RoundedButton
    Friend WithEvents errOperational As System.Windows.Forms.ErrorProvider

End Class
