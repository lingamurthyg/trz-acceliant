/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : TimeZoneConversions
Type : Business Object 
Description : This class is used to Convert date and time from one time zone to other time zone
Author : Satya Bhushana Reddy A 
Copyright : Trianz
Current Version : 1.00
Created on : 30-Oct-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.IO;
using Acceliant.LogHandler;

namespace Acceliant.CoreLibrary
{
    
    public class TimeZoneConversions 
	{

		private static TimeZoneInformation[] m_zones;
		public TimeZoneConversions()
		{
			//
			// TODO: Add constructor logic here
			//
		}
		public static string fn_GetTimeZone(string strUserTimeZone)
		{
			
			m_zones = TimeZoneInformation.EnumZones();
			Array.Sort( m_zones, new TimeZoneComparer() );
			TimeZoneInformation current = TimeZoneInformation.CurrentTimeZone;
			//fn_WriteErrorLog("Current : " + current.StandardName.ToString());
			
			string strUserDestTime = ShowTranslatedTime(strUserTimeZone);

			return strUserDestTime;
		}
		
		public static string fn_GetUserDateTime(string strUserTimeZone,string strUserAllDateTime)
		{
			
			try
			{
				m_zones = TimeZoneInformation.EnumZones();
				Array.Sort( m_zones, new TimeZoneComparer() );
				//TimeZoneInformation current = TimeZoneInformation.CurrentTimeZone;
				strUserAllDateTime = strUserAllDateTime.TrimEnd('|');
				string[] strUserDateTime = strUserAllDateTime.Split('|');	
				string strUserDestTime ="";
				foreach(string strTime in strUserDateTime)
				{
					 strUserDestTime += ShowTranslatedDateTime(strUserTimeZone,strTime)+"|";
				}
				return strUserDestTime.TrimEnd('|');
			}
			catch(Exception ex)
			{
                //AccLogHandler.LogException(pstrTrialName, exCreateSession);
			}
			return "";
		}
		#region TimeZone Functions
		private class TimeZoneComparer : IComparer
		{
			public int Compare(object x, object y)
			{
				TimeZoneInformation tzx, tzy;

				tzx = x as TimeZoneInformation;
				tzy = y as TimeZoneInformation;

				if ( tzx == null || tzy == null )
				{
					throw new ArgumentException( "Parameter null or wrong type" );
				}

				int biasDifference = tzx.Bias - tzy.Bias;

				if ( biasDifference == 0 )
				{
					return tzx.DisplayName.CompareTo( tzy.DisplayName );
				}
				else
				{
					return biasDifference;
				}
			}
		}

		private static string ShowTranslatedTime(string strUserTimeZone)
		{
			DateTime local;
			DateTime utc;

			local = DateTime.Now;
			utc = DateTime.UtcNow;
			string strStandardName = "";
			TimeZoneInformation TimeZoneUser = null;
			foreach (TimeZoneInformation TimeZoneDest in m_zones)
			{
				strStandardName = TimeZoneDest.StandardName.ToString();
				if (strStandardName == strUserTimeZone)
				{
					TimeZoneUser = TimeZoneDest;
					break;
				}
			}
			TimeZoneInformation tzi = TimeZoneUser;
			
			if ( tzi != null )
			{
				DateTime dest = tzi.FromUniversalTime(utc);
				TimeSpan DtTimeDiff = dest.Subtract(utc);
				string strTimeDiff = "";
				long lngMinutes = DtTimeDiff.Hours * 60 + DtTimeDiff.Minutes;
				double dblMinutes = (float)lngMinutes/60;
				dblMinutes = Math.Round(dblMinutes, 1);
				strTimeDiff = dblMinutes.ToString();
				string strDestDateTime = "";
				string strTemp = "";
				strTemp = dest.Day.ToString();
				if (strTemp.Length < 2)
				{
					strDestDateTime = "0" + strTemp;
				}
				else
				{
					strDestDateTime = strTemp;
				}
				strTemp = dest.ToString("MMM");
				strDestDateTime = strDestDateTime + "-" + strTemp;
				strTemp = dest.Year.ToString();
				strDestDateTime = strDestDateTime + "-" + strTemp;
				strTemp = dest.Hour.ToString();// + ":" + dest.Minute.ToString() + ":" + dest.Second.ToString()
				if (strTemp.Length < 2)
				{
					strDestDateTime = strDestDateTime + " 0" + strTemp;
				}
				else
				{
						strDestDateTime = strDestDateTime + " " + strTemp;
				}
				strTemp = dest.Minute.ToString();// + ":" + dest.Minute.ToString() + ":" + dest.Second.ToString()
				if (strTemp.Length < 2)
				{
					strDestDateTime = strDestDateTime + ":0" + strTemp;
				}
				else
				{
					strDestDateTime = strDestDateTime + ":" + strTemp;
				}
				strTemp = dest.Second.ToString();// + ":" + dest.Minute.ToString() + ":" + dest.Second.ToString()
				if (strTemp.Length < 2)
				{
					strDestDateTime = strDestDateTime + ":0" + strTemp;
				}
				else
				{
					strDestDateTime = strDestDateTime + ":" + strTemp;
				}
				return strDestDateTime + "|" + strTimeDiff;
			}
			return "";
		}

		private static string ShowTranslatedDateTime(string strUserTimeZone,string strUserDateTime)
		{
			//DateTime local;
			DateTime utc;
			TimeZoneInformation TimeZoneUser = null;
			utc =  Convert.ToDateTime(strUserDateTime);
			//fn_WriteErrorLog(utc.ToString());
			string strStandardName = "";
			//TimeZoneInformation TimeZoneUser = null;
			foreach (TimeZoneInformation TimeZoneDest in m_zones)
			{
				strStandardName = TimeZoneDest.StandardName.ToString();
				if (strStandardName == strUserTimeZone)
				{
					TimeZoneUser = TimeZoneDest;
					break;
				}
			}
			TimeZoneInformation tzi = TimeZoneUser;
		
			if ( tzi != null )
			{
				DateTime dest = tzi.FromUniversalTime(utc);

				string strDestDateTime = "";
				string strTemp = "";
				strTemp = dest.Day.ToString();
				if (strTemp.Length < 2)
				{
					strDestDateTime = "0" + strTemp;
				}
				else
				{
					strDestDateTime = strTemp;
				}
				strTemp = dest.ToString("MMM");
				strDestDateTime = strDestDateTime + "-" + strTemp;
				strTemp = dest.Year.ToString();
				strDestDateTime = strDestDateTime + "-" + strTemp;
				strTemp = dest.Hour.ToString();// + ":" + dest.Minute.ToString() + ":" + dest.Second.ToString()
				if (strTemp.Length < 2)
				{
					strDestDateTime = strDestDateTime + " 0" + strTemp;
				}
				else
				{
					strDestDateTime = strDestDateTime + " " + strTemp;
				}
				strTemp = dest.Minute.ToString();// + ":" + dest.Minute.ToString() + ":" + dest.Second.ToString()
				if (strTemp.Length < 2)
				{
					strDestDateTime = strDestDateTime + ":0" + strTemp;
				}
				else
				{
					strDestDateTime = strDestDateTime + ":" + strTemp;
				}
				strTemp = dest.Second.ToString();// + ":" + dest.Minute.ToString() + ":" + dest.Second.ToString()
				if (strTemp.Length < 2)
				{
					strDestDateTime = strDestDateTime + ":0" + strTemp;
				}
				else
				{
					strDestDateTime = strDestDateTime + ":" + strTemp;
				}
				return strDestDateTime;
			}
			return "";
		}
		#endregion

		
	}
}
