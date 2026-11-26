Imports System.Data.OleDb


Public Class Purchases

    Private Sub Purchases_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpdate.Format = DateTimePickerFormat.Short

        Theme.Apply(Me)
        lbltotalvalue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lbltotalvalue.ForeColor = Theme.PrimaryDark
        lblinfo.Font = New Font("Segoe UI", 9.0F)

        Try
            Db.FillSupplierCombo(cbxsupplier)
            Db.FillPartCombo(cbxpart)
            txtcost.Clear()
            LoadGrid()
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub LoadGrid()
        Db.BindGrid(DataGridView1,
            "SELECT Format(pu.[PurchaseDate],'dd/mm/yyyy') AS [Date], s.[SupplierName] AS [Supplier], p.[PartNo] AS [Part No], " &
            "p.[PartName] AS [Part], pu.[Quantity] AS [Qty], Format(pu.[UnitCost],'#,##0.00') AS [Unit Cost], " &
            "Format(pu.[Total],'#,##0.00') AS [Total (KES)], pu.[InvoiceNo] AS [Invoice] " &
            "FROM ([Purchases] AS pu INNER JOIN [Suppliers] AS s ON s.[SupplierID] = pu.[SupplierID]) " &
            "INNER JOIN [Parts] AS p ON p.[PartID] = pu.[PartID] " &
            "ORDER BY pu.[PurchaseID] DESC")
    End Sub

    ' show the stock level and pre-fill the unit cost when a part is chosen
    Private Sub cbxpart_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxpart.SelectedIndexChanged
        Dim pid As Integer = Db.SelectedId(cbxpart)
        If pid < 0 Then
            lblinfo.Text = "Select a part to see its stock level."
            Return
        End If
        Try
            Dim dt As DataTable = Db.Table("SELECT [Quantity], [BuyPrice] FROM [Parts] WHERE [PartID] = ?", pid)
            If dt.Rows.Count = 0 Then Return
            lblinfo.Text = "In stock: " & Db.AsInt(dt.Rows(0)("Quantity")) & "   |   Current buy price: " & Db.Money(Db.AsDec(dt.Rows(0)("BuyPrice")))
            txtcost.Text = Db.AsDec(dt.Rows(0)("BuyPrice")).ToString("0.00")
        Catch ex As Exception
            ' the info line is a convenience only
        End Try
    End Sub

    ''' <summary>Reads cost and quantity; shows the total. Returns False when the inputs are invalid.</summary>
    Private Function ReadAmounts(ByRef cost As Decimal, ByRef qty As Integer) As Boolean
        If Not Db.ParseDecimal(txtcost.Text, cost) OrElse cost < 0 Then
            Db.Warn("Enter a valid unit cost.")
            txtcost.Focus()
            Return False
        End If
        If Not Integer.TryParse(txtqty.Text.Trim(), qty) OrElse qty <= 0 Then
            Db.Warn("Enter a valid quantity (1 or more).")
            txtqty.Focus()
            Return False
        End If
        lbltotalvalue.Text = "TOTAL: " & Db.Money(cost * qty)
        Return True
    End Function

    Private Sub btntotal_Click(sender As Object, e As EventArgs) Handles btntotal.Click
        Dim cost As Decimal
        Dim qty As Integer
        ReadAmounts(cost, qty)
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Dim sid As Integer = Db.SelectedId(cbxsupplier)
        If sid < 0 Then
            Db.Warn("Please select a supplier. Add the supplier first if they are not in the list.")
            Return
        End If
        Dim pid As Integer = Db.SelectedId(cbxpart)
        If pid < 0 Then
            Db.Warn("Please select a part. Add the part to the catalog first if it is not in the list.")
            Return
        End If
        Dim cost As Decimal
        Dim qty As Integer
        If Not ReadAmounts(cost, qty) Then Return

        Try
            Dim invoice As String = txtinvoice.Text.Trim()
            Dim received As Date = dtpdate.Value.Date
            Dim updateCost As Boolean = chbupdatecost.Checked
            Dim total As Decimal = cost * qty

            Db.InTransaction(
                Sub(cn As OleDbConnection, tx As OleDbTransaction)
                    Db.TxExec(cn, tx,
                        "INSERT INTO [Purchases] ([SupplierID], [PartID], [InvoiceNo], [Quantity], [UnitCost], [Total], [PurchaseDate]) VALUES (?, ?, ?, ?, ?, ?, ?)",
                        sid, pid, invoice, qty, cost, total, received)
                    Db.TxExec(cn, tx, "UPDATE [Parts] SET [Quantity] = [Quantity] + ? WHERE [PartID] = ?", qty, pid)
                    If updateCost Then
                        Db.TxExec(cn, tx, "UPDATE [Parts] SET [BuyPrice] = ? WHERE [PartID] = ?", cost, pid)
                    End If
                End Sub)

            Db.Info("Stock received. Total: " & Db.Money(total))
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
        cbxsupplier.SelectedIndex = -1
        Db.FillPartCombo(cbxpart)
        txtinvoice.Clear()
        txtcost.Clear()
        txtqty.Clear()
        dtpdate.Value = Date.Today
        chbupdatecost.Checked = True
        lblinfo.Text = "Select a part to see its stock level."
        lbltotalvalue.Text = "TOTAL: KES 0.00"
        cbxsupplier.Focus()
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub
End Class
