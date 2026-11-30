Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Text.Json

Public Class UcVehicles
    Private sedangMemuatFilter As Boolean = False
    Private memilikiFotoUnit As Boolean = False
    Private vehicleIdTerpilih As Integer = 0
    Private namaUnitTerpilih As String = String.Empty
    Private platUnitTerpilih As String = String.Empty
    Private statusUnitTerpilih As String = String.Empty
    Private tipFotoUnit As New ToolTip()

    Private Sub UcVehicles_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ModTheme.StyleDataGridView(dgvKendaraan)
        dgvKendaraan.ShowCellToolTips = True

        picPreviewKendaraan.BorderStyle = BorderStyle.None

        btnTambahKendaraan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnEditKendaraan.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        btnHapusKendaraan.FlatAppearance.MouseOverBackColor = ModTheme.ColorDangerSoft
        btnRefreshKendaraan.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        btnSewaUnit.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        ModTheme.PusatkanIsiTombol(btnSewaUnit)

        AturHakAksesRole()
        ModTheme.PasangToolbarResponsif(pnlToolbar, flpFilterKiri, flpTombolAksi)

        sedangMemuatFilter = True
        cboFilterKategori.SelectedIndex = 0
        cboFilterStatus.SelectedIndex = 0
        sedangMemuatFilter = False

        MuatDataKendaraan()
    End Sub

    Private Sub picPreviewKendaraan_Click(sender As Object, e As EventArgs) Handles picPreviewKendaraan.Click
        If memilikiFotoUnit AndAlso picPreviewKendaraan.Image IsNot Nothing Then
            ModHelper.TampilkanPratinjauFoto(picPreviewKendaraan.Image, "Pratinjau Foto Unit - " & lblDetailNamaUnit.Text)
        ElseIf vehicleIdTerpilih > 0 AndAlso ModSession.IsAdmin() Then
            btnEditKendaraan.PerformClick()
        End If
    End Sub

    Private Sub btnSewaUnit_Click(sender As Object, e As EventArgs) Handles btnSewaUnit.Click
        If vehicleIdTerpilih <= 0 Then Return
        If Not String.Equals(statusUnitTerpilih, "Available", StringComparison.OrdinalIgnoreCase) Then Return

        Using dlg As New FrmRentalDialog(vehicleIdTerpilih, DateTime.Today)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataKendaraan()
            End If
        End Using
    End Sub

    Private Sub dgvKendaraan_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKendaraan.CellDoubleClick
        If e.RowIndex >= 0 AndAlso ModSession.IsAdmin() Then
            btnEditKendaraan.PerformClick()
        End If
    End Sub

    Private Sub AturHakAksesRole()
        If Not ModSession.IsAdmin() Then
            btnTambahKendaraan.Visible = False
            btnEditKendaraan.Visible = False
            btnHapusKendaraan.Visible = False
        Else
            btnTambahKendaraan.Visible = True
            btnEditKendaraan.Visible = True
            btnHapusKendaraan.Visible = True
        End If
    End Sub

    Public Sub MuatDataKendaraan()
        Try
            Dim kataKunci As String = txtCariKendaraan.Text.Trim()
            Dim katFilter As String = If(cboFilterKategori.SelectedIndex > 0, Convert.ToString(cboFilterKategori.SelectedItem), String.Empty)
            Dim statFilter As String = If(cboFilterStatus.SelectedIndex > 0, Convert.ToString(cboFilterStatus.SelectedItem), String.Empty)

            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_daftar_kendaraan", New Dictionary(Of String, Object) From {
                {"p_cari", kataKunci},
                {"p_kategori", katFilter},
                {"p_status", statFilter}
            })
            dgvKendaraan.DataSource = dt

            AturKolomGrid()

            If dgvKendaraan.Rows.Count = 0 Then
                KosongkanDetailKendaraan()
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data kendaraan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AturKolomGrid()
        If dgvKendaraan.Columns.Contains("vehicle_id") Then
            dgvKendaraan.Columns("vehicle_id").Visible = False
        End If
        If dgvKendaraan.Columns.Contains("plate_number") Then
            dgvKendaraan.Columns("plate_number").HeaderText = "Plat Nomor"
            dgvKendaraan.Columns("plate_number").FillWeight = 95
            ModTheme.AturRataKiriKolom(dgvKendaraan, "plate_number")
        End If
        If dgvKendaraan.Columns.Contains("unit_name") Then
            dgvKendaraan.Columns("unit_name").HeaderText = "Unit Kendaraan"
            dgvKendaraan.Columns("unit_name").FillWeight = 140
            ModTheme.AturRataKiriKolom(dgvKendaraan, "unit_name")
        End If
        If dgvKendaraan.Columns.Contains("category") Then
            dgvKendaraan.Columns("category").HeaderText = "Kategori"
            dgvKendaraan.Columns("category").FillWeight = 75
            ModTheme.AturRataKiriKolom(dgvKendaraan, "category")
        End If
        If dgvKendaraan.Columns.Contains("daily_rate") Then
            dgvKendaraan.Columns("daily_rate").HeaderText = "Tarif / Hari"
            dgvKendaraan.Columns("daily_rate").FillWeight = 95
            ModTheme.AturRataKananKolom(dgvKendaraan, "daily_rate")
        End If
        If dgvKendaraan.Columns.Contains("status") Then
            dgvKendaraan.Columns("status").HeaderText = "Status"
            dgvKendaraan.Columns("status").FillWeight = 100
            ModTheme.AturRataTengahKolom(dgvKendaraan, "status")
        End If
    End Sub

    Private Sub dgvKendaraan_SelectionChanged(sender As Object, e As EventArgs) Handles dgvKendaraan.SelectionChanged
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvKendaraan)
        If baris Is Nothing OrElse Not dgvKendaraan.Columns.Contains("vehicle_id") Then
            KosongkanDetailKendaraan()
            Return
        End If

        Dim idTerpilih As Integer = ModHelper.ToSafeInteger(baris.Cells("vehicle_id").Value)
        If idTerpilih <= 0 Then
            KosongkanDetailKendaraan()
            Return
        End If

        Try
            Dim dtDetail As DataTable = SupabaseApi.CallRpcDataTable("rpc_detail_kendaraan", New Dictionary(Of String, Object) From {
                {"p_vehicle_id", idTerpilih}
            })

            If dtDetail.Rows.Count = 0 Then
                KosongkanDetailKendaraan()
                Return
            End If

            Dim row As DataRow = dtDetail.Rows(0)
            Dim plat As String = Convert.ToString(row("plate_number"))
            Dim merek As String = Convert.ToString(row("brand"))
            Dim model As String = Convert.ToString(row("model"))
            Dim kategori As String = Convert.ToString(row("category"))
            Dim tahun As String = Convert.ToString(row("manufacture_year"))
            Dim transmisi As String = Convert.ToString(row("transmission"))
            Dim tarif As Decimal = ModHelper.ToSafeDecimal(row("daily_rate"))
            Dim denda As Decimal = ModHelper.ToSafeDecimal(row("late_fee_per_day"))
            Dim statusUnit As String = Convert.ToString(row("status")).Trim()
            Dim base64Teks As String = Convert.ToString(row("image_base64"))

            lblDetailNamaUnit.Text = $"{merek} {model}"
            lblDetailPlatKategori.Text = $"{plat}  |  {kategori}"
            vehicleIdTerpilih = idTerpilih
            namaUnitTerpilih = $"{merek} {model}"
            platUnitTerpilih = $"{plat} ({kategori})"
            statusUnitTerpilih = statusUnit
            lblRiwayatUnit.Visible = True
            lblNilaiSpecTahun.Text = If(String.IsNullOrWhiteSpace(tahun), "-", tahun)
            lblNilaiSpecTransmisi.Text = If(String.IsNullOrWhiteSpace(transmisi), "-", transmisi)
            lblNilaiSpecDenda.Text = ModHelper.FormatRupiah(denda)
            lblDetailTarif.Text = ModHelper.FormatRupiah(tarif)

            If picPreviewKendaraan.Image IsNot Nothing Then
                picPreviewKendaraan.Image.Dispose()
            End If

            Dim imgUnit As Image = ModHelper.Base64ToImage(base64Teks)
            If imgUnit IsNot Nothing Then
                pnlBingkaiFoto.BackColor = Color.White
                picPreviewKendaraan.BackColor = Color.White
                picPreviewKendaraan.Image = imgUnit
                memilikiFotoUnit = True
                picPreviewKendaraan.Cursor = Cursors.Hand
                tipFotoUnit.SetToolTip(picPreviewKendaraan, "Klik foto untuk memperbesar")
            Else
                pnlBingkaiFoto.BackColor = ModTheme.ColorBackground
                picPreviewKendaraan.BackColor = ModTheme.ColorBackground
                picPreviewKendaraan.Image = ModHelper.BuatGambarEmptyState(244, 174, "Belum Ada Foto Unit")
                memilikiFotoUnit = False
                If ModSession.IsAdmin() Then
                    picPreviewKendaraan.Cursor = Cursors.Hand
                    tipFotoUnit.SetToolTip(picPreviewKendaraan, "Klik untuk menambah foto unit")
                Else
                    picPreviewKendaraan.Cursor = Cursors.Default
                    tipFotoUnit.SetToolTip(picPreviewKendaraan, String.Empty)
                End If
            End If

            AturTombolSewaUnit(statusUnit)
        Catch
            KosongkanDetailKendaraan()
        End Try
    End Sub

    Private Sub KosongkanDetailKendaraan()
        vehicleIdTerpilih = 0
        namaUnitTerpilih = String.Empty
        platUnitTerpilih = String.Empty
        statusUnitTerpilih = String.Empty
        lblRiwayatUnit.Visible = False
        If picPreviewKendaraan.Image IsNot Nothing Then
            picPreviewKendaraan.Image.Dispose()
        End If
        pnlBingkaiFoto.BackColor = ModTheme.ColorBackground
        picPreviewKendaraan.BackColor = ModTheme.ColorBackground
        picPreviewKendaraan.Image = ModHelper.BuatGambarEmptyState(244, 174, "Belum Ada Foto Unit")
        memilikiFotoUnit = False
        picPreviewKendaraan.Cursor = Cursors.Default
        tipFotoUnit.SetToolTip(picPreviewKendaraan, String.Empty)
        lblDetailNamaUnit.Text = "Pilih kendaraan"
        lblDetailPlatKategori.Text = "-"
        lblNilaiSpecTahun.Text = "-"
        lblNilaiSpecTransmisi.Text = "-"
        lblNilaiSpecDenda.Text = "-"
        lblDetailTarif.Text = "Rp 0"
        AturTombolSewaUnit(String.Empty)
    End Sub

    Private Sub AturTombolSewaUnit(statusUnit As String)
        If String.Equals(statusUnit, "Available", StringComparison.OrdinalIgnoreCase) AndAlso vehicleIdTerpilih > 0 Then
            btnSewaUnit.Enabled = True
            btnSewaUnit.BackColor = ModTheme.ColorAccent
            btnSewaUnit.ForeColor = Color.White
            btnSewaUnit.IconColor = Color.White
            btnSewaUnit.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
            btnSewaUnit.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar
            btnSewaUnit.Text = " Sewa Unit Ini"
        Else
            btnSewaUnit.Enabled = False
            btnSewaUnit.BackColor = ModTheme.ColorSidebarActive
            btnSewaUnit.ForeColor = ModTheme.ColorSidebarMuted
            btnSewaUnit.IconColor = ModTheme.ColorSidebarMuted
            btnSewaUnit.FlatAppearance.MouseOverBackColor = ModTheme.ColorSidebarActive

            Select Case statusUnit.Trim().ToLowerInvariant()
                Case "rented"
                    btnSewaUnit.IconChar = FontAwesome.Sharp.IconChar.CarSide
                    btnSewaUnit.Text = " Sedang Disewa"
                Case "reserved"
                    btnSewaUnit.IconChar = FontAwesome.Sharp.IconChar.CalendarCheck
                    btnSewaUnit.Text = " Sudah Dibooking"
                Case "maintenance"
                    btnSewaUnit.IconChar = FontAwesome.Sharp.IconChar.ScrewdriverWrench
                    btnSewaUnit.Text = " Sedang Perawatan"
                Case Else
                    btnSewaUnit.IconChar = FontAwesome.Sharp.IconChar.CarSide
                    btnSewaUnit.Text = " Pilih Unit"
            End Select
        End If
        ModTheme.PusatkanIsiTombol(btnSewaUnit)
    End Sub

    Private Sub lblRiwayatUnit_Click(sender As Object, e As EventArgs) Handles lblRiwayatUnit.Click
        If vehicleIdTerpilih <= 0 Then Return

        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_riwayat_kendaraan", New Dictionary(Of String, Object) From {
                {"p_vehicle_id", vehicleIdTerpilih}
            })
            ModHelper.TampilkanPopupRiwayatSewa(
                $"Riwayat Transaksi - {namaUnitTerpilih}",
                $"Unit: {platUnitTerpilih}",
                "Pelanggan",
                dt,
                Me
            )
        Catch ex As Exception
            MessageBox.Show("Gagal memuat riwayat transaksi kendaraan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSewaUnit_SizeChanged(sender As Object, e As EventArgs) Handles btnSewaUnit.SizeChanged
        ModTheme.PusatkanIsiTombol(btnSewaUnit)
    End Sub

    Private Sub dgvKendaraan_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvKendaraan.CellFormatting
        If e.RowIndex < 0 OrElse e.Value Is Nothing OrElse IsDBNull(e.Value) Then Return

        Dim namaKolom As String = dgvKendaraan.Columns(e.ColumnIndex).Name
        If namaKolom = "daily_rate" Then
            Dim nominal As Decimal = ModHelper.ToSafeDecimal(e.Value)
            e.Value = ModHelper.FormatRupiah(nominal)
            e.FormattingApplied = True
        ElseIf namaKolom = "status" AndAlso e.CellStyle IsNot Nothing Then
            Dim statusTeks As String = Convert.ToString(e.Value)
            e.CellStyle.Font = ModTheme.FontGridBold

            Select Case statusTeks
                Case "Available"
                    e.CellStyle.ForeColor = ModTheme.ColorSuccess
                Case "Rented"
                    e.CellStyle.ForeColor = ModTheme.ColorAccent
                Case "Reserved"
                    e.CellStyle.ForeColor = ModTheme.ColorWarning
                Case "Maintenance"
                    e.CellStyle.ForeColor = ModTheme.ColorDanger
            End Select
        End If
    End Sub

    Private Sub dgvKendaraan_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvKendaraan.CellPainting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvKendaraan.Columns(e.ColumnIndex).Name = "status" Then
            ModTheme.GambarPilStatusGrid(dgvKendaraan, e)
        End If
    End Sub

    Private Sub txtCariKendaraan_TextChanged(sender As Object, e As EventArgs) Handles txtCariKendaraan.TextChanged
        If sedangMemuatFilter Then Return
        MuatDataKendaraan()
    End Sub

    Private Sub cboFilterKategori_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterKategori.SelectedIndexChanged
        If sedangMemuatFilter Then Return
        MuatDataKendaraan()
    End Sub

    Private Sub cboFilterStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterStatus.SelectedIndexChanged
        If sedangMemuatFilter Then Return
        MuatDataKendaraan()
    End Sub

    Private Sub btnRefreshKendaraan_Click(sender As Object, e As EventArgs) Handles btnRefreshKendaraan.Click
        MuatDataKendaraan()
    End Sub

    Private Sub btnTambahKendaraan_Click(sender As Object, e As EventArgs) Handles btnTambahKendaraan.Click
        If Not ModSession.IsAdmin() Then Return

        Using dlg As New FrmVehicleDialog()
            dlg.vehicleId = 0
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataKendaraan()
            End If
        End Using
    End Sub

    Private Sub btnEditKendaraan_Click(sender As Object, e As EventArgs) Handles btnEditKendaraan.Click
        If Not ModSession.IsAdmin() Then Return

        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvKendaraan)
        If baris Is Nothing OrElse Not dgvKendaraan.Columns.Contains("vehicle_id") Then
            MessageBox.Show("Pilih unit kendaraan yang ingin diubah terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idTerpilih As Integer = ModHelper.ToSafeInteger(baris.Cells("vehicle_id").Value)
        If idTerpilih <= 0 Then Return

        Using dlg As New FrmVehicleDialog()
            dlg.vehicleId = idTerpilih
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataKendaraan()
            End If
        End Using
    End Sub

    Private Sub btnHapusKendaraan_Click(sender As Object, e As EventArgs) Handles btnHapusKendaraan.Click
        If Not ModSession.IsAdmin() Then Return

        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvKendaraan)
        If baris Is Nothing OrElse Not dgvKendaraan.Columns.Contains("vehicle_id") Then
            MessageBox.Show("Pilih unit kendaraan yang ingin dihapus terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idTerpilih As Integer = ModHelper.ToSafeInteger(baris.Cells("vehicle_id").Value)
        If idTerpilih <= 0 Then Return
        Dim platTerpilih As String = Convert.ToString(baris.Cells("plate_number").Value)

        Dim konfirmasi As DialogResult = MessageBox.Show(
            $"Apakah Anda yakin ingin menghapus kendaraan dengan plat nomor {platTerpilih}?",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi <> DialogResult.Yes Then Return

        Try
            Using doc As JsonDocument = SupabaseApi.CallRpcObject("rpc_hapus_kendaraan", New Dictionary(Of String, Object) From {
                {"p_vehicle_id", idTerpilih}
            })
                Dim root As JsonElement = doc.RootElement
                Dim terhapus As Boolean = False
                Dim elDel As JsonElement
                If root.TryGetProperty("deleted", elDel) AndAlso elDel.ValueKind = JsonValueKind.True Then
                    terhapus = True
                End If

                If Not terhapus Then
                    Dim jumlahSewa As Integer = 0
                    Dim jumlahBiaya As Integer = 0
                    Dim elSewa As JsonElement
                    Dim elBiaya As JsonElement
                    If root.TryGetProperty("rental_count", elSewa) AndAlso elSewa.ValueKind = JsonValueKind.Number Then
                        elSewa.TryGetInt32(jumlahSewa)
                    End If
                    If root.TryGetProperty("expense_count", elBiaya) AndAlso elBiaya.ValueKind = JsonValueKind.Number Then
                        elBiaya.TryGetInt32(jumlahBiaya)
                    End If
                    MessageBox.Show(
                        $"Kendaraan {platTerpilih} tidak dapat dihapus karena sudah memiliki riwayat transaksi sewa ({jumlahSewa}) atau riwayat biaya operasional ({jumlahBiaya}).",
                        "Penghapusan Ditolak",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )
                    Return
                End If
            End Using

            MuatDataKendaraan()
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus kendaraan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
