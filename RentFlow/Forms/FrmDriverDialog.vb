Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmDriverDialog
    Inherits Form

    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property driverId As Integer = 0

    Private pnlHeader As Panel
    Private lblJudulDialog As Label
    Private lblSubHeader As Label
    Private pnlBody As Panel
    Private txtNamaSopir As ModernTextBox
    Private txtNoTelepon As ModernTextBox
    Private txtNoSim As ModernTextBox
    Private txtTarifHarian As ModernTextBox
    Private cboStatus As ModernComboBox
    Private txtCatatan As ModernTextBox
    Private pnlFooter As Panel
    Private btnSimpan As RoundedButton
    Private btnBatal As RoundedButton
    Private errDriver As ErrorProvider

    Public Sub New()
        MyBase.New()
        InisialisasiKomponen()
    End Sub

    Private Sub InisialisasiKomponen()
        Me.Text = "Data Sopir"
        Me.Size = New Size(500, 486)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ShowInTaskbar = False
        Me.BackColor = ModTheme.ColorCard
        Me.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)

        errDriver = New ErrorProvider() With {
            .ContainerControl = Me
        }

        pnlHeader = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 64,
            .BackColor = ModTheme.ColorSidebar
        }
        lblJudulDialog = New Label() With {
            .AutoSize = True,
            .Location = New Point(22, 11),
            .Font = New Font("Segoe UI", 13.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Text = "Tambah Data Sopir",
            .UseMnemonic = False
        }
        lblSubHeader = New Label() With {
            .AutoSize = True,
            .Location = New Point(22, 38),
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = ModTheme.ColorGold,
            .Text = "Lengkapi identitas pengemudi, nomor SIM, dan tarif jasa harian",
            .UseMnemonic = False
        }
        pnlHeader.Controls.Add(lblJudulDialog)
        pnlHeader.Controls.Add(lblSubHeader)

        pnlFooter = New Panel() With {
            .Dock = DockStyle.Bottom,
            .Height = 62,
            .BackColor = ModTheme.ColorCard,
            .Padding = New Padding(22, 10, 22, 14)
        }

        btnSimpan = New RoundedButton() With {
            .AutoSize = False,
            .BackColor = ModTheme.ColorAccent,
            .BorderColor = Color.Transparent,
            .BorderThickness = 0,
            .CornerRadius = 8,
            .Cursor = Cursors.Hand,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = Color.White,
            .IconChar = FontAwesome.Sharp.IconChar.FloppyDisk,
            .IconColor = Color.White,
            .IconSize = 16,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .Location = New Point(236, 10),
            .Padding = New Padding(14, 0, 0, 0),
            .Size = New Size(124, 38),
            .Text = "  Simpan",
            .TextAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = False
        }
        btnSimpan.FlatAppearance.BorderSize = 0
        btnSimpan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        AddHandler btnSimpan.Click, AddressOf btnSimpan_Click

        btnBatal = New RoundedButton() With {
            .AutoSize = False,
            .BackColor = ModTheme.ColorTextSecondary,
            .BorderColor = Color.Transparent,
            .BorderThickness = 0,
            .CornerRadius = 8,
            .Cursor = Cursors.Hand,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = Color.White,
            .IconChar = FontAwesome.Sharp.IconChar.Xmark,
            .IconColor = Color.White,
            .IconSize = 16,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .Location = New Point(368, 10),
            .Padding = New Padding(14, 0, 0, 0),
            .Size = New Size(100, 38),
            .Text = "  Batal",
            .TextAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = False
        }
        btnBatal.FlatAppearance.BorderSize = 0
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorNeutralHover
        AddHandler btnBatal.Click, Sub(s As Object, e As EventArgs)
                                       Me.DialogResult = DialogResult.Cancel
                                       Me.Close()
                                   End Sub

        pnlFooter.Controls.Add(btnSimpan)
        pnlFooter.Controls.Add(btnBatal)

        pnlBody = New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = ModTheme.ColorCard
        }

        TambahLabelInput(pnlBody, "Nama Lengkap Sopir *", 22, 16)
        txtNamaSopir = BuatTextBox(22, 38, 444, "Contoh: Budi Santoso")

        TambahLabelInput(pnlBody, "No. Telepon / WhatsApp *", 22, 82)
        txtNoTelepon = BuatTextBox(22, 104, 212, "0812...")

        TambahLabelInput(pnlBody, "Nomor SIM *", 254, 82)
        txtNoSim = BuatTextBox(254, 104, 212, "Contoh: SIM-A 92041822")

        TambahLabelInput(pnlBody, "Tarif Jasa / Hari (Rp) *", 22, 148)
        txtTarifHarian = BuatTextBox(22, 170, 212, "150000")

        TambahLabelInput(pnlBody, "Status Sopir *", 254, 148)
        cboStatus = New ModernComboBox() With {
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorInputBorder,
            .CornerRadius = 8,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Location = New Point(254, 170),
            .Size = New Size(212, 32)
        }
        cboStatus.Items.AddRange(New Object() {"Available", "On Duty", "Inactive"})
        cboStatus.SelectedIndex = 0

        TambahLabelInput(pnlBody, "Catatan (Opsional)", 22, 216)
        txtCatatan = New ModernTextBox() With {
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorInputBorder,
            .CornerRadius = 8,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Location = New Point(22, 238),
            .Multiline = True,
            .PlaceholderText = "Domisili, pengalaman rute luar kota, jenis SIM...",
            .Size = New Size(444, 72)
        }

        pnlBody.Controls.Add(txtNamaSopir)
        pnlBody.Controls.Add(txtNoTelepon)
        pnlBody.Controls.Add(txtNoSim)
        pnlBody.Controls.Add(txtTarifHarian)
        pnlBody.Controls.Add(cboStatus)
        pnlBody.Controls.Add(txtCatatan)

        Me.Controls.Add(pnlBody)
        Me.Controls.Add(pnlFooter)
        Me.Controls.Add(pnlHeader)

        Me.AcceptButton = btnSimpan
        Me.CancelButton = btnBatal
        AddHandler Me.Load, AddressOf FrmDriverDialog_Load
    End Sub

    Private Sub TambahLabelInput(induk As Control, teks As String, x As Integer, y As Integer)
        Dim lbl As New Label() With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Location = New Point(x, y),
            .Text = teks,
            .UseMnemonic = False
        }
        induk.Controls.Add(lbl)
    End Sub

    Private Function BuatTextBox(x As Integer, y As Integer, lebar As Integer, placeholder As String) As ModernTextBox
        Return New ModernTextBox() With {
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorInputBorder,
            .CornerRadius = 8,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Location = New Point(x, y),
            .PlaceholderText = placeholder,
            .Size = New Size(lebar, 32)
        }
    End Function

    Private Sub FrmDriverDialog_Load(sender As Object, e As EventArgs)
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
        errDriver.Clear()

        If driverId > 0 Then
            lblJudulDialog.Text = "Edit Data Sopir"
            MuatDetailSopir()
        Else
            lblJudulDialog.Text = "Tambah Data Sopir"
            txtTarifHarian.Text = "150000"
            cboStatus.SelectedIndex = 0
        End If
    End Sub

    Private Sub MuatDetailSopir()
        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_detail_sopir", New Dictionary(Of String, Object) From {
                {"p_driver_id", driverId}
            })
            If dt.Rows.Count = 0 Then Return

            Dim row As DataRow = dt.Rows(0)
            txtNamaSopir.Text = Convert.ToString(row("full_name"))
            txtNoTelepon.Text = Convert.ToString(row("phone_number"))
            txtNoSim.Text = Convert.ToString(row("license_number"))
            txtTarifHarian.Text = Decimal.Truncate(ModHelper.ToSafeDecimal(row("daily_rate"))).ToString("0")

            Dim statusDb As String = Convert.ToString(row("status"))
            Dim idx As Integer = cboStatus.Items.IndexOf(statusDb)
            cboStatus.SelectedIndex = If(idx >= 0, idx, 0)
            txtCatatan.Text = Convert.ToString(row("notes"))
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data sopir:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs)
        If Not ValidasiInput() Then Return

        Dim nama As String = txtNamaSopir.Text.Trim()
        Dim telp As String = txtNoTelepon.Text.Trim()
        Dim noSim As String = txtNoSim.Text.Trim()
        Dim tarif As Decimal = 0D
        ModHelper.TryParseNominal(txtTarifHarian.Text, tarif)
        Dim statusBaru As String = Convert.ToString(cboStatus.SelectedItem)
        Dim catatan As String = txtCatatan.Text.Trim()

        Try
            Dim params As New Dictionary(Of String, Object) From {
                {"p_driver_id", driverId},
                {"p_nama", nama},
                {"p_telp", telp},
                {"p_sim", noSim},
                {"p_tarif", tarif},
                {"p_status", statusBaru},
                {"p_notes", catatan}
            }
            Using doc = SupabaseApi.CallRpcObject("rpc_simpan_sopir", params)
            End Using

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data sopir:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidasiInput() As Boolean
        errDriver.Clear()
        Dim valid As Boolean = True

        If String.IsNullOrWhiteSpace(txtNamaSopir.Text) Then
            errDriver.SetError(txtNamaSopir, "Nama lengkap sopir wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtNoTelepon.Text) Then
            errDriver.SetError(txtNoTelepon, "Nomor telepon / WhatsApp wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtNoSim.Text) Then
            errDriver.SetError(txtNoSim, "Nomor SIM wajib diisi.")
            valid = False
        End If

        Dim tarif As Decimal = 0D
        If Not ModHelper.TryParseNominal(txtTarifHarian.Text, tarif) OrElse tarif < 0D Then
            errDriver.SetError(txtTarifHarian, "Tarif jasa harian harus berupa angka 0 atau lebih.")
            valid = False
        End If

        If cboStatus.SelectedIndex < 0 Then
            errDriver.SetError(cboStatus, "Pilih status sopir.")
            valid = False
        End If

        Return valid
    End Function
End Class
