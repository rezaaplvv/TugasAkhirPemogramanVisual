Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports FontAwesome.Sharp

<DefaultEvent("TextChanged")>
Public Class ModernTextBox
    Inherits UserControl

    Private WithEvents txtInput As New TextBox()
    Private WithEvents picIkon As New IconPictureBox()

    Private radiusSudut As Integer = 8
    Private warnaBorderNormal As Color = Color.FromArgb(229, 216, 198)
    Private warnaBorderFokus As Color = Color.FromArgb(201, 75, 39)
    Private warnaIkonNormal As Color = Color.FromArgb(110, 98, 89)
    Private ikonAktif As IconChar = IconChar.None
    Private sedangFokus As Boolean = False

    Public Shadows Event TextChanged As EventHandler
    Public Shadows Event KeyDown As KeyEventHandler

    Public Sub New()
        MyBase.New()
        Me.DoubleBuffered = True
        Me.SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Me.UpdateStyles()

        Me.BackColor = Color.White
        Me.ForeColor = Color.FromArgb(33, 24, 18)
        Me.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular)
        Me.Size = New Size(220, 36)
        Me.MinimumSize = New Size(60, 30)
        Me.Cursor = Cursors.IBeam

        picIkon.BackColor = Color.Transparent
        picIkon.IconChar = IconChar.None
        picIkon.IconColor = warnaIkonNormal
        picIkon.IconSize = 15
        picIkon.Size = New Size(22, 20)
        picIkon.Visible = False
        picIkon.Cursor = Cursors.IBeam
        picIkon.TabStop = False

        txtInput.BorderStyle = BorderStyle.None
        txtInput.BackColor = Me.BackColor
        txtInput.ForeColor = Me.ForeColor
        txtInput.Font = Me.Font

        Me.Controls.Add(picIkon)
        Me.Controls.Add(txtInput)
        AturTataLetakDalam()
    End Sub

    <Category("RentFlow UI")>
    <Browsable(True)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Overrides Property Text As String
        Get
            Return txtInput.Text
        End Get
        Set(value As String)
            txtInput.Text = value
        End Set
    End Property

    <Category("RentFlow UI")>
    <DefaultValue("")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property PlaceholderText As String
        Get
            Return txtInput.PlaceholderText
        End Get
        Set(value As String)
            txtInput.PlaceholderText = value
        End Set
    End Property

    <Category("RentFlow UI")>
    <DefaultValue(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property UseSystemPasswordChar As Boolean
        Get
            Return txtInput.UseSystemPasswordChar
        End Get
        Set(value As Boolean)
            txtInput.UseSystemPasswordChar = value
        End Set
    End Property

    <Category("RentFlow UI")>
    <DefaultValue(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property Multiline As Boolean
        Get
            Return txtInput.Multiline
        End Get
        Set(value As Boolean)
            txtInput.Multiline = value
            AturTataLetakDalam()
        End Set
    End Property

    <Category("RentFlow UI")>
    <DefaultValue(32767)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property MaxLength As Integer
        Get
            Return txtInput.MaxLength
        End Get
        Set(value As Integer)
            txtInput.MaxLength = value
        End Set
    End Property

    <Category("RentFlow UI")>
    <DefaultValue(GetType(CharacterCasing), "Normal")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property CharacterCasing As CharacterCasing
        Get
            Return txtInput.CharacterCasing
        End Get
        Set(value As CharacterCasing)
            txtInput.CharacterCasing = value
        End Set
    End Property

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
            Return warnaBorderNormal
        End Get
        Set(value As Color)
            warnaBorderNormal = value
            Me.Invalidate()
        End Set
    End Property

    <Category("RentFlow UI")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property FocusBorderColor As Color
        Get
            Return warnaBorderFokus
        End Get
        Set(value As Color)
            warnaBorderFokus = value
            If sedangFokus Then
                picIkon.IconColor = warnaBorderFokus
            End If
            Me.Invalidate()
        End Set
    End Property

    <Category("RentFlow UI")>
    <DefaultValue(GetType(IconChar), "None")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property IconChar As IconChar
        Get
            Return ikonAktif
        End Get
        Set(value As IconChar)
            ikonAktif = value
            picIkon.IconChar = value
            picIkon.Visible = (value <> IconChar.None)
            AturTataLetakDalam()
            Me.Invalidate()
        End Set
    End Property

    <Category("RentFlow UI")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property IconColor As Color
        Get
            Return warnaIkonNormal
        End Get
        Set(value As Color)
            warnaIkonNormal = value
            If Not sedangFokus Then
                picIkon.IconColor = value
            End If
        End Set
    End Property

    Public Sub Clear()
        txtInput.Clear()
    End Sub

    Public Sub SelectAll()
        txtInput.SelectAll()
    End Sub

    Public Shadows Function Focus() As Boolean
        Return txtInput.Focus()
    End Function

    Protected Overrides Sub OnFontChanged(e As EventArgs)
        MyBase.OnFontChanged(e)
        If txtInput IsNot Nothing Then
            txtInput.Font = Me.Font
            AturTataLetakDalam()
        End If
    End Sub

    Protected Overrides Sub OnBackColorChanged(e As EventArgs)
        MyBase.OnBackColorChanged(e)
        If txtInput IsNot Nothing Then
            txtInput.BackColor = Me.BackColor
        End If
    End Sub

    Protected Overrides Sub OnForeColorChanged(e As EventArgs)
        MyBase.OnForeColorChanged(e)
        If txtInput IsNot Nothing Then
            txtInput.ForeColor = Me.ForeColor
        End If
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        AturTataLetakDalam()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        txtInput.Focus()
    End Sub

    Private Sub picIkon_MouseDown(sender As Object, e As MouseEventArgs) Handles picIkon.MouseDown
        txtInput.Focus()
    End Sub

    Private Sub AturTataLetakDalam()
        If txtInput Is Nothing OrElse picIkon Is Nothing Then Return

        Dim padKiri As Integer = 10
        Dim padKanan As Integer = 10

        If picIkon.Visible Then
            picIkon.Location = New Point(padKiri, Math.Max(4, (Me.Height - picIkon.Height) \ 2))
            padKiri += picIkon.Width + 6
        End If

        Dim lebarTeks As Integer = Math.Max(20, Me.Width - padKiri - padKanan)
        If txtInput.Multiline Then
            txtInput.Location = New Point(padKiri, 8)
            txtInput.Size = New Size(lebarTeks, Math.Max(18, Me.Height - 16))
        Else
            Dim tinggiTeks As Integer = txtInput.PreferredHeight
            Dim yTeks As Integer = Math.Max(4, (Me.Height - tinggiTeks) \ 2)
            txtInput.Location = New Point(padKiri, yTeks)
            txtInput.Size = New Size(lebarTeks, tinggiTeks)
        End If
    End Sub

    Private Sub txtInput_Enter(sender As Object, e As EventArgs) Handles txtInput.Enter
        sedangFokus = True
        picIkon.IconColor = warnaBorderFokus
        Me.Invalidate()
    End Sub

    Private Sub txtInput_Leave(sender As Object, e As EventArgs) Handles txtInput.Leave
        sedangFokus = False
        picIkon.IconColor = warnaIkonNormal
        Me.Invalidate()
    End Sub

    Private Sub txtInput_TextChanged(sender As Object, e As EventArgs) Handles txtInput.TextChanged
        RaiseEvent TextChanged(Me, e)
    End Sub

    Private Sub txtInput_KeyDown(sender As Object, e As KeyEventArgs) Handles txtInput.KeyDown
        RaiseEvent KeyDown(Me, e)
    End Sub

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        Dim warnaInduk As Color = If(Me.Parent IsNot Nothing, Me.Parent.BackColor, Color.White)
        Using kuasInduk As New SolidBrush(warnaInduk)
            e.Graphics.FillRectangle(kuasInduk, Me.ClientRectangle)
        End Using
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim tebalGaris As Single = If(sedangFokus, 1.8F, 1.0F)
        Dim warnaGaris As Color = If(sedangFokus, warnaBorderFokus, warnaBorderNormal)
        Dim offsetGaris As Single = If(sedangFokus, 0.8F, 0.4F)
        Dim rectBingkai As New RectangleF(offsetGaris, offsetGaris, CSng(Math.Max(1.0F, Me.Width - 1.0F - (offsetGaris * 2.0F))), CSng(Math.Max(1.0F, Me.Height - 1.0F - (offsetGaris * 2.0F))))

        Using pathBingkai As GraphicsPath = ModTheme.BuatPathMembulat(rectBingkai, CSng(radiusSudut)),
              kuasLatar As New SolidBrush(Me.BackColor),
              penaGaris As New Pen(warnaGaris, tebalGaris)
            g.FillPath(kuasLatar, pathBingkai)
            g.DrawPath(penaGaris, pathBingkai)
        End Using

        MyBase.OnPaint(e)
    End Sub
End Class

