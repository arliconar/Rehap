Public Class test
 
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim reada As String = ""
        Dim pb As String = ""
        For i = 0 To ComboBox1.Items.Count - 1
            reada = ""
            sp1.Close()
            sp1.PortName = ComboBox1.Items(0).ToString
            csp()
            write("z")
            Try
                reada = read()
                If reada = "ack" Then
                    pb = sp1.PortName.ToString
                End If
            Catch ex As Exception

            End Try
        Next
        If pb <> "" Then
            MessageBox.Show("Controlador encontrado en:" & sp1.PortName.ToString)
            ComboBox1.Text = pb
            Comand.ts1.Text = "Conectado a:" & sp1.PortName.ToString
            Comand.ts1.Visible = True
            Comand.test1.Enabled = True
            Comand.view.Show()

            Comand.conect = True
            Me.DialogResult = Windows.Forms.DialogResult.OK
        Else
            MessageBox.Show("El controlador no ha sido encontrado" & Chr(13) & "Por favor realice una de las siguientes acciones" & Chr(13) & "1.-Verifique la conexión del microcontrolador Arduino DUE" & Chr(13) & "2.-Realice una conexión manual")

        End If


    End Sub

    Private Sub test_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        
        ComboBox1.Items.Clear()

        For Each sp As String In My.Computer.Ports.SerialPortNames
            ComboBox1.Items.Add(sp)
        Next
       
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        sp1.Close()

    End Sub

    Private Sub Button2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If ComboBox1.Text <> "" Then
            sp1.Close()
            sp1.PortName = ComboBox1.Text
            csp()
            write("z")
            If (read() = "ack") Then
                MessageBox.Show("Conectado a puerto:" & sp1.PortName)
                Comand.ts1.Text = "Conectado a:" & sp1.PortName.ToString
                Comand.ts1.Visible = True
                Comand.conect = True
                Comand.test1.Enabled = True
                Comand.view.Show()

                Me.DialogResult = Windows.Forms.DialogResult.OK

            Else
                MessageBox.Show("Fallo en la conexión. Consulte al supervisor")
            End If
            

        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click

    End Sub
End Class