Option Strict On
Option Explicit On

Public Class Customer
    Public Property CustomerId As Integer
    Public Property IdentityNumber As String = String.Empty
    Public Property FullName As String = String.Empty
    Public Property PhoneNumber As String = String.Empty
    Public Property Email As String = String.Empty
    Public Property Address As String = String.Empty
    Public Property IdCardBase64 As String = String.Empty
    Public Property CreatedAt As DateTime = DateTime.Now
End Class
