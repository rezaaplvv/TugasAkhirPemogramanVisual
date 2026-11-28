Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcOperational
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
        Me.btnTambahOperasional = New Global.RentFlow.RoundedButton()
        Me.btnSelesaiServis = New Global.RentFlow.RoundedButton()
        Me.btnHapusOperasional = New Global.RentFlow.RoundedButton()
        Me.btnRefreshOperasional = New Global.RentFlow.RoundedButton()
        Me.flpFilterKiri = New System.Windows.Forms.FlowLayoutPanel()
        Me.txtCariOperasional = New Global.RentFlow.ModernTextBox()
        Me.lblFilterKategori = New System.Windows.Forms.Label()
        Me.cboFilterKategoriOp = New Global.RentFlow.ModernComboBox()
        Me.pnlSpacer = New System.Windows.Forms.Panel()
        Me.pnlGridContainer = New Global.RentFlow.RoundedPanel()
        Me.dgvOperasional = New System.Windows.Forms.DataGridView()
        Me.pnlToolbar.SuspendLayout()
        Me.flpTombolAksi.SuspendLayout()
        Me.flpFilterKiri.SuspendLayout()
        Me.pnlGridContainer.SuspendLayout()
        CType(Me.dgvOperasional, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.flpFilterKiri.Controls.Add(Me.txtCariOperasional)
        Me.flpFilterKiri.Controls.Add(Me.lblFilterKategori)
        Me.flpFilterKiri.Controls.Add(Me.cboFilterKategoriOp)
        Me.flpFilterKiri.Dock = System.Windows.Forms.DockStyle.Left
        Me.flpFilterKiri.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
        Me.flpFilterKiri.Location = New System.Drawing.Point(12, 6)
        Me.flpFilterKiri.Margin = New System.Windows.Forms.Padding(0)
        Me.flpFilterKiri.Name = "flpFilterKiri"
        Me.flpFilterKiri.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.flpFilterKiri.Size = New System.Drawing.Size(405, 46)
        Me.flpFilterKiri.TabIndex = 0
        Me.flpFilterKiri.WrapContents = False
        '
        'txtCariOperasional
        '
        Me.txtCariOperasional.BackColor = System.Drawing.Color.White
        Me.txtCariOperasional.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.txtCariOperasional.CornerRadius = 8
        Me.txtCariOperasional.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.txtCariOperasional.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCariOperasional.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.txtCariOperasional.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass
        Me.txtCariOperasional.IconColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.txtCariOperasional.Location = New System.Drawing.Point(0, 7)
        Me.txtCariOperasional.Margin = New System.Windows.Forms.Padding(0, 1, 10, 0)
        Me.txtCariOperasional.Name = "txtCariOperasional"
        Me.txtCariOperasional.PlaceholderText = "Judul, vendor, plat..."
        Me.txtCariOperasional.Size = New System.Drawing.Size(195, 32)
        Me.txtCariOperasional.TabIndex = 0
        '
        'lblFilterKategori
        '
        Me.lblFilterKategori.AutoSize = True
        Me.lblFilterKategori.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFilterKategori.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.lblFilterKategori.Location = New System.Drawing.Point(215, 14)
        Me.lblFilterKategori.Margin = New System.Windows.Forms.Padding(0, 8, 4, 0)
        Me.lblFilterKategori.Name = "lblFilterKategori"
        Me.lblFilterKategori.Size = New System.Drawing.Size(57, 15)
        Me.lblFilterKategori.TabIndex = 2
        Me.lblFilterKategori.Text = "Kategori:"
        '
        'cboFilterKategoriOp
        '
        Me.cboFilterKategoriOp.BackColor = System.Drawing.Color.White
        Me.cboFilterKategoriOp.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.cboFilterKategoriOp.CornerRadius = 8
        Me.cboFilterKategoriOp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFilterKategoriOp.FocusBorderColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.cboFilterKategoriOp.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cboFilterKategoriOp.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.cboFilterKategoriOp.FormattingEnabled = True
        Me.cboFilterKategoriOp.Items.AddRange(New Object() {"Semua", "Servis Kendaraan", "Operasional Kantor"})
        Me.cboFilterKategoriOp.Location = New System.Drawing.Point(276, 7)
        Me.cboFilterKategoriOp.Margin = New System.Windows.Forms.Padding(0, 1, 0, 0)
        Me.cboFilterKategoriOp.Name = "cboFilterKategoriOp"
        Me.cboFilterKategoriOp.Size = New System.Drawing.Size(145, 32)
        Me.cboFilterKategoriOp.TabIndex = 2
        '
        'flpTombolAksi
        '
        Me.flpTombolAksi.AutoSize = True
        Me.flpTombolAksi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpTombolAksi.BackColor = System.Drawing.Color.White
        Me.flpTombolAksi.Controls.Add(Me.btnTambahOperasional)
        Me.flpTombolAksi.Controls.Add(Me.btnSelesaiServis)
        Me.flpTombolAksi.Controls.Add(Me.btnHapusOperasional)
        Me.flpTombolAksi.Controls.Add(Me.btnRefreshOperasional)
        Me.flpTombolAksi.Dock = System.Windows.Forms.DockStyle.Right
        Me.flpTombolAksi.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
        Me.flpTombolAksi.Location = New System.Drawing.Point(520, 6)
        Me.flpTombolAksi.Margin = New System.Windows.Forms.Padding(0)
        Me.flpTombolAksi.Name = "flpTombolAksi"
        Me.flpTombolAksi.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.flpTombolAksi.Size = New System.Drawing.Size(446, 46)
        Me.flpTombolAksi.TabIndex = 1
        Me.flpTombolAksi.WrapContents = False
        '
        'btnTambahOperasional
        '
        Me.btnTambahOperasional.AutoSize = False
        Me.btnTambahOperasional.BackColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.btnTambahOperasional.BorderColor = System.Drawing.Color.Transparent
        Me.btnTambahOperasional.BorderThickness = 0
        Me.btnTambahOperasional.CornerRadius = 8
        Me.btnTambahOperasional.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambahOperasional.FlatAppearance.BorderSize = 0
        Me.btnTambahOperasional.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambahOperasional.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnTambahOperasional.ForeColor = System.Drawing.Color.White
        Me.btnTambahOperasional.IconChar = FontAwesome.Sharp.IconChar.Plus
        Me.btnTambahOperasional.IconColor = System.Drawing.Color.White
        Me.btnTambahOperasional.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnTambahOperasional.IconSize = 14
        Me.btnTambahOperasional.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTambahOperasional.Location = New System.Drawing.Point(4, 6)
        Me.btnTambahOperasional.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnTambahOperasional.Name = "btnTambahOperasional"
        Me.btnTambahOperasional.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnTambahOperasional.Size = New System.Drawing.Size(110, 34)
        Me.btnTambahOperasional.TabIndex = 0
        Me.btnTambahOperasional.Text = " Catat Baru"
        Me.btnTambahOperasional.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnTambahOperasional.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnTambahOperasional.UseVisualStyleBackColor = False
        '
        'btnSelesaiServis
        '
        Me.btnSelesaiServis.AutoSize = False
        Me.btnSelesaiServis.BackColor = System.Drawing.Color.White
        Me.btnSelesaiServis.BorderColor = System.Drawing.Color.FromArgb(CType(CType(198, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(206, Byte), Integer))
        Me.btnSelesaiServis.BorderThickness = 1
        Me.btnSelesaiServis.CornerRadius = 8
        Me.btnSelesaiServis.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSelesaiServis.FlatAppearance.BorderSize = 0
        Me.btnSelesaiServis.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSelesaiServis.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnSelesaiServis.ForeColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.btnSelesaiServis.IconChar = FontAwesome.Sharp.IconChar.CircleCheck
        Me.btnSelesaiServis.IconColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.btnSelesaiServis.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnSelesaiServis.IconSize = 14
        Me.btnSelesaiServis.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSelesaiServis.Location = New System.Drawing.Point(118, 6)
        Me.btnSelesaiServis.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnSelesaiServis.Name = "btnSelesaiServis"
        Me.btnSelesaiServis.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnSelesaiServis.Size = New System.Drawing.Size(128, 34)
        Me.btnSelesaiServis.TabIndex = 1
        Me.btnSelesaiServis.Text = " Selesai Servis"
        Me.btnSelesaiServis.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnSelesaiServis.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnSelesaiServis.UseVisualStyleBackColor = False
        '
        'btnHapusOperasional
        '
        Me.btnHapusOperasional.AutoSize = False
        Me.btnHapusOperasional.BackColor = System.Drawing.Color.White
        Me.btnHapusOperasional.BorderColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(194, Byte), Integer), CType(CType(194, Byte), Integer))
        Me.btnHapusOperasional.BorderThickness = 1
        Me.btnHapusOperasional.CornerRadius = 8
        Me.btnHapusOperasional.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHapusOperasional.FlatAppearance.BorderSize = 0
        Me.btnHapusOperasional.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapusOperasional.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnHapusOperasional.ForeColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.btnHapusOperasional.IconChar = FontAwesome.Sharp.IconChar.Trash
        Me.btnHapusOperasional.IconColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.btnHapusOperasional.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnHapusOperasional.IconSize = 14
        Me.btnHapusOperasional.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnHapusOperasional.Location = New System.Drawing.Point(250, 6)
        Me.btnHapusOperasional.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnHapusOperasional.Name = "btnHapusOperasional"
        Me.btnHapusOperasional.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnHapusOperasional.Size = New System.Drawing.Size(96, 34)
        Me.btnHapusOperasional.TabIndex = 2
        Me.btnHapusOperasional.Text = " Hapus"
        Me.btnHapusOperasional.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnHapusOperasional.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnHapusOperasional.UseVisualStyleBackColor = False
        '
        'btnRefreshOperasional
        '
        Me.btnRefreshOperasional.AutoSize = False
        Me.btnRefreshOperasional.BackColor = System.Drawing.Color.White
        Me.btnRefreshOperasional.BorderColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnRefreshOperasional.BorderThickness = 1
        Me.btnRefreshOperasional.CornerRadius = 8
        Me.btnRefreshOperasional.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefreshOperasional.FlatAppearance.BorderSize = 0
        Me.btnRefreshOperasional.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefreshOperasional.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnRefreshOperasional.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.btnRefreshOperasional.IconChar = FontAwesome.Sharp.IconChar.ArrowsRotate
        Me.btnRefreshOperasional.IconColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.btnRefreshOperasional.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.btnRefreshOperasional.IconSize = 14
        Me.btnRefreshOperasional.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefreshOperasional.Location = New System.Drawing.Point(350, 6)
        Me.btnRefreshOperasional.Margin = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.btnRefreshOperasional.Name = "btnRefreshOperasional"
        Me.btnRefreshOperasional.Padding = New System.Windows.Forms.Padding(8, 0, 4, 0)
        Me.btnRefreshOperasional.Size = New System.Drawing.Size(96, 34)
        Me.btnRefreshOperasional.TabIndex = 3
        Me.btnRefreshOperasional.Text = " Refresh"
        Me.btnRefreshOperasional.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnRefreshOperasional.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnRefreshOperasional.UseVisualStyleBackColor = False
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
        Me.pnlGridContainer.Controls.Add(Me.dgvOperasional)
        Me.pnlGridContainer.CornerRadius = 12
        Me.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGridContainer.Location = New System.Drawing.Point(0, 70)
        Me.pnlGridContainer.Name = "pnlGridContainer"
        Me.pnlGridContainer.Padding = New System.Windows.Forms.Padding(14)
        Me.pnlGridContainer.Size = New System.Drawing.Size(980, 550)
        Me.pnlGridContainer.TabIndex = 2
        '
        'dgvOperasional
        '
        Me.dgvOperasional.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvOperasional.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvOperasional.Location = New System.Drawing.Point(14, 14)
        Me.dgvOperasional.Name = "dgvOperasional"
        Me.dgvOperasional.ShowCellToolTips = True
        Me.dgvOperasional.Size = New System.Drawing.Size(952, 522)
        Me.dgvOperasional.TabIndex = 0
        '
        'UcOperational
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.Controls.Add(Me.pnlGridContainer)
        Me.Controls.Add(Me.pnlSpacer)
        Me.Controls.Add(Me.pnlToolbar)
        Me.Name = "UcOperational"
        Me.Size = New System.Drawing.Size(980, 620)
        Me.pnlToolbar.ResumeLayout(False)
        Me.pnlToolbar.PerformLayout()
        Me.flpTombolAksi.ResumeLayout(False)
        Me.flpFilterKiri.ResumeLayout(False)
        Me.flpFilterKiri.PerformLayout()
        Me.pnlGridContainer.ResumeLayout(False)
        CType(Me.dgvOperasional, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlToolbar As Global.RentFlow.RoundedPanel
    Friend WithEvents flpFilterKiri As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents flpTombolAksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents txtCariOperasional As Global.RentFlow.ModernTextBox
    Friend WithEvents lblFilterKategori As System.Windows.Forms.Label
    Friend WithEvents cboFilterKategoriOp As Global.RentFlow.ModernComboBox
    Friend WithEvents btnTambahOperasional As Global.RentFlow.RoundedButton
    Friend WithEvents btnSelesaiServis As Global.RentFlow.RoundedButton
    Friend WithEvents btnHapusOperasional As Global.RentFlow.RoundedButton
    Friend WithEvents btnRefreshOperasional As Global.RentFlow.RoundedButton
    Friend WithEvents pnlSpacer As System.Windows.Forms.Panel
    Friend WithEvents pnlGridContainer As Global.RentFlow.RoundedPanel
    Friend WithEvents dgvOperasional As System.Windows.Forms.DataGridView

End Class
