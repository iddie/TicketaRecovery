Imports System.IO
Imports System.Security.Permissions
Imports MySql.Data.MySqlClient
Imports System.Drawing.Printing

Public Class frmMain
    Dim fn As New clsUserDefinedFunctions

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Try
            Application.Exit()
        Catch ex As Exception
            MessageBox.Show("Exit button click error: " + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frmMain_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            Dim M As String = "Are you sure you want to exit the application?"

            If MessageBox.Show(M, "Ticketa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.No Then e.Cancel = True

            CurrentUser.LogOutDate = Format(DateTime.Now, "yyyy-MM-dd h:mm:tt")
            fn.LogDetails("Logged Out Successfully.", "LOGOUT")
        Catch ex As Exception
            MessageBox.Show("Main Form Closing error: " + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            btnTicket.Left = (Me.Width - btnTicket.Width) / 2
            btnEnroll.Left = btnTicket.Left
            btnExit.Left = btnTicket.Left

            'Read ServerAddress
            If File.Exists(DataFolder + "\sipa.add") Then
                ServerAddress = My.Computer.FileSystem.ReadAllText(DataFolder + "\sipa.add")

                If String.IsNullOrEmpty(ServerAddress) Then
                    'Display server Ip form
                    frmServerIP.ShowDialog()
                Else
                    fn.GetParameters()
                    connStr = "Server=" + ServerIP + ";Port=3306;Database=" + DBName + ";Uid=" + DBUsername + ";Pwd=" + DBPwd
                    PixPath = FolderPath
                End If
            Else
                'Display server Ip form
                frmServerIP.ShowDialog()
            End If



        Catch ex As Exception
            MessageBox.Show(ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEnroll_Click(sender As Object, e As EventArgs) Handles btnEnroll.Click
        Try
            frmLogin.ShowDialog()
        Catch ex As Exception
            MessageBox.Show("Load Enroll Form Button Click Error:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnTicket_Click(sender As Object, e As EventArgs) Handles btnTicket.Click
        Try
            frmPrintTicket.Show()
            Me.Hide()
        Catch ex As Exception
            MessageBox.Show("Load Print Ticket Form Button Click Error:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnTestPrinterCode_Click(sender As Object, e As EventArgs) Handles btnTestPrinterCode.Click
        Try
            Dim rdr As MySqlDataReader, SQL As String = ""

            SQL = "SELECT * FROM staff WHERE (TRIM(staffid) = 'FID001')"

            rdr = fn.ExecReader(SQL)

            If rdr.Read Then
                Dim c As New PrintingFormat 'declaring printing format class
                Dim arrWidth() As Integer
                Dim arrFormat() As StringFormat

                Dim fld As String = My.Computer.FileSystem.CurrentDirectory
                Dim Img As Image = Image.FromFile(fld + "\images\fidson.png")
                Dim qr As Image = Image.FromFile(fld + "\0101210001.jpg")



                Printer.NewPrint()

                Printer.Print(Img, 120, 150)

                Printer.Print(" ")

                arrWidth = {100, 100, 100} 'array for column width | array untuk lebar kolom
                arrFormat = {c.MidLeft, c.MidCenter, c.MidCenter} 'array alignment 


                Printer.SetFont("Arial", 14, FontStyle.Bold) 'Setting Font

                arrFormat = {c.MidCenter} 'array alignment 
                arrWidth = {280} 'array for column width

                Printer.Print("MEAL TICKET", arrWidth, arrFormat)

                Printer.Print(".................................................")

                Printer.Print(" ") 'spacing

                arrFormat = {c.MidLeft, c.MidLeft, c.MidLeft} 'array alignment 
                arrWidth = {82, 13, 185} 'array for column width

                'Setting Font
                Printer.SetFont("Arial", 9, FontStyle.Regular)

                Dim TicketNo As String = "0203210001"

                Printer.Print("Ticket No;:;" + TicketNo, arrWidth, arrFormat)

                Printer.Print(" ") 'spacing

                Printer.Print("Date;:;" + Date.Today() + vbTab.ToString() + " @ " + DateAndTime.Now().ToLongTimeString(), arrWidth, arrFormat)

                Printer.Print(" ") 'spacing

                Printer.Print("Staff ID;:;" + rdr("staffid").ToString.Trim.ToUpper, arrWidth, arrFormat)

                Printer.Print(" ") 'spacing

                Printer.Print("Staff Name;:;" + rdr("staffname").ToString.Trim.ToUpper, arrWidth, arrFormat)

                Printer.Print(" ") 'spacing

                Printer.Print("Dept;:;" + rdr("dept").ToString.Trim.ToUpper, arrWidth, arrFormat)

                Printer.Print(" ") 'spacing

                Printer.Print("Cadre;:;" + rdr("cadre").ToString.Trim.ToUpper, arrWidth, arrFormat)

                Printer.Print(" ") 'spacing

                Printer.Print("Ticket Value;:;₦ " + FormatNumber(rdr("ticket_value").ToString.Trim, 2, TriState.False, TriState.False, TriState.True), arrWidth, arrFormat)

                Printer.Print(" ") 'spacing

                

                'Release the job for actual printing
                Printer.DoPrint()
            End If



        Catch ex As Exception
            MessageBox.Show("Test Printer Code Button Click Error:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



End Class

