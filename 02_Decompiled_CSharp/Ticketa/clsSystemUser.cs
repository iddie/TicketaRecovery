namespace Ticketa;

public class clsSystemUser
{
	private string uRole;

	private string uFullname;

	private string uEmail;

	private string uPWD;

	private string uPhone;

	private bool uAccountstatus;

	private bool uDeleteItem;

	private bool uEditItem;

	private bool uAddItem;

	private bool uCreateAccount;

	private bool uViewReports;

	private bool uClearLogFiles;

	private bool uViewLogReports;

	private bool uCaptureBiometric;

	private bool uSetParameters;

	private bool uCaptureStaff;

	private string uLogInDate;

	private string uLogDate;

	private string uLogOutDate;

	private string uActionDate;

	private bool uMaster;

	private string uActivity;

	private string uOperation;

	private string uLogId;

	public bool Master
	{
		get
		{
			return uMaster;
		}
		set
		{
			uMaster = value;
		}
	}

	public string Fullname
	{
		get
		{
			return uFullname;
		}
		set
		{
			uFullname = value;
		}
	}

	public string Role
	{
		get
		{
			return uRole;
		}
		set
		{
			uRole = value;
		}
	}

	public string Email
	{
		get
		{
			return uEmail;
		}
		set
		{
			uEmail = value;
		}
	}

	public string PWD
	{
		get
		{
			return uPWD;
		}
		set
		{
			uPWD = value;
		}
	}

	public string Phone
	{
		get
		{
			return uPhone;
		}
		set
		{
			uPhone = value;
		}
	}

	public bool Accountstatus
	{
		get
		{
			return uAccountstatus;
		}
		set
		{
			uAccountstatus = value;
		}
	}

	public bool DeleteItem
	{
		get
		{
			return uDeleteItem;
		}
		set
		{
			uDeleteItem = value;
		}
	}

	public bool EditItem
	{
		get
		{
			return uEditItem;
		}
		set
		{
			uEditItem = value;
		}
	}

	public bool AddItem
	{
		get
		{
			return uAddItem;
		}
		set
		{
			uAddItem = value;
		}
	}

	public bool CreateAccount
	{
		get
		{
			return uCreateAccount;
		}
		set
		{
			uCreateAccount = value;
		}
	}

	public bool ViewReports
	{
		get
		{
			return uViewReports;
		}
		set
		{
			uViewReports = value;
		}
	}

	public bool ClearLogFiles
	{
		get
		{
			return uClearLogFiles;
		}
		set
		{
			uClearLogFiles = value;
		}
	}

	public bool ViewLogReports
	{
		get
		{
			return uViewLogReports;
		}
		set
		{
			uViewLogReports = value;
		}
	}

	public bool SetParameters
	{
		get
		{
			return uSetParameters;
		}
		set
		{
			uSetParameters = value;
		}
	}

	public bool CaptureStaff
	{
		get
		{
			return uCaptureStaff;
		}
		set
		{
			uCaptureStaff = value;
		}
	}

	public bool CaptureBiometric
	{
		get
		{
			return uCaptureBiometric;
		}
		set
		{
			uCaptureBiometric = value;
		}
	}

	public string LogInDate
	{
		get
		{
			return uLogInDate;
		}
		set
		{
			uLogInDate = value;
		}
	}

	public string LogOutDate
	{
		get
		{
			return uLogOutDate;
		}
		set
		{
			uLogOutDate = value;
		}
	}

	public string ActionDate
	{
		get
		{
			return uActionDate;
		}
		set
		{
			uActionDate = value;
		}
	}

	public string LogDate
	{
		get
		{
			return uLogDate;
		}
		set
		{
			uLogDate = value;
		}
	}

	public string Activity
	{
		get
		{
			return uActivity;
		}
		set
		{
			uActivity = value;
		}
	}

	public string Operation
	{
		get
		{
			return uOperation;
		}
		set
		{
			uOperation = value;
		}
	}

	public string LogId
	{
		get
		{
			return uLogId;
		}
		set
		{
			uLogId = value;
		}
	}
}
