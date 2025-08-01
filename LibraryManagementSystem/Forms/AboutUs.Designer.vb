<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AboutUs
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
        Label1 = New Label()
        LblName = New Label()
        LblKid = New Label()
        LblCourse = New Label()
        LblSemester = New Label()
        TxtName = New TextBox()
        TxtKid = New TextBox()
        TxtCourse = New TextBox()
        TxtSemester = New TextBox()
        BtnClose = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        Label1.Location = New Point(252, 52)
        Label1.Name = "Label1"
        Label1.Size = New Size(211, 20)
        Label1.TabIndex = 0
        Label1.Text = "Library Management System"
        ' 
        ' LblName
        ' 
        LblName.AutoSize = True
        LblName.Location = New Point(80, 118)
        LblName.Name = "LblName"
        LblName.Size = New Size(39, 15)
        LblName.TabIndex = 1
        LblName.Text = "Name"
        ' 
        ' LblKid
        ' 
        LblKid.AutoSize = True
        LblKid.Location = New Point(85, 150)
        LblKid.Name = "LblKid"
        LblKid.Size = New Size(24, 15)
        LblKid.TabIndex = 2
        LblKid.Text = "Kid"
        ' 
        ' LblCourse
        ' 
        LblCourse.AutoSize = True
        LblCourse.Location = New Point(80, 176)
        LblCourse.Name = "LblCourse"
        LblCourse.Size = New Size(44, 15)
        LblCourse.TabIndex = 3
        LblCourse.Text = "Course"
        ' 
        ' LblSemester
        ' 
        LblSemester.AutoSize = True
        LblSemester.Location = New Point(78, 200)
        LblSemester.Name = "LblSemester"
        LblSemester.Size = New Size(55, 15)
        LblSemester.TabIndex = 4
        LblSemester.Text = "Semester"
        ' 
        ' TxtName
        ' 
        TxtName.Location = New Point(207, 114)
        TxtName.Name = "TxtName"
        TxtName.ReadOnly = True
        TxtName.Size = New Size(100, 23)
        TxtName.TabIndex = 5
        TxtName.Text = "Mohammed"
        ' 
        ' TxtKid
        ' 
        TxtKid.Location = New Point(208, 147)
        TxtKid.Name = "TxtKid"
        TxtKid.ReadOnly = True
        TxtKid.Size = New Size(100, 23)
        TxtKid.TabIndex = 6
        TxtKid.Text = "K15893"
        ' 
        ' TxtCourse
        ' 
        TxtCourse.Location = New Point(209, 181)
        TxtCourse.Name = "TxtCourse"
        TxtCourse.ReadOnly = True
        TxtCourse.Size = New Size(100, 23)
        TxtCourse.TabIndex = 7
        TxtCourse.Text = "BCA"
        ' 
        ' TxtSemester
        ' 
        TxtSemester.Location = New Point(210, 210)
        TxtSemester.Name = "TxtSemester"
        TxtSemester.ReadOnly = True
        TxtSemester.Size = New Size(100, 23)
        TxtSemester.TabIndex = 8
        TxtSemester.Text = "3rd"
        ' 
        ' BtnClose
        ' 
        BtnClose.Location = New Point(281, 280)
        BtnClose.Name = "BtnClose"
        BtnClose.Size = New Size(75, 23)
        BtnClose.TabIndex = 9
        BtnClose.Text = "Close"
        BtnClose.UseVisualStyleBackColor = True
        ' 
        ' AboutUs
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(BtnClose)
        Controls.Add(TxtSemester)
        Controls.Add(TxtCourse)
        Controls.Add(TxtKid)
        Controls.Add(TxtName)
        Controls.Add(LblSemester)
        Controls.Add(LblCourse)
        Controls.Add(LblKid)
        Controls.Add(LblName)
        Controls.Add(Label1)
        Name = "AboutUs"
        Text = "About Us"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents LblName As Label
    Friend WithEvents LblKid As Label
    Friend WithEvents LblCourse As Label
    Friend WithEvents LblSemester As Label
    Friend WithEvents TxtName As TextBox
    Friend WithEvents TxtKid As TextBox
    Friend WithEvents TxtCourse As TextBox
    Friend WithEvents TxtSemester As TextBox
    Friend WithEvents BtnClose As Button
End Class
