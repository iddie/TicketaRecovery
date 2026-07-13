Imports MySql.Data.MySqlClient
Imports QRCoder
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports System.Drawing.Printing
Imports System.Drawing.Imaging
Imports System.Text
Imports System.Collections
Imports System.Speech.Synthesis

Public Class frmPrintTicket
    Implements DPFP.Capture.EventHandler
    Private Verificator As New DPFP.Verification.Verification
    Private Template As DPFP.Template
    Private Delegate Sub [Function]()
    Delegate Sub SetTextCallback(ByVal [text] As String)
    Delegate Sub SetBooleanCallback(ByVal [value] As Boolean)
    Private Capturer As DPFP.Capture.Capture
    Dim txtData As String
    Dim lblMsg As String
    Dim ExitApp As Boolean = False
    Private DeviceStatus As Boolean = False

    Dim fn As New clsUserDefinedFunctions
    Dim SelectedStaffId As String
    Dim m_currentPageIndex As Integer
    Private m_streams As IList(Of Stream)
    Dim FPList As List(Of AppData)
    Dim TimeElapsed As Stopwatch
    Dim aTimer As System.Timers.Timer

    Public voice As New SpeechSynthesizer()
    Public Enrolled As Boolean = False

    Structure structTicket
        Dim TicketDate As String
        Dim TicketNo As String
        Dim StaffId As String
        Dim StaffName As String
        Dim Dept As String
        Dim Cadre As String
        Dim EmploymentStatus As String
        Dim TicketValue As String
        Dim QrImage As Image
    End Structure

    Protected Function ExtractFeatures(ByVal Sample As DPFP.Sample, ByVal Purpose As DPFP.Processing.DataPurpose) As DPFP.FeatureSet
        Try
            Dim Extractor As New DPFP.Processing.FeatureExtraction()
            ' Create a feature extractor
            Dim feedback As DPFP.Capture.CaptureFeedback = DPFP.Capture.CaptureFeedback.None
            Dim features As New DPFP.FeatureSet()
            Extractor.CreateFeatureSet(Sample, Purpose, feedback, features)

            If feedback = DPFP.Capture.CaptureFeedback.Good Then
                Return features
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Protected Sub UpdateStatus(ByVal FAR As Integer)
        ' Show "False accept rate" value
        SetStatus(String.Format("False Accept Rate (FAR) = {0}", FAR))
    End Sub

    Public Sub SetStatus(ByVal [text] As String)
        Try
            ' InvokeRequired required compares the thread ID of the calling thread to the thread ID of the creating thread.
            ' If these threads are different, it returns true.
            If Me.txtStatus.InvokeRequired Then
                Dim d As New SetTextCallback(AddressOf SetStatus)
                Me.Invoke(d, New Object() {[text]})
            Else
                Me.txtStatus.Text += [text] + vbCrLf
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Overridable Sub Init()
        Try
            Capturer = New DPFP.Capture.Capture()

            ' Create a capture operation.
            If Capturer IsNot Nothing Then
                Capturer.EventHandler = Me
            Else
                ' Subscribe for capturing events.
                fn.Alert("Cannot Initiate Capture operation!")
            End If
        Catch
            MessageBox.Show("Cannot Initiate Capture Operation!", "Ticketa Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub

    Protected Function ConvertSampleToBitmap(ByVal Sample As DPFP.Sample) As Bitmap
        Try
            Dim Convertor As New DPFP.Capture.SampleConversion()
            ' Create a sample convertor.
            Dim bitmap As Bitmap = Nothing
            ' TODO: the size doesn't matter
            Convertor.ConvertToPicture(Sample, bitmap)
            ' TODO: return bitmap as a result
            Return bitmap

        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Sub OnSampleQuality(ByVal Capture As Object, ByVal ReaderSerialNumber As String, ByVal CaptureFeedback As DPFP.Capture.CaptureFeedback) Implements DPFP.Capture.EventHandler.OnSampleQuality
        Try
            If CaptureFeedback = DPFP.Capture.CaptureFeedback.Good Then
                SetStatus("The quality of the fingerprint sample is good.")
            Else
                SetStatus("The quality of the fingerprint sample is poor.")
            End If
        Catch ex As Exception

        End Try
    End Sub

    Public Sub OnReaderDisconnect(ByVal Capture As Object, ByVal ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnReaderDisconnect
        Try
            DeviceStatus = False
            SetStatus("")
            SetStatus("Fingerprint reader is disconnected." + vbCrLf)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub OnReaderConnect(ByVal Capture As Object, ByVal ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnReaderConnect
        Try
            DeviceStatus = True
            SetStatus("Fingerprint reader is connected.")

            If Not IsNothing(FPList) Then
                If DeviceStatus And (FPList.Count > 0) Then
                    txtStatus.Text = ""
                    SetStatus("")
                    SetStatus("Scan your fingerprint with the fingerprint reader." + vbCrLf)
                    SetStatus(FPList.Count.ToString + " Fingerprints Records Loaded!")
                ElseIf DeviceStatus = False Then
                    txtStatus.Text = ""
                    SetStatus("")
                    SetStatus("You CANNOT scan your fingerprint. Reader not connected." + vbCrLf)
                ElseIf FPList.Count = 0 Then
                    txtStatus.Text = ""
                    SetStatus("")
                    SetStatus("You CANNOT scan your fingerprint. No staff record was loaded." + vbCrLf)
                End If

                If Not ConnectedToLocalDB Then
                    SetStatus("")
                    SetStatus("LOGGING ERROR: Could not connect to desktop database." + vbCrLf)
                    SetStatus("")
                    SetStatus("You CANNOT scan your fingerprint. No staff record was loaded." + vbCrLf)
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub

    Public Sub OnFingerTouch(ByVal Capture As Object, ByVal ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnFingerTouch
        Try
            SetStatus("")
            SetStatus("Fingerprint reader was touched.")
        Catch ex As Exception

        End Try
    End Sub

    Public Sub OnComplete(ByVal Capture As Object, ByVal ReaderSerialNumber As String, ByVal Sample As DPFP.Sample) Implements DPFP.Capture.EventHandler.OnComplete
        Try
            TimeElapsed = Stopwatch.StartNew
            SetStatus("")
            SetStatus("Fingerprint was captured.")
            ProcessData(Sample)
        Catch ex As Exception
            MessageBox.Show("OnComplete ERROR:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub OnFingerGone(ByVal Capture As Object, ByVal ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnFingerGone
        Try
            SetStatus("")
            SetStatus("Finger was removed from the fingerprint reader.")
        Catch ex As Exception

        End Try
    End Sub


    Protected Overridable Sub ProcessData(ByVal Sample As DPFP.Sample)
        SelectedStaffId = ""
        txtCadre.Text = ""
        txtDept.Text = ""
        txtName.Text = ""
        txtTicketValue.Text = ""
        lblCurrency.Text = ""
        lblStaffID.Text = ""
        txtTicketNo.Text = ""

        pixQR.Image = Nothing

        ' Process the sample and create a feature set for the enrollment purpose.
        DrawPicture(ConvertSampleToBitmap(Sample))
        Dim features As DPFP.FeatureSet = ExtractFeatures(Sample, DPFP.Processing.DataPurpose.Verification)

        ' Check quality of the sample and start verification if it's good
        If Not features Is Nothing Then
            ' Compare the feature set with our template
            Dim result As DPFP.Verification.Verification.Result = New DPFP.Verification.Verification.Result()

            'Search
            Dim printFound As Boolean = False
            Dim VerifiedFPData As New AppData

            If Not IsNothing(FPList) Then
                For Each FPData As AppData In FPList
                    Dim tmplateData(3) As DPFP.Template
                    tmplateData = FPData.Templates
                    Dim compareTo As New DPFP.FeatureSet
                    compareTo = features

                    Dim ver As New DPFP.Verification.Verification()
                    Dim res As New DPFP.Verification.Verification.Result()

                    If Not tmplateData Is Nothing Then
                        If tmplateData.Count > 0 Then
                            For Each Tmp As DPFP.Template In tmplateData
                                If Not Tmp Is Nothing Then
                                    ver.Verify(features, Tmp, res)

                                    If res.Verified Then
                                        printFound = True
                                        VerifiedFPData = FPData
                                        Exit For ' success
                                    End If
                                End If
                            Next
                        End If
                    End If
                Next

                TimeElapsed.Stop() '///// COMMENT OUT

                'SetStatus("TIME ELAPSED: " + (TimeElapsed.ElapsedMilliseconds / 1000).ToString + " Seconds")

                If printFound Then
                    If Not String.IsNullOrEmpty(VerifiedFPData.StaffId) Then
                        txtStatus.Text = ""
                        PrintTicket(VerifiedFPData.StaffId.Trim.ToUpper)
                        'SetStatus("TICKET PRINTED FOR STAFF WITH ID " + VerifiedFPData.StaffId)
                    Else
                        pixFingerPrintImage.Image = Nothing
                        fn.LogDetails("The fingerprint was NOT VERIFIED.", "PRINT TICKET ERROR")
                        SetStatus("")
                        SetStatus("FINGERPRINT WAS NOT VERIFIED.")
                        voice.Speak("Your fingerprint was not verified.")
                    End If
                Else
                    pixFingerPrintImage.Image = Nothing
                    fn.LogDetails("The fingerprint was NOT found.", "PRINT TICKET ERROR")
                    SetStatus("")
                    SetStatus("FINGERPRINT WAS NOT FOUND.")
                    voice.Speak("Your fingerprint record was not found.")
                End If
            Else
                pixFingerPrintImage.Image = Nothing
                fn.LogDetails("No staff record was loaded.", "PRINT TICKET ERROR")
                SetStatus("")
                SetStatus("NO STAFF RECORD WAS LOADED.")
                voice.Speak("No staff record was loaded.")
            End If
        End If
    End Sub


    Protected Sub StartCapture()
        Try
            If Capturer IsNot Nothing Then
                Try
                    Capturer.StartCapture()
                    SetStatus("")
                    SetStatus("Your can scan your fingerprint using the fingerprint reader.")
                Catch
                    SetStatus("")
                    SetStatus("Capturing of fingerprint could not be initiated!")
                End Try
            End If
        Catch ex As Exception
            fn.LogDetails("StartCapture Sub ERROR:" + ex.Message, "STARTCAPTURE DEVICE")
            SetStatus("")
            SetStatus("StartCapture Sub ERROR: " + ex.Message)
        End Try
    End Sub

    Protected Sub StopCapture()
        If Capturer IsNot Nothing Then
            Try
                Capturer.StopCapture()
            Catch
                SetStatus("")
                SetStatus("Can't terminate capture!")
            End Try
        End If
    End Sub

    Private Sub InitialiseText()
        Try
            If Me.txtStatus.InvokeRequired Then
                Dim d As New SetTextCallback(AddressOf SetStatus)
                Me.Invoke(d, New Object() {""})
            Else
                Me.txtStatus.Text = ""
            End If

            lblMsg = ""

            txtData = ""
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DrawPicture(ByVal bitmap As Bitmap)
        Try
            pixFingerPrintImage.Image = New Bitmap(bitmap, pixFingerPrintImage.Size) ' fit the image into the picture box
        Catch ex As Exception

        End Try
    End Sub

    Private Sub UpdateStatus(ByVal [text] As String)
        Try
            ' InvokeRequired required compares the thread ID of the calling thread to the thread ID of the creating thread.
            ' If these threads are different, it returns true.
            lblMsg = [text]
        Catch ex As Exception

        End Try
    End Sub

    Private Sub SetData(ByVal [text] As String)
        Try
            txtData = [text]
        Catch ex As Exception

        End Try
    End Sub

    Private Sub frmPrintTicket_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        Try
            If ForceClose = True Then Application.Exit()

            If (Not String.IsNullOrEmpty(ComputerName)) And (Not String.IsNullOrEmpty(ComputerIPAddress)) And (Not String.IsNullOrEmpty(DesktopId)) Then
                ClearBoxes()
            End If


            'Me.BackgroundWorker1.RunWorkerAsync()
        Catch ex As Exception

        End Try
    End Sub


    Private Sub frmPrintTicket_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Try
               'frmMain.Show()
        Catch ex As Exception
            fn.LogDetails("Print Ticket Form Closed ERROR:" + ex.Message, "PRINTTICKET FORM CLOSED")
            SetStatus("Print Ticket Form Closed ERROR: " + ex.Message)
        End Try
    End Sub

    Private Sub frmPrintTicket_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            If Not ExitApp Then
                e.Cancel = False
            Else
                Dim M As String = "Are you sure you want to exit the application?"

                If MessageBox.Show(M, "Ticketa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.No Then e.Cancel = True

                If Not String.IsNullOrEmpty(connStr_Local) Then fn.LogDetails("Closed Print Ticket Form Successfully.", "CLOSED PRINT TICKET FORM")
            End If
        Catch ex As Exception
            fn.LogDetails("Print Ticket Form Closing ERROR:" + ex.Message, "PRINTTICKET FORM CLOSING")
            SetStatus("Print Ticket Form Closing ERROR: " + ex.Message)
        End Try
    End Sub


    Private Sub frmPrintTicket_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            System.Windows.Forms.Control.CheckForIllegalCrossThreadCalls = False

            'Read ServerAddress
            If File.Exists(DataFolder + "\sipa.add") Then
                'ServerAddress = My.Computer.FileSystem.ReadAllText(DataFolder + "\sipa.add")

                'fn.GetLocalParameters(DataFolder + "\sipa.add")

                If String.IsNullOrEmpty(ServerAddress) Then
                    frmServerIP.ShowDialog() 'Display server Ip form
                Else
                    'ServerAddress = Decrypt(ServerAddress)

                    voice.SelectVoiceByHints(VoiceGender.Female)
                    voice.Volume = 100
                    voice.Rate = -2

                    connStr_Local = "Server=localhost;Port=3306;Database=" + DBName_Local + ";Uid=" + DBUsername_Local + ";Pwd=" + DBPwd_Local

                    Dim retval As Boolean = fn.GetParameters()

                    ' fn.Alert(connStr_Local + vbCrLf + ServerAddress + vbCrLf + retval.ToString)

                    If retval Then
                        connStr = "Server=" + ServerAddress + "; Port=3306; Database=" + DBName + "; Uid=" + DBUsername + "; Pwd=" + DBPwd

                        'connStr_Local = "Server=" + ServerAddress + ";Convert Zero Datetime=True;Port=3306;Database=" + DBName + ";Uid=" + DBUsername + ";Pwd=" + DBPwd
                        'connStr = "Server=localhost;Convert Zero Datetime=True;Port=3306;Database=" + DBName_Local + ";Uid=" + DBUsername_Local + ";Pwd=" + DBPwd_Local

                        PixPath = FolderPath

                        'pnButton.Left = (Me.Width - pnButton.Width) / 2
                        Label2.Left = 0
                        Label2.Top = 0

                        aTimer = New System.Timers.Timer()
                        aTimer.Interval = 600000 '10 Minutes - 600000 
                        aTimer.Enabled = False
                        aTimer.Stop()
                        AddHandler aTimer.Elapsed, New System.Timers.ElapsedEventHandler(AddressOf aTimer_Elapsed)

                        CurrentUser.LogInDate = Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss")
                        CurrentUser.Fullname = "System"
                        CurrentUser.Email = "System"
                        CurrentUser.LogOutDate = ""
                        CurrentUser.ActionDate = Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss")
                        CurrentUser.LogDate = Format(DateTime.Now, "yyyy-MM-dd")
                        CurrentUser.LogId = fn.GetUniqueId
                        CurrentUser.Operation = "OPENED TICKETING PRINTING FORM"
                        CurrentUser.Master = False

                        Dim Ip As String = fn.GetIPAddress().Trim

                        If String.IsNullOrEmpty(Ip) Then
                            SetStatus("")
                            SetStatus("LOGGING ERROR: Desktop Ip address cannot be retrieve. Please check the desktop network connection And settings. You CANNOT scan your fingerprint. Please contact the administrator.")
                            voice.Speak("LOGGING ERROR: Desktop Ip address cannot be retrieve. Please check the desktop network connection and settings. You CANNOT scan your fingerprint. Please contact the administrator.")

                            Cursor = Cursors.Default
                        Else
                            If String.IsNullOrEmpty(DesktopId) Then
                                Dim ret As String = fn.GetDesktopDetails(Ip) 'Get saved desktop records

                                If (String.IsNullOrEmpty(ret)) Then
                                    SetStatus("")
                                    SetStatus("LOGGING ERROR: Desktop Id record is not found. You CANNOT scan your fingerprint. HINT - check if the record has been captured at the server or if there is a connection between the desktop and the server to synchronize the records. Please contact the administrator.")
                                    voice.Speak("LOGGING ERROR: Desktop Id record is not found. You CANNOT scan your fingerprint. HINT - check if the record has been captured at the server or if there is a connection between the desktop and the server to synchronize the records. Please contact the administrator.")

                                    Cursor = Cursors.Default
                                Else
                                    Init()
                                    StartCapture()
                                    InitialiseText()
                                    Verificator = New DPFP.Verification.Verification

                                    ConnectedToLocalDB = fn.TestDatabaseConnection(connStr_Local)
                                    ConnectedToRemoteDB = fn.TestDatabaseConnection(connStr)

                                    Cursor = Cursors.WaitCursor

                                    'Test connection
                                    If ConnectedToLocalDB Then
                                        Me.BackgroundWorker1.RunWorkerAsync()
                                    Else
                                        SetStatus("")
                                        SetStatus("You CANNOT scan your fingerprint. No staff record was loaded.")
                                        SetStatus("")
                                        SetStatus("LOGGING ERROR: Could not connect to desktop database.")
                                        voice.Speak("LOGGING ERROR: Could not connect to desktop database.")

                                        Cursor = Cursors.Default
                                    End If
                                End If
                                'If Ip = "192.168.3.75" Then DesktopId = "1"
                                'If Ip = "192.168.3.74" Then DesktopId = "2"
                                'If Ip = "192.168.3.212" Then DesktopId = "3"
                                'If Ip = "192.168.3.47" Then DesktopId = "4"
                                'If Ip = "192.168.3.132" Then DesktopId = "5"
                            Else
                                Init()
                                StartCapture()
                                InitialiseText()
                                Verificator = New DPFP.Verification.Verification

                                ConnectedToLocalDB = fn.TestDatabaseConnection(connStr_Local)
                                ConnectedToRemoteDB = fn.TestDatabaseConnection(connStr)

                                Cursor = Cursors.WaitCursor

                                'Test connection
                                If ConnectedToLocalDB Then
                                    Me.BackgroundWorker1.RunWorkerAsync()
                                Else
                                    SetStatus("")
                                    SetStatus("You CANNOT scan your fingerprint. No staff record was loaded.")
                                    SetStatus("")
                                    SetStatus("LOGGING ERROR: Could not connect to desktop database.")
                                    voice.Speak("LOGGING ERROR: Could not connect to desktop database.")

                                    Cursor = Cursors.Default
                                End If
                            End If
                        End If
                    Else
                        SetStatus("")
                        SetStatus("There are no system parameters in the desktop database. You CANNOT scan your fingerprint. Please contact the admin.")
                        voice.Speak("LOGGING ERROR: There are no system parameters in the desktop database. You CANNOT scan your fingerprint. Please contact the administrator.")

                        Cursor = Cursors.Default
                    End If

                    'fn.Alert(Environment.GetFolderPath(Environment.SpecialFolder.Startup))
                End If
            Else
                Dim Ip As String = InputBox("Enter Server IP Address", "Ticketa")

                If String.IsNullOrEmpty(Ip) Then
                    Application.Exit()
                End If
                        'frmServerIP.ShowDialog() 'Display server Ip form
            End If

            fn.LogDetails("Opened Print Ticket Form Successfully.", "OPENED PRINT TICKET FORM")
        Catch ex As Exception
            fn.LogDetails("Print Ticket Form Load ERROR:" + ex.Message, "PRINTTICKET FORM LOAD")
            SetStatus("")
            SetStatus("Print Ticket Form Load ERROR: " + ex.Message)
            Cursor = Cursors.Default
        End Try

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Try
            ExitApp = True
            Application.Exit()
        Catch ex As Exception
            fn.LogDetails("Close Button Click ERROR:" + ex.Message, "CLOSE BUTTON CLICK")
            SetStatus("")
            SetStatus("Close Button Click ERROR: " + ex.Message)
        End Try
    End Sub

    Private Sub ClearBoxes()
        Try
            SelectedStaffId = ""
            txtCadre.Text = ""
            txtDept.Text = ""
            txtName.Text = ""
            txtTicketValue.Text = ""
            lblCurrency.Text = ""
            lblStaffID.Text = ""
            txtTicketNo.Text = ""
            Me.Text = "Print Staff Ticket"

            pixQR.Image = Nothing
            pixFingerPrintImage.Image = Nothing

            StopCapture()

            Init()

            StartCapture()

            InitialiseText()

            Verificator = New DPFP.Verification.Verification
        Catch ex As Exception
            fn.LogDetails("ClearBoxes Sub ERROR:" + ex.Message, "CLEAR BUTTON")
            SetStatus("")
            SetStatus("ClearBoxes Sub ERROR: " + ex.Message)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Try
            ClearBoxes()
            BackgroundWorker1.RunWorkerAsync()
        Catch ex As Exception
            fn.LogDetails("Clear Button Click Error:" + ex.Message, "CLEAR BUTTON")
            SetStatus("")
            SetStatus("Clear Button Click ERROR: " + ex.Message)
        End Try
    End Sub

    Private Sub PrintTicket(StaffId As String)
        Try
            fn.GetParameters()

            'Check for corresponding record in database
            If Not String.IsNullOrEmpty(StaffId) Then
                'Get staff details
                Dim rdr As MySqlDataReader, SQL As String = "", CurrentTicket As New structTicket

                SQL = "SELECT * FROM staff WHERE (TRIM(staffid) = '" + StaffId.Trim + "')"

                Using connection As New MySqlConnection(connStr_Local)
                    connection.Open()

                    Dim myCommand As New MySqlCommand()
                    myCommand = New MySqlCommand(SQL, connection)
                    rdr = myCommand.ExecuteReader


                    If rdr.HasRows Then
                        rdr.Read()

                        If Not IsDBNull(rdr("staffid")) Then
                            SelectedStaffId = rdr("staffid").ToString.Trim.ToUpper
                            lblStaffID.Text = rdr("staffid").ToString.Trim.ToUpper
                            CurrentTicket.StaffId = SelectedStaffId
                        End If

                        If Not IsDBNull(rdr("cadre")) Then
                            txtCadre.Text = rdr("cadre").ToString.Trim.ToUpper
                            CurrentTicket.Cadre = rdr("cadre").ToString.Trim.ToUpper
                        End If

                        If Not IsDBNull(rdr("dept")) Then
                            txtDept.Text = rdr("dept").ToString.Trim.ToUpper
                            CurrentTicket.Dept = txtDept.Text
                        End If

                        If Not IsDBNull(rdr("staffname")) Then
                            txtName.Text = rdr("staffname").ToString.Trim.ToUpper
                            CurrentTicket.StaffName = txtName.Text
                        End If

                        If Not IsDBNull(rdr("employment_status")) Then
                            CurrentTicket.EmploymentStatus = rdr("employment_status").ToString.Trim.ToUpper
                        End If

                        If Not IsDBNull(rdr("ticket_value")) Then
                            lblCurrency.Text = "₦"
                            txtTicketValue.Text = FormatNumber(rdr("ticket_value").ToString.Trim, 2, TriState.False, TriState.False, TriState.True)
                            CurrentTicket.TicketValue = rdr("ticket_value").ToString
                        End If

                        rdr.Close()

                        'Check if staff has generated ticket already
                        Dim ExistingTicketNo As String = fn.CheckIfStaffHasTicket(SelectedStaffId, txtName.Text.Trim.ToUpper, txtCadre.Text.Trim.ToUpper, txtDept.Text.Trim.ToUpper, CurrentTicket.EmploymentStatus)

                        If AllowMultiplePrinting <> 1 Then
                            If ExistingTicketNo <> String.Empty Then
                                Cursor = Cursors.Default

                                SelectedStaffId = ""
                                txtCadre.Text = ""
                                txtDept.Text = ""
                                txtName.Text = ""
                                txtTicketValue.Text = ""
                                lblCurrency.Text = ""
                                lblStaffID.Text = ""
                                txtTicketNo.Text = ""

                                pixQR.Image = Nothing
                                pixFingerPrintImage.Image = Nothing

                                SetStatus("")
                                SetStatus("You Have Already Generated A Ticket For Today.")
                                voice.Speak("You Have Already Generated A Ticket For Today.")

                                'Log
                                fn.LogDetails(txtName.Text.Trim.ToUpper + " Tried To Generate Ticket More Than Once On " + Format(DateTime.Now, "dd MMM yyyy @ h:mm tt"), "MULTIPLE TICKET GENERATION")
                                ' MessageBox.Show("You Have Already Generated A Ticket For Today", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Else
                                txtTicketNo.Text = fn.GenerateTicketNumber
                                CurrentTicket.TicketNo = txtTicketNo.Text

                                Dim qrGenerator As QRCodeGenerator = New QRCodeGenerator
                                Dim qrCodeData As QRCodeData = qrGenerator.CreateQrCode(txtTicketNo.Text, QRCodeGenerator.ECCLevel.Q)
                                Dim qrCode As QRCode = New QRCode(qrCodeData)
                                Dim qrCodeImage As Bitmap = qrCode.GetGraphic(20)
                                Dim QrCodeFile As String = DataFolder + "\" + CurrentTicket.TicketNo + ".jpg"
                                Dim ImgURI As String = New Uri(QrCodeFile).AbsoluteUri

                                pixQR.Image = qrCodeImage
                                CurrentTicket.QrImage = pixQR.Image

                                'pixQR.Image.Save(QrCodeFile, Drawing.Imaging.ImageFormat.Jpeg)

                                CurrentTicket.TicketDate = Format(DateTime.Now, "dd MMM yyyy @ h:mm tt")
                                Dim Dt As String = Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss")

                                Cursor = Cursors.WaitCursor

                                Me.Text = "Printing Meal Ticket For " + txtName.Text + " (" + SelectedStaffId + ") For " + Format(CDate(Now), "dd MMMM yyyy") + "..."

                                Dim c As New PrintingFormat 'declaring printing format class
                                Dim arrWidth() As Integer
                                Dim arrFormat() As StringFormat

                                Dim FidsonLogo As Image = My.Resources.ResourceManager.GetObject("fidson")
                                Dim qr As Image = pixQR.Image

                                Printer.NewPrint()
                                'Printer.Print(FidsonLogo, 80, 110)
                                'Printer.Print(" ")

                                arrWidth = {100, 100, 100}
                                arrFormat = {c.MidLeft, c.MidCenter, c.MidCenter} 'array alignment 

                                Printer.SetFont("Arial", 14, FontStyle.Bold) 'Setting Font

                                arrFormat = {c.MidCenter} 'array alignment 
                                arrWidth = {280} 'array for column width

                                Printer.Print("MEAL TICKET", arrWidth, arrFormat)
                                Printer.Print(".................................................")
                                Printer.Print(" ") 'spacing

                                arrFormat = {c.MidLeft, c.MidLeft, c.MidLeft} 'array alignment 
                                arrWidth = {85, 13, 182} 'array for column width

                                Printer.SetFont("Arial", 11, FontStyle.Bold) 'Setting Font

                                Printer.Print("Ticket No;:;" + CurrentTicket.TicketNo, arrWidth, arrFormat)
                                Printer.Print(" ") 'spacing


                                Printer.SetFont("Arial", 8, FontStyle.Bold) 'Setting Font

                                Printer.Print("Date;:;" + CurrentTicket.TicketDate, arrWidth, arrFormat)
                                Printer.Print(" ") 'spacing

                                Printer.Print("Staff ID;:;" + CurrentTicket.StaffId, arrWidth, arrFormat)
                                Printer.Print(" ") 'spacing

                                Printer.Print("Staff Name;:;" + CurrentTicket.StaffName, arrWidth, arrFormat)
                                Printer.Print(" ") 'spacing

                                Printer.Print("Dept;:;" + CurrentTicket.Dept.ToUpper, arrWidth, arrFormat)
                                Printer.Print(" ") 'spacing

                                Printer.Print("Cadre;:;" + CurrentTicket.Cadre, arrWidth, arrFormat)
                                Printer.Print(" ") 'spacing

                                Printer.Print("Ticket Value;:;₦ " + FormatNumber(CurrentTicket.TicketValue.ToString.Trim, 2, TriState.False, TriState.False, TriState.True), arrWidth, arrFormat)
                                Printer.Print(" ") 'spacing

                                ' Printer.Print(qr, 120, 120)
                                ' Printer.Print(" ") 'spacing
                                'Printer.Print(" ") 'spacing

                                Printer.DoPrint() 'Release the job for actual printing

                                Cursor = Cursors.Default

                                'Save Generated Ticket To DB
                                Dim Dp As String = StrConv(CurrentTicket.Dept, vbProperCase)
                                If Dp.Length = 2 Then Dp = Dp.ToUpper()

                                Dim Cd As String = StrConv(CurrentTicket.Cadre, vbProperCase)
                                If Cd.Length = 2 Then Cd = Cd.ToUpper()

                                SQL = "INSERT INTO tickets(staffid,cadre,dept,ticketno,ticketvalue,ticketdate,employment_status)" + "VALUES('" + CurrentTicket.StaffId + _
                                    "','" + Cd + "','" + Dp + "','" + CurrentTicket.TicketNo + "','" + CurrentTicket.TicketValue + "','" + Dt + "','" + CurrentTicket.EmploymentStatus + "')"

                                myCommand = New MySqlCommand(SQL, connection)
                                myCommand.CommandType = CommandType.Text
                                Dim Result As Integer = myCommand.ExecuteNonQuery()

                                'If Result = 0 Then
                                '    MessageBox.Show("Ticket Record With Staff ID " + CurrentTicket.StaffId + " Not Saved")
                                'End If

                                'Clear Boxes
                                ClearBoxes()

                                'Log
                                fn.LogDetails("Ticket With No " + CurrentTicket.TicketNo + " And Value ₦" + FormatNumber(CurrentTicket.TicketValue.ToString.Trim, 2, TriState.False, TriState.False, TriState.True) + " Was Generated For " + CurrentTicket.StaffName.Trim.ToUpper + " With Staff Id " + CurrentTicket.StaffId + " On " + Format(DateTime.Now, "dd MMM yyyy @ h:mm tt"), "GENERATED TICKET")
                            End If
                        Else 'Allow multiple printing

                            If ExistingTicketNo <> String.Empty Then
                                txtTicketNo.Text = ExistingTicketNo
                                CurrentTicket.TicketNo = txtTicketNo.Text
                            Else
                                txtTicketNo.Text = fn.GenerateTicketNumber
                                CurrentTicket.TicketNo = txtTicketNo.Text
                            End If

                            Dim qrGenerator As QRCodeGenerator = New QRCodeGenerator
                            Dim qrCodeData As QRCodeData = qrGenerator.CreateQrCode(txtTicketNo.Text, QRCodeGenerator.ECCLevel.Q)
                            Dim qrCode As QRCode = New QRCode(qrCodeData)
                            Dim qrCodeImage As Bitmap = qrCode.GetGraphic(20)
                            Dim QrCodeFile As String = DataFolder + "\" + CurrentTicket.TicketNo + ".jpg"
                            Dim ImgURI As String = New Uri(QrCodeFile).AbsoluteUri

                            pixQR.Image = qrCodeImage
                            CurrentTicket.QrImage = pixQR.Image

                            'pixQR.Image.Save(QrCodeFile, Drawing.Imaging.ImageFormat.Jpeg)

                            CurrentTicket.TicketDate = Format(DateTime.Now, "dd MMM yyyy @ h:mm tt")
                            Dim Dt As String = Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss")

                            Cursor = Cursors.WaitCursor

                            Me.Text = "Printing Meal Ticket For " + txtName.Text + " (" + SelectedStaffId + ") For " + Format(CDate(Now), "dd MMMM yyyy") + "..."

                            Dim c As New PrintingFormat 'declaring printing format class
                            Dim arrWidth() As Integer
                            Dim arrFormat() As StringFormat

                            Dim FidsonLogo As Image = My.Resources.ResourceManager.GetObject("fidson")
                            Dim qr As Image = pixQR.Image

                            Printer.NewPrint()
                            'Printer.Print(FidsonLogo, 80, 110)
                            'Printer.Print(" ")

                            arrWidth = {100, 100, 100}
                            arrFormat = {c.MidLeft, c.MidCenter, c.MidCenter} 'array alignment 

                            Printer.SetFont("Arial", 14, FontStyle.Bold) 'Setting Font

                            arrFormat = {c.MidCenter} 'array alignment 
                            arrWidth = {280} 'array for column width

                            Printer.Print("MEAL TICKET", arrWidth, arrFormat)
                            Printer.Print(".................................................")
                            Printer.Print(" ") 'spacing

                            arrFormat = {c.MidLeft, c.MidLeft, c.MidLeft} 'array alignment 
                            arrWidth = {85, 13, 182} 'array for column width

                            Printer.SetFont("Arial", 11, FontStyle.Bold) 'Setting Font

                            Printer.Print("Ticket No;:;" + CurrentTicket.TicketNo, arrWidth, arrFormat)
                            Printer.Print(" ") 'spacing


                            Printer.SetFont("Arial", 8, FontStyle.Bold) 'Setting Font

                            Printer.Print("Date;:;" + CurrentTicket.TicketDate, arrWidth, arrFormat)
                            Printer.Print(" ") 'spacing

                            Printer.Print("Staff ID;:;" + CurrentTicket.StaffId, arrWidth, arrFormat)
                            Printer.Print(" ") 'spacing

                            Printer.Print("Staff Name;:;" + CurrentTicket.StaffName, arrWidth, arrFormat)
                            Printer.Print(" ") 'spacing

                            Printer.Print("Dept;:;" + CurrentTicket.Dept.ToUpper, arrWidth, arrFormat)
                            Printer.Print(" ") 'spacing

                            Printer.Print("Cadre;:;" + CurrentTicket.Cadre, arrWidth, arrFormat)
                            Printer.Print(" ") 'spacing

                            Printer.Print("Ticket Value;:;₦ " + FormatNumber(CurrentTicket.TicketValue.ToString.Trim, 2, TriState.False, TriState.False, TriState.True), arrWidth, arrFormat)
                            Printer.Print(" ") 'spacing

                            ' Printer.Print(qr, 120, 120)
                            ' Printer.Print(" ") 'spacing
                            'Printer.Print(" ") 'spacing

                            Printer.DoPrint() 'Release the job for actual printing

                            Cursor = Cursors.Default

                            'Save Generated Ticket To DB
                            Dim Dp As String = StrConv(CurrentTicket.Dept, vbProperCase)
                            If Dp.Length = 2 Then Dp = Dp.ToUpper()

                            Dim Cd As String = StrConv(CurrentTicket.Cadre, vbProperCase)
                            If Cd.Length = 2 Then Cd = Cd.ToUpper()

                            SQL = "INSERT INTO tickets(staffid,cadre,dept,ticketno,ticketvalue,ticketdate,employment_status)" + "VALUES('" + CurrentTicket.StaffId + _
                                    "','" + Cd + "','" + Dp + "','" + CurrentTicket.TicketNo + "','" + CurrentTicket.TicketValue + "','" + Dt + "','" + CurrentTicket.EmploymentStatus + "')"

                            myCommand = New MySqlCommand(SQL, connection)
                            myCommand.CommandType = CommandType.Text
                            myCommand.ExecuteNonQuery()

                            'Clear Boxes
                            ClearBoxes()

                            'Log
                            fn.LogDetails("Ticket With No " + CurrentTicket.TicketNo + " And Value ₦" + FormatNumber(CurrentTicket.TicketValue.ToString.Trim, 2, TriState.False, TriState.False, TriState.True) + " Was Generated For " + CurrentTicket.StaffName.Trim.ToUpper + " With Staff Id " + CurrentTicket.StaffId + " On " + Format(DateTime.Now, "dd MMM yyyy @ h:mm tt"), "GENERATED TICKET")
                        End If
                    Else
                        Cursor = Cursors.Default

                        SelectedStaffId = ""
                        txtCadre.Text = ""
                        txtDept.Text = ""
                        txtName.Text = ""
                        txtTicketValue.Text = ""
                        lblCurrency.Text = ""
                        lblStaffID.Text = ""
                        txtTicketNo.Text = ""

                        pixQR.Image = Nothing
                        pixFingerPrintImage.Image = Nothing

                        SetStatus("")
                        SetStatus("Ticket Record For Staff With Id " + StaffId + " NOT AVAILABLE")

                        voice.Speak("Staff Ticket Record Is Not Available.")

                        'Log
                        fn.LogDetails("Ticket Record For Staff With Id " + StaffId + " Not Available", "STAFF ID NOT AVAILABLE")
                        ' MessageBox.Show("You Have Already Generated A Ticket For Today", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using

                rdr.Close()
            End If

        Catch ex As Exception
            Cursor = Cursors.Default
            ' MessageBox.Show("PrintTicket Error:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
            fn.LogDetails(ex.Message, "PRINT TICKET ERROR")
            SetStatus("")
            SetStatus("PRINTTICKET Sub ERROR: " + ex.Message)
            voice.Speak("Ticket Printing Error.")
        End Try
    End Sub

    Private Sub btnEnroll_Click(sender As Object, e As EventArgs) Handles btnEnroll.Click
        Try
            SelectedStaffId = ""
            txtCadre.Text = ""
            txtDept.Text = ""
            txtName.Text = ""
            txtTicketValue.Text = ""
            lblCurrency.Text = ""
            lblStaffID.Text = ""
            txtTicketNo.Text = ""

            pixQR.Image = Nothing
            pixFingerPrintImage.Image = Nothing

            StopCapture()

            AddHandler frmEnroll.FormClosed, AddressOf EnrollFormClosedEventHandler

            aTimer.Stop()
            frmEnroll.Show()
            Me.Close()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub EnrollFormClosedEventHandler()
        Try
            If Enrolled Then
                Enrolled = False
                BackgroundWorker1.RunWorkerAsync()
            End If
        Catch ex As Exception

        End Try
    End Sub


    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Try
            If (FPList.Count > 0) Then
                txtStatus.Text = ""
                SetStatus(FPList.Count.ToString + " Fingerprints Records Loaded!")
            End If

            If DeviceStatus Then
                SetStatus("Scan your fingerprint with the fingerprint reader." + vbCrLf)
            ElseIf DeviceStatus = False Then
                SetStatus("You CANNOT scan your fingerprint. Reader not connected." + vbCrLf)
            ElseIf FPList.Count = 0 Then
                SetStatus("You CANNOT scan your fingerprint. No staff record was loaded." + vbCrLf)
            End If

            Cursor = Cursors.Default

            aTimer.Start()
        Catch ex As Exception
            fn.LogDetails("BACKGROUNDWORKER RunWorkerCompleted ERROR: " + ex.Message, "LOAD FINGERPRINTS")
            SetStatus("BACKGROUNDWORKER RunWorkerCompleted ERROR: " + ex.Message)
            Cursor = Cursors.Default
        End Try

    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            aTimer.Stop()

            Dim Sync As Boolean = False

            'Checkif there is staff record
            Dim rdr As MySqlDataReader, SQL As String = "", CurrentTicket As New structTicket

            SQL = "SELECT * FROM staff"

            Using connection As New MySqlConnection(connStr_Local)
                connection.Open()

                Dim myCommand As New MySqlCommand()
                myCommand = New MySqlCommand(SQL, connection)
                rdr = myCommand.ExecuteReader

                If Not rdr.HasRows Then Sync = True
            End Using

            If (Sync) Then
                If fn.TestDatabaseConnection(connStr) Then
                    If fn.PingComputer(ServerAddress) Then fn.SynchronizeDatabase()
                Else
                    fn.LogDetails("BACKGROUNDWORKER DoWork ERROR: Cannot Connect To Backend Database To Pull Staff Records.", "LOAD FINGERPRINTS")
                    SetStatus("")
                    SetStatus("Cannot Connect To Backend Database To Pull Staff Records.")
                End If
            End If

            LoadFingerprints()
        Catch ex As Exception
            fn.LogDetails("BACKGROUNDWORKER DoWork ERROR: " + ex.Message, "LOAD FINGERPRINTS")
            SetStatus("")
            SetStatus("BACKGROUNDWORKER DoWork ERROR: " + ex.Message)
        End Try
    End Sub

    Private Sub aTimer_Elapsed(sender As Object, e As Timers.ElapsedEventArgs)
        Try
            Me.BackgroundWorker1.RunWorkerAsync()
        Catch ex As Exception
            fn.LogDetails("aTimer Elapsed ERROR: " + ex.Message, "LOAD FINGERPRINTS")
            SetStatus("aTimer Elapsed ERROR: " + ex.Message)
        End Try
    End Sub


    Private Sub LoadFingerprints()
        Try
            SetStatus("Loading Staff Records. Please Wait..." + vbCrLf)

            Cursor = Cursors.WaitCursor

            FPList = New List(Of AppData)

            Using connection As New MySqlConnection(connStr_Local)
                connection.Open()

                Dim cmd As New MySqlCommand("SELECT * FROM staff  ", connection)
                Dim rdr As MySqlDataReader = cmd.ExecuteReader()

                While (rdr.Read())
                    Dim RightThumb As String = "", RightIndex As String = "", LeftThumb As String = "", LeftIndex As String = "", Cnt As Integer = 0

                    If Not IsDBNull(rdr("right_thumb")) Then
                        If Not String.IsNullOrEmpty(rdr("right_thumb")) Then
                            RightThumb = rdr("right_thumb")
                            Cnt += 1
                        End If
                    End If

                    If Not IsDBNull(rdr("right_index")) Then
                        If Not String.IsNullOrEmpty(rdr("right_index")) Then
                            RightIndex = rdr("right_index")
                            Cnt += 1
                        End If
                    End If

                    If Not IsDBNull(rdr("left_thumb")) Then
                        If Not String.IsNullOrEmpty(rdr("left_thumb")) Then
                            LeftThumb = rdr("left_thumb")
                            Cnt += 1
                        End If
                    End If

                    If Not IsDBNull(rdr("left_index")) Then
                        If Not String.IsNullOrEmpty(rdr("left_index")) Then
                            LeftIndex = rdr("left_index")
                            Cnt += 1
                        End If
                    End If

                    If Cnt > 0 Then
                        Dim tmpObj As New AppData
                        ReDim tmpObj.Templates(Cnt - 1)
                        Dim FingerPrintData() As Byte = Nothing
                        Dim Template As DPFP.Template = Nothing
                        Dim I As Integer = -1

                        tmpObj.StaffId = rdr("staffid").ToString().Trim.ToUpper

                        If Not String.IsNullOrEmpty(RightThumb) Then
                            FingerPrintData = Convert.FromBase64String(RightThumb)

                            If Not IsNothing(FingerPrintData) Then
                                Template = New DPFP.Template()
                                Template.DeSerialize(FingerPrintData)
                                I += 1
                                tmpObj.Templates(I) = Template
                            End If
                        End If

                        If Not String.IsNullOrEmpty(RightIndex) Then
                            FingerPrintData = Convert.FromBase64String(RightIndex)

                            If Not IsNothing(FingerPrintData) Then
                                Template = New DPFP.Template()
                                Template.DeSerialize(FingerPrintData)
                                I += 1
                                tmpObj.Templates(I) = Template
                            End If
                        End If

                        If Not String.IsNullOrEmpty(LeftThumb) Then
                            FingerPrintData = Convert.FromBase64String(LeftThumb)

                            If Not IsNothing(FingerPrintData) Then
                                Template = New DPFP.Template()
                                Template.DeSerialize(FingerPrintData)
                                I += 1
                                tmpObj.Templates(I) = Template
                            End If
                        End If

                        If Not String.IsNullOrEmpty(LeftIndex) Then
                            FingerPrintData = Convert.FromBase64String(LeftIndex)

                            If Not IsNothing(FingerPrintData) Then
                                Template = New DPFP.Template()
                                Template.DeSerialize(FingerPrintData)
                                I += 1
                                tmpObj.Templates(I) = Template
                            End If
                        End If

                        FPList.Add(tmpObj)
                    End If
                End While

                rdr.Close()
            End Using

            Cursor = Cursors.Default
        Catch ex As Exception
            fn.LogDetails("LoadFingerprints Sub Error: " + ex.Message, "LOAD FINGERPRINTS")
            SetStatus("LoadFingerprints Sub ERROR: " + ex.Message)
            Cursor = Cursors.Default
        End Try
    End Sub


End Class