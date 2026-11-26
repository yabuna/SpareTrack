Imports System.IO

Public Class Reports

    Public InitialReport As Integer = 0

    Private current As DataTable

    Private Sub Reports_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpfrom.Format = DateTimePickerFormat.Short
        dtpto.Format = DateTimePickerFormat.Short

        Theme.Apply(Me)
        lblsummary.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        lblsummary.ForeColor = Theme.PrimaryDark

        dtpfrom.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
        dtpto.Value = Date.Today
        cbxreport.SelectedIndex = Math.Max(0, Math.Min(InitialReport, cbxreport.Items.Count - 1))

    End Sub

    Private Sub cbxreport_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxreport.SelectedIndexChanged
        Dim needsDates As Boolean = cbxreport.SelectedIndex >= 2
        dtpfrom.Enabled = needsDates
        dtpto.Enabled = needsDates
        RunReport()
    End Sub

    Private Sub btnrun_Click(sender As Object, e As EventArgs) Handles btnrun.Click
        RunReport()
    End Sub

    Private Sub RunReport()
        If cbxreport.SelectedIndex < 0 Then Return
        Dim d1 As Date = dtpfrom.Value.Date
        Dim d2 As Date = dtpto.Value.Date.AddDays(1)
        If dtpto.Value.Date < d1 AndAlso cbxreport.SelectedIndex >= 2 Then
            Db.Warn("The 'To' date cannot be before the 'From' date.")
            Return
        End If

        Try
            Select Case cbxreport.SelectedIndex
                Case 0 : LowStock()
                Case 1 : Valuation()
                Case 2 : SalesByDate(d1, d2)
                Case 3 : TopSellers(d1, d2)
                Case 4 : Movements(d1, d2)
            End Select
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub ShowResult(ByVal dt As DataTable, ByVal summary As String, ByVal ParamArray moneyCols() As String)
        current = dt
        Db.BindTable(DataGridView1, dt)
        For Each n As String In moneyCols
            If DataGridView1.Columns.Contains(n) Then
                DataGridView1.Columns(n).DefaultCellStyle.Format = "N2"
                DataGridView1.Columns(n).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
        Next
        lblsummary.Text = summary
    End Sub



    Private Sub LowStock()
        Dim dt As DataTable = Db.Table(
            "SELECT p.[PartNo] AS [Part No], p.[PartName] AS [Part Name], c.[CategoryName] AS [Category], p.[Brand], " &
            "p.[Quantity] AS [In Stock], p.[ReorderLevel] AS [Reorder At], p.[Location] AS [Shelf] " &
            "FROM [Parts] AS p LEFT JOIN [Categories] AS c ON c.[CategoryID] = p.[CategoryID] " &
            "WHERE p.[Quantity] <= p.[ReorderLevel] ORDER BY p.[Quantity], p.[PartNo]")
        Dim outCount As Integer = 0
        For Each r As DataRow In dt.Rows
            If Convert.ToInt32(r("In Stock")) = 0 Then outCount += 1
        Next
        ShowResult(dt, dt.Rows.Count & " part(s) at or below reorder level, " & outCount & " out of stock")
    End Sub

    Private Sub Valuation()
        Dim dt As DataTable = Db.Table(
            "SELECT p.[PartNo] AS [Part No], p.[PartName] AS [Part Name], c.[CategoryName] AS [Category], p.[Quantity] AS [In Stock], " &
            "p.[BuyPrice] AS [Buy Price], p.[SellPrice] AS [Sell Price], p.[BuyPrice] * p.[Quantity] AS [Cost Value], " &
            "p.[SellPrice] * p.[Quantity] AS [Retail Value] " &
            "FROM [Parts] AS p LEFT JOIN [Categories] AS c ON c.[CategoryID] = p.[CategoryID] ORDER BY p.[PartNo]")
        Dim cost As Decimal = 0D
        Dim retail As Decimal = 0D
        For Each r As DataRow In dt.Rows
            cost += Db.AsDec(r("Cost Value"))
            retail += Db.AsDec(r("Retail Value"))
        Next
        ShowResult(dt, "Stock at cost: " & Db.Money(cost) & "   |   At selling price: " & Db.Money(retail) & "   |   Potential margin: " & Db.Money(retail - cost),
             "Buy Price", "Sell Price", "Cost Value", "Retail Value")
    End Sub

    Private Sub SalesByDate(ByVal d1 As Date, ByVal d2 As Date)
        Dim dt As DataTable = Db.Table(
            "SELECT s.[ReceiptNo] AS [Receipt No], s.[SaleDate] AS [Date], c.[CustomerName] AS [Customer], s.[PayMethod] AS [Payment], s.[Total] AS [Total (KES)] " &
            "FROM [Sales] AS s INNER JOIN [Customers] AS c ON c.[CustomerID] = s.[CustomerID] " &
            "WHERE s.[SaleDate] >= ? AND s.[SaleDate] < ? ORDER BY s.[SaleID] DESC", d1, d2)
        Dim total As Decimal = 0D
        For Each r As DataRow In dt.Rows
            total += Db.AsDec(r("Total (KES)"))
        Next
        Dim profit As Object = Db.Scalar(
            "SELECT SUM(si.[LineTotal] - si.[Quantity] * si.[UnitCost]) FROM [SaleItems] AS si " &
            "INNER JOIN [Sales] AS s ON s.[SaleID] = si.[SaleID] WHERE s.[SaleDate] >= ? AND s.[SaleDate] < ?", d1, d2)
        ShowResult(dt, dt.Rows.Count & " sale(s)   |   Sales: " & Db.Money(total) & "   |   Gross profit: " & Db.Money(Db.AsDec(profit)),
             "Total (KES)")
        If DataGridView1.Columns.Contains("Date") Then DataGridView1.Columns("Date").DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
    End Sub

    Private Sub TopSellers(ByVal d1 As Date, ByVal d2 As Date)
        Dim dt As DataTable = Db.Table(
            "SELECT p.[PartNo] AS [Part No], p.[PartName] AS [Part Name], SUM(si.[Quantity]) AS [Units Sold], SUM(si.[LineTotal]) AS [Revenue] " &
            "FROM ([SaleItems] AS si INNER JOIN [Sales] AS s ON s.[SaleID] = si.[SaleID]) " &
            "INNER JOIN [Parts] AS p ON p.[PartID] = si.[PartID] " &
            "WHERE s.[SaleDate] >= ? AND s.[SaleDate] < ? " &
            "GROUP BY p.[PartNo], p.[PartName] ORDER BY SUM(si.[Quantity]) DESC", d1, d2)
        Dim revenue As Decimal = 0D
        For Each r As DataRow In dt.Rows
            revenue += Db.AsDec(r("Revenue"))
        Next
        ShowResult(dt, dt.Rows.Count & " part(s) sold   |   Revenue: " & Db.Money(revenue), "Revenue")
    End Sub

    Private Sub Movements(ByVal d1 As Date, ByVal d2 As Date)
        Dim res As New DataTable()
        res.Columns.Add("Date", GetType(DateTime))
        res.Columns.Add("Part No", GetType(String))
        res.Columns.Add("Part Name", GetType(String))
        res.Columns.Add("Type", GetType(String))
        res.Columns.Add("Change", GetType(Integer))
        res.Columns.Add("Reference", GetType(String))

        For Each r As DataRow In Db.Table(
            "SELECT pu.[PurchaseDate] AS [MoveDate], p.[PartNo], p.[PartName], pu.[Quantity] AS [Qty], pu.[InvoiceNo] AS [Ref] " &
            "FROM [Purchases] AS pu INNER JOIN [Parts] AS p ON p.[PartID] = pu.[PartID] " &
            "WHERE pu.[PurchaseDate] >= ? AND pu.[PurchaseDate] < ?", d1, d2).Rows
            res.Rows.Add(Convert.ToDateTime(r("MoveDate")), r("PartNo"), r("PartName"), "Purchase", Convert.ToInt32(r("Qty")), r("Ref"))
        Next

        For Each r As DataRow In Db.Table(
            "SELECT s.[SaleDate] AS [MoveDate], p.[PartNo], p.[PartName], si.[Quantity] AS [Qty], s.[ReceiptNo] AS [Ref] " &
            "FROM ([SaleItems] AS si INNER JOIN [Sales] AS s ON s.[SaleID] = si.[SaleID]) " &
            "INNER JOIN [Parts] AS p ON p.[PartID] = si.[PartID] " &
            "WHERE s.[SaleDate] >= ? AND s.[SaleDate] < ?", d1, d2).Rows
            res.Rows.Add(Convert.ToDateTime(r("MoveDate")), r("PartNo"), r("PartName"), "Sale", -Convert.ToInt32(r("Qty")), r("Ref"))
        Next

        For Each r As DataRow In Db.Table(
            "SELECT a.[AdjustDate] AS [MoveDate], p.[PartNo], p.[PartName], a.[QtyChange] AS [Qty], a.[Reason] AS [Ref] " &
            "FROM [StockAdjustments] AS a INNER JOIN [Parts] AS p ON p.[PartID] = a.[PartID] " &
            "WHERE a.[AdjustDate] >= ? AND a.[AdjustDate] < ?", d1, d2).Rows
            res.Rows.Add(Convert.ToDateTime(r("MoveDate")), r("PartNo"), r("PartName"), "Adjustment", Convert.ToInt32(r("Qty")), r("Ref"))
        Next

        Dim view As New DataView(res)
        view.Sort = "[Date] DESC"
        Dim sorted As DataTable = view.ToTable()
        ShowResult(sorted, sorted.Rows.Count & " movement(s)")
        If DataGridView1.Columns.Contains("Date") Then DataGridView1.Columns("Date").DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
    End Sub



    Private Function Csv(ByVal o As Object) As String
        If o Is Nothing OrElse IsDBNull(o) Then Return ""
        Dim s As String
        If TypeOf o Is DateTime Then
            s = CType(o, DateTime).ToString("yyyy-MM-dd HH:mm")
        Else
            s = Convert.ToString(o, System.Globalization.CultureInfo.InvariantCulture)
        End If
        If s.IndexOfAny(New Char() {","c, """"c, ControlChars.Cr, ControlChars.Lf}) >= 0 Then
            s = """" & s.Replace("""", """""") & """"
        End If
        Return s
    End Function

    Private Sub btnexport_Click(sender As Object, e As EventArgs) Handles btnexport.Click
        If current Is Nothing OrElse current.Rows.Count = 0 Then
            Db.Warn("Run a report that has results first.")
            Return
        End If
        Try
            Using dlg As New SaveFileDialog()
                dlg.Filter = "CSV file (*.csv)|*.csv"
                dlg.FileName = "SpareTrack-" & cbxreport.Text.Replace(" ", "-").Replace("(", "").Replace(")", "") & "-" & Date.Today.ToString("yyyyMMdd") & ".csv"
                If dlg.ShowDialog(Me) <> DialogResult.OK Then Return

                Dim sb As New System.Text.StringBuilder()
                Dim names As New List(Of String)
                For Each c As DataColumn In current.Columns
                    names.Add(Csv(c.ColumnName))
                Next
                sb.AppendLine(String.Join(",", names))
                For Each r As DataRow In current.Rows
                    Dim cells As New List(Of String)
                    For Each c As DataColumn In current.Columns
                        cells.Add(Csv(r(c)))
                    Next
                    sb.AppendLine(String.Join(",", cells))
                Next
                File.WriteAllText(dlg.FileName, sb.ToString(), New System.Text.UTF8Encoding(True))
                Db.Info("Report saved to:" & vbCrLf & dlg.FileName)
            End Using
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub
End Class
