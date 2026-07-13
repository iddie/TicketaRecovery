<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnEnroll = New System.Windows.Forms.Button()
        Me.btnTicket = New System.Windows.Forms.Button()
        Me.picFidson = New System.Windows.Forms.PictureBox()
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.btnTestPrinterCode = New System.Windows.Forms.Button()
        CType(Me.picFidson, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(300, 11)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(291, 69)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "TICKETA"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.Maroon
        Me.btnExit.Font = New System.Drawing.Font("Arial", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.ForeColor = System.Drawing.Color.White
        Me.btnExit.Image = Global.Ticketa.My.Resources.Resources.logout
        Me.btnExit.Location = New System.Drawing.Point(182, 531)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(514, 125)
        Me.btnExit.TabIndex = 2
        Me.btnExit.Text = "E&XIT"
        Me.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.ToolTip1.SetToolTip(Me.btnExit, "Exit Ticketa")
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnEnroll
        '
        Me.btnEnroll.BackColor = System.Drawing.Color.DarkGoldenrod
        Me.btnEnroll.Font = New System.Drawing.Font("Arial", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEnroll.ForeColor = System.Drawing.Color.MistyRose
        Me.btnEnroll.Image = CType(resources.GetObject("btnEnroll.Image"), System.Drawing.Image)
        Me.btnEnroll.Location = New System.Drawing.Point(182, 362)
        Me.btnEnroll.Name = "btnEnroll"
        Me.btnEnroll.Size = New System.Drawing.Size(514, 125)
        Me.btnEnroll.TabIndex = 1
        Me.btnEnroll.Text = "&ENROLL STAFF"
        Me.btnEnroll.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnEnroll.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.ToolTip1.SetToolTip(Me.btnEnroll, "Click Here To Capture Staff Biometric Data (Fingerprint)")
        Me.btnEnroll.UseVisualStyleBackColor = False
        '
        'btnTicket
        '
        Me.btnTicket.BackColor = System.Drawing.Color.DarkGoldenrod
        Me.btnTicket.Font = New System.Drawing.Font("Arial", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTicket.ForeColor = System.Drawing.Color.MistyRose
        Me.btnTicket.Image = Global.Ticketa.My.Resources.Resources.printticket
        Me.btnTicket.Location = New System.Drawing.Point(182, 193)
        Me.btnTicket.Name = "btnTicket"
        Me.btnTicket.Size = New System.Drawing.Size(514, 125)
        Me.btnTicket.TabIndex = 0
        Me.btnTicket.Text = "&PRINT MEAL TICKET"
        Me.btnTicket.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnTicket.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.ToolTip1.SetToolTip(Me.btnTicket, "Click Here To Print Staff Ticket")
        Me.btnTicket.UseVisualStyleBackColor = False
        '
        'picFidson
        '
        Me.picFidson.BackColor = System.Drawing.Color.Transparent
        Me.picFidson.BackgroundImage = CType(resources.GetObject("picFidson.BackgroundImage"), System.Drawing.Image)
        Me.picFidson.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picFidson.Location = New System.Drawing.Point(745, 0)
        Me.picFidson.Name = "picFidson"
        Me.picFidson.Size = New System.Drawing.Size(138, 154)
        Me.picFidson.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picFidson.TabIndex = 2
        Me.picFidson.TabStop = False
        '
        'picLogo
        '
        Me.picLogo.BackColor = System.Drawing.Color.Transparent
        Me.picLogo.BackgroundImage = CType(resources.GetObject("picLogo.BackgroundImage"), System.Drawing.Image)
        Me.picLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picLogo.Location = New System.Drawing.Point(1, 0)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New System.Drawing.Size(138, 154)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picLogo.TabIndex = 1
        Me.picLogo.TabStop = False
        '
        'btnTestPrinterCode
        '
        Me.btnTestPrinterCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTestPrinterCode.Location = New System.Drawing.Point(702, 362)
        Me.btnTestPrinterCode.Name = "btnTestPrinterCode"
        Me.btnTestPrinterCode.Size = New System.Drawing.Size(168, 125)
        Me.btnTestPrinterCode.TabIndex = 3
        Me.btnTestPrinterCode.Text = "TEST CODE"
        Me.btnTestPrinterCode.UseVisualStyleBackColor = True
        Me.btnTestPrinterCode.Visible = False
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Ticketa.My.Resources.Resources.background
        Me.ClientSize = New System.Drawing.Size(882, 668)
        Me.ControlBox = False
        Me.Controls.Add(Me.btnTestPrinterCode)
        Me.Controls.Add(Me.btnEnroll)
        Me.Controls.Add(Me.btnTicket)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.picFidson)
        Me.Controls.Add(Me.picLogo)
        Me.Controls.Add(Me.lblTitle)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.picFidson, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents picLogo As System.Windows.Forms.PictureBox
    Friend WithEvents picFidson As System.Windows.Forms.PictureBox
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents btnEnroll As System.Windows.Forms.Button
    Friend WithEvents btnTicket As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents btnTestPrinterCode As System.Windows.Forms.Button

End Class
