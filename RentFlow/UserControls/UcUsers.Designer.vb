Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcUsers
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
        Me.btnTambahUser = New Global.RentFlow.RoundedButton()
        Me.btnEditUser = New Global.RentFlow.RoundedButton()
        Me.btnNonaktifkanUser = New Global.RentFlow.RoundedButton()
        Me.btnRefreshUser = New Global.RentFlow.RoundedButton()
        Me.flpFilterKiri = New System.Windows.Forms.FlowLayoutPanel()
        Me.txtCariUser = New Global.RentFlow.ModernTextBox()
        Me.pnlSpacer = New System.Windows.Forms.Panel()
        Me.pnlGridContainer = New Global.RentFlow.RoundedPanel()
        Me.dgvUsers = New System.Windows.Forms.DataGridView()
        Me.pnlToolbar.SuspendLayout()
        Me.flpTombolAksi.SuspendLayout()
        Me.flpFilterKiri.SuspendLayout()
        Me.pnlGridContainer.SuspendLayout()
        CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.flpFilterKiri.Controls.Add(Me.txtCariUser)
        Me.flpFilterKiri.Dock = System.Windows.Forms.DockStyle.Left
        Me.flpFilterKiri.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
        Me.flpFilterKiri.Location = New System.Drawing.Point(12, 6)
        Me.flpFilterKiri.Margin = New System.Windows.Forms.Padding(0)
        Me.flpFilterKiri.Name = "flpFilterKiri"
        Me.flpFilterKiri.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.flpFilterKiri.Size = New System.Drawing.Size(290, 46)
        Me.flpFilterKiri.TabIndex = 0
        Me.flpFilterKiri.WrapContents = False
        '
        'txtCariUser
        '
        Me.txtCariUser.BackColor = System.Drawing.Color.White
        Me.txtCariUser.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtCariUser.CornerRadius = 8
        Me.txtCariUser.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtCariUser.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCariUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtCariUser.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass
        Me.txtCariUser.IconColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.txtCariUser.Location = New System.Drawing.Point(0, 7)
        Me.txtCariUser.Margin = New System.Windows.Forms.Padding(0, 1, 0, 0)
        Me.txtCariUser.Name = "txtCariUser"
        Me.txtCariUser.PlaceholderText = "Username, nama lengkap, atau role..."
        Me.txtCariUser.Size = New System.Drawing.Size(285, 32)
        Me.txtCariUser.TabIndex = 0
        '
        'flpTombolAksi
        '
        Me.flpTombolAksi.AutoSize = True
        Me.flpTombolAksi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpTombolAksi.BackColor = System.Drawing.Color.White
        Me.flpTombolAksi.Controls.Add(Me.btnTambahUser)
        Me.flpTombolAksi.Controls.Add(Me.btnEditUser)
        Me.flpTombolAksi.Controls.Add(Me.btnNonaktifkanUser)
        Me.flpTombolAksi.Controls.Add(Me.btnRefreshUser)
        Me.flpTombolAksi.Dock = System.Windows.Forms.DockStyle.Right
        Me.flpTombolAksi.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
        Me.flpTombolAksi.Location = New System.Drawing.Point(530, 6)
        Me.flpTombolAksi.Margin = New System.Windows.Forms.Padding(0)
        Me.flpTombolAksi.Name = "flpTombolAksi"
        Me.flpTombolAksi.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.flpTombolAksi.Size = New System.Drawing.Size(436, 46)
        Me.flpTombolAksi.TabIndex = 1
        Me.flpTombolAksi.WrapContents = False
        '
        'btnTambahUser
        '
        Me.btnTambahUser.AutoSize = False
        Me.btnTambahUser.BackColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnTambahUser.BorderColor = System.Drawing.Color.Transparent
        Me.btnTambahUser.BorderThickness = 0
        Me.btnTambahUser.CornerRadius = 8
        Me.btnTambahUser.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambahUser.FlatAppearance.BorderSize = 0
        Me.btnTambahUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambahUser.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnTambahUser.ForeColor = System.Drawing.Color.White
        Me.btnTambahUser.IconChar = FontAwesome.Sharp.IconChar.UserPlus
        Me.btnTambahUser.IconColor = System.Drawing.Color.White
        Me.btnTambahUser.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnTambahUser.IconSize = 14
        Me.btnTambahUser.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTambahUser.Location = New System.Drawing.Point(4, 6)
        Me.btnTambahUser.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnTambahUser.Name = "btnTambahUser"
        Me.btnTambahUser.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnTambahUser.Size = New System.Drawing.Size(118, 34)
        Me.btnTambahUser.TabIndex = 0
        Me.btnTambahUser.Text = " Tambah User"
        Me.btnTambahUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnTambahUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnTambahUser.UseVisualStyleBackColor = False
        '
        'btnEditUser
        '
        Me.btnEditUser.AutoSize = False
        Me.btnEditUser.BackColor = System.Drawing.Color.White
        Me.btnEditUser.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnEditUser.BorderThickness = 1
        Me.btnEditUser.CornerRadius = 8
        Me.btnEditUser.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEditUser.FlatAppearance.BorderSize = 0
        Me.btnEditUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEditUser.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnEditUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnEditUser.IconChar = FontAwesome.Sharp.IconChar.UserPen
        Me.btnEditUser.IconColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.btnEditUser.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnEditUser.IconSize = 14
        Me.btnEditUser.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnEditUser.Location = New System.Drawing.Point(126, 6)
        Me.btnEditUser.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnEditUser.Name = "btnEditUser"
        Me.btnEditUser.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnEditUser.Size = New System.Drawing.Size(86, 34)
        Me.btnEditUser.TabIndex = 1
        Me.btnEditUser.Text = " Edit"
        Me.btnEditUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnEditUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnEditUser.UseVisualStyleBackColor = False
        '
        'btnNonaktifkanUser
        '
        Me.btnNonaktifkanUser.AutoSize = False
        Me.btnNonaktifkanUser.BackColor = System.Drawing.Color.White
        Me.btnNonaktifkanUser.BorderColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(194, Byte), Integer), CType(CType(194, Byte), Integer))
        Me.btnNonaktifkanUser.BorderThickness = 1
        Me.btnNonaktifkanUser.CornerRadius = 8
        Me.btnNonaktifkanUser.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNonaktifkanUser.FlatAppearance.BorderSize = 0
        Me.btnNonaktifkanUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNonaktifkanUser.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnNonaktifkanUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.btnNonaktifkanUser.IconChar = FontAwesome.Sharp.IconChar.UserSlash
        Me.btnNonaktifkanUser.IconColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.btnNonaktifkanUser.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnNonaktifkanUser.IconSize = 14
        Me.btnNonaktifkanUser.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNonaktifkanUser.Location = New System.Drawing.Point(216, 6)
        Me.btnNonaktifkanUser.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnNonaktifkanUser.Name = "btnNonaktifkanUser"
        Me.btnNonaktifkanUser.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnNonaktifkanUser.Size = New System.Drawing.Size(120, 34)
        Me.btnNonaktifkanUser.TabIndex = 2
        Me.btnNonaktifkanUser.Text = " Nonaktifkan"
        Me.btnNonaktifkanUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnNonaktifkanUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnNonaktifkanUser.UseVisualStyleBackColor = False
        '
        'btnRefreshUser
        '
        Me.btnRefreshUser.AutoSize = False
        Me.btnRefreshUser.BackColor = System.Drawing.Color.White
        Me.btnRefreshUser.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnRefreshUser.BorderThickness = 1
        Me.btnRefreshUser.CornerRadius = 8
        Me.btnRefreshUser.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefreshUser.FlatAppearance.BorderSize = 0
        Me.btnRefreshUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefreshUser.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnRefreshUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.btnRefreshUser.IconChar = FontAwesome.Sharp.IconChar.ArrowsRotate
        Me.btnRefreshUser.IconColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.btnRefreshUser.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnRefreshUser.IconSize = 14
        Me.btnRefreshUser.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefreshUser.Location = New System.Drawing.Point(340, 6)
        Me.btnRefreshUser.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnRefreshUser.Name = "btnRefreshUser"
        Me.btnRefreshUser.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnRefreshUser.Size = New System.Drawing.Size(96, 34)
        Me.btnRefreshUser.TabIndex = 3
        Me.btnRefreshUser.Text = " Refresh"
        Me.btnRefreshUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnRefreshUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnRefreshUser.UseVisualStyleBackColor = False
        '
        'pnlSpacer
        '
        Me.pnlSpacer.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSpacer.Location = New System.Drawing.Point(0, 58)
        Me.pnlSpacer.Name = "pnlSpacer"
        Me.pnlSpacer.Size = New System.Drawing.Size(980, 12)
        Me.pnlSpacer.TabIndex = 1
        '
        'pnlGridContainer
        '
        Me.pnlGridContainer.AccentLeftWidth = 0
        Me.pnlGridContainer.BackColor = System.Drawing.Color.White
        Me.pnlGridContainer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlGridContainer.BorderThickness = 1
        Me.pnlGridContainer.Controls.Add(Me.dgvUsers)
        Me.pnlGridContainer.CornerRadius = 12
        Me.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGridContainer.Location = New System.Drawing.Point(0, 70)
        Me.pnlGridContainer.Name = "pnlGridContainer"
        Me.pnlGridContainer.Padding = New System.Windows.Forms.Padding(14)
        Me.pnlGridContainer.Size = New System.Drawing.Size(980, 550)
        Me.pnlGridContainer.TabIndex = 2
        '
        'dgvUsers
        '
        Me.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvUsers.Location = New System.Drawing.Point(14, 14)
        Me.dgvUsers.Name = "dgvUsers"
        Me.dgvUsers.ShowCellToolTips = True
        Me.dgvUsers.Size = New System.Drawing.Size(952, 522)
        Me.dgvUsers.TabIndex = 0
        '
        'UcUsers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.Controls.Add(Me.pnlGridContainer)
        Me.Controls.Add(Me.pnlSpacer)
        Me.Controls.Add(Me.pnlToolbar)
        Me.Name = "UcUsers"
        Me.Size = New System.Drawing.Size(980, 620)
        Me.pnlToolbar.ResumeLayout(False)
        Me.pnlToolbar.PerformLayout()
        Me.flpTombolAksi.ResumeLayout(False)
        Me.flpFilterKiri.ResumeLayout(False)
        Me.flpFilterKiri.PerformLayout()
        Me.pnlGridContainer.ResumeLayout(False)
        CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlToolbar As Global.RentFlow.RoundedPanel
    Friend WithEvents flpFilterKiri As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents flpTombolAksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents txtCariUser As Global.RentFlow.ModernTextBox
    Friend WithEvents btnTambahUser As Global.RentFlow.RoundedButton
    Friend WithEvents btnEditUser As Global.RentFlow.RoundedButton
    Friend WithEvents btnNonaktifkanUser As Global.RentFlow.RoundedButton
    Friend WithEvents btnRefreshUser As Global.RentFlow.RoundedButton
    Friend WithEvents pnlSpacer As System.Windows.Forms.Panel
    Friend WithEvents pnlGridContainer As Global.RentFlow.RoundedPanel
    Friend WithEvents dgvUsers As System.Windows.Forms.DataGridView

End Class
