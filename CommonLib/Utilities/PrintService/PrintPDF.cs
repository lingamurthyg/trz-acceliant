using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Xml;
using EvoPdf.HtmlToPdf;
using EvoPdf.HtmlToPdf.PdfDocument;
using Microsoft.Win32;
using System.Data.Odbc;
using System.Messaging;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;


namespace Acceliant.PrintService
{
    public partial class PrintPDF : ServiceBase
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        //The following Code is Added for Fetching from New Queue Called PrintQueue
        //Code commented for EventQueue Test        
        const int EXPORT_NO_OF_MINUTES_TO_WAKE = 1;
        const string EXPORT_PDF_QUEUE = ".\\private$\\ct_printqueue";
        const string EXPORT_PDF_ERROR_PRINT_QUEUE = ".\\private$\\ct_errorprintqueue";
        //End of Code Comment for EventQueue Test
        //End of Code for Fetching from New Queue Called PrintQueue
        System.Timers.Timer tm;
        private string strQueuePath;
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strAppServerIPpath = string.Empty;
        public PrintPDF()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {            
            // TODO: Add code here to start your service.
            tm = new System.Timers.Timer();
            tm.Elapsed += new System.Timers.ElapsedEventHandler(Timer);
            tm.Interval = EXPORT_NO_OF_MINUTES_TO_WAKE * 100;
            tm.Enabled = true;
        }

        /// <summary>
        /// Stop this service.
        /// </summary>
        protected override void OnStop()
        {
            // TODO: Add code here to perform any tear-down necessary to stop your service.
            //WriteToLog("Inside Onstop method");
        }
        private void Timer(object source, System.Timers.ElapsedEventArgs e)
        {
            tm.Enabled = false;
            try
            {
                ProcessExportPDF();
            }
            catch (Exception exp)
            {                
                WriteToLog(exp.ToString());
            }
            tm.Interval = EXPORT_NO_OF_MINUTES_TO_WAKE * 60000;
            tm.Enabled = true;            
        }

        private void ProcessExportPDF()
        {
            bool receiveMessage = true;
            MessageQueue msgQueue = null;
            try
            {
                msgQueue = new MessageQueue(EXPORT_PDF_QUEUE);
                msgQueue.Formatter = new ActiveXMessageFormatter();
                while (receiveMessage)
                {
                    try
                    {
                        System.Messaging.Message recvdMessage = msgQueue.Receive(new TimeSpan(0, 0, 5));
                        string exportPDF = (string)recvdMessage.Body;
                        if (exportPDF.IndexOf(";MAIL;") != -1)
                        {
                            bool flag = ProcessHTMLTOPDFMessage(exportPDF);
                            if (!flag)
                            {
                                SendLogMsgToQueue(exportPDF, false);
                            }
                        }
                    }
                    catch (MessageQueueException excp)
                    {
                        receiveMessage = false;
                        if (excp.MessageQueueErrorCode == MessageQueueErrorCode.IOTimeout)
                            WriteToLog("ProcessExportPDF - No message in queue");
                        else
                            WriteToLog("ProcessExportPDF - MSMQ Exception occured - " + excp.ToString());
                    }
                }
                if (msgQueue != null)
                    msgQueue.Close();
                return;
            }
            catch (Exception excp)
            {
                WriteToLog(excp.ToString());
                if (msgQueue != null)
                    msgQueue.Close();
                return;
            }
        }

        private bool SendLogMsgToQueue(string strMessage, bool exportMessageQueue)
        {
            WriteToLog("Start of SendLogMsgToQueue");
            MessageQueueTransaction msgTransaction = null;
            MessageQueue msgQueue = null;
            string pathName;
            try
            {
                System.Messaging.Message msg = new System.Messaging.Message();
                msg.Formatter = new ActiveXMessageFormatter();
                msg.Body = strMessage;
                if (exportMessageQueue == false)
                {
                    msg.Label = "Error Export Message";
                    pathName = EXPORT_PDF_ERROR_PRINT_QUEUE;
                }
                else
                {
                    msg.Label = "Event Notification";
                    pathName = EXPORT_PDF_QUEUE;
                }
                WriteToLog("SendLogMsgToQueue - Before opening the queue");
                msgQueue = new MessageQueue(pathName, false);
                msgTransaction = new MessageQueueTransaction();
                msgTransaction.Begin();
                msgQueue.Send(msg, msgTransaction);
                msgTransaction.Commit();
                WriteToLog("SendLogMsgToQueue - After Commit");
                if (msgQueue != null)
                    msgQueue.Close();
                WriteToLog("End of SendLogMsgToQueue");
                return true;
            }
            catch (Exception excp)
            {
                WriteToLog("SendLogMsgToQueue - Error - Inside Catch Block");
                WriteToLog(excp.ToString());
                if (msgQueue != null)
                    msgQueue.Close();
                if (msgTransaction != null)
                    msgTransaction.Abort();
                return false;
            }
        }

        /// <summary>
        /// Added CR#1602 for PDF Generation
        /// </summary>
        /// <param name="strMessage"></param>
        /// <returns></returns>

        private bool ProcessHTMLTOPDFMessage(string strMessage)
        {
            string strSubjectID = string.Empty;
            string strSiteID = string.Empty;
            string strDataFilesPath = string.Empty;
            string strContentURL = string.Empty;
            string snumCRFObjectID = string.Empty;
            bool blnResult = true;
            try
            {
                strMessage = strMessage.Replace("1200;EXPORT;", "");
                string[] arrMessageBody = strMessage.Split(';');
                strLoginID = arrMessageBody[0];
                strTrialName = arrMessageBody[1];
                string strSites = arrMessageBody[2];
                string strPrnOpt = arrMessageBody[3];
                string strDataOpt = arrMessageBody[4];
                string strVisitNum = arrMessageBody[5];
                string strDisplaySRE = arrMessageBody[6];
                string strSecID = arrMessageBody[7];
                string strNotesOpt = arrMessageBody[8];
                string strUTZ = arrMessageBody[9];
                string strTZDIFF = arrMessageBody[10];
                string strPrintSeq = arrMessageBody[12];
                string strAudit = arrMessageBody[13];
                string strCRFObjectIDs = arrMessageBody[14];
                CTAdmin objAdmin = new CTAdmin();
                string lstrFilePath = string.Empty;
                string strSubjects = string.Empty;
                strDataFilesPath = objAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                string lstrdefaultConfigFile = string.Empty;
                XmlDocument lxmlConfigFile = new XmlDocument();
                string strExecutionPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                string strBasePath = strExecutionPath.Remove(strExecutionPath.LastIndexOf('\\'));
                lstrdefaultConfigFile = strBasePath + @"\TrialConfigFiles\";
                if (File.Exists(lstrdefaultConfigFile + strTrialName + ".Config"))
                    lstrdefaultConfigFile = lstrdefaultConfigFile + strTrialName + ".Config";
                else
                    lstrdefaultConfigFile = lstrdefaultConfigFile + "Default.Config";
                lxmlConfigFile.Load(lstrdefaultConfigFile);
                XmlNode lobjXmlNode = lxmlConfigFile.SelectSingleNode("configuration/CodingRequestPath");

                if (lobjXmlNode != null)
                {
                    strAppServerIPpath = Convert.ToString(lobjXmlNode.InnerText).ToUpper();
                }
                CRFPrintPDF objCRFPrintPDF = new CRFPrintPDF();
                objCRFPrintPDF.CRFSubjectPrint(strTrialName, strLoginID, strSites, strCRFObjectIDs, strPrintSeq, strDataFilesPath, strAppServerIPpath);
                blnResult = true;
            }
            catch (Exception ExProcessHTMLTOPDFMessage)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExProcessHTMLTOPDFMessage);
                WriteToLog(ExProcessHTMLTOPDFMessage.ToString());
            }
            return blnResult;
        }

        private bool UpdateBulkPrintLog(string strTrialName, string strUserID, string strPrintSeq)
        {
            bool blnResult = true;
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "UPDATE BULKPRINTLOG SET STATUS=1,PRINTENDTIME=SYSDATE WHERE PRINTLOGID=" + strPrintSeq;
                }
                else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "UPDATE BULKPRINTLOG SET STATUS=1,PRINTENDTIME=GETDATE() WHERE PRINTLOGID=" + strPrintSeq;
                }                
                objDBHelper.ExecuteNonQuery(strSQL.ToString());
                blnResult = true;
            }
            catch (Exception ExUpdateBulkPrintLog)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExUpdateBulkPrintLog);
            }
          return blnResult;
        }

        private DataTable GetCRFObjectIDs(string strTrialName, string strSiteIDs, string pstrCRFObjectIDs)
        {
            DataTable dtblCRFs = null;
            string lstrSQL = string.Empty;
            try
            {
                if (pstrCRFObjectIDs == string.Empty)
                {
                    strSiteIDs = "'" + strSiteIDs + "'";
                    strSiteIDs = strSiteIDs.Replace(",", "','");
                    //string strSQL = "SELECT CRFOBJECTID, DECODE(SUBJECTID,NULL,SCREENINGID,SUBJECTID) SUBID,B.SITEIDENTIFIER,A.SUBJECTINITIALS,A.VERSIONID,B.SITETYPE FROM CRFDATA A, SITE B WHERE A.SITEID= B.SITEID ";
                    lstrSQL = "SELECT CRFOBJECTID, (CASE WHEN SUBJECTID IS NULL THEN NULL ELSE SCREENINGID END)AS SUBID,B.SITEIDENTIFIER,A.SUBJECTINITIALS,A.VERSIONID,B.SITETYPE FROM CRFDATA A,SITE B WHERE A.SITEID= B.SITEID ";
                    if (strSiteIDs.Replace("'", "") != "-10000")
                        lstrSQL += " AND B.SITEID IN (" + strSiteIDs + ")";
                }
                else
                {
                    lstrSQL = "SELECT CRFOBJECTID, (CASE WHEN SUBJECTID IS NULL THEN NULL ELSE SCREENINGID END)AS SUBID,B.SITEIDENTIFIER,A.SUBJECTINITIALS,A.VERSIONID,B.SITETYPE FROM CRFDATA A,SITE B WHERE A.SITEID= B.SITEID ";
                    lstrSQL += "AND CRFOBJECTID IN (" + pstrCRFObjectIDs + ")";
                }
                DBHelper objDBHelper = new DBHelper(strTrialName);
                dtblCRFs = new DataTable();
                dtblCRFs = objDBHelper.FillDataTable(lstrSQL.ToString());                
            }
            catch (Exception ExGetCRFObjectIDs)
            {
                AccLogHandler.LogException(strTrialName, ExGetCRFObjectIDs);
            }
            finally
            {
            }
            return dtblCRFs;
        }

        public void SendMail(string strTrialName, string strLoginID, string strSites, string pstrSubjects)
        {
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strSubjectMessage = string.Empty;
            StringBuilder strMessage = new StringBuilder();
            try
            {
                Mail objMail = new Mail();
                strSubjectMessage = "Requested Print files.";

                strMessage.Append("<HTML><BODY>");
                strMessage.Append("<B>");
                strMessage.Append("The requested print files are available in the below path.");
                strMessage.Append("</B><br>");
                strMessage.Append("<A href='#'>AcceliantDataFiles/" + strTrialName + "/PrintQueue/SITEID/</A>");
                strMessage.Append("<br><br>");
                strMessage.Append("<B>Selected site(s):</B><BR>");
                if (strSites == "-10000")
                    strMessage.Append("ALL");
                else
                    strMessage.Append(strSites);
                strMessage.Append("</BODY></HTML>");

                //Sending mail
                objMail.SendMailFromCTForms("1000", strTrialName, strLoginID, strLoginID, strSubjectMessage, strMessage.ToString(), strUTCDateTime);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        private void WriteToLog(string logMessage)
        {

            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText("D:\\LogFiles\\PrintService.txt");
                logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), logMessage);
                logStreamWriter.Close();
            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }

        }
    }
}
