<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Login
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
        LblUsername = New Label()
        LblPassword = New Label()
        TxtUsername = New TextBox()
        TxtPassword = New TextBox()
        BtnExit = New Button()
        BtnLogin = New Button()
        BtnSignUp = New Button()
        SuspendLayout()
        ' 
        ' LblUsername
        ' 
        LblUsername.AutoSize = True
        LblUsername.Location = New Point(70, 55)
        LblUsername.Name = "LblUsername"
        LblUsername.Size = New Size(60, 15)
        LblUsername.TabIndex = 0
        LblUsername.Text = "Username"
        ' 
        ' LblPassword
        ' 
        LblPassword.AutoSize = True
        LblPassword.Location = New Point(70, 80)
        LblPassword.Name = "LblPassword"
        LblPassword.Size = New Size(57, 15)
        LblPassword.TabIndex = 1
        LblPassword.Text = "Password"
        ' 
        ' TxtUsername
        ' 
        TxtUsername.Location = New Point(167, 47)
        TxtUsername.Name = "TxtUsername"
        TxtUsername.Size = New Size(100, 23)
        TxtUsername.TabIndex = 2
        ' 
        ' TxtPassword
        ' 
        TxtPassword.Location = New Point(167, 80)
        TxtPassword.Name = "TxtPassword"
        TxtPassword.PasswordChar = "*"c
        TxtPassword.Size = New Size(100, 23)
        TxtPassword.TabIndex = 3
        ' 
        ' BtnExit
        ' 
        BtnExit.Location = New Point(73, 178)
        BtnExit.Name = "BtnExit"
        BtnExit.Size = New Size(75, 23)
        BtnExit.TabIndex = 4
        BtnExit.Text = "Exit"
        BtnExit.UseVisualStyleBackColor = True
        ' 
        ' BtnLogin
        ' 
        BtnLogin.Location = New Point(228, 176)
        BtnLogin.Name = "BtnLogin"
        BtnLogin.Size = New Size(75, 23)
        BtnLogin.TabIndex = 5
        BtnLogin.Text = "Login"
        BtnLogin.UseVisualStyleBackColor = True
        ' 
        ' BtnSignUp
        ' 
        BtnSignUp.Location = New Point(390, 179)
        BtnSignUp.Name = "BtnSignUp"
        BtnSignUp.Size = New Size(75, 23)
        BtnSignUp.TabIndex = 6
        BtnSignUp.Text = "Sign Up"
        BtnSignUp.UseVisualStyleBackColor = True
        ' 
        ' Login
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(BtnSignUp)
        Controls.Add(BtnLogin)
        Controls.Add(BtnExit)
        Controls.Add(TxtPassword)
        Controls.Add(TxtUsername)
        Controls.Add(LblPassword)
        Controls.Add(LblUsername)
        Name = "Login"
        Text = "User Login"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LblUsername As Label
    Friend WithEvents LblPassword As Label
    Friend WithEvents TxtUsername As TextBox
    Friend WithEvents TxtPassword As TextBox
    Friend WithEvents BtnExit As Button
    Friend WithEvents BtnLogin As Button
    Friend WithEvents BtnSignUp As Button

End Class
