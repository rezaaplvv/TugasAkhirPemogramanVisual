Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports FontAwesome.Sharp

Public Class RoundedButton
    Inherits IconButton

    Private radiusSudut As Integer = 8
    Private warnaBorder As Color = Color.Transparent
    Private tebalBorder As Integer = 0

    Public Sub New()
        MyBase.New()
        Me.DoubleBuffered = True
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Me.FlatStyle = FlatStyle.Flat
        Me.FlatAppearance.BorderSize = 0
    End Sub

    <Category("RentFlow UI")>
    <DefaultValue(8)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property CornerRadius As Integer
        Get
            Return radiusSudut
        End Get
        Set(value As Integer)
            radiusSudut = Math.Max(0, value)
            Me.Invalidate()
        End Set
    End Property

    <Category("RentFlow UI")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property BorderColor As Color
        Get
            Return warnaBorder
        End Get
        Set(value As Color)
            warnaBorder = value
            Me.Invalidate()
        End Set
    End Property

    <Category("RentFlow UI")>
    <DefaultValue(0)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property BorderThickness As Integer
        Get
            Return tebalBorder
        End Get
        Set(value As Integer)
            tebalBorder = Math.Max(0, value)
            Me.Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(pevent As PaintEventArgs)
        MyBase.OnPaint(pevent)

        If radiusSudut <= 0 AndAlso tebalBorder <= 0 Then Return

        Dim g As Graphics = pevent.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim rectTombol As New RectangleF(0.0F, 0.0F, CSng(Math.Max(1, Me.Width - 1)), CSng(Math.Max(1, Me.Height - 1)))
        Dim rectLuar As New RectangleF(-1.0F, -1.0F, CSng(Me.Width + 2), CSng(Me.Height + 2))
        Dim warnaInduk As Color = If(Me.Parent IsNot Nothing, Me.Parent.BackColor, Color.White)

        Using pathSudut As GraphicsPath = ModTheme.BuatPathMembulat(rectTombol, CSng(radiusSudut)),
              pathMasker As New GraphicsPath(FillMode.Alternate)
            pathMasker.AddRectangle(rectLuar)
            pathMasker.AddPath(pathSudut, False)

            Using kuasMasker As New SolidBrush(warnaInduk)
                g.FillPath(kuasMasker, pathMasker)
            End Using

            If tebalBorder > 0 Then
                Using penaBorder As New Pen(warnaBorder, CSng(tebalBorder))
                    g.DrawPath(penaBorder, pathSudut)
                End Using
            End If
        End Using
    End Sub
End Class

