Imports System.Globalization


Public Class MainForm

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblToday.Text = Date.Today.ToString("dddd, dd MMMM yyyy", CultureInfo.CurrentCulture)

        RefreshStats()
    End Sub



    Private Sub btnParts_Click(sender As Object, e As EventArgs) Handles btnParts.Click
        OpenModule(New Parts())
    End Sub

    Private Sub btnSales_Click(sender As Object, e As EventArgs) Handles btnSales.Click
        OpenModule(New Sales())
    End Sub

    Private Sub btnPurchases_Click(sender As Object, e As EventArgs) Handles btnPurchases.Click
        OpenModule(New Purchases())
    End Sub

    Private Sub btnSuppliers_Click(sender As Object, e As EventArgs) Handles btnSuppliers.Click
        OpenModule(New Suppliers())
    End Sub

    Private Sub btnCustomers_Click(sender As Object, e As EventArgs) Handles btnCustomers.Click
        OpenModule(New Customers())
    End Sub

    Private Sub btnAdjust_Click(sender As Object, e As EventArgs) Handles btnAdjust.Click
        OpenModule(New Adjustments())
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        Dim f As New Reports()
        f.InitialReport = 1
        OpenModule(f)
    End Sub

    Private Sub btnLowStock_Click(sender As Object, e As EventArgs) Handles btnLowStock.Click
        Dim f As New Reports()
        f.InitialReport = 0
        OpenModule(f)
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub


    Private Sub Tile_MouseEnter(sender As Object, e As EventArgs) Handles btnParts.MouseEnter, btnSales.MouseEnter,
            btnPurchases.MouseEnter, btnSuppliers.MouseEnter, btnCustomers.MouseEnter, btnAdjust.MouseEnter,
            btnReports.MouseEnter, btnLowStock.MouseEnter
        DirectCast(sender, Button).BackColor = Theme.PrimaryDark
    End Sub

    Private Sub Tile_MouseLeave(sender As Object, e As EventArgs) Handles btnParts.MouseLeave, btnSales.MouseLeave,
            btnPurchases.MouseLeave, btnSuppliers.MouseLeave, btnCustomers.MouseLeave, btnAdjust.MouseLeave,
            btnReports.MouseLeave, btnLowStock.MouseLeave
        DirectCast(sender, Button).BackColor = Theme.Primary
    End Sub

    Private Sub OpenModule(ByVal f As Form)
        Try
            Using f
                f.ShowDialog(Me)
            End Using
        Catch ex As Exception
            Db.Fail(ex)
        End Try
        RefreshStats()
    End Sub

    Private Sub RefreshStats()
        Try
            lblParts.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM [Parts]"))
            lblLow.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM [Parts] WHERE [Quantity] <= [ReorderLevel]"))

            Dim sales As Object = Db.Scalar("SELECT SUM([Total]) FROM [Sales] WHERE [SaleDate] >= ? AND [SaleDate] < ?",
                                            Date.Today, Date.Today.AddDays(1))
            lblSales.Text = "KES " & Db.AsDec(sales).ToString("N0")

            Dim value As Object = Db.Scalar("SELECT SUM([BuyPrice] * [Quantity]) FROM [Parts]")
            lblValue.Text = "KES " & Db.AsDec(value).ToString("N0")
        Catch ex As Exception

        End Try
    End Sub
End Class
