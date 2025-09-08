
Imports System.Data.SqlClient

Public Class RegisterForm
    Dim conn As New SqlConnection("Server=ADMIN\SQLEXPRESS;Database=WinmartDB;Trusted_Connection=True;")

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Dim cmd As New SqlCommand("INSERT INTO Users (Username,Password,FullName) VALUES (@u,@p,@f)", conn)
        cmd.Parameters.AddWithValue("@u", txtUsername.Text)
        cmd.Parameters.AddWithValue("@p", txtPassword.Text)
        cmd.Parameters.AddWithValue("@f", txtFullName.Text)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()
        MessageBox.Show("Đăng ký thành công!")
        LoginForm.Show()
        Me.Hide()
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        LoginForm.Show()
        Me.Hide()
    End Sub


End Class

    