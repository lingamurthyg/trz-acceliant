/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TrialManagement
File Name : UserTrialList.aspx.cs
Type : Trial Interface 
Description : This page is used to list the Client Trials
Author : Prakash Natarajan   
Copyright : Trianz
Current Version : 0.00
Created on : 10-April-2016
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author            ChangeDescription
0.01     10-April-2016    Prakash Natarajan   CodeReview comments Fixed
--------------------------------------------------------------------------------------------------------------------------------
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using System.Text;
using Acceliant.CoreLibrary;

namespace Acceliant.TrialManagement
{
    public partial class UserTrialList : AcceliantMaster.AccSortingPage
    {
        int intRecPerPage = 0;
        int intStartNum = 0;
        int intEndNum = 0;
        int intTotalRecords = 0;
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        public string strClientID = string.Empty;

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            try
            {
                if (!IsPostBack)
                {
                    GetPermissions();
                    if (Session["CurrentPage"] == null)
                        Session["CurrentPage"] = 1;
                    ViewState["AdditionalWhereCondition"] = string.Empty;                   
                    Localization();
                    ViewState["SortExpression"] = "TRIALSTATUS,TRIALNAME ASC";
                    GetGridDataList(1);
                    dbgGridDataList.Attributes["SortExpression"] = "TRIALSTATUS,TRIALNAME ASC,";
                    if (Convert.ToString(ViewState["SiteAllocationPermission"]) != "1" && Convert.ToString(ViewState["UserAllocationPermission"]) != "1")
                        dbgGridDataList.Columns[5].Visible = false;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : Localization
       Description : This Method is used to assign localized text for controls and alerts
       Author : PRAKASH NATARAJAN
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Localization()
        {

            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] lstrarrResourceId = new string[21];
                lstrarrResourceId[0] = "RES_LBL_FILTER";
                lstrarrResourceId[1] = "RES_LBL_RESET";
                lstrarrResourceId[2] = "RES_LBL_NAME";
                lstrarrResourceId[3] = "RES_LBL_TYPE";
                lstrarrResourceId[4] = "RES_LBL_STATUS";
                lstrarrResourceId[5] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                lstrarrResourceId[6] = "RES_LBL_ARTICLESFOUND";
                lstrarrResourceId[7] = "RES_MSG_NORECORDSTOPUBLISH";
                lstrarrResourceId[8] = "RES_LBL_SITES";
                lstrarrResourceId[9] = "RES_LBL_SAVE";
                lstrarrResourceId[10] = "RES_MSG_NOCHANGESMADEDOT";
                lstrarrResourceId[11] = "RES_MSG_ERRUPDATINGPATIENT";
                lstrarrResourceId[12] = "RES_MSG_STATUSUPDATEDSUCCESS";
                lstrarrResourceId[13] = "RES_MSG_CANNOTDELSITECONTAININGDOCS";
                lstrarrResourceId[14] = "RES_MSG_CANNOTDELSITEASSIGNEDUSERS";
                lstrarrResourceId[15] = "RES_MSG_CANNOTDELSITEASSOCIATEDWITHTRIALS";
                lstrarrResourceId[16] = "RES_LBL_USERS";
                lstrarrResourceId[17] = "RES_LBL_SELECTSITES";
                lstrarrResourceId[18] = "RES_LBL_SELECTUSERS";
                lstrarrResourceId[19] = "RES_MSG_ALLOCATEDSUCCESS";
                lstrarrResourceId[20] = "RES_MSG_PLANNEDNOSITESERR";
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId))
                {
                    cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_NAME"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_TYPE"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_STATUS"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    dbgGridDataList.EmptyDataText = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_SITES"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_SAVE"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_NOCHANGESMADEDOT"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_ERRUPDATINGPATIENT"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_STATUSUPDATEDSUCCESS"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                    ViewState["CannotDelWithDocs"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    ViewState["CannotDelWithUsers"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                    ViewState["CannotDelWithTrials"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_USERS"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_SELECTSITES"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_SELECTUSERS"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_ALLOCATEDSUCCESS"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_PLANNEDNOSITESERR"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                }
                string[] lstrarrWildCardmsgResourceId = { "RES_LBL_WILDCARDSEARCHEX", "RES_LBL_ANASTERIK", "RES_LBL_TRIALNAME" };
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrWildCardmsgResourceId))
                {
                    for (int intLoop = 0; intLoop < dtblResources.Rows.Count; intLoop++)
                    {
                        lblUserNameSearchResult.Text = lblUserNameSearchResult.Text + " " + dtblResources.Rows[intLoop]["RESOURCEVALUE"].ToString();
                    }
                    lblUserNameSearchResult.Text.Trim();
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
        }

        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : GetPermissions
      Description : This Method is used to get permission for the Sites
      Author : PRAKASH NATARAJAN
      Arguments : N/A
      Returns : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        private void GetPermissions()
        {
            string lstrModifyTrialPermission = string.Empty;
            string lstrSiteAllocationPermission = string.Empty;
            string lstrUserAllocationPermission = string.Empty;
            string lstrViewBackupSchedulePermission = string.Empty;
            try
            {
                int lintRoleId = 0;
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    lintRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, strClientID, "3705,3706,3707,3708"))
                {
                    if (ldtblRole.Rows.Count > 0)
                    {
                        lstrModifyTrialPermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        lstrSiteAllocationPermission = ldtblRole.Rows[1]["PERMISSION"].ToString();
                        lstrUserAllocationPermission = ldtblRole.Rows[2]["PERMISSION"].ToString();
                        lstrViewBackupSchedulePermission = ldtblRole.Rows[3]["PERMISSION"].ToString();

                        ViewState["ModifyTrialPermission"] = lstrModifyTrialPermission;
                        ViewState["SiteAllocationPermission"] = lstrSiteAllocationPermission;
                        ViewState["UserAllocationPermission"] = lstrUserAllocationPermission;
                        ViewState["ViewBackupSchedulePermission"] = lstrViewBackupSchedulePermission;
                    }
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strClientID, ExGetPermissions);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGridDataList
        Description : To List selected type trials
        Author : PRAKASH NATARAJAN
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected override void GetGridDataList(int pIntCurrentPage)
        {
            DataTable ldtblTrials = null;
            try
            {
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;

                CoreLibrary.TrialManagement objDBTrials = new CoreLibrary.TrialManagement();
                ldtblTrials = objDBTrials.GetAllTrialList(ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), strClientID, intStartNum, intEndNum, ref intTotalRecords);
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                lblTrialListHeading.Text = "Trial List" + " (" + intTotalRecords + ")";
                ldtblTrials.Columns.Add(new DataColumn("SITEID", typeof(string)));
                ldtblTrials.Columns.Add(new DataColumn("SITENAME", typeof(string)));
                ldtblTrials.Columns.Add(new DataColumn("LOGINID", typeof(string)));
                ldtblTrials.Columns.Add(new DataColumn("SCHBACKUP", typeof(string)));
                objDBTrials.GetTrialSitesAndUsersList(ref ldtblTrials);
                dbgGridDataList.DataSource = ldtblTrials;
                dbgGridDataList.DataBind();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }
        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the list
        Author : PRAKASH NATARAJAN
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgGridDataList, e));
        }

        #endregion "Sorting Methods"

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            try
            {
                FilterGrid(new string[,] { { "txtTrialName", "TRIALNAME" }, { "txtTrialType", "TRIALTYPE" }, { "txtTrialStatus", "TRIALSTATUS" } });
                if (Convert.ToString(ViewState["FilterErrorMessage"]) != string.Empty)
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["FilterErrorMessage"]) + "');</script>", false);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset(new string[] { "txtTrialName", "txtTrialType", "txtTrialStatus" });
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : Initialize
       Description : This method is used to Initialize all the entry level variables and controls
       Author : PRAKASH NATARAJAN
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Initialize()
        {
            try
            {
                strClientID = Convert.ToString(Session["ClientID"]);
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                DelMethodWithParam delParam = new DelMethodWithParam(GetGridDataList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }

        protected void dbgTrialList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkTrialNameHeader = (LinkButton)e.Row.Cells[0].FindControl("lnkTrialNameHeader");
                    LinkButton lnkTrialTypeHeader = (LinkButton)e.Row.Cells[1].FindControl("lnkTrialTypeHeader");
                    LinkButton lnkTrialStatusHeader = (LinkButton)e.Row.Cells[2].FindControl("lnkTrialStatusHeader");
                    Label lblSitesHeader = (Label)e.Row.Cells[3].FindControl("lblSitesHeader");
                    Label lblUserNameHeader = (Label)e.Row.Cells[4].FindControl("lblUserNameHeader");
                    Label lblHeaderSave = (Label)e.Row.Cells[5].FindControl("lblHeaderSave");

                    lnkTrialNameHeader.Text = Convert.ToString(ViewState["RES_LBL_NAME"]);
                    lnkTrialTypeHeader.Text = Convert.ToString(ViewState["RES_LBL_TYPE"]);
                    lnkTrialStatusHeader.Text = Convert.ToString(ViewState["RES_LBL_STATUS"]);
                    lblSitesHeader.Text = Convert.ToString(ViewState["RES_LBL_SITES"]);
                    lblHeaderSave.Text = ViewState["RES_LBL_SAVE"].ToString();

                    TextBox txtTrialName = (TextBox)e.Row.Cells[0].FindControl("txtTrialName");
                    TextBox txtTrialType = (TextBox)e.Row.Cells[1].FindControl("txtTrialType");
                    TextBox txtTrialStatus = (TextBox)e.Row.Cells[2].FindControl("txtTrialStatus");

                    txtTrialName.Text = Convert.ToString(ViewState["txtTrialName"]);
                    txtTrialType.Text = Convert.ToString(ViewState["txtTrialType"]);
                    txtTrialStatus.Text = Convert.ToString(ViewState["txtTrialStatus"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                    lblUserNameHeader.Text = ViewState["RES_LBL_USERS"].ToString();

                }

                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    LinkButton lnkTrialName = (LinkButton)e.Row.Cells[0].FindControl("lnkTrialName");
                    Label lblTrialName = (Label)e.Row.Cells[0].FindControl("lblTrialName");
                    HiddenField hinhTrialID = (HiddenField)e.Row.Cells[0].FindControl("hinhTrialID");
                    Label lblTrialType = (Label)e.Row.Cells[1].FindControl("lblTrialType");
                    Label lblTrialStatus = (Label)e.Row.Cells[2].FindControl("lblTrialStatus");
                    LinkButton lnkSites = (LinkButton)e.Row.Cells[3].FindControl("lnkSites");
                    Label lblSites = (Label)e.Row.Cells[3].FindControl("lblSites");
                    HiddenField hinhSiteIds = (HiddenField)e.Row.Cells[3].FindControl("hinhSiteIds");
                    HiddenField hinhExistingSiteIds = (HiddenField)e.Row.Cells[3].FindControl("hinhExistingSiteIds");
                    HiddenField hinhPlannedNoSites = (HiddenField)e.Row.Cells[3].FindControl("hinhPlannedNoSites");
                    LinkButton lnkUsers = (LinkButton)e.Row.Cells[4].FindControl("lnkUsers");
                    Label lblUsers = (Label)e.Row.Cells[4].FindControl("lblUsers");
                    HiddenField hinhUserIds = (HiddenField)e.Row.Cells[4].FindControl("hinhUserIds");
                    HiddenField hinhExistingUserIds = (HiddenField)e.Row.Cells[4].FindControl("hinhExistingUserIds");
                    ImageButton imgBtnSave = (ImageButton)e.Row.Cells[5].FindControl("imgBtnSave");
                    ImageButton imgBtnEdit = (ImageButton)e.Row.Cells[5].FindControl("imgBtnEdit");
                    ImageButton imgBtnCancel = (ImageButton)e.Row.Cells[5].FindControl("imgBtnCancel");
                    ImageButton imgBtnScheduled = (ImageButton)e.Row.Cells[6].FindControl("imgBtnScheduled");
                    ImageButton imgBtnScheduler = (ImageButton)e.Row.Cells[6].FindControl("imgBtnScheduler");
                    HiddenField hinhBackupCnt = (HiddenField)e.Row.Cells[6].FindControl("hinhBackupCnt");


                    imgBtnSave.Style.Add("display", "none");
                    lnkSites.Style.Add("display", "none");
                    lnkUsers.Style.Add("display", "none");

                    lnkTrialName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TRIALNAME"));
                    lblTrialName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TRIALNAME"));
                    lblTrialType.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TRIALTYPE")).TrimStart(',').TrimEnd(',');
                    lblTrialStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TRIALSTATUS"));
                    lnkSites.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITENAME"));
                    lblSites.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITENAME"));
                    hinhSiteIds.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    hinhExistingSiteIds.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    hinhPlannedNoSites.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PLANNEDNOSITES"));
                    lnkUsers.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    lblUsers.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    hinhUserIds.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    hinhExistingUserIds.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    hinhBackupCnt.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SCHBACKUP"));
                    hinhTrialID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TRIALID"));

                    lnkTrialName.PostBackUrl = "CreateUpdateTrial.aspx?FromPage=TrialList&PageSelected=CreateTrial&TrialName=" + lnkTrialName.Text + "&Module=TrialList";

                    if (lnkSites.Text == "")
                        lnkSites.Text = Convert.ToString(ViewState["RES_LBL_SELECTSITES"]);
                    if (lblSites.Text == "")
                        lblSites.Text = Convert.ToString(ViewState["RES_LBL_SELECTSITES"]);
                    if (lnkUsers.Text == "")
                        lnkUsers.Text = Convert.ToString(ViewState["RES_LBL_SELECTUSERS"]);
                    if (lblUsers.Text == "")
                        lblUsers.Text = Convert.ToString(ViewState["RES_LBL_SELECTUSERS"]);

                    if (Convert.ToString(ViewState["ModifyTrialPermission"]) != "1")
                        lnkTrialName.Style.Add("display", "none");
                    else
                        lblTrialName.Style.Add("display", "none");

                    if (hinhBackupCnt.Value == "0")
                        imgBtnScheduled.Style.Add("display", "none");
                    else
                        imgBtnScheduler.Style.Add("display", "none");

                    if (Convert.ToString(ViewState["ViewBackupSchedulePermission"]) != "1")
                    {
                        imgBtnScheduled.Style.Add("display", "none");
                        imgBtnScheduler.Style.Add("display", "none");
                    }

                    string lstrSite = Convert.ToString(ViewState["SiteAllocationPermission"]);
                    string lstrUser = Convert.ToString(ViewState["SiteAllocationPermission"]);

                    imgBtnEdit.Attributes.Add("onclick", "javascript:return btnEditShow('" + lblSites.ClientID + "','" + lnkSites.ClientID + "','" + lblUsers.ClientID + "','" + lnkUsers.ClientID + "','" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "','" + imgBtnEdit.ClientID + "','" + lstrSite + "','" + lstrUser + "');");
                    imgBtnCancel.Attributes.Add("onclick", "javascript:return btnCancelSaveShow('" + lblSites.ClientID + "','" + lnkSites.ClientID + "','" + lblUsers.ClientID + "','" + lnkUsers.ClientID + "','" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "','" + imgBtnEdit.ClientID + "');");

                    lnkSites.Attributes.Add("onclick", "javascript:return openSiteWindow('" + lnkSites.ClientID + "','" + hinhSiteIds.ClientID + "','" + hinhTrialID.ClientID + "');");
                    lnkUsers.Attributes.Add("onclick", "javascript:return AssignUsers('" + lnkUsers.ClientID + "','" + hinhUserIds.ClientID + "','" + imgBtnSave.ClientID + "');");

                    for (int i = 0; i < dbgGridDataList.Columns.Count; i++)
                    {
                        e.Row.Cells[3].ToolTip = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITENAME"));
                        e.Row.Cells[4].ToolTip = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    }
                    if (lblTrialStatus.Text != "ACTIVE")
                    {                       
                        imgBtnEdit.Visible=false;
                        imgBtnScheduled.Visible = false;
                        imgBtnScheduler.Visible = false;                       
                        e.Row.Cells[2].ForeColor = System.Drawing.Color.Red;
                    }

                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }

        protected void dbgTrialList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Sort")
            {
                bool result = true;
                string lstrSiteList = string.Empty;
                string lstrUserList = string.Empty;
                string lstrError = string.Empty;
                bool lblnChkDeallocationSites = true;
                bool lblnChkDeallocationUsers = true;
                string lstrCannotDelWithTrials = Convert.ToString(ViewState["CannotDelWithTrials"]);
                string lstrCannotDelWithDocs = Convert.ToString(ViewState["CannotDelWithDocs"]);
                string lstrCannotDelWithUsers = Convert.ToString(ViewState["CannotDelWithUsers"]);
                string[] lstrarrErrorMsg = { lstrCannotDelWithTrials, lstrCannotDelWithDocs, lstrCannotDelWithUsers };

                string lstrDeallocatedSites = string.Empty;
                string lstrAllocatedSites = string.Empty;
                string lstrDeallocatedUsers = string.Empty;
                string lstrAllocatedUsers = string.Empty;


                GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                LinkButton lnkTrialName = (LinkButton)row.Cells[0].FindControl("lnkTrialName");
                strTrialName = Convert.ToString(lnkTrialName.Text.Trim());
                if (e.CommandName == "LOGINTRIAL")
                {
                    Session["TrialName"] = strTrialName;
                    Server.Transfer("~/Portal/Home.aspx");
                }
                if (e.CommandName == "BACKUP")
                {
                    ImageButton imgBtnScheduler = (ImageButton)row.Cells[6].FindControl("imgBtnScheduler");
                    Session["showTrialName"] = strTrialName;
                    Session["strTrialID"] = Convert.ToInt32(e.CommandArgument);
                    Server.Transfer("BackupTrial.aspx?Module=BackupTrial&PageSelected=BackupTrial");
                }
                try
                {
                    CoreLibrary.TrialManagement objTrialList = new CoreLibrary.TrialManagement();
                    if (e.CommandName.Equals("ALLOCATE"))
                    {
                        HiddenField hinhSiteIds = (HiddenField)row.Cells[3].FindControl("hinhSiteIds");
                        HiddenField hinhExistingSiteIds = (HiddenField)row.Cells[3].FindControl("hinhExistingSiteIds");
                        int iPlannedNoSites = 0;
                        if (!string.IsNullOrEmpty(((HiddenField)row.Cells[3].FindControl("hinhPlannedNoSites")).Value))
                        {
                            iPlannedNoSites = Convert.ToInt16(((HiddenField)row.Cells[3].FindControl("hinhPlannedNoSites")).Value);
                        }
                        HiddenField hinhUserIds = (HiddenField)row.Cells[4].FindControl("hinhUserIds");
                        HiddenField hinhExistingUserIds = (HiddenField)row.Cells[4].FindControl("hinhExistingUserIds");

                        lstrSiteList = hinhSiteIds.Value;
                        lstrUserList = hinhUserIds.Value;
                        strTrialName = lnkTrialName.Text.ToString().Trim();

                        if (hinhExistingSiteIds.Value == hinhSiteIds.Value && hinhUserIds.Value == hinhExistingUserIds.Value)
                            ScriptManager.RegisterStartupScript(this,typeof(Page),"Alert","<script>alert('" + Convert.ToString(ViewState["RES_MSG_NOCHANGESMADEDOT"]) + "');</script>",false);                           
                        else
                        {
                            #region Sites Allocation And Deallocation
                            if (hinhExistingSiteIds.Value != hinhSiteIds.Value)
                            {
                                if (hinhExistingSiteIds.Value != string.Empty)
                                {
                                    if (iPlannedNoSites > 0 && iPlannedNoSites < hinhSiteIds.Value.Split(',').Length)
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_PLANNEDNOSITESERR"]) + "');</script>", false);
                                        result = false;
                                    }
                                    if (result)
                                    {
                                        lstrDeallocatedSites = Common.GetComparedValue(hinhExistingSiteIds.Value, hinhSiteIds.Value, "DeAllocation");
                                        if (lstrDeallocatedSites != string.Empty)
                                        {
                                            lblnChkDeallocationSites = objTrialList.CheckAndDeallocateSites(strTrialName, lstrDeallocatedSites.ToString(), Convert.ToInt32(e.CommandArgument), lstrarrErrorMsg, ref lstrError);
                                            if (!lblnChkDeallocationSites)
                                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + lstrError + "');</script>", false);
                                            result = lblnChkDeallocationSites;
                                        }
                                    }
                                }
                                if (result && lblnChkDeallocationSites)
                                {
                                    lstrAllocatedSites = Common.GetComparedValue(hinhExistingSiteIds.Value, hinhSiteIds.Value, "Allocation");
                                    if (lstrAllocatedSites != string.Empty)
                                        result = objTrialList.AllocateSitesForTrial(strTrialName, Convert.ToInt32(e.CommandArgument), lstrAllocatedSites, strLoginID, ref lstrError);
                                    if (!result)
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_ERRALLOCATINGSITES"]) + ' ' + lstrError + "' );</script>", false);                                         
                                }
                            }
                            #endregion Sites Allocation And Deallocation

                            #region Users Allocation And Deallocation
                            if (hinhExistingUserIds.Value != hinhUserIds.Value)
                            {
                                if (hinhExistingUserIds.Value != string.Empty)
                                {
                                    lstrDeallocatedUsers = Common.GetComparedValue(hinhExistingUserIds.Value, hinhUserIds.Value, "DeAllocation");
                                    if (lstrDeallocatedUsers.ToString() != string.Empty)
                                    {
                                        lblnChkDeallocationUsers = objTrialList.CheckAndDeallocateUsers(strTrialName, lstrDeallocatedUsers.ToString(), Convert.ToInt32(e.CommandArgument), strLoginID, lstrarrErrorMsg);
                                        result = lblnChkDeallocationUsers;
                                    }
                                }
                                if (lblnChkDeallocationUsers)
                                {
                                    lstrAllocatedUsers = Common.GetComparedValue(hinhExistingUserIds.Value, hinhUserIds.Value, "Allocation");
                                    if (lstrAllocatedUsers != string.Empty)
                                        result = objTrialList.AllocateUsersForTrial(Convert.ToInt32(e.CommandArgument), strTrialName, lstrAllocatedUsers, strLoginID, strClientID, ref lstrError);
                                    if (!result)
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_ERRALLOCATINGUSERS"]) + ' ' + lstrError + "' );</script>", false);                                      
                                }
                            }
                            #endregion Users Allocation And Deallocation                           

                            #region Allocate User for Site or CTUSERSITE insertion
                            if (result == true && lstrSiteList != string.Empty && lstrUserList != string.Empty)
                                result = objTrialList.AllocateUsersForSites(Convert.ToInt32(e.CommandArgument), strTrialName, lstrUserList, lstrSiteList, strLoginID,strClientID, ref lstrError);
                            #endregion Allocate User for Site or CTUSERSITE insertion

                            if (result)
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_ALLOCATEDSUCCESS"]) + "');</script>", false);                             

                            GetGridDataList(Convert.ToInt32(ViewState["intCurrentPage"]));
                        }
                    }
                }
                catch (Exception ExRowCommand)
                {
                    AccLogHandler.LogException(strClientID, ExRowCommand);
                }
            }
        }
    }



}

