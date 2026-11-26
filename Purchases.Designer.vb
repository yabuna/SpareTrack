<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Purchases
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
        Me.lblsupplier = New System.Windows.Forms.Label()
        Me.cbxsupplier = New System.Windows.Forms.ComboBox()
        Me.lblpart = New System.Windows.Forms.Label()
        Me.cbxpart = New System.Windows.Forms.ComboBox()
        Me.lblinfo = New System.Windows.Forms.Label()
        Me.lblinvoice = New System.Windows.Forms.Label()
        Me.txtinvoice = New System.Windows.Forms.TextBox()
        Me.lblcost = New System.Windows.Forms.Label()
        Me.txtcost = New System.Windows.Forms.TextBox()
        Me.lblqty = New System.Windows.Forms.Label()
        Me.txtqty = New System.Windows.Forms.TextBox()
        Me.lbldate = New System.Windows.Forms.Label()
        Me.dtpdate = New System.Windows.Forms.DateTimePicker()
        Me.chbupdatecost = New System.Windows.Forms.CheckBox()
        Me.lbltotalvalue = New System.Windows.Forms.Label()
        Me.btntotal = New System.Windows.Forms.Button()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.btnclear = New System.Windows.Forms.Button()
        Me.btnclose = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.colG1_1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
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
        Me.lbltitle.Text = "PURCHASES - STOCK IN"
        '
        'lblsupplier
        '
        Me.lblsupplier.AutoSize = True
        Me.lblsupplier.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsupplier.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblsupplier.Location = New System.Drawing.Point(30, 84)
        Me.lblsupplier.Name = "lblsupplier"
        Me.lblsupplier.TabIndex = 1
        Me.lblsupplier.Text = "SUPPLIER"
        '
        'cbxsupplier
        '
        Me.cbxsupplier.FormattingEnabled = True
        Me.cbxsupplier.Location = New System.Drawing.Point(30, 106)
        Me.cbxsupplier.Name = "cbxsupplier"
        Me.cbxsupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxsupplier.Size = New System.Drawing.Size(330, 24)
        Me.cbxsupplier.TabIndex = 2
        '
        'lblpart
        '
        Me.lblpart.AutoSize = True
        Me.lblpart.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblpart.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblpart.Location = New System.Drawing.Point(30, 144)
        Me.lblpart.Name = "lblpart"
        Me.lblpart.TabIndex = 3
        Me.lblpart.Text = "PART"
        '
        'cbxpart
        '
        Me.cbxpart.FormattingEnabled = True
        Me.cbxpart.Location = New System.Drawing.Point(30, 166)
        Me.cbxpart.Name = "cbxpart"
        Me.cbxpart.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxpart.Size = New System.Drawing.Size(330, 24)
        Me.cbxpart.TabIndex = 4
        '
        'lblinfo
        '
        Me.lblinfo.AutoSize = True
        Me.lblinfo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblinfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblinfo.Location = New System.Drawing.Point(30, 196)
        Me.lblinfo.Name = "lblinfo"
        Me.lblinfo.TabIndex = 5
        Me.lblinfo.Text = "Select a part to see its stock level."
        '
        'lblinvoice
        '
        Me.lblinvoice.AutoSize = True
        Me.lblinvoice.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblinvoice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblinvoice.Location = New System.Drawing.Point(30, 224)
        Me.lblinvoice.Name = "lblinvoice"
        Me.lblinvoice.TabIndex = 6
        Me.lblinvoice.Text = "SUPPLIER INVOICE NO (OPTIONAL)"
        '
        'txtinvoice
        '
        Me.txtinvoice.Location = New System.Drawing.Point(30, 246)
        Me.txtinvoice.Name = "txtinvoice"
        Me.txtinvoice.Size = New System.Drawing.Size(330, 22)
        Me.txtinvoice.TabIndex = 7
        '
        'lblcost
        '
        Me.lblcost.AutoSize = True
        Me.lblcost.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcost.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblcost.Location = New System.Drawing.Point(30, 284)
        Me.lblcost.Name = "lblcost"
        Me.lblcost.TabIndex = 8
        Me.lblcost.Text = "UNIT COST (KES)"
        '
        'txtcost
        '
        Me.txtcost.Location = New System.Drawing.Point(30, 306)
        Me.txtcost.Name = "txtcost"
        Me.txtcost.Size = New System.Drawing.Size(160, 22)
        Me.txtcost.TabIndex = 9
        '
        'lblqty
        '
        Me.lblqty.AutoSize = True
        Me.lblqty.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblqty.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblqty.Location = New System.Drawing.Point(200, 284)
        Me.lblqty.Name = "lblqty"
        Me.lblqty.TabIndex = 10
        Me.lblqty.Text = "QUANTITY RECEIVED"
        '
        'txtqty
        '
        Me.txtqty.Location = New System.Drawing.Point(200, 306)
        Me.txtqty.Name = "txtqty"
        Me.txtqty.Size = New System.Drawing.Size(160, 22)
        Me.txtqty.TabIndex = 11
        '
        'lbldate
        '
        Me.lbldate.AutoSize = True
        Me.lbldate.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lbldate.Location = New System.Drawing.Point(30, 344)
        Me.lbldate.Name = "lbldate"
        Me.lbldate.TabIndex = 12
        Me.lbldate.Text = "DATE RECEIVED"
        '
        'dtpdate
        '
        Me.dtpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpdate.Location = New System.Drawing.Point(30, 366)
        Me.dtpdate.Name = "dtpdate"
        Me.dtpdate.Size = New System.Drawing.Size(330, 22)
        Me.dtpdate.TabIndex = 13
        '
        'chbupdatecost
        '
        Me.chbupdatecost.AutoSize = True
        Me.chbupdatecost.Location = New System.Drawing.Point(30, 402)
        Me.chbupdatecost.Name = "chbupdatecost"
        Me.chbupdatecost.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.chbupdatecost.Checked = True
        Me.chbupdatecost.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chbupdatecost.Size = New System.Drawing.Size(160, 20)
        Me.chbupdatecost.TabIndex = 14
        Me.chbupdatecost.Text = "Update the part's buy price to this unit cost"
        Me.chbupdatecost.UseVisualStyleBackColor = True
        '
        'lbltotalvalue
        '
        Me.lbltotalvalue.AutoSize = True
        Me.lbltotalvalue.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltotalvalue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lbltotalvalue.Location = New System.Drawing.Point(30, 436)
        Me.lbltotalvalue.Name = "lbltotalvalue"
        Me.lbltotalvalue.TabIndex = 15
        Me.lbltotalvalue.Text = "TOTAL: KES 0.00"
        '
        'btntotal
        '
        Me.btntotal.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btntotal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btntotal.FlatAppearance.BorderSize = 0
        Me.btntotal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btntotal.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btntotal.ForeColor = System.Drawing.Color.White
        Me.btntotal.Location = New System.Drawing.Point(30, 486)
        Me.btntotal.Name = "btntotal"
        Me.btntotal.Size = New System.Drawing.Size(76, 36)
        Me.btntotal.TabIndex = 16
        Me.btntotal.Text = "TOTAL"
        Me.btntotal.UseVisualStyleBackColor = False
        '
        'btnsave
        '
        Me.btnsave.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnsave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnsave.FlatAppearance.BorderSize = 0
        Me.btnsave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsave.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsave.ForeColor = System.Drawing.Color.White
        Me.btnsave.Location = New System.Drawing.Point(114, 486)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(76, 36)
        Me.btnsave.TabIndex = 17
        Me.btnsave.Text = "SAVE"
        Me.btnsave.UseVisualStyleBackColor = False
        '
        'btnclear
        '
        Me.btnclear.BackColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnclear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnclear.FlatAppearance.BorderSize = 0
        Me.btnclear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclear.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnclear.ForeColor = System.Drawing.Color.White
        Me.btnclear.Location = New System.Drawing.Point(198, 486)
        Me.btnclear.Name = "btnclear"
        Me.btnclear.Size = New System.Drawing.Size(76, 36)
        Me.btnclear.TabIndex = 18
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
        Me.btnclose.Location = New System.Drawing.Point(282, 486)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(76, 36)
        Me.btnclose.TabIndex = 19
        Me.btnclose.Text = "CLOSE"
        Me.btnclose.UseVisualStyleBackColor = False
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView1.Location = New System.Drawing.Point(390, 92)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colG1_1, Me.colG1_2, Me.colG1_3, Me.colG1_4, Me.colG1_5, Me.colG1_6, Me.colG1_7, Me.colG1_8})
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
        Me.DataGridView1.Size = New System.Drawing.Size(760, 520)
        Me.DataGridView1.TabIndex = 20
        '
        'colG1_1
        '
        Me.colG1_1.HeaderText = "Date"
        Me.colG1_1.MinimumWidth = 6
        Me.colG1_1.Name = "colG1_1"
        Me.colG1_1.ReadOnly = True
        '
        'colG1_2
        '
        Me.colG1_2.HeaderText = "Supplier"
        Me.colG1_2.MinimumWidth = 6
        Me.colG1_2.Name = "colG1_2"
        Me.colG1_2.ReadOnly = True
        '
        'colG1_3
        '
        Me.colG1_3.HeaderText = "Part No"
        Me.colG1_3.MinimumWidth = 6
        Me.colG1_3.Name = "colG1_3"
        Me.colG1_3.ReadOnly = True
        '
        'colG1_4
        '
        Me.colG1_4.HeaderText = "Part"
        Me.colG1_4.MinimumWidth = 6
        Me.colG1_4.Name = "colG1_4"
        Me.colG1_4.ReadOnly = True
        '
        'colG1_5
        '
        Me.colG1_5.HeaderText = "Qty"
        Me.colG1_5.MinimumWidth = 6
        Me.colG1_5.Name = "colG1_5"
        Me.colG1_5.ReadOnly = True
        '
        'colG1_6
        '
        Me.colG1_6.HeaderText = "Unit Cost"
        Me.colG1_6.MinimumWidth = 6
        Me.colG1_6.Name = "colG1_6"
        Me.colG1_6.ReadOnly = True
        '
        'colG1_7
        '
        Me.colG1_7.HeaderText = "Total (KES)"
        Me.colG1_7.MinimumWidth = 6
        Me.colG1_7.Name = "colG1_7"
        Me.colG1_7.ReadOnly = True
        '
        'colG1_8
        '
        Me.colG1_8.HeaderText = "Invoice"
        Me.colG1_8.MinimumWidth = 6
        Me.colG1_8.Name = "colG1_8"
        Me.colG1_8.ReadOnly = True
        '
        'Purchases
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1180, 640)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.btnclose)
        Me.Controls.Add(Me.btnclear)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.btntotal)
        Me.Controls.Add(Me.lbltotalvalue)
        Me.Controls.Add(Me.chbupdatecost)
        Me.Controls.Add(Me.dtpdate)
        Me.Controls.Add(Me.lbldate)
        Me.Controls.Add(Me.txtqty)
        Me.Controls.Add(Me.lblqty)
        Me.Controls.Add(Me.txtcost)
        Me.Controls.Add(Me.lblcost)
        Me.Controls.Add(Me.txtinvoice)
        Me.Controls.Add(Me.lblinvoice)
        Me.Controls.Add(Me.lblinfo)
        Me.Controls.Add(Me.cbxpart)
        Me.Controls.Add(Me.lblpart)
        Me.Controls.Add(Me.cbxsupplier)
        Me.Controls.Add(Me.lblsupplier)
        Me.Controls.Add(Me.pnlHeader)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Purchases"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SpareTrack - Purchases (Stock In)"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lbltitle As Label
    Friend WithEvents lblsupplier As Label
    Friend WithEvents cbxsupplier As ComboBox
    Friend WithEvents lblpart As Label
    Friend WithEvents cbxpart As ComboBox
    Friend WithEvents lblinfo As Label
    Friend WithEvents lblinvoice As Label
    Friend WithEvents txtinvoice As TextBox
    Friend WithEvents lblcost As Label
    Friend WithEvents txtcost As TextBox
    Friend WithEvents lblqty As Label
    Friend WithEvents txtqty As TextBox
    Friend WithEvents lbldate As Label
    Friend WithEvents dtpdate As DateTimePicker
    Friend WithEvents chbupdatecost As CheckBox
    Friend WithEvents lbltotalvalue As Label
    Friend WithEvents btntotal As Button
    Friend WithEvents btnsave As Button
    Friend WithEvents btnclear As Button
    Friend WithEvents btnclose As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend colG1_1 As DataGridViewTextBoxColumn
    Friend colG1_2 As DataGridViewTextBoxColumn
    Friend colG1_3 As DataGridViewTextBoxColumn
    Friend colG1_4 As DataGridViewTextBoxColumn
    Friend colG1_5 As DataGridViewTextBoxColumn
    Friend colG1_6 As DataGridViewTextBoxColumn
    Friend colG1_7 As DataGridViewTextBoxColumn
    Friend colG1_8 As DataGridViewTextBoxColumn
End Class
