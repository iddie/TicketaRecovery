using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Ticketa;

[DesignerGenerated]
public class ctl_IPAddress : UserControl
{
	private IContainer components;

	private clsUserDefinedFunctions fn;

	private int nBytes;

	private TextBox[] vTextbox;

	private Label[] vLabel;

	[Category("Appearance")]
	[Description("Is IPv6 version. (IPv4 version if false")]
	[DefaultValue(typeof(bool), "False")]
	public bool IsIPv6
	{
		get
		{
			return nBytes == 6;
		}
		set
		{
			int num = Conversions.ToInteger(Interaction.IIf(value, 6, 4));
			if (num != nBytes)
			{
				nBytes = num;
				AddControls();
			}
		}
	}

	public string[] IP
	{
		get
		{
			checked
			{
				string[] array = new string[vTextbox.Length - 1 + 1];
				try
				{
					int num = array.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						array[i] = vTextbox[i].Text;
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				return array;
			}
		}
	}

	public ctl_IPAddress()
	{
		base.Load += IP_Textbox_Load;
		fn = new clsUserDefinedFunctions();
		nBytes = 4;
		vTextbox = new TextBox[0];
		vLabel = new Label[0];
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
		base.SuspendLayout();
		base.AutoScaleDimensions = new System.Drawing.SizeF(10f, 22f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.BackColor = System.Drawing.SystemColors.HighlightText;
		base.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
		base.Name = "ctl_IPAddress";
		base.Size = new System.Drawing.Size(240, 40);
		base.ResumeLayout(false);
	}

	private void IP_Textbox_Load(object sender, EventArgs e)
	{
		base.Height = 20;
		AddControls();
	}

	public void AddControls()
	{
		checked
		{
			try
			{
				base.Controls.Clear();
				vTextbox = new TextBox[nBytes - 1 + 1];
				vLabel = new Label[nBytes - 2 + 1];
				BackColor = Color.White;
				int num = 4;
				int num2 = nBytes - 1;
				for (int i = 0; i <= num2; i++)
				{
					vTextbox[i] = new TextBox();
					TextBox obj = vTextbox[i];
					obj.Width = 30;
					obj.TextAlign = HorizontalAlignment.Center;
					obj.BorderStyle = BorderStyle.None;
					obj.BackColor = Color.White;
					obj.MaxLength = 3;
					obj.Location = new Point(num, (int)Math.Round(3.0 + (double)(base.Height - vTextbox[i].Height) / 2.0));
					obj.Validating += Validating;
					num += 30;
					_ = null;
					base.Controls.Add(vTextbox[i]);
					if (i < nBytes - 1)
					{
						vLabel[i] = new Label();
						Label obj2 = vLabel[i];
						obj2.AutoSize = true;
						obj2.Text = ".";
						obj2.BorderStyle = BorderStyle.None;
						obj2.BackColor = Color.White;
						obj2.Location = new Point(num, 5);
						num += 10;
						_ = null;
						base.Controls.Add(vLabel[i]);
					}
				}
				base.Width = num + 6;
				base.Height = 27;
				Refresh();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private new void Validating(object sender, CancelEventArgs e)
	{
		try
		{
			TextBox textBox = (TextBox)sender;
			textBox.Text = textBox.Text.Trim();
			if (textBox.Text.Length == 0)
			{
				textBox.Text = "";
			}
			if ((!int.TryParse(textBox.Text, out var result) || 0 > result || result > 255) && !modTicketa.ForceClose)
			{
				textBox.Text = "";
				e.Cancel = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
