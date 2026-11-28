Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Reflection

Public Class FrmLogin
    Private gambarHero As Image = Nothing
    Private gambarLogo As Image = Nothing

    Private Shared ReadOnly daftarSorotanHero As String() = {
        "Pantau Ketersediaan & Kalender Armada",
        "Kelola Sewa, Jasa Sopir & Kode Promo",
        "Rekap Arus Kas & Ekspor Laporan Excel"
    }

    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnLogin
        btnLogin.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        ModTheme.PusatkanIsiTombol(btnLogin)

        AktifkanDoubleBufferHero()
        MuatAssetVisual()

        ModTheme.SesuaikanDialogDenganLayar(Me, True)
        errLogin.Clear()
    End Sub

    Private Sub AktifkanDoubleBufferHero()
        Try
            Dim prop = GetType(Control).GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
            If prop IsNot Nothing Then
                prop.SetValue(pnlBrandHero, True, Nothing)
            End If
        Catch
        End Try
    End Sub

    Private Sub MuatAssetVisual()
        If gambarHero Is Nothing Then
            gambarHero = ModTheme.MuatGambarResource("login-hero.jpg")
        End If
        If gambarLogo Is Nothing Then
            gambarLogo = ModTheme.MuatGambarResource("icon.png")
            If gambarLogo IsNot Nothing Then
                picLogo.Image = gambarLogo
            End If
        End If
    End Sub

    Private Sub pnlBrandHero_Paint(sender As Object, e As PaintEventArgs) Handles pnlBrandHero.Paint
        Dim g As Graphics = e.Graphics
        Dim rectPanel As Rectangle = pnlBrandHero.ClientRectangle
        If rectPanel.Width <= 0 OrElse rectPanel.Height <= 0 Then Return

        g.SmoothingMode = SmoothingMode.AntiAlias
        g.InterpolationMode = InterpolationMode.HighQualityBicubic

        If gambarHero IsNot Nothing Then
            Dim rasioPanel As Single = CSng(rectPanel.Width) / CSng(rectPanel.Height)
            Dim rasioGambar As Single = CSng(gambarHero.Width) / CSng(gambarHero.Height)
            Dim rectGambar As RectangleF

            If rasioGambar > rasioPanel Then
                Dim lebarBaru As Single = CSng(rectPanel.Height) * rasioGambar
                rectGambar = New RectangleF((CSng(rectPanel.Width) - lebarBaru) / 2.0F, 0.0F, lebarBaru, CSng(rectPanel.Height))
            Else
                Dim tinggiBaru As Single = CSng(rectPanel.Width) / rasioGambar
                rectGambar = New RectangleF(0.0F, CSng(rectPanel.Height) - tinggiBaru, CSng(rectPanel.Width), tinggiBaru)
            End If
            g.DrawImage(gambarHero, rectGambar)

            ' Gradasi gelap halus di bagian atas agar teks & poin fitur tajam terbaca tanpa menutupi mobil di bawah
            Dim rectOverlayAtas As New Rectangle(0, 0, rectPanel.Width, CInt(rectPanel.Height * 0.62F))
            Using kuasAtas As New LinearGradientBrush(
                rectOverlayAtas,
                Color.FromArgb(228, 33, 24, 18),
                Color.FromArgb(0, 33, 24, 18),
                LinearGradientMode.Vertical
            )
                g.FillRectangle(kuasAtas, rectOverlayAtas)
            End Using
        Else
            Using kuasFallback As New SolidBrush(ModTheme.ColorSidebar)
                g.FillRectangle(kuasFallback, rectPanel)
            End Using
        End If

        ' Garis aksen tipis di bawah area brand
        Using penaPemisah As New Pen(Color.FromArgb(120, 82, 60, 44), 1.0F)
            g.DrawLine(penaPemisah, 28, 92, rectPanel.Width - 28, 92)
        End Using

        ' 3 kartu sorotan fitur ringkas di area gelap bagian atas
        Using fontFitur As New Font("Segoe UI", 8.75F, FontStyle.Regular),
              kuasKartu As New SolidBrush(Color.FromArgb(165, 33, 24, 18)),
              penaKartu As New Pen(Color.FromArgb(135, 92, 68, 50), 1.0F),
              kuasTeks As New SolidBrush(Color.FromArgb(236, 229, 222)),
              fmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center}

            Dim posY As Single = 108.0F
            For Each teksFitur As String In daftarSorotanHero
                Dim rectItem As New RectangleF(28.0F, posY, CSng(rectPanel.Width - 56), 34.0F)
                Using pathItem As GraphicsPath = ModTheme.BuatPathMembulat(rectItem, 8.0F)
                    g.FillPath(kuasKartu, pathItem)
                    g.DrawPath(penaKartu, pathItem)
                End Using
                Dim rectTeks As New RectangleF(rectItem.X + 14.0F, rectItem.Y, rectItem.Width - 28.0F, rectItem.Height)
                g.DrawString(teksFitur, fontFitur, kuasTeks, rectTeks, fmt)
                posY += 42.0F
            Next
        End Using
    End Sub

    Private Sub FrmLogin_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        If Me.Visible Then
            errLogin.Clear()
            txtPassword.Clear()
            chkTampilkanPassword.Checked = False
            txtPassword.UseSystemPasswordChar = True
            If String.IsNullOrWhiteSpace(txtUsername.Text) Then
                txtUsername.Focus()
            Else
                txtPassword.Focus()
            End If
        End If
    End Sub

    Private Sub chkTampilkanPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkTampilkanPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkTampilkanPassword.Checked
        txtPassword.Focus()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If Not ValidasiInput() Then
            Return
        End If

        Dim inputLogin As String = txtUsername.Text.Trim()
        Dim inputPassword As String = txtPassword.Text

        btnLogin.Enabled = False
        btnLogin.Text = "  Memeriksa..."
        ModTheme.PusatkanIsiTombol(btnLogin)
        Cursor = Cursors.WaitCursor

        Try
            SupabaseApi.LoginDenganEmailAtauUsername(inputLogin, inputPassword)

            txtPassword.Clear()

            Dim frmUtama As New FrmMain()
            frmUtama.Show()
            Me.Hide()
        Catch ex As UnauthorizedAccessException
            MessageBox.Show(ex.Message, "Autentikasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.SelectAll()
            txtPassword.Focus()
        Catch ex As Exception
            Dim teksEx As String = ex.Message.ToLowerInvariant()
            If teksEx.Contains("invalid login") OrElse teksEx.Contains("tidak sesuai") OrElse teksEx.Contains("email not confirmed") Then
                MessageBox.Show(ex.Message, "Autentikasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.SelectAll()
                txtPassword.Focus()
            Else
                MessageBox.Show(
                    "Gagal menghubungi layanan Supabase Auth / Data API:" & Environment.NewLine & ex.Message,
                    "Kesalahan Koneksi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                )
            End If
        Finally
            Cursor = Cursors.Default
            btnLogin.Text = "  Masuk Sistem"
            ModTheme.PusatkanIsiTombol(btnLogin)
            btnLogin.Enabled = True
        End Try
    End Sub

    Private Function ValidasiInput() As Boolean
        errLogin.Clear()
        Dim valid As Boolean = True

        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            errLogin.SetError(txtUsername, "Email atau username wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            errLogin.SetError(txtPassword, "Password wajib diisi.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub FrmLogin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If gambarHero IsNot Nothing Then
            gambarHero.Dispose()
            gambarHero = Nothing
        End If
        If gambarLogo IsNot Nothing Then
            gambarLogo.Dispose()
            gambarLogo = Nothing
        End If
    End Sub
End Class
