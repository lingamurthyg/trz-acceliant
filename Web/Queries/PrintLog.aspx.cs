/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Queries
File Name : PrintLog.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the Print Log
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Jun-2013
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
    public partial class PrintLog : System.Web.UI.Page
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
        string lstrFilePath = string.Empty;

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
                    ViewState["SortExpression"] = "PRINTEDTIME ASC";
                    FilterList();
                    dbgPrintList.Attributes["SortExpression"] = "PRINTEDTIME ASC,";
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
                CTAdmin objCTAdmin = new CTAdmin();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                DelMethodWithParam delParam = new DelMethodWithParam(GetPrintLogList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                lstrFilePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir") + strTrialName + "\\PrintQueue\\";
                if (Convert.ToString(Request["PrintMode"]) != null)
                    ViewState["PrintMode"] = Convert.ToString(Request["PrintMode"]);
                //ViewState["PrintMode"] - X PrintLog, A- Print Draft Log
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
                string[] strarrResourceId = new string[7];
                strarrResourceId[0] = "RES_LBL_FILTER";
                strarrResourceId[1] = "RES_LBL_RESET";
                strarrResourceId[2] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                if (Convert.ToString(ViewState["PrintMode"]) == "X")
                    strarrResourceId[3] = "RES_PRNTQRYLOG_PAGE_HEADER";
                else
                    strarrResourceId[3] = "RES_PRNTQRYLOGDRFT_PAGE_HEADER";
                strarrResourceId[4] = "RES_LBL_ENTRIESFOUND";
                strarrResourceId[5] = "RES_PRNTQRYLOGDRFT_VIEWFILE";
                strarrResourceId[6] = "RES_MSG_FILTERNOSPECIALCHARS";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgPrintList.EmptyDataText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["PrintLog"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["EntriesFound"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_PRNTQRYLOGDRFT_VIEWFILE"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_PRNTQRYLOGDRFT_PRINTID", "RES_PRNTQRYLOGDRFT_PRINTBY", "RES_LNK_DATETIME", "RES_PRNTQRYLOGDRFT_NUMOFPAGES", "RES_PRNTQRYLOGDRFT_PRNTNAME", "RES_PRNTQRYLOGDRFT_PRNTMODE", "RES_PRNTQRYLOG_PRINTID", "RES_PRNTQRYLOGDRFT_VIEWFILE" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["RES_PRNTQRYLOGDRFT_PRINTID"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_PRNTQRYLOGDRFT_PRINTBY"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_DATETIME"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_PRNTQRYLOGDRFT_NUMOFPAGES"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_PRNTQRYLOGDRFT_PRNTNAME"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_PRNTQRYLOGDRFT_PRNTMODE"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_PRNTQRYLOG_PRINTID"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_PRNTQRYLOGDRFT_VIEWFILE"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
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
        Function Name : GetPrintLogList
        Description : This Method is used to get print log list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPrintLogList(int pIntCurrentPage)
        {
            DataTable dtblPrintLog = new DataTable();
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
                dtblPrintLog = objDBQuery.GetPrintLog(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                lblListHeading.Text = Convert.ToString(ViewState["PrintLog"]) + " (" + intTotalRecords.ToString() + ") ";
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgPrintList.DataSource = dtblPrintLog;
                dbgPrintList.DataBind();
                //if (Convert.ToString(ViewState["PrintMode"]) == "X")
                //    dbgPrintList.Columns[7].Visible = false;
                //else
                //    dbgPrintList.Columns[7].Visible = true;
            }
            catch (Exception ExGetUserList)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetUserList);
            }
            finally
            {
                dtblPrintLog.Dispose();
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
            strAdditionalWhereCondition = " WHERE upper(PRINTMODE) ";
            strAdditionalWhereCondition = strAdditionalWhereCondition + " like upper('" + Convert.ToString(ViewState["PrintMode"]) + "') ";
            GridViewRow gvRow = dbgPrintList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtPrintedBy = (TextBox)gvRow.Cells[1].FindControl("txtPrintedBy");
                TextBox txtNoofPages = (TextBox)gvRow.Cells[3].FindControl("txtNoofPages");
                TextBox txtPrintName = (TextBox)gvRow.Cells[4].FindControl("txtPrintName");
                txtPrintedBy.Text = string.Empty;
                txtNoofPages.Text = string.Empty;
                txtPrintName.Text = string.Empty;
                ViewState["txtPrintedBy"] = string.Empty;
                ViewState["txtNoofPages"] = string.Empty;
                ViewState["txtPrintName"] = string.Empty;
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetPrintLogList(1);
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
        private void FilterList()
        {
            strAdditionalWhereCondition = string.Empty;
            string strSearchText = string.Empty;
            string strStatus = string.Empty;
            strAdditionalWhereCondition = " WHERE upper(PRINTMODE) ";
            strAdditionalWhereCondition = strAdditionalWhereCondition + " like upper('" + Convert.ToString(ViewState["PrintMode"]) + "') ";
            try
            {
            GridViewRow gvRow = dbgPrintList.HeaderRow;
            if (gvRow != null)
            {

                //TextBox txtPrintID = (TextBox)gvRow.Cells[0].FindControl("txtPrintID");
                TextBox txtPrintedBy = (TextBox)gvRow.Cells[1].FindControl("txtPrintedBy");
                TextBox txtNoofPages = (TextBox)gvRow.Cells[3].FindControl("txtNoofPages");
                TextBox txtPrintName = (TextBox)gvRow.Cells[4].FindControl("txtPrintName");
                //TextBox txtPrintMode = (TextBox)gvRow.Cells[5].FindControl("txtPrintMode");

                if (txtPrintedBy.Text.Trim() != string.Empty)
                {
                    ViewState["txtPrintedBy"] = txtPrintedBy.Text.Trim();
                    strSearchText = txtPrintedBy.Text.Replace('*', '%');
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(PRINTEDBY) like upper('" + strSearchText + "') ";
                    else
                        strAdditionalWhereCondition = " WHERE upper(PRINTEDBY) like upper('" + strSearchText + "') ";
                }

                if (txtNoofPages.Text.Trim() != string.Empty)
                {
                    ViewState["txtNoofPages"] = txtNoofPages.Text.Trim();
                    strSearchText = txtNoofPages.Text.Replace('*', '%');
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(NOOFPAGES) like upper('" + strSearchText + "') ";
                    else
                        strAdditionalWhereCondition = " WHERE upper(NOOFPAGES) like upper('" + strSearchText + "') ";
                }

                if (txtPrintName.Text.Trim() != string.Empty)
                {
                    ViewState["txtPrintName"] = txtPrintName.Text.Trim();
                    strSearchText = txtPrintName.Text.Replace('*', '%');
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(PRINTNAME) like upper('" + strSearchText + "') ";
                    else
                        strAdditionalWhereCondition = " WHERE upper(PRINTNAME) like upper('" + strSearchText + "') ";
                }
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetPrintLogList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            }
            catch (Exception ExFilterList)
            {
                AccLogHandler.LogException(strTrialName, ExFilterList);
            }
        }
        protected void dbgPrintList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string lstrFileName = string.Empty;
            string lstrFileNamewithPath = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkPrintID = (LinkButton)e.Row.Cells[0].FindControl("lnkPrintID");
                    LinkButton lnkPrintedBy = (LinkButton)e.Row.Cells[1].FindControl("lnkPrintedBy");
                    LinkButton lnkPrintedDateTime = (LinkButton)e.Row.Cells[2].FindControl("lnkPrintedDateTime");
                    LinkButton lnkNoofPages = (LinkButton)e.Row.Cells[3].FindControl("lnkNoofPages");
                    LinkButton lnkPrintName = (LinkButton)e.Row.Cells[4].FindControl("lnkPrintName");
                    LinkButton lnkPrintMode = (LinkButton)e.Row.Cells[5].FindControl("lnkPrintMode");
                    Label lblPrintQueryID = (Label)e.Row.Cells[6].FindControl("lblPrintQueryID");
                    Label lblViewFile = (Label)e.Row.Cells[7].FindControl("lblViewFile");
                    
                    TextBox txtPrintedBy = (TextBox)e.Row.Cells[1].FindControl("txtPrintedBy");
                    TextBox txtNoofPages = (TextBox)e.Row.Cells[3].FindControl("txtNoofPages");
                    TextBox txtPrintName = (TextBox)e.Row.Cells[4].FindControl("txtPrintName");

                    lnkPrintID.Text = Convert.ToString(ViewState["RES_PRNTQRYLOGDRFT_PRINTID"]);
                    lnkPrintedBy.Text = Convert.ToString(ViewState["RES_PRNTQRYLOGDRFT_PRINTBY"]);
                    lnkPrintedDateTime.Text = Convert.ToString(ViewState["RES_LNK_DATETIME"]);
                    lnkNoofPages.Text = Convert.ToString(ViewState["RES_PRNTQRYLOGDRFT_NUMOFPAGES"]);
                    lnkPrintName.Text = Convert.ToString(ViewState["RES_PRNTQRYLOGDRFT_PRNTNAME"]);
                    lnkPrintMode.Text = Convert.ToString(ViewState["RES_PRNTQRYLOGDRFT_PRNTMODE"]);
                    lblPrintQueryID.Text = Convert.ToString(ViewState["RES_PRNTQRYLOG_PRINTID"]);
                    lblViewFile.Text = Convert.ToString(ViewState["RES_PRNTQRYLOGDRFT_VIEWFILE"]);
                    
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                    
                    txtPrintedBy.Text = Convert.ToString(ViewState["txtPrintedBy"]);
                    txtNoofPages.Text = Convert.ToString(ViewState["txtNoofPages"]);
                    txtPrintName.Text = Convert.ToString(ViewState["txtPrintName"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblPrintID = (Label)e.Row.Cells[0].FindControl("lblPrintID");
                    Label lblprintedBy = (Label)e.Row.Cells[1].FindControl("lblprintedBy");
                    Label lblPrintedDateTime = (Label)e.Row.Cells[2].FindControl("lblPrintedDateTime");
                    Label lblNoofPages = (Label)e.Row.Cells[3].FindControl("lblNoofPages");
                    Label lblPrintName = (Label)e.Row.Cells[4].FindControl("lblPrintName");
                    Label lblPrintMode = (Label)e.Row.Cells[5].FindControl("lblPrintMode");
                    ImageButton imbPrintQueryID = (ImageButton)e.Row.Cells[6].FindControl("imbPrintQueryID");
                    LinkButton lkbViewFile = (LinkButton)e.Row.Cells[7].FindControl("lkbViewFile");
                    lkbViewFile.Text = Convert.ToString(ViewState["RES_PRNTQRYLOGDRFT_VIEWFILE"]);

                    lblPrintID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PRINTID"));
                    lblprintedBy.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PRINTEDBY"));
                    lblPrintedDateTime.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PRINTEDDATETIME"));
                    lblNoofPages.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOOFPAGES"));
                    lblPrintName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PRINTNAME"));
                    lblPrintMode.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PRINTMODE"));
                    lstrFileName = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FILENAME"));
                    imbPrintQueryID.ImageUrl = "~/images/batchprintIcon.gif";
                    lstrFileNamewithPath = lstrFilePath + "\\" + lstrFileName;
                    if (strViewPermission=="1")
                        lkbViewFile.Attributes.Add("onclick", "return ShowPrintFile('../DownloadFile.aspx?FileAction=Save&FILENAME=" + Server.UrlEncode(lstrFileName) + "&FilePath=" + Server.UrlEncode(lstrFileNamewithPath) + "')");
                }
            }
            catch (Exception ExdbgPrintListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgPrintListRowDataBound);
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
            DisplaySortedData(GetSortExpression(dbgPrintList, e));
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
            GetPrintLogList(1);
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

        protected void dbgPrintList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string lstrPageSelected = "PrintDraftLog";
            if (Convert.ToString(ViewState["PrintMode"])=="X")
                lstrPageSelected = "PrintLog";

            if (e.CommandName == "ShowQueries")
            {
                Server.Transfer("PrintedQueryList.aspx?PRINTID=" + e.CommandArgument.ToString() + "&PrintMode=" + Convert.ToString(ViewState["PrintMode"]) + "&PageSelected="+lstrPageSelected);
            }
        }
    }
}