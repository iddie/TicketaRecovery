using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Ticketa.My;

namespace Ticketa;

[DesignerGenerated]
public class frmSearch : Form
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSelect")]
	private Button _btnSelect;

	[CompilerGenerated]
	[AccessedThroughProperty("grd")]
	private DataGridView _grd;

	private clsUserDefinedFunctions fn;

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
			EventHandler value2 = btnSearch_Click;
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

	[field: AccessedThroughProperty("lblIP")]
	internal virtual Label lblIP
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtInfo")]
	internal virtual TextBox txtInfo
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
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

	internal virtual Button btnSelect
	{
		[CompilerGenerated]
		get
		{
			return _btnSelect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSelect_Click;
			Button button = _btnSelect;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSelect = value;
			button = _btnSelect;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("tab")]
	internal virtual TableLayoutPanel tab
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

	internal virtual DataGridView grd
	{
		[CompilerGenerated]
		get
		{
			return _grd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = grd_DoubleClick;
			DataGridView dataGridView = _grd;
			if (dataGridView != null)
			{
				dataGridView.DoubleClick -= value2;
			}
			_grd = value;
			dataGridView = _grd;
			if (dataGridView != null)
			{
				dataGridView.DoubleClick += value2;
			}
		}
	}

	public frmSearch()
	{
		base.Load += frmSearch_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ticketa.frmSearch));
		this.btnSearch = new System.Windows.Forms.Button();
		this.lblIP = new System.Windows.Forms.Label();
		this.txtInfo = new System.Windows.Forms.TextBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnSelect = new System.Windows.Forms.Button();
		this.tab = new System.Windows.Forms.TableLayoutPanel();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.grd = new System.Windows.Forms.DataGridView();
		this.tab.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grd).BeginInit();
		base.SuspendLayout();
		this.btnSearch.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSearch.Location = new System.Drawing.Point(646, 10);
		this.btnSearch.Margin = new System.Windows.Forms.Padding(4);
		this.btnSearch.Name = "btnSearch";
		this.btnSearch.Size = new System.Drawing.Size(125, 39);
		this.btnSearch.TabIndex = 2;
		this.btnSearch.Text = "&Search";
		this.ToolTip1.SetToolTip(this.btnSearch, "Click To Search For Staff Records That Match The Entered Information");
		this.lblIP.AutoSize = true;
		this.lblIP.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblIP.Location = new System.Drawing.Point(11, 17);
		this.lblIP.Name = "lblIP";
		this.lblIP.Size = new System.Drawing.Size(191, 24);
		this.lblIP.TabIndex = 0;
		this.lblIP.Text = "&Enter Staff Information";
		this.lblIP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtInfo.Location = new System.Drawing.Point(237, 14);
		this.txtInfo.Name = "txtInfo";
		this.txtInfo.Size = new System.Drawing.Size(360, 30);
		this.txtInfo.TabIndex = 1;
		this.ToolTip1.SetToolTip(this.txtInfo, "Enter Staff Information");
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCancel.Location = new System.Drawing.Point(174, 4);
		this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(143, 61);
		this.btnCancel.TabIndex = 6;
		this.btnCancel.Text = "&Cancel";
		this.ToolTip1.SetToolTip(this.btnCancel, "Click To Cancel Search");
		this.btnSelect.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnSelect.BackColor = System.Drawing.Color.DarkSlateGray;
		this.btnSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSelect.ForeColor = System.Drawing.Color.White;
		this.btnSelect.Location = new System.Drawing.Point(4, 4);
		this.btnSelect.Margin = new System.Windows.Forms.Padding(4);
		this.btnSelect.Name = "btnSelect";
		this.btnSelect.Size = new System.Drawing.Size(142, 61);
		this.btnSelect.TabIndex = 5;
		this.btnSelect.Text = "Se&lect";
		this.ToolTip1.SetToolTip(this.btnSelect, "Click To Select The Highlighted Staff Record");
		this.btnSelect.UseVisualStyleBackColor = false;
		this.tab.ColumnCount = 3;
		this.tab.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tab.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.tab.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tab.Controls.Add(this.btnSelect, 0, 0);
		this.tab.Controls.Add(this.btnCancel, 2, 0);
		this.tab.Location = new System.Drawing.Point(457, 612);
		this.tab.Name = "tab";
		this.tab.RowCount = 1;
		this.tab.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tab.Size = new System.Drawing.Size(321, 69);
		this.tab.TabIndex = 4;
		this.grd.AllowUserToAddRows = false;
		this.grd.AllowUserToDeleteRows = false;
		this.grd.AllowUserToOrderColumns = true;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(210, 233, 253);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.grd.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.DimGray;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.grd.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.grd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.grd.Location = new System.Drawing.Point(10, 66);
		this.grd.MultiSelect = false;
		this.grd.Name = "grd";
		this.grd.ReadOnly = true;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.DimGray;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.grd.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grd.RowsDefaultCellStyle = dataGridViewCellStyle4;
		this.grd.RowTemplate.Height = 35;
		this.grd.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.grd.Size = new System.Drawing.Size(1327, 540);
		this.grd.TabIndex = 3;
		this.ToolTip1.SetToolTip(this.grd, "Search Result");
		base.AcceptButton = this.btnSearch;
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(1343, 692);
		base.Controls.Add(this.grd);
		base.Controls.Add(this.tab);
		base.Controls.Add(this.btnSearch);
		base.Controls.Add(this.txtInfo);
		base.Controls.Add(this.lblIP);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.Margin = new System.Windows.Forms.Padding(4);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmSearch";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Search For Staff";
		this.tab.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grd).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				_ = string.Empty;
				string text = txtInfo.Text.Trim();
				if (string.IsNullOrEmpty(text))
				{
					MessageBox.Show("Please enter the staff informstion to search for.", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					txtInfo.Focus();
					return;
				}
				string sQL = "";
				string text2 = "";
				if (Operators.CompareString(modTicketa.EmployeeStatusStored.Trim().ToUpper(), "PERMANENT", TextCompare: false) == 0)
				{
					sQL = "SELECT * FROM staff WHERE (TRIM(employment_status)='Permanent') AND ((TRIM(staffid) LIKE '%" + text + "%') OR (TRIM(staffname) LIKE '%" + text + "%') OR (TRIM(dept) LIKE '%" + text + "%') OR (TRIM(cadre) LIKE '%" + text + "%'))";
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
						sQL = "SELECT * FROM staff WHERE (TRIM(dept) IN (" + text2 + ")) AND ((TRIM(staffid) LIKE '%" + text + "%') OR (TRIM(staffname) LIKE '%" + text + "%') OR (TRIM(dept) LIKE '%" + text + "%') OR (TRIM(cadre) LIKE '%" + text + "%'))";
					}
				}
				else if (Operators.CompareString(modTicketa.EmployeeStatusStored.Trim().ToUpper(), "ALL", TextCompare: false) == 0)
				{
					sQL = "SELECT * FROM staff WHERE ((TRIM(staffid) LIKE '%" + text + "%') OR (TRIM(staffname) LIKE '%" + text + "%') OR (TRIM(dept) LIKE '%" + text + "%') OR (TRIM(cadre) LIKE '%" + text + "%'))";
				}
				grd.DataSource = null;
				Cursor.Current = Cursors.WaitCursor;
				new BindingSource();
				DataSet data = fn.GetData(sQL);
				if (!Information.IsNothing(data))
				{
					if (data.Tables[0].Rows.Count > 0)
					{
						DataTable dataTable = new DataTable();
						dataTable.Columns.Add("SN", typeof(int));
						dataTable.Columns.Add("STAFF ID", typeof(string));
						dataTable.Columns.Add("STAFF NAME", typeof(string));
						dataTable.Columns.Add("STAFF DEPARTMENT", typeof(string));
						dataTable.Columns.Add("STAFF CADRE", typeof(string));
						dataTable.Columns.Add("EMPLOYEE STATUS", typeof(string));
						int num = data.Tables[0].Rows.Count - 1;
						for (int j = 0; j <= num; j++)
						{
							DataRow dataRow = dataTable.NewRow();
							dataRow["SN"] = j + 1;
							DataRow dataRow2 = data.Tables[0].Rows[j];
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["staffid"])))
							{
								dataRow["STAFF ID"] = RuntimeHelpers.GetObjectValue(dataRow2["staffid"]);
							}
							else
							{
								dataRow["STAFF ID"] = "";
							}
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["staffname"])))
							{
								dataRow["STAFF NAME"] = RuntimeHelpers.GetObjectValue(dataRow2["staffname"]);
							}
							else
							{
								dataRow["STAFF NAME"] = "";
							}
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["dept"])))
							{
								dataRow["STAFF DEPARTMENT"] = RuntimeHelpers.GetObjectValue(dataRow2["dept"]);
							}
							else
							{
								dataRow["STAFF DEPARTMENT"] = "";
							}
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["cadre"])))
							{
								dataRow["STAFF CADRE"] = RuntimeHelpers.GetObjectValue(dataRow2["cadre"]);
							}
							else
							{
								dataRow["STAFF CADRE"] = "";
							}
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["employment_status"])))
							{
								dataRow["EMPLOYEE STATUS"] = RuntimeHelpers.GetObjectValue(dataRow2["employment_status"]);
							}
							else
							{
								dataRow["EMPLOYEE STATUS"] = "";
							}
							dataTable.Rows.Add(dataRow);
							dataRow2 = null;
						}
						if (dataTable.Rows.Count > 0)
						{
							grd.DataSource = dataTable;
							grd.ClearSelection();
						}
						if (grd.Columns.Count > 0)
						{
							grd.Columns[0].Width = 65;
							grd.Columns[1].Width = 110;
							grd.Columns[2].Width = 214;
							grd.Columns[3].Width = 205;
							grd.Columns[4].Width = 200;
							grd.Columns[5].Width = 140;
							grd.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
							grd.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
							grd.DefaultCellStyle.Font = grd.AlternatingRowsDefaultCellStyle.Font;
							grd.RowTemplate.Height = 35;
							grd.RowTemplate.DefaultCellStyle.Padding = new Padding(2);
						}
					}
					else
					{
						fn.Alert("No Matching Record Found.");
					}
				}
				else
				{
					fn.Alert("No Matching Record Found.");
				}
				Cursor.Current = Cursors.Default;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception exx = ex;
				Cursor.Current = Cursors.Default;
				fn.AlertError("Search Button Click Error:", exx);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		try
		{
			grd.DataSource = null;
			txtInfo.Text = string.Empty;
			txtInfo.Focus();
			MyProject.Forms.frmEnroll.SearchName = string.Empty;
			MyProject.Forms.frmEnroll.SearchId = string.Empty;
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception exx = ex;
			fn.AlertError("Cancel Button Click Error:", exx);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSearch_Load(object sender, EventArgs e)
	{
		try
		{
			tab.Left = checked((int)Math.Round((double)(base.Width - tab.Width) / 2.0));
			if (string.IsNullOrEmpty(modTicketa.ComputerIPAddress))
			{
				modTicketa.ComputerIPAddress = fn.GetIPAddress().Trim();
			}
			if (string.IsNullOrEmpty(modTicketa.ComputerName))
			{
				modTicketa.ComputerName = fn.GetComputerName().Trim();
			}
			txtInfo.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception exx = ex;
			fn.AlertError("Form Load Error:", exx);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSelect_Click(object sender, EventArgs e)
	{
		try
		{
			MyProject.Forms.frmEnroll.SearchId = string.Empty;
			MyProject.Forms.frmEnroll.SearchName = string.Empty;
			if (grd.SelectedRows.Count > 0)
			{
				foreach (DataGridViewRow selectedRow in grd.SelectedRows)
				{
					MyProject.Forms.frmEnroll.SearchId = selectedRow.Cells["STAFF ID"].Value.ToString();
					MyProject.Forms.frmEnroll.SearchName = selectedRow.Cells["STAFF NAME"].Value.ToString();
				}
				grd.DataSource = null;
				txtInfo.Text = string.Empty;
				txtInfo.Focus();
				Close();
			}
			else
			{
				MessageBox.Show("You must select a staff record or you click on CANCEL button to cancel the search.", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				txtInfo.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception exx = ex;
			fn.AlertError("Select Button Click Error:", exx);
			ProjectData.ClearProjectError();
		}
	}

	private void grd_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			MyProject.Forms.frmEnroll.SearchId = string.Empty;
			MyProject.Forms.frmEnroll.SearchName = string.Empty;
			if (grd.SelectedRows.Count > 0)
			{
				foreach (DataGridViewRow selectedRow in grd.SelectedRows)
				{
					MyProject.Forms.frmEnroll.SearchId = selectedRow.Cells["STAFF ID"].Value.ToString();
					MyProject.Forms.frmEnroll.SearchName = selectedRow.Cells["STAFF NAME"].Value.ToString();
				}
				grd.DataSource = null;
				txtInfo.Text = string.Empty;
				txtInfo.Focus();
				Close();
			}
			else
			{
				MessageBox.Show("You must select a staff record or you click on CANCEL button to cancel the search.", "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				txtInfo.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception exx = ex;
			fn.AlertError("Grid Double Click Click Error:", exx);
			ProjectData.ClearProjectError();
		}
	}
}
