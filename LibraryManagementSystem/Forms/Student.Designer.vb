<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Student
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
        LblStudentId = New Label()
        LblStudentName = New Label()
        LblBookName1 = New Label()
        IssueDate1 = New Label()
        ReturnDate1 = New Label()
        LblBookName2 = New Label()
        LblIssueDate2 = New Label()
        LblReturnDate2 = New Label()
        TxtStudentId = New TextBox()
        TxtStudentName = New TextBox()
        TxtBookName1 = New TextBox()
        TxtBookName2 = New TextBox()
        BtnBack = New Button()
        BtnSearch = New Button()
        BtnAddNew = New Button()
        BtnClear = New Button()
        BtnDelete = New Button()
        BtnUpdate = New Button()
        DtpIssueDate1 = New DateTimePicker()
        DtpReturnDate1 = New DateTimePicker()
        DtpIssueDate2 = New DateTimePicker()
        DtpReturnDate2 = New DateTimePicker()
        SuspendLayout()
        ' 
        ' LblStudentId
        ' 
        LblStudentId.AutoSize = True
        LblStudentId.Location = New Point(61, 47)
        LblStudentId.Name = "LblStudentId"
        LblStudentId.Size = New Size(61, 15)
        LblStudentId.TabIndex = 0
        LblStudentId.Text = "Student Id"
        ' 
        ' LblStudentName
        ' 
        LblStudentName.AutoSize = True
        LblStudentName.Location = New Point(64, 73)
        LblStudentName.Name = "LblStudentName"
        LblStudentName.Size = New Size(83, 15)
        LblStudentName.TabIndex = 1
        LblStudentName.Text = "Student Name"
        ' 
        ' LblBookName1
        ' 
        LblBookName1.AutoSize = True
        LblBookName1.Location = New Point(63, 99)
        LblBookName1.Name = "LblBookName1"
        LblBookName1.Size = New Size(78, 15)
        LblBookName1.TabIndex = 2
        LblBookName1.Text = "Book Name 1"
        ' 
        ' IssueDate1
        ' 
        IssueDate1.AutoSize = True
        IssueDate1.Location = New Point(65, 123)
        IssueDate1.Name = "IssueDate1"
        IssueDate1.Size = New Size(69, 15)
        IssueDate1.TabIndex = 3
        IssueDate1.Text = "Issue Date 1"
        ' 
        ' ReturnDate1
        ' 
        ReturnDate1.AutoSize = True
        ReturnDate1.Location = New Point(70, 151)
        ReturnDate1.Name = "ReturnDate1"
        ReturnDate1.Size = New Size(78, 15)
        ReturnDate1.TabIndex = 4
        ReturnDate1.Text = "Return Date 1"
        ' 
        ' LblBookName2
        ' 
        LblBookName2.AutoSize = True
        LblBookName2.Location = New Point(68, 175)
        LblBookName2.Name = "LblBookName2"
        LblBookName2.Size = New Size(78, 15)
        LblBookName2.TabIndex = 5
        LblBookName2.Text = "Book Name 2"
        ' 
        ' LblIssueDate2
        ' 
        LblIssueDate2.AutoSize = True
        LblIssueDate2.Location = New Point(60, 196)
        LblIssueDate2.Name = "LblIssueDate2"
        LblIssueDate2.Size = New Size(69, 15)
        LblIssueDate2.TabIndex = 6
        LblIssueDate2.Text = "Issue Date 2"
        ' 
        ' LblReturnDate2
        ' 
        LblReturnDate2.AutoSize = True
        LblReturnDate2.Location = New Point(69, 221)
        LblReturnDate2.Name = "LblReturnDate2"
        LblReturnDate2.Size = New Size(78, 15)
        LblReturnDate2.TabIndex = 7
        LblReturnDate2.Text = "Return Date 2"
        ' 
        ' TxtStudentId
        ' 
        TxtStudentId.Location = New Point(212, 48)
        TxtStudentId.Name = "TxtStudentId"
        TxtStudentId.Size = New Size(100, 23)
        TxtStudentId.TabIndex = 8
        ' 
        ' TxtStudentName
        ' 
        TxtStudentName.Location = New Point(207, 75)
        TxtStudentName.Name = "TxtStudentName"
        TxtStudentName.Size = New Size(100, 23)
        TxtStudentName.TabIndex = 9
        ' 
        ' TxtBookName1
        ' 
        TxtBookName1.Location = New Point(198, 99)
        TxtBookName1.Name = "TxtBookName1"
        TxtBookName1.Size = New Size(100, 23)
        TxtBookName1.TabIndex = 10
        ' 
        ' TxtBookName2
        ' 
        TxtBookName2.Location = New Point(225, 176)
        TxtBookName2.Name = "TxtBookName2"
        TxtBookName2.Size = New Size(100, 23)
        TxtBookName2.TabIndex = 13
        ' 
        ' BtnBack
        ' 
        BtnBack.Location = New Point(56, 287)
        BtnBack.Name = "BtnBack"
        BtnBack.Size = New Size(75, 23)
        BtnBack.TabIndex = 16
        BtnBack.Text = "Back"
        BtnBack.UseVisualStyleBackColor = True
        ' 
        ' BtnSearch
        ' 
        BtnSearch.Location = New Point(201, 288)
        BtnSearch.Name = "BtnSearch"
        BtnSearch.Size = New Size(75, 23)
        BtnSearch.TabIndex = 17
        BtnSearch.Text = "Search"
        BtnSearch.UseVisualStyleBackColor = True
        ' 
        ' BtnAddNew
        ' 
        BtnAddNew.Location = New Point(343, 288)
        BtnAddNew.Name = "BtnAddNew"
        BtnAddNew.Size = New Size(75, 23)
        BtnAddNew.TabIndex = 18
        BtnAddNew.Text = "Add New"
        BtnAddNew.UseVisualStyleBackColor = True
        ' 
        ' BtnClear
        ' 
        BtnClear.Location = New Point(66, 331)
        BtnClear.Name = "BtnClear"
        BtnClear.Size = New Size(75, 23)
        BtnClear.TabIndex = 19
        BtnClear.Text = "Clear"
        BtnClear.UseVisualStyleBackColor = True
        ' 
        ' BtnDelete
        ' 
        BtnDelete.Location = New Point(204, 329)
        BtnDelete.Name = "BtnDelete"
        BtnDelete.Size = New Size(75, 23)
        BtnDelete.TabIndex = 20
        BtnDelete.Text = "Delete"
        BtnDelete.UseVisualStyleBackColor = True
        ' 
        ' BtnUpdate
        ' 
        BtnUpdate.Location = New Point(346, 329)
        BtnUpdate.Name = "BtnUpdate"
        BtnUpdate.Size = New Size(75, 23)
        BtnUpdate.TabIndex = 21
        BtnUpdate.Text = "Update"
        BtnUpdate.UseVisualStyleBackColor = True
        ' 
        ' DtpIssueDate1
        ' 
        DtpIssueDate1.Location = New Point(198, 123)
        DtpIssueDate1.Name = "DtpIssueDate1"
        DtpIssueDate1.Size = New Size(200, 23)
        DtpIssueDate1.TabIndex = 22
        ' 
        ' DtpReturnDate1
        ' 
        DtpReturnDate1.Location = New Point(199, 148)
        DtpReturnDate1.Name = "DtpReturnDate1"
        DtpReturnDate1.Size = New Size(200, 23)
        DtpReturnDate1.TabIndex = 23
        ' 
        ' DtpIssueDate2
        ' 
        DtpIssueDate2.Location = New Point(203, 203)
        DtpIssueDate2.Name = "DtpIssueDate2"
        DtpIssueDate2.Size = New Size(200, 23)
        DtpIssueDate2.TabIndex = 24
        ' 
        ' DtpReturnDate2
        ' 
        DtpReturnDate2.Location = New Point(204, 230)
        DtpReturnDate2.Name = "DtpReturnDate2"
        DtpReturnDate2.Size = New Size(200, 23)
        DtpReturnDate2.TabIndex = 25
        ' 
        ' Student
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(DtpReturnDate2)
        Controls.Add(DtpIssueDate2)
        Controls.Add(DtpReturnDate1)
        Controls.Add(DtpIssueDate1)
        Controls.Add(BtnUpdate)
        Controls.Add(BtnDelete)
        Controls.Add(BtnClear)
        Controls.Add(BtnAddNew)
        Controls.Add(BtnSearch)
        Controls.Add(BtnBack)
        Controls.Add(TxtBookName2)
        Controls.Add(TxtBookName1)
        Controls.Add(TxtStudentName)
        Controls.Add(TxtStudentId)
        Controls.Add(LblReturnDate2)
        Controls.Add(LblIssueDate2)
        Controls.Add(LblBookName2)
        Controls.Add(ReturnDate1)
        Controls.Add(IssueDate1)
        Controls.Add(LblBookName1)
        Controls.Add(LblStudentName)
        Controls.Add(LblStudentId)
        Name = "Student"
        Text = "Student Record"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LblStudentId As Label
    Friend WithEvents LblStudentName As Label
    Friend WithEvents LblBookName1 As Label
    Friend WithEvents IssueDate1 As Label
    Friend WithEvents ReturnDate1 As Label
    Friend WithEvents LblBookName2 As Label
    Friend WithEvents LblIssueDate2 As Label
    Friend WithEvents LblReturnDate2 As Label
    Friend WithEvents TxtStudentId As TextBox
    Friend WithEvents TxtStudentName As TextBox
    Friend WithEvents TxtBookName1 As TextBox
    Friend WithEvents TxtBookName2 As TextBox
    Friend WithEvents BtnBack As Button
    Friend WithEvents BtnSearch As Button
    Friend WithEvents BtnAddNew As Button
    Friend WithEvents BtnClear As Button
    Friend WithEvents BtnDelete As Button
    Friend WithEvents BtnUpdate As Button
    Friend WithEvents DtpIssueDate1 As DateTimePicker
    Friend WithEvents DtpReturnDate1 As DateTimePicker
    Friend WithEvents DtpIssueDate2 As DateTimePicker
    Friend WithEvents DtpReturnDate2 As DateTimePicker
End Class
