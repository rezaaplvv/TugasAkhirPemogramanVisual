Option Strict On
Option Explicit On

Public Module ModSession
    Public userId As Integer = 0
    Public authUserId As String = String.Empty
    Public username As String = String.Empty
    Public email As String = String.Empty
    Public fullName As String = String.Empty
    Public role As String = String.Empty
    Public accessToken As String = String.Empty
    Public refreshToken As String = String.Empty

    Public Function IsAdmin() As Boolean
        Return String.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Function IsAuthenticated() As Boolean
        Return userId > 0 AndAlso Not String.IsNullOrWhiteSpace(accessToken)
    End Function

    Public Sub ClearSession()
        userId = 0
        authUserId = String.Empty
        username = String.Empty
        email = String.Empty
        fullName = String.Empty
        role = String.Empty
        accessToken = String.Empty
        refreshToken = String.Empty
    End Sub
End Module
