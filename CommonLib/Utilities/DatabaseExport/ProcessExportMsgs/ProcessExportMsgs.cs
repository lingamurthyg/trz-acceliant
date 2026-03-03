using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.ServiceProcess;
using System.Timers;
using System.Messaging;
using System.IO;
using Acceliant.DatabaseExport;
using Acceliant.EventHandler;

namespace Acceliant.ProcessExportMsgs
{
    public class ProcessExportMsgs : System.ServiceProcess.ServiceBase
    {
        private System.ComponentModel.Container components = null;
        const int EXPORT_NO_OF_MINUTES_TO_WAKE = 1;
        const string EXPORT_EVENT_QUEUE = ".\\private$\\ct_exportqueue";
        const string EXPORT_ERROR_EVENT_QUEUE = ".\\private$\\ct_errorexportqueue";
        System.Timers.Timer tm;


        public ProcessExportMsgs()
        {
            // This call is required by the Windows.Forms Component Designer.
            InitializeComponent();
            // TODO: Add any initialization after the InitComponent call
        }


        static void Main()
        {
            System.ServiceProcess.ServiceBase[] ServicesToRun;
            ServicesToRun = new System.ServiceProcess.ServiceBase[] { new ProcessExportMsgs() };
            System.ServiceProcess.ServiceBase.Run(ServicesToRun);
        }


        private void InitializeComponent()
        {
            // 
            // ProcessExportMsgs
            // 
            this.ServiceName = "ProcessExportMsgs";

        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }


        protected override void OnStart(string[] args)
        {
            WriteToLog("Start of OnStart");
            tm = new System.Timers.Timer();
            tm.Elapsed += new System.Timers.ElapsedEventHandler(Timer);
            tm.Interval = EXPORT_NO_OF_MINUTES_TO_WAKE * 100;
            tm.Enabled = true;
        }


        /// Stop this service.	
        protected override void OnStop()
        {
            // TODO: Add code here to perform any tear-down necessary to stop your service.
            WriteToLog("Inside OnStop");
        }


        private void Timer(object source, System.Timers.ElapsedEventArgs e)
        {
            WriteToLog("Start of Timer");
            tm.Enabled = false;
            try
            {
                ProcessExportMessages();
            }
            catch (Exception excp)
            {
                WriteToLog("Timer - Error - Inside Catch Block");
                WriteToLog(excp.ToString());
            }
            tm.Interval = EXPORT_NO_OF_MINUTES_TO_WAKE * 60000;
            tm.Enabled = true;
            WriteToLog("End of Timer");
        }


        private void ProcessExportMessages()
        {
            WriteToLog("Start of ProcessExportMsgs");
            bool receiveMessage = true;
            MessageQueue msgQueue = null;
            try
            {
                CheckErrorMessage();
                msgQueue = new MessageQueue(EXPORT_EVENT_QUEUE);
                msgQueue.Formatter = new ActiveXMessageFormatter();
                WriteToLog("ProcessExportMsgs - Before While Loop");
                while (receiveMessage)
                {
                    WriteToLog("ProcessExportMsgs - Before Try Block");
                    try
                    {
                        System.Messaging.Message recvdMessage = msgQueue.Receive(new TimeSpan(0, 0, 5));
                        string exportMessage = (string)recvdMessage.Body;
                        WriteToLog("Received Message " + exportMessage);
                        bool flag = ProcessSingleMessage(exportMessage);
                        WriteToLog("ProcessExportMsgs - ProcessSingleMessage returned " + flag.ToString());
                        if (!flag)
                        {
                            SendLogMsgToQueue(exportMessage, false);
                        }
                    }
                    catch (MessageQueueException excp)
                    {
                        receiveMessage = false;
                        if (excp.MessageQueueErrorCode == MessageQueueErrorCode.IOTimeout)
                            WriteToLog("ProcessExportMsgs - No message in queue");
                        else
                            WriteToLog("ProcessExportMsgs - MSMQ Exception occured - " + excp.ToString());
                    }
                }
                WriteToLog("ProcessExportMsgs - After While Loop");
                if (msgQueue != null)
                    msgQueue.Close();
                return;
            }
            catch (Exception excp)
            {
                WriteToLog("ProcessExportMsgs - Error - Inside Catch Block");
                WriteToLog(excp.ToString());
                if (msgQueue != null)
                    msgQueue.Close();
                return;
            }
        }


        private bool ProcessSingleMessage(string strMessage)
        {
            try
            {

                WriteToLog("Start of ProcessSingleMessage");
                strMessage = strMessage.Replace("1800;EXPORT;", "");
                string[] arrMessageBody = strMessage.Split(';');
                string strLoginID = arrMessageBody[0];
                string strTrialName = arrMessageBody[1];
                string strSectionIds = arrMessageBody[2];
                string strSectionNames = arrMessageBody[3];
                string strFormatType = arrMessageBody[4];
                string strSiteIDs = arrMessageBody[5];
                string strSubjectIDs = arrMessageBody[6];
                string strFileType = arrMessageBody[7].ToUpper();
                bool blnSplitSreMre = arrMessageBody[8] == "1" ? true : false;
                bool blnCompressFlag = arrMessageBody[9] == "1" ? true : false;
                string strCodelistType = arrMessageBody[10];
                string lstrVisitIds = arrMessageBody[11];
                string lstrVisitNames = arrMessageBody[12];

                //LOGINID;TRIALNAME;SECTIONIDS;SECTIONNAMES;FORMATTYPE;SITEIDS;SUBJECTIDS;FILETYPE;SPLITMRESRE;COMPRESS
                //1800;EXPORT;prab1;TRIAL3;1;DEMOGRAPHY;0;N/A;N/A;xls;0;0
                if (strFileType == "SAS")
                    strFileType = "XPT";

                if (strFileType == "CDISC")
                    strFileType = "XML";

                DatabaseExportCommon objDBExportCommon = new DatabaseExportCommon();
                DataSet dtSet1 = new DataSet();
                DataSet dtSet2 = new DataSet();
                bool status = objDBExportCommon.ExportDataToFile(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strSectionIds, strSectionNames, blnSplitSreMre, blnCompressFlag, strFileType, strCodelistType, lstrVisitIds, lstrVisitNames);
                WriteToLog("ProcessSingleMessage - After Calling mf_ExportDataToFile");
                if (status == true)
                    LogNonCRFMessage(strTrialName, strSiteIDs, strSubjectIDs, strSectionNames, strLoginID, strFormatType);
                return status;
            }
            catch (Exception excp)
            {
                WriteToLog("ProcessSingleMessage - Error - Inside Catch Block 2");
                WriteToLog(excp.ToString());
            }
            return false;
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
                    pathName = EXPORT_ERROR_EVENT_QUEUE;
                }
                else
                {
                    msg.Label = "Event Notification";
                    pathName = EXPORT_EVENT_QUEUE;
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


        private void CheckErrorMessage()
        {
            WriteToLog("Start of CheckErrorMessage");
            bool receiveMessage = true;
            MessageQueue msgQueue = null;
            try
            {
                msgQueue = new MessageQueue(EXPORT_ERROR_EVENT_QUEUE, false);
                msgQueue.Formatter = new ActiveXMessageFormatter();

                while (receiveMessage)
                {
                    try
                    {
                        System.Messaging.Message myMessage = msgQueue.Receive(new TimeSpan(0, 0, 0));
                        SendLogMsgToQueue((string)myMessage.Body, true);
                        return;
                    }
                    catch (MessageQueueException e)
                    {
                        if (e.MessageQueueErrorCode == MessageQueueErrorCode.IOTimeout)
                        {
                            receiveMessage = false;
                            WriteToLog("CheckErrorMessage - No more messages in Queue");
                            if (msgQueue != null)
                                msgQueue.Close();
                            return;
                        }
                    }
                }
            }
            catch (Exception excp)
            {
                WriteToLog("CheckErrorMessage - Error - Inside Catch Block");
                WriteToLog(excp.ToString());
                if (msgQueue != null)
                    msgQueue.Close();
                return;
            }
            return;
        }


        private void LogNonCRFMessage(string TrialName, string SiteID, string SubjectID, string SectionNames, string loginID, string FormatType)
        {
            WriteToLog("Start of LogNonCRFMessage");
            EventNotifier objEventNotifier = null;
            try
            {
                string strLogMessage = "System has exported file requested by loginid ";
                strLogMessage = strLogMessage + loginID;
                strLogMessage = strLogMessage + " . Selected table name(s) are \'";
                strLogMessage = strLogMessage + SectionNames;
                strLogMessage = strLogMessage + "\'. Selected Format is ";
                if (FormatType == "0")
                    strLogMessage = strLogMessage + "Label ";
                else
                    if (FormatType == "1")
                        strLogMessage = strLogMessage + "Field ";

                strLogMessage = strLogMessage + ". Selected Filters are SiteID = ";
                strLogMessage = strLogMessage + SiteID;
                strLogMessage = strLogMessage + " and SubjectID = ";
                strLogMessage = strLogMessage + SubjectID;
                WriteToLog("Log Message is " + strLogMessage);
                objEventNotifier = new EventNotifier();
                //LogMsg.mf_LogNonCRFMessage(TrialName, loginID, System.DateTime.Now.ToString("MMddyyyyhhmmss"), "Add", "Database", "N/A", strLogMessage, "S");
                objEventNotifier.LogNonCRFMessage(TrialName, "Database", "S", loginID, System.DateTime.Now.ToString("MMddyyyyhhmmss"), "Add", "N/A", strLogMessage, QueueName.AuditLogQueue);
                WriteToLog("End of LogNonCRFMessage");
                return;
            }
            catch (Exception excp)
            {
                WriteToLog("LogNonCRFMessage - Error - Inside Catch Block");
                WriteToLog(excp.ToString());
                return;
            }
        }
        private void WriteToLog(string logMessage)
        {
            /*try
            {
                StreamWriter SW;
                SW=File.AppendText("C:\\MessageLog.Log");
                SW.WriteLine(System.DateTime.Now.ToString("MM-dd-yyyy hh:mm:ss") + " " + logMessage);
                SW.Close();			
            }
            catch(Exception){}		*/
        }

    }
}
