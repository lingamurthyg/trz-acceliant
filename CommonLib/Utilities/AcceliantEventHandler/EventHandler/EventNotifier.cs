/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : AcceliantEventHandler
File Name : EventNotifier.cs
Type : Event posting to Message queue
Description : This class helps to communicate with Message queue.
Author : Prabhakaran.K
Copyright : Trianz
Current Version : 1.0
Created on : 04-Sep-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         04-Sep-2012     Trianz          Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Messaging;
using Acceliant.LogHandler;
using Acceliant.DataHandler;

namespace Acceliant.EventHandler
{
    public class EventNotifier
    {
        public void LogNonCRFMessage(string pstrTrialName, string pstrComponentName, string pstrMessageType, string pstrLoginID, string pstrTimeStamp, string pstrEventType, string pstrIdentityID, string pstrLogMessage, Enum penumQueue)
        {
            string strQueueMessage = pstrTrialName+";"+pstrComponentName+";"+pstrMessageType+";"+pstrLoginID+";"+pstrTimeStamp+";"+pstrEventType+";"+pstrIdentityID+";"+pstrLogMessage;
            PostMessage(pstrTrialName,penumQueue,strQueueMessage);
        }
        public bool PostMessage(string strTrialName, Enum QueueName ,string strQueueMessage)
        {
            //AuditLog : TRIALNAME;COMPONENTNAME;MESSAGETYPE;LOGINID;TIMESTAMP;EVENTTYPE;IDENTITYID;LOGMESSAGE;
            return ProcessMessage(strTrialName, QueueName.ToString(), strQueueMessage, 1);
        }

        private bool PostMessage(string strTrialName, string strQueueName, string strQueueMessage)
        {
            return ProcessMessage(strTrialName, strQueueName, strQueueMessage, 2);
        }

        private bool ProcessMessage(string strTrialName, string strQueueName, string strQueueMessage, int flag)
        {
            MessageQueueTransaction msgTransaction = null;
            try
            {
                MessageQueue objMsgQueue = null;
                string strQueueServerName = string.Empty;
                if (strQueueName.ToUpper() == "LOGQUEUE")
                    strQueueServerName = System.Environment.MachineName;
                else
                    GetQueueServerName(strTrialName, ref strQueueServerName);
                string strQueuePath = "FormatName:DIRECT=OS:" + strQueueServerName + "\\Private$\\";
                //string strQueuePath = ".\\Private$\\";
                if (flag == 1)
                {
                    switch (strQueueName.ToUpper())
                    {
                        case "AUDITLOGQUEUE":
                            strQueuePath += "AuditLogQueue";
                            break;
                        case "EVENTQUEUE":
                            strQueuePath += "ct_eventqueue";
                            break;
                        case "PRINTQUEUE":
                            strQueuePath += "ct_printqueue";
                            break;
                        case "LOGQUEUE":
                            strQueuePath += "ct_logqueue";
                            break;
                        case "EXPORTQUEUE":
                            strQueuePath += "ct_exportqueue";
                            break;
                        case "FAXQUEUE":
                            strQueuePath += "ct_faxqueue";
                            break;
                        case "AUDITLOGERRORQUEUE":
                            strQueuePath += "AuditLogErrorQueue";
                            break;
                        case "EVENTERRORQUEUE":
                            strQueuePath += "ct_erroreventqueue";
                            break;
                        case "PRINTERRORQUEUE":
                            strQueuePath += "ct_errorprintqueue";
                            break;
                        case "LOGERRORQUEUE":
                            strQueuePath += "ct_errorlogqueue";
                            break;
                        case "EXPORTERRORQUEUE":
                            strQueuePath += "ct_errorexportqueue";
                            break;
                        case "FAXERRORQUEUE":
                            strQueuePath += "ct_errorfaxqueue";
                            break;
                    }
                }
                else if(flag == 2)
                {
                    strQueuePath += strQueueName;
                }
                Message msgToPost = new Message();
                msgToPost.Formatter = new ActiveXMessageFormatter();
                msgToPost.Body = strQueueMessage;
                msgToPost.Label = "Message";
                objMsgQueue = new MessageQueue(strQueuePath, QueueAccessMode.Send);
                msgTransaction = new MessageQueueTransaction();
                msgTransaction.Begin();
                objMsgQueue.Send(msgToPost, msgTransaction);
                msgTransaction.Commit();
                return true;
            }
            catch (Exception objEx)
            {
                AccLogHandler.LogException(strTrialName, objEx);
                if (msgTransaction != null && msgTransaction.Status != MessageQueueTransactionStatus.Committed)
                    msgTransaction.Abort();
                return false;
            }
        }

        private void GetQueueServerName(string strTrialName,ref string strQueueServerName)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper();
                strQueueServerName =  Convert.ToString(objDBHelper.ExecuteScalar(" SELECT A.KEYVALUE FROM CTQUEUEMGMTSYSTEM A, CTTRIALS B WHERE " +
                                                                " A.KEYNAME = 'QUEUEPATH' AND B.TRIALNAME = '"+strTrialName+"'"+
                                                                " AND A.TRIALID = B.TRIALID"));
                objDBHelper = null;
            }
            catch (Exception objEx) {
                AccLogHandler.LogException(strTrialName, objEx);
            }

        }

       
    } 
    public enum QueueName
        {
            AuditLogQueue = 1,
            EventQueue = 2,
            PrintQueue = 3,
            LogQueue = 4,
            ExportQueue = 5,
            FaxQueue = 6,
            AuditLogErrorQueue = 7,
            EventErrorQueue = 8,
            PrintErrorQueue = 9,
            LogErrorQueue = 10,
            ExportErrorQueue = 11,
            FaxErrorQueue = 12
        };
}
