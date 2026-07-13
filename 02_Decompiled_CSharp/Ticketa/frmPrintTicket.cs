using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Speech.Synthesis;
using System.Timers;
using System.Windows.Forms;
using DPFP;
using DPFP.Capture;
using DPFP.Processing;
using DPFP.Verification;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;
using QRCoder;
using Ticketa.My;
using Ticketa.My.Resources;

namespace Ticketa;

[DesignerGenerated]
public class frmPrintTicket : Form, DPFP.Capture.EventHandler
{
	private delegate void Function();

	public delegate void SetTextCallback(string text);

	public delegate void SetBooleanCallback(bool value);

	public struct structTicket
	{
		public string TicketDate;

		public string TicketNo;

		public string StaffId;

		public string StaffName;

		public string Dept;

		public string Cadre;

		public string EmploymentStatus;

		public string TicketValue;

		public Image QrImage;
	}

	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("btnClear")]
	private Button _btnClear;

	[CompilerGenerated]
	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[CompilerGenerated]
	[AccessedThroughProperty("btnEnroll")]
	private Button _btnEnroll;

	[CompilerGenerated]
	[AccessedThroughProperty("BackgroundWorker1")]
	private BackgroundWorker _BackgroundWorker1;

	private Verification Verificator;

	private Template Template;

	private Capture Capturer;

	private string txtData;

	private string lblMsg;

	private bool ExitApp;

	private bool DeviceStatus;

	private clsUserDefinedFunctions fn;

	private string SelectedStaffId;

	private int m_currentPageIndex;

	private IList<Stream> m_streams;

	private List<AppData> FPList;

	private Stopwatch TimeElapsed;

	private System.Timers.Timer aTimer;

	public SpeechSynthesizer voice;

	public bool Enrolled;

	[field: AccessedThroughProperty("ToolTip1")]
	internal virtual ToolTip ToolTip1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblTitle")]
	internal virtual Label lblTitle
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("grpStaffDetails")]
	internal virtual GroupBox grpStaffDetails
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("pixFingerPrintImage")]
	internal virtual PictureBox pixFingerPrintImage
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblLeftThumb")]
	internal virtual Label lblLeftThumb
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Panel2")]
	internal virtual Panel Panel2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtTicketValue")]
	internal virtual Label txtTicketValue
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtCadre")]
	internal virtual Label txtCadre
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtDept")]
	internal virtual Label txtDept
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtName")]
	internal virtual Label txtName
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblStaff")]
	internal virtual Label lblStaff
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblTicketValue")]
	internal virtual Label lblTicketValue
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblStaffName")]
	internal virtual Label lblStaffName
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblDept")]
	internal virtual Label lblDept
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblCadre")]
	internal virtual Label lblCadre
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Panel3")]
	internal virtual Panel Panel3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button btnClear
	{
		[CompilerGenerated]
		get
		{
			return _btnClear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			System.EventHandler value2 = btnClear_Click;
			Button button = _btnClear;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnClear = value;
			button = _btnClear;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnClose
	{
		[CompilerGenerated]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			System.EventHandler value2 = btnClose_Click;
			Button button = _btnClose;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnClose = value;
			button = _btnClose;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("lblCurrency")]
	internal virtual Label lblCurrency
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblStaffID")]
	internal virtual Label lblStaffID
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("BS")]
	internal virtual BindingSource BS
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label1")]
	internal virtual Label Label1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("pixQR")]
	internal virtual PictureBox pixQR
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtTicketNo")]
	internal virtual Label txtTicketNo
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblTicketNo")]
	internal virtual Label lblTicketNo
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label2")]
	internal virtual Label Label2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtStatus")]
	public virtual TextBox txtStatus
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("pnButton")]
	internal virtual Panel pnButton
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button btnEnroll
	{
		[CompilerGenerated]
		get
		{
			return _btnEnroll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			System.EventHandler value2 = btnEnroll_Click;
			Button button = _btnEnroll;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnEnroll = value;
			button = _btnEnroll;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual BackgroundWorker BackgroundWorker1
	{
		[CompilerGenerated]
		get
		{
			return _BackgroundWorker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			RunWorkerCompletedEventHandler value2 = BackgroundWorker1_RunWorkerCompleted;
			DoWorkEventHandler value3 = BackgroundWorker1_DoWork;
			BackgroundWorker backgroundWorker = _BackgroundWorker1;
			if (backgroundWorker != null)
			{
				backgroundWorker.RunWorkerCompleted -= value2;
				backgroundWorker.DoWork -= value3;
			}
			_BackgroundWorker1 = value;
			backgroundWorker = _BackgroundWorker1;
			if (backgroundWorker != null)
			{
				backgroundWorker.RunWorkerCompleted += value2;
				backgroundWorker.DoWork += value3;
			}
		}
	}

	public frmPrintTicket()
	{
		base.Activated += frmPrintTicket_Activated;
		base.FormClosed += frmPrintTicket_FormClosed;
		base.FormClosing += frmPrintTicket_FormClosing;
		base.Load += frmPrintTicket_Load;
		Verificator = new Verification();
		ExitApp = false;
		DeviceStatus = false;
		fn = new clsUserDefinedFunctions();
		voice = new SpeechSynthesizer();
		Enrolled = false;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ticketa.frmPrintTicket));
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.lblStaff = new System.Windows.Forms.Label();
		this.lblTicketValue = new System.Windows.Forms.Label();
		this.lblStaffName = new System.Windows.Forms.Label();
		this.lblDept = new System.Windows.Forms.Label();
		this.lblCadre = new System.Windows.Forms.Label();
		this.lblLeftThumb = new System.Windows.Forms.Label();
		this.txtName = new System.Windows.Forms.Label();
		this.txtDept = new System.Windows.Forms.Label();
		this.txtCadre = new System.Windows.Forms.Label();
		this.txtTicketValue = new System.Windows.Forms.Label();
		this.btnClose = new System.Windows.Forms.Button();
		this.btnClear = new System.Windows.Forms.Button();
		this.pixFingerPrintImage = new System.Windows.Forms.PictureBox();
		this.lblCurrency = new System.Windows.Forms.Label();
		this.lblStaffID = new System.Windows.Forms.Label();
		this.pixQR = new System.Windows.Forms.PictureBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblTicketNo = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnEnroll = new System.Windows.Forms.Button();
		this.lblTitle = new System.Windows.Forms.Label();
		this.grpStaffDetails = new System.Windows.Forms.GroupBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.txtTicketNo = new System.Windows.Forms.Label();
		this.txtStatus = new System.Windows.Forms.TextBox();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.pnButton = new System.Windows.Forms.Panel();
		this.BS = new System.Windows.Forms.BindingSource(this.components);
		this.BackgroundWorker1 = new System.ComponentModel.BackgroundWorker();
		((System.ComponentModel.ISupportInitialize)this.pixFingerPrintImage).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pixQR).BeginInit();
		this.grpStaffDetails.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.pnButton.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.BS).BeginInit();
		base.SuspendLayout();
		this.lblStaff.AutoSize = true;
		this.lblStaff.BackColor = System.Drawing.Color.Transparent;
		this.lblStaff.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblStaff.ForeColor = System.Drawing.Color.Black;
		this.lblStaff.Location = new System.Drawing.Point(6, 312);
		this.lblStaff.Name = "lblStaff";
		this.lblStaff.Size = new System.Drawing.Size(91, 25);
		this.lblStaff.TabIndex = 2;
		this.lblStaff.Text = "Staff ID:";
		this.ToolTip1.SetToolTip(this.lblStaff, "Staff ID");
		this.lblTicketValue.AutoSize = true;
		this.lblTicketValue.BackColor = System.Drawing.Color.Transparent;
		this.lblTicketValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTicketValue.ForeColor = System.Drawing.Color.Black;
		this.lblTicketValue.Location = new System.Drawing.Point(6, 555);
		this.lblTicketValue.Name = "lblTicketValue";
		this.lblTicketValue.Size = new System.Drawing.Size(140, 25);
		this.lblTicketValue.TabIndex = 10;
		this.lblTicketValue.Text = "Ticket Value:";
		this.ToolTip1.SetToolTip(this.lblTicketValue, "Staff Ticket Value");
		this.lblStaffName.AutoSize = true;
		this.lblStaffName.BackColor = System.Drawing.Color.Transparent;
		this.lblStaffName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblStaffName.ForeColor = System.Drawing.Color.Black;
		this.lblStaffName.Location = new System.Drawing.Point(6, 359);
		this.lblStaffName.Name = "lblStaffName";
		this.lblStaffName.Size = new System.Drawing.Size(126, 25);
		this.lblStaffName.TabIndex = 4;
		this.lblStaffName.Text = "Staff Name:";
		this.ToolTip1.SetToolTip(this.lblStaffName, "Staff Name");
		this.lblDept.AutoSize = true;
		this.lblDept.BackColor = System.Drawing.Color.Transparent;
		this.lblDept.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDept.ForeColor = System.Drawing.Color.Black;
		this.lblDept.Location = new System.Drawing.Point(6, 406);
		this.lblDept.Name = "lblDept";
		this.lblDept.Size = new System.Drawing.Size(64, 25);
		this.lblDept.TabIndex = 6;
		this.lblDept.Text = "Dept:";
		this.ToolTip1.SetToolTip(this.lblDept, "Staff Department");
		this.lblCadre.AutoSize = true;
		this.lblCadre.BackColor = System.Drawing.Color.Transparent;
		this.lblCadre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblCadre.ForeColor = System.Drawing.Color.Black;
		this.lblCadre.Location = new System.Drawing.Point(6, 453);
		this.lblCadre.Name = "lblCadre";
		this.lblCadre.Size = new System.Drawing.Size(78, 25);
		this.lblCadre.TabIndex = 8;
		this.lblCadre.Text = "Cadre:";
		this.ToolTip1.SetToolTip(this.lblCadre, "Staff Cadre");
		this.lblLeftThumb.AutoSize = true;
		this.lblLeftThumb.BackColor = System.Drawing.Color.Transparent;
		this.lblLeftThumb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLeftThumb.ForeColor = System.Drawing.Color.Black;
		this.lblLeftThumb.Location = new System.Drawing.Point(7, 9);
		this.lblLeftThumb.Name = "lblLeftThumb";
		this.lblLeftThumb.Size = new System.Drawing.Size(115, 25);
		this.lblLeftThumb.TabIndex = 14;
		this.lblLeftThumb.Text = "Fingerprint";
		this.lblLeftThumb.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.ToolTip1.SetToolTip(this.lblLeftThumb, "Fingerprint Image");
		this.txtName.BackColor = System.Drawing.SystemColors.Control;
		this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.txtName.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtName.ForeColor = System.Drawing.Color.Black;
		this.txtName.Location = new System.Drawing.Point(153, 353);
		this.txtName.Name = "txtName";
		this.txtName.Size = new System.Drawing.Size(681, 37);
		this.txtName.TabIndex = 5;
		this.txtName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.ToolTip1.SetToolTip(this.txtName, "Staff Name");
		this.txtDept.BackColor = System.Drawing.SystemColors.Control;
		this.txtDept.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.txtDept.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtDept.ForeColor = System.Drawing.Color.Black;
		this.txtDept.Location = new System.Drawing.Point(153, 400);
		this.txtDept.Name = "txtDept";
		this.txtDept.Size = new System.Drawing.Size(681, 37);
		this.txtDept.TabIndex = 7;
		this.txtDept.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.ToolTip1.SetToolTip(this.txtDept, "Staff Department");
		this.txtCadre.BackColor = System.Drawing.SystemColors.Control;
		this.txtCadre.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.txtCadre.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtCadre.ForeColor = System.Drawing.Color.Black;
		this.txtCadre.Location = new System.Drawing.Point(153, 447);
		this.txtCadre.Name = "txtCadre";
		this.txtCadre.Size = new System.Drawing.Size(682, 37);
		this.txtCadre.TabIndex = 9;
		this.txtCadre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.ToolTip1.SetToolTip(this.txtCadre, "Staff Cadre");
		this.txtTicketValue.BackColor = System.Drawing.Color.Transparent;
		this.txtTicketValue.Font = new System.Drawing.Font("Calibri", 13f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtTicketValue.ForeColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.txtTicketValue.Location = new System.Drawing.Point(175, 549);
		this.txtTicketValue.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
		this.txtTicketValue.Name = "txtTicketValue";
		this.txtTicketValue.Size = new System.Drawing.Size(163, 37);
		this.txtTicketValue.TabIndex = 11;
		this.txtTicketValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.ToolTip1.SetToolTip(this.txtTicketValue, "Staff Ticket Value");
		this.btnClose.BackColor = System.Drawing.Color.Maroon;
		this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.ForeColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(149, -2);
		this.btnClose.Name = "btnClose";
		this.btnClose.Size = new System.Drawing.Size(136, 56);
		this.btnClose.TabIndex = 27;
		this.btnClose.Text = "C&LOSE";
		this.ToolTip1.SetToolTip(this.btnClose, "Close enrollment form");
		this.btnClose.UseVisualStyleBackColor = false;
		this.btnClear.BackColor = System.Drawing.Color.Maroon;
		this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClear.ForeColor = System.Drawing.Color.White;
		this.btnClear.Location = new System.Drawing.Point(2, -2);
		this.btnClear.Name = "btnClear";
		this.btnClear.Size = new System.Drawing.Size(136, 56);
		this.btnClear.TabIndex = 26;
		this.btnClear.Text = "&RESET";
		this.ToolTip1.SetToolTip(this.btnClear, "Clear all entries made");
		this.btnClear.UseVisualStyleBackColor = false;
		this.pixFingerPrintImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pixFingerPrintImage.Location = new System.Drawing.Point(8, 42);
		this.pixFingerPrintImage.Name = "pixFingerPrintImage";
		this.pixFingerPrintImage.Padding = new System.Windows.Forms.Padding(2);
		this.pixFingerPrintImage.Size = new System.Drawing.Size(242, 242);
		this.pixFingerPrintImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pixFingerPrintImage.TabIndex = 45;
		this.pixFingerPrintImage.TabStop = false;
		this.ToolTip1.SetToolTip(this.pixFingerPrintImage, "Left thumb fingerprint image");
		this.lblCurrency.BackColor = System.Drawing.Color.Transparent;
		this.lblCurrency.Font = new System.Drawing.Font("Calibri", 13f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblCurrency.ForeColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.lblCurrency.Location = new System.Drawing.Point(153, 549);
		this.lblCurrency.Name = "lblCurrency";
		this.lblCurrency.Size = new System.Drawing.Size(28, 37);
		this.lblCurrency.TabIndex = 12;
		this.lblCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.ToolTip1.SetToolTip(this.lblCurrency, "Staff Ticket Value");
		this.lblStaffID.BackColor = System.Drawing.SystemColors.Control;
		this.lblStaffID.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.lblStaffID.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblStaffID.ForeColor = System.Drawing.Color.Black;
		this.lblStaffID.Location = new System.Drawing.Point(153, 306);
		this.lblStaffID.Name = "lblStaffID";
		this.lblStaffID.Size = new System.Drawing.Size(681, 37);
		this.lblStaffID.TabIndex = 13;
		this.lblStaffID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.ToolTip1.SetToolTip(this.lblStaffID, "Staff ID");
		this.pixQR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pixQR.Location = new System.Drawing.Point(384, 42);
		this.pixQR.Name = "pixQR";
		this.pixQR.Size = new System.Drawing.Size(242, 242);
		this.pixQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pixQR.TabIndex = 46;
		this.pixQR.TabStop = false;
		this.ToolTip1.SetToolTip(this.pixQR, "Ticket QR Code");
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.Black;
		this.Label1.Location = new System.Drawing.Point(386, 9);
		this.Label1.Name = "Label1";
		this.Label1.Size = new System.Drawing.Size(101, 25);
		this.Label1.TabIndex = 47;
		this.Label1.Text = "QR Code";
		this.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.ToolTip1.SetToolTip(this.Label1, "Staff to capture");
		this.lblTicketNo.AutoSize = true;
		this.lblTicketNo.BackColor = System.Drawing.Color.Transparent;
		this.lblTicketNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTicketNo.ForeColor = System.Drawing.Color.Black;
		this.lblTicketNo.Location = new System.Drawing.Point(6, 500);
		this.lblTicketNo.Name = "lblTicketNo";
		this.lblTicketNo.Size = new System.Drawing.Size(111, 25);
		this.lblTicketNo.TabIndex = 48;
		this.lblTicketNo.Text = "Ticket No:";
		this.ToolTip1.SetToolTip(this.lblTicketNo, "Ticket Number");
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.Red;
		this.Label2.Location = new System.Drawing.Point(0, 0);
		this.Label2.Name = "Label2";
		this.Label2.Size = new System.Drawing.Size(160, 25);
		this.Label2.TabIndex = 54;
		this.Label2.Text = "Scan Status";
		this.ToolTip1.SetToolTip(this.Label2, "Fingerprint scan status");
		this.btnEnroll.BackColor = System.Drawing.Color.Olive;
		this.btnEnroll.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnEnroll.ForeColor = System.Drawing.Color.White;
		this.btnEnroll.Location = new System.Drawing.Point(454, 3);
		this.btnEnroll.Name = "btnEnroll";
		this.btnEnroll.Size = new System.Drawing.Size(147, 56);
		this.btnEnroll.TabIndex = 29;
		this.btnEnroll.Text = "&ENROLL";
		this.ToolTip1.SetToolTip(this.btnEnroll, "Close enrollment form");
		this.btnEnroll.UseVisualStyleBackColor = false;
		this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblTitle.AutoSize = true;
		this.lblTitle.BackColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.lblTitle.Font = new System.Drawing.Font("Arial Narrow", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.Color.White;
		this.lblTitle.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
		this.lblTitle.Location = new System.Drawing.Point(441, 2);
		this.lblTitle.Name = "lblTitle";
		this.lblTitle.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
		this.lblTitle.Size = new System.Drawing.Size(167, 22);
		this.lblTitle.TabIndex = 1;
		this.lblTitle.Text = "PRINT STAFF TICKET";
		this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.grpStaffDetails.BackColor = System.Drawing.Color.Transparent;
		this.grpStaffDetails.Controls.Add(this.Panel2);
		this.grpStaffDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 14f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.grpStaffDetails.ForeColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.grpStaffDetails.Location = new System.Drawing.Point(4, 41);
		this.grpStaffDetails.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
		this.grpStaffDetails.Name = "grpStaffDetails";
		this.grpStaffDetails.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
		this.grpStaffDetails.Size = new System.Drawing.Size(10, 673);
		this.grpStaffDetails.TabIndex = 0;
		this.grpStaffDetails.TabStop = false;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.txtTicketNo);
		this.Panel2.Controls.Add(this.lblTicketNo);
		this.Panel2.Controls.Add(this.Label1);
		this.Panel2.Controls.Add(this.pixQR);
		this.Panel2.Controls.Add(this.lblStaffID);
		this.Panel2.Controls.Add(this.lblCurrency);
		this.Panel2.Controls.Add(this.txtTicketValue);
		this.Panel2.Controls.Add(this.txtCadre);
		this.Panel2.Controls.Add(this.txtDept);
		this.Panel2.Controls.Add(this.txtName);
		this.Panel2.Controls.Add(this.lblStaff);
		this.Panel2.Controls.Add(this.lblTicketValue);
		this.Panel2.Controls.Add(this.lblStaffName);
		this.Panel2.Controls.Add(this.lblDept);
		this.Panel2.Controls.Add(this.lblCadre);
		this.Panel2.Controls.Add(this.pixFingerPrintImage);
		this.Panel2.Controls.Add(this.lblLeftThumb);
		this.Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.Panel2.Location = new System.Drawing.Point(3, 27);
		this.Panel2.Name = "Panel2";
		this.Panel2.Size = new System.Drawing.Size(4, 643);
		this.Panel2.TabIndex = 1;
		this.txtTicketNo.BackColor = System.Drawing.SystemColors.Control;
		this.txtTicketNo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.txtTicketNo.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtTicketNo.ForeColor = System.Drawing.Color.Black;
		this.txtTicketNo.Location = new System.Drawing.Point(153, 494);
		this.txtTicketNo.Name = "txtTicketNo";
		this.txtTicketNo.Size = new System.Drawing.Size(317, 37);
		this.txtTicketNo.TabIndex = 49;
		this.txtTicketNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtStatus.BackColor = System.Drawing.Color.FromArgb(252, 255, 217);
		this.txtStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtStatus.ForeColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.txtStatus.Location = new System.Drawing.Point(1, 32);
		this.txtStatus.Margin = new System.Windows.Forms.Padding(4);
		this.txtStatus.Multiline = true;
		this.txtStatus.Name = "txtStatus";
		this.txtStatus.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtStatus.Size = new System.Drawing.Size(607, 685);
		this.txtStatus.TabIndex = 53;
		this.Panel3.BackColor = System.Drawing.Color.Silver;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.Panel3.Controls.Add(this.btnEnroll);
		this.Panel3.Controls.Add(this.pnButton);
		this.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.Panel3.Location = new System.Drawing.Point(0, 724);
		this.Panel3.Name = "Panel3";
		this.Panel3.Size = new System.Drawing.Size(609, 65);
		this.Panel3.TabIndex = 29;
		this.pnButton.Controls.Add(this.btnClose);
		this.pnButton.Controls.Add(this.btnClear);
		this.pnButton.Location = new System.Drawing.Point(1, 5);
		this.pnButton.Name = "pnButton";
		this.pnButton.Size = new System.Drawing.Size(287, 53);
		this.pnButton.TabIndex = 28;
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(225, 218, 208);
		base.ClientSize = new System.Drawing.Size(609, 789);
		base.Controls.Add(this.Label2);
		base.Controls.Add(this.Panel3);
		base.Controls.Add(this.txtStatus);
		base.Controls.Add(this.grpStaffDetails);
		base.Controls.Add(this.lblTitle);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmPrintTicket";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Print Staff Ticket";
		((System.ComponentModel.ISupportInitialize)this.pixFingerPrintImage).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pixQR).EndInit();
		this.grpStaffDetails.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.pnButton.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.BS).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	protected FeatureSet ExtractFeatures(Sample Sample, DataPurpose Purpose)
	{
		FeatureSet result;
		try
		{
			FeatureExtraction featureExtraction = new FeatureExtraction();
			CaptureFeedback CaptureFeedback = CaptureFeedback.None;
			FeatureSet FeatureSet = new FeatureSet();
			featureExtraction.CreateFeatureSet(Sample, Purpose, ref CaptureFeedback, ref FeatureSet);
			result = ((CaptureFeedback != CaptureFeedback.Good) ? null : FeatureSet);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	protected void UpdateStatus(int FAR)
	{
		SetStatus($"False Accept Rate (FAR) = {FAR}");
	}

	public void SetStatus(string text)
	{
		try
		{
			if (txtStatus.InvokeRequired)
			{
				SetTextCallback method = SetStatus;
				Invoke(method, text);
			}
			else
			{
				TextBox textBox;
				(textBox = txtStatus).Text = textBox.Text + text + "\r\n";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	protected virtual void Init()
	{
		try
		{
			Capturer = new Capture();
			if (Capturer != null)
			{
				Capturer.EventHandler = this;
			}
			else
			{
				fn.Alert("Cannot Initiate Capture operation!");
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			MessageBox.Show("Cannot Initiate Capture Operation!", "Ticketa Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	protected Bitmap ConvertSampleToBitmap(Sample Sample)
	{
		Bitmap result;
		try
		{
			SampleConversion sampleConversion = new SampleConversion();
			Bitmap Bitmap = null;
			sampleConversion.ConvertToPicture(Sample, ref Bitmap);
			result = Bitmap;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public void OnSampleQuality(object Capture, string ReaderSerialNumber, CaptureFeedback CaptureFeedback)
	{
		try
		{
			if (CaptureFeedback == CaptureFeedback.Good)
			{
				SetStatus("The quality of the fingerprint sample is good.");
			}
			else
			{
				SetStatus("The quality of the fingerprint sample is poor.");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void DPFP.Capture.EventHandler.OnSampleQuality(object Capture, string ReaderSerialNumber, CaptureFeedback CaptureFeedback)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OnSampleQuality
		this.OnSampleQuality(Capture, ReaderSerialNumber, CaptureFeedback);
	}

	public void OnReaderDisconnect(object Capture, string ReaderSerialNumber)
	{
		try
		{
			DeviceStatus = false;
			SetStatus("");
			SetStatus("Fingerprint reader is disconnected.\r\n");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void DPFP.Capture.EventHandler.OnReaderDisconnect(object Capture, string ReaderSerialNumber)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OnReaderDisconnect
		this.OnReaderDisconnect(Capture, ReaderSerialNumber);
	}

	public void OnReaderConnect(object Capture, string ReaderSerialNumber)
	{
		try
		{
			DeviceStatus = true;
			SetStatus("Fingerprint reader is connected.");
			if (!Information.IsNothing(FPList))
			{
				if (DeviceStatus & (FPList.Count > 0))
				{
					txtStatus.Text = "";
					SetStatus("");
					SetStatus("Scan your fingerprint with the fingerprint reader.\r\n");
					SetStatus(FPList.Count + " Fingerprints Records Loaded!");
				}
				else if (!DeviceStatus)
				{
					txtStatus.Text = "";
					SetStatus("");
					SetStatus("You CANNOT scan your fingerprint. Reader not connected.\r\n");
				}
				else if (FPList.Count == 0)
				{
					txtStatus.Text = "";
					SetStatus("");
					SetStatus("You CANNOT scan your fingerprint. No staff record was loaded.\r\n");
				}
				if (!modTicketa.ConnectedToLocalDB)
				{
					SetStatus("");
					SetStatus("LOGGING ERROR: Could not connect to desktop database.\r\n");
					SetStatus("");
					SetStatus("You CANNOT scan your fingerprint. No staff record was loaded.\r\n");
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void DPFP.Capture.EventHandler.OnReaderConnect(object Capture, string ReaderSerialNumber)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OnReaderConnect
		this.OnReaderConnect(Capture, ReaderSerialNumber);
	}

	public void OnFingerTouch(object Capture, string ReaderSerialNumber)
	{
		try
		{
			SetStatus("");
			SetStatus("Fingerprint reader was touched.");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void DPFP.Capture.EventHandler.OnFingerTouch(object Capture, string ReaderSerialNumber)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OnFingerTouch
		this.OnFingerTouch(Capture, ReaderSerialNumber);
	}

	public void OnComplete(object Capture, string ReaderSerialNumber, Sample Sample)
	{
		try
		{
			TimeElapsed = Stopwatch.StartNew();
			SetStatus("");
			SetStatus("Fingerprint was captured.");
			ProcessData(Sample);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("OnComplete ERROR:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	void DPFP.Capture.EventHandler.OnComplete(object Capture, string ReaderSerialNumber, Sample Sample)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OnComplete
		this.OnComplete(Capture, ReaderSerialNumber, Sample);
	}

	public void OnFingerGone(object Capture, string ReaderSerialNumber)
	{
		try
		{
			SetStatus("");
			SetStatus("Finger was removed from the fingerprint reader.");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void DPFP.Capture.EventHandler.OnFingerGone(object Capture, string ReaderSerialNumber)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OnFingerGone
		this.OnFingerGone(Capture, ReaderSerialNumber);
	}

	protected virtual void ProcessData(Sample Sample)
	{
		SelectedStaffId = "";
		txtCadre.Text = "";
		txtDept.Text = "";
		txtName.Text = "";
		txtTicketValue.Text = "";
		lblCurrency.Text = "";
		lblStaffID.Text = "";
		txtTicketNo.Text = "";
		pixQR.Image = null;
		DrawPicture(ConvertSampleToBitmap(Sample));
		FeatureSet featureSet = ExtractFeatures(Sample, DataPurpose.Verification);
		if (featureSet == null)
		{
			return;
		}
		new Verification.Result();
		bool flag = false;
		AppData appData = new AppData();
		if (!Information.IsNothing(FPList))
		{
			foreach (AppData fP in FPList)
			{
				Template[] array = new Template[4];
				array = fP.Templates;
				new FeatureSet();
				Verification verification = new Verification();
				Verification.Result Result = new Verification.Result();
				if (array == null || array.Count() <= 0)
				{
					continue;
				}
				Template[] array2 = array;
				foreach (Template template in array2)
				{
					if (template != null)
					{
						verification.Verify(featureSet, template, ref Result);
						if (Result.Verified)
						{
							flag = true;
							appData = fP;
							break;
						}
					}
				}
			}
			TimeElapsed.Stop();
			if (flag)
			{
				if (!string.IsNullOrEmpty(appData.StaffId))
				{
					txtStatus.Text = "";
					PrintTicket(appData.StaffId.Trim().ToUpper());
					return;
				}
				pixFingerPrintImage.Image = null;
				fn.LogDetails("The fingerprint was NOT VERIFIED.", "PRINT TICKET ERROR");
				SetStatus("");
				SetStatus("FINGERPRINT WAS NOT VERIFIED.");
				voice.Speak("Your fingerprint was not verified.");
			}
			else
			{
				pixFingerPrintImage.Image = null;
				fn.LogDetails("The fingerprint was NOT found.", "PRINT TICKET ERROR");
				SetStatus("");
				SetStatus("FINGERPRINT WAS NOT FOUND.");
				voice.Speak("Your fingerprint record was not found.");
			}
		}
		else
		{
			pixFingerPrintImage.Image = null;
			fn.LogDetails("No staff record was loaded.", "PRINT TICKET ERROR");
			SetStatus("");
			SetStatus("NO STAFF RECORD WAS LOADED.");
			voice.Speak("No staff record was loaded.");
		}
	}

	protected void StartCapture()
	{
		try
		{
			if (Capturer != null)
			{
				try
				{
					Capturer.StartCapture();
					SetStatus("");
					SetStatus("Your can scan your fingerprint using the fingerprint reader.");
					return;
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					SetStatus("");
					SetStatus("Capturing of fingerprint could not be initiated!");
					ProjectData.ClearProjectError();
					return;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			fn.LogDetails("StartCapture Sub ERROR:" + ex2.Message, "STARTCAPTURE DEVICE");
			SetStatus("");
			SetStatus("StartCapture Sub ERROR: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	protected void StopCapture()
	{
		if (Capturer != null)
		{
			try
			{
				Capturer.StopCapture();
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				SetStatus("");
				SetStatus("Can't terminate capture!");
				ProjectData.ClearProjectError();
			}
		}
	}

	private void InitialiseText()
	{
		try
		{
			if (txtStatus.InvokeRequired)
			{
				SetTextCallback method = SetStatus;
				Invoke(method, "");
			}
			else
			{
				txtStatus.Text = "";
			}
			lblMsg = "";
			txtData = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void DrawPicture(Bitmap bitmap)
	{
		try
		{
			pixFingerPrintImage.Image = new Bitmap(bitmap, pixFingerPrintImage.Size);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void UpdateStatus(string text)
	{
		try
		{
			lblMsg = text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void SetData(string text)
	{
		try
		{
			txtData = text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmPrintTicket_Activated(object sender, EventArgs e)
	{
		try
		{
			if (modTicketa.ForceClose)
			{
				Application.Exit();
			}
			if (!string.IsNullOrEmpty(modTicketa.ComputerName) & !string.IsNullOrEmpty(modTicketa.ComputerIPAddress) & !string.IsNullOrEmpty(modTicketa.DesktopId))
			{
				ClearBoxes();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmPrintTicket_FormClosed(object sender, FormClosedEventArgs e)
	{
	}

	private void frmPrintTicket_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (!ExitApp)
			{
				e.Cancel = false;
				return;
			}
			if (MessageBox.Show("Are you sure you want to exit the application?", "Ticketa", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
			{
				e.Cancel = true;
			}
			if (!string.IsNullOrEmpty(modTicketa.connStr_Local))
			{
				fn.LogDetails("Closed Print Ticket Form Successfully.", "CLOSED PRINT TICKET FORM");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			fn.LogDetails("Print Ticket Form Closing ERROR:" + ex2.Message, "PRINTTICKET FORM CLOSING");
			SetStatus("Print Ticket Form Closing ERROR: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmPrintTicket_Load(object sender, EventArgs e)
	{
		try
		{
			Control.CheckForIllegalCrossThreadCalls = false;
			if (File.Exists(modTicketa.DataFolder + "\\sipa.add"))
			{
				if (string.IsNullOrEmpty(modTicketa.ServerAddress))
				{
					MyProject.Forms.frmServerIP.ShowDialog();
				}
				else
				{
					voice.SelectVoiceByHints(VoiceGender.Female);
					voice.Volume = 100;
					voice.Rate = -2;
					modTicketa.connStr_Local = "Server=localhost;Port=3306;Database=" + modTicketa.DBName_Local + ";Uid=" + modTicketa.DBUsername_Local + ";Pwd=" + modTicketa.DBPwd_Local;
					if (fn.GetParameters())
					{
						modTicketa.connStr = "Server=" + modTicketa.ServerAddress + "; Port=3306; Database=" + modTicketa.DBName + "; Uid=" + modTicketa.DBUsername + "; Pwd=" + modTicketa.DBPwd;
						modTicketa.PixPath = modTicketa.FolderPath;
						Label2.Left = 0;
						Label2.Top = 0;
						aTimer = new System.Timers.Timer();
						aTimer.Interval = 600000.0;
						aTimer.Enabled = false;
						aTimer.Stop();
						aTimer.Elapsed += aTimer_Elapsed;
						modTicketa.CurrentUser.LogInDate = Strings.Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss");
						modTicketa.CurrentUser.Fullname = "System";
						modTicketa.CurrentUser.Email = "System";
						modTicketa.CurrentUser.LogOutDate = "";
						modTicketa.CurrentUser.ActionDate = Strings.Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss");
						modTicketa.CurrentUser.LogDate = Strings.Format(DateTime.Now, "yyyy-MM-dd");
						modTicketa.CurrentUser.LogId = fn.GetUniqueId();
						modTicketa.CurrentUser.Operation = "OPENED TICKETING PRINTING FORM";
						modTicketa.CurrentUser.Master = false;
						string text = fn.GetIPAddress().Trim();
						if (string.IsNullOrEmpty(text))
						{
							SetStatus("");
							SetStatus("LOGGING ERROR: Desktop Ip address cannot be retrieve. Please check the desktop network connection And settings. You CANNOT scan your fingerprint. Please contact the administrator.");
							voice.Speak("LOGGING ERROR: Desktop Ip address cannot be retrieve. Please check the desktop network connection and settings. You CANNOT scan your fingerprint. Please contact the administrator.");
							Cursor = Cursors.Default;
						}
						else if (string.IsNullOrEmpty(modTicketa.DesktopId))
						{
							if (string.IsNullOrEmpty(fn.GetDesktopDetails(text)))
							{
								SetStatus("");
								SetStatus("LOGGING ERROR: Desktop Id record is not found. You CANNOT scan your fingerprint. HINT - check if the record has been captured at the server or if there is a connection between the desktop and the server to synchronize the records. Please contact the administrator.");
								voice.Speak("LOGGING ERROR: Desktop Id record is not found. You CANNOT scan your fingerprint. HINT - check if the record has been captured at the server or if there is a connection between the desktop and the server to synchronize the records. Please contact the administrator.");
								Cursor = Cursors.Default;
							}
							else
							{
								Init();
								StartCapture();
								InitialiseText();
								Verificator = new Verification();
								modTicketa.ConnectedToLocalDB = fn.TestDatabaseConnection(modTicketa.connStr_Local);
								modTicketa.ConnectedToRemoteDB = fn.TestDatabaseConnection(modTicketa.connStr);
								Cursor = Cursors.WaitCursor;
								if (modTicketa.ConnectedToLocalDB)
								{
									BackgroundWorker1.RunWorkerAsync();
								}
								else
								{
									SetStatus("");
									SetStatus("You CANNOT scan your fingerprint. No staff record was loaded.");
									SetStatus("");
									SetStatus("LOGGING ERROR: Could not connect to desktop database.");
									voice.Speak("LOGGING ERROR: Could not connect to desktop database.");
									Cursor = Cursors.Default;
								}
							}
						}
						else
						{
							Init();
							StartCapture();
							InitialiseText();
							Verificator = new Verification();
							modTicketa.ConnectedToLocalDB = fn.TestDatabaseConnection(modTicketa.connStr_Local);
							modTicketa.ConnectedToRemoteDB = fn.TestDatabaseConnection(modTicketa.connStr);
							Cursor = Cursors.WaitCursor;
							if (modTicketa.ConnectedToLocalDB)
							{
								BackgroundWorker1.RunWorkerAsync();
							}
							else
							{
								SetStatus("");
								SetStatus("You CANNOT scan your fingerprint. No staff record was loaded.");
								SetStatus("");
								SetStatus("LOGGING ERROR: Could not connect to desktop database.");
								voice.Speak("LOGGING ERROR: Could not connect to desktop database.");
								Cursor = Cursors.Default;
							}
						}
					}
					else
					{
						SetStatus("");
						SetStatus("There are no system parameters in the desktop database. You CANNOT scan your fingerprint. Please contact the admin.");
						voice.Speak("LOGGING ERROR: There are no system parameters in the desktop database. You CANNOT scan your fingerprint. Please contact the administrator.");
						Cursor = Cursors.Default;
					}
				}
			}
			else if (string.IsNullOrEmpty(Interaction.InputBox("Enter Server IP Address", "Ticketa")))
			{
				Application.Exit();
			}
			fn.LogDetails("Opened Print Ticket Form Successfully.", "OPENED PRINT TICKET FORM");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			fn.LogDetails("Print Ticket Form Load ERROR:" + ex2.Message, "PRINTTICKET FORM LOAD");
			SetStatus("");
			SetStatus("Print Ticket Form Load ERROR: " + ex2.Message);
			Cursor = Cursors.Default;
			ProjectData.ClearProjectError();
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		try
		{
			ExitApp = true;
			Application.Exit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			fn.LogDetails("Close Button Click ERROR:" + ex2.Message, "CLOSE BUTTON CLICK");
			SetStatus("");
			SetStatus("Close Button Click ERROR: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ClearBoxes()
	{
		try
		{
			SelectedStaffId = "";
			txtCadre.Text = "";
			txtDept.Text = "";
			txtName.Text = "";
			txtTicketValue.Text = "";
			lblCurrency.Text = "";
			lblStaffID.Text = "";
			txtTicketNo.Text = "";
			Text = "Print Staff Ticket";
			pixQR.Image = null;
			pixFingerPrintImage.Image = null;
			StopCapture();
			Init();
			StartCapture();
			InitialiseText();
			Verificator = new Verification();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			fn.LogDetails("ClearBoxes Sub ERROR:" + ex2.Message, "CLEAR BUTTON");
			SetStatus("");
			SetStatus("ClearBoxes Sub ERROR: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnClear_Click(object sender, EventArgs e)
	{
		try
		{
			ClearBoxes();
			BackgroundWorker1.RunWorkerAsync();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			fn.LogDetails("Clear Button Click Error:" + ex2.Message, "CLEAR BUTTON");
			SetStatus("");
			SetStatus("Clear Button Click ERROR: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void PrintTicket(string StaffId)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_093a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0958: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d46: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			fn.GetParameters();
			if (string.IsNullOrEmpty(StaffId))
			{
				return;
			}
			string text = "";
			structTicket structTicket2 = default(structTicket);
			text = "SELECT * FROM staff WHERE (TRIM(staffid) = '" + StaffId.Trim() + "')";
			MySqlConnection val = new MySqlConnection(modTicketa.connStr_Local);
			MySqlDataReader val2;
			try
			{
				val.Open();
				new MySqlCommand();
				val2 = new MySqlCommand(text, val).ExecuteReader();
				if (val2.HasRows)
				{
					val2.Read();
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["staffid"])))
					{
						SelectedStaffId = val2["staffid"].ToString().Trim().ToUpper();
						lblStaffID.Text = val2["staffid"].ToString().Trim().ToUpper();
						structTicket2.StaffId = SelectedStaffId;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["cadre"])))
					{
						txtCadre.Text = val2["cadre"].ToString().Trim().ToUpper();
						structTicket2.Cadre = val2["cadre"].ToString().Trim().ToUpper();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["dept"])))
					{
						txtDept.Text = val2["dept"].ToString().Trim().ToUpper();
						structTicket2.Dept = txtDept.Text;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["staffname"])))
					{
						txtName.Text = val2["staffname"].ToString().Trim().ToUpper();
						structTicket2.StaffName = txtName.Text;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["employment_status"])))
					{
						structTicket2.EmploymentStatus = val2["employment_status"].ToString().Trim().ToUpper();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["ticket_value"])))
					{
						lblCurrency.Text = "₦";
						txtTicketValue.Text = Strings.FormatNumber(val2["ticket_value"].ToString().Trim(), 2, TriState.False, TriState.False, TriState.True);
						structTicket2.TicketValue = val2["ticket_value"].ToString();
					}
					val2.Close();
					string left = fn.CheckIfStaffHasTicket(SelectedStaffId, txtName.Text.Trim().ToUpper(), txtCadre.Text.Trim().ToUpper(), txtDept.Text.Trim().ToUpper(), structTicket2.EmploymentStatus);
					if (modTicketa.AllowMultiplePrinting != 1)
					{
						if (Operators.CompareString(left, string.Empty, TextCompare: false) != 0)
						{
							Cursor = Cursors.Default;
							SelectedStaffId = "";
							txtCadre.Text = "";
							txtDept.Text = "";
							txtName.Text = "";
							txtTicketValue.Text = "";
							lblCurrency.Text = "";
							lblStaffID.Text = "";
							txtTicketNo.Text = "";
							pixQR.Image = null;
							pixFingerPrintImage.Image = null;
							SetStatus("");
							SetStatus("You Have Already Generated A Ticket For Today.");
							voice.Speak("You Have Already Generated A Ticket For Today.");
							fn.LogDetails(txtName.Text.Trim().ToUpper() + " Tried To Generate Ticket More Than Once On " + Strings.Format(DateTime.Now, "dd MMM yyyy @ h:mm tt"), "MULTIPLE TICKET GENERATION");
						}
						else
						{
							txtTicketNo.Text = fn.GenerateTicketNumber();
							structTicket2.TicketNo = txtTicketNo.Text;
							QRCodeData val3 = new QRCodeGenerator().CreateQrCode(txtTicketNo.Text, (ECCLevel)2, false, false, (EciMode)0, -1);
							Bitmap graphic = new QRCode(val3).GetGraphic(20);
							_ = new Uri(modTicketa.DataFolder + "\\" + structTicket2.TicketNo + ".jpg").AbsoluteUri;
							pixQR.Image = graphic;
							structTicket2.QrImage = pixQR.Image;
							structTicket2.TicketDate = Strings.Format(DateTime.Now, "dd MMM yyyy @ h:mm tt");
							string text2 = Strings.Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss");
							Cursor = Cursors.WaitCursor;
							Text = "Printing Meal Ticket For " + txtName.Text + " (" + SelectedStaffId + ") For " + Strings.Format(DateAndTime.Now, "dd MMMM yyyy") + "...";
							PrintingFormat printingFormat = new PrintingFormat();
							_ = (Image)Resources.ResourceManager.GetObject("fidson");
							_ = pixQR.Image;
							Printer.NewPrint();
							int[] array = new int[3] { 100, 100, 100 };
							StringFormat[] array2 = new StringFormat[3] { printingFormat.MidLeft, printingFormat.MidCenter, printingFormat.MidCenter };
							Printer.SetFont("Arial", 14f, FontStyle.Bold);
							array2 = new StringFormat[1] { printingFormat.MidCenter };
							array = new int[1] { 280 };
							Printer.Print("MEAL TICKET", array, array2);
							Printer.Print(".................................................");
							Printer.Print(" ");
							array2 = new StringFormat[3] { printingFormat.MidLeft, printingFormat.MidLeft, printingFormat.MidLeft };
							array = new int[3] { 85, 13, 182 };
							Printer.SetFont("Arial", 11f, FontStyle.Bold);
							Printer.Print("Ticket No;:;" + structTicket2.TicketNo, array, array2);
							Printer.Print(" ");
							Printer.SetFont("Arial", 8f, FontStyle.Bold);
							Printer.Print("Date;:;" + structTicket2.TicketDate, array, array2);
							Printer.Print(" ");
							Printer.Print("Staff ID;:;" + structTicket2.StaffId, array, array2);
							Printer.Print(" ");
							Printer.Print("Staff Name;:;" + structTicket2.StaffName, array, array2);
							Printer.Print(" ");
							Printer.Print("Dept;:;" + structTicket2.Dept.ToUpper(), array, array2);
							Printer.Print(" ");
							Printer.Print("Cadre;:;" + structTicket2.Cadre, array, array2);
							Printer.Print(" ");
							Printer.Print("Ticket Value;:;₦ " + Strings.FormatNumber(structTicket2.TicketValue.ToString().Trim(), 2, TriState.False, TriState.False, TriState.True), array, array2);
							Printer.Print(" ");
							Printer.DoPrint();
							Cursor = Cursors.Default;
							string text3 = Strings.StrConv(structTicket2.Dept, VbStrConv.ProperCase);
							if (text3.Length == 2)
							{
								text3 = text3.ToUpper();
							}
							string text4 = Strings.StrConv(structTicket2.Cadre, VbStrConv.ProperCase);
							if (text4.Length == 2)
							{
								text4 = text4.ToUpper();
							}
							text = "INSERT INTO tickets(staffid,cadre,dept,ticketno,ticketvalue,ticketdate,employment_status)VALUES('" + structTicket2.StaffId + "','" + text4 + "','" + text3 + "','" + structTicket2.TicketNo + "','" + structTicket2.TicketValue + "','" + text2 + "','" + structTicket2.EmploymentStatus + "')";
							new MySqlCommand(text, val)
							{
								CommandType = CommandType.Text
							}.ExecuteNonQuery();
							ClearBoxes();
							fn.LogDetails("Ticket With No " + structTicket2.TicketNo + " And Value ₦" + Strings.FormatNumber(structTicket2.TicketValue.ToString().Trim(), 2, TriState.False, TriState.False, TriState.True) + " Was Generated For " + structTicket2.StaffName.Trim().ToUpper() + " With Staff Id " + structTicket2.StaffId + " On " + Strings.Format(DateTime.Now, "dd MMM yyyy @ h:mm tt"), "GENERATED TICKET");
						}
					}
					else
					{
						if (Operators.CompareString(left, string.Empty, TextCompare: false) != 0)
						{
							txtTicketNo.Text = left;
							structTicket2.TicketNo = txtTicketNo.Text;
						}
						else
						{
							txtTicketNo.Text = fn.GenerateTicketNumber();
							structTicket2.TicketNo = txtTicketNo.Text;
						}
						QRCodeData val4 = new QRCodeGenerator().CreateQrCode(txtTicketNo.Text, (ECCLevel)2, false, false, (EciMode)0, -1);
						Bitmap graphic2 = new QRCode(val4).GetGraphic(20);
						_ = new Uri(modTicketa.DataFolder + "\\" + structTicket2.TicketNo + ".jpg").AbsoluteUri;
						pixQR.Image = graphic2;
						structTicket2.QrImage = pixQR.Image;
						structTicket2.TicketDate = Strings.Format(DateTime.Now, "dd MMM yyyy @ h:mm tt");
						string text5 = Strings.Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss");
						Cursor = Cursors.WaitCursor;
						Text = "Printing Meal Ticket For " + txtName.Text + " (" + SelectedStaffId + ") For " + Strings.Format(DateAndTime.Now, "dd MMMM yyyy") + "...";
						PrintingFormat printingFormat2 = new PrintingFormat();
						_ = (Image)Resources.ResourceManager.GetObject("fidson");
						_ = pixQR.Image;
						Printer.NewPrint();
						int[] array3 = new int[3] { 100, 100, 100 };
						StringFormat[] array4 = new StringFormat[3] { printingFormat2.MidLeft, printingFormat2.MidCenter, printingFormat2.MidCenter };
						Printer.SetFont("Arial", 14f, FontStyle.Bold);
						array4 = new StringFormat[1] { printingFormat2.MidCenter };
						array3 = new int[1] { 280 };
						Printer.Print("MEAL TICKET", array3, array4);
						Printer.Print(".................................................");
						Printer.Print(" ");
						array4 = new StringFormat[3] { printingFormat2.MidLeft, printingFormat2.MidLeft, printingFormat2.MidLeft };
						array3 = new int[3] { 85, 13, 182 };
						Printer.SetFont("Arial", 11f, FontStyle.Bold);
						Printer.Print("Ticket No;:;" + structTicket2.TicketNo, array3, array4);
						Printer.Print(" ");
						Printer.SetFont("Arial", 8f, FontStyle.Bold);
						Printer.Print("Date;:;" + structTicket2.TicketDate, array3, array4);
						Printer.Print(" ");
						Printer.Print("Staff ID;:;" + structTicket2.StaffId, array3, array4);
						Printer.Print(" ");
						Printer.Print("Staff Name;:;" + structTicket2.StaffName, array3, array4);
						Printer.Print(" ");
						Printer.Print("Dept;:;" + structTicket2.Dept.ToUpper(), array3, array4);
						Printer.Print(" ");
						Printer.Print("Cadre;:;" + structTicket2.Cadre, array3, array4);
						Printer.Print(" ");
						Printer.Print("Ticket Value;:;₦ " + Strings.FormatNumber(structTicket2.TicketValue.ToString().Trim(), 2, TriState.False, TriState.False, TriState.True), array3, array4);
						Printer.Print(" ");
						Printer.DoPrint();
						Cursor = Cursors.Default;
						string text6 = Strings.StrConv(structTicket2.Dept, VbStrConv.ProperCase);
						if (text6.Length == 2)
						{
							text6 = text6.ToUpper();
						}
						string text7 = Strings.StrConv(structTicket2.Cadre, VbStrConv.ProperCase);
						if (text7.Length == 2)
						{
							text7 = text7.ToUpper();
						}
						text = "INSERT INTO tickets(staffid,cadre,dept,ticketno,ticketvalue,ticketdate,employment_status)VALUES('" + structTicket2.StaffId + "','" + text7 + "','" + text6 + "','" + structTicket2.TicketNo + "','" + structTicket2.TicketValue + "','" + text5 + "','" + structTicket2.EmploymentStatus + "')";
						new MySqlCommand(text, val)
						{
							CommandType = CommandType.Text
						}.ExecuteNonQuery();
						ClearBoxes();
						fn.LogDetails("Ticket With No " + structTicket2.TicketNo + " And Value ₦" + Strings.FormatNumber(structTicket2.TicketValue.ToString().Trim(), 2, TriState.False, TriState.False, TriState.True) + " Was Generated For " + structTicket2.StaffName.Trim().ToUpper() + " With Staff Id " + structTicket2.StaffId + " On " + Strings.Format(DateTime.Now, "dd MMM yyyy @ h:mm tt"), "GENERATED TICKET");
					}
				}
				else
				{
					Cursor = Cursors.Default;
					SelectedStaffId = "";
					txtCadre.Text = "";
					txtDept.Text = "";
					txtName.Text = "";
					txtTicketValue.Text = "";
					lblCurrency.Text = "";
					lblStaffID.Text = "";
					txtTicketNo.Text = "";
					pixQR.Image = null;
					pixFingerPrintImage.Image = null;
					SetStatus("");
					SetStatus("Ticket Record For Staff With Id " + StaffId + " NOT AVAILABLE");
					voice.Speak("Staff Ticket Record Is Not Available.");
					fn.LogDetails("Ticket Record For Staff With Id " + StaffId + " Not Available", "STAFF ID NOT AVAILABLE");
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			val2.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			fn.LogDetails(ex2.Message, "PRINT TICKET ERROR");
			SetStatus("");
			SetStatus("PRINTTICKET Sub ERROR: " + ex2.Message);
			voice.Speak("Ticket Printing Error.");
			ProjectData.ClearProjectError();
		}
	}

	private void btnEnroll_Click(object sender, EventArgs e)
	{
		try
		{
			SelectedStaffId = "";
			txtCadre.Text = "";
			txtDept.Text = "";
			txtName.Text = "";
			txtTicketValue.Text = "";
			lblCurrency.Text = "";
			lblStaffID.Text = "";
			txtTicketNo.Text = "";
			pixQR.Image = null;
			pixFingerPrintImage.Image = null;
			StopCapture();
			MyProject.Forms.frmEnroll.FormClosed += [SpecialName] (object a0, FormClosedEventArgs a1) =>
			{
				EnrollFormClosedEventHandler();
			};
			aTimer.Stop();
			MyProject.Forms.frmEnroll.Show();
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void EnrollFormClosedEventHandler()
	{
		try
		{
			if (Enrolled)
			{
				Enrolled = false;
				BackgroundWorker1.RunWorkerAsync();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BackgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			if (FPList.Count > 0)
			{
				txtStatus.Text = "";
				SetStatus(FPList.Count + " Fingerprints Records Loaded!");
			}
			if (DeviceStatus)
			{
				SetStatus("Scan your fingerprint with the fingerprint reader.\r\n");
			}
			else if (!DeviceStatus)
			{
				SetStatus("You CANNOT scan your fingerprint. Reader not connected.\r\n");
			}
			else if (FPList.Count == 0)
			{
				SetStatus("You CANNOT scan your fingerprint. No staff record was loaded.\r\n");
			}
			Cursor = Cursors.Default;
			aTimer.Start();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			fn.LogDetails("BACKGROUNDWORKER RunWorkerCompleted ERROR: " + ex2.Message, "LOAD FINGERPRINTS");
			SetStatus("BACKGROUNDWORKER RunWorkerCompleted ERROR: " + ex2.Message);
			Cursor = Cursors.Default;
			ProjectData.ClearProjectError();
		}
	}

	private void BackgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			aTimer.Stop();
			bool flag = false;
			string text = "";
			text = "SELECT * FROM staff";
			MySqlConnection val = new MySqlConnection(modTicketa.connStr_Local);
			try
			{
				val.Open();
				new MySqlCommand();
				if (!new MySqlCommand(text, val).ExecuteReader().HasRows)
				{
					flag = true;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (flag)
			{
				if (fn.TestDatabaseConnection(modTicketa.connStr))
				{
					if (fn.PingComputer(modTicketa.ServerAddress))
					{
						fn.SynchronizeDatabase();
					}
				}
				else
				{
					fn.LogDetails("BACKGROUNDWORKER DoWork ERROR: Cannot Connect To Backend Database To Pull Staff Records.", "LOAD FINGERPRINTS");
					SetStatus("");
					SetStatus("Cannot Connect To Backend Database To Pull Staff Records.");
				}
			}
			LoadFingerprints();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			fn.LogDetails("BACKGROUNDWORKER DoWork ERROR: " + ex2.Message, "LOAD FINGERPRINTS");
			SetStatus("");
			SetStatus("BACKGROUNDWORKER DoWork ERROR: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void aTimer_Elapsed(object sender, ElapsedEventArgs e)
	{
		try
		{
			BackgroundWorker1.RunWorkerAsync();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			fn.LogDetails("aTimer Elapsed ERROR: " + ex2.Message, "LOAD FINGERPRINTS");
			SetStatus("aTimer Elapsed ERROR: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void LoadFingerprints()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			try
			{
				SetStatus("Loading Staff Records. Please Wait...\r\n");
				Cursor = Cursors.WaitCursor;
				FPList = new List<AppData>();
				MySqlConnection val = new MySqlConnection(modTicketa.connStr_Local);
				try
				{
					val.Open();
					MySqlDataReader val2 = new MySqlCommand("SELECT * FROM staff  ", val).ExecuteReader();
					while (val2.Read())
					{
						string text = "";
						string text2 = "";
						string text3 = "";
						string text4 = "";
						int num = 0;
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["right_thumb"])) && !string.IsNullOrEmpty(Conversions.ToString(val2["right_thumb"])))
						{
							text = Conversions.ToString(val2["right_thumb"]);
							num++;
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["right_index"])) && !string.IsNullOrEmpty(Conversions.ToString(val2["right_index"])))
						{
							text2 = Conversions.ToString(val2["right_index"]);
							num++;
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["left_thumb"])) && !string.IsNullOrEmpty(Conversions.ToString(val2["left_thumb"])))
						{
							text3 = Conversions.ToString(val2["left_thumb"]);
							num++;
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["left_index"])) && !string.IsNullOrEmpty(Conversions.ToString(val2["left_index"])))
						{
							text4 = Conversions.ToString(val2["left_index"]);
							num++;
						}
						if (num <= 0)
						{
							continue;
						}
						AppData appData = new AppData();
						appData.Templates = new Template[num - 1 + 1];
						byte[] array = null;
						Template template = null;
						int num2 = -1;
						appData.StaffId = val2["staffid"].ToString().Trim().ToUpper();
						if (!string.IsNullOrEmpty(text))
						{
							array = Convert.FromBase64String(text);
							if (!Information.IsNothing(array))
							{
								template = new Template();
								template.DeSerialize(array);
								num2++;
								appData.Templates[num2] = template;
							}
						}
						if (!string.IsNullOrEmpty(text2))
						{
							array = Convert.FromBase64String(text2);
							if (!Information.IsNothing(array))
							{
								template = new Template();
								template.DeSerialize(array);
								num2++;
								appData.Templates[num2] = template;
							}
						}
						if (!string.IsNullOrEmpty(text3))
						{
							array = Convert.FromBase64String(text3);
							if (!Information.IsNothing(array))
							{
								template = new Template();
								template.DeSerialize(array);
								num2++;
								appData.Templates[num2] = template;
							}
						}
						if (!string.IsNullOrEmpty(text4))
						{
							array = Convert.FromBase64String(text4);
							if (!Information.IsNothing(array))
							{
								template = new Template();
								template.DeSerialize(array);
								num2++;
								appData.Templates[num2] = template;
							}
						}
						FPList.Add(appData);
					}
					val2.Close();
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				Cursor = Cursors.Default;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				fn.LogDetails("LoadFingerprints Sub Error: " + ex2.Message, "LOAD FINGERPRINTS");
				SetStatus("LoadFingerprints Sub ERROR: " + ex2.Message);
				Cursor = Cursors.Default;
				ProjectData.ClearProjectError();
			}
		}
	}
}
