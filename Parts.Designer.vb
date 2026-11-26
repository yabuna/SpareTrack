<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Parts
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
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lbltitle = New System.Windows.Forms.Label()
        Me.lblpartno = New System.Windows.Forms.Label()
        Me.txtpartno = New System.Windows.Forms.TextBox()
        Me.lblname = New System.Windows.Forms.Label()
        Me.txtname = New System.Windows.Forms.TextBox()
        Me.lblcategory = New System.Windows.Forms.Label()
        Me.cbxcategory = New System.Windows.Forms.ComboBox()
        Me.lblbrand = New System.Windows.Forms.Label()
        Me.txtbrand = New System.Windows.Forms.TextBox()
        Me.lblvehicles = New System.Windows.Forms.Label()
        Me.txtvehicles = New System.Windows.Forms.TextBox()
        Me.lblbuy = New System.Windows.Forms.Label()
        Me.txtbuy = New System.Windows.Forms.TextBox()
        Me.lblsell = New System.Windows.Forms.Label()
        Me.txtsell = New System.Windows.Forms.TextBox()
        Me.lblqty = New System.Windows.Forms.Label()
        Me.txtqty = New System.Windows.Forms.TextBox()
        Me.lblreorder = New System.Windows.Forms.Label()
        Me.txtreorder = New System.Windows.Forms.TextBox()
        Me.lbllocation = New System.Windows.Forms.Label()
        Me.txtlocation = New System.Windows.Forms.TextBox()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.btnupdate = New System.Windows.Forms.Button()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.btnclear = New System.Windows.Forms.Button()
        Me.btnclose = New System.Windows.Forms.Button()
        Me.lblsearch = New System.Windows.Forms.Label()
        Me.txtsearch = New System.Windows.Forms.TextBox()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.colG1_1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeader.SuspendLayout()
        Me.SuspendLayout()
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(234, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(100, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White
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
        Me.lbltitle.Text = "PARTS CATALOG"
        '
        'lblpartno
        '
        Me.lblpartno.AutoSize = True
        Me.lblpartno.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblpartno.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblpartno.Location = New System.Drawing.Point(30, 84)
        Me.lblpartno.Name = "lblpartno"
        Me.lblpartno.TabIndex = 1
        Me.lblpartno.Text = "PART NUMBER"
        '
        'txtpartno
        '
        Me.txtpartno.Location = New System.Drawing.Point(30, 106)
        Me.txtpartno.Name = "txtpartno"
        Me.txtpartno.Size = New System.Drawing.Size(175, 22)
        Me.txtpartno.TabIndex = 2
        '
        'lblname
        '
        Me.lblname.AutoSize = True
        Me.lblname.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblname.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblname.Location = New System.Drawing.Point(220, 84)
        Me.lblname.Name = "lblname"
        Me.lblname.TabIndex = 3
        Me.lblname.Text = "PART NAME"
        '
        'txtname
        '
        Me.txtname.Location = New System.Drawing.Point(220, 106)
        Me.txtname.Name = "txtname"
        Me.txtname.Size = New System.Drawing.Size(175, 22)
        Me.txtname.TabIndex = 4
        '
        'lblcategory
        '
        Me.lblcategory.AutoSize = True
        Me.lblcategory.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcategory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblcategory.Location = New System.Drawing.Point(30, 140)
        Me.lblcategory.Name = "lblcategory"
        Me.lblcategory.TabIndex = 5
        Me.lblcategory.Text = "CATEGORY"
        '
        'cbxcategory
        '
        Me.cbxcategory.FormattingEnabled = True
        Me.cbxcategory.Location = New System.Drawing.Point(30, 162)
        Me.cbxcategory.Name = "cbxcategory"
        Me.cbxcategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
        Me.cbxcategory.Size = New System.Drawing.Size(175, 24)
        Me.cbxcategory.TabIndex = 6
        '
        'lblbrand
        '
        Me.lblbrand.AutoSize = True
        Me.lblbrand.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblbrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblbrand.Location = New System.Drawing.Point(220, 140)
        Me.lblbrand.Name = "lblbrand"
        Me.lblbrand.TabIndex = 7
        Me.lblbrand.Text = "BRAND"
        '
        'txtbrand
        '
        Me.txtbrand.Location = New System.Drawing.Point(220, 162)
        Me.txtbrand.Name = "txtbrand"
        Me.txtbrand.Size = New System.Drawing.Size(175, 22)
        Me.txtbrand.TabIndex = 8
        '
        'lblvehicles
        '
        Me.lblvehicles.AutoSize = True
        Me.lblvehicles.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblvehicles.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblvehicles.Location = New System.Drawing.Point(30, 196)
        Me.lblvehicles.Name = "lblvehicles"
        Me.lblvehicles.TabIndex = 9
        Me.lblvehicles.Text = "FITS VEHICLES (MAKE / MODEL / YEAR)"
        '
        'txtvehicles
        '
        Me.txtvehicles.Location = New System.Drawing.Point(30, 218)
        Me.txtvehicles.Name = "txtvehicles"
        Me.txtvehicles.Size = New System.Drawing.Size(365, 22)
        Me.txtvehicles.TabIndex = 10
        '
        'lblbuy
        '
        Me.lblbuy.AutoSize = True
        Me.lblbuy.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblbuy.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblbuy.Location = New System.Drawing.Point(30, 252)
        Me.lblbuy.Name = "lblbuy"
        Me.lblbuy.TabIndex = 11
        Me.lblbuy.Text = "BUY PRICE (KES)"
        '
        'txtbuy
        '
        Me.txtbuy.Location = New System.Drawing.Point(30, 274)
        Me.txtbuy.Name = "txtbuy"
        Me.txtbuy.Size = New System.Drawing.Size(175, 22)
        Me.txtbuy.TabIndex = 12
        '
        'lblsell
        '
        Me.lblsell.AutoSize = True
        Me.lblsell.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsell.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblsell.Location = New System.Drawing.Point(220, 252)
        Me.lblsell.Name = "lblsell"
        Me.lblsell.TabIndex = 13
        Me.lblsell.Text = "SELL PRICE (KES)"
        '
        'txtsell
        '
        Me.txtsell.Location = New System.Drawing.Point(220, 274)
        Me.txtsell.Name = "txtsell"
        Me.txtsell.Size = New System.Drawing.Size(175, 22)
        Me.txtsell.TabIndex = 14
        '
        'lblqty
        '
        Me.lblqty.AutoSize = True
        Me.lblqty.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblqty.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblqty.Location = New System.Drawing.Point(30, 308)
        Me.lblqty.Name = "lblqty"
        Me.lblqty.TabIndex = 15
        Me.lblqty.Text = "OPENING STOCK"
        '
        'txtqty
        '
        Me.txtqty.Location = New System.Drawing.Point(30, 330)
        Me.txtqty.Name = "txtqty"
        Me.txtqty.Size = New System.Drawing.Size(175, 22)
        Me.txtqty.TabIndex = 16
        '
        'lblreorder
        '
        Me.lblreorder.AutoSize = True
        Me.lblreorder.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblreorder.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblreorder.Location = New System.Drawing.Point(220, 308)
        Me.lblreorder.Name = "lblreorder"
        Me.lblreorder.TabIndex = 17
        Me.lblreorder.Text = "REORDER LEVEL"
        '
        'txtreorder
        '
        Me.txtreorder.Location = New System.Drawing.Point(220, 330)
        Me.txtreorder.Name = "txtreorder"
        Me.txtreorder.Size = New System.Drawing.Size(175, 22)
        Me.txtreorder.TabIndex = 18
        '
        'lbllocation
        '
        Me.lbllocation.AutoSize = True
        Me.lbllocation.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbllocation.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lbllocation.Location = New System.Drawing.Point(30, 364)
        Me.lbllocation.Name = "lbllocation"
        Me.lbllocation.TabIndex = 19
        Me.lbllocation.Text = "SHELF / BIN LOCATION"
        '
        'txtlocation
        '
        Me.txtlocation.Location = New System.Drawing.Point(30, 386)
        Me.txtlocation.Name = "txtlocation"
        Me.txtlocation.Size = New System.Drawing.Size(365, 22)
        Me.txtlocation.TabIndex = 20
        '
        'btnsave
        '
        Me.btnsave.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnsave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnsave.FlatAppearance.BorderSize = 0
        Me.btnsave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsave.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsave.ForeColor = System.Drawing.Color.White
        Me.btnsave.Location = New System.Drawing.Point(30, 440)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(76, 36)
        Me.btnsave.TabIndex = 21
        Me.btnsave.Text = "SAVE"
        Me.btnsave.UseVisualStyleBackColor = False
        '
        'btnupdate
        '
        Me.btnupdate.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnupdate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnupdate.FlatAppearance.BorderSize = 0
        Me.btnupdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnupdate.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnupdate.ForeColor = System.Drawing.Color.White
        Me.btnupdate.Location = New System.Drawing.Point(112, 440)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(76, 36)
        Me.btnupdate.TabIndex = 22
        Me.btnupdate.Text = "UPDATE"
        Me.btnupdate.UseVisualStyleBackColor = False
        '
        'btndelete
        '
        Me.btndelete.BackColor = System.Drawing.Color.FromArgb(CType(CType(178, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.btndelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btndelete.FlatAppearance.BorderSize = 0
        Me.btndelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btndelete.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndelete.ForeColor = System.Drawing.Color.White
        Me.btndelete.Location = New System.Drawing.Point(194, 440)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(76, 36)
        Me.btndelete.TabIndex = 23
        Me.btndelete.Text = "DELETE"
        Me.btndelete.UseVisualStyleBackColor = False
        '
        'btnclear
        '
        Me.btnclear.BackColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnclear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnclear.FlatAppearance.BorderSize = 0
        Me.btnclear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclear.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnclear.ForeColor = System.Drawing.Color.White
        Me.btnclear.Location = New System.Drawing.Point(276, 440)
        Me.btnclear.Name = "btnclear"
        Me.btnclear.Size = New System.Drawing.Size(76, 36)
        Me.btnclear.TabIndex = 24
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
        Me.btnclose.Location = New System.Drawing.Point(358, 440)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(76, 36)
        Me.btnclose.TabIndex = 25
        Me.btnclose.Text = "CLOSE"
        Me.btnclose.UseVisualStyleBackColor = False
        '
        'lblsearch
        '
        Me.lblsearch.AutoSize = True
        Me.lblsearch.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblsearch.Location = New System.Drawing.Point(450, 84)
        Me.lblsearch.Name = "lblsearch"
        Me.lblsearch.TabIndex = 26
        Me.lblsearch.Text = "SEARCH (PART NO, NAME, BRAND, VEHICLE)"
        '
        'txtsearch
        '
        Me.txtsearch.Location = New System.Drawing.Point(450, 106)
        Me.txtsearch.Name = "txtsearch"
        Me.txtsearch.Size = New System.Drawing.Size(420, 22)
        Me.txtsearch.TabIndex = 27
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView1.Location = New System.Drawing.Point(450, 144)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colG1_1, Me.colG1_2, Me.colG1_3, Me.colG1_4, Me.colG1_5, Me.colG1_6, Me.colG1_7, Me.colG1_8, Me.colG1_9, Me.colG1_10})
        Me.DataGridView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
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
        Me.DataGridView1.Size = New System.Drawing.Size(700, 486)
        Me.DataGridView1.TabIndex = 28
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
        Me.colG1_2.HeaderText = "Part Name"
        Me.colG1_2.MinimumWidth = 6
        Me.colG1_2.Name = "colG1_2"
        Me.colG1_2.ReadOnly = True
        '
        'colG1_3
        '
        Me.colG1_3.HeaderText = "Category"
        Me.colG1_3.MinimumWidth = 6
        Me.colG1_3.Name = "colG1_3"
        Me.colG1_3.ReadOnly = True
        '
        'colG1_4
        '
        Me.colG1_4.HeaderText = "Brand"
        Me.colG1_4.MinimumWidth = 6
        Me.colG1_4.Name = "colG1_4"
        Me.colG1_4.ReadOnly = True
        '
        'colG1_5
        '
        Me.colG1_5.HeaderText = "Fits"
        Me.colG1_5.MinimumWidth = 6
        Me.colG1_5.Name = "colG1_5"
        Me.colG1_5.ReadOnly = True
        '
        'colG1_6
        '
        Me.colG1_6.HeaderText = "Buy Price"
        Me.colG1_6.MinimumWidth = 6
        Me.colG1_6.Name = "colG1_6"
        Me.colG1_6.ReadOnly = True
        '
        'colG1_7
        '
        Me.colG1_7.HeaderText = "Sell Price"
        Me.colG1_7.MinimumWidth = 6
        Me.colG1_7.Name = "colG1_7"
        Me.colG1_7.ReadOnly = True
        '
        'colG1_8
        '
        Me.colG1_8.HeaderText = "In Stock"
        Me.colG1_8.MinimumWidth = 6
        Me.colG1_8.Name = "colG1_8"
        Me.colG1_8.ReadOnly = True
        '
        'colG1_9
        '
        Me.colG1_9.HeaderText = "Reorder At"
        Me.colG1_9.MinimumWidth = 6
        Me.colG1_9.Name = "colG1_9"
        Me.colG1_9.ReadOnly = True
        '
        'colG1_10
        '
        Me.colG1_10.HeaderText = "Shelf"
        Me.colG1_10.MinimumWidth = 6
        Me.colG1_10.Name = "colG1_10"
        Me.colG1_10.ReadOnly = True
        '
        'Parts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1180, 660)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.txtsearch)
        Me.Controls.Add(Me.lblsearch)
        Me.Controls.Add(Me.btnclose)
        Me.Controls.Add(Me.btnclear)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.btnupdate)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.txtlocation)
        Me.Controls.Add(Me.lbllocation)
        Me.Controls.Add(Me.txtreorder)
        Me.Controls.Add(Me.lblreorder)
        Me.Controls.Add(Me.txtqty)
        Me.Controls.Add(Me.lblqty)
        Me.Controls.Add(Me.txtsell)
        Me.Controls.Add(Me.lblsell)
        Me.Controls.Add(Me.txtbuy)
        Me.Controls.Add(Me.lblbuy)
        Me.Controls.Add(Me.txtvehicles)
        Me.Controls.Add(Me.lblvehicles)
        Me.Controls.Add(Me.txtbrand)
        Me.Controls.Add(Me.lblbrand)
        Me.Controls.Add(Me.cbxcategory)
        Me.Controls.Add(Me.lblcategory)
        Me.Controls.Add(Me.txtname)
        Me.Controls.Add(Me.lblname)
        Me.Controls.Add(Me.txtpartno)
        Me.Controls.Add(Me.lblpartno)
        Me.Controls.Add(Me.pnlHeader)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Parts"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SpareTrack - Parts Catalog"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lbltitle As Label
    Friend WithEvents lblpartno As Label
    Friend WithEvents txtpartno As TextBox
    Friend WithEvents lblname As Label
    Friend WithEvents txtname As TextBox
    Friend WithEvents lblcategory As Label
    Friend WithEvents cbxcategory As ComboBox
    Friend WithEvents lblbrand As Label
    Friend WithEvents txtbrand As TextBox
    Friend WithEvents lblvehicles As Label
    Friend WithEvents txtvehicles As TextBox
    Friend WithEvents lblbuy As Label
    Friend WithEvents txtbuy As TextBox
    Friend WithEvents lblsell As Label
    Friend WithEvents txtsell As TextBox
    Friend WithEvents lblqty As Label
    Friend WithEvents txtqty As TextBox
    Friend WithEvents lblreorder As Label
    Friend WithEvents txtreorder As TextBox
    Friend WithEvents lbllocation As Label
    Friend WithEvents txtlocation As TextBox
    Friend WithEvents btnsave As Button
    Friend WithEvents btnupdate As Button
    Friend WithEvents btndelete As Button
    Friend WithEvents btnclear As Button
    Friend WithEvents btnclose As Button
    Friend WithEvents lblsearch As Label
    Friend WithEvents txtsearch As TextBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend colG1_1 As DataGridViewTextBoxColumn
    Friend colG1_2 As DataGridViewTextBoxColumn
    Friend colG1_3 As DataGridViewTextBoxColumn
    Friend colG1_4 As DataGridViewTextBoxColumn
    Friend colG1_5 As DataGridViewTextBoxColumn
    Friend colG1_6 As DataGridViewTextBoxColumn
    Friend colG1_7 As DataGridViewTextBoxColumn
    Friend colG1_8 As DataGridViewTextBoxColumn
    Friend colG1_9 As DataGridViewTextBoxColumn
    Friend colG1_10 As DataGridViewTextBoxColumn
End Class
