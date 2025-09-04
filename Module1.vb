Module Module1
    Public aant As Integer = 0
    Public bant As Integer = 0
    Public a() As String
    Public limp1n As Integer = 0
    Public limp2n As Integer = 0
    Public e1 As Integer = 0
    Public e2 As Integer = 0
    Public pos1 As Integer = 0
    Public pos2 As Integer = 0


    Public orden As OleDb.OleDbCommand
    Public lector As OleDb.OleDbDataReader
    Public cond As OleDb.OleDbConnection = New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\rhp\pacient.dat;Persist Security Info=True;Jet OLEDB:Database Password=sganeo4")
    Public ttt As Timer = New Timer
    Public sp1 As System.IO.Ports.SerialPort = New System.IO.Ports.SerialPort
    Function g2p(ByVal grad As Integer) As Integer
        g2p = grad * 2048 / 360

    End Function
    Function p2g(ByVal puls As Integer) As Integer
        p2g = puls * 360 / 2048
    End Function
    Function kpr(ByVal key As Char) As Char
        kpr = key
        If Not Microsoft.VisualBasic.IsNumeric(key) And key <> Chr(8) Then
            kpr = ""
        End If
    End Function

    Function bezier(ByVal t As Double, ByVal T2 As Double, ByVal pos As Double, ByVal posan As Double) As Double
        Dim y As Single = 0
        Dim r1 As Single = 252
        Dim r2 As Single = 1050
        Dim r3 As Single = 1800
        Dim r4 As Single = 1575
        Dim r5 As Single = 700
        Dim r6 As Single = 126
        y = (t) / (T2)
        bezier = ((pos - posan) * (y ^ 5) * (r1 - r2 * y + r3 * (y ^ 2) - r4 * (y ^ 3) + r5 * (y ^ 4) - r6 * (y ^ 5))) + posan
    End Function
    Function chekerf(ByVal d As Char) As Boolean
        Select Case d
            Case "a", "b", "d", "t", "r", "e", "u", "v"
                chekerf = True
            Case Else
                chekerf = False
        End Select
    End Function
    Public Sub csp()
        '' sp1.PortName = "COM1"
        sp1.BaudRate = 115200
        sp1.ReadTimeout = 1000
        sp1.WriteTimeout = 500
        sp1.Open()

    End Sub
    Public Sub write(ByVal data As String)
        sp1.WriteLine(data)
    End Sub
    Function rad2g(ByVal grad As Double) As Double
        rad2g = grad * 180 / Math.PI

    End Function
    Function gr2r(ByVal rad As Double) As Double
        gr2r = rad * Math.PI / 180

    End Function
    Public Sub inter(ByVal ccc As String)
        Try
            write(ccc)
            Dim sta As String = read()
            Dim c1 As String = Left(sta, 1)
            Dim c2 As Integer = Val(Right(sta, Len(sta) - 1))
            ''     MessageBox.Show(c1)
            c2 = p2g(c2)
            Select Case c1
                Case "e"
                    e1 = c2
                Case "k"
                    e2 = c2
                Case "o"
                    pos1 = c2
                Case "p"
                    pos2 = c2
            End Select
        Catch ex As Exception

        End Try

    End Sub


    Function read() As String
        Try
            read = sp1.ReadLine
            read = Left(read, Len(read) - 1)

        Catch ex As Exception
            read = ""
        End Try

    End Function
    Function p2g(ByVal data As String) As Integer
        p2g = Val(data) * 360 / 1024
    End Function
    Function g2p(ByVal data As String) As Integer
        g2p = Val(data) * 1024 / 360

    End Function

    Function coint(ByVal command As String, ByRef tim As Timer, ByRef lpost As Integer, ByRef lpost2 As Integer) As Boolean
        coint = False
        Dim fl As String = Left(command, 1)
        Dim rl As String = Right(command, command.Length - 1)

        Select Case fl

            Case "a"
                If Comand.simulating = False Then
                    write(fl & g2p(rl))
                Else
                    Comand.TL.Stop()
                    simula.limp1 = rl
                    simula.mova = True

                    simula.velsime = simula.tbar.Value
                    simula.ts.Start()
                End If
                lpost = rl
            Case "b"
                If Comand.simulating = False Then
                    write(fl & g2p(rl))
                Else
                    Comand.TL.Stop()
                    simula.limp2 = rl

                    simula.velsime = simula.tbar.Value
                    simula.movb = True
                    simula.ts.Start()
                End If
                lpost2 = rl
            Case "r"
                write(fl & g2p(rl))
            Case "u"
                write(fl & g2p(rl))
            Case "v"
                write(fl & g2p(rl))
            Case "t"
                tim.Stop()
                With Comand
                    .apc = command.IndexOf("a")
                    .bpc = command.IndexOf("b")
                    .tp = (checka(Right(command, command.Length - 1)))
                    If .apc <> -1 Then
                        aant = lpost
                        limp1n = checka(Right(command, command.Length - (.apc + 1)))
                        simula.limp1 = limp1n
                        ''.nps = (.apf - lpost) / .tp
                        simula.mova = True
                        simula.velsime = .tp

                    Else
                        .tab = False
                    End If
                    If .bpc <> -1 Then
                        bant = lpost2
                        limp2n = checka(Right(command, command.Length - (.bpc + 1)))
                        simula.limp2 = limp2n
                        ''.nps2 = (.bpf - lpost2) / .tp
                        simula.movb = True
                        simula.velsime = .tp
                        '' .tbb = True
                    Else
                        .tbb = False
                    End If
                    .ia = 0
                    simula.ts.Start()
                    If Comand.sim1.Checked = False Then
                        write("t" & simula.velsime & "a" & g2p(limp1n) & "b" & g2p(limp2n))
                    End If

                    ''.TL2.Start()

                End With

            Case "p"
                write(fl & g2p(rl))
            Case "o"
                write(fl & g2p(rl))
            Case "d"
                tim.Interval = Val(rl) * 1000
            Case "e"
                tim.Stop()
                coint = True


        End Select
    End Function

    Function checka(ByVal st As String) As Integer
        Dim st2 As String = ""
        For i = 0 To st.Length - 1
            If Char.IsDigit(st(i)) Then
                st2 = st2 & st(i)
            Else
                Exit For
            End If
        Next
        checka = Val(st2)
    End Function
    Function ver(ByVal cm As String) As String
        ver = ""
        If Char.IsDigit(Left(cm, 1)) = True Then
            ver = "El comando debe comenzar con una letra de instrucción"
            Exit Function
        End If
        If cm.Length > 1 Then
            Dim cl As Integer = 0 ''verificar comandos con mas letras con no sean t
            For i = 0 To cm.Length - 1
                If Char.IsLetter(cm(i)) Then
                    cl = cl + 1
                End If
            Next
            If Left(cm, 1) = "t" Then
                If cl > 3 Then 'verificando que en t solo haya un máximo de 3 letras
                    ver = "Existe mas de dos letras de posición en la instrucción"
                    Exit Function
                Else
                    Dim ca As Integer = 0 'verificando un máximo de una letra a
                    For i = 0 To cm.Length - 1
                        If cm(i) = "a" Then
                            ca = ca + 1
                        End If
                    Next
                    If ca > 1 Then
                        ver = "Replica de la posición a"
                        Exit Function
                    End If
                    ca = 0 ' verificando un maximo de letra b
                    For i = 0 To cm.Length - 1
                        If cm(i) = "b" Then
                            ca = ca + 1
                        End If
                    Next
                    If ca > 1 Then
                        ver = "Replica de la posición b"
                        Exit Function
                    End If
                    ca = 0
                    For i = 0 To cm.Length - 1 'verificando que no haya mas letras
                        If cm(i) <> "a" And cm(i) <> "b" And cm(i) <> "t" And Char.IsDigit(cm(i)) = False Then
                            ca = ca + 1
                        End If
                    Next
                    If ca > 0 Then
                        ver = "Caracter no reconocido en comando t"
                        Exit Function
                    End If

                End If
            Else
                If cl > 1 Then
                    ver = "Existe mas de una letra en la instrucción"
                    Exit Function
                End If
            End If
        End If

    End Function
    Function vertext(ByRef code1 As Object) As String
        Dim code() As String = code1.Text.Split()
        vertext = ""
        Dim end1 As Boolean = False
        Dim i As Integer
        For i = 0 To code.Length - 1
            If code(i) <> "" Then
                vertext = ver(code(i))
                If vertext <> "" Then
                    Exit For
                End If
            End If
        Next
        If vertext <> "" Then
            code1.SelectionStart = code1.text.indexof(code(i))
            Comand.rt.SelectionLength = code(i).Length
            '' MessageBox.Show("Error")
        End If

    End Function

    Function r2g(ByVal grad As Double) As Double
        r2g = grad * 180 / Math.PI


    End Function
    Function g2r(ByVal rad As Double) As Double
        g2r = rad * Math.PI / 180

    End Function
End Module