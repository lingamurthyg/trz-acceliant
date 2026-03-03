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
    public partial class Status : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        int intMeetingId = 0;
        public string strColor = string.Empty;
 
        protected void Page_Load(object sender, EventArgs e)
        {
            strColor = Session["COLOR"].ToString();
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            Acceliant.CoreLibrary.Login objLogin = new Acceliant.CoreLibrary.Login();
            bool blnStatus = false;
            blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
            if (!blnStatus)
            {
                Session["TranID"] = "CTP004";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                return;
            }
            if (Convert.ToString(Request["MeetingId"]) != null)
                ViewState["MeetingId"] = Convert.ToInt32(Request["MeetingId"]);
            else
                ViewState["MeetingId"] = "0";
            intMeetingId = Convert.ToInt32(ViewState["MeetingId"]);
            Localization();
            AvailableInvitees();
            //cmdClose.Attributes.Add("onclick", "javascript:return fnClose();");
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
        private void Localization()
        {
            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[10];
                strarrResourceId[0] = "RES_LBL_STATUS";
                strarrResourceId[1] = "RES_LBL_INVITEESTATUS";
                strarrResourceId[2] = "RES_BTN_CLOSEWINDOW";
                strarrResourceId[3] = "RES_LBL_RETURNSTOAPPOINTMENTDETAILSPAGE";
                strarrResourceId[4] = "RES_LBL_USER";
                strarrResourceId[5] = "RES_LBL_ACCEPTED";
                strarrResourceId[6] = "RES_LBL_DELETED";
                strarrResourceId[7] = "RES_LBL_REJECTED";
                strarrResourceId[8] = "RES_LBL_MEETINGORGANIZER";
                strarrResourceId[9] = "RES_LBL_NOTYETRESPONDED";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                this.Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblPageHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                //cmdClose.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                //cmdClose.ToolTip = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_STATUS"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_USER"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ACCEPTED"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DELETED"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_REJECTED"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_MEETINGORGANIZER"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_NOTYETRESPONDED"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                dbgStatusList.Columns[0].HeaderText = Convert.ToString(ViewState["RES_LBL_USER"]);
                dbgStatusList.Columns[1].HeaderText = Convert.ToString(ViewState["RES_LBL_STATUS"]);
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                dtblResources.Dispose();
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : availableInvitees
        Description : This Method is used to get invitees status
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void AvailableInvitees()
        {
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strSelectQuery = " SELECT INVITEELOGINID, CASE ACCEPTANCESTATUS WHEN 0 THEN '" + Convert.ToString(ViewState["RES_LBL_MEETINGORGANIZER"]) + "' " +
                        "WHEN 1 THEN '" + Convert.ToString(ViewState["RES_LBL_NOTYETRESPONDED"]) + "' WHEN 2 THEN '" + Convert.ToString(ViewState["RES_LBL_ACCEPTED"]) + "' WHEN 3 THEN '" + Convert.ToString(ViewState["RES_LBL_REJECTED"]) + "' WHEN 4 THEN '" + Convert.ToString(ViewState["RES_LBL_DELETED"]) + "' ELSE '' END as Status " +
                        "FROM MEETINGDETAILS WHERE MEETINGID = (SELECT MEETINGID FROM CALENDARSCHEDULE WHERE EVENTID = '" + intMeetingId + "') ORDER BY ACCEPTANCESTATUS";
                dbgStatusList.DataSource = objDBHelper.FillDataTable(strSelectQuery);
                dbgStatusList.DataBind();
            }
            catch (Exception ExAvailableInvitees)
            {
                AccLogHandler.LogException(strTrialName, ExAvailableInvitees);
            }
            finally
            {
            }
        }
    }
}