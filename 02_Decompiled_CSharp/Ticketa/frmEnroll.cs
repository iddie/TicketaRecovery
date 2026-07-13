using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DPFP;
using DPFP.Capture;
using DPFP.Processing;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;
using Ticketa.My;
using Ticketa.My.Resources;

namespace Ticketa;

[DesignerGenerated]
public class frmEnroll : Form, DPFP.Capture.EventHandler
{
	private delegate void Function();

	public delegate void SetTextCallback(string text);

	public delegate void SetBooleanCallback(bool value);

	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCaptureRightIndex")]
	private Button _btnCaptureRightIndex;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCaptureRightThumb")]
	private Button _btnCaptureRightThumb;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCaptureLeftIndex")]
	private Button _btnCaptureLeftIndex;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCaptureLeftThumb")]
	private Button _btnCaptureLeftThumb;

	[CompilerGenerated]
	[AccessedThroughProperty("cboStaffID")]
	private ComboBox _cboStaffID;

	[CompilerGenerated]
	[AccessedThroughProperty("btnClear")]
	private Button _btnClear;

	[CompilerGenerated]
	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	private Enrollment Enroller;

	private Capture Capturer;

	private Template Template;

	private clsUserDefinedFunctions fn;

	private string SelectedStaffId;

	private string txtData;

	private string lblMsg;

	private string CurrentFinger;

	public string SearchId;

	public string SearchName;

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

	[field: AccessedThroughProperty("grpBiometric")]
	internal virtual GroupBox grpBiometric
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

	[field: AccessedThroughProperty("Panel1")]
	internal virtual Panel Panel1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button btnCaptureRightIndex
	{
		[CompilerGenerated]
		get
		{
			return _btnCaptureRightIndex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			System.EventHandler value2 = btnCaptureRightIndex_Click;
			Button button = _btnCaptureRightIndex;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnCaptureRightIndex = value;
			button = _btnCaptureRightIndex;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnCaptureRightThumb
	{
		[CompilerGenerated]
		get
		{
			return _btnCaptureRightThumb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			System.EventHandler value2 = btnCaptureRightThumb_Click;
			Button button = _btnCaptureRightThumb;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnCaptureRightThumb = value;
			button = _btnCaptureRightThumb;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnCaptureLeftIndex
	{
		[CompilerGenerated]
		get
		{
			return _btnCaptureLeftIndex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			System.EventHandler value2 = btnCaptureLeftIndex_Click;
			Button button = _btnCaptureLeftIndex;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnCaptureLeftIndex = value;
			button = _btnCaptureLeftIndex;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnCaptureLeftThumb
	{
		[CompilerGenerated]
		get
		{
			return _btnCaptureLeftThumb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			System.EventHandler value2 = btnCaptureLeftThumb_Click;
			Button button = _btnCaptureLeftThumb;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnCaptureLeftThumb = value;
			button = _btnCaptureLeftThumb;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("pixRightThumb")]
	internal virtual PictureBox pixRightThumb
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("pixRightIndex")]
	internal virtual PictureBox pixRightIndex
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("pixLeftIndex")]
	internal virtual PictureBox pixLeftIndex
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblRightIndex")]
	internal virtual Label lblRightIndex
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblLeftIndex")]
	internal virtual Label lblLeftIndex
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("pixLeftThumb")]
	internal virtual PictureBox pixLeftThumb
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblRightThumb")]
	internal virtual Label lblRightThumb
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

	internal virtual ComboBox cboStaffID
	{
		[CompilerGenerated]
		get
		{
			return _cboStaffID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			System.EventHandler value2 = cboStaffID_SelectedValueChanged;
			System.EventHandler value3 = cboStaffID_TextChanged;
			ComboBox comboBox = _cboStaffID;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged -= value2;
				comboBox.TextChanged -= value3;
			}
			_cboStaffID = value;
			comboBox = _cboStaffID;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged += value2;
				comboBox.TextChanged += value3;
			}
		}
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

	[field: AccessedThroughProperty("lblUser")]
	internal virtual Label lblUser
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

	internal virtual Button btnSearch
	{
		[CompilerGenerated]
		get
		{
			return _btnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			System.EventHandler value2 = btnSearch_Click;
			Button button = _btnSearch;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSearch = value;
			button = _btnSearch;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("lblTotalRecords")]
	internal virtual Label lblTotalRecords
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	public frmEnroll()
	{
		base.FormClosed += frmEnroll_FormClosed;
		base.FormClosing += frmEnroll_FormClosing;
		base.Load += frmEnroll_Load;
		fn = new clsUserDefinedFunctions();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ticketa.frmEnroll));
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.cboStaffID = new System.Windows.Forms.ComboBox();
		this.lblStaff = new System.Windows.Forms.Label();
		this.lblTicketValue = new System.Windows.Forms.Label();
		this.lblStaffName = new System.Windows.Forms.Label();
		this.lblDept = new System.Windows.Forms.Label();
		this.lblCadre = new System.Windows.Forms.Label();
		this.lblLeftThumb = new System.Windows.Forms.Label();
		this.lblRightThumb = new System.Windows.Forms.Label();
		this.lblLeftIndex = new System.Windows.Forms.Label();
		this.lblRightIndex = new System.Windows.Forms.Label();
		this.btnCaptureLeftThumb = new System.Windows.Forms.Button();
		this.btnCaptureLeftIndex = new System.Windows.Forms.Button();
		this.btnCaptureRightIndex = new System.Windows.Forms.Button();
		this.btnCaptureRightThumb = new System.Windows.Forms.Button();
		this.txtName = new System.Windows.Forms.Label();
		this.txtDept = new System.Windows.Forms.Label();
		this.txtCadre = new System.Windows.Forms.Label();
		this.txtTicketValue = new System.Windows.Forms.Label();
		this.lblUser = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnClose = new System.Windows.Forms.Button();
		this.btnClear = new System.Windows.Forms.Button();
		this.lblCurrency = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnSearch = new System.Windows.Forms.Button();
		this.pixRightThumb = new System.Windows.Forms.PictureBox();
		this.pixRightIndex = new System.Windows.Forms.PictureBox();
		this.pixLeftIndex = new System.Windows.Forms.PictureBox();
		this.pixLeftThumb = new System.Windows.Forms.PictureBox();
		this.lblTitle = new System.Windows.Forms.Label();
		this.grpBiometric = new System.Windows.Forms.GroupBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.txtStatus = new System.Windows.Forms.TextBox();
		this.grpStaffDetails = new System.Windows.Forms.GroupBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.pnButton = new System.Windows.Forms.Panel();
		this.lblTotalRecords = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.pixRightThumb).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pixRightIndex).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pixLeftIndex).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pixLeftThumb).BeginInit();
		this.grpBiometric.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.grpStaffDetails.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.pnButton.SuspendLayout();
		base.SuspendLayout();
		this.cboStaffID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
		this.cboStaffID.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cboStaffID.FormattingEnabled = true;
		this.cboStaffID.IntegralHeight = false;
		this.cboStaffID.Location = new System.Drawing.Point(152, 10);
		this.cboStaffID.MaxDropDownItems = 10;
		this.cboStaffID.Name = "cboStaffID";
		this.cboStaffID.Size = new System.Drawing.Size(553, 420);
		this.cboStaffID.TabIndex = 3;
		this.ToolTip1.SetToolTip(this.cboStaffID, "Staff ID");
		this.lblStaff.AutoSize = true;
		this.lblStaff.BackColor = System.Drawing.Color.Transparent;
		this.lblStaff.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblStaff.ForeColor = System.Drawing.Color.Black;
		this.lblStaff.Location = new System.Drawing.Point(4, 10);
		this.lblStaff.Name = "lblStaff";
		this.lblStaff.Size = new System.Drawing.Size(91, 25);
		this.lblStaff.TabIndex = 2;
		this.lblStaff.Text = "Staff &ID:";
		this.ToolTip1.SetToolTip(this.lblStaff, "Staff ID");
		this.lblTicketValue.AutoSize = true;
		this.lblTicketValue.BackColor = System.Drawing.Color.Transparent;
		this.lblTicketValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTicketValue.ForeColor = System.Drawing.Color.Black;
		this.lblTicketValue.Location = new System.Drawing.Point(4, 586);
		this.lblTicketValue.Name = "lblTicketValue";
		this.lblTicketValue.Size = new System.Drawing.Size(140, 25);
		this.lblTicketValue.TabIndex = 10;
		this.lblTicketValue.Text = "Ticket Value:";
		this.ToolTip1.SetToolTip(this.lblTicketValue, "Staff Ticket Value");
		this.lblStaffName.AutoSize = true;
		this.lblStaffName.BackColor = System.Drawing.Color.Transparent;
		this.lblStaffName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblStaffName.ForeColor = System.Drawing.Color.Black;
		this.lblStaffName.Location = new System.Drawing.Point(4, 446);
		this.lblStaffName.Name = "lblStaffName";
		this.lblStaffName.Size = new System.Drawing.Size(126, 25);
		this.lblStaffName.TabIndex = 4;
		this.lblStaffName.Text = "Staff Name:";
		this.ToolTip1.SetToolTip(this.lblStaffName, "Staff Name");
		this.lblDept.AutoSize = true;
		this.lblDept.BackColor = System.Drawing.Color.Transparent;
		this.lblDept.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDept.ForeColor = System.Drawing.Color.Black;
		this.lblDept.Location = new System.Drawing.Point(4, 492);
		this.lblDept.Name = "lblDept";
		this.lblDept.Size = new System.Drawing.Size(64, 25);
		this.lblDept.TabIndex = 6;
		this.lblDept.Text = "Dept:";
		this.ToolTip1.SetToolTip(this.lblDept, "Staff Department");
		this.lblCadre.AutoSize = true;
		this.lblCadre.BackColor = System.Drawing.Color.Transparent;
		this.lblCadre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblCadre.ForeColor = System.Drawing.Color.Black;
		this.lblCadre.Location = new System.Drawing.Point(4, 538);
		this.lblCadre.Name = "lblCadre";
		this.lblCadre.Size = new System.Drawing.Size(78, 25);
		this.lblCadre.TabIndex = 8;
		this.lblCadre.Text = "Cadre:";
		this.ToolTip1.SetToolTip(this.lblCadre, "Staff Cadre");
		this.lblLeftThumb.AutoSize = true;
		this.lblLeftThumb.BackColor = System.Drawing.Color.Transparent;
		this.lblLeftThumb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLeftThumb.ForeColor = System.Drawing.Color.Black;
		this.lblLeftThumb.Location = new System.Drawing.Point(6, 9);
		this.lblLeftThumb.Name = "lblLeftThumb";
		this.lblLeftThumb.Size = new System.Drawing.Size(128, 25);
		this.lblLeftThumb.TabIndex = 14;
		this.lblLeftThumb.Text = "Left Thumb:";
		this.ToolTip1.SetToolTip(this.lblLeftThumb, "Left thumb fingerprint image");
		this.lblRightThumb.AutoSize = true;
		this.lblRightThumb.BackColor = System.Drawing.Color.Transparent;
		this.lblRightThumb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblRightThumb.ForeColor = System.Drawing.Color.Black;
		this.lblRightThumb.Location = new System.Drawing.Point(6, 339);
		this.lblRightThumb.Name = "lblRightThumb";
		this.lblRightThumb.Size = new System.Drawing.Size(141, 25);
		this.lblRightThumb.TabIndex = 20;
		this.lblRightThumb.Text = "Right Thumb:";
		this.ToolTip1.SetToolTip(this.lblRightThumb, "Capture Right Thumb Fingerprint");
		this.lblLeftIndex.AutoSize = true;
		this.lblLeftIndex.BackColor = System.Drawing.Color.Transparent;
		this.lblLeftIndex.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLeftIndex.ForeColor = System.Drawing.Color.Black;
		this.lblLeftIndex.Location = new System.Drawing.Point(171, 9);
		this.lblLeftIndex.Name = "lblLeftIndex";
		this.lblLeftIndex.Size = new System.Drawing.Size(114, 25);
		this.lblLeftIndex.TabIndex = 17;
		this.lblLeftIndex.Text = "Left Index:";
		this.ToolTip1.SetToolTip(this.lblLeftIndex, "Capture Left Index FIngerprint");
		this.lblRightIndex.AutoSize = true;
		this.lblRightIndex.BackColor = System.Drawing.Color.Transparent;
		this.lblRightIndex.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblRightIndex.ForeColor = System.Drawing.Color.Black;
		this.lblRightIndex.Location = new System.Drawing.Point(171, 339);
		this.lblRightIndex.Name = "lblRightIndex";
		this.lblRightIndex.Size = new System.Drawing.Size(127, 25);
		this.lblRightIndex.TabIndex = 23;
		this.lblRightIndex.Text = "Right Index:";
		this.ToolTip1.SetToolTip(this.lblRightIndex, "Capture Right Index FIngerprint");
		this.btnCaptureLeftThumb.BackColor = System.Drawing.Color.FromArgb(64, 64, 0);
		this.btnCaptureLeftThumb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCaptureLeftThumb.ForeColor = System.Drawing.Color.White;
		this.btnCaptureLeftThumb.Location = new System.Drawing.Point(9, 242);
		this.btnCaptureLeftThumb.Name = "btnCaptureLeftThumb";
		this.btnCaptureLeftThumb.Size = new System.Drawing.Size(144, 45);
		this.btnCaptureLeftThumb.TabIndex = 15;
		this.btnCaptureLeftThumb.Text = "C&apture";
		this.ToolTip1.SetToolTip(this.btnCaptureLeftThumb, "Capture Left Thumb Fingerprint");
		this.btnCaptureLeftThumb.UseVisualStyleBackColor = false;
		this.btnCaptureLeftIndex.BackColor = System.Drawing.Color.FromArgb(64, 64, 0);
		this.btnCaptureLeftIndex.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCaptureLeftIndex.ForeColor = System.Drawing.Color.White;
		this.btnCaptureLeftIndex.Location = new System.Drawing.Point(171, 242);
		this.btnCaptureLeftIndex.Name = "btnCaptureLeftIndex";
		this.btnCaptureLeftIndex.Size = new System.Drawing.Size(144, 45);
		this.btnCaptureLeftIndex.TabIndex = 18;
		this.btnCaptureLeftIndex.Text = "&Capture";
		this.ToolTip1.SetToolTip(this.btnCaptureLeftIndex, "Capture Left Index FIngerprint");
		this.btnCaptureLeftIndex.UseVisualStyleBackColor = false;
		this.btnCaptureRightIndex.BackColor = System.Drawing.Color.FromArgb(64, 64, 0);
		this.btnCaptureRightIndex.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCaptureRightIndex.ForeColor = System.Drawing.Color.White;
		this.btnCaptureRightIndex.Location = new System.Drawing.Point(171, 571);
		this.btnCaptureRightIndex.Name = "btnCaptureRightIndex";
		this.btnCaptureRightIndex.Size = new System.Drawing.Size(144, 45);
		this.btnCaptureRightIndex.TabIndex = 24;
		this.btnCaptureRightIndex.Text = "Captur&e";
		this.ToolTip1.SetToolTip(this.btnCaptureRightIndex, "Capture Right Index FIngerprint");
		this.btnCaptureRightIndex.UseVisualStyleBackColor = false;
		this.btnCaptureRightThumb.BackColor = System.Drawing.Color.FromArgb(64, 64, 0);
		this.btnCaptureRightThumb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCaptureRightThumb.ForeColor = System.Drawing.Color.White;
		this.btnCaptureRightThumb.Location = new System.Drawing.Point(9, 571);
		this.btnCaptureRightThumb.Name = "btnCaptureRightThumb";
		this.btnCaptureRightThumb.Size = new System.Drawing.Size(144, 45);
		this.btnCaptureRightThumb.TabIndex = 21;
		this.btnCaptureRightThumb.Text = "Captu&re";
		this.ToolTip1.SetToolTip(this.btnCaptureRightThumb, "Capture Right Thumb Fingerprint");
		this.btnCaptureRightThumb.UseVisualStyleBackColor = false;
		this.txtName.BackColor = System.Drawing.SystemColors.Control;
		this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.txtName.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtName.ForeColor = System.Drawing.Color.Black;
		this.txtName.Location = new System.Drawing.Point(152, 440);
		this.txtName.Name = "txtName";
		this.txtName.Size = new System.Drawing.Size(553, 37);
		this.txtName.TabIndex = 5;
		this.txtName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.ToolTip1.SetToolTip(this.txtName, "Staff Name");
		this.txtDept.BackColor = System.Drawing.SystemColors.Control;
		this.txtDept.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.txtDept.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtDept.ForeColor = System.Drawing.Color.Black;
		this.txtDept.Location = new System.Drawing.Point(152, 486);
		this.txtDept.Name = "txtDept";
		this.txtDept.Size = new System.Drawing.Size(553, 37);
		this.txtDept.TabIndex = 7;
		this.txtDept.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.ToolTip1.SetToolTip(this.txtDept, "Staff Department");
		this.txtCadre.BackColor = System.Drawing.SystemColors.Control;
		this.txtCadre.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.txtCadre.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtCadre.ForeColor = System.Drawing.Color.Black;
		this.txtCadre.Location = new System.Drawing.Point(152, 532);
		this.txtCadre.Name = "txtCadre";
		this.txtCadre.Size = new System.Drawing.Size(553, 37);
		this.txtCadre.TabIndex = 9;
		this.txtCadre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.ToolTip1.SetToolTip(this.txtCadre, "Staff Cadre");
		this.txtTicketValue.BackColor = System.Drawing.Color.Transparent;
		this.txtTicketValue.Font = new System.Drawing.Font("Calibri", 13f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtTicketValue.ForeColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.txtTicketValue.Location = new System.Drawing.Point(170, 578);
		this.txtTicketValue.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
		this.txtTicketValue.Name = "txtTicketValue";
		this.txtTicketValue.Size = new System.Drawing.Size(530, 37);
		this.txtTicketValue.TabIndex = 11;
		this.txtTicketValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.ToolTip1.SetToolTip(this.txtTicketValue, "Staff Ticket Value");
		this.lblUser.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblUser.BackColor = System.Drawing.Color.Transparent;
		this.lblUser.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblUser.ForeColor = System.Drawing.Color.Red;
		this.lblUser.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
		this.lblUser.Location = new System.Drawing.Point(932, 1);
		this.lblUser.Name = "lblUser";
		this.lblUser.Size = new System.Drawing.Size(519, 24);
		this.lblUser.TabIndex = 27;
		this.ToolTip1.SetToolTip(this.lblUser, "Fingerprint module authorized by current user");
		this.Label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.Font = new System.Drawing.Font("Arial Narrow", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.Label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label1.Location = new System.Drawing.Point(813, 1);
		this.Label1.Name = "Label1";
		this.Label1.Size = new System.Drawing.Size(113, 22);
		this.Label1.TabIndex = 28;
		this.Label1.Text = "Authorized By:";
		this.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.ToolTip1.SetToolTip(this.Label1, "Fingerprint module authorized by current user");
		this.btnClose.BackColor = System.Drawing.Color.Maroon;
		this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.ForeColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(226, 4);
		this.btnClose.Name = "btnClose";
		this.btnClose.Size = new System.Drawing.Size(207, 56);
		this.btnClose.TabIndex = 27;
		this.btnClose.Text = "C&LOSE";
		this.ToolTip1.SetToolTip(this.btnClose, "Close enrollment form");
		this.btnClose.UseVisualStyleBackColor = false;
		this.btnClear.BackColor = System.Drawing.Color.Maroon;
		this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClear.ForeColor = System.Drawing.Color.White;
		this.btnClear.Location = new System.Drawing.Point(1, 4);
		this.btnClear.Name = "btnClear";
		this.btnClear.Size = new System.Drawing.Size(207, 56);
		this.btnClear.TabIndex = 26;
		this.btnClear.Text = "RE&SET";
		this.ToolTip1.SetToolTip(this.btnClear, "Clear all entries made");
		this.btnClear.UseVisualStyleBackColor = false;
		this.lblCurrency.BackColor = System.Drawing.Color.Transparent;
		this.lblCurrency.Font = new System.Drawing.Font("Calibri", 13f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblCurrency.ForeColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.lblCurrency.Location = new System.Drawing.Point(151, 578);
		this.lblCurrency.Name = "lblCurrency";
		this.lblCurrency.Size = new System.Drawing.Size(28, 37);
		this.lblCurrency.TabIndex = 12;
		this.lblCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.ToolTip1.SetToolTip(this.lblCurrency, "Staff Ticket Value");
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.Red;
		this.Label2.Location = new System.Drawing.Point(549, 12);
		this.Label2.Name = "Label2";
		this.Label2.Size = new System.Drawing.Size(130, 25);
		this.Label2.TabIndex = 52;
		this.Label2.Text = "Scan Status";
		this.ToolTip1.SetToolTip(this.Label2, "Fingerprint scan status");
		this.btnSearch.BackColor = System.Drawing.Color.OliveDrab;
		this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSearch.ForeColor = System.Drawing.Color.White;
		this.btnSearch.Location = new System.Drawing.Point(0, 2);
		this.btnSearch.Name = "btnSearch";
		this.btnSearch.Size = new System.Drawing.Size(318, 56);
		this.btnSearch.TabIndex = 29;
		this.btnSearch.Text = "SEARC&H FOR STAFF";
		this.ToolTip1.SetToolTip(this.btnSearch, "Clear all entries made");
		this.btnSearch.UseVisualStyleBackColor = false;
		this.pixRightThumb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pixRightThumb.Location = new System.Drawing.Point(9, 374);
		this.pixRightThumb.Name = "pixRightThumb";
		this.pixRightThumb.Size = new System.Drawing.Size(144, 190);
		this.pixRightThumb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pixRightThumb.TabIndex = 50;
		this.pixRightThumb.TabStop = false;
		this.ToolTip1.SetToolTip(this.pixRightThumb, "Right thumb fingerprint image");
		this.pixRightIndex.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pixRightIndex.Location = new System.Drawing.Point(171, 374);
		this.pixRightIndex.Name = "pixRightIndex";
		this.pixRightIndex.Size = new System.Drawing.Size(144, 190);
		this.pixRightIndex.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pixRightIndex.TabIndex = 49;
		this.pixRightIndex.TabStop = false;
		this.ToolTip1.SetToolTip(this.pixRightIndex, "Right index fingerprint image");
		this.pixLeftIndex.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pixLeftIndex.Location = new System.Drawing.Point(171, 41);
		this.pixLeftIndex.Name = "pixLeftIndex";
		this.pixLeftIndex.Size = new System.Drawing.Size(144, 190);
		this.pixLeftIndex.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pixLeftIndex.TabIndex = 48;
		this.pixLeftIndex.TabStop = false;
		this.ToolTip1.SetToolTip(this.pixLeftIndex, "Left index fingerprint image");
		this.pixLeftThumb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pixLeftThumb.Location = new System.Drawing.Point(9, 41);
		this.pixLeftThumb.Name = "pixLeftThumb";
		this.pixLeftThumb.Size = new System.Drawing.Size(144, 190);
		this.pixLeftThumb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pixLeftThumb.TabIndex = 45;
		this.pixLeftThumb.TabStop = false;
		this.ToolTip1.SetToolTip(this.pixLeftThumb, "Left thumb fingerprint image");
		this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblTitle.AutoSize = true;
		this.lblTitle.BackColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.lblTitle.Font = new System.Drawing.Font("Arial Narrow", 14f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.Color.White;
		this.lblTitle.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
		this.lblTitle.Location = new System.Drawing.Point(0, 1);
		this.lblTitle.Name = "lblTitle";
		this.lblTitle.Size = new System.Drawing.Size(311, 29);
		this.lblTitle.TabIndex = 1;
		this.lblTitle.Text = "CAPTURE STAFF FINGERPRINT";
		this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.grpBiometric.BackColor = System.Drawing.Color.SeaShell;
		this.grpBiometric.Controls.Add(this.Panel1);
		this.grpBiometric.Font = new System.Drawing.Font("Microsoft Sans Serif", 14f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.grpBiometric.ForeColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.grpBiometric.Location = new System.Drawing.Point(730, 41);
		this.grpBiometric.Name = "grpBiometric";
		this.grpBiometric.Size = new System.Drawing.Size(725, 659);
		this.grpBiometric.TabIndex = 12;
		this.grpBiometric.TabStop = false;
		this.grpBiometric.Text = "Fingerprint Details";
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.Label2);
		this.Panel1.Controls.Add(this.txtStatus);
		this.Panel1.Controls.Add(this.btnCaptureRightIndex);
		this.Panel1.Controls.Add(this.btnCaptureRightThumb);
		this.Panel1.Controls.Add(this.btnCaptureLeftIndex);
		this.Panel1.Controls.Add(this.btnCaptureLeftThumb);
		this.Panel1.Controls.Add(this.pixRightThumb);
		this.Panel1.Controls.Add(this.pixRightIndex);
		this.Panel1.Controls.Add(this.pixLeftIndex);
		this.Panel1.Controls.Add(this.lblRightIndex);
		this.Panel1.Controls.Add(this.lblLeftIndex);
		this.Panel1.Controls.Add(this.pixLeftThumb);
		this.Panel1.Controls.Add(this.lblRightThumb);
		this.Panel1.Controls.Add(this.lblLeftThumb);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.Panel1.Location = new System.Drawing.Point(3, 30);
		this.Panel1.Name = "Panel1";
		this.Panel1.Size = new System.Drawing.Size(719, 626);
		this.Panel1.TabIndex = 13;
		this.txtStatus.BackColor = System.Drawing.Color.FromArgb(252, 255, 217);
		this.txtStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtStatus.ForeColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.txtStatus.Location = new System.Drawing.Point(324, 41);
		this.txtStatus.Margin = new System.Windows.Forms.Padding(4);
		this.txtStatus.Multiline = true;
		this.txtStatus.Name = "txtStatus";
		this.txtStatus.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtStatus.Size = new System.Drawing.Size(386, 570);
		this.txtStatus.TabIndex = 51;
		this.grpStaffDetails.BackColor = System.Drawing.Color.Transparent;
		this.grpStaffDetails.Controls.Add(this.Panel2);
		this.grpStaffDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 14f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.grpStaffDetails.ForeColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.grpStaffDetails.Location = new System.Drawing.Point(4, 41);
		this.grpStaffDetails.Name = "grpStaffDetails";
		this.grpStaffDetails.Size = new System.Drawing.Size(720, 659);
		this.grpStaffDetails.TabIndex = 0;
		this.grpStaffDetails.TabStop = false;
		this.grpStaffDetails.Text = "Staff Details";
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.lblCurrency);
		this.Panel2.Controls.Add(this.txtTicketValue);
		this.Panel2.Controls.Add(this.txtCadre);
		this.Panel2.Controls.Add(this.txtDept);
		this.Panel2.Controls.Add(this.txtName);
		this.Panel2.Controls.Add(this.cboStaffID);
		this.Panel2.Controls.Add(this.lblStaff);
		this.Panel2.Controls.Add(this.lblTicketValue);
		this.Panel2.Controls.Add(this.lblStaffName);
		this.Panel2.Controls.Add(this.lblDept);
		this.Panel2.Controls.Add(this.lblCadre);
		this.Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.Panel2.Location = new System.Drawing.Point(3, 30);
		this.Panel2.Name = "Panel2";
		this.Panel2.Size = new System.Drawing.Size(714, 626);
		this.Panel2.TabIndex = 1;
		this.Panel3.BackColor = System.Drawing.Color.Silver;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.Panel3.Controls.Add(this.btnSearch);
		this.Panel3.Controls.Add(this.pnButton);
		this.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.Panel3.Location = new System.Drawing.Point(0, 719);
		this.Panel3.Name = "Panel3";
		this.Panel3.Size = new System.Drawing.Size(1459, 65);
		this.Panel3.TabIndex = 29;
		this.pnButton.Controls.Add(this.btnClose);
		this.pnButton.Controls.Add(this.btnClear);
		this.pnButton.Location = new System.Drawing.Point(582, -2);
		this.pnButton.Name = "pnButton";
		this.pnButton.Size = new System.Drawing.Size(433, 62);
		this.pnButton.TabIndex = 28;
		this.lblTotalRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblTotalRecords.BackColor = System.Drawing.Color.Transparent;
		this.lblTotalRecords.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTotalRecords.ForeColor = System.Drawing.Color.Red;
		this.lblTotalRecords.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
		this.lblTotalRecords.Location = new System.Drawing.Point(327, 1);
		this.lblTotalRecords.Name = "lblTotalRecords";
		this.lblTotalRecords.Size = new System.Drawing.Size(475, 24);
		this.lblTotalRecords.TabIndex = 30;
		this.lblTotalRecords.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.ToolTip1.SetToolTip(this.lblTotalRecords, "Fingerprint module authorized by current user");
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(225, 218, 208);
		base.ClientSize = new System.Drawing.Size(1459, 784);
		base.Controls.Add(this.lblTotalRecords);
		base.Controls.Add(this.Panel3);
		base.Controls.Add(this.Label1);
		base.Controls.Add(this.lblUser);
		base.Controls.Add(this.grpStaffDetails);
		base.Controls.Add(this.grpBiometric);
		base.Controls.Add(this.lblTitle);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmEnroll";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Capture Staff Fingerprints";
		((System.ComponentModel.ISupportInitialize)this.pixRightThumb).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pixRightIndex).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pixLeftIndex).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pixLeftThumb).EndInit();
		this.grpBiometric.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.grpStaffDetails.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.pnButton.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	protected virtual void Init()
	{
		try
		{
			Capturer = new Capture();
			Enroller = new Enrollment();
			if (Capturer != null)
			{
				Capturer.EventHandler = this;
			}
			else
			{
				SetPrompt("Cannot Initiate Capture operation!");
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			MessageBox.Show("Cannot Initiate Capture Operation!", "Ticketa Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void SetStatus(string text)
	{
		try
		{
			if (txtStatus.InvokeRequired)
			{
				SetTextCallback method = SetStatus;
				Invoke(method, "\r\n" + text);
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

	protected virtual void ProcessCapture(Sample Sample)
	{
		DrawPicture(ConvertSampleToBitmap(Sample));
		FeatureSet featureSet = ExtractFeatures(Sample, DataPurpose.Enrollment);
		if (featureSet == null)
		{
			return;
		}
		try
		{
			SetStatus("The fingerprint feature set was created.");
			Enroller.AddFeatures(featureSet);
			switch (modTicketa.NumberOfCapture)
			{
			case 1:
				if ((ulong)Enroller.FeaturesNeeded == 3)
				{
					while ((long)Enroller.FeaturesNeeded > 0L)
					{
						Enroller.AddFeatures(featureSet);
						Enroller.AddFeatures(featureSet);
						Enroller.AddFeatures(featureSet);
					}
				}
				break;
			case 2:
				if ((ulong)Enroller.FeaturesNeeded == 2)
				{
					while ((long)Enroller.FeaturesNeeded > 0L)
					{
						Enroller.AddFeatures(featureSet);
						Enroller.AddFeatures(featureSet);
					}
				}
				else
				{
					NewLateBinding.LateCall(Interaction.CreateObject("WScript.Shell"), null, "PopUp", new object[3] { "Scan The Same Fingerprint Again.", 1, "Ticketa Help" }, null, null, null, IgnoreReturn: true);
					SetStatus("Scan The Same Fingerprint Again.");
				}
				break;
			case 3:
				if ((ulong)Enroller.FeaturesNeeded == 1)
				{
					while ((long)Enroller.FeaturesNeeded > 0L)
					{
						Enroller.AddFeatures(featureSet);
					}
				}
				else if (((ulong)Enroller.FeaturesNeeded == 3) | ((ulong)Enroller.FeaturesNeeded == 2))
				{
					NewLateBinding.LateCall(Interaction.CreateObject("WScript.Shell"), null, "PopUp", new object[3] { "Scan The Same Fingerprint Again.", 1, "Ticketa Help" }, null, null, null, IgnoreReturn: true);
					SetStatus("Scan The Same Fingerprint Again.");
				}
				break;
			case 4:
				if (((ulong)Enroller.FeaturesNeeded == 1) | ((ulong)Enroller.FeaturesNeeded == 2) | ((ulong)Enroller.FeaturesNeeded == 3))
				{
					NewLateBinding.LateCall(Interaction.CreateObject("WScript.Shell"), null, "PopUp", new object[3] { "Scan The Same Fingerprint Again.", 1, "Ticketa Help" }, null, null, null, IgnoreReturn: true);
					SetStatus("Scan The Same Fingerprint Again.");
				}
				break;
			case 5:
				if (((ulong)Enroller.FeaturesNeeded == 1) | ((ulong)Enroller.FeaturesNeeded == 2) | ((ulong)Enroller.FeaturesNeeded == 3) | ((ulong)Enroller.FeaturesNeeded == 4))
				{
					NewLateBinding.LateCall(Interaction.CreateObject("WScript.Shell"), null, "PopUp", new object[3] { "Scan The Same Fingerprint Again.", 1, "Ticketa Help" }, null, null, null, IgnoreReturn: true);
					SetStatus("Scan The Same Fingerprint Again.");
				}
				break;
			}
		}
		finally
		{
			UpdateStatus();
			switch (Enroller.TemplateStatus)
			{
			case Enrollment.Status.Ready:
				OnTemplate(Enroller.Template);
				if (!string.IsNullOrEmpty(txtData))
				{
					if (modTicketa.ConnectedToRemoteDB)
					{
						SaveRecord();
						SaveRecordLocal();
						StopCapture();
					}
					else
					{
						MessageBox.Show("Could connect to server to save the captured data.", "Fingerprint Enrollment");
					}
				}
				break;
			case Enrollment.Status.Failed:
				Enroller.Clear();
				StopCapture();
				OnTemplate(null);
				StartCapture();
				break;
			}
		}
	}

	private void DrawPicture(Bitmap bitmap)
	{
		try
		{
			if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "LEFT INDEX", TextCompare: false) == 0)
			{
				pixLeftIndex.Image = new Bitmap(bitmap, pixLeftIndex.Size);
			}
			else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "LEFT THUMB", TextCompare: false) == 0)
			{
				pixLeftThumb.Image = new Bitmap(bitmap, pixLeftThumb.Size);
			}
			else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "RIGHT INDEX", TextCompare: false) == 0)
			{
				pixRightIndex.Image = new Bitmap(bitmap, pixRightIndex.Size);
			}
			else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "RIGHT THUMB", TextCompare: false) == 0)
			{
				pixRightThumb.Image = new Bitmap(bitmap, pixRightThumb.Size);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void SetSave(bool text)
	{
		try
		{
			if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "LEFT INDEX", TextCompare: false) == 0)
			{
				btnCaptureLeftIndex.Enabled = text;
			}
			else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "LEFT THUMB", TextCompare: false) == 0)
			{
				btnCaptureLeftThumb.Enabled = text;
			}
			else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "RIGHT INDEX", TextCompare: false) == 0)
			{
				btnCaptureRightIndex.Enabled = text;
			}
			else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "RIGHT THUMB", TextCompare: false) == 0)
			{
				btnCaptureRightThumb.Enabled = text;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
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

	private void OnTemplate(object template)
	{
		try
		{
			Template = (Template)template;
			byte[] array = null;
			SetSave(template != null);
			if (template != null)
			{
				array = Template.Bytes;
				SetData(Convert.ToBase64String(array));
			}
			else
			{
				MessageBox.Show("Fingerprint template is not valid. Repeat fingerprint capture.", "Fingerprint Enrollment");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	protected void UpdateStatus()
	{
		try
		{
			SetStatus($"Fingerprint samples needed: {Enroller.FeaturesNeeded}");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void SetPrompt(string Msg)
	{
		try
		{
			MessageBox.Show(Msg);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			SetStatus("Fingerprint reader is disconnected.");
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
			SetStatus("Fingerprint reader is connected.");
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
			SetStatus("Fingerprint sample was captured.");
			ProcessCapture(Sample);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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

	protected void StartCapture()
	{
		try
		{
			if (Capturer != null)
			{
				try
				{
					Capturer.StartCapture();
					SetStatus("Using the fingerprint reader, scan your fingerprint.");
					return;
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					SetStatus("Can't initiate capture!");
					ProjectData.ClearProjectError();
					return;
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

	protected void StopCapture()
	{
		if (Capturer != null)
		{
			try
			{
				Capturer.StopCapture();
				SetStatus("Capture terminated");
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				SetStatus("Can't terminate capture!");
				ProjectData.ClearProjectError();
			}
		}
	}

	private void frmEnroll_FormClosed(object sender, FormClosedEventArgs e)
	{
		try
		{
			StopCapture();
			MyProject.Forms.frmPrintTicket.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Enroll Form Closed Error:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void frmEnroll_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (MessageBox.Show("Closing this form will cause any unsaved data to be lost. Are you sure you want to close the staff enrollment form?", "Ticketa", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
			{
				e.Cancel = true;
			}
			fn.LogDetails("Closed Enrollment Form Successfully.", "CLOSED ENROLLMENT FORM");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Enroll Form Closing Error:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void frmEnroll_Load(object sender, EventArgs e)
	{
		try
		{
			Control.CheckForIllegalCrossThreadCalls = false;
			pnButton.Left = checked((int)Math.Round((double)(base.Width - pnButton.Width) / 2.0));
			if (modTicketa.NumberOfCapture == 0)
			{
				modTicketa.NumberOfCapture = 1;
			}
			txtStatus.Text = "";
			btnCaptureLeftIndex.Enabled = false;
			btnCaptureLeftThumb.Enabled = false;
			btnCaptureRightIndex.Enabled = false;
			btnCaptureRightThumb.Enabled = false;
			lblTitle.Left = 0;
			lblTitle.Top = 0;
			lblUser.Text = modTicketa.CurrentUser.Fullname;
			if (string.IsNullOrEmpty(modTicketa.ComputerIPAddress))
			{
				modTicketa.ComputerIPAddress = fn.GetIPAddress().Trim();
			}
			if (string.IsNullOrEmpty(modTicketa.ComputerName))
			{
				modTicketa.ComputerName = fn.GetComputerName().Trim();
			}
			LoadRecords();
			fn.LogDetails("Opened Enrollment Form Successfully.", "OPENED ENROLLMENT FORM");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Enroll Form Load Error:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void LoadRecords()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			cboStaffID.Items.Clear();
			lblTotalRecords.Text = "";
			MySqlConnection val = new MySqlConnection(modTicketa.connStr);
			try
			{
				val.Open();
				string text = "";
				string text2 = "";
				if (Operators.CompareString(modTicketa.EmployeeStatusStored.Trim().ToUpper(), "PERMANENT", TextCompare: false) == 0)
				{
					text = "SELECT staffid,staffname FROM staff WHERE (TRIM(employment_status)='Permanent') ORDER BY staffname";
				}
				else if (Operators.CompareString(modTicketa.EmployeeStatusStored.Trim().ToUpper(), "NON-PERMANENT", TextCompare: false) == 0)
				{
					if (!string.IsNullOrEmpty(Conversions.ToString(modTicketa.DesktopDepts)))
					{
						string[] array = Strings.Split(Conversions.ToString(modTicketa.DesktopDepts), ",");
						if (array.Length > 0)
						{
							string[] array2 = array;
							foreach (string text3 in array2)
							{
								if (!string.IsNullOrEmpty(text3))
								{
									text2 = ((!string.IsNullOrEmpty(text2)) ? (text2 + ",'" + text3 + "'") : ("'" + text3 + "'"));
								}
							}
						}
						text = "SELECT staffid,staffname FROM staff WHERE (TRIM(dept) IN (" + text2 + ")) ORDER BY staffname";
					}
				}
				else if (Operators.CompareString(modTicketa.EmployeeStatusStored.Trim().ToUpper(), "ALL", TextCompare: false) == 0)
				{
					text = "SELECT staffid,staffname FROM staff ORDER BY staffname";
				}
				if (string.IsNullOrEmpty(text))
				{
					MessageBox.Show("LoadRecords() ERROR:\r\nDatabase query string is empty", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				MySqlDataReader val2 = new MySqlCommand(text, val).ExecuteReader();
				while (val2.Read())
				{
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["staffid"])) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["staffname"])))
					{
						cboStaffID.Items.Add(val2["staffid"].ToString().Trim().ToUpper() + " (" + val2["staffname"].ToString().Trim().ToUpper() + ")");
					}
				}
				val2.Close();
				cboStaffID.Text = "";
				if (cboStaffID.Items.Count > 0)
				{
					lblTotalRecords.Text = Strings.FormatNumber(cboStaffID.Items.Count, 0, TriState.False, TriState.False, TriState.True) + " STAFF RECORDS";
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("LOADRECORDS ERROR:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		try
		{
			SelectedStaffId = "";
			txtCadre.Text = "";
			txtDept.Text = "";
			txtName.Text = "";
			txtTicketValue.Text = "";
			lblCurrency.Text = "";
			cboStaffID.Text = "";
			cboStaffID.SelectedIndex = -1;
			txtStatus.Text = "";
			CurrentFinger = "";
			pixLeftIndex.Image = null;
			pixLeftThumb.Image = null;
			pixRightIndex.Image = null;
			pixRightThumb.Image = null;
			btnCaptureLeftIndex.Enabled = false;
			btnCaptureLeftThumb.Enabled = false;
			btnCaptureRightIndex.Enabled = false;
			btnCaptureRightThumb.Enabled = false;
			cboStaffID.Items.Clear();
			lblTotalRecords.Text = "";
			StopCapture();
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Close Button Click Error:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void btnClear_Click(object sender, EventArgs e)
	{
		try
		{
			ClearBoxes();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Clear Boxes Button Click Error:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void cboStaffID_SelectedValueChanged(object sender, EventArgs e)
	{
	}

	private void cboStaffID_TextChanged(object sender, EventArgs e)
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string text = cboStaffID.Text.Trim().ToUpper();
			SelectedStaffId = "";
			txtCadre.Text = "";
			txtDept.Text = "";
			txtName.Text = "";
			txtTicketValue.Text = "";
			lblCurrency.Text = "";
			pixLeftIndex.Image = null;
			pixLeftThumb.Image = null;
			pixRightIndex.Image = null;
			pixRightThumb.Image = null;
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string text2 = "";
			new clsUserDefinedFunctions();
			string[] array = text.Split('(');
			text2 = ((array.Length <= 1) ? ("SELECT * FROM staff WHERE TRIM(staffid) = '" + text.Trim() + "'") : ("SELECT * FROM staff WHERE TRIM(staffid) = '" + array[0].Trim() + "'"));
			MySqlConnection val = new MySqlConnection(modTicketa.connStr);
			MySqlDataReader val2;
			try
			{
				val.Open();
				new MySqlCommand();
				val2 = new MySqlCommand(text2, val).ExecuteReader();
				if (val2.HasRows)
				{
					val2.Read();
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["staffid"])))
					{
						SelectedStaffId = val2["staffid"].ToString().Trim().ToUpper();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["cadre"])))
					{
						txtCadre.Text = val2["cadre"].ToString().Trim().ToUpper();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["dept"])))
					{
						txtDept.Text = val2["dept"].ToString().Trim().ToUpper();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["staffname"])))
					{
						txtName.Text = val2["staffname"].ToString().Trim().ToUpper();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["ticket_value"])))
					{
						lblCurrency.Text = "₦";
						txtTicketValue.Text = Strings.FormatNumber(val2["ticket_value"].ToString().Trim(), 2, TriState.False, TriState.False, TriState.True);
					}
					btnCaptureLeftIndex.Enabled = true;
					btnCaptureLeftThumb.Enabled = true;
					btnCaptureRightIndex.Enabled = true;
					btnCaptureRightThumb.Enabled = true;
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["right_thumb"])) && !string.IsNullOrEmpty(Conversions.ToString(val2["right_thumb"])))
					{
						pixRightThumb.Image = (Image)Resources.ResourceManager.GetObject("thumb_image");
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["right_index"])) && !string.IsNullOrEmpty(Conversions.ToString(val2["right_index"])))
					{
						pixRightIndex.Image = (Image)Resources.ResourceManager.GetObject("index_image");
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["left_thumb"])) && !string.IsNullOrEmpty(Conversions.ToString(val2["left_thumb"])))
					{
						pixLeftThumb.Image = (Image)Resources.ResourceManager.GetObject("thumb_image");
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["left_index"])) && !string.IsNullOrEmpty(Conversions.ToString(val2["left_index"])))
					{
						pixLeftIndex.Image = (Image)Resources.ResourceManager.GetObject("index_image");
					}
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
			MessageBox.Show("Staff Control Text Changed Click Error:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCaptureLeftThumb_Click(object sender, EventArgs e)
	{
		try
		{
			txtName.Text.Trim().ToUpper();
			_ = string.Empty;
			if (string.IsNullOrEmpty(SelectedStaffId))
			{
				MessageBox.Show("Please select the staff record before capturing the fingerprint.", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				cboStaffID.Focus();
				return;
			}
			CurrentFinger = "LEFT THUMB";
			Init();
			StartCapture();
			InitialiseText();
			SetSave(text: false);
			pixLeftThumb.Image = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Capture Left Thumb Finger Button Click ERROR:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCaptureLeftIndex_Click(object sender, EventArgs e)
	{
		try
		{
			txtName.Text.Trim().ToUpper();
			_ = string.Empty;
			if (string.IsNullOrEmpty(SelectedStaffId))
			{
				MessageBox.Show("Please select the staff record before capturing the fingerprint.", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				cboStaffID.Focus();
				return;
			}
			CurrentFinger = "LEFT INDEX";
			Init();
			StartCapture();
			InitialiseText();
			SetSave(text: false);
			pixLeftIndex.Image = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Capture Left Index Finger Button Click ERROR:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCaptureRightThumb_Click(object sender, EventArgs e)
	{
		try
		{
			txtName.Text.Trim().ToUpper();
			_ = string.Empty;
			if (string.IsNullOrEmpty(SelectedStaffId))
			{
				MessageBox.Show("Please select the staff record before capturing the fingerprint.", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				cboStaffID.Focus();
				return;
			}
			CurrentFinger = "RIGHT THUMB";
			Init();
			StartCapture();
			InitialiseText();
			SetSave(text: false);
			pixRightThumb.Image = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Capture Right Thumb Finger Button Click ERROR:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCaptureRightIndex_Click(object sender, EventArgs e)
	{
		try
		{
			txtName.Text.Trim().ToUpper();
			_ = string.Empty;
			if (string.IsNullOrEmpty(SelectedStaffId))
			{
				MessageBox.Show("Please select the staff record before capturing the fingerprint.", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				cboStaffID.Focus();
				return;
			}
			CurrentFinger = "RIGHT INDEX";
			Init();
			StartCapture();
			InitialiseText();
			SetSave(text: false);
			pixRightIndex.Image = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Capture Right Index Finger Button Click ERROR:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void SaveRecord()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (string.IsNullOrEmpty(SelectedStaffId))
			{
				fn.Alert("Staff Id has not been selected. Restart the enrollment process.");
				ClearBoxes();
				return;
			}
			string msg = "";
			string text = "SELECT * FROM staff WHERE TRIM(staffid) = '" + SelectedStaffId.Trim() + "'";
			MySqlConnection val = new MySqlConnection(modTicketa.connStr);
			try
			{
				val.Open();
				new MySqlCommand();
				MySqlDataReader val2 = new MySqlCommand(text, val).ExecuteReader();
				if (val2.HasRows)
				{
					if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "LEFT INDEX", TextCompare: false) == 0)
					{
						text = "UPDATE staff SET left_index='" + txtData + "',uploaded=0 WHERE TRIM(staffid) = '" + SelectedStaffId.Trim() + "'";
						msg = "LEFT INDEX record has been saved successfully.";
					}
					else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "LEFT THUMB", TextCompare: false) == 0)
					{
						text = "UPDATE staff SET left_thumb='" + txtData + "',uploaded=0 WHERE TRIM(staffid) = '" + SelectedStaffId.Trim() + "'";
						msg = "LEFT THUMB record has been saved successfully.";
					}
					else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "RIGHT INDEX", TextCompare: false) == 0)
					{
						text = "UPDATE staff SET right_index='" + txtData + "',uploaded=0 WHERE TRIM(staffid) = '" + SelectedStaffId.Trim() + "'";
						msg = "RIGHT INDEX record has been saved successfully.";
					}
					else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "RIGHT THUMB", TextCompare: false) == 0)
					{
						text = "UPDATE staff SET right_thumb='" + txtData + "',uploaded=0 WHERE TRIM(staffid) = '" + SelectedStaffId.Trim() + "'";
						msg = "RIGHT THUMB record has been saved successfully.";
					}
					val2.Close();
					new MySqlCommand(text, val)
					{
						CommandType = CommandType.Text
					}.ExecuteNonQuery();
					fn.Alert(msg);
					SetSave(text: true);
					SetStatus("");
					MyProject.Forms.frmPrintTicket.Enrolled = true;
					if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "LEFT INDEX", TextCompare: false) == 0)
					{
						btnCaptureLeftIndex.Enabled = true;
					}
					else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "LEFT THUMB", TextCompare: false) == 0)
					{
						btnCaptureLeftThumb.Enabled = true;
					}
					else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "RIGHT INDEX", TextCompare: false) == 0)
					{
						btnCaptureRightIndex.Enabled = true;
					}
					else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "RIGHT THUMB", TextCompare: false) == 0)
					{
						btnCaptureRightThumb.Enabled = true;
					}
				}
				else
				{
					fn.Alert("Staff record with Id " + SelectedStaffId + " was not found in the database.");
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("SaveRecord ERROR:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void SaveRecordLocal()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (string.IsNullOrEmpty(SelectedStaffId))
			{
				fn.Alert("Staff Id has not been selected. Restart the enrollment process.");
				ClearBoxes();
				return;
			}
			string text = "SELECT * FROM staff WHERE TRIM(staffid) = '" + SelectedStaffId.Trim() + "'";
			MySqlConnection val = new MySqlConnection(modTicketa.connStr_Local);
			try
			{
				val.Open();
				new MySqlCommand();
				MySqlDataReader val2 = new MySqlCommand(text, val).ExecuteReader();
				if (val2.HasRows)
				{
					if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "LEFT INDEX", TextCompare: false) == 0)
					{
						text = "UPDATE staff SET left_index='" + txtData + "' WHERE TRIM(staffid) = '" + SelectedStaffId.Trim() + "'";
					}
					else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "LEFT THUMB", TextCompare: false) == 0)
					{
						text = "UPDATE staff SET left_thumb='" + txtData + "' WHERE TRIM(staffid) = '" + SelectedStaffId.Trim() + "'";
					}
					else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "RIGHT INDEX", TextCompare: false) == 0)
					{
						text = "UPDATE staff SET right_index='" + txtData + "' WHERE TRIM(staffid) = '" + SelectedStaffId.Trim() + "'";
					}
					else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "RIGHT THUMB", TextCompare: false) == 0)
					{
						text = "UPDATE staff SET right_thumb='" + txtData + "' WHERE TRIM(staffid) = '" + SelectedStaffId.Trim() + "'";
					}
					val2.Close();
					new MySqlCommand(text, val)
					{
						CommandType = CommandType.Text
					}.ExecuteNonQuery();
					MyProject.Forms.frmPrintTicket.Enrolled = true;
					if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "LEFT INDEX", TextCompare: false) == 0)
					{
						btnCaptureLeftIndex.Enabled = true;
					}
					else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "LEFT THUMB", TextCompare: false) == 0)
					{
						btnCaptureLeftThumb.Enabled = true;
					}
					else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "RIGHT INDEX", TextCompare: false) == 0)
					{
						btnCaptureRightIndex.Enabled = true;
					}
					else if (Operators.CompareString(CurrentFinger.Trim().ToUpper(), "RIGHT THUMB", TextCompare: false) == 0)
					{
						btnCaptureRightThumb.Enabled = true;
					}
					txtStatus.Text = "";
					CurrentFinger = "";
					if (CheckIfAllFingersHasBeenCaptured())
					{
						SelectedStaffId = "";
						txtCadre.Text = "";
						txtDept.Text = "";
						txtName.Text = "";
						txtTicketValue.Text = "";
						lblCurrency.Text = "";
						cboStaffID.Text = "";
						cboStaffID.SelectedIndex = -1;
					}
					StopCapture();
				}
				else
				{
					fn.Alert("Staff record with Id " + SelectedStaffId + " was not found in the desktop database.");
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("SaveRecordLocal ERROR:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private bool CheckIfAllFingersHasBeenCaptured()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		bool result;
		try
		{
			bool flag = false;
			string text = "SELECT * FROM staff WHERE TRIM(staffid) = '" + SelectedStaffId.Trim() + "'";
			MySqlConnection val = new MySqlConnection(modTicketa.connStr);
			try
			{
				val.Open();
				new MySqlCommand();
				MySqlDataReader val2 = new MySqlCommand(text, val).ExecuteReader();
				if (val2.HasRows)
				{
					val2.Read();
					bool flag2 = default(bool);
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["right_thumb"])) && !string.IsNullOrEmpty(Conversions.ToString(val2["right_thumb"])))
					{
						flag2 = true;
					}
					bool flag3 = default(bool);
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["right_index"])) && !string.IsNullOrEmpty(Conversions.ToString(val2["right_index"])))
					{
						flag3 = true;
					}
					bool flag4 = default(bool);
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["left_thumb"])) && !string.IsNullOrEmpty(Conversions.ToString(val2["left_thumb"])))
					{
						flag4 = true;
					}
					bool flag5 = default(bool);
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["left_index"])) && !string.IsNullOrEmpty(Conversions.ToString(val2["left_index"])))
					{
						flag5 = true;
					}
					if (flag2 && flag3 && flag4 && flag5)
					{
						flag = true;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			result = flag;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("CheckIfAllFingersHasBeenCaptured ERROR:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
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
			cboStaffID.Text = "";
			cboStaffID.SelectedIndex = -1;
			txtStatus.Text = "";
			CurrentFinger = "";
			pixLeftIndex.Image = null;
			pixLeftThumb.Image = null;
			pixRightIndex.Image = null;
			pixRightThumb.Image = null;
			btnCaptureLeftIndex.Enabled = false;
			btnCaptureLeftThumb.Enabled = false;
			btnCaptureRightIndex.Enabled = false;
			btnCaptureRightThumb.Enabled = false;
			LoadRecords();
			StopCapture();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("ClearBoxes ERROR:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (cboStaffID.Items.Count > 0)
				{
					MyProject.Forms.frmSearch.ShowDialog();
					if (!(!string.IsNullOrEmpty(SearchId) & !string.IsNullOrEmpty(SearchName)))
					{
						return;
					}
					int num = cboStaffID.Items.Count - 1;
					for (int i = 0; i <= num; i++)
					{
						if (cboStaffID.Items[i].ToString().Contains(SearchId) || cboStaffID.Items[i].ToString().Contains(SearchName))
						{
							cboStaffID.SelectedIndex = i;
							fn.Alert("Staff With Id, " + SearchId.ToUpper() + " And Name " + SearchName.ToUpper() + " Was Found");
							break;
						}
					}
				}
				else
				{
					fn.Alert("There are no staff records to search.");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show("Search Button Click ERROR:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}
}
