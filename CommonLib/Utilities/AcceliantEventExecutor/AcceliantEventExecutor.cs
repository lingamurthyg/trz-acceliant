//#define DEBUG2
//#define DEBUG

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Messaging;
using System.Timers;
using System.Threading;
using Acceliant.CoreLibrary; // for mails
using Acceliant.LogHandler;
using Acceliant.EditChecks;
using System.Configuration;
using System.IO;


namespace Acceliant.EventExecutor
{
    public partial class AcceliantEventExecutor : ServiceBase
    {
        public const string mstrTrialName = "Sanity1";
        public const int THREAD_COUNT = 2; // min  thread count should be 2, 1 for process msmq messages, 2 for error queue messages
        public const int EDITCHECKS = 1000;
        public const int SSMAIL5 = 1400;
        public bool mblnTranSupported = true;

        static readonly object mobjLock4Log = new object();
        //public const string EVENT _QUEUE = @".\private$\CT_EventQueue";
        //public const string EVENT_ERROR _QUEUE = ".\\private$\\CT_ErrorEventQueue";
        //public const string EVENT _QUEUE = @"FormatName:Direct=TCP:172.16.50.45\private$\CT_EventQueue";
        //public const string EVENT _QUEUE = "FormatName:DIRECT=OS:ACCELIANTDEVAP4\\Private$\\ct_eventqueue";

        // for debugging.
        //public const string EVENT _QUEUE = "FormatName:DIRECT=OS:tri04acd02\\Private$\\ct_eventqueue"; //auditlogqueue
        //public const string EVENT_ERROR _QUEUE = "FormatName:DIRECT=OS:tri04acd02\\Private$\\ct_erroreventqueue";

        // for Release
        //#if DEBUG
//        public const string EVENT_ERROR_QUEUE = "FormatName:DIRECT=OS:tri04acd02\\Private$\\ct_eventqueue";
//        public const string EVENT_QUEUE = "FormatName:DIRECT=OS:tri04acd02\\Private$\\ct_eventqueue2"; //auditlogqueue
//#else
        public const string EVENT_QUEUE = ".\\private$\\ct_eventqueue"; //auditlogqueue
        public const string EVENT_ERROR_QUEUE = ".\\private$\\ct_erroreventqueue";
//#endif
        public const string EVENT_QUEUE_LABEL = "CT_Event Queue";
        public const string EVENT_ERROR_QUEUE_LABEL = "CT_ErrorEvent Queue";
        public const string EVENT_ERROR_MSG_LABEL = "Event Notification";

        static readonly object sobjLockRecv = new object();
        MessageQueue[] mMsmqRecv = new MessageQueue[2];
        System.Timers.Timer mTimer = new System.Timers.Timer();
        CancellationTokenSource mcancelSource = new CancellationTokenSource();
        CancellationToken mcancelToken;

        MessageQueueTransaction[] mMsmqTransaction = null;
        Message[] mMsmqMsg = null;
        Thread[] mWorkerThreads = null;

        // Initializes a new instance of the class, and sets all the properties to their initial values.
        public AcceliantEventExecutor()
        {
            InitializeComponent();
        }

        // Indicate what actions should be taken when your service starts running. You must write code in this procedure for your service to perform useful work.
        protected override void OnStart(string[] args)
        {
            // mMsmq Recv.DefaultPropertiesToSend.Recoverable = true;
            // mMsmq Recv.Send("This message will be marked as Recoverable");
            // mMsmq Recv.Close();
            mcancelToken = mcancelSource.Token;
            mTimer.Elapsed += new ElapsedEventHandler(onElapsedTime);
            mTimer.Interval = 3000; //000 30000
            mTimer.Enabled = true;
        }

        public void OnStart2()
        {
            onElapsedTime(null, null);
        }


        // Indicate what should happen when your service stops running.
        protected override void OnStop()
        {
            mcancelSource.Cancel();
        }

        protected static int Convert2Int(object oVal, int iDefVal)
        {
            try
            {
                if (oVal == DBNull.Value)
                    return iDefVal;

                if (oVal == null)
                    return iDefVal;

                string strVal = oVal.ToString();
                if (strVal.Length < 1)
                    return iDefVal;

                return Convert.ToInt32(oVal);
            }
            catch (Exception)
            {
                return iDefVal;
            }
        }

        // Occurs when the interval elapses for Timer.
        private void onElapsedTime(object source, ElapsedEventArgs e)
        {
            mTimer.Enabled = false;

            mMsmqRecv[0] = new MessageQueue(EVENT_ERROR_QUEUE, QueueAccessMode.Receive); //Dedicated for error messages
            mMsmqRecv[0].Formatter = new ActiveXMessageFormatter();

            mMsmqRecv[1] = new MessageQueue(EVENT_QUEUE, QueueAccessMode.Receive); // Dedicated for editchecks and mails
            mMsmqRecv[1].Formatter = new ActiveXMessageFormatter();

            // read the thread count from the App.Config file
            AppSettingsReader lObjAppSet = new AppSettingsReader();
            int lintThreadCnt = THREAD_COUNT; // default value
            try
            {
#if DEBUG
                WriteToLog(mstrTrialName, "Info:Before Calling lObjAppSet.GetValue at service start.");
#endif
                object objVal = lObjAppSet.GetValue("EventExecutorThreadCount", Type.GetType("System.Int32"));
#if DEBUG
                WriteToLog(mstrTrialName, "Info:After Calling lObjAppSet.GetValue at service start.");
#endif
                if (objVal != null)
                {
                    lintThreadCnt = Convert2Int(objVal, THREAD_COUNT);
                    //int.TryParse(objVal.ToString(), out lintThreadCnt);
                }
            }
            catch (Exception exp)
            {
                WriteToLog(mstrTrialName, exp);
                lintThreadCnt = THREAD_COUNT;  // default value
            }

            // additional validation
            if (lintThreadCnt < THREAD_COUNT)
                lintThreadCnt = THREAD_COUNT;

            if (mMsmqTransaction == null)
            {
#if DEBUG
                WriteToLog(mstrTrialName, "Info:Before mMsmqTransaction == null");
#endif
                mMsmqTransaction = new MessageQueueTransaction[lintThreadCnt];
                mMsmqMsg = new Message[lintThreadCnt];
                mWorkerThreads = new Thread[lintThreadCnt];
#if DEBUG
                WriteToLog(mstrTrialName, "Info:After mMsmqTransaction == null");
                WriteToLog(mstrTrialName, "Total theads started:" + mMsmqTransaction.Length.ToString());
#endif
            }

            //create theads
            for (int i = 0; i < mMsmqTransaction.Length; i++)
            {
                int temp = i;
                mMsmqTransaction[i] = new MessageQueueTransaction();
                // Initializes a new instance of the System.Threading.Thread class.
                mWorkerThreads[i] = new Thread(() => ThreadStartProcessMsmqMsg(temp));
                mWorkerThreads[i].Start();
            }
        }

        // Method to Process rule by calling editchecks as per ruleinfo.
        private bool ProcessRule(string[] parrstrRuleInfo)
        {
           // Thread.Sleep(4000);
            string lstrTrailName = parrstrRuleInfo[3];
            if (parrstrRuleInfo.Length < 5)
                return false;
            try
            {
                long llngObjectID = long.Parse(parrstrRuleInfo[2]);
                long llngVisitID = long.Parse(parrstrRuleInfo[4]);
                long llngSectionID = long.Parse(parrstrRuleInfo[5]);
                long llngQueryID = 0;
                long llngFlag = 0;

                string lstrFields = "";
                if (parrstrRuleInfo.Length > 6)
                {
                    if (parrstrRuleInfo[6].Length > 0 && parrstrRuleInfo[6].CompareTo("0") != 0)
                        lstrFields = parrstrRuleInfo[6];
                }

                if (parrstrRuleInfo.Length > 7)
                {
                    if (parrstrRuleInfo[7].Length > 0)
                        llngFlag = long.Parse(parrstrRuleInfo[7]);
                }

                if (parrstrRuleInfo.Length > 8)
                {
                    if (parrstrRuleInfo[8].Length > 0)
                        llngQueryID = long.Parse(parrstrRuleInfo[8]);
                }

                // IProcessRulesPtr	pProcessRules(__uuidof(ProcessRules));
                Acceliant.EditChecks.ProcessRule lobjProcessRule = new ProcessRule();
                for (int idx = 0; idx < 5; idx++)
                {
                    try
                    {
                        //HRESULT hr = pProcessRules->ProcessRule(llngObjectID, llngVisitID, llngSectionID, m_TrialName.m_str, lstrFields.m_str, llngFlag, llngQueryID);
#if DEBUG
                        WriteToLog(mstrTrialName, "Info:Before ProcessRuleForSREMRE");
#endif
                        long llngRetVal = lobjProcessRule.ProcessRuleForSREMRE(llngObjectID, llngVisitID, llngSectionID, lstrTrailName, lstrFields, llngFlag, llngQueryID);
#if DEBUG
                        WriteToLog(mstrTrialName, "Info:After ProcessRuleForSREMRE");
#endif
                        if (llngRetVal == 0)  // zero errors.
                            return true;
                        // hr = pProcessRules->ProcessRuleForMultiRecord(llngObjectID, llngVisitID, llngSectionID, m_TrialName.m_str,lstrFields.m_str, llngFlag,llngQueryID);
                        //return (hr == S_OK);
                    }
                    catch (Exception e)
                    {
                        WriteToLog(lstrTrailName, e);
                        Thread.Sleep(500); //000 5000
                    }
                }
#if DEBUG
                WriteToLog(mstrTrialName, "Info:Unable to process the msg");
#endif
            }
            catch (Exception e)
            {
                WriteToLog(lstrTrailName, "Parsing error:ProcessRule");
                WriteToLog(lstrTrailName, e);
            }
            return false;
        }

        // Method to Send mail by using Mail component as per mail details provided.
        private bool SendMail(string[] parrstrMailInfo)
        {
            // parameter validation
            if (parrstrMailInfo == null || parrstrMailInfo.Length < 9)
            {
                WriteToLog(mstrTrialName, "Error:Invalide arguments-SendMail");
                return false;
            }

            try
            {
                //string lstrSessionID = parrstrMailInfo[2];
                //string lstrTrialName = parrstrMailInfo[3];
                //string lstrFromLoginID = parrstrMailInfo[4];
                //string lstrTo = parrstrMailInfo[5];
                //string lstrMailSubject = parrstrMailInfo[6];
                //string lstrMailMsgBody = parrstrMailInfo[7];
                //string lstrObjSendDate = parrstrMailInfo[8];
                long llngRetVal = 0;
                //Mail ludtMail = new Mail();
                Mail ludtMail = null; ;
                try
                {
#if DEBUG
                    WriteToLog(parrstrMailInfo[3], "Info:Before creating Mail object");
#endif
                    ludtMail = new Mail();
#if DEBUG
                    WriteToLog(parrstrMailInfo[3], "Info:Before SendMailFromCTForms");
#endif
                    llngRetVal = ludtMail.SendMailFromCTForms(parrstrMailInfo[2], parrstrMailInfo[3], parrstrMailInfo[4], parrstrMailInfo[5], parrstrMailInfo[6], parrstrMailInfo[7], parrstrMailInfo[8]);
#if DEBUG
                    WriteToLog(parrstrMailInfo[3], "Info:After SendMailFromCTForms");
#endif
                }
                catch (Exception e)
                {
                    WriteToLog(parrstrMailInfo[3], e);
                    WriteToLog(parrstrMailInfo[3], "Exception:Send Mail Raised Exception. Check \"CT_ErrorEventQueue\" Private Queue.");
                    return false;
                }

                if (llngRetVal == 0)
                {
                    WriteToLog(parrstrMailInfo[3], "Failed: Send Mail Notification.");
                    //WriteToLog(parrstrMailInfo[3], "SessionID: %s, Trial Name: %s, From Login ID: %s,  To Login Id : %s, Message Subject: %s, Message Body: %s, Send Date: %s", (LPCTSTR)lstrSessionID, (LPCTSTR)parrstrMailInfo[3], (LPCTSTR)lstrFromLoginID,(LPCTSTR)lstrTo, (LPCTSTR)lstrMailSubject, (LPCTSTR)lstrMailMsgBody, (LPCTSTR)lstrObjSendDate);
                    return false;
                }
                else if (llngRetVal == -1)
                {
                    WriteToLog(parrstrMailInfo[3], "Faied: Database operation failed - SSMAIL5 Component Failed to connection Database. Check \"CT_ErrorEventQueue\" Private Queue.");
                    return false;
                }
            }
            catch (Exception e)
            {
                WriteToLog(mstrTrialName, e);
                WriteToLog(parrstrMailInfo[3], "Exception: Create Object - Mail component");
                return false;
            }

            return true;
        }

        // Sends the message to the transactional Event\EventError MessageQueue.
        private bool SendMsgToQueue(string pstrBody, bool pblnErrorQ)
        { // Transaction support not needed.
            MessageQueue lmsmqQueue = null;
            try
            {
                Message recoverableMessage = new Message();
                //recoverableMessage.Recoverable = true;
                recoverableMessage.Formatter = new ActiveXMessageFormatter();
                recoverableMessage.Body = pstrBody;

                if (pblnErrorQ)
                {
                    lmsmqQueue = new MessageQueue(EVENT_ERROR_QUEUE, QueueAccessMode.Send);
                    //lmsmqQueue.Formatter = new ActiveXMessageFormatter();
                    //recoverableMessage.Label = EVENT_ERROR _QUEUE_LABEL;  // 000 //= "Message";// 
                    #if DEBUG
                    WriteToLog(mstrTrialName, "Sending message to errrrrrrrrrrrrrrrror queue");
#endif
                }
                else
                {
                    lmsmqQueue = new MessageQueue(EVENT_QUEUE, QueueAccessMode.Send);
                    //lmsmqQueue.Formatter = new ActiveXMessageFormatter();
                    //recoverableMessage.Label = EVENT_QUEUE_LABEL; // 000
                    #if DEBUG
                    WriteToLog(mstrTrialName, "Sending message to queue.");
#endif
                }

                // recoverableMessage.Label = EVENT_ERROR_MSG_LABEL; // 000 
                MessageQueueTransaction msgTransaction = new MessageQueueTransaction();
                msgTransaction.Begin();
                lmsmqQueue.Send(recoverableMessage, msgTransaction);
                msgTransaction.Commit();
                //lmsmqQueue.Send(recoverableMessage);
                lmsmqQueue.Close();
            }
            catch (Exception e)
            {
                WriteToLog(mstrTrialName, e);
                string strMsg = e.Message.ToString();
                strMsg = strMsg + " ";
                lmsmqQueue.Close();
                return false;
            }
            return true;
        }

        // This ThreadStart delegate is invoked when thread begins executing. It processes editchecks that are posted in msmq queue.
        private void ThreadStartProcessMsmqMsg(int pintThreadIdx)
        {
            string lstrThrIdx = string.Format("    Thread Index : {0}", pintThreadIdx);
            try
            {
                while (true)
                {
                    //#if DEBUG2
                    //                    string lstrMsmsMsg1 = "1000;EDITCHECKS;23;SANITY;0;2;0;0";
                    //                    SendMsgTo Queue(lstrMsmsMsg1, false); // for debugging only, pass true always here
                    //#endif..
                    if (ReadMsmqMessage(pintThreadIdx))
                    {
                        // process the message.
                        // ProcessMessage();
#if DEBUG
                        WriteToLog(mstrTrialName, "Info:Before ThreadStart ProcessMsmqMsg-1" + lstrThrIdx);
#endif
                        if (mMsmqMsg[pintThreadIdx].Body != null)
                        {
                            string lstrMsmsMsg = (string)mMsmqMsg[pintThreadIdx].Body;
                            if (lstrMsmsMsg.Length > 0)
                            {
                                char[] lchrSep = { ';' };
                                string[] larrstrMsmq = lstrMsmsMsg.Split(lchrSep);
                                if (larrstrMsmq.Length > 0)
                                {
                                    bool lblnRetVal = false;
                                    int lintAcction = int.Parse(larrstrMsmq[0]);
                                    if (lintAcction == EDITCHECKS) // Process edit check
                                    {
#if DEBUG
                                        WriteToLog(mstrTrialName, "Before-ProcessRule" + lstrThrIdx);
#endif
                                        lblnRetVal = ProcessRule(larrstrMsmq);
                                        if (lblnRetVal == false)
                                        {
#if DEBUG
                                            WriteToLog(mstrTrialName, "Failed:ProcessRule " + lstrMsmsMsg + lstrThrIdx);
#endif
                                        }
#if DEBUG
                                        WriteToLog(mstrTrialName, "After-ProcessRule + lstrThrIdx" + lstrThrIdx);
#endif
                                    }
                                    else if (lintAcction == SSMAIL5) // Process mail related
                                    {
                                        lblnRetVal = SendMail(larrstrMsmq);
                                        if (lblnRetVal == false)
                                            WriteToLog("Failed:SendMail", lstrMsmsMsg + lstrThrIdx);
                                    }
                                    else
                                        WriteToLog(lstrMsmsMsg, "Error:Invalide Acction" + lstrThrIdx);

                                    //if (!lblnRetVal)
                                    if (lblnRetVal == true)
                                    {
#if DEBUG
                                        WriteToLog(mstrTrialName, "ProcessRule-Success" + lstrThrIdx);
#endif
                                        mMsmqTransaction[pintThreadIdx].Commit();
#if DEBUG2
                                        WriteToLog(mstrTrialName, "ProcessRule-Commit" + lstrThrIdx);
                                    //    lstrMsmsMsg = "1000;EDITCHECKS;23;SANITY;0;2;0;0";
                                      //  lblnRetVal = SendMsg ToQueue(lstrMsmsMsg, false); // for debugging only, pass true always here
#endif
                                    }
                                    else
                                    {
#if DEBUG
                                        WriteToLog(mstrTrialName, "ProcessRule-Failed" + lstrThrIdx);
#endif
                                        // Post 2 error msg Q

                                        //if (pintThreadIdx == 0)
                                        lblnRetVal = SendMsgToQueue(lstrMsmsMsg, (pintThreadIdx != 0));
                                        //else
                                        //    lblnRetVal = false;
#if DEBUG
                                        WriteToLog(mstrTrialName, "After1-SendMsg ToQueue" + lstrThrIdx);
#endif
#if DEBUG2
                                        //lstrMsmsMsg = "1000;EDITCHECKS;23;SANITY;0;2;0;0";
                                        //lblnRetVal = SendMsgTo Queue(lstrMsmsMsg, false); // for debugging only, pass true always here
                                        //WriteToLog(mstrTrialName, "After2-SendMsgTo Queue");
#endif
                                        if (lblnRetVal)
                                            mMsmqTransaction[pintThreadIdx].Commit();
                                        else
                                            mMsmqTransaction[pintThreadIdx].Abort();
                                        #if DEBUG
                                        WriteToLog(mstrTrialName, "After3-SendMsgTo Queue" + lstrThrIdx);
#endif
                                    }
                                }
                                else
                                    WriteToLog(mstrTrialName, "Error:Body content is invalide" + lstrThrIdx);
                            }
                            else
                                WriteToLog(lstrMsmsMsg, "Error:mMsmqMsg[pintThreadIdx].Body is Empty" + lstrThrIdx);
                        }
                        else
                            WriteToLog(mstrTrialName, "Error:mMsmqMsg[pintThreadIdx].Body != null" + lstrThrIdx);
                    }
                    else
                    {
                        if (pintThreadIdx == 0) // 0 means error queue. if no message sleep for a while
                        {
                            #if DEBUG
                            WriteToLog(mstrTrialName, " Thread.Sleeeeeeeeeeeeeeeeeep " + lstrThrIdx);
#endif
                            Thread.Sleep(9000);
                        }
                    }

                    if (pintThreadIdx == 0) // 0 means error queue. after processing a error message sleep for 4 secs
                        Thread.Sleep(4000);
                }
            }
            catch (Exception e)
            {
                WriteToLog("ThreadStart ProcessMsmqMsg", e.Message + lstrThrIdx);
            }
        }

        // Receives the message available in the transactional Event\EventError queue and waits until either a message is available in the queue, or the time-out expires. This method is called in ThreadStart delete.
        private Boolean ReadMsmqMessage(int pintThreadIdx)
        {
            string lstrThreadIdx = string.Format("    Thread Index :{0}", pintThreadIdx);
            lock (sobjLockRecv)
            {
                TimeSpan ltimeTimeout = new TimeSpan(0, 0, 0, 0, 500); // 500 milli secs
                while (true)
                {
                    try
                    {
#if DEBUG
                        WriteToLog(mstrTrialName, "Info:ReadMsmq Message-1 - " + lstrThreadIdx);
#endif
                        //mcancelSource.IsCancellationRequested();
                        mcancelToken.ThrowIfCancellationRequested();
#if DEBUG
                        WriteToLog(mstrTrialName, "Info:ReadMsmq Message-2" + lstrThreadIdx);
#endif
                        mMsmqTransaction[pintThreadIdx].Begin();
#if DEBUG
                        WriteToLog(mstrTrialName, "Info:ReadMsmq Message-3" + lstrThreadIdx);
#endif
                        mcancelToken.ThrowIfCancellationRequested();
#if DEBUG
                        WriteToLog(mstrTrialName, "Info:ReadMsmq Message-4" + lstrThreadIdx);
#endif
                        int idxMsmq = 0;
                        //lock(mMsmq Recv) lock (sobjLockRecv)
                        if(pintThreadIdx!=0)
                            idxMsmq = 1;
                          
                        if (mMsmqRecv[idxMsmq] == null)
                        {
                            if (idxMsmq == 0)
                            {
#if DEBUG
                                WriteToLog(mstrTrialName, "Info:Creating Message EVENT_ERROR_QUEUE -5" + lstrThreadIdx);
#endif
                                mMsmqRecv[idxMsmq] = new MessageQueue(EVENT_ERROR_QUEUE, QueueAccessMode.Receive);
#if DEBUG
                                WriteToLog(mstrTrialName, "Info:Creating Message EVENT_ERROR_QUEUE -6" + lstrThreadIdx);
#endif
                            }
                            else
                            {
#if DEBUG
                                WriteToLog(mstrTrialName, "Info:Creating Message EVENT_QUEUE -5" + lstrThreadIdx);
#endif
                                mMsmqRecv[idxMsmq] = new MessageQueue(EVENT_QUEUE, QueueAccessMode.Receive);
#if DEBUG
                                WriteToLog(mstrTrialName, "Info:Creating Message EVENT_QUEUE -6" + lstrThreadIdx);
#endif
                            }
                            mMsmqRecv[idxMsmq].Formatter = new ActiveXMessageFormatter();
                        }


                        if (mblnTranSupported)
                        {
#if DEBUG
                            WriteToLog(mstrTrialName, "Info:Before-Transaction   Receive" + lstrThreadIdx);
#endif
                            mMsmqMsg[pintThreadIdx] = mMsmqRecv[idxMsmq].Receive(ltimeTimeout, mMsmqTransaction[pintThreadIdx]);
                        }
                        else
                        {
#if DEBUG
                            WriteToLog(mstrTrialName, "Info:Before-Receive" + lstrThreadIdx);
#endif
                            mMsmqMsg[pintThreadIdx] = mMsmqRecv[idxMsmq].Receive(ltimeTimeout);
                        }
#if DEBUG
                        WriteToLog(mstrTrialName, "Info:After-Receive2" + lstrThreadIdx);
#endif
                        mcancelToken.ThrowIfCancellationRequested();
#if DEBUG
                        WriteToLog(mstrTrialName, "Info:After-Receive2" + lstrThreadIdx);
#endif
                        return true;
                    }
                    catch (OperationCanceledException e)
                    {
                        mblnTranSupported = false;
                        WriteToLog(mstrTrialName, string.Format("Exception1 {0} {1}", e.Message, lstrThreadIdx));
                        throw e;
                    }
                    catch (MessageQueueException e)
                    {   // Handle no message arriving in the queue.
                        if (e.MessageQueueErrorCode == MessageQueueErrorCode.IOTimeout)
                        {
#if DEBUG
                            //Console.WriteLine("No message in queue.");
                            WriteToLog(mstrTrialName, "No message in queue." + lstrThreadIdx);
#endif
                            mMsmqTransaction[pintThreadIdx].Abort();
                        }
                        else
                        {
                            mblnTranSupported = false;
                            if (e.MessageQueueErrorCode == MessageQueueErrorCode.TransactionUsage)
                            {
                                WriteToLog(mstrTrialName, "Exception2.1 Queue is not transactional." + lstrThreadIdx);
                                //Console.WriteLine("Queue is not transactional.");
                            }
                            else
                                WriteToLog(mstrTrialName, string.Format("Exception2.2 - {0} {1}", e.Message, lstrThreadIdx));

                            // Roll back the transaction.
                            string strTxt = e.ToString();
                            strTxt = strTxt + " ";
                            mMsmqTransaction[pintThreadIdx].Abort(); // 000
                        }
                        return false;
                    }
                    catch (Exception e)
                    {
                        mblnTranSupported = false;
                        WriteToLog(mstrTrialName, string.Format("Exception3 {0} {1}", e.Message, lstrThreadIdx));
                        // Roll back the transaction.
                        mMsmqTransaction[pintThreadIdx].Abort(); // 000
                        string strTmp = e.Message.ToString();
                        strTmp = strTmp + "";
                        return false;
                    }
                }
            }
        }

        private void WriteToLog(string pstrTrialName, Exception ex)
        {
            WriteToLog(pstrTrialName, "Exception:" + ex.Message);
        }

        private void WriteToLog(string pstrTrialName, string p_logMessage)
        {
            lock (mobjLock4Log)
            {
                StreamWriter logStreamWriter = null;
                try
                {
                    logStreamWriter = File.AppendText(@"C:\\_AccEventExecutor.txt");
                    logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), p_logMessage);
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
}
