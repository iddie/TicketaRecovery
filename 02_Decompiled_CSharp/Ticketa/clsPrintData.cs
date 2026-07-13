using System.Drawing;

namespace Ticketa;

public class clsPrintData
{
	private string mStaffID;

	private string mStaffName;

	private string mDept;

	private string mTicketNo;

	private string mTicketDate;

	private string mTicketValue;

	private Image mQRCode;

	public string Dept
	{
		get
		{
			return mDept;
		}
		set
		{
			mDept = value;
		}
	}

	public string TicketNo
	{
		get
		{
			return mTicketNo;
		}
		set
		{
			mTicketNo = value;
		}
	}

	public Image QRCode
	{
		get
		{
			return mQRCode;
		}
		set
		{
			mQRCode = value;
		}
	}

	public string TicketValue
	{
		get
		{
			return mTicketValue;
		}
		set
		{
			mTicketValue = value;
		}
	}

	public string TicketDate
	{
		get
		{
			return mTicketDate;
		}
		set
		{
			mTicketDate = value;
		}
	}

	public string StaffID
	{
		get
		{
			return mStaffID;
		}
		set
		{
			mStaffID = value;
		}
	}

	public string StaffName
	{
		get
		{
			return mStaffName;
		}
		set
		{
			mStaffName = value;
		}
	}
}
