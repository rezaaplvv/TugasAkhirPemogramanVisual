Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class UcFleetSchedule
    Inherits UserControl

    Private Class ArmadaBaris
        Public Property VehicleId As Integer
        Public Property PlateNumber As String
        Public Property UnitName As String
        Public Property Category As String
        Public Property Status As String
    End Class

    Private Class BlokJadwal
        Public Property RentalId As Integer
        Public Property VehicleId As Integer
        Public Property RentalCode As String
        Public Property CustomerName As String
        Public Property VehicleLabel As String
        Public Property StartDate As DateTime
        Public Property EndDate As DateTime
        Public Property RemainingBalance As Decimal
        Public Property Status As String
        Public Property IsLate As Boolean
    End Class

    Private Class HitBlokJadwal
        Public Property RectArea As RectangleF
        Public Property DataJadwal As BlokJadwal
    End Class

    Private Class HitSelKosong
        Public Property RectArea As RectangleF
        Public Property Armada As ArmadaBaris
        Public Property Tanggal As DateTime
    End Class

    Private Class HitSelMaintenance
        Public Property RectArea As RectangleF
        Public Property Armada As ArmadaBaris
    End Class

    Private Class PanelKanvasTimeline
        Inherits Panel

        Public Sub New()
            MyBase.New()
            Me.DoubleBuffered = True
            Me.SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
            Me.UpdateStyles()
        End Sub
    End Class

    Private pnlToolbar As RoundedPanel
    Private flpFilterKiri As FlowLayoutPanel
    Private flpTombolAksi As FlowLayoutPanel
    Private txtCariUnit As ModernTextBox
    Private cboKategoriUnit As ModernComboBox
    Private cboRentangHari As ModernComboBox
    Private btnGeserMundur As RoundedButton
    Private btnHariIni As RoundedButton
    Private btnGeserMaju As RoundedButton
    Private btnRefreshJadwal As RoundedButton
    Private pnlSpacer As Panel
    Private pnlGridContainer As RoundedPanel
    Private pnlHeaderTimeline As Panel
    Private picJudulTimeline As FontAwesome.Sharp.IconPictureBox
    Private lblJudulTimeline As Label
    Private pnlLegenda As Panel
    Private pnlKanvasWrapper As Panel
    Private pnlKanvas As PanelKanvasTimeline
    Private vScrollJadwal As VScrollBar
    Private tipJadwal As ToolTip

    Private sedangMemuatFilter As Boolean = False
    Private tanggalMulaiTampil As DateTime = DateTime.Today
    Private jumlahHariTampil As Integer = 14
    Private daftarArmada As New List(Of ArmadaBaris)()
    Private daftarJadwal As New List(Of BlokJadwal)()
    Private daftarHitBlok As New List(Of HitBlokJadwal)()
    Private daftarHitKosong As New List(Of HitSelKosong)()
    Private daftarHitMaint As New List(Of HitSelMaintenance)()
    Private teksTooltipAktif As String = String.Empty

    Private Const LebarKolomUnit As Integer = 224
    Private Const TinggiHeaderKalender As Integer = 44
    Private Const TinggiBarisUnit As Integer = 40

    Private Shared ReadOnly WarnaTersediaIsi As Color = Color.FromArgb(52, 168, 116)
    Private Shared ReadOnly WarnaTersediaBorder As Color = Color.FromArgb(40, 138, 94)
    Private Shared ReadOnly WarnaReservedSolid As Color = Color.FromArgb(184, 115, 51)
    Private Shared ReadOnly WarnaActiveSolid As Color = ModTheme.ColorAccent
    Private Shared ReadOnly WarnaTerlambatSolid As Color = ModTheme.ColorDanger
    Private Shared ReadOnly WarnaMaintIsi As Color = Color.FromArgb(214, 211, 205)
    Private Shared ReadOnly WarnaMaintArsir As Color = Color.FromArgb(120, 113, 108)
    Private Shared ReadOnly WarnaMaintBorder As Color = Color.FromArgb(156, 149, 142)

    Public Sub New()
        MyBase.New()
        InisialisasiKomponen()
    End Sub

    Private Sub InisialisasiKomponen()
        Me.BackColor = ModTheme.ColorBackground
        Me.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
        tipJadwal = New ToolTip() With {
            .AutoPopDelay = 8000,
            .InitialDelay = 250,
            .ReshowDelay = 120
        }

        pnlToolbar = New RoundedPanel() With {
            .Dock = DockStyle.Top,
            .Height = 58,
            .CornerRadius = 12,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .Padding = New Padding(12, 6, 12, 6)
        }

        flpFilterKiri = New FlowLayoutPanel() With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .BackColor = Color.White,
            .Dock = DockStyle.Left,
            .FlowDirection = FlowDirection.LeftToRight,
            .Margin = New Padding(0),
            .Padding = New Padding(0, 6, 0, 0),
            .WrapContents = False
        }

        txtCariUnit = New ModernTextBox() With {
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .CornerRadius = 8,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass,
            .IconColor = ModTheme.ColorTextSecondary,
            .Margin = New Padding(0, 1, 8, 0),
            .PlaceholderText = "Plat, merek, model...",
            .Size = New Size(172, 32)
        }

        cboKategoriUnit = New ModernComboBox() With {
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .CornerRadius = 8,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Margin = New Padding(0, 1, 8, 0),
            .Size = New Size(112, 32)
        }
        cboKategoriUnit.Items.AddRange(New Object() {"Semua Unit", "MPV", "SUV", "City Car", "Motor"})

        cboRentangHari = New ModernComboBox() With {
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .CornerRadius = 8,
            .FocusBorderColor = ModTheme.ColorAccent,
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Margin = New Padding(0, 1, 0, 0),
            .Size = New Size(96, 32)
        }
        cboRentangHari.Items.AddRange(New Object() {"7 Hari", "14 Hari"})

        flpFilterKiri.Controls.Add(txtCariUnit)
        flpFilterKiri.Controls.Add(cboKategoriUnit)
        flpFilterKiri.Controls.Add(cboRentangHari)

        flpTombolAksi = New FlowLayoutPanel() With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .BackColor = Color.White,
            .Dock = DockStyle.Right,
            .FlowDirection = FlowDirection.LeftToRight,
            .Margin = New Padding(0),
            .Padding = New Padding(0, 6, 0, 0),
            .WrapContents = False
        }

        btnGeserMundur = BuatTombolNavigasi(String.Empty, FontAwesome.Sharp.IconChar.ChevronLeft, 38)
        btnHariIni = BuatTombolNavigasi(" Hari Ini", FontAwesome.Sharp.IconChar.CalendarDay, 96)
        btnGeserMaju = BuatTombolNavigasi(String.Empty, FontAwesome.Sharp.IconChar.ChevronRight, 38)
        btnRefreshJadwal = BuatTombolNavigasi(" Refresh", FontAwesome.Sharp.IconChar.ArrowsRotate, 96)

        tipJadwal.SetToolTip(btnGeserMundur, "Geser mundur 7 hari")
        tipJadwal.SetToolTip(btnHariIni, "Kembali ke tanggal hari ini")
        tipJadwal.SetToolTip(btnGeserMaju, "Geser maju 7 hari")

        flpTombolAksi.Controls.Add(btnGeserMundur)
        flpTombolAksi.Controls.Add(btnHariIni)
        flpTombolAksi.Controls.Add(btnGeserMaju)
        flpTombolAksi.Controls.Add(btnRefreshJadwal)

        pnlToolbar.Controls.Add(flpTombolAksi)
        pnlToolbar.Controls.Add(flpFilterKiri)

        pnlSpacer = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 12,
            .BackColor = ModTheme.ColorBackground
        }

        pnlGridContainer = New RoundedPanel() With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorBorder,
            .BorderThickness = 1,
            .Padding = New Padding(16, 10, 16, 14)
        }

        pnlHeaderTimeline = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 38,
            .BackColor = Color.White,
            .Padding = New Padding(0, 0, 0, 6)
        }

        picJudulTimeline = New FontAwesome.Sharp.IconPictureBox() With {
            .BackColor = Color.White,
            .IconChar = FontAwesome.Sharp.IconChar.CalendarDays,
            .IconColor = ModTheme.ColorAccent,
            .IconSize = 18,
            .Location = New Point(0, 5),
            .Size = New Size(18, 18)
        }

        lblJudulTimeline = New Label() With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 10.5F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextPrimary,
            .Location = New Point(24, 4),
            .Text = "Timeline Ketersediaan Armada",
            .UseMnemonic = False
        }

        pnlLegenda = New Panel() With {
            .Dock = DockStyle.Right,
            .Width = 440,
            .BackColor = Color.White
        }
        AddHandler pnlLegenda.Paint, AddressOf GambarLegendaWarna

        pnlHeaderTimeline.Controls.Add(pnlLegenda)
        pnlHeaderTimeline.Controls.Add(lblJudulTimeline)
        pnlHeaderTimeline.Controls.Add(picJudulTimeline)

        pnlKanvasWrapper = New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .Padding = New Padding(1)
        }
        ModTheme.PasangBorderHalus(pnlKanvasWrapper)

        vScrollJadwal = New VScrollBar() With {
            .Dock = DockStyle.Right,
            .Visible = False
        }
        AddHandler vScrollJadwal.ValueChanged, Sub(s As Object, e As EventArgs) pnlKanvas.Invalidate()

        pnlKanvas = New PanelKanvasTimeline() With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White
        }
        AddHandler pnlKanvas.Paint, AddressOf GambarKanvasTimeline
        AddHandler pnlKanvas.Resize, Sub(s As Object, e As EventArgs)
                                         PerbaruiScrollVertikal()
                                         pnlKanvas.Invalidate()
                                     End Sub
        AddHandler pnlKanvas.MouseMove, AddressOf HandleMouseMoveKanvas
        AddHandler pnlKanvas.MouseLeave, Sub(s As Object, e As EventArgs)
                                             teksTooltipAktif = String.Empty
                                             tipJadwal.Hide(pnlKanvas)
                                             pnlKanvas.Cursor = Cursors.Default
                                         End Sub
        AddHandler pnlKanvas.MouseClick, AddressOf HandleMouseClickKanvas
        AddHandler pnlKanvas.MouseWheel, AddressOf HandleMouseWheelKanvas

        pnlKanvasWrapper.Controls.Add(pnlKanvas)
        pnlKanvasWrapper.Controls.Add(vScrollJadwal)

        pnlGridContainer.Controls.Add(pnlKanvasWrapper)
        pnlGridContainer.Controls.Add(pnlHeaderTimeline)

        Me.Controls.Add(pnlGridContainer)
        Me.Controls.Add(pnlSpacer)
        Me.Controls.Add(pnlToolbar)

        AddHandler txtCariUnit.TextChanged, Sub(s As Object, e As EventArgs)
                                                If Not sedangMemuatFilter Then MuatJadwalArmada()
                                            End Sub
        AddHandler cboKategoriUnit.SelectedIndexChanged, Sub(s As Object, e As EventArgs)
                                                             If Not sedangMemuatFilter Then MuatJadwalArmada()
                                                         End Sub
        AddHandler cboRentangHari.SelectedIndexChanged, Sub(s As Object, e As EventArgs)
                                                            If sedangMemuatFilter Then Return
                                                            jumlahHariTampil = If(cboRentangHari.SelectedIndex = 0, 7, 14)
                                                            MuatJadwalArmada()
                                                        End Sub
        AddHandler btnGeserMundur.Click, Sub(s As Object, e As EventArgs)
                                             tanggalMulaiTampil = tanggalMulaiTampil.AddDays(-7)
                                             MuatJadwalArmada()
                                         End Sub
        AddHandler btnHariIni.Click, Sub(s As Object, e As EventArgs)
                                         tanggalMulaiTampil = DateTime.Today
                                         MuatJadwalArmada()
                                     End Sub
        AddHandler btnGeserMaju.Click, Sub(s As Object, e As EventArgs)
                                           tanggalMulaiTampil = tanggalMulaiTampil.AddDays(7)
                                           MuatJadwalArmada()
                                       End Sub
        AddHandler btnRefreshJadwal.Click, Sub(s As Object, e As EventArgs) MuatJadwalArmada()

        AddHandler Me.Load, AddressOf UcFleetSchedule_Load
    End Sub

    Private Function BuatTombolNavigasi(teks As String, ikon As FontAwesome.Sharp.IconChar, lebar As Integer) As RoundedButton
        Dim btn As New RoundedButton() With {
            .AutoSize = False,
            .BackColor = Color.White,
            .BorderColor = ModTheme.ColorInputBorder,
            .BorderThickness = 1,
            .CornerRadius = 8,
            .Cursor = Cursors.Hand,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = ModTheme.ColorTextPrimary,
            .IconChar = ikon,
            .IconColor = ModTheme.ColorTextPrimary,
            .IconSize = 14,
            .Margin = New Padding(4, 0, 0, 0),
            .Size = New Size(lebar, 34),
            .Text = teks,
            .UseVisualStyleBackColor = False
        }
        If String.IsNullOrEmpty(teks) Then
            btn.ImageAlign = ContentAlignment.MiddleCenter
            btn.TextAlign = ContentAlignment.MiddleCenter
            btn.Padding = New Padding(0)
        Else
            btn.ImageAlign = ContentAlignment.MiddleLeft
            btn.TextAlign = ContentAlignment.MiddleCenter
            btn.TextImageRelation = TextImageRelation.ImageBeforeText
            btn.Padding = New Padding(8, 0, 4, 0)
        End If
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        Return btn
    End Function

    Private Sub UcFleetSchedule_Load(sender As Object, e As EventArgs)
        ModTheme.PasangToolbarResponsif(pnlToolbar, flpFilterKiri, flpTombolAksi)

        sedangMemuatFilter = True
        cboKategoriUnit.SelectedIndex = 0
        cboRentangHari.SelectedIndex = 1
        jumlahHariTampil = 14
        tanggalMulaiTampil = DateTime.Today
        sedangMemuatFilter = False

        MuatJadwalArmada()
    End Sub

    Public Sub MuatJadwalArmada()
        Try
            daftarArmada.Clear()
            daftarJadwal.Clear()

            Dim kataKunci As String = txtCariUnit.Text.Trim()
            Dim katFilter As String = If(cboKategoriUnit.SelectedIndex > 0, Convert.ToString(cboKategoriUnit.SelectedItem), String.Empty)

            Dim dtArmada As DataTable = SupabaseApi.CallRpcDataTable("rpc_jadwal_armada_unit", New Dictionary(Of String, Object) From {
                {"p_cari", kataKunci},
                {"p_kategori", katFilter}
            })
            For Each row As DataRow In dtArmada.Rows
                daftarArmada.Add(New ArmadaBaris() With {
                    .VehicleId = ModHelper.ToSafeInteger(row("vehicle_id")),
                    .PlateNumber = Convert.ToString(row("plate_number")),
                    .UnitName = Convert.ToString(row("unit_name")),
                    .Category = Convert.ToString(row("category")),
                    .Status = Convert.ToString(row("status"))
                })
            Next

            Dim tanggalAkhirTampil As DateTime = tanggalMulaiTampil.AddDays(jumlahHariTampil - 1)
            lblJudulTimeline.Text = $"Timeline Armada ({tanggalMulaiTampil:dd MMM} - {tanggalAkhirTampil:dd MMM yyyy})"

            Dim dtJadwal As DataTable = SupabaseApi.CallRpcDataTable("rpc_jadwal_armada_blok", New Dictionary(Of String, Object) From {
                {"p_tgl_awal", tanggalMulaiTampil.Date.ToString("yyyy-MM-dd")},
                {"p_tgl_akhir", tanggalAkhirTampil.Date.ToString("yyyy-MM-dd")}
            })

            For Each row As DataRow In dtJadwal.Rows
                Dim statusSewa As String = Convert.ToString(row("status"))
                Dim tglSelesai As DateTime = ModHelper.ToSafeDateTime(row("end_date")).Date
                Dim terlambat As Boolean = String.Equals(statusSewa, "Active", StringComparison.OrdinalIgnoreCase) AndAlso tglSelesai < DateTime.Today

                daftarJadwal.Add(New BlokJadwal() With {
                    .RentalId = ModHelper.ToSafeInteger(row("rental_id")),
                    .VehicleId = ModHelper.ToSafeInteger(row("vehicle_id")),
                    .RentalCode = Convert.ToString(row("rental_code")),
                    .CustomerName = Convert.ToString(row("customer_name")),
                    .VehicleLabel = Convert.ToString(row("vehicle_label")),
                    .StartDate = ModHelper.ToSafeDateTime(row("start_date")).Date,
                    .EndDate = tglSelesai,
                    .RemainingBalance = ModHelper.ToSafeDecimal(row("remaining_balance")),
                    .Status = statusSewa,
                    .IsLate = terlambat
                })
            Next

            PerbaruiScrollVertikal()
            pnlKanvas.Invalidate()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat timeline jadwal armada:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PerbaruiScrollVertikal()
        If pnlKanvas Is Nothing OrElse vScrollJadwal Is Nothing Then Return
        Dim tinggiKonten As Integer = daftarArmada.Count * TinggiBarisUnit
        Dim tinggiTersedia As Integer = Math.Max(0, pnlKanvas.ClientSize.Height - TinggiHeaderKalender)

        If tinggiKonten > tinggiTersedia AndAlso tinggiTersedia > 0 Then
            vScrollJadwal.Visible = True
            vScrollJadwal.Minimum = 0
            vScrollJadwal.Maximum = tinggiKonten
            vScrollJadwal.LargeChange = Math.Max(1, tinggiTersedia)
            vScrollJadwal.SmallChange = TinggiBarisUnit
            Dim maxVal As Integer = Math.Max(0, tinggiKonten - tinggiTersedia)
            If vScrollJadwal.Value > maxVal Then
                vScrollJadwal.Value = maxVal
            End If
        Else
            vScrollJadwal.Visible = False
            vScrollJadwal.Value = 0
        End If
    End Sub

    Private Sub GambarLegendaWarna(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim daftarItem As (Label As String, Isi As Color, Garis As Color, PakaiArsir As Boolean)() = {
            ("Tersedia", WarnaTersediaIsi, WarnaTersediaBorder, False),
            ("Active", WarnaActiveSolid, WarnaActiveSolid, False),
            ("Terlambat", WarnaTerlambatSolid, WarnaTerlambatSolid, False),
            ("Reserved", WarnaReservedSolid, WarnaReservedSolid, False),
            ("Maintenance", WarnaMaintIsi, WarnaMaintBorder, True)
        }

        Using fnt As New Font("Segoe UI", 8.0F, FontStyle.Bold),
              kuasTeks As New SolidBrush(ModTheme.ColorTextSecondary)
            Dim posX As Single = CSng(pnlLegenda.Width)
            For i As Integer = daftarItem.Length - 1 To 0 Step -1
                Dim item = daftarItem(i)
                Dim szText As SizeF = g.MeasureString(item.Label, fnt)
                posX -= (szText.Width + 10.0F)
                g.DrawString(item.Label, fnt, kuasTeks, posX, 7.0F)
                posX -= 16.0F

                Dim rectKotak As New RectangleF(posX, 9.0F, 12.0F, 12.0F)
                Using pathK As GraphicsPath = ModTheme.BuatPathMembulat(rectKotak, 3.0F),
                      kuasIsi As New SolidBrush(item.Isi),
                      penGaris As New Pen(item.Garis, 1.0F)
                    g.FillPath(kuasIsi, pathK)
                    If item.PakaiArsir Then
                        Using kuasArsir As New HatchBrush(HatchStyle.ForwardDiagonal, WarnaMaintArsir, Color.Transparent)
                            g.FillPath(kuasArsir, pathK)
                        End Using
                    End If
                    g.DrawPath(penGaris, pathK)
                End Using
                posX -= 8.0F
            Next
        End Using
    End Sub

    Private Sub GambarKanvasTimeline(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        daftarHitBlok.Clear()
        daftarHitKosong.Clear()
        daftarHitMaint.Clear()

        Dim lebarTotal As Integer = pnlKanvas.ClientSize.Width
        Dim tinggiTotal As Integer = pnlKanvas.ClientSize.Height
        If lebarTotal <= LebarKolomUnit + 60 OrElse tinggiTotal <= TinggiHeaderKalender + 20 Then Return

        Dim lebarAreaHari As Single = CSng(lebarTotal - LebarKolomUnit)
        Dim lebarPerHari As Single = lebarAreaHari / CSng(Math.Max(1, jumlahHariTampil))
        Dim scrollOffset As Integer = If(vScrollJadwal.Visible, (vScrollJadwal.Value \ TinggiBarisUnit) * TinggiBarisUnit, 0)

        Using fontHeader As New Font("Segoe UI", 8.5F, FontStyle.Bold),
              fontSubHeader As New Font("Segoe UI", 7.75F, FontStyle.Regular),
              fontPlat As New Font("Segoe UI", 8.75F, FontStyle.Bold),
              fontUnit As New Font("Segoe UI", 7.75F, FontStyle.Regular),
              kuasHeader As New SolidBrush(ModTheme.ColorTableHeader),
              kuasHariIniHeader As New SolidBrush(ModTheme.ColorAccent),
              kuasHariIniKolom As New SolidBrush(Color.FromArgb(253, 245, 240)),
              kuasAltBaris As New SolidBrush(ModTheme.ColorSurfaceAlt),
              kuasTeksUtama As New SolidBrush(ModTheme.ColorTextPrimary),
              kuasTeksSekunder As New SolidBrush(ModTheme.ColorTextSecondary),
              kuasTeksPutih As New SolidBrush(Color.White),
              kuasTeksHariHeader As New SolidBrush(Color.FromArgb(203, 194, 185)),
              kuasTersedia As New SolidBrush(WarnaTersediaIsi),
              penTersedia As New Pen(WarnaTersediaBorder, 1.0F),
              kuasMaint As New SolidBrush(WarnaMaintIsi),
              kuasMaintArsir As New HatchBrush(HatchStyle.ForwardDiagonal, WarnaMaintArsir, Color.Transparent),
              penMaint As New Pen(WarnaMaintBorder, 1.0F),
              kuasActive As New SolidBrush(WarnaActiveSolid),
              kuasTerlambat As New SolidBrush(WarnaTerlambatSolid),
              kuasReserved As New SolidBrush(WarnaReservedSolid),
              penGaris As New Pen(ModTheme.ColorBorder, 1.0F),
              penGarisHeader As New Pen(ModTheme.ColorSidebarBorder, 1.0F),
              fmtTengah As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              fmtKiri As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}

            Dim clipAwal As Region = g.Clip.Clone()
            g.SetClip(New Rectangle(0, TinggiHeaderKalender, lebarTotal, Math.Max(1, tinggiTotal - TinggiHeaderKalender)))

            If daftarArmada.Count = 0 Then
                Using fontKosong As New Font("Segoe UI", 9.5F, FontStyle.Bold),
                      kuasKosong As New SolidBrush(ModTheme.ColorSidebarMuted)
                    g.DrawString("Tidak ada unit kendaraan yang sesuai filter.", fontKosong, kuasKosong, New RectangleF(0, TinggiHeaderKalender, lebarTotal, tinggiTotal - TinggiHeaderKalender), fmtTengah)
                End Using
            Else
                For idx As Integer = 0 To daftarArmada.Count - 1
                    Dim yBaris As Single = CSng(TinggiHeaderKalender + (idx * TinggiBarisUnit) - scrollOffset)
                    If yBaris + TinggiBarisUnit < TinggiHeaderKalender OrElse yBaris > tinggiTotal Then Continue For

                    Dim armada As ArmadaBaris = daftarArmada(idx)
                    Dim adalahMaint As Boolean = String.Equals(armada.Status, "Maintenance", StringComparison.OrdinalIgnoreCase)

                    If idx Mod 2 = 1 Then
                        g.FillRectangle(kuasAltBaris, 0.0F, yBaris, CSng(lebarTotal), CSng(TinggiBarisUnit))
                    End If

                    ' Info unit di kolom kiri
                    g.DrawString(armada.PlateNumber, fontPlat, kuasTeksUtama, New RectangleF(12.0F, yBaris + 3.0F, CSng(LebarKolomUnit - 20), 17.0F), fmtKiri)
                    g.DrawString($"{armada.UnitName} ({armada.Category})", fontUnit, kuasTeksSekunder, New RectangleF(12.0F, yBaris + 20.0F, CSng(LebarKolomUnit - 20), 16.0F), fmtKiri)

                    ' Sel per tanggal berupa blok warna bersih tanpa teks nama
                    For h As Integer = 0 To jumlahHariTampil - 1
                        Dim tglSel As DateTime = tanggalMulaiTampil.AddDays(h).Date
                        Dim xSel As Single = CSng(LebarKolomUnit) + (CSng(h) * lebarPerHari)
                        Dim rectSel As New RectangleF(xSel, yBaris, lebarPerHari, CSng(TinggiBarisUnit))

                        If tglSel = DateTime.Today Then
                            g.FillRectangle(kuasHariIniKolom, rectSel)
                        End If
                        g.DrawLine(penGaris, xSel, yBaris, xSel, yBaris + TinggiBarisUnit)

                        Dim rectKotak As New RectangleF(xSel + 4.0F, yBaris + 6.0F, Math.Max(12.0F, lebarPerHari - 8.0F), CSng(TinggiBarisUnit - 12))

                        Dim jadwalSel As BlokJadwal = Nothing
                        For Each j As BlokJadwal In daftarJadwal
                            If j.VehicleId = armada.VehicleId AndAlso tglSel >= j.StartDate AndAlso tglSel <= j.EndDate Then
                                jadwalSel = j
                                If j.IsLate OrElse String.Equals(j.Status, "Active", StringComparison.OrdinalIgnoreCase) Then
                                    Exit For
                                End If
                            End If
                        Next

                        Using pathKotak As GraphicsPath = ModTheme.BuatPathMembulat(rectKotak, 6.0F)
                            If jadwalSel IsNot Nothing Then
                                If jadwalSel.IsLate Then
                                    g.FillPath(kuasTerlambat, pathKotak)
                                ElseIf String.Equals(jadwalSel.Status, "Reserved", StringComparison.OrdinalIgnoreCase) Then
                                    g.FillPath(kuasReserved, pathKotak)
                                Else
                                    g.FillPath(kuasActive, pathKotak)
                                End If
                                daftarHitBlok.Add(New HitBlokJadwal() With {
                                    .RectArea = rectKotak,
                                    .DataJadwal = jadwalSel
                                })
                            ElseIf adalahMaint Then
                                g.FillPath(kuasMaint, pathKotak)
                                g.FillPath(kuasMaintArsir, pathKotak)
                                g.DrawPath(penMaint, pathKotak)
                                daftarHitMaint.Add(New HitSelMaintenance() With {
                                    .RectArea = rectKotak,
                                    .Armada = armada
                                })
                            Else
                                g.FillPath(kuasTersedia, pathKotak)
                                g.DrawPath(penTersedia, pathKotak)
                                daftarHitKosong.Add(New HitSelKosong() With {
                                    .RectArea = rectKotak,
                                    .Armada = armada,
                                    .Tanggal = tglSel
                                })
                            End If
                        End Using
                    Next

                    g.DrawLine(penGaris, 0.0F, yBaris + TinggiBarisUnit, CSng(lebarTotal), yBaris + TinggiBarisUnit)
                Next
            End If

            g.Clip = clipAwal
            clipAwal.Dispose()

            ' Header Sticky Paling Atas (Deep Espresso Gelap + Teks Putih)
            g.FillRectangle(kuasHeader, 0.0F, 0.0F, CSng(lebarTotal), CSng(TinggiHeaderKalender))
            g.DrawString("Armada / Unit", fontHeader, kuasTeksPutih, New RectangleF(12.0F, 0.0F, CSng(LebarKolomUnit - 16), CSng(TinggiHeaderKalender)), fmtKiri)

            For h As Integer = 0 To jumlahHariTampil - 1
                Dim tglKolom As DateTime = tanggalMulaiTampil.AddDays(h).Date
                Dim xKolom As Single = CSng(LebarKolomUnit) + (CSng(h) * lebarPerHari)
                Dim rectHeaderKolom As New RectangleF(xKolom, 0.0F, lebarPerHari, CSng(TinggiHeaderKalender))

                Dim adalahHariIni As Boolean = (tglKolom = DateTime.Today)
                If adalahHariIni Then
                    g.FillRectangle(kuasHariIniHeader, rectHeaderKolom)
                End If

                Dim namaHari As String = tglKolom.ToString("ddd", ModHelper.BudayaId)
                Dim tglSingkat As String = tglKolom.ToString("dd/MM", ModHelper.BudayaId)
                Dim warnaHari As Brush = If(adalahHariIni, kuasTeksPutih, kuasTeksHariHeader)

                g.DrawString(namaHari, fontSubHeader, warnaHari, New RectangleF(xKolom, 5.0F, lebarPerHari, 15.0F), fmtTengah)
                g.DrawString(tglSingkat, fontHeader, kuasTeksPutih, New RectangleF(xKolom, 20.0F, lebarPerHari, 19.0F), fmtTengah)
                g.DrawLine(penGarisHeader, xKolom, 0.0F, xKolom, CSng(TinggiHeaderKalender))
            Next

            g.DrawLine(penGaris, CSng(LebarKolomUnit), CSng(TinggiHeaderKalender), CSng(LebarKolomUnit), CSng(tinggiTotal))
            g.DrawLine(penGarisHeader, CSng(LebarKolomUnit), 0.0F, CSng(LebarKolomUnit), CSng(TinggiHeaderKalender))
            g.DrawLine(penGaris, 0.0F, CSng(TinggiHeaderKalender), CSng(lebarTotal), CSng(TinggiHeaderKalender))
        End Using
    End Sub

    Private Sub HandleMouseMoveKanvas(sender As Object, e As MouseEventArgs)
        Dim pt As New PointF(CSng(e.X), CSng(e.Y))

        For i As Integer = daftarHitBlok.Count - 1 To 0 Step -1
            Dim hit As HitBlokJadwal = daftarHitBlok(i)
            If hit.RectArea.Contains(pt) Then
                Dim j As BlokJadwal = hit.DataJadwal
                Dim statusInfo As String = If(j.IsLate, "Active (Terlambat)", j.Status)
                Dim infoBaru As String = $"{j.RentalCode} | {j.CustomerName}{Environment.NewLine}" &
                                         $"Periode: {j.StartDate:dd/MM/yyyy} s.d. {j.EndDate:dd/MM/yyyy}{Environment.NewLine}" &
                                         $"Status: {statusInfo}  |  Sisa Tagihan: {ModHelper.FormatRupiah(j.RemainingBalance)}{Environment.NewLine}" &
                                         "(Klik untuk lihat informasi & aksi transaksi)"
                If teksTooltipAktif <> infoBaru Then
                    teksTooltipAktif = infoBaru
                    tipJadwal.SetToolTip(pnlKanvas, infoBaru)
                End If
                pnlKanvas.Cursor = Cursors.Hand
                Return
            End If
        Next

        For i As Integer = daftarHitMaint.Count - 1 To 0 Step -1
            Dim hitM As HitSelMaintenance = daftarHitMaint(i)
            If hitM.RectArea.Contains(pt) Then
                Dim infoBaru As String = $"{hitM.Armada.PlateNumber} - {hitM.Armada.UnitName}{Environment.NewLine}" &
                                         "Status: Maintenance (Sedang dalam perawatan)" & Environment.NewLine &
                                         "(Klik untuk lihat info perawatan)"
                If teksTooltipAktif <> infoBaru Then
                    teksTooltipAktif = infoBaru
                    tipJadwal.SetToolTip(pnlKanvas, infoBaru)
                End If
                pnlKanvas.Cursor = Cursors.Hand
                Return
            End If
        Next

        For i As Integer = daftarHitKosong.Count - 1 To 0 Step -1
            Dim hitSel As HitSelKosong = daftarHitKosong(i)
            If hitSel.RectArea.Contains(pt) Then
                Dim tglLewat As Boolean = (hitSel.Tanggal < DateTime.Today)
                Dim infoBaru As String
                If tglLewat Then
                    infoBaru = $"{hitSel.Armada.PlateNumber} - {hitSel.Armada.UnitName}{Environment.NewLine}" &
                               $"Tanggal: {hitSel.Tanggal:dd/MM/yyyy} (Sudah Lewat)" & Environment.NewLine &
                               "Tidak dapat membuat sewa baru pada tanggal yang telah berlalu."
                Else
                    infoBaru = $"{hitSel.Armada.PlateNumber} - {hitSel.Armada.UnitName}{Environment.NewLine}" &
                               $"Tanggal: {hitSel.Tanggal:dd/MM/yyyy} (Tersedia)" & Environment.NewLine &
                               "(Klik untuk buat Sewa / Booking Baru)"
                End If
                If teksTooltipAktif <> infoBaru Then
                    teksTooltipAktif = infoBaru
                    tipJadwal.SetToolTip(pnlKanvas, infoBaru)
                End If
                pnlKanvas.Cursor = If(tglLewat, Cursors.Default, Cursors.Hand)
                Return
            End If
        Next

        If Not String.IsNullOrEmpty(teksTooltipAktif) Then
            teksTooltipAktif = String.Empty
            tipJadwal.SetToolTip(pnlKanvas, String.Empty)
        End If
        pnlKanvas.Cursor = Cursors.Default
    End Sub

    Private Sub HandleMouseClickKanvas(sender As Object, e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then Return
        Dim pt As New PointF(CSng(e.X), CSng(e.Y))

        For i As Integer = daftarHitBlok.Count - 1 To 0 Step -1
            Dim hit As HitBlokJadwal = daftarHitBlok(i)
            If hit.RectArea.Contains(pt) Then
                Using dlg As New FrmScheduleDetailDialog(hit.DataJadwal.RentalId)
                    If dlg.ShowDialog(Me) = DialogResult.OK Then
                        MuatJadwalArmada()
                    End If
                End Using
                Return
            End If
        Next

        For i As Integer = daftarHitMaint.Count - 1 To 0 Step -1
            Dim hitM As HitSelMaintenance = daftarHitMaint(i)
            If hitM.RectArea.Contains(pt) Then
                TampilkanInfoMaintenance(hitM.Armada)
                Return
            End If
        Next

        For i As Integer = daftarHitKosong.Count - 1 To 0 Step -1
            Dim hitSel As HitSelKosong = daftarHitKosong(i)
            If hitSel.RectArea.Contains(pt) Then
                If hitSel.Tanggal < DateTime.Today Then
                    MessageBox.Show("Tanggal yang dipilih sudah berlalu. Pilih tanggal hari ini atau mendatang untuk membuat sewa baru.", "Tanggal Sudah Lewat", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
                Using dlg As New FrmRentalDialog(hitSel.Armada.VehicleId, hitSel.Tanggal)
                    If dlg.ShowDialog(Me) = DialogResult.OK Then
                        MuatJadwalArmada()
                    End If
                End Using
                Return
            End If
        Next
    End Sub

    Private Sub TampilkanInfoMaintenance(armada As ArmadaBaris)
        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_info_maintenance_unit", New Dictionary(Of String, Object) From {
                {"p_vehicle_id", armada.VehicleId}
            })

            Dim pesan As String
            If dt.Rows.Count > 0 Then
                Dim row As DataRow = dt.Rows(0)
                Dim tglServis As DateTime = ModHelper.ToSafeDateTime(row("expense_date"))
                Dim catatan As String = Convert.ToString(row("notes")).Trim()
                pesan = $"Unit: {armada.PlateNumber} - {armada.UnitName}" & Environment.NewLine &
                        "Status: Maintenance (Sedang dalam perawatan)" & Environment.NewLine &
                        $"Keterangan Servis: {row("title")}" & Environment.NewLine &
                        $"Bengkel: {row("bengkel")}  |  Tanggal Masuk: {tglServis:dd/MM/yyyy}" &
                        If(String.IsNullOrEmpty(catatan), "", Environment.NewLine & $"Catatan: {catatan}")
            Else
                pesan = $"Unit: {armada.PlateNumber} - {armada.UnitName}" & Environment.NewLine &
                        "Status unit saat ini sedang Maintenance sehingga belum dapat disewakan." & Environment.NewLine &
                        "Ubah status lewat menu Operasional (Selesai Servis) atau edit status unit di menu Kendaraan."
            End If

            MessageBox.Show(pesan, "Informasi Perawatan Unit", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal memuat informasi perawatan unit:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub HandleMouseWheelKanvas(sender As Object, e As MouseEventArgs)
        If Not vScrollJadwal.Visible Then Return
        Dim delta As Integer = If(e.Delta > 0, -TinggiBarisUnit, TinggiBarisUnit)
        Dim maxNilai As Integer = Math.Max(0, vScrollJadwal.Maximum - vScrollJadwal.LargeChange + 1)
        Dim nilaiBaru As Integer = Math.Max(0, Math.Min(maxNilai, vScrollJadwal.Value + delta))
        vScrollJadwal.Value = nilaiBaru
    End Sub
End Class
