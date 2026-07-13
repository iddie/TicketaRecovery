<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEnroll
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEnroll))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.cboStaffID = New System.Windows.Forms.ComboBox()
        Me.lblStaff = New System.Windows.Forms.Label()
        Me.lblTicketValue = New System.Windows.Forms.Label()
        Me.lblStaffName = New System.Windows.Forms.Label()
        Me.lblDept = New System.Windows.Forms.Label()
        Me.lblCadre = New System.Windows.Forms.Label()
        Me.lblLeftThumb = New System.Windows.Forms.Label()
        Me.lblRightThumb = New System.Windows.Forms.Label()
        Me.lblLeftIndex = New System.Windows.Forms.Label()
        Me.lblRightIndex = New System.Windows.Forms.Label()
        Me.btnCaptureLeftThumb = New System.Windows.Forms.Button()
        Me.btnCaptureLeftIndex = New System.Windows.Forms.Button()
        Me.btnCaptureRightIndex = New System.Windows.Forms.Button()
        Me.btnCaptureRightThumb = New System.Windows.Forms.Button()
        Me.txtName = New System.Windows.Forms.Label()
        Me.txtDept = New System.Windows.Forms.Label()
        Me.txtCadre = New System.Windows.Forms.Label()
        Me.txtTicketValue = New System.Windows.Forms.Label()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.lblCurrency = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.pixRightThumb = New System.Windows.Forms.PictureBox()
        Me.pixRightIndex = New System.Windows.Forms.PictureBox()
        Me.pixLeftIndex = New System.Windows.Forms.PictureBox()
        Me.pixLeftThumb = New System.Windows.Forms.PictureBox()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.grpBiometric = New System.Windows.Forms.GroupBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.grpStaffDetails = New System.Windows.Forms.GroupBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.pnButton = New System.Windows.Forms.Panel()
        Me.lblTotalRecords = New System.Windows.Forms.Label()
        CType(Me.pixRightThumb, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pixRightIndex, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pixLeftIndex, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pixLeftThumb, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpBiometric.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.grpStaffDetails.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.pnButton.SuspendLayout()
        Me.SuspendLayout()
        '
        'cboStaffID
        '
        Me.cboStaffID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.cboStaffID.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboStaffID.FormattingEnabled = True
        Me.cboStaffID.IntegralHeight = False
        Me.cboStaffID.Location = New System.Drawing.Point(152, 10)
        Me.cboStaffID.MaxDropDownItems = 10
        Me.cboStaffID.Name = "cboStaffID"
        Me.cboStaffID.Size = New System.Drawing.Size(553, 420)
        Me.cboStaffID.TabIndex = 3
        Me.ToolTip1.SetToolTip(Me.cboStaffID, "Staff ID")
        '
        'lblStaff
        '
        Me.lblStaff.AutoSize = True
        Me.lblStaff.BackColor = System.Drawing.Color.Transparent
        Me.lblStaff.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStaff.ForeColor = System.Drawing.Color.Black
        Me.lblStaff.Location = New System.Drawing.Point(4, 10)
        Me.lblStaff.Name = "lblStaff"
        Me.lblStaff.Size = New System.Drawing.Size(91, 25)
        Me.lblStaff.TabIndex = 2
        Me.lblStaff.Text = "Staff &ID:"
        Me.ToolTip1.SetToolTip(Me.lblStaff, "Staff ID")
        '
        'lblTicketValue
        '
        Me.lblTicketValue.AutoSize = True
        Me.lblTicketValue.BackColor = System.Drawing.Color.Transparent
        Me.lblTicketValue.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTicketValue.ForeColor = System.Drawing.Color.Black
        Me.lblTicketValue.Location = New System.Drawing.Point(4, 586)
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
        Me.lblStaffName.Location = New System.Drawing.Point(4, 446)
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
        Me.lblDept.Location = New System.Drawing.Point(4, 492)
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
        Me.lblCadre.Location = New System.Drawing.Point(4, 538)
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
        Me.lblLeftThumb.Location = New System.Drawing.Point(6, 9)
        Me.lblLeftThumb.Name = "lblLeftThumb"
        Me.lblLeftThumb.Size = New System.Drawing.Size(128, 25)
        Me.lblLeftThumb.TabIndex = 14
        Me.lblLeftThumb.Text = "Left Thumb:"
        Me.ToolTip1.SetToolTip(Me.lblLeftThumb, "Left thumb fingerprint image")
        '
        'lblRightThumb
        '
        Me.lblRightThumb.AutoSize = True
        Me.lblRightThumb.BackColor = System.Drawing.Color.Transparent
        Me.lblRightThumb.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRightThumb.ForeColor = System.Drawing.Color.Black
        Me.lblRightThumb.Location = New System.Drawing.Point(6, 339)
        Me.lblRightThumb.Name = "lblRightThumb"
        Me.lblRightThumb.Size = New System.Drawing.Size(141, 25)
        Me.lblRightThumb.TabIndex = 20
        Me.lblRightThumb.Text = "Right Thumb:"
        Me.ToolTip1.SetToolTip(Me.lblRightThumb, "Capture Right Thumb Fingerprint")
        '
        'lblLeftIndex
        '
        Me.lblLeftIndex.AutoSize = True
        Me.lblLeftIndex.BackColor = System.Drawing.Color.Transparent
        Me.lblLeftIndex.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLeftIndex.ForeColor = System.Drawing.Color.Black
        Me.lblLeftIndex.Location = New System.Drawing.Point(171, 9)
        Me.lblLeftIndex.Name = "lblLeftIndex"
        Me.lblLeftIndex.Size = New System.Drawing.Size(114, 25)
        Me.lblLeftIndex.TabIndex = 17
        Me.lblLeftIndex.Text = "Left Index:"
        Me.ToolTip1.SetToolTip(Me.lblLeftIndex, "Capture Left Index FIngerprint")
        '
        'lblRightIndex
        '
        Me.lblRightIndex.AutoSize = True
        Me.lblRightIndex.BackColor = System.Drawing.Color.Transparent
        Me.lblRightIndex.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRightIndex.ForeColor = System.Drawing.Color.Black
        Me.lblRightIndex.Location = New System.Drawing.Point(171, 339)
        Me.lblRightIndex.Name = "lblRightIndex"
        Me.lblRightIndex.Size = New System.Drawing.Size(127, 25)
        Me.lblRightIndex.TabIndex = 23
        Me.lblRightIndex.Text = "Right Index:"
        Me.ToolTip1.SetToolTip(Me.lblRightIndex, "Capture Right Index FIngerprint")
        '
        'btnCaptureLeftThumb
        '
        Me.btnCaptureLeftThumb.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCaptureLeftThumb.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCaptureLeftThumb.ForeColor = System.Drawing.Color.White
        Me.btnCaptureLeftThumb.Location = New System.Drawing.Point(9, 242)
        Me.btnCaptureLeftThumb.Name = "btnCaptureLeftThumb"
        Me.btnCaptureLeftThumb.Size = New System.Drawing.Size(144, 45)
        Me.btnCaptureLeftThumb.TabIndex = 15
        Me.btnCaptureLeftThumb.Text = "C&apture"
        Me.ToolTip1.SetToolTip(Me.btnCaptureLeftThumb, "Capture Left Thumb Fingerprint")
        Me.btnCaptureLeftThumb.UseVisualStyleBackColor = False
        '
        'btnCaptureLeftIndex
        '
        Me.btnCaptureLeftIndex.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCaptureLeftIndex.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCaptureLeftIndex.ForeColor = System.Drawing.Color.White
        Me.btnCaptureLeftIndex.Location = New System.Drawing.Point(171, 242)
        Me.btnCaptureLeftIndex.Name = "btnCaptureLeftIndex"
        Me.btnCaptureLeftIndex.Size = New System.Drawing.Size(144, 45)
        Me.btnCaptureLeftIndex.TabIndex = 18
        Me.btnCaptureLeftIndex.Text = "&Capture"
        Me.ToolTip1.SetToolTip(Me.btnCaptureLeftIndex, "Capture Left Index FIngerprint")
        Me.btnCaptureLeftIndex.UseVisualStyleBackColor = False
        '
        'btnCaptureRightIndex
        '
        Me.btnCaptureRightIndex.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCaptureRightIndex.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCaptureRightIndex.ForeColor = System.Drawing.Color.White
        Me.btnCaptureRightIndex.Location = New System.Drawing.Point(171, 571)
        Me.btnCaptureRightIndex.Name = "btnCaptureRightIndex"
        Me.btnCaptureRightIndex.Size = New System.Drawing.Size(144, 45)
        Me.btnCaptureRightIndex.TabIndex = 24
        Me.btnCaptureRightIndex.Text = "Captur&e"
        Me.ToolTip1.SetToolTip(Me.btnCaptureRightIndex, "Capture Right Index FIngerprint")
        Me.btnCaptureRightIndex.UseVisualStyleBackColor = False
        '
        'btnCaptureRightThumb
        '
        Me.btnCaptureRightThumb.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnCaptureRightThumb.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCaptureRightThumb.ForeColor = System.Drawing.Color.White
        Me.btnCaptureRightThumb.Location = New System.Drawing.Point(9, 571)
        Me.btnCaptureRightThumb.Name = "btnCaptureRightThumb"
        Me.btnCaptureRightThumb.Size = New System.Drawing.Size(144, 45)
        Me.btnCaptureRightThumb.TabIndex = 21
        Me.btnCaptureRightThumb.Text = "Captu&re"
        Me.ToolTip1.SetToolTip(Me.btnCaptureRightThumb, "Capture Right Thumb Fingerprint")
        Me.btnCaptureRightThumb.UseVisualStyleBackColor = False
        '
        'txtName
        '
        Me.txtName.BackColor = System.Drawing.SystemColors.Control
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.txtName.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.ForeColor = System.Drawing.Color.Black
        Me.txtName.Location = New System.Drawing.Point(152, 440)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(553, 37)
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
        Me.txtDept.Location = New System.Drawing.Point(152, 486)
        Me.txtDept.Name = "txtDept"
        Me.txtDept.Size = New System.Drawing.Size(553, 37)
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
        Me.txtCadre.Location = New System.Drawing.Point(152, 532)
        Me.txtCadre.Name = "txtCadre"
        Me.txtCadre.Size = New System.Drawing.Size(553, 37)
        Me.txtCadre.TabIndex = 9
        Me.txtCadre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.ToolTip1.SetToolTip(Me.txtCadre, "Staff Cadre")
        '
        'txtTicketValue
        '
        Me.txtTicketValue.BackColor = System.Drawing.Color.Transparent
        Me.txtTicketValue.Font = New System.Drawing.Font("Calibri", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTicketValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.txtTicketValue.Location = New System.Drawing.Point(170, 578)
        Me.txtTicketValue.Margin = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.txtTicketValue.Name = "txtTicketValue"
        Me.txtTicketValue.Size = New System.Drawing.Size(530, 37)
        Me.txtTicketValue.TabIndex = 11
        Me.txtTicketValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.ToolTip1.SetToolTip(Me.txtTicketValue, "Staff Ticket Value")
        '
        'lblUser
        '
        Me.lblUser.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblUser.BackColor = System.Drawing.Color.Transparent
        Me.lblUser.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUser.ForeColor = System.Drawing.Color.Red
        Me.lblUser.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblUser.Location = New System.Drawing.Point(932, 1)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(519, 24)
        Me.lblUser.TabIndex = 27
        Me.ToolTip1.SetToolTip(Me.lblUser, "Fingerprint module authorized by current user")
        '
        'Label1
        '
        Me.Label1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label1.Location = New System.Drawing.Point(813, 1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(113, 22)
        Me.Label1.TabIndex = 28
        Me.Label1.Text = "Authorized By:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.ToolTip1.SetToolTip(Me.Label1, "Fingerprint module authorized by current user")
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.Color.Maroon
        Me.btnClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Location = New System.Drawing.Point(226, 4)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(207, 56)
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
        Me.btnClear.Location = New System.Drawing.Point(1, 4)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(207, 56)
        Me.btnClear.TabIndex = 26
        Me.btnClear.Text = "RE&SET"
        Me.ToolTip1.SetToolTip(Me.btnClear, "Clear all entries made")
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'lblCurrency
        '
        Me.lblCurrency.BackColor = System.Drawing.Color.Transparent
        Me.lblCurrency.Font = New System.Drawing.Font("Calibri", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCurrency.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblCurrency.Location = New System.Drawing.Point(151, 578)
        Me.lblCurrency.Name = "lblCurrency"
        Me.lblCurrency.Size = New System.Drawing.Size(28, 37)
        Me.lblCurrency.TabIndex = 12
        Me.lblCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.ToolTip1.SetToolTip(Me.lblCurrency, "Staff Ticket Value")
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Red
        Me.Label2.Location = New System.Drawing.Point(549, 12)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(130, 25)
        Me.Label2.TabIndex = 52
        Me.Label2.Text = "Scan Status"
        Me.ToolTip1.SetToolTip(Me.Label2, "Fingerprint scan status")
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.OliveDrab
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ForeColor = System.Drawing.Color.White
        Me.btnSearch.Location = New System.Drawing.Point(0, 2)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(318, 56)
        Me.btnSearch.TabIndex = 29
        Me.btnSearch.Text = "SEARC&H FOR STAFF"
        Me.ToolTip1.SetToolTip(Me.btnSearch, "Clear all entries made")
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'pixRightThumb
        '
        Me.pixRightThumb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pixRightThumb.Location = New System.Drawing.Point(9, 374)
        Me.pixRightThumb.Name = "pixRightThumb"
        Me.pixRightThumb.Size = New System.Drawing.Size(144, 190)
        Me.pixRightThumb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pixRightThumb.TabIndex = 50
        Me.pixRightThumb.TabStop = False
        Me.ToolTip1.SetToolTip(Me.pixRightThumb, "Right thumb fingerprint image")
        '
        'pixRightIndex
        '
        Me.pixRightIndex.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pixRightIndex.Location = New System.Drawing.Point(171, 374)
        Me.pixRightIndex.Name = "pixRightIndex"
        Me.pixRightIndex.Size = New System.Drawing.Size(144, 190)
        Me.pixRightIndex.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pixRightIndex.TabIndex = 49
        Me.pixRightIndex.TabStop = False
        Me.ToolTip1.SetToolTip(Me.pixRightIndex, "Right index fingerprint image")
        '
        'pixLeftIndex
        '
        Me.pixLeftIndex.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pixLeftIndex.Location = New System.Drawing.Point(171, 41)
        Me.pixLeftIndex.Name = "pixLeftIndex"
        Me.pixLeftIndex.Size = New System.Drawing.Size(144, 190)
        Me.pixLeftIndex.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pixLeftIndex.TabIndex = 48
        Me.pixLeftIndex.TabStop = False
        Me.ToolTip1.SetToolTip(Me.pixLeftIndex, "Left index fingerprint image")
        '
        'pixLeftThumb
        '
        Me.pixLeftThumb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pixLeftThumb.Location = New System.Drawing.Point(9, 41)
        Me.pixLeftThumb.Name = "pixLeftThumb"
        Me.pixLeftThumb.Size = New System.Drawing.Size(144, 190)
        Me.pixLeftThumb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pixLeftThumb.TabIndex = 45
        Me.pixLeftThumb.TabStop = False
        Me.ToolTip1.SetToolTip(Me.pixLeftThumb, "Left thumb fingerprint image")
        '
        'lblTitle
        '
        Me.lblTitle.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblTitle.Font = New System.Drawing.Font("Arial Narrow", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblTitle.Location = New System.Drawing.Point(0, 1)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(311, 29)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "CAPTURE STAFF FINGERPRINT"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'grpBiometric
        '
        Me.grpBiometric.BackColor = System.Drawing.Color.SeaShell
        Me.grpBiometric.Controls.Add(Me.Panel1)
        Me.grpBiometric.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpBiometric.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpBiometric.Location = New System.Drawing.Point(730, 41)
        Me.grpBiometric.Name = "grpBiometric"
        Me.grpBiometric.Size = New System.Drawing.Size(725, 659)
        Me.grpBiometric.TabIndex = 12
        Me.grpBiometric.TabStop = False
        Me.grpBiometric.Text = "Fingerprint Details"
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.txtStatus)
        Me.Panel1.Controls.Add(Me.btnCaptureRightIndex)
        Me.Panel1.Controls.Add(Me.btnCaptureRightThumb)
        Me.Panel1.Controls.Add(Me.btnCaptureLeftIndex)
        Me.Panel1.Controls.Add(Me.btnCaptureLeftThumb)
        Me.Panel1.Controls.Add(Me.pixRightThumb)
        Me.Panel1.Controls.Add(Me.pixRightIndex)
        Me.Panel1.Controls.Add(Me.pixLeftIndex)
        Me.Panel1.Controls.Add(Me.lblRightIndex)
        Me.Panel1.Controls.Add(Me.lblLeftIndex)
        Me.Panel1.Controls.Add(Me.pixLeftThumb)
        Me.Panel1.Controls.Add(Me.lblRightThumb)
        Me.Panel1.Controls.Add(Me.lblLeftThumb)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 30)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(719, 626)
        Me.Panel1.TabIndex = 13
        '
        'txtStatus
        '
        Me.txtStatus.BackColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.txtStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.txtStatus.Location = New System.Drawing.Point(324, 41)
        Me.txtStatus.Margin = New System.Windows.Forms.Padding(4)
        Me.txtStatus.Multiline = True
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtStatus.Size = New System.Drawing.Size(386, 570)
        Me.txtStatus.TabIndex = 51
        '
        'grpStaffDetails
        '
        Me.grpStaffDetails.BackColor = System.Drawing.Color.Transparent
        Me.grpStaffDetails.Controls.Add(Me.Panel2)
        Me.grpStaffDetails.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpStaffDetails.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpStaffDetails.Location = New System.Drawing.Point(4, 41)
        Me.grpStaffDetails.Name = "grpStaffDetails"
        Me.grpStaffDetails.Size = New System.Drawing.Size(720, 659)
        Me.grpStaffDetails.TabIndex = 0
        Me.grpStaffDetails.TabStop = False
        Me.grpStaffDetails.Text = "Staff Details"
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.lblCurrency)
        Me.Panel2.Controls.Add(Me.txtTicketValue)
        Me.Panel2.Controls.Add(Me.txtCadre)
        Me.Panel2.Controls.Add(Me.txtDept)
        Me.Panel2.Controls.Add(Me.txtName)
        Me.Panel2.Controls.Add(Me.cboStaffID)
        Me.Panel2.Controls.Add(Me.lblStaff)
        Me.Panel2.Controls.Add(Me.lblTicketValue)
        Me.Panel2.Controls.Add(Me.lblStaffName)
        Me.Panel2.Controls.Add(Me.lblDept)
        Me.Panel2.Controls.Add(Me.lblCadre)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(3, 30)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(714, 626)
        Me.Panel2.TabIndex = 1
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.Silver
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel3.Controls.Add(Me.btnSearch)
        Me.Panel3.Controls.Add(Me.pnButton)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel3.Location = New System.Drawing.Point(0, 719)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1459, 65)
        Me.Panel3.TabIndex = 29
        '
        'pnButton
        '
        Me.pnButton.Controls.Add(Me.btnClose)
        Me.pnButton.Controls.Add(Me.btnClear)
        Me.pnButton.Location = New System.Drawing.Point(582, -2)
        Me.pnButton.Name = "pnButton"
        Me.pnButton.Size = New System.Drawing.Size(433, 62)
        Me.pnButton.TabIndex = 28
        '
        'lblTotalRecords
        '
        Me.lblTotalRecords.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTotalRecords.BackColor = System.Drawing.Color.Transparent
        Me.lblTotalRecords.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalRecords.ForeColor = System.Drawing.Color.Red
        Me.lblTotalRecords.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblTotalRecords.Location = New System.Drawing.Point(327, 1)
        Me.lblTotalRecords.Name = "lblTotalRecords"
        Me.lblTotalRecords.Size = New System.Drawing.Size(475, 24)
        Me.lblTotalRecords.TabIndex = 30
        Me.lblTotalRecords.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.lblTotalRecords, "Fingerprint module authorized by current user")
        '
        'frmEnroll
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1459, 784)
        Me.Controls.Add(Me.lblTotalRecords)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblUser)
        Me.Controls.Add(Me.grpStaffDetails)
        Me.Controls.Add(Me.grpBiometric)
        Me.Controls.Add(Me.lblTitle)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmEnroll"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Capture Staff Fingerprints"
        CType(Me.pixRightThumb, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pixRightIndex, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pixLeftIndex, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pixLeftThumb, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpBiometric.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.grpStaffDetails.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.pnButton.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents grpBiometric As System.Windows.Forms.GroupBox
    Friend WithEvents grpStaffDetails As System.Windows.Forms.GroupBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnCaptureRightIndex As System.Windows.Forms.Button
    Friend WithEvents btnCaptureRightThumb As System.Windows.Forms.Button
    Friend WithEvents btnCaptureLeftIndex As System.Windows.Forms.Button
    Friend WithEvents btnCaptureLeftThumb As System.Windows.Forms.Button
    Friend WithEvents pixRightThumb As System.Windows.Forms.PictureBox
    Friend WithEvents pixRightIndex As System.Windows.Forms.PictureBox
    Friend WithEvents pixLeftIndex As System.Windows.Forms.PictureBox
    Friend WithEvents lblRightIndex As System.Windows.Forms.Label
    Friend WithEvents lblLeftIndex As System.Windows.Forms.Label
    Friend WithEvents pixLeftThumb As System.Windows.Forms.PictureBox
    Friend WithEvents lblRightThumb As System.Windows.Forms.Label
    Friend WithEvents lblLeftThumb As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents txtTicketValue As System.Windows.Forms.Label
    Friend WithEvents txtCadre As System.Windows.Forms.Label
    Friend WithEvents txtDept As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.Label
    Friend WithEvents cboStaffID As System.Windows.Forms.ComboBox
    Friend WithEvents lblStaff As System.Windows.Forms.Label
    Friend WithEvents lblTicketValue As System.Windows.Forms.Label
    Friend WithEvents lblStaffName As System.Windows.Forms.Label
    Friend WithEvents lblDept As System.Windows.Forms.Label
    Friend WithEvents lblCadre As System.Windows.Forms.Label
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents lblCurrency As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Public WithEvents txtStatus As System.Windows.Forms.TextBox
    Friend WithEvents pnButton As System.Windows.Forms.Panel
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents lblTotalRecords As Label
End Class
