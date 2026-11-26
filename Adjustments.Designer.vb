<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Adjustments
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
        Me.lblpart = New System.Windows.Forms.Label()
        Me.cbxpart = New System.Windows.Forms.ComboBox()
        Me.lblinfo = New System.Windows.Forms.Label()
        Me.lbltype = New System.Windows.Forms.Label()
        Me.cbxtype = New System.Windows.Forms.ComboBox()
        Me.lblqty = New System.Windows.Forms.Label()
        Me.txtqty = New System.Windows.Forms.TextBox()
        Me.lblreason = New System.Windows.Forms.Label()
        Me.cbxreason = New System.Windows.Forms.ComboBox()
        Me.lbldate = New System.Windows.Forms.Label()
        Me.dtpdate = New System.Windows.Forms.DateTimePicker()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.btnclear = New System.Windows.Forms.Button()
        Me.btnclose = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.colG1_1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colG1_5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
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
        Me.lbltitle.Text = "STOCK ADJUSTMENTS"
        '
        'lblpart
        '
        Me.lblpart.AutoSize = True
        Me.lblpart.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblpart.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblpart.Location = New System.Drawing.Point(30, 84)
        Me.lblpart.Name = "lblpart"
        Me.lblpart.TabIndex = 1
        Me.lblpart.Text = "PART"
        '
        'cbxpart
        '
        Me.cbxpart.FormattingEnabled = True
        Me.cbxpart.Location = New System.Drawing.Point(30, 106)
        Me.cbxpart.Name = "cbxpart"
        Me.cbxpart.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxpart.Size = New System.Drawing.Size(330, 24)
        Me.cbxpart.TabIndex = 2
        '
        'lblinfo
        '
        Me.lblinfo.AutoSize = True
        Me.lblinfo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblinfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblinfo.Location = New System.Drawing.Point(30, 136)
        Me.lblinfo.Name = "lblinfo"
        Me.lblinfo.TabIndex = 3
        Me.lblinfo.Text = "Select a part to see its stock level."
        '
        'lbltype
        '
        Me.lbltype.AutoSize = True
        Me.lbltype.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltype.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lbltype.Location = New System.Drawing.Point(30, 164)
        Me.lbltype.Name = "lbltype"
        Me.lbltype.TabIndex = 4
        Me.lbltype.Text = "ADJUSTMENT"
        '
        'cbxtype
        '
        Me.cbxtype.FormattingEnabled = True
        Me.cbxtype.Items.AddRange(New Object() {"Add stock", "Remove stock"})
        Me.cbxtype.Location = New System.Drawing.Point(30, 186)
        Me.cbxtype.Name = "cbxtype"
        Me.cbxtype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxtype.Size = New System.Drawing.Size(160, 24)
        Me.cbxtype.TabIndex = 5
        '
        'lblqty
        '
        Me.lblqty.AutoSize = True
        Me.lblqty.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblqty.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblqty.Location = New System.Drawing.Point(200, 164)
        Me.lblqty.Name = "lblqty"
        Me.lblqty.TabIndex = 6
        Me.lblqty.Text = "QUANTITY"
        '
        'txtqty
        '
        Me.txtqty.Location = New System.Drawing.Point(200, 186)
        Me.txtqty.Name = "txtqty"
        Me.txtqty.Size = New System.Drawing.Size(160, 22)
        Me.txtqty.TabIndex = 7
        '
        'lblreason
        '
        Me.lblreason.AutoSize = True
        Me.lblreason.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblreason.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblreason.Location = New System.Drawing.Point(30, 224)
        Me.lblreason.Name = "lblreason"
        Me.lblreason.TabIndex = 8
        Me.lblreason.Text = "REASON"
        '
        'cbxreason
        '
        Me.cbxreason.FormattingEnabled = True
        Me.cbxreason.Items.AddRange(New Object() {"Stock count correction", "Damaged", "Lost or stolen", "Returned by customer", "Returned to supplier", "Expired or obsolete"})
        Me.cbxreason.Location = New System.Drawing.Point(30, 246)
        Me.cbxreason.Name = "cbxreason"
        Me.cbxreason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
        Me.cbxreason.Size = New System.Drawing.Size(330, 24)
        Me.cbxreason.TabIndex = 9
        '
        'lbldate
        '
        Me.lbldate.AutoSize = True
        Me.lbldate.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lbldate.Location = New System.Drawing.Point(30, 284)
        Me.lbldate.Name = "lbldate"
        Me.lbldate.TabIndex = 10
        Me.lbldate.Text = "DATE"
        '
        'dtpdate
        '
        Me.dtpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpdate.Location = New System.Drawing.Point(30, 306)
        Me.dtpdate.Name = "dtpdate"
        Me.dtpdate.Size = New System.Drawing.Size(330, 22)
        Me.dtpdate.TabIndex = 11
        '
        'btnsave
        '
        Me.btnsave.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnsave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnsave.FlatAppearance.BorderSize = 0
        Me.btnsave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsave.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsave.ForeColor = System.Drawing.Color.White
        Me.btnsave.Location = New System.Drawing.Point(30, 356)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(76, 36)
        Me.btnsave.TabIndex = 12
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
        Me.btnclear.Location = New System.Drawing.Point(114, 356)
        Me.btnclear.Name = "btnclear"
        Me.btnclear.Size = New System.Drawing.Size(76, 36)
        Me.btnclear.TabIndex = 13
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
        Me.btnclose.Location = New System.Drawing.Point(198, 356)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(76, 36)
        Me.btnclose.TabIndex = 14
        Me.btnclose.Text = "CLOSE"
        Me.btnclose.UseVisualStyleBackColor = False
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView1.Location = New System.Drawing.Point(390, 92)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colG1_1, Me.colG1_2, Me.colG1_3, Me.colG1_4, Me.colG1_5})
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
        Me.DataGridView1.Size = New System.Drawing.Size(760, 480)
        Me.DataGridView1.TabIndex = 15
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
        Me.colG1_2.HeaderText = "Part No"
        Me.colG1_2.MinimumWidth = 6
        Me.colG1_2.Name = "colG1_2"
        Me.colG1_2.ReadOnly = True
        '
        'colG1_3
        '
        Me.colG1_3.HeaderText = "Part"
        Me.colG1_3.MinimumWidth = 6
        Me.colG1_3.Name = "colG1_3"
        Me.colG1_3.ReadOnly = True
        '
        'colG1_4
        '
        Me.colG1_4.HeaderText = "Change"
        Me.colG1_4.MinimumWidth = 6
        Me.colG1_4.Name = "colG1_4"
        Me.colG1_4.ReadOnly = True
        '
        'colG1_5
        '
        Me.colG1_5.HeaderText = "Reason"
        Me.colG1_5.MinimumWidth = 6
        Me.colG1_5.Name = "colG1_5"
        Me.colG1_5.ReadOnly = True
        '
        'Adjustments
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1180, 600)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.btnclose)
        Me.Controls.Add(Me.btnclear)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.dtpdate)
        Me.Controls.Add(Me.lbldate)
        Me.Controls.Add(Me.cbxreason)
        Me.Controls.Add(Me.lblreason)
        Me.Controls.Add(Me.txtqty)
        Me.Controls.Add(Me.lblqty)
        Me.Controls.Add(Me.cbxtype)
        Me.Controls.Add(Me.lbltype)
        Me.Controls.Add(Me.lblinfo)
        Me.Controls.Add(Me.cbxpart)
        Me.Controls.Add(Me.lblpart)
        Me.Controls.Add(Me.pnlHeader)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Adjustments"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SpareTrack - Stock Adjustments"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lbltitle As Label
    Friend WithEvents lblpart As Label
    Friend WithEvents cbxpart As ComboBox
    Friend WithEvents lblinfo As Label
    Friend WithEvents lbltype As Label
    Friend WithEvents cbxtype As ComboBox
    Friend WithEvents lblqty As Label
    Friend WithEvents txtqty As TextBox
    Friend WithEvents lblreason As Label
    Friend WithEvents cbxreason As ComboBox
    Friend WithEvents lbldate As Label
    Friend WithEvents dtpdate As DateTimePicker
    Friend WithEvents btnsave As Button
    Friend WithEvents btnclear As Button
    Friend WithEvents btnclose As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend colG1_1 As DataGridViewTextBoxColumn
    Friend colG1_2 As DataGridViewTextBoxColumn
    Friend colG1_3 As DataGridViewTextBoxColumn
    Friend colG1_4 As DataGridViewTextBoxColumn
    Friend colG1_5 As DataGridViewTextBoxColumn
End Class
