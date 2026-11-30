Option Strict On
Option Explicit On

Imports System.Data
Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Globalization
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.Json
Imports System.Windows.Forms

Public Module ModHelper
    Public Const MOD_ALT As Integer = &H1
    Public Const MOD_CONTROL As Integer = &H2
    Public Const WM_HOTKEY As Integer = &H312
    Public Const HOTKEY_LOCK_ID As Integer = 100

    Public ReadOnly BudayaId As New CultureInfo("id-ID")

    <DllImport("user32.dll", SetLastError:=True)>
    Public Function RegisterHotKey(hWnd As IntPtr, id As Integer, fsModifiers As Integer, vk As Integer) As Boolean
    End Function

    <DllImport("user32.dll", SetLastError:=True)>
    Public Function UnregisterHotKey(hWnd As IntPtr, id As Integer) As Boolean
    End Function

    Public Function ComputeSha256Hash(rawText As String) As String
        If String.IsNullOrEmpty(rawText) Then
            Return String.Empty
        End If

        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(rawText)
            Dim hashBytes As Byte() = sha256.ComputeHash(bytes)
            Dim sb As New StringBuilder(64)
            For Each b As Byte In hashBytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    Public Function FormatRupiah(nominal As Decimal) As String
        Return String.Format(BudayaId, "Rp {0:N0}", nominal)
    End Function

    Public Function ToSafeInteger(nilaiDb As Object) As Integer
        If nilaiDb Is Nothing OrElse IsDBNull(nilaiDb) Then
            Return 0
        End If
        Return Convert.ToInt32(nilaiDb)
    End Function

    Public Function ToSafeDecimal(nilaiDb As Object) As Decimal
        If nilaiDb Is Nothing OrElse IsDBNull(nilaiDb) Then
            Return 0D
        End If
        Return Convert.ToDecimal(nilaiDb)
    End Function

    Public Function ToSafeDateTime(nilaiDb As Object) As DateTime
        If nilaiDb Is Nothing OrElse nilaiDb Is DBNull.Value Then
            Return Date.Today
        End If
        If TypeOf nilaiDb Is DateOnly Then
            Return DirectCast(nilaiDb, DateOnly).ToDateTime(TimeOnly.MinValue)
        End If
        If TypeOf nilaiDb Is DateTime Then
            Return DirectCast(nilaiDb, DateTime)
        End If
        Return Convert.ToDateTime(nilaiDb)
    End Function

    Public Function TryParseNominal(teks As String, ByRef hasil As Decimal) As Boolean
        hasil = 0D
        If String.IsNullOrWhiteSpace(teks) Then
            Return False
        End If
        Dim teksBersih As String = teks.Trim().Replace(".", "").Replace(",", "")
        Return Decimal.TryParse(teksBersih, NumberStyles.Any, CultureInfo.InvariantCulture, hasil)
    End Function

    Public Function AmbilBarisTerpilih(dgv As DataGridView) As DataGridViewRow
        If dgv Is Nothing Then
            Return Nothing
        End If
        If dgv.SelectedRows.Count > 0 Then
            Return dgv.SelectedRows(0)
        End If
        Return dgv.CurrentRow
    End Function

    Public Sub BersihkanGambarKontrol(induk As Control)
        If induk Is Nothing Then Return
        For Each ctrl As Control In induk.Controls
            Dim pic As PictureBox = TryCast(ctrl, PictureBox)
            If pic IsNot Nothing AndAlso pic.Image IsNot Nothing Then
                Dim imgLama As Image = pic.Image
                pic.Image = Nothing
                imgLama.Dispose()
            End If
            If ctrl.HasChildren Then
                BersihkanGambarKontrol(ctrl)
            End If
        Next
    End Sub

    Public Function ImageToCompressedBase64(gambarAsli As Image, Optional maxLebar As Integer = 360, Optional maxTinggi As Integer = 270) As String
        If gambarAsli Is Nothing Then
            Return String.Empty
        End If

        Dim lebarAsli As Integer = gambarAsli.Width
        Dim tinggiAsli As Integer = gambarAsli.Height
        Dim lebarBaru As Integer = lebarAsli
        Dim tinggiBaru As Integer = tinggiAsli

        If lebarAsli > maxLebar OrElse tinggiAsli > maxTinggi Then
            Dim rasioLebar As Double = CDbl(maxLebar) / CDbl(lebarAsli)
            Dim rasioTinggi As Double = CDbl(maxTinggi) / CDbl(tinggiAsli)
            Dim rasioSkala As Double = Math.Min(rasioLebar, rasioTinggi)

            lebarBaru = Math.Max(1, CInt(Math.Round(lebarAsli * rasioSkala)))
            tinggiBaru = Math.Max(1, CInt(Math.Round(tinggiAsli * rasioSkala)))
        End If

        Using bmpBaru As New Bitmap(lebarBaru, tinggiBaru)
            Using g As Graphics = Graphics.FromImage(bmpBaru)
                g.Clear(Color.White)
                g.InterpolationMode = InterpolationMode.HighQualityBicubic
                g.SmoothingMode = SmoothingMode.HighQuality
                g.PixelOffsetMode = PixelOffsetMode.HighQuality
                g.DrawImage(gambarAsli, 0, 0, lebarBaru, tinggiBaru)
            End Using

            Using ms As New MemoryStream()
                Dim codecJpeg As ImageCodecInfo = AmbilEncoderJpeg()
                If codecJpeg IsNot Nothing Then
                    Using encParams As New EncoderParameters(1)
                        encParams.Param(0) = New EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 75L)
                        bmpBaru.Save(ms, codecJpeg, encParams)
                    End Using
                Else
                    bmpBaru.Save(ms, ImageFormat.Jpeg)
                End If

                Return Convert.ToBase64String(ms.ToArray())
            End Using
        End Using
    End Function

    Private Function AmbilEncoderJpeg() As ImageCodecInfo
        Dim daftarCodec As ImageCodecInfo() = ImageCodecInfo.GetImageEncoders()
        For Each codec As ImageCodecInfo In daftarCodec
            If codec.FormatID = ImageFormat.Jpeg.Guid Then
                Return codec
            End If
        Next
        Return Nothing
    End Function

    Public Function Base64ToImage(teksBase64 As String) As Image
        If String.IsNullOrWhiteSpace(teksBase64) Then
            Return Nothing
        End If

        Try
            Dim bytes As Byte() = Convert.FromBase64String(teksBase64.Trim())
            Using ms As New MemoryStream(bytes)
                Using imgTemp As Image = Image.FromStream(ms)
                    Return New Bitmap(imgTemp)
                End Using
            End Using
        Catch
            Return Nothing
        End Try
    End Function

    Public Sub TampilkanPratinjauFoto(gambar As Image, judul As String)
        If gambar Is Nothing Then
            Return
        End If

        Using frmPopup As New Form()
            frmPopup.Text = judul
            frmPopup.Size = New Size(720, 540)
            frmPopup.StartPosition = FormStartPosition.CenterParent
            frmPopup.FormBorderStyle = FormBorderStyle.FixedDialog
            frmPopup.MaximizeBox = False
            frmPopup.MinimizeBox = False
            frmPopup.ShowInTaskbar = False
            frmPopup.BackColor = ModTheme.ColorSidebar
            frmPopup.KeyPreview = True

            Dim picZoom As New PictureBox() With {
                .Dock = DockStyle.Fill,
                .SizeMode = PictureBoxSizeMode.Zoom,
                .Image = gambar,
                .Cursor = Cursors.Hand,
                .BackColor = ModTheme.ColorSidebar
            }

            Dim lblPetunjuk As New Label() With {
                .Dock = DockStyle.Bottom,
                .Height = 32,
                .Text = "Klik gambar atau tekan ESC untuk menutup",
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .BackColor = ModTheme.ColorSidebarActive,
                .TextAlign = ContentAlignment.MiddleCenter
            }

            AddHandler picZoom.Click, Sub(s As Object, ev As EventArgs) frmPopup.Close()
            AddHandler lblPetunjuk.Click, Sub(s As Object, ev As EventArgs) frmPopup.Close()
            AddHandler frmPopup.KeyDown, Sub(s As Object, ev As KeyEventArgs)
                                             If ev.KeyCode = Keys.Escape Then
                                                 frmPopup.Close()
                                             End If
                                         End Sub

            frmPopup.Controls.Add(picZoom)
            frmPopup.Controls.Add(lblPetunjuk)
            ModTheme.SesuaikanDialogDenganLayar(frmPopup, False)
            frmPopup.ShowDialog()
        End Using
    End Sub

    Public Sub TampilkanPopupRiwayatSewa(
        judul As String,
        subjudul As String,
        headerKolomRelasi As String,
        dtRiwayat As DataTable,
        Optional owner As IWin32Window = Nothing
    )
        Using frmPopup As New Form()
            frmPopup.Text = judul
            frmPopup.Size = New Size(820, 480)
            frmPopup.StartPosition = FormStartPosition.CenterParent
            frmPopup.FormBorderStyle = FormBorderStyle.FixedDialog
            frmPopup.MaximizeBox = False
            frmPopup.MinimizeBox = False
            frmPopup.ShowInTaskbar = False
            frmPopup.BackColor = ModTheme.ColorBackground
            frmPopup.KeyPreview = True

            Dim pnlHeader As New Panel() With {
                .Dock = DockStyle.Top,
                .Height = 64,
                .BackColor = ModTheme.ColorSidebar,
                .Padding = New Padding(18, 10, 18, 10)
            }
            Dim lblJudul As New Label() With {
                .AutoEllipsis = True,
                .Location = New Point(18, 10),
                .Size = New Size(760, 24),
                .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
                .ForeColor = Color.White,
                .Text = judul
            }
            Dim lblSub As New Label() With {
                .AutoEllipsis = True,
                .Location = New Point(18, 36),
                .Size = New Size(760, 18),
                .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
                .ForeColor = ModTheme.ColorGold,
                .Text = subjudul
            }
            pnlHeader.Controls.Add(lblJudul)
            pnlHeader.Controls.Add(lblSub)

            Dim pnlFooter As New Panel() With {
                .Dock = DockStyle.Bottom,
                .Height = 54,
                .BackColor = ModTheme.ColorBackground,
                .Padding = New Padding(16, 6, 16, 14)
            }

            Dim jumlahBaris As Integer = If(dtRiwayat IsNot Nothing, dtRiwayat.Rows.Count, 0)
            If dtRiwayat IsNot Nothing AndAlso jumlahBaris > 0 Then
                If dtRiwayat.Columns.Contains("relasi_info") AndAlso Not dtRiwayat.Columns.Contains("info_relasi") Then
                    dtRiwayat.Columns("relasi_info").ColumnName = "info_relasi"
                End If
                If Not dtRiwayat.Columns.Contains("periode") AndAlso
                   dtRiwayat.Columns.Contains("start_date") AndAlso dtRiwayat.Columns.Contains("end_date") Then
                    dtRiwayat.Columns.Add("periode", GetType(String))
                    For Each r As DataRow In dtRiwayat.Rows
                        Dim t1 As DateTime = ToSafeDateTime(r("start_date"))
                        Dim t2 As DateTime = ToSafeDateTime(r("end_date"))
                        r("periode") = $"{t1:dd/MM/yy} - {t2:dd/MM/yy}"
                    Next
                End If
            End If

            Dim totalNilai As Decimal = 0D
            If dtRiwayat IsNot Nothing AndAlso dtRiwayat.Columns.Contains("total_rent_cost") Then
                For Each row As DataRow In dtRiwayat.Rows
                    totalNilai += ToSafeDecimal(row("total_rent_cost"))
                Next
            End If

            Dim lblRingkasan As New Label() With {
                .Dock = DockStyle.Fill,
                .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
                .ForeColor = ModTheme.ColorTextSecondary,
                .Text = $"Total {jumlahBaris} transaksi  |  Akumulasi Biaya: {FormatRupiah(totalNilai)}",
                .TextAlign = ContentAlignment.MiddleLeft
            }

            Dim btnTutup As New RoundedButton() With {
                .AutoSize = False,
                .BackColor = ModTheme.ColorAccent,
                .BorderColor = Color.Transparent,
                .BorderThickness = 0,
                .CornerRadius = 8,
                .Cursor = Cursors.Hand,
                .Dock = DockStyle.Right,
                .FlatStyle = FlatStyle.Flat,
                .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
                .ForeColor = Color.White,
                .Size = New Size(96, 34),
                .Text = "Tutup",
                .TextAlign = ContentAlignment.MiddleCenter,
                .UseVisualStyleBackColor = False
            }
            btnTutup.FlatAppearance.BorderSize = 0
            btnTutup.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
            AddHandler btnTutup.Click, Sub(s As Object, ev As EventArgs) frmPopup.Close()

            pnlFooter.Controls.Add(lblRingkasan)
            pnlFooter.Controls.Add(btnTutup)

            Dim pnlBody As New Panel() With {
                .Dock = DockStyle.Fill,
                .Padding = New Padding(16, 14, 16, 8)
            }
            Dim pnlCard As New RoundedPanel() With {
                .Dock = DockStyle.Fill,
                .CornerRadius = 12,
                .BackColor = Color.White,
                .BorderColor = ModTheme.ColorBorder,
                .BorderThickness = 1,
                .Padding = New Padding(12)
            }

            If jumlahBaris = 0 Then
                Dim lblKosong As New Label() With {
                    .Dock = DockStyle.Fill,
                    .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
                    .ForeColor = ModTheme.ColorTextSecondary,
                    .Text = "Belum ada riwayat transaksi sewa untuk data ini.",
                    .TextAlign = ContentAlignment.MiddleCenter
                }
                pnlCard.Controls.Add(lblKosong)
            Else
                Dim dgvRiwayat As New DataGridView() With {
                    .Dock = DockStyle.Fill,
                    .ShowCellToolTips = True
                }
                ModTheme.StyleDataGridView(dgvRiwayat)
                dgvRiwayat.ColumnHeadersHeight = 36
                dgvRiwayat.RowTemplate.Height = 34
                dgvRiwayat.DataSource = dtRiwayat

                AddHandler dgvRiwayat.CellFormatting,
                    Sub(s As Object, ev As DataGridViewCellFormattingEventArgs)
                        If ev.RowIndex < 0 OrElse ev.Value Is Nothing OrElse IsDBNull(ev.Value) Then Return
                        Dim baris As DataGridViewRow = dgvRiwayat.Rows(ev.RowIndex)
                        Dim terlambat As Boolean = False

                        If dgvRiwayat.Columns.Contains("status") AndAlso dgvRiwayat.Columns.Contains("end_date") Then
                            Dim st As String = Convert.ToString(baris.Cells("status").Value)
                            Dim tglAkhir As DateTime = ToSafeDateTime(baris.Cells("end_date").Value).Date
                            If String.Equals(st, "Active", StringComparison.OrdinalIgnoreCase) AndAlso tglAkhir < DateTime.Today Then
                                terlambat = True
                            End If
                        End If

                        Dim colName As String = dgvRiwayat.Columns(ev.ColumnIndex).Name
                        If colName = "periode" AndAlso terlambat AndAlso ev.CellStyle IsNot Nothing Then
                            ev.CellStyle.ForeColor = ModTheme.ColorDanger
                            ev.CellStyle.Font = ModTheme.FontGridBold
                        ElseIf colName = "total_rent_cost" Then
                            ev.Value = FormatRupiah(ToSafeDecimal(ev.Value))
                            ev.FormattingApplied = True
                        ElseIf colName = "remaining_balance" Then
                            Dim sisa As Decimal = ToSafeDecimal(ev.Value)
                            ev.Value = FormatRupiah(sisa)
                            If sisa > 0D AndAlso ev.CellStyle IsNot Nothing Then
                                ev.CellStyle.ForeColor = ModTheme.ColorAccentHover
                                ev.CellStyle.Font = ModTheme.FontGridBold
                            End If
                            ev.FormattingApplied = True
                        ElseIf colName = "status" AndAlso ev.CellStyle IsNot Nothing Then
                            ev.CellStyle.Font = ModTheme.FontGridBold
                            If terlambat Then
                                ev.Value = "Active (Terlambat)"
                                ev.CellStyle.ForeColor = ModTheme.ColorDanger
                                ev.FormattingApplied = True
                            End If
                        End If
                    End Sub

                AddHandler dgvRiwayat.CellPainting,
                    Sub(s As Object, ev As DataGridViewCellPaintingEventArgs)
                        If ev.RowIndex < 0 OrElse ev.ColumnIndex < 0 Then Return
                        If dgvRiwayat.Columns(ev.ColumnIndex).Name = "status" Then
                            ModTheme.GambarPilStatusGrid(dgvRiwayat, ev)
                        End If
                    End Sub

                pnlCard.Controls.Add(dgvRiwayat)

                If dgvRiwayat.Columns.Contains("start_date") Then
                    dgvRiwayat.Columns("start_date").Visible = False
                End If
                If dgvRiwayat.Columns.Contains("end_date") Then
                    dgvRiwayat.Columns("end_date").Visible = False
                End If
                If dgvRiwayat.Columns.Contains("rental_code") Then
                    dgvRiwayat.Columns("rental_code").HeaderText = "Kode Sewa"
                    dgvRiwayat.Columns("rental_code").MinimumWidth = 115
                    dgvRiwayat.Columns("rental_code").FillWeight = 16
                    ModTheme.AturRataKiriKolom(dgvRiwayat, "rental_code")
                End If
                If dgvRiwayat.Columns.Contains("info_relasi") Then
                    dgvRiwayat.Columns("info_relasi").HeaderText = headerKolomRelasi
                    dgvRiwayat.Columns("info_relasi").MinimumWidth = 165
                    dgvRiwayat.Columns("info_relasi").FillWeight = 25
                    ModTheme.AturRataKiriKolom(dgvRiwayat, "info_relasi")
                End If
                If dgvRiwayat.Columns.Contains("periode") Then
                    dgvRiwayat.Columns("periode").HeaderText = "Periode Sewa"
                    dgvRiwayat.Columns("periode").MinimumWidth = 120
                    dgvRiwayat.Columns("periode").FillWeight = 18
                    ModTheme.AturRataTengahKolom(dgvRiwayat, "periode")
                End If
                If dgvRiwayat.Columns.Contains("total_rent_cost") Then
                    dgvRiwayat.Columns("total_rent_cost").HeaderText = "Total Biaya"
                    dgvRiwayat.Columns("total_rent_cost").MinimumWidth = 92
                    dgvRiwayat.Columns("total_rent_cost").FillWeight = 13
                    ModTheme.AturRataKananKolom(dgvRiwayat, "total_rent_cost")
                End If
                If dgvRiwayat.Columns.Contains("remaining_balance") Then
                    dgvRiwayat.Columns("remaining_balance").HeaderText = "Sisa Tagihan"
                    dgvRiwayat.Columns("remaining_balance").MinimumWidth = 92
                    dgvRiwayat.Columns("remaining_balance").FillWeight = 13
                    ModTheme.AturRataKananKolom(dgvRiwayat, "remaining_balance")
                End If
                If dgvRiwayat.Columns.Contains("status") Then
                    dgvRiwayat.Columns("status").HeaderText = "Status"
                    dgvRiwayat.Columns("status").MinimumWidth = 115
                    dgvRiwayat.Columns("status").FillWeight = 15
                    ModTheme.AturRataTengahKolom(dgvRiwayat, "status")
                End If
            End If

            pnlBody.Controls.Add(pnlCard)
            frmPopup.CancelButton = btnTutup
            AddHandler frmPopup.KeyDown, Sub(s As Object, ev As KeyEventArgs)
                                             If ev.KeyCode = Keys.Escape Then
                                                 frmPopup.Close()
                                             End If
                                         End Sub

            frmPopup.Controls.Add(pnlBody)
            frmPopup.Controls.Add(pnlFooter)
            frmPopup.Controls.Add(pnlHeader)
            ModTheme.SesuaikanDialogDenganLayar(frmPopup, False)
            If owner IsNot Nothing Then
                frmPopup.ShowDialog(owner)
            Else
                frmPopup.ShowDialog()
            End If
        End Using
    End Sub

    Public Function BuatGambarEmptyState(lebar As Integer, tinggi As Integer, teksKeterangan As String) As Bitmap
        Dim lbr As Integer = Math.Max(100, lebar)
        Dim tgg As Integer = Math.Max(80, tinggi)
        Dim bmp As New Bitmap(lbr, tgg)

        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.Clear(ModTheme.ColorBackground)

            Dim marginDalam As Integer = 12
            Dim rectBingkai As New Rectangle(marginDalam, marginDalam, lbr - (marginDalam * 2), tgg - (marginDalam * 2))

            Using penaPutus As New Pen(ModTheme.ColorInputBorder, 1.5F)
                penaPutus.DashStyle = DashStyle.Dash
                g.DrawRectangle(penaPutus, rectBingkai)
            End Using

            Using fontTeks As New Font("Segoe UI", 9.0F, FontStyle.Bold),
                  kuasTeks As New SolidBrush(ModTheme.ColorTextSecondary),
                  formatTengah As New StringFormat() With {
                      .Alignment = StringAlignment.Center,
                      .LineAlignment = StringAlignment.Center
                  }
                Dim rectTeks As New RectangleF(CSng(marginDalam + 8), CSng(marginDalam + 8), CSng(rectBingkai.Width - 16), CSng(rectBingkai.Height - 16))
                g.DrawString(teksKeterangan, fontTeks, kuasTeks, rectTeks, formatTengah)
            End Using
        End Using

        Return bmp
    End Function

    Public Function NormalisasiNomorWhatsApp(nomorRaw As String) As String
        If String.IsNullOrWhiteSpace(nomorRaw) Then Return String.Empty

        Dim sb As New StringBuilder()
        For Each ch As Char In nomorRaw
            If Char.IsDigit(ch) Then
                sb.Append(ch)
            End If
        Next

        Dim digit As String = sb.ToString()
        If digit.Length < 9 Then Return String.Empty

        If digit.StartsWith("0") Then
            digit = "62" & digit.Substring(1)
        ElseIf digit.StartsWith("8") Then
            digit = "62" & digit
        End If

        Return digit
    End Function

    Public Sub BukaWhatsAppTransaksi(rentalId As Integer, Optional owner As IWin32Window = Nothing)
        If rentalId <= 0 Then Return

        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_detail_whatsapp_sewa", New Dictionary(Of String, Object) From {
                {"p_rental_id", rentalId}
            })

            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data transaksi tidak ditemukan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            Dim nama As String = Convert.ToString(row("full_name"))
            Dim nomorWa As String = NormalisasiNomorWhatsApp(Convert.ToString(row("phone_number")))
            If String.IsNullOrEmpty(nomorWa) Then
                MessageBox.Show($"Nomor WhatsApp / telepon pelanggan {nama} belum terdaftar atau tidak valid.", "Nomor Telepon Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim kodeSewa As String = Convert.ToString(row("rental_code"))
            Dim unitInfo As String = $"{row("plate_number")} ({row("brand")} {row("model")})"
            Dim tglMulai As DateTime = ToSafeDateTime(row("start_date")).Date
            Dim tglKembali As DateTime = ToSafeDateTime(row("end_date")).Date
            Dim totalBiaya As Decimal = ToSafeDecimal(row("total_rent_cost"))
            Dim sudahBayar As Decimal = ToSafeDecimal(row("dp_paid"))
            Dim sisaTagihan As Decimal = ToSafeDecimal(row("remaining_balance"))
            Dim statusSewa As String = Convert.ToString(row("status"))
            Dim terlambat As Boolean = String.Equals(statusSewa, "Active", StringComparison.OrdinalIgnoreCase) AndAlso tglKembali < DateTime.Today

            Dim sbPesan As New StringBuilder()
            If terlambat Then
                Dim hariTelat As Integer = Math.Max(1, (DateTime.Today - tglKembali).Days)
                sbPesan.AppendLine($"Halo *{nama}*,")
                sbPesan.AppendLine($"Pengingat dari *RentFlow*: masa sewa unit *{unitInfo}* (Kode: *{kodeSewa}*) telah melewati jadwal kembali *{tglKembali:dd/MM/yyyy}* ({hariTelat} hari).")
                sbPesan.AppendLine($"Sisa tagihan sewa saat ini: *{FormatRupiah(sisaTagihan)}* (belum termasuk denda keterlambatan jika ada).")
                sbPesan.Append("Mohon konfirmasi pengembalian atau perpanjangan unit. Terima kasih.")
            ElseIf String.Equals(statusSewa, "Reserved", StringComparison.OrdinalIgnoreCase) Then
                sbPesan.AppendLine($"Halo *{nama}*,")
                sbPesan.AppendLine($"Konfirmasi booking *RentFlow* untuk unit *{unitInfo}* (Kode: *{kodeSewa}*).")
                sbPesan.AppendLine($"Jadwal sewa: {tglMulai:dd/MM/yyyy} s.d. {tglKembali:dd/MM/yyyy}.")
                sbPesan.AppendLine($"Total biaya: {FormatRupiah(totalBiaya)} | Sudah dibayar: {FormatRupiah(sudahBayar)} | Sisa: *{FormatRupiah(sisaTagihan)}*.")
                sbPesan.Append("Silakan tunjukkan kode ini saat pengambilan unit. Terima kasih.")
            ElseIf String.Equals(statusSewa, "Completed", StringComparison.OrdinalIgnoreCase) Then
                sbPesan.AppendLine($"Halo *{nama}*,")
                sbPesan.AppendLine($"Terima kasih telah menggunakan layanan *RentFlow* untuk sewa *{unitInfo}* (Kode: *{kodeSewa}*).")
                sbPesan.Append("Transaksi Anda telah selesai dan lunas. Sampai jumpa di perjalanan berikutnya!")
            Else
                sbPesan.AppendLine($"Halo *{nama}*,")
                sbPesan.AppendLine($"Informasi transaksi sewa *RentFlow* (Kode: *{kodeSewa}*):")
                sbPesan.AppendLine($"Unit: *{unitInfo}*")
                sbPesan.AppendLine($"Jadwal Kembali: *{tglKembali:dd/MM/yyyy}*")
                sbPesan.AppendLine($"Total: {FormatRupiah(totalBiaya)} | Dibayar: {FormatRupiah(sudahBayar)} | Sisa Tagihan: *{FormatRupiah(sisaTagihan)}*")
                sbPesan.Append("Terima kasih.")
            End If

            Dim urlWa As String = $"https://wa.me/{nomorWa}?text={Uri.EscapeDataString(sbPesan.ToString())}"
            Process.Start(New ProcessStartInfo With {
                .FileName = urlWa,
                .UseShellExecute = True
            })
        Catch ex As Exception
            MessageBox.Show("Gagal membuka WhatsApp:" & Environment.NewLine & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function ProsesAmbilUnitDenganKonfirmasi(
        rentalId As Integer,
        kodeSewa As String,
        namaPelanggan As String,
        sisaTagihan As Decimal,
        Optional owner As IWin32Window = Nothing
    ) As Boolean
        If rentalId <= 0 Then Return False

        Dim sbKonfirmasi As New StringBuilder()
        sbKonfirmasi.AppendLine($"Konfirmasi pengambilan unit oleh {namaPelanggan} untuk transaksi {kodeSewa}?")
        sbKonfirmasi.Append("Status transaksi akan menjadi Active dan status kendaraan menjadi Rented.")
        If sisaTagihan > 0D Then
            sbKonfirmasi.AppendLine()
            sbKonfirmasi.Append($"Sisa tagihan saat ini: {FormatRupiah(sisaTagihan)} (belum lunas).")
        End If

        Dim konfirmasi As DialogResult = MessageBox.Show(
            owner,
            sbKonfirmasi.ToString(),
            "Konfirmasi Ambil Unit",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )
        If konfirmasi <> DialogResult.Yes Then Return False

        Try
            Using doc As JsonDocument = SupabaseApi.CallRpcObject("rpc_aktifkan_sewa", New Dictionary(Of String, Object) From {
                {"p_rental_id", rentalId}
            })
                Dim root As JsonElement = doc.RootElement
                Dim elOk As JsonElement
                If root.TryGetProperty("success", elOk) AndAlso elOk.ValueKind = JsonValueKind.False Then
                    Dim elMsg As JsonElement
                    Dim pesan As String = If(root.TryGetProperty("message", elMsg) AndAlso elMsg.ValueKind = JsonValueKind.String,
                                             elMsg.GetString(),
                                             "Transaksi ini tidak lagi berstatus Reserved.")
                    MessageBox.Show(owner, pesan, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If
            End Using

            If sisaTagihan > 0D Then
                Dim tanyaBayar As DialogResult = MessageBox.Show(
                    owner,
                    $"Transaksi {kodeSewa} berhasil diaktifkan (Active)." & Environment.NewLine & Environment.NewLine &
                    $"Pelanggan masih memiliki sisa tagihan sebesar {FormatRupiah(sisaTagihan)}." & Environment.NewLine &
                    "Apakah pelanggan ingin melunasi atau membayar cicilan sekarang?",
                    "Konfirmasi Pelunasan Sisa Tagihan",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                )
                If tanyaBayar = DialogResult.Yes Then
                    Using dlgBayar As New FrmRentalPaymentDialog(rentalId)
                        dlgBayar.ShowDialog(owner)
                    End Using
                End If
            Else
                MessageBox.Show(
                    owner,
                    $"Transaksi {kodeSewa} berhasil diaktifkan (Active). Tagihan sudah lunas.",
                    "Pengambilan Unit Tercatat",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                )
            End If

            Return True
        Catch ex As Exception
            MessageBox.Show(owner, "Gagal mengaktifkan transaksi:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function
End Module
