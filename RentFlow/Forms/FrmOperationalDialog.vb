Option Strict On
Option Explicit On

Imports System.Data
Imports System.Text.Json

Public Class FrmOperationalDialog
    Private sedangMemuatData As Boolean = False

    Private Sub FrmOperationalDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnSimpan
        Me.CancelButton = btnBatal
        btnSimpan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorNeutralHover
        errOperational.Clear()
        sedangMemuatData = True

        dtpTanggal.Value = DateTime.Today
        cboKategori.SelectedIndex = 0
        cboStatusServis.SelectedIndex = 0

        If Not ModSession.IsAdmin() Then
            cboKategori.SelectedIndex = 0
            cboKategori.Enabled = False
        Else
            cboKategori.Enabled = True
        End If

        MuatDaftarKendaraan()
        sedangMemuatData = False

        AturModeKategori()
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
    End Sub

    Private Sub MuatDaftarKendaraan()
        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_dropdown_kendaraan_operasional")
            cboKendaraan.DisplayMember = "display_name"
            cboKendaraan.ValueMember = "vehicle_id"
            cboKendaraan.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar kendaraan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cboKategori_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboKategori.SelectedIndexChanged
        If sedangMemuatData Then Return
        AturModeKategori()
    End Sub

    Private Sub AturModeKategori()
        Dim kategoriTerpilih As String = Convert.ToString(cboKategori.SelectedItem)
        Dim adalahServis As Boolean = String.Equals(kategoriTerpilih, "Servis Kendaraan", StringComparison.OrdinalIgnoreCase)

        cboKendaraan.Enabled = adalahServis
        If adalahServis Then
            cboStatusServis.Enabled = True
        Else
            cboStatusServis.SelectedItem = "Selesai"
            cboStatusServis.Enabled = False
        End If
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Dim nominalValid As Decimal = 0D
        If Not ValidasiInput(nominalValid) Then
            Return
        End If

        Dim kategoriTerpilih As String = Convert.ToString(cboKategori.SelectedItem)
        Dim adalahServis As Boolean = String.Equals(kategoriTerpilih, "Servis Kendaraan", StringComparison.OrdinalIgnoreCase)
        Dim statusServisTerpilih As String = If(adalahServis, Convert.ToString(cboStatusServis.SelectedItem), "Selesai")
        Dim vehicleIdTerpilih As Integer = 0

        If adalahServis AndAlso cboKendaraan.SelectedValue IsNot Nothing AndAlso TypeOf cboKendaraan.SelectedValue Is Integer Then
            vehicleIdTerpilih = Convert.ToInt32(cboKendaraan.SelectedValue)
        End If

        Try
            Dim params As New Dictionary(Of String, Object) From {
                {"p_vehicle_id", If(adalahServis, vehicleIdTerpilih, 0)},
                {"p_category", kategoriTerpilih},
                {"p_title", txtJudul.Text.Trim()},
                {"p_vendor", txtVendor.Text.Trim()},
                {"p_amount", nominalValid},
                {"p_expense_date", dtpTanggal.Value.Date.ToString("yyyy-MM-dd")},
                {"p_maintenance_status", statusServisTerpilih},
                {"p_notes", txtCatatan.Text.Trim()}
            }

            Using doc As JsonDocument = SupabaseApi.CallRpcObject("rpc_simpan_operasional", params)
                Dim root As JsonElement = doc.RootElement
                Dim elOk As JsonElement
                If root.TryGetProperty("success", elOk) AndAlso elOk.ValueKind = JsonValueKind.False Then
                    Dim elMsg As JsonElement
                    Dim elPlat As JsonElement
                    Dim pesanDb As String = If(root.TryGetProperty("message", elMsg) AndAlso elMsg.ValueKind = JsonValueKind.String,
                                               elMsg.GetString(),
                                               String.Empty)
                    Dim platSaatIni As String = If(root.TryGetProperty("plate_number", elPlat) AndAlso elPlat.ValueKind = JsonValueKind.String,
                                                   elPlat.GetString(),
                                                   "terpilih")
                    If String.IsNullOrWhiteSpace(pesanDb) Then
                        pesanDb = $"Kendaraan {platSaatIni} saat ini sedang berstatus Rented (disewa pelanggan)." & Environment.NewLine &
                                  "Selesaikan pengembalian unit terlebih dahulu atau pilih status servis 'Selesai'."
                    End If
                    MessageBox.Show(
                        pesanDb,
                        "Jadwal Kendaraan Bentrok",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )
                    Return
                End If
            End Using

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data operasional:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidasiInput(ByRef nominalOut As Decimal) As Boolean
        errOperational.Clear()
        Dim valid As Boolean = True

        Dim kategoriTerpilih As String = Convert.ToString(cboKategori.SelectedItem)
        Dim adalahServis As Boolean = String.Equals(kategoriTerpilih, "Servis Kendaraan", StringComparison.OrdinalIgnoreCase)

        If adalahServis Then
            If cboKendaraan.SelectedValue Is Nothing OrElse Not (TypeOf cboKendaraan.SelectedValue Is Integer) Then
                errOperational.SetError(cboKendaraan, "Pilih unit kendaraan yang diservis.")
                valid = False
            End If
        End If

        If String.IsNullOrWhiteSpace(txtJudul.Text) Then
            errOperational.SetError(txtJudul, "Judul / keterangan pengeluaran wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtVendor.Text) Then
            errOperational.SetError(txtVendor, "Nama bengkel atau vendor wajib diisi.")
            valid = False
        End If

        If Not ModHelper.TryParseNominal(txtNominal.Text, nominalOut) OrElse nominalOut <= 0D Then
            errOperational.SetError(txtNominal, "Nominal biaya harus berupa angka lebih dari 0.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
