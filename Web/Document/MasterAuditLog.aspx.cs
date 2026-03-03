/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : MasterAuditLog.aspx.cs
Type : User Interface 
Description : This class is used to display the Master Audit Log
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Feb-2013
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

namespace Acceliant.Documents
{
    public partial class MasterAuditLog : System.Web.UI.Page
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
        public string strMsgUserSearchNoSpecialChars = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        string strFolderName = string.Empty;
        string strGLValues = string.Empty;
        string strFromPage = string.Empty;
        int intGLFolderID = 0;
        int intGLSiteID = 0;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER"; 

               
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strFromPage = Convert.ToString(Request.QueryString["FromPage"]);
                strFolderName = Convert.ToString(Request.QueryString["FolderName"]);
                LoadPage();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                Initialize();
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    if (strSearchValue != "")
                    {
                       ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                    }
                    ViewState["SortExpression"] = "FOLDERNAME ASC";
                    GetMasterAuditInfo(1);
                    dbgMasterAuditLog.Attributes["SortExpression"] = "FOLDERNAME ASC,";
                }
               // cmdFilter.Attributes.Add("onclick", "javascript:return ValidateSearch('" + txtName.ClientID + "','" + ViewState["MsgUserSearchNoSpecialChars"].ToString() + "')");
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
            }
        }

        #region LoadPage
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LoadPage
        Description   : This Method is used to load the page details
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void LoadPage()
        {
            try
            {
                string[] lstrarrValues = new string[5];
                strGLValues = Convert.ToString(Request.QueryString["Values"]);
                lstrarrValues = strGLValues.Split('*');

                if (lstrarrValues[2].ToString() != string.Empty)
                    intGLFolderID = Convert.ToInt32(lstrarrValues[2].ToString());

                if (lstrarrValues[3].ToString() != string.Empty)
                    intGLSiteID = Convert.ToInt32(lstrarrValues[3].ToString());

                if (intGLFolderID == 0)
                    intGLFolderID = intGLSiteID;
            
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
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
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                DelMethodWithParam delParam = new DelMethodWithParam(GetMasterAuditInfo);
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
            DBHelper objDBHelper = null;
            string strResourceDesc = string.Empty;
            int intCounter = 0;
            try
            {
                string[] strarrResourceId = { "RES_LBL_MASTERAUDITLOG",
                                              "RES_BTN_DELETE",
                                              "RES_LBL_TRIAL",
                                              "RES_LBL_SITE",
                                              "RES_LBL_INVESTIGATOR",
                                              "RES_LBL_GLOBAL",

                                              "RES_TBL_COLHDR_NAME",
                                              "RES_LBL_LOCATION",
                                              "RES_LBL_USER",
                                              "RES_LBL_ACTION",
                                              "RES_LBL_DATETIME",
                                              "RES_LBL_COMMENT",
                                              
                                              "RES_LBL_FILTER",
                                              "RES_LBL_RESET",
                                              "RES_MSG_USERSEARCHNOSPECIALCHARS",
                                              "RES_LBL_SEARCHCRITERIANOTFOUND",
                                              "RES_QRLEFTTOP_ALRT_INPFLTRVAL",
                                              "RES_BTN_BACKUPPERCASE"
                                            
                                            };
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                if (dtblResources.Rows.Count > 0)
                {
                    ViewState["MasterAuditList"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    ViewState["FolderName"] = strFolderName;
                }
                if (dtblResources.Rows.Count > 0)
                {
                    lblTrial.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " : " + strTrialName + " | ";
                    if (intGLSiteID == 0)
                    {
                        lblSite.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString()+ " : " +dtblResources.Rows[5]["RESOURCEVALUE"].ToString() + " | ";
                        lblInvestigator.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + " : "+ dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    }
                    else
                    {
                        lblSite.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + " : " +intGLSiteID.ToString();
                        lblInvestigator.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + " : " + Convert.ToString(objDBHelper.ExecuteScalar("SELECT INVNAME FROM SITE WHERE SITEID = " + intGLSiteID));
                    }
                }
                ViewState["NAME"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["LOCATION"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                dbgMasterAuditLog.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["USER"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                dbgMasterAuditLog.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["ACTION"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                dbgMasterAuditLog.Columns[3].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["DATETIME"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                dbgMasterAuditLog.Columns[4].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["COMMENTS"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                dbgMasterAuditLog.Columns[5].HeaderStyle.CssClass = "GridHeaderLink";


                cmdFilter.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdFilter.ToolTip = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                cmdReset.ToolTip = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["MsgUserSearchNoSpecialChars"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                dbgMasterAuditLog.EmptyDataText = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();

                cmdBack.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                cmdBack.ToolTip = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
               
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
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion

        #region GetMasterAuditInfo

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetMasterAuditInfo
        Description   : This Method is used to get Master Audit Log information
        Author        : R.SaravanaPerumal
        Arguments     : pIntCurrentPage
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetMasterAuditInfo(int pIntCurrentPage)
        {
            DataTable dtblMasterAuditLog = null;
            string strResourceDesc = string.Empty;
            string strWhereCondition = string.Empty;
            int intTotalRecords = 0;
            try
            {
                dtblMasterAuditLog = new DataTable();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblMasterAuditLog = GetMasterAuditInfo(strTrialName, ViewState["AdditionalWhereCondition"].ToString(),ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                lblMasterauditLog.Text = ViewState["MasterAuditList"].ToString() + "  ";
                lblFolder.Text = ViewState["FolderName"].ToString() + " : " + dtblMasterAuditLog.Rows.Count;
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgMasterAuditLog.DataSource = dtblMasterAuditLog;
                dbgMasterAuditLog.DataBind();

            }
            catch (Exception ex)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (dtblMasterAuditLog != null)
                {
                    dtblMasterAuditLog.Dispose();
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
            //txtName.Text = string.Empty;
            lblErrorMessage.Text = "";
            GetMasterAuditInfo(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        #endregion

        #region FilterAuditLog
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterAuditLog
        Description   : This Method is used to filter the AuditLog List
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterAuditLog()
        {
            strAdditionalWhereCondition = string.Empty;
            string strSearchText = string.Empty;
            string strStatus = string.Empty;
            GridViewRow gvRow = dbgMasterAuditLog.HeaderRow;
            TextBox txtName = (TextBox)gvRow.Cells[0].FindControl("txtName");
            if (txtName.Text.Trim() != string.Empty)
            {
                strSearchText = txtName.Text.Replace('*', '%');
                strAdditionalWhereCondition = " WHERE UPPER(FILENAME) LIKE UPPER('" + strSearchText + "') ";
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetMasterAuditInfo(1);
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
           FilterAuditLog();
        }

        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description   : This Method is used to sort the list
        Author        : R.SaravanaPerumal
        Arguments     : gridview, gridvieweventargs
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgMasterAuditLog, e));
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description   : This Method is used to get sort expression for the list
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
        Description   : This Method is used to display sorted data for the list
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
            GetMasterAuditInfo(1);
         
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description   : This Method is used to modify sorted expression for the list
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
                LinkButton lnkName = (LinkButton)dbgRow.Cells[i].FindControl("lnkName");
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

        protected void dbgMasterAuditLog_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            Document objDocument = null;
            string strResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            DBHelper objDBHelper = null;
            DateTime dteLocalTimeZone;
            try
            {
                objDocument = new Document();
                objDBHelper = new DBHelper(strTrialName);
                if (e.Row.RowType == DataControlRowType.Header)
                {
                   DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                   LinkButton lnkName = (LinkButton)e.Row.Cells[0].FindControl("lnkName");
                   TextBox txtName = (TextBox)e.Row.Cells[0].FindControl("txtName");
                   Label lblHeaderLocation = (Label)e.Row.Cells[1].FindControl("lblHeaderLocation");
                   Label lblHederUser = (Label)e.Row.Cells[2].FindControl("lblHederUser");
                   Label lblHeaderAction = (Label)e.Row.Cells[3].FindControl("lblHeaderAction");
                   Label lblHeaderDateTime = (Label)e.Row.Cells[4].FindControl("lblHeaderDateTime");
                   Label lblHeaderComment = (Label)e.Row.Cells[5].FindControl("lblHeaderComment");
                   lnkName.Text = ViewState["NAME"].ToString();
                   lblHeaderLocation.Text = ViewState["LOCATION"].ToString();
                   lblHederUser.Text = ViewState["USER"].ToString();
                   lblHeaderAction.Text = ViewState["ACTION"].ToString();
                   lblHeaderDateTime.Text = ViewState["DATETIME"].ToString();
                   lblHeaderComment.Text = ViewState["COMMENTS"].ToString();
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    Label lblName = (Label)e.Row.Cells[0].FindControl("lblName");//
                    Image imgFile = (Image)e.Row.Cells[0].FindControl("imgFile");
                    Label lblLocation = (Label)e.Row.Cells[0].FindControl("lblLocation");
                    Label lblUser = (Label)e.Row.Cells[0].FindControl("lblUser");
                    Label lblAction = (Label)e.Row.Cells[0].FindControl("lblAction");
                    Label lblDateTime = (Label)e.Row.Cells[0].FindControl("lblDateTime");
                    Label lblComment = (Label)e.Row.Cells[0].FindControl("lblComment");
                    HiddenField hinhAuditFlag = (HiddenField)e.Row.Cells[0].FindControl("hinhAuditFlag");


                    lblName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FILENAME"));
                    lblLocation.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DOCLOCATION"));
                    hinhAuditFlag.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "AUDITFLAG"));
                    lblUser.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    lblAction.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ACTION"));
                    dteLocalTimeZone = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "DATETIMESTAMP"));
                    lblComment.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REMARK"));
                    lblDateTime.Text = objDocument.GetLocalTimeZone(dteLocalTimeZone, Session["TimeDiffGMT"].ToString());

                    if (hinhAuditFlag.Value == "d")
                        imgFile.ImageUrl = "../Images/documentIcon.png";
                    else
                        imgFile.ImageUrl = "../Images/icon_folder.png";
         
                                
                }
            }
            catch (Exception ExdbgUserListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgUserListRowDataBound);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objDocument != null)
                {
                    objDocument = null;
                }
            }
        }

        /*
        -----------------------------------------------------------------------------
        Function Name : GetMasterAuditInfo 
        Description   : Gets the Master AuditInfo
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName,pstrWhereCondition,pstrSortExpression,intStartNum,intEndNum, ref intCount
        Returns       : DataTable
        -----------------------------------------------------------------------------
        */
        public DataTable GetMasterAuditInfo(string pstrTrialName, string pstrWhereCondition, string pstrSortExpression, int intStartNum, int intEndNum, ref int intCount)
        {
            string strAuditQuery = string.Empty;
            string strSQL = string.Empty;
            string strAuditCount = string.Empty;
            DataTable dtblMasterAuditLog = null;
            DBHelper objDBHelper = null;
            string strTimeDiff = string.Empty;
            try
            {
                strTimeDiff = Session["TimeDiffGMT"].ToString();
                dtblMasterAuditLog = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
               strSQL = "SELECT COUNT(*) FROM DOCAUDITTRIALS WHERE  SITEID IS NULL";
               intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
               if (Configuration.DefaultConnection.ToUpper() == strOracle)
               {
                   strAuditQuery = "SELECT FOLDERNAME, NVL(FILENAME,FOLDERNAME)AS FILENAME, DOCLOCATION, LOGINID, ACTION, DATETIMESTAMP,SELECTDATE, REMARK, AUDITFLAG, RANK FROM ";
                   strAuditQuery += " (SELECT FOLDERNAME, NVL(FILENAME,FOLDERNAME)AS FILENAME, DOCLOCATION, LOGINID, ACTION, DATETIMESTAMP,SELECTDATE, REMARK, AUDITFLAG, ROW_NUMBER() OVER (ORDER BY SELECTDATE DESC) AS RANK FROM ";
                   strAuditQuery += " (SELECT GETFOLDERNAME(FOLDERID) AS FOLDERNAME,GETDOCFILENAME(DOCID) FILENAME, CASE AUDITFLAG WHEN  'd' THEN SUBSTR(GETDOCPATH(FOLDERID),2) WHEN  ";
                   strAuditQuery += " 'f' THEN SUBSTR(GETFOLDERPATH(FOLDERID),2) END AS DOCLOCATION,LOGINID, ACTION, TO_CHAR(TIMESTAMP,'mm/dd/yyyy hh24:mi:ss') AS DATETIMESTAMP,TIMESTAMP AS SELECTDATE, REMARK, AUDITFLAG FROM DOCAUDITTRIALS WHERE ";
               }
               else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
               {
                   strAuditQuery = "SELECT FOLDERNAME, ISNULL(FILENAME,FOLDERNAME)AS FILENAME, DOCLOCATION, LOGINID, ACTION, DATETIMESTAMP,SELECTDATE, REMARK, AUDITFLAG, RANK FROM ";
                   strAuditQuery += "(SELECT FOLDERNAME, ISNULL(FILENAME,FOLDERNAME)AS FILENAME, DOCLOCATION, LOGINID, ACTION, DATETIMESTAMP,SELECTDATE, REMARK, AUDITFLAG, ";
                   strAuditQuery += " ROW_NUMBER() OVER (ORDER BY SELECTDATE DESC) AS RANK FROM  (SELECT dbo.GETFOLDERNAME(FOLDERID) AS FOLDERNAME, ";
                   strAuditQuery +=" dbo.GETDOCFILENAME(DOCID) FILENAME, CASE AUDITFLAG WHEN  'd' THEN SUBSTRING(dbo.GETDOCPATH(FOLDERID), 2, LEN(dbo.GETDOCPATH(FOLDERID))) WHEN ";
                   strAuditQuery +=" 'f' THEN  SUBSTRING(dbo.GETFOLDERPATH(FOLDERID), 2, LEN(dbo.GETFOLDERPATH(FOLDERID))) ";
                   strAuditQuery += " END AS DOCLOCATION,LOGINID, ACTION,Replace(CONVERT(varchar, DATEADD(mi,(" + strTimeDiff + "*60),TIMESTAMP),106),' ','-') + ' ' ";
                   strAuditQuery += " + CONVERT(varchar, DATEADD(mi,("+strTimeDiff+ "*60),TIMESTAMP),108) AS DATETIMESTAMP,TIMESTAMP AS SELECTDATE, REMARK,AUDITFLAG FROM DOCAUDITTRIALS WHERE ";
               }
               if(intGLSiteID == 0)
                   strAuditQuery += " SITEID IS NULL) A ";
               else
                   strAuditQuery += " SITEID = " + intGLSiteID + ") A";

               strAuditQuery += " ) B ";

               if (pstrWhereCondition != "")
               {
                   strAuditQuery += pstrWhereCondition;
                   strAuditQuery += " AND RANK BETWEEN " + intStartNum + " AND " + intEndNum;
               }
               else
               {
                   strAuditQuery += " WHERE RANK BETWEEN " + intStartNum + " AND " + intEndNum;
               }

               dtblMasterAuditLog = objDBHelper.FillDataTable(strAuditQuery);
               return dtblMasterAuditLog;

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
                return null;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblMasterAuditLog != null)
                {
                    dtblMasterAuditLog.Dispose();
                }
            }
        }

        protected void cmdBack_Click(object sender, EventArgs e)
        {
            Server.Transfer("MasterContent.aspx");
        }

    }
}