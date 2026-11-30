Option Strict On
Option Explicit On

Imports System.Data
Imports System.Diagnostics
Imports System.Drawing
Imports System.Text

Public Class UcCustomers
    Private sedangMemuatFilter As Boolean = False

    Private Sub UcCustomers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ModTheme.StyleDataGridView(dgvPelanggan)
        dgvPelanggan.ShowCellToolTips = True
        dgvPelanggan.Tag = "Belum ada data pelanggan yang sesuai filter."

        btnTambahPelanggan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnEditPelanggan.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        btnRefreshPelanggan.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        btnLihatRiwayat.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground

        AturHakAksesRole()
        ModTheme.PasangToolbarResponsif(pnlToolbar, flpFilterKiri, flpTombolAksi)

        sedangMemuatFilter = True
        If cboFilterPelanggan.Items.Count > 0 Then
            cboFilterPelanggan.SelectedIndex = 0
        End If
        sedangMemuatFilter = False

        MuatDataPelanggan()
    End Sub

    Private Sub dgvPelanggan_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPelanggan.CellDoubleClick
        If e.RowIndex >= 0 Then
            btnEditPelanggan.PerformClick()
        End If
    End Sub

    Private Sub AturHakAksesRole()
        If Not ModSession.IsAdmin() Then
            btnHapusPelanggan.Visible = False
        Else
            btnHapusPelanggan.Visible = True
        End If
    End Sub

    Public Sub MuatDataPelanggan()
        Try
            Dim kataKunci As String = txtCariPelanggan.Text.Trim()
            Dim filterTerpilih As String = If(cboFilterPelanggan.SelectedIndex > 0, Convert.ToString(cboFilterPelanggan.SelectedItem), String.Empty)

            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_daftar_pelanggan", New Dictionary(Of String, Object) From {
                {"p_cari", kataKunci},
                {"p_filter", filterTerpilih}
            })

            If Not dt.Columns.Contains("segment") Then
                dt.Columns.Add("segment", GetType(String))
            End If

            Dim jumlahLoyal As Integer = 0
            Dim jumlahAktif As Integer = 0
            Dim jumlahBaru As Integer = 0

            For Each row As DataRow In dt.Rows
                Dim totalSewa As Integer = ModHelper.ToSafeInteger(row("total_rentals"))
                If totalSewa >= 3 Then
                    row("segment") = "Loyal"
                    jumlahLoyal += 1
                ElseIf totalSewa > 0 Then
                    row("segment") = "Aktif"
                    jumlahAktif += 1
                Else
                    row("segment") = "Baru"
                    jumlahBaru += 1
                End If
            Next

            lblRingkasanPelanggan.Text = $"{dt.Rows.Count} pelanggan  |  Loyal: {jumlahLoyal}  |  Aktif: {jumlahAktif}  |  Baru: {jumlahBaru}"
            dgvPelanggan.DataSource = dt

            AturKolomGrid()
            PerbaruiTombolAksi()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pelanggan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AturKolomGrid()
        If dgvPelanggan.Columns.Contains("customer_id") Then
            dgvPelanggan.Columns("customer_id").Visible = False
        End If
        If dgvPelanggan.Columns.Contains("full_name") Then
            dgvPelanggan.Columns("full_name").HeaderText = "Nama Lengkap"
            dgvPelanggan.Columns("full_name").MinimumWidth = 140
            dgvPelanggan.Columns("full_name").FillWeight = 18
            ModTheme.AturRataKiriKolom(dgvPelanggan, "full_name")
        End If
        If dgvPelanggan.Columns.Contains("phone_number") Then
            dgvPelanggan.Columns("phone_number").HeaderText = "No. Telepon"
            dgvPelanggan.Columns("phone_number").MinimumWidth = 112
            dgvPelanggan.Columns("phone_number").FillWeight = 14
            ModTheme.AturRataKiriKolom(dgvPelanggan, "phone_number")
        End If
        If dgvPelanggan.Columns.Contains("email") Then
            dgvPelanggan.Columns("email").HeaderText = "Email"
            dgvPelanggan.Columns("email").MinimumWidth = 150
            dgvPelanggan.Columns("email").FillWeight = 18
            ModTheme.AturRataKiriKolom(dgvPelanggan, "email")
        End If
        If dgvPelanggan.Columns.Contains("address") Then
            dgvPelanggan.Columns("address").HeaderText = "Alamat"
            dgvPelanggan.Columns("address").MinimumWidth = 180
            dgvPelanggan.Columns("address").FillWeight = 23
            ModTheme.AturRataKiriKolom(dgvPelanggan, "address")
        End If
        If dgvPelanggan.Columns.Contains("segment") Then
            dgvPelanggan.Columns("segment").HeaderText = "Segmen"
            dgvPelanggan.Columns("segment").MinimumWidth = 88
            dgvPelanggan.Columns("segment").FillWeight = 10
            ModTheme.AturRataTengahKolom(dgvPelanggan, "segment")
        End If
        If dgvPelanggan.Columns.Contains("total_rentals") Then
            dgvPelanggan.Columns("total_rentals").HeaderText = "Sewa"
            dgvPelanggan.Columns("total_rentals").MinimumWidth = 56
            dgvPelanggan.Columns("total_rentals").FillWeight = 6
            ModTheme.AturRataKananKolom(dgvPelanggan, "total_rentals")
        End If
        If dgvPelanggan.Columns.Contains("last_rental_date") Then
            dgvPelanggan.Columns("last_rental_date").HeaderText = "Terakhir Sewa"
            dgvPelanggan.Columns("last_rental_date").MinimumWidth = 104
            dgvPelanggan.Columns("last_rental_date").FillWeight = 11
            dgvPelanggan.Columns("last_rental_date").DefaultCellStyle.NullValue = "-"
            dgvPelanggan.Columns("last_rental_date").DefaultCellStyle.Format = "dd/MM/yyyy"
            ModTheme.AturRataTengahKolom(dgvPelanggan, "last_rental_date")
        End If
    End Sub

    Private Sub PerbaruiTombolAksi()
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvPelanggan)
        Dim adaBaris As Boolean = (baris IsNot Nothing)

        AturTombolOutlineNetral(btnEditPelanggan, adaBaris)
        AturTombolOutlineNetral(btnLihatRiwayat, adaBaris)
        ModTheme.AturTombolOutlineSukses(btnChatPromoWa, adaBaris)
        If ModSession.IsAdmin() Then
            ModTheme.AturTombolSoftDanger(btnHapusPelanggan, adaBaris)
        End If

        mnuCtxEditPelanggan.Enabled = adaBaris
        mnuCtxRiwayatSewa.Enabled = adaBaris
        mnuCtxChatPromoWa.Enabled = adaBaris
    End Sub

    Private Sub AturTombolOutlineNetral(btn As RoundedButton, aktif As Boolean)
        btn.Enabled = aktif
        If aktif Then
            btn.BackColor = ModTheme.ColorCard
            btn.BorderColor = ModTheme.ColorInputBorder
            btn.ForeColor = ModTheme.ColorTextPrimary
            btn.IconColor = ModTheme.ColorTextPrimary
            btn.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        Else
            btn.BackColor = ModTheme.ColorBackground
            btn.BorderColor = ModTheme.ColorBorder
            btn.ForeColor = ModTheme.ColorSidebarMuted
            btn.IconColor = ModTheme.ColorSidebarMuted
            btn.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        End If
    End Sub

    Private Sub dgvPelanggan_SelectionChanged(sender As Object, e As EventArgs) Handles dgvPelanggan.SelectionChanged
        PerbaruiTombolAksi()
    End Sub

    Private Sub dgvPelanggan_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvPelanggan.CellFormatting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        Dim namaKolom As String = dgvPelanggan.Columns(e.ColumnIndex).Name

        If namaKolom = "last_rental_date" Then
            If e.Value Is Nothing OrElse IsDBNull(e.Value) Then
                e.Value = "-"
                e.FormattingApplied = True
            ElseIf TypeOf e.Value Is DateTime Then
                e.Value = DirectCast(e.Value, DateTime).ToString("dd/MM/yyyy")
                e.FormattingApplied = True
            End If
        ElseIf namaKolom = "email" OrElse namaKolom = "address" Then
            Dim teks As String = If(e.Value Is Nothing OrElse IsDBNull(e.Value), String.Empty, Convert.ToString(e.Value).Trim())
            If String.IsNullOrEmpty(teks) Then
                e.Value = "-"
                e.FormattingApplied = True
            End If
        End If
    End Sub

    Private Sub dgvPelanggan_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvPelanggan.CellPainting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvPelanggan.Columns(e.ColumnIndex).Name = "segment" Then
            ModTheme.GambarPilStatusGrid(dgvPelanggan, e)
        End If
    End Sub

    Private Sub dgvPelanggan_MouseDown(sender As Object, e As MouseEventArgs) Handles dgvPelanggan.MouseDown
        If e.Button <> MouseButtons.Right Then Return
        Dim hit As DataGridView.HitTestInfo = dgvPelanggan.HitTest(e.X, e.Y)
        If hit.RowIndex >= 0 Then
            dgvPelanggan.ClearSelection()
            dgvPelanggan.Rows(hit.RowIndex).Selected = True
            If dgvPelanggan.Columns.Contains("full_name") Then
                dgvPelanggan.CurrentCell = dgvPelanggan.Rows(hit.RowIndex).Cells("full_name")
            End If
            PerbaruiTombolAksi()
            cmsKlikKananPelanggan.Show(dgvPelanggan, e.Location)
        End If
    End Sub

    Private Sub btnLihatRiwayat_Click(sender As Object, e As EventArgs) Handles btnLihatRiwayat.Click, mnuCtxRiwayatSewa.Click
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvPelanggan)
        If baris Is Nothing OrElse Not dgvPelanggan.Columns.Contains("customer_id") Then
            MessageBox.Show("Pilih pelanggan terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idPel As Integer = ModHelper.ToSafeInteger(baris.Cells("customer_id").Value)
        Dim namaPel As String = If(dgvPelanggan.Columns.Contains("full_name"), Convert.ToString(baris.Cells("full_name").Value).Trim(), String.Empty)
        Dim telpPel As String = If(dgvPelanggan.Columns.Contains("phone_number"), Convert.ToString(baris.Cells("phone_number").Value).Trim(), String.Empty)
        If idPel > 0 Then
            TampilkanRiwayatSewaPelanggan(idPel, namaPel, telpPel)
        End If
    End Sub

    Private Sub btnChatPromoWa_Click(sender As Object, e As EventArgs) Handles btnChatPromoWa.Click, mnuCtxChatPromoWa.Click
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvPelanggan)
        If baris Is Nothing OrElse Not dgvPelanggan.Columns.Contains("customer_id") Then
            MessageBox.Show("Pilih pelanggan terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim namaPel As String = If(dgvPelanggan.Columns.Contains("full_name"), Convert.ToString(baris.Cells("full_name").Value).Trim(), String.Empty)
        Dim telpPel As String = If(dgvPelanggan.Columns.Contains("phone_number"), Convert.ToString(baris.Cells("phone_number").Value).Trim(), String.Empty)

        Dim nomorWa As String = ModHelper.NormalisasiNomorWhatsApp(telpPel)
        If String.IsNullOrEmpty(nomorWa) Then
            MessageBox.Show($"Nomor WhatsApp / telepon pelanggan {namaPel} belum terdaftar atau tidak valid.", "Nomor Telepon Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim sbPesan As New StringBuilder()
        sbPesan.AppendLine($"Halo *{namaPel}*,")
        sbPesan.AppendLine("Terima kasih telah mempercayakan perjalanan Anda bersama *RentFlow*.")
        sbPesan.AppendLine("Kami memiliki penawaran promo spesial sewa armada kendaraan untuk perjalanan Anda berikutnya (gunakan kode promo *HEMAT10* atau *POTONG50* saat reservasi).")
        sbPesan.Append("Silakan hubungi kami jika ingin melakukan pemesanan unit. Terima kasih!")

        Try
            Dim urlWa As String = $"https://wa.me/{nomorWa}?text={Uri.EscapeDataString(sbPesan.ToString())}"
            Process.Start(New ProcessStartInfo With {
                .FileName = urlWa,
                .UseShellExecute = True
            })
        Catch ex As Exception
            MessageBox.Show("Gagal membuka WhatsApp:" & Environment.NewLine & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvPelanggan_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPelanggan.CellClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvPelanggan.Columns(e.ColumnIndex).Name = "total_rentals" AndAlso dgvPelanggan.Columns.Contains("customer_id") Then
            Dim baris As DataGridViewRow = dgvPelanggan.Rows(e.RowIndex)
            Dim idPel As Integer = ModHelper.ToSafeInteger(baris.Cells("customer_id").Value)
            Dim namaPel As String = Convert.ToString(baris.Cells("full_name").Value)
            Dim telpPel As String = If(dgvPelanggan.Columns.Contains("phone_number"), Convert.ToString(baris.Cells("phone_number").Value), String.Empty)
            If idPel > 0 Then
                TampilkanRiwayatSewaPelanggan(idPel, namaPel, telpPel)
            End If
        End If
    End Sub

    Private Sub TampilkanRiwayatSewaPelanggan(idPelanggan As Integer, namaPelanggan As String, teleponPelanggan As String)
        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_riwayat_pelanggan", New Dictionary(Of String, Object) From {
                {"p_customer_id", idPelanggan}
            })
            Dim infoTelepon As String = If(String.IsNullOrWhiteSpace(teleponPelanggan), "-", teleponPelanggan.Trim())
            ModHelper.TampilkanPopupRiwayatSewa(
                $"Riwayat Transaksi - {namaPelanggan}",
                $"No. Telepon / WA: {infoTelepon}",
                "Unit Kendaraan",
                dt,
                Me
            )
        Catch ex As Exception
            MessageBox.Show("Gagal memuat riwayat transaksi pelanggan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txtCariPelanggan_TextChanged(sender As Object, e As EventArgs) Handles txtCariPelanggan.TextChanged
        If sedangMemuatFilter Then Return
        MuatDataPelanggan()
    End Sub

    Private Sub cboFilterPelanggan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterPelanggan.SelectedIndexChanged
        If sedangMemuatFilter Then Return
        MuatDataPelanggan()
    End Sub

    Private Sub btnRefreshPelanggan_Click(sender As Object, e As EventArgs) Handles btnRefreshPelanggan.Click, mnuCtxRefresh.Click
        MuatDataPelanggan()
    End Sub

    Private Sub btnTambahPelanggan_Click(sender As Object, e As EventArgs) Handles btnTambahPelanggan.Click
        Using dlg As New FrmCustomerDialog()
            dlg.customerId = 0
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataPelanggan()
            End If
        End Using
    End Sub

    Private Sub btnEditPelanggan_Click(sender As Object, e As EventArgs) Handles btnEditPelanggan.Click, mnuCtxEditPelanggan.Click
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvPelanggan)
        If baris Is Nothing OrElse Not dgvPelanggan.Columns.Contains("customer_id") Then
            MessageBox.Show("Pilih pelanggan yang ingin diubah terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idTerpilih As Integer = ModHelper.ToSafeInteger(baris.Cells("customer_id").Value)
        If idTerpilih <= 0 Then Return

        Using dlg As New FrmCustomerDialog()
            dlg.customerId = idTerpilih
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataPelanggan()
            End If
        End Using
    End Sub

    Private Sub btnHapusPelanggan_Click(sender As Object, e As EventArgs) Handles btnHapusPelanggan.Click
        If Not ModSession.IsAdmin() Then Return

        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvPelanggan)
        If baris Is Nothing OrElse Not dgvPelanggan.Columns.Contains("customer_id") Then
            MessageBox.Show("Pilih pelanggan yang ingin dihapus terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idTerpilih As Integer = ModHelper.ToSafeInteger(baris.Cells("customer_id").Value)
        If idTerpilih <= 0 Then Return
        Dim namaTerpilih As String = Convert.ToString(baris.Cells("full_name").Value)

        Dim konfirmasi As DialogResult = MessageBox.Show(
            $"Apakah Anda yakin ingin menghapus data pelanggan {namaTerpilih}?",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi <> DialogResult.Yes Then Return

        Try
            Using doc = SupabaseApi.CallRpcObject("rpc_hapus_pelanggan", New Dictionary(Of String, Object) From {
                {"p_customer_id", idTerpilih}
            })
                Dim root = doc.RootElement
                Dim terhapus As Boolean = False
                Dim elDel As System.Text.Json.JsonElement
                If root.TryGetProperty("deleted", elDel) AndAlso elDel.ValueKind = System.Text.Json.JsonValueKind.True Then
                    terhapus = True
                End If

                If Not terhapus Then
                    Dim jumlahSewa As Integer = 0
                    Dim elCnt As System.Text.Json.JsonElement
                    If root.TryGetProperty("rental_count", elCnt) AndAlso elCnt.ValueKind = System.Text.Json.JsonValueKind.Number Then
                        elCnt.TryGetInt32(jumlahSewa)
                    End If
                    MessageBox.Show(
                        $"Pelanggan {namaTerpilih} tidak dapat dihapus karena sudah memiliki {jumlahSewa} riwayat transaksi sewa.",
                        "Penghapusan Ditolak",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )
                    Return
                End If
            End Using

            MuatDataPelanggan()
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus data pelanggan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
