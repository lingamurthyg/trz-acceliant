/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Reports
File Name : ReportList.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the Report List
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 09-Nov-2012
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
using Acceliant.EventHandler;
using System.Collections;

namespace Acceliant.Reports
{
    public partial class ReportList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);
        string strDeletePermission = string.Empty;
        string strCreateReportPermission = string.Empty;
        string strModifyReportPermission = string.Empty;
        string strViewRepDefPermission = string.Empty;
        string strImportDefPermission = string.Empty;
        string strUploadCRFTempPermission = string.Empty;
        string strNextDateTime = string.Empty;
        public string strMsgNoPrivilege = string.Empty;
        public string strViewReportPermission = string.Empty;
              
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strLoginID = Session["LoginID"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                GetPermissions();
                DelMethodWithParam delParam = new DelMethodWithParam(GetReportList);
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
                    ViewState["SortExpression"] = "REPORTNAME ASC";
                    GetReportList(1);
                    dbgReportList.Attributes["SortExpression"] = "REPORTNAME ASC,";
                }
                cmdDelete.Attributes.Add("onclick", "javascript:return ClientCheck('" + dbgReportList.ClientID + "','" + ViewState["MSGCHKBOX"].ToString() + "')");               
            }
            catch (Exception exPageLoadReportList)
            {
              AccLogHandler.LogException(strTrialName, exPageLoadReportList);
            }
        }

        #region GetPermissions
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description   : This Method is used to get permission for the Report to view and create reports
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            int intRoleId = -1;
            Role objRole = null;
            try
            {
                cmdDelete.Visible = false;
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                {
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                }
                dtblRole = new DataTable();
                objRole = new Role();
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2400,2401,2402,2403,2404,2406,2407");
                if (dtblRole.Rows.Count > 0)
                {
                    strViewReportPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["strViewReportPermission"] = strViewReportPermission;
                    strCreateReportPermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    strDeletePermission = dtblRole.Rows[2]["PERMISSION"].ToString();
                    strViewRepDefPermission = dtblRole.Rows[3]["PERMISSION"].ToString();
                    strImportDefPermission = dtblRole.Rows[4]["PERMISSION"].ToString();
                    strModifyReportPermission = dtblRole.Rows[5]["PERMISSION"].ToString();
                    strUploadCRFTempPermission = dtblRole.Rows[6]["PERMISSION"].ToString();

                    if (strDeletePermission == "1")
                    {
                        cmdDelete.Visible = true;
                    }  

                    ViewState["DeletePermission"] = strDeletePermission;
                    ViewState["ViewReportPermission"] = strViewReportPermission;
                    ViewState["CreateReportPermission"] = strCreateReportPermission;
                    ViewState["ModifyReportPermission"] = strModifyReportPermission;
                    ViewState["ViewRepDefPermission"] = strViewRepDefPermission;
                    ViewState["ImportDefPermission"] = strImportDefPermission;
                    ViewState["UploadCRFTempPermission"] = strUploadCRFTempPermission;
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
                dtblRole.Dispose();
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
                DelMethodWithParam delParam = new DelMethodWithParam(GetReportList);
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                {
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                }
                if (Convert.ToString(ViewState["DeletePermission"]) == string.Empty)
                {
                    GetPermissions();
                }
                else
                {
                    strDeletePermission = ViewState["DeletePermission"].ToString();
                    strViewReportPermission = ViewState["ViewReportPermission"].ToString();
                    strCreateReportPermission = ViewState["CreateReportPermission"].ToString();
                    strModifyReportPermission = ViewState["ModifyReportPermission"].ToString();
                    strViewRepDefPermission = ViewState["ViewRepDefPermission"].ToString();
                    strImportDefPermission = ViewState["ImportDefPermission"].ToString();
                    strUploadCRFTempPermission = ViewState["UploadCRFTempPermission"].ToString();
                }
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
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
                string[] strarrResourceId = new string[32];
                strarrResourceId[0] = "RES_LBL_REPORTLIST";
                strarrResourceId[1] = "RES_BTN_DELETE";
                strarrResourceId[2] = "RES_LBL_DISPLAYSREPORTDETAILS";
                strarrResourceId[3] = "RES_LBL_REPORTSFOUND";
                strarrResourceId[4] = "RES_MSG_NOPRVTOVIEWUPDATEREPORT";
                strarrResourceId[5] = "RES_LBL_REPRTNAME";
                strarrResourceId[6] = "RES_LBL_REPORTNAMESEARCHRESULT";
                strarrResourceId[7] = "RES_LBL_WILDCARDSEARCHEX";
                strarrResourceId[8] = "RES_LBL_ANASTERIK";
                strarrResourceId[9] = "RES_LBL_ALLREPORTNAMESSTRNGWITHAN";
                strarrResourceId[10] = "RES_BTN_UPDSUBDTLS_EDIT";
                strarrResourceId[11] = "RES_SCREENFAIL_DATETIME";
                strarrResourceId[12] = "RES_LBL_RENEWALFREQUENCY";
                strarrResourceId[13] = "RES_LBL_FILTER";
                strarrResourceId[14] = "RES_LBL_RESET";
                strarrResourceId[15] = "RES_LBL_NORECFOUND";
                strarrResourceId[16] = "RES_MSG_SELECTATLEASTONEREPORTTODEL";
                strarrResourceId[17] = "RES_LBL_VIEWREPORTDETAILS";
                strarrResourceId[18] = "RES_LBL_UPDATEREPORTDETAILS";
                strarrResourceId[19] = "RES_LBL_UPDATEDCOLON";
                strarrResourceId[20] = "RES_BTN_ONDEMAND";
                strarrResourceId[21] = "RES_LBL_CLICKUPDATEFORREPORT";
                strarrResourceId[22] = "RES_LBL_MODJOBS_DAILY";
                strarrResourceId[23] = "RES_LBL_STARTCOLON";
                strarrResourceId[24] = "RES_LBL_MODJOBS_WKLY";
                strarrResourceId[25] = "RES_LBL_SCHJOBS_MNTLY";
                strarrResourceId[26] = "RES_AUDIT_FAILEDTODELREPORTWITHID";
                strarrResourceId[27] = "RES_AUDIT_REPORTWITHID";
                strarrResourceId[28] = "RES_LBL_VIEW";
                strarrResourceId[29] = "RES_LBL_UPDATE";
                strarrResourceId[30] = "RES_MSG_DELETINGREPORTCONFIRMATION";
                strarrResourceId[31] = "RES_MSG_FILTERNOSPECIALCHARS";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                ViewState["REPORTLIST"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdDelete.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["REPORTDETAILS"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["REPORTFOUND"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                strMsgNoPrivilege = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["REPORTNAMELBL"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblReportNameSearchResult.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[8]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                dbgReportList.Columns[1].HeaderText = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                dbgReportList.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["EDIT"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                dbgReportList.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["DATETIME"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                dbgReportList.Columns[3].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["RENEWAL"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                dbgReportList.Columns[4].HeaderStyle.CssClass = "GridHeaderLink";
                cmdFilter.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                dbgReportList.EmptyDataText = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["MSGCHKBOX"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString() +"*"+ dtblResources.Rows[30]["RESOURCEVALUE"].ToString();

                ViewState["VIEWREPORTDETAILS"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["UPDATEREPORTDETAILS"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                ViewState["UPDATEDCOLON"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["ONDEMAND"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["CLICKUPDATEFORREPORT"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                ViewState["MODJOBSDAILY"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["STARTCOLON"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                ViewState["MODJOBSWEEKLY"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                ViewState["SCHJOBSMNTLY"] = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["FAILEDTODELREPORTWITHID"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                ViewState["RESAUDITREPORTWITHID"] = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                ViewState["VIEW"] = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                ViewState["UPDATE"] = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                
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
                dtblResources.Dispose();
            }
        }
        #endregion

        #region GetReportList

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetReportList
        Description   : This Method is used to get Report list
        Author        : R.SaravanaPerumal
        Arguments     : pIntCurrentPage
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetReportList(int pIntCurrentPage)
        {
            DataTable dtblReports = null;
            ReportManagement objReport = null;
            int intTotalRecords = 0;
            string strRoleId = string.Empty;
            int intStartNum = 0;
            int intEndNum = 0;
            try
            {
                objReport = new ReportManagement();
                dtblReports = new DataTable();
                strRoleId = Convert.ToString(Session["RoleID"]);
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                objReport.GetAllReports(strTrialName, strLoginID, strRoleId, ViewState["SortExpression"].ToString(), ViewState["AdditionalWhereCondition"].ToString(), intStartNum, intEndNum, ref intTotalRecords, ref dtblReports);
                lblReportListHeading.Text = ViewState["REPORTLIST"].ToString() + " (" + intTotalRecords.ToString() + ")";
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgReportList.DataSource = dtblReports;
                dbgReportList.DataBind();
            }
            catch (Exception ExGetReportList)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetReportList);
            }
            finally
            {
                if (objReport != null)
                {
                    objReport = null;
                }
                if (dtblReports != null)
                {
                    dtblReports.Dispose();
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
            ViewState["REPORTNAME"] = string.Empty;
            ViewState["AdditionalWhereCondition"] = string.Empty;
            lblErrorMessage.Text = "";
            GetReportList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        #endregion

        #region FilterReports
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterReports
        Description   : This Method is used to filter the Report List
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterReports()
        {
            strAdditionalWhereCondition = string.Empty;
            string strUserSearchText = string.Empty;
            GridViewRow gvRow = dbgReportList.HeaderRow;
            TextBox txtReportName = (TextBox)gvRow.Cells[1].FindControl("txtReportName");
            if (txtReportName.Text.Trim() != string.Empty)
            {
                strUserSearchText = txtReportName.Text.Replace('*', '%');
                strAdditionalWhereCondition = " AND UPPER(REPORTNAME) LIKE UPPER('" + strUserSearchText + "') ";
                ViewState["REPORTNAME"] = txtReportName.Text;
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetReportList(1);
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
            DisplaySortedData(GetSortExpression(dbgReportList, e));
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
            GetReportList(1);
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

        protected void dbgReportList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            CoreLibrary.Report objReport = null;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            int lintMinutes = Convert.ToInt32(pdbltzdiff * 60);
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkReportName = (LinkButton)e.Row.Cells[1].FindControl("lnkReportName");
                    TextBox txtReportName = (TextBox)e.Row.Cells[1].FindControl("txtReportName");
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    Label lblEdit = (Label)e.Row.Cells[1].FindControl("lblEdit");
                    Label lblDateTime = (Label)e.Row.Cells[2].FindControl("lblDateTime");
                    Label lblRenewal = (Label)e.Row.Cells[3].FindControl("lblRenewal");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgReportList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    lnkReportName.Text = ViewState["REPORTNAMELBL"].ToString();
                    txtReportName.Text = Convert.ToString(ViewState["REPORTNAME"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                    lblEdit.Text = ViewState["EDIT"].ToString();
                    lblDateTime.Text = ViewState["DATETIME"].ToString();
                    lblRenewal.Text = ViewState["RENEWAL"].ToString();
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblSelect = (Label)e.Row.Cells[0].FindControl("lblSelect");
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    chkSelect.Attributes.Add("onclick", "javascript:return ChildClick('" + chkSelect.ClientID + "','" +
                   Convert.ToString(ViewState["chkHeader"]) + "','" + dbgReportList.ClientID + "')");
                    HiddenField hinhSelectID = (HiddenField)e.Row.Cells[0].FindControl("hinhSelectID");
                    HiddenField hinhReportName = (HiddenField)e.Row.Cells[1].FindControl("hinhReportName");
                    HiddenField hinhReportType = (HiddenField)e.Row.Cells[5].FindControl("hinhReportType");
                    HiddenField hinhReportFrequency = (HiddenField)e.Row.Cells[5].FindControl("hinhReportFrequency");
                    HiddenField hinhReportDate = (HiddenField)e.Row.Cells[5].FindControl("hinhReportDate");
                    HiddenField hinhReportTime = (HiddenField)e.Row.Cells[5].FindControl("hinhReportTime");
                    HiddenField hinhReportDatecount = (HiddenField)e.Row.Cells[5].FindControl("hinhReportDatecount");
                    HiddenField hinhReportDays = (HiddenField)e.Row.Cells[5].FindControl("hinhReportDays");
                    HiddenField hinhReportID = (HiddenField)e.Row.Cells[2].FindControl("hinhReportID");
                    HiddenField hinhLastUpdatedTime = (HiddenField)e.Row.Cells[3].FindControl("hinhLastUpdatedTime");
                    HiddenField hinhReportDefID = (HiddenField)e.Row.Cells[3].FindControl("hinhReportDefID");
                    Label lblReportName = (Label)e.Row.Cells[1].FindControl("lblReportName");
                    Label lblClickUpdate = (Label)e.Row.Cells[3].FindControl("lblClickUpdate");
                    Label lblRenewalFrequency = (Label)e.Row.Cells[4].FindControl("lblRenewalFrequency");
                    Button cmdUpdate = (Button)e.Row.Cells[5].FindControl("cmdUpdate");
                    Button cmdView = (Button)e.Row.Cells[5].FindControl("cmdView");
                    ImageButton imbEdit = (ImageButton)e.Row.Cells[2].FindControl("imbEdit");
                    imbEdit.ImageUrl = "../Images/i.png";
                    imbEdit.AlternateText = ViewState["REPORTDETAILS"].ToString();
                    imbEdit.ToolTip = ViewState["REPORTDETAILS"].ToString();
                    if (strModifyReportPermission == "0")
                    {
                        imbEdit.Visible = false;
                    }
                    lblReportName.Text =  Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTNAME"));
                    hinhReportType.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTMODE"));
                    hinhReportFrequency.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTFREQ"));

                    hinhReportDate.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STARTDATE"));
                    hinhReportTime.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTRUNTIME"));
                    hinhReportDatecount.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTDATECOUNT"));
                    hinhReportDays.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTDAYS"));
                    hinhReportID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTID"));
                    hinhLastUpdatedTime.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LATESTREPORTTIMESTAMP"));
                    hinhReportDefID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTDEFNID"));

                    cmdView.Text = ViewState["VIEW"].ToString();
                    cmdUpdate.Text = ViewState["UPDATE"].ToString();
                    cmdView.ToolTip = ViewState["VIEWREPORTDETAILS"].ToString();
                    cmdUpdate.ToolTip = ViewState["UPDATEREPORTDETAILS"].ToString();
                    cmdView.Attributes.Add("align", "middle");
                    cmdUpdate.Attributes.Add("align", "middle");
                    if (hinhReportType.Value == "0")
                    {
                        if (hinhLastUpdatedTime.Value != "")
                        {
                            lblClickUpdate.Text = ViewState["UPDATEDCOLON"].ToString() + Convert.ToDateTime(hinhLastUpdatedTime.Value).ToString("dd-MMM-yyyy") + ", " + Convert.ToDateTime(hinhLastUpdatedTime.Value).AddMinutes(lintMinutes).ToString("HH:mm") + " " + Session["USERTIMEZONE"].ToString();
                            lblRenewalFrequency.Text = ViewState["ONDEMAND"].ToString();
                            cmdView.Visible = false;
                        }
                        else
                        {
                            lblClickUpdate.Text = ViewState["CLICKUPDATEFORREPORT"].ToString();
                            lblRenewalFrequency.Text = ViewState["ONDEMAND"].ToString();
                            cmdView.Visible = false;
                        }
                    }
                   else
                    {
                        objReport = new CoreLibrary.Report();
                        switch (hinhReportFrequency.Value)
                        {
                            case "0":
                                {
                                    strNextDateTime = objReport.FindNextDateTime(hinhReportFrequency.Value, hinhReportDate.Value, hinhReportTime.Value, hinhReportDatecount.Value, hinhReportDays.Value, Session["TimeDiffGMT"].ToString());
                                    lblRenewalFrequency.Text = ViewState["MODJOBSDAILY"].ToString() + "(" + strNextDateTime + " " + Session["USERTIMEZONE"].ToString() + ")";
                                    if (hinhLastUpdatedTime.Value != "")
                                    {
                                        lblClickUpdate.Text = ViewState["STARTCOLON"].ToString() + Convert.ToDateTime(hinhReportDate.Value).ToString("dd-MMM-yyyy") + ", " + Convert.ToDateTime(hinhLastUpdatedTime.Value).AddMinutes(lintMinutes).ToString("HH:mm") + " " + Session["USERTIMEZONE"].ToString();
                                    }
                                    else
                                    {
                                        cmdView.Visible = false;
                                    }
                                    break;
                                }
                            case "1":
                                {
                                    strNextDateTime = objReport.FindNextDateTime(hinhReportFrequency.Value, hinhReportDate.Value, hinhReportTime.Value, hinhReportDatecount.Value, hinhReportDays.Value, Session["TimeDiffGMT"].ToString());
                                    lblRenewalFrequency.Text = ViewState["MODJOBSWEEKLY"].ToString() + "(" + strNextDateTime + " " + Session["USERTIMEZONE"].ToString() + ")";
                                    if (hinhLastUpdatedTime.Value != "")
                                    {
                                        cmdView.Visible = true;
                                        lblClickUpdate.Text = ViewState["STARTCOLON"].ToString() + Convert.ToDateTime(hinhReportDate.Value).ToString("dd-MMM-yyyy") + ", " + Convert.ToDateTime(hinhLastUpdatedTime.Value).AddMinutes(lintMinutes).ToString("HH:mm") + " " + Session["USERTIMEZONE"].ToString();
                                    }
                                    else
                                    {
                                        cmdView.Visible = false;
                                        lblClickUpdate.Visible = false;
                                    }
                                    break;
                                }
                            case "2":
                                {
                                   strNextDateTime = objReport.FindNextDateTime(hinhReportFrequency.Value, hinhReportDate.Value, hinhReportTime.Value, hinhReportDatecount.Value, hinhReportDays.Value, Session["TimeDiffGMT"].ToString());
                                   lblRenewalFrequency.Text = ViewState["SCHJOBSMNTLY"].ToString() + "(" + strNextDateTime + " " + Session["USERTIMEZONE"].ToString() + ")";
                                   if (hinhLastUpdatedTime.Value != "")
                                    {
                                        cmdView.Visible = true;
                                        lblClickUpdate.Text = ViewState["STARTCOLON"].ToString() + Convert.ToDateTime(hinhReportDate.Value).ToString("dd-MMM-yyyy") + ", " + Convert.ToDateTime(strNextDateTime).AddMinutes(lintMinutes).ToString("HH:mm") + " " + Session["USERTIMEZONE"].ToString();
                                    }
                                    else
                                    {
                                        cmdView.Visible = false;
                                        lblClickUpdate.Visible = false;
                                    }
                                    break;
                                }
                         }
                        cmdUpdate.Visible = false;
                    }
                    if (Convert.ToString(ViewState["strViewReportPermission"]) == "0")
                    {
                        cmdView.Visible = false;
                        cmdUpdate.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objReport != null)
                {
                    objReport = null;
                }
            }
        }

        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            string strReportIDs = string.Empty;
            string strAllReportID = string.Empty;
            bool blnStatus = false;
            try
            {
                for (int count = 0; count < dbgReportList.Rows.Count; count++)
                {
                    if (((CheckBox)dbgReportList.Rows[count].FindControl("chkSelect")).Checked)
                    {
                        strReportIDs = ((HiddenField)dbgReportList.Rows[count].FindControl("hinhReportID")).Value;
                        if (strAllReportID == "")
                            strAllReportID = strReportIDs;
                        else
                            strAllReportID = strAllReportID + "," + strReportIDs;
                    }
                }
                if (strAllReportID == "")
                {
                    lblErrorMessage.Text = ViewState["MSGCHKBOX"].ToString();
                    lblErrorMessage.Visible = true;
                    return;
                }
                if (DeleteReports(strTrialName, strAllReportID))
                {
                    blnStatus = true;

                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if(blnStatus)
                    Server.Transfer("ReportList.aspx");
            }
        }

        #region DeleteReports
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : DeleteReports
        Description   : Method is used to delete the set of selected reports
        Author        : R.SaravanaPerumal
        Arguments     : TrialName,ReportIDs
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        private bool DeleteReports(string pstrTrialName, string pstrReportIDs)
        {
            string strQuery = string.Empty;
            int intReportView = 0;
            int intReportSchInfoDtl = 0;
            int intReportSchInfoRoles = 0;
            int intReportSchInfo = 0;
            string strLogMessage = string.Empty;
            EventNotifier objEventNotifier = null;
            DBHelper objDBHelper = null;
            IDbConnection dconReport = null;
            IDbTransaction dtrReport = null;
            string strUTCDateTime = null;
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(pstrTrialName);
                dconReport = objDBHelper.GetConnObject();
                dtrReport = dconReport.BeginTransaction();
                strQuery = "DELETE FROM REPORTVIEWS WHERE REPORTID IN (" + pstrReportIDs + ")";
                intReportView = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                strQuery = "DELETE FROM REPORTSCHEDULEINFODTLS WHERE REPORTID IN (" + pstrReportIDs + ")";
                intReportSchInfoDtl = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                strQuery = "DELETE FROM REPORTSCHEDULEINFOROLES WHERE REPORTID IN (" + pstrReportIDs + ")";
                intReportSchInfoRoles = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                strQuery = "DELETE FROM REPORTSCHEDULESINFO WHERE REPORTID IN (" + pstrReportIDs + ")";
                intReportSchInfo = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);

                if (intReportView != -1 && intReportSchInfoDtl != -1 && intReportSchInfoRoles != -1 && intReportSchInfo != -1)
                {
                    dtrReport.Commit();
                    objEventNotifier = new EventNotifier();
                    strLogMessage = ViewState["RESAUDITREPORTWITHID"].ToString();
                    objEventNotifier.LogNonCRFMessage(strTrialName, "Reports", "S", strLoginID, strUTCDateTime, "Delete", "", strLogMessage + " " + pstrReportIDs, QueueName.AuditLogQueue);
                    return true;
                }
                else
                    return false;
            }
            catch (Exception exReportList)
            {
                dtrReport.Rollback();
                objEventNotifier = new EventNotifier();
                strLogMessage = ViewState["FAILEDTODELREPORTWITHID"].ToString().Replace("%%1%%", pstrReportIDs).Replace("%%2%%", exReportList.Message.ToString());
                objEventNotifier.LogNonCRFMessage(strTrialName, "Reports", "F", strLoginID, strUTCDateTime, "Delete", "", strLogMessage + " " + pstrReportIDs, QueueName.AuditLogQueue);
                AccLogHandler.LogException(pstrTrialName, exReportList);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objEventNotifier != null)
                {
                    objEventNotifier = null;
                }
                if (dtrReport != null)
                {
                    dtrReport = null;
                }
                if (dconReport != null)
                {
                    dconReport = null;
                }
            }
        }
        #endregion

        protected void dbgReportList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string[] strarrVal = null;
            if (e.CommandName == "editSchedule")
            {
                Server.Transfer("ReportDetails.aspx?ReportID=" + e.CommandArgument.ToString());
            }
            if (e.CommandName == "UpdateReport")
            {
                strarrVal = e.CommandArgument.ToString().Split(';');
                Response.Redirect("GenerateReport.aspx?ReportID=" +strarrVal[0]+"&ReportDefID="+strarrVal[1]);
            }
            if (e.CommandName == "ViewReport")
            {
                strarrVal = e.CommandArgument.ToString().Split(';');
                Server.Transfer("ViewReport.aspx?ReportID=" + strarrVal[0] + "&ReportDefID=" + strarrVal[1]);
            }
       }
     
   }
}