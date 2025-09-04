Public Class Datos

    Private Sub tdatos_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tdatos.Tick
        If Comand.conect = True Then
            inter("e")
            Label5.Text = e1
            inter("k")
            Label6.Text = e2
            inter("o")
            Label7.Text = pos1
            inter("p")
            Label8.Text = pos2
            simula.drawo1(pos1)
            simula.drawo2(pos2)

        End If
    End Sub
End Class