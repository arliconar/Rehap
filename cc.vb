Public Class cc

    Private Sub cc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        sp1.PortName = "COM3"
        csp()

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        write("cd")
        Label1.Text = read() & " grados"
        Label2.Text = read() & " grados"

    End Sub
End Class