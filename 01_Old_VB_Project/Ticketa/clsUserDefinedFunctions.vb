Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Net
Imports System.Text.RegularExpressions

Public Class clsUserDefinedFunctions

    Public Function GetDesktopDetails(IP As String) As String
        DesktopId = ""
        EmployeeStatusStored = ""

        'Checkif there is staff record
        Dim rdr As MySqlDataReader, SQL As String

        SQL = "SELECT * FROM desktop_info"

        Using connection As New MySqlConnection(connStr_Local)
            connection.Open()

            Dim myCommand As New MySqlCommand()
            myCommand = New MySqlCommand(SQL, connection)
            rdr = myCommand.ExecuteReader

            If rdr.HasRows Then
                Dim line As String, dec As String, tp As String()

                While rdr.Read()
                    If Not IsDBNull(rdr("parameters")) Then
                        If Not String.IsNullOrEmpty(rdr("parameters")) Then
                            line = rdr("parameters").ToString.Trim

                            dec = Decrypt(line)
                            tp = dec.Split("^")

                            If tp(0).Trim.ToUpper = "DESKTOP" Then
                                Dim Nm As String = tp(1)
                                Dim DesktopIP As String = tp(2)
                                Dim Did As String = tp(3)
                                Dim Sta As String = tp(4)

                                If (ComputerName.Trim.ToUpper = Nm.Trim.ToUpper) Or (IP.Trim = DesktopIP.Trim) Then
                                    DesktopId = Did
                                    EmployeeStatusStored = Sta
                                End If

                                Exit While
                            End If
                        End If
                    End If
                End While
            End If
        End Using

        Return DesktopId
    End Function

    Public Sub Beep()
        Dim sp As New System.Media.SoundPlayer(My.Resources.beep)
        sp.Play()
        sp.Dispose()
    End Sub

    Public Function TestDatabaseConnection(Constr As String) As Boolean
        Dim connection As New MySqlConnection(Constr)

        Try
            connection.Open()
        Catch ex As Exception
            Return False
        Finally
            connection.Close()
        End Try

        Return True
    End Function

    Public Function PingComputer(IP As String) As Boolean
        If My.Computer.Network.Ping(IP) Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function MessageTimeOut(sMessage As String, sTitle As String, iSeconds As Integer) As Boolean
        Dim Shell
        Shell = CreateObject("WScript.Shell")
        Shell.Run("mshta.exe vbscript:close(CreateObject(""WScript.shell"").Popup(""" & sMessage & """, " & iSeconds & ", """ & sTitle & """))")
        MessageTimeOut = True
    End Function

    Public Sub SynchronizeDatabase()
        Dim rdr As MySqlDataReader, SQL As String = String.Empty, ids As List(Of Integer) = New List(Of Integer)
        Dim rdr_desktop As MySqlDataReader, SQL_desktop As String = String.Empty
        Dim Cname As String = GetComputerName().Trim
        Dim Cip As String = GetIPAddress().Trim
        Dim Dt As String = Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss")

        If String.IsNullOrEmpty(ComputerIPAddress) Then ComputerIPAddress = Cip
        If String.IsNullOrEmpty(ComputerName) Then ComputerName = Cname

        Using connection As New MySqlConnection(connStr) 'Connect to remote db
            connection.Open()

            'Check for records to pull from staff
            If EmployeeStatusStored.Trim.ToUpper = "PERMANENT" Then 'Permanent
                SQL = "SELECT * FROM staff WHERE (TRIM(employment_status)='Permanent')"
            ElseIf EmployeeStatusStored.Trim.ToUpper = "NON-PERMANENT" Then 'Non-Permanent
                SQL = "SELECT * FROM staff WHERE (TRIM(employment_status)<>'Permanent')"
            ElseIf EmployeeStatusStored.Trim.ToUpper = "ALL" Then
                SQL = "SELECT * FROM staff"
            End If

            Dim myCommand As New MySqlCommand(SQL, connection)
            rdr = myCommand.ExecuteReader

            If rdr.HasRows Then
                Dim staffid As String = "", staffname As String = "", cadre As String = "", dept As String = "", mgt_contribute As String = ""
                Dim staff_contribute As String = "", ticket_value As String = "", employment_status As String = "", accountstatus As String = ""
                Dim right_thumb As String = "", right_index As String = "", left_thumb As String = "", left_index As String = ""
                Dim inserted_date As String = "", rid As String = ""

                While rdr.Read()
                    staffid = "" : staffname = "" : cadre = "" : dept = "" : mgt_contribute = "" : staff_contribute = "" : ticket_value = ""
                    employment_status = "" : accountstatus = "" : right_thumb = "" : right_index = "" : left_thumb = "" : left_index = ""
                    inserted_date = "" : rid = ""

                    'staffid, staffname, cadre, dept, mgt_contribute, staff_contribute, ticket_value, employment_status, accountstatus
                    'right_thumb, right_index, left_thumb, left_index, inserted_date,  id

                    If Not IsDBNull(rdr("staffid")) Then staffid = rdr("staffid").ToString.Trim
                    If Not IsDBNull(rdr("staffname")) Then staffname = rdr("staffname").ToString.Trim
                    If Not IsDBNull(rdr("cadre")) Then cadre = rdr("cadre").ToString.Trim
                    If Not IsDBNull(rdr("dept")) Then dept = rdr("dept").ToString.Trim
                    If Not IsDBNull(rdr("mgt_contribute")) Then mgt_contribute = rdr("mgt_contribute").ToString.Trim
                    If Not IsDBNull(rdr("staff_contribute")) Then staff_contribute = rdr("staff_contribute").ToString.Trim
                    If Not IsDBNull(rdr("ticket_value")) Then ticket_value = rdr("ticket_value").ToString.Trim
                    If Not IsDBNull(rdr("employment_status")) Then employment_status = rdr("employment_status").ToString.Trim
                    If Not IsDBNull(rdr("accountstatus")) Then accountstatus = rdr("accountstatus").ToString.Trim
                    If Not IsDBNull(rdr("right_thumb")) Then right_thumb = rdr("right_thumb").ToString.Trim
                    If Not IsDBNull(rdr("right_index")) Then right_index = rdr("right_index").ToString.Trim
                    If Not IsDBNull(rdr("left_thumb")) Then left_thumb = rdr("left_thumb").ToString.Trim
                    If Not IsDBNull(rdr("left_index")) Then left_index = rdr("left_index").ToString.Trim
                    If Not IsDBNull(rdr("inserted_date")) Then inserted_date = rdr("inserted_date").ToString.Trim
                    If Not IsDBNull(rdr("id")) Then rid = rdr("id").ToString.Trim


                    'Insert into local (desktop) database
                    Using conn_desktop As New MySqlConnection(connStr_Local) 'Connect to remote db
                        conn_desktop.Open()

                        SQL_desktop = "SELECT * FROM staff WHERE TRIM(staffid) ='" + staffid.Trim + "'"

                        Dim myCommand_desktop As New MySqlCommand(SQL_desktop, conn_desktop)
                        rdr_desktop = myCommand_desktop.ExecuteReader

                        If rdr_desktop.HasRows Then 'Update
                            rdr_desktop.Close()

                            SQL_desktop = "UPDATE staff SET staffid='" + staffid + "',staffname='" + staffname + "',cadre='" + cadre + "',dept='" + dept +
                                "',mgt_contribute=" + mgt_contribute + ",staff_contribute=" + staff_contribute + ",ticket_value=" + ticket_value +
                                ",employment_status='" + employment_status + "',accountstatus=" + accountstatus + ",right_thumb='" + right_thumb +
                                "',right_index='" + right_index + "',left_thumb='" + left_thumb + "',left_index='" + left_index +
                                "',inserted_date='" + inserted_date + "' WHERE TRIM(staffid) ='" + staffid + "'"

                            myCommand_desktop = New MySqlCommand(SQL_desktop, conn_desktop)
                            myCommand_desktop.CommandType = CommandType.Text
                            myCommand_desktop.ExecuteNonQuery()
                        Else 'Insert
                            rdr_desktop.Close()

                            SQL_desktop = "INSERT INTO staff(staffid,staffname,cadre,dept,mgt_contribute,staff_contribute,ticket_value,employment_status,accountstatus,right_thumb,right_index,left_thumb,left_index,inserted_date)" +
                                    "VALUES('" + staffid + "','" + staffname + "','" + cadre + "','" + dept + "'," + mgt_contribute + "," +
                                    staff_contribute + "," + ticket_value + ",'" + employment_status + "'," + accountstatus + ",'" +
                                    right_thumb + "','" + right_index + "','" + left_thumb + "','" + left_index + "','" + inserted_date + "')"

                            myCommand_desktop = New MySqlCommand(SQL_desktop, conn_desktop)
                            myCommand_desktop.CommandType = CommandType.Text
                            myCommand_desktop.ExecuteNonQuery()
                        End If

                        ids.Add(rid)
                    End Using
                End While

                rdr.Close()
            End If
        End Using

        'Log the synchronization
        Dim Msg As String = String.Empty

        If (ids.Count > 0) Then
            If (ids.Count = 1) Then
                Msg = "Pulled 1 record from staff table in the backend to desktop with name " + Cname.ToUpper + " and ip address " + Cip.Trim + " successfully."
            Else
                Msg = "Pulled " + ids.Count.ToString + " records from staff table in the backend to desktop with name " + Cname.ToUpper + " and ip address " + Cip.Trim + " successfully."
            End If

            LogDetails(Msg, "PULLED STAFF RECORDS IN " + Cname.ToUpper)
        End If



    End Sub

    Public Function CheckIfStaffHasTicket(StaffId As String, StaffName As String, Cadre As String, Dept As String, EmploymentStatus As String) As String
        'Get current date, and serial part
        Dim rdr As MySqlDataReader, SQL As String = String.Empty

        SQL = "SELECT * FROM tickets WHERE (TRIM(staffid) = '" + StaffId + "') AND (DATE_FORMAT(ticketdate,'%Y-%m-%d') = '" +
            Format(DateTime.Now, "yyyy-MM-dd") + "')"

        Using connection As New MySqlConnection(connStr_Local)
            connection.Open()

            Dim myCommand As New MySqlCommand()
            myCommand = New MySqlCommand(SQL, connection)
            rdr = myCommand.ExecuteReader

            If rdr.HasRows Then
                rdr.Read()

                Dim TicketNo As String = "", TicketValue As String = "", TicketDate As String = """"

                If Not IsDBNull(rdr("ticketno")) Then TicketNo = rdr("ticketno").ToString.Trim
                If Not IsDBNull(rdr("ticketvalue")) Then TicketValue = rdr("ticketvalue").ToString.Trim
                If Not IsDBNull(rdr("ticketdate")) Then TicketDate = Format(rdr("ticketdate"), "yyyy-MM-dd HH:mm:ss")

                rdr.Close()

                Dim Dp As String = StrConv(Dept, vbProperCase)
                If Dp.Length = 2 Then Dp = Dp.ToUpper()

                Dim Cd As String = StrConv(Cadre, vbProperCase)
                If Cd.Length = 2 Then Cd = Cd.ToUpper()

                SQL = "INSERT INTO extra_tickets(staffid,staffname,cadre,dept,ticketno,ticketvalue,ticketdate,attemptdate,employment_status)" +
                        "VALUES('" + StaffId + "','" + StrConv(StaffName, vbProperCase) + "','" + Cd + "','" + Dp + "','" + TicketNo + "','" +
                        TicketValue + "','" + TicketDate + "','" + Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss") + "','" + EmploymentStatus + "')"

                myCommand = New MySqlCommand(SQL, connection)
                myCommand.CommandType = CommandType.Text
                myCommand.ExecuteNonQuery()

                Return TicketNo
            Else
                Return String.Empty
            End If
        End Using

    End Function

    Public Function GenerateTicketNumber() As String
        'Get current date, and serial part
        Dim rdr As MySqlDataReader, SQL As String = String.Empty, TicketNo As String = String.Empty
        Dim CurrentDate As String = Format(CDate(Now), "yyMMdd")
        Dim Ip As String = GetIPAddress().Trim

        If String.IsNullOrEmpty(DesktopId) Then
            If Ip = "192.168.3.75" Then DesktopId = "1"
            If Ip = "192.168.3.74" Then DesktopId = "2"
            If Ip = "192.168.3.212" Then DesktopId = "3"
            If Ip = "192.168.3.47" Then DesktopId = "4"
            If Ip = "192.168.3.132" Then DesktopId = "5"

        End If

        'SQL = "SELECT MAX(ticketno) AS MaxId FROM tickets WHERE DATE_FORMAT(ticketdate,'%Y-%m-%d')= DATE_FORMAT(NOW(),'%Y-%m-%d')"
        SQL = "SELECT MAX(SUBSTRING(ticketno, -4, 4)) AS MaxId FROM tickets WHERE DATE_FORMAT(ticketdate,'%Y-%m-%d')= DATE_FORMAT(NOW(),'%Y-%m-%d')"

        Using connection As New MySqlConnection(connStr_Local)
            connection.Open()

            Dim myCommand As New MySqlCommand()
            myCommand = New MySqlCommand(SQL, connection)
            rdr = myCommand.ExecuteReader

            If rdr.HasRows Then
                rdr.Read()


                'Get maximum ticket
                If Not IsDBNull(rdr("MaxId")) Then
                    Dim t As Integer = CInt(rdr("MaxId")) + 1
                    Dim tk As String = t.ToString.PadLeft(4, "0")

                    TicketNo = DesktopId + "_" + tk
                Else
                    TicketNo = DesktopId + "_" + "0001"
                End If
            Else
                TicketNo = DesktopId + "_" + "0001"
            End If

            Return TicketNo
        End Using
    End Function

    Public Function GetUniqueId() As String
        Dim currentTime As DateTime = DateTime.UtcNow
        Dim StringTime As String = currentTime.ToString
        Dim parsedDateTime As DateTime = DateTime.Parse(StringTime)
        Dim unixTime = (parsedDateTime - New DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds
        Dim utcString As String = unixTime.ToString


        Dim sPrefix As String = ""
        Dim rdm As New Random()
        For i As Integer = 1 To 3 ' 3 Letters enough ?
            sPrefix &= ChrW(rdm.Next(65, 90))
        Next

        Return (sPrefix & utcString)
    End Function

    Public Function ValidateEmail(ByVal Email As String) As Boolean
        Return Regex.IsMatch(Email, "^([0-9a-zA-Z]([-\.\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,9})$")
    End Function

    Public Function GetParameters() As Boolean
        Dim Cname As String = GetComputerName()
        Dim Cip As String = GetIPAddress()
        Dim ret As Boolean = False

        'ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12

        'Checkif there is staff record
        Dim rdr As MySqlDataReader, SQL As String = ""

        SQL = "SELECT * FROM desktop_info"

        Using connection As New MySqlConnection(connStr_Local)
            connection.Open()

            Dim myCommand As New MySqlCommand()
            myCommand = New MySqlCommand(SQL, connection)
            rdr = myCommand.ExecuteReader

            If rdr.HasRows Then
                Dim line As String, dec As String, tp As String()

                While rdr.Read()
                    If Not IsDBNull(rdr("parameters")) Then
                        If Not String.IsNullOrEmpty(rdr("parameters")) Then
                            line = rdr("parameters").ToString.Trim

                            dec = Decrypt(line)
                            tp = dec.Split("^")

                            If tp(0).Trim.ToUpper = "DBNAME" Then
                                DBName = tp(1)
                            ElseIf tp(0).Trim.ToUpper = "DBUNAME" Then
                                DBUsername = tp(1)
                            ElseIf tp(0).Trim.ToUpper = "DBPWD" Then
                                DBPwd = tp(1)
                            ElseIf tp(0).Trim.ToUpper = "DESKTOP_DBUNAME" Then
                                DBUsername_Local = tp(1)
                            ElseIf tp(0).Trim.ToUpper = "DESKTOP_DBPWD" Then
                                DBPwd_Local = tp(1)
                            ElseIf tp(0).Trim.ToUpper = "SERVERIP" Then
                                ServerIP = tp(1)
                            ElseIf tp(0).Trim.ToUpper = "FOLDERPATH" Then
                                FolderPath = tp(1)
                            ElseIf tp(0).Trim.ToUpper = "TICKERPERDAY" Then
                                TicketsPerDay = tp(1)
                            ElseIf tp(0).Trim.ToUpper = "NOOFCAPTURE" Then
                                NumberOfCapture = tp(1)
                            ElseIf tp(0).Trim.ToUpper = "ALLOWMULTIPLE" Then
                                AllowMultiplePrinting = tp(1)
                            ElseIf tp(0).Trim.ToUpper = "NOOFDESKTOPS" Then
                                NumberOfDesktops = tp(1)
                            ElseIf tp(0).Trim.ToUpper = "DESKTOP" Then
                                Dim Nm As String = tp(1)
                                Dim DesktopIP As String = tp(2)
                                Dim Did As String = tp(3)
                                Dim Sta As String = tp(4)

                                If (Cname.Trim.ToUpper = Nm.Trim.ToUpper) Or (Cip.Trim = DesktopIP.Trim) Then
                                    DesktopId = Did
                                    EmployeeStatusStored = Sta
                                Else
                                    DesktopId = ""
                                    EmployeeStatusStored = ""
                                End If
                            End If
                        End If
                    End If
                End While

                ret = True
            Else
                frmPrintTicket.SetStatus("Cannot retrieve system parameters. Please contact the admin.")
            End If
        End Using

        Return ret
    End Function

    Public Sub GetLocalParameters(strFile As String)
        Dim dec As String, tp As String()

        For Each line In File.ReadLines(strFile)
            dec = Decrypt(line)
            tp = dec.Split("^")

            If tp(0).Trim.ToUpper = "DBNAME" Then
                DBName = tp(1)
            ElseIf tp(0).Trim.ToUpper = "DESKTOP_DBUNAME" Then
                DBUsername_Local = tp(1)
            ElseIf tp(0).Trim.ToUpper = "DESKTOP_DBPWD" Then
                DBPwd_Local = tp(1)
            ElseIf tp(0).Trim.ToUpper = "SERVERIP" Then
                ServerIP = tp(1)
                ServerAddress = ServerIP
            End If
        Next
    End Sub


    Public Sub GetParameters_copy()
        Dim address As String = ""
        Dim client As WebClient = New WebClient()
        Dim Cname As String = GetComputerName()
        Dim Cip As String = GetIPAddress()

        If Cname.Trim.ToLower = "idong-pc" Then
            address = "http://localhost//ticketa//asset//ekpat.tka"
            'address = "http://" + ServerAddress + "//ticketa//asset//ekpat.tka"
        Else
            address = "http://" + ServerAddress + ":81//ticketa//asset//ekpat.tka"
        End If

        Using sr As StreamReader = New StreamReader(client.OpenRead(address))
            Dim line As String, dec As String, tp As String()

            line = sr.ReadLine()

            While (line <> Nothing)
                dec = Decrypt(line)
                tp = dec.Split("^")

                If tp(0).Trim.ToUpper = "DBNAME" Then
                    DBName = tp(1)
                ElseIf tp(0).Trim.ToUpper = "DBUNAME" Then
                    DBUsername = tp(1)
                ElseIf tp(0).Trim.ToUpper = "DBPWD" Then
                    DBPwd = tp(1)
                ElseIf tp(0).Trim.ToUpper = "DESKTOP_DBUNAME" Then
                    DBUsername_Local = tp(1)
                ElseIf tp(0).Trim.ToUpper = "DESKTOP_DBPWD" Then
                    DBPwd_Local = tp(1)
                ElseIf tp(0).Trim.ToUpper = "SERVERIP" Then
                    ServerIP = tp(1)
                ElseIf tp(0).Trim.ToUpper = "FOLDERPATH" Then
                    FolderPath = tp(1)
                ElseIf tp(0).Trim.ToUpper = "TICKERPERDAY" Then
                    TicketsPerDay = tp(1)
                ElseIf tp(0).Trim.ToUpper = "NOOFCAPTURE" Then
                    NumberOfCapture = tp(1)
                ElseIf tp(0).Trim.ToUpper = "ALLOWMULTIPLE" Then
                    AllowMultiplePrinting = tp(1)
                ElseIf tp(0).Trim.ToUpper = "NOOFDESKTOPS" Then
                    NumberOfDesktops = tp(1)
                ElseIf tp(0).Trim.ToUpper = "DESKTOP" Then
                    Dim Nm As String = tp(1)
                    Dim DesktopIP As String = tp(2)
                    Dim Did As String = tp(3)
                    Dim Sta As String = tp(4)

                    If (Cname.Trim.ToUpper = Nm.Trim.ToUpper) Or (Cip.Trim = DesktopIP.Trim) Then
                        DesktopId = Did
                        EmployeeStatusStored = Sta
                    Else
                        DesktopId = ""
                        EmployeeStatusStored = ""
                    End If
                End If
                'fwrite($file,"\r\n".\mervick\aesEverywhere\AES256::encrypt("DESKTOP^".$nm."^".$ip."^".$id,ACCESS_STAMP));
                line = sr.ReadLine()
            End While
        End Using
    End Sub

    Public Function GetPostFieldsAndTablesValues(ByVal SQL As String, ByVal TableName As String) As String
        If String.IsNullOrEmpty(SQL) Then Return ""
        If String.IsNullOrEmpty(TableName) Then Return ""

        Dim ret As String = ""

        Dim rdr As MySqlDataReader = ExecReader(SQL)

        Dim st As String = "", col As String = "", rset As String = String.Empty, dat As String = String.Empty

        If rdr.HasRows Then
            While rdr.Read
                rset = "" 'Each row

                For I As Integer = 0 To rdr.FieldCount - 1
                    col = ""

                    If Not IsDBNull(rdr(I).ToString) Then
                        st = rdr(I).ToString.Trim

                        If Not String.IsNullOrEmpty(st) Then
                            col = rdr.GetName(I).Trim 'Get Column Name

                            If col.ToLower <> "id" Then
                                If String.IsNullOrEmpty(rset) Then
                                    rset = col + "=" + st
                                Else
                                    rset += "^" + col + "=" + st ' ^ separates different columns
                                End If
                            End If
                        End If
                    End If
                Next I

                If String.IsNullOrEmpty(ret) Then ret = rset Else ret += "|" + rset ' | separates different rows/records
            End While
        End If

        Return "tablename" + "=" + TableName + "&data=" + ret 'tablename=tablename&data=ret
    End Function

    Public Function GetPostFieldsAndValues(ByVal SQL As String) As String
        If String.IsNullOrEmpty(SQL) Then Return ""

        Dim ret As String = ""
        Dim rdr As MySqlDataReader = ExecReader(SQL)
        Dim st As String = ""

        If rdr.Read Then
            For I As Integer = 0 To rdr.FieldCount - 1
                If Not IsDBNull(rdr(I).ToString) Then
                    If rdr(I).ToString.Trim <> "" Then
                        If rdr.GetName(I).Trim.ToLower <> "id" Then
                            st = rdr(I).ToString

                            If (rdr.GetName(I).ToLower.Trim = "capturedate") Or (rdr.GetName(I).ToLower.Trim = "dob") Then
                                st = Format(rdr(I), "yyyy-MM-dd")
                            End If

                            If ret = "" Then
                                ret = rdr.GetName(I) + "=" + st
                            Else
                                ret += "&" + rdr.GetName(I) + "=" + st
                            End If
                        End If
                    End If
                End If
            Next I
        End If

        Return ret
    End Function

    Public Function GetFieldsAndValues(ByVal SQL As String) As String
        If String.IsNullOrEmpty(SQL) Then Return ""

        Dim ret As String = ""
        Dim rdr As MySqlDataReader = ExecReader(SQL)

        If rdr.Read Then
            For I As Integer = 0 To rdr.FieldCount - 1
                If Not IsDBNull(rdr(I).ToString) Then
                    If rdr(I).ToString.Trim <> "" Then
                        If ret = "" Then
                            ret = rdr.GetName(I) + " => " + rdr(I).ToString.Trim
                        Else
                            ret += "; " + rdr.GetName(I) + " => " + rdr(I).ToString.Trim
                        End If
                    End If
                End If
            Next I
        End If

        Return ret
    End Function

    Public Sub Alert(ByVal msg As String)
        Try
            MessageBox.Show(msg, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Ticketa: Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub AlertError(ByVal msg As String, ByVal exx As Exception)
        Try
            MessageBox.Show(msg + vbCrLf + exx.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Ticketa: Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function GetIPAddress() As String
        Return Dns.GetHostEntry(Dns.GetHostName()).AddressList.Where(Function(a As IPAddress) Not a.IsIPv6LinkLocal AndAlso Not a.IsIPv6Multicast AndAlso Not a.IsIPv6SiteLocal).LastOrDefault().ToString()
    End Function

    Public Function GetComputerName() As String
        Return Dns.GetHostName()
    End Function

    Public Sub LogDetails(ByVal Activity As String, ByVal Operation As String)
        Try
            Dim SQL As String = ""
            Dim LogDate As String = Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss")

            Activity = Activity.Replace("'", "`")

            If (Operation.Trim.ToUpper = "LOGOUT") Then
                'Update Record Here
                SQL = "UPDATE loginfo SET Activity='" + Activity + "',ActionDate='" + LogDate +
                "',LogOutDate='" + LogDate + "',Operation='" + Operation + "',remote_ip='" + GetIPAddress() +
                "',remote_host='" + GetComputerName() + "' WHERE  LogID='" + CurrentUser.LogId + "'"

                ExecuteNonQuery(SQL)
            Else
                If (Operation.Trim.ToUpper = "LOGIN") Then
                    SQL = "INSERT INTO loginfo(LoginDate,Name,Activity,ActionDate,Username,Operation,LogID,remote_ip,remote_host)" +
                    "VALUES('" + CurrentUser.LogInDate + "','" + StrConv(CurrentUser.Fullname, VbStrConv.ProperCase) + "','" + Activity + "','" +
                    LogDate + "','" + CurrentUser.Email + "','" + Operation + "','" + CurrentUser.LogId + "','" +
                    GetIPAddress() + "','" + GetComputerName() + "')"

                    ExecuteNonQuery(SQL)
                Else

                    SQL = "INSERT INTO loginfo(LoginDate,Name,Activity,ActionDate,Username,Operation,LogID,remote_ip,remote_host)" +
                    "VALUES('" + CurrentUser.LogInDate + "','" + StrConv(CurrentUser.Fullname, VbStrConv.ProperCase) + "','" + Activity + "','" + LogDate + "','" +
                    CurrentUser.Email + "','" + Operation + "','" + CurrentUser.LogId + "','" +
                    GetIPAddress() + "','" + GetComputerName() + "')"

                    ExecuteNonQuery(SQL)
                End If
            End If
        Catch ex As Exception
            'MessageBox.Show("Logging Error: " + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
            frmPrintTicket.SetStatus("LOGGING ERROR: " + ex.Message)
        End Try
    End Sub

    Public Function GetMonthInNumber(ByVal MonthInWord As String) As String
        If String.IsNullOrEmpty(MonthInWord) Then Return ""

        Dim ret As String = ""

        If (MonthInWord.Trim.ToUpper = "JANUARY") Or (MonthInWord.Trim.ToUpper = "JAN") Then ret = "01"
        If (MonthInWord.Trim.ToUpper = "FEBRUARY") Or (MonthInWord.Trim.ToUpper = "FEB") Then ret = "02"
        If (MonthInWord.Trim.ToUpper = "MARCH") Or (MonthInWord.Trim.ToUpper = "MAR") Then ret = "03"
        If (MonthInWord.Trim.ToUpper = "APRIL") Or (MonthInWord.Trim.ToUpper = "APR") Then ret = "04"
        If (MonthInWord.Trim.ToUpper = "MAY") Or (MonthInWord.Trim.ToUpper = "MAY") Then ret = "05"
        If (MonthInWord.Trim.ToUpper = "JUNE") Or (MonthInWord.Trim.ToUpper = "JUN") Then ret = "06"
        If (MonthInWord.Trim.ToUpper = "JULY") Or (MonthInWord.Trim.ToUpper = "JUL") Then ret = "07"
        If (MonthInWord.Trim.ToUpper = "AUGUST") Or (MonthInWord.Trim.ToUpper = "AUG") Then ret = "08"
        If (MonthInWord.Trim.ToUpper = "SEPTEMBER") Or (MonthInWord.Trim.ToUpper = "SEP") Then ret = "09"
        If (MonthInWord.Trim.ToUpper = "OCTOBER") Or (MonthInWord.Trim.ToUpper = "OCT") Then ret = "10"
        If (MonthInWord.Trim.ToUpper = "NOVEMBER") Or (MonthInWord.Trim.ToUpper = "NOV") Then ret = "11"
        If (MonthInWord.Trim.ToUpper = "DECEMBER") Or (MonthInWord.Trim.ToUpper = "DEC") Then ret = "12"

        Return ret
    End Function

    Public Function ExecReader(ByVal SQL As String) As MySqlDataReader
        Using connection As New MySqlConnection(connStr)
            connection.Open()

            Dim myCommand As New MySqlCommand()
            myCommand = New MySqlCommand(SQL, connection)
            Dim myreader As MySqlDataReader = myCommand.ExecuteReader

            Return myreader
        End Using
    End Function

    Public Sub ExecuteNonQueryProcedure(ByVal SQL As String)
        Using connection As New MySqlConnection(connStr)
            connection.Open()

            'Use connection here.

            Dim myCommand As New MySqlCommand()
            'myCommand.Connection = connection
            myCommand = New MySqlCommand(SQL, connection)
            myCommand.CommandType = CommandType.StoredProcedure
            myCommand.ExecuteNonQuery()
        End Using
    End Sub

    Public Sub ExecuteNonQuery(ByVal SQL As String)
        Dim connection As New MySqlConnection(connStr_Local)
        connection.Open()

        Dim myCommand As New MySqlCommand()
        'myCommand.Connection = connection
        myCommand = New MySqlCommand(SQL, connection)
        myCommand.CommandType = CommandType.Text
        myCommand.ExecuteNonQuery()

        'clean up
        connection.Close()
        myCommand.Dispose()
        connection.Dispose()
    End Sub

    Public Function GetData2(ByVal SQL As String) As DataSet
        'Connect to the database and fill a data table.
        Dim con As New MySqlConnection(connStr)
        Try
            If con.State = ConnectionState.Closed Then con.Open()

            Dim ds As New DataSet
            Dim da As New MySqlDataAdapter(SQL, con)
            Dim cmd As New MySqlCommand(SQL, con)

            cmd.CommandTimeout = 0
            da.SelectCommand = cmd

            da.Fill(ds)

            'Return ds
            If Not IsNothing(ds) Then
                If ds.Tables(0).Rows.Count > 0 Then
                    Return ds
                Else
                    Return Nothing
                End If
            Else
                Return Nothing
            End If

            If con.State = ConnectionState.Open Then con.Close()
        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("ERROR: " + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function GetData(ByVal SQL As String) As DataSet
        Try
            Using con As New MySqlConnection(connStr)
                con.Open()

                'Use connection here.
                Dim ds As New DataSet
                Dim da As New MySqlDataAdapter(SQL, con)
                Dim cmd As New MySqlCommand(SQL, con)

                cmd.CommandTimeout = 0
                da.SelectCommand = cmd

                da.Fill(ds)

                'Return ds
                If Not IsNothing(ds) Then
                    If ds.Tables(0).Rows.Count > 0 Then
                        Return ds
                    Else
                        Return Nothing
                    End If
                Else
                    Return Nothing
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("ERROR: " + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function GetAge(ByVal DOB As Date) As Integer
        If (IsNothing(DOB)) Then Return 0

        Dim years As Integer = DateTime.Now.Year - DOB.Year

        If DateTime.Now.Month < DOB.Month Or (DateTime.Now.Month = DOB.Month And DateTime.Now.Day < DOB.Day) Then
            years = years - 1
        End If

        Return years
    End Function

    Public Function GetWorkingDaysInMonth(ByVal yr As String, ByVal mn As String) As Integer
        If (String.IsNullOrEmpty(mn) Or String.IsNullOrEmpty(yr)) Then Return 0

        Dim DaysInMonth As Integer = Date.DaysInMonth(CInt(yr), CInt(mn))
        Dim dt As Date

        'Sun (0), Mon (1), Tue (2), Wed (3), Thur(4), Fri(5), Sat (6),
        If DaysInMonth > 0 Then
            Dim Days As Integer = 0

            For I As Integer = 1 To DaysInMonth
                dt = New System.DateTime(yr, mn, I)

                If (dt.DayOfWeek <> DayOfWeek.Saturday) And (dt.DayOfWeek <> DayOfWeek.Sunday) Then
                    Days += 1
                End If
            Next I

            Return Days
        Else
            Return 0
        End If
    End Function

    Public Function GetNumberOfDaysWorked(ByVal yr As String, ByVal mn As String, ByVal Day As String) As Integer
        If (String.IsNullOrEmpty(mn) Or String.IsNullOrEmpty(yr) Or String.IsNullOrEmpty(Day)) Then Return 0

        Dim dt As Date

        'Sun (0), Mon (1), Tue (2), Wed (3), Thur(4), Fri(5), Sat (6),
        If Day > 0 Then
            Dim Days As Integer = 0

            For I As Integer = 1 To Day
                dt = New System.DateTime(yr, mn, I)

                If (dt.DayOfWeek <> DayOfWeek.Saturday) And (dt.DayOfWeek <> DayOfWeek.Sunday) Then
                    Days += 1
                End If
            Next I

            Return Days
        Else
            Return 0
        End If
    End Function
End Class
