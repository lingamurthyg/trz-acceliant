/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Reports
File Name : ReportDefinition.aspx.cs
Type : User Interface 
Description : This class is used to display the Report Definitions
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 19-Nov-2012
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
using Acceliant.EventHandler;


namespace Acceliant.Reports
{
    public partial class ReportDefinitions : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        string strDeletePermission = string.Empty;
        int intCurrentPage = 1;
        public string strMsgUserSearchNoSpecialChars = string.Empty;
        delegate void DelMethodWithParam(int strParam);
      
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
            {
                Session["Theme"] = "Default";
            }
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                DelMethodWithParam delParam = new DelMethodWithParam(GetAllReportDefns);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (!IsPostBack)
                {
                    Initialize();
                    if (Convert.ToString(ViewState["DeletePermission"]) == string.Empty)
                        GetPermissions();
                    else
                    {
                        strDeletePermission = ViewState["DeletePermission"].ToString();
                    }
                    if (strDeletePermission == "1")
                    {
                       cmdDelete.Visible = true;
                    }
                    else
                    {
                       cmdDelete.Visible = false;
                    }
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    if (strSearchValue != "")
                    {
                        ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                    }
                    ViewState["SortExpression"] = "REPORTDEFNNAME ASC";
                    GetAllReportDefns(1);
                    dbgReportDefnList.Attributes["SortExpression"] = "REPORTDEFNNAME ASC,";
                }
                cmdDelete.Attributes.Add("onclick", "javascript:return ClientCheck('" + dbgReportDefnList.ClientID + "','" + ViewState["strMsgCheckBox"].ToString() + "')");              
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(strTrialName, exPageLoad);
            }
        }

        #region GetPermissions
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description   : This Method is used to get permission for the users to view reports
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            int intRoleId = 0;
            Role objRole = null;
            try
            {
                dtblRole = new DataTable();
                objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2408");
                if (dtblRole.Rows.Count > 0)
                {
                    strDeletePermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["DeletePermission"] = strDeletePermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (objRole != null)
                {
                    objRole = null;
                }
                if (dtblRole != null)
                {
                    dtblRole.Dispose();
                }
            }
        }
        #endregion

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
                string[] strarrResourceId = new string[22];
                strarrResourceId[0] = "RES_LBL_DEFINITIONNAMESEARCHRESULT";
                strarrResourceId[1] = "RES_LBL_WILDCARDSEARCHEX";
                strarrResourceId[2] = "RES_LBL_ANASTERIK";
                strarrResourceId[3] = "RES_LBL_RETURNSDEFINITIONNAME";
                strarrResourceId[4] = "RES_LBL_DEFINITIONNAME";
                strarrResourceId[5] = "RES_LBL_UPDSUBDTLS_DTLS";
                strarrResourceId[6] = "RES_LBL_FILTER";
                strarrResourceId[7] = "RES_LBL_RESET";

                strarrResourceId[8] = "RES_MSG_VAL_JSCRIPT_VALSPECCHAR";
                strarrResourceId[9] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[10] = "RES_BTN_IMPORTDEFINITION";
                strarrResourceId[11] = "RES_BTN_CRFUPLOAD";
                strarrResourceId[12] = "RES_BTN_DELETE";
                strarrResourceId[13] = "RES_MSG_SELECTALEASTONEDEFTODEL";
                strarrResourceId[14] = "RES_QRLEFTTOP_ALRT_INPFLTRVAL";
                strarrResourceId[15] = "RES_LBL_DEFLISTFOUND";
                strarrResourceId[16] = "RES_LBL_DEFINITIONLIST";
                strarrResourceId[17] = "RES_LBL_FILTERS";
                strarrResourceId[18] = "RES_LBL_DESCRIPTIONCOLON";
                strarrResourceId[19] = "RES_LBL_DEFINITIONNAME";
                strarrResourceId[20] = "RES_MSG_DELETEDEFCONFIRMATION";
                strarrResourceId[21] = "RES_MSG_FILTERNOSPECIALCHARS";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblReportSearchResult.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblReportSearchResult.Text.Trim();
                dbgReportDefnList.Columns[1].HeaderText = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                dbgReportDefnList.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["REPORTDESCRIPTION"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                dbgReportDefnList.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                cmdFilter.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdDelete.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["MsgUserSearchNoSpecialChars"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                dbgReportDefnList.EmptyDataText = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["strMsgCheckBox"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["DefinitionFound"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["DefinitionList"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["Filters"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["Description"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                ViewState["REPORTDEFNAMELBL"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                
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
        Description   : This Method is used to get group list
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
                lblReportListHeading.Text = ViewState["DefinitionList"].ToString() + " ("+ intTotalRecords.ToString()+")";
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgReportDefnList.DataSource = dtblReportDefn;
                dbgReportDefnList.DataBind();
            }
            catch (Exception exGetAllReportDefns)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, exGetAllReportDefns);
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

        #region FilterReports

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterReports
        Description   : This Method is used to filter the Report Definition List
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterReports()
        {
            try
            {
                strAdditionalWhereCondition = string.Empty;
                string strReportSearchText = string.Empty;
                string strStatus = string.Empty;
                GridViewRow gvRow = dbgReportDefnList.HeaderRow;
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
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
             FilterReports();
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
            DisplaySortedData(GetSortExpression(dbgReportDefnList, e));
        }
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
        #endregion "Sorting Methods"

        protected void dbgReportDefnList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            string[] strarrFilterVal = null;
            string strFilterValues = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {

                    LinkButton lnkReportName = (LinkButton)e.Row.Cells[1].FindControl("lnkReportName");
                    TextBox txtReportName = (TextBox)e.Row.Cells[1].FindControl("txtReportName");
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    Label lblReportDescription = (Label)e.Row.Cells[1].FindControl("lblReportDescription");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgReportDefnList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    lnkReportName.Text = ViewState["REPORTDEFNAMELBL"].ToString();
                    txtReportName.Text = Convert.ToString(ViewState["REPORTNAME"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                    lblReportDescription.Text = ViewState["REPORTDESCRIPTION"].ToString();
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    Label lblDefinitionName = (Label)e.Row.Cells[1].FindControl("lblDefinitionName");
                    Label lblDescription = (Label)e.Row.Cells[2].FindControl("lblDescription");
                    Label lblFilters = (Label)e.Row.Cells[2].FindControl("lblFilters");
                    Label lblFilterValues = (Label)e.Row.Cells[2].FindControl("lblFilterValues");
                    Label lblDescriptionValues = (Label)e.Row.Cells[2].FindControl("lblDescriptionValues");
                    BulletedList bltFilterValues = (BulletedList)e.Row.Cells[2].FindControl("bltFilterValues");
                    HiddenField hinhReportID = (HiddenField)e.Row.Cells[1].FindControl("hinhReportID");

                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    chkSelect.Attributes.Add("onclick", "javascript:return ChildClick('" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgReportDefnList.ClientID + "')");
                    lblDefinitionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTDEFNNAME"));
                    lblFilters.Text = ViewState["Filters"].ToString();
                    lblDescription.Text = ViewState["Description"].ToString();
                    lblDescriptionValues.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTDEFNNAME"));
                    strFilterValues = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTDTLSNAMES"));
                    hinhReportID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTDEFNID"));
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
                        if(strFilterValues != string.Empty)
                            bltFilterValues.Items.Add(strFilterValues.ToString());
                    }
                 
               }
            }
            catch (Exception exdbgRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, exdbgRowDataBound);
            }
        }


        #region DeleteReportDefn
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteReportDefn
        Description   : This Method is used to Delete the Report Definitions
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName, pstrReportIDs & pstrDeleteFlag
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */

        private bool DeleteReportDefn(string pstrTrialName,string pstrReportIDs, string pstrDeleteFlag)
        {
            string strGUID = string.Empty;
            string strQuery = string.Empty;
            int intQueryStatus = 0;
            int intQueryStatus1 = 0;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection dconReport = objDBHelper.GetConnObject();
            IDbTransaction dtrReport = dconReport.BeginTransaction();
            try
            {
                strQuery = "UPDATE REPORTDEFINITIONS SET ISDELETED = 1 WHERE REPORTDEFNID IN (" + pstrReportIDs + ")";
                intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                if(pstrDeleteFlag == "1")
                    strQuery = "UPDATE REPORTSCHEDULESINFO SET ISDELETED = 2 WHERE REPORTDEFNID IN  (" + pstrReportIDs + ")";
                else
                    strQuery = "UPDATE REPORTSCHEDULESINFO SET ISDELETED = 1 WHERE REPORTDEFNID IN  (" + pstrReportIDs + ")";

                intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                if (intQueryStatus != -1 && intQueryStatus1 != -1)
                {
                    dtrReport.Commit();
                    return true;
                }
                else
                {
                    dtrReport.Rollback();
                    return false;
                }
               
            }
            catch (Exception exDeleteReport)
            {
                dtrReport.Rollback();
                AccLogHandler.LogException(pstrTrialName, exDeleteReport);
                return false;
            }
            finally
            {
                objDBHelper = null;
                dconReport.Close();
                dtrReport = null;
            }
        }
        #endregion


        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            string strReportIDs = string.Empty;
            string strAllReportID = string.Empty;
            for (int count = 0; count < dbgReportDefnList.Rows.Count; count++)
            {
                if (((CheckBox)dbgReportDefnList.Rows[count].FindControl("chkSelect")).Checked)
                {
                    strReportIDs = ((HiddenField)dbgReportDefnList.Rows[count].FindControl("hinhReportID")).Value;
                    if (strAllReportID == "")
                        strAllReportID = strReportIDs;
                    else
                        strAllReportID = strAllReportID + "," + strReportIDs;
                }
            }
            
             if (DeleteReportDefn(strTrialName, strReportIDs, strDeletePermission))
                Server.Transfer("ReportDefinitions.aspx");
        }
 
    }
}