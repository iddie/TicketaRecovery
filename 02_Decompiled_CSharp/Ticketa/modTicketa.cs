using System;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;
using Ticketa.AesEverywhere;

namespace Ticketa;

[StandardModule]
internal sealed class modTicketa
{
	private static clsUserDefinedFunctions fn = new clsUserDefinedFunctions();

	public static clsSystemUser CurrentUser = new clsSystemUser();

	public static AES256 aes = new AES256();

	public static string DBName = "";

	public static string DBUsername = "";

	public static string DBPwd = "";

	public static string ServerIP = "";

	public static string FolderPath;

	public static string TicketsPerDay;

	public static string DBName_Local = "ticketadb";

	public static string DBUsername_Local = "root";

	public static string DBPwd_Local = "18bYhubzEWs5832CcQw";

	public static string connStr_Local = "";

	public static int NumberOfCapture = 0;

	public static int AllowMultiplePrinting = 0;

	public static string ServerAddress = "";

	public static int NumberOfDesktops = 0;

	public static string ACCESS_STAMP = "WJ3zMYi1wvSLOLOiEaqAbvA3maSmmCuEC7eW5Oo9GxZPZWVGyMdvFM6lnGut9t0lOnCmguRUU3UNZMKifodVe0NY61RDYsrawrLoT6MOjnH7tfoTEIXtXnWVXVS9y3frgAnoK71NBuqGu6JoRODyrWrSZUNugHsFBEksqaYXe4r0km7d9fNXOqJ4x8EPZcoFnxVf2b6E7rQjMMsqSdAK04GGgQNYck9IXhU9OdmJc1FxFfWwWx8mK8NEJvV1g7Fn";

	public static string DesktopId = "";

	public static string ComputerName = "";

	public static string ComputerIPAddress = "";

	public static string EmployeeStatusStored = "";

	public static object DesktopDepts = "";

	public static bool ConnectedToLocalDB = false;

	public static bool ConnectedToRemoteDB = false;

	public static string PixPath = "";

	public static string connStr = "";

	public static string PaperSize = "";

	public static string PrinterName = "XP-80C";

	public static bool ForceClose = false;

	public static string DataFolder = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\Ticketa";

	public static void SetUserProperties(DataSet ds)
	{
		CurrentUser.Role = "Admin";
		CurrentUser.Fullname = "ADMIN USER";
		CurrentUser.Email = "master";
		CurrentUser.PWD = Encrypt("jewel");
		CurrentUser.DeleteItem = true;
		CurrentUser.EditItem = true;
		CurrentUser.AddItem = true;
		CurrentUser.CreateAccount = true;
		CurrentUser.ViewReports = true;
		CurrentUser.ClearLogFiles = true;
		CurrentUser.ViewLogReports = true;
		CurrentUser.CaptureBiometric = true;
		CurrentUser.CaptureStaff = true;
		CurrentUser.SetParameters = true;
		CurrentUser.Master = true;
	}

	public static string Encrypt(string StringInput)
	{
		return aes.Encrypt(StringInput, ACCESS_STAMP);
	}

	public static string Decrypt(string StringInput)
	{
		return aes.Decrypt(StringInput, ACCESS_STAMP);
	}
}
