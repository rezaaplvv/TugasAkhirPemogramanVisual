Option Strict On
Option Explicit On

Imports FontAwesome.Sharp

Public Class FrmMain
    Private kembaliKeLogin As Boolean = False
    Private gambarLogoSidebar As Image = Nothing
    Private gambarAvatarSidebar As Image = Nothing

    Private Sub FrmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim ikonApp As System.Drawing.Icon = ModTheme.AmbilIkonAplikasi()
        If ikonApp IsNot Nothing Then
            Me.Icon = ikonApp
        End If

        gambarLogoSidebar = ModTheme.MuatGambarResource("icon.png")
        If gambarLogoSidebar IsNot Nothing Then
            picBrandLogo.Image = gambarLogoSidebar
        End If

        ModTheme.TerapkanLatarKanvasBersih(Me)
        AturInformasiPenggunaDanShift()
        AturHakAksesRole()
        PerbaruiJamOperasional()
        tmrJam.Start()

        Dim tipLogout As New ToolTip()
        tipLogout.SetToolTip(btnLogout, "Logout dari akun aktif")

        ModHelper.RegisterHotKey(Me.Handle, ModHelper.HOTKEY_LOCK_ID, ModHelper.MOD_CONTROL Or ModHelper.MOD_ALT, CInt(Keys.L))

        btnMenuDashboard.PerformClick()
    End Sub

    Private Sub AturInformasiPenggunaDanShift()
        Dim namaTampil As String = If(String.IsNullOrWhiteSpace(ModSession.fullName), "Pengguna Aktif", ModSession.fullName)
        Dim roleTampil As String = If(String.IsNullOrWhiteSpace(ModSession.role), "Petugas", ModSession.role)

        lblNamaUser.Text = namaTampil
        lblRoleUser.Text = roleTampil

        picUserAvatar.Image = Nothing
        If gambarAvatarSidebar IsNot Nothing Then
            gambarAvatarSidebar.Dispose()
            gambarAvatarSidebar = Nothing
        End If
        Dim namaAssetAvatar As String = If(ModSession.IsAdmin(), "admin.png", "petugas.png")
        gambarAvatarSidebar = ModTheme.MuatGambarResource(namaAssetAvatar)
        If gambarAvatarSidebar IsNot Nothing Then
            picUserAvatar.Image = gambarAvatarSidebar
        End If

        Dim jamSekarang As Integer = DateTime.Now.Hour
        Dim namaShift As String
        If jamSekarang >= 7 AndAlso jamSekarang < 15 Then
            namaShift = "Shift Pagi (07:00 - 15:00)"
        ElseIf jamSekarang >= 15 AndAlso jamSekarang < 23 Then
            namaShift = "Shift Sore (15:00 - 23:00)"
        Else
            namaShift = "Shift Malam (23:00 - 07:00)"
        End If

        lblStatusDb.Text = "Terhubung ke Supabase Data API (RLS Aktif)"
        lblInfoShift.Text = $"Shift Aktif: {namaShift} | Petugas: {namaTampil} ({roleTampil})"
    End Sub

    Private Sub AturHakAksesRole()
        If Not ModSession.IsAdmin() Then
            btnMenuLaporan.Visible = False
            btnMenuPengguna.Visible = False
            btnMenuPromo.Visible = False
            mnuItemLaporan.Visible = False
            mnuItemPromo.Visible = False
        Else
            btnMenuLaporan.Visible = True
            btnMenuPengguna.Visible = True
            btnMenuPromo.Visible = True
            mnuItemLaporan.Visible = True
            mnuItemPromo.Visible = True
        End If
    End Sub

    Private Sub PerbaruiJamOperasional()
        lblJamOperasional.Text = DateTime.Now.ToString("dddd, dd MMM yyyy | HH:mm:ss", ModHelper.BudayaId)
    End Sub

    Private Sub tmrJam_Tick(sender As Object, e As EventArgs) Handles tmrJam.Tick
        PerbaruiJamOperasional()
    End Sub

    Public Sub BukaHalaman(ucBaru As UserControl, judul As String, btnAktif As IconButton, Optional subjudul As String = "")
        lblJudulHalaman.Text = judul
        lblSubjudulHalaman.Text = subjudul
        SorotTombolSidebar(btnAktif)

        pnlContent.SuspendLayout()
        While pnlContent.Controls.Count > 0
            Dim ctrlLama As Control = pnlContent.Controls(0)
            pnlContent.Controls.RemoveAt(0)
            ModHelper.BersihkanGambarKontrol(ctrlLama)
            ctrlLama.Dispose()
        End While

        If ucBaru IsNot Nothing Then
            ucBaru.Dock = DockStyle.Fill
            ModTheme.TerapkanLatarKanvasBersih(ucBaru)
            pnlContent.Controls.Add(ucBaru)
        End If

        pnlContent.ResumeLayout()
    End Sub

    Private Sub SorotTombolSidebar(tombolBaru As IconButton)
        Dim daftarTombol As IconButton() = {
            btnMenuDashboard,
            btnMenuKendaraan,
            btnMenuPelanggan,
            btnMenuSopir,
            btnMenuTransaksi,
            btnMenuJadwal,
            btnMenuOperasional,
            btnMenuLaporan,
            btnMenuPengguna,
            btnMenuPromo
        }

        For Each btn As IconButton In daftarTombol
            btn.BackColor = ModTheme.ColorSidebar
            btn.ForeColor = ModTheme.ColorSidebarText
            btn.IconColor = ModTheme.ColorSidebarText
            btn.Font = ModTheme.FontSidebarRegular
            btn.FlatAppearance.MouseOverBackColor = ModTheme.ColorSidebarActive
        Next
        btnLogout.FlatAppearance.MouseOverBackColor = ModTheme.ColorDangerDark

        If tombolBaru IsNot Nothing Then
            tombolBaru.BackColor = ModTheme.ColorAccent
            tombolBaru.ForeColor = Color.White
            tombolBaru.IconColor = Color.White
            tombolBaru.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
            tombolBaru.Font = ModTheme.FontSidebarBold

            pnlIndikatorAktif.Top = tombolBaru.Top
            pnlIndikatorAktif.Height = tombolBaru.Height
            pnlIndikatorAktif.Visible = True
            pnlIndikatorAktif.BringToFront()
        Else
            pnlIndikatorAktif.Visible = False
        End If
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = ModHelper.WM_HOTKEY AndAlso m.WParam.ToInt32() = ModHelper.HOTKEY_LOCK_ID Then
            KunciAplikasi()
            Return
        End If
        MyBase.WndProc(m)
    End Sub

    Private Sub KunciAplikasi()
        kembaliKeLogin = True
        SupabaseApi.LogoutSesi()
        My.Forms.FrmLogin.Show()
        Me.Close()
    End Sub

    Private Sub btnMenuDashboard_Click(sender As Object, e As EventArgs) Handles btnMenuDashboard.Click, mnuItemDashboard.Click
        BukaHalaman(New UcDashboard(), "Dashboard", btnMenuDashboard, "Ringkasan ketersediaan armada, grafik pendapatan, dan jadwal pengembalian aktif")
    End Sub

    Private Sub btnMenuKendaraan_Click(sender As Object, e As EventArgs) Handles btnMenuKendaraan.Click, mnuItemKendaraan.Click
        BukaHalaman(New UcVehicles(), "Manajemen Kendaraan", btnMenuKendaraan, "Kelola daftar unit armada, tarif harian, status ketersediaan, dan foto kendaraan")
    End Sub

    Private Sub btnMenuPelanggan_Click(sender As Object, e As EventArgs) Handles btnMenuPelanggan.Click, mnuItemPelanggan.Click
        BukaHalaman(New UcCustomers(), "Data Pelanggan", btnMenuPelanggan, "Kelola database penyewa, verifikasi identitas KTP/SIM, dan riwayat sewa")
    End Sub

    Private Sub btnMenuSopir_Click(sender As Object, e As EventArgs) Handles btnMenuSopir.Click, mnuItemSopir.Click
        BukaHalaman(New UcDrivers(), "Manajemen Sopir", btnMenuSopir, "Kelola data pengemudi, tarif jasa harian, status penugasan, dan riwayat tugas")
    End Sub

    Private Sub btnMenuTransaksi_Click(sender As Object, e As EventArgs) Handles btnMenuTransaksi.Click, mnuItemTransaksi.Click
        BukaHalaman(New UcRentals(), "Transaksi Sewa & Pengembalian", btnMenuTransaksi, "Kelola penyewaan unit, proses pengembalian, denda keterlambatan, dan cetak kuitansi")
    End Sub

    Private Sub btnMenuJadwal_Click(sender As Object, e As EventArgs) Handles btnMenuJadwal.Click, mnuItemJadwal.Click
        BukaHalaman(New UcFleetSchedule(), "Jadwal Ketersediaan Armada", btnMenuJadwal, "Pantau ketersediaan unit, jadwal booking, dan sewa aktif dalam tampilan kalender")
    End Sub

    Public Sub BukaHalamanTransaksi()
        btnMenuTransaksi.PerformClick()
    End Sub

    Public Sub BukaHalamanOperasional()
        btnMenuOperasional.PerformClick()
    End Sub

    Private Sub btnMenuOperasional_Click(sender As Object, e As EventArgs) Handles btnMenuOperasional.Click, mnuItemOperasional.Click
        BukaHalaman(New UcOperational(), "Operasional & Perawatan Unit", btnMenuOperasional, "Catat perawatan servis armada dan pengeluaran operasional kantor")
    End Sub

    Private Sub btnMenuLaporan_Click(sender As Object, e As EventArgs) Handles btnMenuLaporan.Click, mnuItemLaporan.Click
        If Not ModSession.IsAdmin() Then Return
        BukaHalaman(New UcReports(), "Laporan Keuangan & Rekapitulasi", btnMenuLaporan, "Analisis arus kas pemasukan, pengeluaran, laba bersih, dan ekspor Excel")
    End Sub

    Private Sub btnMenuPengguna_Click(sender As Object, e As EventArgs) Handles btnMenuPengguna.Click
        If Not ModSession.IsAdmin() Then Return
        BukaHalaman(New UcUsers(), "Manajemen Akun Pengguna", btnMenuPengguna, "Kelola akun akses Admin dan Petugas operasional sistem")
    End Sub

    Private Sub btnMenuPromo_Click(sender As Object, e As EventArgs) Handles btnMenuPromo.Click, mnuItemPromo.Click
        If Not ModSession.IsAdmin() Then Return
        BukaHalaman(New UcPromos(), "Manajemen Kode Promo", btnMenuPromo, "Kelola kode diskon, jenis potongan harga, syarat durasi, dan masa berlaku promo")
    End Sub

    Private Sub mnuItemKunciAplikasi_Click(sender As Object, e As EventArgs) Handles mnuItemKunciAplikasi.Click
        KunciAplikasi()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click, mnuItemLogout.Click
        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin keluar dari sesi saat ini?",
            "Konfirmasi Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi = DialogResult.Yes Then
            KunciAplikasi()
        End If
    End Sub

    Private Sub FrmMain_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        tmrJam.Stop()
        ModHelper.UnregisterHotKey(Me.Handle, ModHelper.HOTKEY_LOCK_ID)

        While pnlContent.Controls.Count > 0
            Dim ctrlLama As Control = pnlContent.Controls(0)
            pnlContent.Controls.RemoveAt(0)
            ModHelper.BersihkanGambarKontrol(ctrlLama)
            ctrlLama.Dispose()
        End While

        If gambarLogoSidebar IsNot Nothing Then
            picBrandLogo.Image = Nothing
            gambarLogoSidebar.Dispose()
            gambarLogoSidebar = Nothing
        End If

        If gambarAvatarSidebar IsNot Nothing Then
            picUserAvatar.Image = Nothing
            gambarAvatarSidebar.Dispose()
            gambarAvatarSidebar = Nothing
        End If

        If Not kembaliKeLogin Then
            Application.Exit()
        End If
    End Sub
End Class
