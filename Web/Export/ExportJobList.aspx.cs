/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Queries
File Name : ExportJobList.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the Export Job List
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 07-Aug-2013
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
namespace Acceliant.Export
{
    public partial class ExportJobList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strSearchDisp = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        string strAllLocalized = string.Empty;
        private int intTotalRecords = 0;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);
        string strViewPermission = string.Empty;
        string strPrintPermission = string.Empty;
        string lstrFilePath = string.Empty;
        int intCheckBoxDisplayCount = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                Initialize();
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    ViewState["SortExpression"] = "FREQUENCYDATE ASC";
                    FilterList();
                    dbgList.Attributes["SortExpression"] = "FREQUENCYDATE ASC,";
                }
                cmdDeleteData.Attributes.Add("onclick", "javascript:return ValidateDelete('" + Convert.ToString(ViewState["RES_MSG_PLZSELECTATLEASTONESCHEDULE"]) + "','" + ViewState["RES_MSG_WANTTODELETESELECTEDITEMS"].ToString() + "')");
                if (Convert.ToString(ViewState["CreatePermission"]) == "1")
                    cmdCreate.Visible = true;
                else
                    cmdCreate.Visible = false;              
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
            Role objRole = new Role();

            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2600");
                if (dtblRole.Rows.Count > 0)
                {
                    strViewPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["ViewPermission"] = strViewPermission;
                    ViewState["CreatePermission"] = strViewPermission;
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
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                DelMethodWithParam delParam = new DelMethodWithParam(GetScheduleLog);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                lstrFilePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir") + strTrialName + "\\DataManager\\";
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
                string[] strarrResourceId = new string[11];
                strarrResourceId[0] = "RES_LBL_FILTER";
                strarrResourceId[1] = "RES_LBL_RESET";
                strarrResourceId[2] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[3] = "RES_LBL_SCHEDULELIST";
                strarrResourceId[4] = "RES_LBL_ENTRIESFOUND";
                strarrResourceId[5] = "RES_MSG_PLZSELECTATLEASTONESCHEDULE";
                strarrResourceId[6] = "RES_LNK_DELETE";
                strarrResourceId[7] = "RES_LBL_ALLOWSTODELTHEDATA";
                strarrResourceId[8] = "RES_MSG_WANTTODELETESELECTEDITEMS";
                strarrResourceId[9] = "RES_LBL_CREATE";
                strarrResourceId[10] = "RES_MSG_FILTERNOSPECIALCHARS";

                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgList.EmptyDataText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                //lblListHeading.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SCHEDULELIST"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["EntriesFound"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_PLZSELECTATLEASTONESCHEDULE"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_WANTTODELETESELECTEDITEMS"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdDeleteData.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdDeleteData.ToolTip = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdCreate.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();

                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_EXPORT", "RES_LBL_NAME", "RES_LNK_DATETIME", "RES_LBL_RENEWALFREQUENCY" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["RES_LBL_EXPORT"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_DATETIME"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_RENEWALFREQUENCY"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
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
        Function Name : GetScheduleLog
        Description : This Method is used to get schedule log list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetScheduleLog(int pIntCurrentPage)
        {
            DataTable dtblScheduleLog = new DataTable();
            string strResourceDesc = string.Empty;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            GlobalizationManager objGlobalization = null;
            try
            {
                objGlobalization = new GlobalizationManager();
                CoreLibrary.Export objDBExport = new CoreLibrary.Export();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblScheduleLog = objDBExport.GetScheduleLog("", strTrialName, strLoginID, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), pdbltzdiff.ToString(), intStartNum, intEndNum, ref intTotalRecords);
                //lblEntriesFound.Text = Convert.ToString(ViewState["EntriesFound"]) + " : " + intTotalRecords.ToString();
                lblListHeading.Text = Convert.ToString(ViewState["RES_LBL_SCHEDULELIST"]) + " (" + intTotalRecords.ToString() + ")";
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgList.DataSource = dtblScheduleLog;
                dbgList.DataBind();
                GridViewRow gvRow = dbgList.HeaderRow;
                CheckBox chkHeader = (CheckBox)gvRow.Cells[0].FindControl("chkHeader");
                if (dtblScheduleLog.Rows.Count == 0)
                {
                    chkHeader.Visible = false;
                    cmdDeleteData.Visible = false;
                    dbgList.Columns[0].Visible = false;
                }
                else
                {
                    if (intCheckBoxDisplayCount > 0)
                    {
                        chkHeader.Visible = true;
                        cmdDeleteData.Visible = true;
                        dbgList.Columns[0].Visible = true;
                    }
                    else
                    {
                        chkHeader.Visible = false;
                        cmdDeleteData.Visible = false;
                        dbgList.Columns[0].Visible = false;
                    }
                }
            }
            catch (Exception ExGetUserList)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetUserList);
            }
            finally
            {
                dtblScheduleLog.Dispose();
                objGlobalization = null;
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
            GridViewRow gvRow = dbgList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtJobName = (TextBox)gvRow.Cells[1].FindControl("txtJobName");
                TextBox txtFrequency = (TextBox)gvRow.Cells[3].FindControl("txtFrequency");
                txtJobName.Text = string.Empty;
                txtFrequency.Text = string.Empty;
                ViewState["txtJobName"] = string.Empty;
                ViewState["txtFrequency"] = string.Empty;
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetScheduleLog(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterList
        Description : This Method is used to filter the list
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
            GridViewRow gvRow = dbgList.HeaderRow;
            try
            {
            if (gvRow != null)
            {
                TextBox txtJobName = (TextBox)gvRow.Cells[1].FindControl("txtJobName");
                TextBox txtFrequency = (TextBox)gvRow.Cells[3].FindControl("txtFrequency");

                if (txtJobName.Text.Trim() != string.Empty)
                {
                    ViewState["txtJobName"] = txtJobName.Text.Trim();
                    strSearchText = txtJobName.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(JOBNAME) like upper('" + strSearchText + "') ";
                }

                if (txtFrequency.Text.Trim() != string.Empty)
                {
                    ViewState["txtFrequency"] = txtFrequency.Text.Trim();
                    strSearchText = txtFrequency.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(FREQUENCYTYPETODISP) like upper('" + strSearchText + "') ";
                }
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetScheduleLog(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            }
            catch (Exception ExFilterList)
            {
                AccLogHandler.LogException(strTrialName, ExFilterList);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteSchedule
        Description : This Method is used to Delete export schedule
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DeleteSchedule()
        {
            string lstrJobIDs = string.Empty;
            DBExport objDBExport = null;
            bool lblnDeleteStatus = false;
            try
            {
                foreach (GridViewRow dbgRow in dbgList.Rows)
                {
                    if (((CheckBox)dbgRow.FindControl("chkSelect")).Checked)
                    {
                        lstrJobIDs += ((HiddenField)dbgRow.FindControl("hinhJobID")).Value + ",";
                    }
                }
                lstrJobIDs = lstrJobIDs.TrimEnd(',');
                if (lstrJobIDs.Length > 0)
                {
                    objDBExport = new DBExport();
                    lblnDeleteStatus = objDBExport.DeleteSchedule(strTrialName, strLoginID, lstrJobIDs);
                }

            }
            catch (Exception ExDeleteSchedule)
            {
                AccLogHandler.LogException(strTrialName, ExDeleteSchedule);
            }
            finally
            {
            }
        }

        protected void dbgList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string lstrFileName = string.Empty;
            string lstrFileNamewithPath = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkJobNameHeader = (LinkButton)e.Row.Cells[1].FindControl("lnkJobNameHeader");
                    LinkButton lnkScheduleDateTime = (LinkButton)e.Row.Cells[2].FindControl("lnkScheduleDateTime");
                    LinkButton lnkFrequency = (LinkButton)e.Row.Cells[3].FindControl("lnkFrequency");

                    TextBox txtJobName = (TextBox)e.Row.Cells[1].FindControl("txtJobName");
                    TextBox txtFrequency = (TextBox)e.Row.Cells[3].FindControl("txtFrequency");

                    lnkJobNameHeader.Text = Convert.ToString(ViewState["RES_LBL_EXPORT"]);
                    lnkScheduleDateTime.Text = Convert.ToString(ViewState["RES_LNK_DATETIME"]);
                    lnkFrequency.Text = Convert.ToString(ViewState["RES_LBL_RENEWALFREQUENCY"]);

                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                    txtJobName.Text = Convert.ToString(ViewState["txtJobName"]);
                    txtFrequency.Text = Convert.ToString(ViewState["txtFrequency"]);
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HiddenField hinhJobID = (HiddenField)e.Row.Cells[0].FindControl("hinhJobID");
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    chkSelect.Attributes.Add("onclick", "javascript:return ChildClick('" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgList.ClientID + "')");
                    
                    HyperLink lnkJobName = (HyperLink)e.Row.Cells[1].FindControl("lnkJobName");
                    Label lblScheduleDateTime = (Label)e.Row.Cells[2].FindControl("lblScheduleDateTime");
                    Label lblFrequency = (Label)e.Row.Cells[3].FindControl("lblFrequency");
                    hinhJobID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBID"));
                    lnkJobName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBNAME"));
                    lblScheduleDateTime.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREQUENCYDATETODISP"));
                    lblFrequency.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREQUENCYTYPETODISP"));
                    chkSelect.Visible = true;
                    intCheckBoxDisplayCount = intCheckBoxDisplayCount + 1;
                    lnkJobName.NavigateUrl = "CreateModifiyExport.aspx?PageSelected=Export&Type=S&JOBID=" + hinhJobID.Value;
                }
            }
            catch (Exception ExdbgListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgListRowDataBound);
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
            DisplaySortedData(GetSortExpression(dbgList, e));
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
            GetScheduleLog(1);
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

        protected void cmdDeleteData_Click(object sender, EventArgs e)
        {
            DeleteSchedule();
            FilterList();
        }
    }
}