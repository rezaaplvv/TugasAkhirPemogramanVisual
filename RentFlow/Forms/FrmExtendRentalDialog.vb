Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Text.Json
Imports System.Windows.Forms

Public Class FrmExtendRentalDialog
    Inherits Form

    Private ReadOnly rentalIdTarget As Integer
    Private vehicleIdTarget As Integer = 0
    Private driverIdTarget As Integer = 0
    Private kodeSewa As String = String.Empty
    Private tanggalMulaiSewa As DateTime = DateTime.Today
    Private tanggalKembaliLama As DateTime = DateTime.Today
    Private durasiLama As Integer = 1
    Private tarifHarianSnapshot As Decimal = 0D
    Private tarifSopirSnapshot As Decimal = 0D
    Private namaSopir As String = String.Empty
    Private totalBiayaLama As Decimal = 0D
    Private sisaTagihanLama As Decimal = 0D
    Private catatanLama As String = String.Empty
    Private sedangMemuat As Boolean = False

    Private pnlHeader As Panel
    Private lblJudulHeader As Label
    Private lblSubHeader As Label
    Private pnlBody As Panel
    Private pnlInfoLama As RoundedPanel
    Private lblPeriodeLama As Label
    Private lblTarifInfo As Label
    Private lblBiayaLamaInfo As Label
    Private lblSisaLamaInfo As Label
    Private pnlFormPerpanjang As RoundedPanel
    Private dtpTanggalKembaliBaru As DateTimePicker
    Private btnTambah1Hari As RoundedButton
    Private btnTambah2Hari As RoundedButton
    Private btnTambah3Hari As RoundedButton
    Private btnTambah7Hari As RoundedButton
    Private txtBayarTambahan As ModernTextBox
    Private btnLunasiTambahan As RoundedButton
    Private cboMetodeBayar As ModernComboBox
    Private txtCatatanPerpanjang As ModernTextBox
    Private pnlRingkasanBaru As RoundedPanel
    Private lblTambahanDurasi As Label
    Private lblBiayaTambahan As Label
    Private lblTotalBiayaBaru As Label
    Private lblSisaTagihanBaru As Label
    Private pnlFooter As Panel
    Private btnSimpanPerpanjangan As RoundedButton
    Private btnBatal As RoundedButton
    Private errExtend As ErrorProvider

    Public Sub New(rentalId As Integer)
        MyBase.New()
        Me.rentalIdTarget = rentalId
        InisialisasiKomponen()
    End Sub

    Private Sub InisialisasiKomponen()
        errExtend = New ErrorProvider() With {.ContainerControl = Me}

        Me.Text = "Perpanjangan Masa Sewa"
        Me.Size = New Size(660, 566)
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
            .Size = New Size(600, 25),
            .Font = New Font("Segoe UI", 12.5F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Text = "Perpanjangan Masa Sewa",
            .UseMnemonic = False
        }
        lblSubHeader = New Label() With {
            .AutoEllipsis = True,
            .Location = New Point(18, 38),
            .Size = New Size(600, 18),
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = ModTheme.ColorGold,
            .Text = "-"
        }
        pnlHeader.Controls.Add(lblJudulHeader)
        pnlHeader.Controls.Add(lblSubHeader)

        pnlFooter = New Panel() With {
            .Dock = DockStyle.Bottom,
            .Height = 56,
            .BackColor = ModTheme.ColorBackground,
            .Padding = New Padding(16, 6, 16, 12)
        }
        btnSimpanPerpanjangan = New RoundedButton() With {
            .AutoSize = False,
            .BackColor = ModTheme.ColorAccent,
            .BorderColor = Color.Transparent,
            .BorderThickness = 0,
            .CornerRadius = 8,
            .Cursor = Cursors.Hand,
            .Dock = DockStyle.Right,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Size = New Size(176, 36),
            .Text = "Simpan Perpanjangan",
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseVisualStyleBackColor = False
        }
        btnSimpanPerpanjangan.FlatAppearance.BorderSize = 0
        btnSimpanPerpanjangan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        AddHandler btnSimpanPerpanjangan.Click, AddressOf SimpanPerpanjangan

        Dim pnlSpacerBtn As New Panel() With {
            .Dock = DockStyle.Right,
            .Width = 8,
            .BackColor = ModTheme.ColorBackground
        }

        btnBatal = New RoundedButton() With {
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
            .Size = New Size(96, 36),
            .Text = "Batal",
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseVisualStyleBackColor = False
        }
        btnBatal.FlatAppearance.BorderSize = 0
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        AddHandler btnBatal.Click, Sub(s As Object, e As EventArgs)
                                       Me.DialogResult = DialogResult.Cancel
                                       Me.Close()
                                   End Sub

        pnlFooter.Controls.Add(btnSimpanPerpanjangan)
        pnlFooter.Controls.Add(pnlSpacerBtn)
        pnlFooter.Controls.Add(btnBatal)

        pnlBody = New Panel() With {
            .Dock = DockStyle.Fill,
            .Padding = New Padding(16, 12, 16, 6)
        }

        ' Kartu Info Kondisi Sewa Saat Ini
        pnlInfoLama = New RoundedPanel() With {
            .Dock = DockStyle.Top,
            .Height = 84,
            .CornerRadius = 12,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .Padding = New Padding(14, 10, 14, 10)
        }
        Dim lblJudulLama As New Label() With {
            .AutoSize = True,
            .Location = New Point(14, 10),
            .Font = New Font("Segoe UI", 9.25F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Text = "Informasi Jadwal & Biaya Saat Ini"
        }
        lblPeriodeLama = New Label() With {
            .Location = New Point(14, 34),
            .Size = New Size(330, 18),
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Regular),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Text = "Periode: -"
        }
        lblTarifInfo = New Label() With {
            .Location = New Point(14, 54),
            .Size = New Size(330, 18),
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Regular),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Text = "Tarif Harian: Rp 0"
        }
        lblBiayaLamaInfo = New Label() With {
            .Location = New Point(352, 34),
            .Size = New Size(246, 18),
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextPrimary,
            .TextAlign = ContentAlignment.MiddleRight,
            .Text = "Total Lama: Rp 0"
        }
        lblSisaLamaInfo = New Label() With {
            .Location = New Point(352, 54),
            .Size = New Size(246, 18),
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorAccentHover,
            .TextAlign = ContentAlignment.MiddleRight,
            .Text = "Sisa Tagihan Lama: Rp 0"
        }
        pnlInfoLama.Controls.Add(lblJudulLama)
        pnlInfoLama.Controls.Add(lblPeriodeLama)
        pnlInfoLama.Controls.Add(lblTarifInfo)
        pnlInfoLama.Controls.Add(lblBiayaLamaInfo)
        pnlInfoLama.Controls.Add(lblSisaLamaInfo)

        Dim pnlSpacer1 As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 10,
            .BackColor = ModTheme.ColorBackground
        }

        ' Kartu Input Perpanjangan
        pnlFormPerpanjang = New RoundedPanel() With {
            .Dock = DockStyle.Top,
            .Height = 204,
            .CornerRadius = 12,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .Padding = New Padding(14, 10, 14, 10)
        }
        Dim lblJudulInput As New Label() With {
            .AutoSize = True,
            .Location = New Point(14, 10),
            .Font = New Font("Segoe UI", 9.25F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Text = "Atur Tanggal Kembali Baru & Pembayaran Tambahan"
        }
        Dim lblTglBaru As New Label() With {
            .AutoSize = True,
            .Location = New Point(14, 38),
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Text = "Tanggal Kembali Baru *"
        }
        dtpTanggalKembaliBaru = New DateTimePicker() With {
            .Location = New Point(14, 57),
            .Size = New Size(216, 28),
            .Font = New Font("Segoe UI", 9.5F),
            .Format = DateTimePickerFormat.Short
        }
        AddHandler dtpTanggalKembaliBaru.ValueChanged, Sub(s As Object, e As EventArgs)
                                                           If Not sedangMemuat Then HitungRingkasanPerpanjangan()
                                                       End Sub

        Dim lblCepat As New Label() With {
            .AutoSize = True,
            .Location = New Point(246, 38),
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Text = "Tambah Durasi Cepat (dari Jadwal Lama)"
        }
        btnTambah1Hari = BuatTombolCepat("+1 Hari", 246, 55, 1)
        btnTambah2Hari = BuatTombolCepat("+2 Hari", 332, 55, 2)
        btnTambah3Hari = BuatTombolCepat("+3 Hari", 418, 55, 3)
        btnTambah7Hari = BuatTombolCepat("+7 Hari", 504, 55, 7)

        Dim lblBayarBaru As New Label() With {
            .AutoSize = True,
            .Location = New Point(14, 96),
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Text = "Tambahan Bayar Sekarang (Rp, Opsional)"
        }
        txtBayarTambahan = New ModernTextBox() With {
            .Location = New Point(14, 115),
            .Size = New Size(176, 32),
            .CornerRadius = 8,
            .BorderColor = ModTheme.ColorBorder,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .PlaceholderText = "0",
            .Text = "0"
        }
        AddHandler txtBayarTambahan.TextChanged, Sub(s As Object, e As EventArgs)
                                                     If Not sedangMemuat Then HitungRingkasanPerpanjangan()
                                                 End Sub

        btnLunasiTambahan = New RoundedButton() With {
            .AutoSize = False,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .CornerRadius = 8,
            .Cursor = Cursors.Hand,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Location = New Point(196, 115),
            .Size = New Size(78, 32),
            .Text = "Lunasi",
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseVisualStyleBackColor = False
        }
        btnLunasiTambahan.FlatAppearance.BorderSize = 0
        btnLunasiTambahan.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        AddHandler btnLunasiTambahan.Click, AddressOf IsiNominalLunasiSemua

        Dim lblMetode As New Label() With {
            .AutoSize = True,
            .Location = New Point(286, 96),
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Text = "Metode Pembayaran"
        }
        cboMetodeBayar = New ModernComboBox() With {
            .Location = New Point(286, 115),
            .Size = New Size(134, 32),
            .CornerRadius = 8,
            .BorderColor = ModTheme.ColorBorder,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = ModTheme.ColorTextPrimary
        }
        cboMetodeBayar.Items.AddRange(New Object() {"Cash", "Transfer Bank", "QRIS"})
        cboMetodeBayar.SelectedIndex = 0

        Dim lblCatatan As New Label() With {
            .AutoSize = True,
            .Location = New Point(432, 96),
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Text = "Catatan (Opsional)"
        }
        txtCatatanPerpanjang = New ModernTextBox() With {
            .Location = New Point(432, 115),
            .Size = New Size(168, 32),
            .CornerRadius = 8,
            .BorderColor = ModTheme.ColorBorder,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .PlaceholderText = "Alasan perpanjangan..."
        }

        Dim lblCatatanInfo As New Label() With {
            .Location = New Point(14, 158),
            .Size = New Size(586, 32),
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Regular),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Text = "Catatan: Sistem otomatis mengecek bentrok jadwal terhadap transaksi Reserved/Active lain pada unit ini sebelum menyimpan perpanjangan."
        }

        pnlFormPerpanjang.Controls.Add(lblJudulInput)
        pnlFormPerpanjang.Controls.Add(lblTglBaru)
        pnlFormPerpanjang.Controls.Add(dtpTanggalKembaliBaru)
        pnlFormPerpanjang.Controls.Add(lblCepat)
        pnlFormPerpanjang.Controls.Add(btnTambah1Hari)
        pnlFormPerpanjang.Controls.Add(btnTambah2Hari)
        pnlFormPerpanjang.Controls.Add(btnTambah3Hari)
        pnlFormPerpanjang.Controls.Add(btnTambah7Hari)
        pnlFormPerpanjang.Controls.Add(lblBayarBaru)
        pnlFormPerpanjang.Controls.Add(txtBayarTambahan)
        pnlFormPerpanjang.Controls.Add(btnLunasiTambahan)
        pnlFormPerpanjang.Controls.Add(lblMetode)
        pnlFormPerpanjang.Controls.Add(cboMetodeBayar)
        pnlFormPerpanjang.Controls.Add(lblCatatan)
        pnlFormPerpanjang.Controls.Add(txtCatatanPerpanjang)
        pnlFormPerpanjang.Controls.Add(lblCatatanInfo)

        Dim pnlSpacer2 As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 10,
            .BackColor = ModTheme.ColorBackground
        }

        ' Kartu Ringkasan Baru (Aksen Terakota)
        pnlRingkasanBaru = New RoundedPanel() With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .BackColor = ModTheme.ColorSidebar,
            .BorderColor = ModTheme.ColorSidebarBorder,
            .BorderThickness = 1,
            .AccentLeftColor = ModTheme.ColorAccent,
            .AccentLeftWidth = 4,
            .Padding = New Padding(18, 12, 18, 12)
        }

        Dim lblCapTambah As New Label() With {
            .AutoSize = True,
            .Location = New Point(20, 14),
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorSidebarMuted,
            .Text = "Tambahan Durasi"
        }
        lblTambahanDurasi = New Label() With {
            .AutoSize = True,
            .Location = New Point(20, 34),
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Text = "+1 Hari"
        }

        Dim lblCapBiayaTambah As New Label() With {
            .AutoSize = True,
            .Location = New Point(170, 14),
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorSidebarMuted,
            .Text = "Biaya Tambahan"
        }
        lblBiayaTambahan = New Label() With {
            .AutoSize = True,
            .Location = New Point(170, 34),
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorGold,
            .Text = "Rp 0"
        }

        Dim lblCapTotalBaru As New Label() With {
            .AutoSize = True,
            .Location = New Point(335, 14),
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorSidebarMuted,
            .Text = "Total Sewa Baru"
        }
        lblTotalBiayaBaru = New Label() With {
            .AutoSize = True,
            .Location = New Point(335, 34),
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Text = "Rp 0"
        }

        Dim lblCapSisaBaru As New Label() With {
            .AutoSize = True,
            .Location = New Point(475, 14),
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorSidebarMuted,
            .Text = "Sisa Tagihan Baru"
        }
        lblSisaTagihanBaru = New Label() With {
            .AutoSize = True,
            .Location = New Point(475, 34),
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(134, 239, 172),
            .Text = "Rp 0"
        }

        pnlRingkasanBaru.Controls.Add(lblCapTambah)
        pnlRingkasanBaru.Controls.Add(lblTambahanDurasi)
        pnlRingkasanBaru.Controls.Add(lblCapBiayaTambah)
        pnlRingkasanBaru.Controls.Add(lblBiayaTambahan)
        pnlRingkasanBaru.Controls.Add(lblCapTotalBaru)
        pnlRingkasanBaru.Controls.Add(lblTotalBiayaBaru)
        pnlRingkasanBaru.Controls.Add(lblCapSisaBaru)
        pnlRingkasanBaru.Controls.Add(lblSisaTagihanBaru)

        pnlBody.Controls.Add(pnlRingkasanBaru)
        pnlBody.Controls.Add(pnlSpacer2)
        pnlBody.Controls.Add(pnlFormPerpanjang)
        pnlBody.Controls.Add(pnlSpacer1)
        pnlBody.Controls.Add(pnlInfoLama)

        Me.AcceptButton = btnSimpanPerpanjangan
        Me.CancelButton = btnBatal
        AddHandler Me.Load, Sub(s As Object, e As EventArgs)
                                ModTheme.SesuaikanDialogDenganLayar(Me, True)
                                MuatDetailTransaksi()
                            End Sub

        Me.Controls.Add(pnlBody)
        Me.Controls.Add(pnlFooter)
        Me.Controls.Add(pnlHeader)
    End Sub

    Private Function BuatTombolCepat(teks As String, posX As Integer, posY As Integer, tambahanHari As Integer) As RoundedButton
        Dim btn As New RoundedButton() With {
            .AutoSize = False,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .CornerRadius = 8,
            .Cursor = Cursors.Hand,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Location = New Point(posX, posY),
            .Size = New Size(80, 30),
            .Text = teks,
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseVisualStyleBackColor = False
        }
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentSoft
        AddHandler btn.Click, Sub(s As Object, e As EventArgs)
                                  dtpTanggalKembaliBaru.Value = tanggalKembaliLama.AddDays(tambahanHari)
                              End Sub
        Return btn
    End Function

    Private Sub MuatDetailTransaksi()
        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_detail_perpanjang_sewa", New Dictionary(Of String, Object) From {
                {"p_rental_id", rentalIdTarget}
            })

            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data transaksi sewa tidak ditemukan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            Dim statusSaatIni As String = Convert.ToString(row("status"))
            If Not String.Equals(statusSaatIni, "Active", StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show("Hanya transaksi berstatus Active yang dapat diperpanjang masa sewanya.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Return
            End If

            sedangMemuat = True
            vehicleIdTarget = ModHelper.ToSafeInteger(row("vehicle_id"))
            driverIdTarget = ModHelper.ToSafeInteger(row("driver_id"))
            kodeSewa = Convert.ToString(row("rental_code"))
            tanggalMulaiSewa = ModHelper.ToSafeDateTime(row("start_date")).Date
            tanggalKembaliLama = ModHelper.ToSafeDateTime(row("end_date")).Date
            durasiLama = Math.Max(1, ModHelper.ToSafeInteger(row("duration_days")))
            tarifHarianSnapshot = ModHelper.ToSafeDecimal(row("daily_rate_snapshot"))
            tarifSopirSnapshot = ModHelper.ToSafeDecimal(row("driver_fee_per_day"))
            namaSopir = Convert.ToString(row("driver_name")).Trim()
            totalBiayaLama = ModHelper.ToSafeDecimal(row("total_rent_cost"))
            sisaTagihanLama = ModHelper.ToSafeDecimal(row("remaining_balance"))
            catatanLama = Convert.ToString(row("notes")).Trim()

            Dim tarifPerHariTotal As Decimal = tarifHarianSnapshot + tarifSopirSnapshot
            lblSubHeader.Text = $"{kodeSewa}  |  {row("full_name")}  |  {row("plate_number")} - {row("brand")} {row("model")}"
            lblPeriodeLama.Text = $"Jadwal Lama: {tanggalMulaiSewa:dd/MM/yyyy} s.d. {tanggalKembaliLama:dd/MM/yyyy} ({durasiLama} Hari)"
            If driverIdTarget > 0 AndAlso Not String.IsNullOrEmpty(namaSopir) Then
                lblTarifInfo.Text = $"Tarif Terkunci: {ModHelper.FormatRupiah(tarifPerHariTotal)}/hr (Unit + Sopir: {namaSopir})"
            Else
                lblTarifInfo.Text = $"Tarif Terkunci: {ModHelper.FormatRupiah(tarifPerHariTotal)} / hari"
            End If
            lblBiayaLamaInfo.Text = $"Total Biaya Lama: {ModHelper.FormatRupiah(totalBiayaLama)}"
            lblSisaLamaInfo.Text = $"Sisa Tagihan Lama: {ModHelper.FormatRupiah(sisaTagihanLama)}"

            Dim tanggalMin As DateTime = tanggalKembaliLama.AddDays(1)
            dtpTanggalKembaliBaru.MinDate = tanggalMin
            dtpTanggalKembaliBaru.Value = tanggalMin
            sedangMemuat = False

            HitungRingkasanPerpanjangan()
        Catch ex As Exception
            sedangMemuat = False
            MessageBox.Show("Gagal memuat detail transaksi:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub

    Private Sub HitungRingkasanPerpanjangan()
        Dim tambahanHari As Integer = Math.Max(1, (dtpTanggalKembaliBaru.Value.Date - tanggalKembaliLama.Date).Days)
        Dim tarifPerHariTotal As Decimal = tarifHarianSnapshot + tarifSopirSnapshot
        Dim biayaTambahan As Decimal = CDec(tambahanHari) * tarifPerHariTotal
        Dim totalBiayaBaru As Decimal = totalBiayaLama + biayaTambahan
        Dim durasiBaru As Integer = durasiLama + tambahanHari

        Dim bayarTambahan As Decimal = 0D
        If ModHelper.TryParseNominal(txtBayarTambahan.Text, bayarTambahan) AndAlso bayarTambahan > 0D Then
            bayarTambahan = bayarTambahan
        Else
            bayarTambahan = 0D
        End If

        Dim sisaBaru As Decimal = Math.Max(0D, (sisaTagihanLama + biayaTambahan) - bayarTambahan)

        lblTambahanDurasi.Text = $"+{tambahanHari} Hari ({durasiBaru} Hr)"
        lblBiayaTambahan.Text = ModHelper.FormatRupiah(biayaTambahan)
        lblTotalBiayaBaru.Text = ModHelper.FormatRupiah(totalBiayaBaru)
        lblSisaTagihanBaru.Text = ModHelper.FormatRupiah(sisaBaru)
        lblSisaTagihanBaru.ForeColor = If(sisaBaru > 0D, ModTheme.ColorGold, Color.FromArgb(134, 239, 172))
    End Sub

    Private Sub IsiNominalLunasiSemua(sender As Object, e As EventArgs)
        Dim tambahanHari As Integer = Math.Max(1, (dtpTanggalKembaliBaru.Value.Date - tanggalKembaliLama.Date).Days)
        Dim biayaTambahan As Decimal = CDec(tambahanHari) * (tarifHarianSnapshot + tarifSopirSnapshot)
        Dim totalTagihanSemua As Decimal = sisaTagihanLama + biayaTambahan
        txtBayarTambahan.Text = Decimal.Truncate(totalTagihanSemua).ToString("0")
    End Sub

    Private Sub SimpanPerpanjangan(sender As Object, e As EventArgs)
        errExtend.Clear()

        Dim tglKembaliBaru As DateTime = dtpTanggalKembaliBaru.Value.Date
        If tglKembaliBaru <= tanggalKembaliLama.Date Then
            errExtend.SetError(dtpTanggalKembaliBaru, "Tanggal kembali baru harus lebih dari jadwal kembali sebelumnya.")
            Return
        End If

        Dim tambahanHari As Integer = (tglKembaliBaru - tanggalKembaliLama.Date).Days
        Dim biayaTambahan As Decimal = CDec(tambahanHari) * (tarifHarianSnapshot + tarifSopirSnapshot)
        Dim durasiBaru As Integer = durasiLama + tambahanHari
        Dim totalBiayaBaru As Decimal = totalBiayaLama + biayaTambahan
        Dim maksimalBayar As Decimal = sisaTagihanLama + biayaTambahan

        Dim bayarTambahan As Decimal = 0D
        Dim teksBayar As String = txtBayarTambahan.Text.Trim()
        If Not String.IsNullOrEmpty(teksBayar) Then
            If Not ModHelper.TryParseNominal(teksBayar, bayarTambahan) OrElse bayarTambahan < 0D Then
                errExtend.SetError(txtBayarTambahan, "Nominal pembayaran tambahan harus berupa angka 0 atau lebih.")
                txtBayarTambahan.Focus()
                Return
            End If
        End If

        If bayarTambahan > maksimalBayar Then
            errExtend.SetError(txtBayarTambahan, $"Nominal bayar tidak boleh melebihi total tagihan ({ModHelper.FormatRupiah(maksimalBayar)}).")
            txtBayarTambahan.Focus()
            Return
        End If

        Dim sisaTagihanBaru As Decimal = Math.Max(0D, maksimalBayar - bayarTambahan)

        Try
            ' Cek bentrok jadwal dengan booking/sewa lain pada unit kendaraan yang sama
            Dim dtBentrok As DataTable = SupabaseApi.CallRpcDataTable("rpc_cek_bentrok_kendaraan", New Dictionary(Of String, Object) From {
                {"p_vehicle_id", vehicleIdTarget},
                {"p_start_date", tanggalMulaiSewa.ToString("yyyy-MM-dd")},
                {"p_end_date", tglKembaliBaru.ToString("yyyy-MM-dd")},
                {"p_exclude_rental_id", rentalIdTarget}
            })
            If dtBentrok.Rows.Count > 0 Then
                Dim rowBentrok As DataRow = dtBentrok.Rows(0)
                Dim kodeBentrok As String = Convert.ToString(rowBentrok("rental_code"))
                Dim mulaiBentrok As DateTime = ModHelper.ToSafeDateTime(rowBentrok("start_date"))
                Dim selesaiBentrok As DateTime = ModHelper.ToSafeDateTime(rowBentrok("end_date"))
                MessageBox.Show(
                    $"Perpanjangan tidak dapat disimpan karena unit kendaraan ini sudah dijadwalkan untuk transaksi {kodeBentrok} " &
                    $"({mulaiBentrok:dd/MM/yyyy} s.d. {selesaiBentrok:dd/MM/yyyy})." & Environment.NewLine &
                    "Silakan pilih tanggal kembali sebelum jadwal booking tersebut.",
                    "Jadwal Bentrok (Anti Double-Booking)",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                )
                Return
            End If

            ' Cek bentrok jadwal sopir jika transaksi menggunakan jasa sopir
            If driverIdTarget > 0 Then
                Dim dtBentrokSopir As DataTable = SupabaseApi.CallRpcDataTable("rpc_cek_bentrok_sopir", New Dictionary(Of String, Object) From {
                    {"p_driver_id", driverIdTarget},
                    {"p_start_date", tanggalMulaiSewa.ToString("yyyy-MM-dd")},
                    {"p_end_date", tglKembaliBaru.ToString("yyyy-MM-dd")},
                    {"p_exclude_rental_id", rentalIdTarget}
                })
                If dtBentrokSopir.Rows.Count > 0 Then
                    Dim rowBentrokS As DataRow = dtBentrokSopir.Rows(0)
                    Dim kodeBentrokS As String = Convert.ToString(rowBentrokS("rental_code"))
                    Dim mulaiBentrokS As DateTime = ModHelper.ToSafeDateTime(rowBentrokS("start_date"))
                    Dim selesaiBentrokS As DateTime = ModHelper.ToSafeDateTime(rowBentrokS("end_date"))
                    MessageBox.Show(
                        $"Perpanjangan tidak dapat disimpan karena sopir ({namaSopir}) sudah dijadwalkan pada transaksi {kodeBentrokS} " &
                        $"({mulaiBentrokS:dd/MM/yyyy} s.d. {selesaiBentrokS:dd/MM/yyyy}).",
                        "Jadwal Sopir Bentrok",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )
                    Return
                End If
            End If

            Dim catatanInput As String = txtCatatanPerpanjang.Text.Trim()
            Dim infoExtend As String = $"[Perpanjang {DateTime.Today:dd/MM/yy}: +{tambahanHari} hari s.d. {tglKembaliBaru:dd/MM/yy}" &
                                       If(String.IsNullOrEmpty(catatanInput), "]", $" - {catatanInput}]")
            Dim catatanFinal As String = If(String.IsNullOrEmpty(catatanLama), infoExtend, catatanLama & Environment.NewLine & infoExtend)
            Dim metodeBayar As String = Convert.ToString(cboMetodeBayar.SelectedItem)
            Dim ketBayar As String = If(String.IsNullOrEmpty(catatanInput),
                                        $"Pembayaran perpanjangan sewa {kodeSewa} (+{tambahanHari} hari)",
                                        $"Perpanjangan {kodeSewa}: {catatanInput}")

            Dim params As New Dictionary(Of String, Object) From {
                {"p_rental_id", rentalIdTarget},
                {"p_end_date", tglKembaliBaru.ToString("yyyy-MM-dd")},
                {"p_durasi", durasiBaru},
                {"p_total_cost", totalBiayaBaru},
                {"p_bayar_tambahan", bayarTambahan},
                {"p_sisa", sisaTagihanBaru},
                {"p_notes", catatanFinal},
                {"p_metode_bayar", metodeBayar},
                {"p_ket_bayar", ketBayar}
            }

            Using doc As JsonDocument = SupabaseApi.CallRpcObject("rpc_simpan_perpanjang_sewa", params)
                Dim root As JsonElement = doc.RootElement
                Dim elOk As JsonElement
                If root.TryGetProperty("success", elOk) AndAlso elOk.ValueKind = JsonValueKind.False Then
                    MessageBox.Show("Transaksi ini tidak lagi berstatus Active sehingga tidak dapat diperpanjang.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            MessageBox.Show(
                $"Masa sewa {kodeSewa} berhasil diperpanjang hingga {tglKembaliBaru:dd/MM/yyyy} (+{tambahanHari} hari)." & Environment.NewLine &
                $"Total Biaya Baru: {ModHelper.FormatRupiah(totalBiayaBaru)}  |  Sisa Tagihan: {ModHelper.FormatRupiah(sisaTagihanBaru)}",
                "Perpanjangan Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan perpanjangan masa sewa:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class

