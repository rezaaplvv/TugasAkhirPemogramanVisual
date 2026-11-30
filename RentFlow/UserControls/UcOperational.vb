Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing

Public Class UcOperational
    Private sedangMemuatFilter As Boolean = False

    Private Sub UcOperational_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ModTheme.StyleDataGridView(dgvOperasional)
        dgvOperasional.ShowCellToolTips = True

        btnTambahOperasional.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnSelesaiServis.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 245, 239)
        btnHapusOperasional.FlatAppearance.MouseOverBackColor = ModTheme.ColorDangerSoft
        btnRefreshOperasional.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground

        sedangMemuatFilter = True
        If Not ModSession.IsAdmin() Then
            btnHapusOperasional.Visible = False
            cboFilterKategoriOp.SelectedItem = "Servis Kendaraan"
            cboFilterKategoriOp.Enabled = False
        Else
            btnHapusOperasional.Visible = True
            cboFilterKategoriOp.SelectedIndex = 0
            cboFilterKategoriOp.Enabled = True
        End If
        sedangMemuatFilter = False

        ModTheme.PasangToolbarResponsif(pnlToolbar, flpFilterKiri, flpTombolAksi)
        MuatDataOperasional()
    End Sub

    Public Sub MuatDataOperasional()
        Try
            Dim kataKunci As String = txtCariOperasional.Text.Trim()
            Dim katFilter As String = If(Not ModSession.IsAdmin(),
                                         "Servis Kendaraan",
                                         If(cboFilterKategoriOp.SelectedIndex > 0, Convert.ToString(cboFilterKategoriOp.SelectedItem), String.Empty))

            Dim dt As DataTable = SupabaseApi.CallRpcDataTable("rpc_daftar_operasional", New Dictionary(Of String, Object) From {
                {"p_cari", kataKunci},
                {"p_kategori", katFilter}
            })
            dgvOperasional.DataSource = dt

            AturKolomGrid()
            PerbaruiStatusTombolAksi()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data operasional:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AturKolomGrid()
        If dgvOperasional.Columns.Contains("expense_id") Then
            dgvOperasional.Columns("expense_id").Visible = False
        End If
        If dgvOperasional.Columns.Contains("vehicle_id") Then
            dgvOperasional.Columns("vehicle_id").Visible = False
        End If
        If dgvOperasional.Columns.Contains("expense_date") Then
            dgvOperasional.Columns("expense_date").HeaderText = "Tanggal"
            dgvOperasional.Columns("expense_date").FillWeight = 85
            ModTheme.AturRataTengahKolom(dgvOperasional, "expense_date")
        End If
        If dgvOperasional.Columns.Contains("expense_category") Then
            dgvOperasional.Columns("expense_category").HeaderText = "Kategori"
            dgvOperasional.Columns("expense_category").FillWeight = 115
            ModTheme.AturRataKiriKolom(dgvOperasional, "expense_category")
        End If
        If dgvOperasional.Columns.Contains("vehicle_info") Then
            dgvOperasional.Columns("vehicle_info").HeaderText = "Unit Kendaraan"
            dgvOperasional.Columns("vehicle_info").FillWeight = 145
            ModTheme.AturRataKiriKolom(dgvOperasional, "vehicle_info")
        End If
        If dgvOperasional.Columns.Contains("title") Then
            dgvOperasional.Columns("title").HeaderText = "Keterangan"
            dgvOperasional.Columns("title").FillWeight = 140
            ModTheme.AturRataKiriKolom(dgvOperasional, "title")
        End If
        If dgvOperasional.Columns.Contains("vendor_or_workshop") Then
            dgvOperasional.Columns("vendor_or_workshop").HeaderText = "Bengkel / Vendor"
            dgvOperasional.Columns("vendor_or_workshop").FillWeight = 120
            ModTheme.AturRataKiriKolom(dgvOperasional, "vendor_or_workshop")
        End If
        If dgvOperasional.Columns.Contains("amount") Then
            dgvOperasional.Columns("amount").HeaderText = "Biaya"
            dgvOperasional.Columns("amount").FillWeight = 100
            ModTheme.AturRataKananKolom(dgvOperasional, "amount")
        End If
        If dgvOperasional.Columns.Contains("maintenance_status") Then
            dgvOperasional.Columns("maintenance_status").HeaderText = "Status"
            dgvOperasional.Columns("maintenance_status").FillWeight = 105
            ModTheme.AturRataTengahKolom(dgvOperasional, "maintenance_status")
        End If
    End Sub

    Private Sub dgvOperasional_SelectionChanged(sender As Object, e As EventArgs) Handles dgvOperasional.SelectionChanged
        PerbaruiStatusTombolAksi()
    End Sub

    Private Sub dgvOperasional_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvOperasional.CellClick
        PerbaruiStatusTombolAksi()
    End Sub

    Private Sub PerbaruiStatusTombolAksi()
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvOperasional)
        If baris Is Nothing OrElse Not dgvOperasional.Columns.Contains("maintenance_status") Then
            ModTheme.AturTombolOutlineSukses(btnSelesaiServis, False)
            ModTheme.AturTombolSoftDanger(btnHapusOperasional, False)
            Return
        End If

        Dim kategori As String = Convert.ToString(baris.Cells("expense_category").Value)
        Dim statusServis As String = Convert.ToString(baris.Cells("maintenance_status").Value)
        Dim bisaDiselesaikan As Boolean = String.Equals(kategori, "Servis Kendaraan", StringComparison.OrdinalIgnoreCase) AndAlso
                                          String.Equals(statusServis, "Dalam Proses", StringComparison.OrdinalIgnoreCase)

        ModTheme.AturTombolSoftDanger(btnHapusOperasional, Not bisaDiselesaikan)
        ModTheme.AturTombolOutlineSukses(btnSelesaiServis, bisaDiselesaikan)
    End Sub

    Private Sub dgvOperasional_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvOperasional.CellFormatting
        If e.RowIndex < 0 OrElse e.Value Is Nothing OrElse IsDBNull(e.Value) Then Return

        Dim namaKolom As String = dgvOperasional.Columns(e.ColumnIndex).Name
        If namaKolom = "expense_date" Then
            e.Value = ModHelper.ToSafeDateTime(e.Value).ToString("dd/MM/yyyy")
            e.FormattingApplied = True
        ElseIf namaKolom = "amount" Then
            Dim nominal As Decimal = ModHelper.ToSafeDecimal(e.Value)
            e.Value = ModHelper.FormatRupiah(nominal)
            e.FormattingApplied = True
        ElseIf namaKolom = "maintenance_status" AndAlso e.CellStyle IsNot Nothing Then
            Dim statusTeks As String = Convert.ToString(e.Value)
            e.CellStyle.Font = ModTheme.FontGridBold

            If String.Equals(statusTeks, "Dalam Proses", StringComparison.OrdinalIgnoreCase) Then
                e.CellStyle.ForeColor = ModTheme.ColorWarning
            ElseIf String.Equals(statusTeks, "Selesai", StringComparison.OrdinalIgnoreCase) Then
                e.CellStyle.ForeColor = ModTheme.ColorSuccess
            End If
        End If
    End Sub

    Private Sub dgvOperasional_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvOperasional.CellPainting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvOperasional.Columns(e.ColumnIndex).Name = "maintenance_status" Then
            ModTheme.GambarPilStatusGrid(dgvOperasional, e)
        End If
    End Sub

    Private Sub txtCariOperasional_TextChanged(sender As Object, e As EventArgs) Handles txtCariOperasional.TextChanged
        If sedangMemuatFilter Then Return
        MuatDataOperasional()
    End Sub

    Private Sub cboFilterKategoriOp_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterKategoriOp.SelectedIndexChanged
        If sedangMemuatFilter Then Return
        MuatDataOperasional()
    End Sub

    Private Sub btnRefreshOperasional_Click(sender As Object, e As EventArgs) Handles btnRefreshOperasional.Click
        MuatDataOperasional()
    End Sub

    Private Sub btnTambahOperasional_Click(sender As Object, e As EventArgs) Handles btnTambahOperasional.Click
        Using dlg As New FrmOperationalDialog()
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDataOperasional()
            End If
        End Using
    End Sub

    Private Sub btnSelesaiServis_Click(sender As Object, e As EventArgs) Handles btnSelesaiServis.Click
        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvOperasional)
        If baris Is Nothing OrElse Not dgvOperasional.Columns.Contains("expense_id") Then
            MessageBox.Show("Pilih catatan servis kendaraan yang berstatus Dalam Proses.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim kategori As String = Convert.ToString(baris.Cells("expense_category").Value)
        Dim statusServis As String = Convert.ToString(baris.Cells("maintenance_status").Value)
        If Not String.Equals(kategori, "Servis Kendaraan", StringComparison.OrdinalIgnoreCase) OrElse
           Not String.Equals(statusServis, "Dalam Proses", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Hanya catatan Servis Kendaraan yang masih Dalam Proses yang dapat diselesaikan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim expenseIdTerpilih As Integer = ModHelper.ToSafeInteger(baris.Cells("expense_id").Value)
        If expenseIdTerpilih <= 0 Then Return

        Dim vehicleIdTerpilih As Integer = ModHelper.ToSafeInteger(baris.Cells("vehicle_id").Value)
        Dim infoUnit As String = Convert.ToString(baris.Cells("vehicle_info").Value)

        Dim konfirmasi As DialogResult = MessageBox.Show(
            $"Tandai servis untuk unit {infoUnit} sebagai Selesai dan kembalikan status kendaraan menjadi Available?",
            "Konfirmasi Selesai Servis",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi <> DialogResult.Yes Then Return

        Try
            Using doc = SupabaseApi.CallRpcObject("rpc_selesai_servis", New Dictionary(Of String, Object) From {
                {"p_expense_id", expenseIdTerpilih},
                {"p_vehicle_id", vehicleIdTerpilih}
            })
            End Using

            MuatDataOperasional()
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui status servis:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnHapusOperasional_Click(sender As Object, e As EventArgs) Handles btnHapusOperasional.Click
        If Not ModSession.IsAdmin() Then Return

        Dim baris As DataGridViewRow = ModHelper.AmbilBarisTerpilih(dgvOperasional)
        If baris Is Nothing OrElse Not dgvOperasional.Columns.Contains("expense_id") Then
            MessageBox.Show("Pilih catatan operasional yang ingin dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim kategori As String = Convert.ToString(baris.Cells("expense_category").Value)
        Dim statusServis As String = Convert.ToString(baris.Cells("maintenance_status").Value)
        If String.Equals(kategori, "Servis Kendaraan", StringComparison.OrdinalIgnoreCase) AndAlso
           String.Equals(statusServis, "Dalam Proses", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Catatan servis yang masih Dalam Proses tidak dapat dihapus. Klik tombol Selesai Servis terlebih dahulu.", "Tidak Dapat Dihapus", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim expenseIdTerpilih As Integer = ModHelper.ToSafeInteger(baris.Cells("expense_id").Value)
        If expenseIdTerpilih <= 0 Then Return
        Dim judulTerpilih As String = Convert.ToString(baris.Cells("title").Value)

        Dim konfirmasi As DialogResult = MessageBox.Show(
            $"Apakah Anda yakin ingin menghapus catatan '{judulTerpilih}'?",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi <> DialogResult.Yes Then Return

        Try
            Using doc = SupabaseApi.CallRpcObject("rpc_hapus_operasional", New Dictionary(Of String, Object) From {
                {"p_expense_id", expenseIdTerpilih}
            })
            End Using
            MuatDataOperasional()
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus data operasional:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
