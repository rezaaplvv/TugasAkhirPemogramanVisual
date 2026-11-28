Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Globalization

Public Class FrmVehicleDialog
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property vehicleId As Integer = 0

    Private base64Foto As String = String.Empty

    Private Sub FrmVehicleDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnSimpan
        Me.CancelButton = btnBatal
        btnPilihFoto.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnHapusFoto.FlatAppearance.MouseOverBackColor = ModTheme.ColorDangerHoverSoft
        btnSimpan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorNeutralHover
        errVehicle.Clear()

        If vehicleId = 0 Then
            Me.Text = "Tambah Unit Kendaraan"
            lblJudulDialog.Text = "Tambah Unit Kendaraan"
            cboKategori.SelectedIndex = 0
            cboTransmisi.SelectedIndex = 0
            cboStatus.SelectedIndex = 0
            nudTahun.Value = 2024D
            base64Foto = String.Empty
            picFotoKendaraan.BorderStyle = BorderStyle.None
            picFotoKendaraan.Image = ModHelper.BuatGambarEmptyState(232, 174, "Belum Ada Foto Unit")
        Else
            Me.Text = "Edit Unit Kendaraan"
            lblJudulDialog.Text = "Edit Unit Kendaraan"
            picFotoKendaraan.BorderStyle = BorderStyle.None
            MuatDataKendaraan()
        End If
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
    End Sub

    Private Sub MuatDataKendaraan()
        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_detail_kendaraan", New Dictionary(Of String, Object) From {
                {"p_vehicle_id", vehicleId}
            })
            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data kendaraan tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            txtPlatNomor.Text = Convert.ToString(row("plate_number"))
            txtMerek.Text = Convert.ToString(row("brand"))
            txtModel.Text = Convert.ToString(row("model"))

            Dim kategori As String = Convert.ToString(row("category"))
            If Not cboKategori.Items.Contains(kategori) AndAlso Not String.IsNullOrEmpty(kategori) Then
                cboKategori.Items.Add(kategori)
            End If
            cboKategori.SelectedItem = kategori

            Dim tahun As Integer = If(IsDBNull(row("manufacture_year")), 2024, ModHelper.ToSafeInteger(row("manufacture_year")))
            If tahun < CInt(nudTahun.Minimum) Then tahun = CInt(nudTahun.Minimum)
            If tahun > CInt(nudTahun.Maximum) Then tahun = CInt(nudTahun.Maximum)
            nudTahun.Value = CDec(tahun)

            Dim transmisi As String = Convert.ToString(row("transmission"))
            If Not cboTransmisi.Items.Contains(transmisi) AndAlso Not String.IsNullOrEmpty(transmisi) Then
                cboTransmisi.Items.Add(transmisi)
            End If
            cboTransmisi.SelectedItem = transmisi

            Dim tarif As Decimal = ModHelper.ToSafeDecimal(row("daily_rate"))
            Dim denda As Decimal = ModHelper.ToSafeDecimal(row("late_fee_per_day"))
            txtTarifHarian.Text = tarif.ToString("0", CultureInfo.InvariantCulture)
            txtDendaPerHari.Text = denda.ToString("0", CultureInfo.InvariantCulture)

            Dim statusUnit As String = Convert.ToString(row("status"))
            If Not cboStatus.Items.Contains(statusUnit) AndAlso Not String.IsNullOrEmpty(statusUnit) Then
                cboStatus.Items.Add(statusUnit)
            End If
            cboStatus.SelectedItem = statusUnit

            txtCatatan.Text = Convert.ToString(row("notes"))

            base64Foto = Convert.ToString(row("image_base64"))
            If picFotoKendaraan.Image IsNot Nothing Then
                picFotoKendaraan.Image.Dispose()
            End If
            Dim imgUnit As Image = ModHelper.Base64ToImage(base64Foto)
            picFotoKendaraan.Image = If(imgUnit, ModHelper.BuatGambarEmptyState(232, 174, "Belum Ada Foto Unit"))
        Catch ex As Exception
            MessageBox.Show("Gagal memuat detail kendaraan:" & Environment.NewLine & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnPilihFoto_Click(sender As Object, e As EventArgs) Handles btnPilihFoto.Click
        If ofdGambar.ShowDialog(Me) = DialogResult.OK Then
            Try
                Using gambarDariFile As Image = Image.FromFile(ofdGambar.FileName)
                    base64Foto = ModHelper.ImageToCompressedBase64(gambarDariFile)
                End Using

                If picFotoKendaraan.Image IsNot Nothing Then
                    picFotoKendaraan.Image.Dispose()
                End If
                picFotoKendaraan.Image = ModHelper.Base64ToImage(base64Foto)
            Catch ex As Exception
                MessageBox.Show("Gagal memuat file gambar:" & Environment.NewLine & ex.Message, "Kesalahan Gambar", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnHapusFoto_Click(sender As Object, e As EventArgs) Handles btnHapusFoto.Click
        If picFotoKendaraan.Image IsNot Nothing Then
            picFotoKendaraan.Image.Dispose()
        End If
        picFotoKendaraan.Image = ModHelper.BuatGambarEmptyState(232, 174, "Belum Ada Foto Unit")
        base64Foto = String.Empty
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Dim tarifValid As Decimal = 0D
        Dim dendaValid As Decimal = 0D

        If Not ValidasiInput(tarifValid, dendaValid) Then
            Return
        End If

        Try
            Dim paramsSimpan As New Dictionary(Of String, Object) From {
                {"p_vehicle_id", vehicleId},
                {"p_plat", txtPlatNomor.Text.Trim().ToUpperInvariant()},
                {"p_merek", txtMerek.Text.Trim()},
                {"p_model", txtModel.Text.Trim()},
                {"p_kategori", Convert.ToString(cboKategori.SelectedItem)},
                {"p_tahun", Convert.ToInt32(nudTahun.Value)},
                {"p_transmisi", Convert.ToString(cboTransmisi.SelectedItem)},
                {"p_tarif", tarifValid},
                {"p_denda", dendaValid},
                {"p_status", Convert.ToString(cboStatus.SelectedItem)},
                {"p_catatan", txtCatatan.Text.Trim()},
                {"p_foto", If(String.IsNullOrWhiteSpace(base64Foto), String.Empty, base64Foto)}
            }

            Using doc = SupabaseApi.CallRpcObject("rpc_simpan_kendaraan", paramsSimpan)
            End Using
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            If ex.Message.Contains("DUPLICATE_PLATE", StringComparison.OrdinalIgnoreCase) Then
                errVehicle.SetError(txtPlatNomor, "Plat nomor sudah terdaftar pada unit lain.")
                MessageBox.Show("Plat nomor kendaraan sudah terdaftar di database. Gunakan plat nomor yang berbeda.", "Duplikasi Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPlatNomor.Focus()
                Return
            End If
            MessageBox.Show("Gagal menyimpan data kendaraan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidasiInput(ByRef tarifOut As Decimal, ByRef dendaOut As Decimal) As Boolean
        errVehicle.Clear()
        Dim valid As Boolean = True

        If String.IsNullOrWhiteSpace(txtPlatNomor.Text) Then
            errVehicle.SetError(txtPlatNomor, "Plat nomor wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtMerek.Text) Then
            errVehicle.SetError(txtMerek, "Merek kendaraan wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtModel.Text) Then
            errVehicle.SetError(txtModel, "Model kendaraan wajib diisi.")
            valid = False
        End If

        If cboKategori.SelectedIndex < 0 Then
            errVehicle.SetError(cboKategori, "Pilih kategori kendaraan.")
            valid = False
        End If

        If cboTransmisi.SelectedIndex < 0 Then
            errVehicle.SetError(cboTransmisi, "Pilih jenis transmisi.")
            valid = False
        End If

        If cboStatus.SelectedIndex < 0 Then
            errVehicle.SetError(cboStatus, "Pilih status kendaraan.")
            valid = False
        End If

        If Not ModHelper.TryParseNominal(txtTarifHarian.Text, tarifOut) OrElse tarifOut <= 0D Then
            errVehicle.SetError(txtTarifHarian, "Tarif harian harus berupa angka lebih dari 0.")
            valid = False
        End If

        If Not ModHelper.TryParseNominal(txtDendaPerHari.Text, dendaOut) OrElse dendaOut <= 0D Then
            errVehicle.SetError(txtDendaPerHari, "Denda per hari harus berupa angka lebih dari 0.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub FrmVehicleDialog_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        ModHelper.BersihkanGambarKontrol(Me)
    End Sub
End Class
