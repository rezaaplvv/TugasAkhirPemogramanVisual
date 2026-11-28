Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports ClosedXML.Excel

Public Class UcReports
    Private sedangMemuatAwal As Boolean = False

    Private Sub UcReports_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ModTheme.StyleDataGridView(dgvLaporan)
        dgvLaporan.ShowCellToolTips = True

        btnTampilkanLaporan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnExportExcel.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 245, 239)

        sedangMemuatAwal = True
        dtpDariTanggal.Value = New DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
        dtpSampaiTanggal.Value = DateTime.Today
        cboJenisLaporan.SelectedIndex = 0
        sedangMemuatAwal = False

        ModTheme.PasangToolbarResponsif(pnlToolbar, flpFilterKiri, flpTombolAksi)
        MuatLaporanLengkap()
    End Sub

    Public Sub MuatLaporanLengkap()
        If dtpSampaiTanggal.Value.Date < dtpDariTanggal.Value.Date Then
            MessageBox.Show("Tanggal akhir tidak boleh lebih kecil dari tanggal awal.", "Rentang Tanggal Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            HitungRingkasanKeuangan()
            MuatTabelLaporan()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data laporan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub HitungRingkasanKeuangan()
        Dim tglAwal As String = dtpDariTanggal.Value.Date.ToString("yyyy-MM-dd")
        Dim tglAkhir As String = dtpSampaiTanggal.Value.Date.ToString("yyyy-MM-dd")

        Dim dtRingkas As DataTable = SupabaseApi.CallRpcDataTable("rpc_ringkasan_laporan", New Dictionary(Of String, Object) From {
            {"p_dari", tglAwal},
            {"p_sampai", tglAkhir}
        })

        Dim totalPemasukan As Decimal = 0D
        Dim jumlahPemasukan As Integer = 0
        Dim totalPengeluaran As Decimal = 0D
        Dim jumlahPengeluaran As Integer = 0

        If dtRingkas.Rows.Count > 0 Then
            Dim r As DataRow = dtRingkas.Rows(0)
            totalPemasukan = ModHelper.ToSafeDecimal(r("total_pemasukan"))
            jumlahPemasukan = ModHelper.ToSafeInteger(r("jumlah_pemasukan"))
            totalPengeluaran = ModHelper.ToSafeDecimal(r("total_pengeluaran"))
            jumlahPengeluaran = ModHelper.ToSafeInteger(r("jumlah_pengeluaran"))
        End If

        Dim labaBersih As Decimal = totalPemasukan - totalPengeluaran

        lblTotalPemasukan.Text = ModHelper.FormatRupiah(totalPemasukan)
        lblSubPemasukan.Text = If(jumlahPemasukan > 0, $"{jumlahPemasukan} pembayaran tercatat", "Belum ada pemasukan periode ini")

        lblTotalPengeluaran.Text = ModHelper.FormatRupiah(totalPengeluaran)
        lblSubPengeluaran.Text = If(jumlahPengeluaran > 0, $"{jumlahPengeluaran} catatan biaya operasional", "Belum ada biaya periode ini")

        lblLabaBersih.Text = ModHelper.FormatRupiah(labaBersih)
        lblLabaBersih.ForeColor = If(labaBersih >= 0D, Color.White, Color.FromArgb(252, 165, 165))

        If totalPemasukan > 0D Then
            Dim marginPersen As Double = CDbl(labaBersih / totalPemasukan) * 100.0
            lblSubLabaBersih.Text = $"Margin bersih: {marginPersen:0.#}% dari pemasukan"
            lblSubLabaBersih.ForeColor = If(labaBersih >= 0D, Color.FromArgb(134, 239, 172), Color.FromArgb(252, 165, 165))
        ElseIf totalPengeluaran > 0D Then
            lblSubLabaBersih.Text = "Defisit tanpa pemasukan periode ini"
            lblSubLabaBersih.ForeColor = Color.FromArgb(252, 165, 165)
        Else
            lblSubLabaBersih.Text = "Belum ada arus kas pada periode ini"
            lblSubLabaBersih.ForeColor = ModTheme.ColorSidebarMuted
        End If
    End Sub

    Private Sub MuatTabelLaporan()
        Dim tglAwal As String = dtpDariTanggal.Value.Date.ToString("yyyy-MM-dd")
        Dim tglAkhir As String = dtpSampaiTanggal.Value.Date.ToString("yyyy-MM-dd")
        Dim jenisTerpilih As String = Convert.ToString(cboJenisLaporan.SelectedItem)
        Dim kolomTotal As String = If(String.Equals(jenisTerpilih, "Rekap Keterlambatan & Denda", StringComparison.OrdinalIgnoreCase),
                                      "final_settled_amount",
                                      "amount")

        dgvLaporan.DataSource = Nothing
        Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_tabel_laporan", New Dictionary(Of String, Object) From {
            {"p_jenis", jenisTerpilih},
            {"p_dari", tglAwal},
            {"p_sampai", tglAkhir}
        })
        dgvLaporan.DataSource = dt

        lblJudulTabelLaporan.Text = $"Rincian {jenisTerpilih}"
        Dim totalTabel As Decimal = 0D
        If dt.Columns.Contains(kolomTotal) Then
            For Each row As DataRow In dt.Rows
                totalTabel += ModHelper.ToSafeDecimal(row(kolomTotal))
            Next
        End If
        lblRingkasanTabel.Text = $"Menampilkan {dt.Rows.Count} data  |  Total tabel: {ModHelper.FormatRupiah(totalTabel)}"

        AturKolomLaporan(jenisTerpilih)
    End Sub

    Private Sub AturKolomLaporan(jenis As String)
        Select Case jenis
            Case "Rekap Pendapatan Sewa"
                If dgvLaporan.Columns.Contains("report_date") Then
                    dgvLaporan.Columns("report_date").HeaderText = "Tanggal Bayar"
                    dgvLaporan.Columns("report_date").FillWeight = 78
                    ModTheme.AturRataTengahKolom(dgvLaporan, "report_date")
                End If
                If dgvLaporan.Columns.Contains("rental_code") Then
                    dgvLaporan.Columns("rental_code").HeaderText = "Kode Sewa"
                    dgvLaporan.Columns("rental_code").FillWeight = 105
                    ModTheme.AturRataKiriKolom(dgvLaporan, "rental_code")
                End If
                If dgvLaporan.Columns.Contains("customer_name") Then
                    dgvLaporan.Columns("customer_name").HeaderText = "Nama Pelanggan"
                    dgvLaporan.Columns("customer_name").FillWeight = 115
                    ModTheme.AturRataKiriKolom(dgvLaporan, "customer_name")
                End If
                If dgvLaporan.Columns.Contains("vehicle_info") Then
                    dgvLaporan.Columns("vehicle_info").HeaderText = "Unit Kendaraan"
                    dgvLaporan.Columns("vehicle_info").FillWeight = 185
                    ModTheme.AturRataKiriKolom(dgvLaporan, "vehicle_info")
                End If
                If dgvLaporan.Columns.Contains("payment_type") Then
                    dgvLaporan.Columns("payment_type").HeaderText = "Jenis Pembayaran"
                    dgvLaporan.Columns("payment_type").FillWeight = 112
                    ModTheme.AturRataTengahKolom(dgvLaporan, "payment_type")
                End If
                If dgvLaporan.Columns.Contains("payment_method") Then
                    dgvLaporan.Columns("payment_method").HeaderText = "Metode Bayar"
                    dgvLaporan.Columns("payment_method").FillWeight = 95
                    ModTheme.AturRataTengahKolom(dgvLaporan, "payment_method")
                End If
                If dgvLaporan.Columns.Contains("amount") Then
                    dgvLaporan.Columns("amount").HeaderText = "Nominal"
                    dgvLaporan.Columns("amount").FillWeight = 95
                    ModTheme.AturRataKananKolom(dgvLaporan, "amount")
                End If

            Case "Rekap Pengeluaran & Servis"
                If dgvLaporan.Columns.Contains("report_date") Then
                    dgvLaporan.Columns("report_date").HeaderText = "Tanggal"
                    dgvLaporan.Columns("report_date").FillWeight = 82
                    ModTheme.AturRataTengahKolom(dgvLaporan, "report_date")
                End If
                If dgvLaporan.Columns.Contains("expense_category") Then
                    dgvLaporan.Columns("expense_category").HeaderText = "Kategori"
                    dgvLaporan.Columns("expense_category").FillWeight = 115
                    ModTheme.AturRataKiriKolom(dgvLaporan, "expense_category")
                End If
                If dgvLaporan.Columns.Contains("vehicle_info") Then
                    dgvLaporan.Columns("vehicle_info").HeaderText = "Unit Kendaraan"
                    dgvLaporan.Columns("vehicle_info").FillWeight = 175
                    ModTheme.AturRataKiriKolom(dgvLaporan, "vehicle_info")
                End If
                If dgvLaporan.Columns.Contains("title") Then
                    dgvLaporan.Columns("title").HeaderText = "Keterangan"
                    dgvLaporan.Columns("title").FillWeight = 145
                    ModTheme.AturRataKiriKolom(dgvLaporan, "title")
                End If
                If dgvLaporan.Columns.Contains("vendor_or_workshop") Then
                    dgvLaporan.Columns("vendor_or_workshop").HeaderText = "Bengkel / Vendor"
                    dgvLaporan.Columns("vendor_or_workshop").FillWeight = 115
                    ModTheme.AturRataKiriKolom(dgvLaporan, "vendor_or_workshop")
                End If
                If dgvLaporan.Columns.Contains("amount") Then
                    dgvLaporan.Columns("amount").HeaderText = "Nominal"
                    dgvLaporan.Columns("amount").FillWeight = 95
                    ModTheme.AturRataKananKolom(dgvLaporan, "amount")
                End If

            Case "Rekap Keterlambatan & Denda"
                If dgvLaporan.Columns.Contains("report_date") Then
                    dgvLaporan.Columns("report_date").HeaderText = "Tanggal Kembali"
                    dgvLaporan.Columns("report_date").FillWeight = 88
                    ModTheme.AturRataTengahKolom(dgvLaporan, "report_date")
                End If
                If dgvLaporan.Columns.Contains("rental_code") Then
                    dgvLaporan.Columns("rental_code").HeaderText = "Kode Sewa"
                    dgvLaporan.Columns("rental_code").FillWeight = 105
                    ModTheme.AturRataKiriKolom(dgvLaporan, "rental_code")
                End If
                If dgvLaporan.Columns.Contains("customer_name") Then
                    dgvLaporan.Columns("customer_name").HeaderText = "Nama Pelanggan"
                    dgvLaporan.Columns("customer_name").FillWeight = 115
                    ModTheme.AturRataKiriKolom(dgvLaporan, "customer_name")
                End If
                If dgvLaporan.Columns.Contains("vehicle_info") Then
                    dgvLaporan.Columns("vehicle_info").HeaderText = "Unit Kendaraan"
                    dgvLaporan.Columns("vehicle_info").FillWeight = 170
                    ModTheme.AturRataKiriKolom(dgvLaporan, "vehicle_info")
                End If
                If dgvLaporan.Columns.Contains("late_days") Then
                    dgvLaporan.Columns("late_days").HeaderText = "Hari Telat"
                    dgvLaporan.Columns("late_days").FillWeight = 72
                    ModTheme.AturRataKananKolom(dgvLaporan, "late_days")
                End If
                If dgvLaporan.Columns.Contains("late_fee") Then
                    dgvLaporan.Columns("late_fee").HeaderText = "Denda Telat"
                    dgvLaporan.Columns("late_fee").FillWeight = 92
                    ModTheme.AturRataKananKolom(dgvLaporan, "late_fee")
                End If
                If dgvLaporan.Columns.Contains("damage_fee") Then
                    dgvLaporan.Columns("damage_fee").HeaderText = "Biaya Kerusakan"
                    dgvLaporan.Columns("damage_fee").FillWeight = 95
                    ModTheme.AturRataKananKolom(dgvLaporan, "damage_fee")
                End If
                If dgvLaporan.Columns.Contains("final_settled_amount") Then
                    dgvLaporan.Columns("final_settled_amount").HeaderText = "Total Dibayar"
                    dgvLaporan.Columns("final_settled_amount").FillWeight = 98
                    ModTheme.AturRataKananKolom(dgvLaporan, "final_settled_amount")
                End If
        End Select
    End Sub

    Private Sub dgvLaporan_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvLaporan.CellFormatting
        If e.RowIndex < 0 OrElse e.Value Is Nothing OrElse IsDBNull(e.Value) Then Return

        Dim namaKolom As String = dgvLaporan.Columns(e.ColumnIndex).Name
        If namaKolom = "report_date" Then
            e.Value = ModHelper.ToSafeDateTime(e.Value).ToString("dd/MM/yyyy")
            e.FormattingApplied = True
        ElseIf namaKolom = "amount" OrElse namaKolom = "late_fee" OrElse namaKolom = "damage_fee" OrElse namaKolom = "final_settled_amount" Then
            Dim nominal As Decimal = ModHelper.ToSafeDecimal(e.Value)
            e.Value = ModHelper.FormatRupiah(nominal)
            e.FormattingApplied = True
        End If
    End Sub

    Private Sub dgvLaporan_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvLaporan.CellPainting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvLaporan.Columns(e.ColumnIndex).Name = "payment_type" Then
            ModTheme.GambarPilStatusGrid(dgvLaporan, e)
        End If
    End Sub

    Private Sub cboJenisLaporan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboJenisLaporan.SelectedIndexChanged
        If sedangMemuatAwal Then Return
        MuatLaporanLengkap()
    End Sub

    Private Sub btnTampilkanLaporan_Click(sender As Object, e As EventArgs) Handles btnTampilkanLaporan.Click
        MuatLaporanLengkap()
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        If dgvLaporan.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada data laporan untuk diekspor.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        sfdExcel.FileName = $"Laporan_RentFlow_{DateTime.Now:yyyyMMdd}.xlsx"
        If sfdExcel.ShowDialog(Me) <> DialogResult.OK Then Return

        Try
            Using wb As New XLWorkbook()
                Dim ws As IXLWorksheet = wb.Worksheets.Add("Laporan RentFlow")
                Dim jenisLaporan As String = Convert.ToString(cboJenisLaporan.SelectedItem)

                ws.Cell(1, 1).Value = "RENTFLOW - " & jenisLaporan.ToUpperInvariant()
                ws.Cell(1, 1).Style.Font.Bold = True
                ws.Cell(1, 1).Style.Font.FontSize = 14

                ws.Cell(2, 1).Value = $"Periode: {dtpDariTanggal.Value:dd/MM/yyyy} s.d. {dtpSampaiTanggal.Value:dd/MM/yyyy}"
                ws.Cell(2, 1).Style.Font.Italic = True

                Dim indeksKolomExcel As Integer = 1
                For Each col As DataGridViewColumn In dgvLaporan.Columns
                    If col.Visible Then
                        Dim cellHeader As IXLCell = ws.Cell(4, indeksKolomExcel)
                        cellHeader.Value = col.HeaderText
                        cellHeader.Style.Font.Bold = True
                        cellHeader.Style.Font.FontColor = XLColor.White
                        cellHeader.Style.Fill.BackgroundColor = XLColor.FromHtml("#211812")
                        cellHeader.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                        indeksKolomExcel += 1
                    End If
                Next

                Dim barisExcel As Integer = 5
                For Each row As DataGridViewRow In dgvLaporan.Rows
                    If Not row.IsNewRow Then
                        indeksKolomExcel = 1
                        For Each col As DataGridViewColumn In dgvLaporan.Columns
                            If col.Visible Then
                                Dim valRaw As Object = row.Cells(col.Index).Value
                                Dim cellData As IXLCell = ws.Cell(barisExcel, indeksKolomExcel)

                                If valRaw Is Nothing OrElse IsDBNull(valRaw) Then
                                    cellData.Value = "-"
                                ElseIf col.Name = "report_date" Then
                                    cellData.Value = ModHelper.ToSafeDateTime(valRaw).ToString("dd/MM/yyyy")
                                ElseIf col.Name = "amount" OrElse col.Name = "late_fee" OrElse col.Name = "damage_fee" OrElse col.Name = "final_settled_amount" Then
                                    cellData.Value = ModHelper.ToSafeDecimal(valRaw)
                                    cellData.Style.NumberFormat.Format = "#,##0"
                                Else
                                    cellData.Value = Convert.ToString(valRaw)
                                End If

                                cellData.Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                                cellData.Style.Border.OutsideBorderColor = XLColor.FromHtml("#E5D8C6")
                                indeksKolomExcel += 1
                            End If
                        Next
                        barisExcel += 1
                    End If
                Next

                ws.Columns().AdjustToContents()
                wb.SaveAs(sfdExcel.FileName)
            End Using

            MessageBox.Show("Laporan berhasil diekspor ke file Excel:" & Environment.NewLine & sfdExcel.FileName, "Ekspor Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal mengekspor laporan ke Excel:" & Environment.NewLine & ex.Message, "Kesalahan Ekspor", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
