Imports System.Data.OleDb

Public Class Book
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

    Private Sub Book_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call Connection()
    End Sub

    Private Sub BtnAddNew_Click(sender As Object, e As EventArgs) Handles BtnAddNew.Click
        Try

            cmd = New OleDbCommand
            With cmd
                .Connection = cnn
                .CommandType = CommandType.Text
                .CommandText = "INSERT INTO [Books] ([SerialNumber],[BookName],[Publisher],[NumberOfCopies],[Author],[LibraryId]) VALUES (@SerialNumber,@BookName,@Publisher,@NumberOfCopies,@Author,@LibraryId)"
                .Parameters.Add(New OleDbParameter("@SerialNumber", OleDbType.VarChar, 255, TxtSerialNumber.Text))
                .Parameters.Add(New OleDbParameter("@BookName", OleDbType.VarChar, 255, TxtBookName.Text))
                .Parameters.Add(New OleDbParameter("@Publisher", OleDbType.VarChar, 255, TxtPublisher.Text))
                .Parameters.Add(New OleDbParameter("@NumberOfCopies", OleDbType.VarChar, 255, TxtNumberOfCopies.Text))
                .Parameters.Add(New OleDbParameter("@Author", OleDbType.VarChar, 255, TxtAuthor.Text))
                .Parameters.Add(New OleDbParameter("@LibraryId", OleDbType.VarChar, 255, TxtLibraryId.Text))

                ' RUN THE COMMAND
                cmd.Parameters("@SerialNumber").Value = TxtSerialNumber.Text
                cmd.Parameters("@BookName").Value = TxtBookName.Text
                cmd.Parameters("@Publisher").Value = TxtPublisher.Text
                cmd.Parameters("@NumberOfCopies").Value = TxtNumberOfCopies.Text
                cmd.Parameters("@Author").Value = TxtAuthor.Text
                cmd.Parameters("@LibraryId").Value = TxtLibraryId.Text

                cmd.ExecuteNonQuery()
                MsgBox("Record Added Successfully.", MsgBoxStyle.Information)
                TxtSerialNumber.Text = ""
                TxtBookName.Text = ""
                TxtPublisher.Text = ""
                TxtNumberOfCopies.Text = ""
                TxtAuthor.Text = ""
                TxtLibraryId.Text = ""
                Exit Sub
            End With
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        Me.Hide()
        Menu.Show()
    End Sub

    Private Sub BtnSearch_Click(sender As Object, e As EventArgs) Handles BtnSearch.Click
        Dim dts As New DataSet
        Dim dtt As New DataTable
        dts.Tables.Add(dtt)
        Dim dta As New OleDbDataAdapter
        dta = New OleDbDataAdapter("SELECT * FROM [Books] Where SerialNumber='" + TxtSerialNumber.Text + "'", cnn)
        dta.Fill(dtt)
        If dtt.Rows.Count() > 0 Then
            TxtSerialNumber.Text = dtt.Rows(0).Item(0)
            TxtBookName.Text = dtt.Rows(0).Item(1)
            TxtPublisher.Text = dtt.Rows(0).Item(2)
            TxtNumberOfCopies.Text = dtt.Rows(0).Item(3)
            TxtAuthor.Text = dtt.Rows(0).Item(4)
            TxtLibraryId.Text = dtt.Rows(0).Item(5)
            MessageBox.Show("Record Searched Successfully")
        Else
            MessageBox.Show("Record Not Found")
            TxtSerialNumber.Text = ""
            TxtBookName.Text = ""
            TxtPublisher.Text = ""
            TxtNumberOfCopies.Text = ""
            TxtAuthor.Text = ""
            TxtLibraryId.Text = ""
        End If
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        Try

            cmd = New OleDbCommand
            With cmd
                .Connection = cnn
                .CommandType = CommandType.Text
                .CommandText = "DELETE from [Books] where SerialNumber =@SerialNumber"
                .Parameters.AddWithValue("@SerialNumber", TxtSerialNumber.Text)

                ' RUN THE COMMAND
                cmd.ExecuteNonQuery()
                MsgBox("Record Deleted Successfully.", MsgBoxStyle.Information)
                TxtSerialNumber.Text = ""
                TxtBookName.Text = ""
                TxtPublisher.Text = ""
                TxtNumberOfCopies.Text = ""
                TxtAuthor.Text = ""
                TxtLibraryId.Text = ""
                Exit Sub
            End With
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub BtnUpdate_Click(sender As Object, e As EventArgs) Handles BtnUpdate.Click
        Try

            cmd = New OleDbCommand
            With cmd
                .Connection = cnn
                .CommandType = CommandType.Text
                .CommandText = "UPDATE [Books] SET SerialNumber=@SerialNumber, BookName=@BookName, Publisher=@Publisher, NumberOfCopies=@NumberOfCopies, Author=@Author, LibraryId=@LibraryId Where SerialNumber=@SerialNumber"

                .Parameters.AddWithValue("@SerialNumber", TxtSerialNumber.Text)
                .Parameters.AddWithValue("@BookName", TxtBookName.Text)
                .Parameters.AddWithValue("@Publisher", TxtPublisher.Text)
                .Parameters.AddWithValue("@NumberOfCopies", TxtNumberOfCopies.Text)
                .Parameters.AddWithValue("@Author", TxtAuthor.Text)
                .Parameters.AddWithValue("@LibraryId", TxtLibraryId.Text)


                ' RUN THE COMMAND
                cmd.ExecuteNonQuery()
                MsgBox("Record Updated Successfully.", MsgBoxStyle.Information)
                TxtSerialNumber.Text = ""
                TxtBookName.Text = ""
                TxtPublisher.Text = ""
                TxtNumberOfCopies.Text = ""
                TxtAuthor.Text = ""
                TxtLibraryId.Text = ""
                Exit Sub
            End With
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
        TxtSerialNumber.Text = ""
        TxtBookName.Text = ""
        TxtPublisher.Text = ""
        TxtNumberOfCopies.Text = ""
        TxtAuthor.Text = ""
        TxtLibraryId.Text = ""
    End Sub
End Class