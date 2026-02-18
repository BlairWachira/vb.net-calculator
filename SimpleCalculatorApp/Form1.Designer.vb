<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        txtNUM1 = New TextBox()
        Label2 = New Label()
        txtNUM2 = New TextBox()
        btnCalculate = New Button()
        lblResult = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.ForeColor = Color.Gold
        Label1.Location = New Point(177, 119)
        Label1.Name = "Label1"
        Label1.Size = New Size(115, 25)
        Label1.TabIndex = 0
        Label1.Text = "First Number"
        ' 
        ' txtNUM1
        ' 
        txtNUM1.Location = New Point(352, 113)
        txtNUM1.Name = "txtNUM1"
        txtNUM1.Size = New Size(174, 31)
        txtNUM1.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = Color.Gold
        Label2.Location = New Point(177, 185)
        Label2.Name = "Label2"
        Label2.Size = New Size(141, 25)
        Label2.TabIndex = 2
        Label2.Text = "Second Number"
        ' 
        ' txtNUM2
        ' 
        txtNUM2.Location = New Point(352, 185)
        txtNUM2.Name = "txtNUM2"
        txtNUM2.Size = New Size(174, 31)
        txtNUM2.TabIndex = 3
        ' 
        ' btnCalculate
        ' 
        btnCalculate.BackColor = Color.OliveDrab
        btnCalculate.ForeColor = Color.White
        btnCalculate.Location = New Point(177, 293)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(168, 83)
        btnCalculate.TabIndex = 4
        btnCalculate.Text = "Calculate"
        btnCalculate.UseVisualStyleBackColor = False
        ' 
        ' lblResult
        ' 
        lblResult.AutoSize = True
        lblResult.ForeColor = Color.White
        lblResult.Location = New Point(433, 307)
        lblResult.Name = "lblResult"
        lblResult.Size = New Size(0, 25)
        lblResult.TabIndex = 5
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaptionText
        ClientSize = New Size(800, 450)
        Controls.Add(lblResult)
        Controls.Add(btnCalculate)
        Controls.Add(txtNUM2)
        Controls.Add(Label2)
        Controls.Add(txtNUM1)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Calculator"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtNUM1 As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtNUM2 As TextBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents lblResult As Label

End Class
