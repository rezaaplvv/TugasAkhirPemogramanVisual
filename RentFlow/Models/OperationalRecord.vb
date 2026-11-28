Option Strict On
Option Explicit On

Public Class OperationalRecord
    Public Property ExpenseId As Integer
    Public Property VehicleId As Nullable(Of Integer)
    Public Property UserId As Integer
    Public Property ExpenseCategory As String = "Servis Kendaraan"
    Public Property Title As String = String.Empty
    Public Property VendorOrWorkshop As String = String.Empty
    Public Property Amount As Decimal
    Public Property ExpenseDate As DateTime = DateTime.Today
    Public Property MaintenanceStatus As String = "Dalam Proses"
    Public Property Notes As String = String.Empty
    Public Property CreatedAt As DateTime = DateTime.Now

    ' Properti tampilan tambahan untuk hasil JOIN dengan tabel vehicles
    Public Property PlateNumber As String = String.Empty
End Class

