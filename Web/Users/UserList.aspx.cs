/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : UserList.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the users
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 23-Aug-2012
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
namespace Acceliant.Users
{
    public partial class UserList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strSearchDisp = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        private int intTotalRecords = 0;
        delegate void DelMethodWithParam(int strParam);
        DBHelper objDBHelperSites = null;
        DataView dviwUserList;
        string strCreatePermission = string.Empty;
        string strViewPermission = string.Empty;
        string strRoleViewPermission = string.Empty;
        string strLMSPermission = string.Empty;
        DataTable dtblLoginSiteAccess = null;
        string strTrialList = string.Empty;
        string pstrTrialName = string.Empty;
        string strSubjectList = string.Empty;
        string strModifyUserPermission = string.Empty;
        string strModifyRolePermission = string.Empty;
        public string strClientID = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                Initialize();
                if (!IsPostBack)
                {
                    if (strSearchValue == "ALL" || strSearchValue.Trim() == string.Empty)
                        chkAll.Checked = true;                  
                    ViewState["intCurrentPage"] = "1";
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    //GetRoleList();
                    if (strSearchValue != "" && strSearchValue.ToUpper() != "ALL")
                    {
                        strAdditionalWhereCondition = " where IsActive in (" + strSearchValue + ") ";
                        ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                    }
                    ViewState["SortExpression"] = "LASTNAME ASC";
                    GetSelectedStatus();
                    GetUserList(1);
                    dbgUserList.Attributes["SortExpression"] = "LASTNAME ASC,";
                }               
                if (strLMSPermission == "1")
                {
                    if (Convert.ToString(Session["LMSActive"]) == "YES")
                        cmdLMSForcePass.Visible = true;
                    else
                        cmdLMSForcePass.Visible = false;
                }
                else
                    cmdLMSForcePass.Visible = false;
                if (Convert.ToString(ViewState["FromPage"]) == "USERS")
                    cmdLMSForcePass.Visible = false;
            }
            catch (Exception ExPageLoadUserList)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoadUserList);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSelectedStatus
        Description : This Method is used to get selected status from users.master page
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetSelectedStatus()
        {
            try
            {
                strSearchValue = string.Empty;
                #region "Selected Role"
                if (Convert.ToString(ViewState["Selected"]) == string.Empty)
                    ViewState["Selected"] = "ALL";
                strSearchValue = Convert.ToString(ViewState["Selected"]);
                if (strSearchValue.ToUpper().Contains("ALL"))
                    strSearchDisp = ViewState["ALL"].ToString() + ",";
                else
                {
                    if (strSearchValue.Contains("1"))
                        strSearchDisp = strSearchDisp + ViewState["ACTIVE"].ToString() + ",";
                    if (strSearchValue.Contains("0"))
                        strSearchDisp = strSearchDisp + ViewState["SUSPENDED"].ToString() + ",";
                    if (strSearchValue.Contains("2"))
                        strSearchDisp = strSearchDisp + ViewState["DELETED"].ToString() + ",";
                }
                strSearchDisp = strSearchDisp.TrimEnd(',');
                #endregion "Selected Role"
            }
            catch (Exception ExGetSelectedStatus)
            {
                AccLogHandler.LogException(strTrialName, ExGetSelectedStatus);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description : This Method is used to get permission for the users
        Author : Prakash Natarajan
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            try
            {
                int lintRoleId = 0;
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    lintRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, strClientID, "3201,3305,3306"))
                {
                    if (ldtblRole.Rows.Count > 0)
                    {
                        strModifyRolePermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        strLMSPermission = ldtblRole.Rows[1]["PERMISSION"].ToString();
                        strModifyUserPermission = ldtblRole.Rows[2]["PERMISSION"].ToString();
                        ViewState["ModifyUserPermission"] = strModifyUserPermission;
                        ViewState["LMSPermission"] = strLMSPermission;
                        ViewState["ModifyRolePermission"] = strModifyRolePermission;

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
                strClientID = Convert.ToString(Session["ClientID"]);
                if (Request["FromPage"] != null)
                {
                    ViewState["FromPage"] = Convert.ToString(Request["FromPage"]);
                }
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                DelMethodWithParam delParam = new DelMethodWithParam(GetUserList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);               
                    GetPermissions();               

            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
            }            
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
            int i = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = { "RES_LBL_ALL", "RES_LBL_ACTIVE", "RES_LBL_SUSPENDED", "RES_LBL_DELETED", "RES_LBL_STATUS", "RES_MSG_NOCHANGESMADEDOT", "RES_MSG_ERRUPDATINGPATIENT", "RES_MSG_STATUSUPDATEDSUCCESS", "RES_LBL_SELECTTRIALS", "RES_LBL_SELECTSUBJECTS" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                if (dtblResources.Rows.Count > 0)
                    ViewState["ALL"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["ALL"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["ACTIVE"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["SUSPENDED"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["DELETED"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_NOCHANGESMADEDOT"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_ERRUPDATINGPATIENT"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_STATUSUPDATEDSUCCESS"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SELECTTRIALS"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SELECTSUBJECTS"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                chkAll.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                chkActive.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                chkSuspended.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                chkDeleted.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                //chlUserStatus.Items[0].Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                //chlUserStatus.Items[1].Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                //chlUserStatus.Items[2].Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                //chlUserStatus.Items[3].Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblStatus.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + ": ";
                string[] strarrWildCardmsgResourceId = { "RES_LBL_USERNAMESEARCHRESULT", "RES_LBL_WILDCARDSEARCHEX", "RES_LBL_ANASTERIK", "RES_LBL_ALLUSERNAMESSTRNGWITHAN" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrWildCardmsgResourceId);
                for (i = 0; i < dtblResources.Rows.Count; i++)
                {
                    lblUserNameSearchResult.Text = lblUserNameSearchResult.Text + " " + dtblResources.Rows[i]["RESOURCEVALUE"].ToString();
                }
                lblUserNameSearchResult.Text.Trim();
                dtblResources.Rows.Clear();
                string[] strarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_LBL_PRINT", "RES_LBL_LMSFORCEDTOPASS", "RES_MSG_USERSEARCHNOSPECIALCHARS", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_LBL_USERLIST", "RES_LBL_USERSFOUND", "RES_LBL_USERS" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrButtonResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                //cmdPrint.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdLMSForcePass.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["MsgUserSearchNoSpecialChars"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                dbgUserList.EmptyDataText = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["UserList"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["UsersFound"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblUsers.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["UsersHeading"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_USERNAME", "RES_LBL_ROLENAMETITLE", "RES_LBL_STATUS", "RES_LBL_SITE", "RES_LBL_LOGGEDIN", "RES_LBL_USERTYPE", "RES_LBL_TRIALS", "RES_LBL_SAVE", "RES_LBL_USERSUBJECTS" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["RES_LBL_USERNAME"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ROLENAMETITLE"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_STATUS"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SITE"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_LOGGEDIN"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_USERTYPE"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_TRIALS"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SAVE"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SUBJECTS"] = dtblResources.Rows[8]["RESOURCEDESC"].ToString();
                #endregion "Grid Header Localization"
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
        Function Name : GetRoleList
        Description : This Method is used to get role list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetRoleList(ref DropDownList cboRole)
        {
            DataTable ldtblRole = new DataTable();
            try
            {               
                Role objRole = new Role();
                ldtblRole = objRole.GetAllRoles(strClientID);
                cboRole.DataValueField = "ROLEID";
                cboRole.DataTextField = "ROLENAME";
                cboRole.DataSource = ldtblRole;
                cboRole.DataBind();
                ListItem liAll = new ListItem(ViewState["ALL"].ToString(), "All");
                cboRole.Items.Insert(0, liAll);
            }
            catch (Exception ExGetRoleList)
            {
                AccLogHandler.LogException(strTrialName, ExGetRoleList);
            }
            finally
            {
                ldtblRole.Dispose();
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetUserList
        Description : This Method is used to get group list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetUserList(int pIntCurrentPage)
        {           
            DataTable ldtblUsers = new DataTable();
            string lstrResourceDesc = string.Empty;
            int lintStartNum = 0;
            int lintEndNum = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                User objUser = new User();
                ViewState["intCurrentPage"] = pIntCurrentPage;
                lintStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                lintEndNum = lintStartNum + intRecPerPage - 1;
                if (Convert.ToString(ViewState["FromPage"]) == "ADMIN")                
                    ldtblUsers = objUser.GetGlobalUserList(ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), strClientID, lintStartNum, lintEndNum, ref intTotalRecords);                   
                else           
                    ldtblUsers = objUser.GetAllUserInfo(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), lintStartNum, lintEndNum, ref intTotalRecords);         

                lblUsers.Text = ViewState["UsersHeading"] + " (" + intTotalRecords.ToString() + ") ";
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                objDBHelperSites = new DBHelper();
                dviwUserList = ldtblUsers.DefaultView;
                dtblLoginSiteAccess = dviwUserList.ToTable(true, "LOGINID");
                dtblLoginSiteAccess.Columns.Add("SITEACCESS");
                dtblLoginSiteAccess.Columns.Add("TRIALID");
                dtblLoginSiteAccess.Columns.Add("TRIALNAME");
                dtblLoginSiteAccess.Columns.Add("CRFOBJECTID");
                dtblLoginSiteAccess.Columns.Add("SUBJECTNAME");
                if (Convert.ToString(ViewState["FromPage"]) == "ADMIN")
                    objUser.GetGlobalUserSiteAccess(strClientID,ref dtblLoginSiteAccess);
                else
                    objUser.GetUserSiteAccess(strTrialName, ref dtblLoginSiteAccess);       
                dbgUserList.DataSource = ldtblUsers;
                dbgUserList.DataBind();
            }
            catch (Exception ExGetUserList)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetUserList);
            }
            finally
            {
                ldtblUsers.Dispose();
                if (dtblLoginSiteAccess != null)
                    dtblLoginSiteAccess.Dispose();
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Reset
        Description : This Method is used to reset the selection
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Reset()
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            GridViewRow gvRow = dbgUserList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtUserName = (TextBox)gvRow.Cells[0].FindControl("txtUserName");
                DropDownList cboRole = (DropDownList)gvRow.Cells[1].FindControl("cboRole");
                txtUserName.Text = string.Empty;
                cboRole.SelectedIndex = -1;
                ViewState["txtUserName"] = string.Empty;
                ViewState["SelectedRole"] = string.Empty;
                ViewState["SelectedLoggedInStatus"] = string.Empty;
                ViewState["Selected"] = "ALL";
                chkAll.Checked = true;
                chkActive.Checked = false;
                chkSuspended.Checked = false;
                chkDeleted.Checked = false;
            }
            GetUserList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterUsers
        Description : This Method is used to filter the user list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterUsers()
        {
            strAdditionalWhereCondition = string.Empty;
            string lstrUserSearchText = string.Empty;
            string lstrStatus = string.Empty;
            GridViewRow gvRow = dbgUserList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtUserName = (TextBox)gvRow.Cells[0].FindControl("txtUserName");
                DropDownList cboRole = (DropDownList)gvRow.Cells[1].FindControl("cboRole");
                DropDownList cboLoggedInStatus = (DropDownList)gvRow.Cells[2].FindControl("cboLoggedInStatus");
                if (txtUserName.Text.Trim() != string.Empty)
                {
                    lstrUserSearchText = txtUserName.Text.Replace('*', '%');
                    strAdditionalWhereCondition = " where upper(LastName) like upper('" + lstrUserSearchText + "') ";
                }
                ViewState["txtUserName"] = txtUserName.Text.Trim();
                if (cboRole.SelectedIndex > 0)
                {
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " and RoleID = " + cboRole.SelectedValue + " ";
                    else
                        strAdditionalWhereCondition = " where RoleID = " + cboRole.SelectedValue + " ";
                }
                ViewState["SelectedRole"] = cboRole.SelectedValue;
                if (cboLoggedInStatus.SelectedIndex > 0)
                {
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " and upper(LOGGEDIN) = upper('" + cboLoggedInStatus.SelectedValue + "') ";
                    else
                        strAdditionalWhereCondition = " where upper(LOGGEDIN) = upper('" + cboLoggedInStatus.SelectedValue + "') ";
                }
                ViewState["SelectedLoggedInStatus"] = cboLoggedInStatus.SelectedValue;
            }
            lstrStatus = Convert.ToString(ViewState["Selected"]);
            if (lstrStatus.ToUpper() != "ALL")
            {
                if (strAdditionalWhereCondition.Length > 0)
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and IsActive in (" + lstrStatus + ") ";
                else
                    strAdditionalWhereCondition = " where IsActive in (" + lstrStatus + ") ";
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetUserList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void dbgUserList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string lstrResourceDesc = string.Empty;
            string lstrSites = string.Empty;
            int lintStatus = 1;
            string lstrSelectQuery = string.Empty;
            string lstrExcludedSiteIds = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            User objUser = new User();
            if (Convert.ToString(ViewState["FromPage"]) == "USERS")
            {
                dbgUserList.Columns[2].Visible = false;
                dbgUserList.Columns[6].Visible = false;
            }
            else
            {
                dbgUserList.Columns[7].Visible = false;
                dbgUserList.Columns[8].Visible = false;
            }
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lkbLastName = (LinkButton)e.Row.Cells[0].FindControl("lkbLastName");
                    LinkButton lkbRoleName = (LinkButton)e.Row.Cells[1].FindControl("lkbRoleName");
                    LinkButton lkbLoggedInStatus = (LinkButton)e.Row.Cells[2].FindControl("lkbLoggedInStatus");
                    LinkButton lkbUserType = (LinkButton)e.Row.Cells[3].FindControl("lkbUserType");
                    LinkButton lkbStatus = (LinkButton)e.Row.Cells[4].FindControl("lkbStatus");
                    LinkButton lkbSiteList = (LinkButton)e.Row.Cells[5].FindControl("lkbSiteList");
                    Label lblTrialsHeader = (Label)e.Row.Cells[6].FindControl("lblTrialsHeader");
                    Label lblSubjectsHeader = (Label)e.Row.Cells[7].FindControl("lblSubjectsHeader");
                    Label lblHeaderSave = (Label)e.Row.Cells[8].FindControl("lblHeaderSave");

                    lkbLastName.Text = ViewState["RES_LBL_USERNAME"].ToString();
                    lkbRoleName.Text = ViewState["RES_LBL_ROLENAMETITLE"].ToString();
                    lkbStatus.Text = ViewState["RES_LBL_STATUS"].ToString();
                    lkbSiteList.Text = ViewState["RES_LBL_SITE"].ToString();
                    lkbLoggedInStatus.Text = ViewState["RES_LBL_LOGGEDIN"].ToString();
                    lkbUserType.Text = ViewState["RES_LBL_USERTYPE"].ToString();
                    lblTrialsHeader.Text = ViewState["RES_LBL_TRIALS"].ToString();
                    lblSubjectsHeader.Text = ViewState["RES_LBL_SUBJECTS"].ToString();
                    lblHeaderSave.Text = ViewState["RES_LBL_SAVE"].ToString();

                    TextBox txtUserName = (TextBox)e.Row.Cells[0].FindControl("txtUserName");
                    DropDownList cboRole = (DropDownList)e.Row.Cells[1].FindControl("cboRole");
                    GetRoleList(ref cboRole);
                    txtUserName.Text = Convert.ToString(ViewState["txtUserName"]);
                    cboRole.SelectedValue = Convert.ToString(ViewState["SelectedRole"]);
                    DropDownList cboLoggedInStatus = (DropDownList)e.Row.Cells[2].FindControl("cboLoggedInStatus");
                    ListItem liAll = new ListItem(ViewState["ALL"].ToString(), "ALL");
                    ListItem liYes = new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RADIOYES", ref lstrResourceDesc), "Yes");
                    ListItem liNo = new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RADIONO", ref lstrResourceDesc), "No");
                    cboLoggedInStatus.Items.Clear();
                    cboLoggedInStatus.Items.Add(liAll);
                    cboLoggedInStatus.Items.Add(liYes);
                    cboLoggedInStatus.Items.Add(liNo);
                    cboLoggedInStatus.SelectedValue = Convert.ToString(ViewState["SelectedLoggedInStatus"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lnkUserName = (HyperLink)e.Row.Cells[0].FindControl("lnkUserName");
                    Label lblUserName = (Label)e.Row.Cells[0].FindControl("lblUserName");
                    HiddenField hinhUserId = (HiddenField)e.Row.Cells[0].FindControl("hinhUserId");
                    HyperLink lnkRole = (HyperLink)e.Row.Cells[1].FindControl("lnkRole");
                    Label lblRole = (Label)e.Row.Cells[1].FindControl("lblRole");
                    HiddenField hinhRoleId = (HiddenField)e.Row.Cells[1].FindControl("hinhRoleId");
                    Label lblLoggedInStatus = (Label)e.Row.Cells[2].FindControl("lblLoggedInStatus");
                    Label lblUserType = (Label)e.Row.Cells[3].FindControl("lblUserType");
                    Label lblStatus = (Label)e.Row.Cells[4].FindControl("lblStatus");
                    Label lblSites = (Label)e.Row.Cells[5].FindControl("lblSites");

                    Label lblTrials = (Label)e.Row.Cells[6].FindControl("lblTrials");
                    HiddenField hinhTrialNames = (HiddenField)e.Row.Cells[6].FindControl("hinhTrialNames");
                    HiddenField hinhTrialIds = (HiddenField)e.Row.Cells[6].FindControl("hinhTrialIds");
                    HiddenField hinhTrialIdsValue = (HiddenField)e.Row.Cells[6].FindControl("hinhTrialIdsValue");

                    LinkButton lnkSubjects = (LinkButton)e.Row.Cells[7].FindControl("lnkSubjects");
                    Label lblSubjects = (Label)e.Row.Cells[7].FindControl("lblSubjects");
                    HiddenField hinhCrfObjectIds = (HiddenField)e.Row.Cells[7].FindControl("hinhCrfObjectIds");
                    HiddenField hinhCrfObjectIdsValue = (HiddenField)e.Row.Cells[7].FindControl("hinhCrfObjectIdsValue");

                    ImageButton imgBtnEdit = (ImageButton)e.Row.Cells[8].FindControl("imgBtnEdit");
                    ImageButton imgBtnCancel = (ImageButton)e.Row.Cells[8].FindControl("imgBtnCancel");
                    ImageButton imgBtnSave = (ImageButton)e.Row.Cells[8].FindControl("imgBtnSave");

                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "USERTYPE")).ToUpper() == "A")
                        lblUserType.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ACCELIANT", ref lstrResourceDesc);
                    else
                    {
                        lblUserType.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DOMAIN", ref lstrResourceDesc);
                        lblUserType.ForeColor = System.Drawing.Color.Red;
                    }

                    lnkUserName.Text = (string)DataBinder.Eval(e.Row.DataItem, "LASTNAME") + ", " + (string)DataBinder.Eval(e.Row.DataItem, "FIRSTNAME");
                    lblUserName.Text = (string)DataBinder.Eval(e.Row.DataItem, "LASTNAME") + ", " + (string)DataBinder.Eval(e.Row.DataItem, "FIRSTNAME");

                    hinhUserId.Value = (string)DataBinder.Eval(e.Row.DataItem, "LOGINID");
                    lnkUserName.NavigateUrl = "CreateUpdateUser.aspx?PageSelected=CreateUser&FromPage=ADMIN&Mode=E&UserId=" + hinhUserId.Value;
                    lnkRole.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ROLENAME"));
                    lblRole.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ROLENAME"));
                    hinhRoleId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ROLEID"));
                    lnkRole.NavigateUrl = @"~/Roles/CreateUpdateRole.aspx?FromMasterPage=USERLIST&FromPage=ADMIN&PageSelected=RoleList&Mode=E&RoleId=" + hinhRoleId.Value;
                    lintStatus = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "ISACTIVE"));

                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGGEDIN")).ToUpper() == "YES")
                        lblLoggedInStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RADIOYES", ref lstrResourceDesc);
                    else
                        lblLoggedInStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RADIONO", ref lstrResourceDesc);
                    switch (lintStatus)
                    {
                        case 1:
                            {
                                lblStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ACTIVE", ref lstrResourceDesc);
                                break;
                            }
                        case 0:
                            {
                                lblStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SUSPENDED", ref lstrResourceDesc);
                                break;
                            }
                        default:
                            {
                                lblStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DELETED", ref lstrResourceDesc);
                                break;
                            }
                    }
                    lstrSites = Convert.ToString(dtblLoginSiteAccess.Select("LOGINID = '" + hinhUserId.Value + "'")[0]["SITEACCESS"]);
                    lblSites.Text = lstrSites.Trim();
                    lblTrials.Text = Convert.ToString(dtblLoginSiteAccess.Select("LOGINID = '" + hinhUserId.Value + "'")[0]["TRIALNAME"]);
                    //if (lblTrials.Text == "")
                    //    lblTrials.Text = Convert.ToString(ViewState["RES_LBL_SELECTTRIALS"]);

                    lnkSubjects.Text = Convert.ToString(dtblLoginSiteAccess.Select("LOGINID = '" + hinhUserId.Value + "'")[0]["SUBJECTNAME"]);
                    lblSubjects.Text = Convert.ToString(dtblLoginSiteAccess.Select("LOGINID = '" + hinhUserId.Value + "'")[0]["SUBJECTNAME"]);
                    if (lnkSubjects.Text == "")
                        lnkSubjects.Text = Convert.ToString(ViewState["RES_LBL_SELECTSUBJECTS"]);
                    if (hinhRoleId.Value != "12")
                    {
                        lnkSubjects.Text = "";
                        imgBtnEdit.Style.Add("display", "none");
                    }
                    hinhCrfObjectIds.Value = Convert.ToString(dtblLoginSiteAccess.Select("LOGINID = '" + hinhUserId.Value + "'")[0]["CRFOBJECTID"]);
                    hinhCrfObjectIdsValue.Value = Convert.ToString(dtblLoginSiteAccess.Select("LOGINID = '" + hinhUserId.Value + "'")[0]["CRFOBJECTID"]);

                    lnkSubjects.Style.Add("display", "none");
                    if (Convert.ToString(ViewState["FromPage"]) == "USERS")
                    {
                        lnkUserName.Style.Add("display", "none");
                        lnkRole.Style.Add("display", "none");
                    }
                    else
                    {
                        if (Convert.ToString(ViewState["ModifyUserPermission"]) != "1")
                        {
                            lnkUserName.Style.Add("display", "none");
                            lblUserName.Style.Add("display", "");
                        }
                        else
                        {
                            lnkUserName.Style.Add("display", "");
                            lblUserName.Style.Add("display", "none");
                        }


                        if (Convert.ToString(ViewState["ModifyRolePermission"]) != "1")
                        {
                            lnkRole.Style.Add("display", "none");
                            lblRole.Style.Add("display", "");
                        }
                        else
                        {
                            lnkRole.Style.Add("display", "");
                            lblRole.Style.Add("display", "none");
                        }
                    }
                    for (int i = 0; i < dbgUserList.Columns.Count; i++)
                    {
                        e.Row.Cells[5].ToolTip = Convert.ToString(dtblLoginSiteAccess.Select("LOGINID = '" + hinhUserId.Value + "'")[0]["SITEACCESS"]);
                        e.Row.Cells[6].ToolTip = Convert.ToString(dtblLoginSiteAccess.Select("LOGINID = '" + hinhUserId.Value + "'")[0]["TRIALNAME"]);
                        e.Row.Cells[7].ToolTip = Convert.ToString(dtblLoginSiteAccess.Select("LOGINID = '" + hinhUserId.Value + "'")[0]["SUBJECTNAME"]);
                    }

                    imgBtnEdit.Attributes.Add("onclick", "javascript:return btnSaveCancelShow('" + lblSubjects.ClientID + "','" + lnkSubjects.ClientID + "','" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "','" + imgBtnEdit.ClientID + "');");
                    imgBtnCancel.Attributes.Add("onclick", "javascript:return btnEditShow('" + lblSubjects.ClientID + "','" + lnkSubjects.ClientID + "','" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "','" + imgBtnEdit.ClientID + "');");
                    lnkSubjects.Attributes.Add("onclick", "javascript:return AssignSubjects('" + lnkSubjects.ClientID + "','" + hinhCrfObjectIds.ClientID + "');");

                }

            }
            catch (Exception ExdbgUserListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgUserListRowDataBound);
            }
            finally
            {
                objGlobalization = null;
            }
        }

        protected void dbgUserList_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            try
            {
                string lstrError = string.Empty;
                User objUser = new User();
                if (e.CommandName.Equals("ALLOCATE") && Convert.ToString(ViewState["FromPage"]) == "USERS")
                {
                    GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                    HiddenField hinhCrfObjectIds = (HiddenField)row.Cells[7].FindControl("hinhCrfObjectIds");
                    HiddenField hinhCrfObjectIdsValue = (HiddenField)row.Cells[7].FindControl("hinhCrfObjectIdsValue");
                    strSubjectList = hinhCrfObjectIds.Value;
                    if (hinhCrfObjectIdsValue.Value == hinhCrfObjectIds.Value)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_NOCHANGESMADEDOT"]) + "');</script>", false);                      
                    }
                    else
                    {
                        bool retVal = objUser.AllocateSubjectsForUser(strTrialName, Convert.ToString(e.CommandArgument), strSubjectList, strLoginID, ref lstrError);
                        if (!retVal)
                             ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_ERRUPDATINGPATIENT"]) + "');</script>", false);                           
                        else
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_STATUSUPDATEDSUCCESS"]) + "');</script>", false);                           
                    }

                    GetUserList(Convert.ToInt32(ViewState["intCurrentPage"]));
                }

            }
            catch (Exception ExRowCommand)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExRowCommand);
            }
        }


        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            FilterUsers();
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
            DisplaySortedData(GetSortExpression(dbgUserList, e));
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the list
        Author : PRAKASH NATARAJAN
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSortExpression(GridView dbgView, GridViewSortEventArgs e)
        {
            string[] lstrSortColumns = null;
            string lstrSortAttribute = dbgView.Attributes["SortExpression"];
            //Check to See if we have an existing Sort Order already in the Grid.	
            //If so get the Sort Columns into an array
            if (lstrSortAttribute != String.Empty)
            {
                lstrSortColumns = lstrSortAttribute.Split(",".ToCharArray());
            }
            //if User clicked on the columns in the existing sort sequence.
            //Toggle the sort order or remove the column from sort appropriately
            if (lstrSortAttribute.IndexOf(e.SortExpression) > 0 || lstrSortAttribute.StartsWith(e.SortExpression))
                lstrSortAttribute = ModifySortExpression(lstrSortColumns, e.SortExpression);
            else
                lstrSortAttribute = e.SortExpression + " ASC,";
            dbgView.Attributes["SortExpression"] = lstrSortAttribute;
            return lstrSortAttribute;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortedData
        Description : This Method is used to display sorted data for the list
        Author : PRAKASH NATARAJAN
        Arguments : pstrSortExpressions
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            GetSelectedStatus();
            GetUserList(1);
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the list
        Author : PRAKASH NATARAJAN
        Arguments : string array sortColumns, pstrSortExpressions
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string ModifySortExpression(string[] sortColumns, string pstrSortExpressions)
        {
            string lstrAscSortExpression = String.Concat(pstrSortExpressions, " ASC");
            string lstrDescSortExpression = String.Concat(pstrSortExpressions, " DESC");
            for (int intLoop = 0; intLoop < sortColumns.Length; intLoop++)
            {
                if (lstrAscSortExpression.Equals(sortColumns[intLoop]))
                    sortColumns[intLoop] = lstrDescSortExpression;
                else if (lstrDescSortExpression.Equals(sortColumns[intLoop]))
                    sortColumns[intLoop] = lstrAscSortExpression;
            }
            return String.Join(",", sortColumns).Replace(",,", ",").TrimStart(",".ToCharArray());
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description : This Method is used to Search in the sort expression
        Author : PRAKASH NATARAJAN
        Arguments : string array sortColumns, pstrSortColumn, pstrSortOrder, pintSortOrderNo
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SearchSortExpression(string[] sortColumns, string pstrSortColumn, out string pstrSortOrder, out int pintSortOrderNo)
        {
            pstrSortOrder = "";
            pintSortOrderNo = -1;
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (sortColumns[i].StartsWith(pstrSortColumn))
                {
                    pintSortOrderNo = i + 1;
                    pstrSortOrder = sortColumns[i].Substring(pstrSortColumn.Length).Trim();
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortOrderImages
        Description : This Method is used to show sorted order image
        Author : PRAKASH NATARAJAN
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            string[] lstrSortColumns = pstrSortExpression.Split(',');
            string lstrFlag = string.Empty;
            for (int i = 0; i < dbgRow.Cells.Count; i++)
            {
                int indx = 0;
                lstrFlag = "0";
                foreach (Control ctrl in dbgRow.Cells[i].Controls)
                {
                    if (ctrl is LinkButton)
                    {
                        lstrFlag = "1";
                        break;
                    }
                    indx++;
                }

                if (lstrFlag == "1")
                {
                    if (dbgRow.Cells[i].Controls.Count > 0 && dbgRow.Cells[i].Controls[indx] is LinkButton)
                    {
                        string lstrSortOrder;
                        int lstrSortOrderNo;
                        string lstrColumn = ((LinkButton)dbgRow.Cells[i].Controls[indx]).CommandArgument;
                        ((LinkButton)dbgRow.Cells[i].Controls[indx]).CssClass = "GridHeaderLink";
                        SearchSortExpression(lstrSortColumns, lstrColumn, out lstrSortOrder, out lstrSortOrderNo);
                        if (lstrSortOrderNo > 0)
                        {
                            if (lstrSortOrder.Equals("ASC"))
                            {
                                System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                                imgUp.ImageUrl = "~/images/SortUp.png";
                                dbgRow.Cells[i].Controls.AddAt(indx + 1, imgUp);
                            }
                            else if (lstrSortOrder.Equals("DESC"))
                            {
                                System.Web.UI.WebControls.Image imgDown = new System.Web.UI.WebControls.Image();
                                imgDown.ImageUrl = "~/images/SortDown.png";
                                dbgRow.Cells[i].Controls.AddAt(indx + 1, imgDown);
                            }
                        }
                    }
                };
            }
        }
        #endregion "Sorting Methods"

        protected void cmdLMSForcePass_Click(object sender, EventArgs e)
        {
            Server.Transfer("LMSForcePass.aspx?PageSelected=LMSFORCEPASS&FromPage=ADMIN");
        }
        protected void chlUserStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            FilterUsers();
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SetFilterStatus
        Description : This Method is used to set Filter Status
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SetFilterStatus()
        {
            string lstrStatus = string.Empty;
            string lstrPreviousStatus = string.Empty;
            strAdditionalWhereCondition = string.Empty;
            try
            {
                lstrPreviousStatus = Convert.ToString(ViewState["Selected"]).ToUpper();

                if (chkActive.Checked)
                    lstrStatus = "1,";
                if (chkSuspended.Checked)
                    lstrStatus = lstrStatus + "0,";
                if (chkDeleted.Checked)
                    lstrStatus = lstrStatus + "2,";
                lstrStatus = lstrStatus.TrimEnd(',');
                if (lstrStatus == "1,0,2" || lstrStatus == string.Empty)
                {
                    lstrStatus = "ALL";
                    chkAll.Checked = true;
                    chkActive.Checked = false;
                    chkSuspended.Checked = false;
                    chkDeleted.Checked = false;
                }
                else
                {
                    if (lstrPreviousStatus != "ALL" && chkAll.Checked == true)
                    {
                        chkAll.Checked = true;
                        chkActive.Checked = false;
                        chkSuspended.Checked = false;
                        chkDeleted.Checked = false;
                        lstrStatus = "ALL";
                    }
                    else
                        chkAll.Checked = false;
                }
                ViewState["Selected"] = lstrStatus;
            }
            catch (Exception ExSetFilterStatus)
            {
                AccLogHandler.LogException(strTrialName, ExSetFilterStatus);
            }
        }

        protected void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            FilterUsers();
        }

        protected void chkActive_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            FilterUsers();
        }

        protected void chkSuspended_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            FilterUsers();
        }

        protected void chkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            FilterUsers();
        }
    }
}