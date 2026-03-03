//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : EproService.cs
//   CLASS NAME(S)	    : EproService
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 17-Jan-2011
//   Current Version #	: <1.000>
//
/////////////////////////////////////// REVISIONS ////////////////////////////////
//
// Date		     Name			         Version#    Description
// -----------	----------------------- ----------  ------------------------------
// 
//
//////////////////////////////////////////////////////////////////////////////////
using System;
using System.Data;
using System.ServiceProcess;
using System.Configuration;
using System.IO;
using EProCommonLib;

namespace EproWinService
{
    /// <summary>
    /// This class is used send remainder mails to the users those who are  not completed the section with in visit date.
    /// </summary>
    public partial class EproService : ServiceBase
    {
        #region Private Members       

        private System.Timers.Timer m_timer;
        private System.Double eProServiceTimeInterval = 0;
        EProCommon eProCommon = null;
        #endregion

        #region Cunstuctor

        public EproService()
        {
            InitializeComponent();
        }

        #endregion

        #region OnStart

        protected override void OnStart(string[] args)
        {
            try
            {
                eProServiceTimeInterval = Convert.ToDouble(ConfigurationManager.AppSettings["ServiceTimeInterval"]);
                m_timer = new System.Timers.Timer(eProServiceTimeInterval); //86400000 
                m_timer.Elapsed += new System.Timers.ElapsedEventHandler(m_timer_Elapsed);
                m_timer.AutoReset = true;
                m_timer.Start();

                WriteLog("EPRO Service Started.");
            }
            catch (Exception ex)
            {
                WriteLog("Error : " + ex.Message);
            }
        }
        #endregion

        #region OnStop

        protected override void OnStop()
        {
            try
            {
                m_timer.Stop();
                WriteLog("EPRO Service Stopped.");
            }
            catch (Exception exception)
            {
                WriteLog("Error : " + exception.Message);
            }
        }

        #endregion

        #region Timer Elapsed

        void m_timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            //WriteLog("Before calling method .....");

            SendRermainderMail();

           //WriteLog("After calling method.....");
        }

        #endregion

        #region Send Rermainder Mail

        /// <summary>
        /// This method is used to send remainder mail to eahc user with each configured trial based on some conditions
        /// </summary>
        private void SendRermainderMail()
        {
            try
            {
                eProCommon = new EProCommon();
                //Fetch the trial name which are configured in the config file.
                System.Collections.Specialized.NameValueCollection trialNames = (System.Collections.Specialized.NameValueCollection)System.Configuration.ConfigurationManager.GetSection("TrialNames");
                bool res;
                DataTable dtPatients = new DataTable();
                string errorMsg = string.Empty;
                if(trialNames.Count > 0)
                {
                    //Loop for each trial
                    for(int i = 0; i < trialNames.AllKeys.Length; i++)
                    {
                        try
                        {
                            WriteLog("START :");
                            string trialName = trialNames[i];
                            WriteLog("trialName :" + trialName);
                            res = eProCommon.GetEproUserList(trialName, "", "", ref dtPatients, ref errorMsg);
                            //Loop for each subject
                            for(int j = 0; j < dtPatients.Rows.Count; j++)
                            {
                                try
                                {
                                    string loginID = dtPatients.Rows[j]["LOGINID"].ToString();
                                    string emailID = dtPatients.Rows[j]["EMAILID"].ToString();
                                    string result = string.Empty;
                                    DataTable dtVisitInfo = new DataTable();
                                    res = eProCommon.GetCRFObjectIdForUser(trialName, loginID, ref result, ref errorMsg);
                                    WriteLog("Patient :" + loginID);
                                    if(!string.IsNullOrEmpty(result))
                                    {
                                        res = eProCommon.GetAllePROVisitInfo(trialName, Convert.ToInt32(result), ref dtVisitInfo, ref errorMsg);
                                        
                                        if(dtVisitInfo.Rows.Count > 0)
                                        {
                                            dtVisitInfo.DefaultView.Sort = "VISITID ASC";

                                            DataTable dtVisits = dtVisitInfo.DefaultView.ToTable();

                                            string visitID = string.Empty;
                                            
                                            for(int p = 0; p < dtVisits.Rows.Count; p++)
                                            {
                                                try
                                                {
                                                    DateTime visitDate = Convert.ToDateTime(dtVisits.Rows[p]["SCREENINGDATE"].ToString()).AddDays(Convert.ToInt32(dtVisits.Rows[p]["NUMDAYSFROMENROLLMENT"].ToString()));
                                                    //If the visit date crossess today date then send remainder mail to user.
                                                    if(visitDate < DateTime.Now && (dtVisits.Rows[p]["SECTIONSTATUS"].ToString() == "E" || dtVisits.Rows[p]["SECTIONSTATUS"].ToString() == "M"))
                                                    {
                                                        string msgSubject = "Remainder mail to submit the form " +dtVisits.Rows[p]["SECTIONNAME"].ToString();
                                                        string msgBody = "Dear "+ loginID +", The Form "+ dtVisits.Rows[p]["SECTIONNAME"].ToString() +" should be submitted on or before "+ visitDate.ToShortDateString() +". But not yet filled till now. Please complete it ASAP.";
                                                        WriteLog("Sending Mail.... to User "+ loginID);
                                                        res = eProCommon.SendMailMessage(emailID, msgSubject, msgBody, ref errorMsg);
                                                        WriteLog("Sending Mail....  res: " + res + ". errorMsg : "+ errorMsg);
                                                    }
                                                    
                                                }
                                                catch(Exception ex)
                                                {
                                                    WriteLog("Error : " + ex.Message);
                                                }
                                                WriteLog("END");
                                            }
                                        }
                                    }
                                    
                                }
                                catch(Exception ex)
                                {
                                    WriteLog("Error : " + ex.Message);
                                }
                                
                            }
                        }
                        catch(Exception ex)
                        {
                            WriteLog("Error : " + ex.Message);
                        }
                        
                    }
                }
                
            }
            catch(Exception ex)
            {
                WriteLog("Error : " + ex.Message);
            }
            
        }

        #endregion

        #region WriteLog

        /// <summary>
        /// This method is used to log the messages while sending the remainder mails.
        /// </summary>
        /// <param name="strMessage"></param>
        private void WriteLog(string strMessage)
        {
            string lstrPath = Convert.ToString(ConfigurationManager.AppSettings["LogFile"]);
            if (!File.Exists(lstrPath))
            {
                string directoryName = Path.GetDirectoryName(lstrPath);
                if ((directoryName.Length > 0) && (!Directory.Exists(directoryName)))
                {
                    Directory.CreateDirectory(directoryName);
                }
                using (StreamWriter logfile = File.CreateText(lstrPath))
                {
                    logfile.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ", " + strMessage);
                    logfile.Flush();
                    logfile.Close();
                }
            }
            else
            {
                using (StreamWriter logfile = File.AppendText(lstrPath))
                {
                    logfile.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ", " + strMessage);
                    logfile.Flush();
                    logfile.Close();
                }
            }
        }

        #endregion

       
    }
}
