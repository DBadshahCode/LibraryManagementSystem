<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Menu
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
        LinkStudentRecord = New LinkLabel()
        LinkBookRecord = New LinkLabel()
        BtnExit = New Button()
        LinkAboutUs = New LinkLabel()
        SuspendLayout()
        ' 
        ' LinkStudentRecord
        ' 
        LinkStudentRecord.AutoSize = True
        LinkStudentRecord.Location = New Point(296, 66)
        LinkStudentRecord.Name = "LinkStudentRecord"
        LinkStudentRecord.Size = New Size(88, 15)
        LinkStudentRecord.TabIndex = 0
        LinkStudentRecord.TabStop = True
        LinkStudentRecord.Text = "Student Record"
        ' 
        ' LinkBookRecord
        ' 
        LinkBookRecord.AutoSize = True
        LinkBookRecord.Location = New Point(306, 106)
        LinkBookRecord.Name = "LinkBookRecord"
        LinkBookRecord.Size = New Size(74, 15)
        LinkBookRecord.TabIndex = 1
        LinkBookRecord.TabStop = True
        LinkBookRecord.Text = "Book Record"
        ' 
        ' BtnExit
        ' 
        BtnExit.Location = New Point(100, 207)
        BtnExit.Name = "BtnExit"
        BtnExit.Size = New Size(75, 23)
        BtnExit.TabIndex = 2
        BtnExit.Text = "Exit"
        BtnExit.UseVisualStyleBackColor = True
        ' 
        ' LinkAboutUs
        ' 
        LinkAboutUs.AutoSize = True
        LinkAboutUs.Location = New Point(307, 144)
        LinkAboutUs.Name = "LinkAboutUs"
        LinkAboutUs.Size = New Size(56, 15)
        LinkAboutUs.TabIndex = 3
        LinkAboutUs.TabStop = True
        LinkAboutUs.Text = "About Us"
        ' 
        ' Menu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(LinkAboutUs)
        Controls.Add(BtnExit)
        Controls.Add(LinkBookRecord)
        Controls.Add(LinkStudentRecord)
        Name = "Menu"
        Text = "Menu"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LinkStudentRecord As LinkLabel
    Friend WithEvents LinkBookRecord As LinkLabel
    Friend WithEvents BtnExit As Button
    Friend WithEvents LinkAboutUs As LinkLabel
End Class
