Option Strict On
Option Explicit On

Imports System.Data

Public Class FrmUserDialog
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property userId As Integer = 0

    Private emailTersimpan As String = String.Empty

    Private Sub FrmUserDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnSimpan
        Me.CancelButton = btnBatal
        btnSimpan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorNeutralHover
        errUser.Clear()

        If userId = 0 Then
            Me.Text = "Tambah Akun Pengguna"
            lblJudulDialog.Text = "Tambah Akun Petugas"
            lblPassword.Text = "Password * (Min. 6 Karakter)"
            lblInfoPassword.Visible = False
            cboRole.SelectedItem = "Petugas"
            cboRole.Enabled = False
            chkAktif.Checked = True
            chkAktif.Enabled = True
        Else
            Me.Text = "Edit Akun Pengguna"
            lblJudulDialog.Text = "Edit Akun Pengguna"
            lblPassword.Text = "Password Baru (Opsional)"
            lblInfoPassword.Visible = True
            MuatDetailUser()
        End If
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
    End Sub

    Private Sub MuatDetailUser()
        Try
            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_detail_user", New Dictionary(Of String, Object) From {
                {"p_user_id", userId}
            })

            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data pengguna tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            txtUsername.Text = Convert.ToString(row("username"))
            emailTersimpan = Convert.ToString(row("email"))
            txtNamaLengkap.Text = Convert.ToString(row("full_name"))
            txtPassword.Clear()

            Dim roleTeks As String = Convert.ToString(row("role"))
            Dim adalahAkunAdmin As Boolean = String.Equals(roleTeks, "Admin", StringComparison.OrdinalIgnoreCase)
            Dim roleTerkunci As String = If(adalahAkunAdmin, "Admin", "Petugas")
            If Not cboRole.Items.Contains(roleTerkunci) Then
                cboRole.Items.Add(roleTerkunci)
            End If
            cboRole.SelectedItem = roleTerkunci
            cboRole.Enabled = False

            If adalahAkunAdmin OrElse userId = ModSession.userId Then
                chkAktif.Checked = True
                chkAktif.Enabled = False
            Else
                chkAktif.Checked = Convert.ToBoolean(row("is_active"))
                chkAktif.Enabled = True
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pengguna:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Not ValidasiInput() Then
            Return
        End If

        If userId > 0 AndAlso userId = ModSession.userId AndAlso Not chkAktif.Checked Then
            MessageBox.Show("Anda tidak dapat menonaktifkan akun yang sedang digunakan saat ini.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            chkAktif.Checked = True
            Return
        End If

        Try
            Dim inputUser As String = txtUsername.Text.Trim()
            Dim usernameBersih As String = If(inputUser.Contains("@"c), inputUser.Split("@"c)(0), inputUser)
            Dim emailAkun As String = If(inputUser.Contains("@"c),
                                         inputUser.ToLowerInvariant(),
                                         If(Not String.IsNullOrWhiteSpace(emailTersimpan) AndAlso userId > 0,
                                            emailTersimpan,
                                            SupabaseApi.NormalisasiEmailLogin(usernameBersih)))

            SupabaseApi.AdminKelolaUser(
                userId:=userId,
                username:=usernameBersih,
                email:=emailAkun,
                fullName:=txtNamaLengkap.Text.Trim(),
                role:=Convert.ToString(cboRole.SelectedItem),
                isActive:=chkAktif.Checked,
                passwordBaru:=txtPassword.Text
            )

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            If ex.Message.IndexOf("username", StringComparison.OrdinalIgnoreCase) >= 0 AndAlso
               (ex.Message.IndexOf("terdaftar", StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                ex.Message.IndexOf("digunakan", StringComparison.OrdinalIgnoreCase) >= 0) Then
                errUser.SetError(txtUsername, ex.Message.Replace("DUPLICATE_USERNAME:", String.Empty).Trim())
            End If
            MessageBox.Show(
                "Gagal menyimpan data pengguna:" & Environment.NewLine & ex.Message.Replace("DUPLICATE_USERNAME:", String.Empty).Trim(),
                "Kesalahan Database",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try
    End Sub

    Private Function ValidasiInput() As Boolean
        errUser.Clear()
        Dim valid As Boolean = True

        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            errUser.SetError(txtUsername, "Username atau email wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtNamaLengkap.Text) Then
            errUser.SetError(txtNamaLengkap, "Nama lengkap wajib diisi.")
            valid = False
        End If

        If userId = 0 Then
            If String.IsNullOrWhiteSpace(txtPassword.Text) Then
                errUser.SetError(txtPassword, "Password wajib diisi untuk akun baru.")
                valid = False
            ElseIf txtPassword.Text.Length < 6 Then
                errUser.SetError(txtPassword, "Password minimal 6 karakter.")
                valid = False
            End If
        ElseIf Not String.IsNullOrWhiteSpace(txtPassword.Text) AndAlso txtPassword.Text.Length < 6 Then
            errUser.SetError(txtPassword, "Password baru minimal 6 karakter.")
            valid = False
        End If

        If cboRole.SelectedIndex < 0 Then
            errUser.SetError(cboRole, "Pilih role akun pengguna.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
