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
    public partial class FaxLog : System.Web.UI.Page
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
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
                    ViewState["SortExpression"] = "FAXLOGID ASC";
                    Filters();
                    dbgFaxLog.Attributes["SortExpression"] = "FAXLOGID ASC,";
                }
            }
            catch (Exception ExPageLoadUserList)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoadUserList);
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
                DelMethodWithParam delParam = new DelMethodWithParam(GetFaxLogList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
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
                string[] strarrResourceId = new string[12];
                strarrResourceId[0] = "RES_LBL_FILTER";
                strarrResourceId[1] = "RES_LBL_RESET";
                strarrResourceId[2] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[3] = "RES_LBL_FAXLOG_PAGE_TITLE";
                strarrResourceId[4] = "RES_LBL_ENTRIESFOUND";
                strarrResourceId[5] = "RES_LBL_PRINT";
                strarrResourceId[6] = "RES_BTN_BACKUPPERCASE";
                strarrResourceId[7] = "RES_LNK_ALL";
                strarrResourceId[8] = "RES_LBL_FAXSELECTEDQUERIES";
                strarrResourceId[9] = "RES_LBL_FAXALLQUERIES";
                strarrResourceId[10] = "RES_LBL_FAXSITEBASED";
                strarrResourceId[11] = "RES_LBL_FAXSUBJECTBASED";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgFaxLog.EmptyDataText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["FaxLog"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["EntriesFound"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_ALL"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_FAXSELECTEDQUERIES"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_FAXALLQUERIES"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_FAXSITEBASED"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_FAXSUBJECTBASED"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LNK_FAXLOG_FAXID", "RES_LNK_FAXLOG_FAXSENT", "RES_LNK_FAXLOG_DATETIME", "RES_LNK_FAXLOG_FAXTYPE", "RES_LNK_FAXLOG_FAXQRIES" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["RES_LNK_FAXLOG_FAXID"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_FAXLOG_FAXSENT"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_FAXLOG_DATETIME"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_FAXLOG_FAXTYPE"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_FAXLOG_FAXQRIES"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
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
        private void GetFaxLogList(int pIntCurrentPage)
        {
            DataTable dtblQueries = new DataTable();
            string strResourceDesc = string.Empty;
            int intStartNum = 0;
            int intEndNum = 0;
            try
            {
                double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
                GlobalizationManager objGlobalization = new GlobalizationManager();
                DBQuery objDBQuery = new DBQuery();
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblQueries = objDBQuery.GetFaxLog(strTrialName, strLoginID, pdbltzdiff.ToString(), ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);             
                lblListHeading.Text = Convert.ToString(ViewState["FaxLog"]) + " (" + intTotalRecords.ToString() + ")";
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgFaxLog.DataSource = dtblQueries;
                dbgFaxLog.DataBind();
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
            GridViewRow gvRow = dbgFaxLog.HeaderRow;
            if (gvRow != null)
            {
                ViewState["txtFaxedDateTime"] = string.Empty;
                ViewState["cboFaxType"] = string.Empty;
            }
            GetFaxLogList(1);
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
        private void Filters()
        {
            strAdditionalWhereCondition = string.Empty;
            try
            {
                GridViewRow gvRow = dbgFaxLog.HeaderRow;
                DBQuery objDBQuery = new DBQuery();
                if (gvRow != null)
                {
                    TextBox txtFaxedDateTime = (TextBox)gvRow.Cells[1].FindControl("txtFaxedDateTime");
                    DropDownList cboFaxType = (DropDownList)gvRow.Cells[2].FindControl("cboFaxType");
                    string strSearchText = string.Empty;
                    string strFaxType = string.Empty;
                    if (txtFaxedDateTime.Text.Trim() != string.Empty)
                    {
                        ViewState["txtFaxedDateTime"] = txtFaxedDateTime.Text.Trim();
                        strSearchText = txtFaxedDateTime.Text.Replace('*', '%');
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND SUBSTR(FAXEDDATETIME,0,11) = " + strSearchText;
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND SUBSTRING(FAXEDDATETIME,0,11) = '" + strSearchText + "'";                       
                    }
                    if (cboFaxType.SelectedValue != "0")
                    {
                        ViewState["cboFaxType"] = cboFaxType.SelectedValue;
                        strSearchText = cboFaxType.SelectedValue;
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND FAXTYPE = " + strSearchText;
                    }
                }            
                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                GetFaxLogList(1);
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
        protected void dbgFaxLog_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkFaxLogID = (LinkButton)e.Row.Cells[0].FindControl("lnkFaxLogID");
                    LinkButton lnkFaxedDateTime = (LinkButton)e.Row.Cells[1].FindControl("lnkFaxedDateTime");
                    LinkButton lnkFaxType = (LinkButton)e.Row.Cells[2].FindControl("lnkFaxType");
                    LinkButton lnkFaxedQueries = (LinkButton)e.Row.Cells[3].FindControl("lnkFaxedQueries");

                    TextBox txtFaxedDateTime = (TextBox)e.Row.Cells[1].FindControl("txtFaxedDateTime");
                    DropDownList cboFaxType = (DropDownList)e.Row.Cells[2].FindControl("cboFaxType");

                    cboFaxType.Items[0].Text = Convert.ToString(ViewState["RES_LNK_ALL"]);
                    cboFaxType.Items[1].Text = Convert.ToString(ViewState["RES_LBL_FAXSELECTEDQUERIES"]);
                    cboFaxType.Items[2].Text = Convert.ToString(ViewState["RES_LBL_FAXALLQUERIES"]);
                    cboFaxType.Items[3].Text = Convert.ToString(ViewState["RES_LBL_FAXSITEBASED"]);
                    cboFaxType.Items[4].Text = Convert.ToString(ViewState["RES_LBL_FAXSUBJECTBASED"]);

                    lnkFaxLogID.Text = Convert.ToString(ViewState["RES_LNK_FAXLOG_FAXID"]);
                    lnkFaxedDateTime.Text = Convert.ToString(ViewState["RES_LNK_FAXLOG_DATETIME"]);
                    lnkFaxType.Text = Convert.ToString(ViewState["RES_LNK_FAXLOG_FAXTYPE"]);
                    lnkFaxedQueries.Text = Convert.ToString(ViewState["RES_LNK_FAXLOG_FAXQRIES"]);

                    txtFaxedDateTime.Text = Convert.ToString(ViewState["txtFaxedDateTime"]);
                    cboFaxType.SelectedValue = Convert.ToString(ViewState["cboFaxType"]);
                    txtFaxedDateTime.Attributes.Add("readonly", "readonly");
                    Image imgCal = (Image)e.Row.Cells[1].FindControl("imgCal");
                    imgCal.Attributes.Add("onmouseover", "javascript:return fnInitCalendar(this, '" + txtFaxedDateTime.ClientID + "', 'style=instance=single,close=true', '5')");


                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    string lstrFaxType = string.Empty;    
                    Label lblFaxLogID = (Label)e.Row.Cells[0].FindControl("lblFaxLogID");
                    Label lblFaxedDateTime = (Label)e.Row.Cells[1].FindControl("lblFaxedDateTime");
                    Label lblFaxType = (Label)e.Row.Cells[2].FindControl("lblFaxType");
                    Label lblFaxedQueries = (Label)e.Row.Cells[3].FindControl("lblFaxedQueries");

                    lblFaxLogID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FAXLOGID"));
                    lblFaxedDateTime.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FAXEDDATETIME"));
                    lstrFaxType = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FAXEDBY"));
                    switch (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FAXEDBY")))
                    {
                        case "1":
                            lstrFaxType = Convert.ToString(ViewState["RES_LBL_FAXSELECTEDQUERIES"]);
                            break;
                        case "2":
                            lstrFaxType = Convert.ToString(ViewState["RES_LBL_FAXALLQUERIES"]);
                            break;
                        case "3":
                            lstrFaxType = Convert.ToString(ViewState["RES_LBL_FAXSITEBASED"]);
                            break;
                        case "4":
                            lstrFaxType = Convert.ToString(ViewState["RES_LBL_FAXSUBJECTBASED"]);
                            break;
                    }
                    lblFaxType.Text = lstrFaxType;
                    lblFaxedQueries.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FAXEDQUERIES"));
                }
            }
            catch (Exception ExdbgFaxLogRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgFaxLogRowDataBound);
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
            Filters();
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
            DisplaySortedData(GetSortExpression(dbgFaxLog, e));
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
            GetFaxLogList(1);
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
            Response.Redirect("~/Queries/PrintLog.aspx?PrintMode=" + Convert.ToString(ViewState["PrintMode"]) + "&PageSelected=" + lstrPageSelected);
        }
    }
}