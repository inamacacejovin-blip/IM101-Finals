<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Login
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
        LabelUsername = New Label()
        LabelPassword = New Label()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        ButtonLogin = New Button()
        ButtonExit = New Button()
        SuspendLayout()
        ' 
        ' LabelUsername
        ' 
        LabelUsername.AutoSize = True
        LabelUsername.Location = New Point(414, 270)
        LabelUsername.Name = "LabelUsername"
        LabelUsername.RightToLeft = RightToLeft.No
        LabelUsername.Size = New Size(75, 20)
        LabelUsername.TabIndex = 0
        LabelUsername.Text = "Username"
        ' 
        ' LabelPassword
        ' 
        LabelPassword.AutoSize = True
        LabelPassword.Location = New Point(414, 350)
        LabelPassword.Name = "LabelPassword"
        LabelPassword.RightToLeft = RightToLeft.No
        LabelPassword.Size = New Size(70, 20)
        LabelPassword.TabIndex = 1
        LabelPassword.Text = "Password"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(414, 293)
        TextBox1.Name = "TextBox1"
        TextBox1.RightToLeft = RightToLeft.No
        TextBox1.Size = New Size(306, 27)
        TextBox1.TabIndex = 2
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(414, 373)
        TextBox2.Name = "TextBox2"
        TextBox2.RightToLeft = RightToLeft.No
        TextBox2.Size = New Size(306, 27)
        TextBox2.TabIndex = 3
        ' 
        ' ButtonLogin
        ' 
        ButtonLogin.Location = New Point(426, 435)
        ButtonLogin.Name = "ButtonLogin"
        ButtonLogin.RightToLeft = RightToLeft.No
        ButtonLogin.Size = New Size(165, 42)
        ButtonLogin.TabIndex = 4
        ButtonLogin.Text = "Login"
        ButtonLogin.UseVisualStyleBackColor = True
        ' 
        ' ButtonExit
        ' 
        ButtonExit.Location = New Point(597, 435)
        ButtonExit.Name = "ButtonExit"
        ButtonExit.RightToLeft = RightToLeft.No
        ButtonExit.Size = New Size(94, 42)
        ButtonExit.TabIndex = 5
        ButtonExit.Text = "Exit"
        ButtonExit.UseVisualStyleBackColor = True
        ' 
        ' Frm_Login
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.PaleTurquoise
        ClientSize = New Size(1153, 566)
        Controls.Add(ButtonExit)
        Controls.Add(ButtonLogin)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(LabelPassword)
        Controls.Add(LabelUsername)
        Name = "Frm_Login"
        Text = "FormLogin"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LabelUsername As Label
    Friend WithEvents LabelPassword As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents ButtonLogin As Button
    Friend WithEvents ButtonExit As Button

End Class
