/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Calendar
File Name : NewMeetingDetail.aspx.cs
Type : User Interface 
Description : This class is used to Accept/Decline Meeting
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 19-Jan-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Calendar
{
    public partial class NewMeetingDetail : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        double dblTimeDiff = 0;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strIsEnglish = "true";
        int intMeetingId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            strTimeZone = Session["USERTIMEZONE"].ToString();
            dblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            if (Convert.ToString(Request["MeetingId"]) != null)
                ViewState["MeetingId"] = Convert.ToInt32(Request["MeetingId"]);
            if (Convert.ToString(ViewState["MeetingId"]) != string.Empty)
                intMeetingId = Convert.ToInt32(ViewState["MeetingId"]);
            if (!IsPostBack)
            {
                Localization();
                GetDetails();
            }
        }

        private void GetDetails()
        {
            string lstrQuery = string.Empty;
            int intDuration = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                IDbConnection dconMail = objDBHelper.GetConnObject();
                IDataReader drdrDetails = null;
                lstrQuery = "SELECT MEETINGTITLE, CALENDARSCHEDULE.SENDERLOGINID, ";
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = lstrQuery + "to_char(MEETINGMASTER.MEETINGDATE+(" + dblTimeDiff.ToString() + "/24),'mm/dd/yyyy'),to_char(MEETINGMASTER.MEETINGDATE+(" + dblTimeDiff.ToString() + "/24),'hh24:mi'),";
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = lstrQuery + "CONVERT(varchar,DATEADD(mi,(" + dblTimeDiff.ToString() + "*60),MEETINGMASTER.MEETINGDATE),101),CONVERT(varchar(5),DATEADD(mi,(" + dblTimeDiff.ToString() + "*60),MEETINGMASTER.MEETINGDATE),108),";
                lstrQuery = lstrQuery + "MEETINGMASTER.DURATION,MEETINGDESCRIPTION  FROM MEETINGMASTER ";
                lstrQuery = lstrQuery + "INNER JOIN CALENDARSCHEDULE ON MEETINGMASTER.MEETINGID = CALENDARSCHEDULE.MEETINGID AND MEETINGMASTER.SENDERLOGINID = CALENDARSCHEDULE.LOGINID ";
                lstrQuery = lstrQuery + "WHERE CALENDARSCHEDULE.ISDELETED = 0 AND MEETINGMASTER.MEETINGID = '" + intMeetingId + "'";

                drdrDetails = objDBHelper.ExecuteDataReader(lstrQuery, dconMail);
                while (drdrDetails.Read())
                {
                    lblMeetingTitle.Text = Convert.ToString(drdrDetails[0]);
                    string[] Invitees = Convert.ToString(drdrDetails[1]).Split(';');
                    lblInvitees.Text = Convert.ToString(Invitees[1]);
                    lblDate.Text = Convert.ToString(drdrDetails[2]);
                    lblStrTime.Text = Convert.ToString(drdrDetails[3]);
                    intDuration = Convert.ToInt32(drdrDetails[4]);
                    lblDuration.Text = String.Format("{0:00}", intDuration / 60) + ":" + String.Format("{0:00}", intDuration % 60);
                    lblDesc.Text = Convert.ToString(drdrDetails[5]);
                }

            }
            catch (Exception ExGetDetails)
            {
                AccLogHandler.LogException(strTrialName, ExGetDetails);
            }
            finally
            {
            }
        }

        private void UpdateMeetingStatus(int AcceptanceStatus)
        {
            bool blnSend = false;
            string strQuery = string.Empty;
            int intExeucteResult = 0;
            
            int lintEventId = 0;
            int lintNewMsgId = 0;
            string lstrUTCDateTime = string.Empty;
            string lstrResourceDesc = string.Empty;
            string lstrSendLoginId = "SYSTEM";
            string lstrMsgSubject = string.Empty;
            string lstrMailBodyAccept = string.Empty;
            string lstrMailBodyDeclined = string.Empty;
            StringBuilder lstrMsgBody = new StringBuilder();
            StringBuilder sqlQuery = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                IDbConnection dconMail = objDBHelper.GetConnObject();
                IDataReader drdrMail = null;
                lstrUTCDateTime = TimeZoneUtility.GetUTC();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                strQuery = "UPDATE MEETINGDETAILS SET ACCEPTANCESTATUS = " + Convert.ToString(AcceptanceStatus) + " WHERE MEETINGID IN(" + intMeetingId + ") AND INVITEELOGINID = '" + strLoginID + "'";
                intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(strQuery));
                if (AcceptanceStatus == 2)
                {
                    sqlQuery.Length = 0;
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery = "SELECT EVENTID.NEXTVAL FROM DUAL";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery = "SELECT NEXT VALUE FOR EVENTID";
                    lintEventId = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));

                    sqlQuery.Length = 0;
                    sqlQuery.Append("INSERT INTO CALENDARSCHEDULE(EVENTID,LOGINID,EVENTNAME,SENDERLOGINID,TYPE,STARTEVENTDATE,STARTTIME,DURATION,EVENTDESCRIPTION, ");
                    sqlQuery.Append("REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS,REPEATUNTILDATE,REMINDTIME,MEETINGID,ISDELETED) ");
                    sqlQuery.Append("SELECT " + lintEventId.ToString() + ",'" + strLoginID + "',CALENDARSCHEDULE.EVENTNAME,CALENDARSCHEDULE.SENDERLOGINID,CALENDARSCHEDULE.TYPE,CALENDARSCHEDULE.STARTEVENTDATE, ");
                    sqlQuery.Append("CALENDARSCHEDULE.STARTTIME,CALENDARSCHEDULE.DURATION,CALENDARSCHEDULE.EVENTDESCRIPTION,CALENDARSCHEDULE.REPEATFREQUENCY, ");
                    sqlQuery.Append("CALENDARSCHEDULE.REPEATFREQUENCYTIMEUNITS, CALENDARSCHEDULE.REPEATUNTILDATE,CALENDARSCHEDULE.REMINDTIME,CALENDARSCHEDULE.MEETINGID, ");
                    sqlQuery.Append("CALENDARSCHEDULE.ISDELETED FROM CALENDARSCHEDULE ");
                    sqlQuery.Append("INNER JOIN MEETINGMASTER ON MEETINGMASTER.MEETINGID =  CALENDARSCHEDULE.MEETINGID ");
                    sqlQuery.Append("AND MEETINGMASTER.SENDERLOGINID = CALENDARSCHEDULE.LOGINID ");
                    sqlQuery.Append("WHERE CALENDARSCHEDULE.MEETINGID = " + intMeetingId + " ");
                    intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(sqlQuery.ToString())); 
                    sqlQuery.Length = 0;
                }

                strQuery = "SELECT SENDERLOGINID, MEETINGTITLE, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = strQuery + "TO_CHAR(MEETINGDATE,'MM/DD/YYYY HH24:MI:SS') || '(GMT)' as MEETINGDATE ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = strQuery + "CONVERT(varchar,meetingdate,101) + ' ' +  CONVERT(varchar,meetingdate,108) + '(GMT)' as MEETINGDATE ";
                strQuery = strQuery + " FROM MEETINGMASTER WHERE MEETINGID = '" + intMeetingId + "'";
                drdrMail = objDBHelper.ExecuteDataReader(strQuery, dconMail);
                while (drdrMail.Read())
                {
                    if (AcceptanceStatus == 2)
                    {
                        lstrMsgSubject = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MEETINGISACCEPTED", ref lstrResourceDesc); //"Meeting is accepted";

                        lstrMailBodyAccept = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_FOLLOWINGMEETINGISACCEPTED", ref lstrResourceDesc) + "\n";
                        lstrMsgBody.Append(lstrMailBodyAccept);
                    }
                    else
                    {
                        lstrMsgSubject = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MEETINGISDECLINED", ref lstrResourceDesc); //"Meeting is declined";
                        lstrMailBodyDeclined = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_FOLLOWINGMEETINGDECLINED", ref lstrResourceDesc) + "\n";
                        lstrMsgBody.Append(lstrMailBodyDeclined);
                    }
                    lstrMsgBody.Append(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_BY", ref lstrResourceDesc) + ": " + drdrMail[0] + "\n");
                    lstrMsgBody.Append(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MEETING", ref lstrResourceDesc) + ": " + drdrMail[1] + "\n");
                    lstrMsgBody.Append(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_STARTDATETIME", ref lstrResourceDesc) + ": " + lstrUTCDateTime + "\n");

                    #region "Mail entry"
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery = "SELECT MESSAGEIDSEQ.NEXTVAL FROM DUAL";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery = "SELECT NEXT VALUE FOR MESSAGEIDSEQ";
                    lintNewMsgId = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                    strQuery = "INSERT  INTO MESSAGES (MESSAGEID,DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,ISSMTPMESSAGE,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO) VALUES('" + lintNewMsgId + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery = strQuery + " TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS') ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery = strQuery + " Convert(Datetime,'" + lstrUTCDateTime + "',110) ";
                    strQuery = strQuery + ",'" + lstrMsgSubject + "','" + lstrMsgBody.ToString() + "','n','n','" + lstrSendLoginId + "','null','0','null','0','0')";
                    intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(strQuery));
                    strQuery = "INSERT  INTO FOLDERDETAILS (LOGINID,FOLDERID,FROMFOLDERID,MESSAGEID,TOLOGINID,FROMLOGINID,MESSAGESUBJECT,DATERECEIVED,DATESENT,ISREAD,READRECEIPTREQUIRED,ISNEWMESSAGE,ISDELETED) VALUES('" + drdrMail[0] + "','1','1','" + lintNewMsgId + "','" + drdrMail[0] + "','" + lstrSendLoginId + "','" + lstrMsgSubject + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery = strQuery + " TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS') ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery = strQuery + " Convert(Datetime,'" + lstrUTCDateTime + "',110),Convert(Datetime,'" + lstrUTCDateTime + "',110) ";
                    strQuery = strQuery + ",'n','n','n','0')";
                    intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(strQuery));
                    strQuery = "INSERT INTO MESSAGERECIPIENTS (MESSAGEID,SERIALNO,TOLOGINID,SMTPADDRESS,TYPE) VALUES('" + lintNewMsgId + "','1','" + drdrMail[0] + "','nil','t')";
                    intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(strQuery));
                    #endregion "Mail entry"
                }
            }
            catch (Exception ExUpdateMeetingStatus)
            {
                AccLogHandler.LogException(strTrialName, ExUpdateMeetingStatus);
            }
            finally
            {
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            string lstrResourceDesc = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NEWEVENTPAGETITLE", ref lstrResourceDesc);
                lblHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_APPOINTMENT", ref lstrResourceDesc);
                lblTableHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_APPOINTMENT", ref lstrResourceDesc);
                lblMeetingTitleLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_TITLE", ref lstrResourceDesc);
                lblInviteesLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_INVITEES", ref lstrResourceDesc);
                lblDateLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_STARTDATE", ref lstrResourceDesc);
                lblStrTimeLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_STARTTIME", ref lstrResourceDesc);
                lblStrTimeLabel.Text = lblStrTimeLabel.Text + "(" + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_HOURFORMAT", ref lstrResourceDesc) + ")";
                lblDurationLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DURATION", ref lstrResourceDesc);
                lblDurationLabel.Text = lblDurationLabel.Text + "(" + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_HOURS", ref lstrResourceDesc) + ":" + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MINUTES", ref lstrResourceDesc) + ")";
                lblDescLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DESCRIPTION", ref lstrResourceDesc);
                cmdAccept.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ACCEPT", ref lstrResourceDesc);
                cmdAccept.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_UPDATE", ref lstrResourceDesc);
                cmdDecline.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DECLINE", ref lstrResourceDesc);
                cmdDecline.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DELETE", ref lstrResourceDesc);
                cmdCancel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CANCEL", ref lstrResourceDesc);
                cmdCancel.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CANCEL", ref lstrResourceDesc);
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NavigateAway
        Description : This Method is used to Navigate away from the current page
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void NavigateAway()
        {
            //Server.Transfer("DraftArticles.aspx");
            Response.Redirect("InvitedMeetings.aspx?PageSelected=Calendar");
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateAway();
        }

        protected void cmdAccept_Click(object sender, EventArgs e)
        {
            UpdateMeetingStatus(2);
            NavigateAway();
        }

        protected void cmdDecline_Click(object sender, EventArgs e)
        {
            UpdateMeetingStatus(3);
            NavigateAway();
        }

    }
}