using System;
using System.Drawing;
using System.Drawing.Printing;
using Microsoft.VisualBasic;

namespace Ticketa;

public class PrintingFormat
{
	private StringFormat mTopLeft;

	private StringFormat mTopCenter;

	private StringFormat mTopRight;

	private StringFormat mMidLeft;

	private StringFormat mMidCenter;

	private StringFormat mMidRight;

	private StringFormat mBotLeft;

	private StringFormat mBotCenter;

	private StringFormat mBotRight;

	public Font FntTitle => new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point);

	public Font FntTableHeader => new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);

	public Font FntTableCell => new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);

	public StringFormat TopLeft
	{
		get
		{
			mTopLeft.LineAlignment = StringAlignment.Near;
			mTopLeft.Alignment = StringAlignment.Near;
			return mTopLeft;
		}
	}

	public StringFormat TopCenter
	{
		get
		{
			mTopCenter.LineAlignment = StringAlignment.Near;
			mTopCenter.Alignment = StringAlignment.Center;
			return mTopCenter;
		}
	}

	public StringFormat TopRight
	{
		get
		{
			mTopRight.LineAlignment = StringAlignment.Near;
			mTopRight.Alignment = StringAlignment.Far;
			return mTopRight;
		}
	}

	public StringFormat MidLeft
	{
		get
		{
			mMidLeft.LineAlignment = StringAlignment.Center;
			mMidLeft.Alignment = StringAlignment.Near;
			return mMidLeft;
		}
	}

	public StringFormat MidCenter
	{
		get
		{
			mMidCenter.LineAlignment = StringAlignment.Center;
			mMidCenter.Alignment = StringAlignment.Center;
			return mMidCenter;
		}
	}

	public StringFormat MidRight
	{
		get
		{
			mMidRight.LineAlignment = StringAlignment.Center;
			mMidRight.Alignment = StringAlignment.Far;
			return mMidRight;
		}
	}

	public StringFormat BotLeft
	{
		get
		{
			mBotLeft.LineAlignment = StringAlignment.Far;
			mBotLeft.Alignment = StringAlignment.Near;
			return mBotLeft;
		}
	}

	public StringFormat BotCenter
	{
		get
		{
			mBotCenter.LineAlignment = StringAlignment.Far;
			mBotCenter.Alignment = StringAlignment.Center;
			return mBotCenter;
		}
	}

	public StringFormat BotRight
	{
		get
		{
			mBotRight.LineAlignment = StringAlignment.Far;
			mBotRight.Alignment = StringAlignment.Far;
			return mBotRight;
		}
	}

	public PrintingFormat()
	{
		mTopLeft = new StringFormat();
		mTopCenter = new StringFormat();
		mTopRight = new StringFormat();
		mMidLeft = new StringFormat();
		mMidCenter = new StringFormat();
		mMidRight = new StringFormat();
		mBotLeft = new StringFormat();
		mBotCenter = new StringFormat();
		mBotRight = new StringFormat();
	}

	public int PrintCellText(string strValue, int x, int y, int w, PrintPageEventArgs e, Font Font, StringFormat Format, bool Border = false, Brush Fill = null, int h = 0)
	{
		RectangleF rectangleF = new RectangleF
		{
			Location = new Point(x, y)
		};
		checked
		{
			if (h > 0)
			{
				rectangleF.Size = new Size(w, h);
			}
			else
			{
				rectangleF.Size = new Size(w, 10 + (int)Math.Round(e.Graphics.MeasureString(strValue, Font, w - 10, StringFormat.GenericTypographic).Height));
			}
			if (!Information.IsNothing(Fill))
			{
				e.Graphics.FillRectangle(Fill, Rectangle.Round(rectangleF));
			}
			e.Graphics.DrawString(strValue, Font, Brushes.Black, rectangleF, Format);
			if (Border)
			{
				e.Graphics.DrawRectangle(Pens.Black, Rectangle.Round(rectangleF));
			}
			else
			{
				e.Graphics.DrawRectangle(Pens.Transparent, Rectangle.Round(rectangleF));
			}
			return (int)Math.Round((float)y + rectangleF.Size.Height);
		}
	}
}
