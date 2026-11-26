Imports System.Data.OleDb
Public Class Adjustments

    Private Sub Adjustments_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpdate.Format = DateTimePickerFormat.Short

        Theme.Apply(Me)
        lblinfo.Font = New Font("Segoe UI", 9.0F)

        Try
            Db.FillPartCombo(cbxpart)
            cbxtype.SelectedIndex = 0
            LoadGrid()
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub LoadGrid()
        Db.BindGrid(DataGridView1,
            "SELECT Format(a.[AdjustDate],'dd/mm/yyyy') AS [Date], p.[PartNo] AS [Part No], p.[PartName] AS [Part], " &
            "a.[QtyChange] AS [Change], a.[Reason] " &
            "FROM [StockAdjustments] AS a INNER JOIN [Parts] AS p ON p.[PartID] = a.[PartID] " &
            "ORDER BY a.[AdjustmentID] DESC")
    End Sub

    Private Sub cbxpart_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxpart.SelectedIndexChanged
        Dim pid As Integer = Db.SelectedId(cbxpart)
        If pid < 0 Then
            lblinfo.Text = "Select a part to see its stock level."
            Return
        End If
        Try
            lblinfo.Text = "Current stock: " & Db.AsInt(Db.Scalar("SELECT [Quantity] FROM [Parts] WHERE [PartID] = ?", pid))
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Dim pid As Integer = Db.SelectedId(cbxpart)
        If pid < 0 Then
            Db.Warn("Please select a part.")
            Return
        End If
        If cbxtype.SelectedIndex < 0 Then
            Db.Warn("Please choose whether to add or remove stock.")
            cbxtype.Focus()
            Return
        End If
        Dim qty As Integer
        If Not Integer.TryParse(txtqty.Text.Trim(), qty) OrElse qty <= 0 Then
            Db.Warn("Enter a valid quantity (1 or more).")
            txtqty.Focus()
            Return
        End If
        If cbxreason.Text.Trim().Length = 0 Then
            Db.Warn("Please choose or type a reason.")
            cbxreason.Focus()
            Return
        End If

        Dim change As Integer = If(cbxtype.SelectedIndex = 0, qty, -qty)
        Try
            Dim reason As String = cbxreason.Text.Trim()
            Dim whenDone As Date = dtpdate.Value.Date

            Db.InTransaction(
                Sub(cn As OleDbConnection, tx As OleDbTransaction)
                    Dim have As Integer = Db.AsInt(Db.TxScalar(cn, tx, "SELECT [Quantity] FROM [Parts] WHERE [PartID] = ?", pid))
                    If have + change < 0 Then
                        Throw New InvalidOperationException("Only " & have & " in stock - you cannot remove " & qty & ".")
                    End If
                    Db.TxExec(cn, tx, "UPDATE [Parts] SET [Quantity] = [Quantity] + ? WHERE [PartID] = ?", change, pid)
                    Db.TxExec(cn, tx, "INSERT INTO [StockAdjustments] ([PartID], [QtyChange], [Reason], [AdjustDate]) VALUES (?, ?, ?, ?)",
                              pid, change, reason, whenDone)
                End Sub)

            Db.Info("Stock adjusted.")
            ClearForm()
            LoadGrid()
        Catch ex As InvalidOperationException
            Db.Warn(ex.Message)
        Catch ex As Exception
            Db.Fail(ex)
        End Try
    End Sub

    Private Sub btnclear_Click(sender As Object, e As EventArgs) Handles btnclear.Click
        ClearForm()
    End Sub

    Private Sub ClearForm()
        Db.FillPartCombo(cbxpart)
        cbxtype.SelectedIndex = 0
        txtqty.Clear()
        cbxreason.SelectedIndex = -1
        cbxreason.Text = ""
        dtpdate.Value = Date.Today
        lblinfo.Text = "Select a part to see its stock level."
        cbxpart.Focus()
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub
End Class
