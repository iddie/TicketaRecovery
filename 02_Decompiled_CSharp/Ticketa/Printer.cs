using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Ticketa;

public class Printer
{
	private static Queue<string> Lines;

	private static Font _myfont;

	private static PrintDocument prn;

	private static PrintDatalist PrintDatalist;

	private static PrintingFormat c;

	private static long row;

	static Printer()
	{
		Lines = new Queue<string>();
		PrintDatalist = new PrintDatalist();
		c = new PrintingFormat();
		row = 0L;
		PrintDatalist = new PrintDatalist();
		_myfont = new Font("Courier New", 8f, FontStyle.Regular, GraphicsUnit.Point);
		prn = new PrintDocument();
		row = 0L;
		prn.PrintPage += Document_PrintPage;
	}

	public static void NewPrint()
	{
		PrintDatalist = new PrintDatalist();
		_myfont = new Font("Courier New", 8f, FontStyle.Regular, GraphicsUnit.Point);
		prn = new PrintDocument();
		row = 0L;
		PageSettings pageSettings = new PageSettings();
		pageSettings.PaperSize = (from PaperSize s in prn.PrinterSettings.PaperSizes
			select (s)).FirstOrDefault();
		pageSettings.Margins.Left = 0;
		pageSettings.Margins.Right = 0;
		pageSettings.Margins.Top = 0;
		pageSettings.Margins.Bottom = 0;
		pageSettings.PrinterSettings.PrinterName = "XP-80C";
		_ = null;
		prn.DefaultPageSettings = pageSettings;
		prn.PrintPage += Document_PrintPage;
	}

	public static void SetFont(string FontFamily, float emSize, FontStyle style)
	{
		_myfont = new Font(FontFamily, emSize, style, GraphicsUnit.Point);
	}

	public static void Print(string text)
	{
		PrintDatalist = (PrintDatalist)PrintDatalist.AddItemToDataList(ref PrintDatalist, PrintDatalist.Count, text, _myfont);
	}

	public static void Print(string text, int[] arrWidth)
	{
		PrintDatalist = (PrintDatalist)PrintDatalist.AddItemToDataList(ref PrintDatalist, PrintDatalist.Count, text, _myfont, arrWidth);
	}

	public static void Print(string text, int[] arrWidth, StringFormat[] arrFormat)
	{
		PrintDatalist = (PrintDatalist)PrintDatalist.AddItemToDataList(ref PrintDatalist, PrintDatalist.Count, text, _myfont, arrWidth, arrFormat);
	}

	public static void Print(string text, int[] arrWidth, int iLeft)
	{
		PrintDatalist = (PrintDatalist)PrintDatalist.AddItemToDataList(ref PrintDatalist, PrintDatalist.Count, text, _myfont, arrWidth, null, iLeft);
	}

	public static void Print(Image img)
	{
		PrintDatalist = (PrintDatalist)PrintDatalist.AddItemToDataList(ref PrintDatalist, PrintDatalist.Count, img);
	}

	public static void Print(Image img, int Width, int Height)
	{
		PrintDatalist = (PrintDatalist)PrintDatalist.AddItemToDataList(ref PrintDatalist, PrintDatalist.Count, img, Width, Height);
	}

	public static void DoPrint()
	{
		prn.Print();
	}

	private static void Document_PrintPage(object sender, PrintPageEventArgs e)
	{
		checked
		{
			int num = (int)Math.Round(e.PageSettings.HardMarginY);
			int num2 = 0;
			PrintData printData = null;
			StringFormat format = c.MidLeft;
			while (row < PrintDatalist.Count)
			{
				printData = PrintDatalist[(int)row];
				if (printData.img != null)
				{
					if (printData.Width == 0)
					{
						e.Graphics.DrawImage(printData.img, printData.iLeft, num);
						num += printData.img.Height;
					}
					else
					{
						e.Graphics.DrawImage(printData.img, 80, num, printData.Width, printData.Height);
						num += printData.Height;
					}
				}
				else if (printData.ColumnWidth == null)
				{
					format = c.MidLeft;
					if (printData.CAlign != null)
					{
						format = printData.CAlign[0];
					}
					num = ((printData.iLeft <= 0) ? (c.PrintCellText(printData.StringValue, num2, num, e.PageBounds.Width, e, printData.Fnt, format) - 8) : (c.PrintCellText(printData.StringValue, printData.iLeft, num, e.PageBounds.Width, e, printData.Fnt, format) - 8));
				}
				else
				{
					string[] array = printData.StringValue.Split(';');
					int num3 = 0;
					int num4 = num2;
					if (printData.iLeft > 0)
					{
						num4 = printData.iLeft;
					}
					int y = num;
					int num5 = 0;
					string[] array2 = array;
					foreach (string strValue in array2)
					{
						if (num3 > printData.ColumnWidth.Count() - 1)
						{
							num3 = 0;
						}
						int num6 = printData.ColumnWidth[num3];
						if (printData.CAlign != null)
						{
							if (num5 > printData.CAlign.Count() - 1)
							{
								num5 = 0;
							}
							if (num5 < printData.CAlign.Length)
							{
								format = printData.CAlign[num5];
							}
						}
						int num7 = c.PrintCellText(strValue, num4, y, num6, e, printData.Fnt, format) - 8;
						if (num7 > num)
						{
							num = num7;
						}
						num3++;
						num5++;
						num4 += num6;
					}
				}
				row++;
				if ((double)num >= 0.99 * (double)e.PageBounds.Height)
				{
					e.HasMorePages = true;
					break;
				}
			}
		}
	}
}
