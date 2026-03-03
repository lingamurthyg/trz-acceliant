/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : TimeZoneUtility.cs
Type : Utility
Description : This class is used to get and set TimeZone related activity
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 29-Aug-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Acceliant.CoreLibrary
{
    public class TimeZoneUtility
    {
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetUTC
        Description : This method used to Retrieve UTC datetime
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public static string GetUTC()
        {
            return System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetUserTimeZone
        Description : This method used to get the User TimeZone
        Author : R.SaravanaPerumal
        Arguments : N/A
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public static string GetUserTimeZone(string strTimeZone)
        {
            string strUserTimeZone = string.Empty;
            strTimeZone = strTimeZone == "GMT" ? "UTC" : strTimeZone;
            switch (strTimeZone)
                {
                case "MIT":
					strUserTimeZone = "Samoa Standard Time";
                    break;
                case "HST":
					strUserTimeZone = "Hawaiian Standard Time";
                    break;
                case "AST":
					strUserTimeZone = "Alaskan Standard Time";
                    break;
                case "PST":
					strUserTimeZone = "Pacific Standard Time";
                    break;
                case "MST":
					strUserTimeZone = "Mountain Standard Time";
                    break;
                case "PNT":
					strUserTimeZone = "US Mountain Standard Time";
                    break;
                case "CST":
					strUserTimeZone = "Central Standard Time";
                    break;
                case "IET1":
					strUserTimeZone = "SA Pacific Standard Time";
                    break;
                case "IET2":
					strUserTimeZone = "US Eastern Standard Time";
                    break;
                case "EST":
					strUserTimeZone = "Eastern Standard Time";
                    break;
                case "PRT":
					strUserTimeZone = "SA Western Standard Time";
                    break;
                case "CNT":
					strUserTimeZone = "Newfoundland Standard Time";
                    break;
                case "AGT":
					strUserTimeZone = "SA Eastern Standard Time";
                    break;
                case "GMT":
					strUserTimeZone = "GMT Standard Time";
                    break;
                case "UTC":
                    strUserTimeZone = "Coordinated Universal Time";
                    break;
                case "GMT1":
					strUserTimeZone = "Greenwich Standard Time";
                    break;
                case "ECT1":
					strUserTimeZone = "W. Europe Standard Time";
                    break;
                case "ECT2":
					strUserTimeZone = "Romance Standard Time";
                    break;
                case "ECT3":
					strUserTimeZone = "Central Europe Standard Time";
                    break;
                case "ECT4":
					strUserTimeZone = "Central European Standard Time";
                    break;
                case "EET1":
					strUserTimeZone = "FLE Standard Time";
                    break;
                case "EET2":
					strUserTimeZone = "GTB Standard Time";
                    break;
                case "EAT1":
					strUserTimeZone = "Arab Standard Time";
                    break;
                case "EAT2":
					strUserTimeZone = "E. Africa Standard Time";
                    break;
                case "NET1":
					strUserTimeZone = "Arabian Standard Time";
                    break;
                case "NET2":
					strUserTimeZone = "Caucasus Standard Time";
                    break;
                case "PLT":
					strUserTimeZone = "West Asia Standard Time";
                    break;
                case "IST":
					strUserTimeZone = "India Standard Time";
                    break;
                case "BST1":
					strUserTimeZone = "Sri Lanka Standard Time";
                    break;
                case "BST2":
					strUserTimeZone = "Central Asia Standard Time";
                    break;
                case "VST":
					strUserTimeZone = "SE Asia Standard Time";
                    break;
                case "CTT1":
					strUserTimeZone = "W. Australia Standard Time";
                    break;
                case "CTT2":
					strUserTimeZone = "Taipei Standard Time";
                    break;
                case "CTT3":
					strUserTimeZone = "Malay Peninsula Standard Time";
                    break;
                case "CTT4":
					strUserTimeZone = "China Standard Time";
                    break;
                case "JST1":
					strUserTimeZone = "Tokyo Standard Time";
                    break;
                case "JST2":
					strUserTimeZone = "Korea Standard Time";
                    break;
                case "ACT":
					strUserTimeZone = "Cen. Australia Standard Time";
                    break;
                case "AET":
					strUserTimeZone = "AUS Eastern Standard Time";
                    break;
                case "SST":
					strUserTimeZone = "Central Pacific Standard Time";
                    break;
                case "NST":
					strUserTimeZone = "New Zealand Standard Time";
                    break;
                }
            return strUserTimeZone;
        }
        
    }
}
