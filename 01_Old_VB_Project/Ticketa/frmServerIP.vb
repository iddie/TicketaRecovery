Imports System.Windows.Forms
Imports System.Text.RegularExpressions
Imports System.Net
Imports System.IO

Public Class frmServerIP
    Dim fn As New clsUserDefinedFunctions

    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        Try
            'Me.DialogResult = System.Windows.Forms.DialogResult.OK
            Dim ip As String = Join(txtIP.IP, ".").Replace(" ", "").Trim
            Dim db As String = txtDBName.Text.Trim
            Dim un As String = txtUsername.Text.Trim
            Dim pw As String = txtPwd.Text

            If String.IsNullOrEmpty(ip) Then
                fn.Alert("Server IP address field must not be blank. Please enter a valid server IP address")
                txtIP.Focus()
                Return
            End If

            If ip = "..." Then
                fn.Alert("Server IP address field must not be blank. Please enter a valid server IP address")
                txtIP.Focus()
                Return
            End If

            Dim ipa As IPAddress = IPAddress.Parse(ip)

            If Not IPAddress.TryParse(ip, ipa) Then
                fn.Alert(ip + " is not a Valid IP Address!")
                txtIP.Focus()
                Return
            End If

            'Username
            If String.IsNullOrEmpty(un) Then
                fn.Alert("Desktop database username must not be blank.")
                txtUsername.Focus()
                Return
            End If

            If (IsNumeric(un)) Then
                fn.Alert("Database username MUST NOT be a number. Current entry <b>'+un+'</b> is not valid.")
                txtUsername.Focus()
                Return
            End If

            'Password

            'Save
            If File.Exists(DataFolder + "\sipa.add") Then
                My.Computer.FileSystem.WriteAllText(DataFolder + "\sipa.add", "", False) 'Clear existing table
            End If

            Dim enc_ip As String = Encrypt("SERVERIP^" + ip)
            Dim enc_db As String = Encrypt("DBNAME^" + db)
            Dim enc_un As String = Encrypt("DESKTOP_DBUNAME^" + un)
            Dim enc_pw As String = Encrypt("DESKTOP_DBPWD^" + pw)

            My.Computer.FileSystem.WriteAllText(DataFolder + "\sipa.add", enc_ip, False)
            My.Computer.FileSystem.WriteAllText(DataFolder + "\sipa.add", vbCrLf + enc_db, True)
            My.Computer.FileSystem.WriteAllText(DataFolder + "\sipa.add", vbCrLf + enc_un, True)
            My.Computer.FileSystem.WriteAllText(DataFolder + "\sipa.add", vbCrLf + enc_pw, True)

            ServerAddress = ip
            DBName_Local = db
            DBUsername_Local = un
            DBPwd_Local = pw

            fn.Alert("Desktop settings was saved successfully.")

            frmPrintTicket.Show()
            Me.Close()
        Catch ex As Exception
            fn.Alert(ex.Message)
        End Try
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Try
            'Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
            ForceClose = True
            Application.Exit()
        Catch ex As Exception
            fn.AlertError("Cancel Button Click Error:", ex)
        End Try
    End Sub

    Private Sub frmServerIP_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try

            If (String.IsNullOrEmpty(ServerAddress)) Then
                ForceClose = True
                Application.Exit()
            End If
        Catch ex As Exception
            fn.AlertError("Form Closing Error:", ex)
        End Try
    End Sub

    Private Sub frmServerIP_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            lblIP.Left = (Me.Width - lblIP.Width) / 2 : txtIP.Left = (Me.Width - txtIP.Width) / 2
            lblDBName.Left = (Me.Width - lblDBName.Width) / 2 : txtDBName.Left = (Me.Width - txtDBName.Width) / 2
            lblUsername.Left = (Me.Width - lblUsername.Width) / 2 : txtUsername.Left = (Me.Width - txtUsername.Width) / 2
            lblPwd.Left = (Me.Width - lblPwd.Width) / 2 : txtPwd.Left = (Me.Width - txtPwd.Width) / 2

            ComputerIPAddress = fn.GetIPAddress().Trim
            ComputerName = fn.GetComputerName().Trim
            DesktopId = ""
            EmployeeStatusStored = ""

            txtDBName.Text = "ticketadb"
            tab.Left = (Me.Width - tab.Width) / 2

            If Not Directory.Exists(DataFolder) Then Directory.CreateDirectory(DataFolder) '

            If File.Exists(DataFolder + "\sipa.add") Then
                'File.Delete(DataFolder + "\sipa.add")
                'ServerAddress = My.Computer.FileSystem.ReadAllText(DataFolder + "\sipa.add")

                fn.GetLocalParameters(DataFolder + "\sipa.add")

                'If Not String.IsNullOrEmpty(ServerAddress) Then ServerAddress = Decrypt(ServerAddress)
            Else
                ServerAddress = ""
                ServerIP = ""
                ComputerName = ""
                ComputerIPAddress = ""
                DesktopId = ""
                EmployeeStatusStored = ""
                DBUsername_Local = ""
                DBPwd_Local = ""
                DBName = ""
            End If

            If (Not String.IsNullOrEmpty(ServerAddress)) And (Not String.IsNullOrEmpty(DBName)) And (Not String.IsNullOrEmpty(DBUsername_Local)) Then
                frmPrintTicket.Show()
                Me.Close()
            End If
        Catch ex As Exception
            fn.AlertError("Form Load Error:", ex)
        End Try
    End Sub

    Private Sub txtIP_KeyDown(sender As Object, e As KeyEventArgs)
        Try
            If Not Char.IsDigit(Chr(e.KeyValue)) Then
                If (e.KeyCode <> 17) And (e.KeyCode <> 18) And (e.KeyCode <> 190) And (e.KeyCode <> 110) And (e.KeyCode <> Keys.Back) And (e.KeyCode <> Keys.Delete) And (e.KeyCode <> Keys.Down) And (e.KeyCode <> Keys.Up) And (e.KeyCode <> Keys.Left) And (e.KeyCode <> Keys.Right) Then
                    fn.Beep()
                    e.SuppressKeyPress = True
                Else
                    If (e.KeyCode = 48) Or (e.KeyCode = 49) Or (e.KeyCode = 50) Or (e.KeyCode = 51) Or (e.KeyCode = 52) Or (e.KeyCode = 53) Or (e.KeyCode = 54) Or (e.KeyCode = 55) Or (e.KeyCode = 56) Or (e.KeyCode = 57) Or (e.KeyCode = 188) Or (e.KeyCode = 189) Or (e.KeyCode = 192) Then

                    End If
                End If
            End If
            'fn.Alert(e.KeyCode)
        Catch ex As Exception
            fn.AlertError("Text 1 KeyDown Error:", ex)
        End Try
    End Sub


End Class
