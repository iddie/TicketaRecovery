using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;
using Ticketa.My;
using Ticketa.My.Resources;

namespace Ticketa;

[DesignerGenerated]
public class frmLogin : Form
{
	[CompilerGenerated]
	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	private IContainer components;

	private clsUserDefinedFunctions fn;

	[field: AccessedThroughProperty("LogoPictureBox")]
	internal virtual PictureBox LogoPictureBox
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblEmail")]
	internal virtual Label lblEmail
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

	[field: AccessedThroughProperty("txtEmail")]
	internal virtual TextBox txtEmail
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

	public frmLogin()
	{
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ticketa.frmLogin));
		this.lblEmail = new System.Windows.Forms.Label();
		this.lblPwd = new System.Windows.Forms.Label();
		this.txtEmail = new System.Windows.Forms.TextBox();
		this.txtPwd = new System.Windows.Forms.TextBox();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.LogoPictureBox = new System.Windows.Forms.PictureBox();
		this.lblTitle = new System.Windows.Forms.Label();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		((System.ComponentModel.ISupportInitialize)this.LogoPictureBox).BeginInit();
		base.SuspendLayout();
		this.lblEmail.Font = new System.Drawing.Font("Calibri", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblEmail.Location = new System.Drawing.Point(216, 57);
		this.lblEmail.Name = "lblEmail";
		this.lblEmail.Size = new System.Drawing.Size(220, 23);
		this.lblEmail.TabIndex = 1;
		this.lblEmail.Text = "&User Email";
		this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.lblPwd.Font = new System.Drawing.Font("Calibri", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPwd.Location = new System.Drawing.Point(216, 139);
		this.lblPwd.Name = "lblPwd";
		this.lblPwd.Size = new System.Drawing.Size(220, 23);
		this.lblPwd.TabIndex = 3;
		this.lblPwd.Text = "&Password";
		this.lblPwd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtEmail.Location = new System.Drawing.Point(216, 87);
		this.txtEmail.Name = "txtEmail";
		this.txtEmail.Size = new System.Drawing.Size(360, 27);
		this.txtEmail.TabIndex = 2;
		this.ToolTip1.SetToolTip(this.txtEmail, "Enter Your Email");
		this.txtPwd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtPwd.Location = new System.Drawing.Point(216, 169);
		this.txtPwd.Name = "txtPwd";
		this.txtPwd.PasswordChar = '*';
		this.txtPwd.Size = new System.Drawing.Size(360, 27);
		this.txtPwd.TabIndex = 4;
		this.ToolTip1.SetToolTip(this.txtPwd, "Enter Your Access Password");
		this.btnOK.BackColor = System.Drawing.Color.AntiqueWhite;
		this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOK.Location = new System.Drawing.Point(216, 217);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new System.Drawing.Size(152, 47);
		this.btnOK.TabIndex = 5;
		this.btnOK.Text = "&OK";
		this.ToolTip1.SetToolTip(this.btnOK, "Click Here To Log In");
		this.btnOK.UseVisualStyleBackColor = false;
		this.btnCancel.BackColor = System.Drawing.Color.NavajoWhite;
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCancel.Location = new System.Drawing.Point(424, 217);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(152, 47);
		this.btnCancel.TabIndex = 6;
		this.btnCancel.Text = "&Cancel";
		this.ToolTip1.SetToolTip(this.btnCancel, "Click Here To Cancel Login");
		this.btnCancel.UseVisualStyleBackColor = false;
		this.LogoPictureBox.Image = Ticketa.My.Resources.Resources.ticketa;
		this.LogoPictureBox.Location = new System.Drawing.Point(0, 16);
		this.LogoPictureBox.Name = "LogoPictureBox";
		this.LogoPictureBox.Size = new System.Drawing.Size(202, 239);
		this.LogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.LogoPictureBox.TabIndex = 0;
		this.LogoPictureBox.TabStop = false;
		this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblTitle.AutoSize = true;
		this.lblTitle.BackColor = System.Drawing.Color.FromArgb(128, 64, 64);
		this.lblTitle.Font = new System.Drawing.Font("Arial Narrow", 14f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.Color.White;
		this.lblTitle.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
		this.lblTitle.Location = new System.Drawing.Point(319, 0);
		this.lblTitle.Name = "lblTitle";
		this.lblTitle.Size = new System.Drawing.Size(133, 29);
		this.lblTitle.TabIndex = 0;
		this.lblTitle.Text = "USER LOGIN";
		this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.ToolTip1.SetToolTip(this.lblTitle, "User Login");
		base.AcceptButton = this.btnOK;
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(584, 270);
		base.Controls.Add(this.lblTitle);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOK);
		base.Controls.Add(this.txtPwd);
		base.Controls.Add(this.txtEmail);
		base.Controls.Add(this.lblPwd);
		base.Controls.Add(this.lblEmail);
		base.Controls.Add(this.LogoPictureBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmLogin";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Ticketa Login";
		((System.ComponentModel.ISupportInitialize)this.LogoPictureBox).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		try
		{
			if (ValidateInfo() && login(txtEmail.Text, txtPwd.Text))
			{
				MyProject.Forms.frmEnroll.Show();
				MyProject.Forms.frmMain.Hide();
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Login OK Button Click Error:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private bool login(string Email, string Password)
	{
		string text = "";
		clsUserDefinedFunctions clsUserDefinedFunctions2 = new clsUserDefinedFunctions();
		text = "SELECT * FROM userinfo WHERE TRIM(email) = '" + Email.Trim() + "'";
		MySqlDataReader val = clsUserDefinedFunctions2.ExecReader(text);
		if (val.Read())
		{
			if (Operators.CompareString(modTicketa.Decrypt(Conversions.ToString(val["pwd"])), Password, TextCompare: false) == 0)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["role"])))
				{
					modTicketa.CurrentUser.Role = Strings.StrConv(val["role"].ToString().Trim(), VbStrConv.ProperCase);
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["fullname"])))
				{
					modTicketa.CurrentUser.Fullname = val["fullname"].ToString().Trim().ToUpper();
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["email"])))
				{
					modTicketa.CurrentUser.Email = val["email"].ToString().Trim();
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["pwd"])))
				{
					modTicketa.CurrentUser.PWD = val["pwd"].ToString();
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["phone"])))
				{
					modTicketa.CurrentUser.Phone = val["phone"].ToString().Trim();
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["DeleteItem"])))
				{
					if (Operators.ConditionalCompareObjectEqual(val["DeleteItem"], 1, TextCompare: false))
					{
						modTicketa.CurrentUser.DeleteItem = true;
					}
					else
					{
						modTicketa.CurrentUser.DeleteItem = false;
					}
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["EditItem"])))
				{
					if (Operators.ConditionalCompareObjectEqual(val["EditItem"], 1, TextCompare: false))
					{
						modTicketa.CurrentUser.EditItem = true;
					}
					else
					{
						modTicketa.CurrentUser.EditItem = false;
					}
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["AddItem"])))
				{
					if (Operators.ConditionalCompareObjectEqual(val["AddItem"], 1, TextCompare: false))
					{
						modTicketa.CurrentUser.AddItem = true;
					}
					else
					{
						modTicketa.CurrentUser.AddItem = false;
					}
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["CreateAccount"])))
				{
					if (Operators.ConditionalCompareObjectEqual(val["CreateAccount"], 1, TextCompare: false))
					{
						modTicketa.CurrentUser.CreateAccount = true;
					}
					else
					{
						modTicketa.CurrentUser.CreateAccount = false;
					}
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["ViewReports"])))
				{
					if (Operators.ConditionalCompareObjectEqual(val["ViewReports"], 1, TextCompare: false))
					{
						modTicketa.CurrentUser.ViewReports = true;
					}
					else
					{
						modTicketa.CurrentUser.ViewReports = false;
					}
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["ClearLogFiles"])))
				{
					if (Operators.ConditionalCompareObjectEqual(val["ClearLogFiles"], 1, TextCompare: false))
					{
						modTicketa.CurrentUser.ClearLogFiles = true;
					}
					else
					{
						modTicketa.CurrentUser.ClearLogFiles = false;
					}
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["CaptureBiometric"])))
				{
					if (Operators.ConditionalCompareObjectEqual(val["CaptureBiometric"], 1, TextCompare: false))
					{
						modTicketa.CurrentUser.CaptureBiometric = true;
					}
					else
					{
						modTicketa.CurrentUser.CaptureBiometric = false;
					}
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["CaptureStaff"])))
				{
					if (Operators.ConditionalCompareObjectEqual(val["CaptureStaff"], 1, TextCompare: false))
					{
						modTicketa.CurrentUser.CaptureStaff = true;
					}
					else
					{
						modTicketa.CurrentUser.CaptureStaff = false;
					}
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["SetParameters"])))
				{
					if (Operators.ConditionalCompareObjectEqual(val["SetParameters"], 1, TextCompare: false))
					{
						modTicketa.CurrentUser.SetParameters = true;
					}
					else
					{
						modTicketa.CurrentUser.SetParameters = false;
					}
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val["ViewLogReports"])))
				{
					if (Operators.ConditionalCompareObjectEqual(val["ViewLogReports"], 1, TextCompare: false))
					{
						modTicketa.CurrentUser.ViewLogReports = true;
					}
					else
					{
						modTicketa.CurrentUser.ViewLogReports = false;
					}
				}
				modTicketa.CurrentUser.LogInDate = Strings.Format(DateTime.Now, "yyyy-MM-dd h:mm:tt");
				modTicketa.CurrentUser.LogOutDate = "";
				modTicketa.CurrentUser.ActionDate = Strings.Format(DateTime.Now, "yyyy-MM-dd h:mm:tt");
				modTicketa.CurrentUser.LogDate = Strings.Format(DateTime.Now, "yyyy-MM-dd");
				modTicketa.CurrentUser.LogId = clsUserDefinedFunctions2.GetUniqueId();
				modTicketa.CurrentUser.Operation = "LOGIN";
				modTicketa.CurrentUser.Master = false;
				val.Close();
				clsUserDefinedFunctions2.LogDetails("Logged In Successfully.", "LOGIN");
				return true;
			}
			MessageBox.Show("Wrong Password Entered.", "Invalid Password!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return false;
		}
		MessageBox.Show("Email \"" + Email.ToUpper() + "\" does not exist in the database.", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		clsUserDefinedFunctions2.LogDetails("Login Attempt Was Failed.", "LOGIN");
		return false;
	}

	private bool ValidateInfo()
	{
		txtEmail.Text = txtEmail.Text.Trim();
		if (Operators.CompareString(txtEmail.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Email field must not be blank.", "Ticketa Help!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			txtEmail.Focus();
			return false;
		}
		if (!fn.ValidateEmail(txtEmail.Text))
		{
			MessageBox.Show("Email entered is not a valid email address. Please check your entry.", "Ticketa Help!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			txtEmail.Focus();
			return false;
		}
		txtPwd.Text = txtPwd.Text;
		if (Operators.CompareString(txtPwd.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Password field must not be blank.", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			txtPwd.Focus();
			return false;
		}
		return true;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Login CLOSE Button Click Error:\r\n" + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}
}
