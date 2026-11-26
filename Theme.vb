Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Shared look and feel for every SpareTrack screen.</summary>
Friend Module Theme
    Friend ReadOnly Primary As Color = Color.FromArgb(26, 82, 138)
    Friend ReadOnly PrimaryDark As Color = Color.FromArgb(16, 58, 100)
    Friend ReadOnly Surface As Color = Color.FromArgb(244, 247, 250)
    Friend ReadOnly TextDark As Color = Color.FromArgb(33, 43, 54)
    Friend ReadOnly TextMuted As Color = Color.FromArgb(84, 98, 112)
    Friend ReadOnly Neutral As Color = Color.FromArgb(96, 112, 128)
    Friend ReadOnly Danger As Color = Color.FromArgb(178, 52, 52)
    Friend ReadOnly Amber As Color = Color.FromArgb(214, 131, 18)
    Friend ReadOnly RowAlt As Color = Color.FromArgb(234, 241, 248)

    Friend Sub Apply(ByVal f As Form)
        f.BackColor = Surface
        f.ForeColor = TextDark
        f.StartPosition = FormStartPosition.CenterScreen
        f.FormBorderStyle = FormBorderStyle.FixedSingle
        f.MaximizeBox = False
        StyleControls(f.Controls)
    End Sub

    Private Sub StyleControls(ByVal items As Control.ControlCollection)
        For Each c As Control In items
            If TypeOf c Is Panel AndAlso c.Name = "pnlHeader" Then
                c.BackColor = Primary
            ElseIf TypeOf c Is Label Then
                If c.Parent IsNot Nothing AndAlso c.Parent.Name = "pnlHeader" Then
                    c.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
                    c.ForeColor = Color.White
                    c.BackColor = Color.Transparent
                Else
                    c.Font = New Font("Segoe UI Semibold", 9.5F)
                    c.ForeColor = TextMuted
                End If
            ElseIf TypeOf c Is Button Then
                Dim b As Button = DirectCast(c, Button)
                b.FlatStyle = FlatStyle.Flat
                b.FlatAppearance.BorderSize = 0
                b.UseVisualStyleBackColor = False
                b.Cursor = Cursors.Hand
                b.Font = New Font("Segoe UI Semibold", 9.5F)
                b.ForeColor = Color.White
                If b.Name = "btnclose" OrElse b.Name = "btnclear" OrElse b.Name = "btnremove" Then
                    b.BackColor = Neutral
                ElseIf b.Name = "btndelete" Then
                    b.BackColor = Danger
                Else
                    b.BackColor = Primary
                End If
            ElseIf TypeOf c Is CheckBox Then
                c.ForeColor = TextDark
            ElseIf TypeOf c Is DataGridView AndAlso c.Name.StartsWith("DataGridView") Then
                StyleGrid(DirectCast(c, DataGridView))
            End If
            If c.HasChildren Then StyleControls(c.Controls)
        Next
    End Sub

    Private Sub StyleGrid(ByVal g As DataGridView)
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        g.BackgroundColor = Color.White
        g.BorderStyle = BorderStyle.None
        g.EnableHeadersVisualStyles = False
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        g.ColumnHeadersDefaultCellStyle.BackColor = Primary
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        g.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 9.5F)
        g.ColumnHeadersHeight = 34
        g.DefaultCellStyle.SelectionBackColor = PrimaryDark
        g.DefaultCellStyle.SelectionForeColor = Color.White
        g.AlternatingRowsDefaultCellStyle.BackColor = RowAlt
        g.GridColor = Color.FromArgb(220, 228, 232)
        g.RowHeadersVisible = False
    End Sub
End Module
