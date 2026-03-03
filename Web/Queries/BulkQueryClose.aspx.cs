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
    public partial class BulkQueryClose : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        string strAdditionalWhereCondition = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        string strViewPermission = string.Empty;
        public string strSelectatLeastOneQuery = string.Empty;
        int intCheckBoxDisplayCount = 0;
        public int intChecked = 0;
        public string strRefreshURL = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                Initialize();
                if (!IsPostBack)
                {
                    strRefreshURL = "../Queries/QueryList.aspx" + Request.Url.Query;
                    ViewState["strRefreshURL"] = strRefreshURL;
                    ViewState["intCurrentPage"] = "1";
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    //GetSelectedStatus();
                    ViewState["SortExpression"] = "SITEIDENTIFIER ASC";
                    FilterQueries();
                    dbgQueryList.Attributes["SortExpression"] = "SITEIDENTIFIER ASC,";
                }
                strSelectatLeastOneQuery = Convert.ToString(ViewState["RES_LBL_PLZSELETATLEASTONEQUERY"]);
                if (Convert.ToString(ViewState["strRefreshURL"]) != string.Empty)
                {
                    strRefreshURL = Convert.ToString(ViewState["strRefreshURL"]);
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
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2000,2001,2002,2003,2004,2005,2006,2007,2008,2009,2011");
                if (dtblRole.Rows.Count > 0)
                {
                    strViewPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["ViewPermission"] = strViewPermission;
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
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                DelMethodWithParam delParam = new DelMethodWithParam(GetQueryList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Request["PageSelected"] != null)
                    ViewState["PageSelected"] = Convert.ToString(Request["PageSelected"]);

                if (Convert.ToString(Request["SearchValue"]) != null)
                    ViewState["SearchValue"] = Convert.ToString(Request["SearchValue"]);
                if (Convert.ToString(Request["SITENAMEDISP"]) != null)
                    ViewState["SITENAMEDISP"] = Convert.ToString(Request["SITENAMEDISP"]);

                if (Convert.ToString(Request["STATUS"]) != null)
                    ViewState["STATUS"] = Convert.ToString(Request["STATUS"]);
                if (Convert.ToString(Request["SearchType"]) != null)
                    ViewState["SearchType"] = Convert.ToString(Request["SearchType"]);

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
                string[] strarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_LBL_QUERYLISTCAPS", "RES_LBL_ENTRIESFOUND", "RES_LBL_ALL", "RES_LBL_INDICATESSCREENING", "RES_LBL_PLZSELETATLEASTONEQUERY", "RES_BTN_QRYVW_BCKTOSEC", "RES_LBL_DELETED", "RES_LBL_CLOSED", "RES_LBL_GLOBALUPDATES", "RES_MSG_CLOSEQUERY_ALERT", "RES_LBL_COMMENTS", "RES_LBL_BULKQUERYCLOSE", "RES_MSG_AUDITTRAIL" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrButtonResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgQueryList.EmptyDataText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["QueryList"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["QueriesFound"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["All"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_PLZSELETATLEASTONEQUERY"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DELETED"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_CLOSED"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_GLOBALUPDATES"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                hinhCommentsErrMsg.Value = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["CommentsMandatory"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                lblComments.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                cmdBulkQueryClose.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                cmdAuditTrial.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_SITE", "RES_MSG_QUERYID", "RES_LBL_ID", "RES_LBL_INITIALS", "RES_LBL_STATUS", "RES_LBL_RULENAME", "RES_LBL_DAYSOPEN", "RES_LBL_DESCRIPTION", "RES_LBL_VISIT", "RES_LBL_SECTION" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["RES_LBL_SITE"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_QUERYID"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ID"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_INITIALS"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_STATUS"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_RULENAME"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DAYSOPEN"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DESCRIPTION"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_VISIT"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SECTION"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                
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
            GetQueryList(1);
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
            string strSearchText = string.Empty;
            string lstrSearchValue = Convert.ToString(ViewState["SearchValue"]);
            try
            {
                if (lstrSearchValue != "" && lstrSearchValue.ToUpper() != "ALL")
                    strAdditionalWhereCondition = " WHERE upper(SITEIDENTIFIER) like upper('" + lstrSearchValue + "') ";
                GridViewRow gvRow = dbgQueryList.HeaderRow;
                if (gvRow != null)
                {
                    TextBox txtSite = (TextBox)gvRow.Cells[1].FindControl("txtSite");
                    TextBox txtInvestigator = (TextBox)gvRow.Cells[2].FindControl("txtInvestigator");
                    TextBox txtQueryID = (TextBox)gvRow.Cells[3].FindControl("txtQueryID");
                    TextBox txtPatientID = (TextBox)gvRow.Cells[4].FindControl("txtPatientID");
                    TextBox txtInitials = (TextBox)gvRow.Cells[5].FindControl("txtInitials");
                    DropDownList cboStatus = (DropDownList)gvRow.Cells[6].FindControl("cboStatus");
                    TextBox txtRuleName = (TextBox)gvRow.Cells[7].FindControl("txtRuleName");
                    txtQueryID.Text = string.Empty;
                    txtPatientID.Text = string.Empty;
                    txtInitials.Text = string.Empty;
                    cboStatus.SelectedIndex = -1;
                    txtRuleName.Text = string.Empty;
                    ViewState["txtSite"] = string.Empty;
                    ViewState["txtInvestigator"] = string.Empty;
                    ViewState["txtQueryID"] = string.Empty;
                    ViewState["txtPatientID"] = string.Empty;
                    ViewState["txtInitials"] = string.Empty;
                    ViewState["SelectedStatus"] = "ALL";
                    ViewState["txtRuleName"] = string.Empty;
                }
                if (Convert.ToString(ViewState["VISITID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["VISITID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND VISITID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE VISITID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["SECTIONID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["SECTIONID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND SECTIONID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE SECTIONID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["FIELDID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["FIELDID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND FIELDID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE FIELDID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["CRFOBJECTID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["CRFOBJECTID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND CRFOBJECTID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE CRFOBJECTID = " + strSearchText;
                }

                if (Convert.ToString(ViewState["MRROWID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["MRROWID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND MR_ROWID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE MR_ROWID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["STATUS"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["STATUS"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND STATUS = '" + strSearchText + "' ";
                    else
                        strAdditionalWhereCondition = " WHERE STATUS = '" + strSearchText + "' ";
                }

                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                GetQueryList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ExReset)
            {
                AccLogHandler.LogException(strTrialName, ExReset);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterQueries
        Description : This Method is used to filter query list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterQueries()
        {
            strAdditionalWhereCondition = string.Empty;
            string strSearchText = string.Empty;
            string strStatus = string.Empty;
            string lstrSearchValue = Convert.ToString(ViewState["SearchValue"]);
            try
            {
                if (lstrSearchValue != "" && lstrSearchValue.ToUpper() != "ALL")
                    strAdditionalWhereCondition = " WHERE upper(SITEIDENTIFIER) like upper('" + lstrSearchValue + "') ";
                GridViewRow gvRow = dbgQueryList.HeaderRow;
                if (gvRow != null)
                {
                    TextBox txtSite = (TextBox)gvRow.Cells[1].FindControl("txtSite");
                    TextBox txtQueryID = (TextBox)gvRow.Cells[2].FindControl("txtQueryID");
                    TextBox txtPatientID = (TextBox)gvRow.Cells[3].FindControl("txtPatientID");
                    TextBox txtInitials = (TextBox)gvRow.Cells[4].FindControl("txtInitials");
                    DropDownList cboStatus = (DropDownList)gvRow.Cells[5].FindControl("cboStatus");
                    TextBox txtRuleName = (TextBox)gvRow.Cells[6].FindControl("txtRuleName");

                    if (txtSite.Text.Trim() != string.Empty)
                    {
                        ViewState["txtSite"] = txtSite.Text.Trim();
                        strSearchText = txtSite.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(SITEIDENTIFIER) like upper('" + strSearchText + "') ";
                        else
                            strAdditionalWhereCondition = " WHERE upper(SITEIDENTIFIER) like upper('" + strSearchText + "') ";
                    }

                    if (txtQueryID.Text.Trim() != string.Empty)
                    {
                        ViewState["txtQueryID"] = txtQueryID.Text.Trim();
                        strSearchText = txtQueryID.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND QUERYID IN (" + strSearchText + ")";
                        else
                            strAdditionalWhereCondition = " WHERE QUERYID IN ( " + strSearchText + ")";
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
                    ViewState["SelectedStatus"] = cboStatus.SelectedValue;
                    if (cboStatus.SelectedIndex == 0)
                    {
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND STATUS IN ('A','Q','D')";
                        else
                            strAdditionalWhereCondition = " WHERE STATUS IN ('A','Q','D')";
                    }
                    else
                    {
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND STATUS = '" + cboStatus.SelectedValue + "' ";
                        else
                            strAdditionalWhereCondition = " WHERE STATUS = '" + cboStatus.SelectedValue + "' ";
                    }

                    if (txtRuleName.Text.Trim() != string.Empty)
                    {
                        ViewState["txtRuleName"] = txtRuleName.Text.Trim();
                        strSearchText = txtRuleName.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(RULENAME) like upper('" + strSearchText + "') ";
                        else
                            strAdditionalWhereCondition = " WHERE upper(RULENAME) like upper('" + strSearchText + "') ";
                    }
                }
                if (Convert.ToString(ViewState["VISITID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["VISITID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND VISITID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE VISITID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["SECTIONID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["SECTIONID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND SECTIONID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE SECTIONID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["FIELDID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["FIELDID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND FIELDID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE FIELDID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["CRFOBJECTID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["CRFOBJECTID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND CRFOBJECTID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE CRFOBJECTID = " + strSearchText;
                }

                if (Convert.ToString(ViewState["MRROWID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["MRROWID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND MR_ROWID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE MR_ROWID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["STATUS"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["STATUS"]);

                    if (strSearchText.Trim().ToUpper() != "X")
                    {
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND STATUS = '" + strSearchText + "' ";
                        else
                            strAdditionalWhereCondition = " WHERE STATUS = '" + strSearchText + "' ";
                    }
                    else
                    {
                        string lstrGlobalUpdate = string.Empty;
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrGlobalUpdate = " NVL(GLOBALUPDATEID, 0) != 0  ";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrGlobalUpdate = " ISNULL(GLOBALUPDATEID, 0) != 0  ";
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND " + lstrGlobalUpdate;
                        else
                            strAdditionalWhereCondition = " WHERE " + lstrGlobalUpdate;
                    }
                }
                else
                {
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND STATUS IN ('A','Q','D')";
                    else
                        strAdditionalWhereCondition = " WHERE STATUS IN ('A','Q','D')";
                }
                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                GetQueryList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ExFilterQueries)
            {
                AccLogHandler.LogException(strTrialName, ExFilterQueries);
            }
        }

        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GetQueryList
Description : This Method is used to get query list
Author : GOWRISHANKAR S
Arguments : pIntCurrentPage
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private void GetQueryList(int pIntCurrentPage)
        {
            DataTable dtblUsers = new DataTable();
            string strResourceDesc = string.Empty;
            int intStartNum = 0;
            int intEndNum = 0;
            string strSearchDisp = string.Empty;
            int intTotalRecords = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                DBQuery objDBQuery = new DBQuery();
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                if (Convert.ToString(ViewState["SearchType"]) == "S")
                    strSearchDisp = Convert.ToString(ViewState["RES_LBL_SITE"]) + " - ";
                else
                    strSearchDisp = Convert.ToString(ViewState["RES_LBL_SITE"]) + " - ";
                if (Convert.ToString(ViewState["SearchValue"]).ToUpper() == "ALL")
                    strSearchDisp = strSearchDisp + Convert.ToString(ViewState["All"]);
                else
                {
                    //strSearchDisp = strSearchDisp + Convert.ToString(ViewState["SearchValue"]);
                    strSearchDisp = strSearchDisp + Convert.ToString(ViewState["SITENAMEDISP"]);
                }
                if (Convert.ToString(ViewState["FROMPAGE"]) == "CRF")
                {
                    Subject objSubject = new Subject();
                    DataTable dtSubject = objSubject.GetSubjectinfo(strTrialName, ViewState["CRFOBJECTID"].ToString());
                    strSearchDisp = strSearchDisp + dtSubject.Rows[0]["SITEIDENTIFIER"].ToString();
                }
                dtblUsers = objDBQuery.GetAllQueriesforBulkClose(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                lblQueryListHeading.Text = Convert.ToString(ViewState["QueryList"]) + " (" + intTotalRecords.ToString() + ")";
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgQueryList.DataSource = dtblUsers;
                dbgQueryList.DataBind();
                GridViewRow gvRow = dbgQueryList.HeaderRow;
                CheckBox chkHeader = (CheckBox)gvRow.Cells[0].FindControl("chkHeader");
                if (intCheckBoxDisplayCount > 0)
                    chkHeader.Visible = true;
                else
                    chkHeader.Visible = false;
            }
            catch (Exception ExGetUserList)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetUserList);
            }
            finally
            {
                dtblUsers.Dispose();
            }
        }

        protected void dbgQueryList_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            string lstrResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            string strSiteType = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkSite = (LinkButton)e.Row.Cells[1].FindControl("lnkSite");
                    TextBox txtSite = (TextBox)e.Row.Cells[1].FindControl("txtSite");
                    LinkButton lnkQueryID = (LinkButton)e.Row.Cells[2].FindControl("lnkQueryID");
                    TextBox txtQueryID = (TextBox)e.Row.Cells[2].FindControl("txtQueryID");
                    LinkButton lnkPatientID = (LinkButton)e.Row.Cells[3].FindControl("lnkPatientID");
                    TextBox txtPatientID = (TextBox)e.Row.Cells[3].FindControl("txtPatientID");
                    LinkButton lnkInitials = (LinkButton)e.Row.Cells[4].FindControl("lnkInitials");
                    TextBox txtInitials = (TextBox)e.Row.Cells[4].FindControl("txtInitials");
                    DropDownList cboStatus = (DropDownList)e.Row.Cells[5].FindControl("cboStatus");
                    LinkButton lnkStatus = (LinkButton)e.Row.Cells[5].FindControl("lnkStatus");
                    LinkButton lnkRuleName = (LinkButton)e.Row.Cells[6].FindControl("lnkRuleName");
                    TextBox txtRuleName = (TextBox)e.Row.Cells[6].FindControl("txtRuleName");
                    LinkButton lnkVisit = (LinkButton)e.Row.Cells[7].FindControl("lnkVisit");
                    LinkButton lnkSection = (LinkButton)e.Row.Cells[8].FindControl("lnkSection");
                    LinkButton lnkDescription = (LinkButton)e.Row.Cells[9].FindControl("lnkDescription");
                    lnkSite.Text = Convert.ToString(ViewState["RES_LBL_SITE"]);
                    lnkQueryID.Text = Convert.ToString(ViewState["RES_MSG_QUERYID"]);
                    lnkPatientID.Text = Convert.ToString(ViewState["RES_LBL_ID"]);
                    lnkInitials.Text = Convert.ToString(ViewState["RES_LBL_INITIALS"]);
                    lnkStatus.Text = Convert.ToString(ViewState["RES_LBL_STATUS"]);
                    lnkRuleName.Text = Convert.ToString(ViewState["RES_LBL_RULENAME"]);
                    lnkDescription.Text = Convert.ToString(ViewState["RES_LBL_DESCRIPTION"]);
                    lnkDescription.Text = Convert.ToString(ViewState["RES_LBL_VISIT"]);
                    lnkDescription.Text = Convert.ToString(ViewState["RES_LBL_SECTION"]);
                    ViewState["RES_LBL_ALL"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALL", ref lstrResourceDesc);
                    ListItem liAll = new ListItem(Convert.ToString(ViewState["RES_LBL_ALL"]), "ALL");

                    ViewState["RES_LBL_PENDING"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PENDING", ref lstrResourceDesc);
                    ListItem liPending = new ListItem(Convert.ToString(ViewState["RES_LBL_PENDING"]), "A");

                    ViewState["RES_LBL_PRINTQUEUE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PRINTQUEUE", ref lstrResourceDesc);
                    ListItem liPrintQueue = new ListItem(Convert.ToString(ViewState["RES_LBL_PRINTQUEUE"]), "Q");

                    ViewState["RES_LBL_PRINTED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PRINTED", ref lstrResourceDesc);
                    ListItem liPrinted = new ListItem(Convert.ToString(ViewState["RES_LBL_PRINTED"]), "D");

                    cboStatus.Items.Clear();
                    cboStatus.Items.Add(liAll);
                    cboStatus.Items.Add(liPending);
                    cboStatus.Items.Add(liPrintQueue);
                    cboStatus.Items.Add(liPrinted);
                    cboStatus.SelectedValue = Convert.ToString(ViewState["SelectedStatus"]);
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgQueryList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                    txtSite.Text = Convert.ToString(ViewState["txtSite"]);
                    txtQueryID.Attributes.Add("onblur", "javascript:return IsNumericandComma(this);");
                    txtQueryID.Text = Convert.ToString(ViewState["txtQueryID"]);
                    txtPatientID.Text = Convert.ToString(ViewState["txtPatientID"]);
                    txtInitials.Text = Convert.ToString(ViewState["txtInitials"]);

                    if (Convert.ToString(ViewState["STATUS"]) != string.Empty)
                    {
                        ViewState["SelectedStatus"] = Convert.ToString(ViewState["STATUS"]);
                    }
                    cboStatus.SelectedValue = Convert.ToString(ViewState["SelectedStatus"]);
                    txtRuleName.Text = Convert.ToString(ViewState["txtRuleName"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    chkSelect.Attributes.Add("onclick", "javascript:return ChildClick('" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgQueryList.ClientID + "')");
                    intCheckBoxDisplayCount++;
                    HiddenField hinhQueryId = (HiddenField)e.Row.Cells[0].FindControl("hinhQueryId");

                    Label lblSite = (Label)e.Row.Cells[1].FindControl("lblSite");
                    Label lblQueryID = (Label)e.Row.Cells[2].FindControl("lblQueryID");
                    HiddenField hinhGlobalUpdate = (HiddenField)e.Row.Cells[2].FindControl("hinhGlobalUpdate");
                    Image imgGlobalUpdate = (Image)e.Row.Cells[2].FindControl("imgGlobalUpdate");
                    Label lblPatientID = (Label)e.Row.Cells[3].FindControl("lblPatientID");
                    Label lblInitials = (Label)e.Row.Cells[4].FindControl("lblInitials");
                    HiddenField hinhStatusValue = (HiddenField)e.Row.Cells[5].FindControl("hinhStatusValue");
                    Label lblStatus = (Label)e.Row.Cells[5].FindControl("lblStatus");
                    Label lblRuleName = (Label)e.Row.Cells[6].FindControl("lblRuleName");
                    Label lblVisit = (Label)e.Row.Cells[7].FindControl("lblVisit");
                    Label lblSection = (Label)e.Row.Cells[8].FindControl("lblSection");
                    Label lblDescription = (Label)e.Row.Cells[9].FindControl("lblDescription");

                    hinhQueryId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYID"));
                    lblSite.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    lblQueryID.Text = hinhQueryId.Value;
                    lblPatientID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PATIENTID"));
                    lblInitials.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTINITIALS"));
                    hinhStatusValue.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));

                    switch (hinhStatusValue.Value.Trim())
                    {
                        case "A":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_PENDING"]);
                            break;
                        case "Q":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_PRINTQUEUE"]);
                            break;
                        case "D":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_PRINTED"]);
                            break;
                    }

                    imgGlobalUpdate.Visible = false;
                    hinhGlobalUpdate.Value = "0";
                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "GLOBALUPDATEID")) != "")
                    {
                        hinhGlobalUpdate.Value = "1";
                        imgGlobalUpdate.Visible = true;
                        if (hinhStatusValue.Value == "S")
                            imgGlobalUpdate.ImageUrl = "~/images/globalgrey.png";
                        else
                            imgGlobalUpdate.ImageUrl = "~/images/globalupdate.png";
                    }
                    lblRuleName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RULENAME"));
                    lblVisit.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITNAME"));
                    lblSection.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME"));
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

        protected void cmdBulkQueryClose_Click(object sender, EventArgs e)
        {
            CloseSelectedQueries();
        }

        private void CloseSelectedQueries()
        {
            string lstrQueryIDs = string.Empty;
            string lstrDescription = string.Empty;
            string lstrComments = string.Empty;
            DataTable ldtblQueries = new DataTable();
            int lintSelectedCount = 0;
            bool lblnValidation = true;
            try
            {
                if (txtComments.Text != string.Empty)
                {
                    ldtblQueries.Columns.Add("QUERYID");
                    ldtblQueries.Columns.Add("DESCRIPTION");
                    lstrComments = "Bulk Query Close: " + txtComments.Text.Trim();
                    lstrComments = lstrComments.Replace("\'", "'\'");

                    for (int i = 0; i < dbgQueryList.Rows.Count; i++)
                    {
                        if (((CheckBox)dbgQueryList.Rows[i].FindControl("chkSelect")).Checked)
                        {
                            lintSelectedCount++;
                            lstrQueryIDs = ((HiddenField)dbgQueryList.Rows[i].FindControl("hinhQueryId")).Value;
                            lstrDescription = (string)dbgQueryList.Rows[i].Cells[9].Text;
                            DataRow drowQueries = ldtblQueries.NewRow();
                            drowQueries["QUERYID"] = lstrQueryIDs;
                            drowQueries["DESCRIPTION"] = lstrDescription;
                            ldtblQueries.Rows.Add(drowQueries);
                        }
                    }
                    ldtblQueries.AcceptChanges();
                    if (lintSelectedCount == 0)
                    {
                        lblMessage.Text = Convert.ToString(ViewState["RES_LBL_PLZSELETATLEASTONEQUERY"]);
                        lblnValidation = false;
                    }
                }
                else
                {
                    lblMessage.Text = Convert.ToString(ViewState["CommentsMandatory"]);
                    lblnValidation = false;
                }
                if (lblnValidation)
                {
                    if (ldtblQueries.Rows.Count > 0)
                    {
                        DBQuery objDBQuery = new DBQuery();
                        bool lblnReturn = objDBQuery.BulkQueryClose(strTrialName, strLoginID, ldtblQueries, lstrComments);
                    }
                    FilterQueries();
                }
            }
            catch (Exception ExCloseSelectedQueries)
            {
                AccLogHandler.LogException(strTrialName, ExCloseSelectedQueries);
            }
        }

        protected void cmdAuditTrial_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Queries/BulkAuditTrail.aspx?PageSelected=BulkQueryClose&SearchValue=ALL");
        }
    }
}