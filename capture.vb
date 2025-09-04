Public Class cap
    Public del As Integer = 0
    Public oo1 As Integer = 0
    Public oo2 As Integer = 0

    Private Sub to2_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles to2.ValueChanged
        lo2.Text = sender.value & " grados"

    End Sub

    Private Sub to1_Scroll(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles to1.Scroll
        lo1.Text = sender.value & " grados"

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If Button1.Text = "Comenzar" Then
            oo1 = 0
            oo2 = 0
            Button1.Text = "Detener"
            ti.Start()
            If rb1.Checked Then
                simula.Show()
            End If
        Else
            ti.Stop()
            Button1.Text = "Comenzar"
            If del > 0 Then
                Comand.rt.Text = Comand.rt.Text & "d" & del & Chr(13)
            End If
            Comand.rt.Text = Comand.rt.Text & "r" & Chr(13) & "e"

        End If
    End Sub

    Private Sub ti_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ti.Tick
        Dim vbol As Boolean = False

        If oo1 <> to1.Value Then
            del = del / 2
            If del > 0 Then
                Comand.rt.SelectionColor = Color.Red
                Comand.rt.Text = Comand.rt.Text & "d"
                Comand.rt.SelectionColor = Color.Blue
                Comand.rt.Text = Comand.rt.Text & del & Chr(13)
                del = 0
            End If
            Comand.rt.SelectionColor = Color.Red
            Comand.rt.Text = Comand.rt.Text & "a"
            Comand.rt.SelectionColor = Color.Blue
            Comand.rt.Text = Comand.rt.Text & to1.Value & Chr(13)
            oo1 = to1.Value
            vbol = True
            If rb1.Checked Then
                simula.drawo1(to1.Value)
            End If
        End If
        If oo2 <> to2.Value Then
            del = del / 2
            If del > 0 Then
                Comand.rt.SelectionColor = Color.Red
                Comand.rt.Text = Comand.rt.Text & "d"
                Comand.rt.SelectionColor = Color.Blue
                Comand.rt.Text = Comand.rt.Text & del & Chr(13)
                del = 0

            End If
            Comand.rt.SelectionColor = Color.Red
            Comand.rt.Text = Comand.rt.Text & "b"
            Comand.rt.SelectionColor = Color.Blue
            Comand.rt.Text = Comand.rt.Text & to2.Value & Chr(13)
            oo2 = to2.Value
            vbol = True
            If rb1.Checked Then
                simula.drawo2(to2.Value)
            End If
        End If

        If vbol = False Then
            del = del + 1
            tesp.Text = Int(del / 2)
        End If



    End Sub

    Private Sub Label2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tesp.Click

    End Sub

    Private Sub to2_Scroll(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles to2.Scroll

    End Sub
End Class