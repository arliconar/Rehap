Public Class pat

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

    End Sub

    Private Sub pat_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        orden = New OleDb.OleDbCommand("SELECT id,nombres,ap,am,Edad,TP,FC,FU FROM pac")
        lector = orden.ExecuteReader
        dg.DataSource = lector
        lector.Close()

    End Sub
End Class