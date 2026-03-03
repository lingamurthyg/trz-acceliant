/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Queries
File Name : GlobalUpdateList.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the Global Update List
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 17-Jun-2013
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
namespace Acceliant.Queries
{
    public partial class GlobalUpdateList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        string strAdditionalWhereCondition = string.Empty;
        private int intTotalRecords = 0;
        delegate void DelMethodWithParam(int strParam);
        string strViewPermission = string.Empty;
        string strPrintPermission = string.Empty;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                Initialize();
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = "1";
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    ViewState["SortExpression"] = "GLOBALUPDATEID ASC";
                    FilterList();
                    dbgGlobalUpdateList.Attributes["SortExpression"] = "GLOBALUPDATEID ASC,";
                }               
            }
            catch (Exception ExPageLoadUserList)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoadUserList);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description : This Method is used to get permission for the users
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            DataTable dtblRole = new DataTable();
            int intRoleId = 0;
            //2000	1	View queries.
            //2001	2	Raise queries.  
            //2002	3	Review automatic queries
            //2003	4	Print queries.
            //2004	5	Close queries.  
            //2005	6	Answer queries.  
            //2006	7	Approve queries.  
            //2007	8	Commit queries.  
            //2008	9	Add Comments to Queries.  
            //2009	10	Query Requires QC .  
            //2010	11	Final QC.  
            //2011	12	Change Printed Status 
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2000,2003");
                if (dtblRole.Rows.Count > 0)
                {
                    strViewPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strPrintPermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    ViewState["ViewPermission"] = strViewPermission;
                    ViewState["PrintPermission"] = strPrintPermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                dtblRole.Dispose();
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
                DelMethodWithParam delParam = new DelMethodWithParam(GetGlobalUpdateList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["PRINTID"]) != null)
                    ViewState["PRINTID"] = Convert.ToString(Request["PRINTID"]);

                if (Convert.ToString(ViewState["ViewPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strViewPermission = ViewState["ViewPermission"].ToString();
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
            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources.Rows.Clear();
                string[] strarrResourceId = new string[12];
                strarrResourceId[0] = "RES_LBL_FILTER";
                strarrResourceId[1] = "RES_LBL_RESET";
                strarrResourceId[2] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[3] = "RES_LBL_GLBUPDTLST_HEADER";
                strarrResourceId[4] = "RES_LBL_ENTRIESFOUND";
                strarrResourceId[5] = "RES_LBL_ALL";
                strarrResourceId[6] = "RES_LBL_CRFGLBLIST_INPROG";
                strarrResourceId[7] = "RES_LBL_COMPLETED";
                strarrResourceId[8] = "RES_LBL_CRFGLBLIST_RVRSD";
                strarrResourceId[9] = "RES_CBO_GLBUPDTLST_CLSD";
                strarrResourceId[10] = "RES_MSG_CRFGLBLIST_MISC";
                strarrResourceId[11] = "RES_MSG_FILTERNOSPECIALCHARS";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgGlobalUpdateList.EmptyDataText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["List"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["EntriesFound"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ALL"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_CRFGLBLIST_INPROG"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_COMPLETED"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_CRFGLBLIST_RVRSD"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_CBO_GLBUPDTLST_CLSD"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_CRFGLBLIST_MISC"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_ID", "RES_LBL_QUERYHIST_USR", "RES_LNK_DATETIME", "RES_LBL_SITES", "RES_LBL_STATUS", "RES_LBL_DESCRIPTION" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["RES_LBL_ID"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_QUERYHIST_USR"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_DATETIME"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SITES"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_STATUS"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DESCRIPTION"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                #endregion "Grid Header Localization"
            }
            catch(Exception ExLocalization)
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
        Function Name : GetprintedQueryList
        Description : This Method is used to get pritned query list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetGlobalUpdateList(int pIntCurrentPage)
        {
            DataTable dtblQueries = new DataTable();
            string strResourceDesc = string.Empty;
            int intStartNum = 0;
            int intEndNum = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                DBQuery objDBQuery = new DBQuery();
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblQueries = objDBQuery.GetGlobalUpdateList(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords, Convert.ToString(Session["TimeDiffGMT"]));
                lblListHeading.Text = Convert.ToString(ViewState["List"]) + " (" + intTotalRecords.ToString() + ") ";
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgGlobalUpdateList.DataSource = dtblQueries;
                dbgGlobalUpdateList.DataBind();
            }
            catch (Exception ExGetUserList)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetUserList);
            }
            finally
            {
                dtblQueries.Dispose();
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
            GridViewRow gvRow = dbgGlobalUpdateList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtGlobalUpdateID = (TextBox)gvRow.Cells[0].FindControl("txtGlobalUpdateID");
                TextBox txtLoginID = (TextBox)gvRow.Cells[1].FindControl("txtLoginID");
                DropDownList cboStatus = (DropDownList)gvRow.Cells[4].FindControl("cboStatus");
                txtGlobalUpdateID.Text = string.Empty;
                txtLoginID.Text = string.Empty;
                cboStatus.SelectedIndex = -1;
                ViewState["txtGlobalUpdateID"] = string.Empty;
                ViewState["txtLoginID"] = string.Empty;
                ViewState["SelectedStatus"] = string.Empty;
            }
            GetGlobalUpdateList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterQueries
        Description : This Method is used to filter the Query list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterList()
        {
            strAdditionalWhereCondition = string.Empty;
            try
            {
                GridViewRow gvRow = dbgGlobalUpdateList.HeaderRow;
                if (gvRow != null)
                {
                    TextBox txtGlobalUpdateID = (TextBox)gvRow.Cells[0].FindControl("txtGlobalUpdateID");
                    TextBox txtLoginID = (TextBox)gvRow.Cells[1].FindControl("txtLoginID");
                    DropDownList cboStatus = (DropDownList)gvRow.Cells[4].FindControl("cboStatus");
                    string strSearchText = string.Empty;
                    string strStatus = string.Empty;
                    
                    if (txtGlobalUpdateID.Text.Trim() != string.Empty)
                    {
                        ViewState["txtGlobalUpdateID"] = txtGlobalUpdateID.Text.Trim();
                        strSearchText = txtGlobalUpdateID.Text.Trim().Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(GLOBALUPDATEID) like upper('" + strSearchText + "') ";
                        else
                            strAdditionalWhereCondition = " WHERE upper(GLOBALUPDATEID) like upper('" + strSearchText + "') ";
                    }

                    if (txtLoginID.Text.Trim() != string.Empty)
                    {
                        ViewState["txtLoginID"] = txtLoginID.Text.Trim();
                        strSearchText = txtLoginID.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(LOGINID) like upper('" + strSearchText + "') ";
                        else
                            strAdditionalWhereCondition = " WHERE upper(LOGINID) like upper('" + strSearchText + "') ";
                    }
                    ViewState["SelectedStatus"] = cboStatus.SelectedValue;
                    if (cboStatus.SelectedIndex > 0)
                    {
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND STATUS = '" + cboStatus.SelectedValue + "' ";
                        else
                            strAdditionalWhereCondition = " WHERE STATUS = '" + cboStatus.SelectedValue + "' ";
                    }
                }
                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                GetGlobalUpdateList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ExFilterQueries)
            {
                AccLogHandler.LogException(strTrialName, ExFilterQueries);
            }
        }
        protected void dbgGlobalUpdateList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                DBHelper objDBHelper = new DBHelper(strTrialName);
                User objUser = new User();
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lkbGlobalUpdateID = (LinkButton)e.Row.Cells[0].FindControl("lkbGlobalUpdateID");
                    LinkButton lkbLoginID = (LinkButton)e.Row.Cells[1].FindControl("lkbLoginID");
                    LinkButton lkbUpdateDateTime = (LinkButton)e.Row.Cells[2].FindControl("lkbUpdateDateTime");
                    LinkButton lkbSites = (LinkButton)e.Row.Cells[3].FindControl("lkbSites");
                    DropDownList cboStatus = (DropDownList)e.Row.Cells[4].FindControl("cboStatus");
                    LinkButton lkbStatus = (LinkButton)e.Row.Cells[4].FindControl("lkbStatus");
                    LinkButton lkbDescription = (LinkButton)e.Row.Cells[5].FindControl("lkbDescription");
                    TextBox txtGlobalUpdateID = (TextBox)e.Row.Cells[0].FindControl("txtGlobalUpdateID");
                    TextBox txtLoginID = (TextBox)e.Row.Cells[1].FindControl("txtLoginID");

                    lkbGlobalUpdateID.Text = Convert.ToString(ViewState["RES_LBL_ID"]);
                    lkbLoginID.Text = Convert.ToString(ViewState["RES_LBL_QUERYHIST_USR"]);
                    lkbUpdateDateTime.Text = Convert.ToString(ViewState["RES_LNK_DATETIME"]);
                    lkbSites.Text = Convert.ToString(ViewState["RES_LBL_SITES"]);
                    lkbStatus.Text = Convert.ToString(ViewState["RES_LBL_STATUS"]);
                    lkbDescription.Text = Convert.ToString(ViewState["RES_LBL_DESCRIPTION"]);
                    cboStatus.Items.Clear();
                    ListItem liAll = new ListItem(ViewState["RES_LBL_ALL"].ToString(),"ALL");
                    ListItem liInProgress = new ListItem(ViewState["RES_LBL_CRFGLBLIST_INPROG"].ToString(), "InProgress");
                    ListItem liCompleted = new ListItem(ViewState["RES_LBL_COMPLETED"].ToString(), "Completed");
                    ListItem liReversed = new ListItem(ViewState["RES_LBL_CRFGLBLIST_RVRSD"].ToString(), "Reversed");
                    ListItem liClosed = new ListItem(ViewState["RES_CBO_GLBUPDTLST_CLSD"].ToString(), "Closed");
                    cboStatus.Items.Add(liAll);
                    cboStatus.Items.Add(liInProgress);
                    cboStatus.Items.Add(liCompleted);
                    cboStatus.Items.Add(liReversed);
                    cboStatus.Items.Add(liClosed);
                    cboStatus.SelectedValue = Convert.ToString(ViewState["SelectedStatus"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                    txtGlobalUpdateID.Text = Convert.ToString(ViewState["txtGlobalUpdateID"]);
                    txtLoginID.Text = Convert.ToString(ViewState["txtLoginID"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    HiddenField hinhGlobalUpdateID = (HiddenField)e.Row.Cells[0].FindControl("hinhGlobalUpdateID");
                    LinkButton lkbGlobalUpdateDetail = (LinkButton)e.Row.Cells[0].FindControl("lkbGlobalUpdateDetail");
                    Label lblLoginID = (Label)e.Row.Cells[1].FindControl("lblLoginID");
                    Label lblUpdateDateTime = (Label)e.Row.Cells[2].FindControl("lblUpdateDateTime");
                    Label lblSites = (Label)e.Row.Cells[3].FindControl("lblSites");
                    Label lblStatus = (Label)e.Row.Cells[4].FindControl("lblStatus");
                    Label lblDescription = (Label)e.Row.Cells[5].FindControl("lblDescription");
                    ImageButton imbUndo = (ImageButton)e.Row.Cells[6].FindControl("imbUndo");

                    hinhGlobalUpdateID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "GLOBALUPDATEID"));
                    lkbGlobalUpdateDetail.Text = hinhGlobalUpdateID.Value;
                    lkbGlobalUpdateDetail.Attributes.Add("onclick", "javascript:return UpdateDetail('../Queries/GlobalUpdateDetail.aspx?PageType=D&GLOBALUPDATEID=" + hinhGlobalUpdateID.Value.Trim() + "')");
                    lblLoginID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME")) + " (" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID")) + ")";
                    lblUpdateDateTime.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "UPDATEDDATETIME"));
                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ALLORSOMESITES")) == "S")
                        lblSites.Text = Convert.ToString(ViewState["RES_MSG_CRFGLBLIST_MISC"]);
                    else
                        lblSites.Text = Convert.ToString(ViewState["RES_LBL_ALL"]);
                    lblStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));
                    lblDescription.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DESCRIPTION"));
                    
                    imbUndo.Attributes.Add("onclick", "javascript:return UpdateDetail('GlobalUpdateDetail.aspx?PageType=U&GLOBALUPDATEID=" + hinhGlobalUpdateID.Value.Trim() + "')");

                    if (lblStatus.Text != "Reversed" && lblStatus.Text != "Closed")
                    {
                        imbUndo.Visible = true;
                        imbUndo.ImageUrl = "~/images/undo.png";
                    }
                    else
                        imbUndo.Visible = false;
                }
            }
            catch (Exception ExdbgGlobalUpdateListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgGlobalUpdateListRowDataBound);
            }
            finally
            {
            }
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            FilterList();
        }
        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the user list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgGlobalUpdateList, e));
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the user list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSortExpression(GridView dbgView, GridViewSortEventArgs e)
        {
            string[] sortColumns = null;
            string sortAttribute = dbgView.Attributes["SortExpression"];
            //Check to See if we have an existing Sort Order already in the Grid.	
            //If so get the Sort Columns into an array
            if (sortAttribute != String.Empty)
            {
                sortColumns = sortAttribute.Split(",".ToCharArray());
            }
            //if User clicked on the columns in the existing sort sequence.
            //Toggle the sort order or remove the column from sort appropriately
            if (sortAttribute.IndexOf(e.SortExpression) > 0 || sortAttribute.StartsWith(e.SortExpression))
                sortAttribute = ModifySortExpression(sortColumns, e.SortExpression);
            else
                sortAttribute = e.SortExpression + " ASC,";
            dbgView.Attributes["SortExpression"] = sortAttribute;
            return sortAttribute;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortedData
        Description : This Method is used to display sorted data for the user list
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpressions
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            GetGlobalUpdateList(1);
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the user list
        Author : GOWRISHANKAR S
        Arguments : string array sortColumns, pstrSortExpressions
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string ModifySortExpression(string[] sortColumns, string pstrSortExpressions)
        {
            string ascSortExpression = String.Concat(pstrSortExpressions, " ASC");
            string descSortExpression = String.Concat(pstrSortExpressions, " DESC");
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (ascSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = descSortExpression;
                else if (descSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = ascSortExpression;
            }
            return String.Join(",", sortColumns).Replace(",,", ",").TrimStart(",".ToCharArray());
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description : This Method is used to Search in the sort expression
        Author : GOWRISHANKAR S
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
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            try
            {
                CoreLibrary.Common objCommon = new Common();
                objCommon.DisplaySortOrderImages(pstrSortExpression, dbgRow);
            }
            catch (Exception ExDisplaySortOrderImages)
            {
                AccLogHandler.LogMessage(strTrialName, ExDisplaySortOrderImages.ToString());
            }
        }
        #endregion "Sorting Methods"
    }
}