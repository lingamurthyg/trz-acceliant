/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Calendar
File Name : NewEvent.aspx.cs
Type : User Interface 
Description : This class is used to Update/Delete Meeting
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
    public partial class NewEvent : System.Web.UI.Page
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

        protected void Page_Load(object sender, EventArgs e)
        {
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            strTimeZone = Session["USERTIMEZONE"].ToString();
            dblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            if (Convert.ToString(Request["EVENTID"]) != null)
                ViewState["EVENTID"] = Convert.ToInt32(Request["EVENTID"]);
            if (Convert.ToString(ViewState["EVENTID"]) != string.Empty)
                intEventId = Convert.ToInt32(ViewState["EVENTID"]);
            if (Request.QueryString["date"] != null)
            {
                ViewState["date"] = Request.QueryString["date"].ToString();
            }
            SentDate = Convert.ToString(ViewState["date"]);
            if (Request.QueryString["PageFrom"] != null)
            {
                ViewState["PageFrom"] = Request.QueryString["PageFrom"].ToString();
            }
            PageFrom = Convert.ToString(ViewState["PageFrom"]);

            if (!IsPostBack)
            {
                Localization();
                GetDetails();
            }
            cmdAvailability.Attributes.Add("onclick", "javascript:return availDetails('Status.aspx?MeetingId=" + Convert.ToString(ViewState["EVENTID"]) + "')");
            cmdDelete.Attributes.Add("onclick", "return confirm ('" + Convert.ToString(ViewState["WantToDelete"]) + "')");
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
        public void Localization()
        {
            GlobalizationManager objGlobalization = null;
            string lstrResourceDesc = string.Empty;
            try
            {
                objGlobalization = new GlobalizationManager();
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NEWEVENTPAGETITLE", ref lstrResourceDesc);
                ViewState["PageHeading"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_APPOINTMENT", ref lstrResourceDesc);
                lblHeading.Text = Convert.ToString(ViewState["PageHeading"]);
                lblTableHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_APPOINTMENT", ref lstrResourceDesc);
                lblTitleLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_TITLE", ref lstrResourceDesc);
                lblInviteesLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_INVITEES", ref lstrResourceDesc);
                cmdAvailability.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_AVAILABILITY", ref lstrResourceDesc);
                cmdAvailability.ToolTip = cmdAvailability.Text;
                lblSenderLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SENDER", ref lstrResourceDesc);
                lblDateLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DATE", ref lstrResourceDesc);
                lblStartTimeLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_STARTTIME", ref lstrResourceDesc);
                lblStartTimeLabel.Text = lblStartTimeLabel.Text + "(" + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_HOURFORMAT", ref lstrResourceDesc) + ")";
                lblDurationLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DURATION", ref lstrResourceDesc);
                lblDurationLabel.Text = lblDurationLabel.Text + "(" + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_HOURS", ref lstrResourceDesc) + ":" + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MINUTES", ref lstrResourceDesc) + ")";
                lblDescLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NOTES", ref lstrResourceDesc);
                lblReminderLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_REMINDER", ref lstrResourceDesc);
                lblReminderLabel.Text = lblReminderLabel.Text + "(" + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_OPTIONAL", ref lstrResourceDesc) + ")";
                lblSendAReminder.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SENDAREMINDER", ref lstrResourceDesc);
                lblBeforeEvent.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_BEFORETHEEVENT", ref lstrResourceDesc);
                cmdReminder.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_BTN_SETREMINDER", ref lstrResourceDesc);
                cmdReminder.ToolTip = cmdReminder.Text;
                cmdUpdate.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_UPDATE", ref lstrResourceDesc);
                cmdUpdate.ToolTip = cmdUpdate.Text;
                cmdDelete.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_BTN_DELETE", ref lstrResourceDesc);
                cmdDelete.ToolTip = cmdDelete.Text;
                cmdDelete.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_BTN_DELETE", ref lstrResourceDesc);
                cmdDelete.ToolTip = cmdDelete.Text;
                cmdCancel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CANCEL", ref lstrResourceDesc);
                cmdCancel.ToolTip = cmdCancel.Text;
                ViewState["WantToDelete"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_REALLYWANTTODELETE", ref lstrResourceDesc);
                
                ViewState["RES_MSG_SELECTREMINDERVALUE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SELECTREMINDERVALUE", ref lstrResourceDesc);
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (objGlobalization != null)
                    objGlobalization = null;
            }
        }

        private void GetDetails()
        {
            int duration = 0;
            DBHelper objDBHelper = null;
            IDbConnection dconCalendar = null;
            IDataReader drdrDetails = null;
            string lstrSqlQuery = string.Empty;
            string ftzdiff = Convert.ToString(Session["TimeDiffGMT"]);
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dconCalendar = objDBHelper.GetConnObject();
                lstrSqlQuery = "SELECT EVENTNAME,SENDERLOGINID,LOGINID,";
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrSqlQuery = lstrSqlQuery + "TO_CHAR(STARTEVENTDATE+(" + ftzdiff + "/24),'mm/dd/yyyy'),to_char(Starteventdate+(" + ftzdiff + "/24),'hh24:mi') as STARTTIME";
                }
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrSqlQuery = lstrSqlQuery + "CONVERT(varchar,DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE),101),CONVERT(varchar(5),DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE),108) as STARTTIME";
                }
                lstrSqlQuery = lstrSqlQuery + ",DURATION,EVENTDESCRIPTION, REMINDTIME FROM CALENDARSCHEDULE WHERE ISDELETED='0' AND EVENTID='" + intEventId.ToString() + "'";
                drdrDetails = objDBHelper.ExecuteDataReader(lstrSqlQuery, dconCalendar);
                while (drdrDetails.Read())
                {
                    lblHeading.Text = Convert.ToString(ViewState["PageHeading"]) + " : " + Convert.ToString(drdrDetails[0]);
                    lblTitle.Text = Convert.ToString(drdrDetails[0]);
                    string[] Invitees = Convert.ToString(drdrDetails[1]).Split(';');
                    lblInvitees.Text = Convert.ToString(Invitees[1]);
                    lblSender.Text = Convert.ToString(Invitees[0]);
                    if (Convert.ToString(Invitees[0]).Trim() != strLoginID)
                        cmdUpdate.Visible = false;

                    lblDate.Text = Convert.ToString(drdrDetails[3]);
                    lblStartTime.Text = Convert.ToString(drdrDetails[4]);
                    duration = Convert.ToInt32(drdrDetails[5]);
                    lblDuration.Text = String.Format("{0:00}", duration / 60) + ":" + String.Format("{0:00}", duration % 60);
                    lblDesc.Text = Convert.ToString(drdrDetails[6]);
                    cboReminder.SelectedValue = Convert.ToString(drdrDetails[7]);
                    if (Convert.ToString(Invitees[0]).Trim() == strLoginID)
                        pnlReminder.Visible = false;
                }
            }
            catch (Exception ExGetDetails)
            {
                AccLogHandler.LogException(strTrialName, ExGetDetails);
            }
            finally
            {
                if (dconCalendar!=null)
                    dconCalendar.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }
        private void NavigateAway()
        {
            if (Convert.ToString(ViewState["PageFrom"]) == "d")
            {
                Response.Redirect("DayEvents.aspx?PageSelected=Calendar&date=" + Convert.ToString(ViewState["date"]));
            }
            else if (Convert.ToString(ViewState["PageFrom"]) == "m")
            {
                Response.Redirect("CalendarMonth.aspx?PageSelected=Calendar&format=m&TRANID=GW111&date=" + Convert.ToString(ViewState["date"]) + "&controlfrom=month");
            }
            else
            {
                Response.Redirect("WeeklyEvents.aspx?PageSelected=Calendar&CURRENTDATE=" + Convert.ToString(ViewState["date"]));
            }
        }
        private void DeleteMeetingStatus(string pstrEventId)
        {
            CoreLibrary.Calendar objCalendar = null;
            try
            {
                objCalendar = new CoreLibrary.Calendar();
                objCalendar.DeleteMeetingStatus(strTrialName, strLoginID, pstrEventId);
            }
            catch (Exception ExDeleteMeetingStatus)
            {
                AccLogHandler.LogException(strTrialName, ExDeleteMeetingStatus);
            }
            finally
            {
                if (objCalendar!=null)
                    objCalendar = null;
                NavigateAway();
            }
        }

        private bool GetTimeDifftoSetReminder()
        {
            DateTime StartEventDate;
            DateTime CurrentDate;
            string CurrentDateTime = string.Empty;
            bool ReturnValue = false;
            string lstrQuery = string.Empty;
            string ftzdiff = Convert.ToString(Session["TimeDiffGMT"]);
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = "select to_char(starteventdate+(" + ftzdiff + "/24),'mm/dd/yyyy hh24:mi') from calendarschedule WHERE EVENTID = '" + intEventId.ToString() + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = "select CONVERT(varchar, DATEADD(mi,(" + ftzdiff + "*60),starteventdate),101) + ' ' + CONVERT(varchar(5), DATEADD(mi,(" + ftzdiff + "*60),starteventdate),108) FROM calendarschedule WHERE EVENTID = '" + intEventId.ToString() + "'";
                StartEventDate = Convert.ToDateTime(objDBHelper.ExecuteScalar(lstrQuery));
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = "SELECT TO_CHAR(sysdate,'mm/dd/yyyy HH24:mi') AS EventStartDate FROM dual";
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = "SELECT Convert(varchar,GETDATE(),101) + ' ' + CONVERT(varchar(5),GETDATE(),108) AS EventStartDate";
                CurrentDate = Convert.ToDateTime(objDBHelper.ExecuteScalar(lstrQuery));
                //CurrentDate = System.DateTime.UtcNow.AddHours(Convert.ToDouble(ftzdiff)).AddMinutes(Convert.ToInt32(cboReminder.SelectedValue));
                CurrentDate = CurrentDate.AddHours(Convert.ToDouble(ftzdiff)).AddMinutes(Convert.ToInt32(cboReminder.SelectedValue));
                if (CurrentDate > StartEventDate)
                {
                    Acceliant.CoreLibrary.MessageBox.Show(Convert.ToString(ViewState["RES_MSG_SELECTREMINDERVALUE"]));
                    
                    ReturnValue = false;
                }
                else
                    ReturnValue = true;
            }
            catch (Exception ExGetTimeDifftoSetReminder)
            {
                AccLogHandler.LogException(strTrialName, ExGetTimeDifftoSetReminder);
                ReturnValue = false;
            }
            finally
            {
            }
            return ReturnValue;
        }
        private void SetReminder()
        {
            int intExeucteResult = 0;
            
            string lstrQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                lstrQuery = "UPDATE CALENDARSCHEDULE SET REMINDTIME = '" + cboReminder.SelectedValue + "' WHERE EVENTID = '" + intEventId.ToString() + "'";
                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
            }
            catch (Exception ExSetReminder)
            {
                AccLogHandler.LogException(strTrialName, ExSetReminder);
            }
            finally
            {
            }
            NavigateAway();
        }

        protected void cmdReminder_Click(object sender, EventArgs e)
        {
            if (cboReminder.SelectedValue != "0")
            {
                if (GetTimeDifftoSetReminder())
                    SetReminder();
            }
            else
            {
                SetReminder();
            }
        }

        protected void cmdUpdate_Click(object sender, EventArgs e)
        {
            Response.Redirect("newmeeting.aspx?PageSelected=Calendar&Mode=U&EVENTID=" + Convert.ToString(ViewState["EVENTID"]));
        }

        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            DeleteMeetingStatus(Convert.ToString(ViewState["EVENTID"]));
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateAway();
        }
    }
}