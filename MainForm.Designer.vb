<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlMainHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.lblToday = New System.Windows.Forms.Label()
        Me.pnlCardParts = New System.Windows.Forms.Panel()
        Me.pnlAccentParts = New System.Windows.Forms.Panel()
        Me.lblParts = New System.Windows.Forms.Label()
        Me.lblPartsCaption = New System.Windows.Forms.Label()
        Me.pnlCardLow = New System.Windows.Forms.Panel()
        Me.pnlAccentLow = New System.Windows.Forms.Panel()
        Me.lblLow = New System.Windows.Forms.Label()
        Me.lblLowCaption = New System.Windows.Forms.Label()
        Me.pnlCardSales = New System.Windows.Forms.Panel()
        Me.pnlAccentSales = New System.Windows.Forms.Panel()
        Me.lblSales = New System.Windows.Forms.Label()
        Me.lblSalesCaption = New System.Windows.Forms.Label()
        Me.pnlCardValue = New System.Windows.Forms.Panel()
        Me.pnlAccentValue = New System.Windows.Forms.Panel()
        Me.lblValue = New System.Windows.Forms.Label()
        Me.lblValueCaption = New System.Windows.Forms.Label()
        Me.lblModules = New System.Windows.Forms.Label()
        Me.btnParts = New System.Windows.Forms.Button()
        Me.btnSales = New System.Windows.Forms.Button()
        Me.btnPurchases = New System.Windows.Forms.Button()
        Me.btnSuppliers = New System.Windows.Forms.Button()
        Me.btnCustomers = New System.Windows.Forms.Button()
        Me.btnAdjust = New System.Windows.Forms.Button()
        Me.btnReports = New System.Windows.Forms.Button()
        Me.btnLowStock = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.pnlMainHeader.SuspendLayout()
        Me.pnlCardParts.SuspendLayout()
        Me.pnlCardLow.SuspendLayout()
        Me.pnlCardSales.SuspendLayout()
        Me.pnlCardValue.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlMainHeader
        '
        Me.pnlMainHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.pnlMainHeader.Controls.Add(Me.lblTitle)
        Me.pnlMainHeader.Controls.Add(Me.lblSubtitle)
        Me.pnlMainHeader.Controls.Add(Me.lblToday)
        Me.pnlMainHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlMainHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlMainHeader.Name = "pnlMainHeader"
        Me.pnlMainHeader.Size = New System.Drawing.Size(1100, 92)
        Me.pnlMainHeader.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(28, 8)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(185, 45)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "SpareTrack"
        '
        'lblSubtitle
        '
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.BackColor = System.Drawing.Color.Transparent
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubtitle.ForeColor = System.Drawing.Color.White
        Me.lblSubtitle.Location = New System.Drawing.Point(32, 56)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(239, 20)
        Me.lblSubtitle.TabIndex = 2
        Me.lblSubtitle.Text = "Spare Parts Inventory Management"
        '
        'lblToday
        '
        Me.lblToday.AutoSize = True
        Me.lblToday.BackColor = System.Drawing.Color.Transparent
        Me.lblToday.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblToday.ForeColor = System.Drawing.Color.White
        Me.lblToday.Location = New System.Drawing.Point(700, 30)
        Me.lblToday.Name = "lblToday"
        Me.lblToday.Size = New System.Drawing.Size(177, 20)
        Me.lblToday.TabIndex = 3
        Me.lblToday.Text = "Friday, 01 January 2027"
        '
        'pnlCardParts
        '
        Me.pnlCardParts.BackColor = System.Drawing.Color.White
        Me.pnlCardParts.Controls.Add(Me.pnlAccentParts)
        Me.pnlCardParts.Controls.Add(Me.lblParts)
        Me.pnlCardParts.Controls.Add(Me.lblPartsCaption)
        Me.pnlCardParts.Location = New System.Drawing.Point(35, 114)
        Me.pnlCardParts.Name = "pnlCardParts"
        Me.pnlCardParts.Size = New System.Drawing.Size(242, 90)
        Me.pnlCardParts.TabIndex = 4
        '
        'pnlAccentParts
        '
        Me.pnlAccentParts.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.pnlAccentParts.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentParts.Location = New System.Drawing.Point(0, 0)
        Me.pnlAccentParts.Name = "pnlAccentParts"
        Me.pnlAccentParts.Size = New System.Drawing.Size(5, 90)
        Me.pnlAccentParts.TabIndex = 5
        '
        'lblParts
        '
        Me.lblParts.AutoSize = True
        Me.lblParts.BackColor = System.Drawing.Color.Transparent
        Me.lblParts.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblParts.ForeColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lblParts.Location = New System.Drawing.Point(20, 8)
        Me.lblParts.Name = "lblParts"
        Me.lblParts.Size = New System.Drawing.Size(35, 41)
        Me.lblParts.TabIndex = 6
        Me.lblParts.Text = "0"
        '
        'lblPartsCaption
        '
        Me.lblPartsCaption.AutoSize = True
        Me.lblPartsCaption.BackColor = System.Drawing.Color.Transparent
        Me.lblPartsCaption.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPartsCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblPartsCaption.Location = New System.Drawing.Point(22, 62)
        Me.lblPartsCaption.Name = "lblPartsCaption"
        Me.lblPartsCaption.Size = New System.Drawing.Size(102, 17)
        Me.lblPartsCaption.TabIndex = 7
        Me.lblPartsCaption.Text = "Parts in catalog"
        '
        'pnlCardLow
        '
        Me.pnlCardLow.BackColor = System.Drawing.Color.White
        Me.pnlCardLow.Controls.Add(Me.pnlAccentLow)
        Me.pnlCardLow.Controls.Add(Me.lblLow)
        Me.pnlCardLow.Controls.Add(Me.lblLowCaption)
        Me.pnlCardLow.Location = New System.Drawing.Point(297, 114)
        Me.pnlCardLow.Name = "pnlCardLow"
        Me.pnlCardLow.Size = New System.Drawing.Size(242, 90)
        Me.pnlCardLow.TabIndex = 8
        '
        'pnlAccentLow
        '
        Me.pnlAccentLow.BackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(131, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.pnlAccentLow.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentLow.Location = New System.Drawing.Point(0, 0)
        Me.pnlAccentLow.Name = "pnlAccentLow"
        Me.pnlAccentLow.Size = New System.Drawing.Size(5, 90)
        Me.pnlAccentLow.TabIndex = 9
        '
        'lblLow
        '
        Me.lblLow.AutoSize = True
        Me.lblLow.BackColor = System.Drawing.Color.Transparent
        Me.lblLow.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLow.ForeColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(96, Byte), Integer), CType(CType(8, Byte), Integer))
        Me.lblLow.Location = New System.Drawing.Point(20, 8)
        Me.lblLow.Name = "lblLow"
        Me.lblLow.Size = New System.Drawing.Size(35, 41)
        Me.lblLow.TabIndex = 10
        Me.lblLow.Text = "0"
        '
        'lblLowCaption
        '
        Me.lblLowCaption.AutoSize = True
        Me.lblLowCaption.BackColor = System.Drawing.Color.Transparent
        Me.lblLowCaption.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLowCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblLowCaption.Location = New System.Drawing.Point(22, 62)
        Me.lblLowCaption.Name = "lblLowCaption"
        Me.lblLowCaption.Size = New System.Drawing.Size(104, 17)
        Me.lblLowCaption.TabIndex = 11
        Me.lblLowCaption.Text = "Low-stock parts"
        '
        'pnlCardSales
        '
        Me.pnlCardSales.BackColor = System.Drawing.Color.White
        Me.pnlCardSales.Controls.Add(Me.pnlAccentSales)
        Me.pnlCardSales.Controls.Add(Me.lblSales)
        Me.pnlCardSales.Controls.Add(Me.lblSalesCaption)
        Me.pnlCardSales.Location = New System.Drawing.Point(559, 114)
        Me.pnlCardSales.Name = "pnlCardSales"
        Me.pnlCardSales.Size = New System.Drawing.Size(242, 90)
        Me.pnlCardSales.TabIndex = 12
        '
        'pnlAccentSales
        '
        Me.pnlAccentSales.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.pnlAccentSales.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentSales.Location = New System.Drawing.Point(0, 0)
        Me.pnlAccentSales.Name = "pnlAccentSales"
        Me.pnlAccentSales.Size = New System.Drawing.Size(5, 90)
        Me.pnlAccentSales.TabIndex = 13
        '
        'lblSales
        '
        Me.lblSales.AutoSize = True
        Me.lblSales.BackColor = System.Drawing.Color.Transparent
        Me.lblSales.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSales.ForeColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lblSales.Location = New System.Drawing.Point(20, 8)
        Me.lblSales.Name = "lblSales"
        Me.lblSales.Size = New System.Drawing.Size(95, 41)
        Me.lblSales.TabIndex = 14
        Me.lblSales.Text = "KES 0"
        '
        'lblSalesCaption
        '
        Me.lblSalesCaption.AutoSize = True
        Me.lblSalesCaption.BackColor = System.Drawing.Color.Transparent
        Me.lblSalesCaption.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSalesCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblSalesCaption.Location = New System.Drawing.Point(22, 62)
        Me.lblSalesCaption.Name = "lblSalesCaption"
        Me.lblSalesCaption.Size = New System.Drawing.Size(77, 17)
        Me.lblSalesCaption.TabIndex = 15
        Me.lblSalesCaption.Text = "Sales today"
        '
        'pnlCardValue
        '
        Me.pnlCardValue.BackColor = System.Drawing.Color.White
        Me.pnlCardValue.Controls.Add(Me.pnlAccentValue)
        Me.pnlCardValue.Controls.Add(Me.lblValue)
        Me.pnlCardValue.Controls.Add(Me.lblValueCaption)
        Me.pnlCardValue.Location = New System.Drawing.Point(821, 114)
        Me.pnlCardValue.Name = "pnlCardValue"
        Me.pnlCardValue.Size = New System.Drawing.Size(242, 90)
        Me.pnlCardValue.TabIndex = 16
        '
        'pnlAccentValue
        '
        Me.pnlAccentValue.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.pnlAccentValue.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentValue.Location = New System.Drawing.Point(0, 0)
        Me.pnlAccentValue.Name = "pnlAccentValue"
        Me.pnlAccentValue.Size = New System.Drawing.Size(5, 90)
        Me.pnlAccentValue.TabIndex = 17
        '
        'lblValue
        '
        Me.lblValue.AutoSize = True
        Me.lblValue.BackColor = System.Drawing.Color.Transparent
        Me.lblValue.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lblValue.Location = New System.Drawing.Point(20, 8)
        Me.lblValue.Name = "lblValue"
        Me.lblValue.Size = New System.Drawing.Size(95, 41)
        Me.lblValue.TabIndex = 18
        Me.lblValue.Text = "KES 0"
        '
        'lblValueCaption
        '
        Me.lblValueCaption.AutoSize = True
        Me.lblValueCaption.BackColor = System.Drawing.Color.Transparent
        Me.lblValueCaption.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblValueCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblValueCaption.Location = New System.Drawing.Point(22, 62)
        Me.lblValueCaption.Name = "lblValueCaption"
        Me.lblValueCaption.Size = New System.Drawing.Size(130, 17)
        Me.lblValueCaption.TabIndex = 19
        Me.lblValueCaption.Text = "Stock value (at cost)"
        '
        'lblModules
        '
        Me.lblModules.AutoSize = True
        Me.lblModules.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblModules.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblModules.Location = New System.Drawing.Point(35, 226)
        Me.lblModules.Name = "lblModules"
        Me.lblModules.Size = New System.Drawing.Size(68, 17)
        Me.lblModules.TabIndex = 20
        Me.lblModules.Text = "MODULES"
        '
        'btnParts
        '
        Me.btnParts.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnParts.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnParts.FlatAppearance.BorderSize = 0
        Me.btnParts.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnParts.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnParts.ForeColor = System.Drawing.Color.White
        Me.btnParts.Location = New System.Drawing.Point(35, 256)
        Me.btnParts.Name = "btnParts"
        Me.btnParts.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnParts.Size = New System.Drawing.Size(242, 112)
        Me.btnParts.TabIndex = 21
        Me.btnParts.Text = "PARTS" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Catalog, prices, stock"
        Me.btnParts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnParts.UseVisualStyleBackColor = False
        '
        'btnSales
        '
        Me.btnSales.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnSales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSales.FlatAppearance.BorderSize = 0
        Me.btnSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSales.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSales.ForeColor = System.Drawing.Color.White
        Me.btnSales.Location = New System.Drawing.Point(297, 256)
        Me.btnSales.Name = "btnSales"
        Me.btnSales.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnSales.Size = New System.Drawing.Size(242, 112)
        Me.btnSales.TabIndex = 22
        Me.btnSales.Text = "SALES" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Sell parts, print receipts"
        Me.btnSales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSales.UseVisualStyleBackColor = False
        '
        'btnPurchases
        '
        Me.btnPurchases.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnPurchases.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPurchases.FlatAppearance.BorderSize = 0
        Me.btnPurchases.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPurchases.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPurchases.ForeColor = System.Drawing.Color.White
        Me.btnPurchases.Location = New System.Drawing.Point(559, 256)
        Me.btnPurchases.Name = "btnPurchases"
        Me.btnPurchases.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnPurchases.Size = New System.Drawing.Size(242, 112)
        Me.btnPurchases.TabIndex = 23
        Me.btnPurchases.Text = "PURCHASES" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Stock in from suppliers"
        Me.btnPurchases.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPurchases.UseVisualStyleBackColor = False
        '
        'btnSuppliers
        '
        Me.btnSuppliers.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnSuppliers.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSuppliers.FlatAppearance.BorderSize = 0
        Me.btnSuppliers.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSuppliers.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSuppliers.ForeColor = System.Drawing.Color.White
        Me.btnSuppliers.Location = New System.Drawing.Point(821, 256)
        Me.btnSuppliers.Name = "btnSuppliers"
        Me.btnSuppliers.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnSuppliers.Size = New System.Drawing.Size(242, 112)
        Me.btnSuppliers.TabIndex = 24
        Me.btnSuppliers.Text = "SUPPLIERS" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Who we buy from"
        Me.btnSuppliers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSuppliers.UseVisualStyleBackColor = False
        '
        'btnCustomers
        '
        Me.btnCustomers.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnCustomers.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCustomers.FlatAppearance.BorderSize = 0
        Me.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCustomers.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCustomers.ForeColor = System.Drawing.Color.White
        Me.btnCustomers.Location = New System.Drawing.Point(35, 388)
        Me.btnCustomers.Name = "btnCustomers"
        Me.btnCustomers.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnCustomers.Size = New System.Drawing.Size(242, 112)
        Me.btnCustomers.TabIndex = 25
        Me.btnCustomers.Text = "CUSTOMERS" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Customer records"
        Me.btnCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCustomers.UseVisualStyleBackColor = False
        '
        'btnAdjust
        '
        Me.btnAdjust.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnAdjust.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAdjust.FlatAppearance.BorderSize = 0
        Me.btnAdjust.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdjust.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdjust.ForeColor = System.Drawing.Color.White
        Me.btnAdjust.Location = New System.Drawing.Point(297, 388)
        Me.btnAdjust.Name = "btnAdjust"
        Me.btnAdjust.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnAdjust.Size = New System.Drawing.Size(242, 112)
        Me.btnAdjust.TabIndex = 26
        Me.btnAdjust.Text = "ADJUSTMENTS" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Damage, loss, recounts"
        Me.btnAdjust.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAdjust.UseVisualStyleBackColor = False
        '
        'btnReports
        '
        Me.btnReports.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnReports.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReports.FlatAppearance.BorderSize = 0
        Me.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReports.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReports.ForeColor = System.Drawing.Color.White
        Me.btnReports.Location = New System.Drawing.Point(559, 388)
        Me.btnReports.Name = "btnReports"
        Me.btnReports.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnReports.Size = New System.Drawing.Size(242, 112)
        Me.btnReports.TabIndex = 27
        Me.btnReports.Text = "REPORTS" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Stock and sales reports"
        Me.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReports.UseVisualStyleBackColor = False
        '
        'btnLowStock
        '
        Me.btnLowStock.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnLowStock.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLowStock.FlatAppearance.BorderSize = 0
        Me.btnLowStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLowStock.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLowStock.ForeColor = System.Drawing.Color.White
        Me.btnLowStock.Location = New System.Drawing.Point(821, 388)
        Me.btnLowStock.Name = "btnLowStock"
        Me.btnLowStock.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnLowStock.Size = New System.Drawing.Size(242, 112)
        Me.btnLowStock.TabIndex = 28
        Me.btnLowStock.Text = "LOW STOCK" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Parts to reorder now"
        Me.btnLowStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLowStock.UseVisualStyleBackColor = False
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnExit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExit.FlatAppearance.BorderSize = 0
        Me.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExit.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.ForeColor = System.Drawing.Color.White
        Me.btnExit.Location = New System.Drawing.Point(955, 582)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(110, 36)
        Me.btnExit.TabIndex = 30
        Me.btnExit.Text = "EXIT"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1100, 640)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnLowStock)
        Me.Controls.Add(Me.btnReports)
        Me.Controls.Add(Me.btnAdjust)
        Me.Controls.Add(Me.btnCustomers)
        Me.Controls.Add(Me.btnSuppliers)
        Me.Controls.Add(Me.btnPurchases)
        Me.Controls.Add(Me.btnSales)
        Me.Controls.Add(Me.btnParts)
        Me.Controls.Add(Me.lblModules)
        Me.Controls.Add(Me.pnlCardValue)
        Me.Controls.Add(Me.pnlCardSales)
        Me.Controls.Add(Me.pnlCardLow)
        Me.Controls.Add(Me.pnlCardParts)
        Me.Controls.Add(Me.pnlMainHeader)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SpareTrack - Main Menu"
        Me.pnlMainHeader.ResumeLayout(False)
        Me.pnlMainHeader.PerformLayout()
        Me.pnlCardParts.ResumeLayout(False)
        Me.pnlCardParts.PerformLayout()
        Me.pnlCardLow.ResumeLayout(False)
        Me.pnlCardLow.PerformLayout()
        Me.pnlCardSales.ResumeLayout(False)
        Me.pnlCardSales.PerformLayout()
        Me.pnlCardValue.ResumeLayout(False)
        Me.pnlCardValue.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlMainHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblToday As Label
    Friend WithEvents pnlCardParts As Panel
    Friend WithEvents pnlAccentParts As Panel
    Friend WithEvents lblParts As Label
    Friend WithEvents lblPartsCaption As Label
    Friend WithEvents pnlCardLow As Panel
    Friend WithEvents pnlAccentLow As Panel
    Friend WithEvents lblLow As Label
    Friend WithEvents lblLowCaption As Label
    Friend WithEvents pnlCardSales As Panel
    Friend WithEvents pnlAccentSales As Panel
    Friend WithEvents lblSales As Label
    Friend WithEvents lblSalesCaption As Label
    Friend WithEvents pnlCardValue As Panel
    Friend WithEvents pnlAccentValue As Panel
    Friend WithEvents lblValue As Label
    Friend WithEvents lblValueCaption As Label
    Friend WithEvents lblModules As Label
    Friend WithEvents btnParts As Button
    Friend WithEvents btnSales As Button
    Friend WithEvents btnPurchases As Button
    Friend WithEvents btnSuppliers As Button
    Friend WithEvents btnCustomers As Button
    Friend WithEvents btnAdjust As Button
    Friend WithEvents btnReports As Button
    Friend WithEvents btnLowStock As Button
    Friend WithEvents btnExit As Button
End Class
