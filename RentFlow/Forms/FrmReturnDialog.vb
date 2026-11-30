Option Strict On
Option Explicit On

Imports System.Data

Public Class FrmReturnDialog
    Private rentalIdTarget As Integer = 0
    Private vehicleIdTarget As Integer = 0
    Private driverIdTarget As Integer = 0
    Private tanggalRencanaKembali As DateTime = DateTime.Today
    Private dendaPerHari As Decimal = 0D
    Private sisaTagihanAwal As Decimal = 0D
    Private hariTelat As Integer = 0
    Private totalDenda As Decimal = 0D
    Private biayaKerusakan As Decimal = 0D
    Private totalPelunasan As Decimal = 0D

    Public Sub New(rentalId As Integer)
        MyBase.New()
        InitializeComponent()
        Me.rentalIdTarget = rentalId
    End Sub

    Private Sub FrmReturnDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ModTheme.TerapkanLatarKanvasBersih(Me)
        Me.AcceptButton = btnProsesKembali
        Me.CancelButton = btnBatal
        btnProsesKembali.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorNeutralHover
        errReturn.Clear()
        dtpTanggalKembaliAktual.Value = DateTime.Today
        txtBiayaKerusakan.Text = "0"
        txtKondisiKendaraan.Text = "Baik / Normal"
        cboMetodeBayar.SelectedIndex = 0

        If rentalIdTarget > 0 Then
            MuatDetailTransaksi()
        End If
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
    End Sub

    Private Sub MuatDetailTransaksi()
        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_detail_pengembalian_sewa", New Dictionary(Of String, Object) From {
                {"p_rental_id", rentalIdTarget}
            })
            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data transaksi sewa tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            vehicleIdTarget = ModHelper.ToSafeInteger(row("vehicle_id"))
            driverIdTarget = ModHelper.ToSafeInteger(row("driver_id"))
            tanggalRencanaKembali = ModHelper.ToSafeDateTime(row("end_date")).Date
            dendaPerHari = ModHelper.ToSafeDecimal(row("late_fee_per_day"))
            sisaTagihanAwal = ModHelper.ToSafeDecimal(row("remaining_balance"))

            Dim telpPelanggan As String = If(dt.Columns.Contains("phone_number"), Convert.ToString(row("phone_number")).Trim(), String.Empty)
            Dim jaminanFisik As String = If(dt.Columns.Contains("collateral_type") AndAlso Not IsDBNull(row("collateral_type")),
                                            Convert.ToString(row("collateral_type")).Trim(),
                                            "KTP Asli (Dititipkan di Toko)")
            If String.IsNullOrEmpty(jaminanFisik) Then
                jaminanFisik = "KTP Asli (Dititipkan di Toko)"
            End If

            lblKodeSewa.Text = Convert.ToString(row("rental_code"))
            lblInfoPelanggan.Text = $"{row("full_name")} ({If(String.IsNullOrEmpty(telpPelanggan), "-", telpPelanggan)}) | Jaminan: {jaminanFisik}"
            lblInfoKendaraan.Text = $"{row("plate_number")} - {row("brand")} {row("model")}"
            lblRencanaKembali.Text = tanggalRencanaKembali.ToString("dd/MM/yyyy")
            lblDendaPerHari.Text = ModHelper.FormatRupiah(dendaPerHari)
            lblSisaTagihanAwal.Text = ModHelper.FormatRupiah(sisaTagihanAwal)

            HitungDendaDanPelunasan()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat detail transaksi:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dtpTanggalKembaliAktual_ValueChanged(sender As Object, e As EventArgs) Handles dtpTanggalKembaliAktual.ValueChanged
        HitungDendaDanPelunasan()
    End Sub

    Private Sub txtBiayaKerusakan_TextChanged(sender As Object, e As EventArgs) Handles txtBiayaKerusakan.TextChanged
        HitungDendaDanPelunasan()
    End Sub

    Private Sub HitungDendaDanPelunasan()
        hariTelat = Math.Max(0, (dtpTanggalKembaliAktual.Value.Date - tanggalRencanaKembali.Date).Days)
        totalDenda = CDec(hariTelat) * dendaPerHari

        Dim kerusakanParsed As Decimal = 0D
        If ModHelper.TryParseNominal(txtBiayaKerusakan.Text, kerusakanParsed) AndAlso kerusakanParsed >= 0D Then
            biayaKerusakan = kerusakanParsed
        Else
            biayaKerusakan = 0D
        End If

        totalPelunasan = sisaTagihanAwal + totalDenda + biayaKerusakan

        lblJumlahHariTelat.Text = $"{hariTelat} Hari"
        lblTotalDenda.Text = ModHelper.FormatRupiah(totalDenda)
        lblTotalPelunasan.Text = ModHelper.FormatRupiah(totalPelunasan)
    End Sub

    Private Sub btnProsesKembali_Click(sender As Object, e As EventArgs) Handles btnProsesKembali.Click
        HitungDendaDanPelunasan()
        If Not ValidasiInput() Then
            Return
        End If

        Try
            Dim params As New Dictionary(Of String, Object) From {
                {"p_rental_id", rentalIdTarget},
                {"p_actual_date", dtpTanggalKembaliAktual.Value.Date.ToString("yyyy-MM-dd")},
                {"p_late_days", hariTelat},
                {"p_late_fee", totalDenda},
                {"p_damage_fee", biayaKerusakan},
                {"p_condition", txtKondisiKendaraan.Text.Trim()},
                {"p_final_amount", totalPelunasan},
                {"p_notes", txtCatatan.Text.Trim()},
                {"p_metode_bayar", Convert.ToString(cboMetodeBayar.SelectedItem)},
                {"p_kode_sewa", lblKodeSewa.Text}
            }

            Using doc = SupabaseApi.CallRpcObject("rpc_proses_pengembalian", params)
            End Using

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal memproses pengembalian kendaraan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidasiInput() As Boolean
        errReturn.Clear()
        Dim valid As Boolean = True

        Dim kerusakanCek As Decimal = 0D
        If Not ModHelper.TryParseNominal(txtBiayaKerusakan.Text, kerusakanCek) OrElse kerusakanCek < 0D Then
            errReturn.SetError(txtBiayaKerusakan, "Biaya kerusakan harus berupa angka 0 atau lebih.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtKondisiKendaraan.Text) Then
            errReturn.SetError(txtKondisiKendaraan, "Kondisi kendaraan wajib diisi.")
            valid = False
        End If

        If cboMetodeBayar.SelectedIndex < 0 Then
            errReturn.SetError(cboMetodeBayar, "Pilih metode pembayaran.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
