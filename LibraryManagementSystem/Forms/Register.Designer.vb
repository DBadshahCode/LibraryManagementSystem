<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Register
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        LblEmail = New Label()
        LblUsername = New Label()
        LblPassword = New Label()
        LblCity = New Label()
        LblState = New Label()
        LblCountry = New Label()
        TxtEmail = New TextBox()
        TxtUsername = New TextBox()
        TxtPassword = New TextBox()
        TxtCity = New TextBox()
        TxtState = New TextBox()
        TxtCountry = New TextBox()
        BtnCancel = New Button()
        BtnSignUp = New Button()
        SuspendLayout()
        ' 
        ' LblEmail
        ' 
        LblEmail.AutoSize = True
        LblEmail.Location = New Point(51, 51)
        LblEmail.Name = "LblEmail"
        LblEmail.Size = New Size(36, 15)
        LblEmail.TabIndex = 0
        LblEmail.Text = "Email"
        ' 
        ' LblUsername
        ' 
        LblUsername.AutoSize = True
        LblUsername.Location = New Point(62, 82)
        LblUsername.Name = "LblUsername"
        LblUsername.Size = New Size(60, 15)
        LblUsername.TabIndex = 1
        LblUsername.Text = "Username"
        ' 
        ' LblPassword
        ' 
        LblPassword.AutoSize = True
        LblPassword.Location = New Point(58, 121)
        LblPassword.Name = "LblPassword"
        LblPassword.Size = New Size(57, 15)
        LblPassword.TabIndex = 2
        LblPassword.Text = "Password"
        ' 
        ' LblCity
        ' 
        LblCity.AutoSize = True
        LblCity.Location = New Point(55, 156)
        LblCity.Name = "LblCity"
        LblCity.Size = New Size(28, 15)
        LblCity.TabIndex = 3
        LblCity.Text = "City"
        ' 
        ' LblState
        ' 
        LblState.AutoSize = True
        LblState.Location = New Point(65, 196)
        LblState.Name = "LblState"
        LblState.Size = New Size(33, 15)
        LblState.TabIndex = 4
        LblState.Text = "State"
        ' 
        ' LblCountry
        ' 
        LblCountry.AutoSize = True
        LblCountry.Location = New Point(61, 225)
        LblCountry.Name = "LblCountry"
        LblCountry.Size = New Size(50, 15)
        LblCountry.TabIndex = 5
        LblCountry.Text = "Country"
        ' 
        ' TxtEmail
        ' 
        TxtEmail.Location = New Point(177, 47)
        TxtEmail.Name = "TxtEmail"
        TxtEmail.Size = New Size(100, 23)
        TxtEmail.TabIndex = 6
        ' 
        ' TxtUsername
        ' 
        TxtUsername.Location = New Point(180, 87)
        TxtUsername.Name = "TxtUsername"
        TxtUsername.Size = New Size(100, 23)
        TxtUsername.TabIndex = 7
        ' 
        ' TxtPassword
        ' 
        TxtPassword.Location = New Point(183, 125)
        TxtPassword.Name = "TxtPassword"
        TxtPassword.Size = New Size(100, 23)
        TxtPassword.TabIndex = 8
        ' 
        ' TxtCity
        ' 
        TxtCity.Location = New Point(185, 163)
        TxtCity.Name = "TxtCity"
        TxtCity.Size = New Size(100, 23)
        TxtCity.TabIndex = 9
        ' 
        ' TxtState
        ' 
        TxtState.Location = New Point(187, 201)
        TxtState.Name = "TxtState"
        TxtState.Size = New Size(100, 23)
        TxtState.TabIndex = 10
        ' 
        ' TxtCountry
        ' 
        TxtCountry.Location = New Point(198, 236)
        TxtCountry.Name = "TxtCountry"
        TxtCountry.Size = New Size(100, 23)
        TxtCountry.TabIndex = 11
        ' 
        ' BtnCancel
        ' 
        BtnCancel.Location = New Point(56, 320)
        BtnCancel.Name = "BtnCancel"
        BtnCancel.Size = New Size(75, 23)
        BtnCancel.TabIndex = 12
        BtnCancel.Text = "Cancel"
        BtnCancel.UseVisualStyleBackColor = True
        ' 
        ' BtnSignUp
        ' 
        BtnSignUp.Location = New Point(373, 326)
        BtnSignUp.Name = "BtnSignUp"
        BtnSignUp.Size = New Size(75, 23)
        BtnSignUp.TabIndex = 13
        BtnSignUp.Text = "SignUp"
        BtnSignUp.UseVisualStyleBackColor = True
        ' 
        ' Register
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(BtnSignUp)
        Controls.Add(BtnCancel)
        Controls.Add(TxtCountry)
        Controls.Add(TxtState)
        Controls.Add(TxtCity)
        Controls.Add(TxtPassword)
        Controls.Add(TxtUsername)
        Controls.Add(TxtEmail)
        Controls.Add(LblCountry)
        Controls.Add(LblState)
        Controls.Add(LblCity)
        Controls.Add(LblPassword)
        Controls.Add(LblUsername)
        Controls.Add(LblEmail)
        Name = "Register"
        Text = "Register"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LblEmail As Label
    Friend WithEvents LblUsername As Label
    Friend WithEvents LblPassword As Label
    Friend WithEvents LblCity As Label
    Friend WithEvents LblState As Label
    Friend WithEvents LblCountry As Label
    Friend WithEvents TxtEmail As TextBox
    Friend WithEvents TxtUsername As TextBox
    Friend WithEvents TxtPassword As TextBox
    Friend WithEvents TxtCity As TextBox
    Friend WithEvents TxtState As TextBox
    Friend WithEvents TxtCountry As TextBox
    Friend WithEvents BtnCancel As Button
    Friend WithEvents BtnSignUp As Button
End Class
