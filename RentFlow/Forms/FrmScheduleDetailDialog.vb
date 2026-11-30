Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Text.Json
Imports System.Windows.Forms

Public Class FrmScheduleDetailDialog
    Inherits Form

    Private ReadOnly rentalIdTarget As Integer
    Private kodeSewa As String = String.Empty
    Private namaPelanggan As String = String.Empty
    Private statusSaatIni As String = String.Empty
    Private sisaTagihanSaatIni As Decimal = 0D
    Private adaPerubahanData As Boolean = False

    Private pnlHeader As Panel
    Private lblJudulHeader As Label
    Private lblSubHeader As Label
    Private pnlBody As Panel
    Private pnlKartuInfo As RoundedPanel
    Private lblStatusNilai As Label
    Private lblPelangganNilai As Label
    Private lblTeleponNilai As Label
    Private lblUnitNilai As Label
    Private lblPeriodeNilai As Label
    Private lblCatatanNilai As Label
    Private tlpKeuangan As TableLayoutPanel
    Private lblNilaiTotal As Label
    Private lblNilaiDibayar As Label
    Private lblNilaiSisa As Label
    Private pnlAksiCard As RoundedPanel
    Private flpTombolAksi As FlowLayoutPanel
    Private btnAmbilUnit As RoundedButton
    Private btnProsesKembali As RoundedButton
    Private btnPerpanjang As RoundedButton
    Private btnBayarSisa As RoundedButton
    Private btnWhatsApp As RoundedButton
    Private btnBatalkan As RoundedButton
    Private pnlFooter As Panel
    Private btnTutup As RoundedButton

    Public Sub New(rentalId As Integer)
        MyBase.New()
        Me.rentalIdTarget = rentalId
        InisialisasiKomponen()
    End Sub

    Private Sub InisialisasiKomponen()
        Me.Text = "Informasi Jadwal Transaksi"
        Me.Size = New Size(610, 536)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ShowInTaskbar = False
        Me.BackColor = ModTheme.ColorBackground
        Me.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
        Me.KeyPreview = True

        pnlHeader = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 68,
            .BackColor = ModTheme.ColorSidebar,
            .Padding = New Padding(18, 12, 18, 12)
        }
        lblJudulHeader = New Label() With {
            .Location = New Point(18, 10),
            .Size = New Size(556, 25),
            .Font = New Font("Segoe UI", 12.5F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Text = "Informasi Jadwal Transaksi",
            .UseMnemonic = False
        }
        lblSubHeader = New Label() With {
            .AutoEllipsis = True,
            .Location = New Point(18, 38),
            .Size = New Size(556, 18),
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = ModTheme.ColorGold,
            .Text = "-"
        }
        pnlHeader.Controls.Add(lblJudulHeader)
        pnlHeader.Controls.Add(lblSubHeader)

        pnlFooter = New Panel() With {
            .Dock = DockStyle.Bottom,
            .Height = 52,
            .BackColor = ModTheme.ColorBackground,
            .Padding = New Padding(16, 4, 16, 12)
        }
        btnTutup = New RoundedButton() With {
            .AutoSize = False,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .CornerRadius = 8,
            .Cursor = Cursors.Hand,
            .Dock = DockStyle.Right,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Size = New Size(104, 34),
            .Text = "Tutup",
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseVisualStyleBackColor = False
        }
        btnTutup.FlatAppearance.BorderSize = 0
        btnTutup.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        AddHandler btnTutup.Click, Sub(s As Object, e As EventArgs)
                                       Me.DialogResult = If(adaPerubahanData, DialogResult.OK, DialogResult.Cancel)
                                       Me.Close()
                                   End Sub
        pnlFooter.Controls.Add(btnTutup)

        pnlBody = New Panel() With {
            .Dock = DockStyle.Fill,
            .Padding = New Padding(16, 12, 16, 6)
        }

        pnlKartuInfo = New RoundedPanel() With {
            .Dock = DockStyle.Top,
            .Height = 178,
            .CornerRadius = 12,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .Padding = New Padding(16, 12, 16, 12)
        }

        TambahBarisInfo(pnlKartuInfo, "Pelanggan", 14, lblPelangganNilai, True)
        TambahBarisInfo(pnlKartuInfo, "No. Telepon", 40, lblTeleponNilai, False)
        TambahBarisInfo(pnlKartuInfo, "Unit Kendaraan", 66, lblUnitNilai, True)
        TambahBarisInfo(pnlKartuInfo, "Periode Sewa", 92, lblPeriodeNilai, False)
        TambahBarisInfo(pnlKartuInfo, "Status", 118, lblStatusNilai, True)
        TambahBarisInfo(pnlKartuInfo, "Catatan", 144, lblCatatanNilai, False)

        Dim pnlSpacer1 As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 10,
            .BackColor = ModTheme.ColorBackground
        }

        tlpKeuangan = New TableLayoutPanel() With {
            .ColumnCount = 3,
            .RowCount = 1,
            .Dock = DockStyle.Top,
            .Height = 76,
            .Padding = New Padding(0, 0, 0, 10)
        }
        tlpKeuangan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        tlpKeuangan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        tlpKeuangan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.34F))
        tlpKeuangan.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        Dim kartuTotal As RoundedPanel = BuatKartuRingkas("Total Biaya Sewa", Color.White, ModTheme.ColorBorder, ModTheme.ColorTextSecondary, ModTheme.ColorTextPrimary, lblNilaiTotal)
        kartuTotal.Margin = New Padding(0, 0, 6, 0)
        Dim kartuDibayar As RoundedPanel = BuatKartuRingkas("Sudah Dibayar", Color.White, ModTheme.ColorBorder, ModTheme.ColorTextSecondary, ModTheme.ColorSuccessDark, lblNilaiDibayar)
        kartuDibayar.Margin = New Padding(3, 0, 6, 0)
        Dim kartuSisa As RoundedPanel = BuatKartuRingkas("Sisa Tagihan", ModTheme.ColorSidebar, ModTheme.ColorSidebarBorder, ModTheme.ColorSidebarText, ModTheme.ColorGold, lblNilaiSisa)
        kartuSisa.Margin = New Padding(3, 0, 0, 0)

        tlpKeuangan.Controls.Add(kartuTotal, 0, 0)
        tlpKeuangan.Controls.Add(kartuDibayar, 1, 0)
        tlpKeuangan.Controls.Add(kartuSisa, 2, 0)

        pnlAksiCard = New RoundedPanel() With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .Padding = New Padding(14, 10, 14, 10)
        }
        Dim lblJudulAksi As New Label() With {
            .Dock = DockStyle.Top,
            .Height = 20,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Text = "Aksi Transaksi"
        }
        flpTombolAksi = New FlowLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .FlowDirection = FlowDirection.LeftToRight,
            .Padding = New Padding(0, 6, 0, 0),
            .WrapContents = True
        }

        btnAmbilUnit = BuatTombolAksi(" Ambil Unit", FontAwesome.Sharp.IconChar.Key, Color.White, Color.FromArgb(198, 223, 206), ModTheme.ColorSuccessDark, 118)
        btnProsesKembali = BuatTombolAksi(" Proses Kembali", FontAwesome.Sharp.IconChar.RotateLeft, Color.White, Color.FromArgb(198, 223, 206), ModTheme.ColorSuccessDark, 134)
        btnPerpanjang = BuatTombolAksi(" Perpanjang", FontAwesome.Sharp.IconChar.CalendarPlus, Color.White, ModTheme.ColorInputBorder, ModTheme.ColorTextPrimary, 114)
        btnBayarSisa = BuatTombolAksi(" Bayar Sisa", FontAwesome.Sharp.IconChar.SackDollar, Color.White, ModTheme.ColorInputBorder, ModTheme.ColorTextPrimary, 122)
        btnWhatsApp = BuatTombolAksi(" WhatsApp", FontAwesome.Sharp.IconChar.CommentDots, Color.FromArgb(236, 245, 239), Color.FromArgb(198, 223, 206), ModTheme.ColorSuccessDark, 110)
        btnBatalkan = BuatTombolAksi(" Batalkan", FontAwesome.Sharp.IconChar.Cancel, Color.White, Color.FromArgb(232, 194, 194), Color.FromArgb(153, 27, 27), 104)

        AddHandler btnAmbilUnit.Click, AddressOf HandleKlikAmbilUnit
        AddHandler btnProsesKembali.Click, AddressOf HandleKlikProsesKembali
        AddHandler btnPerpanjang.Click, AddressOf HandleKlikPerpanjang
        AddHandler btnBayarSisa.Click, AddressOf HandleKlikBayarSisa
        AddHandler btnWhatsApp.Click, Sub(s As Object, e As EventArgs) ModHelper.BukaWhatsAppTransaksi(rentalIdTarget, Me)
        AddHandler btnBatalkan.Click, AddressOf HandleKlikBatalkan

        flpTombolAksi.Controls.Add(btnAmbilUnit)
        flpTombolAksi.Controls.Add(btnProsesKembali)
        flpTombolAksi.Controls.Add(btnPerpanjang)
        flpTombolAksi.Controls.Add(btnBayarSisa)
        flpTombolAksi.Controls.Add(btnWhatsApp)
        flpTombolAksi.Controls.Add(btnBatalkan)

        pnlAksiCard.Controls.Add(flpTombolAksi)
        pnlAksiCard.Controls.Add(lblJudulAksi)

        pnlBody.Controls.Add(pnlAksiCard)
        pnlBody.Controls.Add(tlpKeuangan)
        pnlBody.Controls.Add(pnlSpacer1)
        pnlBody.Controls.Add(pnlKartuInfo)

        Me.CancelButton = btnTutup
        AddHandler Me.FormClosing, Sub(s As Object, e As FormClosingEventArgs)
                                       If adaPerubahanData Then
                                           Me.DialogResult = DialogResult.OK
                                       End If
                                   End Sub
        AddHandler Me.Load, Sub(s As Object, e As EventArgs)
                                ModTheme.SesuaikanDialogDenganLayar(Me, True)
                                MuatDetailJadwal()
                            End Sub

        Me.Controls.Add(pnlBody)
        Me.Controls.Add(pnlFooter)
        Me.Controls.Add(pnlHeader)
    End Sub

    Private Sub TambahBarisInfo(induk As Control, judul As String, posY As Integer, ByRef lblNilaiOut As Label, tebal As Boolean)
        Dim lblCaption As New Label() With {
            .Location = New Point(16, posY),
            .Size = New Size(118, 20),
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Text = judul
        }
        lblNilaiOut = New Label() With {
            .AutoEllipsis = True,
            .Location = New Point(138, posY),
            .Size = New Size(412, 20),
            .Font = New Font("Segoe UI", 9.0F, If(tebal, FontStyle.Bold, FontStyle.Regular)),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Text = "-",
            .UseMnemonic = False
        }
        induk.Controls.Add(lblCaption)
        induk.Controls.Add(lblNilaiOut)
    End Sub

    Private Function BuatKartuRingkas(
        judul As String,
        warnaBg As Color,
        warnaBorder As Color,
        warnaJudul As Color,
        warnaNilai As Color,
        ByRef lblNilaiOut As Label
    ) As RoundedPanel
        Dim pnl As New RoundedPanel() With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 10,
            .BackColor = warnaBg,
            .BorderColor = warnaBorder,
            .BorderThickness = 1,
            .Padding = New Padding(12, 8, 12, 8)
        }
        Dim lblJudul As New Label() With {
            .AutoSize = True,
            .Location = New Point(12, 8),
            .Font = New Font("Segoe UI", 7.75F, FontStyle.Bold),
            .ForeColor = warnaJudul,
            .Text = judul
        }
        lblNilaiOut = New Label() With {
            .AutoSize = True,
            .Location = New Point(12, 26),
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .ForeColor = warnaNilai,
            .Text = "Rp 0"
        }
        pnl.Controls.Add(lblNilaiOut)
        pnl.Controls.Add(lblJudul)
        Return pnl
    End Function

    Private Function BuatTombolAksi(teks As String, ikon As FontAwesome.Sharp.IconChar, warnaBg As Color, warnaBorder As Color, warnaTeks As Color, lebar As Integer) As RoundedButton
        Dim btn As New RoundedButton() With {
            .AutoSize = False,
            .BackColor = warnaBg,
            .BorderColor = warnaBorder,
            .BorderThickness = 1,
            .CornerRadius = 8,
            .Cursor = Cursors.Hand,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = warnaTeks,
            .IconChar = ikon,
            .IconColor = warnaTeks,
            .IconSize = 13,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .Margin = New Padding(0, 0, 6, 6),
            .Padding = New Padding(8, 0, 4, 0),
            .Size = New Size(lebar, 32),
            .Text = teks,
            .TextAlign = ContentAlignment.MiddleCenter,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = False
        }
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        Return btn
    End Function

    Private Sub MuatDetailJadwal()
        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_detail_jadwal_sewa", New Dictionary(Of String, Object) From {
                {"p_rental_id", rentalIdTarget}
            })
            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data transaksi tidak ditemukan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.Close()
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            kodeSewa = Convert.ToString(row("rental_code"))
            namaPelanggan = Convert.ToString(row("full_name"))
            statusSaatIni = Convert.ToString(row("status"))
            Dim tglMulai As DateTime = ModHelper.ToSafeDateTime(row("start_date")).Date
            Dim tglSelesai As DateTime = ModHelper.ToSafeDateTime(row("end_date")).Date
            Dim durasi As Integer = ModHelper.ToSafeInteger(row("duration_days"))
            Dim totalBiaya As Decimal = ModHelper.ToSafeDecimal(row("total_rent_cost"))
            Dim totalDibayar As Decimal = ModHelper.ToSafeDecimal(row("total_paid_actual"))
            sisaTagihanSaatIni = ModHelper.ToSafeDecimal(row("remaining_balance"))
            Dim catatan As String = Convert.ToString(row("notes")).Trim()

            Dim adalahReserved As Boolean = String.Equals(statusSaatIni, "Reserved", StringComparison.OrdinalIgnoreCase)
            Dim adalahActive As Boolean = String.Equals(statusSaatIni, "Active", StringComparison.OrdinalIgnoreCase)
            Dim terlambat As Boolean = adalahActive AndAlso (tglSelesai < DateTime.Today)

            Dim namaSopir As String = Convert.ToString(row("driver_name")).Trim()
            Dim infoLayanan As String = If(String.IsNullOrEmpty(namaSopir), "Lepas Kunci", $"Sopir: {namaSopir}")
            Dim kodePromo As String = Convert.ToString(row("promo_code")).Trim()
            Dim diskonPromo As Decimal = ModHelper.ToSafeDecimal(row("discount_amount"))
            Dim infoCatatan As String = If(String.IsNullOrEmpty(catatan), "-", catatan.Replace(Environment.NewLine, " | "))
            If Not String.IsNullOrEmpty(kodePromo) AndAlso diskonPromo > 0D Then
                infoCatatan = If(infoCatatan = "-", $"Promo {kodePromo} (-{ModHelper.FormatRupiah(diskonPromo)})", $"Promo {kodePromo} (-{ModHelper.FormatRupiah(diskonPromo)}) | {infoCatatan}")
            End If

            lblSubHeader.Text = $"{kodeSewa}  |  {row("plate_number")} - {row("brand")} {row("model")}"
            lblPelangganNilai.Text = namaPelanggan
            lblTeleponNilai.Text = Convert.ToString(row("phone_number"))
            lblUnitNilai.Text = $"{row("plate_number")} - {row("brand")} {row("model")}  ({infoLayanan})"
            lblPeriodeNilai.Text = $"{tglMulai:dd/MM/yyyy} s.d. {tglSelesai:dd/MM/yyyy} ({durasi} Hari)"
            lblCatatanNilai.Text = infoCatatan

            If terlambat Then
                Dim hariTelat As Integer = (DateTime.Today - tglSelesai).Days
                lblStatusNilai.Text = $"Active (Terlambat {hariTelat} Hari)"
                lblStatusNilai.ForeColor = ModTheme.ColorDangerDark
            ElseIf adalahReserved Then
                lblStatusNilai.Text = "Reserved (Booking)"
                lblStatusNilai.ForeColor = Color.FromArgb(154, 103, 21)
            ElseIf adalahActive Then
                lblStatusNilai.Text = "Active (Sedang Disewa)"
                lblStatusNilai.ForeColor = ModTheme.ColorAccentHover
            Else
                lblStatusNilai.Text = statusSaatIni
                lblStatusNilai.ForeColor = ModTheme.ColorSuccessDark
            End If

            lblNilaiTotal.Text = ModHelper.FormatRupiah(totalBiaya)
            lblNilaiDibayar.Text = ModHelper.FormatRupiah(totalDibayar)
            lblNilaiSisa.Text = ModHelper.FormatRupiah(sisaTagihanSaatIni)
            lblNilaiSisa.ForeColor = If(sisaTagihanSaatIni > 0D, ModTheme.ColorGold, Color.FromArgb(134, 239, 172))

            btnAmbilUnit.Visible = adalahReserved
            btnProsesKembali.Visible = adalahActive
            btnPerpanjang.Visible = adalahActive
            btnBayarSisa.Visible = True
            btnWhatsApp.Visible = True
            btnBatalkan.Visible = adalahReserved OrElse (adalahActive AndAlso ModSession.IsAdmin())

            If (adalahReserved OrElse adalahActive) AndAlso sisaTagihanSaatIni > 0D Then
                btnBayarSisa.Text = " Bayar Sisa"
                btnBayarSisa.IconChar = FontAwesome.Sharp.IconChar.SackDollar
            Else
                btnBayarSisa.Text = " Riwayat Bayar"
                btnBayarSisa.IconChar = FontAwesome.Sharp.IconChar.Receipt
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat informasi transaksi:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub

    Private Sub HandleKlikAmbilUnit(sender As Object, e As EventArgs)
        If ModHelper.ProsesAmbilUnitDenganKonfirmasi(rentalIdTarget, kodeSewa, namaPelanggan, sisaTagihanSaatIni, Me) Then
            adaPerubahanData = True
            MuatDetailJadwal()
        End If
    End Sub

    Private Sub HandleKlikBatalkan(sender As Object, e As EventArgs)
        Dim adalahReserved As Boolean = String.Equals(statusSaatIni, "Reserved", StringComparison.OrdinalIgnoreCase)
        Dim adalahActive As Boolean = String.Equals(statusSaatIni, "Active", StringComparison.OrdinalIgnoreCase)

        If Not adalahReserved AndAlso Not adalahActive Then
            MessageBox.Show("Hanya transaksi berstatus Reserved atau Active yang dapat dibatalkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If adalahActive AndAlso Not ModSession.IsAdmin() Then
            MessageBox.Show("Hanya Admin yang dapat membatalkan transaksi yang sudah berjalan (Active).", "Akses Dibatasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jenisTeks As String = If(adalahReserved, "reservasi", "transaksi berjalan")
        Dim konfirmasi As DialogResult = MessageBox.Show(
            Me,
            $"Apakah Anda yakin ingin membatalkan {jenisTeks} {kodeSewa}?" & Environment.NewLine &
            "Status armada dan jadwal kendaraan akan disesuaikan secara otomatis.",
            "Konfirmasi Pembatalan",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )
        If konfirmasi <> DialogResult.Yes Then Return

        Try
            Using doc = SupabaseApi.CallRpcObject("rpc_batalkan_sewa", New Dictionary(Of String, Object) From {
                {"p_rental_id", rentalIdTarget}
            })
            End Using

            adaPerubahanData = True
            MessageBox.Show($"Transaksi {kodeSewa} berhasil dibatalkan.", "Pembatalan Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal membatalkan transaksi:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub HandleKlikProsesKembali(sender As Object, e As EventArgs)
        Using dlg As New FrmReturnDialog(rentalIdTarget)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                adaPerubahanData = True
                Me.DialogResult = DialogResult.OK
                Me.Close()
            End If
        End Using
    End Sub

    Private Sub HandleKlikPerpanjang(sender As Object, e As EventArgs)
        Using dlg As New FrmExtendRentalDialog(rentalIdTarget)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                adaPerubahanData = True
                MuatDetailJadwal()
            End If
        End Using
    End Sub

    Private Sub HandleKlikBayarSisa(sender As Object, e As EventArgs)
        Using dlg As New FrmRentalPaymentDialog(rentalIdTarget)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                adaPerubahanData = True
                MuatDetailJadwal()
            End If
        End Using
    End Sub
End Class

