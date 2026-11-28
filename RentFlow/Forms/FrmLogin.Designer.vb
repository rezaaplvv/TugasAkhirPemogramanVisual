Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmLogin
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
        Me.pnlBrandHero = New System.Windows.Forms.Panel()
        Me.lblSloganHero = New System.Windows.Forms.Label()
        Me.lblBrandHero = New System.Windows.Forms.Label()
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.pnlLoginForm = New System.Windows.Forms.Panel()
        Me.pnlCardLogin = New Global.RentFlow.RoundedPanel()
        Me.lblFooterForm = New System.Windows.Forms.Label()
        Me.btnLogin = New Global.RentFlow.RoundedButton()
        Me.chkTampilkanPassword = New System.Windows.Forms.CheckBox()
        Me.txtPassword = New Global.RentFlow.ModernTextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtUsername = New Global.RentFlow.ModernTextBox()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.lblSubjudul = New System.Windows.Forms.Label()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.errLogin = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlBrandHero.SuspendLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlLoginForm.SuspendLayout()
        Me.pnlCardLogin.SuspendLayout()
        CType(Me.errLogin, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlBrandHero
        '
        Me.pnlBrandHero.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlBrandHero.Controls.Add(Me.lblSloganHero)
        Me.pnlBrandHero.Controls.Add(Me.lblBrandHero)
        Me.pnlBrandHero.Controls.Add(Me.picLogo)
        Me.pnlBrandHero.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlBrandHero.Location = New System.Drawing.Point(0, 0)
        Me.pnlBrandHero.Name = "pnlBrandHero"
        Me.pnlBrandHero.Size = New System.Drawing.Size(360, 520)
        Me.pnlBrandHero.TabIndex = 0
        '
        'picLogo
        '
        Me.picLogo.BackColor = System.Drawing.Color.Transparent
        Me.picLogo.Location = New System.Drawing.Point(26, 24)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New System.Drawing.Size(50, 50)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLogo.TabIndex = 0
        Me.picLogo.TabStop = False
        '
        'lblBrandHero
        '
        Me.lblBrandHero.AutoSize = True
        Me.lblBrandHero.BackColor = System.Drawing.Color.Transparent
        Me.lblBrandHero.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblBrandHero.ForeColor = System.Drawing.Color.White
        Me.lblBrandHero.Location = New System.Drawing.Point(84, 24)
        Me.lblBrandHero.Name = "lblBrandHero"
        Me.lblBrandHero.Size = New System.Drawing.Size(119, 32)
        Me.lblBrandHero.TabIndex = 1
        Me.lblBrandHero.Text = "RentFlow"
        '
        'lblSloganHero
        '
        Me.lblSloganHero.AutoSize = True
        Me.lblSloganHero.BackColor = System.Drawing.Color.Transparent
        Me.lblSloganHero.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblSloganHero.ForeColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblSloganHero.Location = New System.Drawing.Point(86, 56)
        Me.lblSloganHero.Name = "lblSloganHero"
        Me.lblSloganHero.Size = New System.Drawing.Size(157, 15)
        Me.lblSloganHero.TabIndex = 2
        Me.lblSloganHero.Text = "Fleet & Rental Management"
        Me.lblSloganHero.UseMnemonic = False
        '
        'pnlLoginForm
        '
        Me.pnlLoginForm.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.pnlLoginForm.Controls.Add(Me.pnlCardLogin)
        Me.pnlLoginForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlLoginForm.Location = New System.Drawing.Point(360, 0)
        Me.pnlLoginForm.Name = "pnlLoginForm"
        Me.pnlLoginForm.Size = New System.Drawing.Size(480, 520)
        Me.pnlLoginForm.TabIndex = 1
        '
        'pnlCardLogin
        '
        Me.pnlCardLogin.AccentLeftWidth = 0
        Me.pnlCardLogin.BackColor = System.Drawing.Color.White
        Me.pnlCardLogin.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.pnlCardLogin.BorderThickness = 1
        Me.pnlCardLogin.Controls.Add(Me.lblFooterForm)
        Me.pnlCardLogin.Controls.Add(Me.btnLogin)
        Me.pnlCardLogin.Controls.Add(Me.chkTampilkanPassword)
        Me.pnlCardLogin.Controls.Add(Me.txtPassword)
        Me.pnlCardLogin.Controls.Add(Me.lblPassword)
        Me.pnlCardLogin.Controls.Add(Me.txtUsername)
        Me.pnlCardLogin.Controls.Add(Me.lblUsername)
        Me.pnlCardLogin.Controls.Add(Me.lblSubjudul)
        Me.pnlCardLogin.Controls.Add(Me.lblJudul)
        Me.pnlCardLogin.CornerRadius = 14
        Me.pnlCardLogin.Location = New System.Drawing.Point(36, 46)
        Me.pnlCardLogin.Name = "pnlCardLogin"
        Me.pnlCardLogin.Size = New System.Drawing.Size(408, 428)
        Me.pnlCardLogin.TabIndex = 0
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblJudul.Location = New System.Drawing.Point(30, 30)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(142, 31)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Masuk Akun"
        '
        'lblSubjudul
        '
        Me.lblSubjudul.AutoSize = True
        Me.lblSubjudul.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblSubjudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblSubjudul.Location = New System.Drawing.Point(32, 65)
        Me.lblSubjudul.Name = "lblSubjudul"
        Me.lblSubjudul.Size = New System.Drawing.Size(277, 15)
        Me.lblSubjudul.TabIndex = 1
        Me.lblSubjudul.Text = "Silakan masuk menggunakan akun Admin atau Petugas"
        '
        'lblUsername
        '
        Me.lblUsername.AutoSize = True
        Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblUsername.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblUsername.Location = New System.Drawing.Point(32, 102)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(108, 15)
        Me.lblUsername.TabIndex = 2
        Me.lblUsername.Text = "Email / Username"
        '
        'txtUsername
        '
        Me.txtUsername.BackColor = System.Drawing.Color.White
        Me.txtUsername.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtUsername.CornerRadius = 8
        Me.txtUsername.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtUsername.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtUsername.IconChar = FontAwesome.Sharp.IconChar.User
        Me.txtUsername.IconColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.txtUsername.Location = New System.Drawing.Point(32, 124)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.PlaceholderText = "Email atau username (mis. admin@rentflow.com)"
        Me.txtUsername.Size = New System.Drawing.Size(344, 38)
        Me.txtUsername.TabIndex = 3
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.lblPassword.Location = New System.Drawing.Point(32, 180)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(61, 15)
        Me.lblPassword.TabIndex = 4
        Me.lblPassword.Text = "Password"
        '
        'txtPassword
        '
        Me.txtPassword.BackColor = System.Drawing.Color.White
        Me.txtPassword.BorderColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.txtPassword.CornerRadius = 8
        Me.txtPassword.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtPassword.IconChar = FontAwesome.Sharp.IconChar.Lock
        Me.txtPassword.IconColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.txtPassword.Location = New System.Drawing.Point(32, 202)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PlaceholderText = "Masukkan password Anda"
        Me.txtPassword.Size = New System.Drawing.Size(344, 38)
        Me.txtPassword.TabIndex = 5
        Me.txtPassword.UseSystemPasswordChar = True
        '
        'chkTampilkanPassword
        '
        Me.chkTampilkanPassword.AutoSize = True
        Me.chkTampilkanPassword.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkTampilkanPassword.Font = New System.Drawing.Font("Segoe UI", 8.75!)
        Me.chkTampilkanPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.chkTampilkanPassword.Location = New System.Drawing.Point(32, 254)
        Me.chkTampilkanPassword.Name = "chkTampilkanPassword"
        Me.chkTampilkanPassword.Size = New System.Drawing.Size(134, 19)
        Me.chkTampilkanPassword.TabIndex = 6
        Me.chkTampilkanPassword.Text = "Tampilkan password"
        Me.chkTampilkanPassword.UseVisualStyleBackColor = True
        '
        'btnLogin
        '
        Me.btnLogin.AutoSize = False
        Me.btnLogin.BackColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnLogin.BorderColor = System.Drawing.Color.Transparent
        Me.btnLogin.BorderThickness = 0
        Me.btnLogin.CornerRadius = 8
        Me.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogin.FlatAppearance.BorderSize = 0
        Me.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogin.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnLogin.ForeColor = System.Drawing.Color.White
        Me.btnLogin.IconChar = FontAwesome.Sharp.IconChar.RightToBracket
        Me.btnLogin.IconColor = System.Drawing.Color.White
        Me.btnLogin.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnLogin.IconSize = 18
        Me.btnLogin.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLogin.Location = New System.Drawing.Point(32, 294)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Padding = New System.Windows.Forms.Padding(96, 0, 0, 0)
        Me.btnLogin.Size = New System.Drawing.Size(344, 44)
        Me.btnLogin.TabIndex = 7
        Me.btnLogin.Text = "  Masuk Sistem"
        Me.btnLogin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLogin.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnLogin.UseVisualStyleBackColor = False
        '
        'lblFooterForm
        '
        Me.lblFooterForm.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblFooterForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblFooterForm.Location = New System.Drawing.Point(32, 368)
        Me.lblFooterForm.Name = "lblFooterForm"
        Me.lblFooterForm.Size = New System.Drawing.Size(344, 24)
        Me.lblFooterForm.TabIndex = 8
        Me.lblFooterForm.Text = "Tekan Enter untuk masuk  |  Ctrl+Alt+L untuk kunci layar"
        Me.lblFooterForm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'errLogin
        '
        Me.errLogin.ContainerControl = Me
        '
        'FrmLogin
        '
        Me.AcceptButton = Me.btnLogin
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(840, 520)
        Me.Controls.Add(Me.pnlLoginForm)
        Me.Controls.Add(Me.pnlBrandHero)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "FrmLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "RentFlow - Login Sistem"
        Me.pnlBrandHero.ResumeLayout(False)
        Me.pnlBrandHero.PerformLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlLoginForm.ResumeLayout(False)
        Me.pnlCardLogin.ResumeLayout(False)
        Me.pnlCardLogin.PerformLayout()
        CType(Me.errLogin, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlBrandHero As System.Windows.Forms.Panel
    Friend WithEvents picLogo As System.Windows.Forms.PictureBox
    Friend WithEvents lblBrandHero As System.Windows.Forms.Label
    Friend WithEvents lblSloganHero As System.Windows.Forms.Label
    Friend WithEvents pnlLoginForm As System.Windows.Forms.Panel
    Friend WithEvents pnlCardLogin As Global.RentFlow.RoundedPanel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblSubjudul As System.Windows.Forms.Label
    Friend WithEvents lblUsername As System.Windows.Forms.Label
    Friend WithEvents txtUsername As Global.RentFlow.ModernTextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtPassword As Global.RentFlow.ModernTextBox
    Friend WithEvents chkTampilkanPassword As System.Windows.Forms.CheckBox
    Friend WithEvents btnLogin As Global.RentFlow.RoundedButton
    Friend WithEvents lblFooterForm As System.Windows.Forms.Label
    Friend WithEvents errLogin As System.Windows.Forms.ErrorProvider

End Class
