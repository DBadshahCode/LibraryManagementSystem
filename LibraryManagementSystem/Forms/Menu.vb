Public Class Menu
    Private Sub LinkStudentRecord_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkStudentRecord.LinkClicked
        Me.Hide()
        Student.Show()
    End Sub

    Private Sub LinkBookRecord_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkBookRecord.LinkClicked
        Me.Hide()
        Book.Show()
    End Sub

    Private Sub BtnExit_Click(sender As Object, e As EventArgs) Handles BtnExit.Click
        Application.Exit()
    End Sub

    Private Sub LinkAboutUs_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkAboutUs.LinkClicked
        Me.Hide()
        AboutUs.Show()
    End Sub
End Class