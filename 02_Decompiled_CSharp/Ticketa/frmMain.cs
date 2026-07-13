using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;
using Ticketa.My;
using Ticketa.My.Resources;

namespace Ticketa;

[DesignerGenerated]
public class frmMain : Form
{
	private clsUserDefinedFunctions fn;

	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[CompilerGenerated]
	[AccessedThroughProperty("btnEnroll")]
	private Button _btnEnroll;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTicket")]
	private Button _btnTicket;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTestPrinterCode")]
	private Button _btnTestPrinterCode;

	[field: AccessedThroughProperty("lblTitle")]
	internal virtual Label lblTitle
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("picLogo")]
	internal virtual PictureBox picLogo
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("picFidson")]
	internal virtual PictureBox picFidson
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button btnExit
	{
		[CompilerGenerated]
		get
		{
			return _btnExit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnExit_Click;
			Button button = _btnExit;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnExit = value;
			button = _btnExit;
			if (button != null)
			{
				button.Click += value2;
			}
		}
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
			EventHandler value2 = btnEnroll_Click;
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

	internal virtual Button btnTicket
	{
		[CompilerGenerated]
		get
		{
			return _btnTicket;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTicket_Click;
			Button button = _btnTicket;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTicket = value;
			button = _btnTicket;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("ToolTip1")]
	internal virtual ToolTip ToolTip1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button btnTestPrinterCode
	{
		[CompilerGenerated]
		get
		{
			return _btnTestPrinterCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTestPrinterCode_Click;
			Button button = _btnTestPrinterCode;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTestPrinterCode = value;
			button = _btnTestPrinterCode;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	public frmMain()
	{
		base.FormClosing += frmMain_FormClosing;
		base.Load += frmMain_Load;
		fn = new clsUserDefinedFunctions();
		InitializeComponent();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Application.Exit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Exit button click error: \r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (MessageBox.Show("Are you sure you want to exit the application?", "Ticketa", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
			{
				e.Cancel = true;
			}
			modTicketa.CurrentUser.LogOutDate = Strings.Format(DateTime.Now, "yyyy-MM-dd h:mm:tt");
			fn.LogDetails("Logged Out Successfully.", "LOGOUT");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Main Form Closing error: \r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void frmMain_Load(object sender, EventArgs e)
	{
		try
		{
			btnTicket.Left = checked((int)Math.Round((double)(base.Width - btnTicket.Width) / 2.0));
			btnEnroll.Left = btnTicket.Left;
			btnExit.Left = btnTicket.Left;
			if (File.Exists(modTicketa.DataFolder + "\\sipa.add"))
			{
				modTicketa.ServerAddress = MyProject.Computer.FileSystem.ReadAllText(modTicketa.DataFolder + "\\sipa.add");
				if (string.IsNullOrEmpty(modTicketa.ServerAddress))
				{
					MyProject.Forms.frmServerIP.ShowDialog();
					return;
				}
				fn.GetParameters();
				modTicketa.connStr = "Server=" + modTicketa.ServerIP + ";Port=3306;Database=" + modTicketa.DBName + ";Uid=" + modTicketa.DBUsername + ";Pwd=" + modTicketa.DBPwd;
				modTicketa.PixPath = modTicketa.FolderPath;
			}
			else
			{
				MyProject.Forms.frmServerIP.ShowDialog();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void btnEnroll_Click(object sender, EventArgs e)
	{
		try
		{
			MyProject.Forms.frmLogin.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Load Enroll Form Button Click Error:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void btnTicket_Click(object sender, EventArgs e)
	{
		try
		{
			MyProject.Forms.frmPrintTicket.Show();
			Hide();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Load Print Ticket Form Button Click Error:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void btnTestPrinterCode_Click(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			text = "SELECT * FROM staff WHERE (TRIM(staffid) = 'FID001')";
			MySqlDataReader val = fn.ExecReader(text);
			if (val.Read())
			{
				PrintingFormat printingFormat = new PrintingFormat();
				string currentDirectory = MyProject.Computer.FileSystem.CurrentDirectory;
				Image img = Image.FromFile(currentDirectory + "\\images\\fidson.png");
				Image.FromFile(currentDirectory + "\\0101210001.jpg");
				Printer.NewPrint();
				Printer.Print(img, 120, 150);
				Printer.Print(" ");
				int[] array = new int[3] { 100, 100, 100 };
				StringFormat[] array2 = new StringFormat[3] { printingFormat.MidLeft, printingFormat.MidCenter, printingFormat.MidCenter };
				Printer.SetFont("Arial", 14f, FontStyle.Bold);
				array2 = new StringFormat[1] { printingFormat.MidCenter };
				array = new int[1] { 280 };
				Printer.Print("MEAL TICKET", array, array2);
				Printer.Print(".................................................");
				Printer.Print(" ");
				array2 = new StringFormat[3] { printingFormat.MidLeft, printingFormat.MidLeft, printingFormat.MidLeft };
				array = new int[3] { 82, 13, 185 };
				Printer.SetFont("Arial", 9f, FontStyle.Regular);
				string text2 = "0203210001";
				Printer.Print("Ticket No;:;" + text2, array, array2);
				Printer.Print(" ");
				Printer.Print("Date;:;" + Conversions.ToString(DateTime.Today) + "\t".ToString() + " @ " + DateAndTime.Now.ToLongTimeString(), array, array2);
				Printer.Print(" ");
				Printer.Print("Staff ID;:;" + val["staffid"].ToString().Trim().ToUpper(), array, array2);
				Printer.Print(" ");
				Printer.Print("Staff Name;:;" + val["staffname"].ToString().Trim().ToUpper(), array, array2);
				Printer.Print(" ");
				Printer.Print("Dept;:;" + val["dept"].ToString().Trim().ToUpper(), array, array2);
				Printer.Print(" ");
				Printer.Print("Cadre;:;" + val["cadre"].ToString().Trim().ToUpper(), array, array2);
				Printer.Print(" ");
				Printer.Print("Ticket Value;:;₦ " + Strings.FormatNumber(val["ticket_value"].ToString().Trim(), 2, TriState.False, TriState.False, TriState.True), array, array2);
				Printer.Print(" ");
				Printer.DoPrint();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Test Printer Code Button Click Error:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ticketa.frmMain));
		this.lblTitle = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnEnroll = new System.Windows.Forms.Button();
		this.btnTicket = new System.Windows.Forms.Button();
		this.picFidson = new System.Windows.Forms.PictureBox();
		this.picLogo = new System.Windows.Forms.PictureBox();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.btnTestPrinterCode = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.picFidson).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.picLogo).BeginInit();
		base.SuspendLayout();
		this.lblTitle.AutoSize = true;
		this.lblTitle.BackColor = System.Drawing.Color.Transparent;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 36f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.lblTitle.Location = new System.Drawing.Point(300, 11);
		this.lblTitle.Name = "lblTitle";
		this.lblTitle.Size = new System.Drawing.Size(291, 69);
		this.lblTitle.TabIndex = 0;
		this.lblTitle.Text = "TICKETA";
		this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.btnExit.BackColor = System.Drawing.Color.Maroon;
		this.btnExit.Font = new System.Drawing.Font("Arial", 20f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnExit.ForeColor = System.Drawing.Color.White;
		this.btnExit.Image = Ticketa.My.Resources.Resources.logout;
		this.btnExit.Location = new System.Drawing.Point(182, 531);
		this.btnExit.Name = "btnExit";
		this.btnExit.Size = new System.Drawing.Size(514, 125);
		this.btnExit.TabIndex = 2;
		this.btnExit.Text = "E&XIT";
		this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.ToolTip1.SetToolTip(this.btnExit, "Exit Ticketa");
		this.btnExit.UseVisualStyleBackColor = false;
		this.btnEnroll.BackColor = System.Drawing.Color.DarkGoldenrod;
		this.btnEnroll.Font = new System.Drawing.Font("Arial", 20f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnEnroll.ForeColor = System.Drawing.Color.MistyRose;
		this.btnEnroll.Image = (System.Drawing.Image)resources.GetObject("btnEnroll.Image");
		this.btnEnroll.Location = new System.Drawing.Point(182, 362);
		this.btnEnroll.Name = "btnEnroll";
		this.btnEnroll.Size = new System.Drawing.Size(514, 125);
		this.btnEnroll.TabIndex = 1;
		this.btnEnroll.Text = "&ENROLL STAFF";
		this.btnEnroll.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnEnroll.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.ToolTip1.SetToolTip(this.btnEnroll, "Click Here To Capture Staff Biometric Data (Fingerprint)");
		this.btnEnroll.UseVisualStyleBackColor = false;
		this.btnTicket.BackColor = System.Drawing.Color.DarkGoldenrod;
		this.btnTicket.Font = new System.Drawing.Font("Arial", 20f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnTicket.ForeColor = System.Drawing.Color.MistyRose;
		this.btnTicket.Image = Ticketa.My.Resources.Resources.printticket;
		this.btnTicket.Location = new System.Drawing.Point(182, 193);
		this.btnTicket.Name = "btnTicket";
		this.btnTicket.Size = new System.Drawing.Size(514, 125);
		this.btnTicket.TabIndex = 0;
		this.btnTicket.Text = "&PRINT MEAL TICKET";
		this.btnTicket.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnTicket.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.ToolTip1.SetToolTip(this.btnTicket, "Click Here To Print Staff Ticket");
		this.btnTicket.UseVisualStyleBackColor = false;
		this.picFidson.BackColor = System.Drawing.Color.Transparent;
		this.picFidson.BackgroundImage = (System.Drawing.Image)resources.GetObject("picFidson.BackgroundImage");
		this.picFidson.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.picFidson.Location = new System.Drawing.Point(745, 0);
		this.picFidson.Name = "picFidson";
		this.picFidson.Size = new System.Drawing.Size(138, 154);
		this.picFidson.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.picFidson.TabIndex = 2;
		this.picFidson.TabStop = false;
		this.picLogo.BackColor = System.Drawing.Color.Transparent;
		this.picLogo.BackgroundImage = (System.Drawing.Image)resources.GetObject("picLogo.BackgroundImage");
		this.picLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.picLogo.Location = new System.Drawing.Point(1, 0);
		this.picLogo.Name = "picLogo";
		this.picLogo.Size = new System.Drawing.Size(138, 154);
		this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.picLogo.TabIndex = 1;
		this.picLogo.TabStop = false;
		this.btnTestPrinterCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnTestPrinterCode.Location = new System.Drawing.Point(702, 362);
		this.btnTestPrinterCode.Name = "btnTestPrinterCode";
		this.btnTestPrinterCode.Size = new System.Drawing.Size(168, 125);
		this.btnTestPrinterCode.TabIndex = 3;
		this.btnTestPrinterCode.Text = "TEST CODE";
		this.btnTestPrinterCode.UseVisualStyleBackColor = true;
		this.btnTestPrinterCode.Visible = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Ticketa.My.Resources.Resources.background;
		base.ClientSize = new System.Drawing.Size(882, 668);
		base.ControlBox = false;
		base.Controls.Add(this.btnTestPrinterCode);
		base.Controls.Add(this.btnEnroll);
		base.Controls.Add(this.btnTicket);
		base.Controls.Add(this.btnExit);
		base.Controls.Add(this.picFidson);
		base.Controls.Add(this.picLogo);
		base.Controls.Add(this.lblTitle);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "frmMain";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		((System.ComponentModel.ISupportInitialize)this.picFidson).EndInit();
		((System.ComponentModel.ISupportInitialize)this.picLogo).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
