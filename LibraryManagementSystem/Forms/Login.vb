Imports System.Data.OleDb

Public Class Login
    Inherits Form

    Private Sub BtnExit_Click(sender As Object, e As EventArgs) Handles BtnExit.Click
        Application.Exit()
    End Sub

    Private Sub BtnLogin_Click(sender As Object, e As EventArgs) Handles BtnLogin.Click
        Dim cnn As New OleDbConnection(Configuration.ConfigurationManager.ConnectionStrings("LibraryDB").ConnectionString)
        Dim cmd As OleDbCommand

        Dim sql = $"SELECT [Username] ,[Password] FROM [Registrations] WHERE [Username]='" & TxtUsername.Text & "'
                    AND [Password]='" & TxtPassword.Text & "'"

        cmd = New OleDbCommand(sql, cnn)
        cnn.Open()
        Dim dr As OleDbDataReader = cmd.ExecuteReader

        Try
            If dr.Read = False Then
                MessageBox.Show("Authentication failed...")
                Me.Show()
            Else
                MessageBox.Show("Login successfully...")
                TxtUsername.Text = ""
                TxtPassword.Text = ""
                Me.Hide()
                Menu.Show()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        cnn.Close()
    End Sub

    Private Sub BtnSignUp_Click(sender As Object, e As EventArgs) Handles BtnSignUp.Click
        Me.Hide()
        Register.Show()
    End Sub
End Class
