/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Reports
File Name : CreateReportList.aspx.cs
Type : User Interface 
Description : This class is used to Create Report
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 14-Nov-2012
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
using System.Text;
namespace Acceliant.Reports
{
    public partial class CreateReportList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);
        string strDefinitionSelected = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strLoginID = Session["LoginID"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                DelMethodWithParam delParam = new DelMethodWithParam(GetAllReportDefns);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
              
                if (!IsPostBack)
                {
                    Initialize();
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    if (strSearchValue != "")
                    {
                        strAdditionalWhereCondition = " where IsActive in (" + strSearchValue + ") ";
                        ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                    }
                    ViewState["SortExpression"] = "REPORTDEFNNAME ASC";
                    GetAllReportDefns(1);
                    dbgCreateReport.Attributes["SortExpression"] = "REPORTDEFNNAME ASC,";
                }
                       
                cmdOk.Attributes.Add("onclick", "javascript:return ClientCheck('" + dbgCreateReport.ClientID + "','" + ViewState["MsgSelectOneDefinition"].ToString() + "')");                
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(strTrialName, exPageLoad);
            }       
        }

        #region Initialize
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description   : This method is used to Initialize all the entry level variables and controls
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                DelMethodWithParam delParam = new DelMethodWithParam(GetAllReportDefns);
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
            }
            finally
            {
            }
        }
        #endregion

        #region Localization
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : This Method is used to assign localized text for controls and alerts
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
           
            try
            {
                string[] strarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_MSG_VAL_JSCRIPT_VALSPECCHAR",
                                                    "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_BTN_SUBMIT", "RES_LBL_CANCEL",
                                                    "RES_LBL_CHOOSEDEF", "RES_QRLEFTTOP_ALRT_INPFLTRVAL", "RES_MSG_SELECTEDEFNAME",
                                                    "RES_LBL_ADDREPORT", "RES_LBL_DEFLISTFOUND", "RES_LBL_FILTERS",
                                                    "RES_LBL_DESCRIPTIONCOLON","RES_LBL_DEFINITIONNAME",
                                                    "RES_LBL_DEFINITIONNAMESEARCHRESULT", "RES_LBL_WILDCARDSEARCHEX", "RES_LBL_ANASTERIK",
                                                    "RES_LBL_RETURNSDEFINITIONNAME","RES_LBL_DEFINITIONNAME", "RES_LBL_UPDSUBDTLS_DTLS","RES_MSG_FILTERNOSPECIALCHARS"
                                                  };
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrButtonResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdOk.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblChoose.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["MsgUserSearchNoSpecialChars"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                dbgCreateReport.EmptyDataText = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["MsgSelectOneDefinition"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["CreateReport"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["DefinitionFound"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["Filters"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["Description"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["REPORTDEFNAMELBL"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblReportSearchResult.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[15]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[16]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                dbgCreateReport.Columns[0].HeaderText = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                dbgCreateReport.Columns[0].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["REPORTDESCRIPTION"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                dbgCreateReport.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
            }
            catch(Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
            }
        }
        #endregion

        #region GetAllReportDefns
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetAllReportDefns
         Description   : This Method is used to get all Report Definitions
         Author        : R.SaravanaPerumal
         Arguments     : pIntCurrentPage
         Returns       : N/A
         --------------------------------------------------------------------------------------------------------------------------------
         */
        private void GetAllReportDefns(int pIntCurrentPage)
        {
            DataTable dtblReportDefn = null;
            string strResourceDesc = string.Empty;
            ReportManagement objReport = null;
            DBHelper objDBHelper = null;
            int intTotalRecords = 0;
            try
            {
                dtblReportDefn = new DataTable();
                objReport = new ReportManagement();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                objReport.GetAllReportDefns(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords, ref dtblReportDefn);
                lblReportListHeading.Text = ViewState["CreateReport"].ToString() + " ("+ intTotalRecords.ToString()+")";
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                objDBHelper = new DBHelper(strTrialName);
                dbgCreateReport.DataSource = dtblReportDefn;
                dbgCreateReport.DataBind();
            }
            catch (Exception ExGetAllReportDefns)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetAllReportDefns);
            }
            finally
            {
                if (objReport != null)
                {
                    objReport = null;
                }
                if (dtblReportDefn != null)
                {
                    dtblReportDefn.Dispose();
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion

        #region Reset
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Reset
        Description   : This Method is used to reset the selection
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Reset()
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            ViewState["REPORTNAME"] = string.Empty;
            GetAllReportDefns(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        #endregion

        #region ReportFilter
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ReportFilter
        Description   : This Method is used to filter the Report list
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ReportFilter()
        {
            strAdditionalWhereCondition = string.Empty;
            string strReportSearchText = string.Empty;
            string strStatus = string.Empty;
            GridViewRow gvRow = dbgCreateReport.HeaderRow;
            TextBox txtReportName = (TextBox)gvRow.Cells[1].FindControl("txtReportName");
            if (txtReportName.Text.Trim() != string.Empty)
            {
                strReportSearchText = txtReportName.Text.Replace('*', '%');
                strAdditionalWhereCondition = " AND UPPER(REPORTDEFNNAME) LIKE UPPER('" + strReportSearchText + "') ";
                ViewState["REPORTNAME"] = txtReportName.Text;
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetAllReportDefns(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }

        #endregion

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            ReportFilter();
        }
      
        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description   : This Method is used to sort the Report list
        Author        : R.SaravanaPerumal
        Arguments     : gridview, gridvieweventargs
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgCreateReport, e));
        }
        #endregion

        #region GetSortExpression
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description   : This Method is used to get sort expression for the Report list
        Author        : R.SaravanaPerumal
        Arguments     : gridview, gridvieweventargs
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSortExpression(GridView dbgView, GridViewSortEventArgs e)
        {
            string[] sortColumns = null;
            string sortAttribute = dbgView.Attributes["SortExpression"];
            if (sortAttribute != String.Empty)
            {
                sortColumns = sortAttribute.Split(",".ToCharArray());
            }
            if (sortAttribute.IndexOf(e.SortExpression) > 0 || sortAttribute.StartsWith(e.SortExpression))
                sortAttribute = ModifySortExpression(sortColumns, e.SortExpression);
            else
                sortAttribute = e.SortExpression + " ASC,";
            dbgView.Attributes["SortExpression"] = sortAttribute;
            return sortAttribute;
        }
        #endregion

        #region DisplaySortedData
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortedData
        Description   : This Method is used to display sorted data for the Report list
        Author        : R.SaravanaPerumal
        Arguments     : pstrSortExpressions
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            GetAllReportDefns(1);
        }
        #endregion

        #region ModifySortExpression

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description   : This Method is used to modify sorted expression for the Report list
        Author        : R.SaravanaPerumal
        Arguments     : string array sortColumns, pstrSortExpressions
        Returns       : string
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

        #endregion

        #region SearchSortExpression
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description   : This Method is used to Search in the sort expression
        Author        : R.SaravanaPerumal
        Arguments     : string array sortColumns, pstrSortColumn, pstrSortOrder, pintSortOrderNo
        Returns       : N/A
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

        #endregion

        #region DisplaySortOrderImages

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortOrderImages
        Description   : This Method is used to show sorted order image
        Author        : R.SaravanaPerumal
        Arguments     : pstrSortExpression, gridviewrow
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            string[] sortColumns = pstrSortExpression.Split(',');
            string strFlag = string.Empty;
            for (int i = 0; i < dbgRow.Cells.Count; i++)
            {
                LinkButton lnkReportName = (LinkButton)dbgRow.Cells[i].FindControl("lnkReportName");
                int indx = 0;
                strFlag = "0";
                foreach (Control ctrl in dbgRow.Cells[i].Controls)
                {
                    if (ctrl is LinkButton)
                    {
                        strFlag = "1";
                        break;
                    }
                    indx++;
                }

                if (strFlag == "1")
                {
                    if (dbgRow.Cells[i].Controls.Count > 0 && dbgRow.Cells[i].Controls[indx] is LinkButton)
                    {
                        string sortOrder;
                        int sortOrderNo;
                        string column = ((LinkButton)dbgRow.Cells[i].Controls[indx]).CommandArgument;
                        ((LinkButton)dbgRow.Cells[i].Controls[indx]).CssClass = "GridHeaderLink";
                        SearchSortExpression(sortColumns, column, out sortOrder, out sortOrderNo);
                        if (sortOrderNo > 0)
                        {
                            if (sortOrder.Equals("ASC"))
                            {
                                System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                                imgUp.ImageUrl = "~/images/SortUp.png";
                                dbgRow.Cells[i].Controls.AddAt(indx + 1, imgUp);
                            }
                            else if (sortOrder.Equals("DESC"))
                            {
                                System.Web.UI.WebControls.Image imgDown = new System.Web.UI.WebControls.Image();
                                imgDown.ImageUrl = "~/images/SortDown.png";
                                dbgRow.Cells[i].Controls.AddAt(indx + 1, imgDown);
                            }
                        }
                    }
                }
            }
        }
        #endregion 

        protected void dbgCreateReport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            string[] strarrFilterVal = null;
            string strFilterValues = string.Empty;
            StringBuilder strFilterVals = new StringBuilder();
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkReportName = (LinkButton)e.Row.Cells[1].FindControl("lnkReportName");
                    TextBox txtReportName = (TextBox)e.Row.Cells[1].FindControl("txtReportName");
                    Label lblReportDescription = (Label)e.Row.Cells[1].FindControl("lblReportDescription");
                    lnkReportName.Text = ViewState["REPORTDEFNAMELBL"].ToString();
                    txtReportName.Text = Convert.ToString(ViewState["REPORTNAME"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                    lblReportDescription.Text = ViewState["REPORTDESCRIPTION"].ToString();

                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    Label lblDefinitionName = (Label)e.Row.Cells[0].FindControl("lblDefinitionName");
                    Label lblDescription = (Label)e.Row.Cells[1].FindControl("lblDescription");
                    Label lblFilters = (Label)e.Row.Cells[1].FindControl("lblFilters");
                    Label lblFilterValues = (Label)e.Row.Cells[1].FindControl("lblFilterValues");
                    Label lblDescriptionValues = (Label)e.Row.Cells[1].FindControl("lblDescriptionValues");
                    BulletedList bltFilterValues = (BulletedList)e.Row.Cells[1].FindControl("bltFilterValues");
                    HiddenField hinhReportDefID = (HiddenField)e.Row.Cells[1].FindControl("hinhReportDefID");

                    lblDefinitionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTDEFNNAME"));
                    lblFilters.Text = ViewState["Filters"].ToString();
                    lblDescription.Text = ViewState["Description"].ToString();
                    lblDescriptionValues.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTDEFNNAME"));
                    strFilterValues = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTDTLSNAMES"));
                    hinhReportDefID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTDEFNID"));

                    if (strFilterValues.IndexOf(',') > 0)
                    {
                        strarrFilterVal = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTDTLSNAMES")).Split(',');
                        for (int i = 0; i < strarrFilterVal.Length; i++)
                        {
                            bltFilterValues.Items.Add(strarrFilterVal[i].ToString());
                        }
                    }
                    else
                    {
                        if (strFilterValues != string.Empty)
                            bltFilterValues.Items.Add(strFilterValues.ToString());
                    }
                   
                }
            }
            catch (Exception exdbgRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, exdbgRowDataBound);
            }
           
        }

        protected void cmdOk_Click(object sender, EventArgs e)
        {
            string strDefinName = string.Empty;
            int intReportID = 0;
            for (int count = 0; count < dbgCreateReport.Rows.Count; count++)
            {
                if (((RadioButton)dbgCreateReport.Rows[count].FindControl("radSelectDefns")).Checked == true)
                {
                    Label lblDef = ((Label)dbgCreateReport.Rows[count].FindControl("lblDefinitionName"));
                    strDefinName = lblDef.Text;
                    HiddenField hinhReportID = ((HiddenField)dbgCreateReport.Rows[count].FindControl("hinhReportDefID"));
                    intReportID = Convert.ToInt32(hinhReportID.Value);
                }
                  
            }
            Server.Transfer("CreateUpdateReport.aspx?ReportName=" + strDefinName.ToString() + "&ReportID=" + intReportID + "&FromPage=Create&PageSelected=CreateReport");
        }

        protected void dbgCreateReport_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "definitionName")
            {
                strDefinitionSelected =  e.CommandArgument.ToString();
            }
       }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("ReportList.aspx?PageSelected=ReportList");
        }
  }
}