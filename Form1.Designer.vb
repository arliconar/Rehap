<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Comand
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Comand))
        Me.TL = New System.Windows.Forms.Timer(Me.components)
        Me.SerialPort1 = New System.IO.Ports.SerialPort(Me.components)
        Me.bt = New System.Windows.Forms.Button()
        Me.rt = New System.Windows.Forms.RichTextBox()
        Me.op1 = New System.Windows.Forms.OpenFileDialog()
        Me.abrir = New System.Windows.Forms.Button()
        Me.Salvar = New System.Windows.Forms.Button()
        Me.sd1 = New System.Windows.Forms.SaveFileDialog()
        Me.m2p = New System.Windows.Forms.Label()
        Me.TL2 = New System.Windows.Forms.Timer(Me.components)
        Me.TL4 = New System.Windows.Forms.Timer(Me.components)
        Me.m1p = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cancel = New System.Windows.Forms.Button()
        Me.ep1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.sim1 = New System.Windows.Forms.RadioButton()
        Me.test1 = New System.Windows.Forms.RadioButton()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.labelardu = New System.Windows.Forms.ToolStripStatusLabel()
        Me.pbar = New System.Windows.Forms.ToolStripProgressBar()
        Me.ts1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.view = New System.Windows.Forms.Button()
        Me.exut = New System.Windows.Forms.Button()
        CType(Me.ep1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TL
        '
        Me.TL.Interval = 1
        '
        'bt
        '
        Me.bt.Location = New System.Drawing.Point(256, 391)
        Me.bt.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.bt.Name = "bt"
        Me.bt.Size = New System.Drawing.Size(95, 39)
        Me.bt.TabIndex = 2
        Me.bt.Text = "Test"
        Me.bt.UseVisualStyleBackColor = True
        '
        'rt
        '
        Me.rt.DetectUrls = False
        Me.rt.Font = New System.Drawing.Font("Arial Black", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rt.Location = New System.Drawing.Point(18, 10)
        Me.rt.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.rt.Name = "rt"
        Me.rt.Size = New System.Drawing.Size(427, 353)
        Me.rt.TabIndex = 4
        Me.rt.Text = ""
        '
        'op1
        '
        Me.op1.FileName = "OpenFileDialog1"
        Me.op1.Filter = "Archivo de trayectoria Rehap|*.rhp"
        '
        'abrir
        '
        Me.abrir.Location = New System.Drawing.Point(5, 388)
        Me.abrir.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.abrir.Name = "abrir"
        Me.abrir.Size = New System.Drawing.Size(95, 41)
        Me.abrir.TabIndex = 5
        Me.abrir.Text = "Abrir"
        Me.abrir.UseVisualStyleBackColor = True
        '
        'Salvar
        '
        Me.Salvar.Location = New System.Drawing.Point(130, 387)
        Me.Salvar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Salvar.Name = "Salvar"
        Me.Salvar.Size = New System.Drawing.Size(95, 41)
        Me.Salvar.TabIndex = 6
        Me.Salvar.Text = "Salvar"
        Me.Salvar.UseVisualStyleBackColor = True
        '
        'sd1
        '
        Me.sd1.DefaultExt = "rhp"
        Me.sd1.Filter = "Archivo de trayectoria Rehap|*.rhp"
        '
        'm2p
        '
        Me.m2p.AutoSize = True
        Me.m2p.Location = New System.Drawing.Point(494, 273)
        Me.m2p.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.m2p.Name = "m2p"
        Me.m2p.Size = New System.Drawing.Size(13, 13)
        Me.m2p.TabIndex = 8
        Me.m2p.Text = "0"
        '
        'TL2
        '
        '
        'TL4
        '
        Me.TL4.Enabled = True
        Me.TL4.Interval = 1000
        '
        'm1p
        '
        Me.m1p.AutoSize = True
        Me.m1p.Location = New System.Drawing.Point(494, 249)
        Me.m1p.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.m1p.Name = "m1p"
        Me.m1p.Size = New System.Drawing.Size(13, 13)
        Me.m1p.TabIndex = 9
        Me.m1p.Text = "0"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(455, 249)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 13)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Muslo:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(455, 273)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(40, 13)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Pierna:"
        '
        'cancel
        '
        Me.cancel.BackColor = System.Drawing.Color.Red
        Me.cancel.Enabled = False
        Me.cancel.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.cancel.Location = New System.Drawing.Point(367, 386)
        Me.cancel.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cancel.Name = "cancel"
        Me.cancel.Size = New System.Drawing.Size(84, 44)
        Me.cancel.TabIndex = 12
        Me.cancel.Text = "Cancel"
        Me.cancel.UseVisualStyleBackColor = False
        '
        'ep1
        '
        Me.ep1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.AlwaysBlink
        Me.ep1.ContainerControl = Me
        '
        'sim1
        '
        Me.sim1.AutoSize = True
        Me.sim1.Checked = True
        Me.sim1.Location = New System.Drawing.Point(455, 290)
        Me.sim1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.sim1.Name = "sim1"
        Me.sim1.Size = New System.Drawing.Size(59, 17)
        Me.sim1.TabIndex = 13
        Me.sim1.TabStop = True
        Me.sim1.Text = "Simular"
        Me.sim1.UseVisualStyleBackColor = True
        '
        'test1
        '
        Me.test1.AutoSize = True
        Me.test1.Enabled = False
        Me.test1.Location = New System.Drawing.Point(455, 312)
        Me.test1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.test1.Name = "test1"
        Me.test1.Size = New System.Drawing.Size(53, 17)
        Me.test1.TabIndex = 14
        Me.test1.Text = "Correr"
        Me.test1.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(453, 96)
        Me.Button1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(124, 38)
        Me.Button1.TabIndex = 16
        Me.Button1.Text = "Modo captura"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(453, 55)
        Me.Button2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(123, 37)
        Me.Button2.TabIndex = 17
        Me.Button2.Text = "Conectar"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(472, 22)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(42, 13)
        Me.Label3.TabIndex = 18
        Me.Label3.Text = "Timer:0"
        Me.Label3.Visible = False
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.labelardu, Me.pbar, Me.ts1})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 463)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(595, 22)
        Me.StatusStrip1.TabIndex = 19
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'labelardu
        '
        Me.labelardu.Name = "labelardu"
        Me.labelardu.Size = New System.Drawing.Size(68, 17)
        Me.labelardu.Text = "Conectado:"
        Me.labelardu.Visible = False
        '
        'pbar
        '
        Me.pbar.Name = "pbar"
        Me.pbar.Size = New System.Drawing.Size(100, 16)
        '
        'ts1
        '
        Me.ts1.Name = "ts1"
        Me.ts1.Size = New System.Drawing.Size(22, 17)
        Me.ts1.Text = "ts1"
        Me.ts1.Visible = False
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(452, 139)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(123, 38)
        Me.Button4.TabIndex = 20
        Me.Button4.Text = "Enseñanza"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'view
        '
        Me.view.Location = New System.Drawing.Point(538, 356)
        Me.view.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.view.Name = "view"
        Me.view.Size = New System.Drawing.Size(56, 19)
        Me.view.TabIndex = 21
        Me.view.Text = ">"
        Me.view.UseVisualStyleBackColor = True
        Me.view.Visible = False
        '
        'exut
        '
        Me.exut.Location = New System.Drawing.Point(474, 391)
        Me.exut.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.exut.Name = "exut"
        Me.exut.Size = New System.Drawing.Size(95, 39)
        Me.exut.TabIndex = 2
        Me.exut.Text = "Salir"
        Me.exut.UseVisualStyleBackColor = True
        '
        'Comand
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(595, 485)
        Me.Controls.Add(Me.view)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.test1)
        Me.Controls.Add(Me.sim1)
        Me.Controls.Add(Me.cancel)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.m1p)
        Me.Controls.Add(Me.m2p)
        Me.Controls.Add(Me.Salvar)
        Me.Controls.Add(Me.abrir)
        Me.Controls.Add(Me.rt)
        Me.Controls.Add(Me.exut)
        Me.Controls.Add(Me.bt)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "Comand"
        Me.Text = "Editor de comandos"
        CType(Me.ep1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SerialPort1 As System.IO.Ports.SerialPort
    Friend WithEvents bt As System.Windows.Forms.Button
    Friend WithEvents rt As System.Windows.Forms.RichTextBox
    Friend WithEvents op1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents abrir As System.Windows.Forms.Button
    Friend WithEvents Salvar As System.Windows.Forms.Button
    Friend WithEvents sd1 As System.Windows.Forms.SaveFileDialog
    Friend WithEvents TL As System.Windows.Forms.Timer
    Public WithEvents m2p As System.Windows.Forms.Label
    Public WithEvents TL2 As System.Windows.Forms.Timer
    Friend WithEvents TL4 As System.Windows.Forms.Timer
    Friend WithEvents m1p As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cancel As System.Windows.Forms.Button
    Public WithEvents ep1 As System.Windows.Forms.ErrorProvider
    Friend WithEvents test1 As System.Windows.Forms.RadioButton
    Friend WithEvents sim1 As System.Windows.Forms.RadioButton
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents labelardu As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents pbar As System.Windows.Forms.ToolStripProgressBar
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents ts1 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents view As System.Windows.Forms.Button
    Friend WithEvents exut As System.Windows.Forms.Button

End Class
