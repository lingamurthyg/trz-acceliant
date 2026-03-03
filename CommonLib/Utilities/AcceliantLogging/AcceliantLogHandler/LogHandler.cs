/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantLogHander
File Name : LogHandler.cs
Type : Business Object 
Description : This class is used to log messages and exceptions
Author : Prabhakaran.K
Copyright : Trianz
Current Version : 0.00
Created on : 10-Sep-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description

 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.Win32;
using System.IO;
using System.Xml;
using System.Text;
using System.Messaging;

namespace Acceliant.LogHandler
{
    public class AccLogHandler
    {

        public static void ProcessMessage(string strTrialName, string strQueueMessage)
        {
            MessageQueueTransaction msgTransaction = null;
            try
            {
                MessageQueue objMsgQueue = null;
                string strQueueServerName = string.Empty;
                strQueueServerName = System.Environment.MachineName;
                string strQueuePath = "FormatName:DIRECT=OS:" + strQueueServerName + "\\Private$\\";
                strQueuePath += "ct_logqueue";
                Message msgToPost = new Message();
                msgToPost.Formatter = new ActiveXMessageFormatter();
                msgToPost.Body = strQueueMessage;
                msgToPost.Label = "Message";
                objMsgQueue = new MessageQueue(strQueuePath, QueueAccessMode.Send);
                msgTransaction = new MessageQueueTransaction();
                msgTransaction.Begin();
                objMsgQueue.Send(msgToPost, msgTransaction);
                msgTransaction.Commit();
            }
            catch (Exception objEx)
            {
                AccLogHandler.LogException(strTrialName, objEx);
                if (msgTransaction != null && msgTransaction.Status != MessageQueueTransactionStatus.Committed)
                    msgTransaction.Abort();
            }
        }

        public static void LogMsg(string pstrTrialName, string strMsg)
        {
            try
            {
                if (strMsg.Equals(string.Empty))
                    return;
                string strAssemblyName = System.Reflection.Assembly.GetCallingAssembly().GetName().Name;
                string strSysDate = DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString();
                string strFileName = strAssemblyName + "_Msg_" + strSysDate + ".log";
                strMsg = pstrTrialName + " : " + strMsg;
                WriteToFile(strFileName, strMsg);
            }
            catch (Exception ex)
            {

            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : LogMessage
       Description : This method used to log messsages
       Author : Prabhakaran.K
       Arguments : pstrTrialName, pstrMessage
       Returns : ----
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public static void LogMessage(string pstrTrialName, string pstrMessage)
        {
            try
            {
                string strAssemblyName = System.Reflection.Assembly.GetCallingAssembly().GetName().Name;
                string strSysDate = DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString();
                pstrMessage = strAssemblyName + "|" + pstrTrialName + " : " + pstrMessage;
                ProcessMessage(pstrTrialName, pstrMessage);
            }
            catch { }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LogException
        Description : This method used to log exceptions occured in webpages
        Author : Prabhakaran.K
        Arguments : pstrTrialName, pobjEx
        Returns : ----
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public static void LogException(string pstrTrialName, Exception pobjEx)
        {
            try
            {
                if (System.Web.HttpContext.Current.Session != null)
                {
                    if (Convert.ToString(System.Web.HttpContext.Current.Session["TranID"]) == "CTP004")
                    {
                        System.Web.HttpContext.Current.Response.Redirect("../Portal/Login.aspx?TrialName=" + pstrTrialName);
                        System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
                    }
                    if (Convert.ToString(System.Web.HttpContext.Current.Session["LoginID"]) == string.Empty &&
                        Convert.ToString(System.Web.HttpContext.Current.Session["TrialName"]) == string.Empty)
                    {
                        System.Web.HttpContext.Current.Response.Redirect("../Portal/SessionExpiry.aspx");
                        System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
                    }
                }
                else
                {
                    System.Web.HttpContext.Current.Response.Redirect("../Portal/Login.aspx?TrialName=" + pstrTrialName);
                }
                string strException = pobjEx.ToString();
                if (strException.Equals(string.Empty))
                    return;
                string strAssemblyName = System.Reflection.Assembly.GetCallingAssembly().GetName().Name;
                string strSysDate = DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString();
                string strFileName = strAssemblyName + "_Exception_" + strSysDate + ".log";
                strException = pstrTrialName + " : " + strException;
                WriteToFile(strFileName, strException);
                System.Web.HttpContext.Current.Session["Exception"] = strException;
                System.Web.HttpContext.Current.Response.Redirect("../Portal/Error.aspx");
            }
            catch (System.Threading.ThreadAbortException exThread)
            {

            }
            catch (Exception ex)
            {

            }

        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LogException
        Description : This method used to log exceptions occured in web popup pages
        Author : Prabhakaran.K
        Arguments : pstrTrialName, pobjEx
        Returns : ----
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public static void LogPageException(string pstrTrialName, Exception pobjEx)
        {
            try
            {
                string strException = pobjEx.ToString();
                if (strException.Equals(string.Empty))
                    return;
                string strAssemblyName = System.Reflection.Assembly.GetCallingAssembly().GetName().Name;
                string strSysDate = DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString();
                string strFileName = strAssemblyName + "_Exception_" + strSysDate + ".log";
                strException = pstrTrialName + " : " + strException;
                WriteToFile(strFileName, strException);
                System.Web.HttpContext.Current.Session["Exception"] = strException;
                System.Web.HttpContext.Current.Response.Redirect("~/Portal/PortalError.aspx");
            }
            catch (System.Threading.ThreadAbortException exThread)
            {

            }
            catch (Exception ex)
            {

            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LogServiceException
        Description : This method used to log exceptions occured in services
        Author : Prabhakaran.K
        Arguments : pstrTrialName, pobjEx
        Returns : ----
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public static void LogServiceException(string pstrTrialName, Exception pobjEx)
        {
            try
            {
                string strAssemblyName = System.Reflection.Assembly.GetCallingAssembly().GetName().Name;
                string strSysDate = DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString();
                string strFileName = strAssemblyName + "_Exception_" + strSysDate + ".log";
                string strException = pobjEx.ToString();
                strException = pstrTrialName + " : " + strException;
                WriteToFile(strFileName, strException);
            }
            catch { }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LogEproException
        Description : This method used to log exceptions occured in webpages
        Author : Gowrishankar S
        Arguments : pstrTrialName, pobjEx
        Returns : ----
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public static void LogEproException(string pstrTrialName, Exception pobjEx)
        {
            try
            {
                string strException = pobjEx.ToString();
                if (strException.Equals(string.Empty))
                    return;
                string strAssemblyName = System.Reflection.Assembly.GetCallingAssembly().GetName().Name;
                string strSysDate = DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString();
                string strFileName = strAssemblyName + "_Exception_" + strSysDate + ".log";
                strException = pstrTrialName + " : " + strException;
                WriteToFile(strFileName, strException);
                System.Web.HttpContext.Current.Session["Exception"] = strException;
                System.Web.HttpContext.Current.Response.Redirect("~/Error.aspx");
            }
            catch (Exception ex)
            {

            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LogEproMobileException
        Description : This method used to log exceptions occured in webpages
        Author : Gowrishankar S
        Arguments : pstrTrialName, pobjEx
        Returns : ----
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public static void LogEproMobileException(string pstrTrialName, Exception pobjEx)
        {
            try
            {
                string strException = pobjEx.ToString();
                if (strException.Equals(string.Empty))
                    return;
                string strAssemblyName = System.Reflection.Assembly.GetCallingAssembly().GetName().Name;
                string strSysDate = DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString();
                string strFileName = strAssemblyName + "_Exception_" + strSysDate + ".log";
                strException = pstrTrialName + " : " + strException;
                WriteToFile(strFileName, strException);
                System.Web.HttpContext.Current.Session["Exception"] = strException;
                System.Web.HttpContext.Current.Response.Redirect("~/Mobile/Error.aspx");
            }
            catch (Exception ex)
            {

            }
        }


        /*
     --------------------------------------------------------------------------------------------------------------------------------
     Function Name : LogMobileException
     Description : This method used to log exceptions occured in Mobile
     Author : Bhavya D
     Arguments : pstrTrialName, pstrErrMessage, pstrStatus, pstrExceptionType, pstrMethodName
     Returns : ----
     --------------------------------------------------------------------------------------------------------------------------------
     */
        public void LogMobileException(string pstrTrialName, string pstrErrMessage, string pstrStatus, string pstrExceptionType, string pstrMethodName)
        {
            try
            {
                string strException = string.Empty;
                string strAssemblyName = "Mobile";
                string strSysDate = DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString();
                string strFileName = strAssemblyName + "_Exception_" + strSysDate + ".log";
                strException = "TrialName :" + pstrTrialName + "Error Message : " + pstrErrMessage + "Status :" + pstrStatus + "Exception Type :" + pstrExceptionType + "Method Name :" + pstrMethodName;
                WriteToFile(strFileName, strException);
            }
            catch (Exception ex)
            {

            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : WriteToFile
       Description : This method used to write logs to a file
       Author : Prabhakaran.K
       Arguments : pstrTrialName, pstrText
       Returns : ----
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private static void WriteToFile(string pstrFileName, string pstrText)
        {

            StreamWriter strmWriter = null;
            try
            {
                XmlDocument objXmlDoc = new XmlDocument();
                // string strPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);                          
                // objXmlDoc.Load(strPath);          
                //  objXmlDoc.Load("c:\\LogConfig.xml");               
                objXmlDoc.Load(HttpContext.Current.Server.MapPath("~\\TrialConfigFiles\\LogConfig.xml"));
                string strLogPath = objXmlDoc.SelectSingleNode("configuration/logfilespath").InnerText;
                strLogPath = strLogPath + "AccLog";
                bool exists = System.IO.Directory.Exists(strLogPath);
                if (!exists)
                    System.IO.Directory.CreateDirectory(strLogPath);              
                string strTimeNow = System.DateTime.Now.ToString();
                strmWriter = File.AppendText(strLogPath + "\\" + pstrFileName);
                string[] strarrExcepMessage = pstrText.Split('~');
                strmWriter.WriteLine(strTimeNow + " :- " + strarrExcepMessage[0]);
                for (int i = 0; i < strarrExcepMessage.Length; i++)
                    if (i > 0)
                        strmWriter.WriteLine(strarrExcepMessage[i]);

                //strmWriter.WriteLine("-------------------------------------------------------------------------");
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