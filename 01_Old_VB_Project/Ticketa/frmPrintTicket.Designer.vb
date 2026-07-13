<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrintTicket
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPrintTicket))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.lblStaff = New System.Windows.Forms.Label()
        Me.lblTicketValue = New System.Windows.Forms.Label()
        Me.lblStaffName = New System.Windows.Forms.Label()
        Me.lblDept = New System.Windows.Forms.Label()
        Me.lblCadre = New System.Windows.Forms.Label()
        Me.lblLeftThumb = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.Label()
        Me.txtDept = New System.Windows.Forms.Label()
        Me.txtCadre = New System.Windows.Forms.Label()
        Me.txtTicketValue = New System.Windows.Forms.Label()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.pixFingerPrintImage = New System.Windows.Forms.PictureBox()
        Me.lblCurrency = New System.Windows.Forms.Label()
        Me.lblStaffID = New System.Windows.Forms.Label()
        Me.pixQR = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblTicketNo = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnEnroll = New System.Windows.Forms.Button()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.grpStaffDetails = New System.Windows.Forms.GroupBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtTicketNo = New System.Windows.Forms.Label()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.pnButton = New System.Windows.Forms.Panel()
        Me.BS = New System.Windows.Forms.BindingSource(Me.components)
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        CType(Me.pixFingerPrintImage, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pixQR, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpStaffDetails.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.pnButton.SuspendLayout()
        CType(Me.BS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblStaff
        '
        Me.lblStaff.AutoSize = True
        Me.lblStaff.BackColor = System.Drawing.Color.Transparent
        Me.lblStaff.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStaff.ForeColor = System.Drawing.Color.Black
        Me.lblStaff.Location = New System.Drawing.Point(6, 312)
        Me.lblStaff.Name = "lblStaff"
        Me.lblStaff.Size = New System.Drawing.Size(91, 25)
        Me.lblStaff.TabIndex = 2
        Me.lblStaff.Text = "Staff ID:"
        Me.ToolTip1.SetToolTip(Me.lblStaff, "Staff ID")
        '
        'lblTicketValue
        '
        Me.lblTicketValue.AutoSize = True
        Me.lblTicketValue.BackColor = System.Drawing.Color.Transparent
        Me.lblTicketValue.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTicketValue.ForeColor = System.Drawing.Color.Black
        Me.lblTicketValue.Location = New System.Drawing.Point(6, 555)
        Me.lblTicketValue.Name = "lblTicketValue"
        Me.lblTicketValue.Size = New System.Drawing.Size(140, 25)
        Me.lblTicketValue.TabIndex = 10
        Me.lblTicketValue.Text = "Ticket Value:"
        Me.ToolTip1.SetToolTip(Me.lblTicketValue, "Staff Ticket Value")
        '
        'lblStaffName
        '
        Me.lblStaffName.AutoSize = True
        Me.lblStaffName.BackColor = System.Drawing.Color.Transparent
        Me.lblStaffName.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStaffName.ForeColor = System.Drawing.Color.Black
        Me.lblStaffName.Location = New System.Drawing.Point(6, 359)
        Me.lblStaffName.Name = "lblStaffName"
        Me.lblStaffName.Size = New System.Drawing.Size(126, 25)
        Me.lblStaffName.TabIndex = 4
        Me.lblStaffName.Text = "Staff Name:"
        Me.ToolTip1.SetToolTip(Me.lblStaffName, "Staff Name")
        '
        'lblDept
        '
        Me.lblDept.AutoSize = True
        Me.lblDept.BackColor = System.Drawing.Color.Transparent
        Me.lblDept.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDept.ForeColor = System.Drawing.Color.Black
        Me.lblDept.Location = New System.Drawing.Point(6, 406)
        Me.lblDept.Name = "lblDept"
        Me.lblDept.Size = New System.Drawing.Size(64, 25)
        Me.lblDept.TabIndex = 6
        Me.lblDept.Text = "Dept:"
        Me.ToolTip1.SetToolTip(Me.lblDept, "Staff Department")
        '
        'lblCadre
        '
        Me.lblCadre.AutoSize = True
        Me.lblCadre.BackColor = System.Drawing.Color.Transparent
        Me.lblCadre.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCadre.ForeColor = System.Drawing.Color.Black
        Me.lblCadre.Location = New System.Drawing.Point(6, 453)
        Me.lblCadre.Name = "lblCadre"
        Me.lblCadre.Size = New System.Drawing.Size(78, 25)
        Me.lblCadre.TabIndex = 8
        Me.lblCadre.Text = "Cadre:"
        Me.ToolTip1.SetToolTip(Me.lblCadre, "Staff Cadre")
        '
        'lblLeftThumb
        '
        Me.lblLeftThumb.AutoSize = True
        Me.lblLeftThumb.BackColor = System.Drawing.Color.Transparent
        Me.lblLeftThumb.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLeftThumb.ForeColor = System.Drawing.Color.Black
        Me.lblLeftThumb.Location = New System.Drawing.Point(7, 9)
        Me.lblLeftThumb.Name = "lblLeftThumb"
        Me.lblLeftThumb.Size = New System.Drawing.Size(115, 25)
        Me.lblLeftThumb.TabIndex = 14
        Me.lblLeftThumb.Text = "Fingerprint"
        Me.lblLeftThumb.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.ToolTip1.SetToolTip(Me.lblLeftThumb, "Fingerprint Image")
        '
        'txtName
        '
        Me.txtName.BackColor = System.Drawing.SystemColors.Control
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.txtName.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.ForeColor = System.Drawing.Color.Black
        Me.txtName.Location = New System.Drawing.Point(153, 353)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(681, 37)
        Me.txtName.TabIndex = 5
        Me.txtName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.ToolTip1.SetToolTip(Me.txtName, "Staff Name")
        '
        'txtDept
        '
        Me.txtDept.BackColor = System.Drawing.SystemColors.Control
        Me.txtDept.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.txtDept.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDept.ForeColor = System.Drawing.Color.Black
        Me.txtDept.Location = New System.Drawing.Point(153, 400)
        Me.txtDept.Name = "txtDept"
        Me.txtDept.Size = New System.Drawing.Size(681, 37)
        Me.txtDept.TabIndex = 7
        Me.txtDept.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.ToolTip1.SetToolTip(Me.txtDept, "Staff Department")
        '
        'txtCadre
        '
        Me.txtCadre.BackColor = System.Drawing.SystemColors.Control
        Me.txtCadre.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.txtCadre.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCadre.ForeColor = System.Drawing.Color.Black
        Me.txtCadre.Location = New System.Drawing.Point(153, 447)
        Me.txtCadre.Name = "txtCadre"
        Me.txtCadre.Size = New System.Drawing.Size(682, 37)
        Me.txtCadre.TabIndex = 9
        Me.txtCadre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.ToolTip1.SetToolTip(Me.txtCadre, "Staff Cadre")
        '
        'txtTicketValue
        '
        Me.txtTicketValue.BackColor = System.Drawing.Color.Transparent
        Me.txtTicketValue.Font = New System.Drawing.Font("Calibri", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTicketValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.txtTicketValue.Location = New System.Drawing.Point(175, 549)
        Me.txtTicketValue.Margin = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.txtTicketValue.Name = "txtTicketValue"
        Me.txtTicketValue.Size = New System.Drawing.Size(163, 37)
        Me.txtTicketValue.TabIndex = 11
        Me.txtTicketValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.ToolTip1.SetToolTip(Me.txtTicketValue, "Staff Ticket Value")
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.Color.Maroon
        Me.btnClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Location = New System.Drawing.Point(149, -2)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(136, 56)
        Me.btnClose.TabIndex = 27
        Me.btnClose.Text = "C&LOSE"
        Me.ToolTip1.SetToolTip(Me.btnClose, "Close enrollment form")
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Maroon
        Me.btnClear.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.Location = New System.Drawing.Point(2, -2)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(136, 56)
        Me.btnClear.TabIndex = 26
        Me.btnClear.Text = "&RESET"
        Me.ToolTip1.SetToolTip(Me.btnClear, "Clear all entries made")
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'pixFingerPrintImage
        '
        Me.pixFingerPrintImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pixFingerPrintImage.Location = New System.Drawing.Point(8, 42)
        Me.pixFingerPrintImage.Name = "pixFingerPrintImage"
        Me.pixFingerPrintImage.Padding = New System.Windows.Forms.Padding(2)
        Me.pixFingerPrintImage.Size = New System.Drawing.Size(242, 242)
        Me.pixFingerPrintImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pixFingerPrintImage.TabIndex = 45
        Me.pixFingerPrintImage.TabStop = False
        Me.ToolTip1.SetToolTip(Me.pixFingerPrintImage, "Left thumb fingerprint image")
        '
        'lblCurrency
        '
        Me.lblCurrency.BackColor = System.Drawing.Color.Transparent
        Me.lblCurrency.Font = New System.Drawing.Font("Calibri", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCurrency.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblCurrency.Location = New System.Drawing.Point(153, 549)
        Me.lblCurrency.Name = "lblCurrency"
        Me.lblCurrency.Size = New System.Drawing.Size(28, 37)
        Me.lblCurrency.TabIndex = 12
        Me.lblCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.ToolTip1.SetToolTip(Me.lblCurrency, "Staff Ticket Value")
        '
        'lblStaffID
        '
        Me.lblStaffID.BackColor = System.Drawing.SystemColors.Control
        Me.lblStaffID.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblStaffID.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStaffID.ForeColor = System.Drawing.Color.Black
        Me.lblStaffID.Location = New System.Drawing.Point(153, 306)
        Me.lblStaffID.Name = "lblStaffID"
        Me.lblStaffID.Size = New System.Drawing.Size(681, 37)
        Me.lblStaffID.TabIndex = 13
        Me.lblStaffID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.ToolTip1.SetToolTip(Me.lblStaffID, "Staff ID")
        '
        'pixQR
        '
        Me.pixQR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pixQR.Location = New System.Drawing.Point(384, 42)
        Me.pixQR.Name = "pixQR"
        Me.pixQR.Size = New System.Drawing.Size(242, 242)
        Me.pixQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pixQR.TabIndex = 46
        Me.pixQR.TabStop = False
        Me.ToolTip1.SetToolTip(Me.pixQR, "Ticket QR Code")
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(386, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(101, 25)
        Me.Label1.TabIndex = 47
        Me.Label1.Text = "QR Code"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.ToolTip1.SetToolTip(Me.Label1, "Staff to capture")
        '
        'lblTicketNo
        '
        Me.lblTicketNo.AutoSize = True
        Me.lblTicketNo.BackColor = System.Drawing.Color.Transparent
        Me.lblTicketNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTicketNo.ForeColor = System.Drawing.Color.Black
        Me.lblTicketNo.Location = New System.Drawing.Point(6, 500)
        Me.lblTicketNo.Name = "lblTicketNo"
        Me.lblTicketNo.Size = New System.Drawing.Size(111, 25)
        Me.lblTicketNo.TabIndex = 48
        Me.lblTicketNo.Text = "Ticket No:"
        Me.ToolTip1.SetToolTip(Me.lblTicketNo, "Ticket Number")
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Red
        Me.Label2.Location = New System.Drawing.Point(0, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(160, 25)
        Me.Label2.TabIndex = 54
        Me.Label2.Text = "Scan Status"
        Me.ToolTip1.SetToolTip(Me.Label2, "Fingerprint scan status")
        '
        'btnEnroll
        '
        Me.btnEnroll.BackColor = System.Drawing.Color.Olive
        Me.btnEnroll.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEnroll.ForeColor = System.Drawing.Color.White
        Me.btnEnroll.Location = New System.Drawing.Point(454, 3)
        Me.btnEnroll.Name = "btnEnroll"
        Me.btnEnroll.Size = New System.Drawing.Size(147, 56)
        Me.btnEnroll.TabIndex = 29
        Me.btnEnroll.Text = "&ENROLL"
        Me.ToolTip1.SetToolTip(Me.btnEnroll, "Close enrollment form")
        Me.btnEnroll.UseVisualStyleBackColor = False
        '
        'lblTitle
        '
        Me.lblTitle.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblTitle.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblTitle.Location = New System.Drawing.Point(441, 2)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Padding = New System.Windows.Forms.Padding(0, 0, 10, 0)
        Me.lblTitle.Size = New System.Drawing.Size(167, 22)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "PRINT STAFF TICKET"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'grpStaffDetails
        '
        Me.grpStaffDetails.BackColor = System.Drawing.Color.Transparent
        Me.grpStaffDetails.Controls.Add(Me.Panel2)
        Me.grpStaffDetails.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpStaffDetails.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpStaffDetails.Location = New System.Drawing.Point(4, 41)
        Me.grpStaffDetails.Margin = New System.Windows.Forms.Padding(3, 0, 3, 3)
        Me.grpStaffDetails.Name = "grpStaffDetails"
        Me.grpStaffDetails.Padding = New System.Windows.Forms.Padding(3, 0, 3, 3)
        Me.grpStaffDetails.Size = New System.Drawing.Size(10, 673)
        Me.grpStaffDetails.TabIndex = 0
        Me.grpStaffDetails.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.txtTicketNo)
        Me.Panel2.Controls.Add(Me.lblTicketNo)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.pixQR)
        Me.Panel2.Controls.Add(Me.lblStaffID)
        Me.Panel2.Controls.Add(Me.lblCurrency)
        Me.Panel2.Controls.Add(Me.txtTicketValue)
        Me.Panel2.Controls.Add(Me.txtCadre)
        Me.Panel2.Controls.Add(Me.txtDept)
        Me.Panel2.Controls.Add(Me.txtName)
        Me.Panel2.Controls.Add(Me.lblStaff)
        Me.Panel2.Controls.Add(Me.lblTicketValue)
        Me.Panel2.Controls.Add(Me.lblStaffName)
        Me.Panel2.Controls.Add(Me.lblDept)
        Me.Panel2.Controls.Add(Me.lblCadre)
        Me.Panel2.Controls.Add(Me.pixFingerPrintImage)
        Me.Panel2.Controls.Add(Me.lblLeftThumb)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(3, 27)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(4, 643)
        Me.Panel2.TabIndex = 1
        '
        'txtTicketNo
        '
        Me.txtTicketNo.BackColor = System.Drawing.SystemColors.Control
        Me.txtTicketNo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.txtTicketNo.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTicketNo.ForeColor = System.Drawing.Color.Black
        Me.txtTicketNo.Location = New System.Drawing.Point(153, 494)
        Me.txtTicketNo.Name = "txtTicketNo"
        Me.txtTicketNo.Size = New System.Drawing.Size(317, 37)
        Me.txtTicketNo.TabIndex = 49
        Me.txtTicketNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtStatus
        '
        Me.txtStatus.BackColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.txtStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.txtStatus.Location = New System.Drawing.Point(1, 32)
        Me.txtStatus.Margin = New System.Windows.Forms.Padding(4)
        Me.txtStatus.Multiline = True
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtStatus.Size = New System.Drawing.Size(607, 685)
        Me.txtStatus.TabIndex = 53
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.Silver
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel3.Controls.Add(Me.btnEnroll)
        Me.Panel3.Controls.Add(Me.pnButton)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel3.Location = New System.Drawing.Point(0, 724)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(609, 65)
        Me.Panel3.TabIndex = 29
        '
        'pnButton
        '
        Me.pnButton.Controls.Add(Me.btnClose)
        Me.pnButton.Controls.Add(Me.btnClear)
        Me.pnButton.Location = New System.Drawing.Point(1, 5)
        Me.pnButton.Name = "pnButton"
        Me.pnButton.Size = New System.Drawing.Size(287, 53)
        Me.pnButton.TabIndex = 28
        '
        'BackgroundWorker1
        '
        '
        'frmPrintTicket
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(609, 789)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.grpStaffDetails)
        Me.Controls.Add(Me.lblTitle)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPrintTicket"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Print Staff Ticket"
        CType(Me.pixFingerPrintImage, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pixQR, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpStaffDetails.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.pnButton.ResumeLayout(False)
        CType(Me.BS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents grpStaffDetails As System.Windows.Forms.GroupBox
    Friend WithEvents pixFingerPrintImage As System.Windows.Forms.PictureBox
    Friend WithEvents lblLeftThumb As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents txtTicketValue As System.Windows.Forms.Label
    Friend WithEvents txtCadre As System.Windows.Forms.Label
    Friend WithEvents txtDept As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.Label
    Friend WithEvents lblStaff As System.Windows.Forms.Label
    Friend WithEvents lblTicketValue As System.Windows.Forms.Label
    Friend WithEvents lblStaffName As System.Windows.Forms.Label
    Friend WithEvents lblDept As System.Windows.Forms.Label
    Friend WithEvents lblCadre As System.Windows.Forms.Label
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents lblCurrency As System.Windows.Forms.Label
    Friend WithEvents lblStaffID As System.Windows.Forms.Label
    Friend WithEvents BS As System.Windows.Forms.BindingSource
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents pixQR As System.Windows.Forms.PictureBox
    Friend WithEvents txtTicketNo As System.Windows.Forms.Label
    Friend WithEvents lblTicketNo As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Public WithEvents txtStatus As System.Windows.Forms.TextBox
    Friend WithEvents pnButton As System.Windows.Forms.Panel
    Friend WithEvents btnEnroll As System.Windows.Forms.Button
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
End Class
