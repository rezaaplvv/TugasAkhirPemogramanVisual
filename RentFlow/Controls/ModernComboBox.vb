Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

<DefaultEvent("SelectedIndexChanged")>
<DefaultProperty("Items")>
Public Class ModernComboBox
    Inherits UserControl

    Private pnlClip As New Panel()
    Private WithEvents cboDalam As New ComboBox()

    Private radiusSudut As Integer = 8
    Private warnaBorderNormal As Color = Color.FromArgb(229, 216, 198)
    Private warnaBorderFokus As Color = Color.FromArgb(201, 75, 39)
    Private sedangFokus As Boolean = False
    Private sedangHover As Boolean = False
    Private waktuTutupTerakhir As Long = 0L

    Public Event SelectedIndexChanged As EventHandler

    Public Sub New()
        MyBase.New()
        Me.DoubleBuffered = True
        Me.SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.Selectable, True)
        Me.UpdateStyles()

        Me.BackColor = Color.White
        Me.ForeColor = Color.FromArgb(33, 24, 18)
        Me.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        Me.Size = New Size(180, 32)
        Me.MinimumSize = New Size(60, 28)
        Me.Cursor = Cursors.Hand

        cboDalam.DropDownStyle = ComboBoxStyle.DropDownList
        cboDalam.DrawMode = DrawMode.OwnerDrawFixed
        cboDalam.ItemHeight = 26
        cboDalam.IntegralHeight = False
        cboDalam.MaxDropDownItems = 8
        cboDalam.FormattingEnabled = True
        cboDalam.BackColor = Color.White
        cboDalam.ForeColor = Me.ForeColor
        cboDalam.Font = Me.Font

        pnlClip.TabStop = False
        pnlClip.Controls.Add(cboDalam)
        Me.Controls.Add(pnlClip)

        AturTataLetakDalam()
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
            Me.Invalidate()
        End Set
    End Property

    <Category("Behavior")>
    <DefaultValue(ComboBoxStyle.DropDownList)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property DropDownStyle As ComboBoxStyle
        Get
            Return cboDalam.DropDownStyle
        End Get
        Set(value As ComboBoxStyle)
            cboDalam.DropDownStyle = ComboBoxStyle.DropDownList
        End Set
    End Property

    <Category("Behavior")>
    <DefaultValue(True)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property FormattingEnabled As Boolean
        Get
            Return cboDalam.FormattingEnabled
        End Get
        Set(value As Boolean)
            cboDalam.FormattingEnabled = value
        End Set
    End Property

    <Category("Behavior")>
    <DefaultValue(8)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property MaxDropDownItems As Integer
        Get
            Return cboDalam.MaxDropDownItems
        End Get
        Set(value As Integer)
            cboDalam.MaxDropDownItems = Math.Max(1, value)
        End Set
    End Property

    <Category("Data")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    Public ReadOnly Property Items As ComboBox.ObjectCollection
        Get
            Return cboDalam.Items
        End Get
    End Property

    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SelectedIndex As Integer
        Get
            Return cboDalam.SelectedIndex
        End Get
        Set(value As Integer)
            cboDalam.SelectedIndex = value
            Me.Invalidate()
        End Set
    End Property

    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SelectedItem As Object
        Get
            Return cboDalam.SelectedItem
        End Get
        Set(value As Object)
            cboDalam.SelectedItem = value
            Me.Invalidate()
        End Set
    End Property

    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SelectedValue As Object
        Get
            Return cboDalam.SelectedValue
        End Get
        Set(value As Object)
            cboDalam.SelectedValue = value
            Me.Invalidate()
        End Set
    End Property

    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property DataSource As Object
        Get
            Return cboDalam.DataSource
        End Get
        Set(value As Object)
            cboDalam.DataSource = value
            Me.Invalidate()
        End Set
    End Property

    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property DisplayMember As String
        Get
            Return cboDalam.DisplayMember
        End Get
        Set(value As String)
            cboDalam.DisplayMember = value
            Me.Invalidate()
        End Set
    End Property

    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property ValueMember As String
        Get
            Return cboDalam.ValueMember
        End Get
        Set(value As String)
            cboDalam.ValueMember = value
        End Set
    End Property

    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Shadows Property Text As String
        Get
            Return cboDalam.Text
        End Get
        Set(value As String)
            cboDalam.Text = value
            Me.Invalidate()
        End Set
    End Property

    Public Shadows Function Focus() As Boolean
        Return cboDalam.Focus()
    End Function

    Protected Overrides Sub OnFontChanged(e As EventArgs)
        MyBase.OnFontChanged(e)
        If cboDalam IsNot Nothing Then
            cboDalam.Font = Me.Font
            AturTataLetakDalam()
            Me.Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnForeColorChanged(e As EventArgs)
        MyBase.OnForeColorChanged(e)
        If cboDalam IsNot Nothing Then
            cboDalam.ForeColor = Me.ForeColor
            Me.Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        If cboDalam IsNot Nothing Then
            cboDalam.Enabled = Me.Enabled
        End If
        Me.Cursor = If(Me.Enabled, Cursors.Hand, Cursors.Default)
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        AturTataLetakDalam()
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        sedangHover = True
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        sedangHover = False
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If Not Me.Enabled OrElse Me.DesignMode Then Return
        If e.Button <> MouseButtons.Left Then Return
        If (Environment.TickCount64 - waktuTutupTerakhir) < 220L Then Return

        cboDalam.Focus()
        cboDalam.DroppedDown = True
        Me.Invalidate()
    End Sub

    Private Sub AturTataLetakDalam()
        If pnlClip Is Nothing OrElse cboDalam Is Nothing Then Return
        pnlClip.Location = New Point(0, Me.Height)
        pnlClip.Size = New Size(Math.Max(20, Me.Width), 1)
        cboDalam.Width = Math.Max(20, Me.Width)
        cboDalam.Location = New Point(0, -cboDalam.Height)
    End Sub

    Private Sub cboDalam_Enter(sender As Object, e As EventArgs) Handles cboDalam.Enter
        sedangFokus = True
        Me.Invalidate()
    End Sub

    Private Sub cboDalam_Leave(sender As Object, e As EventArgs) Handles cboDalam.Leave
        sedangFokus = False
        Me.Invalidate()
    End Sub

    Private Sub cboDalam_DropDown(sender As Object, e As EventArgs) Handles cboDalam.DropDown
        Me.Invalidate()
    End Sub

    Private Sub cboDalam_DropDownClosed(sender As Object, e As EventArgs) Handles cboDalam.DropDownClosed
        waktuTutupTerakhir = Environment.TickCount64
        Me.Invalidate()
    End Sub

    Private Sub cboDalam_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDalam.SelectedIndexChanged
        Me.Invalidate()
        RaiseEvent SelectedIndexChanged(Me, e)
    End Sub

    Private Sub cboDalam_DrawItem(sender As Object, e As DrawItemEventArgs) Handles cboDalam.DrawItem
        If e.Index < 0 OrElse e.Index >= cboDalam.Items.Count Then Return

        Dim g As Graphics = e.Graphics
        Dim adalahItemPopup As Boolean = ((e.State And DrawItemState.ComboBoxEdit) = 0)
        Dim adalahTerpilih As Boolean = ((e.State And DrawItemState.Selected) = DrawItemState.Selected) AndAlso adalahItemPopup
        Dim warnaLatar As Color = If(adalahTerpilih, Color.FromArgb(252, 233, 220), Color.White)

        Using kuasLatar As New SolidBrush(warnaLatar)
            g.FillRectangle(kuasLatar, e.Bounds)
        End Using

        If adalahTerpilih Then
            Using kuasAksen As New SolidBrush(warnaBorderFokus)
                g.FillRectangle(kuasAksen, e.Bounds.X, e.Bounds.Y + 2, 3, Math.Max(1, e.Bounds.Height - 4))
            End Using
        End If

        Dim teksItem As String = cboDalam.GetItemText(cboDalam.Items(e.Index))
        Dim rectTeks As New Rectangle(e.Bounds.X + 10, e.Bounds.Y, Math.Max(10, e.Bounds.Width - 16), e.Bounds.Height)
        TextRenderer.DrawText(
            g,
            teksItem,
            Me.Font,
            rectTeks,
            Color.FromArgb(33, 24, 18),
            TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix
        )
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

        Dim aktifTerbuka As Boolean = (sedangFokus OrElse cboDalam.DroppedDown) AndAlso Me.Enabled
        Dim tebalGaris As Single = If(aktifTerbuka, 1.8F, 1.0F)
        Dim warnaGaris As Color
        If Not Me.Enabled Then
            warnaGaris = warnaBorderNormal
        ElseIf aktifTerbuka Then
            warnaGaris = warnaBorderFokus
        ElseIf sedangHover Then
            warnaGaris = Color.FromArgb(196, 178, 158)
        Else
            warnaGaris = warnaBorderNormal
        End If

        Dim warnaLatarBox As Color = If(Me.Enabled, Me.BackColor, Color.FromArgb(247, 243, 236))
        Dim offsetGaris As Single = If(aktifTerbuka, 0.8F, 0.4F)
        Dim rectBingkai As New RectangleF(offsetGaris, offsetGaris, CSng(Math.Max(1.0F, Me.Width - 1.0F - (offsetGaris * 2.0F))), CSng(Math.Max(1.0F, Me.Height - 1.0F - (offsetGaris * 2.0F))))

        Using pathBingkai As GraphicsPath = ModTheme.BuatPathMembulat(rectBingkai, CSng(radiusSudut)),
              kuasLatar As New SolidBrush(warnaLatarBox),
              penaGaris As New Pen(warnaGaris, tebalGaris)
            g.FillPath(kuasLatar, pathBingkai)
            g.DrawPath(penaGaris, pathBingkai)
        End Using

        Dim teksTampil As String = String.Empty
        If cboDalam.SelectedIndex >= 0 AndAlso cboDalam.SelectedIndex < cboDalam.Items.Count Then
            teksTampil = cboDalam.GetItemText(cboDalam.Items(cboDalam.SelectedIndex))
        ElseIf Me.DesignMode AndAlso cboDalam.Items.Count > 0 Then
            teksTampil = cboDalam.GetItemText(cboDalam.Items(0))
        End If

        If Not String.IsNullOrEmpty(teksTampil) Then
            Dim rectTeks As New Rectangle(10, 1, Math.Max(10, Me.Width - 32), Math.Max(10, Me.Height - 2))
            Dim warnaTeks As Color = If(Me.Enabled, Me.ForeColor, Color.FromArgb(163, 150, 139))
            TextRenderer.DrawText(
                g,
                teksTampil,
                Me.Font,
                rectTeks,
                warnaTeks,
                TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix
            )
        End If

        Dim warnaPanah As Color
        If Not Me.Enabled Then
            warnaPanah = Color.FromArgb(163, 150, 139)
        ElseIf aktifTerbuka Then
            warnaPanah = warnaBorderFokus
        Else
            warnaPanah = Color.FromArgb(110, 98, 89)
        End If

        Dim xTengah As Single = CSng(Me.Width - 16)
        Dim yTengah As Single = CSng(Me.Height) / 2.0F
        Using penaPanah As New Pen(warnaPanah, 1.6F) With {
            .StartCap = LineCap.Round,
            .EndCap = LineCap.Round,
            .LineJoin = LineJoin.Round
        }
            If cboDalam.DroppedDown Then
                g.DrawLines(penaPanah, New PointF() {
                    New PointF(xTengah - 4.0F, yTengah + 2.0F),
                    New PointF(xTengah, yTengah - 2.0F),
                    New PointF(xTengah + 4.0F, yTengah + 2.0F)
                })
            Else
                g.DrawLines(penaPanah, New PointF() {
                    New PointF(xTengah - 4.0F, yTengah - 2.0F),
                    New PointF(xTengah, yTengah + 2.0F),
                    New PointF(xTengah + 4.0F, yTengah - 2.0F)
                })
            End If
        End Using

        MyBase.OnPaint(e)
    End Sub
End Class

