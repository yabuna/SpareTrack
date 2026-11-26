<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Sales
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lbltitle = New System.Windows.Forms.Label()
        Me.lblcustomer = New System.Windows.Forms.Label()
        Me.cbxcustomer = New System.Windows.Forms.ComboBox()
        Me.lblmethod = New System.Windows.Forms.Label()
        Me.cbxmethod = New System.Windows.Forms.ComboBox()
        Me.lblpart = New System.Windows.Forms.Label()
        Me.cbxpart = New System.Windows.Forms.ComboBox()
        Me.lblinfo = New System.Windows.Forms.Label()
        Me.lblprice = New System.Windows.Forms.Label()
        Me.txtprice = New System.Windows.Forms.TextBox()
        Me.lblqty = New System.Windows.Forms.Label()
        Me.txtqty = New System.Windows.Forms.TextBox()
        Me.btnadd = New System.Windows.Forms.Button()
        Me.btnremove = New System.Windows.Forms.Button()
        Me.btncomplete = New System.Windows.Forms.Button()
        Me.btnclear = New System.Windows.Forms.Button()
        Me.btnclose = New System.Windows.Forms.Button()
        Me.lblcart = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.lbltotalvalue = New System.Windows.Forms.Label()
        Me.lblrecent = New System.Windows.Forms.Label()
        Me.btnprint = New System.Windows.Forms.Button()
        Me.DataGridView2 = New System.Windows.Forms.DataGridView()
        Me.colG1_1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG2_1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG2_2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG2_3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG2_4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG2_5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeader.SuspendLayout()
        Me.SuspendLayout()
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(234, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(100, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(234, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(100, Byte), Integer))
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White
        '
        'pnlHeader
        '
        Me.pnlHeader.Controls.Add(Me.lbltitle)
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1180, 64)
        Me.pnlHeader.TabIndex = 99
        '
        'lbltitle
        '
        Me.lbltitle.AutoSize = True
        Me.lbltitle.BackColor = System.Drawing.Color.Transparent
        Me.lbltitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltitle.ForeColor = System.Drawing.Color.White
        Me.lbltitle.Location = New System.Drawing.Point(26, 16)
        Me.lbltitle.Name = "lbltitle"
        Me.lbltitle.TabIndex = 0
        Me.lbltitle.Text = "SALES"
        '
        'lblcustomer
        '
        Me.lblcustomer.AutoSize = True
        Me.lblcustomer.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcustomer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblcustomer.Location = New System.Drawing.Point(30, 84)
        Me.lblcustomer.Name = "lblcustomer"
        Me.lblcustomer.TabIndex = 1
        Me.lblcustomer.Text = "CUSTOMER"
        '
        'cbxcustomer
        '
        Me.cbxcustomer.FormattingEnabled = True
        Me.cbxcustomer.Location = New System.Drawing.Point(30, 106)
        Me.cbxcustomer.Name = "cbxcustomer"
        Me.cbxcustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxcustomer.Size = New System.Drawing.Size(330, 24)
        Me.cbxcustomer.TabIndex = 2
        '
        'lblmethod
        '
        Me.lblmethod.AutoSize = True
        Me.lblmethod.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmethod.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblmethod.Location = New System.Drawing.Point(30, 144)
        Me.lblmethod.Name = "lblmethod"
        Me.lblmethod.TabIndex = 3
        Me.lblmethod.Text = "PAYMENT METHOD"
        '
        'cbxmethod
        '
        Me.cbxmethod.FormattingEnabled = True
        Me.cbxmethod.Items.AddRange(New Object() {"Cash", "M-Pesa", "Card", "Bank Transfer", "Credit"})
        Me.cbxmethod.Location = New System.Drawing.Point(30, 166)
        Me.cbxmethod.Name = "cbxmethod"
        Me.cbxmethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxmethod.Size = New System.Drawing.Size(330, 24)
        Me.cbxmethod.TabIndex = 4
        '
        'lblpart
        '
        Me.lblpart.AutoSize = True
        Me.lblpart.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblpart.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblpart.Location = New System.Drawing.Point(30, 204)
        Me.lblpart.Name = "lblpart"
        Me.lblpart.TabIndex = 5
        Me.lblpart.Text = "PART"
        '
        'cbxpart
        '
        Me.cbxpart.FormattingEnabled = True
        Me.cbxpart.Location = New System.Drawing.Point(30, 226)
        Me.cbxpart.Name = "cbxpart"
        Me.cbxpart.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxpart.Size = New System.Drawing.Size(330, 24)
        Me.cbxpart.TabIndex = 6
        '
        'lblinfo
        '
        Me.lblinfo.AutoSize = True
        Me.lblinfo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblinfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblinfo.Location = New System.Drawing.Point(30, 256)
        Me.lblinfo.Name = "lblinfo"
        Me.lblinfo.TabIndex = 7
        Me.lblinfo.Text = "Select a part to see stock and price."
        '
        'lblprice
        '
        Me.lblprice.AutoSize = True
        Me.lblprice.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblprice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblprice.Location = New System.Drawing.Point(30, 284)
        Me.lblprice.Name = "lblprice"
        Me.lblprice.TabIndex = 8
        Me.lblprice.Text = "UNIT PRICE (KES)"
        '
        'txtprice
        '
        Me.txtprice.Location = New System.Drawing.Point(30, 306)
        Me.txtprice.Name = "txtprice"
        Me.txtprice.Size = New System.Drawing.Size(160, 22)
        Me.txtprice.TabIndex = 9
        '
        'lblqty
        '
        Me.lblqty.AutoSize = True
        Me.lblqty.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblqty.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblqty.Location = New System.Drawing.Point(200, 284)
        Me.lblqty.Name = "lblqty"
        Me.lblqty.TabIndex = 10
        Me.lblqty.Text = "QUANTITY"
        '
        'txtqty
        '
        Me.txtqty.Location = New System.Drawing.Point(200, 306)
        Me.txtqty.Name = "txtqty"
        Me.txtqty.Size = New System.Drawing.Size(160, 22)
        Me.txtqty.TabIndex = 11
        '
        'btnadd
        '
        Me.btnadd.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnadd.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnadd.FlatAppearance.BorderSize = 0
        Me.btnadd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnadd.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnadd.ForeColor = System.Drawing.Color.White
        Me.btnadd.Location = New System.Drawing.Point(30, 352)
        Me.btnadd.Name = "btnadd"
        Me.btnadd.Size = New System.Drawing.Size(160, 36)
        Me.btnadd.TabIndex = 12
        Me.btnadd.Text = "ADD TO CART"
        Me.btnadd.UseVisualStyleBackColor = False
        '
        'btnremove
        '
        Me.btnremove.BackColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnremove.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnremove.FlatAppearance.BorderSize = 0
        Me.btnremove.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnremove.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnremove.ForeColor = System.Drawing.Color.White
        Me.btnremove.Location = New System.Drawing.Point(200, 352)
        Me.btnremove.Name = "btnremove"
        Me.btnremove.Size = New System.Drawing.Size(160, 36)
        Me.btnremove.TabIndex = 13
        Me.btnremove.Text = "REMOVE LINE"
        Me.btnremove.UseVisualStyleBackColor = False
        '
        'btncomplete
        '
        Me.btncomplete.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btncomplete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btncomplete.FlatAppearance.BorderSize = 0
        Me.btncomplete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btncomplete.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncomplete.ForeColor = System.Drawing.Color.White
        Me.btncomplete.Location = New System.Drawing.Point(30, 404)
        Me.btncomplete.Name = "btncomplete"
        Me.btncomplete.Size = New System.Drawing.Size(160, 40)
        Me.btncomplete.TabIndex = 14
        Me.btncomplete.Text = "COMPLETE SALE"
        Me.btncomplete.UseVisualStyleBackColor = False
        '
        'btnclear
        '
        Me.btnclear.BackColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnclear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnclear.FlatAppearance.BorderSize = 0
        Me.btnclear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclear.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnclear.ForeColor = System.Drawing.Color.White
        Me.btnclear.Location = New System.Drawing.Point(200, 404)
        Me.btnclear.Name = "btnclear"
        Me.btnclear.Size = New System.Drawing.Size(76, 40)
        Me.btnclear.TabIndex = 15
        Me.btnclear.Text = "CLEAR"
        Me.btnclear.UseVisualStyleBackColor = False
        '
        'btnclose
        '
        Me.btnclose.BackColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnclose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnclose.FlatAppearance.BorderSize = 0
        Me.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclose.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnclose.ForeColor = System.Drawing.Color.White
        Me.btnclose.Location = New System.Drawing.Point(284, 404)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(76, 40)
        Me.btnclose.TabIndex = 16
        Me.btnclose.Text = "CLOSE"
        Me.btnclose.UseVisualStyleBackColor = False
        '
        'lblcart
        '
        Me.lblcart.AutoSize = True
        Me.lblcart.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcart.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblcart.Location = New System.Drawing.Point(390, 84)
        Me.lblcart.Name = "lblcart"
        Me.lblcart.TabIndex = 17
        Me.lblcart.Text = "CART"
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView1.Location = New System.Drawing.Point(390, 106)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colG1_1, Me.colG1_2, Me.colG1_3, Me.colG1_4, Me.colG1_5})
        Me.DataGridView1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.White
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeight = 34
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(228, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.MultiSelect = False
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.RowTemplate.Height = 24
        Me.DataGridView1.Size = New System.Drawing.Size(760, 250)
        Me.DataGridView1.TabIndex = 18
        '
        'colG1_1
        '
        Me.colG1_1.HeaderText = "Part No"
        Me.colG1_1.MinimumWidth = 6
        Me.colG1_1.Name = "colG1_1"
        Me.colG1_1.ReadOnly = True
        '
        'colG1_2
        '
        Me.colG1_2.HeaderText = "Part"
        Me.colG1_2.MinimumWidth = 6
        Me.colG1_2.Name = "colG1_2"
        Me.colG1_2.ReadOnly = True
        '
        'colG1_3
        '
        Me.colG1_3.HeaderText = "Qty"
        Me.colG1_3.MinimumWidth = 6
        Me.colG1_3.Name = "colG1_3"
        Me.colG1_3.ReadOnly = True
        '
        'colG1_4
        '
        Me.colG1_4.HeaderText = "Unit Price"
        Me.colG1_4.MinimumWidth = 6
        Me.colG1_4.Name = "colG1_4"
        Me.colG1_4.ReadOnly = True
        '
        'colG1_5
        '
        Me.colG1_5.HeaderText = "Line Total"
        Me.colG1_5.MinimumWidth = 6
        Me.colG1_5.Name = "colG1_5"
        Me.colG1_5.ReadOnly = True
        '
        'lbltotalvalue
        '
        Me.lbltotalvalue.AutoSize = True
        Me.lbltotalvalue.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltotalvalue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lbltotalvalue.Location = New System.Drawing.Point(390, 368)
        Me.lbltotalvalue.Name = "lbltotalvalue"
        Me.lbltotalvalue.TabIndex = 19
        Me.lbltotalvalue.Text = "TOTAL: KES 0.00"
        '
        'lblrecent
        '
        Me.lblrecent.AutoSize = True
        Me.lblrecent.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblrecent.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblrecent.Location = New System.Drawing.Point(30, 470)
        Me.lblrecent.Name = "lblrecent"
        Me.lblrecent.TabIndex = 20
        Me.lblrecent.Text = "RECENT SALES"
        '
        'btnprint
        '
        Me.btnprint.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnprint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnprint.FlatAppearance.BorderSize = 0
        Me.btnprint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnprint.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnprint.ForeColor = System.Drawing.Color.White
        Me.btnprint.Location = New System.Drawing.Point(1010, 462)
        Me.btnprint.Name = "btnprint"
        Me.btnprint.Size = New System.Drawing.Size(140, 32)
        Me.btnprint.TabIndex = 21
        Me.btnprint.Text = "PRINT RECEIPT"
        Me.btnprint.UseVisualStyleBackColor = False
        '
        'DataGridView2
        '
        Me.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView2.Location = New System.Drawing.Point(30, 500)
        Me.DataGridView2.Name = "DataGridView2"
        Me.DataGridView2.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colG2_1, Me.colG2_2, Me.colG2_3, Me.colG2_4, Me.colG2_5})
        Me.DataGridView2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView2.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle5
        Me.DataGridView2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView2.BackgroundColor = System.Drawing.Color.White
        Me.DataGridView2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView2.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.DataGridView2.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridView2.ColumnHeadersHeight = 34
        Me.DataGridView2.DefaultCellStyle = DataGridViewCellStyle6
        Me.DataGridView2.EnableHeadersVisualStyles = False
        Me.DataGridView2.GridColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(228, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.DataGridView2.RowHeadersVisible = False
        Me.DataGridView2.ReadOnly = True
        Me.DataGridView2.AllowUserToAddRows = False
        Me.DataGridView2.AllowUserToDeleteRows = False
        Me.DataGridView2.MultiSelect = False
        Me.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView2.RowHeadersWidth = 51
        Me.DataGridView2.RowTemplate.Height = 24
        Me.DataGridView2.Size = New System.Drawing.Size(1120, 190)
        Me.DataGridView2.TabIndex = 22
        '
        'colG2_1
        '
        Me.colG2_1.HeaderText = "Receipt No"
        Me.colG2_1.MinimumWidth = 6
        Me.colG2_1.Name = "colG2_1"
        Me.colG2_1.ReadOnly = True
        '
        'colG2_2
        '
        Me.colG2_2.HeaderText = "Customer"
        Me.colG2_2.MinimumWidth = 6
        Me.colG2_2.Name = "colG2_2"
        Me.colG2_2.ReadOnly = True
        '
        'colG2_3
        '
        Me.colG2_3.HeaderText = "Payment"
        Me.colG2_3.MinimumWidth = 6
        Me.colG2_3.Name = "colG2_3"
        Me.colG2_3.ReadOnly = True
        '
        'colG2_4
        '
        Me.colG2_4.HeaderText = "Total (KES)"
        Me.colG2_4.MinimumWidth = 6
        Me.colG2_4.Name = "colG2_4"
        Me.colG2_4.ReadOnly = True
        '
        'colG2_5
        '
        Me.colG2_5.HeaderText = "Date"
        Me.colG2_5.MinimumWidth = 6
        Me.colG2_5.Name = "colG2_5"
        Me.colG2_5.ReadOnly = True
        '
        'Sales
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1180, 720)
        Me.Controls.Add(Me.DataGridView2)
        Me.Controls.Add(Me.btnprint)
        Me.Controls.Add(Me.lblrecent)
        Me.Controls.Add(Me.lbltotalvalue)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.lblcart)
        Me.Controls.Add(Me.btnclose)
        Me.Controls.Add(Me.btnclear)
        Me.Controls.Add(Me.btncomplete)
        Me.Controls.Add(Me.btnremove)
        Me.Controls.Add(Me.btnadd)
        Me.Controls.Add(Me.txtqty)
        Me.Controls.Add(Me.lblqty)
        Me.Controls.Add(Me.txtprice)
        Me.Controls.Add(Me.lblprice)
        Me.Controls.Add(Me.lblinfo)
        Me.Controls.Add(Me.cbxpart)
        Me.Controls.Add(Me.lblpart)
        Me.Controls.Add(Me.cbxmethod)
        Me.Controls.Add(Me.lblmethod)
        Me.Controls.Add(Me.cbxcustomer)
        Me.Controls.Add(Me.lblcustomer)
        Me.Controls.Add(Me.pnlHeader)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Sales"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SpareTrack - Sales"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lbltitle As Label
    Friend WithEvents lblcustomer As Label
    Friend WithEvents cbxcustomer As ComboBox
    Friend WithEvents lblmethod As Label
    Friend WithEvents cbxmethod As ComboBox
    Friend WithEvents lblpart As Label
    Friend WithEvents cbxpart As ComboBox
    Friend WithEvents lblinfo As Label
    Friend WithEvents lblprice As Label
    Friend WithEvents txtprice As TextBox
    Friend WithEvents lblqty As Label
    Friend WithEvents txtqty As TextBox
    Friend WithEvents btnadd As Button
    Friend WithEvents btnremove As Button
    Friend WithEvents btncomplete As Button
    Friend WithEvents btnclear As Button
    Friend WithEvents btnclose As Button
    Friend WithEvents lblcart As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents lbltotalvalue As Label
    Friend WithEvents lblrecent As Label
    Friend WithEvents btnprint As Button
    Friend WithEvents DataGridView2 As DataGridView
    Friend colG1_1 As DataGridViewTextBoxColumn
    Friend colG1_2 As DataGridViewTextBoxColumn
    Friend colG1_3 As DataGridViewTextBoxColumn
    Friend colG1_4 As DataGridViewTextBoxColumn
    Friend colG1_5 As DataGridViewTextBoxColumn
    Friend colG2_1 As DataGridViewTextBoxColumn
    Friend colG2_2 As DataGridViewTextBoxColumn
    Friend colG2_3 As DataGridViewTextBoxColumn
    Friend colG2_4 As DataGridViewTextBoxColumn
    Friend colG2_5 As DataGridViewTextBoxColumn
End Class
