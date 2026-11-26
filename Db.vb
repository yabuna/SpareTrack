Imports System.Data.OleDb
Imports System.Globalization
Imports System.IO

''' <summary>
''' Database layer for SpareTrack. The Access database (SpareParts.accdb) is created
''' automatically on first run in Documents\SpareTrack, together with all tables.
''' </summary>
Friend Module Db
    Friend Const AppTitle As String = "SpareTrack"
    Friend Const ShopName As String = "SpareTrack Spare Parts"

    Friend ReadOnly DataFolder As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "SpareTrack")
    Friend ReadOnly DbFile As String = Path.Combine(DataFolder, "SpareParts.accdb")
    Friend ReadOnly ConnString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & DbFile & ";Persist Security Info=False;"

    ''' <summary>Work that must succeed or fail as one unit (a sale, a stock-in, an adjustment).</summary>
    Friend Delegate Sub TxWork(ByVal cn As OleDbConnection, ByVal tx As OleDbTransaction)

#Region "Setup"

    ''' <summary>Creates the database file, tables and starter data when they are missing.</summary>
    Friend Sub EnsureDatabase()
        Directory.CreateDirectory(DataFolder)
        ' lets |DataDirectory| in App.config / My.Settings point at the same file
        AppDomain.CurrentDomain.SetData("DataDirectory", DataFolder)

        If Not File.Exists(DbFile) Then CreateDbFile()
        CreateTables()
        SeedData()
    End Sub

    Private Sub CreateDbFile()
        Dim cat As Object = Nothing
        Try
            cat = CreateObject("ADOX.Catalog")
            cat.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & DbFile & ";")
        Finally
            If cat IsNot Nothing Then System.Runtime.InteropServices.Marshal.ReleaseComObject(cat)
        End Try
    End Sub

    Private Sub CreateTables()
        Dim have As HashSet(Of String) = ExistingTables()

        Dim defs(,) As String = {
            {"Categories", "CREATE TABLE [Categories] ([CategoryID] AUTOINCREMENT PRIMARY KEY, [CategoryName] TEXT(80))"},
            {"Suppliers", "CREATE TABLE [Suppliers] ([SupplierID] AUTOINCREMENT PRIMARY KEY, [SupplierName] TEXT(100), [Phone] TEXT(20), [Email] TEXT(100), [Address] TEXT(150), [CreatedOn] DATETIME)"},
            {"Customers", "CREATE TABLE [Customers] ([CustomerID] AUTOINCREMENT PRIMARY KEY, [CustomerName] TEXT(100), [Phone] TEXT(20), [Address] TEXT(150), [CreatedOn] DATETIME)"},
            {"Parts", "CREATE TABLE [Parts] ([PartID] AUTOINCREMENT PRIMARY KEY, [PartNo] TEXT(40), [PartName] TEXT(120), [CategoryID] LONG, [Brand] TEXT(60), [Compatible] TEXT(200), [BuyPrice] CURRENCY, [SellPrice] CURRENCY, [Quantity] LONG, [ReorderLevel] LONG, [Location] TEXT(40), [CreatedOn] DATETIME)"},
            {"Purchases", "CREATE TABLE [Purchases] ([PurchaseID] AUTOINCREMENT PRIMARY KEY, [SupplierID] LONG, [PartID] LONG, [InvoiceNo] TEXT(40), [Quantity] LONG, [UnitCost] CURRENCY, [Total] CURRENCY, [PurchaseDate] DATETIME)"},
            {"Sales", "CREATE TABLE [Sales] ([SaleID] AUTOINCREMENT PRIMARY KEY, [ReceiptNo] TEXT(30), [CustomerID] LONG, [PayMethod] TEXT(30), [Total] CURRENCY, [SaleDate] DATETIME)"},
            {"SaleItems", "CREATE TABLE [SaleItems] ([SaleItemID] AUTOINCREMENT PRIMARY KEY, [SaleID] LONG, [PartID] LONG, [Quantity] LONG, [UnitPrice] CURRENCY, [UnitCost] CURRENCY, [LineTotal] CURRENCY)"},
            {"StockAdjustments", "CREATE TABLE [StockAdjustments] ([AdjustmentID] AUTOINCREMENT PRIMARY KEY, [PartID] LONG, [QtyChange] LONG, [Reason] TEXT(100), [AdjustDate] DATETIME)"}
        }

        For i As Integer = 0 To defs.GetLength(0) - 1
            If Not have.Contains(defs(i, 0)) Then Exec(defs(i, 1))
        Next

        ' older databases may be missing these columns
        EnsureColumn("Suppliers", "CreatedOn", "DATETIME")
        EnsureColumn("Customers", "CreatedOn", "DATETIME")
        EnsureColumn("SaleItems", "UnitCost", "CURRENCY")

        ' relationships (best effort - ignored if they already exist)
        Dim links(,) As String = {
            {"Parts", "CategoryID", "Categories"},
            {"Purchases", "SupplierID", "Suppliers"},
            {"Purchases", "PartID", "Parts"},
            {"Sales", "CustomerID", "Customers"},
            {"SaleItems", "SaleID", "Sales"},
            {"SaleItems", "PartID", "Parts"},
            {"StockAdjustments", "PartID", "Parts"}
        }
        For i As Integer = 0 To links.GetLength(0) - 1
            Try
                Exec("ALTER TABLE [" & links(i, 0) & "] ADD CONSTRAINT [fk_" & links(i, 0) & "_" & links(i, 1) & "] FOREIGN KEY ([" & links(i, 1) & "]) REFERENCES [" & links(i, 2) & "] ([" & links(i, 1) & "])")
            Catch
            End Try
        Next

        ' part numbers and receipt numbers must be unique (best effort)
        Try
            Exec("CREATE UNIQUE INDEX [ux_Parts_PartNo] ON [Parts] ([PartNo])")
        Catch
        End Try
        Try
            Exec("CREATE UNIQUE INDEX [ux_Sales_ReceiptNo] ON [Sales] ([ReceiptNo])")
        Catch
        End Try
    End Sub

    Private Sub SeedData()
        If Convert.ToInt32(Scalar("SELECT COUNT(*) FROM [Categories]")) = 0 Then
            Dim cats() As String = {"Engine", "Brakes", "Suspension and Steering", "Electrical", "Filters", "Transmission and Clutch",
                                    "Cooling and Exhaust", "Body and Lights", "Tyres and Wheels", "Oils and Lubricants", "Accessories"}
            For Each c As String In cats
                Exec("INSERT INTO [Categories] ([CategoryName]) VALUES (?)", c)
            Next
        End If
        If Convert.ToInt32(Scalar("SELECT COUNT(*) FROM [Customers]")) = 0 Then
            Exec("INSERT INTO [Customers] ([CustomerName], [CreatedOn]) VALUES (?, ?)", WalkIn, Now)
        End If
    End Sub

    ''' <summary>The default customer used for over-the-counter sales. It cannot be edited or deleted.</summary>
    Friend Const WalkIn As String = "Walk-in Customer"

    Private Function ExistingTables() As HashSet(Of String)
        Dim names As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Using cn As New OleDbConnection(ConnString)
            cn.Open()
            Dim dt As DataTable = cn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, New Object() {Nothing, Nothing, Nothing, "TABLE"})
            For Each r As DataRow In dt.Rows
                names.Add(Convert.ToString(r("TABLE_NAME")))
            Next
        End Using
        Return names
    End Function

    Private Sub EnsureColumn(ByVal table As String, ByVal column As String, ByVal ddlType As String)
        Dim found As Boolean = False
        Using cn As New OleDbConnection(ConnString)
            cn.Open()
            Dim dt As DataTable = cn.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, New Object() {Nothing, Nothing, table, Nothing})
            For Each r As DataRow In dt.Rows
                If String.Equals(Convert.ToString(r("COLUMN_NAME")), column, StringComparison.OrdinalIgnoreCase) Then found = True
            Next
        End Using
        If Not found Then Exec("ALTER TABLE [" & table & "] ADD COLUMN [" & column & "] " & ddlType)
    End Sub

#End Region

#Region "Query helpers"

    Private Sub AddParams(ByVal cmd As OleDbCommand, ByVal args() As Object)
        If args Is Nothing Then Return
        For Each a As Object In args
            If a Is Nothing OrElse IsDBNull(a) Then
                cmd.Parameters.AddWithValue("?", DBNull.Value)
            ElseIf TypeOf a Is String Then
                Dim s As String = CStr(a).Trim()
                If s.Length = 0 Then
                    cmd.Parameters.AddWithValue("?", DBNull.Value)
                ElseIf s.Length > 255 Then
                    Dim p As OleDbParameter = cmd.Parameters.Add("?", OleDbType.LongVarWChar)
                    p.Value = s
                Else
                    cmd.Parameters.AddWithValue("?", s)
                End If
            ElseIf TypeOf a Is DateTime Then
                Dim d As DateTime = CType(a, DateTime)
                Dim p As OleDbParameter = cmd.Parameters.Add("?", OleDbType.Date)
                p.Value = New DateTime(d.Year, d.Month, d.Day, d.Hour, d.Minute, d.Second)
            ElseIf TypeOf a Is Decimal Then
                Dim p As OleDbParameter = cmd.Parameters.Add("?", OleDbType.Currency)
                p.Value = a
            Else
                cmd.Parameters.AddWithValue("?", a)
            End If
        Next
    End Sub

    Friend Function Exec(ByVal sql As String, ByVal ParamArray args() As Object) As Integer
        Using cn As New OleDbConnection(ConnString)
            Using cmd As New OleDbCommand(sql, cn)
                AddParams(cmd, args)
                cn.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Friend Function Scalar(ByVal sql As String, ByVal ParamArray args() As Object) As Object
        Using cn As New OleDbConnection(ConnString)
            Using cmd As New OleDbCommand(sql, cn)
                AddParams(cmd, args)
                cn.Open()
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    Friend Function Table(ByVal sql As String, ByVal ParamArray args() As Object) As DataTable
        Dim dt As New DataTable()
        Using cn As New OleDbConnection(ConnString)
            Using cmd As New OleDbCommand(sql, cn)
                AddParams(cmd, args)
                Using da As New OleDbDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    ''' <summary>Runs an INSERT and returns the new AutoNumber id.</summary>
    Friend Function InsertGetId(ByVal sql As String, ByVal ParamArray args() As Object) As Integer
        Using cn As New OleDbConnection(ConnString)
            cn.Open()
            Using cmd As New OleDbCommand(sql, cn)
                AddParams(cmd, args)
                cmd.ExecuteNonQuery()
            End Using
            Using idCmd As New OleDbCommand("SELECT @@IDENTITY", cn)
                Return Convert.ToInt32(idCmd.ExecuteScalar())
            End Using
        End Using
    End Function

    ' ---- transactions -----------------------------------------------------------------

    ''' <summary>Runs several statements on one connection; everything is rolled back if any of them fails.</summary>
    Friend Sub InTransaction(ByVal work As TxWork)
        Using cn As New OleDbConnection(ConnString)
            cn.Open()
            Dim tx As OleDbTransaction = cn.BeginTransaction()
            Try
                work(cn, tx)
                tx.Commit()
            Catch
                tx.Rollback()
                Throw
            End Try
        End Using
    End Sub

    Friend Function TxExec(ByVal cn As OleDbConnection, ByVal tx As OleDbTransaction, ByVal sql As String, ByVal ParamArray args() As Object) As Integer
        Using cmd As New OleDbCommand(sql, cn, tx)
            AddParams(cmd, args)
            Return cmd.ExecuteNonQuery()
        End Using
    End Function

    Friend Function TxScalar(ByVal cn As OleDbConnection, ByVal tx As OleDbTransaction, ByVal sql As String, ByVal ParamArray args() As Object) As Object
        Using cmd As New OleDbCommand(sql, cn, tx)
            AddParams(cmd, args)
            Return cmd.ExecuteScalar()
        End Using
    End Function

    Friend Function TxInsertGetId(ByVal cn As OleDbConnection, ByVal tx As OleDbTransaction, ByVal sql As String, ByVal ParamArray args() As Object) As Integer
        TxExec(cn, tx, sql, args)
        Using idCmd As New OleDbCommand("SELECT @@IDENTITY", cn, tx)
            Return Convert.ToInt32(idCmd.ExecuteScalar())
        End Using
    End Function

#End Region

#Region "UI helpers"

    Friend Sub BindGrid(ByVal g As DataGridView, ByVal sql As String, ByVal ParamArray args() As Object)
        BindTable(g, Table(sql, args))
    End Sub

    Friend Sub BindTable(ByVal g As DataGridView, ByVal dt As DataTable)
        g.DataSource = Nothing
        g.Columns.Clear()
        g.AutoGenerateColumns = True
        g.DataSource = dt
        g.ReadOnly = True
        g.AllowUserToAddRows = False
        g.AllowUserToDeleteRows = False
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        g.MultiSelect = False
    End Sub

    ''' <summary>Hides an id column that is only there so the form knows which row was clicked.</summary>
    Friend Sub HideColumn(ByVal g As DataGridView, ByVal name As String)
        If g.Columns.Contains(name) Then g.Columns(name).Visible = False
    End Sub

    Friend Sub FillCombo(ByVal cbx As ComboBox, ByVal sql As String, ByVal valueMember As String, ByVal displayMember As String)
        Dim dt As DataTable = Table(sql)
        cbx.DropDownStyle = ComboBoxStyle.DropDownList
        cbx.DataSource = Nothing
        cbx.DisplayMember = displayMember
        cbx.ValueMember = valueMember
        cbx.DataSource = dt
        cbx.SelectedIndex = -1
    End Sub

    ''' <summary>Lists parts as "PART-NO - Name (n in stock)".</summary>
    Friend Sub FillPartCombo(ByVal cbx As ComboBox, Optional ByVal inStockOnly As Boolean = False)
        Dim sql As String = "SELECT [PartID], [PartNo] & ' - ' & [PartName] & ' (' & [Quantity] & ' in stock)' AS [Display] FROM [Parts] " &
                            If(inStockOnly, "WHERE [Quantity] > 0 ", "") & "ORDER BY [PartNo]"
        FillCombo(cbx, sql, "PartID", "Display")
    End Sub

    Friend Sub FillSupplierCombo(ByVal cbx As ComboBox)
        FillCombo(cbx, "SELECT [SupplierID], [SupplierName] FROM [Suppliers] ORDER BY [SupplierName]", "SupplierID", "SupplierName")
    End Sub

    Friend Sub FillCustomerCombo(ByVal cbx As ComboBox)
        FillCombo(cbx, "SELECT [CustomerID], [CustomerName] FROM [Customers] ORDER BY [CustomerName]", "CustomerID", "CustomerName")
    End Sub

    ''' <summary>Returns the selected id from a combo filled by FillCombo, or -1 when nothing is selected.</summary>
    Friend Function SelectedId(ByVal cbx As ComboBox) As Integer
        If cbx.SelectedIndex < 0 OrElse cbx.SelectedValue Is Nothing Then Return -1
        If TypeOf cbx.SelectedValue Is DataRowView Then Return -1
        Return Convert.ToInt32(cbx.SelectedValue)
    End Function

    ''' <summary>Selects the item with the given id (or clears the selection when it is not in the list).</summary>
    Friend Sub SelectById(ByVal cbx As ComboBox, ByVal id As Integer)
        cbx.SelectedValue = id
        If cbx.SelectedValue Is Nothing OrElse TypeOf cbx.SelectedValue Is DataRowView Then cbx.SelectedIndex = -1
    End Sub

    Friend Function GetOrCreateCategory(ByVal name As String) As Integer
        Dim o As Object = Scalar("SELECT [CategoryID] FROM [Categories] WHERE [CategoryName] = ?", name)
        If o IsNot Nothing AndAlso Not IsDBNull(o) Then Return Convert.ToInt32(o)
        Return InsertGetId("INSERT INTO [Categories] ([CategoryName]) VALUES (?)", name)
    End Function

    ' ---- value helpers ----------------------------------------------------------------

    Friend Function AsStr(ByVal o As Object) As String
        If o Is Nothing OrElse IsDBNull(o) Then Return ""
        Return Convert.ToString(o)
    End Function

    Friend Function AsDec(ByVal o As Object) As Decimal
        If o Is Nothing OrElse IsDBNull(o) Then Return 0D
        Return Convert.ToDecimal(o)
    End Function

    Friend Function AsInt(ByVal o As Object) As Integer
        If o Is Nothing OrElse IsDBNull(o) Then Return 0
        Return Convert.ToInt32(o)
    End Function

    Friend Function Money(ByVal amount As Decimal) As String
        Return "KES " & amount.ToString("N2")
    End Function

    Friend Function ParseDecimal(ByVal text As String, ByRef value As Decimal) As Boolean
        Return Decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, value)
    End Function

    Friend Function ParseDouble(ByVal text As String, ByRef value As Double) As Boolean
        Return Double.TryParse(text.Trim(), NumberStyles.Float Or NumberStyles.AllowThousands, CultureInfo.CurrentCulture, value)
    End Function

    Friend Function IsValidPhone(ByVal phone As String) As Boolean
        Return System.Text.RegularExpressions.Regex.IsMatch(phone, "^[0-9+\-\s()]{7,20}$")
    End Function

    Friend Function IsValidEmail(ByVal email As String) As Boolean
        Return System.Text.RegularExpressions.Regex.IsMatch(email, "^[^@\s]+@[^@\s]+\.[^@\s]+$")
    End Function

    Friend Sub Info(ByVal message As String)
        MessageBox.Show(message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Friend Sub Warn(ByVal message As String)
        MessageBox.Show(message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Friend Function Confirm(ByVal message As String) As Boolean
        Return MessageBox.Show(message, AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
    End Function

    Friend Sub Fail(ByVal ex As Exception)
        MessageBox.Show("Something went wrong:" & vbCrLf & ex.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

#End Region

End Module
