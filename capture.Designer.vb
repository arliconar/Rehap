<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class cap
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.rb1 = New System.Windows.Forms.RadioButton()
        Me.rb2 = New System.Windows.Forms.RadioButton()
        Me.to1 = New System.Windows.Forms.TrackBar()
        Me.to2 = New System.Windows.Forms.TrackBar()
        Me.lo1 = New System.Windows.Forms.Label()
        Me.lo2 = New System.Windows.Forms.Label()
        Me.ti = New System.Windows.Forms.Timer(Me.components)
        Me.Label1 = New System.Windows.Forms.Label()
        Me.tesp = New System.Windows.Forms.Label()
        CType(Me.to1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.to2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(132, 134)
        Me.Button1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(124, 41)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Comenzar"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'rb1
        '
        Me.rb1.AutoSize = True
        Me.rb1.Checked = True
        Me.rb1.Location = New System.Drawing.Point(20, 140)
        Me.rb1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.rb1.Name = "rb1"
        Me.rb1.Size = New System.Drawing.Size(71, 17)
        Me.rb1.TabIndex = 1
        Me.rb1.TabStop = True
        Me.rb1.Text = "Simulador"
        Me.rb1.UseVisualStyleBackColor = True
        '
        'rb2
        '
        Me.rb2.AutoSize = True
        Me.rb2.Enabled = False
        Me.rb2.Location = New System.Drawing.Point(20, 162)
        Me.rb2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.rb2.Name = "rb2"
        Me.rb2.Size = New System.Drawing.Size(76, 17)
        Me.rb2.TabIndex = 2
        Me.rb2.Text = "Dispositivo"
        Me.rb2.UseVisualStyleBackColor = True
        '
        'to1
        '
        Me.to1.Location = New System.Drawing.Point(44, 10)
        Me.to1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.to1.Maximum = 130
        Me.to1.Name = "to1"
        Me.to1.Size = New System.Drawing.Size(292, 56)
        Me.to1.TabIndex = 3
        '
        'to2
        '
        Me.to2.Location = New System.Drawing.Point(44, 52)
        Me.to2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.to2.Maximum = 110
        Me.to2.Name = "to2"
        Me.to2.Size = New System.Drawing.Size(292, 56)
        Me.to2.TabIndex = 4
        '
        'lo1
        '
        Me.lo1.AutoSize = True
        Me.lo1.Location = New System.Drawing.Point(340, 10)
        Me.lo1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lo1.Name = "lo1"
        Me.lo1.Size = New System.Drawing.Size(19, 13)
        Me.lo1.TabIndex = 5
        Me.lo1.Text = "o1"
        '
        'lo2
        '
        Me.lo2.AutoSize = True
        Me.lo2.Location = New System.Drawing.Point(340, 62)
        Me.lo2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lo2.Name = "lo2"
        Me.lo2.Size = New System.Drawing.Size(19, 13)
        Me.lo2.TabIndex = 6
        Me.lo2.Text = "o2"
        '
        'ti
        '
        Me.ti.Interval = 500
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(260, 140)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(95, 13)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Tiempo de espera:"
        '
        'tesp
        '
        Me.tesp.AutoSize = True
        Me.tesp.Location = New System.Drawing.Point(356, 141)
        Me.tesp.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.tesp.Name = "tesp"
        Me.tesp.Size = New System.Drawing.Size(13, 13)
        Me.tesp.TabIndex = 8
        Me.tesp.Text = "0"
        '
        'cap
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(403, 184)
        Me.Controls.Add(Me.tesp)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lo2)
        Me.Controls.Add(Me.lo1)
        Me.Controls.Add(Me.to2)
        Me.Controls.Add(Me.to1)
        Me.Controls.Add(Me.rb2)
        Me.Controls.Add(Me.rb1)
        Me.Controls.Add(Me.Button1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "cap"
        Me.Text = "Modo captura"
        CType(Me.to1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.to2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents rb1 As System.Windows.Forms.RadioButton
    Friend WithEvents rb2 As System.Windows.Forms.RadioButton
    Friend WithEvents to1 As System.Windows.Forms.TrackBar
    Friend WithEvents to2 As System.Windows.Forms.TrackBar
    Friend WithEvents lo1 As System.Windows.Forms.Label
    Friend WithEvents lo2 As System.Windows.Forms.Label
    Friend WithEvents ti As System.Windows.Forms.Timer
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents tesp As System.Windows.Forms.Label
End Class
