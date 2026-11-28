Option Strict On
Option Explicit On

Public Module AppConfig
    ' Konfigurasi publik Supabase (Project URL & Publishable Key)
    ' Sesuai standar keamanan: Password PostgreSQL dan secret/service_role key disimpan di luar aplikasi.
    Private Const DefaultProjectUrl As String = "https://qqgrydftaioypdfmbcys.supabase.co"
    Private Const DefaultPublishableKey As String = "sb_publishable_GSlQP2SXsi19bCs9IdPNlA_ScWNu1E7"

    Public ReadOnly Property ProjectUrl As String
        Get
            Dim envUrl As String = Environment.GetEnvironmentVariable("NEXT_PUBLIC_SUPABASE_URL")
            If String.IsNullOrWhiteSpace(envUrl) Then
                envUrl = Environment.GetEnvironmentVariable("SUPABASE_URL")
            End If
            Dim urlAktif As String = If(String.IsNullOrWhiteSpace(envUrl), DefaultProjectUrl, envUrl.Trim())
            Return urlAktif.TrimEnd("/"c)
        End Get
    End Property

    Public ReadOnly Property PublishableKey As String
        Get
            Dim envKey As String = Environment.GetEnvironmentVariable("NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY")
            If String.IsNullOrWhiteSpace(envKey) Then
                envKey = Environment.GetEnvironmentVariable("SUPABASE_PUBLISHABLE_KEY")
            End If
            Return If(String.IsNullOrWhiteSpace(envKey), DefaultPublishableKey, envKey.Trim())
        End Get
    End Property

    Public Function IsConfigured() As Boolean
        Return Not String.IsNullOrWhiteSpace(ProjectUrl) AndAlso
               Not String.IsNullOrWhiteSpace(PublishableKey) AndAlso
               ProjectUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
    End Function
End Module

