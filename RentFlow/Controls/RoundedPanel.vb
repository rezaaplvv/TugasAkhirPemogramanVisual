Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class RoundedPanel
    Inherits Panel

    Private radiusSudut As Integer = 12
    Private warnaBorder As Color = Color.FromArgb(229, 216, 198)
    Private tebalBorder As Integer = 1
    Private warnaAksenKiri As Color = Color.FromArgb(201, 75, 39)
    Private lebarAksenKiri As Integer = 0

    Public Sub New()
        MyBase.New()
        Me.DoubleBuffered = True
        Me.SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Me.UpdateStyles()
        Me.BorderStyle = BorderStyle.None
        Me.BackColor = Color.White
    End Sub

    <Category("RentFlow UI")>
    <DefaultValue(12)>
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
    <DefaultValue(1)>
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

    <Category("RentFlow UI")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property AccentLeftColor As Color
        Get
            Return warnaAksenKiri
        End Get
        Set(value As Color)
            warnaAksenKiri = value
            Me.Invalidate()
        End Set
    End Property

    <Category("RentFlow UI")>
    <DefaultValue(0)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property AccentLeftWidth As Integer
        Get
            Return lebarAksenKiri
        End Get
        Set(value As Integer)
            lebarAksenKiri = Math.Max(0, value)
            Me.Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        Dim warnaLatarInduk As Color = If(Me.Parent IsNot Nothing, Me.Parent.BackColor, ModTheme.ColorBackground)
        Using kuasInduk As New SolidBrush(warnaLatarInduk)
            e.Graphics.FillRectangle(kuasInduk, Me.ClientRectangle)
        End Using
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim rectLatar As New RectangleF(0.0F, 0.0F, CSng(Math.Max(1, Me.Width - 1)), CSng(Math.Max(1, Me.Height - 1)))

        Using pathKartu As GraphicsPath = ModTheme.BuatPathMembulat(rectLatar, CSng(radiusSudut))
            Using kuasKartu As New SolidBrush(Me.BackColor)
                g.FillPath(kuasKartu, pathKartu)
            End Using

            If lebarAksenKiri > 0 Then
                Dim clipLama As Region = g.Clip.Clone()
                Try
                    g.SetClip(pathKartu, CombineMode.Intersect)
                    Using kuasAksen As New SolidBrush(warnaAksenKiri)
                        g.FillRectangle(kuasAksen, 0, 0, lebarAksenKiri, Me.Height)
                    End Using
                Finally
                    g.Clip = clipLama
                    clipLama.Dispose()
                End Try
            End If

            If tebalBorder > 0 Then
                Using penaBorder As New Pen(warnaBorder, CSng(tebalBorder))
                    g.DrawPath(penaBorder, pathKartu)
                End Using
            End If
        End Using

        MyBase.OnPaint(e)
    End Sub
End Class

