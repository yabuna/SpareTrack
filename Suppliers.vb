Public Class Suppliers
    Private selectedId As Integer = -1

    Private Sub Suppliers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.Apply(Me)
        LoadGrid()
    End Sub

    Private Sub LoadGrid()
        Try
            Db.BindGrid(DataGridView1,
                "SELECT [SupplierID], [SupplierName] AS [Supplier], [Phone] AS [Telephone], [Email], [Address] " &
                "FROM [Suppliers] ORDER BY [SupplierName]")
            Db.HideColumn(DataGridView1, "SupplierID")
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex < 0 Then Return
        Try
            Dim id As Integer = Convert.ToInt32(DataGridView1.Rows(e.RowIndex).Cells("SupplierID").Value)
            Dim dt As DataTable = Db.Table("SELECT [SupplierName], [Phone], [Email], [Address] FROM [Suppliers] WHERE [SupplierID] = ?", id)
            If dt.Rows.Count = 0 Then Return
            selectedId = id
            txtname.Text = Db.AsStr(dt.Rows(0)("SupplierName"))
            txtphone.Text = Db.AsStr(dt.Rows(0)("Phone"))
            txtemail.Text = Db.AsStr(dt.Rows(0)("Email"))
            txtaddress.Text = Db.AsStr(dt.Rows(0)("Address"))
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Function Valid() As Boolean
        If txtname.Text.Trim().Length = 0 Then
            Db.Warn("Please enter the supplier's name.")
            txtname.Focus()
            Return False
        End If
        Dim phone As String = txtphone.Text.Trim()
        If phone.Length > 0 AndAlso Not Db.IsValidPhone(phone) Then
            Db.Warn("Please enter a valid telephone number.")
            txtphone.Focus()
            Return False
        End If
        Dim email As String = txtemail.Text.Trim()
        If email.Length > 0 AndAlso Not Db.IsValidEmail(email) Then
            Db.Warn("Please enter a valid email address.")
            txtemail.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If selectedId >= 0 Then
            Db.Warn("This supplier is already saved. Use UPDATE to change it, or CLEAR to add a new one.")
            Return
        End If
        If Not Valid() Then Return
        Try
            Dim dup As Integer = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM [Suppliers] WHERE [SupplierName] = ?", txtname.Text.Trim()))
            If dup > 0 AndAlso Not Db.Confirm("A supplier with this name already exists. Save anyway?") Then Return

            Db.Exec("INSERT INTO [Suppliers] ([SupplierName], [Phone], [Email], [Address], [CreatedOn]) VALUES (?, ?, ?, ?, ?)",
                    txtname.Text.Trim(), txtphone.Text.Trim(), txtemail.Text.Trim(), txtaddress.Text.Trim(), Now)
            Db.Info("Supplier saved.")
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If selectedId < 0 Then
            Db.Warn("Click a supplier in the list first, then change the details and press UPDATE.")
            Return
        End If
        If Not Valid() Then Return
        Try
            Db.Exec("UPDATE [Suppliers] SET [SupplierName] = ?, [Phone] = ?, [Email] = ?, [Address] = ? WHERE [SupplierID] = ?",
                    txtname.Text.Trim(), txtphone.Text.Trim(), txtemail.Text.Trim(), txtaddress.Text.Trim(), selectedId)
            Db.Info("Supplier updated.")
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If selectedId < 0 Then
            Db.Warn("Click a supplier in the list first, then press DELETE.")
            Return
        End If
        Try
            If Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM [Purchases] WHERE [SupplierID] = ?", selectedId)) > 0 Then
                Db.Warn("This supplier has purchase history and cannot be deleted.")
                Return
            End If
            If Not Db.Confirm("Delete supplier " & txtname.Text.Trim() & "?") Then Return
            Db.Exec("DELETE FROM [Suppliers] WHERE [SupplierID] = ?", selectedId)
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub btnclear_Click(sender As Object, e As EventArgs) Handles btnclear.Click
        ClearForm()
    End Sub

    Private Sub ClearForm()
        selectedId = -1
        txtname.Clear()
        txtphone.Clear()
        txtemail.Clear()
        txtaddress.Clear()
        txtname.Focus()
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub
End Class
