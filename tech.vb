Imports System.Threading



Public Class tech
    Dim o1 As Double
    Dim o2 As Double = -Math.PI / 2

    Dim pm As Point
    Dim pxm As Integer
    Dim pym As Integer
    Dim p1 As System.Drawing.Pen = New System.Drawing.Pen(Brushes.Black, 7)
    Dim p2 As System.Drawing.Pen = New System.Drawing.Pen(Brushes.Blue, 7)
    Dim p4 As System.Drawing.Pen = New System.Drawing.Pen(Brushes.AliceBlue, 7)
    Dim p5 As System.Drawing.Pen = New System.Drawing.Pen(Brushes.BlanchedAlmond, 7)
    Public xo As Integer
    Public yo As Integer
    Dim p3 As System.Drawing.Pen = New System.Drawing.Pen(Brushes.Red, 10)
    Dim l1 As Integer = 80
    Dim l2 As Integer = 80
    Dim px1 As Integer
    Dim py1 As Integer
    Dim px2 As Integer
    Dim py2 As Integer

    Dim pvx1 As Integer = l1 + 0
    Dim pvy1 As Integer = 0
    Dim pvx2 As Integer = l1 + l2 + 150
    Dim pvy2 As Integer = 0

    Dim pv2x1 As Integer = l1 + 150
    Dim pv2y1 As Integer = 0
    Dim pv2x2 As Integer = l1 + l2 + 150
    Dim pv2y2 As Integer = 0


    Dim c2 As Double
    Dim s2 As Double


    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        p1 = New System.Drawing.Pen(Brushes.Black, 5)
        pbp.CreateGraphics.Clear(Color.White)
        pbp.CreateGraphics.DrawLine(p1, 0, 0, 80, 0)
    End Sub

    Private Sub pbp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbp.Click

    End Sub

    Private Sub pbp_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pbp.MouseClick

    End Sub

    Private Sub pbp_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pbp.MouseDown

    End Sub

    Private Sub pbp_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pbp.MouseMove
        If e.Button = Windows.Forms.MouseButtons.Left Then

            pm = pbp.PointToClient(MousePosition)
            pxm = pm.X - xo
            pym = -pm.Y + yo

            If pym < 0 Then
                pym = 0
            End If

            If ro1.Checked Then
                o1 = Math.Atan2(pym, pxm)
            End If

            If ro2.Checked Then
                o2 = Math.Atan2(pym - yo, pxm)
            End If

            If both.Checked Then



                If Math.Sqrt(pxm ^ 2 + pym ^ 2) < 180 Then
                    c2 = (pxm ^ 2 + pym ^ 2 - l1 ^ 2 - l2 ^ 2) / (2 * l1 * l2)
                    s2 = -Math.Sqrt(1 - c2 ^ 2)
                    o2 = Math.Atan2(s2, c2)
                    Dim k1 As Double = l1 + l2 * c2
                    Dim k2 As Double = l2 * s2
                    o1 = Math.Atan2(pym, pxm) - Math.Atan2(k2, k1)
                Else
                    o2 = 0
                    o1 = Math.Atan2(pym, pxm)
                End If

            End If

            If r2g(o1) > Val(TextBox1.Text) Then
                o1 = g2r(Val(TextBox1.Text))
            End If

            If o1 < 0 Then
                o1 = 0
            End If


            If r2g(o2) < -Val(TextBox2.Text) Then
                o2 = g2r(-Val(TextBox2.Text))
            End If

            If r2g(o2) > 0 Then
                o2 = 0
            End If

            Try
                px1 = l1 * Math.Cos(o1) + xo
                py1 = l1 * Math.Sin(o1)

                px2 = l1 * Math.Cos(o1 + o2) + px1
                py2 = l1 * Math.Sin(o1 + o2) + py1

            Catch ex As Exception


            End Try
            Label1.Text = Int(r2g(o1)) & " grados"
            Label2.Text = Int(r2g(-o2)) & " grados"
            draw()

        End If
    End Sub

    Public Sub draw()
        pbp.CreateGraphics.Clear(Color.White)

        pbp.CreateGraphics.DrawLine(p3, 0, yo + 8, pbp.Width, yo + 8)

        pbp.CreateGraphics.DrawLine(p4, xo, yo, pvx1, -pvy1 + yo)
        pbp.CreateGraphics.DrawLine(p4, pvx1, -pvy1 + yo, pvx2, -pvy2 + yo)

        pbp.CreateGraphics.DrawLine(p5, xo, yo, pv2x1, -pv2y1 + yo)
        pbp.CreateGraphics.DrawLine(p5, pv2x1, -pv2y1 + yo, pv2x2, -pv2y2 + yo)

        pbp.CreateGraphics.DrawLine(p1, xo, yo, px1, -py1 + yo)
        pbp.CreateGraphics.DrawLine(p2, px1, -py1 + yo, px2, -py2 + yo)
        Thread.Sleep(33)

    End Sub


    Private Sub tech_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
        If e.KeyChar = "p" Or e.KeyChar = "P" Then
            Dim t As String = InputBox("Introduzca el tiempo en segundos para llegar a la posición", "Tiempo", 10)
            If t <> "" And Microsoft.VisualBasic.IsNumeric(t) Then

                Comand.rt.Text = Comand.rt.Text & "t" & t & "a" & Int(r2g(o1)) & "b" & Int(r2g(-o2)) & Chr(13)

                ''    draw()


                pv2x1 = pvx1
                pv2y1 = pvy1
                pv2x2 = pvx2
                pv2y2 = pvy2


                pvx1 = px1
                pvy1 = py1
                pvx2 = px2
                pvy2 = py2

                draw()

            End If


        End If
    End Sub

    Private Sub TextBox2_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox2.KeyPress
        e.KeyChar = kpr(e.KeyChar)
    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        e.KeyChar = kpr(e.KeyChar)
    End Sub


    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub tech_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class