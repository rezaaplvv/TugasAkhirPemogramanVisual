Option Strict On
Option Explicit On

Public Class RentalItem
    Public Property RentalId As Integer
    Public Property RentalCode As String = String.Empty
    Public Property CustomerId As Integer
    Public Property VehicleId As Integer
    Public Property UserId As Integer
    Public Property StartDate As DateTime = DateTime.Today
    Public Property EndDate As DateTime = DateTime.Today
    Public Property DurationDays As Integer
    Public Property DailyRateSnapshot As Decimal
    Public Property TotalRentCost As Decimal
    Public Property DpPaid As Decimal
    Public Property RemainingBalance As Decimal
    Public Property Status As String = "Reserved"
    Public Property Notes As String = String.Empty
    Public Property CreatedAt As DateTime = DateTime.Now

    ' Properti tampilan tambahan untuk hasil JOIN
    Public Property CustomerName As String = String.Empty
    Public Property PlateNumber As String = String.Empty
    Public Property VehicleName As String = String.Empty
End Class

