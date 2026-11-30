Option Strict On
Option Explicit On

Imports System.Data
Imports System.Globalization
Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Text.Json

Public Module SupabaseApi
    Private ReadOnly httpClient As HttpClient = BuatHttpClient()

    Private ReadOnly kolomInteger As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        "user_id", "vehicle_id", "customer_id", "driver_id", "promo_id", "rental_id",
        "payment_id", "return_id", "expense_id", "manufacture_year", "min_duration_days",
        "duration_days", "late_days", "total_rentals", "total_unit", "tersedia",
        "disewa", "perawatan", "tahun", "bulan", "jumlah_pemasukan", "jumlah_pengeluaran",
        "rental_count", "expense_count"
    }

    Private ReadOnly kolomDecimal As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        "daily_rate", "late_fee_per_day", "driver_fee_per_day", "discount_value",
        "discount_amount", "daily_rate_snapshot", "total_rent_cost", "dp_paid",
        "remaining_balance", "total_paid_actual", "amount", "late_fee", "damage_fee",
        "final_settled_amount", "bulan_ini", "bulan_lalu", "total",
        "total_pemasukan", "total_pengeluaran"
    }

    Private ReadOnly kolomBoolean As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        "is_active", "deleted", "success"
    }

    Private ReadOnly kolomTanggal As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        "start_date", "end_date", "valid_from", "valid_until", "actual_return_date",
        "expense_date", "report_date", "payment_date", "created_at", "last_rental_date"
    }

    Private ReadOnly skemaKolomRpc As New Dictionary(Of String, String())(StringComparer.OrdinalIgnoreCase) From {
        {"rpc_get_profil_saya", New String() {"user_id", "username", "email", "full_name", "role", "is_active"}},
        {"rpc_daftar_users", New String() {"user_id", "username", "email", "full_name", "role", "status_text", "is_active", "created_at"}},
        {"rpc_detail_user", New String() {"user_id", "username", "email", "full_name", "role", "is_active", "auth_user_id"}},
        {"rpc_dashboard_statistik", New String() {"total_unit", "tersedia", "disewa", "perawatan", "bulan_ini", "bulan_lalu"}},
        {"rpc_dashboard_grafik", New String() {"tahun", "bulan", "total"}},
        {"rpc_dashboard_transaksi_aktif", New String() {"rental_id", "rental_code", "customer_name", "vehicle_info", "start_date", "end_date", "remaining_balance", "status"}},
        {"rpc_daftar_kendaraan", New String() {"vehicle_id", "plate_number", "unit_name", "category", "daily_rate", "status"}},
        {"rpc_detail_kendaraan", New String() {"plate_number", "brand", "model", "category", "manufacture_year", "transmission", "daily_rate", "late_fee_per_day", "status", "notes", "image_base64"}},
        {"rpc_riwayat_kendaraan", New String() {"rental_code", "info_relasi", "periode", "end_date", "total_rent_cost", "remaining_balance", "status"}},
        {"rpc_daftar_pelanggan", New String() {"customer_id", "full_name", "phone_number", "email", "address", "total_rentals", "last_rental_date"}},
        {"rpc_detail_pelanggan", New String() {"full_name", "phone_number", "email", "address", "total_rentals", "last_rental_date"}},
        {"rpc_riwayat_pelanggan", New String() {"rental_code", "info_relasi", "periode", "end_date", "total_rent_cost", "remaining_balance", "status"}},
        {"rpc_daftar_sopir", New String() {"driver_id", "full_name", "phone_number", "license_number", "daily_rate", "status", "notes"}},
        {"rpc_detail_sopir", New String() {"full_name", "phone_number", "license_number", "daily_rate", "status", "notes"}},
        {"rpc_riwayat_sopir", New String() {"rental_code", "info_relasi", "periode", "end_date", "total_rent_cost", "remaining_balance", "status"}},
        {"rpc_daftar_promo", New String() {"promo_id", "promo_code", "title", "discount_type", "discount_value", "min_duration_days", "valid_period", "status_text", "is_active"}},
        {"rpc_detail_promo", New String() {"promo_code", "title", "discount_type", "discount_value", "min_duration_days", "valid_from", "valid_until", "is_active", "notes"}},
        {"rpc_cek_kode_promo", New String() {"promo_code", "title", "discount_type", "discount_value", "min_duration_days", "valid_from", "valid_until", "is_active"}},
        {"rpc_daftar_transaksi", New String() {"rental_id", "rental_code", "customer_name", "vehicle_info", "driver_info", "start_date", "end_date", "rental_period", "total_rent_cost", "remaining_balance", "status"}},
        {"rpc_dropdown_pelanggan", New String() {"customer_id", "full_name", "phone_number", "display_name"}},
        {"rpc_kendaraan_tersedia_tanggal", New String() {"vehicle_id", "plate_number", "brand", "model", "daily_rate", "status"}},
        {"rpc_sopir_tersedia_tanggal", New String() {"driver_id", "full_name", "license_number", "daily_rate", "status"}},
        {"rpc_cek_bentrok_kendaraan", New String() {"rental_code", "start_date", "end_date"}},
        {"rpc_cek_bentrok_sopir", New String() {"rental_code", "start_date", "end_date"}},
        {"rpc_detail_perpanjang_sewa", New String() {"rental_id", "rental_code", "vehicle_id", "driver_id", "start_date", "end_date", "duration_days", "daily_rate_snapshot", "driver_fee_per_day", "total_rent_cost", "remaining_balance", "status", "notes", "full_name", "plate_number", "brand", "model", "driver_name"}},
        {"rpc_detail_pengembalian_sewa", New String() {"rental_id", "rental_code", "vehicle_id", "driver_id", "end_date", "remaining_balance", "full_name", "phone_number", "collateral_type", "plate_number", "brand", "model", "late_fee_per_day"}},
        {"rpc_detail_pembayaran_sewa", New String() {"rental_code", "total_rent_cost", "dp_paid", "total_paid_actual", "remaining_balance", "status", "full_name", "plate_number", "brand", "model"}},
        {"rpc_riwayat_pembayaran_sewa", New String() {"payment_date", "payment_type", "payment_method", "amount", "officer_name", "notes"}},
        {"rpc_detail_cetak_struk", New String() {"rental_code", "start_date", "end_date", "duration_days", "daily_rate_snapshot", "driver_fee_per_day", "driver_name", "promo_code", "discount_amount", "total_rent_cost", "dp_paid", "remaining_balance", "status", "notes", "total_paid_actual", "customer_name", "collateral_type", "phone_number", "customer_address", "plate_number", "brand", "model", "category", "manufacture_year", "transmission", "late_fee_per_day", "officer_name", "return_id", "actual_return_date", "late_days", "late_fee", "damage_fee", "vehicle_condition", "final_settled_amount"}},
        {"rpc_detail_whatsapp_sewa", New String() {"rental_code", "start_date", "end_date", "total_rent_cost", "dp_paid", "remaining_balance", "status", "full_name", "phone_number", "plate_number", "brand", "model"}},
        {"rpc_jadwal_armada_unit", New String() {"vehicle_id", "plate_number", "unit_name", "category", "status"}},
        {"rpc_jadwal_armada_blok", New String() {"rental_id", "vehicle_id", "rental_code", "customer_name", "vehicle_label", "start_date", "end_date", "remaining_balance", "status"}},
        {"rpc_detail_jadwal_sewa", New String() {"rental_id", "rental_code", "start_date", "end_date", "duration_days", "total_rent_cost", "remaining_balance", "status", "notes", "promo_code", "discount_amount", "driver_fee_per_day", "driver_name", "total_paid_actual", "full_name", "phone_number", "plate_number", "brand", "model"}},
        {"rpc_info_maintenance_unit", New String() {"title", "bengkel", "expense_date", "notes"}},
        {"rpc_daftar_operasional", New String() {"expense_id", "vehicle_id", "expense_date", "expense_category", "vehicle_info", "title", "vendor_or_workshop", "amount", "maintenance_status"}},
        {"rpc_dropdown_kendaraan_operasional", New String() {"vehicle_id", "display_name"}},
        {"rpc_ringkasan_laporan", New String() {"total_pemasukan", "jumlah_pemasukan", "total_pengeluaran", "jumlah_pengeluaran"}}
    }

    Private Function BuatHttpClient() As HttpClient
        Dim client As New HttpClient() With {
            .Timeout = TimeSpan.FromSeconds(30)
        }
        client.DefaultRequestHeaders.Accept.Clear()
        client.DefaultRequestHeaders.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))
        Return client
    End Function

    Public Function NormalisasiEmailLogin(input As String) As String
        Dim bersih As String = If(input, String.Empty).Trim().ToLowerInvariant()
        If String.IsNullOrEmpty(bersih) Then Return String.Empty
        If Not bersih.Contains("@"c) Then
            Return bersih & "@rentflow.com"
        End If
        Return bersih
    End Function

    Public Sub LoginDenganEmailAtauUsername(inputEmailAtauUsername As String, password As String)
        If Not AppConfig.IsConfigured() Then
            Throw New InvalidOperationException("Konfigurasi Project URL atau Publishable Key Supabase belum diatur di AppConfig.vb.")
        End If

        Dim emailLogin As String = NormalisasiEmailLogin(inputEmailAtauUsername)
        Dim urlAuth As String = $"{AppConfig.ProjectUrl}/auth/v1/token?grant_type=password"
        Dim payload As New Dictionary(Of String, Object) From {
            {"email", emailLogin},
            {"password", password}
        }

        Dim jsonResp As String = KirimRequestJson(HttpMethod.Post, urlAuth, payload, gunakanTokenSesi:=False)
        Dim tokenAkses As String = String.Empty
        Dim tokenRefresh As String = String.Empty
        Dim uidAuth As String = String.Empty

        Using doc As JsonDocument = JsonDocument.Parse(jsonResp)
            Dim root As JsonElement = doc.RootElement
            Dim elToken As JsonElement
            If root.TryGetProperty("access_token", elToken) AndAlso elToken.ValueKind = JsonValueKind.String Then
                tokenAkses = elToken.GetString()
            End If
            Dim elRefresh As JsonElement
            If root.TryGetProperty("refresh_token", elRefresh) AndAlso elRefresh.ValueKind = JsonValueKind.String Then
                tokenRefresh = elRefresh.GetString()
            End If
            Dim elUser As JsonElement
            If root.TryGetProperty("user", elUser) AndAlso elUser.ValueKind = JsonValueKind.Object Then
                Dim elId As JsonElement
                If elUser.TryGetProperty("id", elId) AndAlso elId.ValueKind = JsonValueKind.String Then
                    uidAuth = elId.GetString()
                End If
            End If
        End Using

        If String.IsNullOrWhiteSpace(tokenAkses) Then
            Throw New UnauthorizedAccessException("Autentikasi gagal: token sesi tidak diterima dari Supabase Auth.")
        End If

        ModSession.accessToken = tokenAkses
        ModSession.refreshToken = If(tokenRefresh, String.Empty)
        ModSession.authUserId = If(uidAuth, String.Empty)

        Dim dtProfil As DataTable = CallRpcDataTable("rpc_get_profil_saya")
        If dtProfil.Rows.Count = 0 Then
            LogoutSesi()
            Throw New UnauthorizedAccessException("Profil pengguna belum terdaftar di tabel aplikasi. Pastikan skrip siapkan-database-rls.sql sudah dijalankan.")
        End If

        Dim row As DataRow = dtProfil.Rows(0)
        Dim aktif As Boolean = Convert.ToBoolean(row("is_active"))
        If Not aktif Then
            LogoutSesi()
            Throw New UnauthorizedAccessException("Akun ini sedang dinonaktifkan oleh Administrator.")
        End If

        ModSession.userId = ModHelper.ToSafeInteger(row("user_id"))
        ModSession.username = Convert.ToString(row("username"))
        ModSession.email = Convert.ToString(row("email"))
        ModSession.fullName = Convert.ToString(row("full_name"))
        ModSession.role = Convert.ToString(row("role"))
    End Sub

    Public Sub LogoutSesi()
        Try
            If Not String.IsNullOrWhiteSpace(ModSession.accessToken) Then
                Dim urlLogout As String = $"{AppConfig.ProjectUrl}/auth/v1/logout"
                Using req As New HttpRequestMessage(HttpMethod.Post, urlLogout)
                    PasangHeaderStandar(req, gunakanTokenSesi:=True)
                    Using resp As HttpResponseMessage = httpClient.SendAsync(req).GetAwaiter().GetResult()
                    End Using
                End Using
            End If
        Catch
        Finally
            ModSession.ClearSession()
        End Try
    End Sub

    Public Function CallRpcDataTable(namaRpc As String, Optional parameter As Dictionary(Of String, Object) = Nothing) As DataTable
        Dim url As String = $"{AppConfig.ProjectUrl}/rest/v1/rpc/{namaRpc}"
        Dim payload As Object = If(parameter IsNot Nothing, CObj(parameter), New Dictionary(Of String, Object)())
        Dim jsonResp As String = KirimRequestJson(HttpMethod.Post, url, payload, gunakanTokenSesi:=True)
        Return KonversiJsonKeDataTable(jsonResp, namaRpc, parameter)
    End Function

    Public Function CallRpcObject(namaRpc As String, Optional parameter As Dictionary(Of String, Object) = Nothing) As JsonDocument
        Dim url As String = $"{AppConfig.ProjectUrl}/rest/v1/rpc/{namaRpc}"
        Dim payload As Object = If(parameter IsNot Nothing, CObj(parameter), New Dictionary(Of String, Object)())
        Dim jsonResp As String = KirimRequestJson(HttpMethod.Post, url, payload, gunakanTokenSesi:=True)
        If String.IsNullOrWhiteSpace(jsonResp) Then
            Return JsonDocument.Parse("{}")
        End If
        Return JsonDocument.Parse(jsonResp)
    End Function

    Public Function CallRpcInteger(namaRpc As String, Optional parameter As Dictionary(Of String, Object) = Nothing) As Integer
        Using doc As JsonDocument = CallRpcObject(namaRpc, parameter)
            Dim root As JsonElement = doc.RootElement
            If root.ValueKind = JsonValueKind.Number Then
                Dim nilai As Integer = 0
                If root.TryGetInt32(nilai) Then Return nilai
            ElseIf root.ValueKind = JsonValueKind.String Then
                Dim nilai As Integer = 0
                If Integer.TryParse(root.GetString(), nilai) Then Return nilai
            End If
            Return 0
        End Using
    End Function

    Public Sub AdminKelolaUser(
        userId As Integer,
        username As String,
        email As String,
        fullName As String,
        role As String,
        isActive As Boolean,
        passwordBaru As String
    )
        Dim emailFinal As String = NormalisasiEmailLogin(If(String.IsNullOrWhiteSpace(email), username, email))
        Dim payloadEdge As New Dictionary(Of String, Object) From {
            {"action", If(userId <= 0, "create_user", "update_user")},
            {"user_id", userId},
            {"username", username.Trim()},
            {"email", emailFinal},
            {"full_name", fullName.Trim()},
            {"role", role},
            {"is_active", isActive},
            {"password", If(passwordBaru, String.Empty)}
        }

        Dim urlEdge As String = $"{AppConfig.ProjectUrl}/functions/v1/manage-users"
        Try
            KirimRequestJson(HttpMethod.Post, urlEdge, payloadEdge, gunakanTokenSesi:=True)
            Return
        Catch ex As WebExceptionWhenEdgeMissing
            ' Fallback jika Edge Function manage-users belum di-deploy di project Supabase:
            ' Untuk tambah user baru gunakan /auth/v1/signup + RPC Admin, untuk edit profil gunakan RPC Admin.
            FallbackKelolaUserTanpaEdge(userId, username.Trim(), emailFinal, fullName.Trim(), role, isActive, passwordBaru)
        End Try
    End Sub

    Private Sub FallbackKelolaUserTanpaEdge(
        userId As Integer,
        username As String,
        email As String,
        fullName As String,
        role As String,
        isActive As Boolean,
        passwordBaru As String
    )
        Dim authUidBaru As Object = Nothing

        If userId <= 0 Then
            Dim urlSignUp As String = $"{AppConfig.ProjectUrl}/auth/v1/signup"
            Dim meta As New Dictionary(Of String, Object) From {
                {"username", username},
                {"full_name", fullName},
                {"role", role},
                {"is_active", isActive},
                {"created_by_admin", True}
            }
            Dim payloadSignUp As New Dictionary(Of String, Object) From {
                {"email", email},
                {"password", passwordBaru},
                {"data", meta}
            }

            Dim respSignUp As String = KirimRequestJson(HttpMethod.Post, urlSignUp, payloadSignUp, gunakanTokenSesi:=False)
            Using doc As JsonDocument = JsonDocument.Parse(respSignUp)
                Dim root As JsonElement = doc.RootElement
                Dim elUser As JsonElement
                Dim elId As JsonElement
                If root.TryGetProperty("user", elUser) AndAlso elUser.ValueKind = JsonValueKind.Object AndAlso
                   elUser.TryGetProperty("id", elId) AndAlso elId.ValueKind = JsonValueKind.String Then
                    authUidBaru = elId.GetString()
                ElseIf root.TryGetProperty("id", elId) AndAlso elId.ValueKind = JsonValueKind.String Then
                    authUidBaru = elId.GetString()
                End If
            End Using
        ElseIf Not String.IsNullOrWhiteSpace(passwordBaru) Then
            Throw New InvalidOperationException(
                "Untuk mengubah password akun pengguna lain dari aplikasi, silakan deploy Edge Function 'manage-users' di Supabase Dashboard (atau ubah password lewat Authentication -> Users)."
            )
        End If

        Dim paramsRpc As New Dictionary(Of String, Object) From {
            {"p_user_id", userId},
            {"p_auth_user_id", authUidBaru},
            {"p_username", username},
            {"p_email", email},
            {"p_full_name", fullName},
            {"p_role", role},
            {"p_is_active", isActive}
        }
        Using doc As JsonDocument = CallRpcObject("rpc_simpan_profil_user", paramsRpc)
        End Using
    End Sub

    Private Class WebExceptionWhenEdgeMissing
        Inherits Exception
        Public Sub New(message As String)
            MyBase.New(message)
        End Sub
    End Class

    Private Sub PasangHeaderStandar(req As HttpRequestMessage, gunakanTokenSesi As Boolean)
        req.Headers.Remove("apikey")
        req.Headers.Add("apikey", AppConfig.PublishableKey)

        Dim bearer As String = If(gunakanTokenSesi AndAlso Not String.IsNullOrWhiteSpace(ModSession.accessToken),
                                  ModSession.accessToken,
                                  AppConfig.PublishableKey)
        req.Headers.Authorization = New AuthenticationHeaderValue("Bearer", bearer)
    End Sub

    Private Function KirimRequestJson(
        metode As HttpMethod,
        url As String,
        payload As Object,
        gunakanTokenSesi As Boolean
    ) As String
        Using req As New HttpRequestMessage(metode, url)
            PasangHeaderStandar(req, gunakanTokenSesi)

            If payload IsNot Nothing Then
                Dim jsonBody As String = JsonSerializer.Serialize(payload)
                req.Content = New StringContent(jsonBody, Encoding.UTF8, "application/json")
            End If

            Using resp As HttpResponseMessage = httpClient.SendAsync(req).GetAwaiter().GetResult()
                Dim isi As String = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult()
                If resp.IsSuccessStatusCode Then
                    Return isi
                End If

                If resp.StatusCode = HttpStatusCode.NotFound AndAlso url.Contains("/functions/v1/manage-users", StringComparison.OrdinalIgnoreCase) Then
                    Throw New WebExceptionWhenEdgeMissing("Edge Function manage-users belum tersedia.")
                End If

                Dim pesanError As String = EkstrakPesanErrorJson(isi, resp.StatusCode)
                Throw New InvalidOperationException(pesanError)
            End Using
        End Using
    End Function

    Private Function EkstrakPesanErrorJson(isiJson As String, kodeHttp As HttpStatusCode) As String
        If Not String.IsNullOrWhiteSpace(isiJson) Then
            Try
                Using doc As JsonDocument = JsonDocument.Parse(isiJson)
                    Dim root As JsonElement = doc.RootElement
                    If root.ValueKind = JsonValueKind.Object Then
                        Dim daftarKunci As String() = {"message", "error_description", "msg", "error", "details", "hint"}
                        For Each kunci As String In daftarKunci
                            Dim el As JsonElement
                            If root.TryGetProperty(kunci, el) AndAlso el.ValueKind = JsonValueKind.String Then
                                Dim teks As String = el.GetString()
                                If Not String.IsNullOrWhiteSpace(teks) Then
                                    Return BersihkanPesanError(teks)
                                End If
                            End If
                        Next
                    End If
                End Using
            Catch
            End Try
        End If

        Return $"Permintaan ke server Supabase gagal (HTTP {CInt(kodeHttp)})."
    End Function

    Private Function BersihkanPesanError(pesan As String) As String
        If String.IsNullOrWhiteSpace(pesan) Then Return "Terjadi kesalahan pada server Supabase."
        Dim bersih As String = pesan.Trim()
        If bersih.Equals("Invalid login credentials", StringComparison.OrdinalIgnoreCase) Then
            Return "Email/username atau password tidak sesuai."
        ElseIf bersih.Equals("Email not confirmed", StringComparison.OrdinalIgnoreCase) Then
            Return "Email akun belum dikonfirmasi di Supabase Authentication."
        End If
        Return bersih
    End Function

    Private Function KonversiJsonKeDataTable(
        json As String,
        Optional namaRpc As String = "",
        Optional parameter As Dictionary(Of String, Object) = Nothing
    ) As DataTable
        Dim dt As New DataTable()
        PastikanKolomDefaultRpc(dt, namaRpc, parameter)
        If String.IsNullOrWhiteSpace(json) Then Return dt

        Using doc As JsonDocument = JsonDocument.Parse(json)
            Dim root As JsonElement = doc.RootElement

            If root.ValueKind = JsonValueKind.Array Then
                For Each item As JsonElement In root.EnumerateArray()
                    If item.ValueKind = JsonValueKind.Object Then
                        PastikanKolomDataTable(dt, item)
                    End If
                Next

                For Each item As JsonElement In root.EnumerateArray()
                    If item.ValueKind = JsonValueKind.Object Then
                        TambahBarisDataTable(dt, item)
                    End If
                Next
            ElseIf root.ValueKind = JsonValueKind.Object Then
                PastikanKolomDataTable(dt, root)
                TambahBarisDataTable(dt, root)
            End If
        End Using

        Return dt
    End Function

    Private Sub PastikanKolomDefaultRpc(
        dt As DataTable,
        namaRpc As String,
        parameter As Dictionary(Of String, Object)
    )
        If String.IsNullOrWhiteSpace(namaRpc) Then Return

        Dim daftarKolom As String() = Nothing
        If String.Equals(namaRpc, "rpc_tabel_laporan", StringComparison.OrdinalIgnoreCase) Then
            Dim jenis As String = String.Empty
            If parameter IsNot Nothing AndAlso parameter.ContainsKey("p_jenis") AndAlso parameter("p_jenis") IsNot Nothing Then
                jenis = Convert.ToString(parameter("p_jenis"))
            End If
            If String.Equals(jenis, "Rekap Pengeluaran & Servis", StringComparison.OrdinalIgnoreCase) Then
                daftarKolom = New String() {"report_date", "expense_category", "vehicle_info", "title", "vendor_or_workshop", "amount"}
            ElseIf String.Equals(jenis, "Rekap Keterlambatan & Denda", StringComparison.OrdinalIgnoreCase) Then
                daftarKolom = New String() {"report_date", "rental_code", "customer_name", "vehicle_info", "late_days", "late_fee", "damage_fee", "final_settled_amount"}
            Else
                daftarKolom = New String() {"report_date", "rental_code", "customer_name", "vehicle_info", "payment_type", "payment_method", "amount"}
            End If
        Else
            skemaKolomRpc.TryGetValue(namaRpc, daftarKolom)
        End If

        If daftarKolom Is Nothing Then Return
        For Each colName As String In daftarKolom
            If Not dt.Columns.Contains(colName) Then
                dt.Columns.Add(colName, TentukanTipeKolomDariNama(colName))
            End If
        Next
    End Sub

    Private Function TentukanTipeKolomDariNama(namaKolom As String) As Type
        If kolomInteger.Contains(namaKolom) Then Return GetType(Integer)
        If kolomDecimal.Contains(namaKolom) Then Return GetType(Decimal)
        If kolomBoolean.Contains(namaKolom) Then Return GetType(Boolean)
        If kolomTanggal.Contains(namaKolom) Then Return GetType(DateTime)
        Return GetType(String)
    End Function

    Private Sub PastikanKolomDataTable(dt As DataTable, obj As JsonElement)
        For Each prop As JsonProperty In obj.EnumerateObject()
            If Not dt.Columns.Contains(prop.Name) Then
                Dim tipe As Type = TentukanTipeKolom(prop.Name, prop.Value)
                dt.Columns.Add(prop.Name, tipe)
            End If
        Next
    End Sub

    Private Function TentukanTipeKolom(namaKolom As String, contohNilai As JsonElement) As Type
        If kolomInteger.Contains(namaKolom) Then Return GetType(Integer)
        If kolomDecimal.Contains(namaKolom) Then Return GetType(Decimal)
        If kolomBoolean.Contains(namaKolom) Then Return GetType(Boolean)
        If kolomTanggal.Contains(namaKolom) Then Return GetType(DateTime)

        Select Case contohNilai.ValueKind
            Case JsonValueKind.True, JsonValueKind.False
                Return GetType(Boolean)
            Case JsonValueKind.Number
                Dim intVal As Integer
                If contohNilai.TryGetInt32(intVal) Then
                    Return GetType(Integer)
                End If
                Return GetType(Decimal)
            Case Else
                Return GetType(String)
        End Select
    End Function

    Private Sub TambahBarisDataTable(dt As DataTable, obj As JsonElement)
        Dim row As DataRow = dt.NewRow()
        For Each prop As JsonProperty In obj.EnumerateObject()
            If Not dt.Columns.Contains(prop.Name) Then Continue For

            Dim col As DataColumn = dt.Columns(prop.Name)
            Dim val As JsonElement = prop.Value

            If val.ValueKind = JsonValueKind.Null OrElse val.ValueKind = JsonValueKind.Undefined Then
                row(prop.Name) = DBNull.Value
                Continue For
            End If

            Try
                If col.DataType Is GetType(Integer) Then
                    If val.ValueKind = JsonValueKind.Number Then
                        row(prop.Name) = val.GetInt32()
                    Else
                        Dim parsed As Integer = 0
                        Integer.TryParse(val.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, parsed)
                        row(prop.Name) = parsed
                    End If
                ElseIf col.DataType Is GetType(Decimal) Then
                    If val.ValueKind = JsonValueKind.Number Then
                        row(prop.Name) = val.GetDecimal()
                    Else
                        Dim parsed As Decimal = 0D
                        Decimal.TryParse(val.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, parsed)
                        row(prop.Name) = parsed
                    End If
                ElseIf col.DataType Is GetType(Boolean) Then
                    If val.ValueKind = JsonValueKind.True Then
                        row(prop.Name) = True
                    ElseIf val.ValueKind = JsonValueKind.False Then
                        row(prop.Name) = False
                    Else
                        Dim parsed As Boolean = False
                        Boolean.TryParse(val.ToString(), parsed)
                        row(prop.Name) = parsed
                    End If
                ElseIf col.DataType Is GetType(DateTime) Then
                    Dim teksTgl As String = val.ToString()
                    Dim parsedTgl As DateTime
                    If DateTime.TryParse(teksTgl, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, parsedTgl) Then
                        row(prop.Name) = parsedTgl
                    Else
                        row(prop.Name) = DBNull.Value
                    End If
                Else
                    row(prop.Name) = If(val.ValueKind = JsonValueKind.String, val.GetString(), val.ToString())
                End If
            Catch
                row(prop.Name) = DBNull.Value
            End Try
        Next
        dt.Rows.Add(row)
    End Sub
End Module

