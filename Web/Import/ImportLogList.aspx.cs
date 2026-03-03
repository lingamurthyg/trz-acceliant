/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Queries
File Name : ImportLogList.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the Import Log List
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 06-Aug-2013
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
namespace Acceliant.Import
{
    public partial class ImportLogList : System.Web.UI.Page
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
        public int intCheckBoxDisplayCount = 0;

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
                    ViewState["SortExpression"] = "IMPORTID ASC";
                    FilterList();
                    dbgList.Attributes["SortExpression"] = "IMPORTID ASC,";
                }
                cmdDeleteData.Attributes.Add("onclick", "javascript:return ValidateDelete('" + Convert.ToString(ViewState["RES_MSG_SELECTATLEASTONEIMPORTJOB"]) + "','" + ViewState["RES_MSG_WANTTODELETESELECTEDITEMS"].ToString() + "')");
                GridViewRow gvRow = dbgList.HeaderRow;
                TextBox txtCreatedBy = null;
                TextBox txtSubmittedBy = null;       
                if (gvRow != null)
                {
                    txtCreatedBy = (TextBox)gvRow.Cells[0].FindControl("txtCreatedBy");
                    txtSubmittedBy = (TextBox)gvRow.Cells[0].FindControl("txtSubmittedBy");
                    cmdFilter.Attributes.Add("onclick", "javascript:return ValidateSearch('" + txtCreatedBy.ClientID + "', '" + txtSubmittedBy.ClientID + "','" + ViewState["MsgFilterNoSpecialChars"].ToString() + "')");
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
                DelMethodWithParam delParam = new DelMethodWithParam(ShowImportLog);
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
                string[] strarrResourceId = new string[13];
                strarrResourceId[0] = "RES_LBL_FILTER";
                strarrResourceId[1] = "RES_LBL_RESET";
                strarrResourceId[2] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[3] = "RES_LBL_IMPORTLOG";
                strarrResourceId[4] = "RES_LBL_ENTRIESFOUND";
                strarrResourceId[5] = "RES_MSG_SELECTATLEASTONEIMPORTJOB";
                strarrResourceId[6] = "RES_BTN_DELETEDATA";
                strarrResourceId[7] = "RES_LBL_ALLOWSTODELTHEDATA";
                strarrResourceId[8] = "RES_MSG_WANTTODELETESELECTEDITEMS";
                strarrResourceId[9] = "RES_LNK_LOADERROR";
                strarrResourceId[10] = "RES_LNK_VERIFYERROR";
                strarrResourceId[11] = "RES_LNK_SUBMITLOG";
                strarrResourceId[12] = "RES_MSG_FILTERNOSPECIALCHARS";

                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgList.EmptyDataText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                //lblListHeading.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_IMPORTLOG"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["EntriesFound"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_SELECTATLEASTONEIMPORTJOB"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_WANTTODELETESELECTEDITEMS"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdDeleteData.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdDeleteData.ToolTip = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_LOADERROR"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_VERIFYERROR"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_SUBMITLOG"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();

                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_ID", "RES_LNK_DATETIME", "RES_LBL_CREATEDBY", "RES_LNK_SUBMITTED", "RES_LBL_STATUS", "RES_LNK_FILENAMECAPS", "RES_LNK_IMPORTSPEC", "RES_LBL_VERSION", "RES_LBL_COMMENT" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["RES_LBL_ID"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_DATETIME"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_CREATEDBY"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_SUBMITTED"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_STATUS"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_FILENAMECAPS"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_IMPORTSPEC"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_VERSION"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_COMMENT"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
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
        Function Name : ShowImportLog
        Description : This Method is used to get show import log list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ShowImportLog(int pIntCurrentPage)
        {
            DataTable dtblImportLog = new DataTable();
            string strResourceDesc = string.Empty;
            try
            {
                ImportData objDBImport = new ImportData();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblImportLog = objDBImport.ShowImportLog(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                lblListHeading.Text = Convert.ToString(ViewState["RES_LBL_IMPORTLOG"]) + " (" + intTotalRecords.ToString() + ")";
                //lblEntriesFound.Text = Convert.ToString(ViewState["EntriesFound"]) + " : " + intTotalRecords.ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgList.DataSource = dtblImportLog;
                dbgList.DataBind();
                GridViewRow gvRow = dbgList.HeaderRow;
                CheckBox chkHeader = (CheckBox)gvRow.Cells[0].FindControl("chkHeader");
                if (dtblImportLog.Rows.Count == 0)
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
                dtblImportLog.Dispose();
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
                TextBox txtCreatedBy = (TextBox)gvRow.Cells[3].FindControl("txtCreatedBy");
                TextBox txtSubmittedBy = (TextBox)gvRow.Cells[4].FindControl("txtSubmittedBy");
                txtCreatedBy.Text = string.Empty;
                txtSubmittedBy.Text = string.Empty;
                ViewState["txtCreatedBy"] = string.Empty;
                ViewState["txtSubmittedBy"] = string.Empty;
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            ShowImportLog(1);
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
                TextBox txtCreatedBy = (TextBox)gvRow.Cells[3].FindControl("txtCreatedBy");
                TextBox txtSubmittedBy = (TextBox)gvRow.Cells[4].FindControl("txtSubmittedBy");

                if (txtCreatedBy.Text.Trim() != string.Empty)
                {
                    ViewState["txtCreatedBy"] = txtCreatedBy.Text.Trim();
                    strSearchText = txtCreatedBy.Text.Replace('*', '%');
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(CREATEDBY) like upper('" + strSearchText + "') ";
                    else
                        strAdditionalWhereCondition = " WHERE upper(CREATEDBY) like upper('" + strSearchText + "') ";
                }

                if (txtSubmittedBy.Text.Trim() != string.Empty)
                {
                    ViewState["txtSubmittedBy"] = txtSubmittedBy.Text.Trim();
                    strSearchText = txtSubmittedBy.Text.Replace('*', '%');
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(SUBMITTEDBY) like upper('" + strSearchText + "') ";
                    else
                        strAdditionalWhereCondition = " WHERE upper(SUBMITTEDBY) like upper('" + strSearchText + "') ";
                }
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            ShowImportLog(1);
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
        Function Name : DeleteData
        Description : This Method is used to Delete Imported Subject Data
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool DeleteData()
        {
            string lstrImportIds = string.Empty;
            ImportData objDBExport = null;
            bool lblnDeleteStatus = false;
            string lstrErrorMessge = string.Empty;
            string lstrResourceDesc = string.Empty;
            bool lblReturn = false;
            try
            {
                lblErrorMessage.Text = string.Empty;
                GlobalizationManager objGlobalization = new GlobalizationManager();
                foreach (GridViewRow dbgRow in dbgList.Rows)
                {
                    if (((CheckBox)dbgRow.FindControl("chkSelect")).Checked)
                    {
                        lstrImportIds += ((HiddenField)dbgRow.FindControl("hinhImportID")).Value + ",";
                    }
                }
                lstrImportIds = lstrImportIds.TrimEnd(',');
                if (lstrImportIds.Length > 0)
                {
                    objDBExport = new ImportData();
                    lblnDeleteStatus = objDBExport.DeleteData(strTrialName, strLoginID, strLanguage, lstrImportIds, ref lstrErrorMessge);
                    lblReturn = lblnDeleteStatus;
                    if(lstrErrorMessge!=string.Empty)
                    {
                        lblErrorMessage.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_DELETEIMPORTDATALOCKED", ref lstrResourceDesc);
                        lblErrorMessage.Text = lblErrorMessage.Text.Replace("%%", lstrImportIds);
                        lblReturn = false;
                    }
                }
            }
            catch (Exception ExDeleteData)
            {
                AccLogHandler.LogException(strTrialName, ExDeleteData);
            }
            return lblReturn;
        }

        protected void dbgList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string lstrFileName = string.Empty;
            string lstrFileNamewithPath = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkImportID = (LinkButton)e.Row.Cells[1].FindControl("lnkImportID");
                    LinkButton lnkCreatedDateTime = (LinkButton)e.Row.Cells[2].FindControl("lnkCreatedDateTime");
                    LinkButton lnkCreatedBy = (LinkButton)e.Row.Cells[3].FindControl("lnkCreatedBy");
                    LinkButton lnkSubmittedBy = (LinkButton)e.Row.Cells[4].FindControl("lnkSubmittedBy");
                    LinkButton lnkStatus = (LinkButton)e.Row.Cells[5].FindControl("lnkStatus");
                    LinkButton lnkFileName = (LinkButton)e.Row.Cells[6].FindControl("lnkFileName");
                    LinkButton lnkMapName = (LinkButton)e.Row.Cells[7].FindControl("lnkMapName");
                    LinkButton lnkVersion = (LinkButton)e.Row.Cells[8].FindControl("lnkVersion");
                    LinkButton lnkComments = (LinkButton)e.Row.Cells[9].FindControl("lnkComments");

                    TextBox txtCreatedBy = (TextBox)e.Row.Cells[3].FindControl("txtCreatedBy");
                    TextBox txtSubmittedBy = (TextBox)e.Row.Cells[4].FindControl("txtSubmittedBy");

                    lnkImportID.Text = Convert.ToString(ViewState["RES_LBL_ID"]);
                    lnkCreatedDateTime.Text = Convert.ToString(ViewState["RES_LNK_DATETIME"]);
                    lnkCreatedBy.Text = Convert.ToString(ViewState["RES_LBL_CREATEDBY"]);
                    lnkSubmittedBy.Text = Convert.ToString(ViewState["RES_LNK_SUBMITTED"]);
                    lnkStatus.Text = Convert.ToString(ViewState["RES_LBL_STATUS"]);
                    lnkFileName.Text = Convert.ToString(ViewState["RES_LNK_FILENAMECAPS"]);
                    lnkMapName.Text = Convert.ToString(ViewState["RES_LNK_IMPORTSPEC"]);
                    lnkVersion.Text = Convert.ToString(ViewState["RES_LBL_VERSION"]);
                    lnkComments.Text = Convert.ToString(ViewState["RES_LBL_COMMENT"]);

                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                    txtCreatedBy.Text = Convert.ToString(ViewState["txtCreatedBy"]);
                    txtSubmittedBy.Text = Convert.ToString(ViewState["txtSubmittedBy"]);
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    
                    HiddenField hinhImportID = (HiddenField)e.Row.Cells[0].FindControl("hinhImportID");
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    chkSelect.Attributes.Add("onclick", "javascript:return ChildClick('" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgList.ClientID + "')");
                    
                    LinkButton lkbImportID = (LinkButton)e.Row.Cells[1].FindControl("lkbImportID");
                    Label lblCreatedDateTime = (Label)e.Row.Cells[2].FindControl("lblCreatedDateTime");
                    Label lblCreatedBy = (Label)e.Row.Cells[3].FindControl("lblCreatedBy");
                    Label lblSubmittedBy = (Label)e.Row.Cells[4].FindControl("lblSubmittedBy");
                    Label lblStatus = (Label)e.Row.Cells[5].FindControl("lblStatus");
                    Label lblFileName = (Label)e.Row.Cells[6].FindControl("lblFileName");
                    Label lblMapName = (Label)e.Row.Cells[7].FindControl("lblMapName");
                    Label lblVersion = (Label)e.Row.Cells[8].FindControl("lblVersion");
                    Label lblComments = (Label)e.Row.Cells[9].FindControl("lblComments");
                    LinkButton lkbLoadLog = (LinkButton)e.Row.Cells[10].FindControl("lkbLoadLog");

                    lstrFileName = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FILENAME"));
                    lstrFileNamewithPath = lstrFilePath + "\\" + lstrFileName;
                    hinhImportID.Value= Convert.ToString(DataBinder.Eval(e.Row.DataItem, "IMPORTID"));
                    lkbImportID.Text = hinhImportID.Value;
                    lblCreatedDateTime.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CREATIONDATE"));
                    lblCreatedBy.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CREATEDBY"));
                    lblSubmittedBy.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBMITTEDBY"));
                    lblStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));
                    lblFileName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FILENAME"));
                    lblMapName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MAPNAME"));
                    lblVersion.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CTVERSION"));
                    lblComments.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENTS"));
                    chkSelect.Visible = false;
                    if (lblStatus.Text.Trim() == "SUBMITTED")
                    {
                        chkSelect.Visible = true;
                        intCheckBoxDisplayCount = intCheckBoxDisplayCount + 1;
                    }
                    lkbImportID.Attributes.Add("onclick", "return ShowPrintFile('../DownloadFile.aspx?FileAction=Save&FILENAME=" + Server.UrlEncode(lstrFileName) + "&FilePath=" + Server.UrlEncode(lstrFileNamewithPath) + "')");
                    lstrFileName = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CTVERSION")) + "_" + hinhImportID.Value;
                    if (lblStatus.Text.Trim() == "LOAD FAILED")
                    {
                        lkbLoadLog.Text = Convert.ToString(ViewState["RES_LNK_LOADERROR"]);
                        lstrFileName = lstrFileName + "_LoadLog.txt";
                    }
                    else if (lblStatus.Text.Trim() == "VERIFICATION FAILED")
                    {
                        lkbLoadLog.Text = Convert.ToString(ViewState["RES_LNK_VERIFYERROR"]);
                        lstrFileName = lstrFileName + "_VerifyLog.txt";
                    }
                    else if (lblStatus.Text.Trim() == "SUBMITTED" || lblStatus.Text.Trim() == "SUBMIT FAILED")
                    {
                        lkbLoadLog.Text = Convert.ToString(ViewState["RES_LNK_SUBMITLOG"]);
                        lstrFileName = lstrFileName + "SubmitData.txt";
                    }
                    lstrFileNamewithPath = lstrFilePath + "\\" + lstrFileName;
                    if (strViewPermission=="1")
                        lkbLoadLog.Attributes.Add("onclick", "return ShowPrintFile('../DownloadFile.aspx?FileAction=Save&FILENAME=" + Server.UrlEncode(lstrFileName) + "&FilePath=" + Server.UrlEncode(lstrFileNamewithPath) + "')");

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
            ShowImportLog(1);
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
            if (DeleteData())
                FilterList();
        }
    }
}