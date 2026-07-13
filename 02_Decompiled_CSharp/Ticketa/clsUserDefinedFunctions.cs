using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Media;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;
using Ticketa.My;
using Ticketa.My.Resources;

namespace Ticketa;

public class clsUserDefinedFunctions
{
	public string GetDesktopDetails(string IP)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		modTicketa.DesktopId = "";
		modTicketa.EmployeeStatusStored = "";
		modTicketa.DesktopDepts = "";
		string text = "SELECT * FROM desktop_info";
		MySqlConnection val = new MySqlConnection(modTicketa.connStr_Local);
		try
		{
			val.Open();
			new MySqlCommand();
			MySqlDataReader val2 = new MySqlCommand(text, val).ExecuteReader();
			if (val2.HasRows)
			{
				while (val2.Read())
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["parameters"])) || string.IsNullOrEmpty(Conversions.ToString(val2["parameters"])))
					{
						continue;
					}
					string[] array = modTicketa.Decrypt(val2["parameters"].ToString().Trim()).Split('^');
					if (Operators.CompareString(array[0].Trim().ToUpper(), "DESKTOP", TextCompare: false) == 0)
					{
						string text2 = array[1];
						string text3 = array[2];
						string desktopId = array[3];
						string employeeStatusStored = array[4];
						string desktopDepts = array[5];
						if ((Operators.CompareString(modTicketa.ComputerName.Trim().ToUpper(), text2.Trim().ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(IP.Trim(), text3.Trim(), TextCompare: false) == 0))
						{
							modTicketa.DesktopId = desktopId;
							modTicketa.EmployeeStatusStored = employeeStatusStored;
							modTicketa.DesktopDepts = desktopDepts;
						}
						break;
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return modTicketa.DesktopId;
	}

	public void Beep()
	{
		SoundPlayer soundPlayer = new SoundPlayer(Resources.beep);
		soundPlayer.Play();
		soundPlayer.Dispose();
	}

	public bool TestDatabaseConnection(string Constr)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		MySqlConnection val = new MySqlConnection(Constr);
		bool result;
		try
		{
			val.Open();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
			goto IL_0028;
		}
		finally
		{
			val.Close();
		}
		result = true;
		goto IL_0028;
		IL_0028:
		return result;
	}

	public bool PingComputer(string IP)
	{
		if (MyProject.Computer.Network.Ping(IP))
		{
			return true;
		}
		return false;
	}

	public bool MessageTimeOut(string sMessage, string sTitle, int iSeconds)
	{
		NewLateBinding.LateCall(RuntimeHelpers.GetObjectValue(Interaction.CreateObject("WScript.Shell")), null, "Run", new object[1] { "mshta.exe vbscript:close(CreateObject(\"WScript.shell\").Popup(\"" + sMessage + "\", " + Conversions.ToString(iSeconds) + ", \"" + sTitle + "\"))" }, null, null, null, IgnoreReturn: true);
		return true;
	}

	public void SynchronizeDatabase()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Expected O, but got Unknown
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		List<int> list = new List<int>();
		string empty = string.Empty;
		string text2 = GetComputerName().Trim();
		string text3 = GetIPAddress().Trim();
		Strings.Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss");
		if (string.IsNullOrEmpty(modTicketa.ComputerIPAddress))
		{
			modTicketa.ComputerIPAddress = text3;
		}
		if (string.IsNullOrEmpty(modTicketa.ComputerName))
		{
			modTicketa.ComputerName = text2;
		}
		MySqlConnection val = new MySqlConnection(modTicketa.connStr);
		try
		{
			val.Open();
			string text4 = "";
			if (Operators.CompareString(modTicketa.EmployeeStatusStored.Trim().ToUpper(), "PERMANENT", TextCompare: false) == 0)
			{
				text = "SELECT * FROM staff WHERE (TRIM(employment_status)='Permanent')";
			}
			else if (Operators.CompareString(modTicketa.EmployeeStatusStored.Trim().ToUpper(), "NON-PERMANENT", TextCompare: false) == 0)
			{
				if (!string.IsNullOrEmpty(Conversions.ToString(modTicketa.DesktopDepts)))
				{
					string[] array = Strings.Split(Conversions.ToString(modTicketa.DesktopDepts), ",");
					if (array.Length > 0)
					{
						string[] array2 = array;
						foreach (string text5 in array2)
						{
							if (!string.IsNullOrEmpty(text5))
							{
								text4 = ((!string.IsNullOrEmpty(text4)) ? (text4 + ",'" + text5 + "'") : ("'" + text5 + "'"));
							}
						}
					}
					text = "SELECT * FROM staff WHERE (TRIM(dept) IN (" + text4 + "))";
				}
			}
			else if (Operators.CompareString(modTicketa.EmployeeStatusStored.Trim().ToUpper(), "ALL", TextCompare: false) == 0)
			{
				text = "SELECT * FROM staff";
			}
			MySqlDataReader val2 = new MySqlCommand(text, val).ExecuteReader();
			if (val2.HasRows)
			{
				string text6 = "";
				string text7 = "";
				string text8 = "";
				string text9 = "";
				string text10 = "";
				string text11 = "";
				string text12 = "";
				string text13 = "";
				string text14 = "";
				string text15 = "";
				string text16 = "";
				string text17 = "";
				string text18 = "";
				string text19 = "";
				string text20 = "";
				while (val2.Read())
				{
					text6 = "";
					text7 = "";
					text8 = "";
					text9 = "";
					text10 = "";
					text11 = "";
					text12 = "";
					text13 = "";
					text14 = "";
					text15 = "";
					text16 = "";
					text17 = "";
					text18 = "";
					text19 = "";
					text20 = "";
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["staffid"])))
					{
						text6 = val2["staffid"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["staffname"])))
					{
						text7 = val2["staffname"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["cadre"])))
					{
						text8 = val2["cadre"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["dept"])))
					{
						text9 = val2["dept"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["mgt_contribute"])))
					{
						text10 = val2["mgt_contribute"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["staff_contribute"])))
					{
						text11 = val2["staff_contribute"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["ticket_value"])))
					{
						text12 = val2["ticket_value"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["employment_status"])))
					{
						text13 = val2["employment_status"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["accountstatus"])))
					{
						text14 = val2["accountstatus"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["right_thumb"])))
					{
						text15 = val2["right_thumb"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["right_index"])))
					{
						text16 = val2["right_index"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["left_thumb"])))
					{
						text17 = val2["left_thumb"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["left_index"])))
					{
						text18 = val2["left_index"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["inserted_date"])))
					{
						text19 = val2["inserted_date"].ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["id"])))
					{
						text20 = val2["id"].ToString().Trim();
					}
					MySqlConnection val3 = new MySqlConnection(modTicketa.connStr_Local);
					try
					{
						val3.Open();
						empty = "SELECT * FROM staff WHERE TRIM(staffid) ='" + text6.Trim() + "'";
						MySqlDataReader val4 = new MySqlCommand(empty, val3).ExecuteReader();
						if (val4.HasRows)
						{
							val4.Close();
							empty = "UPDATE staff SET staffid='" + text6 + "',staffname='" + text7 + "',cadre='" + text8 + "',dept='" + text9 + "',mgt_contribute=" + text10 + ",staff_contribute=" + text11 + ",ticket_value=" + text12 + ",employment_status='" + text13 + "',accountstatus=" + text14 + ",right_thumb='" + text15 + "',right_index='" + text16 + "',left_thumb='" + text17 + "',left_index='" + text18 + "',inserted_date='" + text19 + "' WHERE TRIM(staffid) ='" + text6 + "'";
							new MySqlCommand(empty, val3)
							{
								CommandType = CommandType.Text
							}.ExecuteNonQuery();
						}
						else
						{
							val4.Close();
							empty = "INSERT INTO staff(staffid,staffname,cadre,dept,mgt_contribute,staff_contribute,ticket_value,employment_status,accountstatus,right_thumb,right_index,left_thumb,left_index,inserted_date)VALUES('" + text6 + "','" + text7 + "','" + text8 + "','" + text9 + "'," + text10 + "," + text11 + "," + text12 + ",'" + text13 + "'," + text14 + ",'" + text15 + "','" + text16 + "','" + text17 + "','" + text18 + "','" + text19 + "')";
							new MySqlCommand(empty, val3)
							{
								CommandType = CommandType.Text
							}.ExecuteNonQuery();
						}
						list.Add(Conversions.ToInteger(text20));
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				val2.Close();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		string empty2 = string.Empty;
		if (list.Count > 0)
		{
			empty2 = ((list.Count != 1) ? ("Pulled " + list.Count + " records from staff table in the backend to desktop with name " + text2.ToUpper() + " and ip address " + text3.Trim() + " successfully.") : ("Pulled 1 record from staff table in the backend to desktop with name " + text2.ToUpper() + " and ip address " + text3.Trim() + " successfully."));
			LogDetails(empty2, "PULLED STAFF RECORDS IN " + text2.ToUpper());
		}
	}

	public string CheckIfStaffHasTicket(string StaffId, string StaffName, string Cadre, string Dept, string EmploymentStatus)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		empty = "SELECT * FROM tickets WHERE (TRIM(staffid) = '" + StaffId + "') AND (DATE_FORMAT(ticketdate,'%Y-%m-%d') = '" + Strings.Format(DateTime.Now, "yyyy-MM-dd") + "')";
		MySqlConnection val = new MySqlConnection(modTicketa.connStr_Local);
		try
		{
			val.Open();
			new MySqlCommand();
			MySqlDataReader val2 = new MySqlCommand(empty, val).ExecuteReader();
			if (val2.HasRows)
			{
				val2.Read();
				string text = "";
				string text2 = "";
				string text3 = "\"";
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["ticketno"])))
				{
					text = val2["ticketno"].ToString().Trim();
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["ticketvalue"])))
				{
					text2 = val2["ticketvalue"].ToString().Trim();
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["ticketdate"])))
				{
					text3 = Strings.Format(RuntimeHelpers.GetObjectValue(val2["ticketdate"]), "yyyy-MM-dd HH:mm:ss");
				}
				val2.Close();
				string text4 = Strings.StrConv(Dept, VbStrConv.ProperCase);
				if (text4.Length == 2)
				{
					text4 = text4.ToUpper();
				}
				string text5 = Strings.StrConv(Cadre, VbStrConv.ProperCase);
				if (text5.Length == 2)
				{
					text5 = text5.ToUpper();
				}
				empty = "INSERT INTO extra_tickets(staffid,staffname,cadre,dept,ticketno,ticketvalue,ticketdate,attemptdate,employment_status)VALUES('" + StaffId + "','" + Strings.StrConv(StaffName, VbStrConv.ProperCase) + "','" + text5 + "','" + text4 + "','" + text + "','" + text2 + "','" + text3 + "','" + Strings.Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss") + "','" + EmploymentStatus + "')";
				new MySqlCommand(empty, val)
				{
					CommandType = CommandType.Text
				}.ExecuteNonQuery();
				return text;
			}
			return string.Empty;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public string GenerateTicketNumber()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		string empty2 = string.Empty;
		Strings.Format(DateAndTime.Now, "yyMMdd");
		string left = GetIPAddress().Trim();
		if (string.IsNullOrEmpty(modTicketa.DesktopId))
		{
			if (Operators.CompareString(left, "192.168.3.75", TextCompare: false) == 0)
			{
				modTicketa.DesktopId = "1";
			}
			if (Operators.CompareString(left, "192.168.3.74", TextCompare: false) == 0)
			{
				modTicketa.DesktopId = "2";
			}
			if (Operators.CompareString(left, "192.168.3.212", TextCompare: false) == 0)
			{
				modTicketa.DesktopId = "3";
			}
			if (Operators.CompareString(left, "192.168.3.47", TextCompare: false) == 0)
			{
				modTicketa.DesktopId = "4";
			}
			if (Operators.CompareString(left, "192.168.3.132", TextCompare: false) == 0)
			{
				modTicketa.DesktopId = "5";
			}
		}
		empty = "SELECT MAX(SUBSTRING(ticketno, -4, 4)) AS MaxId FROM tickets WHERE DATE_FORMAT(ticketdate,'%Y-%m-%d')= DATE_FORMAT(NOW(),'%Y-%m-%d')";
		MySqlConnection val = new MySqlConnection(modTicketa.connStr_Local);
		try
		{
			val.Open();
			new MySqlCommand();
			MySqlDataReader val2 = new MySqlCommand(empty, val).ExecuteReader();
			if (val2.HasRows)
			{
				val2.Read();
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["MaxId"])))
				{
					string text = checked(Conversions.ToInteger(val2["MaxId"]) + 1).ToString().PadLeft(4, '0');
					return modTicketa.DesktopId + "_" + text;
				}
				return modTicketa.DesktopId + "_0001";
			}
			return modTicketa.DesktopId + "_0001";
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public string GetUniqueId()
	{
		string text = (DateTime.Parse(DateTime.UtcNow.ToString()) - new DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds.ToString();
		string text2 = "";
		Random random = new Random();
		int num = 1;
		do
		{
			text2 += Conversions.ToString(Strings.ChrW(random.Next(65, 90)));
			num = checked(num + 1);
		}
		while (num <= 3);
		return text2 + text;
	}

	public bool ValidateEmail(string Email)
	{
		return Regex.IsMatch(Email, "^([0-9a-zA-Z]([-\\.\\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,9})$");
	}

	public bool GetParameters()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		string computerName = GetComputerName();
		string iPAddress = GetIPAddress();
		bool result = false;
		string text = "";
		text = "SELECT * FROM desktop_info";
		MySqlConnection val = new MySqlConnection(modTicketa.connStr_Local);
		try
		{
			val.Open();
			new MySqlCommand();
			MySqlDataReader val2 = new MySqlCommand(text, val).ExecuteReader();
			if (val2.HasRows)
			{
				while (val2.Read())
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(val2["parameters"])) || string.IsNullOrEmpty(Conversions.ToString(val2["parameters"])))
					{
						continue;
					}
					string[] array = modTicketa.Decrypt(val2["parameters"].ToString().Trim()).Split('^');
					if (Operators.CompareString(array[0].Trim().ToUpper(), "DBNAME", TextCompare: false) == 0)
					{
						modTicketa.DBName = array[1];
					}
					else if (Operators.CompareString(array[0].Trim().ToUpper(), "DBUNAME", TextCompare: false) == 0)
					{
						modTicketa.DBUsername = array[1];
					}
					else if (Operators.CompareString(array[0].Trim().ToUpper(), "DBPWD", TextCompare: false) == 0)
					{
						modTicketa.DBPwd = array[1];
					}
					else if (Operators.CompareString(array[0].Trim().ToUpper(), "DESKTOP_DBUNAME", TextCompare: false) == 0)
					{
						modTicketa.DBUsername_Local = array[1];
					}
					else if (Operators.CompareString(array[0].Trim().ToUpper(), "DESKTOP_DBPWD", TextCompare: false) == 0)
					{
						modTicketa.DBPwd_Local = array[1];
					}
					else if (Operators.CompareString(array[0].Trim().ToUpper(), "SERVERIP", TextCompare: false) == 0)
					{
						modTicketa.ServerIP = array[1];
					}
					else if (Operators.CompareString(array[0].Trim().ToUpper(), "FOLDERPATH", TextCompare: false) == 0)
					{
						modTicketa.FolderPath = array[1];
					}
					else if (Operators.CompareString(array[0].Trim().ToUpper(), "TICKERPERDAY", TextCompare: false) == 0)
					{
						modTicketa.TicketsPerDay = array[1];
					}
					else if (Operators.CompareString(array[0].Trim().ToUpper(), "NOOFCAPTURE", TextCompare: false) == 0)
					{
						modTicketa.NumberOfCapture = Conversions.ToInteger(array[1]);
					}
					else if (Operators.CompareString(array[0].Trim().ToUpper(), "ALLOWMULTIPLE", TextCompare: false) == 0)
					{
						modTicketa.AllowMultiplePrinting = Conversions.ToInteger(array[1]);
					}
					else if (Operators.CompareString(array[0].Trim().ToUpper(), "NOOFDESKTOPS", TextCompare: false) == 0)
					{
						modTicketa.NumberOfDesktops = Conversions.ToInteger(array[1]);
					}
					else if (Operators.CompareString(array[0].Trim().ToUpper(), "DESKTOP", TextCompare: false) == 0)
					{
						string text2 = array[1];
						string text3 = array[2];
						string desktopId = array[3];
						string employeeStatusStored = array[4];
						string desktopDepts = array[5];
						if ((Operators.CompareString(computerName.Trim().ToUpper(), text2.Trim().ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(iPAddress.Trim(), text3.Trim(), TextCompare: false) == 0))
						{
							modTicketa.DesktopId = desktopId;
							modTicketa.EmployeeStatusStored = employeeStatusStored;
							modTicketa.DesktopDepts = desktopDepts;
						}
						else
						{
							modTicketa.DesktopId = "";
							modTicketa.EmployeeStatusStored = "";
							modTicketa.DesktopDepts = "";
						}
					}
				}
				result = true;
			}
			else
			{
				MyProject.Forms.frmPrintTicket.SetStatus("Cannot retrieve system parameters. Please contact the admin.");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	public void GetLocalParameters(string strFile)
	{
		foreach (string item in File.ReadLines(strFile))
		{
			string[] array = modTicketa.Decrypt(item).Split('^');
			if (Operators.CompareString(array[0].Trim().ToUpper(), "DBNAME", TextCompare: false) == 0)
			{
				modTicketa.DBName = array[1];
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "DESKTOP_DBUNAME", TextCompare: false) == 0)
			{
				modTicketa.DBUsername_Local = array[1];
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "DESKTOP_DBPWD", TextCompare: false) == 0)
			{
				modTicketa.DBPwd_Local = array[1];
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "SERVERIP", TextCompare: false) == 0)
			{
				modTicketa.ServerIP = array[1];
				modTicketa.ServerAddress = modTicketa.ServerIP;
			}
		}
	}

	public void GetParameters_copy()
	{
		string text = "";
		WebClient webClient = new WebClient();
		string computerName = GetComputerName();
		string iPAddress = GetIPAddress();
		text = ((Operators.CompareString(computerName.Trim().ToLower(), "idong-pc", TextCompare: false) != 0) ? ("http://" + modTicketa.ServerAddress + ":81//ticketa//asset//ekpat.tka") : "http://localhost//ticketa//asset//ekpat.tka");
		using StreamReader streamReader = new StreamReader(webClient.OpenRead(text));
		string text2 = streamReader.ReadLine();
		while (Operators.CompareString(text2, null, TextCompare: false) != 0)
		{
			string[] array = modTicketa.Decrypt(text2).Split('^');
			if (Operators.CompareString(array[0].Trim().ToUpper(), "DBNAME", TextCompare: false) == 0)
			{
				modTicketa.DBName = array[1];
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "DBUNAME", TextCompare: false) == 0)
			{
				modTicketa.DBUsername = array[1];
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "DBPWD", TextCompare: false) == 0)
			{
				modTicketa.DBPwd = array[1];
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "DESKTOP_DBUNAME", TextCompare: false) == 0)
			{
				modTicketa.DBUsername_Local = array[1];
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "DESKTOP_DBPWD", TextCompare: false) == 0)
			{
				modTicketa.DBPwd_Local = array[1];
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "SERVERIP", TextCompare: false) == 0)
			{
				modTicketa.ServerIP = array[1];
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "FOLDERPATH", TextCompare: false) == 0)
			{
				modTicketa.FolderPath = array[1];
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "TICKERPERDAY", TextCompare: false) == 0)
			{
				modTicketa.TicketsPerDay = array[1];
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "NOOFCAPTURE", TextCompare: false) == 0)
			{
				modTicketa.NumberOfCapture = Conversions.ToInteger(array[1]);
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "ALLOWMULTIPLE", TextCompare: false) == 0)
			{
				modTicketa.AllowMultiplePrinting = Conversions.ToInteger(array[1]);
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "NOOFDESKTOPS", TextCompare: false) == 0)
			{
				modTicketa.NumberOfDesktops = Conversions.ToInteger(array[1]);
			}
			else if (Operators.CompareString(array[0].Trim().ToUpper(), "DESKTOP", TextCompare: false) == 0)
			{
				string text3 = array[1];
				string text4 = array[2];
				string desktopId = array[3];
				string employeeStatusStored = array[4];
				string desktopDepts = array[5];
				if ((Operators.CompareString(computerName.Trim().ToUpper(), text3.Trim().ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(iPAddress.Trim(), text4.Trim(), TextCompare: false) == 0))
				{
					modTicketa.DesktopId = desktopId;
					modTicketa.EmployeeStatusStored = employeeStatusStored;
					modTicketa.DesktopDepts = desktopDepts;
				}
				else
				{
					modTicketa.DesktopId = "";
					modTicketa.EmployeeStatusStored = "";
					modTicketa.DesktopDepts = "";
				}
			}
			text2 = streamReader.ReadLine();
		}
	}

	public string GetPostFieldsAndTablesValues(string SQL, string TableName)
	{
		if (string.IsNullOrEmpty(SQL))
		{
			return "";
		}
		if (string.IsNullOrEmpty(TableName))
		{
			return "";
		}
		string text = "";
		MySqlDataReader val = ExecReader(SQL);
		string text2 = "";
		string text3 = "";
		string empty = string.Empty;
		_ = string.Empty;
		checked
		{
			if (val.HasRows)
			{
				while (val.Read())
				{
					empty = "";
					int num = val.FieldCount - 1;
					for (int i = 0; i <= num; i++)
					{
						text3 = "";
						if (Information.IsDBNull(val[i].ToString()))
						{
							continue;
						}
						text2 = val[i].ToString().Trim();
						if (!string.IsNullOrEmpty(text2))
						{
							text3 = val.GetName(i).Trim();
							if (Operators.CompareString(text3.ToLower(), "id", TextCompare: false) != 0)
							{
								empty = ((!string.IsNullOrEmpty(empty)) ? (empty + "^" + text3 + "=" + text2) : (text3 + "=" + text2));
							}
						}
					}
					text = ((!string.IsNullOrEmpty(text)) ? (text + "|" + empty) : empty);
				}
			}
			return "tablename=" + TableName + "&data=" + text;
		}
	}

	public string GetPostFieldsAndValues(string SQL)
	{
		if (string.IsNullOrEmpty(SQL))
		{
			return "";
		}
		string text = "";
		MySqlDataReader val = ExecReader(SQL);
		string text2 = "";
		checked
		{
			if (val.Read())
			{
				int num = val.FieldCount - 1;
				for (int i = 0; i <= num; i++)
				{
					if (!Information.IsDBNull(val[i].ToString()) && Operators.CompareString(val[i].ToString().Trim(), "", TextCompare: false) != 0 && Operators.CompareString(val.GetName(i).Trim().ToLower(), "id", TextCompare: false) != 0)
					{
						text2 = val[i].ToString();
						if ((Operators.CompareString(val.GetName(i).ToLower().Trim(), "capturedate", TextCompare: false) == 0) | (Operators.CompareString(val.GetName(i).ToLower().Trim(), "dob", TextCompare: false) == 0))
						{
							text2 = Strings.Format(RuntimeHelpers.GetObjectValue(val[i]), "yyyy-MM-dd");
						}
						text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + "&" + val.GetName(i) + "=" + text2) : (val.GetName(i) + "=" + text2));
					}
				}
			}
			return text;
		}
	}

	public string GetFieldsAndValues(string SQL)
	{
		if (string.IsNullOrEmpty(SQL))
		{
			return "";
		}
		string text = "";
		MySqlDataReader val = ExecReader(SQL);
		checked
		{
			if (val.Read())
			{
				int num = val.FieldCount - 1;
				for (int i = 0; i <= num; i++)
				{
					if (!Information.IsDBNull(val[i].ToString()) && Operators.CompareString(val[i].ToString().Trim(), "", TextCompare: false) != 0)
					{
						text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + "; " + val.GetName(i) + " => " + val[i].ToString().Trim()) : (val.GetName(i) + " => " + val[i].ToString().Trim()));
					}
				}
			}
			return text;
		}
	}

	public void Alert(string msg)
	{
		try
		{
			MessageBox.Show(msg, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Ticketa: Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public void AlertError(string msg, Exception exx)
	{
		try
		{
			MessageBox.Show(msg + "\r\n" + exx.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Ticketa: Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public string GetIPAddress()
	{
		return Dns.GetHostEntry(Dns.GetHostName()).AddressList.Where([SpecialName] (IPAddress a) => !a.IsIPv6LinkLocal && !a.IsIPv6Multicast && !a.IsIPv6SiteLocal).LastOrDefault().ToString();
	}

	public string GetComputerName()
	{
		return Dns.GetHostName();
	}

	public void LogDetails(string Activity, string Operation)
	{
		try
		{
			string text = "";
			string text2 = Strings.Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss");
			Activity = Activity.Replace("'", "`");
			if (Operators.CompareString(Operation.Trim().ToUpper(), "LOGOUT", TextCompare: false) == 0)
			{
				text = "UPDATE loginfo SET Activity='" + Activity + "',ActionDate='" + text2 + "',LogOutDate='" + text2 + "',Operation='" + Operation + "',remote_ip='" + GetIPAddress() + "',remote_host='" + GetComputerName() + "' WHERE  LogID='" + modTicketa.CurrentUser.LogId + "'";
				ExecuteNonQuery(text);
			}
			else if (Operators.CompareString(Operation.Trim().ToUpper(), "LOGIN", TextCompare: false) == 0)
			{
				text = "INSERT INTO loginfo(LoginDate,Name,Activity,ActionDate,Username,Operation,LogID,remote_ip,remote_host)VALUES('" + modTicketa.CurrentUser.LogInDate + "','" + Strings.StrConv(modTicketa.CurrentUser.Fullname, VbStrConv.ProperCase) + "','" + Activity + "','" + text2 + "','" + modTicketa.CurrentUser.Email + "','" + Operation + "','" + modTicketa.CurrentUser.LogId + "','" + GetIPAddress() + "','" + GetComputerName() + "')";
				ExecuteNonQuery(text);
			}
			else
			{
				text = "INSERT INTO loginfo(LoginDate,Name,Activity,ActionDate,Username,Operation,LogID,remote_ip,remote_host)VALUES('" + modTicketa.CurrentUser.LogInDate + "','" + Strings.StrConv(modTicketa.CurrentUser.Fullname, VbStrConv.ProperCase) + "','" + Activity + "','" + text2 + "','" + modTicketa.CurrentUser.Email + "','" + Operation + "','" + modTicketa.CurrentUser.LogId + "','" + GetIPAddress() + "','" + GetComputerName() + "')";
				ExecuteNonQuery(text);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MyProject.Forms.frmPrintTicket.SetStatus("LOGGING ERROR: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public string GetMonthInNumber(string MonthInWord)
	{
		if (string.IsNullOrEmpty(MonthInWord))
		{
			return "";
		}
		string result = "";
		if ((Operators.CompareString(MonthInWord.Trim().ToUpper(), "JANUARY", TextCompare: false) == 0) | (Operators.CompareString(MonthInWord.Trim().ToUpper(), "JAN", TextCompare: false) == 0))
		{
			result = "01";
		}
		if ((Operators.CompareString(MonthInWord.Trim().ToUpper(), "FEBRUARY", TextCompare: false) == 0) | (Operators.CompareString(MonthInWord.Trim().ToUpper(), "FEB", TextCompare: false) == 0))
		{
			result = "02";
		}
		if ((Operators.CompareString(MonthInWord.Trim().ToUpper(), "MARCH", TextCompare: false) == 0) | (Operators.CompareString(MonthInWord.Trim().ToUpper(), "MAR", TextCompare: false) == 0))
		{
			result = "03";
		}
		if ((Operators.CompareString(MonthInWord.Trim().ToUpper(), "APRIL", TextCompare: false) == 0) | (Operators.CompareString(MonthInWord.Trim().ToUpper(), "APR", TextCompare: false) == 0))
		{
			result = "04";
		}
		if ((Operators.CompareString(MonthInWord.Trim().ToUpper(), "MAY", TextCompare: false) == 0) | (Operators.CompareString(MonthInWord.Trim().ToUpper(), "MAY", TextCompare: false) == 0))
		{
			result = "05";
		}
		if ((Operators.CompareString(MonthInWord.Trim().ToUpper(), "JUNE", TextCompare: false) == 0) | (Operators.CompareString(MonthInWord.Trim().ToUpper(), "JUN", TextCompare: false) == 0))
		{
			result = "06";
		}
		if ((Operators.CompareString(MonthInWord.Trim().ToUpper(), "JULY", TextCompare: false) == 0) | (Operators.CompareString(MonthInWord.Trim().ToUpper(), "JUL", TextCompare: false) == 0))
		{
			result = "07";
		}
		if ((Operators.CompareString(MonthInWord.Trim().ToUpper(), "AUGUST", TextCompare: false) == 0) | (Operators.CompareString(MonthInWord.Trim().ToUpper(), "AUG", TextCompare: false) == 0))
		{
			result = "08";
		}
		if ((Operators.CompareString(MonthInWord.Trim().ToUpper(), "SEPTEMBER", TextCompare: false) == 0) | (Operators.CompareString(MonthInWord.Trim().ToUpper(), "SEP", TextCompare: false) == 0))
		{
			result = "09";
		}
		if ((Operators.CompareString(MonthInWord.Trim().ToUpper(), "OCTOBER", TextCompare: false) == 0) | (Operators.CompareString(MonthInWord.Trim().ToUpper(), "OCT", TextCompare: false) == 0))
		{
			result = "10";
		}
		if ((Operators.CompareString(MonthInWord.Trim().ToUpper(), "NOVEMBER", TextCompare: false) == 0) | (Operators.CompareString(MonthInWord.Trim().ToUpper(), "NOV", TextCompare: false) == 0))
		{
			result = "11";
		}
		if ((Operators.CompareString(MonthInWord.Trim().ToUpper(), "DECEMBER", TextCompare: false) == 0) | (Operators.CompareString(MonthInWord.Trim().ToUpper(), "DEC", TextCompare: false) == 0))
		{
			result = "12";
		}
		return result;
	}

	public MySqlDataReader ExecReader(string SQL)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		MySqlConnection val = new MySqlConnection(modTicketa.connStr);
		try
		{
			val.Open();
			new MySqlCommand();
			return new MySqlCommand(SQL, val).ExecuteReader();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void ExecuteNonQueryProcedure(string SQL)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		MySqlConnection val = new MySqlConnection(modTicketa.connStr);
		try
		{
			val.Open();
			new MySqlCommand();
			new MySqlCommand(SQL, val)
			{
				CommandType = CommandType.StoredProcedure
			}.ExecuteNonQuery();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void ExecuteNonQuery(string SQL)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		MySqlConnection val = new MySqlConnection(modTicketa.connStr_Local);
		val.Open();
		new MySqlCommand();
		MySqlCommand val2 = new MySqlCommand(SQL, val)
		{
			CommandType = CommandType.Text
		};
		val2.ExecuteNonQuery();
		val.Close();
		val2.Dispose();
		val.Dispose();
	}

	public DataSet GetData2(string SQL)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		MySqlConnection val = new MySqlConnection(modTicketa.connStr);
		DataSet result;
		try
		{
			if (val.State == ConnectionState.Closed)
			{
				val.Open();
			}
			DataSet dataSet = new DataSet();
			MySqlDataAdapter val2 = new MySqlDataAdapter(SQL, val);
			MySqlCommand val3 = new MySqlCommand(SQL, val);
			val3.CommandTimeout = 0;
			val2.SelectCommand = val3;
			((DbDataAdapter)val2).Fill(dataSet);
			result = (Information.IsNothing(dataSet) ? null : ((dataSet.Tables[0].Rows.Count <= 0) ? null : dataSet));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (val.State == ConnectionState.Open)
			{
				val.Close();
			}
			MessageBox.Show("ERROR: " + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public DataSet GetData(string SQL)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		DataSet result;
		try
		{
			MySqlConnection val = new MySqlConnection(modTicketa.connStr);
			try
			{
				val.Open();
				DataSet dataSet = new DataSet();
				MySqlDataAdapter val2 = new MySqlDataAdapter(SQL, val);
				MySqlCommand val3 = new MySqlCommand(SQL, val);
				val3.CommandTimeout = 0;
				val2.SelectCommand = val3;
				((DbDataAdapter)val2).Fill(dataSet);
				result = (Information.IsNothing(dataSet) ? null : ((dataSet.Tables[0].Rows.Count <= 0) ? null : dataSet));
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("ERROR: " + ex2.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public int GetAge(DateTime DOB)
	{
		if (Information.IsNothing(DOB))
		{
			return 0;
		}
		checked
		{
			int num = DateTime.Now.Year - DOB.Year;
			if ((DateTime.Now.Month < DOB.Month) | ((DateTime.Now.Month == DOB.Month) & (DateTime.Now.Day < DOB.Day)))
			{
				num--;
			}
			return num;
		}
	}

	public int GetWorkingDaysInMonth(string yr, string mn)
	{
		if (string.IsNullOrEmpty(mn) | string.IsNullOrEmpty(yr))
		{
			return 0;
		}
		int num = DateTime.DaysInMonth(Conversions.ToInteger(yr), Conversions.ToInteger(mn));
		checked
		{
			if (num > 0)
			{
				int num2 = 0;
				int num3 = num;
				for (int i = 1; i <= num3; i++)
				{
					DateTime dateTime = new DateTime(Conversions.ToInteger(yr), Conversions.ToInteger(mn), i);
					if ((dateTime.DayOfWeek != DayOfWeek.Saturday) & (dateTime.DayOfWeek != DayOfWeek.Sunday))
					{
						num2++;
					}
				}
				return num2;
			}
			return 0;
		}
	}

	public int GetNumberOfDaysWorked(string yr, string mn, string Day)
	{
		if (string.IsNullOrEmpty(mn) | string.IsNullOrEmpty(yr) | string.IsNullOrEmpty(Day))
		{
			return 0;
		}
		checked
		{
			if (Conversions.ToDouble(Day) > 0.0)
			{
				int num = 0;
				int num2 = Conversions.ToInteger(Day);
				for (int i = 1; i <= num2; i++)
				{
					DateTime dateTime = new DateTime(Conversions.ToInteger(yr), Conversions.ToInteger(mn), i);
					if ((dateTime.DayOfWeek != DayOfWeek.Saturday) & (dateTime.DayOfWeek != DayOfWeek.Sunday))
					{
						num++;
					}
				}
				return num;
			}
			return 0;
		}
	}
}
