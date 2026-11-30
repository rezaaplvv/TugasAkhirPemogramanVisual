Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Module ModTheme
    ' Palet Warna Warm Espresso + Burnt Terracotta
    Public ReadOnly ColorSidebar As Color = Color.FromArgb(33, 24, 18)           ' #211812 Deep Espresso (Sidebar, Card Gelap, Header Dialog)
    Public ReadOnly ColorSidebarText As Color = Color.FromArgb(228, 219, 210)    ' #E4DBD2 Teks Sidebar
    Public ReadOnly ColorSidebarActive As Color = Color.FromArgb(48, 32, 22)     ' #302016 Profil User, Hover Menu & Kotak Info Gelap
    Public ReadOnly ColorSidebarBorder As Color = Color.FromArgb(61, 46, 36)     ' #3D2E24 Garis Pemisah & Border Gelap
    Public ReadOnly ColorSidebarMuted As Color = Color.FromArgb(163, 150, 139)   ' #A3968B Teks Redup Gelap / Disabled
    Public ReadOnly ColorAccent As Color = Color.FromArgb(201, 75, 39)           ' #C94B27 Burnt Terracotta (Tombol Utama & Menu Aktif)
    Public ReadOnly ColorAccentHover As Color = Color.FromArgb(168, 58, 29)      ' #A83A1D Hover Tombol Utama
    Public ReadOnly ColorAccentLight As Color = Color.FromArgb(240, 120, 69)     ' #F07845 Indikator Menu Aktif & Aksen Terang
    Public ReadOnly ColorAccentSoft As Color = Color.FromArgb(252, 233, 220)     ' #FCE9DC Highlight Hangat
    Public ReadOnly ColorGold As Color = Color.FromArgb(217, 154, 69)            ' #D99A45 Warm Gold (Role, Logo, Aksen Preview)
    Public ReadOnly ColorBackground As Color = Color.FromArgb(238, 241, 245)     ' #EEF1F5 Crisp Neutral Light (Latar Belakang Utama)
    Public ReadOnly ColorCard As Color = Color.FromArgb(255, 255, 255)           ' #FFFFFF Kartu & Tabel
    Public ReadOnly ColorTableHeader As Color = Color.FromArgb(33, 24, 18)       ' #211812 Deep Espresso Header Tabel
    Public ReadOnly ColorSurfaceAlt As Color = Color.FromArgb(248, 250, 252)     ' #F8FAFC Baris Selang-seling Grid
    Public ReadOnly ColorGridSelection As Color = Color.FromArgb(252, 236, 226)  ' #FCECE2 Highlight Baris Terpilih
    Public ReadOnly ColorBorder As Color = Color.FromArgb(216, 222, 230)         ' #D8DEE6 Border Kartu, Tabel & Input
    Public ReadOnly ColorInputBorder As Color = Color.FromArgb(216, 222, 230)    ' #D8DEE6 Border Input & Tombol Outline
    Public ReadOnly ColorTextPrimary As Color = Color.FromArgb(33, 24, 18)       ' #211812 Teks Utama Espresso
    Public ReadOnly ColorTextSecondary As Color = Color.FromArgb(110, 98, 89)    ' #6E6259 Teks Sekunder Hangat
    Public ReadOnly ColorNeutralHover As Color = Color.FromArgb(90, 79, 71)      ' #5A4F47 Hover Tombol Netral Gelap
    Public ReadOnly ColorDanger As Color = Color.FromArgb(220, 38, 38)           ' #DC2626 Bahaya/Status Merah
    Public ReadOnly ColorDangerSoft As Color = Color.FromArgb(254, 242, 242)     ' #FEF2F2 Hover Soft-Danger
    Public ReadOnly ColorDangerHoverSoft As Color = Color.FromArgb(254, 226, 226) ' #FEE2E2 Latar Pil Merah Lembut
    Public ReadOnly ColorDangerBorder As Color = Color.FromArgb(232, 194, 194)   ' #E8C2C2 Border Tombol Hapus Outline
    Public ReadOnly ColorDangerDark As Color = Color.FromArgb(153, 27, 27)       ' #991B1B Teks & Ikon Hapus
    Public ReadOnly ColorWarning As Color = Color.FromArgb(217, 119, 6)          ' #D97706 Peringatan/Reserved
    Public ReadOnly ColorSuccess As Color = Color.FromArgb(22, 163, 74)          ' #16A34A Sukses/Available
    Public ReadOnly ColorSuccessDark As Color = Color.FromArgb(22, 101, 52)      ' #166534 Hijau Kalem Teks Status

    ' Font Bersama untuk DataGridView, Pill Badge & Navigasi (Mencegah GDI+ Font Handle Leak)
    Public ReadOnly FontGridBold As New Font("Segoe UI", 9.5F, FontStyle.Bold)
    Public ReadOnly FontGridRegular As New Font("Segoe UI", 9.5F, FontStyle.Regular)
    Public ReadOnly FontPillBadge As New Font("Segoe UI", 8.25F, FontStyle.Bold)
    Public ReadOnly FontSidebarRegular As New Font("Segoe UI", 10.0F, FontStyle.Regular)
    Public ReadOnly FontSidebarBold As New Font("Segoe UI", 10.0F, FontStyle.Bold)

    Public Function BuatPathMembulat(rect As RectangleF, radius As Single) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim r As Single = Math.Max(0.0F, radius)
        Dim diameter As Single = Math.Min(r * 2.0F, Math.Min(rect.Width, rect.Height))

        If diameter <= 1.0F Then
            path.AddRectangle(rect)
            Return path
        End If

        path.AddArc(rect.X, rect.Y, diameter, diameter, 180.0F, 90.0F)
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270.0F, 90.0F)
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0.0F, 90.0F)
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90.0F, 90.0F)
        path.CloseFigure()
        Return path
    End Function

    Public Function BuatPathAtasMembulat(rect As RectangleF, radius As Single) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim r As Single = Math.Max(0.0F, radius)
        Dim diameter As Single = Math.Min(r * 2.0F, Math.Min(rect.Width, rect.Height))

        If diameter <= 1.0F Then
            path.AddRectangle(rect)
            Return path
        End If

        path.AddArc(rect.X, rect.Y, diameter, diameter, 180.0F, 90.0F)
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270.0F, 90.0F)
        path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom)
        path.CloseFigure()
        Return path
    End Function

    Public Sub GambarPilStatusGrid(dgv As DataGridView, e As DataGridViewCellPaintingEventArgs)
        If dgv Is Nothing OrElse e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim teksStatus As String = Convert.ToString(e.FormattedValue)
        If String.IsNullOrWhiteSpace(teksStatus) Then
            teksStatus = Convert.ToString(e.Value)
        End If
        If String.IsNullOrWhiteSpace(teksStatus) Then Return

        e.Paint(e.ClipBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border Or DataGridViewPaintParts.SelectionBackground)

        Dim warnaLatar As Color = ColorBackground
        Dim warnaBorder As Color = ColorInputBorder
        Dim warnaTeks As Color = ColorTextPrimary

        Select Case teksStatus.Trim().ToLowerInvariant()
            Case "available", "completed", "aktif", "selesai", "pelunasan"
                warnaLatar = Color.FromArgb(236, 245, 239)
                warnaBorder = Color.FromArgb(198, 223, 206)
                warnaTeks = ColorSuccessDark
            Case "active", "rented", "on duty"
                warnaLatar = ColorAccentSoft
                warnaBorder = Color.FromArgb(239, 198, 172)
                warnaTeks = ColorAccentHover
            Case "reserved", "dalam proses", "dp", "loyal"
                warnaLatar = Color.FromArgb(251, 243, 224)
                warnaBorder = Color.FromArgb(234, 212, 155)
                warnaTeks = Color.FromArgb(154, 103, 21)
            Case "maintenance", "cancelled", "nonaktif", "inactive", "active (terlambat)", "denda & tambahan"
                warnaLatar = Color.FromArgb(250, 238, 238)
                warnaBorder = ColorDangerBorder
                warnaTeks = ColorDangerDark
            Case "lepas kunci", "baru"
                warnaLatar = ColorBackground
                warnaBorder = ColorBorder
                warnaTeks = ColorTextSecondary
        End Select

        Dim g As Graphics = e.Graphics
        Dim modeLama As SmoothingMode = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim ukuranTeks As SizeF = g.MeasureString(teksStatus, FontPillBadge)
        Dim lebarPil As Single = Math.Min(CSng(e.CellBounds.Width - 10), Math.Max(68.0F, ukuranTeks.Width + 18.0F))
        Dim tinggiPil As Single = Math.Min(CSng(e.CellBounds.Height - 10), 24.0F)
        Dim xPil As Single = CSng(e.CellBounds.X) + (CSng(e.CellBounds.Width) - lebarPil) / 2.0F
        Dim yPil As Single = CSng(e.CellBounds.Y) + (CSng(e.CellBounds.Height) - tinggiPil) / 2.0F
        Dim rectPil As New RectangleF(xPil, yPil, lebarPil, tinggiPil)

        Using pathPil As GraphicsPath = BuatPathMembulat(rectPil, tinggiPil / 2.0F),
              kuasPil As New SolidBrush(warnaLatar),
              penaPil As New Pen(warnaBorder, 1.0F),
              kuasTeks As New SolidBrush(warnaTeks),
              formatTengah As New StringFormat() With {
                  .Alignment = StringAlignment.Center,
                  .LineAlignment = StringAlignment.Center,
                  .Trimming = StringTrimming.EllipsisCharacter,
                  .FormatFlags = StringFormatFlags.NoWrap
              }
            g.FillPath(kuasPil, pathPil)
            g.DrawPath(penaPil, pathPil)
            g.DrawString(teksStatus, FontPillBadge, kuasTeks, rectPil, formatTengah)
        End Using

        g.SmoothingMode = modeLama
        e.Handled = True
    End Sub

    Public Sub PasangBorderHalus(pnl As Panel)
        If pnl Is Nothing OrElse TypeOf pnl Is RoundedPanel Then Return
        pnl.BorderStyle = BorderStyle.None
        RemoveHandler pnl.Paint, AddressOf GambarBorderPanelHalus
        AddHandler pnl.Paint, AddressOf GambarBorderPanelHalus
        RemoveHandler pnl.Resize, AddressOf InvalidatePanelSaatResize
        AddHandler pnl.Resize, AddressOf InvalidatePanelSaatResize
        pnl.Invalidate()
    End Sub

    Private Sub GambarBorderPanelHalus(sender As Object, e As PaintEventArgs)
        Dim pnl As Panel = TryCast(sender, Panel)
        If pnl Is Nothing Then Return
        ControlPaint.DrawBorder(e.Graphics, pnl.ClientRectangle, ColorBorder, ButtonBorderStyle.Solid)
    End Sub

    Private Sub InvalidatePanelSaatResize(sender As Object, e As EventArgs)
        Dim pnl As Panel = TryCast(sender, Panel)
        If pnl IsNot Nothing Then
            pnl.Invalidate()
        End If
    End Sub

    Public Sub AturRataKananKolom(dgv As DataGridView, namaKolom As String)
        If dgv Is Nothing OrElse Not dgv.Columns.Contains(namaKolom) Then Return
        Dim col As DataGridViewColumn = dgv.Columns(namaKolom)
        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        col.DefaultCellStyle.Padding = New Padding(6, 0, 12, 0)
        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    Public Sub AturRataTengahKolom(dgv As DataGridView, namaKolom As String)
        If dgv Is Nothing OrElse Not dgv.Columns.Contains(namaKolom) Then Return
        Dim col As DataGridViewColumn = dgv.Columns(namaKolom)
        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
    End Sub

    Public Sub AturRataKiriKolom(dgv As DataGridView, namaKolom As String)
        If dgv Is Nothing OrElse Not dgv.Columns.Contains(namaKolom) Then Return
        Dim col As DataGridViewColumn = dgv.Columns(namaKolom)
        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
    End Sub

    Public Sub StyleDataGridView(dgv As DataGridView)
        If dgv Is Nothing Then Return

        dgv.BackgroundColor = ColorCard
        dgv.BorderStyle = BorderStyle.None
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgv.GridColor = Color.FromArgb(229, 233, 240)
        dgv.EnableHeadersVisualStyles = False

        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgv.ColumnHeadersHeight = 40
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorTableHeader
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = FontGridBold
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTableHeader
        dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Padding = New Padding(6, 0, 6, 0)

        dgv.DefaultCellStyle.BackColor = ColorCard
        dgv.DefaultCellStyle.ForeColor = ColorTextPrimary
        dgv.DefaultCellStyle.Font = FontGridRegular
        dgv.DefaultCellStyle.SelectionBackColor = ColorGridSelection
        dgv.DefaultCellStyle.SelectionForeColor = ColorTextPrimary
        dgv.DefaultCellStyle.Padding = New Padding(6, 0, 6, 0)

        dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorSurfaceAlt

        dgv.RowTemplate.Height = 38
        dgv.RowHeadersVisible = False
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.AllowUserToResizeRows = False
        dgv.ReadOnly = True
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        RemoveHandler dgv.Paint, AddressOf GambarEmptyStateGrid
        AddHandler dgv.Paint, AddressOf GambarEmptyStateGrid
        RemoveHandler dgv.RowsAdded, AddressOf InvalidateGridSaatBarisBerubah
        AddHandler dgv.RowsAdded, AddressOf InvalidateGridSaatBarisBerubah
        RemoveHandler dgv.RowsRemoved, AddressOf InvalidateGridSaatBarisBerubah
        AddHandler dgv.RowsRemoved, AddressOf InvalidateGridSaatBarisBerubah
    End Sub

    Private Sub InvalidateGridSaatBarisBerubah(sender As Object, e As EventArgs)
        Dim dgv As DataGridView = TryCast(sender, DataGridView)
        If dgv IsNot Nothing Then
            dgv.Invalidate()
        End If
    End Sub

    Private Sub GambarEmptyStateGrid(sender As Object, e As PaintEventArgs)
        Dim dgv As DataGridView = TryCast(sender, DataGridView)
        If dgv Is Nothing OrElse dgv.Rows.Count > 0 Then Return

        Dim tinggiHeader As Integer = If(dgv.ColumnHeadersVisible, dgv.ColumnHeadersHeight, 0)
        Dim tinggiArea As Integer = dgv.ClientSize.Height - tinggiHeader
        If tinggiArea < 36 OrElse dgv.ClientSize.Width < 120 Then Return

        Dim rectTeks As New RectangleF(16.0F, CSng(tinggiHeader + 8), CSng(dgv.ClientSize.Width - 32), CSng(tinggiArea - 16))
        Dim pesan As String = If(TypeOf dgv.Tag Is String AndAlso Not String.IsNullOrWhiteSpace(CStr(dgv.Tag)), CStr(dgv.Tag), "Belum ada data yang ditampilkan.")

        Using kuas As New SolidBrush(ColorSidebarMuted),
              fmt As New StringFormat() With {
                  .Alignment = StringAlignment.Center,
                  .LineAlignment = StringAlignment.Center
              }
            e.Graphics.DrawString(pesan, FontGridBold, kuas, rectTeks, fmt)
        End Using
    End Sub

    Public Sub AturTombolSoftDanger(btn As RoundedButton, aktif As Boolean)
        If btn Is Nothing Then Return

        btn.Enabled = aktif
        If aktif Then
            btn.BackColor = ColorCard
            btn.BorderColor = ColorDangerBorder
            btn.BorderThickness = 1
            btn.ForeColor = ColorDangerDark
            btn.IconColor = ColorDangerDark
            btn.FlatAppearance.MouseOverBackColor = ColorDangerSoft
        Else
            btn.BackColor = ColorBackground
            btn.BorderColor = ColorBorder
            btn.BorderThickness = 1
            btn.ForeColor = ColorSidebarMuted
            btn.IconColor = ColorSidebarMuted
            btn.FlatAppearance.MouseOverBackColor = ColorBackground
        End If
    End Sub

    Public Sub AturTombolOutlineSukses(btn As RoundedButton, aktif As Boolean)
        If btn Is Nothing Then Return

        btn.Enabled = aktif
        If aktif Then
            btn.BackColor = ColorCard
            btn.BorderColor = Color.FromArgb(198, 223, 206)
            btn.BorderThickness = 1
            btn.ForeColor = ColorSuccessDark
            btn.IconColor = ColorSuccessDark
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 245, 239)
        Else
            btn.BackColor = ColorBackground
            btn.BorderColor = ColorBorder
            btn.BorderThickness = 1
            btn.ForeColor = ColorSidebarMuted
            btn.IconColor = ColorSidebarMuted
            btn.FlatAppearance.MouseOverBackColor = ColorBackground
        End If
    End Sub

    Public Sub PusatkanIsiTombol(btn As RoundedButton)
        If btn Is Nothing OrElse btn.ClientSize.Width <= 0 Then Return

        Dim ukuranTeks As Size = TextRenderer.MeasureText(btn.Text, btn.Font, Size.Empty, TextFormatFlags.NoPadding)
        Dim lebarIkon As Integer = If(btn.IconChar = FontAwesome.Sharp.IconChar.None, 0, btn.IconSize + 10)
        Dim totalLebar As Integer = lebarIkon + ukuranTeks.Width
        Dim padKiri As Integer = Math.Max(8, (btn.ClientSize.Width - totalLebar) \ 2)

        btn.ImageAlign = ContentAlignment.MiddleLeft
        btn.TextAlign = ContentAlignment.MiddleLeft
        btn.TextImageRelation = TextImageRelation.ImageBeforeText
        btn.Padding = New Padding(padKiri, 0, 0, 0)
    End Sub

    Public Sub PasangToolbarResponsif(pnlToolbar As Panel, flpFilterKiri As FlowLayoutPanel, flpTombolAksi As FlowLayoutPanel)
        If pnlToolbar Is Nothing OrElse flpFilterKiri Is Nothing OrElse flpTombolAksi Is Nothing Then Return

        Dim perbaruiLayout As Action =
            Sub()
                If Object.Equals(pnlToolbar.Tag, "RESIZING") Then Return
                pnlToolbar.Tag = "RESIZING"
                Try
                    Dim lebarTersedia As Integer = pnlToolbar.ClientSize.Width - pnlToolbar.Padding.Horizontal
                    If lebarTersedia <= 120 Then Return

                    Dim lebarKiri As Integer = flpFilterKiri.GetPreferredSize(New Size(Integer.MaxValue, 46)).Width
                    Dim lebarKanan As Integer = flpTombolAksi.GetPreferredSize(New Size(Integer.MaxValue, 46)).Width
                    Dim cukupSatuBaris As Boolean = (lebarTersedia >= lebarKiri + lebarKanan + 12)

                    pnlToolbar.SuspendLayout()
                    If cukupSatuBaris Then
                        flpFilterKiri.MaximumSize = Size.Empty
                        flpTombolAksi.MaximumSize = Size.Empty
                        flpFilterKiri.WrapContents = False
                        flpTombolAksi.WrapContents = False
                        flpFilterKiri.Dock = DockStyle.Left
                        flpTombolAksi.Dock = DockStyle.Right
                        Dim tinggiBaris As Integer = Math.Max(46, Math.Max(flpFilterKiri.GetPreferredSize(Size.Empty).Height, flpTombolAksi.GetPreferredSize(Size.Empty).Height))
                        pnlToolbar.Height = Math.Max(58, tinggiBaris + pnlToolbar.Padding.Vertical)
                    Else
                        flpFilterKiri.Dock = DockStyle.Top
                        flpTombolAksi.Dock = DockStyle.Top
                        flpFilterKiri.WrapContents = True
                        flpTombolAksi.WrapContents = True
                        flpFilterKiri.MaximumSize = New Size(lebarTersedia, 0)
                        flpTombolAksi.MaximumSize = New Size(lebarTersedia, 0)
                        pnlToolbar.Controls.SetChildIndex(flpTombolAksi, 0)
                        pnlToolbar.Controls.SetChildIndex(flpFilterKiri, 1)

                        Dim tinggiKiri As Integer = flpFilterKiri.GetPreferredSize(New Size(lebarTersedia, 0)).Height
                        Dim tinggiKanan As Integer = flpTombolAksi.GetPreferredSize(New Size(lebarTersedia, 0)).Height
                        pnlToolbar.Height = tinggiKiri + tinggiKanan + pnlToolbar.Padding.Vertical + 4
                    End If
                    pnlToolbar.ResumeLayout(True)
                Finally
                    pnlToolbar.Tag = Nothing
                End Try
            End Sub

        AddHandler pnlToolbar.SizeChanged, Sub(s As Object, e As EventArgs) perbaruiLayout()
        perbaruiLayout()
    End Sub

    Private ikonAplikasiCache As Icon = Nothing

    Public Function AmbilIkonAplikasi() As Icon
        If ikonAplikasiCache IsNot Nothing Then Return ikonAplikasiCache

        Try
            Dim asm As Reflection.Assembly = Reflection.Assembly.GetExecutingAssembly()
            For Each resName As String In asm.GetManifestResourceNames()
                If resName.EndsWith("RentFlow.ico", StringComparison.OrdinalIgnoreCase) Then
                    Using stream As IO.Stream = asm.GetManifestResourceStream(resName)
                        If stream IsNot Nothing Then
                            ikonAplikasiCache = New Icon(stream)
                            Return ikonAplikasiCache
                        End If
                    End Using
                End If
            Next

            If Not String.IsNullOrWhiteSpace(Application.ExecutablePath) AndAlso IO.File.Exists(Application.ExecutablePath) Then
                ikonAplikasiCache = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
            End If
        Catch
        End Try

        Return ikonAplikasiCache
    End Function

    Public Function MuatGambarResource(akhiranNama As String) As Image
        If String.IsNullOrWhiteSpace(akhiranNama) Then Return Nothing

        Try
            Dim asm As Reflection.Assembly = Reflection.Assembly.GetExecutingAssembly()
            Dim resName As String = Array.Find(
                asm.GetManifestResourceNames(),
                Function(n) n.EndsWith(akhiranNama, StringComparison.OrdinalIgnoreCase)
            )
            If Not String.IsNullOrEmpty(resName) Then
                Using stream As IO.Stream = asm.GetManifestResourceStream(resName)
                    If stream IsNot Nothing Then
                        Using imgTemp As Image = Image.FromStream(stream)
                            Return New Bitmap(imgTemp)
                        End Using
                    End If
                End Using
            End If
        Catch
        End Try

        Return Nothing
    End Function

    Public Sub SesuaikanDialogDenganLayar(frm As Form, Optional izinkanAutoScroll As Boolean = True)
        If frm Is Nothing Then Return

        Dim ikonApp As Icon = AmbilIkonAplikasi()
        If ikonApp IsNot Nothing AndAlso Not frm.IsDisposed Then
            frm.Icon = ikonApp
        End If

        Dim layarAktif As Screen = Screen.FromControl(frm)
        If layarAktif Is Nothing Then
            layarAktif = Screen.PrimaryScreen
        End If
        If layarAktif Is Nothing Then Return

        Dim areaKerja As Rectangle = layarAktif.WorkingArea
        Dim maxLebar As Integer = Math.Max(320, areaKerja.Width - 24)
        Dim maxTinggi As Integer = Math.Max(320, areaKerja.Height - 24)

        Dim perluPenyesuaian As Boolean = (frm.Width > maxLebar) OrElse (frm.Height > maxTinggi)
        If perluPenyesuaian Then
            If izinkanAutoScroll Then
                frm.AutoScroll = True
                frm.AutoScrollMargin = New Size(8, 12)
            End If
            frm.Size = New Size(Math.Min(frm.Width, maxLebar), Math.Min(frm.Height, maxTinggi))
        End If

        Dim posX As Integer = areaKerja.Left + Math.Max(0, (areaKerja.Width - frm.Width) \ 2)
        Dim posY As Integer = areaKerja.Top + Math.Max(0, (areaKerja.Height - frm.Height) \ 2)
        frm.Location = New Point(posX, posY)
    End Sub

    Public Sub TerapkanLatarKanvasBersih(induk As Control)
        If induk Is Nothing Then Return

        Dim lamaBgArgb As Integer = Color.FromArgb(247, 243, 236).ToArgb()
        Dim lamaBorderArgb As Integer = Color.FromArgb(229, 216, 198).ToArgb()

        If induk.BackColor.ToArgb() = lamaBgArgb Then
            induk.BackColor = ColorBackground
        ElseIf induk.BackColor.ToArgb() = lamaBorderArgb Then
            induk.BackColor = ColorBorder
        End If

        Dim pnlBulat As RoundedPanel = TryCast(induk, RoundedPanel)
        If pnlBulat IsNot Nothing AndAlso pnlBulat.BorderColor.ToArgb() = lamaBorderArgb Then
            pnlBulat.BorderColor = ColorBorder
        End If

        Dim txtModern As ModernTextBox = TryCast(induk, ModernTextBox)
        If txtModern IsNot Nothing AndAlso txtModern.BorderColor.ToArgb() = lamaBorderArgb Then
            txtModern.BorderColor = ColorInputBorder
        End If

        Dim cboModern As ModernComboBox = TryCast(induk, ModernComboBox)
        If cboModern IsNot Nothing AndAlso cboModern.BorderColor.ToArgb() = lamaBorderArgb Then
            cboModern.BorderColor = ColorInputBorder
        End If

        Dim btnBulat As RoundedButton = TryCast(induk, RoundedButton)
        If btnBulat IsNot Nothing AndAlso btnBulat.BorderColor.ToArgb() = lamaBorderArgb Then
            btnBulat.BorderColor = ColorInputBorder
        End If

        For Each anak As Control In induk.Controls
            TerapkanLatarKanvasBersih(anak)
        Next
    End Sub
End Module
