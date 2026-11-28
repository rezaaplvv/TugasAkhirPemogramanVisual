Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing

Public Class UcCustomers
    Private memilikiFotoIdentitas As Boolean = False
    Private identitasSudahDiredaksi As Boolean = False
    Private customerIdTerpilih As Integer = 0
    Private namaCustomerTerpilih As String = String.Empty
    Private nikCustomerTerpilih As String = String.Empty
    Private tipRiwayatPelanggan As New ToolTip()

    Private Sub UcCustomers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ModTheme.StyleDataGridView(dgvPelanggan)
        dgvPelanggan.ShowCellToolTips = True

        picPreviewIdentitas.BorderStyle = BorderStyle.None
        tipRiwayatPelanggan.SetToolTip(pnlInfoTotalSewa, "Klik untuk melihat riwayat sewa pelanggan")
        tipRiwayatPelanggan.SetToolTip(lblCaptionTotalSewa, "Klik untuk melihat riwayat sewa pelanggan")
        tipRiwayatPelanggan.SetToolTip(lblNilaiTotalSewa, "Klik untuk melihat riwayat sewa pelanggan")

        btnTambahPelanggan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnEditPelanggan.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        btnHapusPelanggan.FlatAppearance.MouseOverBackColor = ModTheme.ColorDangerSoft
        btnRefreshPelanggan.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        btnDetailIdentitas.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        ModTheme.PusatkanIsiTombol(btnDetailIdentitas)

        AturHakAksesRole()
        ModTheme.PasangToolbarResponsif(pnlToolbar, flpFilterKiri, flpTombolAksi)
        MuatDataPelanggan()
    End Sub

    Private Sub picPreviewIdentitas_Click(sender As Object, e As EventArgs) Handles picPreviewIdentitas.Click
        If memilikiFotoIdentitas AndAlso picPreviewIdentitas.Image IsNot Nothing Then
            ModHelper.TampilkanPratinjauFoto(picPreviewIdentitas.Image, "Pratinjau Foto Identitas (KTP/SIM) - " & lblDetailNamaPelanggan.Text)
        End If
    End Sub

    Private Sub btnDetailIdentitas_Click(sender As Object, e As EventArgs) Handles btnDetailIdentitas.Click
        If memilikiFotoIdentitas AndAlso picPreviewIdentitas.Image IsNot Nothing Then
            ModHelper.TampilkanPratinjauFoto(picPreviewIdentitas.Image, "Pratinjau Foto Identitas (KTP/SIM) - " & lblDetailNamaPelanggan.Text)
        ElseIf ModHelper.AmbilBarisTerpilih(dgvPelanggan) IsNot Nothing Then
            btnEditPelanggan.PerformClick()
        End If
    End Sub

    Private Sub btnDetailIdentitas_SizeChanged(sender As Object, e As EventArgs) Handles btnDetailIdentitas.SizeChanged
        ModTheme.PusatkanIsiTombol(btnDetailIdentitas)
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
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_daftar_pelanggan", New Dictionary(Of String, Object) From {
                {"p_cari", kataKunci}
            })
            dgvPelanggan.DataSource = dt

            AturKolomGrid()

            If dgvPelanggan.Rows.Count = 0 Then
                KosongkanDetailPelanggan()
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pelanggan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AturKolomGrid()
        If dgvPelanggan.Columns.Contains("customer_id") Then
            dgvPelanggan.Columns("customer_id").Visible = False
        End If
        If dgvPelanggan.Columns.Contains("identity_number") Then
            dgvPelanggan.Columns("identity_number").HeaderText = "NIK / SIM"
            dgvPelanggan.Columns("identity_number").FillWeight = 130
            ModTheme.AturRataKiriKolom(dgvPelanggan, "identity_number")
        End If
        If dgvPelanggan.Columns.Contains("full_name") Then
            dgvPelanggan.Columns("full_name").HeaderText = "Nama Lengkap"
            dgvPelanggan.Columns("full_name").FillWeight = 130
            ModTheme.AturRataKiriKolom(dgvPelanggan, "full_name")
        End If
        If dgvPelanggan.Columns.Contains("phone_number") Then
            dgvPelanggan.Columns("phone_number").HeaderText = "No. Telepon"
            dgvPelanggan.Columns("phone_number").FillWeight = 100
            ModTheme.AturRataKiriKolom(dgvPelanggan, "phone_number")
        End If
        If dgvPelanggan.Columns.Contains("total_rentals") Then
            dgvPelanggan.Columns("total_rentals").HeaderText = "Sewa"
            dgvPelanggan.Columns("total_rentals").FillWeight = 50
            ModTheme.AturRataKananKolom(dgvPelanggan, "total_rentals")
        End If
    End Sub

    Private Sub dgvPelanggan_SelectionChanged(sender As Object, e As EventArgs) Handles dgvPelanggan.SelectionChanged
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvPelanggan)
        If baris Is Nothing OrElse Not dgvPelanggan.Columns.Contains("customer_id") Then
            KosongkanDetailPelanggan()
            Return
        End If

        Dim idTerpilih As Integer = ModHelper.ToSafeInteger(baris.Cells("customer_id").Value)
        If idTerpilih <= 0 Then
            KosongkanDetailPelanggan()
            Return
        End If

        Try
            Dim totalSewa As Integer = 0
            If dgvPelanggan.Columns.Contains("total_rentals") Then
                totalSewa = ModHelper.ToSafeInteger(baris.Cells("total_rentals").Value)
            End If

            Dim dtDetail As DataTable = SupabaseApi.CallRpcDataTable("rpc_detail_pelanggan", New Dictionary(Of String, Object) From {
                {"p_customer_id", idTerpilih}
            })

            If dtDetail.Rows.Count = 0 Then
                KosongkanDetailPelanggan()
                Return
            End If

            Dim row As DataRow = dtDetail.Rows(0)
            Dim nama As String = Convert.ToString(row("full_name"))
            Dim nik As String = Convert.ToString(row("identity_number"))
            Dim telepon As String = Convert.ToString(row("phone_number"))
            Dim email As String = Convert.ToString(row("email"))
            Dim alamat As String = Convert.ToString(row("address"))
            Dim base64Teks As String = Convert.ToString(row("id_card_base64"))
            identitasSudahDiredaksi = dtDetail.Columns.Contains("is_privacy_redacted") AndAlso
                                      Not IsDBNull(row("is_privacy_redacted")) AndAlso
                                      Convert.ToBoolean(row("is_privacy_redacted"))

            customerIdTerpilih = idTerpilih
            namaCustomerTerpilih = nama
            nikCustomerTerpilih = nik

            lblDetailNamaPelanggan.Text = nama
            lblDetailNikSim.Text = If(identitasSudahDiredaksi, $"NIK/SIM: {nik} [Privasi]", $"NIK/SIM: {nik}")
            lblNilaiTelepon.Text = If(String.IsNullOrWhiteSpace(telepon), "-", telepon)
            lblNilaiTotalSewa.Text = $"{totalSewa}x Sewa"
            lblDetailEmail.Text = If(String.IsNullOrWhiteSpace(email), "Email: -", email)
            lblDetailAlamat.Text = "Alamat: " & If(String.IsNullOrWhiteSpace(alamat), "-", alamat)

            If picPreviewIdentitas.Image IsNot Nothing Then
                picPreviewIdentitas.Image.Dispose()
            End If

            Dim imgIdentitas As Image = ModHelper.Base64ToImage(base64Teks)
            If imgIdentitas IsNot Nothing Then
                pnlBingkaiIdentitas.BackColor = Color.White
                picPreviewIdentitas.BackColor = Color.White
                picPreviewIdentitas.Image = imgIdentitas
                memilikiFotoIdentitas = True
                picPreviewIdentitas.Cursor = Cursors.Hand
                AturTombolDetailIdentitas(True)
            Else
                pnlBingkaiIdentitas.BackColor = ModTheme.ColorBackground
                picPreviewIdentitas.BackColor = ModTheme.ColorBackground
                Dim teksEmpty As String = If(identitasSudahDiredaksi,
                                             "Foto KTP/SIM Dihapus (Privasi Selesai Sewa)",
                                             "Belum Ada Foto KTP/SIM")
                picPreviewIdentitas.Image = ModHelper.BuatGambarEmptyState(244, 144, teksEmpty)
                memilikiFotoIdentitas = False
                picPreviewIdentitas.Cursor = Cursors.Default
                AturTombolDetailIdentitas(False)
            End If
        Catch
            KosongkanDetailPelanggan()
        End Try
    End Sub

    Private Sub KosongkanDetailPelanggan()
        customerIdTerpilih = 0
        namaCustomerTerpilih = String.Empty
        nikCustomerTerpilih = String.Empty
        identitasSudahDiredaksi = False
        If picPreviewIdentitas.Image IsNot Nothing Then
            picPreviewIdentitas.Image.Dispose()
        End If
        pnlBingkaiIdentitas.BackColor = ModTheme.ColorBackground
        picPreviewIdentitas.BackColor = ModTheme.ColorBackground
        picPreviewIdentitas.Image = ModHelper.BuatGambarEmptyState(244, 144, "Belum Ada Foto KTP/SIM")
        memilikiFotoIdentitas = False
        picPreviewIdentitas.Cursor = Cursors.Default
        lblDetailNamaPelanggan.Text = "Pilih pelanggan"
        lblDetailNikSim.Text = "NIK/SIM: -"
        lblNilaiTelepon.Text = "-"
        lblNilaiTotalSewa.Text = "-"
        lblDetailEmail.Text = "Email: -"
        lblDetailAlamat.Text = "Alamat: -"
        btnDetailIdentitas.Enabled = False
        btnDetailIdentitas.BackColor = ModTheme.ColorSidebarActive
        btnDetailIdentitas.ForeColor = ModTheme.ColorSidebarMuted
        btnDetailIdentitas.IconColor = ModTheme.ColorSidebarMuted
        btnDetailIdentitas.IconChar = FontAwesome.Sharp.IconChar.IdCard
        btnDetailIdentitas.Text = " Pilih Pelanggan"
        ModTheme.PusatkanIsiTombol(btnDetailIdentitas)
    End Sub

    Private Sub AturTombolDetailIdentitas(adaFoto As Boolean)
        btnDetailIdentitas.Enabled = True
        btnDetailIdentitas.BackColor = ModTheme.ColorAccent
        btnDetailIdentitas.ForeColor = Color.White
        btnDetailIdentitas.IconColor = Color.White
        btnDetailIdentitas.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        If adaFoto Then
            btnDetailIdentitas.IconChar = FontAwesome.Sharp.IconChar.Expand
            btnDetailIdentitas.Text = " Perbesar KTP/SIM"
        ElseIf identitasSudahDiredaksi Then
            btnDetailIdentitas.IconChar = FontAwesome.Sharp.IconChar.ShieldHalved
            btnDetailIdentitas.Text = " Input Ulang KTP/SIM"
        Else
            btnDetailIdentitas.IconChar = FontAwesome.Sharp.IconChar.Camera
            btnDetailIdentitas.Text = " Tambah Foto KTP/SIM"
        End If
        ModTheme.PusatkanIsiTombol(btnDetailIdentitas)
    End Sub

    Private Sub pnlInfoTotalSewa_Click(sender As Object, e As EventArgs) Handles pnlInfoTotalSewa.Click, lblCaptionTotalSewa.Click, lblNilaiTotalSewa.Click
        If customerIdTerpilih > 0 Then
            TampilkanRiwayatSewaPelanggan(customerIdTerpilih, namaCustomerTerpilih, nikCustomerTerpilih)
        End If
    End Sub

    Private Sub dgvPelanggan_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPelanggan.CellClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvPelanggan.Columns(e.ColumnIndex).Name = "total_rentals" AndAlso dgvPelanggan.Columns.Contains("customer_id") Then
            Dim baris As DataGridViewRow = dgvPelanggan.Rows(e.RowIndex)
            Dim idPel As Integer = ModHelper.ToSafeInteger(baris.Cells("customer_id").Value)
            Dim namaPel As String = Convert.ToString(baris.Cells("full_name").Value)
            Dim nikPel As String = Convert.ToString(baris.Cells("identity_number").Value)
            If idPel > 0 Then
                TampilkanRiwayatSewaPelanggan(idPel, namaPel, nikPel)
            End If
        End If
    End Sub

    Private Sub TampilkanRiwayatSewaPelanggan(idPelanggan As Integer, namaPelanggan As String, nikPelanggan As String)
        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_riwayat_pelanggan", New Dictionary(Of String, Object) From {
                {"p_customer_id", idPelanggan}
            })
            ModHelper.TampilkanPopupRiwayatSewa(
                $"Riwayat Transaksi - {namaPelanggan}",
                $"NIK/SIM: {nikPelanggan}",
                "Unit Kendaraan",
                dt,
                Me
            )
        Catch ex As Exception
            MessageBox.Show("Gagal memuat riwayat transaksi pelanggan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txtCariPelanggan_TextChanged(sender As Object, e As EventArgs) Handles txtCariPelanggan.TextChanged
        MuatDataPelanggan()
    End Sub

    Private Sub btnRefreshPelanggan_Click(sender As Object, e As EventArgs) Handles btnRefreshPelanggan.Click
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

    Private Sub btnEditPelanggan_Click(sender As Object, e As EventArgs) Handles btnEditPelanggan.Click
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
