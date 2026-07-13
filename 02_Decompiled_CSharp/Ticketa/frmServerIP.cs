using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Ticketa.My;

namespace Ticketa;

[DesignerGenerated]
public class frmServerIP : Form
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	private clsUserDefinedFunctions fn;

	[field: AccessedThroughProperty("tab")]
	internal virtual TableLayoutPanel tab
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button btnOK
	{
		[CompilerGenerated]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnOK_Click;
			Button button = _btnOK;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnOK = value;
			button = _btnOK;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnCancel
	{
		[CompilerGenerated]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnCancel_Click;
			Button button = _btnCancel;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnCancel = value;
			button = _btnCancel;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("lblIP")]
	internal virtual Label lblIP
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtIP")]
	internal virtual ctl_IPAddress txtIP
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblDBName")]
	internal virtual Label lblDBName
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblUsername")]
	internal virtual Label lblUsername
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblPwd")]
	internal virtual Label lblPwd
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtDBName")]
	internal virtual TextBox txtDBName
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtUsername")]
	internal virtual TextBox txtUsername
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtPwd")]
	internal virtual TextBox txtPwd
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("ToolTip1")]
	internal virtual ToolTip ToolTip1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	public frmServerIP()
	{
		base.FormClosing += frmServerIP_FormClosing;
		base.Load += frmServerIP_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ticketa.frmServerIP));
		this.tab = new System.Windows.Forms.TableLayoutPanel();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.lblIP = new System.Windows.Forms.Label();
		this.lblDBName = new System.Windows.Forms.Label();
		this.lblUsername = new System.Windows.Forms.Label();
		this.lblPwd = new System.Windows.Forms.Label();
		this.txtDBName = new System.Windows.Forms.TextBox();
		this.txtUsername = new System.Windows.Forms.TextBox();
		this.txtPwd = new System.Windows.Forms.TextBox();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.txtIP = new Ticketa.ctl_IPAddress();
		this.tab.SuspendLayout();
		base.SuspendLayout();
		this.tab.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.tab.ColumnCount = 2;
		this.tab.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tab.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tab.Controls.Add(this.btnOK, 0, 0);
		this.tab.Controls.Add(this.btnCancel, 1, 0);
		this.tab.Location = new System.Drawing.Point(245, 435);
		this.tab.Margin = new System.Windows.Forms.Padding(4);
		this.tab.Name = "tab";
		this.tab.RowCount = 1;
		this.tab.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tab.Size = new System.Drawing.Size(195, 72);
		this.tab.TabIndex = 8;
		this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOK.Location = new System.Drawing.Point(4, 11);
		this.btnOK.Margin = new System.Windows.Forms.Padding(4);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new System.Drawing.Size(89, 50);
		this.btnOK.TabIndex = 9;
		this.btnOK.Text = "OK";
		this.ToolTip1.SetToolTip(this.btnOK, "Click to save the entries");
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCancel.Location = new System.Drawing.Point(101, 11);
		this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(89, 50);
		this.btnCancel.TabIndex = 10;
		this.btnCancel.Text = "&Cancel";
		this.lblIP.AutoSize = true;
		this.lblIP.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblIP.Location = new System.Drawing.Point(20, 16);
		this.lblIP.Name = "lblIP";
		this.lblIP.Size = new System.Drawing.Size(234, 24);
		this.lblIP.TabIndex = 0;
		this.lblIP.Text = "&Enter Server IP Address";
		this.lblIP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.ToolTip1.SetToolTip(this.lblIP, "Enter the server IP Address");
		this.lblDBName.AutoSize = true;
		this.lblDBName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDBName.Location = new System.Drawing.Point(20, 116);
		this.lblDBName.Name = "lblDBName";
		this.lblDBName.Size = new System.Drawing.Size(238, 24);
		this.lblDBName.TabIndex = 2;
		this.lblDBName.Text = "Desktop &Database Name";
		this.lblDBName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.ToolTip1.SetToolTip(this.lblDBName, "Enter the desktop database name");
		this.lblUsername.AutoSize = true;
		this.lblUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblUsername.Location = new System.Drawing.Point(20, 220);
		this.lblUsername.Name = "lblUsername";
		this.lblUsername.Size = new System.Drawing.Size(278, 24);
		this.lblUsername.TabIndex = 4;
		this.lblUsername.Text = "Desktop Database &Username";
		this.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.ToolTip1.SetToolTip(this.lblUsername, "Enter desktop database username");
		this.lblPwd.AutoSize = true;
		this.lblPwd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPwd.Location = new System.Drawing.Point(20, 320);
		this.lblPwd.Name = "lblPwd";
		this.lblPwd.Size = new System.Drawing.Size(273, 24);
		this.lblPwd.TabIndex = 6;
		this.lblPwd.Text = "Desktop Database &Password";
		this.lblPwd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.ToolTip1.SetToolTip(this.lblPwd, "Enter the desktop database password");
		this.txtDBName.Font = new System.Drawing.Font("Myriad Pro", 14f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtDBName.Location = new System.Drawing.Point(20, 144);
		this.txtDBName.Name = "txtDBName";
		this.txtDBName.ReadOnly = true;
		this.txtDBName.Size = new System.Drawing.Size(458, 35);
		this.txtDBName.TabIndex = 3;
		this.txtDBName.TabStop = false;
		this.txtDBName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ToolTip1.SetToolTip(this.txtDBName, "Enter the desktop database name");
		this.txtUsername.Font = new System.Drawing.Font("Myriad Pro", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtUsername.Location = new System.Drawing.Point(20, 248);
		this.txtUsername.Name = "txtUsername";
		this.txtUsername.Size = new System.Drawing.Size(458, 31);
		this.txtUsername.TabIndex = 5;
		this.txtUsername.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ToolTip1.SetToolTip(this.txtUsername, "Enter desktop database username");
		this.txtPwd.Font = new System.Drawing.Font("Myriad Pro", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtPwd.Location = new System.Drawing.Point(20, 354);
		this.txtPwd.Name = "txtPwd";
		this.txtPwd.Size = new System.Drawing.Size(458, 31);
		this.txtPwd.TabIndex = 7;
		this.txtPwd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ToolTip1.SetToolTip(this.txtPwd, "Enter the desktop database password");
		this.txtIP.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.txtIP.BackColor = System.Drawing.Color.White;
		this.txtIP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtIP.Font = new System.Drawing.Font("Myriad Pro", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtIP.Location = new System.Drawing.Point(20, 52);
		this.txtIP.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
		this.txtIP.Name = "txtIP";
		this.txtIP.Size = new System.Drawing.Size(160, 27);
		this.txtIP.TabIndex = 1;
		this.ToolTip1.SetToolTip(this.txtIP, "Enter the server IP Address");
		base.AcceptButton = this.btnOK;
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(514, 507);
		base.Controls.Add(this.txtPwd);
		base.Controls.Add(this.txtUsername);
		base.Controls.Add(this.txtDBName);
		base.Controls.Add(this.lblPwd);
		base.Controls.Add(this.lblUsername);
		base.Controls.Add(this.lblDBName);
		base.Controls.Add(this.txtIP);
		base.Controls.Add(this.lblIP);
		base.Controls.Add(this.tab);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(4);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmServerIP";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Server IP Address";
		this.tab.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		try
		{
			string text = Strings.Join(txtIP.IP, ".").Replace(" ", "").Trim();
			string text2 = txtDBName.Text.Trim();
			string text3 = txtUsername.Text.Trim();
			string text4 = txtPwd.Text;
			if (string.IsNullOrEmpty(text))
			{
				fn.Alert("Server IP address field must not be blank. Please enter a valid server IP address");
				txtIP.Focus();
				return;
			}
			if (Operators.CompareString(text, "...", TextCompare: false) == 0)
			{
				fn.Alert("Server IP address field must not be blank. Please enter a valid server IP address");
				txtIP.Focus();
				return;
			}
			IPAddress address = IPAddress.Parse(text);
			if (!IPAddress.TryParse(text, out address))
			{
				fn.Alert(text + " is not a Valid IP Address!");
				txtIP.Focus();
				return;
			}
			if (string.IsNullOrEmpty(text3))
			{
				fn.Alert("Desktop database username must not be blank.");
				txtUsername.Focus();
				return;
			}
			if (Versioned.IsNumeric(text3))
			{
				fn.Alert("Database username MUST NOT be a number. Current entry <b>'+un+'</b> is not valid.");
				txtUsername.Focus();
				return;
			}
			if (File.Exists(modTicketa.DataFolder + "\\sipa.add"))
			{
				MyProject.Computer.FileSystem.WriteAllText(modTicketa.DataFolder + "\\sipa.add", "", append: false);
			}
			string text5 = modTicketa.Encrypt("SERVERIP^" + text);
			string text6 = modTicketa.Encrypt("DBNAME^" + text2);
			string text7 = modTicketa.Encrypt("DESKTOP_DBUNAME^" + text3);
			string text8 = modTicketa.Encrypt("DESKTOP_DBPWD^" + text4);
			MyProject.Computer.FileSystem.WriteAllText(modTicketa.DataFolder + "\\sipa.add", text5, append: false);
			MyProject.Computer.FileSystem.WriteAllText(modTicketa.DataFolder + "\\sipa.add", "\r\n" + text6, append: true);
			MyProject.Computer.FileSystem.WriteAllText(modTicketa.DataFolder + "\\sipa.add", "\r\n" + text7, append: true);
			MyProject.Computer.FileSystem.WriteAllText(modTicketa.DataFolder + "\\sipa.add", "\r\n" + text8, append: true);
			modTicketa.ServerAddress = text;
			modTicketa.DBName_Local = text2;
			modTicketa.DBUsername_Local = text3;
			modTicketa.DBPwd_Local = text4;
			fn.Alert("Desktop settings was saved successfully.");
			MyProject.Forms.frmPrintTicket.Show();
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			fn.Alert(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		try
		{
			modTicketa.ForceClose = true;
			Application.Exit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception exx = ex;
			fn.AlertError("Cancel Button Click Error:", exx);
			ProjectData.ClearProjectError();
		}
	}

	private void frmServerIP_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (string.IsNullOrEmpty(modTicketa.ServerAddress))
			{
				modTicketa.ForceClose = true;
				Application.Exit();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception exx = ex;
			fn.AlertError("Form Closing Error:", exx);
			ProjectData.ClearProjectError();
		}
	}

	private void frmServerIP_Load(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				lblIP.Left = (int)Math.Round((double)(base.Width - lblIP.Width) / 2.0);
				txtIP.Left = (int)Math.Round((double)(base.Width - txtIP.Width) / 2.0);
				lblDBName.Left = (int)Math.Round((double)(base.Width - lblDBName.Width) / 2.0);
				txtDBName.Left = (int)Math.Round((double)(base.Width - txtDBName.Width) / 2.0);
				lblUsername.Left = (int)Math.Round((double)(base.Width - lblUsername.Width) / 2.0);
				txtUsername.Left = (int)Math.Round((double)(base.Width - txtUsername.Width) / 2.0);
				lblPwd.Left = (int)Math.Round((double)(base.Width - lblPwd.Width) / 2.0);
				txtPwd.Left = (int)Math.Round((double)(base.Width - txtPwd.Width) / 2.0);
				modTicketa.ComputerIPAddress = fn.GetIPAddress().Trim();
				modTicketa.ComputerName = fn.GetComputerName().Trim();
				modTicketa.DesktopId = "";
				modTicketa.EmployeeStatusStored = "";
				modTicketa.DesktopDepts = "";
				txtDBName.Text = "ticketadb";
				tab.Left = (int)Math.Round((double)(base.Width - tab.Width) / 2.0);
				if (!Directory.Exists(modTicketa.DataFolder))
				{
					Directory.CreateDirectory(modTicketa.DataFolder);
				}
				if (File.Exists(modTicketa.DataFolder + "\\sipa.add"))
				{
					fn.GetLocalParameters(modTicketa.DataFolder + "\\sipa.add");
				}
				else
				{
					modTicketa.ServerAddress = "";
					modTicketa.ServerIP = "";
					modTicketa.ComputerName = "";
					modTicketa.ComputerIPAddress = "";
					modTicketa.DesktopId = "";
					modTicketa.EmployeeStatusStored = "";
					modTicketa.DesktopDepts = "";
					modTicketa.DBUsername_Local = "";
					modTicketa.DBPwd_Local = "";
					modTicketa.DBName = "";
				}
				if (!string.IsNullOrEmpty(modTicketa.ServerAddress) & !string.IsNullOrEmpty(modTicketa.DBName) & !string.IsNullOrEmpty(modTicketa.DBUsername_Local))
				{
					MyProject.Forms.frmPrintTicket.Show();
					Close();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception exx = ex;
				fn.AlertError("Form Load Error:", exx);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void txtIP_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (!char.IsDigit(Strings.Chr(e.KeyValue)))
			{
				if ((e.KeyCode != Keys.ControlKey) & (e.KeyCode != Keys.Menu) & (e.KeyCode != Keys.OemPeriod) & (e.KeyCode != Keys.Decimal) & (e.KeyCode != Keys.Back) & (e.KeyCode != Keys.Delete) & (e.KeyCode != Keys.Down) & (e.KeyCode != Keys.Up) & (e.KeyCode != Keys.Left) & (e.KeyCode != Keys.Right))
				{
					fn.Beep();
					e.SuppressKeyPress = true;
				}
				else
				{
					_ = (e.KeyCode == Keys.D0) | (e.KeyCode == Keys.D1) | (e.KeyCode == Keys.D2) | (e.KeyCode == Keys.D3) | (e.KeyCode == Keys.D4) | (e.KeyCode == Keys.D5) | (e.KeyCode == Keys.D6) | (e.KeyCode == Keys.D7) | (e.KeyCode == Keys.D8) | (e.KeyCode == Keys.D9) | (e.KeyCode == Keys.Oemcomma) | (e.KeyCode == Keys.OemMinus) | (e.KeyCode == Keys.Oemtilde);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception exx = ex;
			fn.AlertError("Text 1 KeyDown Error:", exx);
			ProjectData.ClearProjectError();
		}
	}
}
