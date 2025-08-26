Public Class LogInForm
    Private Sub LogInForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = FormBorderStyle.None
    End Sub

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        AdminDashboard.Show()
        Me.Hide()

    End Sub
End Class
