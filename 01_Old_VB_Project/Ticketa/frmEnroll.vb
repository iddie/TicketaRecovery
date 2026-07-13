Imports MySql.Data.MySqlClient

Delegate Sub FunctionCall(ByVal param)

Public Class frmEnroll
    Implements DPFP.Capture.EventHandler
    Private Delegate Sub [Function]()
    Delegate Sub SetTextCallback(ByVal [text] As String)
    Delegate Sub SetBooleanCallback(ByVal [value] As Boolean)

    Private Enroller As DPFP.Processing.Enrollment
    Private Capturer As DPFP.Capture.Capture
    Private Template As DPFP.Template

    Dim fn As New clsUserDefinedFunctions
    Dim SelectedStaffId As String
    Dim txtData As String
    Dim lblMsg As String
    Dim CurrentFinger As String

    Public SearchId As String
    Public SearchName As String

    Protected Overridable Sub Init()
        Try
            Capturer = New DPFP.Capture.Capture()
            Enroller = New DPFP.Processing.Enrollment()

            ' Create a capture operation.
            If Capturer IsNot Nothing Then
                Capturer.EventHandler = Me
            Else
                ' Subscribe for capturing events.
                SetPrompt("Cannot Initiate Capture operation!")
            End If
        Catch
            MessageBox.Show("Cannot Initiate Capture Operation!", "Ticketa Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub

    Private Sub SetStatus(ByVal [text] As String)
        Try
            ' InvokeRequired required compares the thread ID of the calling thread to the thread ID of the creating thread.
            ' If these threads are different, it returns true.
            If Me.txtStatus.InvokeRequired Then
                Dim d As New SetTextCallback(AddressOf SetStatus)
                Me.Invoke(d, New Object() {vbCrLf + [text]})
            Else
                Me.txtStatus.Text += [text] + vbCrLf
            End If
        Catch ex As Exception

        End Try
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

    Protected Overridable Sub ProcessCapture(ByVal Sample As DPFP.Sample)
        'Draw fingerprint sample image.
        DrawPicture(ConvertSampleToBitmap(Sample))

        ' Process the sample and create a feature set for the enrollment purpose.
        Dim features As DPFP.FeatureSet = ExtractFeatures(Sample, DPFP.Processing.DataPurpose.Enrollment)
        'Dim features As DPFP.FeatureSet = ExtractFeatures(Sample, DPFP.Processing.DataPurpose.Verification)

        ' Check quality of the sample and add to enroller if it's good
        If features IsNot Nothing Then
            Try
                SetStatus("The fingerprint feature set was created.")
                Enroller.AddFeatures(features)              ' Add feature set to template.

                Select Case NumberOfCapture
                    Case 1
                        If Enroller.FeaturesNeeded = 3 Then
                            While Enroller.FeaturesNeeded > 0
                                Enroller.AddFeatures(features)
                                Enroller.AddFeatures(features)
                                Enroller.AddFeatures(features)
                            End While
                        End If
                    Case 2
                        If Enroller.FeaturesNeeded = 2 Then
                            While Enroller.FeaturesNeeded > 0
                                Enroller.AddFeatures(features)
                                Enroller.AddFeatures(features)
                            End While
                        Else
                            'SetPrompt("Scan The Same Fingerprint Again.")

                            CreateObject("WScript.Shell").PopUp("Scan The Same Fingerprint Again.", 1, "Ticketa Help")
                            SetStatus("Scan The Same Fingerprint Again.")
                        End If
                    Case 3
                        If Enroller.FeaturesNeeded = 1 Then
                            While Enroller.FeaturesNeeded > 0
                                Enroller.AddFeatures(features)
                            End While
                        ElseIf (Enroller.FeaturesNeeded = 3) Or (Enroller.FeaturesNeeded = 2) Then
                            CreateObject("WScript.Shell").PopUp("Scan The Same Fingerprint Again.", 1, "Ticketa Help")
                            SetStatus("Scan The Same Fingerprint Again.")
                        End If
                    Case 4
                        If (Enroller.FeaturesNeeded = 1) Or (Enroller.FeaturesNeeded = 2) Or (Enroller.FeaturesNeeded = 3) Then
                            CreateObject("WScript.Shell").PopUp("Scan The Same Fingerprint Again.", 1, "Ticketa Help")
                            SetStatus("Scan The Same Fingerprint Again.")
                        End If
                    Case 5
                        If (Enroller.FeaturesNeeded = 1) Or (Enroller.FeaturesNeeded = 2) Or (Enroller.FeaturesNeeded = 3) Or (Enroller.FeaturesNeeded = 4) Then
                            CreateObject("WScript.Shell").PopUp("Scan The Same Fingerprint Again.", 1, "Ticketa Help")
                            SetStatus("Scan The Same Fingerprint Again.")
                        End If
                End Select
            Finally
                UpdateStatus()

                ' Check if template has been created.
                Select Case Enroller.TemplateStatus
                    Case DPFP.Processing.Enrollment.Status.Ready        ' Report success and stop capturing
                        OnTemplate(Enroller.Template)
                        ' SetPrompt("Click Close, and then click Fingerprint Verification.")
                        If Not String.IsNullOrEmpty(txtData) Then
                            If ConnectedToRemoteDB Then
                                SaveRecord() 'Save Record
                                SaveRecordLocal() 'Save Record To Local DB
                                StopCapture()
                            Else
                                MessageBox.Show("Could connect to server to save the captured data.", "Fingerprint Enrollment")
                            End If
                        End If
                    Case DPFP.Processing.Enrollment.Status.Failed       ' Report failure and restart capturing
                        Enroller.Clear()
                        StopCapture()
                        OnTemplate(Nothing)
                        StartCapture()
                End Select
            End Try
        End If
    End Sub

    Private Sub DrawPicture(ByVal bitmap As Bitmap)
        Try
            If CurrentFinger.Trim.ToUpper = "LEFT INDEX" Then
                pixLeftIndex.Image = New Bitmap(bitmap, pixLeftIndex.Size) ' fit the image into the picture box
            ElseIf CurrentFinger.Trim.ToUpper = "LEFT THUMB" Then
                pixLeftThumb.Image = New Bitmap(bitmap, pixLeftThumb.Size) ' fit the image into the picture box
            ElseIf CurrentFinger.Trim.ToUpper = "RIGHT INDEX" Then
                pixRightIndex.Image = New Bitmap(bitmap, pixRightIndex.Size) ' fit the image into the picture box
            ElseIf CurrentFinger.Trim.ToUpper = "RIGHT THUMB" Then
                pixRightThumb.Image = New Bitmap(bitmap, pixRightThumb.Size) ' fit the image into the picture box
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub SetSave(ByVal [text] As Boolean)
        Try
            ' InvokeRequired required compares the thread ID of the calling thread to the thread ID of the creating thread.
            ' If these threads are different, it returns true.
            If CurrentFinger.Trim.ToUpper = "LEFT INDEX" Then
                btnCaptureLeftIndex.Enabled = [text]
            ElseIf CurrentFinger.Trim.ToUpper = "LEFT THUMB" Then
                btnCaptureLeftThumb.Enabled = [text]
            ElseIf CurrentFinger.Trim.ToUpper = "RIGHT INDEX" Then
                btnCaptureRightIndex.Enabled = [text]
            ElseIf CurrentFinger.Trim.ToUpper = "RIGHT THUMB" Then
                btnCaptureRightThumb.Enabled = [text]
            End If
        Catch ex As Exception

        End Try
    End Sub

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

    Private Sub OnTemplate(ByVal template)
        Try
            Me.Template = template

            Dim FingerPrintData() As Byte = Nothing

            SetSave((Not template Is Nothing))
            'btnSave.Enabled = (Not template Is Nothing)

            If Not template Is Nothing Then
                'MessageBox.Show("The fingerprint template is ready for fingerprint verification.", "Fingerprint Enrollment")
                FingerPrintData = Me.Template.Bytes

                'Save
                SetData(Convert.ToBase64String(FingerPrintData))
            Else
                MessageBox.Show("Fingerprint template is not valid. Repeat fingerprint capture.", "Fingerprint Enrollment")
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub UpdateStatus()
        Try
            ' Show number of samples needed.
            SetStatus(String.Format("Fingerprint samples needed: {0}", Enroller.FeaturesNeeded))
        Catch ex As Exception

        End Try
    End Sub


    Private Sub SetPrompt(ByVal Msg As String)
        Try
            MessageBox.Show(Msg)
        Catch ex As Exception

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
            SetStatus("Fingerprint reader is disconnected.")
        Catch ex As Exception

        End Try
    End Sub

    Public Sub OnReaderConnect(ByVal Capture As Object, ByVal ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnReaderConnect
        Try
            SetStatus("Fingerprint reader is connected.")
        Catch ex As Exception

        End Try
    End Sub

    Public Sub OnFingerTouch(ByVal Capture As Object, ByVal ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnFingerTouch
        Try
            SetStatus("Fingerprint reader was touched.")
        Catch ex As Exception

        End Try
    End Sub

    Public Sub OnComplete(ByVal Capture As Object, ByVal ReaderSerialNumber As String, ByVal Sample As DPFP.Sample) Implements DPFP.Capture.EventHandler.OnComplete
        Try
            SetStatus("Fingerprint sample was captured.")

            ProcessCapture(Sample)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub OnFingerGone(ByVal Capture As Object, ByVal ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnFingerGone
        Try
            SetStatus("Finger was removed from the fingerprint reader.")
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub StartCapture()
        Try
            If Capturer IsNot Nothing Then
                Try
                    Capturer.StartCapture()
                    SetStatus("Using the fingerprint reader, scan your fingerprint.")
                Catch
                    SetStatus("Can't initiate capture!")
                End Try
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub StopCapture()
        If Capturer IsNot Nothing Then
            Try
                Capturer.StopCapture()
                SetStatus("Capture terminated")
            Catch
                SetStatus("Can't terminate capture!")
            End Try
        End If
    End Sub

    Private Sub frmEnroll_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Try
            StopCapture()
            frmPrintTicket.Show()
        Catch ex As Exception
            MessageBox.Show("Enroll Form Closed Error:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frmEnroll_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            Dim M As String = "Closing this form will cause any unsaved data to be lost. Are you sure you want to close the staff enrollment form?"

            If MessageBox.Show(M, "Ticketa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.No Then e.Cancel = True

            fn.LogDetails("Closed Enrollment Form Successfully.", "CLOSED ENROLLMENT FORM")
        Catch ex As Exception
            MessageBox.Show("Enroll Form Closing Error:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frmEnroll_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            System.Windows.Forms.Control.CheckForIllegalCrossThreadCalls = False

            pnButton.Left = (Me.Width - pnButton.Width) / 2

            If NumberOfCapture = 0 Then NumberOfCapture = 1

            txtStatus.Text = ""
            btnCaptureLeftIndex.Enabled = False
            btnCaptureLeftThumb.Enabled = False

            btnCaptureRightIndex.Enabled = False
            btnCaptureRightThumb.Enabled = False

            lblTitle.Left = 0
            lblTitle.Top = 0

            lblUser.Text = CurrentUser.Fullname

            If String.IsNullOrEmpty(ComputerIPAddress) Then ComputerIPAddress = fn.GetIPAddress().Trim
            If String.IsNullOrEmpty(ComputerName) Then ComputerName = fn.GetComputerName().Trim

            LoadRecords()

            fn.LogDetails("Opened Enrollment Form Successfully.", "OPENED ENROLLMENT FORM")
        Catch ex As Exception
            MessageBox.Show("Enroll Form Load Error:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadRecords()
        Try
            cboStaffID.Items.Clear()
            lblTotalRecords.Text = ""

            'Staff ID
            Using connection As New MySqlConnection(connStr)
                connection.Open()

                Dim SQL As String = ""

                If EmployeeStatusStored.Trim.ToUpper = "PERMANENT" Then 'Permanent
                    SQL = "SELECT staffid,staffname FROM staff WHERE (TRIM(employment_status)='Permanent') ORDER BY staffname"
                ElseIf EmployeeStatusStored.Trim.ToUpper = "NON-PERMANENT" Then 'Non-Permanent
                    SQL = "SELECT staffid,staffname FROM staff WHERE (TRIM(employment_status)<>'Permanent') ORDER BY staffname"
                ElseIf EmployeeStatusStored.Trim.ToUpper = "ALL" Then
                    SQL = "SELECT staffid,staffname FROM staff ORDER BY staffname"
                End If

                If String.IsNullOrEmpty(SQL) Then
                    MessageBox.Show("LoadRecords() ERROR:" + vbCrLf + "Database query string is empty", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    Dim cmd As New MySqlCommand(SQL, connection)
                    Dim rdr As MySqlDataReader = cmd.ExecuteReader()

                    While (rdr.Read())
                        Dim RightThumb As String = "", RightIndex As String = "", LeftThumb As String = "", LeftIndex As String = "", Cnt As Integer = 0

                        If (Not IsDBNull(rdr("staffid"))) And (Not IsDBNull(rdr("staffname"))) Then
                            cboStaffID.Items.Add(rdr("staffid").ToString.Trim.ToUpper + " (" + rdr("staffname").ToString.Trim.ToUpper + ")")
                        End If
                    End While

                    rdr.Close()

                    cboStaffID.Text = ""

                    If (cboStaffID.Items.Count > 0) Then
                        lblTotalRecords.Text = FormatNumber(cboStaffID.Items.Count, 0, TriState.False, TriState.False, TriState.True) + " STAFF RECORDS"
                    End If
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("LOADRECORDS ERROR:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Try
            SelectedStaffId = ""
            txtCadre.Text = ""
            txtDept.Text = ""
            txtName.Text = ""
            txtTicketValue.Text = ""
            lblCurrency.Text = ""
            cboStaffID.Text = ""
            cboStaffID.SelectedIndex = -1
            txtStatus.Text = ""
            CurrentFinger = ""

            pixLeftIndex.Image = Nothing
            pixLeftThumb.Image = Nothing
            pixRightIndex.Image = Nothing
            pixRightThumb.Image = Nothing

            btnCaptureLeftIndex.Enabled = False
            btnCaptureLeftThumb.Enabled = False

            btnCaptureRightIndex.Enabled = False
            btnCaptureRightThumb.Enabled = False

            cboStaffID.Items.Clear()
            lblTotalRecords.Text = ""

            StopCapture()

            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Close Button Click Error:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Try
            ClearBoxes()
        Catch ex As Exception
            MessageBox.Show("Clear Boxes Button Click Error:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cboStaffID_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboStaffID.SelectedValueChanged
        Try
            'MessageBox.Show("Selected Value: " + cboStaffID.Text)
        Catch ex As Exception
            MessageBox.Show("Staff Control Selected Value Changed Error:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cboStaffID_TextChanged(sender As Object, e As EventArgs) Handles cboStaffID.TextChanged
        Try
            Dim Staff As String = cboStaffID.Text.Trim.ToUpper

            SelectedStaffId = ""
            txtCadre.Text = ""
            txtDept.Text = ""
            txtName.Text = ""
            txtTicketValue.Text = ""
            lblCurrency.Text = ""

            pixLeftIndex.Image = Nothing
            pixLeftThumb.Image = Nothing
            pixRightIndex.Image = Nothing
            pixRightThumb.Image = Nothing

            If Not String.IsNullOrEmpty(Staff) Then
                'Get staff details
                Dim rdr As MySqlDataReader, SQL As String = "", fn As New clsUserDefinedFunctions
                Dim StaffId As String() = Staff.Split("(")

                If StaffId.Length > 1 Then
                    SQL = "SELECT * FROM staff WHERE TRIM(staffid) = '" + StaffId(0).Trim + "'"
                Else
                    SQL = "SELECT * FROM staff WHERE TRIM(staffid) = '" + Staff.Trim + "'"
                End If

                Using connection As New MySqlConnection(connStr)
                    connection.Open()

                    Dim myCommand As New MySqlCommand()
                    myCommand = New MySqlCommand(SQL, connection)
                    rdr = myCommand.ExecuteReader

                    If rdr.HasRows Then
                        rdr.Read()

                        If Not IsDBNull(rdr("staffid")) Then SelectedStaffId = rdr("staffid").ToString.Trim.ToUpper
                        If Not IsDBNull(rdr("cadre")) Then txtCadre.Text = rdr("cadre").ToString.Trim.ToUpper
                        If Not IsDBNull(rdr("dept")) Then txtDept.Text = rdr("dept").ToString.Trim.ToUpper
                        If Not IsDBNull(rdr("staffname")) Then txtName.Text = rdr("staffname").ToString.Trim.ToUpper
                        If Not IsDBNull(rdr("ticket_value")) Then
                            lblCurrency.Text = "₦"
                            txtTicketValue.Text = FormatNumber(rdr("ticket_value").ToString.Trim, 2, TriState.False, TriState.False, TriState.True)
                        End If

                        btnCaptureLeftIndex.Enabled = True
                        btnCaptureLeftThumb.Enabled = True
                        btnCaptureRightIndex.Enabled = True
                        btnCaptureRightThumb.Enabled = True

                        'Load picture
                        If Not IsDBNull(rdr("right_thumb")) Then
                            If Not String.IsNullOrEmpty(rdr("right_thumb")) Then pixRightThumb.Image = My.Resources.ResourceManager.GetObject("thumb_image")
                        End If

                        If Not IsDBNull(rdr("right_index")) Then
                            If Not String.IsNullOrEmpty(rdr("right_index")) Then pixRightIndex.Image = My.Resources.ResourceManager.GetObject("index_image")
                        End If

                        If Not IsDBNull(rdr("left_thumb")) Then
                            If Not String.IsNullOrEmpty(rdr("left_thumb")) Then pixLeftThumb.Image = My.Resources.ResourceManager.GetObject("thumb_image")
                        End If

                        If Not IsDBNull(rdr("left_index")) Then
                            If Not String.IsNullOrEmpty(rdr("left_index")) Then pixLeftIndex.Image = My.Resources.ResourceManager.GetObject("index_image")
                        End If
                    End If
                End Using

                rdr.Close()
            End If

        Catch ex As Exception
            MessageBox.Show("Staff Control Text Changed Click Error:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCaptureLeftThumb_Click(sender As Object, e As EventArgs) Handles btnCaptureLeftThumb.Click
        Try
            Dim StaffName As String = txtName.Text.Trim.ToUpper
            Dim M As String = String.Empty

            If String.IsNullOrEmpty(SelectedStaffId) Then
                M = "Please select the staff record before capturing the fingerprint."
                MessageBox.Show(M, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                cboStaffID.Focus()
                Exit Sub
            End If

            'Initialize scanner
            CurrentFinger = "LEFT THUMB"
            Init()
            StartCapture()

            InitialiseText()
            SetSave(False)
            pixLeftThumb.Image = Nothing
        Catch ex As Exception
            MessageBox.Show("Capture Left Thumb Finger Button Click ERROR:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCaptureLeftIndex_Click(sender As Object, e As EventArgs) Handles btnCaptureLeftIndex.Click
        Try
            Dim StaffName As String = txtName.Text.Trim.ToUpper
            Dim M As String = String.Empty

            If String.IsNullOrEmpty(SelectedStaffId) Then
                M = "Please select the staff record before capturing the fingerprint."
                MessageBox.Show(M, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                cboStaffID.Focus()
                Exit Sub
            End If

            'Initialize scanner
            CurrentFinger = "LEFT INDEX"
            Init()
            StartCapture()

            InitialiseText()
            SetSave(False)
            pixLeftIndex.Image = Nothing
        Catch ex As Exception
            MessageBox.Show("Capture Left Index Finger Button Click ERROR:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCaptureRightThumb_Click(sender As Object, e As EventArgs) Handles btnCaptureRightThumb.Click
        Try

            Dim StaffName As String = txtName.Text.Trim.ToUpper
            Dim M As String = String.Empty

            If String.IsNullOrEmpty(SelectedStaffId) Then
                M = "Please select the staff record before capturing the fingerprint."
                MessageBox.Show(M, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                cboStaffID.Focus()
                Exit Sub
            End If

            'Initialize scanner
            CurrentFinger = "RIGHT THUMB"
            Init()
            StartCapture()

            InitialiseText()
            SetSave(False)
            pixRightThumb.Image = Nothing
        Catch ex As Exception
            MessageBox.Show("Capture Right Thumb Finger Button Click ERROR:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCaptureRightIndex_Click(sender As Object, e As EventArgs) Handles btnCaptureRightIndex.Click
        Try
            Dim StaffName As String = txtName.Text.Trim.ToUpper
            Dim M As String = String.Empty

            If String.IsNullOrEmpty(SelectedStaffId) Then
                M = "Please select the staff record before capturing the fingerprint."
                MessageBox.Show(M, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                cboStaffID.Focus()
                Exit Sub
            End If

            'Initialize scanner
            CurrentFinger = "RIGHT INDEX"
            Init()
            StartCapture()

            InitialiseText()
            SetSave(False)
            pixRightIndex.Image = Nothing
        Catch ex As Exception
            MessageBox.Show("Capture Right Index Finger Button Click ERROR:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SaveRecord()
        Try
            If String.IsNullOrEmpty(SelectedStaffId) Then
                fn.Alert("Staff Id has not been selected. Restart the enrollment process.")
                ClearBoxes()
            Else
                Dim rdr As MySqlDataReader, SQL As String, Msg As String = ""

                'Check if staff record exists
                SQL = "SELECT * FROM staff WHERE TRIM(staffid) = '" + SelectedStaffId.Trim + "'"

                Using connection As New MySqlConnection(connStr)
                    connection.Open()

                    Dim myCommand As New MySqlCommand()
                    myCommand = New MySqlCommand(SQL, connection)
                    rdr = myCommand.ExecuteReader

                    If rdr.HasRows Then
                        If CurrentFinger.Trim.ToUpper = "LEFT INDEX" Then
                            SQL = "UPDATE staff SET left_index='" + txtData + "',uploaded=0 WHERE TRIM(staffid) = '" + SelectedStaffId.Trim + "'"
                            Msg = "LEFT INDEX record has been saved successfully."
                        ElseIf CurrentFinger.Trim.ToUpper = "LEFT THUMB" Then
                            SQL = "UPDATE staff SET left_thumb='" + txtData + "',uploaded=0 WHERE TRIM(staffid) = '" + SelectedStaffId.Trim + "'"
                            Msg = "LEFT THUMB record has been saved successfully."
                        ElseIf CurrentFinger.Trim.ToUpper = "RIGHT INDEX" Then
                            SQL = "UPDATE staff SET right_index='" + txtData + "',uploaded=0 WHERE TRIM(staffid) = '" + SelectedStaffId.Trim + "'"
                            Msg = "RIGHT INDEX record has been saved successfully."
                        ElseIf CurrentFinger.Trim.ToUpper = "RIGHT THUMB" Then
                            SQL = "UPDATE staff SET right_thumb='" + txtData + "',uploaded=0 WHERE TRIM(staffid) = '" + SelectedStaffId.Trim + "'"
                            Msg = "RIGHT THUMB record has been saved successfully."
                        End If

                        rdr.Close()

                        myCommand = New MySqlCommand(SQL, connection)
                        myCommand.CommandType = CommandType.Text
                        myCommand.ExecuteNonQuery()

                        fn.Alert(Msg)
                        SetSave(True)
                        SetStatus("")

                        frmPrintTicket.Enrolled = True

                        If CurrentFinger.Trim.ToUpper = "LEFT INDEX" Then
                            btnCaptureLeftIndex.Enabled = True
                        ElseIf CurrentFinger.Trim.ToUpper = "LEFT THUMB" Then
                            btnCaptureLeftThumb.Enabled = True
                        ElseIf CurrentFinger.Trim.ToUpper = "RIGHT INDEX" Then
                            btnCaptureRightIndex.Enabled = True
                        ElseIf CurrentFinger.Trim.ToUpper = "RIGHT THUMB" Then
                            btnCaptureRightThumb.Enabled = True
                        End If

                        'txtStatus.Text = ""
                        'CurrentFinger = ""

                        'If CheckIfAllFingersHasBeenCaptured() Then
                        '    SelectedStaffId = ""
                        '    txtCadre.Text = ""
                        '    txtDept.Text = ""
                        '    txtName.Text = ""
                        '    txtTicketValue.Text = ""
                        '    lblCurrency.Text = ""
                        '    cboStaffID.Text = ""
                        '    cboStaffID.SelectedIndex = -1
                        'End If


                    Else
                        fn.Alert("Staff record with Id " + SelectedStaffId + " was not found in the database.")
                    End If
                End Using
            End If
        Catch ex As Exception
            MessageBox.Show("SaveRecord ERROR:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SaveRecordLocal()
        Try
            If String.IsNullOrEmpty(SelectedStaffId) Then
                fn.Alert("Staff Id has not been selected. Restart the enrollment process.")
                ClearBoxes()
            Else
                Dim rdr As MySqlDataReader, SQL As String

                'Check if staff record exists
                SQL = "SELECT * FROM staff WHERE TRIM(staffid) = '" + SelectedStaffId.Trim + "'"

                Using connection As New MySqlConnection(connStr_Local)
                    connection.Open()

                    Dim myCommand As New MySqlCommand()
                    myCommand = New MySqlCommand(SQL, connection)
                    rdr = myCommand.ExecuteReader

                    If rdr.HasRows Then
                        If CurrentFinger.Trim.ToUpper = "LEFT INDEX" Then
                            SQL = "UPDATE staff SET left_index='" + txtData + "' WHERE TRIM(staffid) = '" + SelectedStaffId.Trim + "'"
                        ElseIf CurrentFinger.Trim.ToUpper = "LEFT THUMB" Then
                            SQL = "UPDATE staff SET left_thumb='" + txtData + "' WHERE TRIM(staffid) = '" + SelectedStaffId.Trim + "'"
                        ElseIf CurrentFinger.Trim.ToUpper = "RIGHT INDEX" Then
                            SQL = "UPDATE staff SET right_index='" + txtData + "' WHERE TRIM(staffid) = '" + SelectedStaffId.Trim + "'"
                        ElseIf CurrentFinger.Trim.ToUpper = "RIGHT THUMB" Then
                            SQL = "UPDATE staff SET right_thumb='" + txtData + "' WHERE TRIM(staffid) = '" + SelectedStaffId.Trim + "'"
                        End If

                        rdr.Close()

                        myCommand = New MySqlCommand(SQL, connection)
                        myCommand.CommandType = CommandType.Text
                        myCommand.ExecuteNonQuery()

                        frmPrintTicket.Enrolled = True

                        If CurrentFinger.Trim.ToUpper = "LEFT INDEX" Then
                            btnCaptureLeftIndex.Enabled = True
                        ElseIf CurrentFinger.Trim.ToUpper = "LEFT THUMB" Then
                            btnCaptureLeftThumb.Enabled = True
                        ElseIf CurrentFinger.Trim.ToUpper = "RIGHT INDEX" Then
                            btnCaptureRightIndex.Enabled = True
                        ElseIf CurrentFinger.Trim.ToUpper = "RIGHT THUMB" Then
                            btnCaptureRightThumb.Enabled = True
                        End If

                        txtStatus.Text = ""
                        CurrentFinger = ""

                        If CheckIfAllFingersHasBeenCaptured() Then
                            SelectedStaffId = ""
                            txtCadre.Text = ""
                            txtDept.Text = ""
                            txtName.Text = ""
                            txtTicketValue.Text = ""
                            lblCurrency.Text = ""
                            cboStaffID.Text = ""
                            cboStaffID.SelectedIndex = -1
                        End If

                        StopCapture()
                    Else
                        fn.Alert("Staff record with Id " + SelectedStaffId + " was not found in the desktop database.")
                    End If
                End Using
            End If
        Catch ex As Exception
            MessageBox.Show("SaveRecordLocal ERROR:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function CheckIfAllFingersHasBeenCaptured() As Boolean
        Try
            Dim rdr As MySqlDataReader, SQL As String, Ret As Boolean = False

            'Check if staff record exists
            SQL = "SELECT * FROM staff WHERE TRIM(staffid) = '" + SelectedStaffId.Trim + "'"

            Using connection As New MySqlConnection(connStr)
                connection.Open()

                Dim myCommand As New MySqlCommand()
                myCommand = New MySqlCommand(SQL, connection)
                rdr = myCommand.ExecuteReader

                If rdr.HasRows Then
                    rdr.Read()

                    Dim RightThumb As Boolean, RightIndex As Boolean, LeftThumb As Boolean, LeftIndex As Boolean

                    If Not IsDBNull(rdr("right_thumb")) Then
                        If Not String.IsNullOrEmpty(rdr("right_thumb")) Then RightThumb = True
                    End If

                    If Not IsDBNull(rdr("right_index")) Then
                        If Not String.IsNullOrEmpty(rdr("right_index")) Then RightIndex = True
                    End If

                    If Not IsDBNull(rdr("left_thumb")) Then
                        If Not String.IsNullOrEmpty(rdr("left_thumb")) Then LeftThumb = True
                    End If

                    If Not IsDBNull(rdr("left_index")) Then
                        If Not String.IsNullOrEmpty(rdr("left_index")) Then LeftIndex = True
                    End If

                    If (RightThumb And RightIndex And LeftThumb And LeftIndex) Then Ret = True
                End If
            End Using

            Return Ret
        Catch ex As Exception
            MessageBox.Show("CheckIfAllFingersHasBeenCaptured ERROR:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

   

    Private Sub ClearBoxes()
        Try
            SelectedStaffId = ""
            txtCadre.Text = ""
            txtDept.Text = ""
            txtName.Text = ""
            txtTicketValue.Text = ""
            lblCurrency.Text = ""
            cboStaffID.Text = ""
            cboStaffID.SelectedIndex = -1
            txtStatus.Text = ""
            CurrentFinger = ""

            pixLeftIndex.Image = Nothing
            pixLeftThumb.Image = Nothing
            pixRightIndex.Image = Nothing
            pixRightThumb.Image = Nothing

            btnCaptureLeftIndex.Enabled = False
            btnCaptureLeftThumb.Enabled = False

            btnCaptureRightIndex.Enabled = False
            btnCaptureRightThumb.Enabled = False

            LoadRecords()

            StopCapture()
        Catch ex As Exception
            MessageBox.Show("ClearBoxes ERROR:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            If cboStaffID.Items.Count > 0 Then
                frmSearch.ShowDialog()

                If Not String.IsNullOrEmpty(SearchId) And Not String.IsNullOrEmpty(SearchName) Then
                    For I As Integer = 0 To cboStaffID.Items.Count - 1
                        If cboStaffID.Items.Item(I).ToString.Contains(SearchId) OrElse cboStaffID.Items.Item(I).ToString.Contains(SearchName) Then
                            cboStaffID.SelectedIndex = I
                            fn.Alert("Staff With Id, " + SearchId.ToUpper + " And Name " + SearchName.ToUpper + " Was Found")
                            Exit For
                        End If
                    Next
                End If
            Else
                fn.Alert("There are no staff records to search.")
            End If

        Catch ex As Exception
            MessageBox.Show("Search Button Click ERROR:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class