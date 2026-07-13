Imports System.Windows.Forms

Public Class frmSearch
    Dim fn As New clsUserDefinedFunctions

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try

            Dim M As String = String.Empty
            Dim info As String = txtInfo.Text.Trim

            If String.IsNullOrEmpty(info) Then
                M = "Please enter the staff informstion to search for."
                MessageBox.Show(M, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                txtInfo.Focus()
                Exit Sub
            End If

            Dim SQL As String = ""

            If EmployeeStatusStored.Trim.ToUpper = "PERMANENT" Then
                SQL = "SELECT * FROM staff WHERE (TRIM(employment_status)='Permanent') AND ((TRIM(staffid) LIKE '%" + info + "%') OR (TRIM(staffname) LIKE '%" + info + "%') OR (TRIM(dept) LIKE '%" + info + "%') OR (TRIM(cadre) LIKE '%" + info + "%'))"
            ElseIf EmployeeStatusStored.Trim.ToUpper = "NON-PERMANENT" Then
                SQL = "SELECT * FROM staff WHERE (TRIM(employment_status)<>'Permanent') AND ((TRIM(staffid) LIKE '%" + info + "%') OR (TRIM(staffname) LIKE '%" + info + "%') OR (TRIM(dept) LIKE '%" + info + "%') OR (TRIM(cadre) LIKE '%" + info + "%'))"
            ElseIf EmployeeStatusStored.Trim.ToUpper = "ALL" Then
                SQL = "SELECT * FROM staff WHERE ((TRIM(staffid) LIKE '%" + info + "%') OR (TRIM(staffname) LIKE '%" + info + "%') OR (TRIM(dept) LIKE '%" + info + "%') OR (TRIM(cadre) LIKE '%" + info + "%'))"
            End If

            grd.DataSource = Nothing
            Cursor.Current = Cursors.WaitCursor

            Dim bs As New BindingSource

            Dim ds As DataSet = fn.GetData(SQL)

            If Not IsNothing(ds) Then
                If ds.Tables(0).Rows.Count > 0 Then
                    Dim table As DataTable = New DataTable()
                    Dim row As DataRow

                    '//create schema
                    table.Columns.Add("SN", GetType(Integer))
                    table.Columns.Add("STAFF ID", GetType(String))
                    table.Columns.Add("STAFF NAME", GetType(String))
                    table.Columns.Add("STAFF DEPARTMENT", GetType(String))
                    table.Columns.Add("STAFF CADRE", GetType(String))
                    table.Columns.Add("EMPLOYEE STATUS", GetType(String))

                    'Add rows
                    For I As Integer = 0 To ds.Tables(0).Rows.Count - 1
                        row = table.NewRow()

                        row("SN") = I + 1

                        With ds.Tables(0).Rows(I)
                            If Not IsDBNull(.Item("staffid")) Then row("STAFF ID") = .Item("staffid") Else row("STAFF ID") = ""
                            If Not IsDBNull(.Item("staffname")) Then row("STAFF NAME") = .Item("staffname") Else row("STAFF NAME") = ""
                            If Not IsDBNull(.Item("dept")) Then row("STAFF DEPARTMENT") = .Item("dept") Else row("STAFF DEPARTMENT") = ""
                            If Not IsDBNull(.Item("cadre")) Then row("STAFF CADRE") = .Item("cadre") Else row("STAFF CADRE") = ""
                            If Not IsDBNull(.Item("employment_status")) Then row("EMPLOYEE STATUS") = .Item("employment_status") Else row("EMPLOYEE STATUS") = ""

                            table.Rows.Add(row)
                        End With
                    Next I

                    If table.Rows.Count > 0 Then
                        grd.DataSource = table
                        grd.ClearSelection()
                    End If


                    'Format Columns
                    If grd.Columns.Count > 0 Then
                        grd.Columns(0).Width = 65 'SN
                        grd.Columns(1).Width = 110 'STAFF ID
                        grd.Columns(2).Width = 214 'STAFF NAME
                        grd.Columns(3).Width = 205 'STAFF DEPARTMENT
                        grd.Columns(4).Width = 200 'STAFF CADRE
                        grd.Columns(5).Width = 140 'EMPLOYEE STATUS

                        'Microsoft Sans Serif, 8.25pt, style=Bold
                        grd.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                        grd.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

                        grd.DefaultCellStyle.Font = grd.AlternatingRowsDefaultCellStyle.Font

                        grd.RowTemplate.Height = 35 'Set This From The Designer Also
                        grd.RowTemplate.DefaultCellStyle.Padding = New Padding(2)
                    End If
                Else
                    fn.Alert("No Matching Record Found.")
                End If
            Else
                fn.Alert("No Matching Record Found.")
            End If

            Cursor.Current = Cursors.Default

        Catch ex As Exception
            Cursor.Current = Cursors.Default
            fn.AlertError("Search Button Click Error:", ex)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Try
            grd.DataSource = Nothing
            txtInfo.Text = String.Empty
            txtInfo.Focus()
            frmEnroll.SearchName = String.Empty
            frmEnroll.SearchId = String.Empty
            Me.Close()
        Catch ex As Exception
            fn.AlertError("Cancel Button Click Error:", ex)
        End Try
    End Sub

    Private Sub frmSearch_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            tab.Left = (Me.Width - tab.Width) / 2

            If String.IsNullOrEmpty(ComputerIPAddress) Then ComputerIPAddress = fn.GetIPAddress().Trim
            If String.IsNullOrEmpty(ComputerName) Then ComputerName = fn.GetComputerName().Trim

            txtInfo.Focus()
        Catch ex As Exception
            fn.AlertError("Form Load Error:", ex)
        End Try
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        Try
            frmEnroll.SearchId = String.Empty
            frmEnroll.SearchName = String.Empty

            If grd.SelectedRows.Count > 0 Then
                For Each SelectedRow As DataGridViewRow In grd.SelectedRows()
                    frmEnroll.SearchId = SelectedRow.Cells("STAFF ID").Value.ToString
                    frmEnroll.SearchName = SelectedRow.Cells("STAFF NAME").Value.ToString
                Next

                grd.DataSource = Nothing
                txtInfo.Text = String.Empty
                txtInfo.Focus()
                Me.Close()
            Else
                MessageBox.Show("You must select a staff record or you click on CANCEL button to cancel the search.", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                txtInfo.Focus()
                Return
            End If
        Catch ex As Exception
            fn.AlertError("Select Button Click Error:", ex)
        End Try
    End Sub


    Private Sub grd_DoubleClick(sender As Object, e As EventArgs) Handles grd.DoubleClick
        Try
            frmEnroll.SearchId = String.Empty
            frmEnroll.SearchName = String.Empty

            If grd.SelectedRows.Count > 0 Then
                For Each SelectedRow As DataGridViewRow In grd.SelectedRows()
                    frmEnroll.SearchId = SelectedRow.Cells("STAFF ID").Value.ToString
                    frmEnroll.SearchName = SelectedRow.Cells("STAFF NAME").Value.ToString
                Next

                grd.DataSource = Nothing
                txtInfo.Text = String.Empty
                txtInfo.Focus()
                Me.Close()
            Else
                MessageBox.Show("You must select a staff record or you click on CANCEL button to cancel the search.", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                txtInfo.Focus()
                Return
            End If
        Catch ex As Exception
            fn.AlertError("Grid Double Click Click Error:", ex)
        End Try
    End Sub
End Class
