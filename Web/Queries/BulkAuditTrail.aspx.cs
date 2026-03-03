/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Queries
File Name : BulkAuditTrail.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the Bulk Audit Trail
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 12-Jun-2015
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
    public partial class BulkAuditTrail : System.Web.UI.Page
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
                    Localization();
                    ViewState["SortExpression"] = "QUERYID ASC";
                    GetAuditLogList(1);
                    ctlCustomPaging.intCurrentPage = 1;
                    ctlCustomPaging.FillPagination();
                    dbgQueryList.Attributes["SortExpression"] = "QUERYID ASC,";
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
                DelMethodWithParam delParam = new DelMethodWithParam(GetAuditLogList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["PrintMode"]) != null)
                    ViewState["PrintMode"] = Convert.ToString(Request["PrintMode"]);
                //if (Convert.ToString(ViewState["ViewPermission"]) == string.Empty)
                //    GetPermissions();
                //else
                //{
                //    strViewPermission = ViewState["ViewPermission"].ToString();
                //}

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
                string[] strarrResourceId = new string[4];
                strarrResourceId[0] = "RES_MSG_AUDITTRAIL";
                strarrResourceId[1] = "RES_LBL_ENTRIESFOUND";
                strarrResourceId[2] = "RES_BTN_BACKUPPERCASE";
                strarrResourceId[3] = "RES_LBL_SEARCHCRITERIANOTFOUND";


                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                ViewState["RES_MSG_AUDITTRAIL"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["EntriesFound"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdBack.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                dbgQueryList.EmptyDataText = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_SITE", "RES_MSG_QUERYID", "RES_LBL_SUBJECTID", "RES_LBL_INITIALS", "RES_LBL_STATUS", "RES_LBL_RULENAME", "RES_LBL_VISIT", "RES_LBL_SECTION", "RES_LBL_DATEANDTIME", "RES_LBL_LOGINID", "RES_GLBLUPD_COMMENTS" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["RES_LBL_SITE"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_QUERYID"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SUBJECTID"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_INITIALS"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_STATUS"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_RULENAME"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_VISIT"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SECTION"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DATEANDTIME"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_LOGINID"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RES_GLBLUPD_COMMENTS"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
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
        Function Name : GetPrintLogList
        Description : This Method is used to get print log list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetAuditLogList(int pIntCurrentPage)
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
                dtblPrintLog = objDBQuery.GetBulkClosedQueriesList(strTrialName, Convert.ToString(ViewState["SortExpression"]), intStartNum, intEndNum, ref intTotalRecords, Convert.ToString(Session["TimeDiffGMT"]));
                lblListHeading.Text = Convert.ToString(ViewState["RES_MSG_AUDITTRAIL"]) + " (" + intTotalRecords.ToString() + ") ";
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgQueryList.DataSource = dtblPrintLog;
                dbgQueryList.DataBind();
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
            GetAuditLogList(1);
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
        protected void dbgQueryList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkSiteIdentifier = (LinkButton)e.Row.Cells[0].FindControl("lnkSiteIdentifier");
                    LinkButton lnkQueryID = (LinkButton)e.Row.Cells[1].FindControl("lnkQueryID");
                    LinkButton lnkSubjectID = (LinkButton)e.Row.Cells[2].FindControl("lnkSubjectID");
                    LinkButton lnkSubjectInitials = (LinkButton)e.Row.Cells[3].FindControl("lnkSubjectInitials");
                    LinkButton lnkStatus = (LinkButton)e.Row.Cells[4].FindControl("lnkStatus");
                    LinkButton lnkRuleName = (LinkButton)e.Row.Cells[5].FindControl("lnkRuleName");
                    LinkButton lnkVisitName = (LinkButton)e.Row.Cells[6].FindControl("lnkVisitName");
                    LinkButton lnkSectionName = (LinkButton)e.Row.Cells[7].FindControl("lnkSectionName");
                    LinkButton lnkTimestamp = (LinkButton)e.Row.Cells[8].FindControl("lnkTimestamp");
                    LinkButton lnkLoginID = (LinkButton)e.Row.Cells[9].FindControl("lnkLoginID");
                    LinkButton lnkComments = (LinkButton)e.Row.Cells[10].FindControl("lnkComments");
                    lnkSiteIdentifier.Text = Convert.ToString(ViewState["RES_LBL_SITE"]);
                    lnkQueryID.Text = Convert.ToString(ViewState["RES_MSG_QUERYID"]);
                    lnkSubjectID.Text = Convert.ToString(ViewState["RES_LBL_SUBJECTID"]);
                    lnkSubjectInitials.Text = Convert.ToString(ViewState["RES_LBL_INITIALS"]);
                    lnkStatus.Text = Convert.ToString(ViewState["RES_LBL_STATUS"]);
                    lnkRuleName.Text = Convert.ToString(ViewState["RES_LBL_RULENAME"]);
                    lnkVisitName.Text = Convert.ToString(ViewState["RES_LBL_VISIT"]);
                    lnkSectionName.Text = Convert.ToString(ViewState["RES_LBL_SECTION"]);
                    lnkTimestamp.Text = Convert.ToString(ViewState["RES_LBL_DATEANDTIME"]);
                    lnkLoginID.Text = Convert.ToString(ViewState["RES_LBL_LOGINID"]);
                    lnkComments.Text = Convert.ToString(ViewState["RES_GLBLUPD_COMMENTS"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblSiteIdentifier = (Label)e.Row.Cells[0].FindControl("lblSiteIdentifier");
                    Label lblQueryID = (Label)e.Row.Cells[1].FindControl("lblQueryID");
                    Label lblSubjectID = (Label)e.Row.Cells[2].FindControl("lblSubjectID");
                    Label lblSubjectInitials = (Label)e.Row.Cells[3].FindControl("lblSubjectInitials");
                    Label lblStatus = (Label)e.Row.Cells[4].FindControl("lblStatus");
                    Label lblRuleName = (Label)e.Row.Cells[5].FindControl("lblRuleName");
                    Label lblVisitName = (Label)e.Row.Cells[6].FindControl("lblVisitName");
                    Label lblSectionName = (Label)e.Row.Cells[7].FindControl("lblSectionName");
                    Label lblTimestamp = (Label)e.Row.Cells[8].FindControl("lblTimestamp");
                    Label lblLoginID = (Label)e.Row.Cells[9].FindControl("lblLoginID");
                    Label lblComments = (Label)e.Row.Cells[10].FindControl("lblComments");

                    lblSiteIdentifier.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    lblQueryID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYID"));
                    lblSubjectID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTID"));
                    lblSubjectInitials.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTINITIALS"));
                    lblStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));
                    lblRuleName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RULENAME"));
                    lblVisitName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITNAME"));
                    lblSectionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME"));
                    lblTimestamp.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TIMESTAMP"));
                    lblLoginID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    lblComments.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENTS"));
                }
            }
            catch (Exception ExdbgPrintListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgPrintListRowDataBound);
            }
        }

        protected void cmdBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Queries/BulkQueryClose.aspx?PageSelected=BulkQueryClose&SearchValue=ALL");
        }

    }
}