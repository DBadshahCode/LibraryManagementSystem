Imports System.Data.OleDb

Public Class Register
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

    Private Sub Register_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call Connection()
    End Sub

    Private Sub BtnSignUp_Click(sender As Object, e As EventArgs) Handles BtnSignUp.Click
        Try

            cmd = New OleDbCommand
            With cmd
                .Connection = cnn
                .CommandType = CommandType.Text
                .CommandText = "INSERT INTO [Registrations] ([UserId],[Username],[Password],[City],[State],[Country]) VALUES (@UserId,@Username,@Password,@City,@State,@Country)"
                .Parameters.Add(New OleDbParameter("@UserId", OleDbType.VarChar, 255, TxtEmail.Text))
                .Parameters.Add(New OleDbParameter("@Username", OleDbType.VarChar, 255, TxtUsername.Text))
                .Parameters.Add(New OleDbParameter("@Password", OleDbType.VarChar, 255, TxtPassword.Text))
                .Parameters.Add(New OleDbParameter("@City", OleDbType.VarChar, 255, TxtCity.Text))
                .Parameters.Add(New OleDbParameter("@State", OleDbType.VarChar, 255, TxtState.Text))
                .Parameters.Add(New OleDbParameter("@Country", OleDbType.VarChar, 255, TxtCountry.Text))

                ' RUN THE COMMAND
                cmd.Parameters("@UserId").Value = TxtEmail.Text
                cmd.Parameters("@Username").Value = TxtUsername.Text
                cmd.Parameters("@Password").Value = TxtPassword.Text
                cmd.Parameters("@City").Value = TxtCity.Text
                cmd.Parameters("@State").Value = TxtState.Text
                cmd.Parameters("@Country").Value = TxtCountry.Text

                cmd.ExecuteNonQuery()
                MsgBox("Signed up Successfully.", MsgBoxStyle.Information)
                TxtEmail.Text = ""
                TxtUsername.Text = ""
                TxtPassword.Text = ""
                TxtCity.Text = ""
                TxtState.Text = ""
                TxtCountry.Text = ""
                Me.Hide()
                Menu.Show()
                Exit Sub
            End With
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
        Me.Hide()
        Login.Show()
    End Sub
End Class