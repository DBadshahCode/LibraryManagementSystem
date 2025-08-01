<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Book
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
        LblSerialNumber = New Label()
        LblBookName = New Label()
        LblPublisher = New Label()
        LblNumberOfCopies = New Label()
        LblAuthor = New Label()
        LblLibraryId = New Label()
        BtnBack = New Button()
        BtnSearch = New Button()
        BtnAddNew = New Button()
        BtnClear = New Button()
        BtnDelete = New Button()
        BtnUpdate = New Button()
        TxtSerialNumber = New TextBox()
        TxtBookName = New TextBox()
        TxtPublisher = New TextBox()
        TxtNumberOfCopies = New TextBox()
        TxtAuthor = New TextBox()
        TxtLibraryId = New TextBox()
        SuspendLayout()
        ' 
        ' LblSerialNumber
        ' 
        LblSerialNumber.AutoSize = True
        LblSerialNumber.Location = New Point(67, 50)
        LblSerialNumber.Name = "LblSerialNumber"
        LblSerialNumber.Size = New Size(57, 15)
        LblSerialNumber.TabIndex = 0
        LblSerialNumber.Text = "Serial No."
        ' 
        ' LblBookName
        ' 
        LblBookName.AutoSize = True
        LblBookName.Location = New Point(72, 84)
        LblBookName.Name = "LblBookName"
        LblBookName.Size = New Size(69, 15)
        LblBookName.TabIndex = 1
        LblBookName.Text = "Book Name"
        ' 
        ' LblPublisher
        ' 
        LblPublisher.AutoSize = True
        LblPublisher.Location = New Point(70, 119)
        LblPublisher.Name = "LblPublisher"
        LblPublisher.Size = New Size(56, 15)
        LblPublisher.TabIndex = 2
        LblPublisher.Text = "Publisher"
        ' 
        ' LblNumberOfCopies
        ' 
        LblNumberOfCopies.AutoSize = True
        LblNumberOfCopies.Location = New Point(78, 149)
        LblNumberOfCopies.Name = "LblNumberOfCopies"
        LblNumberOfCopies.Size = New Size(81, 15)
        LblNumberOfCopies.TabIndex = 3
        LblNumberOfCopies.Text = "No. Of Copies"
        ' 
        ' LblAuthor
        ' 
        LblAuthor.AutoSize = True
        LblAuthor.Location = New Point(69, 179)
        LblAuthor.Name = "LblAuthor"
        LblAuthor.Size = New Size(44, 15)
        LblAuthor.TabIndex = 4
        LblAuthor.Text = "Author"
        ' 
        ' LblLibraryId
        ' 
        LblLibraryId.AutoSize = True
        LblLibraryId.Location = New Point(74, 217)
        LblLibraryId.Name = "LblLibraryId"
        LblLibraryId.Size = New Size(56, 15)
        LblLibraryId.TabIndex = 5
        LblLibraryId.Text = "Library Id"
        ' 
        ' BtnBack
        ' 
        BtnBack.Location = New Point(75, 269)
        BtnBack.Name = "BtnBack"
        BtnBack.Size = New Size(75, 23)
        BtnBack.TabIndex = 6
        BtnBack.Text = "Back"
        BtnBack.UseVisualStyleBackColor = True
        ' 
        ' BtnSearch
        ' 
        BtnSearch.Location = New Point(214, 273)
        BtnSearch.Name = "BtnSearch"
        BtnSearch.Size = New Size(75, 23)
        BtnSearch.TabIndex = 7
        BtnSearch.Text = "Search"
        BtnSearch.UseVisualStyleBackColor = True
        ' 
        ' BtnAddNew
        ' 
        BtnAddNew.Location = New Point(364, 275)
        BtnAddNew.Name = "BtnAddNew"
        BtnAddNew.Size = New Size(75, 23)
        BtnAddNew.TabIndex = 8
        BtnAddNew.Text = "Add New"
        BtnAddNew.UseVisualStyleBackColor = True
        ' 
        ' BtnClear
        ' 
        BtnClear.Location = New Point(78, 321)
        BtnClear.Name = "BtnClear"
        BtnClear.Size = New Size(75, 23)
        BtnClear.TabIndex = 9
        BtnClear.Text = "Clear"
        BtnClear.UseVisualStyleBackColor = True
        ' 
        ' BtnDelete
        ' 
        BtnDelete.Location = New Point(216, 330)
        BtnDelete.Name = "BtnDelete"
        BtnDelete.Size = New Size(75, 23)
        BtnDelete.TabIndex = 10
        BtnDelete.Text = "Delete"
        BtnDelete.UseVisualStyleBackColor = True
        ' 
        ' BtnUpdate
        ' 
        BtnUpdate.Location = New Point(371, 328)
        BtnUpdate.Name = "BtnUpdate"
        BtnUpdate.Size = New Size(75, 23)
        BtnUpdate.TabIndex = 11
        BtnUpdate.Text = "Update"
        BtnUpdate.UseVisualStyleBackColor = True
        ' 
        ' TxtSerialNumber
        ' 
        TxtSerialNumber.Location = New Point(255, 53)
        TxtSerialNumber.Name = "TxtSerialNumber"
        TxtSerialNumber.Size = New Size(100, 23)
        TxtSerialNumber.TabIndex = 12
        ' 
        ' TxtBookName
        ' 
        TxtBookName.Location = New Point(253, 84)
        TxtBookName.Name = "TxtBookName"
        TxtBookName.Size = New Size(100, 23)
        TxtBookName.TabIndex = 13
        ' 
        ' TxtPublisher
        ' 
        TxtPublisher.Location = New Point(252, 111)
        TxtPublisher.Name = "TxtPublisher"
        TxtPublisher.Size = New Size(100, 23)
        TxtPublisher.TabIndex = 14
        ' 
        ' TxtNumberOfCopies
        ' 
        TxtNumberOfCopies.Location = New Point(251, 140)
        TxtNumberOfCopies.Name = "TxtNumberOfCopies"
        TxtNumberOfCopies.Size = New Size(100, 23)
        TxtNumberOfCopies.TabIndex = 15
        ' 
        ' TxtAuthor
        ' 
        TxtAuthor.Location = New Point(250, 168)
        TxtAuthor.Name = "TxtAuthor"
        TxtAuthor.Size = New Size(100, 23)
        TxtAuthor.TabIndex = 16
        ' 
        ' TxtLibraryId
        ' 
        TxtLibraryId.Location = New Point(250, 208)
        TxtLibraryId.Name = "TxtLibraryId"
        TxtLibraryId.Size = New Size(100, 23)
        TxtLibraryId.TabIndex = 17
        ' 
        ' Book
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(TxtLibraryId)
        Controls.Add(TxtAuthor)
        Controls.Add(TxtNumberOfCopies)
        Controls.Add(TxtPublisher)
        Controls.Add(TxtBookName)
        Controls.Add(TxtSerialNumber)
        Controls.Add(BtnUpdate)
        Controls.Add(BtnDelete)
        Controls.Add(BtnClear)
        Controls.Add(BtnAddNew)
        Controls.Add(BtnSearch)
        Controls.Add(BtnBack)
        Controls.Add(LblLibraryId)
        Controls.Add(LblAuthor)
        Controls.Add(LblNumberOfCopies)
        Controls.Add(LblPublisher)
        Controls.Add(LblBookName)
        Controls.Add(LblSerialNumber)
        Name = "Book"
        Text = "Book Record"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LblSerialNumber As Label
    Friend WithEvents LblBookName As Label
    Friend WithEvents LblPublisher As Label
    Friend WithEvents LblNumberOfCopies As Label
    Friend WithEvents LblAuthor As Label
    Friend WithEvents LblLibraryId As Label
    Friend WithEvents BtnBack As Button
    Friend WithEvents BtnSearch As Button
    Friend WithEvents BtnAddNew As Button
    Friend WithEvents BtnClear As Button
    Friend WithEvents BtnDelete As Button
    Friend WithEvents BtnUpdate As Button
    Friend WithEvents TxtSerialNumber As TextBox
    Friend WithEvents TxtBookName As TextBox
    Friend WithEvents TxtPublisher As TextBox
    Friend WithEvents TxtNumberOfCopies As TextBox
    Friend WithEvents TxtAuthor As TextBox
    Friend WithEvents TxtLibraryId As TextBox
End Class
