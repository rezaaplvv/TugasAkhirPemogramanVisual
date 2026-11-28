Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Text.Json

Public Class UcDashboard
    Private daftarLabelBulan As New List(Of String)()
    Private daftarNilaiBulan As New List(Of Decimal)()
    Private daftarRectBatang As New List(Of RectangleF)()
    Private indeksBatangHover As Integer = -1
    Private cmsDashboardAktif As New ContextMenuStrip()
    Private mnuAmbilUnitDash As ToolStripMenuItem
    Private mnuKembaliDash As ToolStripMenuItem
    Private pnlBadgeMaintenance As RoundedPanel
    Private lblBadgeMaintenance As Label
    Private pnlBadgeBookingHariIni As RoundedPanel
    Private lblBadgeBookingHariIni As Label
    Private jumlahUnitMaintenanceSaatIni As Integer = 0
    Private tipBadgeDashboard As New ToolTip()
    Private sedangAturScrollPadding As Boolean = False

    Private Sub UcDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AutoScroll = True
        InisialisasiBadgeHeaderTabel()
        ModTheme.StyleDataGridView(dgvTransaksiAktif)
        dgvTransaksiAktif.ColumnHeadersHeight = 36
        dgvTransaksiAktif.RowTemplate.Height = 34
        btnRefreshDashboard.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground

        SiapkanMenuKonteksDashboard()
        AturTampilanBerdasarkanRole()
        MuatDataDashboard()
        SesuaikanTataLetakScroll()
    End Sub

    Private Sub InisialisasiBadgeHeaderTabel()
        ' Jadikan badge Terlambat tampil solid crimson berkelas (non-slop) & bisa diklik
        pnlBadgeTerlambat.BackColor = ModTheme.ColorDanger
        pnlBadgeTerlambat.BorderColor = ModTheme.ColorDanger
        pnlBadgeTerlambat.BorderThickness = 0
        pnlBadgeTerlambat.Cursor = Cursors.Hand
        lblBadgeTerlambat.ForeColor = Color.White
        lblBadgeTerlambat.Cursor = Cursors.Hand
        tipBadgeDashboard.SetToolTip(pnlBadgeTerlambat, "Klik untuk membuka halaman Transaksi Sewa")
        tipBadgeDashboard.SetToolTip(lblBadgeTerlambat, "Klik untuk membuka halaman Transaksi Sewa")
        AddHandler pnlBadgeTerlambat.Click, Sub(s As Object, e As EventArgs) BukaHalamanTransaksiDariDashboard()
        AddHandler lblBadgeTerlambat.Click, Sub(s As Object, e As EventArgs) BukaHalamanTransaksiDariDashboard()

        ' Badge Maintenance solid warm slate
        pnlBadgeMaintenance = BuatPilHeaderSolid(
            Color.FromArgb(87, 83, 78),
            "0 Maintenance",
            106,
            "Klik untuk membuka menu Operasional & Perawatan Unit",
            Sub()
                Dim frmUtama As FrmMain = TryCast(Me.FindForm(), FrmMain)
                If frmUtama IsNot Nothing Then frmUtama.BukaHalamanOperasional()
            End Sub,
            lblBadgeMaintenance
        )

        ' Badge Booking Hari Ini solid caramel
        pnlBadgeBookingHariIni = BuatPilHeaderSolid(
            Color.FromArgb(184, 115, 51),
            "0 Booking Hari Ini",
            124,
            "Klik untuk konfirmasi ambil unit di Transaksi Sewa",
            Sub() BukaHalamanTransaksiDariDashboard(),
            lblBadgeBookingHariIni
        )

        pnlHeaderTabelAktif.Controls.Add(pnlBadgeMaintenance)
        pnlHeaderTabelAktif.Controls.Add(pnlBadgeBookingHariIni)
    End Sub

    Private Function BuatPilHeaderSolid(
        warnaBg As Color,
        teksAwal As String,
        lebar As Integer,
        teksTooltip As String,
        aksiKlik As Action,
        ByRef lblOut As Label
    ) As RoundedPanel
        Dim pnl As New RoundedPanel() With {
            .AccentLeftWidth = 0,
            .BackColor = warnaBg,
            .BorderColor = warnaBg,
            .BorderThickness = 0,
            .CornerRadius = 11,
            .Cursor = Cursors.Hand,
            .Location = New Point(320, 3),
            .Size = New Size(lebar, 22),
            .Visible = False
        }
        lblOut = New Label() With {
            .BackColor = Color.Transparent,
            .Cursor = Cursors.Hand,
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Text = teksAwal,
            .TextAlign = ContentAlignment.MiddleCenter
        }
        pnl.Controls.Add(lblOut)

        tipBadgeDashboard.SetToolTip(pnl, teksTooltip)
        tipBadgeDashboard.SetToolTip(lblOut, teksTooltip)
        AddHandler pnl.Click, Sub(s As Object, e As EventArgs) aksiKlik()
        AddHandler lblOut.Click, Sub(s As Object, e As EventArgs) aksiKlik()
        Return pnl
    End Function

    Private Sub BukaHalamanTransaksiDariDashboard()
        Dim frmUtama As FrmMain = TryCast(Me.FindForm(), FrmMain)
        If frmUtama IsNot Nothing Then
            frmUtama.BukaHalamanTransaksi()
        End If
    End Sub

    Private Sub PerbaruiPilPeringatanHeader(jumlahTerlambat As Integer, jumlahMaintenance As Integer, jumlahBookingHariIni As Integer)
        If jumlahTerlambat > 0 Then
            lblBadgeTerlambat.Text = $"{jumlahTerlambat} Terlambat"
            pnlBadgeTerlambat.Width = Math.Max(92, TextRenderer.MeasureText(lblBadgeTerlambat.Text, lblBadgeTerlambat.Font).Width + 18)
            pnlBadgeTerlambat.Visible = True
        Else
            pnlBadgeTerlambat.Visible = False
        End If

        If jumlahMaintenance > 0 Then
            lblBadgeMaintenance.Text = $"{jumlahMaintenance} Maintenance"
            pnlBadgeMaintenance.Width = Math.Max(102, TextRenderer.MeasureText(lblBadgeMaintenance.Text, lblBadgeMaintenance.Font).Width + 18)
            pnlBadgeMaintenance.Visible = True
        Else
            pnlBadgeMaintenance.Visible = False
        End If

        If jumlahBookingHariIni > 0 Then
            lblBadgeBookingHariIni.Text = $"{jumlahBookingHariIni} Siap Ambil"
            pnlBadgeBookingHariIni.Width = Math.Max(94, TextRenderer.MeasureText(lblBadgeBookingHariIni.Text, lblBadgeBookingHariIni.Font).Width + 18)
            pnlBadgeBookingHariIni.Visible = True
        Else
            pnlBadgeBookingHariIni.Visible = False
        End If

        SusunPosisiBadgeHeader()
    End Sub

    Private Sub SusunPosisiBadgeHeader()
        If pnlHeaderTabelAktif Is Nothing OrElse lblJudulTabelAktif Is Nothing Then Return
        Dim posX As Integer = lblJudulTabelAktif.Right + 12
        Dim batasKanan As Integer = btnRefreshDashboard.Left - 10

        Dim daftarBadge As RoundedPanel() = {pnlBadgeTerlambat, pnlBadgeBookingHariIni, pnlBadgeMaintenance}
        For Each badge As RoundedPanel In daftarBadge
            If badge IsNot Nothing AndAlso badge.Visible Then
                If posX + badge.Width <= batasKanan Then
                    badge.Location = New Point(posX, 3)
                    posX += badge.Width + 6
                Else
                    badge.Visible = False
                End If
            End If
        Next
    End Sub

    Private Sub UcDashboard_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        SesuaikanTataLetakScroll()
        SusunPosisiBadgeHeader()
    End Sub

    Private Sub SesuaikanTataLetakScroll()
        If sedangAturScrollPadding OrElse Me.IsDisposed Then Return
        sedangAturScrollPadding = True
        Try
            If Not ModSession.IsAdmin() Then
                pnlTabelAktif.Height = Math.Max(380, Me.ClientSize.Height - tlpKartuStatistik.Height - 16)
            Else
                pnlTabelAktif.Height = 380
            End If

            Dim perluScrollbar As Boolean = Me.VerticalScroll.Visible OrElse (Me.DisplayRectangle.Height > Me.ClientSize.Height)
            Dim padKanan As Integer = If(perluScrollbar, 10, 0)
            Dim padBaru As New Padding(0, 0, padKanan, 10)
            If Me.Padding <> padBaru Then
                Me.Padding = padBaru
            End If
        Finally
            sedangAturScrollPadding = False
        End Try
    End Sub

    Private Sub SiapkanMenuKonteksDashboard()
        cmsDashboardAktif.BackColor = Color.White
        cmsDashboardAktif.Font = New Font("Segoe UI", 9.0F)
        cmsDashboardAktif.ShowImageMargin = False

        Dim mnuWa As New ToolStripMenuItem("Kirim Pengingat WhatsApp")
        Dim mnuBayar As New ToolStripMenuItem("Bayar Sisa & Riwayat")
        mnuAmbilUnitDash = New ToolStripMenuItem("Konfirmasi Ambil Unit (Booking)")
        mnuKembaliDash = New ToolStripMenuItem("Proses Pengembalian")

        AddHandler mnuWa.Click, Sub(s As Object, ev As EventArgs)
                                    Dim idSewa As Integer = AmbilRentalIdTerpilihDashboard()
                                    If idSewa > 0 Then
                                        ModHelper.BukaWhatsAppTransaksi(idSewa, Me)
                                    End If
                                End Sub
        AddHandler mnuBayar.Click, Sub(s As Object, ev As EventArgs)
                                       Dim idSewa As Integer = AmbilRentalIdTerpilihDashboard()
                                       If idSewa > 0 Then
                                           Using dlg As New FrmRentalPaymentDialog(idSewa)
                                               If dlg.ShowDialog(Me) = DialogResult.OK Then
                                                   MuatDataDashboard()
                                               End If
                                           End Using
                                       End If
                                   End Sub
        AddHandler mnuAmbilUnitDash.Click, Sub(s As Object, ev As EventArgs) KonfirmasiAmbilUnitDashboard()
        AddHandler mnuKembaliDash.Click, Sub(s As Object, ev As EventArgs) BukaPengembalianDariDashboard()

        cmsDashboardAktif.Items.AddRange(New ToolStripItem() {mnuWa, mnuBayar, New ToolStripSeparator(), mnuAmbilUnitDash, mnuKembaliDash})
    End Sub

    Private Function AmbilRentalIdTerpilihDashboard() As Integer
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvTransaksiAktif)
        If baris Is Nothing OrElse Not dgvTransaksiAktif.Columns.Contains("rental_id") Then Return 0
        Return ModHelper.ToSafeInteger(baris.Cells("rental_id").Value)
    End Function

    Private Function BarisTerpilihReserved() As Boolean
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvTransaksiAktif)
        If baris Is Nothing OrElse Not dgvTransaksiAktif.Columns.Contains("status") Then Return False
        Return String.Equals(Convert.ToString(baris.Cells("status").Value), "Reserved", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Sub KonfirmasiAmbilUnitDashboard()
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvTransaksiAktif)
        If baris Is Nothing OrElse Not dgvTransaksiAktif.Columns.Contains("rental_id") Then Return

        Dim idSewa As Integer = ModHelper.ToSafeInteger(baris.Cells("rental_id").Value)
        Dim kodeSewa As String = Convert.ToString(baris.Cells("rental_code").Value)
        Dim namaPelanggan As String = Convert.ToString(baris.Cells("customer_name").Value)
        If idSewa <= 0 Then Return

        Dim konfirmasi As DialogResult = MessageBox.Show(
            $"Konfirmasi pengambilan unit oleh {namaPelanggan} untuk transaksi {kodeSewa}?" & Environment.NewLine &
            "Status transaksi akan menjadi Active dan status kendaraan menjadi Rented.",
            "Konfirmasi Ambil Unit",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )
        If konfirmasi <> DialogResult.Yes Then Return

        Try
            Using doc As JsonDocument = SupabaseApi.CallRpcObject("rpc_aktifkan_sewa", New Dictionary(Of String, Object) From {
                {"p_rental_id", idSewa}
            })
                Dim root As JsonElement = doc.RootElement
                Dim elOk As JsonElement
                If root.TryGetProperty("success", elOk) AndAlso elOk.ValueKind = JsonValueKind.False Then
                    Dim elMsg As JsonElement
                    Dim pesan As String = If(root.TryGetProperty("message", elMsg) AndAlso elMsg.ValueKind = JsonValueKind.String,
                                             elMsg.GetString(),
                                             "Transaksi ini tidak lagi berstatus Reserved.")
                    MessageBox.Show(pesan, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            MuatDataDashboard()
            MessageBox.Show($"Transaksi {kodeSewa} berhasil diaktifkan (Active).", "Pengambilan Unit Tercatat", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal mengaktifkan transaksi:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BukaPengembalianDariDashboard()
        If BarisTerpilihReserved() Then
            KonfirmasiAmbilUnitDashboard()
            Return
        End If

        Dim idSewa As Integer = AmbilRentalIdTerpilihDashboard()
        If idSewa <= 0 Then Return

        Using dlg As New FrmReturnDialog(idSewa)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataDashboard()
            End If
        End Using
    End Sub

    Private Sub dgvTransaksiAktif_MouseDown(sender As Object, e As MouseEventArgs) Handles dgvTransaksiAktif.MouseDown
        If e.Button <> MouseButtons.Right Then Return
        Dim hit As DataGridView.HitTestInfo = dgvTransaksiAktif.HitTest(e.X, e.Y)
        If hit.RowIndex >= 0 Then
            dgvTransaksiAktif.ClearSelection()
            dgvTransaksiAktif.Rows(hit.RowIndex).Selected = True
            dgvTransaksiAktif.CurrentCell = dgvTransaksiAktif.Rows(hit.RowIndex).Cells("rental_code")
            Dim adalahReserved As Boolean = BarisTerpilihReserved()
            mnuAmbilUnitDash.Visible = adalahReserved
            mnuKembaliDash.Enabled = Not adalahReserved
            cmsDashboardAktif.Show(dgvTransaksiAktif, e.Location)
        End If
    End Sub

    Private Sub dgvTransaksiAktif_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTransaksiAktif.CellDoubleClick
        If e.RowIndex >= 0 Then
            If BarisTerpilihReserved() Then
                KonfirmasiAmbilUnitDashboard()
            Else
                BukaPengembalianDariDashboard()
            End If
        End If
    End Sub

    Private Sub AturTampilanBerdasarkanRole()
        Dim adalahAdmin As Boolean = ModSession.IsAdmin()
        pnlKartuPendapatan.Visible = adalahAdmin
        pnlGrafikContainer.Visible = adalahAdmin
        pnlSpacerTengah.Visible = adalahAdmin

        If adalahAdmin Then
            tlpKartuStatistik.ColumnStyles(0) = New ColumnStyle(SizeType.Percent, 25.0F)
            tlpKartuStatistik.ColumnStyles(1) = New ColumnStyle(SizeType.Percent, 25.0F)
            tlpKartuStatistik.ColumnStyles(2) = New ColumnStyle(SizeType.Percent, 25.0F)
            tlpKartuStatistik.ColumnStyles(3) = New ColumnStyle(SizeType.Percent, 25.0F)
            pnlKartuDisewa.Margin = New Padding(4, 0, 8, 0)
        Else
            tlpKartuStatistik.ColumnStyles(0) = New ColumnStyle(SizeType.Percent, 33.33F)
            tlpKartuStatistik.ColumnStyles(1) = New ColumnStyle(SizeType.Percent, 33.33F)
            tlpKartuStatistik.ColumnStyles(2) = New ColumnStyle(SizeType.Percent, 33.34F)
            tlpKartuStatistik.ColumnStyles(3) = New ColumnStyle(SizeType.Absolute, 0.0F)
            pnlKartuDisewa.Margin = New Padding(4, 0, 0, 0)
        End If
    End Sub

    Public Sub MuatDataDashboard()
        Try
            MuatKartuStatistik()
            If ModSession.IsAdmin() Then
                MuatDataGrafikPendapatan()
            End If
            MuatTabelTransaksiAktif()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data dashboard:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub MuatKartuStatistik()
        Dim dtUnit As DataTable = SupabaseApi.CallRpcDataTable("rpc_dashboard_statistik")
        Dim nominalBulanIni As Decimal = 0D
        Dim nominalBulanLalu As Decimal = 0D

        If dtUnit.Rows.Count > 0 Then
            Dim rowUnit As DataRow = dtUnit.Rows(0)
            Dim totalUnit As Integer = ModHelper.ToSafeInteger(rowUnit("total_unit"))
            Dim tersedia As Integer = ModHelper.ToSafeInteger(rowUnit("tersedia"))
            Dim disewa As Integer = ModHelper.ToSafeInteger(rowUnit("disewa"))
            Dim perawatan As Integer = ModHelper.ToSafeInteger(rowUnit("perawatan"))
            If dtUnit.Columns.Contains("bulan_ini") Then
                nominalBulanIni = ModHelper.ToSafeDecimal(rowUnit("bulan_ini"))
            End If
            If dtUnit.Columns.Contains("bulan_lalu") Then
                nominalBulanLalu = ModHelper.ToSafeDecimal(rowUnit("bulan_lalu"))
            End If
            jumlahUnitMaintenanceSaatIni = perawatan

            lblNilaiTotalUnit.Text = totalUnit.ToString()
            lblNilaiTersedia.Text = tersedia.ToString()
            lblNilaiDisewa.Text = disewa.ToString()

            If perawatan > 0 Then
                lblSubTotalUnit.Text = $"{perawatan} unit dalam perawatan"
            Else
                lblSubTotalUnit.Text = $"{tersedia} tersedia {ChrW(&HB7)} {disewa} disewa"
            End If
        Else
            jumlahUnitMaintenanceSaatIni = 0
            lblNilaiTotalUnit.Text = "0"
            lblNilaiTersedia.Text = "0"
            lblNilaiDisewa.Text = "0"
            lblSubTotalUnit.Text = "Total unit terdaftar"
        End If

        If ModSession.IsAdmin() Then
            lblNilaiPendapatan.Text = ModHelper.FormatRupiah(nominalBulanIni)

            If nominalBulanLalu > 0D Then
                Dim selisihPersen As Double = CDbl((nominalBulanIni - nominalBulanLalu) / nominalBulanLalu) * 100.0
                Dim tanda As String = If(selisihPersen >= 0, "+", "")
                lblSubPendapatan.Text = $"{tanda}{selisihPersen:0.#}% vs bulan lalu"
                lblSubPendapatan.ForeColor = If(selisihPersen >= 0, Color.FromArgb(134, 239, 172), ModTheme.ColorGold)
            ElseIf nominalBulanIni > 0D Then
                lblSubPendapatan.Text = "Pemasukan baru bulan ini"
                lblSubPendapatan.ForeColor = ModTheme.ColorGold
            Else
                lblSubPendapatan.Text = "Belum ada pemasukan"
                lblSubPendapatan.ForeColor = ModTheme.ColorSidebarMuted
            End If
        End If
    End Sub

    Private Sub MuatDataGrafikPendapatan()
        daftarLabelBulan.Clear()
        daftarNilaiBulan.Clear()
        indeksBatangHover = -1

        Dim bulanAwal As DateTime = New DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5)
        Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_dashboard_grafik", New Dictionary(Of String, Object) From {
            {"p_tanggal_awal", bulanAwal.ToString("yyyy-MM-dd")}
        })
        Dim kamusPendapatan As New Dictionary(Of String, Decimal)()

        For Each row As DataRow In dt.Rows
            Dim thn As Integer = ModHelper.ToSafeInteger(row("tahun"))
            Dim bln As Integer = ModHelper.ToSafeInteger(row("bulan"))
            Dim tot As Decimal = ModHelper.ToSafeDecimal(row("total"))
            Dim kunci As String = $"{thn}-{bln:D2}"
            kamusPendapatan(kunci) = tot
        Next

        Dim totalEnamBulan As Decimal = 0D
        For i As Integer = 0 To 5
            Dim tglBulan As DateTime = bulanAwal.AddMonths(i)
            Dim kunci As String = $"{tglBulan.Year}-{tglBulan.Month:D2}"
            Dim labelBulan As String = tglBulan.ToString("MMM yyyy", ModHelper.BudayaId)
            Dim nilaiBulan As Decimal = If(kamusPendapatan.ContainsKey(kunci), kamusPendapatan(kunci), 0D)

            totalEnamBulan += nilaiBulan
            daftarLabelBulan.Add(labelBulan)
            daftarNilaiBulan.Add(nilaiBulan)
        Next

        Dim rataRataBulan As Decimal = Math.Round(totalEnamBulan / 6D, 0, MidpointRounding.AwayFromZero)
        lblRingkasanGrafik.Text = $"Total 6 Bulan: {ModHelper.FormatRupiah(totalEnamBulan)}  |  Rata-rata: {ModHelper.FormatRupiah(rataRataBulan)}/bln"

        pnlGrafik.Invalidate()
    End Sub

    Private Sub MuatTabelTransaksiAktif()
        Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_dashboard_transaksi_aktif")
        Dim jumlahTerlambat As Integer = 0
        Dim jumlahBookingHariIni As Integer = 0

        For Each row As DataRow In dt.Rows
            Dim statusBaris As String = Convert.ToString(row("status"))
            Dim tglMulai As DateTime = ModHelper.ToSafeDateTime(row("start_date")).Date
            Dim tglKembali As DateTime = ModHelper.ToSafeDateTime(row("end_date")).Date
            If String.Equals(statusBaris, "Active", StringComparison.OrdinalIgnoreCase) AndAlso tglKembali < DateTime.Today Then
                jumlahTerlambat += 1
            ElseIf String.Equals(statusBaris, "Reserved", StringComparison.OrdinalIgnoreCase) AndAlso tglMulai <= DateTime.Today Then
                jumlahBookingHariIni += 1
            End If
        Next

        If jumlahTerlambat > 0 Then
            lblSubDisewa.Text = $"{jumlahTerlambat} unit terlambat kembali"
            lblSubDisewa.ForeColor = ModTheme.ColorDanger
        Else
            lblSubDisewa.Text = "Proses sewa aktif"
            lblSubDisewa.ForeColor = ModTheme.ColorTextSecondary
        End If

        PerbaruiPilPeringatanHeader(jumlahTerlambat, jumlahUnitMaintenanceSaatIni, jumlahBookingHariIni)

        dgvTransaksiAktif.DataSource = dt

        If dgvTransaksiAktif.Columns.Contains("rental_id") Then
            dgvTransaksiAktif.Columns("rental_id").Visible = False
        End If
        If dgvTransaksiAktif.Columns.Contains("rental_code") Then
            dgvTransaksiAktif.Columns("rental_code").HeaderText = "Kode Sewa"
            dgvTransaksiAktif.Columns("rental_code").FillWeight = 17
            ModTheme.AturRataKiriKolom(dgvTransaksiAktif, "rental_code")
        End If
        If dgvTransaksiAktif.Columns.Contains("customer_name") Then
            dgvTransaksiAktif.Columns("customer_name").HeaderText = "Nama Pelanggan"
            dgvTransaksiAktif.Columns("customer_name").FillWeight = 18
            ModTheme.AturRataKiriKolom(dgvTransaksiAktif, "customer_name")
        End If
        If dgvTransaksiAktif.Columns.Contains("vehicle_info") Then
            dgvTransaksiAktif.Columns("vehicle_info").HeaderText = "Unit Kendaraan"
            dgvTransaksiAktif.Columns("vehicle_info").FillWeight = 26
            ModTheme.AturRataKiriKolom(dgvTransaksiAktif, "vehicle_info")
        End If
        If dgvTransaksiAktif.Columns.Contains("start_date") Then
            dgvTransaksiAktif.Columns("start_date").HeaderText = "Tgl Mulai"
            dgvTransaksiAktif.Columns("start_date").DefaultCellStyle.Format = "dd/MM/yyyy"
            dgvTransaksiAktif.Columns("start_date").FillWeight = 10
            ModTheme.AturRataTengahKolom(dgvTransaksiAktif, "start_date")
        End If
        If dgvTransaksiAktif.Columns.Contains("end_date") Then
            dgvTransaksiAktif.Columns("end_date").HeaderText = "Jadwal Kembali"
            dgvTransaksiAktif.Columns("end_date").DefaultCellStyle.Format = "dd/MM/yyyy"
            dgvTransaksiAktif.Columns("end_date").FillWeight = 11
            ModTheme.AturRataTengahKolom(dgvTransaksiAktif, "end_date")
        End If
        If dgvTransaksiAktif.Columns.Contains("remaining_balance") Then
            dgvTransaksiAktif.Columns("remaining_balance").HeaderText = "Sisa Tagihan"
            dgvTransaksiAktif.Columns("remaining_balance").FillWeight = 12
            ModTheme.AturRataKananKolom(dgvTransaksiAktif, "remaining_balance")
        End If
        If dgvTransaksiAktif.Columns.Contains("status") Then
            dgvTransaksiAktif.Columns("status").HeaderText = "Status"
            dgvTransaksiAktif.Columns("status").FillWeight = 16
            ModTheme.AturRataTengahKolom(dgvTransaksiAktif, "status")
        End If
    End Sub

    Private Sub dgvTransaksiAktif_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvTransaksiAktif.CellFormatting
        If e.RowIndex < 0 OrElse e.Value Is Nothing OrElse IsDBNull(e.Value) Then Return

        Dim baris As DataGridViewRow = dgvTransaksiAktif.Rows(e.RowIndex)
        Dim terlambat As Boolean = False

        If dgvTransaksiAktif.Columns.Contains("status") AndAlso dgvTransaksiAktif.Columns.Contains("end_date") Then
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

        Dim namaKolom As String = dgvTransaksiAktif.Columns(e.ColumnIndex).Name
        If namaKolom = "start_date" Then
            e.Value = ModHelper.ToSafeDateTime(e.Value).ToString("dd/MM/yyyy")
            e.FormattingApplied = True
        ElseIf namaKolom = "end_date" Then
            e.Value = ModHelper.ToSafeDateTime(e.Value).ToString("dd/MM/yyyy")
            If terlambat AndAlso e.CellStyle IsNot Nothing Then
                e.CellStyle.ForeColor = ModTheme.ColorDanger
                e.CellStyle.Font = ModTheme.FontGridBold
            End If
            e.FormattingApplied = True
        ElseIf namaKolom = "remaining_balance" Then
            Dim nominal As Decimal = ModHelper.ToSafeDecimal(e.Value)
            e.Value = ModHelper.FormatRupiah(nominal)
            e.FormattingApplied = True
        ElseIf namaKolom = "status" AndAlso e.CellStyle IsNot Nothing Then
            Dim teksStatus As String = Convert.ToString(e.Value)
            e.CellStyle.Font = ModTheme.FontGridBold
            If terlambat Then
                e.Value = "Active (Terlambat)"
                e.CellStyle.ForeColor = ModTheme.ColorDanger
                e.FormattingApplied = True
            ElseIf String.Equals(teksStatus, "Active", StringComparison.OrdinalIgnoreCase) Then
                e.CellStyle.ForeColor = ModTheme.ColorAccent
            ElseIf String.Equals(teksStatus, "Reserved", StringComparison.OrdinalIgnoreCase) Then
                e.CellStyle.ForeColor = ModTheme.ColorWarning
            End If
        End If
    End Sub

    Private Sub dgvTransaksiAktif_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvTransaksiAktif.CellPainting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvTransaksiAktif.Columns(e.ColumnIndex).Name = "status" Then
            ModTheme.GambarPilStatusGrid(dgvTransaksiAktif, e)
        End If
    End Sub

    Private Function HitungSkalaAtasGrafik(nilaiMaksData As Decimal) As Decimal
        If nilaiMaksData <= 0D Then Return 1000000D

        Dim eksponen As Double = Math.Floor(Math.Log10(CDbl(nilaiMaksData)))
        Dim basis As Decimal = CDec(Math.Pow(10.0, eksponen))
        Dim pengali As Decimal = nilaiMaksData / basis

        Dim kelipatanRapi As Decimal
        If pengali <= 1D Then
            kelipatanRapi = 1D
        ElseIf pengali <= 1.5D Then
            kelipatanRapi = 1.5D
        ElseIf pengali <= 2D Then
            kelipatanRapi = 2D
        ElseIf pengali <= 3D Then
            kelipatanRapi = 3D
        ElseIf pengali <= 4D Then
            kelipatanRapi = 4D
        ElseIf pengali <= 5D Then
            kelipatanRapi = 5D
        ElseIf pengali <= 6D Then
            kelipatanRapi = 6D
        ElseIf pengali <= 8D Then
            kelipatanRapi = 8D
        Else
            kelipatanRapi = 10D
        End If

        Return kelipatanRapi * basis
    End Function

    Private Function FormatSkalaSingkat(nilai As Decimal) As String
        If nilai <= 0D Then Return "Rp 0"
        If nilai >= 1000000000D Then
            Return $"Rp {(nilai / 1000000000D).ToString("0.#", ModHelper.BudayaId)} M"
        ElseIf nilai >= 1000000D Then
            Return $"Rp {(nilai / 1000000D).ToString("0.#", ModHelper.BudayaId)} jt"
        ElseIf nilai >= 1000D Then
            Return $"Rp {(nilai / 1000D).ToString("0.#", ModHelper.BudayaId)} rb"
        End If
        Return ModHelper.FormatRupiah(nilai)
    End Function

    Private Sub pnlGrafik_Paint(sender As Object, e As PaintEventArgs) Handles pnlGrafik.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        daftarRectBatang.Clear()
        If daftarLabelBulan.Count = 0 Then Return

        Dim lebarArea As Integer = pnlGrafik.ClientSize.Width
        Dim tinggiArea As Integer = pnlGrafik.ClientSize.Height
        If lebarArea < 140 OrElse tinggiArea < 80 Then Return

        Dim marginKiri As Integer = 64
        Dim marginKanan As Integer = 16
        Dim marginAtas As Integer = 42
        Dim marginBawah As Integer = 24

        Dim tinggiPlot As Integer = Math.Max(28, tinggiArea - marginAtas - marginBawah)
        Dim lebarPlot As Integer = Math.Max(40, lebarArea - marginKiri - marginKanan)
        Dim tinggiMaksBatang As Single = CSng(tinggiPlot)

        Dim nilaiMaksData As Decimal = 0D
        For Each v As Decimal In daftarNilaiBulan
            If v > nilaiMaksData Then nilaiMaksData = v
        Next
        Dim nilaiSkalaAtas As Decimal = HitungSkalaAtasGrafik(nilaiMaksData)

        Dim yGarisAtas As Integer = marginAtas
        Dim yGarisTengah As Integer = marginAtas + (tinggiPlot \ 2)
        Dim yGarisBawah As Integer = marginAtas + tinggiPlot

        Using penaGrid As New Pen(ModTheme.ColorBorder, 1.0F)
            penaGrid.DashStyle = DashStyle.Dash
            g.DrawLine(penaGrid, marginKiri, yGarisAtas, lebarArea - marginKanan, yGarisAtas)
            g.DrawLine(penaGrid, marginKiri, yGarisTengah, lebarArea - marginKanan, yGarisTengah)
        End Using

        Using penaDasar As New Pen(ModTheme.ColorBorder, 1.5F)
            g.DrawLine(penaDasar, marginKiri, yGarisBawah, lebarArea - marginKanan, yGarisBawah)
        End Using

        Using fontSkala As New Font("Segoe UI", 8.0F, FontStyle.Regular),
              kuasSkala As New SolidBrush(ModTheme.ColorTextSecondary),
              formatSkala As New StringFormat() With {
                  .Alignment = StringAlignment.Far,
                  .LineAlignment = StringAlignment.Center
              }
            g.DrawString(FormatSkalaSingkat(nilaiSkalaAtas), fontSkala, kuasSkala, New RectangleF(0.0F, CSng(yGarisAtas - 9), CSng(marginKiri - 10), 18.0F), formatSkala)
            g.DrawString(FormatSkalaSingkat(nilaiSkalaAtas / 2D), fontSkala, kuasSkala, New RectangleF(0.0F, CSng(yGarisTengah - 9), CSng(marginKiri - 10), 18.0F), formatSkala)
            g.DrawString("Rp 0", fontSkala, kuasSkala, New RectangleF(0.0F, CSng(yGarisBawah - 9), CSng(marginKiri - 10), 18.0F), formatSkala)
        End Using

        Dim jumlahBatang As Integer = daftarLabelBulan.Count
        Dim lebarSlot As Single = CSng(lebarPlot) / CSng(jumlahBatang)
        Dim lebarBatang As Single = Math.Min(54.0F, lebarSlot * 0.44F)

        Using kuasDasarNol As New SolidBrush(ModTheme.ColorBorder),
              kuasDasarNolHover As New SolidBrush(ModTheme.ColorSidebarMuted),
              kuasTeksUtama As New SolidBrush(ModTheme.ColorTextPrimary),
              kuasTeksSekunder As New SolidBrush(ModTheme.ColorTextSecondary),
              kuasTeksAksen As New SolidBrush(ModTheme.ColorAccent),
              fontLabel As New Font("Segoe UI", 8.25F, FontStyle.Bold),
              fontNilai As New Font("Segoe UI", 7.75F, FontStyle.Bold),
              formatTengah As New StringFormat() With {
                  .Alignment = StringAlignment.Center,
                  .LineAlignment = StringAlignment.Center
              }

            For i As Integer = 0 To jumlahBatang - 1
                Dim nilai As Decimal = daftarNilaiBulan(i)
                Dim adalahBulanIni As Boolean = (i = jumlahBatang - 1)
                Dim sedangHover As Boolean = (i = indeksBatangHover)

                Dim xTengah As Single = CSng(marginKiri) + (CSng(i) * lebarSlot) + (lebarSlot / 2.0F)
                Dim xBatang As Single = xTengah - (lebarBatang / 2.0F)
                Dim yDasar As Single = CSng(yGarisBawah)

                daftarRectBatang.Add(New RectangleF(xBatang - 12.0F, CSng(marginAtas) - 18.0F, lebarBatang + 24.0F, tinggiMaksBatang + 36.0F))

                Dim yAtasNilai As Single = yDasar
                If nilai > 0D Then
                    Dim rasio As Single = Math.Min(1.0F, CSng(nilai / nilaiSkalaAtas))
                    Dim tinggiBatang As Single = Math.Max(8.0F, rasio * tinggiMaksBatang)
                    Dim yBatang As Single = yDasar - tinggiBatang
                    yAtasNilai = yBatang

                    Dim rectBatang As New RectangleF(xBatang, yBatang, lebarBatang, tinggiBatang)
                    Dim warnaAtas As Color
                    Dim warnaBawah As Color

                    If sedangHover Then
                        warnaAtas = ModTheme.ColorGold
                        warnaBawah = ModTheme.ColorAccent
                    ElseIf adalahBulanIni Then
                        warnaAtas = ModTheme.ColorAccentLight
                        warnaBawah = ModTheme.ColorAccent
                    Else
                        warnaAtas = ModTheme.ColorAccent
                        warnaBawah = ModTheme.ColorAccentHover
                    End If

                    Using kuasGradasi As New LinearGradientBrush(rectBatang, warnaAtas, warnaBawah, LinearGradientMode.Vertical),
                          pathBatang As GraphicsPath = ModTheme.BuatPathAtasMembulat(rectBatang, 6.0F)
                        g.FillPath(kuasGradasi, pathBatang)
                        If sedangHover Then
                            Using penaSorot As New Pen(ModTheme.ColorAccentHover, 1.5F)
                                g.DrawPath(penaSorot, pathBatang)
                            End Using
                        End If
                    End Using
                Else
                    Dim tinggiNol As Single = 4.0F
                    yAtasNilai = yDasar - tinggiNol
                    Dim rectNol As New RectangleF(xBatang, yAtasNilai, lebarBatang, tinggiNol)
                    Using pathNol As GraphicsPath = ModTheme.BuatPathAtasMembulat(rectNol, 2.0F)
                        g.FillPath(If(sedangHover, kuasDasarNolHover, kuasDasarNol), pathNol)
                    End Using
                End If

                If Not sedangHover Then
                    Dim teksNilai As String = ModHelper.FormatRupiah(nilai)
                    Dim yTeksNilai As Single = yAtasNilai - 17.0F
                    Dim rectNilai As New RectangleF(xTengah - (lebarSlot / 2.0F), yTeksNilai, lebarSlot, 15.0F)
                    Dim kuasNilai As SolidBrush = If(nilai > 0D AndAlso adalahBulanIni, kuasTeksAksen, If(nilai > 0D, kuasTeksUtama, kuasTeksSekunder))
                    g.DrawString(teksNilai, fontNilai, kuasNilai, rectNilai, formatTengah)
                End If

                Dim rectBulan As New RectangleF(xTengah - (lebarSlot / 2.0F), yDasar + 4.0F, lebarSlot, 18.0F)
                g.DrawString(daftarLabelBulan(i), fontLabel, If(adalahBulanIni OrElse sedangHover, kuasTeksUtama, kuasTeksSekunder), rectBulan, formatTengah)
            Next

            If indeksBatangHover >= 0 AndAlso indeksBatangHover < jumlahBatang Then
                GambarTooltipBatang(g, indeksBatangHover, lebarArea, marginKiri, lebarSlot, formatTengah)
            End If
        End Using
    End Sub

    Private Sub GambarTooltipBatang(
        g As Graphics,
        indeks As Integer,
        lebarArea As Integer,
        marginKiri As Integer,
        lebarSlot As Single,
        formatTengah As StringFormat
    )
        Dim nilai As Decimal = daftarNilaiBulan(indeks)
        Dim teksJudul As String = $"{daftarLabelBulan(indeks)}  |  {ModHelper.FormatRupiah(nilai)}"
        Dim teksSub As String = "Belum ada pemasukan tercatat"

        If indeks > 0 Then
            Dim nilaiLalu As Decimal = daftarNilaiBulan(indeks - 1)
            If nilaiLalu > 0D Then
                Dim selisihPersen As Double = CDbl((nilai - nilaiLalu) / nilaiLalu) * 100.0
                Dim tanda As String = If(selisihPersen >= 0, "+", "")
                teksSub = $"{tanda}{selisihPersen:0.#}% dibanding bulan sebelumnya"
            ElseIf nilai > 0D Then
                teksSub = "Pemasukan baru dibanding bulan lalu"
            End If
        ElseIf nilai > 0D Then
            teksSub = "Awal periode 6 bulan terakhir"
        End If

        Using fontTipJudul As New Font("Segoe UI", 8.25F, FontStyle.Bold),
              fontTipSub As New Font("Segoe UI", 7.5F, FontStyle.Regular),
              kuasTipBg As New SolidBrush(ModTheme.ColorSidebar),
              kuasTipTeks As New SolidBrush(Color.White),
              kuasTipSub As New SolidBrush(ModTheme.ColorSidebarMuted)

            Dim lebarTip As Single = Math.Max(184.0F, Math.Max(g.MeasureString(teksJudul, fontTipJudul).Width, g.MeasureString(teksSub, fontTipSub).Width) + 20.0F)
            Dim tinggiTip As Single = 35.0F

            Dim xTengah As Single = CSng(marginKiri) + (CSng(indeks) * lebarSlot) + (lebarSlot / 2.0F)
            Dim xTip As Single = Math.Max(CSng(marginKiri), Math.Min(CSng(lebarArea) - lebarTip - 6.0F, xTengah - (lebarTip / 2.0F)))
            Dim yTip As Single = 2.0F

            Dim rectTip As New RectangleF(xTip, yTip, lebarTip, tinggiTip)
            Using pathTip As GraphicsPath = ModTheme.BuatPathMembulat(rectTip, 7.0F)
                g.FillPath(kuasTipBg, pathTip)
            End Using

            Dim rectBaris1 As New RectangleF(xTip + 8.0F, yTip + 2.0F, lebarTip - 16.0F, 15.0F)
            Dim rectBaris2 As New RectangleF(xTip + 8.0F, yTip + 17.0F, lebarTip - 16.0F, 15.0F)
            g.DrawString(teksJudul, fontTipJudul, kuasTipTeks, rectBaris1, formatTengah)
            g.DrawString(teksSub, fontTipSub, kuasTipSub, rectBaris2, formatTengah)
        End Using
    End Sub

    Private Sub pnlGrafik_MouseMove(sender As Object, e As MouseEventArgs) Handles pnlGrafik.MouseMove
        Dim indeksBaru As Integer = -1
        For i As Integer = 0 To daftarRectBatang.Count - 1
            If daftarRectBatang(i).Contains(e.Location) Then
                indeksBaru = i
                Exit For
            End If
        Next

        If indeksBaru <> indeksBatangHover Then
            indeksBatangHover = indeksBaru
            pnlGrafik.Cursor = If(indeksBatangHover >= 0, Cursors.Hand, Cursors.Default)
            pnlGrafik.Invalidate()
        End If
    End Sub

    Private Sub pnlGrafik_MouseLeave(sender As Object, e As EventArgs) Handles pnlGrafik.MouseLeave
        If indeksBatangHover <> -1 Then
            indeksBatangHover = -1
            pnlGrafik.Cursor = Cursors.Default
            pnlGrafik.Invalidate()
        End If
    End Sub

    Private Sub pnlGrafik_Resize(sender As Object, e As EventArgs) Handles pnlGrafik.Resize
        pnlGrafik.Invalidate()
    End Sub

    Private Sub btnRefreshDashboard_Click(sender As Object, e As EventArgs) Handles btnRefreshDashboard.Click
        MuatDataDashboard()
    End Sub
End Class
