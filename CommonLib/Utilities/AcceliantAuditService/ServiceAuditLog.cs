/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant DataAccessLayer
File Name : DataAdapterManager.cs
Type : DBLayer Object
Description : 
Author : Satya Bhushana Reddy Alla
Copyright : Trianz
Current Version : 1.0.0.0
Created on : 6-Sep-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version         Date            Author                      Change Description
1.0.0.0         6-Sep-2012      Satya Bhushana Reddy Alla   Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.ServiceProcess;
using System.IO;
using System.Timers;
using System.Messaging;
using System.Data.Odbc;
using System.Xml;
using Acceliant.DataHandler;
using Acceliant.LogHandler;


namespace Acceliant.AcceliantAuditService
{
	public partial class AcceliantNonCrfAuditLog : System.ServiceProcess.ServiceBase
	{
		/// <summary> 
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;
		
		Timer timer = new Timer();
		
		private string strQueuePath;

        public AcceliantNonCrfAuditLog()
		{
			InitializeComponent();
		}

		// The main entry point for the process
		static void Main()
		{
			System.ServiceProcess.ServiceBase[] ServicesToRun;
            ServicesToRun = new System.ServiceProcess.ServiceBase[] { new AcceliantNonCrfAuditLog() };
			System.ServiceProcess.ServiceBase.Run(ServicesToRun);
		}

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			this.ServiceName = "AcceliantAuditService";
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		/// <summary>
		/// Set things in motion so your service can do its work.
		/// </summary>
		protected override void OnStart(string[] args)
		{
			// TODO: Add code here to start your service.
            //Call the Reading Message Queue for Audit Log Service based onthe ScheduledConfig xml. bvelu, 4th,June,2013.
            XmlDocument xmldoc = new XmlDocument();
            string strDataFileName = (Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)) + "\\SchedulerConfig.Config";
            xmldoc.Load(strDataFileName);

            XmlNode AuditLogServiceNode = xmldoc.SelectSingleNode("//configuration//servicesettings//AuditLogService");
            if (AuditLogServiceNode != null)
            {
                string strNodeName = AuditLogServiceNode.Name.ToString();
                string strStatus = AuditLogServiceNode.ChildNodes[0].InnerText.ToString();
                string strTimerValue = AuditLogServiceNode.ChildNodes[1].InnerText.ToString();
                if (strStatus == "On")
                {
                    int intTimerValue = Convert.ToInt32(strTimerValue.ToString());
                    timer.Elapsed += new ElapsedEventHandler(onElapsedTime);
                    timer.Interval = intTimerValue * 60 * 1000;
                    timer.Enabled = true;
                }
            }
		}
 
		/// <summary>
		/// Stop this service.
		/// </summary>
		protected override void OnStop()
		{
			timer.Enabled = false;
		}

        private void WriteLog(string strMessage)
        {
            try
            {
                StreamWriter strmWriter = new StreamWriter("D:\\LogFiles\\ServiceAudigService.log", true);
                strmWriter.WriteLine(DateTime.Now.ToString() + " : " + strMessage);
                strmWriter.Flush();
                strmWriter.Close();
            }
            catch (Exception exGeneral)
            {
                AccLogHandler.LogException("", exGeneral);
            }
        }

		private void onElapsedTime(object source, ElapsedEventArgs e)
		{
			ReadMessages();
		}

		/// <summary>
		/// Read messages from Auditlog queue
		/// </summary>
		private void ReadMessages()
		{
			int intMsgCount = 0;
			//System.Threading.Thread.CurrentThread.Name
			string strMessageBody = "";
			string strLoginid = "";
			string strTimeStamp = "";
			string strEventType = "";
			string strComponentName = "";
			string strIdentityID = "";
			string strLogContext = "";
			string strMessageType = "";
			string strTrialName = "";
			string strMsgId = "";
			string strArrivedTime;
			
			DataTable tableMsgs = new DataTable("MESSAGES");
			DataColumn column1 = new DataColumn("TRIALNAME");
			DataColumn column2 = new DataColumn("QUERY");
			tableMsgs.Columns.Add(column1);
			tableMsgs.Columns.Add(column2);
            MessageQueueTransaction msgTransaction = null;
			DataRow newRow;
			try
			{
               
				strQueuePath = System.Environment.MachineName;
                msgTransaction = new MessageQueueTransaction();
                msgTransaction.Begin();
				MessageQueue msmq = new MessageQueue("FormatName:DIRECT=OS:" + strQueuePath + @"\private$\auditlogqueue", QueueAccessMode.Receive);
                MessageEnumerator messageEnum = msmq.GetMessageEnumerator2();
				
				msmq.MessageReadPropertyFilter.AppSpecific = true;
				msmq.MessageReadPropertyFilter.ArrivedTime = true;
				msmq.Formatter = new ActiveXMessageFormatter();
                int nNoOfItems = 0;
                while (messageEnum.MoveNext())
                {
                    //Trial2;Adminstration;S;;06-10-2013 05:05:53;Login;;Login Success
                    strMsgId = messageEnum.Current.Id;
                    strMessageBody = messageEnum.Current.Body.ToString();
                    string[] arrMsgDetails = strMessageBody.Split(';');
                    strTrialName = arrMsgDetails[0].ToString().Replace("'", "''");
                    strComponentName = arrMsgDetails[1].ToString().Replace("'", "''");
                    strMessageType = arrMsgDetails[2].ToString().Replace("'", "''");
                    strLoginid = arrMsgDetails[3].ToString().Replace("'", "''");
                    if (strLoginid == "")
                        strLoginid = "System";
                    strTimeStamp = arrMsgDetails[4].ToString().Replace("'", "''");
                    strEventType = arrMsgDetails[5].ToString().Replace("'", "''");
                    
                    strIdentityID = arrMsgDetails[6].ToString().Replace("'", "''");
                    if (strIdentityID == "")
                        strIdentityID = "System";

                    strLogContext = arrMsgDetails[7].ToString().Replace("'", "''");

                    if (strLogContext.Length > 2000)
                    {
                        strLogContext = strLogContext.Substring(0, 2000);
                    }
                    
                    strArrivedTime = messageEnum.Current.ArrivedTime.ToShortDateString() + " " + messageEnum.Current.ArrivedTime.Hour.ToString() + ":" + messageEnum.Current.ArrivedTime.Minute.ToString() + ":" + messageEnum.Current.ArrivedTime.Second.ToString();
                    string strSubLogContext = "";
                    string strSQL = "";
                    while (strLogContext.Length > 2000)
                    {
                        strSubLogContext = strLogContext.Substring(0, 2000);
                        strLogContext = strLogContext.Remove(0, 2000);
                        strSQL = "INSERT INTO CTAUDITLOG " +
                            "(TRIALNAME, WHOLOGINID, WHENTIMESTAMP, " +
                            "TYPEOFEVENT, COMPONENTNAME, IDENTITYID, " +
                            "WHATLOGCONTEXT, MESSAGETYPE, LOGGEDTIMESTAMP) VALUES ";
                        if (Configuration.DefaultConnection == "ORACLE")
                        {
                            strSQL += "('" + strTrialName + "', '" + strLoginid + "', TO_DATE('" + strTimeStamp + "', 'MM-DD-YYYY HH24:MI:SS'), " +
                                "'" + strEventType + "', '" + strComponentName + "', '" + strIdentityID + "', " +
                                "'" + strSubLogContext + "', '" + strMessageType + "', TO_DATE('" + strArrivedTime + "', 'MM-DD-YYYY HH24:MI:SS'))";
                        }
                        else
                        {
                            strSQL += "('" + strTrialName + "', '" + strLoginid + "', CONVERT(DATETIME,'" + strTimeStamp + "', 110), " +
                                "'" + strEventType + "', '" + strComponentName + "', '" + strIdentityID + "', " +
                                "'" + strSubLogContext + "', '" + strMessageType + "', CONVERT(DATETIME,'" + strArrivedTime + "', 110))";
                        }
                    }
                    if (strLogContext.Length > 0)
                    {
                        strSubLogContext = strLogContext;
                        strSQL = "INSERT INTO CTAUDITLOG " +
                            "(TRIALNAME, WHOLOGINID, WHENTIMESTAMP, " +
                            "TYPEOFEVENT, COMPONENTNAME, IDENTITYID, " +
                            "WHATLOGCONTEXT, MESSAGETYPE, LOGGEDTIMESTAMP) VALUES ";
                        if (Configuration.DefaultConnection == "ORACLE")
                        {
                            strSQL += "('" + strTrialName + "', '" + strLoginid + "', TO_DATE('" + strTimeStamp + "', 'MM-DD-YYYY HH24:MI:SS'), " +
                            "'" + strEventType + "', '" + strComponentName + "', '" + strIdentityID + "', " +
                            "'" + strSubLogContext + "', '" + strMessageType + "', TO_DATE('" + strArrivedTime + "', 'MM-DD-YYYY HH24:MI:SS'))";
                        }
                        else
                        {
                            strSQL += "('" + strTrialName + "', '" + strLoginid + "', CONVERT(DATETIME,'" + strTimeStamp + "', 110), " +
                            "'" + strEventType + "', '" + strComponentName + "', '" + strIdentityID + "', " +
                            "'" + strSubLogContext + "', '" + strMessageType + "', CONVERT(DATETIME,'" + strArrivedTime + "', 110))";
                        }
                    }
                    newRow = tableMsgs.NewRow();
                    newRow["TRIALNAME"] = strTrialName;
                    newRow["QUERY"] = strSQL;
                    tableMsgs.Rows.Add(newRow);
                    msmq.ReceiveById(strMsgId);
                    ++intMsgCount;
                    if (intMsgCount >= 200)
                    {
                        break;
                    }
                    nNoOfItems++;
                }

                msmq.Close();
                msgTransaction.Commit();
                msgTransaction = null;
				if (tableMsgs.Rows.Count > 0)
				{
					DataView dvMessages = new DataView(tableMsgs);
					dvMessages.Sort = "TRIALNAME";
					string strInsertMsg = InsertMessage(dvMessages);
				}

			}
			catch (Exception exp)
			{
                AccLogHandler.LogException(strTrialName, exp);
                if (msgTransaction != null && msgTransaction.Status != MessageQueueTransactionStatus.Committed)
                {
                    msgTransaction.Abort();
                }
			}
			
		}
		private string InsertMessage(DataView dvMessages)
		{
            string strTrialName = "";
			try
			{
                DataHandler.DBHelper objDBOpns = null;
				for (int intIndex = 0; intIndex < dvMessages.Count; ++intIndex)
				{
                    if (strTrialName == "" || strTrialName != dvMessages[intIndex]["TRIALNAME"].ToString())
					{
                        objDBOpns = null;
						strTrialName = dvMessages[intIndex]["TRIALNAME"].ToString();
                        objDBOpns = new DBHelper(strTrialName, SchemaName.LOG);
					}
					string strSQL = dvMessages[intIndex]["QUERY"].ToString();
                    try
                    {
                        int intRecInsert = objDBOpns.ExecuteNonQuery(strSQL);
                    }
                    catch (DataException InsertException)
                    {
                        AccLogHandler.LogException(strTrialName, InsertException);
                    }
                    catch (Exception exp)
                    {
                        AccLogHandler.LogException(strTrialName, exp);
                    }
				}
			}
			catch (Exception exp)
			{
				dvMessages.Dispose();
                AccLogHandler.LogException(strTrialName, exp);
				return "error";
			}
			dvMessages.Dispose();
			return "success";
		}
	}
}
