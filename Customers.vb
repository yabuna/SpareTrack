Public Class Customers
    Private selectedId As Integer = -1
    Private selectedName As String = ""

    Private Sub Customers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.Apply(Me)
        LoadGrid()
    End Sub

    Private Sub LoadGrid()
        Try
            Db.BindGrid(DataGridView1,
                "SELECT [CustomerID], [CustomerName] AS [Customer], [Phone] AS [Telephone], [Address], " &
                "Format([CreatedOn],'dd/mm/yyyy') AS [Since] FROM [Customers] ORDER BY [CustomerName]")
            Db.HideColumn(DataGridView1, "CustomerID")
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex < 0 Then Return
        Try
            Dim id As Integer = Convert.ToInt32(DataGridView1.Rows(e.RowIndex).Cells("CustomerID").Value)
            Dim dt As DataTable = Db.Table("SELECT [CustomerName], [Phone], [Address] FROM [Customers] WHERE [CustomerID] = ?", id)
            If dt.Rows.Count = 0 Then Return
            selectedId = id
            selectedName = Db.AsStr(dt.Rows(0)("CustomerName"))
            txtname.Text = selectedName
            txtphone.Text = Db.AsStr(dt.Rows(0)("Phone"))
            txtaddress.Text = Db.AsStr(dt.Rows(0)("Address"))
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Function IsWalkIn() As Boolean
        Return selectedId >= 0 AndAlso String.Equals(selectedName, Db.WalkIn, StringComparison.OrdinalIgnoreCase)
    End Function

    Private Function Valid() As Boolean
        If txtname.Text.Trim().Length = 0 Then
            Db.Warn("Please enter the customer's name.")
            txtname.Focus()
            Return False
        End If
        Dim phone As String = txtphone.Text.Trim()
        If phone.Length > 0 AndAlso Not Db.IsValidPhone(phone) Then
            Db.Warn("Please enter a valid telephone number.")
            txtphone.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If selectedId >= 0 Then
            Db.Warn("This customer is already saved. Use UPDATE to change it, or CLEAR to add a new one.")
            Return
        End If
        If Not Valid() Then Return
        Try
            If String.Equals(txtname.Text.Trim(), Db.WalkIn, StringComparison.OrdinalIgnoreCase) Then
                Db.Warn("'" & Db.WalkIn & "' already exists and is used for over-the-counter sales.")
                Return
            End If
            Dim phone As String = txtphone.Text.Trim()
            If phone.Length > 0 Then
                Dim dup As Integer = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM [Customers] WHERE [CustomerName] = ? AND [Phone] = ?", txtname.Text.Trim(), phone))
                If dup > 0 AndAlso Not Db.Confirm("A customer with this name and telephone is already saved. Save anyway?") Then Return
            End If
            Db.Exec("INSERT INTO [Customers] ([CustomerName], [Phone], [Address], [CreatedOn]) VALUES (?, ?, ?, ?)",
                    txtname.Text.Trim(), phone, txtaddress.Text.Trim(), Now)
            Db.Info("Customer saved.")
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If selectedId < 0 Then
            Db.Warn("Click a customer in the list first, then change the details and press UPDATE.")
            Return
        End If
        If IsWalkIn() Then
            Db.Warn("The walk-in customer is built in and cannot be changed.")
            Return
        End If
        If Not Valid() Then Return
        Try
            Db.Exec("UPDATE [Customers] SET [CustomerName] = ?, [Phone] = ?, [Address] = ? WHERE [CustomerID] = ?",
                    txtname.Text.Trim(), txtphone.Text.Trim(), txtaddress.Text.Trim(), selectedId)
            Db.Info("Customer updated.")
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If selectedId < 0 Then
            Db.Warn("Click a customer in the list first, then press DELETE.")
            Return
        End If
        If IsWalkIn() Then
            Db.Warn("The walk-in customer is built in and cannot be deleted.")
            Return
        End If
        Try
            If Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM [Sales] WHERE [CustomerID] = ?", selectedId)) > 0 Then
                Db.Warn("This customer has sales history and cannot be deleted.")
                Return
            End If
            If Not Db.Confirm("Delete customer " & txtname.Text.Trim() & "?") Then Return
            Db.Exec("DELETE FROM [Customers] WHERE [CustomerID] = ?", selectedId)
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
        selectedName = ""
        txtname.Clear()
        txtphone.Clear()
        txtaddress.Clear()
        txtname.Focus()
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub

    Private Sub txtname_TextChanged(sender As Object, e As EventArgs) Handles txtname.TextChanged

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class
