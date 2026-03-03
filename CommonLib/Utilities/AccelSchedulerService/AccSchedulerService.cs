/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantSchedulerService
File Name : AccSchedulerService.cs
Type : Service 
Description : Service to execute CodingScheduler,CalReminder,SessionManager,TaskScheduler,ReportScheduler,ESIGScheduler,ProcessNotification,PortalNotification
Author : Trianz 
Copyright : Trianz
Current Version : 0.00
Created on : 06-Dec-2012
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
using System.IO;
using Acceliant.CoreLibrary;
using System.Configuration;
using System.Xml;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using System.Threading;

namespace Acceliant.AccelSchedulerService
{
    public partial class AccSchedulerService : ServiceBase
    {
        #region Private Members
        private System.Timers.Timer mTimerThread;
        public object loc = new object();
        int resendAttempts = 3;       

        //For XML reading and Thread Related
        private DataTable dtblServiceSettings;
        private DataTable dtblNotificationSettings;
        private IList<Thread> _threads;
        private List<string> mlstTrials = new List<string>();

    #endregion

    #region Constructor
        public AccSchedulerService()
        {
            InitializeComponent();
        }
    #endregion

    #region Main Methods
      
        protected override void OnStart(string[] args)
        {       
            try
            {
                GetConfigFromXML();
                mTimerThread = new System.Timers.Timer(1 * 60 * 1000);
                m_Timer_Thread(mTimerThread, m_timer_Thread_Elapsed);
                mTimerThread.Enabled = true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException("", ex);
            }
        }
        protected override void OnStop()
        {
            try
            {
                dtblServiceSettings.Clear();
                dtblServiceSettings.Dispose();
                dtblNotificationSettings.Clear();
                dtblNotificationSettings.Dispose();
                KillAllThread();
            }
            catch (Exception exception)
            {
                AccLogHandler.LogException("", exception);
            }
        }
    #endregion

    #region Thread Methods
        void m_Timer_Thread(object sender, System.Timers.ElapsedEventHandler e)
        {
            mTimerThread.Elapsed += new System.Timers.ElapsedEventHandler(e);
            mTimerThread.AutoReset = true;
            mTimerThread.Start();
        }     
        void m_timer_Thread_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            mTimerThread.Enabled = false;
            _threads = new List<Thread>();
            //Get all the required trails for running scheduler service from DB instead of taking out from Notification Settings.
            CTAdmin objAdmin = new CTAdmin();        
            WriteToLog(objAdmin.GetAllTrialNames());
            string[] strArrTrials = null;
            strArrTrials = objAdmin.GetAllTrialNames().Split(',');
            foreach (string strTrial in strArrTrials)
            {
                if (mlstTrials.Contains(strTrial) == false)
                {
                    WriteToLog("Thread started for Trial : " + strTrial);
                    mlstTrials.Add(strTrial);
                    LaunchThread(string.Format("{0}", strTrial));
                }
            }
            WriteToLog("xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx");
            mTimerThread.Enabled = true;
        }    
        
        public void LaunchThread(string strTrialName)
        {
            try
            {
                Thread thread = new Thread(ThreadEntry);
                thread.IsBackground = true;
                thread.Name = strTrialName;
                lock (loc)
                {
                    _threads.Add(thread);
                }
                thread.Start();
            }
            catch (ThreadStartException threadexception)
            {
                AccLogHandler.LogException("", threadexception);
                return;
            }
            catch (Exception exception)
            {
                AccLogHandler.LogException("", exception);
                return;
            }
        }
        public void KillAllThread()
        {
            try
            {
                foreach (Thread thread in _threads)
                {
                    {
                        AccLogHandler.LogMessage("", "Killing Threads - " + thread.Name);
                        thread.Abort();
                    }
                }
            }
            catch (ThreadAbortException threadexception)
            {
                AccLogHandler.LogException("", threadexception);
                return;
            }
            catch (Exception exception)
            {
                AccLogHandler.LogException("", exception);
                return;
            }
        }
        void ThreadEntry()
        {
            SetConfigValuesAndRunSchedulers(Thread.CurrentThread.Name);
        }      
    #endregion

    #region Internal Functional Methods
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : m_timer_Coding_Elapsed
        Description : Timer Method to Call the ProcessSchedule in Coding Component based on the Trial Name
        Author : Balamurugan Velu
        Arguments : object sender, string strTrialName
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        void m_timer_Coding_Elapsed(object sender, string strTrialName)
        {
            try
            {
                Acceliant.CoreLibrary.Coding objCoding = new Acceliant.CoreLibrary.Coding();
                objCoding.ProcessSchedule(strTrialName);
            }
            catch (System.Runtime.InteropServices.COMException comexception)
            {
                AccLogHandler.LogException(strTrialName, comexception);
            }
            catch (Exception exception)
            {
                AccLogHandler.LogException(strTrialName, exception);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : m_timer_Calendar_Elapsed
        Description : Timer Method to Call the GenerateCalendarReminders in CGBPCalendar Component based on the Trial Name
        Author : Balamurugan Velu
        Arguments : object sender, string strTrialName
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        void m_timer_Calendar_Elapsed(object sender, string strTrialName)
        {
            try
            {
                Acceliant.CalendarReminder.CGBPCalendar objCalendar = new CalendarReminder.CGBPCalendar();
                objCalendar.GenerateCalendarReminders(strTrialName);
            }
            catch (System.Runtime.InteropServices.COMException comexception)
            {
                AccLogHandler.LogException(strTrialName, comexception);
            }
            catch (Exception exception)
            {
                AccLogHandler.LogException(strTrialName, exception);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : m_timer_SessionMgr_Elapsed
        Description : Timer Method to Call the CleanUpSessions in Login Component based on the Trial Name
        Author : Balamurugan Velu
        Arguments : object sender, string strTrialName
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        void m_timer_SessionMgr_Elapsed(object sender, string strTrialName)
        {
            try
            {
                Acceliant.CoreLibrary.Login objLogin = new Acceliant.CoreLibrary.Login();
                objLogin.CleanUpSessions(strTrialName);
            }
            catch (System.Runtime.InteropServices.COMException comexception)
            {
                AccLogHandler.LogException(strTrialName, comexception);
            }
            catch (Exception exception)
            {
                AccLogHandler.LogException(strTrialName, exception);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : m_timer_Task_Elapsed
        Description : Timer Method to Call the GenerateTaskReminders in CGTaskInterface Component based on the Trial Name
        Author : Balamurugan Velu
        Arguments : object sender, string strTrialName
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        void m_timer_Task_Elapsed(object sender, string strTrialName)
        {
            try
            {
                Acceliant.TaskRecurrence.CGTaskInterface objTask = new TaskRecurrence.CGTaskInterface();
                objTask.GenerateTaskReminders(strTrialName);
            }
            catch (System.Runtime.InteropServices.COMException comexception)
            {
                AccLogHandler.LogException(strTrialName, comexception);
            }
            catch (Exception exception)
            {
                AccLogHandler.LogException(strTrialName, exception);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : m_timer_Reports_Elapsed
        Description : Timer Method to Call the GenerateRecReportForAReportID in Report Component based on the Trial Name
        Author : Balamurugan Velu
        Arguments : object sender, string strTrialName
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        void m_timer_Reports_Elapsed(object sender, string strTrialName)
        {
            try
            {
                Acceliant.CoreLibrary.Report objReports = new Acceliant.CoreLibrary.Report();
                objReports.GenerateRecReportForAReportID(strTrialName);
            }
            catch (System.Runtime.InteropServices.COMException comexception)
            {
                AccLogHandler.LogException(strTrialName, comexception);
            }
            catch (Exception exception)
            {
                AccLogHandler.LogException(strTrialName, exception);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : m_timer_ESIG_Elapsed
        Description : Timer Method to Call the ESigScheduler in ESignature Component based on the Trial Name
        Author : Balamurugan Velu
        Arguments : object sender, string strTrialName
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        void m_timer_ESIG_Elapsed(object sender, string strTrialName)
        {
            try
            {
                //Acceliant.CoreLibrary.ESignature objESig = new Acceliant.CoreLibrary.ESignature();
                //objESig.ESigScheduler();
            }
            catch (System.Runtime.InteropServices.COMException comexception)
            {
                AccLogHandler.LogException(strTrialName, comexception);
            }
            catch (Exception exception)
            {
                AccLogHandler.LogException(strTrialName, exception);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : m_timer_ProcessNotify_Elapsed
        Description : Timer Method to Call the ProcessMessage in NotifyGroup Component based on the Trial Name
        Author : Balamurugan Velu
        Arguments : object sender, string strTrialName
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        void m_timer_ProcessNotify_Elapsed(object sender, string strTrialName)
        {
            try
            {
                Acceliant.CoreLibrary.NotifyGroup objNotifyGrp = new Acceliant.CoreLibrary.NotifyGroup();
                objNotifyGrp.ProcessMessage(strTrialName, resendAttempts);
            }
            catch (System.Runtime.InteropServices.COMException comexception)
            {
                AccLogHandler.LogException(strTrialName, comexception);
            }
            catch (Exception exception)
            {
                AccLogHandler.LogException(strTrialName, exception);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : m_timer_PortalNotify_Elapsed
        Description : Timer Method to Call the PortalMessage in NotifyGroup Component based on the Trial Name
        Author : Balamurugan Velu
        Arguments : object sender, string strTrialName
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        void m_timer_PortalNotify_Elapsed(object sender, string pstrTrialName, int nNoOfMinsToAdd, string pstrSelectedWeekDay, string[] pstrSelectedTime)
        {
            try
            {
                Acceliant.CoreLibrary.NotifyGroup objNotifyGrp = new Acceliant.CoreLibrary.NotifyGroup();
                objNotifyGrp.PortalMessage(pstrTrialName, nNoOfMinsToAdd, pstrSelectedWeekDay, pstrSelectedTime);
            }
            catch (System.Runtime.InteropServices.COMException comexception)
            {
                AccLogHandler.LogException(pstrTrialName, comexception);
            }
            catch (Exception exception)
            {
                AccLogHandler.LogException(pstrTrialName, exception);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : m_timer_Export_Elapsed
        Description : Timer Method to Call the Scheduled Export in based on the Trial Name
        Author : Balamurugan Velu
        Arguments : object sender, string strTrialName
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        void m_timer_Export_Elapsed(object sender, string strTrialName)
        {
            try
            {               
                Acceliant.CoreLibrary.Export objExport = new Acceliant.CoreLibrary.Export();               
                objExport.ProcessSchedule(strTrialName);
            }
            catch (System.Runtime.InteropServices.COMException comexception)
            {
                AccLogHandler.LogException(strTrialName, comexception);
            }
            catch (Exception exception)
            {
                AccLogHandler.LogException(strTrialName, exception);
            }
        }
        /*
     --------------------------------------------------------------------------------------------------------------------------------
     Function Name : m_timer_Backup_Trial
     Description : Timer Method to backup the trial DB
     Author : PRAKASH NATARAJAN
     Arguments : object sender, string strTrialName
     Returns : None
     --------------------------------------------------------------------------------------------------------------------------------
     */
        void m_timer_Backup_Trial(object sender, string strTrialName)
        {
            try
            {               
                while (true)
                {                 
                    Acceliant.CoreLibrary.Export objExport = new Acceliant.CoreLibrary.Export();
                    string[] lstrarrTrialsHavingJobs = objExport.GetTrialNamesHavingJob().Split(',');
                    if (lstrarrTrialsHavingJobs != null)
                    {
                        for (int i = 0; i <= lstrarrTrialsHavingJobs.Length; i++)
                        {
                            if (strTrialName == lstrarrTrialsHavingJobs[i])
                            {
                                WriteToLog("Backuptrialtrialname:" + strTrialName);
                                objExport.ProcessBackup(strTrialName);
                                Thread.Sleep(1000 * 5 * 1);
                            }
                        }
                    }
                }
            }
            catch (System.Runtime.InteropServices.COMException comexception)
            {
                AccLogHandler.LogException(strTrialName, comexception);
            }
            catch (Exception exception)
            {
                AccLogHandler.LogException(strTrialName, exception);
            }
        }      
    #endregion

    #region Inner XML Methods
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetConfigFromXML
        Description : Loads the Scheduler Config XML and Getting Service Settings, Notify Settings in the DataTable Array
        Author : Balamurugan Velu
        Arguments : None
        Returns : DataTable dtblServiceSettings, dtblNotificationSettings
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetConfigFromXML()
        {
            try
            {
                dtblServiceSettings = new DataTable();
                dtblServiceSettings.Columns.Add("NodeName", typeof(string));
                dtblServiceSettings.Columns.Add("Status", typeof(string));
                dtblServiceSettings.Columns.Add("Frequency", typeof(string));

                dtblNotificationSettings = new DataTable();
                dtblNotificationSettings.Columns.Add("TRIALNAME", typeof(string));
                dtblNotificationSettings.Columns.Add("ATTEMPTS", typeof(string));
                dtblNotificationSettings.Columns.Add("WEEKDAY", typeof(string));
                dtblNotificationSettings.Columns.Add("NOTIFYTIME", typeof(string));

                XmlDocument xmldoc = new XmlDocument();
                string strDataFileName = (Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location));
                strDataFileName = strDataFileName.Replace("bin", "TrialConfigFiles\\SchedulerConfig.Config");          
                xmldoc.Load(strDataFileName);
                XmlNode ServiceNode = xmldoc.SelectSingleNode("//configuration//servicesettings");
                XmlNodeList ServiceList = ServiceNode.ChildNodes;
                foreach (XmlNode objCurrentNode in ServiceList)
                {
                    string strNodeName = objCurrentNode.Name.ToString();
                    string strStatus = objCurrentNode.ChildNodes[0].InnerText.ToString();
                    string strTimerValue = objCurrentNode.ChildNodes[1].InnerText.ToString();
                    dtblServiceSettings.Rows.Add(strNodeName, strStatus, strTimerValue);
                }

                XmlNode NotifyNode = xmldoc.SelectSingleNode("//configuration//NOTIFYSETTINGS");
                XmlNodeList NotifyList = NotifyNode.ChildNodes;
                foreach (XmlNode objCurrentNode in NotifyList)
                {
                    string strTrialName = objCurrentNode.Name.ToString();
                    string strAttempts = objCurrentNode.ChildNodes[0].InnerText.ToString();
                    string strWeekDay = objCurrentNode.ChildNodes[1].InnerText.ToString();
                    string strNotifyTime = objCurrentNode.ChildNodes[2].InnerText.ToString();
                    dtblNotificationSettings.Rows.Add(strTrialName, strAttempts, strWeekDay, strNotifyTime);
                }
            }
            catch (Exception exLogin)
            {
                AccLogHandler.LogException("", exLogin);
            }

        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SetConfigValuesAndRunSchedulers
        Description : Setting the Config Values of Service Settings, Notify Settings and run the timer to execute 
        different methods based on the Trial Name
        Author : Balamurugan Velu
        Arguments : string strTrial
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SetConfigValuesAndRunSchedulers(string strTrial)
        {
            System.Timers.Timer mTimerCoding;
            System.Timers.Timer mTimerCalendar;
            System.Timers.Timer mTimerSessionMgr;
            System.Timers.Timer mTimerTask;
            System.Timers.Timer mTimerReports;
            System.Timers.Timer mTimerESIG;
            System.Timers.Timer mTimerProcessNotify;
            System.Timers.Timer mTimerPortalNotify;
            System.Timers.Timer mTimerExport;
            System.Timers.Timer mTimerBackupTrial;
            //System.Timers.Timer mTimerImport;
            try
            {
                foreach (DataRow row in dtblServiceSettings.Rows)
                {
                    string strCurrentNode = row["NodeName"].ToString();
                    string strStatus = row["Status"].ToString();
                    int intTimerValue = Convert.ToInt32(row["Frequency"].ToString());
                    if (strStatus == "Off")
                        continue;

                    switch (strCurrentNode)
                    {
                        case "CodingScheduler":
                            {
                                mTimerCoding = new System.Timers.Timer(intTimerValue * 60 * 1000);
                                mTimerCoding.Elapsed += (sender, args) => m_timer_Coding_Elapsed(sender, strTrial);
                                mTimerCoding.AutoReset = true;
                                mTimerCoding.Start();
                                break;
                            }

                        case "CalReminder":
                            {
                                mTimerCalendar = new System.Timers.Timer(intTimerValue * 60 * 1000);
                                mTimerCalendar.Elapsed += (sender, args) => m_timer_Calendar_Elapsed(sender, strTrial);
                                mTimerCalendar.AutoReset = true;
                                mTimerCalendar.Start();
                                break;
                            }
                        case "SessionManager":
                            {
                                mTimerSessionMgr = new System.Timers.Timer(intTimerValue * 60 * 1000);
                                mTimerSessionMgr.Elapsed += (sender, args) => m_timer_SessionMgr_Elapsed(sender, strTrial);
                                mTimerSessionMgr.AutoReset = true;
                                mTimerSessionMgr.Start();
                                break;
                            }
                        case "TaskScheduler":
                            {
                                mTimerTask = new System.Timers.Timer(intTimerValue * 60 * 1000);
                                mTimerTask.Elapsed += (sender, args) => m_timer_Task_Elapsed(sender, strTrial);
                                mTimerTask.AutoReset = true;
                                mTimerTask.Start();
                                break;
                            }
                        case "ReportScheduler":
                            {
                                mTimerReports = new System.Timers.Timer(intTimerValue * 60 * 1000);
                                mTimerReports.Elapsed += (sender, args) => m_timer_Reports_Elapsed(sender, strTrial);
                                mTimerReports.AutoReset = true;
                                mTimerReports.Start();
                                break;
                            }
                        case "ESIGScheduler":
                            {
                                break;
                                mTimerESIG = new System.Timers.Timer(intTimerValue * 60 * 1000);
                                mTimerESIG.Elapsed += (sender, args) => m_timer_ESIG_Elapsed(sender, strTrial);
                                mTimerESIG.AutoReset = true;
                                mTimerESIG.Start();
                                break;
                            }
                        case "ProcessNotification":
                            {
                                mTimerProcessNotify = new System.Timers.Timer(intTimerValue * 60 * 1000);
                                mTimerProcessNotify.Elapsed += (sender, args) => m_timer_ProcessNotify_Elapsed(sender, strTrial);
                                mTimerProcessNotify.AutoReset = true;
                                mTimerProcessNotify.Start();
                                break;
                            }                       
                           case "PortalNotification":
                            {
                                int nMinsToAdd = 0;
                                string colTrial = string.Empty;
                                string colSelectedWeek = string.Empty;
                                string[] colSelectedTime = null;
                                foreach (DataRow row1 in dtblNotificationSettings.Rows)
                                {
                                    colTrial = row1[0].ToString();
                                    if (colTrial == strTrial)
                                    {
                                        nMinsToAdd = Convert.ToInt32(row1[1]);
                                        colSelectedWeek = row1[2].ToString();
                                        colSelectedTime = row1[3].ToString().Split(':');                                        
                                        //Only for the Trial matching with GetAllTrials and the Notify Settings set Trials.
                                        mTimerPortalNotify = new System.Timers.Timer(intTimerValue * 60 * 1000);
                                        mTimerPortalNotify.Elapsed += (sender, args) => m_timer_PortalNotify_Elapsed(sender, colTrial, nMinsToAdd, colSelectedWeek, colSelectedTime);
                                        mTimerPortalNotify.AutoReset = true;
                                        mTimerPortalNotify.Start();
                                    }
                                }
                                
                                break;
                            }
                        case "ExportScheduler":
                            {                               
                                mTimerExport = new System.Timers.Timer(intTimerValue * 60 * 1000);
                                mTimerExport.Elapsed += (sender, args) => m_timer_Export_Elapsed(sender, strTrial);
                                mTimerExport.AutoReset = true;
                                mTimerExport.Start();
                                break;
                            }                       
                        case "BackupTrial":
                            {
                                mTimerBackupTrial = new System.Timers.Timer(intTimerValue * 60 * 1000);
                                mTimerBackupTrial.Elapsed += (sender, args) => m_timer_Backup_Trial(sender, strTrial);
                                mTimerBackupTrial.AutoReset = true;
                                mTimerBackupTrial.Start();
                                break;
                            }
                        default:
                            break;
                    }
                }

                while (true)
                {
                    Thread.Sleep(1000);
                    //strTrial = strTrial;
                }
            }

            catch (System.Runtime.InteropServices.COMException comexception)
            {
                AccLogHandler.LogException("", comexception);
            }
            catch (Exception exConfigValueRead)
            {
                AccLogHandler.LogException("", exConfigValueRead);
            }
        }

        private void WriteToLog(string p_logMessage)
        {
            lock (loc)
            {
                StreamWriter logStreamWriter = null;
                try
                {
                    logStreamWriter = File.AppendText(@"C:\\Scheduledservice.txt");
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


    #endregion
    }
}
