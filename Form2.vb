Public Class simula
    Public velsim As Integer = 0
    Public velsime As Integer = velsim

    Public oa1 As Integer = 0
    Public oa2 As Integer = 0
    Public op1 As Integer
    Public op2 As Integer
    Public ppa1 As Double ''para avanzar
    Public ppa2 As Double
    Public limp1 As Integer = 0 ''limite
    Public limp2 As Integer = 0
    Public ti As Single = 0
    Public mova As Boolean = False
    Public movb As Boolean = False
    Dim p1 As System.Drawing.Pen
    Dim p2 As System.Drawing.Pen
    Public Sub start()
        draw(0, 0)
        oa1 = 0
        oa2 = 0
        ppa1 = 0
        ppa2 = 0
        limp1 = 0
        limp2 = 0

    End Sub
    Public Sub draw(ByVal o1 As Integer, ByVal o2 As Integer)
        Dim x1 As Double = g2r(o1)
        Dim x2 As Double = -g2r(o2)
        Label3.Text = o1

        oa1 = o1
        oa2 = o2

        Dim x12 As Integer
        Dim y12 As Integer
        Dim x22 As Integer
        Dim y22 As Integer
        p1 = New Drawing.Pen(Brushes.SpringGreen, 15)
        If o2 < -75 Then
            p2 = New Drawing.Pen(Brushes.Red, 15)
        Else
            p2 = New Drawing.Pen(Brushes.SteelBlue, 15)
        End If

        Dim l1 As Integer = 200
        Dim l2 As Integer = 150
        x12 = l1 * Math.Cos(x1)
        y12 = l1 * Math.Sin(x1)
        x22 = x12 + l2 * Math.Cos(x1 + x2)
        y22 = y12 + l2 * Math.Sin(x1 + x2)

        p.CreateGraphics.Clear(Color.White)
        p.CreateGraphics.DrawLine(p1, 0, 350, x12, -y12 + 350)
        p.CreateGraphics.DrawLine(p2, x12, -y12 + 350, x22, -y22 + 350)
    End Sub
    Private Sub ts_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ts.Tick
        If mova = True Then
            ppa1 = bezier(ti, velsime, limp1, oa1)
        End If
        If movb = True Then
            ppa2 = bezier(ti, velsime, limp2, oa2)
        End If
        draw(ppa1, ppa2)
        ti = ti + 0.1
        Label1.Text = oa1
        Label2.Text = limp1
        Label3.Text = oa2
        Label4.Text = limp2
        If ti > velsime Then
            ti = 0
            mova = False
            movb = False
            Comand.TL.Start()
            ts.Stop()
        End If
        Comand.Label3.Text = "Timer:" & ti

    End Sub
    Public Sub drawo1(ByVal o1 As Integer)
        draw(o1, oa2)

    End Sub
    Public Sub drawo2(ByVal o2 As Integer)
        draw(oa1, o2)

    End Sub

    Private Sub simula_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Location = New Point(Comand.Location.X + 250 + Comand.Height, Comand.Location.Y)
        Comand.Focus()
    End Sub

    Private Sub p_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles p.Click

    End Sub

    Private Sub tb_Scroll(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tbar.Scroll

        Label5.Text = "Vel:" & -(tbar.Value - 11) & "X"

    End Sub
End Class