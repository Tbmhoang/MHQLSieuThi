
Imports System.Data.SqlClient

Public Class LoginForm
    Dim conn As New SqlConnection("Server=ADMIN\SQLEXPRESS;Database=WinmartDB;Trusted_Connection=True;")


    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
            Dim cmd As New SqlCommand("SELECT * FROM Users WHERE Username=@u AND Password=@p", conn)
            cmd.Parameters.AddWithValue("@u", txtUsername.Text)
            cmd.Parameters.AddWithValue("@p", txtPassword.Text)

            conn.Open()
            Dim dr As SqlDataReader = cmd.ExecuteReader()
            If dr.HasRows Then
                Me.Hide()
                MainForm.Show()
            Else
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!")
            End If
            conn.Close()
        End Sub

        Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
            RegisterForm.Show()
            Me.Hide()
        End Sub
    End Class