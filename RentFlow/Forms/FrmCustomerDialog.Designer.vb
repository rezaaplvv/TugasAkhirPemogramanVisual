Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCustomerDialog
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
        Me.lblNoIdentitas = New System.Windows.Forms.Label()
        Me.txtNoIdentitas = New Global.RentFlow.ModernTextBox()
        Me.lblNamaLengkap = New System.Windows.Forms.Label()
        Me.txtNamaLengkap = New Global.RentFlow.ModernTextBox()
        Me.lblNoTelepon = New System.Windows.Forms.Label()
        Me.txtNoTelepon = New Global.RentFlow.ModernTextBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtEmail = New Global.RentFlow.ModernTextBox()
        Me.lblAlamat = New System.Windows.Forms.Label()
        Me.txtAlamat = New Global.RentFlow.ModernTextBox()
        Me.lblFotoIdentitas = New System.Windows.Forms.Label()
        Me.picFotoIdentitas = New System.Windows.Forms.PictureBox()
        Me.btnPilihFoto = New Global.RentFlow.RoundedButton()
        Me.btnHapusFoto = New Global.RentFlow.RoundedButton()
        Me.btnSimpan = New Global.RentFlow.RoundedButton()
        Me.btnBatal = New Global.RentFlow.RoundedButton()
        Me.errCustomer = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.ofdGambar = New System.Windows.Forms.OpenFileDialog()
        Me.pnlHeader.SuspendLayout()
        CType(Me.picFotoIdentitas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.errCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblJudulDialog)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(724, 54)
        Me.pnlHeader.TabIndex = 0
        '
        'lblJudulDialog
        '
        Me.lblJudulDialog.AutoSize = True
        Me.lblJudulDialog.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudulDialog.ForeColor = System.Drawing.Color.White
        Me.lblJudulDialog.Location = New System.Drawing.Point(22, 14)
        Me.lblJudulDialog.Name = "lblJudulDialog"
        Me.lblJudulDialog.Size = New System.Drawing.Size(166, 25)
        Me.lblJudulDialog.TabIndex = 0
        Me.lblJudulDialog.Text = "Tambah Pelanggan"
        '
        'lblNoIdentitas
        '
        Me.lblNoIdentitas.AutoSize = True
        Me.lblNoIdentitas.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNoIdentitas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblNoIdentitas.Location = New System.Drawing.Point(24, 72)
        Me.lblNoIdentitas.Name = "lblNoIdentitas"
        Me.lblNoIdentitas.Size = New System.Drawing.Size(173, 17)
        Me.lblNoIdentitas.TabIndex = 1
        Me.lblNoIdentitas.Text = "Nomor Identitas (NIK / SIM) *"
        '
        'txtNoIdentitas
        '
        Me.txtNoIdentitas.BackColor = System.Drawing.Color.White
        Me.txtNoIdentitas.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtNoIdentitas.CornerRadius = 8
        Me.txtNoIdentitas.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtNoIdentitas.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNoIdentitas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtNoIdentitas.Location = New System.Drawing.Point(24, 94)
        Me.txtNoIdentitas.MaxLength = 30
        Me.txtNoIdentitas.Name = "txtNoIdentitas"
        Me.txtNoIdentitas.Size = New System.Drawing.Size(410, 32)
        Me.txtNoIdentitas.TabIndex = 2
        '
        'lblNamaLengkap
        '
        Me.lblNamaLengkap.AutoSize = True
        Me.lblNamaLengkap.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNamaLengkap.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblNamaLengkap.Location = New System.Drawing.Point(24, 132)
        Me.lblNamaLengkap.Name = "lblNamaLengkap"
        Me.lblNamaLengkap.Size = New System.Drawing.Size(102, 17)
        Me.lblNamaLengkap.TabIndex = 3
        Me.lblNamaLengkap.Text = "Nama Lengkap *"
        '
        'txtNamaLengkap
        '
        Me.txtNamaLengkap.BackColor = System.Drawing.Color.White
        Me.txtNamaLengkap.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtNamaLengkap.CornerRadius = 8
        Me.txtNamaLengkap.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtNamaLengkap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNamaLengkap.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtNamaLengkap.Location = New System.Drawing.Point(24, 154)
        Me.txtNamaLengkap.MaxLength = 100
        Me.txtNamaLengkap.Name = "txtNamaLengkap"
        Me.txtNamaLengkap.Size = New System.Drawing.Size(410, 32)
        Me.txtNamaLengkap.TabIndex = 4
        '
        'lblNoTelepon
        '
        Me.lblNoTelepon.AutoSize = True
        Me.lblNoTelepon.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNoTelepon.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblNoTelepon.Location = New System.Drawing.Point(24, 192)
        Me.lblNoTelepon.Name = "lblNoTelepon"
        Me.lblNoTelepon.Size = New System.Drawing.Size(107, 17)
        Me.lblNoTelepon.TabIndex = 5
        Me.lblNoTelepon.Text = "Nomor Telepon *"
        '
        'txtNoTelepon
        '
        Me.txtNoTelepon.BackColor = System.Drawing.Color.White
        Me.txtNoTelepon.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtNoTelepon.CornerRadius = 8
        Me.txtNoTelepon.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtNoTelepon.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNoTelepon.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtNoTelepon.Location = New System.Drawing.Point(24, 214)
        Me.txtNoTelepon.MaxLength = 25
        Me.txtNoTelepon.Name = "txtNoTelepon"
        Me.txtNoTelepon.Size = New System.Drawing.Size(195, 32)
        Me.txtNoTelepon.TabIndex = 6
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblEmail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblEmail.Location = New System.Drawing.Point(239, 192)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(100, 17)
        Me.lblEmail.TabIndex = 7
        Me.lblEmail.Text = "Email (Opsional)"
        '
        'txtEmail
        '
        Me.txtEmail.BackColor = System.Drawing.Color.White
        Me.txtEmail.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtEmail.CornerRadius = 8
        Me.txtEmail.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtEmail.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtEmail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtEmail.Location = New System.Drawing.Point(239, 214)
        Me.txtEmail.MaxLength = 100
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(195, 32)
        Me.txtEmail.TabIndex = 8
        '
        'lblAlamat
        '
        Me.lblAlamat.AutoSize = True
        Me.lblAlamat.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblAlamat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblAlamat.Location = New System.Drawing.Point(24, 252)
        Me.lblAlamat.Name = "lblAlamat"
        Me.lblAlamat.Size = New System.Drawing.Size(100, 17)
        Me.lblAlamat.TabIndex = 9
        Me.lblAlamat.Text = "Alamat Lengkap"
        '
        'txtAlamat
        '
        Me.txtAlamat.BackColor = System.Drawing.Color.White
        Me.txtAlamat.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtAlamat.CornerRadius = 8
        Me.txtAlamat.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtAlamat.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtAlamat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtAlamat.Location = New System.Drawing.Point(24, 274)
        Me.txtAlamat.Multiline = True
        Me.txtAlamat.Name = "txtAlamat"
        Me.txtAlamat.Size = New System.Drawing.Size(410, 74)
        Me.txtAlamat.TabIndex = 10
        '
        'lblFotoIdentitas
        '
        Me.lblFotoIdentitas.AutoSize = True
        Me.lblFotoIdentitas.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblFotoIdentitas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblFotoIdentitas.Location = New System.Drawing.Point(464, 72)
        Me.lblFotoIdentitas.Name = "lblFotoIdentitas"
        Me.lblFotoIdentitas.Size = New System.Drawing.Size(173, 17)
        Me.lblFotoIdentitas.TabIndex = 11
        Me.lblFotoIdentitas.Text = "Foto KTP / SIM (Opsional)"
        '
        'picFotoIdentitas
        '
        Me.picFotoIdentitas.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.picFotoIdentitas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picFotoIdentitas.Location = New System.Drawing.Point(464, 94)
        Me.picFotoIdentitas.Name = "picFotoIdentitas"
        Me.picFotoIdentitas.Size = New System.Drawing.Size(236, 174)
        Me.picFotoIdentitas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picFotoIdentitas.TabIndex = 12
        Me.picFotoIdentitas.TabStop = False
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
        Me.btnPilihFoto.Location = New System.Drawing.Point(464, 278)
        Me.btnPilihFoto.Name = "btnPilihFoto"
        Me.btnPilihFoto.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.btnPilihFoto.Size = New System.Drawing.Size(114, 34)
        Me.btnPilihFoto.TabIndex = 13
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
        Me.btnHapusFoto.Location = New System.Drawing.Point(586, 278)
        Me.btnHapusFoto.Name = "btnHapusFoto"
        Me.btnHapusFoto.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.btnHapusFoto.Size = New System.Drawing.Size(114, 34)
        Me.btnHapusFoto.TabIndex = 14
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
        Me.btnSimpan.Location = New System.Drawing.Point(464, 372)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnSimpan.Size = New System.Drawing.Size(120, 38)
        Me.btnSimpan.TabIndex = 15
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
        Me.btnBatal.Location = New System.Drawing.Point(592, 372)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnBatal.Size = New System.Drawing.Size(108, 38)
        Me.btnBatal.TabIndex = 16
        Me.btnBatal.Text = "  Batal"
        Me.btnBatal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBatal.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnBatal.UseVisualStyleBackColor = False
        '
        'errVehicleCustomer
        '
        Me.errCustomer.ContainerControl = Me
        '
        'ofdGambar
        '
        Me.ofdGambar.Filter = "File Gambar|*.jpg;*.jpeg;*.png"
        Me.ofdGambar.Title = "Pilih Foto KTP / SIM"
        '
        'FrmCustomerDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(724, 434)
        Me.Controls.Add(Me.btnHapusFoto)
        Me.Controls.Add(Me.btnPilihFoto)
        Me.Controls.Add(Me.picFotoIdentitas)
        Me.Controls.Add(Me.lblFotoIdentitas)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.txtAlamat)
        Me.Controls.Add(Me.lblAlamat)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.lblEmail)
        Me.Controls.Add(Me.txtNoTelepon)
        Me.Controls.Add(Me.lblNoTelepon)
        Me.Controls.Add(Me.txtNamaLengkap)
        Me.Controls.Add(Me.lblNamaLengkap)
        Me.Controls.Add(Me.txtNoIdentitas)
        Me.Controls.Add(Me.lblNoIdentitas)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCustomerDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Form Pelanggan"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.picFotoIdentitas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.errCustomer, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudulDialog As System.Windows.Forms.Label
    Friend WithEvents lblNoIdentitas As System.Windows.Forms.Label
    Friend WithEvents txtNoIdentitas As Global.RentFlow.ModernTextBox
    Friend WithEvents lblNamaLengkap As System.Windows.Forms.Label
    Friend WithEvents txtNamaLengkap As Global.RentFlow.ModernTextBox
    Friend WithEvents lblNoTelepon As System.Windows.Forms.Label
    Friend WithEvents txtNoTelepon As Global.RentFlow.ModernTextBox
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents txtEmail As Global.RentFlow.ModernTextBox
    Friend WithEvents lblAlamat As System.Windows.Forms.Label
    Friend WithEvents txtAlamat As Global.RentFlow.ModernTextBox
    Friend WithEvents lblFotoIdentitas As System.Windows.Forms.Label
    Friend WithEvents picFotoIdentitas As System.Windows.Forms.PictureBox
    Friend WithEvents btnPilihFoto As Global.RentFlow.RoundedButton
    Friend WithEvents btnHapusFoto As Global.RentFlow.RoundedButton
    Friend WithEvents btnSimpan As Global.RentFlow.RoundedButton
    Friend WithEvents btnBatal As Global.RentFlow.RoundedButton
    Friend WithEvents errCustomer As System.Windows.Forms.ErrorProvider
    Friend WithEvents ofdGambar As System.Windows.Forms.OpenFileDialog

End Class
