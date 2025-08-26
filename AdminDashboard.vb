Public Class AdminDashboard
    Private Sub AdminDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = FormBorderStyle.None
    End Sub

    Private Sub lblAllEmployees_Click(sender As Object, e As EventArgs) Handles lblAllEmployees.Click
        Me.Hide()
        AllEmployee.Show()
    End Sub

    Private Sub lblAddEmployees_Click(sender As Object, e As EventArgs) Handles lblAddEmployees.Click
        Me.Hide()
        AddEmployees.Show()
    End Sub

    Private Sub lblAttendance_Click(sender As Object, e As EventArgs) Handles lblAttendance.Click
        Me.Hide()
        Attendance.Show()
    End Sub

    Private Sub lblLeave_Click(sender As Object, e As EventArgs) Handles lblLeave.Click
        Me.Hide()
        LeaveManagement.Show()
    End Sub

    Private Sub lblSalary_Click(sender As Object, e As EventArgs) Handles lblSalary.Click
        Me.Hide()
        SalaryProcessing.Show()
    End Sub

    Private Sub lblPaySlips_Click(sender As Object, e As EventArgs) Handles lblPaySlips.Click
        Me.Hide()
        PaySlip.Show()
    End Sub


End Class