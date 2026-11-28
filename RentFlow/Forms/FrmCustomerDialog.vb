Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Text.Json

Public Class FrmCustomerDialog
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property customerId As Integer = 0

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property savedCustomerId As Integer = 0

    Private base64Identitas As String = String.Empty

    Private Sub FrmCustomerDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnSimpan
        Me.CancelButton = btnBatal
        btnPilihFoto.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnHapusFoto.FlatAppearance.MouseOverBackColor = ModTheme.ColorDangerHoverSoft
        btnSimpan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorNeutralHover
        errCustomer.Clear()

        If customerId = 0 Then
            Me.Text = "Tambah Data Pelanggan"
            lblJudulDialog.Text = "Tambah Data Pelanggan"
            base64Identitas = String.Empty
            picFotoIdentitas.BorderStyle = BorderStyle.None
            picFotoIdentitas.Image = ModHelper.BuatGambarEmptyState(236, 174, "Belum Ada Foto KTP/SIM")
        Else
            Me.Text = "Edit Data Pelanggan"
            lblJudulDialog.Text = "Edit Data Pelanggan"
            picFotoIdentitas.BorderStyle = BorderStyle.None
            MuatDetailPelanggan()
        End If
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
    End Sub

    Private Sub MuatDetailPelanggan()
        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_detail_pelanggan", New Dictionary(Of String, Object) From {
                {"p_customer_id", customerId}
            })
            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data pelanggan tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            txtNoIdentitas.Text = Convert.ToString(row("identity_number"))
            txtNamaLengkap.Text = Convert.ToString(row("full_name"))
            txtNoTelepon.Text = Convert.ToString(row("phone_number"))
            txtEmail.Text = Convert.ToString(row("email"))
            txtAlamat.Text = Convert.ToString(row("address"))

            Dim sudahDiredaksi As Boolean = dt.Columns.Contains("is_privacy_redacted") AndAlso
                                            Not IsDBNull(row("is_privacy_redacted")) AndAlso
                                            Convert.ToBoolean(row("is_privacy_redacted"))

            base64Identitas = Convert.ToString(row("id_card_base64"))
            If picFotoIdentitas.Image IsNot Nothing Then
                picFotoIdentitas.Image.Dispose()
            End If
            Dim imgId As Image = ModHelper.Base64ToImage(base64Identitas)
            Dim teksEmpty As String = If(sudahDiredaksi,
                                         "Foto KTP/SIM Dihapus (Privasi Selesai Sewa)",
                                         "Belum Ada Foto KTP/SIM")
            picFotoIdentitas.Image = If(imgId, ModHelper.BuatGambarEmptyState(236, 174, teksEmpty))
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pelanggan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnPilihFoto_Click(sender As Object, e As EventArgs) Handles btnPilihFoto.Click
        If ofdGambar.ShowDialog(Me) = DialogResult.OK Then
            Try
                Using gambarDariFile As Image = Image.FromFile(ofdGambar.FileName)
                    base64Identitas = ModHelper.ImageToCompressedBase64(gambarDariFile)
                End Using

                If picFotoIdentitas.Image IsNot Nothing Then
                    picFotoIdentitas.Image.Dispose()
                End If
                picFotoIdentitas.Image = ModHelper.Base64ToImage(base64Identitas)
            Catch ex As Exception
                MessageBox.Show("Gagal memuat file gambar:" & Environment.NewLine & ex.Message, "Kesalahan Gambar", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnHapusFoto_Click(sender As Object, e As EventArgs) Handles btnHapusFoto.Click
        If picFotoIdentitas.Image IsNot Nothing Then
            picFotoIdentitas.Image.Dispose()
        End If
        picFotoIdentitas.Image = ModHelper.BuatGambarEmptyState(236, 174, "Belum Ada Foto KTP/SIM")
        base64Identitas = String.Empty
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Not ValidasiInput() Then
            Return
        End If

        Try
            Dim params As New Dictionary(Of String, Object) From {
                {"p_customer_id", customerId},
                {"p_nik", txtNoIdentitas.Text.Trim()},
                {"p_nama", txtNamaLengkap.Text.Trim()},
                {"p_telepon", txtNoTelepon.Text.Trim()},
                {"p_email", txtEmail.Text.Trim()},
                {"p_alamat", txtAlamat.Text.Trim()},
                {"p_foto", If(String.IsNullOrWhiteSpace(base64Identitas), String.Empty, base64Identitas)}
            }

            Using doc As JsonDocument = SupabaseApi.CallRpcObject("rpc_simpan_pelanggan", params)
                Dim elId As JsonElement
                If doc.RootElement.TryGetProperty("customer_id", elId) AndAlso elId.ValueKind = JsonValueKind.Number Then
                    elId.TryGetInt32(savedCustomerId)
                End If
            End Using

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            If ex.Message.Contains("DUPLICATE_NIK", StringComparison.OrdinalIgnoreCase) Then
                Dim pesanBersih As String = ex.Message.Replace("DUPLICATE_NIK:", String.Empty).Trim()
                errCustomer.SetError(txtNoIdentitas, "Nomor identitas sudah terdaftar pada pelanggan lain.")
                MessageBox.Show(pesanBersih, "Duplikasi Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNoIdentitas.Focus()
                Return
            End If
            MessageBox.Show("Gagal menyimpan data pelanggan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidasiInput() As Boolean
        errCustomer.Clear()
        Dim valid As Boolean = True

        If String.IsNullOrWhiteSpace(txtNoIdentitas.Text) Then
            errCustomer.SetError(txtNoIdentitas, "Nomor identitas (NIK / SIM) wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtNamaLengkap.Text) Then
            errCustomer.SetError(txtNamaLengkap, "Nama lengkap pelanggan wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtNoTelepon.Text) Then
            errCustomer.SetError(txtNoTelepon, "Nomor telepon pelanggan wajib diisi.")
            valid = False
        End If

        If Not String.IsNullOrWhiteSpace(txtEmail.Text) AndAlso Not txtEmail.Text.Contains("@"c) Then
            errCustomer.SetError(txtEmail, "Format alamat email tidak valid.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub FrmCustomerDialog_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If picFotoIdentitas.Image IsNot Nothing Then
            picFotoIdentitas.Image.Dispose()
            picFotoIdentitas.Image = Nothing
        End If
    End Sub
End Class
