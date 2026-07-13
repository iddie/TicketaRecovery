using System;
using System.Collections;
using System.Drawing;

namespace Ticketa;

public class PrintDatalist : CollectionBase
{
	public PrintData this[int Index]
	{
		get
		{
			if (Index > checked(base.InnerList.Count - 1) || Index < 0)
			{
				throw new IndexOutOfRangeException("Index out of Range");
			}
			return (PrintData)base.InnerList[Index];
		}
	}

	public PrintData Add(int Id, string StringValue, Font Fnt, int[] ColumnWidth = null, StringFormat[] CAlign = null, int iLeft = 0)
	{
		PrintData printData = new PrintData(Id, StringValue, Fnt, ColumnWidth, CAlign, iLeft);
		base.InnerList.Add(printData);
		return printData;
	}

	public PrintData Add(int Id, Image img)
	{
		PrintData printData = new PrintData(Id, img);
		base.InnerList.Add(printData);
		return printData;
	}

	public PrintData Add(int Id, Image img, int Width, int Height)
	{
		PrintData printData = new PrintData(Id, img, Width, Height);
		base.InnerList.Add(printData);
		return printData;
	}

	public int IndexOf(int Id)
	{
		int result = -1;
		checked
		{
			int num = base.InnerList.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if (((PrintData)base.InnerList[i]).Id == Id)
				{
					result = i;
					break;
				}
			}
			return result;
		}
	}

	public static object AddItemToDataList(ref PrintDatalist PrintDatalist, int Id, string StringValue, Font Fnt, int[] ColumnWidth = null, StringFormat[] CFormat = null, int iLeft = 0)
	{
		PrintDatalist.Add(Id, StringValue, Fnt, ColumnWidth, CFormat, iLeft);
		return PrintDatalist;
	}

	public static object AddItemToDataList(ref PrintDatalist PrintDatalist, int Id, Image Img)
	{
		PrintDatalist.Add(Id, Img);
		return PrintDatalist;
	}

	public static object AddItemToDataList(ref PrintDatalist PrintDatalist, int Id, Image Img, int Width, int Height)
	{
		PrintDatalist.Add(Id, Img, Width, Height);
		return PrintDatalist;
	}
}
