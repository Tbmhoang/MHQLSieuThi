
Imports System.Data.SqlClient

Public Class MainForm
    Dim conn As New SqlConnection("Server=ADMIN\SQLEXPRESS;Database=WinmartDB;Trusted_Connection=True;")
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            LoadCategories()
            LoadProducts()
        End Sub

        Private Sub LoadCategories()
            Dim da As New SqlDataAdapter("SELECT * FROM Categories", conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            cboCategory.DataSource = dt
            cboCategory.DisplayMember = "CategoryName"
            cboCategory.ValueMember = "CategoryID"
        End Sub

        Private Sub LoadProducts()
            Dim da As New SqlDataAdapter("SELECT p.ProductID, p.ProductName, p.Price, p.Quantity, c.CategoryName 
                                      FROM Products p JOIN Categories c ON p.CategoryID=c.CategoryID", conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvProducts.DataSource = dt
        End Sub

        Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
            Dim cmd As New SqlCommand("INSERT INTO Products (ProductName,Price,Quantity,CategoryID) VALUES (@n,@p,@q,@c)", conn)
            cmd.Parameters.AddWithValue("@n", txtName.Text)
            cmd.Parameters.AddWithValue("@p", Decimal.Parse(txtPrice.Text))
            cmd.Parameters.AddWithValue("@q", Integer.Parse(txtQuantity.Text))
            cmd.Parameters.AddWithValue("@c", cboCategory.SelectedValue)

            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadProducts()
        End Sub

        Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
            Dim cmd As New SqlCommand("UPDATE Products SET ProductName=@n, Price=@p, Quantity=@q, CategoryID=@c WHERE ProductID=@id", conn)
            cmd.Parameters.AddWithValue("@id", Integer.Parse(txtID.Text))
            cmd.Parameters.AddWithValue("@n", txtName.Text)
            cmd.Parameters.AddWithValue("@p", Decimal.Parse(txtPrice.Text))
            cmd.Parameters.AddWithValue("@q", Integer.Parse(txtQuantity.Text))
            cmd.Parameters.AddWithValue("@c", cboCategory.SelectedValue)

            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadProducts()
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            Dim cmd As New SqlCommand("DELETE FROM Products WHERE ProductID=@id", conn)
            cmd.Parameters.AddWithValue("@id", Integer.Parse(txtID.Text))

            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadProducts()
        End Sub

        Private Sub dgvProducts_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProducts.CellClick
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow = dgvProducts.Rows(e.RowIndex)
                txtID.Text = row.Cells("ProductID").Value.ToString()
                txtName.Text = row.Cells("ProductName").Value.ToString()
                txtPrice.Text = row.Cells("Price").Value.ToString()
                txtQuantity.Text = row.Cells("Quantity").Value.ToString()
                cboCategory.Text = row.Cells("CategoryName").Value.ToString()
            End If
        End Sub
        Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
            Application.Exit()
        End Sub
    End Class