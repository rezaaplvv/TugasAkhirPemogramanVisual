Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmPromoDialog
    Inherits Form

    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property promoId As Integer = 0

    Private pnlHeader As Panel
    Private lblJudulDialog As Label
    Private lblSubHeader As Label
    Private pnlBody As Panel
    Private txtKodePromo As ModernTextBox
    Private txtNamaPromo As ModernTextBox
    Private cboTipePotongan As ModernComboBox
    Private txtNilaiPotongan As ModernTextBox
    Private nudMinDurasi As NumericUpDown
    Private cboStatusPromo As ModernComboBox
    Private dtpBerlakuDari As DateTimePicker
    Private dtpBerlakuSampai As DateTimePicker
    Private txtCatatan As ModernTextBox
    Private pnlFooter As Panel
    Private btnSimpan As RoundedButton
    Private btnBatal As RoundedButton
    Private errPromo As ErrorProvider

    Public Sub New()
        MyBase.New()
        InisialisasiKomponen()
    End Sub

    Private Sub InisialisasiKomponen()
        Me.Text = "Data Kode Promo"
        Me.Size = New Size(520, 520)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ShowInTaskbar = False
        Me.BackColor = ModTheme.ColorCard
        Me.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)

        errPromo = New ErrorProvider() With {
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
            .Text = "Tambah Kode Promo",
            .UseMnemonic = False
        }
        lblSubHeader = New Label() With {
            .AutoSize = True,
            .Location = New Point(22, 38),
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = ModTheme.ColorGold,
            .Text = "Atur kode diskon, jenis potongan, syarat durasi, dan periode berlaku",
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
            .Location = New Point(248, 10),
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
            .Location = New Point(380, 10),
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

        TambahLabelInput(pnlBody, "Kode Promo * (Tanpa Spasi)", 22, 14)
        txtKodePromo = BuatTextBox(22, 36, 190, "Contoh: HEMAT10")
        txtKodePromo.CharacterCasing = CharacterCasing.Upper
        txtKodePromo.MaxLength = 40

        TambahLabelInput(pnlBody, "Nama / Judul Promo *", 226, 14)
        txtNamaPromo = BuatTextBox(226, 36, 254, "Contoh: Diskon Akhir Pekan 10%")

        TambahLabelInput(pnlBody, "Jenis Potongan *", 22, 80)
        cboTipePotongan = New ModernComboBox() With {
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorInputBorder,
            .CornerRadius = 8,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Location = New Point(22, 102),
            .Size = New Size(190, 32)
        }
        cboTipePotongan.Items.AddRange(New Object() {"Nominal", "Persen"})
        cboTipePotongan.SelectedIndex = 0

        TambahLabelInput(pnlBody, "Nilai Potongan (Rp / %) *", 226, 80)
        txtNilaiPotongan = BuatTextBox(226, 102, 254, "50000 atau 10")

        TambahLabelInput(pnlBody, "Minimal Durasi Sewa (Hari) *", 22, 146)
        nudMinDurasi = New NumericUpDown() With {
            .BorderStyle = BorderStyle.FixedSingle,
            .Font = New Font("Segoe UI", 10.0F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Location = New Point(22, 168),
            .Maximum = 365,
            .Minimum = 1,
            .Size = New Size(190, 26),
            .Value = 1
        }

        TambahLabelInput(pnlBody, "Status Promo *", 226, 146)
        cboStatusPromo = New ModernComboBox() With {
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorInputBorder,
            .CornerRadius = 8,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Location = New Point(226, 168),
            .Size = New Size(254, 32)
        }
        cboStatusPromo.Items.AddRange(New Object() {"Aktif", "Nonaktif"})
        cboStatusPromo.SelectedIndex = 0

        TambahLabelInput(pnlBody, "Berlaku Dari Tanggal *", 22, 212)
        dtpBerlakuDari = New DateTimePicker() With {
            .Font = New Font("Segoe UI", 9.5F),
            .Format = DateTimePickerFormat.[Short],
            .Location = New Point(22, 234),
            .Size = New Size(218, 24)
        }

        TambahLabelInput(pnlBody, "Berlaku Sampai Tanggal *", 262, 212)
        dtpBerlakuSampai = New DateTimePicker() With {
            .Font = New Font("Segoe UI", 9.5F),
            .Format = DateTimePickerFormat.[Short],
            .Location = New Point(262, 234),
            .Size = New Size(218, 24)
        }

        TambahLabelInput(pnlBody, "Catatan / Ketentuan (Opsional)", 22, 272)
        txtCatatan = New ModernTextBox() With {
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorInputBorder,
            .CornerRadius = 8,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Location = New Point(22, 294),
            .Multiline = True,
            .PlaceholderText = "Syarat tambahan atau keterangan promo...",
            .Size = New Size(458, 58)
        }

        pnlBody.Controls.Add(txtKodePromo)
        pnlBody.Controls.Add(txtNamaPromo)
        pnlBody.Controls.Add(cboTipePotongan)
        pnlBody.Controls.Add(txtNilaiPotongan)
        pnlBody.Controls.Add(nudMinDurasi)
        pnlBody.Controls.Add(cboStatusPromo)
        pnlBody.Controls.Add(dtpBerlakuDari)
        pnlBody.Controls.Add(dtpBerlakuSampai)
        pnlBody.Controls.Add(txtCatatan)

        Me.Controls.Add(pnlBody)
        Me.Controls.Add(pnlFooter)
        Me.Controls.Add(pnlHeader)

        Me.AcceptButton = btnSimpan
        Me.CancelButton = btnBatal
        AddHandler Me.Load, AddressOf FrmPromoDialog_Load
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

    Private Sub FrmPromoDialog_Load(sender As Object, e As EventArgs)
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
        errPromo.Clear()

        If promoId > 0 Then
            lblJudulDialog.Text = "Edit Kode Promo"
            MuatDetailPromo()
        Else
            lblJudulDialog.Text = "Tambah Kode Promo"
            cboTipePotongan.SelectedIndex = 0
            cboStatusPromo.SelectedIndex = 0
            nudMinDurasi.Value = 1
            dtpBerlakuDari.Value = DateTime.Today
            dtpBerlakuSampai.Value = DateTime.Today.AddMonths(1)
        End If
    End Sub

    Private Sub MuatDetailPromo()
        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_detail_promo", New Dictionary(Of String, Object) From {
                {"p_promo_id", promoId}
            })
            If dt.Rows.Count = 0 Then Return

            Dim row As DataRow = dt.Rows(0)
            txtKodePromo.Text = Convert.ToString(row("promo_code"))
            txtNamaPromo.Text = Convert.ToString(row("title"))

            Dim tipeDb As String = Convert.ToString(row("discount_type"))
            Dim idxTipe As Integer = cboTipePotongan.Items.IndexOf(tipeDb)
            cboTipePotongan.SelectedIndex = If(idxTipe >= 0, idxTipe, 0)

            txtNilaiPotongan.Text = Decimal.Truncate(ModHelper.ToSafeDecimal(row("discount_value"))).ToString("0")
            Dim minHari As Integer = Math.Max(1, ModHelper.ToSafeInteger(row("min_duration_days")))
            nudMinDurasi.Value = Math.Min(365, minHari)
            dtpBerlakuDari.Value = ModHelper.ToSafeDateTime(row("valid_from")).Date
            dtpBerlakuSampai.Value = ModHelper.ToSafeDateTime(row("valid_until")).Date

            Dim aktif As Boolean = Convert.ToBoolean(row("is_active"))
            cboStatusPromo.SelectedIndex = If(aktif, 0, 1)
            txtCatatan.Text = Convert.ToString(row("notes"))
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data promo:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs)
        txtKodePromo.Text = txtKodePromo.Text.Trim().Replace(" ", String.Empty).ToUpperInvariant()
        If Not ValidasiInput() Then Return

        Dim kode As String = txtKodePromo.Text.Trim().ToUpperInvariant()
        Dim judul As String = txtNamaPromo.Text.Trim()
        Dim tipePotongan As String = Convert.ToString(cboTipePotongan.SelectedItem)
        Dim nilaiPotongan As Decimal = 0D
        ModHelper.TryParseNominal(txtNilaiPotongan.Text, nilaiPotongan)
        Dim minDurasi As Integer = CInt(nudMinDurasi.Value)
        Dim tglDari As DateTime = dtpBerlakuDari.Value.Date
        Dim tglSampai As DateTime = dtpBerlakuSampai.Value.Date
        Dim isAktif As Boolean = (cboStatusPromo.SelectedIndex = 0)
        Dim catatan As String = txtCatatan.Text.Trim()

        Try
            Dim params As New Dictionary(Of String, Object) From {
                {"p_promo_id", promoId},
                {"p_kode", kode},
                {"p_judul", judul},
                {"p_tipe", tipePotongan},
                {"p_nilai", nilaiPotongan},
                {"p_min_durasi", minDurasi},
                {"p_dari", tglDari.ToString("yyyy-MM-dd")},
                {"p_sampai", tglSampai.ToString("yyyy-MM-dd")},
                {"p_aktif", isAktif},
                {"p_notes", catatan}
            }
            Using doc = SupabaseApi.CallRpcObject("rpc_simpan_promo", params)
            End Using

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            If ex.Message.Contains("DUPLICATE_PROMO", StringComparison.OrdinalIgnoreCase) Then
                errPromo.SetError(txtKodePromo, $"Kode promo '{kode}' sudah digunakan.")
                txtKodePromo.Focus()
                Return
            End If
            MessageBox.Show("Gagal menyimpan kode promo:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidasiInput() As Boolean
        errPromo.Clear()
        Dim valid As Boolean = True

        Dim kode As String = txtKodePromo.Text.Trim()
        If String.IsNullOrWhiteSpace(kode) Then
            errPromo.SetError(txtKodePromo, "Kode promo wajib diisi.")
            valid = False
        ElseIf kode.Length < 3 Then
            errPromo.SetError(txtKodePromo, "Kode promo minimal 3 karakter.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtNamaPromo.Text) Then
            errPromo.SetError(txtNamaPromo, "Nama/judul promo wajib diisi.")
            valid = False
        End If

        Dim nilai As Decimal = 0D
        If Not ModHelper.TryParseNominal(txtNilaiPotongan.Text, nilai) OrElse nilai <= 0D Then
            errPromo.SetError(txtNilaiPotongan, "Nilai potongan harus lebih dari 0.")
            valid = False
        ElseIf String.Equals(Convert.ToString(cboTipePotongan.SelectedItem), "Persen", StringComparison.OrdinalIgnoreCase) AndAlso nilai > 100D Then
            errPromo.SetError(txtNilaiPotongan, "Diskon persen maksimal 100%.")
            valid = False
        End If

        If dtpBerlakuSampai.Value.Date < dtpBerlakuDari.Value.Date Then
            errPromo.SetError(dtpBerlakuSampai, "Tanggal berakhir tidak boleh sebelum tanggal mulai berlaku.")
            valid = False
        End If

        Return valid
    End Function
End Class

