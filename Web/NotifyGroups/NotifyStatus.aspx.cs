/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : NotifyGroups
File Name : NotifyStatus.aspx.cs
Type : User Interface 
Description : This class is used to get and set notify status for Section/Visit/Subject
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
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.NotifyGroups
{
    public partial class NotifyStatus : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        string strAllLocalized = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();

                if (!IsPostBack)
                {
                    Localization();
                    AssingGridView();
                }
            }
            catch (Exception ExNotifyStatusPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExNotifyStatusPageLoad);
            }
        }
        #region "User Defined Functions"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign status to Section/Visit/Subject Gridviews
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void AssingGridView()
        {
            try
            {
                dbgSection.DataSource = GetNotifyStatus("SECTION");
                dbgSection.DataBind();
                GridViewRow gvSectionHeader = dbgSection.HeaderRow;
                Label lblSectionHeader = (Label)gvSectionHeader.Cells[1].FindControl("lblHeader");
                lblSectionHeader.Text = ViewState["RES_LBL_SECTIONSTATUS"].ToString();
                dbgVisit.DataSource = GetNotifyStatus("VISIT");
                dbgVisit.DataBind();
                GridViewRow gvVisitHeader = dbgVisit.HeaderRow;
                Label lblVisitHeader = (Label)gvVisitHeader.Cells[1].FindControl("lblHeader");
                lblVisitHeader.Text = ViewState["RES_LBL_VISITSTATUS"].ToString();
                dbgSubject.DataSource = GetNotifyStatus("SUBJECT");
                dbgSubject.DataBind();
                GridViewRow gvSubjectHeader = dbgSubject.HeaderRow;
                Label lblSubjectHeader = (Label)gvSubjectHeader.Cells[1].FindControl("lblHeader");
                lblSubjectHeader.Text = ViewState["RES_LBL_SUBJETSTATUS"].ToString();
            }
            catch (Exception ExAssingGridView)
            {
                AccLogHandler.LogException(strTrialName, ExAssingGridView);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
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
            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[15];
                strarrResourceId[0] = "RES_LBL_NOTIFYSTATUSPAGETITLE";
                strarrResourceId[1] = "RES_LBL_NOTIFICATIONSTATUSSECTIONVISITSUBJECT";
                strarrResourceId[2] = "RES_BTN_SAVESTATUS";
                strarrResourceId[3] = "RES_LBL_CANCEL";
                strarrResourceId[4] = "RES_LBL_SECTIONSTATUS";
                strarrResourceId[5] = "RES_LBL_VISITSTATUS";
                strarrResourceId[6] = "RES_LBL_SUBJETSTATUS";
                strarrResourceId[7] = "RES_LBL_SUBMITTED";
                strarrResourceId[8] = "RES_LBL_LOCKED";
                strarrResourceId[9] = "RES_LBL_MONITORED";
                strarrResourceId[10] = "RES_LBL_DELETED";
                strarrResourceId[11] = "RES_LBL_COMPLETED";
                strarrResourceId[12] = "RES_NOTISTATUS_MSG_SUCCESS_STATUS";
                strarrResourceId[13] = "RES_NOTISTATUS_MSG_FAIL_STATUS";
                strarrResourceId[14] = "RES_LBL_FROZE";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                this.Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblNotificationStatus.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdSetNotifyStatus.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SECTIONSTATUS"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_VISITSTATUS"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SUBJETSTATUS"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SUBMITTED"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_LOCKED"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_MONITORED"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DELETED"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_COMPLETED"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["MSGSUCCESS"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["MSGFAIL"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_FROZE"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                dbgSection.Columns[1].HeaderText = ViewState["RES_LBL_SECTIONSTATUS"].ToString();
                dbgVisit.Columns[1].HeaderText = ViewState["RES_LBL_VISITSTATUS"].ToString();
                dbgSubject.Columns[1].HeaderText = ViewState["RES_LBL_SUBJETSTATUS"].ToString();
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
        Function Name : GetNotifyStatusInfo
        Description : This Method is used to get the Notification status of Section, Visit and Subject
        Author : GOWRISHANKAR S
        Arguments : strNotifyType
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private DataTable GetNotifyStatus(string strNotifyType)
        {
            string strSelectQuery = string.Empty;
            DataTable dtblList = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strSelectQuery = "SELECT STATUS_ID, NOTIFYTYPE, NOTIFYSTATUSTEXT, NOTIFYSTATUS, NOTIFYENABLED FROM NOTIFIYSTATUS WHERE NOTIFYTYPE = '"+strNotifyType+"'";
                dtblList = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExGetNotifyStatusInfo)
            {
                AccLogHandler.LogException(strTrialName, ExGetNotifyStatusInfo);
            }
            finally
            {
            }
            return dtblList;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to prepare update query for status update of Section/Visit/Subject
        Author : GOWRISHANKAR S
        Arguments : blnNotifyEnabled, intStatusId
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string UpdateStatus(bool blnNotifyEnabled, int intStatusId)
        {
            string strUpdateQuery = string.Empty;
            try
            {
                strUpdateQuery = "UPDATE NOTIFIYSTATUS SET NOTIFYENABLED = '";
                if (blnNotifyEnabled)
                    strUpdateQuery = strUpdateQuery + "Y";
                else
                    strUpdateQuery = strUpdateQuery + "N";
                strUpdateQuery = strUpdateQuery + "' WHERE STATUS_ID = '" + intStatusId.ToString() + "'";
                return strUpdateQuery;
            }
            catch (Exception ExUpdateStatus)
            {
                AccLogHandler.LogException(strTrialName, ExUpdateStatus);
                throw ExUpdateStatus;
              }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to update hte status of Section/Visit/Subject
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool SetNotifyStatus()
        {
            
            int intExecutedResult = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                foreach (GridViewRow dbgRow in dbgSection.Rows)
                {
                    intExecutedResult = objDBHelper.ExecuteNonQuery(UpdateStatus(((CheckBox)dbgRow.FindControl("chkSelect")).Checked, Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhSeqId")).Value)));
                }
                foreach (GridViewRow dbgRow in dbgVisit.Rows)
                {
                    intExecutedResult = objDBHelper.ExecuteNonQuery(UpdateStatus(((CheckBox)dbgRow.FindControl("chkSelect")).Checked, Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhSeqId")).Value)));
                }
                foreach (GridViewRow dbgRow in dbgSubject.Rows)
                {
                    intExecutedResult = objDBHelper.ExecuteNonQuery(UpdateStatus(((CheckBox)dbgRow.FindControl("chkSelect")).Checked, Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhSeqId")).Value)));
                }
                return true;
            }
            catch (Exception ExUpdateStatus)
            {
                AccLogHandler.LogException(strTrialName, ExUpdateStatus);
                return false;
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
            Server.Transfer("NotifyGroupList.aspx?PageSelected=NotifyGroupList");
        }
        #endregion "User Defined Functions"

        protected void dbgStatus_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strNotifyStatus = string.Empty;
            char chrNotifyEnabled = 'N';
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhSeqId = (HiddenField)e.Row.Cells[0].FindControl("hinhSeqId");
                    Label lblNotifyStatus = (Label)e.Row.Cells[1].FindControl("lblNotifyStatus");
                    chrNotifyEnabled = Convert.ToChar(DataBinder.Eval(e.Row.DataItem, "NOTIFYENABLED"));
                    if (chrNotifyEnabled=='Y')
                        chkSelect.Checked = true;
                    else
                        chkSelect.Checked = false;
                    hinhSeqId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS_ID"));
                    strNotifyStatus = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOTIFYSTATUSTEXT"));
                    if (strNotifyStatus == "COMPLETED")
                        lblNotifyStatus.Text = ViewState["RES_LBL_COMPLETED"].ToString();
                    else if (strNotifyStatus == "LOCKED")
                        lblNotifyStatus.Text = ViewState["RES_LBL_LOCKED"].ToString();
                    else if (strNotifyStatus == "DELETED")
                        lblNotifyStatus.Text = ViewState["RES_LBL_DELETED"].ToString();
                    else if (strNotifyStatus == "MONITORED")
                        lblNotifyStatus.Text = ViewState["RES_LBL_MONITORED"].ToString();
                    else if((strNotifyStatus == "SUBMITTED"))
                        lblNotifyStatus.Text = ViewState["RES_LBL_SUBMITTED"].ToString();
                    else if ((strNotifyStatus == "FROZEN"))
                        lblNotifyStatus.Text = ViewState["RES_LBL_FROZE"].ToString();
                    else
                        lblNotifyStatus.Text = strNotifyStatus;

                }
            }
            catch (Exception ExdbgSectionRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgSectionRowDataBound);
            }
            finally
            {
            }
        }

        protected void cmdSetNotifyStatus_Click(object sender, EventArgs e)
        {
            try
            {
                if (SetNotifyStatus())
                {
                    lblMsgStatus.Text = ViewState["MSGSUCCESS"].ToString();
                    AssingGridView();
                }
                else
                    lblMsgStatus.Text = ViewState["MSGFAIL"].ToString();
            }
            catch (Exception ExcmdSetNotifyStatus)
            {
                AccLogHandler.LogException(strTrialName, ExcmdSetNotifyStatus);
            }
            finally
            {
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateAway();
        }
    }
}