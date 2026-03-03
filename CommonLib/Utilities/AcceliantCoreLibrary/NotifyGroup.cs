/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : NotifyGroups.cs
Type : Business Object 
Description : This class is used to get and set User related activities
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 05-Sep-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.IO;
using System.Timers;
using System.Data.Odbc;
using System.Xml;
using System.Net;
using System.Net.Mail;
using System.Web;
using Acceliant.AcceliantSMSLibrary;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using System.Configuration;
namespace Acceliant.CoreLibrary
{
    public class NotifyGroup
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strAttachmentFile = string.Empty;
        Common objCommon = new Common();
        XmlDocument objXMLDoc = new XmlDocument();
        string smtpInternalserver = string.Empty;        
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetMailList
        Description : To List selected Mail Type
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetMailList(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblMail = null;
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                dtblMail = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT NOTIF_ERRID, NOTIF_TYPE, NOTIF_SUBJECT, NOTIF_SENT_STATUS, ERROR_DATETIME, RANK FROM (SELECT NOTIF_ERRID, NOTIF_TYPE, NOTIF_SUBJECT, NOTIF_SENT_STATUS, ERROR_DATETIME, ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + ") AS RANK FROM NOTIFY_ERR_LOG ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery + ") A ";
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " ORDER BY RANK ASC ";
                dtblMail = objDBHelper.FillDataTable(strSelectQuery);
                strSelectQuery = "SELECT COUNT(NOTIF_ERRID) AS COUNT FROM NOTIFY_ERR_LOG ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
            }
            catch (Exception ExGetMailList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetMailList);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
            return dtblMail;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGroupList
        Description : To List User groups for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetGroupList(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblGroups = null;
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                dtblGroups = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT ADDRESSID, NAME, SMTPADDRESS, Rank from (SELECT ADDRESSID, NAME, SMTPADDRESS, row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM ADDRESSBOOK WHERE NOTGRP = 'Y' ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery +" ) A ";
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                dtblGroups = objDBHelper.FillDataTable(strSelectQuery);
                strSelectQuery = "SELECT COUNT(ADDRESSID) COUNT FROM ADDRESSBOOK WHERE NOTGRP = 'Y' ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
            }
            catch (Exception ExUGroupList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUGroupList);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
            return dtblGroups;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetTrialAccessInfo
        Description : To get trial access info
        Author : GOWRISHANKAR S
        Arguments : pstrTrialNames
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetTrialAccessInfo(ref string pstrTrialNames)
        {
            DBHelper objDBHelper = null;
            string lstrSelectQuery = string.Empty;
            try
            {
                objDBHelper = new DBHelper();
                if (pstrTrialNames.ToUpper() == "ALL")
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,TRIALNAME || ',')).EXTRACT('//text()').GetClobVal() TRIALNAME FROM CTTRIALS WHERE STATUS IN ('P') ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TRIALNAME] AS NVARCHAR)  FROM CTTRIALS T WHERE STATUS IN ('P') FOR XML PATH('')),2,200000) AS SingleCol";
                    pstrTrialNames = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                }
                else
                {
                    pstrTrialNames = pstrTrialNames.Replace(';', ',');

                }
                pstrTrialNames = pstrTrialNames.Trim().TrimEnd(',');
            }
            catch (System.Exception ExpGetTrialAccessInfo)
            {
                AccLogHandler.LogException("", ExpGetTrialAccessInfo);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ProcessMessage
        Description : To process message 
        Author : GOWRISHANKAR S
        Arguments : pstrTrialNames, pIntResendAttempts
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void ProcessMessage(string pstrTrialNames, int pIntResendAttempts)
        {
            StringBuilder lstrQuery = null;
            string[] strTrials = null;
            string lstrTrialName = string.Empty;
            DataTable dtMessage = null;
            DBHelper objDBHelper = null;
            int i = 0;
            int j = 0;
            int lintExecuteResult = 0;
            int lintNotifyErrorID = 0;
            string lstrSendTo = string.Empty;
            string lstrMsgSubject = string.Empty;
            string lstrMsgBody = string.Empty;
            string lstrSentDate = string.Empty;
            string lstrReturnMsg = string.Empty;
            SMTPNotify objSMTPMail = null;
            try
            {
                lstrQuery = new StringBuilder();
                objSMTPMail = new SMTPNotify();
                strTrials = pstrTrialNames.Split(',');
                for (i = 0; i < strTrials.Length; i++)
                {
                    lstrTrialName = strTrials[i].ToString().Trim();
                    lstrQuery.Length = 0;
                    lstrQuery.Append("SELECT NOTIFY_ERR_LOG.NOTIF_ERRID, NOTIFY_ERR_LOG.NOTIF_MAILS, NOTIFY_ERR_LOG.NOTIF_SUBJECT, ");
                    lstrQuery.Append("NOTIFY_ERR_LOG.NOTIF_BODY ");
                    lstrQuery.Append("FROM NOTIFY_ERR_LOG ");
                    lstrQuery.Append("WHERE NOTIFY_ERR_LOG.NOTIF_SENT_STATUS = 'N' ");
                    lstrQuery.Append("AND (SELECT COUNT(NOTIFY_MAILTRAILS.NOTIF_ERRID) FROM NOTIFY_MAILTRAILS ");
                    lstrQuery.Append("WHERE NOTIFY_ERR_LOG.NOTIF_ERRID = NOTIFY_MAILTRAILS.NOTIF_ERRID) < " + Convert.ToString(pIntResendAttempts));
                    objDBHelper = new DBHelper(lstrTrialName);
                    IDbConnection dconSchedule = objDBHelper.GetConnObject();
                    IDbTransaction dtrSchedule = dconSchedule.BeginTransaction();
                    dtMessage = new DataTable();
                    dtMessage = objDBHelper.FillDataTable(lstrQuery.ToString());
                    try
                    {
                        for (j = 0; j < dtMessage.Rows.Count; j++)
                        {
                            lintNotifyErrorID = Convert.ToInt32(dtMessage.Rows[j]["NOTIF_ERRID"]);
                            lstrSendTo = Convert.ToString(dtMessage.Rows[j]["NOTIF_MAILS"]);
                            lstrMsgSubject = Convert.ToString(dtMessage.Rows[j]["NOTIF_SUBJECT"]);
                            lstrMsgBody = Convert.ToString(dtMessage.Rows[j]["NOTIF_BODY"]);
                            lstrSentDate = string.Format("{0:MM/dd/yyyy HH:mm:ss}", System.DateTime.Now.ToUniversalTime());
                            lstrReturnMsg = objSMTPMail.SendSMTPNotify(lstrSendTo, lstrMsgBody, lstrMsgSubject);
                            if (lstrReturnMsg == "SUCCESS")
                            {
                                lstrQuery.Length = 0;
                                lstrQuery.Append("UPDATE NOTIFY_ERR_LOG Set NOTIFY_ERR_LOG.NOTIF_SENT_STATUS = 'Y' ");
                                lstrQuery.Append("WHERE NOTIFY_ERR_LOG.NOTIF_ERRID = '" + lintNotifyErrorID + "'");
                            }
                            else
                            {
                                lstrQuery.Length = 0;
                                lstrQuery.Append("UPDATE NOTIFY_ERR_LOG Set NOTIFY_ERR_LOG.NOTIF_SENT_STATUS = 'N' ");
                                lstrQuery.Append("WHERE NOTIFY_ERR_LOG.NOTIF_ERRID = '" + lintNotifyErrorID + "'");
                            }
                            lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrSchedule);
                            lstrQuery.Length = 0;
                            lstrQuery.Append("INSERT INTO NOTIFY_MAILTRAILS(NOTIFY_MAILTRAILS.NOTIF_ERRID,NOTIFY_MAILTRAILS.LOGINID, NOTIFY_MAILTRAILS.NOTIF_DATETIME) ");
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrQuery.Append("VALUES('" + lintNotifyErrorID + "','SYSTEM',TO_DATE('" + lstrSentDate + "','MM-DD-YYYY HH24:MI:SS')) ");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrQuery.Append("VALUES('" + lintNotifyErrorID + "','SYSTEM',CONVERT(DATETIME,'" + lstrSentDate + "',110)) ");
                            lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrSchedule);
                            lstrQuery.Length = 0;
                        }
                        dtrSchedule.Commit();
                    }
                    catch (Exception ExInternal)
                    {
                        dtrSchedule.Rollback();
                        AccLogHandler.LogMessage(lstrTrialName, ExInternal.ToString());
                    }
                    finally
                    {
                        dtrSchedule.Dispose();
                        objDBHelper.GetConnObject().Close();
                    }
                    dtMessage.Dispose();
                    objDBHelper = null;
                }
            }
            catch (Exception ExProcessMessage)
            {
                objDBHelper = null;
                AccLogHandler.LogMessage("", ExProcessMessage.ToString());
            }
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : PortalMessage
        Description : To process portal message 
        Author : GOWRISHANKAR S
        Arguments : pstrTrialNames
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void PortalMessage(string pstrTrialNames, int pintNoOfMinutesToAddPortal, string pstrSelectedWeekDay, string[] SelectedTime)
        {
            string[] strTrials = pstrTrialNames.Split(',');
            DateTime CurrentDateTime = System.DateTime.UtcNow;
            DateTime UtcDate = System.DateTime.UtcNow;
            //string[] TimeDiffwithDate;
            string[] HourMins;
            StringBuilder strQuery = new StringBuilder();
            string lstrUsers = string.Empty;
            string[] UserNames = null;
            string IndUserName = string.Empty;
            string tzDiff = string.Empty;
            string returnmsg = string.Empty;
            string shortTimeZone = string.Empty;
            int i = 0;
            DBHelper objDBHelper;
            DBHelper objDBHelperAdmin;
            string lstrQuery = string.Empty;
            DataTable dtblUsers;
            string sendTo = string.Empty;
            string lstrTrialName = string.Empty;
            SMTPNotify objSMTPMail = new SMTPNotify();
            int CurrentHour;
            int CurrentMins;
            DateTime CurrentDate;
            int SchHour;
            int SchMins;
            string strClientID = string.Empty;
            for (i = 0; i < strTrials.Length; i++)
            {
                lstrTrialName = strTrials[i].ToString().Trim();
                objDBHelper = new DBHelper(lstrTrialName);
                Login objLogin = new Login();
                strClientID = objLogin.GetClientIDByTrialName(lstrTrialName);
                objDBHelperAdmin = new DBHelper();
                lstrQuery = "SELECT SMTPADDRESS FROM ADDRESSBOOK WHERE NOTGRP = 'Y' AND NAME = 'STATUS'";
                lstrUsers = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));
                UserNames = lstrUsers.Split(',');
                for (int l = 0; l < UserNames.Length; l++)
                {
                    IndUserName = UserNames[l].ToString();
                    try
                    {
                        dtblUsers = new DataTable();
                        lstrQuery = "SELECT EMAILID, TIMEZONE FROM CTUSER WHERE LOGINID = '" + IndUserName + "' AND CLIENTID = "+strClientID+"";
                        dtblUsers = objDBHelperAdmin.FillDataTable(lstrQuery);
                        if (dtblUsers.Rows.Count>0)
                        {
                            sendTo = Convert.ToString(dtblUsers.Rows[0]["EMAILID"]);
                            shortTimeZone = Convert.ToString(dtblUsers.Rows[0]["TIMEZONE"]);
                        }
                    }
                    catch (Exception ExUserNames)
                    {
                        AccLogHandler.LogMessage(lstrTrialName,ExUserNames.ToString());
                    }
                    string strTimeZoneText=string.Empty;
                    string[] strarrTime = new string[2];
                    string strAllTimeZoneDetails = string.Empty;
                    strTimeZoneText = TimeZoneUtility.GetUserTimeZone(shortTimeZone);
                    strAllTimeZoneDetails = TimeZoneConversions.fn_GetTimeZone(strTimeZoneText);
                    strarrTime = strAllTimeZoneDetails.Split('|');
                    tzDiff = Convert.ToString(strarrTime[1]);
                    HourMins = tzDiff.Split('.');
                    CurrentHour = CurrentDateTime.Hour;
                    CurrentMins = CurrentDateTime.Minute;
                    CurrentDate = CurrentDateTime.Date;
                    SchHour = Convert.ToInt32(SelectedTime[0]);
                    SchMins = Convert.ToInt32(SelectedTime[1]);
                    if ((CurrentMins + pintNoOfMinutesToAddPortal) >= 60)
                    {
                        if (CurrentHour == 23)
                            CurrentHour = 0;
                        else
                            CurrentHour = CurrentHour + 1;
                        CurrentMins = 0;
                    }
                    if (CurrentDateTime.DayOfWeek.ToString().ToUpper() == pstrSelectedWeekDay.ToUpper())
                    {
                        if (SchHour == CurrentHour && (SchMins >= CurrentMins && SchMins <= (CurrentMins + pintNoOfMinutesToAddPortal)))
                        {
                            if (sendTo.Trim() != string.Empty)
                            {
                                returnmsg = objSMTPMail.SendSMTPNotify(sendTo, ProcessportalEntries(IndUserName, lstrTrialName, tzDiff), "Trial: " + lstrTrialName + " - " + "Tasks Snapshot");
                            }
                        }
                    }
                }
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ProcessportalEntries
        Description : To process portal entries
        Author : GOWRISHANKAR S
        Arguments : pstrIndUserName, pstrTrialName, pstrTzDiff
        Returns : string (MailBody)
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string ProcessportalEntries(string pstrIndUserName, string pstrTrialName, string pstrTzDiff)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            StringBuilder lstrMailBody = new StringBuilder();
            string TableBorder = "style='BORDER-TOP: #6699cc 1px solid;BORDER-BOTTOM: #6699cc 1px solid;BORDER-LEFT: #6699cc 1px solid;BORDER-RIGHT: #6699cc 1px solid'";
            string HeaderStyle = "style='background-color:#ccccff;FONT-FAMILY: Verdana, Arial, Helvetica, sans-serif;FONT-SIZE: 16px;FONT-WEIGHT: bold'";
            string RowStyle = "style='background-color:#f1f5f8;FONT-FAMILY: Verdana, Arial, Helvetica, sans-serif;FONT-SIZE: 12px;FONT-WEIGHT: normal'";
            string AlternateRowStyle = "style='background-color:#ffffff;FONT-FAMILY: Verdana, Arial, Helvetica, sans-serif;FONT-SIZE: 12px;FONT-WEIGHT: normal'";
            StringBuilder lstrQuery = new StringBuilder();
            DataTable dtblSites = new DataTable();
            DataTable dtblQueryStatus = new DataTable();
            DataTable dtblVisitReminder = new DataTable();
            string lstrSiteIds = string.Empty;
            int i = 0;
            int NewQueryStatus = 0;
            int PendQueryStatus = 0;
            int UpdQueryStatus = 0;
            int ResQueryStatus = 0;
            int PrnQueryStatus = 0;
            int QCCQueryStatus = 0;
            int ESigStatus = 0;
            int VisitReminderCount = 0;
            int UnReadMail = 0;
            System.Object[] strTaskArray = new System.Object[3];
            Mail objMail = new Mail();
            Login objLogin = new Login();
            int lintAppointments = 0;
            int lintInvitations = 0;
            try
            {
                objLogin.getCalendarPersonalizedSummary(pstrIndUserName, pstrTrialName, pstrTzDiff, ref lintAppointments, ref lintInvitations);
                UnReadMail = objMail.GetPersonalizedSummaryForMail(pstrTrialName, pstrIndUserName);
                strTaskArray = objLogin.getTasksPersonalizedSummary(pstrIndUserName, pstrTrialName, pstrTzDiff);
                //Following statements added to show "0" if there is no value return from COM
                if (Convert.ToString(strTaskArray[0]) == string.Empty)
                    strTaskArray[0] = "0";
                if (Convert.ToString(strTaskArray[1]) == string.Empty)
                    strTaskArray[1] = "0";
                if (Convert.ToString(strTaskArray[2]) == string.Empty)
                    strTaskArray[2] = "0";

                #region getQueryPersonalization
                    try
                    {
                        lstrQuery.Length = 0;
                        #region "SiteIds"
                        CoreLibrary.User objUser = new CoreLibrary.User();
                        lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrIndUserName);
                        if (lstrSiteIds.Length > 0)
                            lstrSiteIds = lstrSiteIds.TrimEnd(',');
                        else
                            lstrSiteIds = "0";
                        #endregion "SiteIds"
                        #region "Forms to be Signed"
                        lstrQuery.Length = 0;

                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            lstrQuery.Append("SELECT /*+ RULE */ COUNT(DISTINCT A.CRFOBJECTID) NUMREC FROM CRFVISITSECTIONS C, CRFDATA A WHERE C.ESIGSTATUS IN ('RQ', 'IV') AND ");
                            lstrQuery.Append("A.CRFOBJECTID = C.CRFOBJECTID AND ");
                            lstrQuery.Append("A.ESIGSTATUS NOT IN ('SD') AND C.STATUS IN ('Q', 'I', 'C') AND (A.STATUS || A.LOCKSTATUS NOT IN ('ST', 'ET')) ");
                            if (lstrSiteIds != "-10000")
                                lstrQuery.Append("AND SITEID IN (" + lstrSiteIds + ")");

                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            lstrQuery.Append("SELECT /*+ RULE */ COUNT(DISTINCT A.CRFOBJECTID) NUMREC FROM CRFVISITSECTIONS C, CRFDATA A WHERE C.ESIGSTATUS IN ('RQ', 'IV') AND ");
                            lstrQuery.Append("A.CRFOBJECTID = C.CRFOBJECTID AND ");
                            lstrQuery.Append("A.ESIGSTATUS NOT IN ('SD') AND C.STATUS IN ('Q', 'I', 'C') AND (RTRIM(LTRIM(A.STATUS))+RTRIM(LTRIM(A.LOCKSTATUS)) NOT IN ('ST', 'ET')) ");
                            if (lstrSiteIds != "-10000")
                                lstrQuery.Append("AND SITEID IN (" + lstrSiteIds + ")");
                        }
                        ESigStatus = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
                        #endregion "Forms to be Signed"
                        #region "Clinical Personalization"
                        lstrQuery.Length = 0;
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            lstrQuery.Append("SELECT SUM(DECODE(STATUS,'A',1,0)) NEWQRY, SUM(DECODE(STATUS,'P',1,0)) PENDQRY, ");
                            lstrQuery.Append("SUM(DECODE(STATUS,'U',1,0)) UPDQRY, SUM(DECODE(STATUS,'R',1,0)) RESQRY, ");
                            lstrQuery.Append("SUM(DECODE(STATUS,'Q',1,0)) PRNQRY,  SUM(DECODE(STATUS,'B',1,0)) QCQRY ");
                            lstrQuery.Append("FROM QUERYMASTER WHERE QUERYID IN ( SELECT qd.QueryID from crfdata crfd, querydetails qd where qd.crfobjectid = crfd.crfobjectid ");
                            if (lstrSiteIds != "-10000")
                                lstrQuery.Append(" AND SITEID IN (" + lstrSiteIds + ") ");
                            lstrQuery.Append(" )");
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            lstrQuery.Append("SELECT SUM(CONVERT(FLOAT, CASE STATUS WHEN 'A' THEN 1 ELSE 0 END)) NEWQRY, ");
                            lstrQuery.Append("SUM(CONVERT(FLOAT, CASE STATUS WHEN 'P' THEN 1 ELSE 0 END)) PENDQRY, ");
                            lstrQuery.Append("SUM(CONVERT(FLOAT, CASE STATUS WHEN 'U' THEN 1 ELSE 0 END)) UPDQRY, ");
                            lstrQuery.Append("SUM(CONVERT(FLOAT, CASE STATUS WHEN 'R' THEN 1 ELSE 0 END)) RESQRY, ");
                            lstrQuery.Append("SUM(CONVERT(FLOAT, CASE STATUS WHEN 'Q' THEN 1 ELSE 0 END)) PRNQRY, ");
                            lstrQuery.Append("SUM(CONVERT(FLOAT, CASE STATUS WHEN 'B' THEN 1 ELSE 0 END)) QCQRY ");
                            lstrQuery.Append("FROM QUERYMASTER WHERE QUERYID IN ( SELECT qd.QueryID from crfdata crfd, querydetails qd where qd.crfobjectid = crfd.crfobjectid ");
                            if (lstrSiteIds != "-10000")
                                lstrQuery.Append(" AND SITEID IN (" + lstrSiteIds + ") ");
                            lstrQuery.Append(" )");
                        }
                        
                        dtblQueryStatus = objDBHelper.FillDataTable(lstrQuery.ToString());


                        if (dtblQueryStatus.Rows.Count>0)
                        {
                            NewQueryStatus = Convert.ToInt32(dtblQueryStatus.Rows[0]["NEWQRY"]);
                            PendQueryStatus = Convert.ToInt32(dtblQueryStatus.Rows[0]["PENDQRY"]);
                            UpdQueryStatus = Convert.ToInt32(dtblQueryStatus.Rows[0]["UPDQRY"]);
                            ResQueryStatus = Convert.ToInt32(dtblQueryStatus.Rows[0]["RESQRY"]);
                            PrnQueryStatus = Convert.ToInt32(dtblQueryStatus.Rows[0]["PRNQRY"]);
                            QCCQueryStatus = Convert.ToInt32(dtblQueryStatus.Rows[0]["QCQRY"]);
                        }
                        #endregion "Clinical Personalization"
                        #region "Visit Reminder"
                        lstrQuery.Length = 0;
                        lstrQuery.Append("SELECT Count(SUBJECTID) FROM ");
                        lstrQuery.Append("(SELECT SITE.SITEID, SITE.SITEIDENTIFIER,CRFDATA.SUBJECTID ,ALLVISITLIST.VISITNAME as VISITNAME, CRFVISITS.VISITID, ");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery.Append("(SELECT TO_CHAR(SYSDATE,'mm/dd/yyyy')FROM DUAL) ");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery.Append("(SELECT CONVERT(VARCHAR(23), GETDATE(), 101)) ");
                        lstrQuery.Append(" AS CURRENTDATE, CRFDATA.CRFOBJECTID FROM CRFDATA ");
                        lstrQuery.Append("INNER JOIN CRFVISITS ON CRFVISITS.CRFOBJECTID = CRFDATA.CRFOBJECTID INNER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = CRFVISITS.VISITID ");
                        lstrQuery.Append("INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery.Append("WHERE ALLVISITLIST.VISITTYPE IN(0,1) AND NVL(ALLVISITLIST.DAYSFROMENROLLMENT,0) <> 0 AND ALLVISITLIST.REMINDERREQUIRED = 1 ");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery.Append("WHERE ALLVISITLIST.VISITTYPE IN(0,1) AND ISNULL(ALLVISITLIST.DAYSFROMENROLLMENT,0) <> 0 AND ALLVISITLIST.REMINDERREQUIRED = 1 ");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery.Append("AND TO_CHAR((CRFDATA.ENROLLMENTDATE + ALLVISITLIST.DAYSFROMENROLLMENT),'mm/dd/yyyy') = (SELECT TO_CHAR(SYSDATE,'mm/dd/yyyy') FROM DUAL) ");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery.Append("AND CONVERT(VARCHAR(23), dateadd(day,ALLVISITLIST.DAYSFROMENROLLMENT,CRFDATA.ENROLLMENTDATE), 101)  = (SELECT CONVERT(VARCHAR(23), GETDATE(), 101)) ");
                        if (lstrSiteIds != "-10000")
                            lstrQuery.Append("AND SITE.SITEID IN (" + lstrSiteIds + " ) ");
                        lstrQuery.Append(" AND CRFDATA.CRFOBJECTID NOT IN( ");
                        lstrQuery.Append("SELECT d.CRFOBJECTID FROM CRFDATA a, SITE b, CRFVISITS c, VISITREMINDERLIST d, ");
                        lstrQuery.Append("ALLVISITLIST e WHERE d.REMINDERDATE IS NOT NULL AND e.REMINDERREQUIRED = 1 AND e.VISITID = d.VISITID AND b.SITEID = a.SITEID AND c.CRFOBJECTID = a.CRFOBJECTID AND d.CRFOBJECTID = a.CRFOBJECTID ");
                        lstrQuery.Append("AND c.VISITID = d.VISITID ");
                        if (lstrSiteIds != "-10000")
                            lstrQuery.Append("AND b.SITEID IN (" + lstrSiteIds + " ) ");
                        lstrQuery.Append(") UNION  SELECT b.siteid, b.SITEIDENTIFIER,a.SUBJECTID ,e.VISITNAME as VISITNAME, d.VISITID , ");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery.Append("(SELECT TO_CHAR(SYSDATE,'mm/dd/yyyy')FROM DUAL) ");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery.Append("(SELECT CONVERT(VARCHAR(23), GETDATE(), 101)) ");
                        lstrQuery.Append("AS CURRENTDATE, a.CRFOBJECTID FROM CRFDATA a, SITE b, CRFVISITS c, VISITREMINDERLIST d,ALLVISITLIST e ");
                        lstrQuery.Append("WHERE d.REMINDERDATE IS NOT NULL AND e.REMINDERREQUIRED = 1 AND e.VISITID = d.VISITID AND b.SITEID = a.SITEID AND c.CRFOBJECTID = a.CRFOBJECTID AND d.CRFOBJECTID = a.CRFOBJECTID ");
                        lstrQuery.Append("AND c.VISITID = d.VISITID AND ");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery.Append(" TO_CHAR((d.REMINDERDATE),'mm/dd/yyyy') = (SELECT TO_CHAR(SYSDATE,'mm/dd/yyyy')FROM DUAL) ");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery.Append(" CONVERT(VARCHAR(23), (d.REMINDERDATE), 101) = (SELECT CONVERT(VARCHAR(23), GETDATE(), 101)) ");
                        if (lstrSiteIds != "-10000")
                            lstrQuery.Append("AND b.SITEID IN (" + lstrSiteIds + " ) ");
                        lstrQuery.Append(" ) A ");
                        VisitReminderCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
                        #endregion "Visit Reminder"
                    }
                    catch (Exception ExQueryPersonalization)
                    {
                        AccLogHandler.LogMessage(pstrTrialName, ExQueryPersonalization.ToString());
                    }
                    finally
                    {
                        dtblSites.Dispose();
                        dtblQueryStatus.Dispose();
                        dtblVisitReminder.Dispose();
                        
                    }
                #endregion getQueryPersonalization

                #region "BuilMainBody"
                    lstrMailBody.Append("<table width='330PX' border='0' cellpadding='2' cellspacing='2' " + TableBorder + ">");
                    lstrMailBody.Append("<tr valign='top'>");
                    lstrMailBody.Append("<td align='left' valign='top'>");
                    lstrMailBody.Append("<table>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td align='left' valign='top' width='50%'>");
                    lstrMailBody.Append("<table width='100%'>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td colspan='3' " + HeaderStyle + ">");
                    lstrMailBody.Append("CLINICAL");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append("Forms to be signed");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append(ESigStatus.ToString());
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append("Queries to review");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append(NewQueryStatus.ToString());
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append("Queries to answer");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append(PendQueryStatus.ToString());
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append("Queries to approve:");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append(UpdQueryStatus.ToString());
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append("Queries to commit:");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append(ResQueryStatus.ToString());
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append("Queries to print");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append(PrnQueryStatus.ToString());
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append("Queries to QC");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append(QCCQueryStatus.ToString());
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append("Visit Reminder");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append(VisitReminderCount.ToString());
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("</table>");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td align='left' valign='top' width='50%'>");
                    lstrMailBody.Append("<table width='100%'>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td colspan='3' " + HeaderStyle + ">");
                    lstrMailBody.Append("SCHEDULE");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append("Appointments");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append(Convert.ToString(lintAppointments));
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append("Meeting invitations");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append(Convert.ToString(lintInvitations));
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append("Unread Messages");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append(UnReadMail.ToString());
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append("Assigned tasks");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append(Convert.ToString(strTaskArray[0]));
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append("Tasks due today");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + RowStyle + ">");
                    lstrMailBody.Append(Convert.ToString(strTaskArray[1]));
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("<tr>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append("Overdue tasks");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">:</td>");
                    lstrMailBody.Append("<td " + AlternateRowStyle + ">");
                    lstrMailBody.Append(Convert.ToString(strTaskArray[2]));
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("</table>");
                    lstrMailBody.Append("</td>");
                    lstrMailBody.Append("</tr>");
                    lstrMailBody.Append("</table>"); // End of Main Table
                #endregion "BuildMailBody"
                return lstrMailBody.ToString();
            }
            catch (Exception ExProcessportalEntries)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExProcessportalEntries.ToString());
                return string.Empty;
            }
        }

        private bool fn_GetStatusEnabledForNotf(string pstrStatus, string pstrLevel, string pstrTrialName)
        {
            try
            {
                if (pstrLevel == "SECTION")
                {
                    return true;
                }
                else if (pstrLevel == "VISIT")
                {
                    return true;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ExGetStatusEnabledForNotf)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExGetStatusEnabledForNotf.ToString());
                return false;
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NotifyGroupSubject
        Description : Notifies users when status of a Subject changes.
        Author : SaranyaDevi G
        Arguments : pstrTrialName, pstrSubjectId, pstrSiteId, pstrSubjectStatus
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool NotifyGroupSubject(string pstrSubjectId, string pstrSiteId, string pstrSubjectStatus, string pstrTrialName, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string strSubjectNotification = string.Empty;
            string strMsgSubject = string.Empty;
            string strSubjectDecodeStatus = string.Empty;
            string strMsgBody = string.Empty;
            string strEmailIds = string.Empty;
            string strNotifyData = string.Empty;
            string strMobileNoList = string.Empty;
            string strSMSResult = string.Empty;
            SMTPNotify objSMTPMail = null;
            SMSGateWay objSMSGateWay = null;
            string strUpdateFlag = string.Empty;
            bool blnStatus = false;
            try
            {
                objSMTPMail = new SMTPNotify();
                //Check whether the Status for the Subject is enabled for the notification
                bool blnStatusEnabledForNotf = fn_GetStatusEnabledForNotf(pstrSubjectStatus, "SUBJECT", pstrTrialName);
                if (!blnStatusEnabledForNotf)
                {
                    return blnStatusEnabledForNotf;
                }
                //Send a SMTP mail for the user who have Subject notifications
                string strData = fn_GetUsersForNotification("SUBJECT", "", "", pstrSubjectId, pstrSubjectStatus, pstrTrialName, ref strMobileNoList, pobjDBHelper, pobjTrans);
                if (strData == "ERROR")
                {
                    return false;
                }
                string[] arrEmailDetails = strData.Split('|');
                if (strData != "")
                {
                    
                    strMsgSubject = "Notification for Subject " + arrEmailDetails[4].ToString() + ", Site Id: " + arrEmailDetails[3].ToString() + ", Trial Name: " + pstrTrialName;
                    strMsgBody = "<HTML>";
                    strMsgBody = strMsgBody + "<HEAD>";
                    strMsgBody = strMsgBody + "<TITLE>Notification for Subject " + arrEmailDetails[4].ToString() + "</TITLE>";
                    strMsgBody = strMsgBody + "</HEAD>";
                    strMsgBody = strMsgBody + "<BODY><br>";
                    strMsgBody = strMsgBody + "<P align='justify'><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                    strMsgBody = strMsgBody + "Subject's <b>" + arrEmailDetails[4].ToString() + " (" + arrEmailDetails[4].ToString() + ") </b> status has changed to - <b>" + arrEmailDetails[6].ToString();
                    strMsgBody = strMsgBody + "</FONT></P>";
                    strMsgBody = strMsgBody + "<hr noshade style='COLOR:black; HEIGHT:1px'>";
                    strMsgBody = strMsgBody + "<p align=justify><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                    strMsgBody = strMsgBody + "<b>Trial Name:&nbsp;" + pstrTrialName + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Site Id:&nbsp;" + arrEmailDetails[3].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "</font></p>";
                    strMsgBody = strMsgBody + "</BODY>";
                    strMsgBody = strMsgBody + "</HTML>";
                    strSubjectDecodeStatus = arrEmailDetails[5].ToString();
                    strEmailIds = arrEmailDetails[0].ToString();
                    try
                    {
                        strSubjectNotification = objSMTPMail.SendSMTPNotify(arrEmailDetails[0].ToString().Replace(",,", ","), strMsgBody, strMsgSubject);
                        strNotifyData = strMsgSubject + ", Subject Status: " + strSubjectDecodeStatus;
                        if (strSubjectNotification == "SUCCESS")
                        {
                            strUpdateFlag = "Y";
                            blnStatus = true;
                        }
                        else
                        {
                            strUpdateFlag = "N";
                            blnStatus = false;
                        }
                    }
                    catch
                    {
                        strUpdateFlag = "N";
                        blnStatus = false;
                    }
                    fn_WriteErrorLogDB(pstrTrialName, "SUBJECT", strNotifyData, strMsgSubject, strMsgBody, strEmailIds, strSubjectNotification, strUpdateFlag, pstrSubjectId, "", "", "", "");
                }
                if (strMobileNoList != "")
                {
                    StringBuilder strMessageBody = new StringBuilder();
                    strMessageBody.Append("Notification for Subject " + arrEmailDetails[4].ToString());
                    strMessageBody.Append(" Subject's <b>" + arrEmailDetails[4].ToString() + " (" + arrEmailDetails[4].ToString() + ")");
                    strMessageBody.Append(" Trial Name:" + pstrTrialName);
                    strMessageBody.Append(" Site Id:" + arrEmailDetails[3].ToString());
                    objSMSGateWay = new SMSGateWay();
                    objSMSGateWay.SendSMS(pstrTrialName, strMessageBody.ToString(), strMobileNoList, ref strSMSResult);
                    strNotifyData = strMsgSubject + ", Subject Status: " + strSubjectDecodeStatus;
                    if (strSMSResult == "Success")
                    {
                        strUpdateFlag = "Y";
                        blnStatus = true;
                    }
                    else
                    {
                        strUpdateFlag = "N";
                        blnStatus = false;
                    }
                }
                return blnStatus;
            }
            catch (Exception ExNotifyGroupSubject)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExNotifyGroupSubject.ToString());
                return false;
            }
            finally
            {
                if (objSMTPMail != null)
                {
                    objSMTPMail = null;
                }
                if (objSMSGateWay != null)
                {
                    objSMSGateWay = null;
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NotifyGroupVisit
        Description : Notifies users when status of a visit changes.
        Author : SaranyaDevi G
        Arguments : pstrTrialName, pstrSubjectId, pstrSiteId, pstrSubjectStatus,pstrVisitStatus
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool NotifyGroupVisit(string pstrVisitId, string pstrSubjectId, string pstrSiteId, string pstrVisitStatus, string pstrTrialName)
        {
            string strMsgSubject = string.Empty;
            string strVisitDecodeSts = string.Empty;
            string strMsgBody = string.Empty;
            string strEmailIds = string.Empty;
            string strScreeningId = string.Empty;
            string strVisitNotification = "";
            string strMobileNoList = string.Empty;
            string strSMSResult = string.Empty;
            SMTPNotify objSMTPMail = null;
            SMSGateWay objSMSGateWay = null;
            string strNotifyData = string.Empty;
            string strUpdateFlag = string.Empty;
            bool blnStatus = false;
            try
            {
                //string Y/N whether notification is sent                
                //Check whether the Status for the Visit is enabled for the notification
                bool blnStatusEnabledForNotf = fn_GetStatusEnabledForNotf(pstrVisitStatus, "VISIT", pstrTrialName);
                if (!blnStatusEnabledForNotf)
                {
                    return blnStatusEnabledForNotf;
                }
                //Get the User groups who have notification Enabled for Sections
                //Send a SMTP mail for the user who have Section notifications
                string strData = fn_GetUsersForNotification("VISIT", "", pstrVisitId, pstrSubjectId, pstrVisitStatus, pstrTrialName, ref strMobileNoList, null, null);
                if (strData == "ERROR")
                {
                    return false;
                }
                string[] arrEmailDetails = strData.Split('|');
                if (strData != "")
                {
                   
                    strMsgSubject = "Notification for VISIT " + arrEmailDetails[2].ToString() + ", Subject Id: " + arrEmailDetails[4].ToString() + ", Site Id: " + arrEmailDetails[3].ToString() + ", Trial Name: " + pstrTrialName;
                    strMsgBody = "<HTML>";
                    strMsgBody = strMsgBody + "<HEAD>";
                    strMsgBody = strMsgBody + "<TITLE>Notification for Visit " + arrEmailDetails[2].ToString() + "</TITLE>";
                    strMsgBody = strMsgBody + "</HEAD>";
                    strMsgBody = strMsgBody + "<BODY><br>";
                    strMsgBody = strMsgBody + "<P align='justify'><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                    strMsgBody = strMsgBody + "Visit <b>" + arrEmailDetails[2].ToString() + "</b> status has changed to - <b>" + arrEmailDetails[6].ToString();
                    strMsgBody = strMsgBody + "</FONT></P>";
                    strMsgBody = strMsgBody + "<hr noshade style='COLOR:black; HEIGHT:1px'>";
                    strMsgBody = strMsgBody + "<p align=justify><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                    strMsgBody = strMsgBody + "<b>Trial Name:&nbsp;" + pstrTrialName + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Site Id:&nbsp;" + arrEmailDetails[3].ToString() + "</b><br>";
                    strScreeningId = arrEmailDetails[5].ToString();
                    strMsgBody = strMsgBody + "<b>Screening Id:&nbsp;" + strScreeningId + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Subject Id:&nbsp;" + arrEmailDetails[4].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "</font></p>";
                    strMsgBody = strMsgBody + "</BODY>";
                    strMsgBody = strMsgBody + "</HTML>";
                    strEmailIds = arrEmailDetails[0].ToString();
                    strVisitDecodeSts = arrEmailDetails[5].ToString();
                    objSMTPMail = new SMTPNotify();
                    try
                    {
                        strVisitNotification = objSMTPMail.SendSMTPNotify(arrEmailDetails[0].ToString().Replace(",,", ","), strMsgBody, strMsgSubject);
                        strNotifyData = strMsgSubject + ", Screening Id: " + strScreeningId + ", Visit Status: " + strVisitDecodeSts;
                        if (strVisitNotification == "SUCCESS")
                        {
                            strUpdateFlag = "Y";
                            blnStatus = true;
                        }
                        else
                        {
                            strUpdateFlag = "N";
                            blnStatus = false;
                        }
                    }
                    catch
                    {
                        strUpdateFlag = "N";
                        blnStatus = false;
                    }
                    fn_WriteErrorLogDB(pstrTrialName, "VISIT", strNotifyData, strMsgSubject, strMsgBody, strEmailIds, strVisitNotification, strUpdateFlag, pstrSubjectId, pstrVisitId, "", "", "");
                    
                }
                if (strMobileNoList != "")
                {
                    StringBuilder strMessageBody = new StringBuilder();
                    strMessageBody.Append("Notification for Visit " + arrEmailDetails[2].ToString());
                    strMessageBody.Append(" Visit: " + arrEmailDetails[2].ToString() + " status has changed to " + arrEmailDetails[6].ToString());
                    strMessageBody.Append(" Trial Name:" + pstrTrialName);
                    strMessageBody.Append(" Site Id:" + arrEmailDetails[3].ToString());
                    strMessageBody.Append(" Screening Id:" + strScreeningId);
                    strMessageBody.Append(" Subject Id:" + arrEmailDetails[4].ToString());
                    objSMSGateWay = new SMSGateWay();
                    objSMSGateWay.SendSMS(pstrTrialName, strMessageBody.ToString(), strMobileNoList, ref strSMSResult);
                    strNotifyData = strMsgSubject + ", Screening Id: " + strScreeningId + ", Visit Status: " + strVisitDecodeSts;
                    if (strSMSResult == "Success")
                    {
                        strUpdateFlag = "Y";
                        blnStatus = true;
                    }
                    else
                    {
                        strUpdateFlag = "N";
                        blnStatus = false;
                    }
                }
                return blnStatus;
                
            }
            catch (Exception ExNotifyGroupVisit)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExNotifyGroupVisit.ToString());
                return false;
            }
            finally
            {
                if (objSMTPMail != null)
                {
                    objSMTPMail = null;
                }
                if (objSMSGateWay != null)
                {
                    objSMSGateWay = null;
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NotifyGroupSection
        Description : Notifies users when status of a visit changes.
        Author : SaranyaDevi G
        Arguments : pstrSectionId, pstrVisitId, pstrSubjectId, pstrSiteId,pstrSectionStatus,pstrTrialName
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool NotifyGroupSection(string pstrSectionId, string pstrVisitId, string pstrSubjectId, string pstrSiteId, string pstrSectionStatus, string pstrTrialName)
        {
            string strSectionNotification = string.Empty;
            string strMsgSubject = string.Empty;
            string strSectionDecodeSts = string.Empty;
            string strVisitName = string.Empty;
            string strMsgBody = string.Empty;
            string strEmailIds = string.Empty;
            string strScreeningId = string.Empty;
            string strMobileNoList = string.Empty;
            string strSMSResult = string.Empty;
            SMTPNotify objSMTPMail = null;
            SMSGateWay objSMSGateWay = null;
            string strUpdateFlag = string.Empty;
            string strNotifyData = string.Empty;
            bool blnStatus = false;
            try
            {
                objSMTPMail = new SMTPNotify();
                //Check whether the Status for the section is enabled for the notification
                bool blnStatusEnabledForNotf = fn_GetStatusEnabledForNotf(pstrSectionStatus, "SECTION", pstrTrialName);
                if (!blnStatusEnabledForNotf)
                {
                    return blnStatusEnabledForNotf;
                }

                //Get the User groups who have notification Enabled for Sections
                //Send a SMTP mail for the user who have Section notifications
                string strData = fn_GetUsersForNotification("SECTION", pstrSectionId, pstrVisitId, pstrSubjectId, pstrSectionStatus, pstrTrialName, ref strMobileNoList, null, null);
                if (strData == "ERROR")
                {
                    return false;
                }
                string[] arrEmailDetails = strData.Split('|');
                if (strData != "")
                {
                   
                    strMsgSubject = "Notification for Section " + arrEmailDetails[1].ToString() + ", Subject Id: " + arrEmailDetails[4].ToString() + ", Site Id: " + arrEmailDetails[3].ToString() + ", Trial Name: " + pstrTrialName;
                    strMsgBody = "<HTML>";
                    strMsgBody = strMsgBody + "<HEAD>";
                    strMsgBody = strMsgBody + "<TITLE>Notification for Section " + arrEmailDetails[1].ToString() + "</TITLE>";
                    strMsgBody = strMsgBody + "</HEAD>";
                    strMsgBody = strMsgBody + "<BODY><br>";
                    strMsgBody = strMsgBody + "<P align='justify'><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                    strMsgBody = strMsgBody + "Section <b>" + arrEmailDetails[1].ToString() + "</b> status has changed to - <b>" + arrEmailDetails[6].ToString();
                    strMsgBody = strMsgBody + "</FONT></P>";
                    strMsgBody = strMsgBody + "<hr noshade style='COLOR:black; HEIGHT:1px'>";
                    strMsgBody = strMsgBody + "<p align=justify><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                    strMsgBody = strMsgBody + "<b>Trial Name:&nbsp;" + pstrTrialName + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Site Id:&nbsp;" + arrEmailDetails[3].ToString() + "</b><br>";
                    strScreeningId = arrEmailDetails[5].ToString();
                    strMsgBody = strMsgBody + "<b>Screening Id:&nbsp;" + arrEmailDetails[5].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Subject Id:&nbsp;" + arrEmailDetails[4].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Visit Name:&nbsp;" + arrEmailDetails[2].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "</font></p>";
                    strMsgBody = strMsgBody + "</BODY>";
                    strMsgBody = strMsgBody + "</HTML>";
                    strSectionDecodeSts = arrEmailDetails[5].ToString();
                    strVisitName = arrEmailDetails[2].ToString();
                    strEmailIds = arrEmailDetails[0].ToString();
                    try
                    {
                        strSectionNotification = objSMTPMail.SendSMTPNotify(arrEmailDetails[0].ToString().Replace(",,", ","), strMsgBody, strMsgSubject);
                        strNotifyData = strMsgSubject + ", Screening Id: " + strScreeningId + ", Visit Name: " + strVisitName + ", Section Status: " + strSectionDecodeSts;
                        if (strSectionNotification == "SUCCESS")
                        {
                            strUpdateFlag = "Y";
                            blnStatus = true;
                        }
                        else
                        {
                            strUpdateFlag = "N";
                            blnStatus = false;
                        }
                    }
                    catch
                    {
                        strUpdateFlag = "N";
                        blnStatus = false;
                    }
                    fn_WriteErrorLogDB(pstrTrialName, "SECTION", strNotifyData, strMsgSubject, strMsgBody, strEmailIds, strSectionNotification, strUpdateFlag, pstrSubjectId, pstrVisitId, pstrSectionId, "", "");
                }
               
                
                if (strMobileNoList != "")
                {
                    StringBuilder strMessageBody = new StringBuilder();
                    strMessageBody.Append("Notification for Section " + arrEmailDetails[1].ToString());
                    strMessageBody.Append(" Section " + arrEmailDetails[1].ToString() + "status has changed to " + arrEmailDetails[6].ToString());
                    strMessageBody.Append(" Trial Name:" + pstrTrialName);
                    strMessageBody.Append(" Site Id:" + arrEmailDetails[3].ToString());
                    strMessageBody.Append(" Screening Id:" + arrEmailDetails[5].ToString());
                    strMessageBody.Append(" Subject Id:" + arrEmailDetails[4].ToString());
                    strMessageBody.Append(" Visit Name:" + arrEmailDetails[2].ToString());
                    objSMSGateWay = new SMSGateWay();
                    objSMSGateWay.SendSMS(pstrTrialName, strMessageBody.ToString(), strMobileNoList, ref strSMSResult);
                    if (strSMSResult == "Success")
                    {
                        strUpdateFlag = "Y";
                        blnStatus = true;
                    }
                    else
                    {
                        strUpdateFlag = "N";
                        blnStatus = false;
                    }
                    
                }
                return blnStatus;
            }
            catch (Exception ExNotifyGroupSection)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExNotifyGroupSection.ToString());
                return false;
            }
            finally
            {
                if (objSMTPMail != null)
                {
                    objSMTPMail = null;
                }
                if (objSMSGateWay != null)
                {
                    objSMSGateWay = null;
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NotifyGroupRule
        Description : Notifies users when a rule fails
        Author : SaranyaDevi G
        Arguments : pstrRuleId, pstrSectionId, pstrVisitId, pstrSubjectId, pstrSiteId, pstrTrialName
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool NotifyGroupRule(string pstrRuleId, string pstrSectionId, string pstrVisitId, string pstrSubjectId, string pstrSiteId, string pstrTrialName)
        {
            string strData = string.Empty;
            string strRuleNotification = string.Empty;
            string strMobileNoList = string.Empty;
            string strMsgSubject = string.Empty;
            string strRuleText = string.Empty;
            string strMsgBody = string.Empty;
            string strEmailIds = string.Empty;
            string strSMSResult = string.Empty;
            SMTPNotify objSMTPMail = null;
            SMSGateWay objSMSGateWay = null;
            string strUpdateFlag = string.Empty;
            string strNotifyData = string.Empty;
            bool blnStatus = false;
            try
            {
                //Get the list of users who are associated with the Rule Id for receiving notifications.
                strData = fn_GetUsersForRuleNotification(pstrRuleId, pstrSectionId, pstrVisitId, pstrSubjectId, pstrTrialName, "", ref strMobileNoList);
                if (strData == "ERROR")
                {
                    return false;
                }
                string[] arrEmailDetails = strData.Split('|');
                if (strData != "")
                {
                    
                    strMsgSubject = "Notification for Rule " + arrEmailDetails[1].ToString() + ", Subject Id: " + arrEmailDetails[6].ToString() + ", Site Id: " + arrEmailDetails[5].ToString() + ", Trial Name: " + pstrTrialName;
                    strMsgBody = "";
                    strMsgBody = "<HTML>";
                    strMsgBody = strMsgBody + "<HEAD>";
                    strMsgBody = strMsgBody + "<TITLE>Rule Notification for " + arrEmailDetails[1].ToString() + "</TITLE>";
                    strMsgBody = strMsgBody + "</HEAD>";
                    strMsgBody = strMsgBody + "<BODY><br>";
                    strMsgBody = strMsgBody + "<P align='justify'><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                    strMsgBody = strMsgBody + arrEmailDetails[2].ToString();
                    strMsgBody = strMsgBody + "</FONT></P>";
                    strMsgBody = strMsgBody + "<hr noshade style='COLOR:black; HEIGHT:1px'>";
                    strMsgBody = strMsgBody + "<p align=justify><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                    strMsgBody = strMsgBody + "<b>Trial Name:&nbsp;" + pstrTrialName + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Site Id:&nbsp;" + arrEmailDetails[5].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Screening Id:&nbsp;" + arrEmailDetails[7].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Subject Id:&nbsp;" + pstrSubjectId + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Visit Name:&nbsp;" + arrEmailDetails[4].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Section Name:" + arrEmailDetails[3].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "</font></p>";
                    strMsgBody = strMsgBody + "</BODY>";
                    strMsgBody = strMsgBody + "</HTML>";
                    strRuleText = arrEmailDetails[2].ToString();
                    strEmailIds = arrEmailDetails[0].ToString();
                    objSMTPMail = new SMTPNotify();
                    try
                    {
                        strRuleNotification = objSMTPMail.SendSMTPNotify(arrEmailDetails[0].ToString().Replace(",,", ","), strMsgBody, strMsgSubject);                        
                        strNotifyData = strMsgSubject + ", Rule Text: " + strRuleText;
                        if (strRuleNotification == "SUCCESS")
                        {
                            strUpdateFlag = "Y";
                            blnStatus = true;
                        }
                        else
                        {
                            strUpdateFlag = "N";
                            blnStatus = false;
                        }
                    }
                    catch
                    {
                        strUpdateFlag = "N";
                        blnStatus = false;
                    }
                    fn_WriteErrorLogDB(pstrTrialName, "RULE", strNotifyData, strMsgSubject, strMsgBody, strEmailIds, strRuleNotification, strUpdateFlag, pstrSubjectId, pstrVisitId, pstrSectionId, "", pstrRuleId);
                }
                
                if (strMobileNoList != "")
                {
                    StringBuilder strMessageBody = new StringBuilder();
                    strMessageBody.Append("Rule Notification for " + arrEmailDetails[1].ToString());
                    strMessageBody.Append(" Trial Name:" + pstrTrialName);
                    strMessageBody.Append(" Site Id:" + arrEmailDetails[5].ToString());
                    strMessageBody.Append(" Screening Id:" + arrEmailDetails[7].ToString());
                    strMessageBody.Append(" Subject Id:" + arrEmailDetails[4].ToString());
                    strMessageBody.Append(" Visit Name:" + arrEmailDetails[2].ToString());
                    strMessageBody.Append(" Section Name:" + arrEmailDetails[1].ToString());
                    objSMSGateWay = new SMSGateWay();
                    objSMSGateWay.SendSMS(pstrTrialName, strMessageBody.ToString(), strMobileNoList, ref strSMSResult);
                    if (strSMSResult == "Success")
                    {
                        strUpdateFlag = "Y";
                        blnStatus = true;
                    }
                    else
                    {
                        strUpdateFlag = "N";
                        blnStatus = false;
                    }
                }
                return blnStatus;
            }
            catch (Exception ExNotifyGroupRule)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExNotifyGroupRule.ToString());
                return false;
            }
            finally
            {
                if (objSMTPMail != null)
                {
                    objSMTPMail = null;
                }
                if (objSMSGateWay != null)
                {
                    objSMSGateWay = null;
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NotifyGroupRuleNew
        Description : Notifies users when a rule fails
        Author : SaranyaDevi G
        Arguments : pstrRuleId, pstrSectionId, pstrVisitId, pstrSubjectId, pstrSiteId, pstrTrialName,pstrRuleValues
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool NotifyGroupRuleNew(string pstrRuleId, string pstrSectionId, string pstrVisitId, string pstrSubjectId, string pstrSiteId, string pstrTrialName, string pstrRuleValues)
        {
            string strData = string.Empty;
            string strRuleNotification = string.Empty;
            string strMsgSubject = string.Empty;
            string strRuleText = string.Empty;
            string strMsgBody = string.Empty;
            string strEmailIds = string.Empty;
            string strMobileNoList = string.Empty;
            string strSMSResult = string.Empty;
            SMTPNotify objSMTPMail = null;
            SMSGateWay objSMSGateWay = null;
            string strUpdateFlag = string.Empty;
            string strNotifyData = string.Empty;
            bool blnStatus = false;
            try
            {
                //Get the list of users who are associated with the Rule Id for receiving notifications.
                strData = fn_GetUsersForRuleNotification(pstrRuleId, pstrSectionId, pstrVisitId, pstrSubjectId, pstrTrialName, "", ref strMobileNoList);
                if (strData == "ERROR")
                {
                    return false;
                }
                string[] arrEmailDetails = strData.Split('|');
                if (strData != "")
                {
                   
                    strMsgSubject = "Notification for Rule " + arrEmailDetails[1].ToString() + ", Subject Id: " + arrEmailDetails[6].ToString() + ", Site Id: " + arrEmailDetails[5].ToString() + ", Trial Name: " + pstrTrialName;
                    strMsgBody = "";
                    strMsgBody = "<HTML>";
                    strMsgBody = strMsgBody + "<HEAD>";
                    strMsgBody = strMsgBody + "<TITLE>Rule Notification for " + arrEmailDetails[1].ToString() + "</TITLE>";
                    strMsgBody = strMsgBody + "</HEAD>";
                    strMsgBody = strMsgBody + "<BODY><br>";
                    strMsgBody = strMsgBody + "<P align='justify'><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                    strMsgBody = strMsgBody + arrEmailDetails[2].ToString();
                    strMsgBody = strMsgBody + "</FONT></P>";
                    strMsgBody = strMsgBody + "<hr noshade style='COLOR:black; HEIGHT:1px'>";
                    strMsgBody = strMsgBody + "<p align=justify><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                    strMsgBody = strMsgBody + "<b>Trial Name:&nbsp;" + pstrTrialName + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Site Id:&nbsp;" + arrEmailDetails[5].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Screening Id:&nbsp;" + arrEmailDetails[7].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Subject Id:&nbsp;" + arrEmailDetails[6].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Visit Name:&nbsp;" + arrEmailDetails[4].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Section Name:" + arrEmailDetails[3].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "</font></p>";
                    strMsgBody = strMsgBody + "</BODY>";
                    strMsgBody = strMsgBody + "</HTML>";
                    strRuleText = arrEmailDetails[2].ToString();
                    strEmailIds = arrEmailDetails[0].ToString();
                    objSMTPMail = new SMTPNotify();
                    try
                    {
                        strRuleNotification = objSMTPMail.SendSMTPNotify(arrEmailDetails[0].ToString().Replace(",,", ","), strMsgBody, strMsgSubject);
                        strNotifyData = strMsgSubject + ", Rule Text: " + strRuleText;
                        if (strRuleNotification == "SUCCESS")
                        {
                            strUpdateFlag = "Y";
                            blnStatus = true;
                        }
                        else
                        {
                            strUpdateFlag = "N";
                            blnStatus = false;
                        }
                    }
                    catch
                    {
                        strUpdateFlag = "N";
                        blnStatus = false;
                    }
                    fn_WriteErrorLogDB(pstrTrialName, "RULE", strNotifyData, strMsgSubject, strMsgBody, strEmailIds, strRuleNotification, strUpdateFlag, pstrSubjectId, pstrVisitId, pstrSectionId, "", pstrRuleId);
                }
               
                if (strMobileNoList != "")
                {
                    StringBuilder strMessageBody = new StringBuilder();
                    strMessageBody.Append("Rule Notification for " + arrEmailDetails[1].ToString());
                    strMessageBody.Append(" Trial Name:" + pstrTrialName);
                    strMessageBody.Append(" Site Id:" + arrEmailDetails[5].ToString());
                    strMessageBody.Append(" Screening Id:" + arrEmailDetails[7].ToString());
                    strMessageBody.Append(" Subject Id:" + arrEmailDetails[6].ToString());
                    strMessageBody.Append(" Visit Name:" + arrEmailDetails[4].ToString());
                    strMessageBody.Append(" Section Name:" + arrEmailDetails[3].ToString());
                    objSMSGateWay = new SMSGateWay();
                    objSMSGateWay.SendSMS(pstrTrialName, strMessageBody.ToString(), strMobileNoList, ref strSMSResult);
                    if (strSMSResult == "Success")
                    {
                        strUpdateFlag = "Y";
                        blnStatus = true;
                    }
                    else
                    {
                        strUpdateFlag = "N";
                        blnStatus = false;
                    }
                }
                return blnStatus;
            }
            catch (Exception ExNotifyGroupRuleNew)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExNotifyGroupRuleNew.ToString());
                return false;
            }
            finally
            {
                if (objSMTPMail != null)
                {
                    objSMTPMail = null;
                }
                if (objSMSGateWay != null)
                {
                    objSMSGateWay = null;
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NotifyGroupRuleNewMRR
        Description : Notifies users when a rule fails
        Author : SaranyaDevi G
        Arguments : pstrRuleId, pstrSectionId, pstrVisitId, pstrSubjectId, pstrSiteId, pstrTrialName,pstrRuleValues,pstrMRRowId
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool NotifyGroupRuleNewMRR(string pstrRuleId, string pstrSectionId, string pstrVisitId, string pstrSubjectId, string pstrSiteId, string pstrTrialName, string pstrRuleValues, string pstrMRRowId)
        {
            string strData = string.Empty;
            string strRuleNotification = string.Empty;
            string strMsgSubject = string.Empty;
            string strRuleText = string.Empty;
            string strMsgBody = string.Empty;
            string strEmailIds = string.Empty;
            string strMobileNoList = string.Empty;
            string strSMSResult = string.Empty;
            SMTPNotify objSMTPMail = null;
            SMSGateWay objSMSGateWay = null;
            string strUpdateFlag = string.Empty;
            string strNotifyData = string.Empty;
            bool blnStatus = false;
            bool blnChangeDataStatus = true;
            string lstrNotifyMsg=string.Empty;
            try
            {
                //Get the list of users who are associated with the Rule Id for receiving notifications.
                strData = fn_GetUsersForRuleNotification(pstrRuleId, pstrSectionId, pstrVisitId, pstrSubjectId, pstrTrialName, pstrMRRowId, ref strMobileNoList, blnChangeDataStatus);
                if (strData == "ERROR")
                {
                    return false;
                }
                //if (strData == "MRMAILSENT")
                //{
                //    return false;
                //}
                string[] arrEmailDetails = strData.Split('|');
                if (strData != "")
                {
                    if (Convert.ToString(arrEmailDetails[12]) != string.Empty)
                        lstrNotifyMsg = Convert.ToString(arrEmailDetails[12]);
                    //strMsgSubject = "Notification: " + lstrNotifyMsg + ", Subject Id: " + arrEmailDetails[9].ToString() + ", Site Id: " + arrEmailDetails[3].ToString() + ", Trial Name: " + pstrTrialName;
                    strMsgSubject = "Rule Notification=> Subject Id: " + arrEmailDetails[9].ToString() + ", Site Id: " + arrEmailDetails[3].ToString() + ", Trial Name: " + pstrTrialName;
                    strMsgBody = "";
                    strMsgBody = "<HTML>";
                    strMsgBody = strMsgBody + "<HEAD>";
                    strMsgBody = strMsgBody + "<TITLE>Rule Notification for " + arrEmailDetails[8].ToString() + "</TITLE>";
                    strMsgBody = strMsgBody + "</HEAD>";
                    strMsgBody = strMsgBody + "<BODY>";
                    //strMsgBody = strMsgBody + "<P align='justify'><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                    //strMsgBody = strMsgBody + arrEmailDetails[2].ToString();
                    //strMsgBody = strMsgBody + "</FONT></P>";
                    //strMsgBody = strMsgBody + "<hr noshade style='COLOR:black; HEIGHT:1px'>";
                    strMsgBody = strMsgBody + "<p align=justify><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                    strMsgBody = strMsgBody + "<b>Trial Name:&nbsp;" + pstrTrialName + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Site Id:&nbsp;" + arrEmailDetails[3].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Screening Id:&nbsp;" + arrEmailDetails[7].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Subject Id:&nbsp;" + arrEmailDetails[9].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Visit Name:&nbsp;" + arrEmailDetails[2].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Section Name:&nbsp;" + arrEmailDetails[1].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Rule Name:&nbsp;" + arrEmailDetails[10].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Rule Text:&nbsp;" + arrEmailDetails[8].ToString() + "</b><br>";
                    strMsgBody = strMsgBody + "<b>Rule Description:&nbsp;" + arrEmailDetails[11].ToString() + "</b><br>";
                    if (Convert.ToString(arrEmailDetails[12]) != string.Empty)
                        strMsgBody = strMsgBody + "<b>Notify Message:&nbsp;" + arrEmailDetails[12].ToString() + "</b><br>";

                    strMsgBody = strMsgBody + "</font></p>";
                    strMsgBody = strMsgBody + "</BODY>";
                    strMsgBody = strMsgBody + "</HTML>";
                    strRuleText = arrEmailDetails[8].ToString();
                    strEmailIds = arrEmailDetails[0].ToString();
                    objSMTPMail = new SMTPNotify();
                    try
                    {
                        strRuleNotification = objSMTPMail.SendSMTPNotify(arrEmailDetails[0].ToString().Replace(",,", ","), strMsgBody, strMsgSubject, pstrTrialName);
                        strNotifyData = strMsgSubject + ", Rule Text: " + strRuleText;
                        if (strRuleNotification == "SUCCESS")
                        {
                            strUpdateFlag = "Y";
                            blnStatus = true;
                        }
                        else
                        {
                            strUpdateFlag = "N";
                            blnStatus = false;
                        }
                    }
                    catch(Exception ex)
                    {
                        strUpdateFlag = "N";
                        blnStatus = false;
                    }
                    fn_WriteErrorLogDB(pstrTrialName, "RULE", strNotifyData, strMsgSubject, strMsgBody, strEmailIds, strRuleNotification, strUpdateFlag, pstrSubjectId, pstrVisitId, pstrSectionId, pstrMRRowId, pstrRuleId);
                }
                if (strMobileNoList != "")
                {
                    StringBuilder strMessageBody = new StringBuilder();
                    strMessageBody.Append("Rule Notification for " + arrEmailDetails[1].ToString());
                    strMessageBody.Append(" Trial Name:" + pstrTrialName);
                    strMessageBody.Append(" Site Id:" + arrEmailDetails[5].ToString());
                    strMessageBody.Append(" Screening Id:" + arrEmailDetails[7].ToString());
                    strMessageBody.Append(" Subject Id:" + arrEmailDetails[6].ToString());
                    strMessageBody.Append(" Visit Name:" + arrEmailDetails[4].ToString());
                    strMessageBody.Append(" Section Name:" + arrEmailDetails[3].ToString());
                    objSMSGateWay = new SMSGateWay();
                    objSMSGateWay.SendSMS(pstrTrialName, strMessageBody.ToString(), strMobileNoList, ref strSMSResult);
                    if (strSMSResult == "Success")
                    {
                        strUpdateFlag = "Y";
                        blnStatus = true;
                    }
                    else
                    {
                        strUpdateFlag = "N";
                        blnStatus = false;
                    }
                }
                return blnStatus;
            }
            catch (Exception ExNotifyGroupRuleNewMRR)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExNotifyGroupRuleNewMRR.ToString());
                return false;
            }
            finally
            {
                objSMTPMail = null;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NotifyGroupRules
        Description : Notifies users when a rule fails
        Author : SaranyaDevi G
        Arguments : pstrRuleId, pstrSectionId, pstrVisitId, pstrSubjectId, pstrSiteId, pstrTrialName,
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool NotifyGroupRules(string pstrRules, string pstrSectionId, string pstrVisitId, string pstrSubjectId, string pstrSiteId, string pstrTrialName)
        {
            string strData = string.Empty;
            string strSendRuleNotification = string.Empty;
            string strMobileNoList = string.Empty;
            string[] arrRules = pstrRules.Split('~');
            SMTPNotify objSMTPMail = null;
            SMSGateWay objSMSGateWay = null;
            string strSMSResult = string.Empty;
            try
            {
                for (int intIndex = 0; intIndex < arrRules.Length; ++intIndex)
                {

                    string strRuleId = arrRules[intIndex].ToString().Trim();
                    //Get the list of users who are associated with the Rule Id for receiving notifications.
                    strData = fn_GetUsersForRuleNotification(strRuleId, pstrSectionId, pstrVisitId, pstrSubjectId, pstrTrialName, "", ref strMobileNoList);
                    if (strData == "ERROR")
                    {
                        return false;
                    }
                    string[] arrEmailDetails = strData.Split('|');
                    if (strData != "")
                    {
                       
                        string strMessageSubject = "Notification for Rule " + arrEmailDetails[1].ToString();
                        string strMsgBody = "<HTML>";
                        strMsgBody = strMsgBody + "<HEAD>";
                        strMsgBody = strMsgBody + "<TITLE>Rule Notification for " + arrEmailDetails[1].ToString() + "</TITLE>";
                        strMsgBody = strMsgBody + "</HEAD>";
                        strMsgBody = strMsgBody + "<BODY><br>";
                        strMsgBody = strMsgBody + "<P align='justify'><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                        strMsgBody = strMsgBody + arrEmailDetails[2].ToString();
                        strMsgBody = strMsgBody + "</FONT></P>";
                        strMsgBody = strMsgBody + "<hr noshade style='COLOR:black; HEIGHT:1px'>";
                        strMsgBody = strMsgBody + "<p align=justify><FONT SIZE='2' style='FONT-FAMILY: Arial'>";
                        strMsgBody = strMsgBody + "<b>Trial Name:&nbsp;" + pstrTrialName + "</b><br>";
                        strMsgBody = strMsgBody + "<b>Site Id:&nbsp;" + arrEmailDetails[5].ToString() + "</b><br>";
                        strMsgBody = strMsgBody + "<b>Screening Id:&nbsp;" + arrEmailDetails[7].ToString() + "</b><br>";
                        strMsgBody = strMsgBody + "<b>Subject Id:&nbsp;" + arrEmailDetails[6].ToString() + "</b><br>";
                        strMsgBody = strMsgBody + "<b>Visit Name:&nbsp;" + arrEmailDetails[4].ToString() + "</b><br>";
                        strMsgBody = strMsgBody + "<b>Section Name:" + arrEmailDetails[3].ToString() + "</b><br>";
                        strMsgBody = strMsgBody + "</font></p>";
                        strMsgBody = strMsgBody + "</BODY>";
                        strMsgBody = strMsgBody + "</HTML>";
                        objSMTPMail = new SMTPNotify();
                        strSendRuleNotification = objSMTPMail.SendSMTPNotify(arrEmailDetails[0].ToString().Replace(",,", ","), strMsgBody, strMessageSubject);

                        if (strMobileNoList != "")
                        {
                            StringBuilder strMessageBody = new StringBuilder();
                            strMessageBody.Append("Rule Notification for " + arrEmailDetails[1].ToString());
                            strMessageBody.Append(" Trial Name:" + pstrTrialName);
                            strMessageBody.Append(" Site Id:" + arrEmailDetails[5].ToString());
                            strMessageBody.Append(" Screening Id:" + arrEmailDetails[7].ToString());
                            strMessageBody.Append(" Subject Id:" + arrEmailDetails[6].ToString());
                            strMessageBody.Append(" Visit Name:" + arrEmailDetails[4].ToString());
                            strMessageBody.Append(" Section Name:" + arrEmailDetails[3].ToString());
                            objSMSGateWay = new SMSGateWay();
                            objSMSGateWay.SendSMS(pstrTrialName, strMessageBody.ToString(), strMobileNoList, ref strSMSResult);
                        }
                    }
                    strData = "";
                }
                if (strSendRuleNotification == "SUCCESS" && strSMSResult == "Success")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ExNotifyGroupRules)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExNotifyGroupRules.ToString());
                return false;
            }
            finally
            {
                if (objSMTPMail != null)
                {
                    objSMTPMail = null;
                }
                if (objSMSGateWay != null)
                {
                    objSMSGateWay = null;
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : fn_GetUsersForNotification
        Description : Gets all email id's listed for notifications
        Author : SaranyaDevi G
        Arguments : pstrVisitSectionSub, pstrSectionId, pstrVisitId, pstrSubjectId,pstrSecVistStatus,pstrTrialName
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string fn_GetUsersForNotification(string pstrVisitSectionSub, string pstrSectionId, string pstrVisitId, string pstrSubjectId, string pstrSecVistStatus, string pstrTrialName, ref string strUserMobileNo, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string strEmailIds = string.Empty;
            string strSiteId = string.Empty;
            string strSiteIdNew = string.Empty;
            string strSQL = string.Empty;
            string strNotfEnabled = string.Empty;
            string strSectionName = string.Empty;
            string strVisitName = string.Empty;
            string strStatusName = string.Empty;
            DataTable dtblSites = null;
            DataTable dtblNotify = null;
            DataTable dtblNotify1 = null;
            DataTable dtblNotify2 = null;
            DataTable dtblNotify3 = null;
            DataTable dtblNotify4 = null;
            DataTable dtblNotify5 = null;
            StringBuilder strQuery = null;
            DBHelper objDBHelper = null;
            DBParameterCollection objDBParam = new DBParameterCollection();
            try
            {
                dtblSites = new DataTable();
                dtblNotify = new DataTable();
                dtblNotify1 = new DataTable();
                dtblNotify2 = new DataTable();
                dtblNotify3 = new DataTable();
                dtblNotify4 = new DataTable();
                dtblNotify5 = new DataTable();
                strQuery = new StringBuilder();
                if (pobjDBHelper == null)
                    objDBHelper = new DBHelper(pstrTrialName);
                else
                    objDBHelper = pobjDBHelper;

                strQuery.Length = 0;

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("SELECT A.SITEID, A.SUBJECTID, B.SITEIDENTIFIER, NVL(A.SCREENINGID,A.SUBJECTID) AS SCREENINGID FROM CRFDATA A, SITE B WHERE A.SITEID = B.SITEID AND CRFOBJECTID = '" + pstrSubjectId + "'");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("SELECT A.SITEID, A.SUBJECTID, B.SITEIDENTIFIER, ISNULL(A.SCREENINGID,A.SUBJECTID) AS SCREENINGID FROM CRFDATA A, SITE B WHERE A.SITEID = B.SITEID AND CRFOBJECTID = '" + pstrSubjectId + "'");
                }
                if (pobjTrans == null)
                    dtblSites = objDBHelper.FillDataTable(strQuery.ToString());
                else
                {
                    IDataReader objIDReader = objDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParam, pobjTrans);
                    dtblSites.Load(objIDReader);
                }
                for (int isite = 0; isite < dtblSites.Rows.Count; isite++)
                {
                    strSiteId = dtblSites.Rows[isite]["SITEIDENTIFIER"].ToString() + "|" + dtblSites.Rows[isite]["SUBJECTID"].ToString() + "|" + dtblSites.Rows[isite]["SCREENINGID"].ToString() + ":" + dtblSites.Rows[isite]["SITEID"].ToString();
                }
                string[] arrSiteId = strSiteId.Trim().Split(':');
                strSiteId = arrSiteId[0].ToString().Trim();
                strSiteIdNew = arrSiteId[1].ToString().Trim();

                strQuery.Length = 0;
                strQuery.Append("SELECT NOTIFYSTATUSTEXT, NOTIFYENABLED FROM NOTIFIYSTATUS WHERE NOTIFYTYPE = '" + pstrVisitSectionSub + "' AND NOTIFYSTATUS = '" + pstrSecVistStatus + "'");
                dtblNotify = objDBHelper.FillDataTable(strQuery.ToString());

                for (int iNotify = 0; iNotify < dtblNotify.Rows.Count; iNotify++)
                {
                    if (dtblNotify.Rows[iNotify]["NOTIFYENABLED"].ToString() == "Y")
                    {
                        strStatusName = dtblNotify.Rows[iNotify]["NOTIFYSTATUSTEXT"].ToString().Trim();
                    }
                }
                if (strStatusName == "")
                {
                    return "";
                }
                //Check whether notification is enabled for the SECTION
                if (pstrVisitSectionSub == "SECTION")
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT NOTIFY, SECTIONNAME, SECTIONLABEL FROM ALLSECTIONLIST WHERE SECTIONID = '" + pstrSectionId + "'");
                    dtblNotify1 = objDBHelper.FillDataTable(strQuery.ToString());
                    for (int iNotify1 = 0; iNotify1 < dtblNotify1.Rows.Count; iNotify1++)
                    {
                        strNotfEnabled = dtblNotify1.Rows[iNotify1]["NOTIFY"].ToString();
                        strSectionName = dtblNotify1.Rows[iNotify1]["SECTIONNAME"].ToString();
                    }
                    if (strNotfEnabled == "")
                    {
                        return "";
                    }

                    strQuery.Length = 0;
                    strQuery.Append("SELECT NOTIFY, VISITNAME FROM ALLVISITLIST WHERE VISITID = '" + pstrVisitId + "'");
                    dtblNotify2 = objDBHelper.FillDataTable(strQuery.ToString());
                    for (int iNotify2 = 0; iNotify2 < dtblNotify2.Rows.Count; iNotify2++)
                    {
                        strVisitName = dtblNotify2.Rows[iNotify2]["VISITNAME"].ToString();
                    }
                }
                strNotfEnabled = "";
                //Check whether notification is enabled for the VISIT
                if (pstrVisitSectionSub == "VISIT")
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT NOTIFY, VISITNAME FROM ALLVISITLIST WHERE VISITID = '" + pstrVisitId + "'");
                    dtblNotify3 = objDBHelper.FillDataTable(strQuery.ToString());

                    for (int iNotify3 = 0; iNotify3 < dtblNotify3.Rows.Count; iNotify3++)
                    {
                        strNotfEnabled = dtblNotify3.Rows[iNotify3]["NOTIFY"].ToString();
                        strVisitName = dtblNotify3.Rows[iNotify3]["VISITNAME"].ToString();
                    }
               

                    if (strNotfEnabled == "")
                    {
                        return "";
                    }
                }

                //Get User Id's from ADDRESSBOOK table who have notification enabled for SECTION/VISIT/SUBJECT 
                strSQL = "";
                strSQL = "SELECT SMTPADDRESS,SMS,MAIL FROM ADDRESSBOOK";
                string strUserIds = "";
                string strMobileUserID = string.Empty;
                string strSMSFlag = string.Empty;
                string strMailFlag = string.Empty;

                if (pstrVisitSectionSub == "SECTION")
                {
                    strSQL = strSQL + " WHERE SECTIONNOT = 'Y'";
                }
                else if (pstrVisitSectionSub == "VISIT")
                {
                    strSQL = strSQL + " WHERE VISITNOT = 'Y'";
                }
                else
                {
                    strSQL = strSQL + " WHERE SUBJECTNOT = 'Y'";
                }
                dtblNotify4 = objDBHelper.FillDataTable(strSQL.ToString());
               
                for (int iNotify4 = 0; iNotify4 < dtblNotify4.Rows.Count; iNotify4++)
                {
                    strSMSFlag = "N";
                    strMailFlag = "N";
                    string[] arrUserIds = dtblNotify4.Rows[iNotify4]["SMTPADDRESS"].ToString().Split(',');
                    strSMSFlag = dtblNotify4.Rows[iNotify4]["SMS"].ToString();
                    strMailFlag = dtblNotify4.Rows[iNotify4]["MAIL"].ToString();
                    for (int intIndex = 0; intIndex < arrUserIds.Length; ++intIndex)
                    {
                        if (strMailFlag == "Y")
                        {
                            if (strUserIds == "")
                            {
                                strUserIds = "'" + arrUserIds[intIndex].ToString().Trim() + "'";
                            }
                            else
                            {
                                if (strUserIds.IndexOf(arrUserIds[intIndex].ToString().Trim()) < 0)
                                {
                                    strUserIds = strUserIds + "," + "'" + arrUserIds[intIndex].ToString().Trim() + "'";
                                }
                            }
                        }
                        if (strSMSFlag == "Y")
                        {
                            if (strMobileUserID == "")
                            {
                                strMobileUserID = "'" + arrUserIds[intIndex].ToString().Trim() + "'";
                            }
                            else
                            {
                                if (strMobileUserID.IndexOf(arrUserIds[intIndex].ToString().Trim()) < 0)
                                {
                                    strMobileUserID = strMobileUserID + "," + "'" + arrUserIds[intIndex].ToString().Trim() + "'";
                                }
                            }
                        }
                    }
                }
                if (strUserIds == "" && strMobileUserID == string.Empty)
                {
                    return "";
                }
                //Get the Email Id's from CTUSER table for the users who have notifications enabled
                if (strUserIds != "")
                {
                    string lstrClientID = string.Empty;
                    DBHelper objDBHelperAdmin = new DBHelper();                 
                    
                    strSQL = "";
                    DataRow[] drowEmailID = null;
                    string strEmail = string.Empty;

                    //strSQL = "SELECT EMAILID,HOMEPHONENO,A.LOGINID FROM CTUSER A, CTUSERSITE B WHERE ";
                    //strSQL = strSQL + " A.LOGINID= B.LOGINID AND (B.SITEID = '" + strSiteIdNew + "' OR B.SITEID = '-10000')";
                   // dtblNotify5 = objDBHelperAdmin.FillDataTable(strSQL.ToString());


                    strSQL = "SELECT EMAILID,HOMEPHONENO,A.LOGINID FROM CTUSERSITE A,CTTRIALUSERS B,CTUSER C, CTTRIALS D ";
                    strSQL = strSQL + "WHERE A.LOGINID = B.LOGINID AND A.LOGINID=C.LOGINID AND A.CLIENTID=C.CLIENTID ";
                    strSQL = strSQL + "AND B.TrialID=D.TRIALID  AND A.CLIENTID=D.ClientID  AND D.TRIALNAME='"+pstrTrialName+"' AND (A.SITEID = '" + strSiteIdNew + "' OR A.SITEID = '-10000')";
                    dtblNotify5 = objDBHelperAdmin.FillDataTable(strSQL.ToString());
                    
                    string[] strarrUserID = strUserIds.Split(',');
                    for (int intIndex = 0; intIndex < strarrUserID.Length; intIndex++)
                    {
                        drowEmailID = dtblNotify5.Select("LOGINID = " + strarrUserID[intIndex]); 
                        if (drowEmailID.Length > 0)
                        {
                            strEmail = drowEmailID[0]["EMAILID"].ToString();
                            if (strEmail != string.Empty)
                            {
                                if (strEmailIds == "")
                                {
                                    strEmailIds = strEmail;
                                }
                                else
                                {
                                    strEmailIds = strEmailIds + "," + strEmail;
                                }
                            }
                        }
                       
                    }
                }
                if (strMobileUserID != string.Empty)
                {
                    DataRow[] drowMobileNo = null;
                    string strMobileNo = string.Empty;
                    string[] strarrMobileUserID = strMobileUserID.Split(',');
                    for (int intCount = 0; intCount < strarrMobileUserID.Length; intCount++)
                    {
                        drowMobileNo = dtblNotify5.Select("LOGINID = " + strarrMobileUserID[intCount]); 
                        if (drowMobileNo.Length > 0)
                        {
                            strMobileNo = drowMobileNo[0]["HOMEPHONENO"].ToString();
                            if (strMobileNo != string.Empty)
                            {
                                if (strUserMobileNo == "")
                                {
                                    strUserMobileNo = strMobileNo;
                                }
                                else
                                {
                                    strUserMobileNo = strUserMobileNo + "," + strMobileNo;
                                }
                            }
                        }
                    }
                }
                if (strEmailIds != "")
                {
                    strEmailIds = strEmailIds + "|" + strSectionName + "|" + strVisitName + "|" + strSiteId + "|" + strStatusName;
                }

                return strEmailIds;
            }
            catch (Exception ExNotifyGroupRules)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExNotifyGroupRules.ToString());
                return "Error";
            }
            finally
            {
                if (dtblNotify != null)
                {
                    dtblNotify.Dispose();
                }
                if (dtblNotify1 != null)
                {
                    dtblNotify1.Dispose();
                }
                if (dtblNotify2 != null)
                {
                    dtblNotify2.Dispose();
                }
                if (dtblNotify3 != null)
                {
                    dtblNotify3.Dispose();
                }
                if (dtblNotify4 != null)
                {
                    dtblNotify4.Dispose();
                }
                if (dtblNotify5 != null)
                {
                    dtblNotify5.Dispose();
                }
                if (dtblSites != null)
                {
                    dtblSites.Dispose();
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        private void fn_WriteErrorLogDB
                     (string strTrialName, string strNotifyType, string strNotifyData, string strSubject, string strBody,
                      string strMailIds, string strError, string strSentStatus, string strSubjectid, string strVisitId, string strSectionId, string strMRRowId, string strRuleId)
        {
            string strErrSrc = string.Empty;
            string strErrMsg = string.Empty;
            string strErrInnerExp = string.Empty;
            string strErrStack = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                if (strNotifyData.Length > 200)
                {
                    strNotifyData = strNotifyData.Substring(0, 199);
                }
                if (strError.Trim() != "SUCCESS" && strError != null && strError != "")
                {
                    string[] arrErrorDetails = strError.Split('^');
                    if (arrErrorDetails[0].ToString().Length > 200)
                    {
                        strErrSrc = arrErrorDetails[0].ToString().Replace("'", "''").Substring(0, 199);
                    }
                    else
                    {
                        strErrSrc = arrErrorDetails[0].ToString().Replace("'", "''");
                    }

                    if (arrErrorDetails[1].ToString().Length > 1000)
                    {
                        strErrMsg = arrErrorDetails[1].ToString().Replace("'", "''").Substring(0, 999);
                    }
                    else
                    {
                        strErrMsg = arrErrorDetails[1].ToString().Replace("'", "''");
                    }

                    if (arrErrorDetails[2].ToString().Length > 1000)
                    {
                        strErrInnerExp = arrErrorDetails[2].ToString().Replace("'", "''").Substring(0, 999);
                    }
                    else
                    {
                        strErrInnerExp = arrErrorDetails[2].ToString().Replace("'", "''");
                    }

                    if (arrErrorDetails[3].ToString().Length > 1000)
                    {
                        strErrStack = arrErrorDetails[3].ToString().Replace("'", "''").Substring(0, 999);
                    }
                    else
                    {
                        strErrStack = arrErrorDetails[3].ToString().Replace("'", "''");
                    }
                }
                strNotifyData = strNotifyData.Replace("'", "''");
                strSubject = strSubject.Replace("'", "''");
                strBody = strBody.Replace("'", "''");
                string strSQL = "";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "INSERT INTO NOTIFY_ERR_LOG " +
                                "(NOTIF_ERRID, NOTIF_TYPE, NOTIF_DATA, NOTIF_SUBJECT, NOTIF_BODY, NOTIF_SENT_STATUS, NOTIF_MAILS, " +
                                "ERROR_SRC, ERROR_MSG, ERROR_INNEREXP, ERROR_STACK, ERROR_DATETIME, CRFOBJECTID, VISITID, SECTIONID, MRROWID, RULEID) VALUES " +
                                "(NOTIFERRLOG_SEQ.NEXTVAL, '" + strNotifyType + "', '" + strNotifyData.Replace("'", "''") + "', " +
                                "'" + strSubject + "', '" + strBody.Replace("&nbsp;","") + "', '" + strSentStatus + "', '" + strMailIds + "', " +
                                "'" + strErrSrc + "', '" + strErrMsg + "', '" + strErrInnerExp + "', '" + strErrStack + "', SYSDATE, '" + strSubjectid + "', '" + strVisitId + "', '" + strSectionId + "', '" + strMRRowId + "', '" + strRuleId + "')";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    if (strVisitId == "")
                    {
                        strVisitId = "NULL";
                    }
                    if (strSectionId == "")
                    {
                        strSectionId = "NULL";
                    }
                    if (strMRRowId == "")
                    {
                        strMRRowId = "0";
                    }
                    if (strRuleId == "")
                    {
                        strRuleId = "NULL";
                    }
                    strSQL = "INSERT INTO NOTIFY_ERR_LOG " +
                            "(NOTIF_ERRID,NOTIF_TYPE, NOTIF_DATA, NOTIF_SUBJECT, NOTIF_BODY, NOTIF_SENT_STATUS, NOTIF_MAILS, " +
                            "ERROR_SRC, ERROR_MSG, ERROR_INNEREXP, ERROR_STACK, ERROR_DATETIME, CRFOBJECTID, VISITID, SECTIONID, MRROWID, RULEID) VALUES " +
                            "(NEXT VALUE FOR NOTIFERRLOG_SEQ,'" + strNotifyType + "', '" + strNotifyData.Replace("'", "''") + "', " +
                            "'" + strSubject + "', '" + strBody.Replace("&nbsp;", "") + "', '" + strSentStatus + "', '" + strMailIds + "', " +
                            "'" + strErrSrc + "', '" + strErrMsg + "', '" + strErrInnerExp + "', '" + strErrStack + "', GETDATE(), " + strSubjectid + ", " + strVisitId + ", " + strSectionId + ", " + strMRRowId + "," + strRuleId + ")";
                }

                int intNoRowsIns = objDBHelper.ExecuteNonQuery(strSQL.ToString());
            }
            catch (Exception ExNotifyGroupRules)
            {
                AccLogHandler.LogMessage(strTrialName, ExNotifyGroupRules.ToString());
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        private string fn_GetUsersForRuleNotification(string pstrRuleId, string pstrSectionId, string pstrVisitId, string pstrSubjectId, string pstrTrialName, string pstrMRRowId, ref string strMobileNoList,bool blnChangeDate=false)
        {         
            string strEmailIds = string.Empty;
            string strSiteId = string.Empty;
            string strUSubID = string.Empty;
            string strSiteIdNew = string.Empty;
            string strSQL = string.Empty;
            string strNotfEnabled = string.Empty;
            string strSectionName = string.Empty;
            string strVisitName = string.Empty;
            string strStatusName = string.Empty;
            string strRuleName = string.Empty;
            string strNotfMessageText = string.Empty;
            string strUserIds = string.Empty;
            string strClientID=string.Empty;
            string strScreeningID = string.Empty;
            string lstrRuleText = string.Empty;
            string lstrRuleDesc = string.Empty;
            DataTable dtblSites = null;
            DataTable dtblNotify = null;
            DataTable dtblNotify1 = null;
            DataTable dtblNotify2 = null;
            DataTable dtblNotify3 = null;
            DataTable dtblNotify4 = null;
            DataTable dtblNotify5 = null;
            StringBuilder strQuery = null;
            DBHelper objDBHelper = null;
            DBHelper objDBHelperAdmin = null;
            try
            {
                dtblSites = new DataTable();
                dtblNotify = new DataTable();
                dtblNotify1 = new DataTable();
                dtblNotify2 = new DataTable();
                dtblNotify3 = new DataTable();
                dtblNotify4 = new DataTable();
                dtblNotify5 = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
                objDBHelperAdmin = new DBHelper();
                strQuery = new StringBuilder();
                strQuery.Length = 0;

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("SELECT A.SITEID, A.SUBJECTID, B.SITEIDENTIFIER, NVL(A.SCREENINGID,A.SUBJECTID) AS SCREENINGID FROM CRFDATA A, SITE B WHERE A.SITEID = B.SITEID AND CRFOBJECTID = '" + pstrSubjectId + "'");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("SELECT A.SITEID, A.SUBJECTID, B.SITEIDENTIFIER, ISNULL(A.SCREENINGID,A.SUBJECTID) AS SCREENINGID FROM CRFDATA A, SITE B WHERE A.SITEID = B.SITEID AND CRFOBJECTID = '" + pstrSubjectId + "'");
                }
                dtblSites = objDBHelper.FillDataTable(strQuery.ToString());
                for (int isite = 0; isite < dtblSites.Rows.Count; isite++)
                {
                    strSiteId = dtblSites.Rows[isite]["SITEIDENTIFIER"].ToString() + "|" + dtblSites.Rows[isite]["SUBJECTID"].ToString() + "|" + dtblSites.Rows[isite]["SCREENINGID"].ToString() + ":" + dtblSites.Rows[isite]["SITEID"].ToString();
                    strScreeningID = dtblSites.Rows[isite]["SCREENINGID"].ToString();
                    strUSubID = dtblSites.Rows[isite]["SUBJECTID"].ToString();
                }
                string[] arrSiteId = strSiteId.Trim().Split(':');
                strSiteId = arrSiteId[0].ToString().Trim();
                strSiteIdNew = arrSiteId[1].ToString().Trim();                
                string strNotifId = "";
                if (pstrMRRowId != "")
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT NOTIF_ERRID FROM NOTIFY_ERR_LOG WHERE CRFOBJECTID = '" + pstrSubjectId + "' AND SECTIONID = '" + pstrSectionId + "' AND VISITID = '" + pstrVisitId + "' AND MRROWID = '" + pstrMRRowId + "' AND RULEID = '" + pstrRuleId + "'");
                    dtblNotify = objDBHelper.FillDataTable(strQuery.ToString());

                    for (int iNotify = 0; iNotify < dtblNotify.Rows.Count; iNotify++)
                    {
                        strNotifId = dtblNotify.Rows[iNotify]["NOTIF_ERRID"].ToString();
                    }
                }
                if (blnChangeDate == false)
                {
                    if (strNotifId != "")
                    {
                        return "MRMAILSENT";
                    }
                }
                //Check whether notification is enabled for the Rule
                strQuery.Length = 0;
                strQuery.Append("SELECT RULENAME, NOTIFYMSG, ISNOTIFY, RULETEXT,RULEDESC FROM RULEDETAILS WHERE RULEID = '" + pstrRuleId + "'");
                dtblNotify1 = objDBHelper.FillDataTable(strQuery.ToString());
                int i = 0;
                for (int iNotify1 = 0; iNotify1 < dtblNotify1.Rows.Count; iNotify1++)
                {
                    lstrRuleText = dtblNotify1.Rows[iNotify1]["RULETEXT"].ToString();
                    strNotfEnabled = dtblNotify1.Rows[iNotify1]["ISNOTIFY"].ToString();
                    strRuleName = dtblNotify1.Rows[iNotify1]["RULENAME"].ToString();
                    strNotfMessageText = dtblNotify1.Rows[iNotify1]["NOTIFYMSG"].ToString();
                    lstrRuleDesc = dtblNotify1.Rows[iNotify1]["RULEDESC"].ToString();
                    if (strNotfEnabled == "0")
                        i = i | 1;
                   // strSectionName = dtblNotify1.Rows[iNotify1]["SECTION_NAME"].ToString();
                }
                if (i == 0)
                {
                    return "";
                }


                //Check whether notification is enabled for the SECTION                
                strQuery.Length = 0;
                strQuery.Append("SELECT NOTIFY, SECTIONNAME, SECTIONLABEL FROM ALLSECTIONLIST WHERE SECTIONID = '" + pstrSectionId + "'");
                dtblNotify1 = objDBHelper.FillDataTable(strQuery.ToString());

                for (int iNotify1 = 0; iNotify1 < dtblNotify1.Rows.Count; iNotify1++)
                {
                    strSectionName = dtblNotify1.Rows[iNotify1]["SECTIONNAME"].ToString();
                }

                strQuery.Length = 0;
                strQuery.Append("SELECT NOTIFY, VISITNAME FROM ALLVISITLIST WHERE VISITID = '" + pstrVisitId + "'");
                dtblNotify2 = objDBHelper.FillDataTable(strQuery.ToString());
                for (int iNotify2 = 0; iNotify2 < dtblNotify2.Rows.Count; iNotify2++)
                {
                    strVisitName = dtblNotify2.Rows[iNotify2]["VISITNAME"].ToString();
                }

                strSQL = "";
                strSQL = "SELECT SMTPADDRESS,SMS,MAIL,RULENOT FROM ADDRESSBOOK WHERE RULENOT IS NOT NULL";
                dtblNotify3 = objDBHelper.FillDataTable(strSQL.ToString());
                string strRules = "";
                string strSMSOption = "";
                string strSMSFlag = string.Empty;
                string strMailFlag = string.Empty;
                string strMobileUserID = string.Empty;
                for (int iNotify3 = 0; iNotify3 < dtblNotify3.Rows.Count; iNotify3++)
                {
                    strSMSFlag = "N";
                    strMailFlag = "N";
                    strRules = dtblNotify3.Rows[iNotify3]["RULENOT"].ToString();
                    strSMSOption = dtblNotify3.Rows[iNotify3]["SMS"].ToString();
                    strMailFlag = dtblNotify3.Rows[iNotify3]["MAIL"].ToString();
                    string[] arrUserIds = dtblNotify3.Rows[iNotify3]["SMTPADDRESS"].ToString().Split(',');
                    string[] arrrULEIds = strRules.Split(',');
                    if (strRules.IndexOf(',') > 0)
                    {
                        //arrrULEIds.ex
                        strRules = string.Empty;
                        foreach (var r in arrrULEIds)
                        {
                            if(r == pstrRuleId)
                            {
                                strRules = r;
                                break;
                            }
                        }

                        if (pstrRuleId == strRules)
                        {
                            for (int intIndex = 0; intIndex < arrUserIds.Length; ++intIndex)
                            {
                                if (strMailFlag == "Y")
                                {
                                    if (strUserIds == "")
                                    {
                                        strUserIds = "'" + arrUserIds[intIndex].ToString().Trim() + "'";
                                    }
                                    else
                                    {
                                        if (strUserIds.IndexOf(arrUserIds[intIndex].ToString().Trim()) < 0)
                                        {
                                            strUserIds = strUserIds + "," + "'" + arrUserIds[intIndex].ToString().Trim() + "'";
                                        }
                                    }
                                }
                                if (strSMSOption == "Y")
                                {
                                    if (strMobileUserID == "")
                                    {
                                        strMobileUserID = "'" + arrUserIds[intIndex].ToString().Trim() + "'";
                                    }
                                    else
                                    {
                                        if (strMobileUserID.IndexOf(arrUserIds[intIndex].ToString().Trim()) < 0)
                                        {
                                            strMobileUserID = strMobileUserID + "," + "'" + arrUserIds[intIndex].ToString().Trim() + "'";
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        string[] arrRules = dtblNotify3.Rows[iNotify3]["RULENOT"].ToString().Split(',');
                        for (int intIndex = 0; intIndex < arrRules.Length; ++intIndex)
                        {
                            if (pstrRuleId == arrRules[intIndex].ToString().Trim())
                            {
                                for (int intIndexUser = 0; intIndexUser < arrUserIds.Length; ++intIndexUser)
                                {
                                    if (strMailFlag == "Y")
                                    {
                                        if (strUserIds == "")
                                        {
                                            strUserIds = "'" + arrUserIds[intIndexUser].ToString().Trim() + "'";
                                        }
                                        else
                                        {
                                            if (strUserIds.IndexOf(arrUserIds[intIndexUser].ToString().Trim()) < 0)
                                            {
                                                strUserIds = strUserIds + "," + "'" + arrUserIds[intIndexUser].ToString().Trim() + "'";
                                            }
                                        }
                                    }
                                    if (strSMSOption == "Y")
                                    {
                                        if (strMobileUserID == "")
                                        {
                                            strMobileUserID = "'" + arrUserIds[intIndexUser].ToString().Trim() + "'";
                                        }
                                        else
                                        {
                                            if (strMobileUserID.IndexOf(arrUserIds[intIndexUser].ToString().Trim()) < 0)
                                            {
                                                strMobileUserID = strMobileUserID + "," + "'" + arrUserIds[intIndexUser].ToString().Trim() + "'";
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                //Get the Email Id's from CTUSER table for the users who have notifications enabled
                strSQL = "";
                DataRow[] drowEmailID = null;
                string strEmail = string.Empty;
                Login objLogin = new Login();
                strClientID = objLogin.GetClientIDByTrialName(pstrTrialName);
                strSQL = "SELECT EMAILID,HOMEPHONENO,LOGINID FROM CTUSER WHERE CLIENTID=" + strClientID + "";
                dtblNotify5 = objDBHelperAdmin.FillDataTable(strSQL.ToString());
                string[] strarrUserID = strUserIds.Split(',');
                for (int intIndex = 0; intIndex < strarrUserID.Length; intIndex++)
                {
                    drowEmailID = dtblNotify5.Select("LOGINID ="+ strarrUserID[intIndex].ToString());
                    if (drowEmailID.Length > 0)
                    {
                        strEmail = drowEmailID[0]["EMAILID"].ToString();
                        if (strEmail != string.Empty)
                        {
                            if (strEmailIds == "")
                            {
                                strEmailIds = strEmail;
                            }
                            else
                            {
                                strEmailIds = strEmailIds + "," + strEmail;
                            }
                        }
                    }
                       
                }
                if (strMobileUserID != string.Empty)
                {
                    DataRow[] drowMobileNo = null;
                    string strMobileNo = string.Empty;
                    string[] strarrMobileUserID = strMobileUserID.Split(',');
                    for (int intCount = 0; intCount < strarrMobileUserID.Length; intCount++)
                    {
                        drowMobileNo = dtblNotify5.Select("LOGINID =" + strarrUserID[intCount].ToString());
                        if (drowMobileNo.Length > 0)
                        {
                            strMobileNo = drowMobileNo[0]["HOMEPHONENO"].ToString();
                            if (strMobileNo != string.Empty)
                            {
                                if (strMobileNoList == "")
                                {
                                    strMobileNoList = strMobileNo;
                                }
                                else
                                {
                                    strMobileNoList = strMobileNoList + "," + strMobileNo;
                                }
                            }
                        }
                    }
                }
                if (strEmailIds != "")
                {
                    strEmailIds = strEmailIds + "|" + strSectionName + "|" + strVisitName + "|" + strSiteId + "|" + strStatusName + "|" + strScreeningID + "|" + lstrRuleText + "|" + strUSubID + "|" + strRuleName + "|" + lstrRuleDesc + "|" + strNotfMessageText + "|";
                }

                return strEmailIds;
            }
            catch (Exception ExNotifyGroupRules)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExNotifyGroupRules.ToString());
                return "Error";
            }
            finally
            {
                if (dtblNotify != null)
                {
                    dtblNotify.Dispose();
                }
                if (dtblNotify1 != null)
                {
                    dtblNotify1.Dispose();
                }
                if (dtblNotify2 != null)
                {
                    dtblNotify2.Dispose();
                }
                if (dtblNotify3 != null)
                {
                    dtblNotify3.Dispose();
                }
                if (dtblNotify4 != null)
                {
                    dtblNotify4.Dispose();
                }
                if (dtblNotify5 != null)
                {
                    dtblNotify5.Dispose();
                }
                if (dtblSites != null)
                {
                    dtblSites.Dispose();
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
     }
    public class SMTPNotify
    {
        string strAttachmentFile = string.Empty;
        Common objCommon = new Common();
        XmlDocument objXMLDoc = new XmlDocument();
        string smtpInternalserver = string.Empty;
        string strTrialName = string.Empty;
        public SMTPNotify()
        {
        }
        public SMTPNotify(string pstrAttachmentFile)
        {
            strAttachmentFile = pstrAttachmentFile;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SendSMTPNotify
        Description : This method used to send Mail to the selected EMailIds
        Author : GOWRISHANKAR S
        Arguments : pstrAddress, pstrMsgBody, pstrMsgSubject
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string SendSMTPNotify(string pstrAddress, string pstrMsgBody, string pstrMsgSubject, string pstrTrialName = "")
        {
            string lstrReturnText = string.Empty;
            try
            {
                string strSMTPServer = string.Empty;
                string strUserName = string.Empty;
                string strPassword = string.Empty;
                string strFromAddress = string.Empty;
                string lstrHostAddress = string.Empty;
                string lstrEnableSSL = string.Empty;
                string lstrPort = string.Empty;
                //string strPath = System.Web.HttpContext.Current.Server.MapPath("~");
                string strPath = System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().Remove(System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().Length - (System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().Length - System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().LastIndexOf("/")), System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().Length - System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().LastIndexOf("/"));
                strPath = strPath.Remove(0, 8).ToString();
                strPath = strPath.Substring(0, strPath.Length - 3);
                string strDataFileName = strPath + "Acceliant.config";
                //XmlTextReader objXMLReader = new XmlTextReader("C:\\SMTPConfig.xml");
                XmlTextReader objXMLReader = new XmlTextReader(strDataFileName);
                smtpInternalserver = GetSmtpServer(pstrTrialName);
                lstrHostAddress =DataHandler.Configuration. GetSMTPClientHostAddress;              
                if (smtpInternalserver.ToUpper() == "NO")
                {
                    while (objXMLReader.Read())
                    {
                        if (objXMLReader.NodeType == XmlNodeType.Element)
                        {
                            if (objXMLReader.LocalName.ToUpper().Equals("SERVER"))
                            {
                                strSMTPServer = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("USERNAME"))
                            {
                                strUserName = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("PASSWORD"))
                            {
                                strPassword = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("FROMADDRESS"))
                            {
                                strFromAddress = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("ENABLESSL"))
                            {
                                lstrEnableSSL = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("PORT"))
                            {
                                lstrPort = objXMLReader.ReadString();
                            }  
                        }
                    }
                }
                else if (smtpInternalserver.ToUpper() == "YES")
                {
                    while (objXMLReader.Read())
                    {
                        if (objXMLReader.NodeType == XmlNodeType.Element)
                        {
                            if (objXMLReader.LocalName.ToUpper().Equals("SERVERINTERNAL"))
                            {
                                strSMTPServer = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("USERNAMEINTERNAL"))
                            {
                                strUserName = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("PASSWORDINTERNAL"))
                            {
                                strPassword = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("FROMADDRESSINTERNAL"))
                            {
                                strFromAddress = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("ENABLESSL"))
                            {
                                lstrEnableSSL = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("PORT"))
                            {
                                lstrPort = objXMLReader.ReadString();
                            }  
                        }
                    }
                }
                objXMLReader.Close();
                MailMessage objMail = new MailMessage();
                objMail.From = new MailAddress(strFromAddress, strUserName);
                objMail.To.Add(pstrAddress);
                objMail.Subject = pstrMsgSubject;
                objMail.Body = pstrMsgBody;
                if (strAttachmentFile != string.Empty)
                {
                    Attachment attach = new Attachment(strAttachmentFile);
                    objMail.Attachments.Add(attach);
                }
                objMail.IsBodyHtml = true;
                SmtpClient objClient = new SmtpClient();
                objClient.Host = lstrHostAddress;
                objClient.Port = Convert.ToInt32(lstrPort);
                if (lstrEnableSSL == "TRUE")
                    objClient.EnableSsl = true;
                objClient.Credentials = new System.Net.NetworkCredential(strUserName, strPassword);
                objClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                objClient.Send(objMail);
                lstrReturnText = "SUCCESS";
                objClient.Dispose();
                objMail.Dispose();  
            }
            catch (Exception ExSendSMTPNotify)
            {

                lstrReturnText = ExSendSMTPNotify.Message;
                throw ExSendSMTPNotify;
            }
            return lstrReturnText;
        }

        public string GetSmtpServer(string pstrTrialName="")
        {
            try
            {
                if (strTrialName != string.Empty)
                    pstrTrialName = strTrialName;
                if (pstrTrialName.Length < 1)
                    pstrTrialName = Convert.ToString(HttpContext.Current.Session["TrialName"]);

                objCommon.GetDataFromConfig(pstrTrialName, ref objXMLDoc);
                XmlNode objXmlNode = objXMLDoc.SelectSingleNode("configuration/SmtpServer");
                if (objXmlNode != null)
                {
                    smtpInternalserver = Convert.ToString(objXmlNode.FirstChild.InnerText).ToUpper();
                }
            }
            catch (Exception exGetCodingServiceActive)
            {
                AccLogHandler.LogException(Convert.ToString(HttpContext.Current.Session["TrialName"]), exGetCodingServiceActive);
                return "YES";
            }
            return smtpInternalserver;
        }

        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : SendSMTPNotify
      Description : This method used to send Mail to the selected EMailIds
      Author : GOWRISHANKAR S
      Arguments : pstrAddress, pstrMsgBody, pstrMsgSubject
      Returns : string
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public string SendSMTPNotify(string pstrAddress, string pstrMsgBody, string pstrMsgSubject)
        {
            string lstrReturnText = string.Empty;
            try
            {
                string strSMTPServer = string.Empty;
                string strUserName = string.Empty;
                string strPassword = string.Empty;
                string strFromAddress = string.Empty;
                string lstrHostAddress = string.Empty;
                string lstrEnableSSL=string.Empty;
                string lstrPort = string.Empty;
                string lstrSymbol = "||";
                if (pstrMsgSubject.Contains(lstrSymbol))
                {
                    pstrMsgSubject = pstrMsgSubject.Replace(lstrSymbol, string.Empty);
                    strTrialName = "Default";
                }
                //string strPath = System.Web.HttpContext.Current.Server.MapPath("~");
                string strPath = System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().Remove(System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().Length - (System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().Length - System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().LastIndexOf("/")), System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().Length - System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().LastIndexOf("/"));
                strPath = strPath.Remove(0, 8).ToString();
                strPath = strPath.Substring(0, strPath.Length - 3);
                string strDataFileName = strPath + "Acceliant.config";
                //XmlTextReader objXMLReader = new XmlTextReader("C:\\SMTPConfig.xml");
                XmlTextReader objXMLReader = new XmlTextReader(strDataFileName);
                smtpInternalserver = GetSmtpServer();
                lstrHostAddress = DataHandler.Configuration.GetSMTPClientHostAddress;
                if (smtpInternalserver.ToUpper() == "NO")
                {
                    while (objXMLReader.Read())
                    {
                        if (objXMLReader.NodeType == XmlNodeType.Element)
                        {
                            if (objXMLReader.LocalName.ToUpper().Equals("SERVER"))
                            {
                                strSMTPServer = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("USERNAME"))
                            {
                                strUserName = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("PASSWORD"))
                            {
                                strPassword = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("FROMADDRESS"))
                            {
                                strFromAddress = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("ENABLESSL"))
                            {
                                lstrEnableSSL = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("PORT"))
                            {
                                lstrPort = objXMLReader.ReadString();
                            }                            
                        }
                    }
                }
                else if (smtpInternalserver.ToUpper() == "YES")
                {
                    while (objXMLReader.Read())
                    {
                        if (objXMLReader.NodeType == XmlNodeType.Element)
                        {
                            if (objXMLReader.LocalName.ToUpper().Equals("SERVERINTERNAL"))
                            {
                                strSMTPServer = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("USERNAMEINTERNAL"))
                            {
                                strUserName = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("PASSWORDINTERNAL"))
                            {
                                strPassword = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("FROMADDRESSINTERNAL"))
                            {
                                strFromAddress = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("ENABLESSL"))
                            {
                                lstrEnableSSL = objXMLReader.ReadString();
                            }
                            if (objXMLReader.LocalName.ToUpper().Equals("PORT"))
                            {
                                lstrPort = objXMLReader.ReadString();
                            }  
                        }
                    }
                }
                objXMLReader.Close();
                MailMessage objMail = new MailMessage();
                objMail.From = new MailAddress(strFromAddress, strUserName);
                objMail.To.Add(pstrAddress);
                objMail.Subject = pstrMsgSubject;
                objMail.Body = pstrMsgBody;
                if (strAttachmentFile != string.Empty)
                {
                    Attachment attach = new Attachment(strAttachmentFile);
                    objMail.Attachments.Add(attach);
                }
                objMail.IsBodyHtml = true;
                SmtpClient objClient = new SmtpClient();
                objClient.Host = lstrHostAddress;
                objClient.Port = Convert.ToInt32(lstrPort);
                if (lstrEnableSSL == "TRUE")
                    objClient.EnableSsl = true;
                objClient.Credentials = new System.Net.NetworkCredential(strUserName, strPassword);
                objClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                objClient.Send(objMail);
                lstrReturnText = "SUCCESS";
                objClient.Dispose();
                objMail.Dispose();
            }
            catch (Exception ExSendSMTPNotify)
            {

                lstrReturnText = ExSendSMTPNotify.Message;
                throw ExSendSMTPNotify;
            }
            return lstrReturnText;
        }
    }
}

