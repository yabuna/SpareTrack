<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Reports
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
        Me.lblreport = New System.Windows.Forms.Label()
        Me.cbxreport = New System.Windows.Forms.ComboBox()
        Me.lblfrom = New System.Windows.Forms.Label()
        Me.dtpfrom = New System.Windows.Forms.DateTimePicker()
        Me.lblto = New System.Windows.Forms.Label()
        Me.dtpto = New System.Windows.Forms.DateTimePicker()
        Me.btnrun = New System.Windows.Forms.Button()
        Me.btnexport = New System.Windows.Forms.Button()
        Me.btnclose = New System.Windows.Forms.Button()
        Me.lblsummary = New System.Windows.Forms.Label()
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
        Me.lbltitle.Text = "REPORTS"
        '
        'lblreport
        '
        Me.lblreport.AutoSize = True
        Me.lblreport.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblreport.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblreport.Location = New System.Drawing.Point(30, 84)
        Me.lblreport.Name = "lblreport"
        Me.lblreport.TabIndex = 1
        Me.lblreport.Text = "REPORT"
        '
        'cbxreport
        '
        Me.cbxreport.FormattingEnabled = True
        Me.cbxreport.Items.AddRange(New Object() {"Low stock (reorder list)", "Stock valuation", "Sales by date", "Top selling parts", "Stock movements"})
        Me.cbxreport.Location = New System.Drawing.Point(30, 106)
        Me.cbxreport.Name = "cbxreport"
        Me.cbxreport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxreport.Size = New System.Drawing.Size(290, 24)
        Me.cbxreport.TabIndex = 2
        '
        'lblfrom
        '
        Me.lblfrom.AutoSize = True
        Me.lblfrom.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblfrom.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblfrom.Location = New System.Drawing.Point(340, 84)
        Me.lblfrom.Name = "lblfrom"
        Me.lblfrom.TabIndex = 3
        Me.lblfrom.Text = "FROM"
        '
        'dtpfrom
        '
        Me.dtpfrom.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpfrom.Location = New System.Drawing.Point(340, 106)
        Me.dtpfrom.Name = "dtpfrom"
        Me.dtpfrom.Size = New System.Drawing.Size(130, 22)
        Me.dtpfrom.TabIndex = 4
        '
        'lblto
        '
        Me.lblto.AutoSize = True
        Me.lblto.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblto.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.lblto.Location = New System.Drawing.Point(485, 84)
        Me.lblto.Name = "lblto"
        Me.lblto.TabIndex = 5
        Me.lblto.Text = "TO"
        '
        'dtpto
        '
        Me.dtpto.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpto.Location = New System.Drawing.Point(485, 106)
        Me.dtpto.Name = "dtpto"
        Me.dtpto.Size = New System.Drawing.Size(130, 22)
        Me.dtpto.TabIndex = 6
        '
        'btnrun
        '
        Me.btnrun.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnrun.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnrun.FlatAppearance.BorderSize = 0
        Me.btnrun.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnrun.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnrun.ForeColor = System.Drawing.Color.White
        Me.btnrun.Location = New System.Drawing.Point(635, 99)
        Me.btnrun.Name = "btnrun"
        Me.btnrun.Size = New System.Drawing.Size(120, 36)
        Me.btnrun.TabIndex = 7
        Me.btnrun.Text = "RUN REPORT"
        Me.btnrun.UseVisualStyleBackColor = False
        '
        'btnexport
        '
        Me.btnexport.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.btnexport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnexport.FlatAppearance.BorderSize = 0
        Me.btnexport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnexport.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnexport.ForeColor = System.Drawing.Color.White
        Me.btnexport.Location = New System.Drawing.Point(765, 99)
        Me.btnexport.Name = "btnexport"
        Me.btnexport.Size = New System.Drawing.Size(120, 36)
        Me.btnexport.TabIndex = 8
        Me.btnexport.Text = "EXPORT CSV"
        Me.btnexport.UseVisualStyleBackColor = False
        '
        'btnclose
        '
        Me.btnclose.BackColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnclose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnclose.FlatAppearance.BorderSize = 0
        Me.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclose.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnclose.ForeColor = System.Drawing.Color.White
        Me.btnclose.Location = New System.Drawing.Point(1074, 99)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(76, 36)
        Me.btnclose.TabIndex = 9
        Me.btnclose.Text = "CLOSE"
        Me.btnclose.UseVisualStyleBackColor = False
        '
        'lblsummary
        '
        Me.lblsummary.AutoSize = True
        Me.lblsummary.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsummary.ForeColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lblsummary.Location = New System.Drawing.Point(30, 150)
        Me.lblsummary.Name = "lblsummary"
        Me.lblsummary.TabIndex = 10
        Me.lblsummary.Text = ""
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView1.Location = New System.Drawing.Point(30, 184)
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
        Me.DataGridView1.Size = New System.Drawing.Size(1120, 460)
        Me.DataGridView1.TabIndex = 11
        '
        'colG1_1
        '
        Me.colG1_1.HeaderText = "Column 1"
        Me.colG1_1.MinimumWidth = 6
        Me.colG1_1.Name = "colG1_1"
        Me.colG1_1.ReadOnly = True
        '
        'colG1_2
        '
        Me.colG1_2.HeaderText = "Column 2"
        Me.colG1_2.MinimumWidth = 6
        Me.colG1_2.Name = "colG1_2"
        Me.colG1_2.ReadOnly = True
        '
        'colG1_3
        '
        Me.colG1_3.HeaderText = "Column 3"
        Me.colG1_3.MinimumWidth = 6
        Me.colG1_3.Name = "colG1_3"
        Me.colG1_3.ReadOnly = True
        '
        'colG1_4
        '
        Me.colG1_4.HeaderText = "Column 4"
        Me.colG1_4.MinimumWidth = 6
        Me.colG1_4.Name = "colG1_4"
        Me.colG1_4.ReadOnly = True
        '
        'colG1_5
        '
        Me.colG1_5.HeaderText = "Column 5"
        Me.colG1_5.MinimumWidth = 6
        Me.colG1_5.Name = "colG1_5"
        Me.colG1_5.ReadOnly = True
        '
        'Reports
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1180, 680)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.lblsummary)
        Me.Controls.Add(Me.btnclose)
        Me.Controls.Add(Me.btnexport)
        Me.Controls.Add(Me.btnrun)
        Me.Controls.Add(Me.dtpto)
        Me.Controls.Add(Me.lblto)
        Me.Controls.Add(Me.dtpfrom)
        Me.Controls.Add(Me.lblfrom)
        Me.Controls.Add(Me.cbxreport)
        Me.Controls.Add(Me.lblreport)
        Me.Controls.Add(Me.pnlHeader)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Reports"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SpareTrack - Reports"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lbltitle As Label
    Friend WithEvents lblreport As Label
    Friend WithEvents cbxreport As ComboBox
    Friend WithEvents lblfrom As Label
    Friend WithEvents dtpfrom As DateTimePicker
    Friend WithEvents lblto As Label
    Friend WithEvents dtpto As DateTimePicker
    Friend WithEvents btnrun As Button
    Friend WithEvents btnexport As Button
    Friend WithEvents btnclose As Button
    Friend WithEvents lblsummary As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend colG1_1 As DataGridViewTextBoxColumn
    Friend colG1_2 As DataGridViewTextBoxColumn
    Friend colG1_3 As DataGridViewTextBoxColumn
    Friend colG1_4 As DataGridViewTextBoxColumn
    Friend colG1_5 As DataGridViewTextBoxColumn
End Class
