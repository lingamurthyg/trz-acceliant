/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : LoggingService
File Name : AccLogginService.cs
Type : Business Object 
Description : This class is used to log exceptions occured in the application
Author : Prabhakaran.K 
Copyright : Trianz
Current Version : 0.00
Created on : 22-Nov-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using Acceliant.ExceptionHandler;
using Microsoft.Win32;
using System.IO;
using System.Messaging;
using System.Xml;
using System.Collections;

namespace Acceliant.LoggingService
{
    public partial class AccLogginService : ServiceBase
    {
        string strLogFilesDir = string.Empty;
        System.Timers.Timer tm;
        Hashtable htLog = null;

        public AccLogginService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            try
            {
                htLog = new Hashtable();
                GetDataFromConfig();

                tm = new System.Timers.Timer();
                tm.Elapsed += new System.Timers.ElapsedEventHandler(Timer);
                tm.Interval = 10000;
                tm.Enabled = true;
            }
            catch(Exception objEx)
            {
               AccExceptionHandler.HandleException(objEx);
            }
        }

        private void Timer(object source, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                ProcessLogMessage();
            }
            catch (Exception exp)
            {
                WriteToFile("AccLoggingService.log", exp.ToString());
            }
        }

        private void ProcessLogMessage()
        {
            bool blnReceiveMsg = true;
            MessageQueue msgQueue = null;
            try
            {
                msgQueue = new MessageQueue(".\\private$\\ct_logqueue");
                msgQueue.Formatter = new ActiveXMessageFormatter();
                while (blnReceiveMsg)
                {
                    try
                    {
                        Message recdMessage = msgQueue.Receive(new TimeSpan(0, 0, 5));
                        if (recdMessage != null)
                        {
                            string strLogMessage = (string)recdMessage.Body;
                            string[] arrstrLogMessage = strLogMessage.Split('|');
                            WriteToFile("a",htLog[arrstrLogMessage[0].ToUpper()].ToString());
                            if (htLog[arrstrLogMessage[0].ToUpper()].ToString() == "1")
                                WriteToFile(arrstrLogMessage[0], arrstrLogMessage[1]);
                        }
                    }
                    catch
                    {
                        blnReceiveMsg = false;
                    }
                }
                if (msgQueue != null)
                    msgQueue.Close();
            }
            catch (Exception exp)
            {
                if (msgQueue != null)
                    msgQueue.Close();
                WriteToFile("AccLoggingService.log", exp.ToString());
            }
        }

        private void GetDataFromConfig()
        {
            XmlDocument objXmlDoc = new XmlDocument();
            try
            {
                string strPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                objXmlDoc.Load(strPath + "\\LogConfig.xml");
                strLogFilesDir = objXmlDoc.SelectSingleNode("configuration/logfilespath").InnerText;

                XmlNodeList objXmlNodeLst = objXmlDoc.SelectNodes("configuration/component");
                foreach (XmlNode xnode in objXmlNodeLst)
                {
                    htLog.Add(xnode.ChildNodes[0].InnerText.ToUpper(), xnode.ChildNodes[1].InnerText);
                }
                objXmlDoc = null;
            }
            catch (Exception exp)
            {
                objXmlDoc = null;
                WriteToFile("AccLoggingService.log", exp.ToString());
            }
        }

        private void WriteToFile(string pstrFileName, string pstrText)
        {
            StreamWriter strmWriter = null;
            try
            {
                strLogFilesDir = strLogFilesDir.TrimEnd('\\');
                if (strLogFilesDir == string.Empty)
                    strLogFilesDir = "C:";
                string strTimeNow = System.DateTime.Now.ToString();
                string strSysDate = DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString();
                pstrFileName = pstrFileName + "_" + strSysDate + ".log";
                strmWriter = new StreamWriter(strLogFilesDir + "\\" + pstrFileName, true);
                strmWriter.WriteLine(strTimeNow + " :- " + pstrText);
                strmWriter.Flush();
                strmWriter.Close();
            }
            catch
            {
                if (strmWriter != null)
                {
                    strmWriter.Flush();
                    strmWriter.Close();
                    strmWriter = null;
                }
            }
        }
    }
}
