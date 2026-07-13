using System.Drawing;

namespace Ticketa;

public class PrintData
{
	private int mID;

	private string mStringValue;

	private Font mFnt;

	private int[] mColumnWidth;

	private StringFormat[] mCAlign;

	private int miLeft;

	private Image mImg;

	private int mWidth;

	private int mHeight;

	public int Id
	{
		get
		{
			return mID;
		}
		set
		{
			mID = value;
		}
	}

	public string StringValue
	{
		get
		{
			return mStringValue;
		}
		set
		{
			mStringValue = value;
		}
	}

	public Font Fnt
	{
		get
		{
			return mFnt;
		}
		set
		{
			mFnt = value;
		}
	}

	public int[] ColumnWidth
	{
		get
		{
			return mColumnWidth;
		}
		set
		{
			mColumnWidth = value;
		}
	}

	public StringFormat[] CAlign
	{
		get
		{
			return mCAlign;
		}
		set
		{
			mCAlign = value;
		}
	}

	public int iLeft
	{
		get
		{
			return miLeft;
		}
		set
		{
			miLeft = value;
		}
	}

	public Image img
	{
		get
		{
			return mImg;
		}
		set
		{
			mImg = value;
		}
	}

	public int Width
	{
		get
		{
			return mWidth;
		}
		set
		{
			mWidth = value;
		}
	}

	public int Height
	{
		get
		{
			return mHeight;
		}
		set
		{
			mHeight = value;
		}
	}

	public PrintData(int Id, string StringValue = "", Font Fnt = null, int[] ColumnWidth = null, StringFormat[] CAlign = null, int iLeft = 0)
	{
		mID = 0;
		mStringValue = null;
		mFnt = null;
		mColumnWidth = null;
		mCAlign = null;
		miLeft = 0;
		mImg = null;
		mWidth = 0;
		mHeight = 0;
		mID = Id;
		mStringValue = StringValue;
		mFnt = Fnt;
		mColumnWidth = ColumnWidth;
		mCAlign = CAlign;
		miLeft = iLeft;
	}

	public PrintData(int Id, Image img)
	{
		mID = 0;
		mStringValue = null;
		mFnt = null;
		mColumnWidth = null;
		mCAlign = null;
		miLeft = 0;
		mImg = null;
		mWidth = 0;
		mHeight = 0;
		mID = Id;
		mImg = img;
	}

	public PrintData(int Id, Image img, int Width, int Height)
	{
		mID = 0;
		mStringValue = null;
		mFnt = null;
		mColumnWidth = null;
		mCAlign = null;
		miLeft = 0;
		mImg = null;
		mWidth = 0;
		mHeight = 0;
		mID = Id;
		mImg = img;
		mWidth = Width;
		mHeight = Height;
	}
}
