Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Text.Json

Public Class UcRentals
    Private sedangMemuatFilter As Boolean = False
    Private barisStrukTerpilih As DataRow = Nothing
    Private modeCetakSaatIni As String = "STRUK"

    Private Sub UcRentals_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ModTheme.StyleDataGridView(dgvTransaksi)
        dgvTransaksi.ShowCellToolTips = True

        btnSewaBaru.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnProsesKembali.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 245, 239)
        btnPerpanjangSewa.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        btnBayarSisa.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        btnCetakDokumen.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        btnBatalkanSewa.FlatAppearance.MouseOverBackColor = ModTheme.ColorDangerSoft
        btnRefreshSewa.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground

        AturHakAksesRole()
        ModTheme.PasangToolbarResponsif(pnlToolbar, flpFilterKiri, flpTombolAksi)

        sedangMemuatFilter = True
        cboFilterStatusSewa.SelectedIndex = 0
        sedangMemuatFilter = False

        MuatDataTransaksi()
    End Sub

    Private Sub AturHakAksesRole()
        ' Pembatalan reservasi (Reserved) diizinkan untuk Admin maupun Petugas;
        ' pembatalan sewa berjalan (Active) tetap dibatasi hanya Admin di PerbaruiStatusTombolAksi.
        btnBatalkanSewa.Visible = True
    End Sub

    Public Sub MuatDataTransaksi()
        Try
            Dim kataKunci As String = txtCariSewa.Text.Trim()
            Dim statFilter As String = If(cboFilterStatusSewa.SelectedIndex > 0, Convert.ToString(cboFilterStatusSewa.SelectedItem), String.Empty)

            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_daftar_transaksi", New Dictionary(Of String, Object) From {
                {"p_cari", kataKunci},
                {"p_status", statFilter}
            })
            Dim jumlahAktif As Integer = 0
            Dim jumlahTerlambat As Integer = 0
            Dim totalSisaAktif As Decimal = 0D

            For Each row As DataRow In dt.Rows
                Dim statusBaris As String = Convert.ToString(row("status"))
                If String.Equals(statusBaris, "Active", StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(statusBaris, "Reserved", StringComparison.OrdinalIgnoreCase) Then
                    jumlahAktif += 1
                    totalSisaAktif += ModHelper.ToSafeDecimal(row("remaining_balance"))
                    If String.Equals(statusBaris, "Active", StringComparison.OrdinalIgnoreCase) AndAlso
                       ModHelper.ToSafeDateTime(row("end_date")).Date < DateTime.Today Then
                        jumlahTerlambat += 1
                    End If
                End If
            Next

            lblRingkasanSewa.Text = $"{dt.Rows.Count} transaksi  |  Aktif: {jumlahAktif}  |  Terlambat: {jumlahTerlambat}  |  Sisa Tagihan: {ModHelper.FormatRupiah(totalSisaAktif)}"

            dgvTransaksi.DataSource = dt

            AturKolomGrid()
            PerbaruiStatusTombolAksi()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data transaksi sewa:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AturKolomGrid()
        If dgvTransaksi.Columns.Contains("rental_id") Then
            dgvTransaksi.Columns("rental_id").Visible = False
        End If
        If dgvTransaksi.Columns.Contains("start_date") Then
            dgvTransaksi.Columns("start_date").Visible = False
        End If
        If dgvTransaksi.Columns.Contains("end_date") Then
            dgvTransaksi.Columns("end_date").Visible = False
        End If

        If dgvTransaksi.Columns.Contains("rental_code") Then
            dgvTransaksi.Columns("rental_code").HeaderText = "Kode Sewa"
            dgvTransaksi.Columns("rental_code").MinimumWidth = 128
            dgvTransaksi.Columns("rental_code").FillWeight = 15
            ModTheme.AturRataKiriKolom(dgvTransaksi, "rental_code")
        End If
        If dgvTransaksi.Columns.Contains("customer_name") Then
            dgvTransaksi.Columns("customer_name").HeaderText = "Pelanggan"
            dgvTransaksi.Columns("customer_name").MinimumWidth = 120
            dgvTransaksi.Columns("customer_name").FillWeight = 16
            ModTheme.AturRataKiriKolom(dgvTransaksi, "customer_name")
        End If
        If dgvTransaksi.Columns.Contains("vehicle_info") Then
            dgvTransaksi.Columns("vehicle_info").HeaderText = "Unit Kendaraan"
            dgvTransaksi.Columns("vehicle_info").MinimumWidth = 155
            dgvTransaksi.Columns("vehicle_info").FillWeight = 20
            ModTheme.AturRataKiriKolom(dgvTransaksi, "vehicle_info")
        End If
        If dgvTransaksi.Columns.Contains("driver_info") Then
            dgvTransaksi.Columns("driver_info").HeaderText = "Sopir / Layanan"
            dgvTransaksi.Columns("driver_info").MinimumWidth = 112
            dgvTransaksi.Columns("driver_info").FillWeight = 13
            ModTheme.AturRataKiriKolom(dgvTransaksi, "driver_info")
        End If
        If dgvTransaksi.Columns.Contains("rental_period") Then
            dgvTransaksi.Columns("rental_period").HeaderText = "Periode Sewa"
            dgvTransaksi.Columns("rental_period").MinimumWidth = 124
            dgvTransaksi.Columns("rental_period").FillWeight = 14
            ModTheme.AturRataTengahKolom(dgvTransaksi, "rental_period")
        End If
        If dgvTransaksi.Columns.Contains("total_rent_cost") Then
            dgvTransaksi.Columns("total_rent_cost").HeaderText = "Total Biaya"
            dgvTransaksi.Columns("total_rent_cost").MinimumWidth = 112
            dgvTransaksi.Columns("total_rent_cost").FillWeight = 12
            ModTheme.AturRataKananKolom(dgvTransaksi, "total_rent_cost")
        End If
        If dgvTransaksi.Columns.Contains("remaining_balance") Then
            dgvTransaksi.Columns("remaining_balance").HeaderText = "Sisa Tagihan"
            dgvTransaksi.Columns("remaining_balance").MinimumWidth = 112
            dgvTransaksi.Columns("remaining_balance").FillWeight = 12
            ModTheme.AturRataKananKolom(dgvTransaksi, "remaining_balance")
        End If
        If dgvTransaksi.Columns.Contains("status") Then
            dgvTransaksi.Columns("status").HeaderText = "Status"
            dgvTransaksi.Columns("status").MinimumWidth = 118
            dgvTransaksi.Columns("status").FillWeight = 11
            ModTheme.AturRataTengahKolom(dgvTransaksi, "status")
        End If
    End Sub

    Private Sub dgvTransaksi_SelectionChanged(sender As Object, e As EventArgs) Handles dgvTransaksi.SelectionChanged
        PerbaruiStatusTombolAksi()
    End Sub

    Private Sub dgvTransaksi_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTransaksi.CellClick
        PerbaruiStatusTombolAksi()
    End Sub

    Private Sub PerbaruiStatusTombolAksi()
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvTransaksi)
        If baris Is Nothing OrElse Not dgvTransaksi.Columns.Contains("status") Then
            btnProsesKembali.Text = " Proses Kembali"
            btnProsesKembali.IconChar = FontAwesome.Sharp.IconChar.RotateLeft
            ModTheme.AturTombolOutlineSukses(btnProsesKembali, False)
            btnBayarSisa.Text = " Bayar Sisa"
            btnBayarSisa.IconChar = FontAwesome.Sharp.IconChar.SackDollar
            AturTombolOutlineNetral(btnPerpanjangSewa, False)
            AturTombolOutlineNetral(btnBayarSisa, False)
            AturTombolOutlineNetral(btnCetakDokumen, False)
            ModTheme.AturTombolSoftDanger(btnBatalkanSewa, False)
            mnuCtxAmbilUnit.Visible = False
            mnuCtxProsesKembali.Enabled = False
            mnuCtxPerpanjangSewa.Enabled = False
            mnuCtxBayarSisa.Text = "Bayar Sisa && Riwayat Pembayaran"
            mnuCtxBayarSisa.Enabled = False
            mnuCtxWhatsApp.Enabled = False
            mnuCtxBatalkanSewa.Visible = False
            mnuCtxCetakStruk.Enabled = False
            mnuCtxCetakBast.Enabled = False
            Return
        End If

        Dim statusTeks As String = Convert.ToString(baris.Cells("status").Value)
        Dim adalahReserved As Boolean = String.Equals(statusTeks, "Reserved", StringComparison.OrdinalIgnoreCase)
        Dim adalahActive As Boolean = String.Equals(statusTeks, "Active", StringComparison.OrdinalIgnoreCase)
        Dim masihAktif As Boolean = adalahActive OrElse adalahReserved
        Dim bolehBatalkan As Boolean = adalahReserved OrElse (adalahActive AndAlso ModSession.IsAdmin())

        Dim sisaTagihan As Decimal = 0D
        If dgvTransaksi.Columns.Contains("remaining_balance") Then
            sisaTagihan = ModHelper.ToSafeDecimal(baris.Cells("remaining_balance").Value)
        End If
        Dim bisaBayarSisa As Boolean = masihAktif AndAlso (sisaTagihan > 0D)

        If bisaBayarSisa Then
            btnBayarSisa.Text = " Bayar Sisa"
            btnBayarSisa.IconChar = FontAwesome.Sharp.IconChar.SackDollar
            mnuCtxBayarSisa.Text = "Bayar Sisa && Riwayat Pembayaran"
        Else
            btnBayarSisa.Text = " Riwayat Bayar"
            btnBayarSisa.IconChar = FontAwesome.Sharp.IconChar.Receipt
            mnuCtxBayarSisa.Text = "Lihat Riwayat Pembayaran"
        End If

        AturTombolOutlineNetral(btnPerpanjangSewa, adalahActive)
        AturTombolOutlineNetral(btnBayarSisa, True)
        AturTombolOutlineNetral(btnCetakDokumen, True)

        If adalahReserved Then
            btnProsesKembali.Text = " Ambil Unit"
            btnProsesKembali.IconChar = FontAwesome.Sharp.IconChar.Key
            ModTheme.AturTombolOutlineSukses(btnProsesKembali, True)
        Else
            btnProsesKembali.Text = " Proses Kembali"
            btnProsesKembali.IconChar = FontAwesome.Sharp.IconChar.RotateLeft
            ModTheme.AturTombolOutlineSukses(btnProsesKembali, adalahActive)
        End If

        ModTheme.AturTombolSoftDanger(btnBatalkanSewa, bolehBatalkan)

        mnuCtxAmbilUnit.Visible = adalahReserved
        mnuCtxProsesKembali.Enabled = adalahActive
        mnuCtxPerpanjangSewa.Enabled = adalahActive
        mnuCtxBayarSisa.Enabled = True
        mnuCtxWhatsApp.Enabled = True
        mnuCtxBatalkanSewa.Visible = bolehBatalkan
        mnuCtxCetakStruk.Enabled = True
        mnuCtxCetakBast.Enabled = True
    End Sub

    Private Sub AturTombolOutlineNetral(btn As RoundedButton, aktif As Boolean)
        btn.Enabled = aktif
        If aktif Then
            btn.BackColor = ModTheme.ColorCard
            btn.BorderColor = ModTheme.ColorInputBorder
            btn.ForeColor = ModTheme.ColorTextPrimary
            btn.IconColor = ModTheme.ColorTextPrimary
        Else
            btn.BackColor = ModTheme.ColorBackground
            btn.BorderColor = ModTheme.ColorBorder
            btn.ForeColor = ModTheme.ColorSidebarMuted
            btn.IconColor = ModTheme.ColorSidebarMuted
        End If
    End Sub

    Private Sub btnCetakDokumen_Click(sender As Object, e As EventArgs) Handles btnCetakDokumen.Click
        PerbaruiStatusTombolAksi()
        cmsCetakDokumen.Show(btnCetakDokumen, New Point(0, btnCetakDokumen.Height + 4))
    End Sub

    Private Sub dgvTransaksi_MouseDown(sender As Object, e As MouseEventArgs) Handles dgvTransaksi.MouseDown
        If e.Button <> MouseButtons.Right Then Return
        Dim hit As DataGridView.HitTestInfo = dgvTransaksi.HitTest(e.X, e.Y)
        If hit.RowIndex >= 0 Then
            dgvTransaksi.ClearSelection()
            dgvTransaksi.Rows(hit.RowIndex).Selected = True
            dgvTransaksi.CurrentCell = dgvTransaksi.Rows(hit.RowIndex).Cells("rental_code")
            PerbaruiStatusTombolAksi()
            cmsKlikKananTransaksi.Show(dgvTransaksi, e.Location)
        End If
    End Sub

    Private Sub dgvTransaksi_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvTransaksi.CellFormatting
        If e.RowIndex < 0 OrElse e.Value Is Nothing OrElse IsDBNull(e.Value) Then Return

        Dim baris As DataGridViewRow = dgvTransaksi.Rows(e.RowIndex)
        Dim terlambat As Boolean = False

        If dgvTransaksi.Columns.Contains("status") AndAlso dgvTransaksi.Columns.Contains("end_date") Then
            Dim valStatus As Object = baris.Cells("status").Value
            Dim valEndDate As Object = baris.Cells("end_date").Value
            If valStatus IsNot Nothing AndAlso Not IsDBNull(valStatus) AndAlso valEndDate IsNot Nothing AndAlso Not IsDBNull(valEndDate) Then
                Dim statusBaris As String = Convert.ToString(valStatus)
                Dim tglKembali As DateTime = ModHelper.ToSafeDateTime(valEndDate).Date
                If String.Equals(statusBaris, "Active", StringComparison.OrdinalIgnoreCase) AndAlso tglKembali < DateTime.Today Then
                    terlambat = True
                End If
            End If
        End If

        Dim namaKolom As String = dgvTransaksi.Columns(e.ColumnIndex).Name
        If namaKolom = "rental_period" Then
            If terlambat AndAlso e.CellStyle IsNot Nothing Then
                e.CellStyle.ForeColor = ModTheme.ColorDanger
                e.CellStyle.Font = ModTheme.FontGridBold
            End If
        ElseIf namaKolom = "total_rent_cost" Then
            Dim nominal As Decimal = ModHelper.ToSafeDecimal(e.Value)
            e.Value = ModHelper.FormatRupiah(nominal)
            e.FormattingApplied = True
        ElseIf namaKolom = "remaining_balance" Then
            Dim nominal As Decimal = ModHelper.ToSafeDecimal(e.Value)
            e.Value = ModHelper.FormatRupiah(nominal)
            If nominal > 0D AndAlso e.CellStyle IsNot Nothing Then
                e.CellStyle.ForeColor = ModTheme.ColorAccentHover
                e.CellStyle.Font = ModTheme.FontGridBold
            End If
            e.FormattingApplied = True
        ElseIf namaKolom = "status" AndAlso e.CellStyle IsNot Nothing Then
            Dim statusTeks As String = Convert.ToString(e.Value)
            e.CellStyle.Font = ModTheme.FontGridBold

            If terlambat Then
                e.Value = "Active (Terlambat)"
                e.CellStyle.ForeColor = ModTheme.ColorDanger
                e.FormattingApplied = True
            Else
                Select Case statusTeks
                    Case "Active"
                        e.CellStyle.ForeColor = ModTheme.ColorAccent
                    Case "Reserved"
                        e.CellStyle.ForeColor = ModTheme.ColorWarning
                    Case "Completed"
                        e.CellStyle.ForeColor = ModTheme.ColorSuccess
                    Case "Cancelled"
                        e.CellStyle.ForeColor = ModTheme.ColorDanger
                End Select
            End If
        End If
    End Sub

    Private Sub dgvTransaksi_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvTransaksi.CellPainting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvTransaksi.Columns(e.ColumnIndex).Name = "status" Then
            ModTheme.GambarPilStatusGrid(dgvTransaksi, e)
        End If
    End Sub

    Private Sub txtCariSewa_TextChanged(sender As Object, e As EventArgs) Handles txtCariSewa.TextChanged
        If sedangMemuatFilter Then Return
        MuatDataTransaksi()
    End Sub

    Private Sub cboFilterStatusSewa_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterStatusSewa.SelectedIndexChanged
        If sedangMemuatFilter Then Return
        MuatDataTransaksi()
    End Sub

    Private Sub mnuCtxRefresh_Click(sender As Object, e As EventArgs) Handles mnuCtxRefresh.Click, btnRefreshSewa.Click
        MuatDataTransaksi()
    End Sub

    Private Sub btnPerpanjangSewa_Click(sender As Object, e As EventArgs) Handles btnPerpanjangSewa.Click, mnuCtxPerpanjangSewa.Click
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvTransaksi)
        If baris Is Nothing OrElse Not dgvTransaksi.Columns.Contains("rental_id") Then
            MessageBox.Show("Pilih transaksi aktif terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim statusTeks As String = Convert.ToString(baris.Cells("status").Value)
        If Not String.Equals(statusTeks, "Active", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Hanya transaksi berstatus Active yang dapat diperpanjang masa sewanya.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idSewa As Integer = ModHelper.ToSafeInteger(baris.Cells("rental_id").Value)
        If idSewa <= 0 Then Return

        Using dlg As New FrmExtendRentalDialog(idSewa)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataTransaksi()
            End If
        End Using
    End Sub

    Private Sub btnSewaBaru_Click(sender As Object, e As EventArgs) Handles btnSewaBaru.Click
        Using dlg As New FrmRentalDialog()
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataTransaksi()
            End If
        End Using
    End Sub

    Private Sub btnProsesKembali_Click(sender As Object, e As EventArgs) Handles btnProsesKembali.Click
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvTransaksi)
        If baris Is Nothing OrElse Not dgvTransaksi.Columns.Contains("rental_id") Then
            MessageBox.Show("Pilih transaksi aktif terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim statusTeks As String = Convert.ToString(baris.Cells("status").Value)
        If String.Equals(statusTeks, "Reserved", StringComparison.OrdinalIgnoreCase) Then
            KonfirmasiPengambilanUnit()
            Return
        End If

        If Not String.Equals(statusTeks, "Active", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Hanya transaksi berstatus Active yang dapat diproses pengembaliannya.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idSewa As Integer = ModHelper.ToSafeInteger(baris.Cells("rental_id").Value)
        If idSewa <= 0 Then Return

        Using dlg As New FrmReturnDialog(idSewa)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataTransaksi()
            End If
        End Using
    End Sub

    Private Sub btnBatalkanSewa_Click(sender As Object, e As EventArgs) Handles btnBatalkanSewa.Click, mnuCtxBatalkanSewa.Click
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvTransaksi)
        If baris Is Nothing OrElse Not dgvTransaksi.Columns.Contains("rental_id") Then
            MessageBox.Show("Pilih transaksi yang ingin dibatalkan terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim statusTeks As String = Convert.ToString(baris.Cells("status").Value)
        Dim adalahReserved As Boolean = String.Equals(statusTeks, "Reserved", StringComparison.OrdinalIgnoreCase)
        Dim adalahActive As Boolean = String.Equals(statusTeks, "Active", StringComparison.OrdinalIgnoreCase)

        If Not adalahActive AndAlso Not adalahReserved Then
            MessageBox.Show("Hanya transaksi berstatus Active atau Reserved yang dapat dibatalkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If adalahActive AndAlso Not ModSession.IsAdmin() Then
            MessageBox.Show("Hanya Admin yang dapat membatalkan transaksi yang sudah berjalan (Active).", "Akses Dibatasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idSewa As Integer = ModHelper.ToSafeInteger(baris.Cells("rental_id").Value)
        If idSewa <= 0 Then Return
        Dim kodeSewa As String = Convert.ToString(baris.Cells("rental_code").Value)

        Dim jenisTeks As String = If(adalahReserved, "reservasi", "transaksi berjalan")
        Dim konfirmasi As DialogResult = MessageBox.Show(
            $"Apakah Anda yakin ingin membatalkan {jenisTeks} {kodeSewa}?" & Environment.NewLine &
            "Status armada dan jadwal kendaraan akan disesuaikan secara otomatis.",
            "Konfirmasi Pembatalan",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi <> DialogResult.Yes Then Return

        Try
            Using doc = SupabaseApi.CallRpcObject("rpc_batalkan_sewa", New Dictionary(Of String, Object) From {
                {"p_rental_id", idSewa}
            })
            End Using

            MuatDataTransaksi()
        Catch ex As Exception
            MessageBox.Show("Gagal membatalkan transaksi:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub mnuCtxAmbilUnit_Click(sender As Object, e As EventArgs) Handles mnuCtxAmbilUnit.Click
        KonfirmasiPengambilanUnit()
    End Sub

    Private Sub mnuCtxProsesKembali_Click(sender As Object, e As EventArgs) Handles mnuCtxProsesKembali.Click
        btnProsesKembali.PerformClick()
    End Sub

    Private Sub KonfirmasiPengambilanUnit()
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvTransaksi)
        If baris Is Nothing OrElse Not dgvTransaksi.Columns.Contains("rental_id") Then Return

        Dim statusTeks As String = Convert.ToString(baris.Cells("status").Value)
        If Not String.Equals(statusTeks, "Reserved", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Hanya transaksi berstatus Reserved yang dapat dikonfirmasi pengambilannya.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idSewa As Integer = ModHelper.ToSafeInteger(baris.Cells("rental_id").Value)
        Dim kodeSewa As String = Convert.ToString(baris.Cells("rental_code").Value)
        Dim namaPelanggan As String = Convert.ToString(baris.Cells("customer_name").Value)
        Dim sisaTagihan As Decimal = If(dgvTransaksi.Columns.Contains("remaining_balance"),
                                        ModHelper.ToSafeDecimal(baris.Cells("remaining_balance").Value),
                                        0D)
        If idSewa <= 0 Then Return

        If ModHelper.ProsesAmbilUnitDenganKonfirmasi(idSewa, kodeSewa, namaPelanggan, sisaTagihan, Me) Then
            MuatDataTransaksi()
        End If
    End Sub

    Private Sub btnBayarSisa_Click(sender As Object, e As EventArgs) Handles btnBayarSisa.Click, mnuCtxBayarSisa.Click
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvTransaksi)
        If baris Is Nothing OrElse Not dgvTransaksi.Columns.Contains("rental_id") Then
            MessageBox.Show("Pilih transaksi terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idSewa As Integer = ModHelper.ToSafeInteger(baris.Cells("rental_id").Value)
        If idSewa <= 0 Then Return

        Using dlg As New FrmRentalPaymentDialog(idSewa)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataTransaksi()
            End If
        End Using
    End Sub

    Private Sub mnuCtxWhatsApp_Click(sender As Object, e As EventArgs) Handles mnuCtxWhatsApp.Click
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvTransaksi)
        If baris Is Nothing OrElse Not dgvTransaksi.Columns.Contains("rental_id") Then
            MessageBox.Show("Pilih transaksi terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idSewa As Integer = ModHelper.ToSafeInteger(baris.Cells("rental_id").Value)
        If idSewa > 0 Then
            ModHelper.BukaWhatsAppTransaksi(idSewa, Me)
        End If
    End Sub

    Private Sub mnuCetakStruk_Click(sender As Object, e As EventArgs) Handles mnuCetakStruk.Click, mnuCtxCetakStruk.Click
        SiapkanDanCetakDokumen("STRUK")
    End Sub

    Private Sub mnuCetakBast_Click(sender As Object, e As EventArgs) Handles mnuCetakBast.Click, mnuCtxCetakBast.Click
        SiapkanDanCetakDokumen("BAST")
    End Sub

    Private Sub SiapkanDanCetakDokumen(modeDokumen As String)
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvTransaksi)
        If baris Is Nothing OrElse Not dgvTransaksi.Columns.Contains("rental_id") Then
            MessageBox.Show("Pilih transaksi yang ingin dicetak terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idSewa As Integer = ModHelper.ToSafeInteger(baris.Cells("rental_id").Value)
        If idSewa <= 0 Then Return

        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_detail_cetak_struk", New Dictionary(Of String, Object) From {
                {"p_rental_id", idSewa}
            })
            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data detail transaksi tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            modeCetakSaatIni = modeDokumen
            barisStrukTerpilih = dt.Rows(0)
            prdStruk.DocumentName = If(modeDokumen = "BAST", $"BAST RentFlow - {barisStrukTerpilih("rental_code")}", $"Struk RentFlow - {barisStrukTerpilih("rental_code")}")
            ppdStruk.Document = prdStruk
            ppdStruk.ShowDialog(Me)
        Catch ex As Exception
            MessageBox.Show("Gagal menyiapkan pratinjau cetak:" & Environment.NewLine & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub prdStruk_PrintPage(sender As Object, e As PrintPageEventArgs) Handles prdStruk.PrintPage
        If barisStrukTerpilih Is Nothing Then Return
        If modeCetakSaatIni = "BAST" Then
            GambarHalamanBast(e.Graphics)
            e.HasMorePages = False
            Return
        End If

        Dim g As Graphics = e.Graphics
        Dim kiri As Single = 60.0F
        Dim kanan As Single = 740.0F
        Dim y As Single = 50.0F

        Using fontHeaderUtama As New Font("Segoe UI", 18.0F, FontStyle.Bold),
              fontSubheader As New Font("Segoe UI", 10.0F, FontStyle.Regular),
              fontJudulSeksi As New Font("Segoe UI", 11.0F, FontStyle.Bold),
              fontLabel As New Font("Segoe UI", 10.0F, FontStyle.Regular),
              fontNilaiBold As New Font("Segoe UI", 10.0F, FontStyle.Bold),
              fontStempel As New Font("Segoe UI", 12.0F, FontStyle.Bold),
              kuasUtama As New SolidBrush(ModTheme.ColorTextPrimary),
              kuasSekunder As New SolidBrush(ModTheme.ColorTextSecondary),
              kuasAksen As New SolidBrush(ModTheme.ColorAccent),
              kuasSukses As New SolidBrush(ModTheme.ColorSuccess),
              penaGaris As New Pen(ModTheme.ColorBorder, 1.5F),
              penaStempel As New Pen(ModTheme.ColorSuccess, 2.5F)

            ' Header Usaha
            g.DrawString("RENTFLOW", fontHeaderUtama, kuasAksen, kiri, y)
            y += 32.0F
            g.DrawString("Sistem Manajemen Rental Kendaraan Resmi - Bukti Transaksi / Kuitansi Sewa", fontSubheader, kuasSekunder, kiri, y)
            y += 26.0F
            g.DrawLine(penaGaris, kiri, y, kanan, y)
            y += 18.0F

            Dim kodeSewa As String = Convert.ToString(barisStrukTerpilih("rental_code"))
            Dim statusSewa As String = Convert.ToString(barisStrukTerpilih("status"))
            Dim namaPelanggan As String = Convert.ToString(barisStrukTerpilih("customer_name"))
            Dim jaminanFisik As String = If(barisStrukTerpilih.Table.Columns.Contains("collateral_type") AndAlso Not IsDBNull(barisStrukTerpilih("collateral_type")),
                                            Convert.ToString(barisStrukTerpilih("collateral_type")).Trim(),
                                            "KTP Asli (Dititipkan di Toko)")
            If String.IsNullOrEmpty(jaminanFisik) Then
                jaminanFisik = "KTP Asli (Dititipkan di Toko)"
            End If
            Dim telpPelanggan As String = Convert.ToString(barisStrukTerpilih("phone_number"))
            Dim platNomor As String = Convert.ToString(barisStrukTerpilih("plate_number"))
            Dim namaUnit As String = $"{barisStrukTerpilih("brand")} {barisStrukTerpilih("model")} ({barisStrukTerpilih("category")})"
            Dim namaSopir As String = Convert.ToString(barisStrukTerpilih("driver_name")).Trim()
            Dim tarifSopir As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("driver_fee_per_day"))
            Dim infoLayanan As String = If(String.IsNullOrEmpty(namaSopir), "Lepas Kunci", $"Dengan Sopir: {namaSopir} (+{ModHelper.FormatRupiah(tarifSopir)}/hari)")
            Dim tglMulai As DateTime = ModHelper.ToSafeDateTime(barisStrukTerpilih("start_date"))
            Dim tglSelesai As DateTime = ModHelper.ToSafeDateTime(barisStrukTerpilih("end_date"))
            Dim durasi As Integer = ModHelper.ToSafeInteger(barisStrukTerpilih("duration_days"))
            Dim tarifHarian As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("daily_rate_snapshot"))
            Dim totalBiaya As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("total_rent_cost"))
            Dim dpDibayar As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("dp_paid"))
            Dim sisaTagihan As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("remaining_balance"))
            Dim petugas As String = Convert.ToString(barisStrukTerpilih("officer_name"))

            ' Info Transaksi & Tanggal Cetak
            g.DrawString("Kode Transaksi", fontLabel, kuasSekunder, kiri, y)
            g.DrawString(": " & kodeSewa, fontNilaiBold, kuasUtama, kiri + 185.0F, y)
            g.DrawString("Tanggal Cetak : " & DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fontLabel, kuasSekunder, kanan - 240.0F, y)
            y += 24.0F

            g.DrawString("Status Transaksi", fontLabel, kuasSekunder, kiri, y)
            g.DrawString(": " & statusSewa, fontNilaiBold, kuasAksen, kiri + 185.0F, y)
            y += 30.0F

            ' Data Pelanggan & Unit Kendaraan
            g.DrawString("DATA PELANGGAN & UNIT KENDARAAN", fontJudulSeksi, kuasUtama, kiri, y)
            y += 24.0F
            g.DrawLine(penaGaris, kiri, y, kanan, y)
            y += 14.0F

            g.DrawString("Nama Pelanggan", fontLabel, kuasSekunder, kiri, y)
            g.DrawString(": " & namaPelanggan, fontNilaiBold, kuasUtama, kiri + 185.0F, y)
            y += 24.0F

            g.DrawString("Nomor Telepon", fontLabel, kuasSekunder, kiri, y)
            g.DrawString(": " & telpPelanggan, fontLabel, kuasUtama, kiri + 185.0F, y)
            y += 24.0F

            g.DrawString("Jaminan Fisik", fontLabel, kuasSekunder, kiri, y)
            g.DrawString(": " & jaminanFisik, fontNilaiBold, kuasUtama, kiri + 185.0F, y)
            y += 24.0F

            g.DrawString("Unit Kendaraan", fontLabel, kuasSekunder, kiri, y)
            g.DrawString($": {platNomor} - {namaUnit}", fontNilaiBold, kuasUtama, kiri + 185.0F, y)
            y += 24.0F

            g.DrawString("Layanan Sopir", fontLabel, kuasSekunder, kiri, y)
            g.DrawString(": " & infoLayanan, fontLabel, kuasUtama, kiri + 185.0F, y)
            y += 24.0F

            g.DrawString("Periode Sewa", fontLabel, kuasSekunder, kiri, y)
            g.DrawString($": {tglMulai:dd/MM/yyyy} s.d. {tglSelesai:dd/MM/yyyy} ({durasi} Hari)", fontNilaiBold, kuasUtama, kiri + 185.0F, y)
            y += 34.0F

            Dim sudahSelesai As Boolean = String.Equals(statusSewa, "Completed", StringComparison.OrdinalIgnoreCase) AndAlso
                                          Not IsDBNull(barisStrukTerpilih("return_id"))

            If sudahSelesai Then
                Dim tglKembaliAktual As DateTime = ModHelper.ToSafeDateTime(barisStrukTerpilih("actual_return_date"))
                Dim hariTelat As Integer = ModHelper.ToSafeInteger(barisStrukTerpilih("late_days"))
                Dim dendaTelat As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("late_fee"))
                Dim biayaKerusakan As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("damage_fee"))
                Dim kondisiUnit As String = Convert.ToString(barisStrukTerpilih("vehicle_condition"))
                Dim totalPelunasanAkhir As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("final_settled_amount"))

                g.DrawString("RINCIAN BIAYA SEWA & PENGEMBALIAN", fontJudulSeksi, kuasUtama, kiri, y)
                y += 24.0F
                g.DrawLine(penaGaris, kiri, y, kanan, y)
                y += 14.0F

                g.DrawString("Tarif Sewa per Hari", fontLabel, kuasSekunder, kiri, y)
                g.DrawString(": " & ModHelper.FormatRupiah(tarifHarian), fontLabel, kuasUtama, kiri + 185.0F, y)
                y += 24.0F

                g.DrawString("Total Biaya Sewa Awal", fontLabel, kuasSekunder, kiri, y)
                g.DrawString(": " & ModHelper.FormatRupiah(totalBiaya), fontNilaiBold, kuasUtama, kiri + 185.0F, y)
                y += 24.0F

                g.DrawString("Pembayaran Awal (DP)", fontLabel, kuasSekunder, kiri, y)
                g.DrawString(": " & ModHelper.FormatRupiah(dpDibayar), fontLabel, kuasUtama, kiri + 185.0F, y)
                y += 24.0F

                g.DrawString("Tanggal Kembali Aktual", fontLabel, kuasSekunder, kiri, y)
                g.DrawString(": " & tglKembaliAktual.ToString("dd/MM/yyyy"), fontNilaiBold, kuasUtama, kiri + 185.0F, y)
                y += 24.0F

                g.DrawString("Keterlambatan", fontLabel, kuasSekunder, kiri, y)
                g.DrawString($": {hariTelat} Hari", fontLabel, kuasUtama, kiri + 185.0F, y)
                y += 24.0F

                g.DrawString("Denda Keterlambatan", fontLabel, kuasSekunder, kiri, y)
                g.DrawString(": " & ModHelper.FormatRupiah(dendaTelat), fontLabel, kuasUtama, kiri + 185.0F, y)
                y += 24.0F

                g.DrawString("Biaya Kerusakan", fontLabel, kuasSekunder, kiri, y)
                g.DrawString(": " & ModHelper.FormatRupiah(biayaKerusakan), fontLabel, kuasUtama, kiri + 185.0F, y)
                y += 24.0F

                g.DrawString("Kondisi Unit Kembali", fontLabel, kuasSekunder, kiri, y)
                g.DrawString(": " & kondisiUnit, fontLabel, kuasUtama, kiri + 185.0F, y)
                y += 24.0F

                g.DrawString("Total Pelunasan Akhir", fontLabel, kuasSekunder, kiri, y)
                g.DrawString(": " & ModHelper.FormatRupiah(totalPelunasanAkhir), fontNilaiBold, kuasSukses, kiri + 185.0F, y)
                y += 16.0F

                ' Kotak Stempel STATUS: LUNAS
                Dim rectStempel As New RectangleF(kanan - 190.0F, y - 60.0F, 180.0F, 44.0F)
                g.DrawRectangle(penaStempel, rectStempel.X, rectStempel.Y, rectStempel.Width, rectStempel.Height)
                Using formatTengah As New StringFormat() With {
                    .Alignment = StringAlignment.Center,
                    .LineAlignment = StringAlignment.Center
                }
                    g.DrawString("STATUS: LUNAS", fontStempel, kuasSukses, rectStempel, formatTengah)
                End Using
                y += 24.0F
            Else
                g.DrawString("RINCIAN BIAYA SEWA", fontJudulSeksi, kuasUtama, kiri, y)
                y += 24.0F
                g.DrawLine(penaGaris, kiri, y, kanan, y)
                y += 14.0F

                g.DrawString("Tarif Sewa per Hari", fontLabel, kuasSekunder, kiri, y)
                g.DrawString(": " & ModHelper.FormatRupiah(tarifHarian), fontLabel, kuasUtama, kiri + 185.0F, y)
                y += 24.0F

                Dim kodePromoStruk As String = Convert.ToString(barisStrukTerpilih("promo_code")).Trim()
                Dim diskonPromoStruk As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("discount_amount"))
                If Not String.IsNullOrEmpty(kodePromoStruk) AndAlso diskonPromoStruk > 0D Then
                    g.DrawString($"Diskon Promo ({kodePromoStruk})", fontLabel, kuasSekunder, kiri, y)
                    g.DrawString(": - " & ModHelper.FormatRupiah(diskonPromoStruk), fontNilaiBold, kuasSukses, kiri + 185.0F, y)
                    y += 24.0F
                End If

                g.DrawString("Total Biaya Sewa", fontLabel, kuasSekunder, kiri, y)
                g.DrawString(": " & ModHelper.FormatRupiah(totalBiaya), fontNilaiBold, kuasUtama, kiri + 185.0F, y)
                y += 24.0F

                g.DrawString("Pembayaran Awal (DP)", fontLabel, kuasSekunder, kiri, y)
                g.DrawString(": " & ModHelper.FormatRupiah(dpDibayar), fontLabel, kuasUtama, kiri + 185.0F, y)
                y += 24.0F

                g.DrawString("Sisa Tagihan", fontLabel, kuasSekunder, kiri, y)
                g.DrawString(": " & ModHelper.FormatRupiah(sisaTagihan), fontNilaiBold, kuasAksen, kiri + 185.0F, y)
                y += 34.0F
            End If

            g.DrawLine(penaGaris, kiri, y, kanan, y)
            y += 28.0F

            ' Tanda Tangan
            g.DrawString("Penyewa / Pelanggan,", fontLabel, kuasSekunder, kiri + 30.0F, y)
            g.DrawString("Petugas Operasional,", fontLabel, kuasSekunder, kanan - 210.0F, y)
            y += 70.0F

            g.DrawString($"( {namaPelanggan} )", fontNilaiBold, kuasUtama, kiri + 20.0F, y)
            g.DrawString($"( {petugas} )", fontNilaiBold, kuasUtama, kanan - 220.0F, y)
        End Using

        e.HasMorePages = False
    End Sub

    Private Sub GambarHalamanBast(g As Graphics)
        Dim kiri As Single = 60.0F
        Dim kanan As Single = 740.0F
        Dim lebar As Single = kanan - kiri
        Dim y As Single = 48.0F

        Dim kodeSewa As String = Convert.ToString(barisStrukTerpilih("rental_code"))
        Dim namaPelanggan As String = Convert.ToString(barisStrukTerpilih("customer_name"))
        Dim jaminanFisik As String = If(barisStrukTerpilih.Table.Columns.Contains("collateral_type") AndAlso Not IsDBNull(barisStrukTerpilih("collateral_type")),
                                        Convert.ToString(barisStrukTerpilih("collateral_type")).Trim(),
                                        "KTP Asli (Dititipkan di Toko)")
        If String.IsNullOrEmpty(jaminanFisik) Then
            jaminanFisik = "KTP Asli (Dititipkan di Toko)"
        End If
        Dim telpPelanggan As String = Convert.ToString(barisStrukTerpilih("phone_number"))
        Dim alamatPelanggan As String = Convert.ToString(barisStrukTerpilih("customer_address"))
        Dim platNomor As String = Convert.ToString(barisStrukTerpilih("plate_number"))
        Dim merekModel As String = $"{barisStrukTerpilih("brand")} {barisStrukTerpilih("model")}"
        Dim kategoriUnit As String = Convert.ToString(barisStrukTerpilih("category"))
        Dim tahunUnit As String = Convert.ToString(barisStrukTerpilih("manufacture_year"))
        Dim transmisiUnit As String = Convert.ToString(barisStrukTerpilih("transmission"))
        Dim dendaPerHari As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("late_fee_per_day"))
        Dim tglMulai As DateTime = ModHelper.ToSafeDateTime(barisStrukTerpilih("start_date"))
        Dim tglSelesai As DateTime = ModHelper.ToSafeDateTime(barisStrukTerpilih("end_date"))
        Dim durasi As Integer = ModHelper.ToSafeInteger(barisStrukTerpilih("duration_days"))
        Dim tarifHarian As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("daily_rate_snapshot"))
        Dim totalBiaya As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("total_rent_cost"))
        Dim dpDibayar As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("total_paid_actual"))
        Dim sisaTagihan As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("remaining_balance"))
        Dim petugas As String = Convert.ToString(barisStrukTerpilih("officer_name"))
        Dim namaSopir As String = Convert.ToString(barisStrukTerpilih("driver_name")).Trim()
        Dim tarifSopir As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("driver_fee_per_day"))
        Dim infoLayananBast As String = If(String.IsNullOrEmpty(namaSopir), "Lepas Kunci", $"Dengan Sopir: {namaSopir} (+{ModHelper.FormatRupiah(tarifSopir)}/hari)")

        Using fontBrand As New Font("Segoe UI", 17.0F, FontStyle.Bold),
              fontJudulDoc As New Font("Segoe UI", 12.0F, FontStyle.Bold),
              fontSeksi As New Font("Segoe UI", 10.0F, FontStyle.Bold),
              fontLabel As New Font("Segoe UI", 9.5F, FontStyle.Regular),
              fontBold As New Font("Segoe UI", 9.5F, FontStyle.Bold),
              fontKecil As New Font("Segoe UI", 8.75F, FontStyle.Regular),
              kuasUtama As New SolidBrush(ModTheme.ColorTextPrimary),
              kuasSekunder As New SolidBrush(ModTheme.ColorTextSecondary),
              kuasAksen As New SolidBrush(ModTheme.ColorAccent),
              kuasKotakHeader As New SolidBrush(Color.FromArgb(241, 243, 246)),
              penaTebal As New Pen(ModTheme.ColorTextPrimary, 2.0F),
              penaGaris As New Pen(ModTheme.ColorBorder, 1.2F),
              formatKanan As New StringFormat() With {.Alignment = StringAlignment.Far}

            g.DrawString("RENTFLOW", fontBrand, kuasAksen, kiri, y)
            g.DrawString($"No. Dokumen: {kodeSewa}", fontBold, kuasUtama, New RectangleF(kiri, y + 6.0F, lebar, 20.0F), formatKanan)
            y += 28.0F

            g.DrawString("BERITA ACARA SERAH TERIMA & PERJANJIAN SEWA KENDARAAN", fontJudulDoc, kuasUtama, kiri, y)
            y += 22.0F
            g.DrawString($"Tanggal Cetak: {DateTime.Now:dd/MM/yyyy HH:mm}   |   Petugas: {petugas}", fontKecil, kuasSekunder, kiri, y)
            y += 20.0F
            g.DrawLine(penaTebal, kiri, y, kanan, y)
            y += 16.0F

            ' Seksi I: Identitas Penyewa
            g.FillRectangle(kuasKotakHeader, kiri, y, lebar, 24.0F)
            g.DrawString("I. IDENTITAS PENYEWA (PIHAK KEDUA)", fontSeksi, kuasUtama, kiri + 8.0F, y + 3.0F)
            y += 32.0F

            g.DrawString("Nama Lengkap", fontLabel, kuasSekunder, kiri, y)
            g.DrawString(": " & namaPelanggan, fontBold, kuasUtama, kiri + 165.0F, y)
            y += 22.0F

            g.DrawString("Nomor Telepon", fontLabel, kuasSekunder, kiri, y)
            g.DrawString(": " & telpPelanggan, fontLabel, kuasUtama, kiri + 165.0F, y)
            y += 22.0F

            g.DrawString("Jaminan Fisik", fontLabel, kuasSekunder, kiri, y)
            g.DrawString(": " & jaminanFisik, fontBold, kuasUtama, kiri + 165.0F, y)
            y += 22.0F

            g.DrawString("Alamat", fontLabel, kuasSekunder, kiri, y)
            Dim rectAlamat As New RectangleF(kiri + 165.0F, y, lebar - 165.0F, 38.0F)
            g.DrawString(": " & If(String.IsNullOrWhiteSpace(alamatPelanggan), "-", alamatPelanggan), fontLabel, kuasUtama, rectAlamat)
            y += 42.0F

            ' Seksi II: Data Kendaraan & Rincian Sewa
            g.FillRectangle(kuasKotakHeader, kiri, y, lebar, 24.0F)
            g.DrawString("II. IDENTITAS UNIT KENDARAAN & KETENTUAN BIAYA", fontSeksi, kuasUtama, kiri + 8.0F, y + 3.0F)
            y += 32.0F

            g.DrawString("Unit / Plat Nomor", fontLabel, kuasSekunder, kiri, y)
            g.DrawString($": {platNomor} - {merekModel} ({kategoriUnit})", fontBold, kuasUtama, kiri + 165.0F, y)
            y += 22.0F

            g.DrawString("Tahun / Transmisi", fontLabel, kuasSekunder, kiri, y)
            g.DrawString($": {tahunUnit} / {transmisiUnit}", fontLabel, kuasUtama, kiri + 165.0F, y)
            y += 22.0F

            g.DrawString("Layanan Sopir", fontLabel, kuasSekunder, kiri, y)
            g.DrawString(": " & infoLayananBast, fontLabel, kuasUtama, kiri + 165.0F, y)
            y += 22.0F

            g.DrawString("Periode Sewa", fontLabel, kuasSekunder, kiri, y)
            g.DrawString($": {tglMulai:dd/MM/yyyy} s.d. {tglSelesai:dd/MM/yyyy} ({durasi} Hari)", fontBold, kuasUtama, kiri + 165.0F, y)
            y += 22.0F

            g.DrawString("Tarif Sewa / Denda", fontLabel, kuasSekunder, kiri, y)
            g.DrawString($": {ModHelper.FormatRupiah(tarifHarian)} / hari   |   Denda Telat: {ModHelper.FormatRupiah(dendaPerHari)} / hari", fontLabel, kuasUtama, kiri + 165.0F, y)
            y += 22.0F

            Dim kodePromoBast As String = Convert.ToString(barisStrukTerpilih("promo_code")).Trim()
            Dim diskonBast As Decimal = ModHelper.ToSafeDecimal(barisStrukTerpilih("discount_amount"))
            If Not String.IsNullOrEmpty(kodePromoBast) AndAlso diskonBast > 0D Then
                g.DrawString($"Diskon Promo ({kodePromoBast})", fontLabel, kuasSekunder, kiri, y)
                g.DrawString(": - " & ModHelper.FormatRupiah(diskonBast), fontBold, kuasUtama, kiri + 165.0F, y)
                y += 22.0F
            End If

            g.DrawString("Total Biaya Sewa", fontLabel, kuasSekunder, kiri, y)
            g.DrawString($": {ModHelper.FormatRupiah(totalBiaya)}   (Sudah Dibayar: {ModHelper.FormatRupiah(dpDibayar)})", fontBold, kuasUtama, kiri + 165.0F, y)
            y += 22.0F

            g.DrawString("Sisa Tagihan", fontLabel, kuasSekunder, kiri, y)
            g.DrawString(": " & ModHelper.FormatRupiah(sisaTagihan), fontBold, If(sisaTagihan > 0D, kuasAksen, kuasUtama), kiri + 165.0F, y)
            y += 32.0F

            ' Seksi III: Checklist & Ketentuan
            g.FillRectangle(kuasKotakHeader, kiri, y, lebar, 24.0F)
            g.DrawString("III. KELENGKAPAN SERAH TERIMA & KETENTUAN PENYEWAAN", fontSeksi, kuasUtama, kiri + 8.0F, y + 3.0F)
            y += 32.0F

            Dim daftarCek As String() = {"STNK Asli", "Kunci Utama", "Ban Serep & Dongkrak", "Kondisi Fisik Baik"}
            Dim xCek As Single = kiri
            For Each itemCek As String In daftarCek
                g.DrawRectangle(penaGaris, xCek, y + 2.0F, 13.0F, 13.0F)
                g.DrawString(itemCek, fontLabel, kuasUtama, xCek + 19.0F, y)
                xCek += 168.0F
            Next
            y += 28.0F

            Dim pasal As String() = {
                "1. Pihak Kedua wajib menjaga keutuhan kendaraan, surat-surat (STNK), dan perlengkapan selama masa sewa.",
                "2. Keterlambatan pengembalian melebihi jadwal di atas dikenakan denda sesuai tarif denda harian unit.",
                "3. Segala bentuk kerusakan akibat kelalaian maupun pelanggaran lalu lintas menjadi tanggung jawab Pihak Kedua.",
                "4. Kendaraan dilarang dipindahtangankan, disewakan ulang, atau digadaikan kepada pihak lain tanpa izin tertulis."
            }
            For Each teksPasal As String In pasal
                g.DrawString(teksPasal, fontKecil, kuasSekunder, New RectangleF(kiri, y, lebar, 22.0F))
                y += 22.0F
            Next

            y += 12.0F
            g.DrawLine(penaGaris, kiri, y, kanan, y)
            y += 20.0F

            g.DrawString("Menyetujui, Pihak Kedua (Penyewa),", fontLabel, kuasSekunder, kiri + 20.0F, y)
            g.DrawString("Diserahkan oleh, Pihak Pertama (RentFlow),", fontLabel, kuasSekunder, kanan - 255.0F, y)
            y += 72.0F

            g.DrawString($"( {namaPelanggan} )", fontBold, kuasUtama, kiri + 35.0F, y)
            g.DrawString($"( {petugas} )", fontBold, kuasUtama, kanan - 235.0F, y)
        End Using
    End Sub
End Class
