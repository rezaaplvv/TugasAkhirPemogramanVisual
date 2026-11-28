Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmRentalPaymentDialog
    Inherits Form

    Private ReadOnly rentalIdTarget As Integer
    Private kodeSewa As String = String.Empty
    Private totalBiayaSewa As Decimal = 0D
    Private totalSudahDibayar As Decimal = 0D
    Private sisaTagihanSaatIni As Decimal = 0D
    Private statusSewaSaatIni As String = String.Empty
    Private adaPembayaranBaru As Boolean = False

    Private pnlHeader As Panel
    Private lblJudulHeader As Label
    Private lblSubHeader As Label
    Private pnlBody As Panel
    Private tlpRingkasan As TableLayoutPanel
    Private lblNilaiTotal As Label
    Private lblNilaiDibayar As Label
    Private lblNilaiSisa As Label
    Private pnlFormBayar As RoundedPanel
    Private pnlSpacerForm As Panel
    Private txtNominalBayar As ModernTextBox
    Private cboMetodeBayar As ModernComboBox
    Private txtCatatanBayar As ModernTextBox
    Private btnLunasiSemua As RoundedButton
    Private btnSimpanBayar As RoundedButton
    Private lblInfoStatusLunas As Label
    Private pnlRiwayatCard As RoundedPanel
    Private dgvRiwayatBayar As DataGridView
    Private pnlFooter As Panel
    Private btnTutup As RoundedButton

    Public Sub New(rentalId As Integer)
        MyBase.New()
        Me.rentalIdTarget = rentalId
        InisialisasiKomponen()
    End Sub

    Private Sub InisialisasiKomponen()
        Me.Text = "Pembayaran Sisa & Riwayat Cicilan"
        Me.Size = New Size(780, 580)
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
            .Size = New Size(720, 25),
            .Font = New Font("Segoe UI", 12.5F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Text = "Pembayaran & Riwayat Transaksi",
            .UseMnemonic = False
        }
        lblSubHeader = New Label() With {
            .AutoEllipsis = True,
            .Location = New Point(18, 38),
            .Size = New Size(720, 18),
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
                                       Me.DialogResult = If(adaPembayaranBaru, DialogResult.OK, DialogResult.Cancel)
                                       Me.Close()
                                   End Sub

        Dim btnKirimWa As New RoundedButton() With {
            .AutoSize = False,
            .BackColor = Color.FromArgb(236, 245, 239),
            .BorderColor = Color.FromArgb(198, 223, 206),
            .BorderThickness = 1,
            .CornerRadius = 8,
            .Cursor = Cursors.Hand,
            .Dock = DockStyle.Left,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorSuccessDark,
            .Size = New Size(158, 34),
            .Text = "Kirim Info WhatsApp",
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseVisualStyleBackColor = False
        }
        btnKirimWa.FlatAppearance.BorderSize = 0
        btnKirimWa.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 238, 226)
        AddHandler btnKirimWa.Click, Sub(s As Object, e As EventArgs) ModHelper.BukaWhatsAppTransaksi(rentalIdTarget, Me)

        pnlFooter.Controls.Add(btnTutup)
        pnlFooter.Controls.Add(btnKirimWa)

        pnlBody = New Panel() With {
            .Dock = DockStyle.Fill,
            .Padding = New Padding(16, 12, 16, 8)
        }

        tlpRingkasan = New TableLayoutPanel() With {
            .ColumnCount = 3,
            .RowCount = 1,
            .Dock = DockStyle.Top,
            .Height = 76,
            .Padding = New Padding(0, 0, 0, 10)
        }
        tlpRingkasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        tlpRingkasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        tlpRingkasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.34F))
        tlpRingkasan.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        Dim kartuTotal As RoundedPanel = BuatKartuRingkas("Total Biaya Sewa", Color.White, ModTheme.ColorBorder, ModTheme.ColorTextSecondary, ModTheme.ColorTextPrimary, lblNilaiTotal)
        kartuTotal.Margin = New Padding(0, 0, 6, 0)
        Dim kartuDibayar As RoundedPanel = BuatKartuRingkas("Sudah Dibayar", Color.White, ModTheme.ColorBorder, ModTheme.ColorTextSecondary, ModTheme.ColorSuccessDark, lblNilaiDibayar)
        kartuDibayar.Margin = New Padding(3, 0, 6, 0)
        Dim kartuSisa As RoundedPanel = BuatKartuRingkas("Sisa Tagihan", ModTheme.ColorSidebar, ModTheme.ColorSidebarBorder, ModTheme.ColorSidebarText, ModTheme.ColorGold, lblNilaiSisa)
        kartuSisa.Margin = New Padding(3, 0, 0, 0)

        tlpRingkasan.Controls.Add(kartuTotal, 0, 0)
        tlpRingkasan.Controls.Add(kartuDibayar, 1, 0)
        tlpRingkasan.Controls.Add(kartuSisa, 2, 0)

        pnlFormBayar = New RoundedPanel() With {
            .Dock = DockStyle.Top,
            .Height = 114,
            .CornerRadius = 12,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .Padding = New Padding(14, 10, 14, 10)
        }

        Dim lblJudulInput As New Label() With {
            .AutoSize = True,
            .Location = New Point(14, 10),
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Text = "Catat Pembayaran Baru (Pelunasan / Cicilan)"
        }

        lblInfoStatusLunas = New Label() With {
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .Location = New Point(440, 11),
            .Size = New Size(278, 18),
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorSuccessDark,
            .TextAlign = ContentAlignment.MiddleRight,
            .Text = String.Empty
        }

        Dim lblNominal As New Label() With {
            .AutoSize = True,
            .Location = New Point(14, 38),
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Text = "Nominal Bayar (Rp)"
        }
        txtNominalBayar = New ModernTextBox() With {
            .Location = New Point(14, 56),
            .Size = New Size(155, 32),
            .CornerRadius = 8,
            .BorderColor = ModTheme.ColorBorder,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .PlaceholderText = "0"
        }

        btnLunasiSemua = New RoundedButton() With {
            .AutoSize = False,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .CornerRadius = 8,
            .Cursor = Cursors.Hand,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Location = New Point(175, 56),
            .Size = New Size(72, 32),
            .Text = "Lunasi",
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseVisualStyleBackColor = False
        }
        btnLunasiSemua.FlatAppearance.BorderSize = 0
        btnLunasiSemua.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        AddHandler btnLunasiSemua.Click, Sub(s As Object, e As EventArgs)
                                             txtNominalBayar.Text = Decimal.Truncate(sisaTagihanSaatIni).ToString("0")
                                         End Sub

        Dim lblMetode As New Label() With {
            .AutoSize = True,
            .Location = New Point(257, 38),
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Text = "Metode Bayar"
        }
        cboMetodeBayar = New ModernComboBox() With {
            .Location = New Point(257, 56),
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
            .Location = New Point(401, 38),
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextSecondary,
            .Text = "Catatan"
        }
        txtCatatanBayar = New ModernTextBox() With {
            .Location = New Point(401, 56),
            .Size = New Size(176, 32),
            .CornerRadius = 8,
            .BorderColor = ModTheme.ColorBorder,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .PlaceholderText = "Opsional..."
        }

        btnSimpanBayar = New RoundedButton() With {
            .AutoSize = False,
            .BackColor = ModTheme.ColorAccent,
            .BorderColor = Color.Transparent,
            .BorderThickness = 0,
            .CornerRadius = 8,
            .Cursor = Cursors.Hand,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Location = New Point(587, 55),
            .Size = New Size(132, 34),
            .Text = "Simpan Bayar",
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseVisualStyleBackColor = False
        }
        btnSimpanBayar.FlatAppearance.BorderSize = 0
        btnSimpanBayar.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        AddHandler btnSimpanBayar.Click, AddressOf SimpanPembayaranBaru

        pnlFormBayar.Controls.Add(lblJudulInput)
        pnlFormBayar.Controls.Add(lblInfoStatusLunas)
        pnlFormBayar.Controls.Add(lblNominal)
        pnlFormBayar.Controls.Add(txtNominalBayar)
        pnlFormBayar.Controls.Add(btnLunasiSemua)
        pnlFormBayar.Controls.Add(lblMetode)
        pnlFormBayar.Controls.Add(cboMetodeBayar)
        pnlFormBayar.Controls.Add(lblCatatan)
        pnlFormBayar.Controls.Add(txtCatatanBayar)
        pnlFormBayar.Controls.Add(btnSimpanBayar)

        pnlSpacerForm = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 10,
            .BackColor = ModTheme.ColorBackground
        }

        pnlRiwayatCard = New RoundedPanel() With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .Padding = New Padding(14, 10, 14, 12)
        }
        Dim lblJudulRiwayat As New Label() With {
            .Dock = DockStyle.Top,
            .Height = 24,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Text = "Riwayat Pembayaran Tercatat"
        }
        dgvRiwayatBayar = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .ShowCellToolTips = True
        }
        ModTheme.StyleDataGridView(dgvRiwayatBayar)
        dgvRiwayatBayar.ColumnHeadersHeight = 34
        dgvRiwayatBayar.RowTemplate.Height = 32
        AddHandler dgvRiwayatBayar.CellFormatting, AddressOf dgvRiwayatBayar_CellFormatting
        AddHandler dgvRiwayatBayar.CellPainting, AddressOf dgvRiwayatBayar_CellPainting

        pnlRiwayatCard.Controls.Add(dgvRiwayatBayar)
        pnlRiwayatCard.Controls.Add(lblJudulRiwayat)

        pnlBody.Controls.Add(pnlRiwayatCard)
        pnlBody.Controls.Add(pnlSpacerForm)
        pnlBody.Controls.Add(pnlFormBayar)
        pnlBody.Controls.Add(tlpRingkasan)

        Me.CancelButton = btnTutup
        AddHandler Me.FormClosing, Sub(s As Object, e As FormClosingEventArgs)
                                       If adaPembayaranBaru Then
                                           Me.DialogResult = DialogResult.OK
                                       End If
                                   End Sub
        AddHandler Me.KeyDown, Sub(s As Object, e As KeyEventArgs)
                                   If e.KeyCode = Keys.Escape Then
                                       Me.DialogResult = If(adaPembayaranBaru, DialogResult.OK, DialogResult.Cancel)
                                       Me.Close()
                                   End If
                               End Sub
        AddHandler Me.Load, Sub(s As Object, e As EventArgs)
                                ModTheme.SesuaikanDialogDenganLayar(Me, False)
                                MuatDetailDanRiwayat()
                            End Sub

        Me.Controls.Add(pnlBody)
        Me.Controls.Add(pnlFooter)
        Me.Controls.Add(pnlHeader)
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
            .Padding = New Padding(14, 8, 14, 8)
        }
        Dim lblJudul As New Label() With {
            .AutoSize = True,
            .Location = New Point(14, 9),
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = warnaJudul,
            .Text = judul
        }
        lblNilaiOut = New Label() With {
            .AutoSize = True,
            .Location = New Point(14, 28),
            .Font = New Font("Segoe UI", 13.0F, FontStyle.Bold),
            .ForeColor = warnaNilai,
            .Text = "Rp 0"
        }
        pnl.Controls.Add(lblNilaiOut)
        pnl.Controls.Add(lblJudul)
        Return pnl
    End Function

    Private Sub MuatDetailDanRiwayat()
        Try
            Dim dtInfo As DataTable = SupabaseApi.CallRpcDataTable("rpc_detail_pembayaran_sewa", New Dictionary(Of String, Object) From {
                {"p_rental_id", rentalIdTarget}
            })
            If dtInfo.Rows.Count = 0 Then
                MessageBox.Show("Data transaksi sewa tidak ditemukan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.Close()
                Return
            End If

            Dim row As DataRow = dtInfo.Rows(0)
            kodeSewa = Convert.ToString(row("rental_code"))
            totalBiayaSewa = ModHelper.ToSafeDecimal(row("total_rent_cost"))
            totalSudahDibayar = ModHelper.ToSafeDecimal(row("total_paid_actual"))
            sisaTagihanSaatIni = ModHelper.ToSafeDecimal(row("remaining_balance"))
            statusSewaSaatIni = Convert.ToString(row("status"))

            lblSubHeader.Text = $"{kodeSewa}  |  {row("full_name")}  |  {row("plate_number")} - {row("brand")} {row("model")}  |  Status: {statusSewaSaatIni}"
            lblNilaiTotal.Text = ModHelper.FormatRupiah(totalBiayaSewa)
            lblNilaiDibayar.Text = ModHelper.FormatRupiah(totalSudahDibayar)
            lblNilaiSisa.Text = ModHelper.FormatRupiah(sisaTagihanSaatIni)
            lblNilaiSisa.ForeColor = If(sisaTagihanSaatIni > 0D, ModTheme.ColorGold, Color.FromArgb(134, 239, 172))

            Dim bisaBayar As Boolean = (sisaTagihanSaatIni > 0D) AndAlso
                                       (String.Equals(statusSewaSaatIni, "Active", StringComparison.OrdinalIgnoreCase) OrElse
                                        String.Equals(statusSewaSaatIni, "Reserved", StringComparison.OrdinalIgnoreCase))

            lblJudulHeader.Text = If(bisaBayar, "Pembayaran & Riwayat Transaksi", "Riwayat Pembayaran Transaksi")
            Me.Text = If(bisaBayar, "Pembayaran Sisa & Riwayat Cicilan", "Riwayat Pembayaran Transaksi")

            pnlFormBayar.Visible = bisaBayar
            pnlSpacerForm.Visible = bisaBayar

            txtNominalBayar.Enabled = bisaBayar
            btnLunasiSemua.Enabled = bisaBayar
            cboMetodeBayar.Enabled = bisaBayar
            txtCatatanBayar.Enabled = bisaBayar
            btnSimpanBayar.Enabled = bisaBayar

            If sisaTagihanSaatIni <= 0D Then
                lblInfoStatusLunas.Text = "Status Tagihan: Sudah Lunas"
                lblInfoStatusLunas.ForeColor = ModTheme.ColorSuccessDark
                txtNominalBayar.Text = "0"
            ElseIf Not bisaBayar Then
                lblInfoStatusLunas.Text = $"Transaksi berstatus {statusSewaSaatIni}"
                lblInfoStatusLunas.ForeColor = ModTheme.ColorTextSecondary
                txtNominalBayar.Text = "0"
            Else
                lblInfoStatusLunas.Text = $"Maksimal: {ModHelper.FormatRupiah(sisaTagihanSaatIni)}"
                lblInfoStatusLunas.ForeColor = ModTheme.ColorAccentHover
                txtNominalBayar.Text = Decimal.Truncate(sisaTagihanSaatIni).ToString("0")
            End If

            btnSimpanBayar.BackColor = If(bisaBayar, ModTheme.ColorAccent, ModTheme.ColorBackground)
            btnSimpanBayar.ForeColor = If(bisaBayar, Color.White, ModTheme.ColorSidebarMuted)

            Dim dtRiwayat As DataTable = SupabaseApi.CallRpcDataTable("rpc_riwayat_pembayaran_sewa", New Dictionary(Of String, Object) From {
                {"p_rental_id", rentalIdTarget}
            })
            dgvRiwayatBayar.DataSource = dtRiwayat

            If dgvRiwayatBayar.Columns.Contains("payment_date") Then
                dgvRiwayatBayar.Columns("payment_date").HeaderText = "Waktu Bayar"
                dgvRiwayatBayar.Columns("payment_date").MinimumWidth = 115
                dgvRiwayatBayar.Columns("payment_date").FillWeight = 18
                ModTheme.AturRataTengahKolom(dgvRiwayatBayar, "payment_date")
            End If
            If dgvRiwayatBayar.Columns.Contains("payment_type") Then
                dgvRiwayatBayar.Columns("payment_type").HeaderText = "Jenis"
                dgvRiwayatBayar.Columns("payment_type").MinimumWidth = 105
                dgvRiwayatBayar.Columns("payment_type").FillWeight = 16
                ModTheme.AturRataTengahKolom(dgvRiwayatBayar, "payment_type")
            End If
            If dgvRiwayatBayar.Columns.Contains("payment_method") Then
                dgvRiwayatBayar.Columns("payment_method").HeaderText = "Metode"
                dgvRiwayatBayar.Columns("payment_method").MinimumWidth = 90
                dgvRiwayatBayar.Columns("payment_method").FillWeight = 14
                ModTheme.AturRataTengahKolom(dgvRiwayatBayar, "payment_method")
            End If
            If dgvRiwayatBayar.Columns.Contains("amount") Then
                dgvRiwayatBayar.Columns("amount").HeaderText = "Nominal"
                dgvRiwayatBayar.Columns("amount").MinimumWidth = 96
                dgvRiwayatBayar.Columns("amount").FillWeight = 15
                ModTheme.AturRataKananKolom(dgvRiwayatBayar, "amount")
            End If
            If dgvRiwayatBayar.Columns.Contains("officer_name") Then
                dgvRiwayatBayar.Columns("officer_name").HeaderText = "Petugas"
                dgvRiwayatBayar.Columns("officer_name").MinimumWidth = 100
                dgvRiwayatBayar.Columns("officer_name").FillWeight = 15
                ModTheme.AturRataKiriKolom(dgvRiwayatBayar, "officer_name")
            End If
            If dgvRiwayatBayar.Columns.Contains("notes") Then
                dgvRiwayatBayar.Columns("notes").HeaderText = "Keterangan"
                dgvRiwayatBayar.Columns("notes").MinimumWidth = 130
                dgvRiwayatBayar.Columns("notes").FillWeight = 22
                ModTheme.AturRataKiriKolom(dgvRiwayatBayar, "notes")
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat detail pembayaran:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpanPembayaranBaru(sender As Object, e As EventArgs)
        Dim nominalBayar As Decimal = 0D
        If Not ModHelper.TryParseNominal(txtNominalBayar.Text, nominalBayar) OrElse nominalBayar <= 0D Then
            MessageBox.Show("Masukkan nominal pembayaran yang valid (lebih dari Rp 0).", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNominalBayar.Focus()
            Return
        End If

        If nominalBayar > sisaTagihanSaatIni Then
            MessageBox.Show($"Nominal pembayaran tidak boleh melebihi sisa tagihan ({ModHelper.FormatRupiah(sisaTagihanSaatIni)}).", "Validasi Nominal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNominalBayar.Focus()
            Return
        End If

        Dim metodeTerpilih As String = Convert.ToString(cboMetodeBayar.SelectedItem)
        Dim catatanInput As String = txtCatatanBayar.Text.Trim()
        Dim sisaSetelahBayar As Decimal = Math.Max(0D, sisaTagihanSaatIni - nominalBayar)
        Dim catatanFinal As String = If(String.IsNullOrEmpty(catatanInput),
                                        If(sisaSetelahBayar = 0D, $"Pelunasan sisa tagihan {kodeSewa}", $"Pembayaran cicilan tagihan {kodeSewa}"),
                                        catatanInput)

        Try
            Using doc = SupabaseApi.CallRpcObject("rpc_simpan_pembayaran_sewa", New Dictionary(Of String, Object) From {
                {"p_rental_id", rentalIdTarget},
                {"p_amount", nominalBayar},
                {"p_method", metodeTerpilih},
                {"p_notes", catatanFinal}
            })
            End Using

            adaPembayaranBaru = True
            txtCatatanBayar.Clear()
            MuatDetailDanRiwayat()
            MessageBox.Show("Pembayaran berhasil dicatat.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal mencatat pembayaran:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvRiwayatBayar_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.Value Is Nothing OrElse IsDBNull(e.Value) Then Return
        Dim colName As String = dgvRiwayatBayar.Columns(e.ColumnIndex).Name
        If colName = "payment_date" Then
            e.Value = ModHelper.ToSafeDateTime(e.Value).ToString("dd/MM/yyyy HH:mm")
            e.FormattingApplied = True
        ElseIf colName = "amount" Then
            e.Value = ModHelper.FormatRupiah(ModHelper.ToSafeDecimal(e.Value))
            e.FormattingApplied = True
        End If
    End Sub

    Private Sub dgvRiwayatBayar_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvRiwayatBayar.Columns(e.ColumnIndex).Name = "payment_type" Then
            ModTheme.GambarPilStatusGrid(dgvRiwayatBayar, e)
        End If
    End Sub
End Class
