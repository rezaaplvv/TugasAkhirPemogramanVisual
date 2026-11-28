Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class UcPromos
    Inherits UserControl

    Private sedangMemuatFilter As Boolean = False

    Private pnlToolbar As RoundedPanel
    Private flpFilterKiri As FlowLayoutPanel
    Private txtCariPromo As ModernTextBox
    Private cboFilterStatusPromo As ModernComboBox
    Private flpTombolAksi As FlowLayoutPanel
    Private btnTambahPromo As RoundedButton
    Private btnEditPromo As RoundedButton
    Private btnToggleStatusPromo As RoundedButton
    Private btnRefreshPromo As RoundedButton
    Private pnlSpacer As Panel
    Private pnlTabelContainer As RoundedPanel
    Private pnlHeaderTabel As Panel
    Private picJudulTabel As FontAwesome.Sharp.IconPictureBox
    Private lblJudulTabel As Label
    Private lblRingkasanPromo As Label
    Private dgvPromo As DataGridView

    Public Sub New()
        MyBase.New()
        InisialisasiKomponen()
    End Sub

    Private Sub InisialisasiKomponen()
        Me.BackColor = ModTheme.ColorBackground
        Me.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)

        pnlToolbar = New RoundedPanel() With {
            .Dock = DockStyle.Top,
            .Height = 58,
            .CornerRadius = 12,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .Padding = New Padding(12, 6, 12, 6)
        }

        flpFilterKiri = New FlowLayoutPanel() With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .BackColor = Color.White,
            .Dock = DockStyle.Left,
            .FlowDirection = FlowDirection.LeftToRight,
            .Margin = New Padding(0),
            .Padding = New Padding(0, 6, 0, 0),
            .WrapContents = False
        }

        txtCariPromo = New ModernTextBox() With {
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .CornerRadius = 8,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass,
            .IconColor = ModTheme.ColorTextSecondary,
            .Margin = New Padding(0, 1, 8, 0),
            .PlaceholderText = "Kode atau nama promo...",
            .Size = New Size(220, 32)
        }

        cboFilterStatusPromo = New ModernComboBox() With {
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .CornerRadius = 8,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Margin = New Padding(0, 1, 0, 0),
            .Size = New Size(146, 32)
        }
        cboFilterStatusPromo.Items.AddRange(New Object() {"Semua Status", "Aktif", "Nonaktif"})

        flpFilterKiri.Controls.Add(txtCariPromo)
        flpFilterKiri.Controls.Add(cboFilterStatusPromo)

        flpTombolAksi = New FlowLayoutPanel() With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .BackColor = Color.White,
            .Dock = DockStyle.Right,
            .FlowDirection = FlowDirection.LeftToRight,
            .Margin = New Padding(0),
            .Padding = New Padding(0, 5, 0, 0),
            .WrapContents = False
        }

        btnTambahPromo = BuatTombolAksi(" Tambah Promo", FontAwesome.Sharp.IconChar.Plus, 138, True)
        btnEditPromo = BuatTombolAksi(" Edit", FontAwesome.Sharp.IconChar.PenToSquare, 86, False)
        btnToggleStatusPromo = BuatTombolAksi(" Nonaktifkan", FontAwesome.Sharp.IconChar.Ban, 124, False)
        btnRefreshPromo = BuatTombolAksi(" Refresh", FontAwesome.Sharp.IconChar.ArrowsRotate, 100, False)

        flpTombolAksi.Controls.Add(btnTambahPromo)
        flpTombolAksi.Controls.Add(btnEditPromo)
        flpTombolAksi.Controls.Add(btnToggleStatusPromo)
        flpTombolAksi.Controls.Add(btnRefreshPromo)

        pnlToolbar.Controls.Add(flpTombolAksi)
        pnlToolbar.Controls.Add(flpFilterKiri)

        pnlSpacer = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 12,
            .BackColor = ModTheme.ColorBackground
        }

        pnlTabelContainer = New RoundedPanel() With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .Padding = New Padding(16, 12, 16, 14)
        }

        pnlHeaderTabel = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 36,
            .BackColor = Color.White,
            .Padding = New Padding(0, 0, 0, 8)
        }

        picJudulTabel = New FontAwesome.Sharp.IconPictureBox() With {
            .BackColor = Color.White,
            .IconChar = FontAwesome.Sharp.IconChar.Tags,
            .IconColor = ModTheme.ColorAccent,
            .IconSize = 18,
            .Location = New Point(0, 4),
            .Size = New Size(18, 18)
        }

        lblJudulTabel = New Label() With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 10.5F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Location = New Point(24, 3),
            .Text = "Daftar Kode Promo & Diskon",
            .UseMnemonic = False
        }

        lblRingkasanPromo = New Label() With {
            .Dock = DockStyle.Right,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Size = New Size(380, 28),
            .Text = "0 promo",
            .TextAlign = ContentAlignment.MiddleRight,
            .UseMnemonic = False
        }

        pnlHeaderTabel.Controls.Add(lblRingkasanPromo)
        pnlHeaderTabel.Controls.Add(lblJudulTabel)
        pnlHeaderTabel.Controls.Add(picJudulTabel)

        dgvPromo = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .ShowCellToolTips = True,
            .Tag = "Belum ada kode promo yang sesuai filter."
        }
        ModTheme.StyleDataGridView(dgvPromo)

        pnlTabelContainer.Controls.Add(dgvPromo)
        pnlTabelContainer.Controls.Add(pnlHeaderTabel)

        Me.Controls.Add(pnlTabelContainer)
        Me.Controls.Add(pnlSpacer)
        Me.Controls.Add(pnlToolbar)

        AddHandler Me.Load, AddressOf UcPromos_Load
        AddHandler txtCariPromo.TextChanged, Sub(s As Object, e As EventArgs)
                                                 If Not sedangMemuatFilter Then MuatDataPromo()
                                             End Sub
        AddHandler cboFilterStatusPromo.SelectedIndexChanged, Sub(s As Object, e As EventArgs)
                                                                  If Not sedangMemuatFilter Then MuatDataPromo()
                                                              End Sub
        AddHandler btnTambahPromo.Click, AddressOf btnTambahPromo_Click
        AddHandler btnEditPromo.Click, AddressOf btnEditPromo_Click
        AddHandler btnToggleStatusPromo.Click, AddressOf btnToggleStatusPromo_Click
        AddHandler btnRefreshPromo.Click, Sub(s As Object, e As EventArgs) MuatDataPromo()
        AddHandler dgvPromo.SelectionChanged, Sub(s As Object, e As EventArgs) PerbaruiTombolAksi()
        AddHandler dgvPromo.CellDoubleClick, AddressOf dgvPromo_CellDoubleClick
        AddHandler dgvPromo.CellFormatting, AddressOf dgvPromo_CellFormatting
        AddHandler dgvPromo.CellPainting, AddressOf dgvPromo_CellPainting
    End Sub

    Private Function BuatTombolAksi(teks As String, ikon As FontAwesome.Sharp.IconChar, lebar As Integer, utama As Boolean) As RoundedButton
        Dim btn As New RoundedButton() With {
            .AutoSize = False,
            .BackColor = If(utama, ModTheme.ColorAccent, Color.White),
            .BorderColor = If(utama, Color.Transparent, ModTheme.ColorInputBorder),
            .BorderThickness = If(utama, 0, 1),
            .CornerRadius = 8,
            .Cursor = Cursors.Hand,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = If(utama, Color.White, ModTheme.ColorTextPrimary),
            .IconChar = ikon,
            .IconColor = If(utama, Color.White, ModTheme.ColorTextPrimary),
            .IconSize = 14,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .Margin = New Padding(6, 0, 0, 0),
            .Padding = New Padding(10, 0, 6, 0),
            .Size = New Size(lebar, 34),
            .Text = teks,
            .TextAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = False
        }
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = If(utama, ModTheme.ColorAccentHover, ModTheme.ColorBackground)
        Return btn
    End Function

    Private Sub UcPromos_Load(sender As Object, e As EventArgs)
        If Not ModSession.IsAdmin() Then Return
        ModTheme.PasangToolbarResponsif(pnlToolbar, flpFilterKiri, flpTombolAksi)

        sedangMemuatFilter = True
        cboFilterStatusPromo.SelectedIndex = 0
        sedangMemuatFilter = False

        MuatDataPromo()
    End Sub

    Public Sub MuatDataPromo()
        Try
            Dim kataKunci As String = txtCariPromo.Text.Trim()
            Dim filterAktif As Integer = Math.Max(0, cboFilterStatusPromo.SelectedIndex)

            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_daftar_promo", New Dictionary(Of String, Object) From {
                {"p_cari", kataKunci},
                {"p_filter_aktif", filterAktif}
            })
            Dim jmlAktif As Integer = 0
            For Each row As DataRow In dt.Rows
                If Convert.ToBoolean(row("is_active")) Then
                    jmlAktif += 1
                End If
            Next
            lblRingkasanPromo.Text = $"{dt.Rows.Count} promo  |  Aktif: {jmlAktif}"

            dgvPromo.DataSource = dt
            AturKolomGrid()
            PerbaruiTombolAksi()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data kode promo:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AturKolomGrid()
        If dgvPromo.Columns.Contains("promo_id") Then
            dgvPromo.Columns("promo_id").Visible = False
        End If
        If dgvPromo.Columns.Contains("is_active") Then
            dgvPromo.Columns("is_active").Visible = False
        End If
        If dgvPromo.Columns.Contains("promo_code") Then
            dgvPromo.Columns("promo_code").HeaderText = "Kode Promo"
            dgvPromo.Columns("promo_code").FillWeight = 16
            ModTheme.AturRataKiriKolom(dgvPromo, "promo_code")
        End If
        If dgvPromo.Columns.Contains("title") Then
            dgvPromo.Columns("title").HeaderText = "Keterangan Promo"
            dgvPromo.Columns("title").FillWeight = 28
            ModTheme.AturRataKiriKolom(dgvPromo, "title")
        End If
        If dgvPromo.Columns.Contains("discount_type") Then
            dgvPromo.Columns("discount_type").HeaderText = "Tipe"
            dgvPromo.Columns("discount_type").FillWeight = 10
            ModTheme.AturRataTengahKolom(dgvPromo, "discount_type")
        End If
        If dgvPromo.Columns.Contains("discount_value") Then
            dgvPromo.Columns("discount_value").HeaderText = "Potongan"
            dgvPromo.Columns("discount_value").FillWeight = 14
            ModTheme.AturRataKananKolom(dgvPromo, "discount_value")
        End If
        If dgvPromo.Columns.Contains("min_duration_days") Then
            dgvPromo.Columns("min_duration_days").HeaderText = "Min. Durasi"
            dgvPromo.Columns("min_duration_days").FillWeight = 11
            ModTheme.AturRataTengahKolom(dgvPromo, "min_duration_days")
        End If
        If dgvPromo.Columns.Contains("valid_period") Then
            dgvPromo.Columns("valid_period").HeaderText = "Masa Berlaku"
            dgvPromo.Columns("valid_period").FillWeight = 15
            ModTheme.AturRataTengahKolom(dgvPromo, "valid_period")
        End If
        If dgvPromo.Columns.Contains("status_text") Then
            dgvPromo.Columns("status_text").HeaderText = "Status"
            dgvPromo.Columns("status_text").FillWeight = 11
            ModTheme.AturRataTengahKolom(dgvPromo, "status_text")
        End If
    End Sub

    Private Sub PerbaruiTombolAksi()
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvPromo)
        Dim adaBaris As Boolean = (baris IsNot Nothing)

        btnEditPromo.Enabled = adaBaris
        If Not adaBaris Then
            btnToggleStatusPromo.Text = " Nonaktifkan"
            ModTheme.AturTombolSoftDanger(btnToggleStatusPromo, False)
            Return
        End If

        Dim aktif As Boolean = Convert.ToBoolean(baris.Cells("is_active").Value)
        If aktif Then
            btnToggleStatusPromo.Text = " Nonaktifkan"
            btnToggleStatusPromo.IconChar = FontAwesome.Sharp.IconChar.Ban
            ModTheme.AturTombolSoftDanger(btnToggleStatusPromo, True)
        Else
            btnToggleStatusPromo.Text = " Aktifkan"
            btnToggleStatusPromo.IconChar = FontAwesome.Sharp.IconChar.Check
            ModTheme.AturTombolOutlineSukses(btnToggleStatusPromo, True)
        End If
    End Sub

    Private Sub dgvPromo_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.Value Is Nothing OrElse IsDBNull(e.Value) Then Return
        Dim namaKolom As String = dgvPromo.Columns(e.ColumnIndex).Name

        If namaKolom = "promo_code" AndAlso e.CellStyle IsNot Nothing Then
            e.CellStyle.Font = ModTheme.FontGridBold
            e.CellStyle.ForeColor = ModTheme.ColorAccent
        ElseIf namaKolom = "discount_value" Then
            Dim tipe As String = Convert.ToString(dgvPromo.Rows(e.RowIndex).Cells("discount_type").Value)
            Dim nilai As Decimal = ModHelper.ToSafeDecimal(e.Value)
            If String.Equals(tipe, "Persen", StringComparison.OrdinalIgnoreCase) Then
                e.Value = $"{nilai:0.#}%"
            Else
                e.Value = ModHelper.FormatRupiah(nilai)
            End If
            e.FormattingApplied = True
        ElseIf namaKolom = "min_duration_days" Then
            e.Value = $"{ModHelper.ToSafeInteger(e.Value)} Hari"
            e.FormattingApplied = True
        End If
    End Sub

    Private Sub dgvPromo_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvPromo.Columns(e.ColumnIndex).Name = "status_text" Then
            ModTheme.GambarPilStatusGrid(dgvPromo, e)
        End If
    End Sub

    Private Sub dgvPromo_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 Then
            btnEditPromo_Click(sender, EventArgs.Empty)
        End If
    End Sub

    Private Sub btnTambahPromo_Click(sender As Object, e As EventArgs)
        Using dlg As New FrmPromoDialog()
            dlg.promoId = 0
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataPromo()
            End If
        End Using
    End Sub

    Private Sub btnEditPromo_Click(sender As Object, e As EventArgs)
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvPromo)
        If baris Is Nothing OrElse Not dgvPromo.Columns.Contains("promo_id") Then
            MessageBox.Show("Pilih kode promo terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idPromo As Integer = ModHelper.ToSafeInteger(baris.Cells("promo_id").Value)
        If idPromo <= 0 Then Return

        Using dlg As New FrmPromoDialog()
            dlg.promoId = idPromo
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataPromo()
            End If
        End Using
    End Sub

    Private Sub btnToggleStatusPromo_Click(sender As Object, e As EventArgs)
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvPromo)
        If baris Is Nothing OrElse Not dgvPromo.Columns.Contains("promo_id") Then Return

        Dim idPromo As Integer = ModHelper.ToSafeInteger(baris.Cells("promo_id").Value)
        Dim kodePromo As String = Convert.ToString(baris.Cells("promo_code").Value)
        Dim aktifLama As Boolean = Convert.ToBoolean(baris.Cells("is_active").Value)
        Dim aktifBaru As Boolean = Not aktifLama
        Dim aksiTeks As String = If(aktifBaru, "mengaktifkan kembali", "menonaktifkan")

        Dim konfirmasi As DialogResult = MessageBox.Show(
            $"Apakah Anda yakin ingin {aksiTeks} kode promo {kodePromo}?",
            "Konfirmasi Status Promo",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )
        If konfirmasi <> DialogResult.Yes Then Return

        Try
            Using doc = SupabaseApi.CallRpcObject("rpc_toggle_status_promo", New Dictionary(Of String, Object) From {
                {"p_promo_id", idPromo},
                {"p_is_active", aktifBaru}
            })
            End Using
            MuatDataPromo()
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui status kode promo:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class

