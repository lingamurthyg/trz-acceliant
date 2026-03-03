/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Queries
File Name : PrintedQueryList.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the Pritned Query List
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
    public partial class PrintedQueryList : System.Web.UI.Page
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
        public string strColor = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                Initialize();
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = "1";
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    ViewState["SortExpression"] = "SITEIDENTIFIER ASC";
                    FilterQueries();
                    dbgQueryList.Attributes["SortExpression"] = "SITEIDENTIFIER ASC,";
                }
                cmdPrint.Attributes.Add("onclick", "javascript:return fnPrint();");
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
                DelMethodWithParam delParam = new DelMethodWithParam(GetprintedQueryList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["PRINTID"]) != null)
                    ViewState["PRINTID"] = Convert.ToString(Request["PRINTID"]);
                if (Convert.ToString(Request["PrintMode"]) != null)
                    ViewState["PrintMode"] = Convert.ToString(Request["PrintMode"]);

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
                CTAdmin objAdmin = new CTAdmin();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources.Rows.Clear();
                string[] strarrResourceId = new string[7];
                strarrResourceId[0] = "RES_LBL_FILTER";
                strarrResourceId[1] = "RES_LBL_RESET";
                strarrResourceId[2] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[3] = "RES_LBL_PQRYLST_PAGE_HEADER";
                strarrResourceId[4] = "RES_LBL_ENTRIESFOUND";
                strarrResourceId[5] = "RES_LBL_PRINT";
                strarrResourceId[6] = "RES_BTN_BACKUPPERCASE";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgQueryList.EmptyDataText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["PrintLog"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["EntriesFound"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdPrint.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdBack.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_SITE", "RES_LBL_PQRYLST_NM", "RES_LBL_ID", "RES_LBL_INITIALS", "RES_MSG_QUERYID", "RES_LBL_STATUS", "RES_LBL_DESCRIPTION", "RES_LBL_DAYSOPEN" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["RES_LBL_SITE"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_PQRYLST_NM"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ID"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_INITIALS"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_QUERYID"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_STATUS"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DESCRIPTION"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DAYSOPEN"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                #endregion "Grid Header Localization"
                ViewState["InvestigatorVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "Investigator");
                ViewState["SubjectVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "Subject");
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
        private void GetprintedQueryList(int pIntCurrentPage)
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
                dtblQueries = objDBQuery.GetAllQueryList(strTrialName, Session["LoginID"].ToString(), ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                lblListHeading.Text = Convert.ToString(ViewState["PrintLog"]) + " (" + intTotalRecords.ToString() + ")";
                //lblEntriesFound.Text = Convert.ToString(ViewState["EntriesFound"]) + " : " + intTotalRecords.ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgQueryList.DataSource = dtblQueries;
                dbgQueryList.DataBind();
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
            GridViewRow gvRow = dbgQueryList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtPatientID = (TextBox)gvRow.Cells[2].FindControl("txtPatientID");
                TextBox txtInitials = (TextBox)gvRow.Cells[3].FindControl("txtInitials");
                TextBox txtQueryID = (TextBox)gvRow.Cells[4].FindControl("txtQueryID");
                txtPatientID.Text = string.Empty;
                txtInitials.Text = string.Empty;
                txtQueryID.Text = string.Empty;
                ViewState["txtPatientID"] = string.Empty;
                ViewState["txtInitials"] = string.Empty;
                ViewState["txtQueryID"] = string.Empty;
            }
            GetprintedQueryList(1);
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
        private void FilterQueries()
        {
            strAdditionalWhereCondition = string.Empty;
            try
            {
                GridViewRow gvRow = dbgQueryList.HeaderRow;
                DBQuery objDBQuery = new DBQuery();
                strAdditionalWhereCondition = " WHERE QUERYID IN (" + objDBQuery.GetPrintedQueryIds(strTrialName, Convert.ToInt32(ViewState["PRINTID"])) + ") ";
                if (gvRow != null)
                {
                    TextBox txtPatientID = (TextBox)gvRow.Cells[2].FindControl("txtPatientID");
                    TextBox txtInitials = (TextBox)gvRow.Cells[3].FindControl("txtInitials");
                    TextBox txtQueryID = (TextBox)gvRow.Cells[4].FindControl("txtQueryID");
                    string strSearchText = string.Empty;
                    string strStatus = string.Empty;

                    if (txtQueryID.Text.Trim() != string.Empty)
                    {
                        ViewState["txtQueryID"] = txtQueryID.Text.Trim();
                        strSearchText = txtQueryID.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND QUERYID = " + strSearchText;
                        else
                            strAdditionalWhereCondition = " WHERE QUERYID = " + strSearchText;
                    }

                    if (txtPatientID.Text.Trim() != string.Empty)
                    {
                        ViewState["txtPatientID"] = txtPatientID.Text.Trim();
                        strSearchText = txtPatientID.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(PATIENTID) like upper('" + strSearchText + "') ";
                        else
                            strAdditionalWhereCondition = " WHERE upper(PATIENTID) like upper('" + strSearchText + "') ";
                    }

                    if (txtInitials.Text.Trim() != string.Empty)
                    {
                        ViewState["txtInitials"] = txtInitials.Text.Trim();
                        strSearchText = txtInitials.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(SUBJECTINITIALS) like upper('" + strSearchText + "') ";
                        else
                            strAdditionalWhereCondition = " WHERE upper(SUBJECTINITIALS) like upper('" + strSearchText + "') ";
                    }
                }
                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                GetprintedQueryList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ExFilterQueries)
            {
                AccLogHandler.LogException(strTrialName, ExFilterQueries);
            }
            finally
            {
            }
        }
        protected void dbgQueryList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkSite = (LinkButton)e.Row.Cells[0].FindControl("lnkSite");
                    LinkButton lnkInvestigator = (LinkButton)e.Row.Cells[1].FindControl("lnkInvestigator");
                    LinkButton lnkPatientID = (LinkButton)e.Row.Cells[2].FindControl("lnkPatientID");
                    LinkButton lnkInitials = (LinkButton)e.Row.Cells[3].FindControl("lnkInitials");
                    LinkButton lnkQueryID = (LinkButton)e.Row.Cells[4].FindControl("lnkQueryID");
                    LinkButton lnkStatus = (LinkButton)e.Row.Cells[5].FindControl("lnkStatus");
                    LinkButton lnkDescription = (LinkButton)e.Row.Cells[6].FindControl("lnkDescription");
                    LinkButton lnkDaysOpen = (LinkButton)e.Row.Cells[7].FindControl("lnkDaysOpen");
                    TextBox txtPatientID = (TextBox)e.Row.Cells[2].FindControl("txtPatientID");
                    TextBox txtInitials = (TextBox)e.Row.Cells[3].FindControl("txtInitials");
                    TextBox txtQueryID = (TextBox)e.Row.Cells[4].FindControl("txtQueryID");

                    lnkSite.Text = Convert.ToString(ViewState["RES_LBL_SITE"]);
                    lnkInvestigator.Text = Convert.ToString(ViewState["InvestigatorVal"]) + " " + Convert.ToString(ViewState["RES_LBL_PQRYLST_NM"]);
                    lnkPatientID.Text = Convert.ToString(ViewState["SubjectVal"]) + " " + Convert.ToString(ViewState["RES_LBL_ID"]);
                    lnkInitials.Text = Convert.ToString(ViewState["RES_LBL_INITIALS"]);
                    lnkQueryID.Text = Convert.ToString(ViewState["RES_MSG_QUERYID"]);
                    lnkStatus.Text = Convert.ToString(ViewState["RES_LBL_STATUS"]);
                    lnkDescription.Text = Convert.ToString(ViewState["RES_LBL_DESCRIPTION"]);
                    lnkDaysOpen.Text = Convert.ToString(ViewState["RES_LBL_DAYSOPEN"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                    txtPatientID.Text =  Convert.ToString(ViewState["txtPatientID"]);
                    txtInitials.Text = Convert.ToString(ViewState["txtInitials"]);
                    txtQueryID.Text = Convert.ToString(ViewState["txtQueryID"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    
                    Label lblSite = (Label)e.Row.Cells[0].FindControl("lblSite");
                    Label lblInvestogator = (Label)e.Row.Cells[1].FindControl("lblInvestogator");
                    Label lblPatientID = (Label)e.Row.Cells[2].FindControl("lblPatientID");
                    Label lblInitials = (Label)e.Row.Cells[3].FindControl("lblInitials");
                    Label lblQueryId = (Label)e.Row.Cells[4].FindControl("lblQueryId");
                    HiddenField hinhQueryId = (HiddenField)e.Row.Cells[4].FindControl("hinhQueryId");
                    Image imgGlobalUpdate = (Image)e.Row.Cells[4].FindControl("imgGlobalUpdate");
                    HiddenField hinhStatusValue = (HiddenField)e.Row.Cells[5].FindControl("hinhStatusValue");
                    Label lblStatus = (Label)e.Row.Cells[5].FindControl("lblStatus");
                    Label lblDescription = (Label)e.Row.Cells[6].FindControl("lblDescription");
                    Label lblDaysOpen = (Label)e.Row.Cells[7].FindControl("lblDaysOpen");

                    hinhQueryId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYID"));
                    lblSite.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    lblInvestogator.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "INVNAME"));
                    lblQueryId.Text = hinhQueryId.Value;
                    lblPatientID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PATIENTID"));
                    lblInitials.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTINITIALS"));
                    hinhStatusValue.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));
                    if (hinhStatusValue.Value == "F")
                        lblStatus.Text = "Closed";
                    else
                        lblStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUSNAME"));
                    imgGlobalUpdate.Visible = false;
                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RULEID")) == "")
                    {
                        imgGlobalUpdate.Visible = true;
                        if (hinhStatusValue.Value == "S")
                            imgGlobalUpdate.ImageUrl = "~/images/icon_globalgray.png";
                        else
                            imgGlobalUpdate.ImageUrl = "~/images/icon_global.png";
                    }
                    lblDaysOpen.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DAYSOPEN"));
                    lblDescription.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYDESCRIPTION"));
                }
            }
            catch (Exception ExdbgQueryListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgQueryListRowDataBound);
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
            FilterQueries();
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
            DisplaySortedData(GetSortExpression(dbgQueryList, e));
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
            GetprintedQueryList(1);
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
            string[] sortColumns = pstrSortExpression.Split(',');
            for (int i = 0; i < dbgRow.Cells.Count; i++)
            {
                if (dbgRow.Cells[i].Controls.Count > 0 && dbgRow.Cells[i].Controls[0] is LinkButton)
                {
                    string sortOrder;
                    int sortOrderNo;
                    string column = ((LinkButton)dbgRow.Cells[i].Controls[0]).CommandArgument;
                    ((LinkButton)dbgRow.Cells[i].Controls[0]).CssClass = "LinkStyleBold";
                    SearchSortExpression(sortColumns, column, out sortOrder, out sortOrderNo);
                    if (sortOrderNo > 0)
                    {
                        if (sortOrder.Equals("ASC"))
                        {
                            System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                            imgUp.ImageUrl = "~/images/sortUp.gif";
                            dbgRow.Cells[i].Controls.Add(imgUp);
                        }
                        else if (sortOrder.Equals("DESC"))
                        {
                            System.Web.UI.WebControls.Image imgDown = new System.Web.UI.WebControls.Image();
                            imgDown.ImageUrl = "~/images/sortDown.gif";
                            dbgRow.Cells[i].Controls.Add(imgDown);
                        }
                    }
                }
            }
        }
        #endregion "Sorting Methods"

        protected void cmdBack_Click(object sender, EventArgs e)
        {
            string lstrPageSelected = string.Empty;
            if (Convert.ToString(ViewState["PrintMode"]) == "X")
                lstrPageSelected = "PrintLog";
            else
                lstrPageSelected = "PrintDraftLog";
            string lstrPath = "~/Queries/PrintLog.aspx?PrintMode=" + Convert.ToString(ViewState["PrintMode"]) + "&PageSelected=" + lstrPageSelected;
            Response.Redirect(lstrPath);
        }
    }
}