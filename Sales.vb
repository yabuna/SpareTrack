Imports System.Data.OleDb
Imports System.Drawing.Printing


Public Class Sales
    Private cart As DataTable
    Private receiptHead As DataRow
    Private receiptLines As DataTable
    Private receiptIndex As Integer

    Private Sub Sales_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.Apply(Me)
        lbltotalvalue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lbltotalvalue.ForeColor = Theme.PrimaryDark
        lblinfo.Font = New Font("Segoe UI", 9.0F)

        Try
            BuildCart()
            Db.FillCustomerCombo(cbxcustomer)
            SelectWalkIn()
            cbxmethod.SelectedIndex = 0
            Db.FillPartCombo(cbxpart, True)
            txtprice.Clear()
            LoadRecent()
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    ' ---- cart ---------------------------------------------------------------------------

    Private Sub BuildCart()
        cart = New DataTable()
        cart.Columns.Add("PartID", GetType(Integer))
        cart.Columns.Add("Part No", GetType(String))
        cart.Columns.Add("Part", GetType(String))
        cart.Columns.Add("Qty", GetType(Integer))
        cart.Columns.Add("Unit Price", GetType(Decimal))
        cart.Columns.Add("Line Total", GetType(Decimal))

        DataGridView1.DataSource = Nothing
        DataGridView1.Columns.Clear()
        DataGridView1.AutoGenerateColumns = True
        DataGridView1.DataSource = cart
        DataGridView1.ReadOnly = True
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.MultiSelect = False
        Db.HideColumn(DataGridView1, "PartID")
        DataGridView1.Columns("Unit Price").DefaultCellStyle.Format = "N2"
        DataGridView1.Columns("Line Total").DefaultCellStyle.Format = "N2"
        ShowTotal()
    End Sub

    Private Function CartTotal() As Decimal
        Dim t As Decimal = 0D
        For Each r As DataRow In cart.Rows
            t += Convert.ToDecimal(r("Line Total"))
        Next
        Return t
    End Function

    Private Sub ShowTotal()
        lbltotalvalue.Text = "TOTAL: " & Db.Money(CartTotal())
    End Sub

    Private Function QtyInCart(ByVal partId As Integer) As Integer
        Dim n As Integer = 0
        For Each r As DataRow In cart.Rows
            If Convert.ToInt32(r("PartID")) = partId Then n += Convert.ToInt32(r("Qty"))
        Next
        Return n
    End Function

    Private Sub SelectWalkIn()
        Dim id As Object = Db.Scalar("SELECT [CustomerID] FROM [Customers] WHERE [CustomerName] = ?", Db.WalkIn)
        If id IsNot Nothing AndAlso Not IsDBNull(id) Then
            Db.SelectById(cbxcustomer, Convert.ToInt32(id))
        Else
            cbxcustomer.SelectedIndex = -1
        End If
    End Sub


    Private Sub cbxpart_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxpart.SelectedIndexChanged
        Dim pid As Integer = Db.SelectedId(cbxpart)
        If pid < 0 Then
            lblinfo.Text = "Select a part to see stock and price."
            Return
        End If
        Try
            Dim dt As DataTable = Db.Table("SELECT [Quantity], [SellPrice] FROM [Parts] WHERE [PartID] = ?", pid)
            If dt.Rows.Count = 0 Then Return
            Dim free As Integer = Db.AsInt(dt.Rows(0)("Quantity")) - QtyInCart(pid)
            lblinfo.Text = "Available: " & free & "   |   List price: " & Db.Money(Db.AsDec(dt.Rows(0)("SellPrice")))
            txtprice.Text = Db.AsDec(dt.Rows(0)("SellPrice")).ToString("0.00")
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        Dim pid As Integer = Db.SelectedId(cbxpart)
        If pid < 0 Then
            Db.Warn("Please select a part.")
            Return
        End If
        Dim price As Decimal
        If Not Db.ParseDecimal(txtprice.Text, price) OrElse price < 0 Then
            Db.Warn("Enter a valid unit price.")
            txtprice.Focus()
            Return
        End If
        Dim qty As Integer
        If Not Integer.TryParse(txtqty.Text.Trim(), qty) OrElse qty <= 0 Then
            Db.Warn("Enter a valid quantity (1 or more).")
            txtqty.Focus()
            Return
        End If

        Try
            Dim dt As DataTable = Db.Table("SELECT [PartNo], [PartName], [BuyPrice], [Quantity] FROM [Parts] WHERE [PartID] = ?", pid)
            If dt.Rows.Count = 0 Then Return
            Dim p As DataRow = dt.Rows(0)

            Dim available As Integer = Db.AsInt(p("Quantity")) - QtyInCart(pid)
            If qty > available Then
                Db.Warn("Only " & available & " of " & Db.AsStr(p("PartNo")) & " available.")
                txtqty.Focus()
                Return
            End If
            If price < Db.AsDec(p("BuyPrice")) AndAlso Not Db.Confirm("This price is below the buy price (" & Db.Money(Db.AsDec(p("BuyPrice"))) & "). Add anyway?") Then Return


            Dim merged As Boolean = False
            For Each r As DataRow In cart.Rows
                If Convert.ToInt32(r("PartID")) = pid AndAlso Convert.ToDecimal(r("Unit Price")) = price Then
                    r("Qty") = Convert.ToInt32(r("Qty")) + qty
                    r("Line Total") = Convert.ToInt32(r("Qty")) * price
                    merged = True
                    Exit For
                End If
            Next
            If Not merged Then
                cart.Rows.Add(pid, Db.AsStr(p("PartNo")), Db.AsStr(p("PartName")), qty, price, price * qty)
            End If

            ShowTotal()
            cbxpart.SelectedIndex = -1
            txtprice.Clear()
            txtqty.Clear()
            lblinfo.Text = "Select a part to see stock and price."
            cbxpart.Focus()
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub btnremove_Click(sender As Object, e As EventArgs) Handles btnremove.Click
        If DataGridView1.CurrentRow Is Nothing Then
            Db.Warn("Select a line in the cart to remove.")
            Return
        End If
        Dim drv As DataRowView = TryCast(DataGridView1.CurrentRow.DataBoundItem, DataRowView)
        If drv Is Nothing Then Return
        cart.Rows.Remove(drv.Row)
        ShowTotal()
    End Sub

    ' ---- complete the sale ---------------------------------------------------------------

    Private Function NextReceiptNo() As String
        Dim o As Object = Db.Scalar("SELECT MAX([SaleID]) FROM [Sales]")
        Dim n As Integer = If(o Is Nothing OrElse IsDBNull(o), 0, Convert.ToInt32(o))
        Dim no As String
        Do
            n += 1
            no = "INV-" & n.ToString("D5")
        Loop While Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM [Sales] WHERE [ReceiptNo] = ?", no)) > 0
        Return no
    End Function

    Private Sub btncomplete_Click(sender As Object, e As EventArgs) Handles btncomplete.Click
        If cart.Rows.Count = 0 Then
            Db.Warn("The cart is empty. Add at least one part.")
            Return
        End If
        Dim cid As Integer = Db.SelectedId(cbxcustomer)
        If cid < 0 Then
            Db.Warn("Please select a customer (use Walk-in Customer for over-the-counter sales).")
            Return
        End If
        If cbxmethod.SelectedIndex < 0 Then
            Db.Warn("Please select a payment method.")
            cbxmethod.Focus()
            Return
        End If

        Try
            Dim receiptNo As String = NextReceiptNo()
            Dim method As String = cbxmethod.Text
            Dim total As Decimal = CartTotal()
            Dim lines As DataTable = cart.Copy()

            Db.InTransaction(
                Sub(cn As OleDbConnection, tx As OleDbTransaction)
                    Dim saleId As Integer = Db.TxInsertGetId(cn, tx,
                        "INSERT INTO [Sales] ([ReceiptNo], [CustomerID], [PayMethod], [Total], [SaleDate]) VALUES (?, ?, ?, ?, ?)",
                        receiptNo, cid, method, total, Now)

                    For Each r As DataRow In lines.Rows
                        Dim pid As Integer = Convert.ToInt32(r("PartID"))
                        Dim qty As Integer = Convert.ToInt32(r("Qty"))
                        Dim price As Decimal = Convert.ToDecimal(r("Unit Price"))

                        ' re-check stock inside the transaction (earlier lines of this sale are already deducted)
                        Dim have As Integer = Db.AsInt(Db.TxScalar(cn, tx, "SELECT [Quantity] FROM [Parts] WHERE [PartID] = ?", pid))
                        If have < qty Then
                            Throw New InvalidOperationException("Not enough stock for " & Convert.ToString(r("Part No")) & ": " & have & " left, " & qty & " needed.")
                        End If
                        Dim cost As Decimal = Db.AsDec(Db.TxScalar(cn, tx, "SELECT [BuyPrice] FROM [Parts] WHERE [PartID] = ?", pid))

                        Db.TxExec(cn, tx,
                            "INSERT INTO [SaleItems] ([SaleID], [PartID], [Quantity], [UnitPrice], [UnitCost], [LineTotal]) VALUES (?, ?, ?, ?, ?, ?)",
                            saleId, pid, qty, price, cost, price * qty)
                        Db.TxExec(cn, tx, "UPDATE [Parts] SET [Quantity] = [Quantity] - ? WHERE [PartID] = ?", qty, pid)
                    Next
                End Sub)

            Db.Info("Sale completed." & vbCrLf & "Receipt No: " & receiptNo & vbCrLf & "Total: " & Db.Money(total))
            ResetCart()
            LoadRecent()
            If Db.Confirm("Print the receipt now?") Then PreviewReceipt(receiptNo)
        Catch ex As InvalidOperationException
            Db.Warn(ex.Message)
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub ResetCart()
        cart.Rows.Clear()
        ShowTotal()
        SelectWalkIn()
        cbxmethod.SelectedIndex = 0
        Db.FillPartCombo(cbxpart, True)
        txtprice.Clear()
        txtqty.Clear()
        lblinfo.Text = "Select a part to see stock and price."
    End Sub

    Private Sub btnclear_Click(sender As Object, e As EventArgs) Handles btnclear.Click
        If cart.Rows.Count > 0 AndAlso Not Db.Confirm("Clear everything in the cart?") Then Return
        ResetCart()
    End Sub

    Private Sub LoadRecent()
        Db.BindGrid(DataGridView2,
            "SELECT TOP 200 s.[ReceiptNo] AS [Receipt No], c.[CustomerName] AS [Customer], s.[PayMethod] AS [Payment], " &
            "Format(s.[Total],'#,##0.00') AS [Total (KES)], Format(s.[SaleDate],'dd/mm/yyyy hh:nn') AS [Date] " &
            "FROM [Sales] AS s INNER JOIN [Customers] AS c ON c.[CustomerID] = s.[CustomerID] " &
            "ORDER BY s.[SaleID] DESC")
    End Sub

    ' ---- receipt printing ----------------------------------------------------------------

    Private Sub btnprint_Click(sender As Object, e As EventArgs) Handles btnprint.Click
        If DataGridView2.CurrentRow Is Nothing Then
            Db.Warn("Select a sale in the Recent Sales list to print its receipt.")
            Return
        End If
        PreviewReceipt(Convert.ToString(DataGridView2.CurrentRow.Cells("Receipt No").Value))
    End Sub

    Private Sub PreviewReceipt(ByVal receiptNo As String)
        Try
            Dim head As DataTable = Db.Table(
                "SELECT s.[SaleID], s.[ReceiptNo], c.[CustomerName], s.[PayMethod], s.[Total], s.[SaleDate] " &
                "FROM [Sales] AS s INNER JOIN [Customers] AS c ON c.[CustomerID] = s.[CustomerID] WHERE s.[ReceiptNo] = ?", receiptNo)
            If head.Rows.Count = 0 Then Return
            receiptHead = head.Rows(0)
            receiptLines = Db.Table(
                "SELECT p.[PartNo], p.[PartName], si.[Quantity], si.[UnitPrice], si.[LineTotal] " &
                "FROM [SaleItems] AS si INNER JOIN [Parts] AS p ON p.[PartID] = si.[PartID] " &
                "WHERE si.[SaleID] = ? ORDER BY si.[SaleItemID]", Convert.ToInt32(receiptHead("SaleID")))
            receiptIndex = 0

            Using doc As New PrintDocument(), dlg As New PrintPreviewDialog()
                AddHandler doc.BeginPrint, AddressOf ResetReceipt
                AddHandler doc.PrintPage, AddressOf PrintReceipt
                dlg.Document = doc
                dlg.Width = 900
                dlg.Height = 700
                dlg.StartPosition = FormStartPosition.CenterParent
                dlg.ShowDialog(Me)
            End Using
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub ResetReceipt(sender As Object, e As PrintEventArgs)
        receiptIndex = 0
    End Sub

    Private Sub PrintReceipt(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim x As Single = e.MarginBounds.Left
        Dim y As Single = e.MarginBounds.Top
        Dim w As Single = e.MarginBounds.Width

        Using big As New Font("Segoe UI", 20.0F, FontStyle.Bold),
              mid As New Font("Segoe UI Semibold", 11.0F),
              norm As New Font("Segoe UI", 11.0F),
              brand As New SolidBrush(Theme.Primary),
              ink As New SolidBrush(Color.Black),
              pen As New Pen(Theme.Primary, 2.0F),
              leftFmt As New StringFormat(),
              rightFmt As New StringFormat()

            leftFmt.Trimming = StringTrimming.EllipsisCharacter
            leftFmt.FormatFlags = StringFormatFlags.NoWrap
            rightFmt.Alignment = StringAlignment.Far

            g.DrawString(Db.ShopName, big, brand, x, y)
            y += 42
            g.DrawString("SALES RECEIPT", mid, ink, x, y)
            y += 30
            g.DrawLine(pen, x, y, x + w, y)
            y += 16

            Dim sold As DateTime = Convert.ToDateTime(receiptHead("SaleDate"))
            Dim info As String(,) = {
                {"Receipt No:", Convert.ToString(receiptHead("ReceiptNo"))},
                {"Date:", sold.ToString("dd/MM/yyyy HH:mm")},
                {"Customer:", Convert.ToString(receiptHead("CustomerName"))},
                {"Payment method:", Convert.ToString(receiptHead("PayMethod"))}
            }
            For i As Integer = 0 To info.GetLength(0) - 1
                g.DrawString(info(i, 0), mid, ink, x, y)
                g.DrawString(info(i, 1), norm, ink, x + 170, y)
                y += 26
            Next

            y += 8
            g.DrawLine(pen, x, y, x + w, y)
            y += 8

            ' column positions
            Dim cQty As Single = x + w - 300
            Dim cPrice As Single = x + w - 220
            Dim cTotal As Single = x + w - 110
            g.DrawString("Part", mid, ink, New RectangleF(x, y, cQty - x - 10, 24), leftFmt)
            g.DrawString("Qty", mid, ink, New RectangleF(cQty, y, 70, 24), rightFmt)
            g.DrawString("Price", mid, ink, New RectangleF(cPrice, y, 100, 24), rightFmt)
            g.DrawString("Total", mid, ink, New RectangleF(cTotal, y, 110, 24), rightFmt)
            y += 28

            Do While receiptIndex < receiptLines.Rows.Count
                If y > e.MarginBounds.Bottom - 130 Then
                    e.HasMorePages = True
                    Return
                End If
                Dim r As DataRow = receiptLines.Rows(receiptIndex)
                Dim label As String = Convert.ToString(r("PartNo")) & " - " & Convert.ToString(r("PartName"))
                g.DrawString(label, norm, ink, New RectangleF(x, y, cQty - x - 10, 24), leftFmt)
                g.DrawString(Convert.ToInt32(r("Quantity")).ToString(), norm, ink, New RectangleF(cQty, y, 70, 24), rightFmt)
                g.DrawString(Convert.ToDecimal(r("UnitPrice")).ToString("N2"), norm, ink, New RectangleF(cPrice, y, 100, 24), rightFmt)
                g.DrawString(Convert.ToDecimal(r("LineTotal")).ToString("N2"), norm, ink, New RectangleF(cTotal, y, 110, 24), rightFmt)
                y += 26
                receiptIndex += 1
            Loop

            y += 6
            g.DrawLine(pen, x, y, x + w, y)
            y += 12
            g.DrawString("TOTAL", mid, ink, New RectangleF(x, y, 200, 24), leftFmt)
            g.DrawString("KES " & Convert.ToDecimal(receiptHead("Total")).ToString("N2"), mid, ink, New RectangleF(x + w - 260, y, 260, 24), rightFmt)
            y += 40
            g.DrawString("Thank you for shopping with us.", norm, ink, x, y)
        End Using

        e.HasMorePages = False
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub
End Class
