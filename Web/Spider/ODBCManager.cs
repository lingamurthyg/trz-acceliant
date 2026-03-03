/*******************************************************************************************************************
* File                  : ODBCManager.cs
* Module/Usecase name   : Utilities
* Purpose               : 
* Author                : D.Srinivasalu 
* Date created          : 17-Dec-2004
* Revision History
*
* CR No / d-MoN Id          Modified Date               Modified by         Modification Description
*
*
***********************************************************************************************************************/

using System;
using Microsoft.Win32;

namespace Acceliant.Spider
{
	internal class ODBCManager
	{		
		private const string ODBC_INI_LOC_IN_REGISTRY = "SOFTWARE\\ODBC\\ODBC.INI\\";
	
		public bool GetDSNDetails(string p_dsnName, ref string p_serverName,ref string p_description,ref string p_driverName)
		{
			int j=0;
			int i=0;
			RegistryKey dsnNameKey = null;
			string [] dsnElements = null;
			string [] dsnElmVals = null;
			bool retval = false;
			try
			{
				dsnNameKey = openComplexSubKey(Registry.LocalMachine,ODBC_INI_LOC_IN_REGISTRY + p_dsnName,false);
				if (dsnNameKey != null)
				{
					dsnElements = dsnNameKey.GetValueNames();
					dsnElmVals = new string[dsnElements.Length];
					foreach (string dsnElement in dsnElements)
					{
						dsnElmVals[j] = dsnNameKey.GetValue(dsnElement).ToString();
						j++;
					}
					foreach (string dsnElement in dsnElements)
					{
						switch (dsnElement.ToLower())
						{
							case "description":
								p_description = dsnElmVals[i];
								break;
                            case "server":
                                p_serverName = dsnElmVals[i];
								break;
                            case "servername":
								p_serverName = dsnElmVals[i];
								break;
							case "driver":
								p_driverName = dsnElmVals[i];
								break;
						}
						i++;
					}				
				}
				if ((p_serverName!= null) && (p_serverName.Length > 0))
					retval = true;
			}
			catch(Exception)
			{
			}
			return retval;
		}
	
		private RegistryKey openComplexSubKey(RegistryKey p_baseKey,string p_complexKeyStr, bool p_writable)
		{
			int prevLoc=0,currLoc = 0;
			string subKeyStr = p_complexKeyStr;
			RegistryKey finalKey = p_baseKey;

			if (p_baseKey == null)
				return null;
			if (p_complexKeyStr == null)
				return finalKey;

			do
			{
				currLoc = p_complexKeyStr.IndexOf("\\",prevLoc);
				if (currLoc != -1)
				{
					subKeyStr = p_complexKeyStr.Substring(prevLoc, currLoc-prevLoc);
					prevLoc=currLoc+1;
				}
				else
					subKeyStr = p_complexKeyStr.Substring(prevLoc);
				
				if (!subKeyStr.Equals(string.Empty))
					finalKey = finalKey.OpenSubKey(subKeyStr, p_writable);
			}
			while(currLoc != -1);
			return finalKey;
		}	
	}		
}
