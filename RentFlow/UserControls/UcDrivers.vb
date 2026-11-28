Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class UcDrivers
    Inherits UserControl

    Private sedangMemuatFilter As Boolean = False

    Private pnlToolbar As RoundedPanel
    Private flpFilterKiri As FlowLayoutPanel
    Private txtCariSopir As ModernTextBox
    Private cboFilterStatus As ModernComboBox
    Private flpTombolAksi As FlowLayoutPanel
    Private btnTambahSopir As RoundedButton
    Private btnEditSopir As RoundedButton
    Private btnNonaktifkanSopir As RoundedButton
    Private btnRiwayatSopir As RoundedButton
    Private btnRefreshSopir As RoundedButton
    Private pnlSpacer As Panel
    Private pnlTabelContainer As RoundedPanel
    Private pnlHeaderTabel As Panel
    Private picJudulTabel As FontAwesome.Sharp.IconPictureBox
    Private lblJudulTabel As Label
    Private lblRingkasanSopir As Label
    Private dgvSopir As DataGridView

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

        txtCariSopir = New ModernTextBox() With {
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .CornerRadius = 8,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass,
            .IconColor = ModTheme.ColorTextSecondary,
            .Margin = New Padding(0, 1, 8, 0),
            .PlaceholderText = "Nama sopir, No. SIM, HP...",
            .Size = New Size(220, 32)
        }

        cboFilterStatus = New ModernComboBox() With {
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .CornerRadius = 8,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Margin = New Padding(0, 1, 0, 0),
            .Size = New Size(146, 32)
        }
        cboFilterStatus.Items.AddRange(New Object() {"Semua Status", "Available", "On Duty", "Inactive"})

        flpFilterKiri.Controls.Add(txtCariSopir)
        flpFilterKiri.Controls.Add(cboFilterStatus)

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

        btnTambahSopir = BuatTombolAksi(" Tambah Sopir", FontAwesome.Sharp.IconChar.Plus, 134, True)
        btnEditSopir = BuatTombolAksi(" Edit", FontAwesome.Sharp.IconChar.PenToSquare, 86, False)
        btnNonaktifkanSopir = BuatTombolAksi(" Nonaktifkan", FontAwesome.Sharp.IconChar.Ban, 122, False)
        btnRiwayatSopir = BuatTombolAksi(" Riwayat", FontAwesome.Sharp.IconChar.ClockRotateLeft, 100, False)
        btnRefreshSopir = BuatTombolAksi(" Refresh", FontAwesome.Sharp.IconChar.ArrowsRotate, 100, False)

        flpTombolAksi.Controls.Add(btnTambahSopir)
        flpTombolAksi.Controls.Add(btnEditSopir)
        flpTombolAksi.Controls.Add(btnNonaktifkanSopir)
        flpTombolAksi.Controls.Add(btnRiwayatSopir)
        flpTombolAksi.Controls.Add(btnRefreshSopir)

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
            .IconChar = FontAwesome.Sharp.IconChar.IdCard,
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
            .Text = "Daftar Sopir & Status Penugasan",
            .UseMnemonic = False
        }

        lblRingkasanSopir = New Label() With {
            .Dock = DockStyle.Right,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Size = New Size(420, 28),
            .Text = "0 sopir",
            .TextAlign = ContentAlignment.MiddleRight,
            .UseMnemonic = False
        }

        pnlHeaderTabel.Controls.Add(lblRingkasanSopir)
        pnlHeaderTabel.Controls.Add(lblJudulTabel)
        pnlHeaderTabel.Controls.Add(picJudulTabel)

        dgvSopir = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .ShowCellToolTips = True,
            .Tag = "Belum ada data sopir yang sesuai filter."
        }
        ModTheme.StyleDataGridView(dgvSopir)

        pnlTabelContainer.Controls.Add(dgvSopir)
        pnlTabelContainer.Controls.Add(pnlHeaderTabel)

        Me.Controls.Add(pnlTabelContainer)
        Me.Controls.Add(pnlSpacer)
        Me.Controls.Add(pnlToolbar)

        AddHandler Me.Load, AddressOf UcDrivers_Load
        AddHandler txtCariSopir.TextChanged, Sub(s As Object, e As EventArgs)
                                                 If Not sedangMemuatFilter Then MuatDataSopir()
                                             End Sub
        AddHandler cboFilterStatus.SelectedIndexChanged, Sub(s As Object, e As EventArgs)
                                                             If Not sedangMemuatFilter Then MuatDataSopir()
                                                         End Sub
        AddHandler btnTambahSopir.Click, AddressOf btnTambahSopir_Click
        AddHandler btnEditSopir.Click, AddressOf btnEditSopir_Click
        AddHandler btnNonaktifkanSopir.Click, AddressOf btnNonaktifkanSopir_Click
        AddHandler btnRiwayatSopir.Click, AddressOf btnRiwayatSopir_Click
        AddHandler btnRefreshSopir.Click, Sub(s As Object, e As EventArgs) MuatDataSopir()
        AddHandler dgvSopir.SelectionChanged, Sub(s As Object, e As EventArgs) PerbaruiTombolAksi()
        AddHandler dgvSopir.CellDoubleClick, AddressOf dgvSopir_CellDoubleClick
        AddHandler dgvSopir.CellFormatting, AddressOf dgvSopir_CellFormatting
        AddHandler dgvSopir.CellPainting, AddressOf dgvSopir_CellPainting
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

    Private Sub UcDrivers_Load(sender As Object, e As EventArgs)
        AturHakAksesRole()
        ModTheme.PasangToolbarResponsif(pnlToolbar, flpFilterKiri, flpTombolAksi)

        sedangMemuatFilter = True
        cboFilterStatus.SelectedIndex = 0
        sedangMemuatFilter = False

        MuatDataSopir()
    End Sub

    Private Sub AturHakAksesRole()
        Dim adalahAdmin As Boolean = ModSession.IsAdmin()
        btnTambahSopir.Visible = adalahAdmin
        btnEditSopir.Visible = adalahAdmin
        btnNonaktifkanSopir.Visible = adalahAdmin
    End Sub

    Public Sub MuatDataSopir()
        Try
            Dim kataKunci As String = txtCariSopir.Text.Trim()
            Dim statFilter As String = If(cboFilterStatus.SelectedIndex > 0, Convert.ToString(cboFilterStatus.SelectedItem), String.Empty)

            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_daftar_sopir", New Dictionary(Of String, Object) From {
                {"p_cari", kataKunci},
                {"p_status", statFilter}
            })
            Dim jmlAvailable As Integer = 0
            Dim jmlOnDuty As Integer = 0
            For Each row As DataRow In dt.Rows
                Dim st As String = Convert.ToString(row("status"))
                If String.Equals(st, "Available", StringComparison.OrdinalIgnoreCase) Then
                    jmlAvailable += 1
                ElseIf String.Equals(st, "On Duty", StringComparison.OrdinalIgnoreCase) Then
                    jmlOnDuty += 1
                End If
            Next
            lblRingkasanSopir.Text = $"{dt.Rows.Count} sopir  |  Available: {jmlAvailable}  |  On Duty: {jmlOnDuty}"

            dgvSopir.DataSource = dt
            AturKolomGrid()
            PerbaruiTombolAksi()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data sopir:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AturKolomGrid()
        If dgvSopir.Columns.Contains("driver_id") Then
            dgvSopir.Columns("driver_id").Visible = False
        End If
        If dgvSopir.Columns.Contains("full_name") Then
            dgvSopir.Columns("full_name").HeaderText = "Nama Sopir"
            dgvSopir.Columns("full_name").FillWeight = 22
            ModTheme.AturRataKiriKolom(dgvSopir, "full_name")
        End If
        If dgvSopir.Columns.Contains("phone_number") Then
            dgvSopir.Columns("phone_number").HeaderText = "No. Telepon"
            dgvSopir.Columns("phone_number").FillWeight = 16
            ModTheme.AturRataKiriKolom(dgvSopir, "phone_number")
        End If
        If dgvSopir.Columns.Contains("license_number") Then
            dgvSopir.Columns("license_number").HeaderText = "Nomor SIM"
            dgvSopir.Columns("license_number").FillWeight = 18
            ModTheme.AturRataKiriKolom(dgvSopir, "license_number")
        End If
        If dgvSopir.Columns.Contains("daily_rate") Then
            dgvSopir.Columns("daily_rate").HeaderText = "Tarif / Hari"
            dgvSopir.Columns("daily_rate").FillWeight = 14
            ModTheme.AturRataKananKolom(dgvSopir, "daily_rate")
        End If
        If dgvSopir.Columns.Contains("notes") Then
            dgvSopir.Columns("notes").HeaderText = "Catatan"
            dgvSopir.Columns("notes").FillWeight = 18
            ModTheme.AturRataKiriKolom(dgvSopir, "notes")
        End If
        If dgvSopir.Columns.Contains("status") Then
            dgvSopir.Columns("status").HeaderText = "Status"
            dgvSopir.Columns("status").FillWeight = 12
            ModTheme.AturRataTengahKolom(dgvSopir, "status")
        End If
    End Sub

    Private Sub PerbaruiTombolAksi()
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvSopir)
        Dim adaBaris As Boolean = (baris IsNot Nothing)

        btnRiwayatSopir.Enabled = adaBaris
        If Not ModSession.IsAdmin() Then Return

        btnEditSopir.Enabled = adaBaris
        If Not adaBaris Then
            btnNonaktifkanSopir.Text = " Nonaktifkan"
            ModTheme.AturTombolSoftDanger(btnNonaktifkanSopir, False)
            Return
        End If

        Dim statusSaatIni As String = Convert.ToString(baris.Cells("status").Value)
        Dim adalahInactive As Boolean = String.Equals(statusSaatIni, "Inactive", StringComparison.OrdinalIgnoreCase)
        If adalahInactive Then
            btnNonaktifkanSopir.Text = " Aktifkan"
            btnNonaktifkanSopir.IconChar = FontAwesome.Sharp.IconChar.Check
            ModTheme.AturTombolOutlineSukses(btnNonaktifkanSopir, True)
        Else
            btnNonaktifkanSopir.Text = " Nonaktifkan"
            btnNonaktifkanSopir.IconChar = FontAwesome.Sharp.IconChar.Ban
            ModTheme.AturTombolSoftDanger(btnNonaktifkanSopir, True)
        End If
    End Sub

    Private Sub dgvSopir_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.Value Is Nothing OrElse IsDBNull(e.Value) Then Return
        Dim namaKolom As String = dgvSopir.Columns(e.ColumnIndex).Name

        If namaKolom = "daily_rate" Then
            e.Value = ModHelper.FormatRupiah(ModHelper.ToSafeDecimal(e.Value))
            e.FormattingApplied = True
        ElseIf namaKolom = "notes" Then
            Dim teks As String = Convert.ToString(e.Value).Trim()
            e.Value = If(String.IsNullOrEmpty(teks), "-", teks)
            e.FormattingApplied = True
        End If
    End Sub

    Private Sub dgvSopir_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvSopir.Columns(e.ColumnIndex).Name = "status" Then
            ModTheme.GambarPilStatusGrid(dgvSopir, e)
        End If
    End Sub

    Private Sub dgvSopir_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        If ModSession.IsAdmin() Then
            btnEditSopir_Click(sender, EventArgs.Empty)
        Else
            btnRiwayatSopir_Click(sender, EventArgs.Empty)
        End If
    End Sub

    Private Sub btnTambahSopir_Click(sender As Object, e As EventArgs)
        If Not ModSession.IsAdmin() Then Return
        Using dlg As New FrmDriverDialog()
            dlg.driverId = 0
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataSopir()
            End If
        End Using
    End Sub

    Private Sub btnEditSopir_Click(sender As Object, e As EventArgs)
        If Not ModSession.IsAdmin() Then Return
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvSopir)
        If baris Is Nothing OrElse Not dgvSopir.Columns.Contains("driver_id") Then
            MessageBox.Show("Pilih data sopir terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idSopir As Integer = ModHelper.ToSafeInteger(baris.Cells("driver_id").Value)
        If idSopir <= 0 Then Return

        Using dlg As New FrmDriverDialog()
            dlg.driverId = idSopir
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataSopir()
            End If
        End Using
    End Sub

    Private Sub btnNonaktifkanSopir_Click(sender As Object, e As EventArgs)
        If Not ModSession.IsAdmin() Then Return
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvSopir)
        If baris Is Nothing OrElse Not dgvSopir.Columns.Contains("driver_id") Then Return

        Dim idSopir As Integer = ModHelper.ToSafeInteger(baris.Cells("driver_id").Value)
        Dim namaSopir As String = Convert.ToString(baris.Cells("full_name").Value)
        Dim statusLama As String = Convert.ToString(baris.Cells("status").Value)
        If idSopir <= 0 Then Return

        If String.Equals(statusLama, "On Duty", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show($"Sopir {namaSopir} sedang bertugas (On Duty) pada transaksi aktif dan tidak dapat dinonaktifkan sekarang.", "Sedang Bertugas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim adalahInactive As Boolean = String.Equals(statusLama, "Inactive", StringComparison.OrdinalIgnoreCase)
        Dim statusBaru As String = If(adalahInactive, "Available", "Inactive")
        Dim aksiTeks As String = If(adalahInactive, "mengaktifkan kembali", "menonaktifkan")

        Dim konfirmasi As DialogResult = MessageBox.Show(
            $"Apakah Anda yakin ingin {aksiTeks} sopir {namaSopir}?",
            "Konfirmasi Status Sopir",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )
        If konfirmasi <> DialogResult.Yes Then Return

        Try
            Using doc = SupabaseApi.CallRpcObject("rpc_toggle_status_sopir", New Dictionary(Of String, Object) From {
                {"p_driver_id", idSopir},
                {"p_status_baru", statusBaru}
            })
            End Using
            MuatDataSopir()
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui status sopir:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRiwayatSopir_Click(sender As Object, e As EventArgs)
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvSopir)
        If baris Is Nothing OrElse Not dgvSopir.Columns.Contains("driver_id") Then
            MessageBox.Show("Pilih sopir terlebih dahulu untuk melihat riwayat tugas.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idSopir As Integer = ModHelper.ToSafeInteger(baris.Cells("driver_id").Value)
        Dim namaSopir As String = Convert.ToString(baris.Cells("full_name").Value)
        Dim noSim As String = Convert.ToString(baris.Cells("license_number").Value)
        If idSopir <= 0 Then Return

        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_riwayat_sopir", New Dictionary(Of String, Object) From {
                {"p_driver_id", idSopir}
            })
            ModHelper.TampilkanPopupRiwayatSewa(
                $"Riwayat Tugas Sopir - {namaSopir}",
                $"Nomor SIM: {noSim}  |  Status Saat Ini: {baris.Cells("status").Value}",
                "Unit Kendaraan",
                dt,
                Me
            )
        Catch ex As Exception
            MessageBox.Show("Gagal memuat riwayat tugas sopir:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class

