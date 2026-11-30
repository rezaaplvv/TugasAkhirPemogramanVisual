Option Strict On
Option Explicit On

Imports System.Data
Imports System.Text.Json

Public Class FrmCustomerDialog
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property customerId As Integer = 0

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property savedCustomerId As Integer = 0

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property initialPhoneOrName As String = String.Empty

    Private Sub FrmCustomerDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnSimpan
        Me.CancelButton = btnBatal
        btnSimpan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorNeutralHover
        errCustomer.Clear()

        If customerId = 0 Then
            Me.Text = "Tambah Data Pelanggan"
            lblJudulDialog.Text = "Tambah Data Pelanggan"
            IsiNilaiAwalPencarian()
        Else
            Me.Text = "Edit Data Pelanggan"
            lblJudulDialog.Text = "Edit Data Pelanggan"
            MuatDetailPelanggan()
        End If
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
    End Sub

    Private Sub IsiNilaiAwalPencarian()
        Dim nilaiAwal As String = If(initialPhoneOrName, String.Empty).Trim()
        If String.IsNullOrEmpty(nilaiAwal) Then Return

        Dim adalahNomorTelepon As Boolean = nilaiAwal.StartsWith("08", StringComparison.OrdinalIgnoreCase) OrElse
                                            nilaiAwal.StartsWith("62", StringComparison.OrdinalIgnoreCase) OrElse
                                            nilaiAwal.StartsWith("+62", StringComparison.OrdinalIgnoreCase)

        If Not adalahNomorTelepon Then
            Dim jumlahDigit As Integer = 0
            Dim jumlahHuruf As Integer = 0
            For Each ch As Char In nilaiAwal
                If Char.IsDigit(ch) Then
                    jumlahDigit += 1
                ElseIf Char.IsLetter(ch) Then
                    jumlahHuruf += 1
                End If
            Next
            adalahNomorTelepon = (jumlahDigit >= 4 AndAlso jumlahHuruf = 0)
        End If

        If adalahNomorTelepon Then
            txtNoTelepon.Text = nilaiAwal
            txtNamaLengkap.Select()
        Else
            txtNamaLengkap.Text = nilaiAwal
            txtNoTelepon.Select()
        End If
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
            txtNamaLengkap.Text = Convert.ToString(row("full_name"))
            txtNoTelepon.Text = Convert.ToString(row("phone_number"))
            txtEmail.Text = Convert.ToString(row("email"))
            txtAlamat.Text = Convert.ToString(row("address"))
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pelanggan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Not ValidasiInput() Then
            Return
        End If

        Try
            Dim params As New Dictionary(Of String, Object) From {
                {"p_customer_id", customerId},
                {"p_nama", txtNamaLengkap.Text.Trim()},
                {"p_telepon", txtNoTelepon.Text.Trim()},
                {"p_email", txtEmail.Text.Trim()},
                {"p_alamat", txtAlamat.Text.Trim()}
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
            If ex.Message.Contains("DUPLICATE_PHONE", StringComparison.OrdinalIgnoreCase) Then
                Dim pesanBersih As String = ex.Message.Replace("DUPLICATE_PHONE:", String.Empty).Trim()
                If String.IsNullOrWhiteSpace(pesanBersih) Then
                    pesanBersih = "Nomor telepon tersebut sudah terdaftar pada pelanggan lain."
                End If
                errCustomer.SetError(txtNoTelepon, pesanBersih)
                MessageBox.Show(pesanBersih, "Duplikasi Nomor Telepon", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNoTelepon.Focus()
                Return
            End If
            MessageBox.Show("Gagal menyimpan data pelanggan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidasiInput() As Boolean
        errCustomer.Clear()
        Dim valid As Boolean = True

        If String.IsNullOrWhiteSpace(txtNamaLengkap.Text) Then
            errCustomer.SetError(txtNamaLengkap, "Nama lengkap pelanggan wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtNoTelepon.Text) Then
            errCustomer.SetError(txtNoTelepon, "Nomor telepon / WhatsApp pelanggan wajib diisi.")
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
End Class
