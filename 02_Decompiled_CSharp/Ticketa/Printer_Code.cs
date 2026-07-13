using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;

namespace Ticketa;

public class Printer_Code
{
	private static Queue<string> Lines;

	private static Font _myfont;

	private static PrintDocument prn;

	static Printer_Code()
	{
		Lines = new Queue<string>();
		_myfont = new Font("Courier New", 8f, FontStyle.Regular, GraphicsUnit.Point);
		prn = new PrintDocument();
		prn.PrintPage += PrintPageHandler;
	}

	public static void Print(string text)
	{
		string[] array = text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None);
		foreach (string item in array)
		{
			Lines.Enqueue(item);
		}
		prn.Print();
	}

	private static void PrintPageHandler(object sender, PrintPageEventArgs e)
	{
		StringFormat stringFormat = new StringFormat();
		float num = e.PageSettings.HardMarginY;
		while (Lines.Count > 0)
		{
			string text = Lines.Dequeue();
			SizeF sizeF = e.Graphics.MeasureString(text, _myfont, e.PageSettings.Bounds.Size, stringFormat);
			RectangleF layoutRectangle = new RectangleF(e.PageSettings.HardMarginX, num, (float)e.PageBounds.Width - e.PageSettings.HardMarginX * 2f, (float)e.PageBounds.Height - e.PageSettings.HardMarginY * 2f);
			e.Graphics.DrawString(text, _myfont, Brushes.Black, layoutRectangle);
			num += sizeF.Height;
			if (num > (float)e.PageSettings.Bounds.Height - e.PageSettings.HardMarginY * 2f)
			{
				e.HasMorePages = true;
				break;
			}
		}
	}
}
