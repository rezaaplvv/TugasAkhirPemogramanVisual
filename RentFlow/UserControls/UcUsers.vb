Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing

Public Class UcUsers
    Private Sub UcUsers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ModTheme.StyleDataGridView(dgvUsers)
        dgvUsers.ShowCellToolTips = True

        btnTambahUser.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnEditUser.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        btnNonaktifkanUser.FlatAppearance.MouseOverBackColor = ModTheme.ColorDangerSoft
        btnRefreshUser.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground

        ModTheme.PasangToolbarResponsif(pnlToolbar, flpFilterKiri, flpTombolAksi)
        MuatDataUsers()
    End Sub

    Private Sub dgvUsers_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellDoubleClick
        If e.RowIndex >= 0 Then
            btnEditUser.PerformClick()
        End If
    End Sub

    Public Sub MuatDataUsers()
        Try
            Dim kataKunci As String = txtCariUser.Text.Trim()
            Dim params As New Dictionary(Of String, Object) From {
                {"p_cari", kataKunci}
            }

            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_daftar_users", params)
            dgvUsers.DataSource = dt

            AturKolomGrid()
            PerbaruiTombolStatus()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar pengguna:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AturKolomGrid()
        If dgvUsers.Columns.Contains("user_id") Then
            dgvUsers.Columns("user_id").Visible = False
        End If
        If dgvUsers.Columns.Contains("is_active") Then
            dgvUsers.Columns("is_active").Visible = False
        End If
        If dgvUsers.Columns.Contains("username") Then
            dgvUsers.Columns("username").HeaderText = "Username"
            dgvUsers.Columns("username").FillWeight = 100
            ModTheme.AturRataKiriKolom(dgvUsers, "username")
        End If
        If dgvUsers.Columns.Contains("email") Then
            dgvUsers.Columns("email").HeaderText = "Email Login"
            dgvUsers.Columns("email").FillWeight = 145
            ModTheme.AturRataKiriKolom(dgvUsers, "email")
        End If
        If dgvUsers.Columns.Contains("full_name") Then
            dgvUsers.Columns("full_name").HeaderText = "Nama Lengkap"
            dgvUsers.Columns("full_name").FillWeight = 160
            ModTheme.AturRataKiriKolom(dgvUsers, "full_name")
        End If
        If dgvUsers.Columns.Contains("role") Then
            dgvUsers.Columns("role").HeaderText = "Role / Hak Akses"
            dgvUsers.Columns("role").FillWeight = 100
            ModTheme.AturRataTengahKolom(dgvUsers, "role")
        End If
        If dgvUsers.Columns.Contains("status_text") Then
            dgvUsers.Columns("status_text").HeaderText = "Status Akun"
            dgvUsers.Columns("status_text").FillWeight = 95
            ModTheme.AturRataTengahKolom(dgvUsers, "status_text")
        End If
        If dgvUsers.Columns.Contains("created_at") Then
            dgvUsers.Columns("created_at").HeaderText = "Terdaftar Pada"
            dgvUsers.Columns("created_at").FillWeight = 120
            ModTheme.AturRataTengahKolom(dgvUsers, "created_at")
        End If
    End Sub

    Private Sub dgvUsers_SelectionChanged(sender As Object, e As EventArgs) Handles dgvUsers.SelectionChanged
        PerbaruiTombolStatus()
    End Sub

    Private Sub dgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        PerbaruiTombolStatus()
    End Sub

    Private Sub PerbaruiTombolStatus()
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvUsers)
        If baris Is Nothing OrElse Not dgvUsers.Columns.Contains("is_active") Then
            ModTheme.AturTombolSoftDanger(btnNonaktifkanUser, False)
            Return
        End If

        Dim roleBaris As String = If(dgvUsers.Columns.Contains("role"), Convert.ToString(baris.Cells("role").Value), String.Empty)
        If String.Equals(roleBaris, "Admin", StringComparison.OrdinalIgnoreCase) Then
            btnNonaktifkanUser.Text = " Nonaktifkan"
            ModTheme.AturTombolSoftDanger(btnNonaktifkanUser, False)
            Return
        End If

        btnNonaktifkanUser.Enabled = True
        Dim aktif As Boolean = Convert.ToBoolean(baris.Cells("is_active").Value)
        If aktif Then
            btnNonaktifkanUser.Text = " Nonaktifkan"
            ModTheme.AturTombolSoftDanger(btnNonaktifkanUser, True)
        Else
            btnNonaktifkanUser.Text = " Aktifkan"
            ModTheme.AturTombolOutlineSukses(btnNonaktifkanUser, True)
        End If
    End Sub

    Private Sub dgvUsers_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvUsers.CellFormatting
        If e.RowIndex < 0 OrElse e.Value Is Nothing OrElse IsDBNull(e.Value) Then Return

        Dim namaKolom As String = dgvUsers.Columns(e.ColumnIndex).Name
        If namaKolom = "created_at" Then
            e.Value = ModHelper.ToSafeDateTime(e.Value).ToString("dd/MM/yyyy HH:mm")
            e.FormattingApplied = True
        ElseIf namaKolom = "status_text" AndAlso e.CellStyle IsNot Nothing Then
            Dim statusTeks As String = Convert.ToString(e.Value)
            e.CellStyle.Font = ModTheme.FontGridBold
            If String.Equals(statusTeks, "Aktif", StringComparison.OrdinalIgnoreCase) Then
                e.CellStyle.ForeColor = ModTheme.ColorSuccess
            Else
                e.CellStyle.ForeColor = ModTheme.ColorDanger
            End If
        ElseIf namaKolom = "role" AndAlso e.CellStyle IsNot Nothing Then
            Dim roleTeks As String = Convert.ToString(e.Value)
            e.CellStyle.Font = ModTheme.FontGridBold
            If String.Equals(roleTeks, "Admin", StringComparison.OrdinalIgnoreCase) Then
                e.CellStyle.ForeColor = ModTheme.ColorAccent
            Else
                e.CellStyle.ForeColor = ModTheme.ColorTextPrimary
            End If
        End If
    End Sub

    Private Sub dgvUsers_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvUsers.CellPainting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvUsers.Columns(e.ColumnIndex).Name = "status_text" Then
            ModTheme.GambarPilStatusGrid(dgvUsers, e)
        End If
    End Sub

    Private Sub txtCariUser_TextChanged(sender As Object, e As EventArgs) Handles txtCariUser.TextChanged
        MuatDataUsers()
    End Sub

    Private Sub btnRefreshUser_Click(sender As Object, e As EventArgs) Handles btnRefreshUser.Click
        MuatDataUsers()
    End Sub

    Private Sub btnTambahUser_Click(sender As Object, e As EventArgs) Handles btnTambahUser.Click
        Using dlg As New FrmUserDialog()
            dlg.userId = 0
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataUsers()
            End If
        End Using
    End Sub

    Private Sub btnEditUser_Click(sender As Object, e As EventArgs) Handles btnEditUser.Click
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvUsers)
        If baris Is Nothing OrElse Not dgvUsers.Columns.Contains("user_id") Then
            MessageBox.Show("Pilih akun pengguna yang ingin diubah terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idTerpilih As Integer = ModHelper.ToSafeInteger(baris.Cells("user_id").Value)
        If idTerpilih <= 0 Then Return

        Using dlg As New FrmUserDialog()
            dlg.userId = idTerpilih
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataUsers()
            End If
        End Using
    End Sub

    Private Sub btnNonaktifkanUser_Click(sender As Object, e As EventArgs) Handles btnNonaktifkanUser.Click
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvUsers)
        If baris Is Nothing OrElse Not dgvUsers.Columns.Contains("user_id") Then
            MessageBox.Show("Pilih akun pengguna terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idTerpilih As Integer = ModHelper.ToSafeInteger(baris.Cells("user_id").Value)
        If idTerpilih <= 0 Then Return
        Dim usernameTerpilih As String = Convert.ToString(baris.Cells("username").Value)
        Dim statusSaatIni As Boolean = Convert.ToBoolean(baris.Cells("is_active").Value)

        If idTerpilih = ModSession.userId AndAlso statusSaatIni Then
            MessageBox.Show("Anda tidak dapat menonaktifkan akun Anda sendiri yang sedang aktif digunakan.", "Aksi Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim aksiTeks As String = If(statusSaatIni, "menonaktifkan", "mengaktifkan kembali")
        Dim konfirmasi As DialogResult = MessageBox.Show(
            $"Apakah Anda yakin ingin {aksiTeks} akun '{usernameTerpilih}'?",
            "Konfirmasi Status Akun",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi <> DialogResult.Yes Then Return

        Try
            Dim params As New Dictionary(Of String, Object) From {
                {"p_user_id", idTerpilih},
                {"p_is_active", Not statusSaatIni}
            }
            Using doc = SupabaseApi.CallRpcObject("rpc_toggle_status_user", params)
            End Using
            MuatDataUsers()
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui status akun:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
