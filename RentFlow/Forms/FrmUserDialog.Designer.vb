Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmUserDialog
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
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.txtUsername = New Global.RentFlow.ModernTextBox()
        Me.lblNamaLengkap = New System.Windows.Forms.Label()
        Me.txtNamaLengkap = New Global.RentFlow.ModernTextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New Global.RentFlow.ModernTextBox()
        Me.lblInfoPassword = New System.Windows.Forms.Label()
        Me.lblRole = New System.Windows.Forms.Label()
        Me.cboRole = New Global.RentFlow.ModernComboBox()
        Me.chkAktif = New System.Windows.Forms.CheckBox()
        Me.btnSimpan = New Global.RentFlow.RoundedButton()
        Me.btnBatal = New Global.RentFlow.RoundedButton()
        Me.errUser = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlHeader.SuspendLayout()
        CType(Me.errUser, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblJudulDialog)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(440, 56)
        Me.pnlHeader.TabIndex = 0
        '
        'lblJudulDialog
        '
        Me.lblJudulDialog.AutoSize = True
        Me.lblJudulDialog.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulDialog.ForeColor = System.Drawing.Color.White
        Me.lblJudulDialog.Location = New System.Drawing.Point(22, 15)
        Me.lblJudulDialog.Name = "lblJudulDialog"
        Me.lblJudulDialog.Size = New System.Drawing.Size(201, 25)
        Me.lblJudulDialog.TabIndex = 0
        Me.lblJudulDialog.Text = "Tambah Akun Pengguna"
        Me.lblJudulDialog.UseMnemonic = False
        '
        'lblUsername
        '
        Me.lblUsername.AutoSize = True
        Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblUsername.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblUsername.Location = New System.Drawing.Point(24, 72)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(156, 17)
        Me.lblUsername.TabIndex = 1
        Me.lblUsername.Text = "Username / Email Login *"
        '
        'txtUsername
        '
        Me.txtUsername.BackColor = System.Drawing.Color.White
        Me.txtUsername.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtUsername.CornerRadius = 8
        Me.txtUsername.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtUsername.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtUsername.Location = New System.Drawing.Point(24, 94)
        Me.txtUsername.MaxLength = 100
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.PlaceholderText = "Misal: petugas1 atau petugas1@rentflow.com"
        Me.txtUsername.Size = New System.Drawing.Size(388, 32)
        Me.txtUsername.TabIndex = 2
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
        Me.txtNamaLengkap.Size = New System.Drawing.Size(388, 32)
        Me.txtNamaLengkap.TabIndex = 4
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblPassword.Location = New System.Drawing.Point(24, 192)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(74, 17)
        Me.lblPassword.TabIndex = 5
        Me.lblPassword.Text = "Password *"
        '
        'txtPassword
        '
        Me.txtPassword.BackColor = System.Drawing.Color.White
        Me.txtPassword.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtPassword.CornerRadius = 8
        Me.txtPassword.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtPassword.Location = New System.Drawing.Point(24, 214)
        Me.txtPassword.MaxLength = 100
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(388, 32)
        Me.txtPassword.TabIndex = 6
        Me.txtPassword.UseSystemPasswordChar = True
        '
        'lblInfoPassword
        '
        Me.lblInfoPassword.AutoSize = True
        Me.lblInfoPassword.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Italic)
        Me.lblInfoPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblInfoPassword.Location = New System.Drawing.Point(24, 250)
        Me.lblInfoPassword.Name = "lblInfoPassword"
        Me.lblInfoPassword.Size = New System.Drawing.Size(305, 13)
        Me.lblInfoPassword.TabIndex = 7
        Me.lblInfoPassword.Text = "Kosongkan jika tidak ingin mengubah password saat edit."
        '
        'lblRole
        '
        Me.lblRole.AutoSize = True
        Me.lblRole.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblRole.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblRole.Location = New System.Drawing.Point(24, 276)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.Size = New System.Drawing.Size(113, 17)
        Me.lblRole.TabIndex = 8
        Me.lblRole.Text = "Role / Hak Akses *"
        '
        'cboRole
        '
        Me.cboRole.BackColor = System.Drawing.Color.White
        Me.cboRole.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.cboRole.CornerRadius = 8
        Me.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboRole.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboRole.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboRole.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboRole.FormattingEnabled = True
        Me.cboRole.Items.AddRange(New Object() {"Admin", "Petugas"})
        Me.cboRole.Location = New System.Drawing.Point(24, 298)
        Me.cboRole.Name = "cboRole"
        Me.cboRole.Size = New System.Drawing.Size(200, 32)
        Me.cboRole.TabIndex = 9
        '
        'chkAktif
        '
        Me.chkAktif.AutoSize = True
        Me.chkAktif.Checked = True
        Me.chkAktif.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAktif.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.chkAktif.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.chkAktif.Location = New System.Drawing.Point(244, 301)
        Me.chkAktif.Name = "chkAktif"
        Me.chkAktif.Size = New System.Drawing.Size(145, 21)
        Me.chkAktif.TabIndex = 10
        Me.chkAktif.Text = "Status Akun Aktif"
        Me.chkAktif.UseVisualStyleBackColor = True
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
        Me.btnSimpan.Location = New System.Drawing.Point(170, 352)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Padding = New System.Windows.Forms.Padding(14, 0, 4, 0)
        Me.btnSimpan.Size = New System.Drawing.Size(128, 38)
        Me.btnSimpan.TabIndex = 11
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
        Me.btnBatal.Location = New System.Drawing.Point(306, 352)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Padding = New System.Windows.Forms.Padding(14, 0, 4, 0)
        Me.btnBatal.Size = New System.Drawing.Size(106, 38)
        Me.btnBatal.TabIndex = 12
        Me.btnBatal.Text = " Batal"
        Me.btnBatal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnBatal.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnBatal.UseVisualStyleBackColor = False
        '
        'errUser
        '
        Me.errUser.ContainerControl = Me
        '
        'FrmUserDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(440, 412)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.chkAktif)
        Me.Controls.Add(Me.cboRole)
        Me.Controls.Add(Me.lblRole)
        Me.Controls.Add(Me.lblInfoPassword)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.lblPassword)
        Me.Controls.Add(Me.txtNamaLengkap)
        Me.Controls.Add(Me.lblNamaLengkap)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.lblUsername)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmUserDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Form Pengguna"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.errUser, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudulDialog As System.Windows.Forms.Label
    Friend WithEvents lblUsername As System.Windows.Forms.Label
    Friend WithEvents txtUsername As Global.RentFlow.ModernTextBox
    Friend WithEvents lblNamaLengkap As System.Windows.Forms.Label
    Friend WithEvents txtNamaLengkap As Global.RentFlow.ModernTextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtPassword As Global.RentFlow.ModernTextBox
    Friend WithEvents lblInfoPassword As System.Windows.Forms.Label
    Friend WithEvents lblRole As System.Windows.Forms.Label
    Friend WithEvents cboRole As Global.RentFlow.ModernComboBox
    Friend WithEvents chkAktif As System.Windows.Forms.CheckBox
    Friend WithEvents btnSimpan As Global.RentFlow.RoundedButton
    Friend WithEvents btnBatal As Global.RentFlow.RoundedButton
    Friend WithEvents errUser As System.Windows.Forms.ErrorProvider

End Class
