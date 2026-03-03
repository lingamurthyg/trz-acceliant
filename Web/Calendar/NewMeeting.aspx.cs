/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Calendar
File Name : NewMeeting.aspx.cs
Type : User Interface 
Description : This class is used to Create/Update Meeting
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 21-Jan-2013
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
    public partial class NewMeeting : System.Web.UI.Page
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
        int intEventId = 0;
        string SentDate = string.Empty;
        string PageFrom = string.Empty;
        public string strEnterSomeAddress = string.Empty;
        string tzdiff = string.Empty;
        string Mode = "N";
        public string strUrl = string.Empty;
        string SelectedAppTime = string.Empty;
        string SelectedAppDate = string.Empty;
        int intCurrentYear = 0;
        public string strFromPageToAddressBook = "TEAMSITE";

        protected void Page_Load(object sender, EventArgs e)
        {
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            strTimeZone = Session["USERTIMEZONE"].ToString();
            dblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT"]);

            if (Request.QueryString["Mode"] != null)
            {
                hinhMode.Value = Request.QueryString["Mode"].ToString();
            }
            Mode = hinhMode.Value.Trim();

            if (Request.QueryString["SelectedAppTime"] != null)
            {
                hinhSelectedAppTime.Value = Request.QueryString["SelectedAppTime"].ToString();
            }
            SelectedAppTime = hinhSelectedAppTime.Value.Trim();

            if (Request.QueryString["SelectedAppDate"] != null)
            {
                hinhSelectedAppDate.Value = Request.QueryString["SelectedAppDate"].ToString();
            }
            SelectedAppDate = hinhSelectedAppDate.Value.Trim();

            strUrl = "Availability.aspx";
            lbtAvailability.Attributes.Add("onclick", "return callavail('" + strUrl + "')");
            Localization();
            if (!(Page.IsPostBack))
            {
                PopulateControlsForLocalization();
                if (Mode == "U")
                {
                    if (Request.QueryString["EVENTID"] != null)
                        hinhEventId.Value = Request.QueryString["EVENTID"].ToString();
                    GetMeetingDetail(hinhEventId.Value);
                }
                else
                    AssignInitialValues();
                ListItem li = new ListItem("Year", " ");
                ddlStartYear.Items.Add(li);
                intCurrentYear = DateTime.Now.Year;
                for (int intYearLoop = intCurrentYear; intYearLoop <= intCurrentYear + 20; intYearLoop++)
                {
                    ddlStartYear.Items.Add(intYearLoop.ToString());
                    ddlUntilYear.Items.Add(intYearLoop.ToString());
                }
                ddlStartYear.SelectedValue = intCurrentYear.ToString();
            }
            cmdSelectCalendarTo.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtCalendarTo.ClientID + "','" + hinhCalendarToID.ClientID + "');");
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void Localization()
        {
            
            string lstrResourceDesc = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NEWMEETINGPAGETITLE", ref lstrResourceDesc);
                strEnterSomeAddress = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ENTERADDRESSTOINBOX", ref lstrResourceDesc);
                lblHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SCHEDULEANAPPOINTMENT", ref lstrResourceDesc);
                lblMsgMandatory.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_REQFIELDSMARKEDWITHASTERIK", ref lstrResourceDesc);
                lblTableHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SCHEDULEAPPOINTMENT", ref lstrResourceDesc);
                cmdSelectCalendarTo.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_BTN_INVITE", ref lstrResourceDesc);
                cmdSelectCalendarTo.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALLOWSTOSELECTUSERS", ref lstrResourceDesc);
                lbtAvailability.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CHECKINVITEESAVAILABILITY", ref lstrResourceDesc);
                lblCalendarTo.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_INVITEUSERS", ref lstrResourceDesc);
                lblCalendarTitle.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_TITLE", ref lstrResourceDesc);
                lblMeetingDate.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MEETINGDATE", ref lstrResourceDesc);
                lblStartTime.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_STARTTIME", ref lstrResourceDesc);
                lblDuration.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DURATION", ref lstrResourceDesc);
                lblDurationHours.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_HOURS", ref lstrResourceDesc);
                lblPrivacy.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PRIVACY", ref lstrResourceDesc);
                lblRepeatMeeting.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_REPEATMEETING", ref lstrResourceDesc);
                lblDescription.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DESCRIPTION", ref lstrResourceDesc);
                lblUntilDuration.Text = lblDuration.Text;
                lblUntil.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_UNTIL", ref lstrResourceDesc);
                lblReminder.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_REMINDER", ref lstrResourceDesc);
                lblSendAReminder.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SENDAREMINDER", ref lstrResourceDesc);
                lblSendAReminder.Text = lblSendAReminder.Text + "(" + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SMALLOPTIONAL", ref lstrResourceDesc) + ")";
                lblBeforeTheMeeting.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_BEFOREMEETING", ref lstrResourceDesc);
                cmdSave.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CREATE", ref lstrResourceDesc);
                cmdSave.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CREATEAPPOINTMENTTOSELECTEDUSERS", ref lstrResourceDesc);
                cmdCancel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CANCEL", ref lstrResourceDesc);
                cmdCancel.ToolTip = cmdCancel.Text;
                hinhSendToErrMsg.Value = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_PLZSELETATLEASTONEUSER", ref lstrResourceDesc);
                hinhTitleErrMsg.Value = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ENTERTITLEFORMEETING", ref lstrResourceDesc);
                hinhDescErrMsg.Value = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ENTERMEETINGDESC", ref lstrResourceDesc);
                vsumCalendar.HeaderText = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SUMMARYHEADING", ref lstrResourceDesc);
                if (Mode == "U")
                {
                    cmdSave.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_UPDATE", ref lstrResourceDesc);
                    cmdSave.ToolTip = cmdSave.Text;
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
            }
        }
        private void PopulateControlsForLocalization()
        {
            
            string lstrResourceDesc = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                rblPrivacy.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PUBLIC", ref lstrResourceDesc), "b"));
                rblPrivacy.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PRIVATE", ref lstrResourceDesc), "p"));
                rblPrivacy.Items[0].Selected = true;

                rblRepeatMeeting.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NOREPEAT", ref lstrResourceDesc), "norepeat"));
                rblRepeatMeeting.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_REPEAT", ref lstrResourceDesc), "repeat"));
                rblRepeatMeeting.Items[0].Selected = true;
                setMeetingStatus(false);
                ddlRepeatFreq.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EVERY", ref lstrResourceDesc), "Every"));
                ddlRepeatFreq.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EVERYTWO", ref lstrResourceDesc), "EveryOther"));
                ddlRepeatFreq.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EVERYTHREE", ref lstrResourceDesc), "EveryThird"));
                ddlRepeatFreq.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EVERYFOUR", ref lstrResourceDesc), "EveryFourth"));

                ddlRepeatFreUnit.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DAY", ref lstrResourceDesc), "day"));
                ddlRepeatFreUnit.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_WEEK", ref lstrResourceDesc), "Week"));
                ddlRepeatFreUnit.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MONTH", ref lstrResourceDesc), "Month"));
                ddlRepeatFreUnit.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_YEAR", ref lstrResourceDesc), "Year"));
                ddlRepeatFreUnit.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_WEEKDAY", ref lstrResourceDesc), "Weekday"));
                ddlRepeatFreUnit.Items.Add(new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SATANDSUN", ref lstrResourceDesc), "Sat and Sun"));
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
            }
        }

        private string GetCurrentDateTime()
        {
            string CurrentDateTime = string.Empty;
            string lstrSqlQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSqlQuery = "SELECT TO_CHAR(sysdate,'mm/dd/yyyy HH24:mi') AS EventStartDate FROM dual";
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSqlQuery = "SELECT Convert(varchar,GETDATE(),101) + ' ' + CONVERT(varchar(5),GETDATE(),108) AS EventStartDate";

                CurrentDateTime = Convert.ToString(objDBHelper.ExecuteScalar(lstrSqlQuery));
            }
            catch (Exception ExGetCurrentDateTime)
            {
                throw ExGetCurrentDateTime;
            }
            finally
            {
            }
            return CurrentDateTime;
        }

        private bool GetSelectedDateTimeStatus(string MeetingDate, string MeetingStartTime)
        {
            string lstrSqlQuery = string.Empty;
            double Count = 0;
            string ftzdiff = Convert.ToString(Session["TimeDiffGMT"]);
            bool lblnReturn = false;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSqlQuery = "SELECT round((TO_DATE('" + MeetingDate + " " + MeetingStartTime + "','mm/dd/yyyy HH24:mi') - (" + ftzdiff + "*60)/1440)-(sysdate - (" + ftzdiff + "*60)/1440),2) as Count FROM dual";
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSqlQuery = "SELECT DATEDIFF(mi,GETUTCDATE(),DateAdd(mi,-(" + ftzdiff + "*60),CONVERT(DateTime,'" + MeetingDate + " " + MeetingStartTime + "',110)))";
                Count = Convert.ToDouble(objDBHelper.ExecuteScalar(lstrSqlQuery));
                if (Count < 0)
                    lblnReturn = false;
                else
                    lblnReturn = true;
            }
            catch (Exception ExGetSelectedDateTimeStatus)
            {
                lblnReturn = false;
                throw ExGetSelectedDateTimeStatus;
            }
            finally
            {
            }
            return lblnReturn;
        }
        private bool VerifyInvitees()
        {
            
            string lstrSqlQuery = string.Empty;
            int Count = 0;
            int i = 0;
            bool RetVal = true;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                string[] Invitees = txtCalendarTo.Text.Trim().Split(',');
                for (i = 0; i < Invitees.Length; i++)
                {
                    lstrSqlQuery = "SELECT COUNT(LOGINID) FROM CTUSER WHERE LOGINID='" + Convert.ToString(Invitees[i]) + "'";
                    Count = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSqlQuery));
                    if (Count <= 0)
                        RetVal = false;
                }
                return RetVal;
            }
            catch (Exception ExVerifyInvitees)
            {
                AccLogHandler.LogMessage(strTrialName, ExVerifyInvitees.Message);
                return false;
            }
            finally
            {
            }
        }
        private void AssignInitialValues()
        {
            string[] DateandTime;
            string CurrentDateTime = String.Format("{0:MM/dd/yyyy HH:mm}", DateTime.Now);
            string CurrentDate = string.Empty;
            string CurrentTime = string.Empty;
            string CurrentDay = string.Empty;
            string CurrentMonth = string.Empty;
            string CurrentYear = string.Empty;
            string CurrentHour = string.Empty;
            string CurrentMins = string.Empty;
            try
            {
                DateandTime = GetCurrentDateTime().Split(' ');
                CurrentDate = Convert.ToString(DateandTime[0]);
                CurrentTime = Convert.ToString(DateandTime[1]);
                string[] SplittedDate;
                if (SelectedAppDate != string.Empty)
                    SplittedDate = SelectedAppDate.Split('/');
                else
                    SplittedDate = CurrentDate.Split('/');
                CurrentMonth = String.Format("{0:00}", Convert.ToString(SplittedDate[0]));
                CurrentDay = String.Format("{0:00}", Convert.ToString(SplittedDate[1]));
                CurrentYear = String.Format("{0:00}", Convert.ToString(SplittedDate[2]));
                string[] SplittedTime;
                if (SelectedAppTime != string.Empty)
                    SplittedTime = SelectedAppTime.Split(':');
                else
                    SplittedTime = CurrentTime.Split(':');
                CurrentHour = String.Format("{0:00}", Convert.ToString(SplittedTime[0]));
                CurrentMins = String.Format("{0:00}", Convert.ToString(SplittedTime[1]));

                if (Convert.ToInt32(CurrentMins) > 30)
                {
                    ddlStartMin.SelectedValue = "00";
                    if (Convert.ToInt32(CurrentHour) < 23)
                        CurrentHour = Convert.ToString(Convert.ToInt32(CurrentHour) + 1);
                    CurrentHour = String.Format("{0:00}", CurrentHour);
                }
                else
                    ddlStartMin.SelectedValue = "30";
                if (SelectedAppTime != string.Empty)
                    ddlStartMin.SelectedValue = "00";
                ddlStartHour.SelectedValue = CurrentHour;
                ddlStartMon.SelectedValue = CurrentMonth;
                ddlStartDay.SelectedValue = CurrentDay;
                ddlStartYear.SelectedValue = CurrentYear;
                ddlUntilMonth.SelectedValue = CurrentMonth;
                ddlUntilDay.SelectedValue = CurrentDay;
                ddlUntilYear.SelectedValue = CurrentYear;
            }
            catch (Exception ex)
            {
            }
        }
        private void GetMeetingDetail(string pstrEventId)
        {

            StringBuilder lstrSqlQuery = new StringBuilder();
            string[] Invitees;
            string[] MeetingDate;
            string[] MeetingUntilDate;
            string[] MeetingTime;
            int Duration = 0;
            string RepeatFreq = string.Empty;
            string ftzdiff = Convert.ToString(Session["TimeDiffGMT"]);
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                IDbConnection dconCalendar = objDBHelper.GetConnObject();
                IDataReader drdrDetails = null;
                lstrSqlQuery.Length = 0;
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                {
				    lstrSqlQuery.Append("SELECT MEETINGMASTER.MEETINGID,MEETINGMASTER.SENDERLOGINID,MEETINGMASTER.MEETINGTITLE,MEETINGMASTER.MEETINGDESCRIPTION, ");
                    lstrSqlQuery.Append("TO_CHAR(MEETINGMASTER.MEETINGDATE,'mm/dd/yyyy') AS MEETINGDATE,to_char(MEETINGMASTER.MEETINGDATE+(" + ftzdiff + "/24),'hh24:mi')as STARTTIME,MEETINGMASTER.DURATION,MEETINGMASTER.TYPE, ");
				    lstrSqlQuery.Append("CALENDARSCHEDULE.SENDERLOGINID AS INVITEELIST, CALENDARSCHEDULE.REPEATFREQUENCY, CALENDARSCHEDULE.REPEATFREQUENCYTIMEUNITS, ");
				    lstrSqlQuery.Append("TO_CHAR(CALENDARSCHEDULE.REPEATUNTILDATE,'mm/dd/yyyy') AS REPEATUNTILDATE, CALENDARSCHEDULE.REMINDTIME FROM MEETINGMASTER ");
				    lstrSqlQuery.Append("INNER JOIN CALENDARSCHEDULE ON CALENDARSCHEDULE.MEETINGID = MEETINGMASTER.MEETINGID ");
                    lstrSqlQuery.Append("WHERE MEETINGMASTER.SENDERLOGINID = '" + strLoginID + "' AND CALENDARSCHEDULE.EVENTID = " + pstrEventId + " AND CALENDARSCHEDULE.ISDELETED = 0 ");
                }
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrSqlQuery.Append("SELECT MEETINGMASTER.MEETINGID,MEETINGMASTER.SENDERLOGINID,MEETINGMASTER.MEETINGTITLE,MEETINGMASTER.MEETINGDESCRIPTION, ");
                    lstrSqlQuery.Append("CONVERT(varchar,MEETINGMASTER.MEETINGDATE,101) AS MEETINGDATE,CONVERT(varchar(5),DATEADD(mi,(" + ftzdiff + "*60),MEETINGMASTER.MEETINGDATE),108)as STARTTIME,MEETINGMASTER.DURATION,MEETINGMASTER.TYPE, ");
                    lstrSqlQuery.Append("CALENDARSCHEDULE.SENDERLOGINID AS INVITEELIST, CALENDARSCHEDULE.REPEATFREQUENCY, CALENDARSCHEDULE.REPEATFREQUENCYTIMEUNITS, ");
                    lstrSqlQuery.Append("Convert(varchar,CALENDARSCHEDULE.REPEATUNTILDATE,101) AS REPEATUNTILDATE, CALENDARSCHEDULE.REMINDTIME FROM MEETINGMASTER ");
                    lstrSqlQuery.Append("INNER JOIN CALENDARSCHEDULE ON CALENDARSCHEDULE.MEETINGID = MEETINGMASTER.MEETINGID ");
                    lstrSqlQuery.Append("WHERE MEETINGMASTER.SENDERLOGINID = '" + strLoginID + "' AND CALENDARSCHEDULE.EVENTID = " + pstrEventId + " AND CALENDARSCHEDULE.ISDELETED = 0 ");
                }

                drdrDetails = objDBHelper.ExecuteDataReader(lstrSqlQuery.ToString(), dconCalendar);
                while (drdrDetails.Read())
                {
                    hinhMeetingId.Value = Convert.ToString(drdrDetails["MEETINGID"]);
                    Invitees = Convert.ToString(drdrDetails["INVITEELIST"]).Split(';');
                        txtCalendarTo.Text = Convert.ToString(Invitees[1]);
                        txtCalendarTitle.Text = Convert.ToString(drdrDetails["MEETINGTITLE"]);
                        MeetingDate = Convert.ToString(drdrDetails["MEETINGDATE"]).Split('/');
                        ddlStartMon.SelectedValue = String.Format("{0:00}", Convert.ToString(MeetingDate[0]));
                        ddlStartDay.SelectedValue = String.Format("{0:00}", Convert.ToString(MeetingDate[1]));
                        ddlStartYear.SelectedValue = String.Format("{0:00}", Convert.ToString(MeetingDate[2]));
                        MeetingTime = Convert.ToString(drdrDetails["STARTTIME"]).Split(':');
                        ddlStartHour.SelectedValue = Convert.ToString(MeetingTime[0]);
                        ddlStartMin.SelectedValue = Convert.ToString(MeetingTime[1]);
                        Duration = Convert.ToInt32(drdrDetails["DURATION"]);
                        ddlDurationHour.SelectedValue = String.Format("{0:00}", Duration / 60);
                        ddlDurationMins.SelectedValue = String.Format("{0:00}", Duration % 60);
                        rblPrivacy.SelectedValue = Convert.ToString(drdrDetails["TYPE"]);
                        txtDescription.Text = Convert.ToString(drdrDetails["MEETINGDESCRIPTION"]);
                        RepeatFreq = Convert.ToString(drdrDetails["REPEATFREQUENCY"]);
                        if (RepeatFreq != "")
                        {
                            rblRepeatMeeting.SelectedValue = "repeat";
                            ddlRepeatFreq.SelectedValue = Convert.ToString(drdrDetails["REPEATFREQUENCY"]);
                            ddlRepeatFreUnit.SelectedValue = Convert.ToString(drdrDetails["REPEATFREQUENCYTIMEUNITS"]);
                            MeetingUntilDate = Convert.ToString(drdrDetails["REPEATUNTILDATE"]).Split('/');
                            ddlUntilMonth.SelectedValue = String.Format("{0:00}", Convert.ToString(MeetingUntilDate[0]));
                            ddlUntilDay.SelectedValue = String.Format("{0:00}", Convert.ToString(MeetingUntilDate[1]));
                            ddlUntilYear.SelectedValue = String.Format("{0:00}", Convert.ToString(MeetingUntilDate[2]));
                            setMeetingStatus(true);
                        }
                        else
                        {
                            rblRepeatMeeting.SelectedValue = "norepeat";
                            ddlUntilMonth.SelectedValue = String.Format("{0:00}", Convert.ToString(MeetingDate[0]));
                            ddlUntilDay.SelectedValue = String.Format("{0:00}", Convert.ToString(MeetingDate[1]));
                            ddlUntilYear.SelectedValue = String.Format("{0:00}", Convert.ToString(MeetingDate[2]));
                            setMeetingStatus(false);
                        }
                        ddlReminder.SelectedValue = String.Format("{0:00}", Convert.ToString(drdrDetails["REMINDTIME"]));
                }
                drdrDetails.Close();
            }
            catch (Exception ExGetMeetingDetails)
            {
                AccLogHandler.LogException(strTrialName, ExGetMeetingDetails);
            }
            finally
            {
            }
        }
        private void CreateAppointment()
        {
            string MeetingId = string.Empty;
            string EventId = string.Empty;
            string MeetingDateTime = string.Empty;
            string MeetingDate = string.Empty;
            string MeetingStartTime = string.Empty;
            int Duration = 0;
            int AcceptanceStatus = 0;
            int i = 0;
            string Privacy = string.Empty;
            string RepeatFreq = string.Empty;
            string RepeatFreqUnit = string.Empty;
            string RepeatUntilDate = string.Empty;
            StringBuilder sqlQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconCreateApp = null;
            IDbTransaction dtrCreateApp = null;
            string ftzdiff = Convert.ToString(Session["TimeDiffGMT"]);
            int lintExecuteResult = 0;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dconCreateApp = objDBHelper.GetConnObject();
                dtrCreateApp = dconCreateApp.BeginTransaction();
                sqlQuery.Length = 0;
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    sqlQuery.Append("SELECT MEETINGID.NEXTVAL FROM DUAL");
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    sqlQuery.Append("SELECT NEXT VALUE FOR MEETINGID");
                MeetingId = Convert.ToString(objDBHelper.ExecuteScalar(sqlQuery.ToString()));
                sqlQuery.Length = 0;
                MeetingDate = ddlStartMon.SelectedValue.Trim() + "/" + ddlStartDay.SelectedValue.Trim() + "/" + ddlStartYear.SelectedValue.Trim();
                MeetingStartTime = ddlStartHour.SelectedValue + ":" + ddlStartMin.SelectedValue;
                Duration = Convert.ToInt32(ddlDurationHour.SelectedValue) * 60 + Convert.ToInt32(ddlDurationMins.SelectedValue);

                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    sqlQuery.Append("SELECT TO_CHAR(TO_DATE('" + MeetingDate + " " + MeetingStartTime + "','mm/dd/yyyy HH24:mi') - (" + ftzdiff + "*60)/1440,'mm/dd/yyyy HH24:mi') AS EventStartDate FROM dual");
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    sqlQuery.Append("SELECT Convert(varchar,DateAdd(mi,-(" + ftzdiff + "*60),'" + MeetingDate + " " + MeetingStartTime + "'),101) + ' ' + CONVERT(varchar(5),DateAdd(mi,-(" +ftzdiff + "*60),'" + MeetingDate + " " + MeetingStartTime + "'),108) AS EventStartDate");
                MeetingDateTime = Convert.ToString(objDBHelper.ExecuteScalar(sqlQuery.ToString()));
                string[] MeetGMT = MeetingDateTime.Split(' ');
                string[] Invitees = txtCalendarTo.Text.Trim().Split(',');
                Privacy = rblPrivacy.SelectedValue;
                sqlQuery.Length = 0;

                string strMeetingTitle = txtCalendarTitle.Text.Trim().Replace("'", "''");
                string strMeetingDescription = txtDescription.Text.Trim().Replace("'", "''");

                sqlQuery.Append("INSERT INTO MEETINGMASTER(MEETINGID,SENDERLOGINID,MEETINGTITLE,MEETINGDESCRIPTION,MEETINGDATE,STARTTIME,");
                sqlQuery.Append("DURATION,NOOFINVITEES,NOOFINVITEESACCEPTED,ISDELETED,TYPE) ");
                sqlQuery.Append(" VALUES(" + MeetingId + ",'" + strLoginID + "','" + strMeetingTitle + "','" + strMeetingDescription + "',");
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
				    sqlQuery.Append("TO_DATE('"+MeetingDateTime+"','mm/dd/yyyy HH24:mi'),'"+Convert.ToString(MeetGMT[1])+"',"+Duration+","+Invitees.Length+",");
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    sqlQuery.Append("Convert(Datetime,'" + MeetingDateTime + "',110),'" + Convert.ToString(MeetGMT[1]) + "'," + Duration + "," + Invitees.Length + ",");
                sqlQuery.Append("0,0,'" + Privacy + "')");
                lintExecuteResult = objDBHelper.ExecuteNonQuery(sqlQuery.ToString(), dtrCreateApp);
                sqlQuery.Length = 0;
                for (i = 0; i < Invitees.Length; i++)
                {
                    sqlQuery.Length = 0;
                    if (strLoginID == Convert.ToString(Invitees[i]))
                        AcceptanceStatus = 0;
                    else
                        AcceptanceStatus = 1;
                    sqlQuery.Append("INSERT INTO MEETINGDETAILS(MEETINGID,INVITEELOGINID,ACCEPTANCESTATUS) ");
                    sqlQuery.Append(" VALUES(" + MeetingId + ",'" + Convert.ToString(Invitees[i]) + "'," + AcceptanceStatus + ")");
                    lintExecuteResult = objDBHelper.ExecuteNonQuery(sqlQuery.ToString(), dtrCreateApp);
                }
                sqlQuery.Length = 0;
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
				    sqlQuery.Append("SELECT EVENTID.NEXTVAL FROM DUAL");
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    sqlQuery.Append("SELECT NEXT VALUE FOR EVENTID");
                EventId = Convert.ToString(objDBHelper.ExecuteScalar(sqlQuery.ToString()));
                sqlQuery.Length = 0;
                sqlQuery.Append("INSERT INTO CALENDARSCHEDULE(EVENTID,LOGINID,EVENTNAME,SENDERLOGINID,TYPE,STARTEVENTDATE,STARTTIME,");
                sqlQuery.Append("DURATION,EVENTDESCRIPTION,");
                if (rblRepeatMeeting.SelectedValue.Trim() == "repeat")
                {
                    sqlQuery.Append("REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS,REPEATUNTILDATE,");
                }
                else
                    sqlQuery.Append("REPEATUNTILDATE,");
                sqlQuery.Append("REMINDTIME,MEETINGID,ISDELETED) ");
                sqlQuery.Append(" VALUES (" + EventId + ",'" + strLoginID  + "','" + strMeetingTitle + "','" + strLoginID + ";" + txtCalendarTo.Text.Trim() + "',");
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
				    sqlQuery.Append("'"+Privacy+"',TO_DATE('"+MeetingDateTime+"','mm/dd/yyyy HH24:mi'),'"+Convert.ToString(MeetGMT[1])+"',");
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    sqlQuery.Append("'" + Privacy + "',Convert(Datetime,'" + MeetingDateTime + "',110),'" + Convert.ToString(MeetGMT[1]) + "',");
                sqlQuery.Append("" + Duration + ",'" + strMeetingDescription + "',");

                if (rblRepeatMeeting.SelectedValue.Trim() == "repeat")
                {
                    RepeatFreq = ddlRepeatFreq.SelectedValue.Trim();
                    RepeatFreqUnit = ddlRepeatFreUnit.SelectedValue.Trim();
                    RepeatUntilDate = ddlUntilMonth.SelectedValue + "/" + ddlUntilDay.SelectedValue + "/" + ddlUntilYear.SelectedValue;
                    if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                        sqlQuery.Append("'" + RepeatFreq + "','" + RepeatFreqUnit + "',TO_DATE('" + RepeatUntilDate + "','mm/dd/yyyy'),");
                    else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        sqlQuery.Append("'" + RepeatFreq + "','" + RepeatFreqUnit + "',Convert(Datetime,'" + RepeatUntilDate + "',101),");
                }
                else
                {
                    if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                        sqlQuery.Append("TO_DATE('" + MeetingDateTime + "','mm/dd/yyyy HH24:mi'),");
                    else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        sqlQuery.Append("Convert(Datetime,'" + MeetingDateTime + "',101),");
                }
                sqlQuery.Append("" + ddlReminder.SelectedValue + "," + MeetingId + ",0)");
                lintExecuteResult = objDBHelper.ExecuteNonQuery(sqlQuery.ToString(), dtrCreateApp);
                dtrCreateApp.Commit();
            }
            catch (Exception ExCreateAppointment)
            {
                dtrCreateApp.Rollback();
                AccLogHandler.LogException(strTrialName, ExCreateAppointment);
            }
            finally
            {
                if (dtrCreateApp != null)
                    dtrCreateApp.Dispose();
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }
        }

        private void UpdateAppointment()
        {
            string MeetingId = hinhMeetingId.Value.Trim();
            string EventId = hinhEventId.Value.Trim();
            string MeetingDateTime = string.Empty;
            string MeetingDate = string.Empty;
            string MeetingStartTime = string.Empty;
            int Duration = 0;
            int AcceptanceStatus = 0;
            int i = 0;
            string Privacy = string.Empty;
            string RepeatFreq = string.Empty;
            string RepeatFreqUnit = string.Empty;
            string RepeatUntilDate = string.Empty;
            StringBuilder sqlQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconUpdateApp = null;
            IDbTransaction dtrUpdateApp = null;
            string ftzdiff = Convert.ToString(Session["TimeDiffGMT"]);
            int lintExecuteResult = 0;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dconUpdateApp = objDBHelper.GetConnObject();
                dtrUpdateApp = dconUpdateApp.BeginTransaction();

                sqlQuery.Length = 0;
                MeetingDate = ddlStartMon.SelectedValue.Trim() + "/" + ddlStartDay.SelectedValue.Trim() + "/" + ddlStartYear.SelectedValue.Trim();
                MeetingStartTime = ddlStartHour.SelectedValue + ":" + ddlStartMin.SelectedValue;
                Duration = Convert.ToInt32(ddlDurationHour.SelectedValue) * 60 + Convert.ToInt32(ddlDurationMins.SelectedValue);
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    sqlQuery.Append("SELECT TO_CHAR(TO_DATE('" + MeetingDate + " " + MeetingStartTime + "','mm/dd/yyyy HH24:mi') - (" + ftzdiff + "*60)/1440,'mm/dd/yyyy HH24:mi') AS EventStartDate FROM dual");
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    sqlQuery.Append("SELECT Convert(varchar,DateAdd(mi,-(" + ftzdiff + "*60),'" + MeetingDate + " " + MeetingStartTime + "'),101) + ' ' + CONVERT(varchar(5),DateAdd(mi,-(" + ftzdiff + "*60),'" + MeetingDate + " " + MeetingStartTime + "'),108) AS EventStartDate");
                MeetingDateTime = Convert.ToString(objDBHelper.ExecuteScalar(sqlQuery.ToString()));
                string[] MeetGMT = MeetingDateTime.Split(' ');
                string[] Invitees = txtCalendarTo.Text.Trim().Split(',');
                Privacy = rblPrivacy.SelectedValue;
                sqlQuery.Length = 0;
                string strMeetingTitle = txtCalendarTitle.Text.Trim().Replace("'", "''");
                string strMeetingDescription = txtDescription.Text.Trim().Replace("'", "''");

                sqlQuery.Append("UPDATE MEETINGMASTER SET MEETINGTITLE='" + strMeetingTitle + "',MEETINGDESCRIPTION='" + strMeetingDescription + "',");
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
				    sqlQuery.Append("MEETINGDATE=TO_DATE('"+MeetingDateTime+"','mm/dd/yyyy HH24:mi'),STARTTIME='"+Convert.ToString(MeetGMT[1])+"',");
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    sqlQuery.Append("MEETINGDATE=Convert(Datetime,'" + MeetingDateTime + "',110),STARTTIME='" + Convert.ToString(MeetGMT[1]) + "',");

                sqlQuery.Append("DURATION=" + Duration + ",TYPE='" + Privacy + "' ");
                sqlQuery.Append(" WHERE MEETINGID = '" + MeetingId + "'");
                lintExecuteResult = objDBHelper.ExecuteNonQuery(sqlQuery.ToString(), dtrUpdateApp);
                sqlQuery.Length = 0;
                int UserCount = 0;
                string UserIds = string.Empty;
                for (i = 0; i < Invitees.Length; i++)
                {
                    UserIds = UserIds + ",'" + Convert.ToString(Invitees[i]) + "'";
                    sqlQuery.Length = 0;
                    if (strLoginID == Convert.ToString(Invitees[i]))
                        AcceptanceStatus = 0;
                    else
                        AcceptanceStatus = 1;
                    sqlQuery.Append("SELECT COUNT(INVITEELOGINID) AS COUNT FROM MEETINGDETAILS WHERE MEETINGID=" + MeetingId + " AND INVITEELOGINID = '" + Convert.ToString(Invitees[i]) + "'");
                    UserCount = Convert.ToInt32(objDBHelper.ExecuteScalar(sqlQuery.ToString(),dtrUpdateApp));
                    sqlQuery.Length = 0;
                    if (UserCount <= 0)
                    {
                        sqlQuery.Append("INSERT INTO MEETINGDETAILS(MEETINGID,INVITEELOGINID,ACCEPTANCESTATUS) ");
                        sqlQuery.Append(" VALUES(" + MeetingId + ",'" + Convert.ToString(Invitees[i]) + "'," + AcceptanceStatus + ")");
                        lintExecuteResult = objDBHelper.ExecuteNonQuery(sqlQuery.ToString(), dtrUpdateApp);
                    }
                }
                UserIds = UserIds.Substring(1, UserIds.Length - 1);
                sqlQuery.Length = 0;
                sqlQuery.Append("DELETE FROM MEETINGDETAILS WHERE MEETINGID = " + hinhMeetingId.Value.Trim() + " AND INVITEELOGINID NOT IN(" + UserIds + ")");
                lintExecuteResult = objDBHelper.ExecuteNonQuery(sqlQuery.ToString(), dtrUpdateApp);
                sqlQuery.Length = 0;

                sqlQuery.Append("UPDATE CALENDARSCHEDULE SET SENDERLOGINID='" + strLoginID + ";" + txtCalendarTo.Text.Trim() + "',");
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
				    sqlQuery.Append("TYPE='"+Privacy+"',STARTEVENTDATE=TO_DATE('"+MeetingDateTime+"','mm/dd/yyyy HH24:mi'),STARTTIME='"+Convert.ToString(MeetGMT[1])+"',");
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    sqlQuery.Append("TYPE='" + Privacy + "',STARTEVENTDATE=Convert(Datetime,'" + MeetingDateTime + "',110),STARTTIME='" + Convert.ToString(MeetGMT[1]) + "',");

                sqlQuery.Append("DURATION=" + Duration + ",EVENTDESCRIPTION='" + strMeetingDescription + "', ");
                sqlQuery.Append("REMINDTIME=" + ddlReminder.SelectedValue + ",EVENTNAME='" + strMeetingTitle + "' ");
                if (rblRepeatMeeting.SelectedValue.Trim() == "repeat")
                {
                    RepeatFreq = ddlRepeatFreq.SelectedValue.Trim();
                    RepeatFreqUnit = ddlRepeatFreUnit.SelectedValue.Trim();
                    RepeatUntilDate = ddlUntilMonth.SelectedValue + "/" + ddlUntilDay.SelectedValue + "/" + ddlUntilYear.SelectedValue;
                    if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                        sqlQuery.Append(", REPEATFREQUENCY='" + RepeatFreq + "',REPEATFREQUENCYTIMEUNITS='" + RepeatFreqUnit + "',REPEATUNTILDATE=TO_DATE('" + RepeatUntilDate + "','mm/dd/yyyy') ");
                    else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        sqlQuery.Append(", REPEATFREQUENCY='" + RepeatFreq + "',REPEATFREQUENCYTIMEUNITS='" + RepeatFreqUnit + "',REPEATUNTILDATE=Convert(DateTime,'" + RepeatUntilDate + "',110) ");
                }
                else
                {
                    RepeatFreq = string.Empty;
                    RepeatFreqUnit = string.Empty;
                    RepeatUntilDate = string.Empty;
                    if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                        sqlQuery.Append(", REPEATFREQUENCY='" + RepeatFreq + "',REPEATFREQUENCYTIMEUNITS='" + RepeatFreqUnit + "',REPEATUNTILDATE=TO_DATE('" + MeetingDate + "','mm/dd/yyyy') ");
                    else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        sqlQuery.Append(", REPEATFREQUENCY='" + RepeatFreq + "',REPEATFREQUENCYTIMEUNITS='" + RepeatFreqUnit + "',REPEATUNTILDATE=Convert(DateTime,'" + MeetingDate + "',110) ");
                }
                sqlQuery.Append(" WHERE EVENTID=" + EventId + " AND LOGINID = '" + strLoginID + "'");
                lintExecuteResult = objDBHelper.ExecuteNonQuery(sqlQuery.ToString(), dtrUpdateApp);
                dtrUpdateApp.Commit();
            }
            catch (Exception ExUpdateAppointment)
            {
                dtrUpdateApp.Rollback();
                AccLogHandler.LogException(strTrialName, ExUpdateAppointment);
            }
            finally
            {
                if (dtrUpdateApp != null)
                    dtrUpdateApp.Dispose();
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }
        }

        private bool ValidateDate(string SelectedDate)
        {
            bool lblReturn = false;
            try
            {
                string[] dateParts = SelectedDate.Split('/');
                DateTime DateToVerify = new
                    DateTime(Convert.ToInt32(dateParts[2]),
                    Convert.ToInt32(dateParts[0]),
                    Convert.ToInt32(dateParts[1]));
                lblReturn = true;
            }
            catch (Exception ExValidateDate)
            {
                lblReturn = false;
                throw ExValidateDate;
            }
            return lblReturn;
        }

        private bool ValidateFormValues()
        {
            string MeetingDate = string.Empty;
            string MeetingStartTime = string.Empty;
            string MeetingUntilDate = string.Empty;
            string MeetingUntilTime = string.Empty;
            string RepeatUntilDate = string.Empty;
            string lstrResourceDesc = string.Empty;
            bool lblnReturn = false;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                if (txtCalendarTo.Text.Trim() == "")
                {
                    Acceliant.CoreLibrary.MessageBox.Show(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_PLZSELETATLEASTONEUSER", ref lstrResourceDesc));
                    return false;
                }
                if (!(VerifyInvitees()))
                {
                    Acceliant.CoreLibrary.MessageBox.Show(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_INVALIDINVITEEADDRESS", ref lstrResourceDesc));
                    return false;
                }
                if (txtCalendarTitle.Text.Trim() == "")
                {
                    Acceliant.CoreLibrary.MessageBox.Show(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ENTERTITLEFORMEETING", ref lstrResourceDesc));
                    return false;
                }
                if (txtCalendarTitle.Text.Length > 60)
                {
                    Acceliant.CoreLibrary.MessageBox.Show(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_TITLEMAXSIZE", ref lstrResourceDesc));
                    return false;
                }

                if (ddlStartDay.SelectedValue == " " || ddlStartMon.SelectedValue == " " || ddlStartYear.SelectedValue == " ")
                {
                    Acceliant.CoreLibrary.MessageBox.Show(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SELETVALIDMEETINGDATE", ref lstrResourceDesc));
                    return false;
                }
                MeetingDate = ddlStartMon.SelectedValue.Trim() + "/" + ddlStartDay.SelectedValue.Trim() + "/" + ddlStartYear.SelectedValue.Trim();
                MeetingStartTime = ddlStartHour.SelectedValue + ":" + ddlStartMin.SelectedValue;
                if (!(ValidateDate(MeetingDate)))
                {
                    Acceliant.CoreLibrary.MessageBox.Show(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SELETVALIDMEETINGDATE", ref lstrResourceDesc));
                    return false;
                }
                if (!(GetSelectedDateTimeStatus(MeetingDate, MeetingStartTime)))
                {
                    Acceliant.CoreLibrary.MessageBox.Show(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_APPOINTMENTSCHEDULEDPASTTIME", ref lstrResourceDesc));
                    return false;
                }
                if (txtDescription.Text.Trim() == "")
                {
                    Acceliant.CoreLibrary.MessageBox.Show(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ENTERMEETINGDESC", ref lstrResourceDesc));
                    return false;
                }
                if (txtDescription.Text.Length > 100)
                {
                    Acceliant.CoreLibrary.MessageBox.Show(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_THISENTRYCHARSIZEVALIDATION100", ref lstrResourceDesc));
                    return false;
                }
                RepeatUntilDate = ddlUntilMonth.SelectedValue + "/" + ddlUntilDay.SelectedValue + "/" + ddlUntilYear.SelectedValue;
                if (!(ValidateDate(RepeatUntilDate)))
                {
                    Acceliant.CoreLibrary.MessageBox.Show(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SELETREPEATUNTILDATE", ref lstrResourceDesc));
                    return false;
                }
                if (rblRepeatMeeting.SelectedValue == "repeat")
                {
                    if (Convert.ToDateTime(RepeatUntilDate) < DateTime.Now.Date)
                    {
                        Acceliant.CoreLibrary.MessageBox.Show(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_STARTENDDATEVALIDATION", ref lstrResourceDesc));
                        return false;
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
            }
        }

        protected void rblRepeatMeeting_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rblRepeatMeeting.Items[1].Selected == true)
            {
                setMeetingStatus(true);
            }
            if (rblRepeatMeeting.Items[0].Selected == true)
            {
                setMeetingStatus(false);
            }
        }
        private void setMeetingStatus(bool Status)
        {
            ddlRepeatFreq.Enabled = Status;
            ddlRepeatFreUnit.Enabled = Status;
            ddlUntilDay.Enabled = Status;
            ddlUntilMonth.Enabled = Status;
            ddlUntilYear.Enabled = Status;
        }

        protected void cmdSave_Click(object sender, EventArgs e)
        {
            string strPath = "Dayevents.aspx?PageSelected=Calendar&date=" + String.Format("{0:MM/dd/yyyy}", DateTime.Today);
            if (ValidateFormValues())
            {
                if (hinhMode.Value.Trim() == "N")
                    CreateAppointment();
                else
                    UpdateAppointment();
                Response.Redirect(strPath);
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            string strPath = "Dayevents.aspx?PageSelected=Calendar&CalMenuItem=Day&date=" + String.Format("{0:MM/dd/yyyy}", DateTime.Today);
            Response.Redirect(strPath); 
        }
    }
}