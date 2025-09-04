Public Class Comand
    Public apc As Integer
    Public simulating As Integer = False
    Public bpc As Integer
    Public tp As Integer
    Public bpf As Integer = 0
    Public apf As Integer = 0
    Public nps As Integer
    Public nps2 As Integer
    Public ia As Single = 0
    Public tab As Boolean = False
    Public tbb As Boolean = False
    Public conect As Boolean = False

    Dim st As String

    Dim lpost As Integer = 0
    Dim lpost2 As Integer = 0
    Dim lindex As Integer = 0
    Dim st2 As String
    Dim atl2 As Integer = 0
    Dim btl2 As Integer = 0
    Dim itl2 As Integer = 0
    Dim i As Integer = -1

    Private Sub TL_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TL.Tick
        Dim ind As Integer = 0
        pbar.Increment(1)

        TL.Interval = 1
        i = i + 1
        If i > a.Length - 1 Then
            i = a.Length - 1
        End If
        st = a(i)

        If st <> "" Then

            ind = rt.Text.IndexOf(st, lindex)
            rt.SelectionStart = ind
            rt.SelectionLength = st.Length
            lindex = ind

            If (coint(st, TL, lpost, lpost2) = True) Then
                stopt()
                MessageBox.Show("Proceso terminado", "Rehap", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)


                Exit Sub
            End If
        End If

    End Sub
    Public Sub stopt()
        TL.Stop()
        TL2.Stop()
        TL.Enabled = False
        rt.SelectionLength = 0
        rt.ReadOnly = False
        Me.Text = "Editor de comandos"
        abrir.Enabled = True
        Salvar.Enabled = True
        bt.Enabled = True
        cancel.Enabled = False
        pbar.Visible = False

        sim1.Enabled = True
        test1.Enabled = True

    End Sub
    Private Sub Form1_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        sp1.Close()

    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
     

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bt.Click
        Dim veri As String = ""
        If rt.Text <> "" Then
            veri = vertext(rt)
            If veri <> "" Then
                MessageBox.Show(veri, "Error de compilación", MessageBoxButtons.OK, MessageBoxIcon.Error)
                ep1.SetError(rt, veri)
            End If
            If veri = "" Then
                lindex = 0
                a = rt.Text.Split()
                i = -1
                rt.Focus()
                rt.ReadOnly = True
                Me.Text = "Editor de comandos (Corriendo)"
                pbar.Value = 0
                abrir.Enabled = False
                Salvar.Enabled = False
                sender.enabled = False
                cancel.Enabled = True
                If sim1.Checked Then
                    simulating = True
                    simula.Close()
                    simula.Show()
                    Me.Focus()
                Else

                End If
                pbar.Visible = True
                sim1.Enabled = False
                test1.Enabled = False

                pbar.Maximum = a.Length

                TL.Start()

            End If

        End If


    End Sub

    Private Sub rt_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rt.Click
        If rt.ReadOnly = True Then
            bt.Focus()

        End If
    End Sub

    Private Sub rt_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles rt.KeyPress
        If Char.IsLetter(e.KeyChar) Then
            If chekerf(e.KeyChar) Then
                rt.SelectionColor = Color.Red
            Else
                e.KeyChar = Chr(0)
            End If

        ElseIf Char.IsDigit(e.KeyChar) Then
            rt.SelectionColor = Color.Blue
        Else
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles abrir.Click
        If op1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            rt.LoadFile(op1.FileName)
        End If

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Salvar.Click
        If sd1.ShowDialog = Windows.Forms.DialogResult.OK Then
            rt.SaveFile(sd1.FileName)

        End If
    End Sub

    Private Sub rt_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rt.TextChanged
        ep1.SetError(sender, "")

    End Sub

    Private Sub TL2_Tick_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TL2.Tick
        Dim bz As Double = 0
        If ia <= tp - 1 Then
            If tab = True Then
                bz = bezier(ia, apf, tp, 0)
                If simulating = False Then
                    write("a" & g2p(bz.ToString))
                Else
                    simula.drawo1(bz)
                    lpost = lpost + nps

                End If
            End If

            If tbb = True Then
                bz = bezier(ia, apf, tp, 0)
                If simulating = False Then
                    write("b" & g2p(lpost2 + nps2))
                Else
                    simula.drawo2(bz)
                    lpost2 = lpost2 + nps2
                End If

            End If
            ia = ia + 0.1
        Else
            TL.Start()
            TL2.Stop()
        End If

    End Sub

    Private Sub TL4_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TL4.Tick
        If simulating = False Then
            Try
                write("cd")
                m1p.Text = p2g(read() & "grados")
                m2p.Text = p2g(read() & "grados")
                ''Dim stl As String = read()
                ''m2p.Text = p2g(Mid(stl, 2, stl.Length - 1)) & " grados"
                ''write("p")
                '' stl = read()
                ''m1p.Text = p2g(Mid(stl, 2, stl.Length - 1)) & " grados"
            Catch ex As Exception

            End Try
        Else
            m1p.Text = simula.oa1 & " grados"
            m2p.Text = simula.oa2 & " grados"
        End If
        
    End Sub

    Private Sub cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cancel.Click
        stopt()
        MessageBox.Show("Proceso detenido por usuario", "Rehap", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        cap.Show()
        cap.Location = New Point(Me.Location.X, Me.Location.Y + Me.Height)

    End Sub

    Private Sub Button2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        test.ShowDialog()

    End Sub

    Private Sub Button3_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If test.ShowDialog() = Windows.Forms.DialogResult.OK Then
            arduon()
        End If

    End Sub
    Private Sub arduon()
        labelardu.Visible = True
        labelardu.Text = "Conectado:" & sp1.PortName
        test1.Enabled = True


    End Sub

    Private Sub ToolStripStatusLabel1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles labelardu.Click

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        tech.Show()
    
        tech.Location = New Point(Me.Location.X + Me.Width, Me.Location.Y)
        tech.xo = tech.pbp.Width / 2
        tech.yo = tech.pbp.Height - 20

    End Sub



    Private Sub Button3_Click_2(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles view.Click
        If Datos.Visible = False Then
            Datos.Show()
            Datos.Location = New Point(Me.Location.X + Me.Width + 10, Me.Location.Y + view.Location.Y)
            simula.Show()
            simula.Location = New Point(simula.Location.X + 130, simula.Location.Y)
            Me.Focus()
        Else
            Datos.Close()
            simula.Close()

        End If

    End Sub

    Private Sub Comand_Move(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Move
        If Datos.Visible = True Then
            Datos.Show()
            Datos.Location = New Point(Me.Location.X + Me.Width + 10, Me.Location.Y + view.Location.Y)
        End If
    End Sub

    Private Sub exut_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles exut.Click
        End

    End Sub
End Class
