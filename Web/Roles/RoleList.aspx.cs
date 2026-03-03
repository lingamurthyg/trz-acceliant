/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : UserList.aspx.cs
Type : User Interface 
Description : This class is used to diaplay Role List
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 04-Sep-2012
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
namespace Acceliant.Roles
{
    public partial class RoleList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        private int intTotalRecords = 0;
        delegate void DelMethodWithParam(int strParam);
        string strViewPermission = string.Empty;
        string strCreateUpdatePermission = string.Empty;
        string strClientID = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
            Initialize();
            if (!IsPostBack)
            {
                ViewState["intCurrentPage"] = "1";
                ViewState["AdditionalWhereCondition"] = string.Empty;
                Localization();
                ViewState["SortExpression"] = "ROLENAME ASC";               
                GetRoleList(1);
                dbgRoleList.Attributes["SortExpression"] = "ROLENAME ASC,";
            }            
        }
        #region "User Defined Functions"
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
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, strClientID, "3201,3200"))
                {
                    if (ldtblRole.Rows.Count > 0)
                    {
                        strViewPermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        strCreateUpdatePermission = ldtblRole.Rows[1]["PERMISSION"].ToString();
                        ViewState["ViewPermission"] = strViewPermission;
                        ViewState["CreateUpdatePermission"] = strCreateUpdatePermission;
                    }
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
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
                DelMethodWithParam delParam = new DelMethodWithParam(GetRoleList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                if (Convert.ToString(ViewState["ViewPermission"]) == string.Empty || Convert.ToString(ViewState["CreateUpdatePermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strViewPermission = ViewState["ViewPermission"].ToString();
                    strCreateUpdatePermission = ViewState["CreateUpdatePermission"].ToString();
                }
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
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();         
            int i = 0;
            try
            {
                string[] lstrarrResourceId = new string[20];
                lstrarrResourceId[0] = "RES_MSG_UNABLETORETRIEVEROLELIST";
                lstrarrResourceId[1] = "RES_MSG_CANNOTDELROLEWITHASSIGNEDUSERS";
                lstrarrResourceId[2] = "RES_AUDIT_FAILEDTODELROLEWITHID";
                lstrarrResourceId[3] = "RES_AUDIT_ROLEWITHROLEID";
                lstrarrResourceId[4] = "RES_AUDIT_UNABLETOVIEWROLES";
                lstrarrResourceId[5] = "RES_MSG_UNABLETOACCESSUSERSLISTCAPS";
                lstrarrResourceId[6] = "RES_LBL_ROLELISTPAGETITLE";
                lstrarrResourceId[7] = "RES_LBL_ROLELIST";
                lstrarrResourceId[8] = "RES_LBL_ROLENAMETITLE";
                lstrarrResourceId[9] = "RES_LBL_FILTER";
                lstrarrResourceId[10] = "RES_LBL_RESET";
                lstrarrResourceId[11] = "RES_LBL_ROLESFOUND";
                lstrarrResourceId[12] = "RES_LBL_SEARCHCRITERIANOTFOUND";
				lstrarrResourceId[13] = "RES_MSG_FILTERNOSPECIALCHARS";
                lstrarrResourceId[14] = "RES_MSG_SECTIONLIST";
                lstrarrResourceId[15] = "RES_LBL_ACTION";
                lstrarrResourceId[16] = "RES_LBL_SELECT_SECTIONS";
                lstrarrResourceId[17] = "RES_MSG_ALLOCATEDSUCCESS";
                lstrarrResourceId[18] = "RES_MSG_NOCHANGESMADEDOT";
                lstrarrResourceId[19] = "RES_MSG_ERRALLOCATINGSECTIONS";
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        lblRoleListHeading.Text = ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                        ViewState["RoleList"] = ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                        ViewState["EntriesFound"] = ldtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                        ViewState["ROLENAMETITE"] = ldtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                        cmdShow.Text = ldtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                        cmdReset.Text = ldtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                        //dbgRoleList.Columns[0].HeaderText = Convert.ToString(ViewState["ROLENAMETITE"]);
                        dbgRoleList.EmptyDataText = ldtblResources.Rows[12]["RESOURCEVALUE"].ToString();
						ViewState["MsgFilterNoSpecialChars"] = ldtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                        ViewState["FormAccess"] = ldtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                        ViewState["Action"] = ldtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                        ViewState["SelectSections"] = ldtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                        ViewState["RES_MSG_ALLOCATEDSUCCESS"] = ldtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                        ViewState["RES_MSG_NOCHANGESMADEDOT"] = ldtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                        ViewState["RES_MSG_ERRALLOCATINGSECTIONS"] = ldtblResources.Rows[19]["RESOURCEVALUE"].ToString();                       
                    }
                }
                string[] lstrarrWildCardmsgResourceId = { "RES_LBL_WILDCARDSEARCHEX", "RES_LBL_ANASTERIK", "RES_LBL_ALLROLESSTRNGWITHAN" };
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrWildCardmsgResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        for (i = 0; i < ldtblResources.Rows.Count; i++)
                        {
                            lblUserNameSearchResult.Text = lblUserNameSearchResult.Text + " " + ldtblResources.Rows[i]["RESOURCEVALUE"].ToString();
                        }
                        lblUserNameSearchResult.Text.Trim();
                    }
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }            
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetRoleList
        Description : To List the roles specific to a page
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetRoleList(int pIntCurrentPage)
        {
            DataTable ldtblRoles = null;
            DBHelper objDBHelperSites = null;          
            int lintStartNum = 0;
            int lintEndNum = 0;
            try
            {
                ViewState["intCurrentPage"] = pIntCurrentPage;
                lintStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                lintEndNum = lintStartNum + intRecPerPage - 1;
                ldtblRoles = new DataTable();
                Role objRole = new Role();
                if (strTrialName != string.Empty)
                    ldtblRoles = objRole.GetRolesWithFormAccess(strTrialName, Convert.ToString(ViewState["AdditionalWhereCondition"]), Convert.ToString(ViewState["SortExpression"]), lintStartNum, lintEndNum, ref intTotalRecords);
                else
                    ldtblRoles = objRole.GetAllRoles(strClientID, Convert.ToString(ViewState["AdditionalWhereCondition"]), Convert.ToString(ViewState["SortExpression"]), lintStartNum, lintEndNum, ref intTotalRecords);
                lblRoleListHeading.Text = ViewState["RoleList"].ToString() + " (" + intTotalRecords.ToString() + ")";                
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                 objDBHelperSites = new DBHelper();
                dbgRoleList.DataSource = ldtblRoles;
                dbgRoleList.DataBind();
            }
            catch (Exception ExGetUserList)
            {
                LogHandler.AccLogHandler.LogException(strClientID, ExGetUserList);
            }
            finally
            {
                ldtblRoles.Dispose();
            }
        }
        #endregion "User Defined Functions"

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
            DisplaySortedData(GetSortExpression(dbgRoleList, e));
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
            GetRoleList(1);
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

        protected void cmdShow_Click(object sender, EventArgs e)
        {
            FilterRoles();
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
        private void FilterRoles()
        {
            strAdditionalWhereCondition = string.Empty;
            string lstrUserSearchText = string.Empty;           
            GridViewRow gvRow = dbgRoleList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtSearchRole = (TextBox)gvRow.Cells[0].FindControl("txtSearchRole");
                if (txtSearchRole.Text.Trim() != string.Empty)
                {
                    lstrUserSearchText = txtSearchRole.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and upper(ROLENAME) like upper('" + lstrUserSearchText + "') ";
                }
                ViewState["txtSearchRole"] = txtSearchRole.Text.Trim();
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetRoleList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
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
            ViewState["txtSearchRole"] = string.Empty;
            strAdditionalWhereCondition = string.Empty;
            GetRoleList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
        protected void dbgRoleList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (strTrialName != string.Empty)
            {
                dbgRoleList.Columns[1].Visible = true;
                dbgRoleList.Columns[2].Visible = true;
            }
            else
            {
                dbgRoleList.Columns[1].Visible = false;
                dbgRoleList.Columns[2].Visible = false;
            }

            if (e.Row.RowType == DataControlRowType.Header)
            {
                LinkButton lkbRole = (LinkButton)e.Row.Cells[0].FindControl("lkbRole");
                lkbRole.Text = Convert.ToString(ViewState["ROLENAMETITE"]);
                TextBox txtSearchRole = (TextBox)e.Row.Cells[0].FindControl("txtSearchRole");
                txtSearchRole.Text = Convert.ToString(ViewState["txtSearchRole"]);
                Label lblFormAccess = (Label)e.Row.Cells[1].FindControl("lblFormAccess");
                lblFormAccess.Text = Convert.ToString(ViewState["FormAccess"]);
                Label lblAction = (Label)e.Row.Cells[2].FindControl("lblAction");
                lblAction.Text = Convert.ToString(ViewState["Action"]);
                DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink lnkRole = (HyperLink)e.Row.Cells[0].FindControl("lnkRole");
                HiddenField hinhRoleId = (HiddenField)e.Row.Cells[0].FindControl("hinhRoleId");                
                Label lblRole = (Label)e.Row.Cells[0].FindControl("lblRole");
                LinkButton lnkSections = (LinkButton)e.Row.Cells[1].FindControl("lnkSections");
                Label lblSections = (Label)e.Row.Cells[1].FindControl("lblSections");
                HiddenField hinhSectionIds = (HiddenField)e.Row.Cells[1].FindControl("hinhSectionIds");
                HiddenField hinhExistingSectionIds = (HiddenField)e.Row.Cells[1].FindControl("hinhExistingSectionIds");
                HiddenField hinhSectionIdsValue = (HiddenField)e.Row.Cells[1].FindControl("hinhSectionIdsValue");
                ImageButton imgBtnEdit = (ImageButton)e.Row.Cells[2].FindControl("imgBtnEdit");
                ImageButton imgBtnCancel = (ImageButton)e.Row.Cells[2].FindControl("imgBtnCancel");
                ImageButton imgBtnSave = (ImageButton)e.Row.Cells[2].FindControl("imgBtnSave");

                lnkRole.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ROLENAME"));
                lblRole.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ROLENAME"));
                hinhRoleId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ROLEID"));                 
                if (strTrialName != string.Empty)
                {
                    lnkSections.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME"));
                    lblSections.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME"));
                    hinhSectionIdsValue.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME"));
                    hinhSectionIds.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONID"));
                    hinhExistingSectionIds.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONID"));
                    for (int i = 0; i < dbgRoleList.Columns.Count; i++)
                    {
                        e.Row.Cells[1].ToolTip = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME"));
                    }
                }

                if (hinhRoleId.Value.Trim() != "11" && lnkRole.Text.ToUpper() != "PATIENT")
                {
                    if(strViewPermission=="1")
                        lnkRole.NavigateUrl = "CreateUpdateRole.aspx?PageSelected=RoleList&FromPage=ADMIN&Mode=E&RoleId=" + hinhRoleId.Value + "&RoleName=" + lnkRole.Text;
                }
                if (strTrialName == string.Empty || strTrialName == null)
                {
                    lnkRole.Style.Add("display", "");
                    lblRole.Style.Add("display", "none");
                }
                else
                {
                    lblRole.Style.Add("display", "");
                    lnkRole.Style.Add("display", "none");
                }
                lnkSections.Style.Add("display", "none");
                if (lnkSections.Text == "")
                    lnkSections.Text = Convert.ToString(ViewState["SelectSections"]);
                if (lblSections.Text == "")
                    lblSections.Text = Convert.ToString(ViewState["SelectSections"]);
                if (Convert.ToString(ViewState["CreateUpdatePermission"]) != "1")
                    imgBtnEdit.Visible = false;
                imgBtnEdit.Attributes.Add("onclick", "javascript:return btnSaveCancelShow('" + lblSections.ClientID + "','" + lnkSections.ClientID + "','" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "','" + imgBtnEdit.ClientID + "');");
                imgBtnCancel.Attributes.Add("onclick", "javascript:return btnEditShow('" + lblSections.ClientID + "','" + lnkSections.ClientID + "','" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "','" + imgBtnEdit.ClientID + "');");
                lnkSections.Attributes.Add("onclick", "javascript:return AssignSections('" + lnkSections.ClientID + "','" + hinhSectionIds.ClientID + "');");
            }
        }

        protected void dbgRoleList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            bool lblnresult = true;
            string lstrSectionList = string.Empty;
            string lstrRoleID = string.Empty;
            string lstrDeallocatedSections = string.Empty;
            string lstrAllocatedSections = string.Empty;
            string lstrError = string.Empty;
            bool lblnChkDeallocationections = true;
            try
            {
                GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                HyperLink lnkRole = (HyperLink)row.Cells[0].FindControl("lnkRole");
                Role objRole = new Role();
                if (e.CommandName.Equals("ALLOCATE"))
                {
                    HiddenField hinhSectionIds = (HiddenField)row.Cells[1].FindControl("hinhSectionIds");
                    HiddenField hinhExistingSectionIds = (HiddenField)row.Cells[1].FindControl("hinhExistingSectionIds");
                    lstrSectionList = hinhSectionIds.Value;
                    lstrRoleID = lnkRole.Text.ToString().Trim();
                    if (hinhExistingSectionIds.Value == hinhSectionIds.Value)
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_NOCHANGESMADEDOT"]) + "');</script>", false);
                    else
                    {
                        if (hinhExistingSectionIds.Value != hinhSectionIds.Value)
                        {
                            if (hinhExistingSectionIds.Value != string.Empty)
                            {
                                lstrDeallocatedSections = Common.GetComparedValue(hinhExistingSectionIds.Value, hinhSectionIds.Value, "DeAllocation");
                                if (lstrDeallocatedSections != string.Empty)
                                {
                                    lblnChkDeallocationections = objRole.UpdateFormAccess(strTrialName, lstrDeallocatedSections.ToString(), Convert.ToInt32(e.CommandArgument), "0", strLoginID, ref lstrError);
                                    if (!lblnChkDeallocationections)
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + lstrError + "');</script>", false);
                                    lblnresult = lblnChkDeallocationections;
                                }
                            }
                            if (lblnresult && lblnChkDeallocationections)
                            {
                                lstrAllocatedSections = Common.GetComparedValue(hinhExistingSectionIds.Value, hinhSectionIds.Value, "Allocation");
                                if (lstrAllocatedSections != string.Empty)
                                    lblnresult = objRole.UpdateFormAccess(strTrialName, lstrAllocatedSections.ToString(), Convert.ToInt32(e.CommandArgument), "1", strLoginID, ref lstrError);
                                if (!lblnresult)
                                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_ERRALLOCATINGSECTIONS"]) + ' ' + lstrError + "' );</script>", false);
                            }
                        }
                        if (lblnresult)
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_ALLOCATEDSUCCESS"]) + "');</script>", false);
                        GetRoleList(Convert.ToInt32(ViewState["intCurrentPage"]));
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }       

    }
}