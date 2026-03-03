/*******************************************************************************************************************
* File                  : LogManager.cs
* Module/Usecase name   : EProCommonLib
* Purpose               : E-Pro module
* Author                : Trianz Holdings Pvt Ltd.
* Date created          : OCT 2010
***********************************************************************************************************************/
using System;
using System.Data;
using System.Data.Odbc;
using System.Collections.Generic;
using System.Text;
using Microsoft.Win32;
using System.IO;

namespace EProCommonLib
{
	/// <summary>
	/// Summary description for LogManager.
	/// </summary>
	public static class LogManager
	{
        /// <summary>
        /// Writes log to specified file.
        /// </summary>
        /// <param name="strLogMessage"></param>
        public static void WriteLog(string strLogMessage)
        {
            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText("C:\\EProCommonLibLog.txt");
                logStreamWriter.WriteLine("{0} : {1}", System.DateTime.Now.ToString(), strLogMessage);
                logStreamWriter.Close();
            }
            catch
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }					
        }

        /// <summary>
        /// Writes exception to specified file.
        /// </summary>
        /// <param name="objException"></param>
        public static void WriteErrorLog(Exception objException)
        {
            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText("C:\\EProCommonLibErrorLog.txt");
                logStreamWriter.WriteLine("{0} : {1}", System.DateTime.Now.ToString(), objException.ToString());
                logStreamWriter.Close();
            }
            catch
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }
        }
	}
}
