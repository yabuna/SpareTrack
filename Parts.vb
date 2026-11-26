Imports System.Data.OleDb
Public Class Parts
    Private selectedId As Integer = -1

    Private Sub Parts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.Apply(Me)
        Try
            LoadCategories()
            LoadGrid()
            ClearForm()
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub LoadCategories()
        Dim keep As String = cbxcategory.Text
        cbxcategory.Items.Clear()
        For Each r As DataRow In Db.Table("SELECT [CategoryName] FROM [Categories] ORDER BY [CategoryName]").Rows
            cbxcategory.Items.Add(Convert.ToString(r("CategoryName")))
        Next
        cbxcategory.Text = keep
    End Sub

    Private Sub LoadGrid()
        Dim sql As String =
            "SELECT p.[PartID], p.[PartNo] AS [Part No], p.[PartName] AS [Part Name], c.[CategoryName] AS [Category], p.[Brand], " &
            "p.[Compatible] AS [Fits], Format(p.[BuyPrice],'#,##0.00') AS [Buy Price], Format(p.[SellPrice],'#,##0.00') AS [Sell Price], " &
            "p.[Quantity] AS [In Stock], p.[ReorderLevel] AS [Reorder At], p.[Location] AS [Shelf] " &
            "FROM [Parts] AS p LEFT JOIN [Categories] AS c ON c.[CategoryID] = p.[CategoryID] "
        Dim term As String = txtsearch.Text.Trim()
        If term.Length = 0 Then
            Db.BindGrid(DataGridView1, sql & "ORDER BY p.[PartNo]")
        Else
            Dim pattern As String = "%" & term & "%"
            Db.BindGrid(DataGridView1,
                sql & "WHERE p.[PartNo] LIKE ? OR p.[PartName] LIKE ? OR p.[Brand] LIKE ? OR p.[Compatible] LIKE ? ORDER BY p.[PartNo]",
                pattern, pattern, pattern, pattern)
        End If
        Db.HideColumn(DataGridView1, "PartID")
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        Try
            LoadGrid()
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    ' click a row to load the part into the form for editing
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex < 0 Then Return
        Try
            LoadPart(Convert.ToInt32(DataGridView1.Rows(e.RowIndex).Cells("PartID").Value))
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub LoadPart(ByVal id As Integer)
        Dim dt As DataTable = Db.Table(
            "SELECT p.[PartNo], p.[PartName], c.[CategoryName], p.[Brand], p.[Compatible], p.[BuyPrice], p.[SellPrice], " &
            "p.[Quantity], p.[ReorderLevel], p.[Location] " &
            "FROM [Parts] AS p LEFT JOIN [Categories] AS c ON c.[CategoryID] = p.[CategoryID] WHERE p.[PartID] = ?", id)
        If dt.Rows.Count = 0 Then Return
        Dim r As DataRow = dt.Rows(0)
        selectedId = id
        txtpartno.Text = Db.AsStr(r("PartNo"))
        txtname.Text = Db.AsStr(r("PartName"))
        cbxcategory.Text = Db.AsStr(r("CategoryName"))
        txtbrand.Text = Db.AsStr(r("Brand"))
        txtvehicles.Text = Db.AsStr(r("Compatible"))
        txtbuy.Text = Db.AsDec(r("BuyPrice")).ToString("0.00")
        txtsell.Text = Db.AsDec(r("SellPrice")).ToString("0.00")
        txtqty.Text = Db.AsInt(r("Quantity")).ToString()
        txtreorder.Text = Db.AsInt(r("ReorderLevel")).ToString()
        txtlocation.Text = Db.AsStr(r("Location"))
        ' stock is changed only through Purchases / Sales / Adjustments
        txtqty.ReadOnly = True
        lblqty.Text = "IN STOCK (READ-ONLY)"
    End Sub

    ''' <summary>Validates the form. Returns False (after telling the user) when something is wrong.</summary>
    Private Function ReadInputs(ByRef buy As Decimal, ByRef sell As Decimal, ByRef qty As Integer, ByRef reorder As Integer) As Boolean
        If txtpartno.Text.Trim().Length = 0 Then
            Db.Warn("Please enter the part number.")
            txtpartno.Focus()
            Return False
        End If
        If txtname.Text.Trim().Length = 0 Then
            Db.Warn("Please enter the part name.")
            txtname.Focus()
            Return False
        End If
        If cbxcategory.Text.Trim().Length = 0 Then
            Db.Warn("Please choose or type a category.")
            cbxcategory.Focus()
            Return False
        End If
        If Not Db.ParseDecimal(txtbuy.Text, buy) OrElse buy < 0 Then
            Db.Warn("Enter a valid buy price.")
            txtbuy.Focus()
            Return False
        End If
        If Not Db.ParseDecimal(txtsell.Text, sell) OrElse sell < 0 Then
            Db.Warn("Enter a valid sell price.")
            txtsell.Focus()
            Return False
        End If
        If Not Integer.TryParse(txtqty.Text.Trim(), qty) OrElse qty < 0 Then
            Db.Warn("Enter a valid stock quantity (0 or more).")
            txtqty.Focus()
            Return False
        End If
        If Not Integer.TryParse(txtreorder.Text.Trim(), reorder) OrElse reorder < 0 Then
            Db.Warn("Enter a valid reorder level (0 or more).")
            txtreorder.Focus()
            Return False
        End If
        Return True
    End Function

    Private Function PartNoTaken(ByVal partNo As String, ByVal exceptId As Integer) As Boolean
        Return Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM [Parts] WHERE [PartNo] = ? AND [PartID] <> ?", partNo, exceptId)) > 0
    End Function

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If selectedId >= 0 Then
            Db.Warn("This part is already saved. Use UPDATE to change it, or CLEAR to add a new part.")
            Return
        End If
        Dim buy As Decimal
        Dim sell As Decimal
        Dim qty As Integer
        Dim reorder As Integer
        If Not ReadInputs(buy, sell, qty, reorder) Then Return

        Try
            Dim partNo As String = txtpartno.Text.Trim()
            If PartNoTaken(partNo, -1) Then
                Db.Warn("A part with the number " & partNo & " already exists.")
                txtpartno.Focus()
                Return
            End If
            If sell < buy AndAlso Not Db.Confirm("The sell price is lower than the buy price. Save anyway?") Then Return

            Dim catId As Integer = Db.GetOrCreateCategory(cbxcategory.Text.Trim())
            Dim name As String = txtname.Text.Trim()
            Dim brand As String = txtbrand.Text.Trim()
            Dim fits As String = txtvehicles.Text.Trim()
            Dim shelf As String = txtlocation.Text.Trim()

            Db.InTransaction(
                Sub(cn As OleDbConnection, tx As OleDbTransaction)
                    Dim id As Integer = Db.TxInsertGetId(cn, tx,
                        "INSERT INTO [Parts] ([PartNo], [PartName], [CategoryID], [Brand], [Compatible], [BuyPrice], [SellPrice], [Quantity], [ReorderLevel], [Location], [CreatedOn]) " &
                        "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)",
                        partNo, name, catId, brand, fits, buy, sell, qty, reorder, shelf, Now)
                    If qty > 0 Then
                        Db.TxExec(cn, tx, "INSERT INTO [StockAdjustments] ([PartID], [QtyChange], [Reason], [AdjustDate]) VALUES (?, ?, ?, ?)",
                                  id, qty, "Opening stock", Now)
                    End If
                End Sub)

            Db.Info("Part saved: " & partNo & " - " & name)
            LoadCategories()
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If selectedId < 0 Then
            Db.Warn("Click a part in the list first, then change its details and press UPDATE.")
            Return
        End If
        Dim buy As Decimal
        Dim sell As Decimal
        Dim qty As Integer
        Dim reorder As Integer
        If Not ReadInputs(buy, sell, qty, reorder) Then Return

        Try
            Dim partNo As String = txtpartno.Text.Trim()
            If PartNoTaken(partNo, selectedId) Then
                Db.Warn("Another part already uses the number " & partNo & ".")
                txtpartno.Focus()
                Return
            End If
            If sell < buy AndAlso Not Db.Confirm("The sell price is lower than the buy price. Save anyway?") Then Return

            Dim catId As Integer = Db.GetOrCreateCategory(cbxcategory.Text.Trim())
            Db.Exec("UPDATE [Parts] SET [PartNo] = ?, [PartName] = ?, [CategoryID] = ?, [Brand] = ?, [Compatible] = ?, " &
                    "[BuyPrice] = ?, [SellPrice] = ?, [ReorderLevel] = ?, [Location] = ? WHERE [PartID] = ?",
                    partNo, txtname.Text.Trim(), catId, txtbrand.Text.Trim(), txtvehicles.Text.Trim(),
                    buy, sell, reorder, txtlocation.Text.Trim(), selectedId)

            Db.Info("Part updated.")
            LoadCategories()
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If selectedId < 0 Then
            Db.Warn("Click a part in the list first, then press DELETE.")
            Return
        End If
        Try
            Dim used As Integer = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM [Purchases] WHERE [PartID] = ?", selectedId)) +
                                  Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM [SaleItems] WHERE [PartID] = ?", selectedId))
            If used > 0 Then
                Db.Warn("This part has purchase or sales history and cannot be deleted." & vbCrLf &
                        "Set its stock to zero with an adjustment instead.")
                Return
            End If
            If Not Db.Confirm("Delete " & txtpartno.Text.Trim() & " - " & txtname.Text.Trim() & "?") Then Return

            Dim id As Integer = selectedId
            Db.InTransaction(
                Sub(cn As OleDbConnection, tx As OleDbTransaction)
                    Db.TxExec(cn, tx, "DELETE FROM [StockAdjustments] WHERE [PartID] = ?", id)
                    Db.TxExec(cn, tx, "DELETE FROM [Parts] WHERE [PartID] = ?", id)
                End Sub)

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
        txtpartno.Clear()
        txtname.Clear()
        cbxcategory.Text = ""
        txtbrand.Clear()
        txtvehicles.Clear()
        txtbuy.Clear()
        txtsell.Clear()
        txtqty.ReadOnly = False
        txtqty.Text = "0"
        lblqty.Text = "OPENING STOCK"
        txtreorder.Text = "5"
        txtlocation.Clear()
        txtpartno.Focus()
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub
End Class
