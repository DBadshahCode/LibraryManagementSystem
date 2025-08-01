Imports System.Data.OleDb

Public Class Student
    Public cnn As New OleDbConnection
    Public cmd As New OleDbCommand
    Public dtr As OleDbDataReader

    Public Sub Connection()
        cnn = New OleDbConnection
        With cnn
            'Provider must be Microsoft.Jet.OLEDB.4.0, find the access file, and test the connection
            .ConnectionString = Configuration.ConfigurationManager.ConnectionStrings("LibraryDB").ConnectionString
            .Open()
        End With
    End Sub

    Private Sub Student_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call Connection()
    End Sub

    Private Sub BtnAddNew_Click(sender As Object, e As EventArgs) Handles BtnAddNew.Click
        Try

            cmd = New OleDbCommand
            With cmd
                .Connection = cnn
                .CommandType = CommandType.Text
                .CommandText = "INSERT INTO [Students] (StudentId,StudentName,BookName1,IssueDate1,ReturnDate1,BookName2,IssueDate2,ReturnDate2) VALUES (@StudentId,@StudentName,@BookName1,@IssueDate1,@ReturnDate1,@BookName2,@IssueDate2,@ReturnDate2)"
                .Parameters.Add(New OleDbParameter("@StudentId", OleDbType.VarChar, 255, TxtStudentId.Text))
                .Parameters.Add(New OleDbParameter("@StudentName", OleDbType.VarChar, 255, TxtStudentName.Text))
                .Parameters.Add(New OleDbParameter("@BookName1", OleDbType.VarChar, 255, TxtBookName1.Text))
                .Parameters.Add(New OleDbParameter("@IssueDate1", OleDbType.Date))
                .Parameters.Add(New OleDbParameter("@ReturnDate1", OleDbType.Date))
                .Parameters.Add(New OleDbParameter("@BookName2", OleDbType.VarChar, 255, TxtBookName2.Text))
                .Parameters.Add(New OleDbParameter("@IssueDate2", OleDbType.Date))
                .Parameters.Add(New OleDbParameter("@ReturnDate2", OleDbType.Date))

                ' RUN THE COMMAND
                cmd.Parameters("@StudentId").Value = TxtStudentId.Text
                cmd.Parameters("@StudentName").Value = TxtStudentName.Text
                cmd.Parameters("@BookName1").Value = TxtBookName1.Text
                cmd.Parameters("@IssueDate1").Value = DtpIssueDate1.Value
                cmd.Parameters("@ReturnDate1").Value = DtpReturnDate1.Value
                cmd.Parameters("@BookName2").Value = TxtBookName2.Text
                cmd.Parameters("@IssueDate2").Value = DtpIssueDate2.Value
                cmd.Parameters("@ReturnDate2").Value = DtpReturnDate2.Value

                cmd.ExecuteNonQuery()
                MsgBox("Record Added Successfully.", MsgBoxStyle.Information)
                TxtStudentId.Text = ""
                TxtStudentName.Text = ""
                TxtBookName1.Text = ""
                DtpIssueDate1.ResetText()
                DtpReturnDate1.ResetText()
                TxtBookName2.Text = ""
                DtpIssueDate2.ResetText()
                DtpReturnDate2.ResetText()
                Exit Sub
            End With
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
        TxtStudentId.Text = ""
        TxtStudentName.Text = ""
        TxtBookName1.Text = ""
        DtpIssueDate1.ResetText()
        DtpReturnDate1.ResetText()
        TxtBookName2.Text = ""
        DtpIssueDate2.ResetText()
        DtpReturnDate2.ResetText()
    End Sub

    Private Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        Me.Hide()
        Menu.Show()
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        Try

            cmd = New OleDbCommand
            With cmd
                .Connection = cnn
                .CommandType = CommandType.Text
                .CommandText = "DELETE from [Students] where StudentId =@StudentId"
                .Parameters.AddWithValue("@StudentId", TxtStudentId.Text)

                ' RUN THE COMMAND
                cmd.ExecuteNonQuery()
                MsgBox("Record Deleted Successfully.", MsgBoxStyle.Information)
                TxtStudentId.Text = ""
                TxtStudentName.Text = ""
                TxtBookName1.Text = ""
                DtpIssueDate1.ResetText()
                DtpReturnDate1.ResetText()
                TxtBookName2.Text = ""
                DtpIssueDate2.ResetText()
                DtpReturnDate2.ResetText()
                Exit Sub
            End With
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub BtnSearch_Click(sender As Object, e As EventArgs) Handles BtnSearch.Click
        Dim dts As New DataSet
        Dim dtt As New DataTable
        dts.Tables.Add(dtt)
        Dim dta As New OleDbDataAdapter
        dta = New OleDbDataAdapter("SELECT * FROM [Students] Where StudentId='" + TxtStudentId.Text + "'", cnn)
        dta.Fill(dtt)
        If dtt.Rows.Count() > 0 Then
            TxtStudentId.Text = dtt.Rows(0).Item(0)
            TxtStudentName.Text = dtt.Rows(0).Item(1)
            TxtBookName1.Text = dtt.Rows(0).Item(2)
            DtpIssueDate1.Value = Convert.ToDateTime(dtt.Rows(0).Item(3))
            DtpReturnDate1.Value = Convert.ToDateTime(dtt.Rows(0).Item(4))
            TxtBookName2.Text = dtt.Rows(0).Item(5)
            DtpIssueDate2.Value = Convert.ToDateTime(dtt.Rows(0).Item(6))
            DtpReturnDate2.Value = Convert.ToDateTime(dtt.Rows(0).Item(7))
            MessageBox.Show("Record Searched Successfully")
        Else
            MessageBox.Show("Record Not Found")
            TxtStudentId.Text = ""
            TxtStudentName.Text = ""
            TxtBookName1.Text = ""
            DtpIssueDate1.ResetText()
            DtpReturnDate1.ResetText()
            TxtBookName2.Text = ""
            DtpIssueDate2.ResetText()
            DtpReturnDate2.ResetText()
        End If
    End Sub

    Private Sub BtnUpdate_Click(sender As Object, e As EventArgs) Handles BtnUpdate.Click
        Try

            cmd = New OleDbCommand
            With cmd
                .Connection = cnn
                .CommandType = CommandType.Text
                .CommandText = "UPDATE [Students] SET StudentId=@StudentId, StudentName=@StudentName, BookName1=@BookName1, IssueDate1=@IssueDate1, ReturnDate1=@ReturnDate1, BookName2=@BookName2, IssueDate2=@IssueDate2, ReturnDate2=@ReturnDate2 Where StudentId=@StudentId"

                .Parameters.AddWithValue("@StudentId", TxtStudentId.Text)
                .Parameters.AddWithValue("@StudentName", TxtStudentName.Text)
                .Parameters.AddWithValue("@BookName1", TxtBookName1.Text)
                .Parameters.AddWithValue("@IssueDate1", Convert.ToDateTime(DtpIssueDate1.Value))
                .Parameters.AddWithValue("@ReturnDate1", Convert.ToDateTime(DtpReturnDate1.Value))
                .Parameters.AddWithValue("@BookName2", TxtBookName2.Text)
                .Parameters.AddWithValue("@IssueDate2", Convert.ToDateTime(DtpIssueDate2.Value))
                .Parameters.AddWithValue("@ReturnDate2", Convert.ToDateTime(DtpReturnDate2.Value))


                ' RUN THE COMMAND
                cmd.ExecuteNonQuery()
                MsgBox("Record Updated Successfully.", MsgBoxStyle.Information)
                TxtStudentId.Text = ""
                TxtStudentName.Text = ""
                TxtBookName1.Text = ""
                DtpIssueDate1.ResetText()
                DtpReturnDate1.ResetText()
                TxtBookName2.Text = ""
                DtpIssueDate2.ResetText()
                DtpReturnDate2.ResetText()
                Exit Sub
            End With
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub
End Class