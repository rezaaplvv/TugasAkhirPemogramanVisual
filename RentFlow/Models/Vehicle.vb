Option Strict On
Option Explicit On

Public Class Vehicle
    Public Property VehicleId As Integer
    Public Property PlateNumber As String = String.Empty
    Public Property Brand As String = String.Empty
    Public Property Model As String = String.Empty
    Public Property Category As String = String.Empty
    Public Property ManufactureYear As Integer
    Public Property Transmission As String = "Manual"
    Public Property DailyRate As Decimal
    Public Property LateFeePerDay As Decimal
    Public Property Status As String = "Available"
    Public Property Notes As String = String.Empty
    Public Property ImageBase64 As String = String.Empty
    Public Property CreatedAt As DateTime = DateTime.Now
End Class
