/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : MasterContent.aspx.cs
Type : User Interface 
Description : This class is used to display the Master Conetent for Global/Site CheckList and Folders
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 11-Feb-2013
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
using System.Text;

namespace Acceliant.Documents
{
    public partial class MasterContent : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strFromFolder = string.Empty;
        string strFlag = string.Empty;
        string strFolderID = string.Empty;
        string strFolderName = string.Empty;
        public string strSiteID = string.Empty;
        string strFromPage = string.Empty;
        string strDocID = string.Empty;
        string strContainsData = string.Empty;
        public string strDeleteConfirmMsg = string.Empty;
        string strDeleteFlag = string.Empty;
        string strFirstLevelVal = string.Empty;
        public string strAdminPermission = string.Empty;
        public string strGFNonePermission = string.Empty;
        public string strGFViewPermission = string.Empty;
        public string strGFModifyPermission = string.Empty;
        public string strGFDeletePermission = string.Empty;
        public string strSiteNonePermission = string.Empty;
        public string strSiteViewPermission = string.Empty;
        public string strModifyPermission = string.Empty;
        public string strDeletePermission = string.Empty;
        // Added from Doument Master
        string FolderName = string.Empty;
        public string strBackFillCheckList = string.Empty;
        string strSite = string.Empty;
        string strFlag1 = string.Empty;
        string strCheckList = string.Empty;
        string strViewAllSitesAndCancel = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public string strClassName = string.Empty;
        public string strTopCheckList = string.Empty;
        public string strClientID = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                strFlag = "1";
                strContainsData = "0";
                ViewState["ACTIONTYPE"] = Convert.ToString(Request.QueryString["Action"]);
                strFromFolder = Convert.ToString(Request.QueryString["FromFolder"]);
                ViewState["FOLDERID"] = Convert.ToString(Request.QueryString["FolderID"]);
                strDocID = Convert.ToString(Request.QueryString["DocID"]);
                strFolderName = Convert.ToString(Request.QueryString["FolderName"]);
                strSiteID = Convert.ToString(Request.QueryString["SiteID"]);
                strFromPage = Convert.ToString(Request.QueryString["FromPage"]);
                strDeleteFlag = Convert.ToString(Request.QueryString["DeleteFlag"]);
                strFirstLevelVal = Convert.ToString(Request.QueryString["FirstLevel"]);
                if (strSiteID == "0")
                {
                    strFromFolder = "Global";
                }
                if (Convert.ToString(ViewState["AdminPermission"]) == string.Empty)
                {
                    GetPermissions();
                }
                if (strGFNonePermission == "1" && strSiteNonePermission == "1")
                {
                    Response.Redirect("../Portal/Home.aspx?FromDocs=1",false);
                    System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
                SetPrivilege();
                Localization();
                Initialize();
                CheckClipboard();
                if (!IsPostBack)
                {
                    if ((string.IsNullOrEmpty(strFromFolder)) || (strFromFolder == " GlobalFolder") || (strFromFolder == "Global"))
                        FillGlobalOptions(cboGlobalOptions, "F", "", "");
                    else
                        FillSiteOptions(cboGlobalOptions, "F", "", "");

                    if (Session["radSelected"] == null)
                    {
                        radInvestigator.Checked = true;

                        lblTotal.Text = ViewState["TOTALINVESTIGATOR"].ToString() + " :";

                    }
                    else if (Convert.ToString(Session["radSelected"]) == "Site")
                    {
                        radSite.Checked = true;
                        lblFilterName.Text = strSite;
                        lblSelectedOption.Text = strSite + " - ";
                        lblTotal.Text = ViewState["TOTALSITES"].ToString() + " :";
                        strFlag = "1";
                    }
                    else if (Convert.ToString(Session["radSelected"]) == "I")
                    {
                        radInvestigator.Checked = true;
                        lblTotal.Text = ViewState["TOTALINVESTIGATOR"].ToString() + " :";
                        strFlag = "1";
                    }
                    if (Convert.ToString(Session["txtFilter"]) != string.Empty)
                    {
                        FilterString("1");
                        txtFilter.Text = Convert.ToString(Session["txtFilter"]);

                    }
                    else
                        ViewState["AdditionalWhereCondition"] = string.Empty;

                    string lstrAssignedSiteID = string.Empty;
                    if (Convert.ToString(ViewState["AssignedSiteIds"]) == string.Empty)
                        ViewState["AssignedSiteIds"] = GetSiteListForAUser(strLoginID,ref lstrAssignedSiteID);
                    if (Convert.ToString(Session["txtFilter"]) == string.Empty && lstrAssignedSiteID != string.Empty)
                        GetSiteList();                  
                    LoadPage();
                }

                if (ViewState["ACTIONTYPE"] != null)
                {
                    if (ViewState["ACTIONTYPE"].ToString() == "d")
                    {
                        if (strDeleteFlag == "1")
                            DeleteVersions("G");
                        else
                            DeleteFolderDocs(Convert.ToString(ViewState["FOLDERID"]), strDocID);

                    }
                }
                cmdDelete.Attributes.Add("onclick", "javascript:return ClientCheck('Delete','" + dbgMasterContent.ClientID + "','" + ViewState["DeleteMsg"].ToString() + "')");
                cmdCopy.Attributes.Add("onclick", "javascript:return ClientCheck('Copy','" + dbgMasterContent.ClientID + "','" + ViewState["CopyMsg"].ToString() + "')");
                cmdMove.Attributes.Add("onclick", "javascript:return ClientCheck('Move','" + dbgMasterContent.ClientID + "','" + ViewState["MoveMsg"].ToString() + "')");
                cmdPaste.Attributes.Add("onclick", "javascript:return PasteFolder('" + strSiteID + "','" + ViewState["PasteMsg"].ToString() + "')");
                GridViewRow gvRow = dbgMasterContent.HeaderRow;
                TextBox txtFilters = null;
                if (gvRow != null)
                {
                    txtFilters = (TextBox)gvRow.Cells[0].FindControl("txtFilter");                  
                }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        #region SetPrivilege
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SetPrivilege
        Description   : This Method is used to set the privilege
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SetPrivilege()
        {
            try
            {
                if (strGFViewPermission == "1" && (strFromFolder == "Global" || strFromFolder == "GlobalFolder" || string.IsNullOrEmpty(strFromFolder)))
                {
                    cmdMove.Visible = false;
                    cmdDelete.Visible = false;
                    cmdPaste.Visible = false;
                }
                else if (strSiteViewPermission == "1" && (strFromFolder == "Site" || strFromFolder == "SiteFolder"))
                {
                    cmdMove.Visible = false;
                    cmdDelete.Visible = false;
                    cmdPaste.Visible = false;
                    cmdCopy.Visible = false;
                }
                else if (strGFModifyPermission == "1" && (strFromFolder == "Global" || strFromFolder == "GlobalFolder" || string.IsNullOrEmpty(strFromFolder)))
                {
                    cmdDelete.Visible = false;
                }
                else if (strModifyPermission == "1" && (strFromFolder == "Site" || strFromFolder == "SiteFolder"))
                {
                    cmdDelete.Visible = false;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion

        #region Initialize
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description   : This Method is used to initialize the values on load
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void Initialize()
        {
            DBHelper objDBHelper = null;
            string lstrSQL = string.Empty;
            string lstrFldIdSQL = string.Empty;
            int lintCount = -1;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                if (strSiteID != "" && strSiteID != null)
                {
                    lstrSQL = "SELECT COUNT(*) FROM FOLDER WHERE SITEID = " + strSiteID + " AND HEIGHT = 0";
                    lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));
                }

                if (lintCount > 0)
                    lstrFldIdSQL = lstrSQL = "SELECT FOLDERID FROM FOLDER WHERE SITEID = " + strSiteID + " AND HEIGHT = 0";


                if (strFromFolder == null || ViewState["FOLDERID"] == null || strFromFolder == "GlobalFolder")
                {
                    if ((ViewState["FOLDERID"] == null) && (strSiteID != null && strSiteID != ""))
                    {
                        if (lintCount > 0)
                            ViewState["FOLDERID"] = objDBHelper.ExecuteScalar(lstrFldIdSQL).ToString();
                    }
                    else
                    {
                        if (ViewState["FOLDERID"] == null)
                            ViewState["FOLDERID"] = "0";
                    }
                }
                else if (strFromFolder == "Site" || strFromFolder == "SiteFolder")
                {
                    if (ViewState["FOLDERID"] == null)
                        if (lintCount > 0)
                            ViewState["FOLDERID"] = objDBHelper.ExecuteScalar(lstrFldIdSQL).ToString();
                }
                if (strFromFolder == "Global" && ViewState["ACTIONTYPE"] == null)
                    ViewState["FOLDERID"] = null;
                else if (strFromFolder == "Site")
                    ViewState["SiteId"] = strSiteID;
                else if (strFromFolder == "SiteFolder")
                {
                    ViewState["SiteId"] = strSiteID;
                }

                if (ViewState["ACTIONTYPE"] != null)
                {
                    if (ViewState["ACTIONTYPE"].ToString() == "c" || ViewState["ACTIONTYPE"].ToString() == "m")
                        GetClipboardInfo(strSiteID, Convert.ToString(ViewState["FOLDERID"]), strDocID);
                }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        #endregion

        #region LoadPage

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LoadPage
        Description   : This Method is used to Load the page details
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public void LoadPage()
        {
            string lstrFolderId = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                if (strFromFolder == null || strFromFolder == "")
                {
                    GetFolders("0");
                }
                else if (strFromFolder == "SiteFolder" || strFromFolder == "GlobalFolder")
                {
                    GetFolders(Convert.ToString(ViewState["FOLDERID"]));
                }
                else
                {
                    if (strFromFolder == "Global")
                        GetFolders(strSiteID);
                    else
                    {
                        string lstrSQL = "SELECT FOLDERID FROM FOLDER WHERE SITEID = " + strSiteID + " AND FOLDERID = PARENTFOLDERID";
                        lstrFolderId = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));
                        if (lstrFolderId != "")
                            GetFoldersForSite(strSiteID);
                    }
                }
                GetFolderPath();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        #endregion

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
           
            int intRoleId = 0;      
            try
            {
               
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
              using(DataTable  dtblRole = Role.GetGlobalPrivilege(intRoleId,strClientID,"2500,25001,25002,25003,25004,25100,25101,25102,25103"))
              {
                  if (dtblRole.Rows.Count > 0)
                  {
                      strAdminPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                      strGFNonePermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                      strGFViewPermission = dtblRole.Rows[2]["PERMISSION"].ToString();
                      strGFModifyPermission = dtblRole.Rows[3]["PERMISSION"].ToString();
                      strGFDeletePermission = dtblRole.Rows[4]["PERMISSION"].ToString();
                      strSiteNonePermission = dtblRole.Rows[5]["PERMISSION"].ToString();
                      strSiteViewPermission = dtblRole.Rows[6]["PERMISSION"].ToString();
                      strModifyPermission = dtblRole.Rows[7]["PERMISSION"].ToString();
                      strDeletePermission = dtblRole.Rows[8]["PERMISSION"].ToString();
                      ViewState["AdminPermission"] = strAdminPermission;
                      ViewState["GFNonePermission"] = strGFNonePermission;
                      ViewState["GFViewPermission"] = strGFViewPermission;
                      ViewState["GFModifyPermission"] = strGFModifyPermission;
                      ViewState["GFDeletePermission"] = strGFDeletePermission;
                      ViewState["SiteNonePermission"] = strSiteNonePermission;
                      ViewState["SiteViewPermission"] = strSiteViewPermission;
                      ViewState["ModifyPermission"] = strModifyPermission;
                      ViewState["DeletePermission"] = strDeletePermission;

                  }
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }          
        }
        #endregion

        #region GetFolderPath
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFolderPath
        Description   : This Method is used to get the FolderPath
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        private void GetFolderPath()
        {
            DBHelper objDBHelper = null;
            int lintPreviousFolderID = 0;
            string lstrQuery = string.Empty;
            int lintCurrentFolderID = 0;
            string lstrFolderIds = string.Empty;
            string lstrFirstLevel = string.Empty;
            DataTable dtblFolderPath = null;
            lstrFirstLevel = "0";
            try
            {
                if (ViewState["FOLDERID"] != null)
                {
                    lintCurrentFolderID = Convert.ToInt32(Convert.ToString(ViewState["FOLDERID"]));
                    lstrFolderIds = Convert.ToString(ViewState["FOLDERID"]);
                }
                objDBHelper = new DBHelper(strTrialName);
                dtblFolderPath = new DataTable();

                while (lintCurrentFolderID != lintPreviousFolderID)
                {
                    lstrQuery = "SELECT PARENTFOLDERID FROM FOLDER WHERE FOLDERID = " + lintCurrentFolderID;
                    lintPreviousFolderID = lintCurrentFolderID;
                    lintCurrentFolderID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                    lstrFolderIds = lintCurrentFolderID.ToString() + "," + lstrFolderIds;
                }

                if (!String.IsNullOrEmpty(lstrFolderIds))
                {

                    if (strSiteID == null || strSiteID == "" || strSiteID == "0")
                        lstrQuery = "SELECT NAME, FOLDERID FROM FOLDER WHERE SITEID IS NULL AND FOLDERID IN (" + lstrFolderIds + ") ORDER BY FOLDERID ASC";
                    else
                        lstrQuery = "SELECT NAME, FOLDERID FROM FOLDER WHERE SITEID = " + strSiteID + " AND FOLDERID IN (" + lstrFolderIds + ") ORDER BY FOLDERID ASC";
                    dtblFolderPath = objDBHelper.FillDataTable(lstrQuery);
                    Table tblPath = new Table();
                    TableRow trPath = new TableRow();
                    TableCell tdPath = new TableCell();
                    tdPath.Text = "[";
                    tdPath.ControlStyle.CssClass = "GridHeaderLink";
                    trPath.Controls.Add(tdPath);
                    int lintPathLoop = 0;
                    for (lintPathLoop = 0; lintPathLoop < dtblFolderPath.Rows.Count; lintPathLoop++)
                    {
                        TableCell tdPathInner = new TableCell();
                        HyperLink lnkPath = new HyperLink();
                        lnkPath.ControlStyle.CssClass = "GridHeaderLink";
                        lnkPath.Text = Convert.ToString(dtblFolderPath.Rows[lintPathLoop]["name"]);
                        if (lintPathLoop == 0)
                            lstrFirstLevel = "1";

                        lnkPath.NavigateUrl = "MasterContent.aspx?FromFolder=" + strFromFolder + "&FolderID=" + Convert.ToString(dtblFolderPath.Rows[lintPathLoop]["folderid"]) + "&FolderName=" + Convert.ToString(dtblFolderPath.Rows[lintPathLoop]["name"]) + "&SiteID=" + strSiteID + "&FirstLevel=" + lstrFirstLevel;
                        tdPathInner.Controls.Add(lnkPath);
                        Label lblColon = new Label();
                        lblColon.Text = ":";
                        lblColon.ControlStyle.CssClass = "GridHeaderLink";
                        tdPathInner.Controls.Add(lnkPath);
                        tdPathInner.Controls.Add(lblColon);
                        trPath.Controls.Add(tdPathInner);
                    }
                    TableCell tdPathClose = new TableCell();
                    tdPathClose.Text = "]";
                    tdPathClose.ControlStyle.CssClass = "GridHeaderLink";
                    trPath.Controls.Add(tdPathClose);
                    tblPath.Controls.Add(trPath);
                    pnlPath.Controls.Add(tblPath);
                    ViewState["Height"] = lintPathLoop;
                }
                else
                {
                    HyperLink lnkPath = new HyperLink();
                    //lnkPath.Text = "[" + lblFolder.Text + ":]";
                    lnkPath.NavigateUrl = "MasterContent.aspx?FromFolder=" + strFromFolder + "&FolderID=" + Convert.ToString(ViewState["FOLDERID"]) + "&FolderName=" + strFolderName + "&SiteID=" + strSiteID + "&FirstLevel=" + lstrFirstLevel;
                    pnlPath.Controls.Add(lnkPath);
                    ViewState["Height"] = "0";
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (dtblFolderPath != null)
                {
                    dtblFolderPath.Dispose();
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion

        #region GetFolders
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFolders
        Description   : This Method is used to get list of folders
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetFolders(string strFolderID)
        {
            DataTable dtblFolder = null;
            CoreLibrary.Document objDocument = null;
            string strResourceDesc = string.Empty;
            string strWhereCondition = string.Empty;
            string strRoleId = string.Empty;
            try
            {
                dtblFolder = new DataTable();
                objDocument = new CoreLibrary.Document();
                dtblFolder = objDocument.GetFolders(strTrialName, strLoginID, strFolderID, Convert.ToString(ViewState["AdditionalWhereCondition"]), Convert.ToString(ViewState["DOCFILTERNAME"]), "F");
               
                if ((strFromFolder != "GlobalFolder" && strFromFolder != "SiteFolder") || (strFirstLevelVal == "1"))
                {
                    DataRow drow = dtblFolder.NewRow();
                    dtblFolder.Rows.InsertAt(drow, 0);
                    dtblFolder.AcceptChanges();
                }
                if (dtblFolder.Rows.Count > 0)
                {
                   // lblErrorMessage.Visible = false;
                    dbgMasterContent.DataSource = dtblFolder;
                    dbgMasterContent.DataBind();
                }            
               
            }
            catch (Exception exGetFolders)
            {
                AccLogHandler.LogException(strTrialName, exGetFolders);
            }
            finally
            {
                if (objDocument != null)
                {
                    objDocument = null;
                }
                if (dtblFolder != null)
                {
                    dtblFolder.Dispose();
                }
            }
        }
        #endregion

        #region CheckClipboard
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CheckClipboard
        Description   : This Method is used to check the clipboard data
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void CheckClipboard()
        {
            string strSQL = string.Empty;
            int lintSQL = 0;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                strSQL = "SELECT COUNT(*) FROM CLIPPBOARD WHERE SESSIONID = '" + Session["SESSIONID"].ToString() + "'";
                lintSQL = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (lintSQL > 0)
                {
                    cmdPaste.Visible = true;
                    imbClipbpoard.ImageUrl = "../Images/clipboardContent.png";
                    imbClipbpoard.ToolTip = ViewState["CLICKTOVIEWCLIPBOARD"].ToString();
                    strContainsData = "1";
                }
                else
                {
                    cmdPaste.Visible = false;
                    imbClipbpoard.ImageUrl = "../Images/clipboardNothing.png";
                    imbClipbpoard.ToolTip = ViewState["CLIPBOARDEMPTY"].ToString();
                }
            }
            catch (Exception exGetFolders)
            {
                AccLogHandler.LogException(strTrialName, exGetFolders);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion

        #region GetFoldersForsite
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFoldersForsite
        Description   : This Method is used to get the folders for a site
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetFoldersForSite(string strSiteID)
        {
            DataTable dtblFolder = null;
            SiteTreeNameHelper objSiteTree = null;
            string strResourceDesc = string.Empty;
            string strWhereCondition = string.Empty;
            string strRoleId = string.Empty;
            try
            {
                dtblFolder = new DataTable();
                objSiteTree = new SiteTreeNameHelper();
                dtblFolder = objSiteTree.GetFoldersForSite(strTrialName, strLoginID, strSiteID, Convert.ToString(ViewState["AdditionalWhereConditionFolder"]));
                if (strFromFolder == "Site")
                {
                    DataRow drow = dtblFolder.NewRow();
                    dtblFolder.Rows.InsertAt(drow, 0);
                    dtblFolder.AcceptChanges();
                }
                dbgMasterContent.DataSource = dtblFolder;
                dbgMasterContent.DataBind();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objSiteTree != null)
                {
                    objSiteTree = null;
                }
                if (dtblFolder != null)
                {
                    dtblFolder.Dispose();
                }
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
                string[] strarrResourceId = new string[59];
                strarrResourceId[0] = "RES_LBL_GLOBAL";
                strarrResourceId[1] = "RES_LBL_CHECKLISTPAGETITLE";
                strarrResourceId[2] = "RES_LBL_FILTER";
                strarrResourceId[3] = "RES_BTN_COPY";
                strarrResourceId[4] = "RES_LBL_MOVE";
                strarrResourceId[5] = "RES_BTN_DELETE";
                strarrResourceId[6] = "RES_LBL_PATH";
                strarrResourceId[7] = "RES_BTN_PASTE";
                strarrResourceId[8] = "RES_MSG_CONTINUEWWITHDUPLICATENAMES";
                strarrResourceId[9] = "RES_LBL_MODIFIED";
                strarrResourceId[10] = "RES_LBL_BYLOWERCASE";
                strarrResourceId[11] = "RES_MSG_DELSELECTEDITEMSCONFIRMATION";
                strarrResourceId[12] = "RES_LBL_ERRFOLDERORDOCDELETE";
                strarrResourceId[13] = "RES_LBL_ERRFOLDERORDOCCOPY";
                strarrResourceId[14] = "RES_LBL_ERRFOLDERORDOCMOVE";
                strarrResourceId[15] = "RES_MSG_NOPERMISSIONTOVIEWGLOBALDOCS";
                strarrResourceId[16] = "RES_MSG_NOPERMISSIONTOVIEWDOCS";
                strarrResourceId[17] = "RES_MSG_NOPERMISSIONTOVIEWSITEDOCS";

                strarrResourceId[18] = "RES_LBL_NAME";
                strarrResourceId[19] = "RES_LBL_VERSION";
                strarrResourceId[20] = "RES_LBL_OPTIONS";
                strarrResourceId[21] = "RES_LBL_RPTDESCRIPTION";
                strarrResourceId[22] = "RES_LBL_DATETIMEUSER";
                // Global Options
                strarrResourceId[23] = "RES_LBL_OPTIONS";
                strarrResourceId[24] = "RES_LBL_CREATEFOLDER";
                strarrResourceId[25] = "RES_LBL_IMPORT";
                strarrResourceId[26] = "RES_BTN_COPY";
                strarrResourceId[27] = "RES_LBL_MOVE";
                strarrResourceId[28] = "RES_LBL_DELETE";
                strarrResourceId[29] = "RES_LBL_PROPERTIES";
                strarrResourceId[30] = "RES_LBL_AUDITLOG";
                strarrResourceId[31] = "RES_LBL_CHECKOUT";
                strarrResourceId[32] = "RES_LBL_CHECKIN";
                strarrResourceId[33] = "RES_MSG_SELECTDIFFERENTFOLDER";
                strarrResourceId[34] = "RES_LBL_CLICKHERETOCOPY";
                strarrResourceId[35] = "RES_LBL_CLICKHERETOMOVE";
                strarrResourceId[36] = "RES_LBL_ALTCLICKTODELETE";
                strarrResourceId[37] = "RES_LBL_CLIPBOARDEMPTY";
                strarrResourceId[38] = "RES_LBL_CLICKTOVIEWCLIPBOARD";
                strarrResourceId[39] = "RES_MSG_CHKDOUTDOCSCANNOTBEMOVED";
                // Added for Document Master
                strarrResourceId[40] = "RES_LBL_DOCS";
                strarrResourceId[41] = "RES_LBL_CHECKLIST";
                strarrResourceId[42] = "RES_LBL_RPTSITE";
                strarrResourceId[43] = "RES_LBL_INVESTIGATOR";
                strarrResourceId[44] = "RES_LNK_SHOW";
                strarrResourceId[45] = "RES_LNK_SHOWBY";
                strarrResourceId[46] = "RES_LBL_TOTALSITES";
                strarrResourceId[47] = "RES_LBL_TOTALINVESTIGATORS";
                strarrResourceId[48] = "RES_LBL_ENROLLMENTCLOSED";
                strarrResourceId[49] = "RES_LBL_ACTIVE";
                strarrResourceId[50] = "RES_LBL_OPEN";
                strarrResourceId[51] = "RES_LBL_GLOBAL";
                strarrResourceId[52] = "RES_LBL_CHECKLISTPAGETITLE";
                strarrResourceId[53] = "RES_MSG_DELSELECTEDITEMSCONFIRMATION";
                strarrResourceId[54] = "RES_MSG_CANNOTCOPYSITEDOCSTOGLOBALFOLDER";
                strarrResourceId[55] = "RES_MSG_DOCSLOCKEDCANNOTBEDELETED";
                strarrResourceId[56] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[57] = "RES_MSG_FILTERNOSPECIALCHARS";
                strarrResourceId[58] = "RES_LBL_RESET";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                ViewState["CHECKLIST"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdFilter.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdFilter.ToolTip = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdCopy.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdCopy.ToolTip = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["COPY"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdMove.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdMove.ToolTip = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["MOVE"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdDelete.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdDelete.ToolTip = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblPath.Text = "| " + dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdPaste.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdPaste.ToolTip = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["ERRORMSG"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["MODIFIED"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["MODIFIEDBY"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                strDeleteConfirmMsg = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_DELSELECTEDITEMSCONFIRMATION"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["DELETE"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["DeleteMsg"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString() + "*" + dtblResources.Rows[53]["RESOURCEVALUE"].ToString();
                ViewState["CopyMsg"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["MoveMsg"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();

                if (strGFNonePermission == "1")
                    lblGlobalPermission.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                else if (strSiteNonePermission == "1")
                    lblGlobalPermission.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();

                ViewState["LBLNAME"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                ViewState["LBLVER"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["LBLOPTIONS"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["LBLRPTDESCRIPTION"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                ViewState["LBLDATETIMEUSER"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                lblFolder.Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString() + " : ";
                if (strFromFolder == null || strFromFolder == "Global")
                {
                    ViewState["MASTERCONTENT"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    hinhFolderPath.Value = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    //lblFolder.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                }
                else if (strFromFolder == "GlobalFolder")
                {
                    ViewState["MASTERCONTENT"] = strFolderName;
                    //lblFolder.Text = strFolderName;
                    hinhFolderPath.Value = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + ":" + strFolderName;
                }
                else if (strFromFolder == "SiteFolder" || strFromFolder == "Site")
                {
                    ViewState["MASTERCONTENT"] = strFolderName;
                    //lblFolder.Text = strFolderName;
                    hinhFolderPath.Value = strFolderName;
                }
                imbClipbpoard.ImageUrl = "../Images/clipboardNothing.png";
                ViewState["Height"] = 1;

                ViewState["DOCNAME"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                dbgMasterContent.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["VERSION"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                dbgMasterContent.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["OPTIONS"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                dbgMasterContent.Columns[3].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["DESCRIPTION"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                dbgMasterContent.Columns[4].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["DATETIMEUSER"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                dbgMasterContent.Columns[5].HeaderStyle.CssClass = "GridHeaderLink";


                ViewState["LBLOPTIONS"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                ViewState["LBLCREATEFOLDER"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                ViewState["LBLIMPORT"] = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["LBLCOPY"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                ViewState["LBLMOVE"] = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                ViewState["LBLDELETE"] = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                ViewState["LBLPROPERTIES"] = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                ViewState["LBLAUDITLOG"] = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                ViewState["LBLCHECKOUT"] = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                ViewState["LBLCHECKIN"] = dtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                ViewState["SELECTDIFFERENTFOLDER"] = dtblResources.Rows[33]["RESOURCEVALUE"].ToString();

                cmdCopy.ToolTip = dtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                cmdMove.ToolTip = dtblResources.Rows[35]["RESOURCEVALUE"].ToString();
                cmdDelete.ToolTip = dtblResources.Rows[36]["RESOURCEVALUE"].ToString();
                ViewState["CLIPBOARDEMPTY"] = dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                ViewState["CLICKTOVIEWCLIPBOARD"] = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                ViewState["CHKDOUTDOCSCANNOTBEMOVED"] = dtblResources.Rows[39]["RESOURCEVALUE"].ToString();

                // Added for Document Master

                lblModuleName.Text = dtblResources.Rows[40]["RESOURCEVALUE"].ToString() + " - " + dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                strBackFillCheckList = "selectedlist-bg";
                //lkbCheckList.Text = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                strSite = dtblResources.Rows[42]["RESOURCEVALUE"].ToString();
                ViewState["INVESTIGATOR"] = dtblResources.Rows[43]["RESOURCEVALUE"].ToString();
                if (radSite.Checked == true)
                {
                    lblFilterName.Text = strSite;
                    lblSelectedOption.Text = strSite + " - ";
                }
                else
                {
                    lblFilterName.Text = ViewState["INVESTIGATOR"].ToString();
                    lblSelectedOption.Text = ViewState["INVESTIGATOR"].ToString() + " - ";
                }

                imbFilter.ImageUrl = "../Images/search.png";
                radSite.Text = dtblResources.Rows[42]["RESOURCEVALUE"].ToString();
                radInvestigator.Text = dtblResources.Rows[43]["RESOURCEVALUE"].ToString();
                lblShowBy.Text = dtblResources.Rows[45]["RESOURCEVALUE"].ToString();
                ViewState["TOTALSITES"] = dtblResources.Rows[46]["RESOURCEVALUE"].ToString();
                ViewState["TOTALINVESTIGATOR"] = dtblResources.Rows[47]["RESOURCEVALUE"].ToString();
                ViewState["ENRCLOSED"] = dtblResources.Rows[48]["RESOURCEVALUE"].ToString();
                ViewState["ACTIVE"] = dtblResources.Rows[49]["RESOURCEVALUE"].ToString();
                ViewState["OPEN"] = dtblResources.Rows[50]["RESOURCEVALUE"].ToString();
                ViewState["GLOBAL"] = dtblResources.Rows[51]["RESOURCEVALUE"].ToString();
                strCheckList = dtblResources.Rows[52]["RESOURCEVALUE"].ToString();
                ViewState["PasteMsg"] = dtblResources.Rows[54]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_DELLOCKCONFIRMATION"] = dtblResources.Rows[55]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SEARCHCRITERIANOTFOUND"] = Convert.ToString(dtblResources.Rows[56]["RESOURCEVALUE"]);
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[57]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[58]["RESOURCEVALUE"].ToString();
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName, exLocalization);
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

        #region FillGlobalOptions
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : FillGlobalOptions
       Description   : This Method is used to dynamically fill FillGlobalOptions
       Author        : R.SaravanaPerumal
       Arguments     : cboObject
       Returns       : DropDownList
       --------------------------------------------------------------------------------------------------------------------------------
       */

        public DropDownList FillGlobalOptions(DropDownList cboObject, string pstrType, string pstrCheckOutIn, string pstrValue)
        {
            try
            {
                if (cboObject != cboGlobalOptions)
                {
                    ListItem lstOptions = new ListItem();
                    lstOptions.Text = ViewState["LBLOPTIONS"].ToString();
                    lstOptions.Value = "0";
                    cboObject.Items.Add(lstOptions);
                }

                if ((Convert.ToString(ViewState["GFViewPermission"]) == "0" &&
                    Convert.ToString(ViewState["GFModifyPermission"]) == "0" && Convert.ToString(ViewState["GFDeletePermission"]) == "0") || (Convert.ToString(ViewState["GFModifyPermission"]) == "1") || (Convert.ToString(ViewState["GFDeletePermission"]) == "1"))
                {
                    if (pstrCheckOutIn != "V")
                    {
                        ListItem lstLineBrk = new ListItem();
                        lstLineBrk.Text = "-------";
                        lstLineBrk.Value = "1";
                        cboObject.Items.Add(lstLineBrk);
                        if (pstrType == "F")
                        {
                            ListItem lstCreateFolder = new ListItem();
                            lstCreateFolder.Text = ViewState["LBLCREATEFOLDER"].ToString();
                            lstCreateFolder.Value = "2" + "*" + pstrValue;
                            cboObject.Items.Add(lstCreateFolder);
                            ListItem lstImport = new ListItem();
                            lstImport.Text = ViewState["LBLIMPORT"].ToString();
                            lstImport.Value = "3" + "*" + pstrValue;
                            cboObject.Items.Add(lstImport);
                        }
                        else
                        {
                            if (pstrCheckOutIn == "COut")
                            {
                                ListItem lstCheckOut = new ListItem();
                                lstCheckOut.Text = ViewState["LBLCHECKOUT"].ToString();
                                lstCheckOut.Value = "2" + "*" + pstrValue;
                                cboObject.Items.Add(lstCheckOut);
                            }
                            else
                            {
                                ListItem lstCheckIn = new ListItem();
                                lstCheckIn.Text = ViewState["LBLCHECKIN"].ToString();
                                lstCheckIn.Value = "3" + "*" + pstrValue;
                                cboObject.Items.Add(lstCheckIn);
                            }
                        }
                    }

                    if (cboObject != cboGlobalOptions)
                    {
                        ListItem lstCopy = new ListItem();
                        lstCopy.Text = ViewState["LBLCOPY"].ToString();
                        lstCopy.Value = "4" + "*" + pstrValue;
                        cboObject.Items.Add(lstCopy);
                    }

                    if (pstrCheckOutIn != "V")
                    {
                        if (cboObject != cboGlobalOptions)
                        {
                            ListItem lstMove = new ListItem();
                            lstMove.Text = ViewState["LBLMOVE"].ToString();
                            lstMove.Value = "5" + "*" + pstrValue;
                            cboObject.Items.Add(lstMove);
                        }

                        if (Convert.ToString(ViewState["GFModifyPermission"]) != "1")
                        {
                            if (cboObject != cboGlobalOptions)
                            {
                                ListItem lstDelete = new ListItem();
                                lstDelete.Text = ViewState["LBLDELETE"].ToString();
                                lstDelete.Value = "6" + "*" + pstrValue;
                                cboObject.Items.Add(lstDelete);
                            }
                        }
                        if (cboObject != cboGlobalOptions)
                        {
                            ListItem lstLineBreak = new ListItem();
                            lstLineBreak.Text = "------";
                            lstLineBreak.Value = "7";
                            cboObject.Items.Add(lstLineBreak);
                        }

                        ListItem lstPoperties = new ListItem();
                        lstPoperties.Text = ViewState["LBLPROPERTIES"].ToString();
                        lstPoperties.Value = "8" + "*" + pstrValue;
                        cboObject.Items.Add(lstPoperties);

                        ListItem lstAuditLog = new ListItem();
                        lstAuditLog.Text = ViewState["LBLAUDITLOG"].ToString();
                        lstAuditLog.Value = "9" + "*" + pstrValue;
                        cboObject.Items.Add(lstAuditLog);
                    }
                }
                else if (Convert.ToString(ViewState["GFViewPermission"]) == "1")
                {
                    ListItem lstLineBrk = new ListItem();
                    lstLineBrk.Text = "-------";
                    lstLineBrk.Value = "1";
                    cboObject.Items.Add(lstLineBrk);

                    ListItem lstCopy = new ListItem();
                    lstCopy.Text = ViewState["LBLCOPY"].ToString();
                    lstCopy.Value = "4" + "*" + pstrValue;
                    cboObject.Items.Add(lstCopy);

                    ListItem lstPoperties = new ListItem();
                    lstPoperties.Text = ViewState["LBLPROPERTIES"].ToString();
                    lstPoperties.Value = "8" + "*" + pstrValue;
                    cboObject.Items.Add(lstPoperties);

                    ListItem lstAuditLog = new ListItem();
                    lstAuditLog.Text = ViewState["LBLAUDITLOG"].ToString();
                    lstAuditLog.Value = "9" + "*" + pstrValue;
                    cboObject.Items.Add(lstAuditLog);
                }

                return cboObject;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return cboObject;
            }
            finally
            {

            }
        }
        #endregion

        #region FillSiteOptions
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : FillSiteOptions
       Description   : This Method is used to dynamically fill Site Options
       Author        : R.SaravanaPerumal
       Arguments     : cboObject
       Returns       : DropDownList
       --------------------------------------------------------------------------------------------------------------------------------
       */

        public DropDownList FillSiteOptions(DropDownList cboObject, string pstrType, string pstrCheckOutIn, string pstrValue)
        {
            try
            {
                if (cboObject != cboGlobalOptions)
                {
                    ListItem lstOptions = new ListItem();
                    lstOptions.Text = ViewState["LBLOPTIONS"].ToString();
                    lstOptions.Value = "0";
                    cboObject.Items.Add(lstOptions);
                }
                if ((Convert.ToString(ViewState["SiteViewPermission"]) == "0" &&
                    Convert.ToString(ViewState["ModifyPermission"]) == "0" && Convert.ToString(ViewState["DeletePermission"]) == "0") || (Convert.ToString(ViewState["ModifyPermission"]) == "1") || (Convert.ToString(ViewState["DeletePermission"]) == "1"))
                {
                    if (pstrCheckOutIn != "V")
                    {
                        ListItem lstLineBrk = new ListItem();
                        lstLineBrk.Text = "-------";
                        lstLineBrk.Value = "1";
                        cboObject.Items.Add(lstLineBrk);
                        if (pstrType == "F")
                        {
                            ListItem lstCreateFolder = new ListItem();
                            lstCreateFolder.Text = ViewState["LBLCREATEFOLDER"].ToString();
                            lstCreateFolder.Value = "2" + "*" + pstrValue;
                            cboObject.Items.Add(lstCreateFolder);
                            ListItem lstImport = new ListItem();
                            lstImport.Text = ViewState["LBLIMPORT"].ToString();
                            lstImport.Value = "3" + "*" + pstrValue;
                            cboObject.Items.Add(lstImport);
                        }
                        else
                        {
                            if (pstrCheckOutIn == "COut")
                            {
                                ListItem lstCheckOut = new ListItem();
                                lstCheckOut.Text = ViewState["LBLCHECKOUT"].ToString();
                                lstCheckOut.Value = "2" + "*" + pstrValue;
                                cboObject.Items.Add(lstCheckOut);
                            }
                            else
                            {
                                ListItem lstCheckIn = new ListItem();
                                lstCheckIn.Text = ViewState["LBLCHECKIN"].ToString();
                                lstCheckIn.Value = "3" + "*" + pstrValue;
                                cboObject.Items.Add(lstCheckIn);
                            }
                        }
                    }
                    if (cboObject != cboGlobalOptions)
                    {
                        ListItem lstCopy = new ListItem();
                        lstCopy.Text = ViewState["LBLCOPY"].ToString();
                        lstCopy.Value = "4" + "*" + pstrValue;
                        cboObject.Items.Add(lstCopy);
                    }

                    if (pstrCheckOutIn != "V")
                    {
                        if (cboObject != cboGlobalOptions)
                        {
                            ListItem lstMove = new ListItem();
                            lstMove.Text = ViewState["LBLMOVE"].ToString();
                            lstMove.Value = "5" + "*" + pstrValue;
                            cboObject.Items.Add(lstMove);
                        }

                        if (Convert.ToString(ViewState["ModifyPermission"]) != "1")
                        {
                            ListItem lstDelete = new ListItem();
                            lstDelete.Text = ViewState["LBLDELETE"].ToString();
                            lstDelete.Value = "6" + "*" + pstrValue;
                            cboObject.Items.Add(lstDelete);
                        }
                        if (cboObject != cboGlobalOptions)
                        {
                            ListItem lstLineBreak = new ListItem();
                            lstLineBreak.Text = "------";
                            lstLineBreak.Value = "7";
                            cboObject.Items.Add(lstLineBreak);
                        }

                        ListItem lstPoperties = new ListItem();
                        lstPoperties.Text = ViewState["LBLPROPERTIES"].ToString();
                        lstPoperties.Value = "8" + "*" + pstrValue;
                        cboObject.Items.Add(lstPoperties);

                        ListItem lstAuditLog = new ListItem();
                        lstAuditLog.Text = ViewState["LBLAUDITLOG"].ToString();
                        lstAuditLog.Value = "9" + "*" + pstrValue;
                        cboObject.Items.Add(lstAuditLog);
                    }
                }
                else if (Convert.ToString(ViewState["SiteViewPermission"]) == "1")
                {
                    ListItem lstLineBrk = new ListItem();
                    lstLineBrk.Text = "-------";
                    lstLineBrk.Value = "1";
                    cboObject.Items.Add(lstLineBrk);

                    ListItem lstPoperties = new ListItem();
                    lstPoperties.Text = ViewState["LBLPROPERTIES"].ToString();
                    lstPoperties.Value = "8" + "*" + pstrValue;
                    cboObject.Items.Add(lstPoperties);

                    ListItem lstAuditLog = new ListItem();
                    lstAuditLog.Text = ViewState["LBLAUDITLOG"].ToString();
                    lstAuditLog.Value = "9" + "*" + pstrValue;
                    cboObject.Items.Add(lstAuditLog);
                }
                return cboObject;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return cboObject;
            }
            finally
            {

            }
        }
        #endregion

        #region GetClipboardInfo
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetClipboardInfo
        Description   : This Method is used to copy the selected content and place it in Clipboard
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetClipboardInfo(string pstrSiteId, string pstrFolderId, string pstrDocId)
        {
            Document objDocument = null;
            bool lblnStatus = false;
            try
            {
                objDocument = new Document();
                lblnStatus = objDocument.GetClipboardInfo(strTrialName, strLoginID, Convert.ToString(Session["ActionType"]), Convert.ToString(Session["SESSIONID"]), pstrSiteId, pstrFolderId, pstrDocId);
            }
            catch (Exception exGetClipboardInfo)
            {
                AccLogHandler.LogException(strTrialName, exGetClipboardInfo);
            }
            if (objDocument != null)
            {
                objDocument = null;
            }
        }
        #endregion

        #region DeleteFolderDocs
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteFolderDocs
        Description   : This Method is used to Delete Folder or Doc at sub folder level
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DeleteFolderDocs(string pstrFolderId, string pstrDocID)
        {
            bool lblnStatus = false;
            string lstrSQL = string.Empty;
            string lstrFolderId = string.Empty;
            string lstrDocID = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconDocument = null;
            IDbTransaction dtrDocument = null;
            Document objDocument = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dconDocument = objDBHelper.GetConnObject();
                dtrDocument = dconDocument.BeginTransaction();
                objDocument = new Document();
                if (pstrFolderId != "" && (Convert.ToString(pstrDocID) == null || Convert.ToString(pstrDocID) == string.Empty))
                {
                    lstrSQL = "UPDATE FOLDER SET DELETED = 'Y' WHERE FOLDERID =" + pstrFolderId;
                    objDBHelper.ExecuteNonQuery(lstrSQL, dtrDocument);
                    lblnStatus = objDocument.UpdateAuditLog(strTrialName, strLoginID, strFromPage, strFolderName, 0, "0", 0, Convert.ToInt32(pstrFolderId), ViewState["DELETE"].ToString(), "", "f", dtrDocument);
                }
                else
                {
                    lstrSQL = "UPDATE DOCUMENTVERSION SET DELETED = 'Y' WHERE DOCID =" + pstrDocID;
                    objDBHelper.ExecuteNonQuery(lstrSQL, dtrDocument);
                    lblnStatus = objDocument.UpdateAuditLog(strTrialName, strLoginID, strFromPage, strFolderName, 0, "0", Convert.ToInt32(pstrDocID), Convert.ToInt32(pstrFolderId), ViewState["DELETE"].ToString(), "", "d", dtrDocument);
                }

                if (lblnStatus)
                    dtrDocument.Commit();
               
            }
            catch (Exception ex)
            {
                dtrDocument.Rollback();
                AccLogHandler.LogException(strTrialName, ex);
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
                if (dconDocument != null)
                {
                    dconDocument = null;
                }
                if (dtrDocument != null)
                {
                    dtrDocument = null;
                }
                if (lblnStatus)
                {
                    ViewState["ACTIONTYPE"] = "";
                    Response.Redirect("MasterContent.aspx?Action=", false);
                    System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();

                }
            }
        }



        #endregion

        #region DeleteVersions
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteVersions
        Description   : This Method is used to Delete Global level option
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DeleteVersions(string pstrFromAction)
        {
            bool lblnStatus = true;
            string lstrCopyDetails = string.Empty;
            string lstrFolderDetails = string.Empty;
            string lstrDocDetails = string.Empty;
            string lstrFolderName = string.Empty;
            string lstrFolderID = string.Empty;
            string lstrSiteID = string.Empty;
            string lstrDocFolderId = string.Empty;
            string lstrDocNameExt = string.Empty;
            string lstrDocName = string.Empty;
            string lstrDocId = string.Empty;
            string lstrDocVer = string.Empty;
            string lstrLtsVer = string.Empty;
            string lstrDocCheckState = string.Empty;
            string lstrDispType = string.Empty;
            string strSQL = string.Empty;
            string[] strarrDetails;
            string[] strarrCopy = new string[6];

            string lstrSQL = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconDocument = null;
            IDbTransaction dtrDocument = null;
            Document objDocument = null;
            string strUTCDateTime = null;
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(strTrialName);
                dconDocument = objDBHelper.GetConnObject();
                dtrDocument = dconDocument.BeginTransaction();
                objDocument = new Document();

                for (int count = 0; count < dbgMasterContent.Rows.Count; count++)
                {
                    if (pstrFromAction == "B")
                    {
                        if (((CheckBox)dbgMasterContent.Rows[count].FindControl("chkSelect")).Checked)
                        {
                            lstrDispType = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhDispType")).Value;
                            lstrFolderName = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lnkName")).Text;
                            lstrFolderID = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhFolderID")).Value;
                            lstrSiteID = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhSiteID")).Value;
                            lstrDocNameExt = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lnkName")).Text;
                            lstrDocName = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhDocName")).Value;
                            lstrDocId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhDocId")).Value;
                            lstrDocVer = ((Label)dbgMasterContent.Rows[count].FindControl("lblVersion")).Text;
                            lstrLtsVer = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhLatestVerID")).Value;
                            lstrDocCheckState = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhCheckState")).Value;
                            lstrDocFolderId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhFolderId")).Value;

                            if (lstrDispType == "F")
                            {

                                if (lstrFolderDetails == "")
                                    lstrFolderDetails = lstrFolderID + "*" + lstrFolderName + "*" + lstrSiteID + "*" + lstrFolderID + "*" + "F" + "**";
                                else
                                    lstrFolderDetails = lstrFolderDetails + "," + lstrFolderID + "*" + lstrFolderName + "*" + lstrSiteID + "*" + lstrFolderID + "*" + "F" + "***";
                            }
                            else
                            {
                                if (lstrDocDetails == "")
                                    lstrDocDetails = lstrDocName + "*" + lstrDocNameExt + "*" + lstrDocId + "*" + lstrLtsVer + "*" + "D" + "*" + lstrDocCheckState + "*" + lstrDocVer + "*" + lstrDocFolderId;
                                else
                                    lstrDocDetails = lstrDocDetails + "," + lstrDocName + "*" + lstrDocNameExt + "*" + lstrDocId + "*" + lstrLtsVer + "*" + "D" + "*" + lstrDocCheckState + "*" + lstrDocVer + "*" + lstrDocFolderId;

                            }
                        }
                    }
                    else
                    {
                        lstrDispType = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhDispType")).Value;
                        lstrFolderName = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lnkName")).Text;
                        lstrFolderID = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhFolderID")).Value;
                        lstrSiteID = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhSiteID")).Value;
                        lstrDocNameExt = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lnkName")).Text;
                        lstrDocName = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhDocName")).Value;
                        lstrDocId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhDocId")).Value;
                        lstrDocVer = ((Label)dbgMasterContent.Rows[count].FindControl("lblVersion")).Text;
                        lstrLtsVer = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhLatestVerID")).Value;
                        lstrDocCheckState = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhCheckState")).Value;
                        lstrDocFolderId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhFolderId")).Value;

                        if (lstrDispType == "F")
                        {

                            if (lstrFolderDetails == "")
                                lstrFolderDetails = lstrFolderID + "*" + lstrFolderName + "*" + lstrSiteID + "*" + lstrFolderID + "*" + "F" + "**";
                            else
                                lstrFolderDetails = lstrFolderDetails + "," + lstrFolderID + "*" + lstrFolderName + "*" + lstrSiteID + "*" + lstrFolderID + "*" + "F" + "***";
                        }
                        else
                        {
                            if (lstrDocDetails == "")
                                lstrDocDetails = lstrDocName + "*" + lstrDocNameExt + "*" + lstrDocId + "*" + lstrLtsVer + "*" + "D" + "*" + lstrDocCheckState + "*" + lstrDocVer + "*" + lstrDocFolderId;
                            else
                                lstrDocDetails = lstrDocDetails + "," + lstrDocName + "*" + lstrDocNameExt + "*" + lstrDocId + "*" + lstrLtsVer + "*" + "D" + "*" + lstrDocCheckState + "*" + lstrDocVer + "*" + lstrDocFolderId;

                        }
                    }

                }
                // Delete Operation starts for Folder Details
                if (lstrFolderDetails.IndexOf(',') > 0)
                {
                    strarrDetails = lstrFolderDetails.Split(',');
                    for (int intCount = 0; intCount < strarrDetails.Length; intCount++)
                    {
                        strarrCopy = strarrDetails[intCount].Split('*');
                        if (IsDocumentCheckedOut(strarrCopy[0].ToString(), "Folder"))
                        {
                            lblErrorMessage.Text = ViewState["RES_MSG_DELLOCKCONFIRMATION"].ToString();
                            lblnStatus = false;
                            break;
                        }

                    }
                    if (lblnStatus)
                        for (int intCount = 0; intCount < strarrDetails.Length; intCount++)
                        {
                            strarrCopy = strarrDetails[intCount].Split('*');
                            lstrSQL = "UPDATE FOLDER SET DELETED = 'Y' WHERE FOLDERID =" + strarrCopy[0].ToString();
                            objDBHelper.ExecuteNonQuery(lstrSQL, dtrDocument);
                            lblnStatus = objDocument.UpdateAuditLog(strTrialName, strLoginID, strFromPage, Convert.ToString(strarrCopy[1]), 0, strarrCopy[2].ToString(), 0, Convert.ToInt32(strarrCopy[0]), ViewState["DELETE"].ToString(), "", "f", dtrDocument);
                        }
                }
                else
                {
                    if (lstrFolderDetails != "")
                    {
                        strarrCopy = lstrFolderDetails.Split('*');
                        if (IsDocumentCheckedOut(strarrCopy[0].ToString(), "Folder"))
                        {
                            lblErrorMessage.Text = ViewState["RES_MSG_DELLOCKCONFIRMATION"].ToString();
                            lblnStatus = false;
                        }
                        else
                        {
                            lstrSQL = "UPDATE FOLDER SET DELETED = 'Y' WHERE FOLDERID =" + strarrCopy[0].ToString();
                            objDBHelper.ExecuteNonQuery(lstrSQL, dtrDocument);
                            lblnStatus = objDocument.UpdateAuditLog(strTrialName, strLoginID, strFromPage, Convert.ToString(strarrCopy[1]), 0, strarrCopy[2].ToString(), 0, Convert.ToInt32(strarrCopy[0]), ViewState["DELETE"].ToString(), "", "f", dtrDocument);
                        }
                    }
                }
                //Delete Operation for Documents - start
                strarrDetails = null;
                strarrCopy = null;

                if (lstrDocDetails.IndexOf(',') > 0)
                {
                    strarrDetails = lstrDocDetails.Split(',');
                    for (int intCount = 0; intCount < strarrDetails.Length; intCount++)
                    {
                        strarrCopy = strarrDetails[intCount].Split('*');
                        if (IsDocumentCheckedOut(strarrCopy[2].ToString(), "Doc"))
                        {
                            lblErrorMessage.Text = ViewState["RES_MSG_DELLOCKCONFIRMATION"].ToString();
                            lblnStatus = false;
                            break;
                        }

                    }
                    if (lblnStatus)
                        for (int intCount = 0; intCount < strarrDetails.Length; intCount++)
                        {
                            strarrCopy = strarrDetails[intCount].Split('*');
                            lstrSQL = "UPDATE DOCUMENTVERSION SET DELETED = 'Y' WHERE DOCID =" + strarrCopy[2].ToString();
                            objDBHelper.ExecuteNonQuery(lstrSQL, dtrDocument);
                            lblnStatus = objDocument.UpdateAuditLog(strTrialName, strLoginID, strFromPage, Convert.ToString(strarrCopy[1]), 0, "0", Convert.ToInt32(strarrCopy[2]), Convert.ToInt32(strarrCopy[7]), ViewState["DELETE"].ToString(), "", "d", dtrDocument);
                        }
                }
                else
                {
                    if (lstrDocDetails != "")
                    {
                        strarrCopy = lstrDocDetails.Split('*');
                        if (IsDocumentCheckedOut(strarrCopy[2].ToString(), "Doc"))
                        {
                            lblErrorMessage.Text = ViewState["RES_MSG_DELLOCKCONFIRMATION"].ToString();
                            lblnStatus = false;
                        }
                        else
                        {
                            lstrSQL = "UPDATE DOCUMENTVERSION SET DELETED = 'Y' WHERE DOCID =" + strarrCopy[2].ToString();
                            objDBHelper.ExecuteNonQuery(lstrSQL, dtrDocument);
                            lblnStatus = objDocument.UpdateAuditLog(strTrialName, strLoginID, strFromPage, Convert.ToString(strarrCopy[1]), 0, "0", Convert.ToInt32(strarrCopy[2]), Convert.ToInt32(strarrCopy[7]), ViewState["DELETE"].ToString(), "", "d", dtrDocument);
                        }
                    }
                }

                // Delete Operation for Documents - End
                if (lblnStatus)
                    dtrDocument.Commit();

            }
            catch (Exception ex)
            {
                dtrDocument.Rollback();
                AccLogHandler.LogException(strTrialName, ex);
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
                if (dconDocument != null)
                {
                    dconDocument = null;
                }
                if (dtrDocument != null)
                {
                    dtrDocument = null;
                }
                if (lblnStatus)
                {
                    ViewState["ACTIONTYPE"] = "";
                    Response.Redirect("MasterContent.aspx?Action=", false);
                    System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
        }

        #endregion

        protected void dbgMasterContent_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string lstrSiteID = string.Empty;
            string strSelectQuery = string.Empty;
            string strFolderType = string.Empty;
            string lstrFileLoadPath = string.Empty;
            string lstrValues = string.Empty;
            int intRowCount = 0;
            string lstrUploadedBy = string.Empty;
            DBHelper objDBHelper = null;
            DataTable dtblDocument = null;
            DataTable dtblDocVersion = null;
            Document objDocument = null;

            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dtblDocument = new DataTable();
                dtblDocVersion = new DataTable();
                objDocument = new Document();

                if (e.Row.RowType == DataControlRowType.Header)
                {
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    TextBox txtFilter = (TextBox)e.Row.Cells[1].FindControl("txtFilter");
                    LinkButton lnkHeaderName = (LinkButton)e.Row.Cells[1].FindControl("lnkHeaderName");
                    Label lblHeaderVersion = (Label)e.Row.Cells[2].FindControl("lblHeaderVersion");
                    Label lblHeaderOptions = (Label)e.Row.Cells[3].FindControl("lblHeaderOptions");
                    Label lblHeaderDescription = (Label)e.Row.Cells[4].FindControl("lblHeaderDescription");
                    Label lblHeaderDateTime = (Label)e.Row.Cells[5].FindControl("lblHeaderDateTime");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgMasterContent.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    txtFilter.Text = Convert.ToString(ViewState["DOCFILTERNAME"]);
                    lnkHeaderName.Text = ViewState["DOCNAME"].ToString();
                    lblHeaderVersion.Text = ViewState["VERSION"].ToString();
                    lblHeaderOptions.Text = ViewState["OPTIONS"].ToString();
                    lblHeaderDescription.Text = ViewState["DESCRIPTION"].ToString();
                    lblHeaderDateTime.Text = ViewState["DATETIMEUSER"].ToString();


                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    intRowCount = intRowCount + 1;
                    HyperLink lnkName = (HyperLink)e.Row.Cells[1].FindControl("lnkName");
                    DropDownList cboSubFolderOptions = (DropDownList)e.Row.Cells[3].FindControl("cboSubFolderOptions");
                    cboSubFolderOptions.Attributes.Add("onchange", "javascript:ValidateDocSubFolderChange('" + cboSubFolderOptions.ClientID + "','" + Convert.ToString(ViewState["RES_MSG_DELSELECTEDITEMSCONFIRMATION"]) + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CHECKSTATE")) + "','" + Convert.ToString(ViewState["RES_MSG_DELLOCKCONFIRMATION"]) + "')");
                    DropDownList cboDocSubFolderOptions = (DropDownList)e.Row.Cells[3].FindControl("cboDocSubFolderOptions");
                    cboDocSubFolderOptions.Attributes.Add("onchange", "javascript:ValidateDocSubFolderChange('" + cboDocSubFolderOptions.ClientID + "','" + Convert.ToString(ViewState["RES_MSG_DELSELECTEDITEMSCONFIRMATION"]) + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CHECKSTATE")) + "','" + Convert.ToString(ViewState["RES_MSG_DELLOCKCONFIRMATION"]) + "')");
                    HiddenField hinhFolderID = (HiddenField)e.Row.Cells[1].FindControl("hinhFolderID");
                    HiddenField hinhDispType = (HiddenField)e.Row.Cells[1].FindControl("hinhDispType");
                    HiddenField hinhSiteID = (HiddenField)e.Row.Cells[1].FindControl("hinhSiteID");

                    HiddenField hinhDocId = (HiddenField)e.Row.Cells[1].FindControl("hinhDocId");
                    HiddenField hinhLatestVerID = (HiddenField)e.Row.Cells[1].FindControl("hinhLatestVerID");
                    HiddenField hinhDocName = (HiddenField)e.Row.Cells[1].FindControl("hinhDocName");
                    HiddenField hinhCheckState = (HiddenField)e.Row.Cells[1].FindControl("hinhCheckState");
                    Image imgLock = (Image)e.Row.Cells[5].FindControl("imgLock");
                    Image imgDiv = (Image)e.Row.Cells[2].FindControl("imgDiv");
                    GridView grdView = (GridView)e.Row.Cells[6].FindControl("dbgDocVersions");
                    cboSubFolderOptions.ControlStyle.CssClass = "dropDownStyle";
                    cboSubFolderOptions.ControlStyle.CssClass = "dropDownStyle";


                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    Label lblVersion = (Label)e.Row.Cells[2].FindControl("lblVersion");
                    Label lblDescription = (Label)e.Row.Cells[4].FindControl("lblDescription");
                    Label lblDateTimeUser = (Label)e.Row.Cells[5].FindControl("lblDateTimeUser");
                    Image imgFolder = (Image)e.Row.Cells[5].FindControl("imgFolder");
                    lstrSiteID = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    if (lstrSiteID == string.Empty && strSiteID != string.Empty)
                        lstrSiteID = strSiteID;
                    hinhSiteID.Value = lstrSiteID;
                    //strSiteID = Convert.ToString(Request.QueryString["SiteID"]);
                    cboSubFolderOptions.Width = 100;
                    cboDocSubFolderOptions.Width = 100;

                    if ((strFlag == "1" && strFromFolder != "GlobalFolder" && strFromFolder != "SiteFolder") || (strFirstLevelVal == "1"))
                    {
                        if (strFromFolder == "" || strFromFolder == string.Empty || strFromFolder == null)
                            strFromFolder = "Global";
                        lnkName.Text = ViewState["CHECKLIST"].ToString();
                        if (strFromFolder == "Global" || strFromFolder == "GlobalFolder")
                            strFolderType = "GlobalCheckList";
                        else
                            strFolderType = "CheckList";

                        lnkName.NavigateUrl = "FolderCheckListContent.aspx?FromFolder=" + strFolderType + "&SiteID=" + lstrSiteID + "&FolderName=" + strFolderName;
                        chkSelect.Visible = false;
                        cboSubFolderOptions.Visible = false;
                        cboDocSubFolderOptions.Visible = false;
                        imgDiv.Visible = false;
                        imgFolder.ImageUrl = "../Images/icon_folder.png";
                        strFlag = "0";
                        strFirstLevelVal = "0";
                    }
                    else
                    {
                        if (strFromFolder == "Global")
                            strFromFolder = "GlobalFolder";
                        else if (strFromPage == "Site")
                            strFromFolder = "SiteFolder";

                        hinhDispType.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DISPTYPE"));

                        if (hinhDispType.Value == "F")
                        {
                            cboDocSubFolderOptions.Visible = false;
                            lnkName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NAME"));
                            hinhFolderID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FOLDERID"));
                            lnkName.NavigateUrl = "MasterContent.aspx?FromFolder=" + strFromFolder + "&FolderID=" + hinhFolderID.Value + "&FolderName=" + lnkName.Text + "&SiteID=" + lstrSiteID;
                            lstrValues = strFromFolder + "*" + hinhFolderID.Value + "*" + lnkName.Text + "*" + lstrSiteID;

                            if ((string.IsNullOrEmpty(strFromFolder)) || (strFromFolder == "GlobalFolder") || (strFromFolder == "Global"))
                                FillGlobalOptions(cboSubFolderOptions, "F", " ", lstrValues);
                            else
                                FillSiteOptions(cboSubFolderOptions, "F", " ", lstrValues);
                            imgFolder.ImageUrl = "../Images/icon_folder.png";
                            hinhFolderPath.Value = hinhFolderPath.Value + ":" + lnkName.Text + ":";
                            lblVersion.Text = "---";
                            lblDescription.Text = "---";
                            lblDateTimeUser.Text = "---";

                            imgDiv.Visible = false;

                        }
                        else
                        {
                            cboSubFolderOptions.Visible = false;
                            lnkName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FILENAME"));
                            hinhDocId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DOCID"));
                            hinhDocName.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NAME"));
                            hinhLatestVerID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LATESTVER"));
                            hinhCheckState.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CHECKSTATE"));
                            hinhFolderID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FOLDERID"));

                            imgDiv.ID = "img" + hinhDocId.Value;
                            imgDiv.ImageUrl = "../Images/nodeclose.png";

                            lstrFileLoadPath = GetDownLoadPath(hinhDocName.Value, hinhLatestVerID.Value, lnkName.Text);
                            lnkName.NavigateUrl = "~/DownloadFile.aspx?FilePath=" + Server.UrlEncode(lstrFileLoadPath);

                            lstrValues = lnkName.Text + "*" + hinhDocId.Value + "*" + hinhLatestVerID.Value + "*" + hinhDocName.Value;
                            if (hinhCheckState.Value == "O")
                            {
                                imgLock.ImageUrl = "../Images/folderlock.png";
                                imgLock.Visible = true;
                                if ((string.IsNullOrEmpty(strFromFolder)) || (strFromFolder == "GlobalFolder") || (strFromFolder == "Global"))
                                    FillGlobalOptions(cboDocSubFolderOptions, "D", "CIn", lstrValues);
                                else
                                    FillSiteOptions(cboDocSubFolderOptions, "D", "CIn", lstrValues);
                            }
                            else
                            {
                                if ((string.IsNullOrEmpty(strFromFolder)) || (strFromFolder == "GlobalFolder") || (strFromFolder == "Global"))
                                    FillGlobalOptions(cboDocSubFolderOptions, "D", "COut", lstrValues);
                                else
                                    FillSiteOptions(cboDocSubFolderOptions, "D", "COut", lstrValues);
                            }

                            imgFolder.ImageUrl = "../Images/documentIcon.png";


                            hinhFolderPath.Value = hinhFolderPath.Value + ":" + lnkName.Text + ":";

                            if (ViewState["FOLDERID"] == null)
                                ViewState["FOLDERID"] = "0";

                            dtblDocVersion = objDocument.GetDocVersions(strTrialName, Convert.ToString(ViewState["FOLDERID"]), hinhDocId.Value);
                            imgDiv.Attributes.Add("onclick", "javascript:return divexpandcollapse('div" + hinhDocId.Value + "','" + imgDiv.ClientID + "')");
                            if (dtblDocVersion.Rows.Count > 1)
                            {
                                lblVersion.Text = dtblDocVersion.Rows[0]["VERSION"].ToString();
                                hinhDocVersion.Value = dtblDocVersion.Rows[0]["VERSION"].ToString();
                                lblDescription.Text = dtblDocVersion.Rows[0]["VERSIONCOMMENTS"].ToString();
                                lstrUploadedBy = dtblDocVersion.Rows[0]["UPLOADEDBY"].ToString();
                                lblDateTimeUser.Text = ViewState["MODIFIED"].ToString() + ": " + objDocument.GetLocalTimeZone(Convert.ToDateTime(dtblDocVersion.Rows[0]["UPLOADEDDATE"]), Session["TimeDiffGMT"].ToString()) + "(" + Session["USERTIMEZONE"].ToString() + ") " + ViewState["MODIFIEDBY"].ToString() + " " + lstrUploadedBy;
                                grdView.Columns[1].HeaderText = ViewState["LBLNAME"].ToString();
                                grdView.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                                grdView.Columns[2].HeaderText = ViewState["LBLVER"].ToString();
                                grdView.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                                grdView.Columns[3].HeaderText = ViewState["LBLCOPY"].ToString();
                                grdView.Columns[3].HeaderStyle.CssClass = "GridHeaderLink";
                                grdView.Columns[4].HeaderText = ViewState["LBLRPTDESCRIPTION"].ToString();
                                grdView.Columns[4].HeaderStyle.CssClass = "GridHeaderLink";
                                grdView.Columns[5].HeaderText = ViewState["LBLDATETIMEUSER"].ToString();
                                grdView.Columns[5].HeaderStyle.CssClass = "GridHeaderLink";
                                dtblDocVersion.Rows[0].Delete();
                                grdView.DataSource = dtblDocVersion;
                                grdView.DataBind();
                            }
                            else
                            {
                                lblDescription.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENTS"));
                                lblDateTimeUser.Text = ViewState["MODIFIED"].ToString() + ": " + objDocument.GetLocalTimeZone(Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "DATEUPLOADED")), Session["TimeDiffGMT"].ToString()) + "(" + Session["USERTIMEZONE"].ToString() + ") " + ViewState["MODIFIEDBY"].ToString() + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "INITIALUPLOADED"));
                                lblVersion.Text = "1.0";
                                imgDiv.Visible = false;
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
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
                if (dtblDocument != null)
                {
                    dtblDocument.Dispose();
                }
                if (dtblDocVersion != null)
                {
                    dtblDocVersion.Dispose();
                }
            }
        }

        protected void cboGlobalOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            string lstrValues = string.Empty;
            string lstrOptions = string.Empty;

            lstrValues = ViewState["Height"].ToString() + "*" + strFromFolder + "*" + Convert.ToString(ViewState["FOLDERID"]) + "*" + strSiteID;
            lstrOptions = cboGlobalOptions.SelectedValue;
            if (lstrOptions.Length > 1)
                lstrOptions = lstrOptions.Substring(0, 1);

            switch (lstrOptions)
            {
                case "2":
                    Server.Transfer("CreateFolder.aspx?Values=" + lstrValues + "&FolderName=" + ViewState["MASTERCONTENT"].ToString());
                    break;
                case "3":
                    Server.Transfer("AddDocument.aspx?Values=" + lstrValues + "&FolderName=" + ViewState["MASTERCONTENT"].ToString() + "&SelectedSite=" + cboSiteList.SelectedValue + "&FNametoPass=" + cboSiteList.SelectedItem.Text);
                    break;
                case "4":
                    Session["ActionType"] = "c";
                    Server.Transfer("MasterContent.aspx?Action=c&Values=" + lstrValues + "&FolderName=" + ViewState["MASTERCONTENT"].ToString() + "&FromFolder=" + strFromFolder + "&FolderID=" + Convert.ToString(ViewState["FOLDERID"]) + "&SiteID=" + strSiteID);
                    break;
                case "5":
                    Session["ActionType"] = "m";
                    Server.Transfer("MasterContent.aspx?Action=m&Values=" + lstrValues + "&FolderName=" + ViewState["MASTERCONTENT"].ToString() + "&FromFolder=" + strFromFolder + "&FolderID=" + Convert.ToString(ViewState["FOLDERID"]) + "&SiteID=" + strSiteID);
                    break;
                case "6":
                    Session["ActionType"] = "d";
                    Server.Transfer("MasterContent.aspx?Action=d&Values=" + lstrValues + "&FolderName=" + ViewState["MASTERCONTENT"].ToString() + "&FromFolder=" + strFromFolder + "&FolderID=" + Convert.ToString(ViewState["FOLDERID"]) + "&SiteID=" + strSiteID + "&DeleteFlag=" + hinhDeletedVal.Value);
                    break;
                case "8":
                    Server.Transfer("RenameFolder.aspx?Values=" + lstrValues + "&FolderName=" + ViewState["MASTERCONTENT"].ToString() + "&Type=S");
                    break;
                case "9":
                    {
                        if (strFromFolder == "GlobalFolder" || strFromFolder == "SiteFolder")
                            Server.Transfer("FolderAuditLog.aspx?Values=" + lstrValues + "&FolderName=" + ViewState["MASTERCONTENT"].ToString());
                        else
                            Server.Transfer("MasterAuditLog.aspx?Values=" + lstrValues + "&FolderName=" + ViewState["MASTERCONTENT"].ToString());
                    }
                    break;

            }

        }



        protected void cboSubFolderOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlOption = (DropDownList)sender;
            string strSelectedID = ddlOption.SelectedValue;
            string strSelectedItem = ddlOption.SelectedItem.Text;
            string lstrValues = string.Empty;
            string lstrFolderValues = string.Empty;
            string[] larrstrVal;
            string lstrOptions = string.Empty;
            larrstrVal = strSelectedID.Split('*');
            if (ViewState["FOLDERID"].ToString() == null && strFromFolder != "Site")
            {
                ViewState["FOLDERID"] = "0";
                strFromFolder = "Global";
            }
            else if (strFromFolder == "Site" && ViewState["FOLDERID"] == null)
                ViewState["FOLDERID"] = strSiteID;
            else if (strFromFolder == "GlobalFolder")
                strSiteID = ViewState["FOLDERID"].ToString();

            if (strFromFolder == null)
                strFromFolder = "Global";

            if (larrstrVal[0].Length > 1)
                lstrOptions = larrstrVal[0].Substring(0, 1);
            else
                lstrOptions = larrstrVal[0].ToString();

            lstrFolderValues = ViewState["Height"].ToString() + "*" + strFromFolder + "*" + larrstrVal[2].ToString() + "*" + larrstrVal[4].ToString();

            switch (lstrOptions)
            {
                case "2":
                    Server.Transfer("CreateFolder.aspx?Values=" + lstrFolderValues + "&FolderName=" + larrstrVal[3].ToString() + "&Option=CreateFolder");
                    break;
                case "3":
                    Server.Transfer("AddDocument.aspx?Values=" + lstrFolderValues + "&FolderName=" + larrstrVal[3].ToString() + "&Option=AddDocument");
                    break;
                case "4":
                    Session["ActionType"] = "c";
                    Server.Transfer("MasterContent.aspx?Action=c&Values=" + lstrFolderValues + "&FolderName=" + larrstrVal[3].ToString() + "&FolderID=" + larrstrVal[2].ToString() + "&SiteID=" + larrstrVal[4].ToString() + "&Option=Copy");
                    break;
                case "5":
                    Session["ActionType"] = "m";
                    Server.Transfer("MasterContent.aspx?Action=m&Values=" + lstrFolderValues + "&FolderName=" + larrstrVal[3].ToString() + "&FolderID=" + larrstrVal[2].ToString() + "&SiteID=" + larrstrVal[4].ToString() + "&Option=Move");
                    break;
                case "6":
                    Session["ActionType"] = "d";
                    Server.Transfer("MasterContent.aspx?Action=d&Values=" + lstrFolderValues + "&FolderName=" + larrstrVal[3].ToString() + "&FolderID=" + larrstrVal[2].ToString() + "&SiteID=" + larrstrVal[4].ToString() + "&Option=Delete");
                    break;
                case "8":
                    Server.Transfer("RenameFolder.aspx?Values=" + lstrFolderValues + "&FolderName=" + larrstrVal[3].ToString() + "&Option=RenameFolder" + "&Type=F");
                    break;
                case "9":
                    Server.Transfer("FolderAuditLog.aspx?Values=" + lstrFolderValues + "&FolderName=" + larrstrVal[3].ToString() + "&FolderID=" + larrstrVal[2].ToString() + "&Option=AuditLog");
                    break;

            }
        }

        protected void cmdPaste_Click(object sender, EventArgs e)
        {
            bool blnStatus = false;
            string strAction = string.Empty;
            string strError = string.Empty;
            string strBasePath = string.Empty;
            string strSQL = string.Empty;
            string strFlag = string.Empty;
            DBHelper objDBHelper = null;
            Document objDocument = null;
            CTAdmin objCTAdmin = null;

            try
            {
                objDBHelper = new DBHelper(strTrialName);
                objDocument = new Document();
                objCTAdmin = new CTAdmin();
                strSQL = "SELECT OPRFLAG FROM CLIPPBOARD WHERE SESSIONID = '" + Session["SESSIONID"].ToString() + "'";
                strFlag = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                strBasePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strBasePath = strBasePath + strTrialName + @"\StudyBinder";
                if (strFlag == "c")
                    strAction = ViewState["COPY"].ToString();
                else if (strFlag == "m")
                    strAction = ViewState["MOVE"].ToString();

                blnStatus = objDocument.PasteClipboardInfo(strTrialName, strFolderName, strLoginID, strAction, Session["SESSIONID"].ToString(), Convert.ToString(ViewState["FOLDERID"]), strSiteID, Convert.ToInt32(ViewState["Height"].ToString()), ViewState["ERRORMSG"].ToString(), ViewState["COPY"].ToString(), strBasePath, ref strError);
                if (!blnStatus)
                    lblErrorMessage.Text = ViewState["SELECTDIFFERENTFOLDER"].ToString();
                else
                    FreeClipboard();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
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
                if (objCTAdmin != null)
                {
                    objCTAdmin = null;
                }
                if (blnStatus)
                    Server.Transfer("MasterContent.aspx");
            }
        }


        #region FreeClipboard

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FreeClipboard
        Description   : This Method is used to Free the clipboard information
        Author        : R.SaravanaPerumal
        Arguments     : strTrialName
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool FreeClipboard()
        {
            string lstrSQL = string.Empty;
            int lintStatus = 0;
            bool lblnStatus = false;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                lstrSQL = "DELETE FROM CLIPPBOARD WHERE SESSIONID = '" + Session["SESSIONID"].ToString() + "'";
                lintStatus = objDBHelper.ExecuteNonQuery(lstrSQL);
                if (lintStatus != -1)
                    lblnStatus = true;

                return lblnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
            finally
            {
                objDBHelper = null;
            }
        }
        #endregion


        protected void dbgDocVersions_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string strSiteID = string.Empty;
            string strSelectQuery = string.Empty;
            string strFolderType = string.Empty;
            string lstrUploadedBy = string.Empty;
            string lstrValues = string.Empty;
            string lstrFileLoadPath = string.Empty;
            DateTime dteUploaded;
            DBHelper objDBHelper = null;
            Document objDocument = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                objDocument = new Document();
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblDocName = (Label)e.Row.Cells[1].FindControl("lblDocName");
                    Label lblDocVersionNumber = (Label)e.Row.Cells[2].FindControl("lblDocVersionNumber");
                    Label lblDocCopy = (Label)e.Row.Cells[3].FindControl("lblDocCopy");
                    Label lblDocDescription = (Label)e.Row.Cells[4].FindControl("lblDocDescription");
                    Label lblDocDateTime = (Label)e.Row.Cells[5].FindControl("lblDocDateTime");

                    lblDocName.Text = ViewState["DOCNAME"].ToString();
                    lblDocVersionNumber.Text = ViewState["VERSION"].ToString();
                    lblDocCopy.Text = ViewState["LBLCOPY"].ToString();
                    lblDocDescription.Text = ViewState["DESCRIPTION"].ToString();
                    lblDocDateTime.Text = ViewState["DATETIMEUSER"].ToString();
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lnkDocVersionName = (HyperLink)e.Row.Cells[1].FindControl("lnkDocVersionName");
                    ImageButton imbCopy = (ImageButton)e.Row.Cells[3].FindControl("imbCopy");
                    HiddenField hinhDocVersionDocId = (HiddenField)e.Row.Cells[1].FindControl("hinhDocVersionDocId");
                    HiddenField hinhDocVersionName = (HiddenField)e.Row.Cells[1].FindControl("hinhDocVersionName");
                    HiddenField hinhCopyValue = (HiddenField)e.Row.Cells[2].FindControl("hinhCopyValue");
                    HiddenField hinhDocVersionLatestVerID = (HiddenField)e.Row.Cells[1].FindControl("hinhDocVersionLatestVerID");
                    HiddenField hinhDocVersionCheckState = (HiddenField)e.Row.Cells[1].FindControl("hinhDocVersionCheckState");
                    CheckBox chkDocSelect = (CheckBox)e.Row.Cells[0].FindControl("chkDocSelect");
                    Label lblDocumentVersion = (Label)e.Row.Cells[2].FindControl("lblDocumentVersion");
                    Label lblDocVersionDescription = (Label)e.Row.Cells[4].FindControl("lblDocVersionDescription");
                    Label lblDocVersionDateTimeUser = (Label)e.Row.Cells[5].FindControl("lblDocVersionDateTimeUser");
                    Image imgDocVersion = (Image)e.Row.Cells[5].FindControl("imgDocVersion");
                    Image imgDocVersionLock = (Image)e.Row.Cells[5].FindControl("imgDocVersionLock");

                    strSiteID = Convert.ToString(Request.QueryString["SiteID"]);
                    lnkDocVersionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FILENAME"));
                    hinhDocVersionDocId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DOCID"));
                    lblDocVersionDescription.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONCOMMENTS"));
                    hinhDocVersionName.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NAME"));
                    lblDocumentVersion.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSION"));
                    hinhDocVersionCheckState.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CHECKSTATE"));
                    lstrUploadedBy = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "UPLOADEDBY"));
                    dteUploaded = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "UPLOADEDDATE"));

                    lstrFileLoadPath = GetDownLoadPath(hinhDocVersionName.Value, hinhDocVersionDocId.Value, lnkDocVersionName.Text);
                    lnkDocVersionName.NavigateUrl = "~/DownloadFile.aspx?FilePath=" + Server.UrlEncode(lstrFileLoadPath);

                    lstrValues = lnkDocVersionName.Text + "*" + hinhDocVersionDocId.Value + "*" + hinhDocVersionLatestVerID.Value + "*" + hinhDocVersionName.Value;
                    if (hinhDocVersionCheckState.Value == "O")
                    {
                        imgDocVersionLock.ImageUrl = "../Images/folderlock.png";
                        imgDocVersionLock.Visible = true;
                    }

                    imgDocVersion.ImageUrl = "../Images/documentIcon.png";
                    imbCopy.ImageUrl = "../Images/documentcopy.png";

                    hinhCopyValue.Value = lstrValues;

                    hinhFolderPath.Value = hinhFolderPath.Value + ":" + lnkDocVersionName.Text + ":";

                    if (ViewState["FOLDERID"] == null)
                        ViewState["FOLDERID"] = "0";

                    hinhDocVersion.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSION"));
                    lblDocVersionDateTimeUser.Text = ViewState["MODIFIED"].ToString() + ": " + objDocument.GetLocalTimeZone(dteUploaded, Session["TimeDiffGMT"].ToString()) + "(" + Session["USERTIMEZONE"].ToString() + ") " + ViewState["MODIFIEDBY"].ToString() + " " + lstrUploadedBy;

                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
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
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetDownLoadPath
        Description   : This Method is used to get the download path
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetDownLoadPath(string strDocName, string strDocVer, string strFileName)
        {
            CTAdmin objCTAdmin = null;
            string lstrBasePath = string.Empty;
            string strSQL = string.Empty;
            string lstrFilePath = string.Empty;
            string lstrFileLoadPath = string.Empty;
            try
            {
                objCTAdmin = new CTAdmin();
                lstrBasePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                lstrBasePath = lstrBasePath + strTrialName + @"\StudyBinder\";
                if (strFromFolder == "Global" || strFromFolder == "GlobalFolder")
                {
                    lstrFilePath = @"GlobalFolders\";
                    strFromPage = "G";
                }
                else
                    lstrFilePath = @"site" + strSiteID + "\\";

                return lstrFileLoadPath = lstrBasePath + lstrFilePath + @"Folder" + Convert.ToString(ViewState["FOLDERID"]) + "\\Doc" + strDocName + "\\Version" + strDocVer + "\\" + strFileName;

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return "";
            }
            finally
            {
                if (objCTAdmin != null)
                {
                    objCTAdmin = null;
                }
            }
        }

        protected void cboDocSubFolderOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlOption = (DropDownList)sender;
            string strSelectedID = ddlOption.SelectedValue;
            string strSelectedItem = ddlOption.SelectedItem.Text;
            string lstrValues = string.Empty;
            string lstrFolderValues = string.Empty;
            string[] larrstrVal;
            string lstrOptions = string.Empty;
            larrstrVal = strSelectedID.Split('*');
            if (Convert.ToString(ViewState["FOLDERID"]) == string.Empty && strFromFolder != "Site")
            {
                ViewState["FOLDERID"] = "0";
                strFromFolder = "Global";
            }
            else if (strFromFolder == "Site" && ViewState["FOLDERID"] == null)
                ViewState["FOLDERID"] = strSiteID;
            else if (strFromFolder == "GlobalFolder")
                strSiteID = ViewState["FOLDERID"].ToString();
            if (strFromFolder == null)
                strFromFolder = "Global";

            if (larrstrVal[0].Length > 1)
                lstrOptions = larrstrVal[0].Substring(0, 1);
            else
                lstrOptions = larrstrVal[0].ToString();

            lstrFolderValues = ViewState["Height"].ToString() + "*" + strFromFolder + "*" + Convert.ToString(ViewState["FOLDERID"]) + "*" + strSiteID;

            switch (lstrOptions)
            {
                case "2":
                    Server.Transfer("CheckOut.aspx?Values=" + strSelectedID + "&DocName=" + larrstrVal[1].ToString() + "&FolderId=" + Convert.ToString(ViewState["FOLDERID"]) + "&FromFolder=" + strFromFolder + "&SiteID=" + strSiteID + "&DocVersion=" + hinhDocVersion.Value);
                    break;
                case "3":
                    Server.Transfer("CheckInDocument.aspx?Values=" + strSelectedID + "&DocName=" + larrstrVal[1].ToString() + "&FolderId=" + Convert.ToString(ViewState["FOLDERID"]) + "&FromFolder=" + strFromFolder + "&SiteID=" + strSiteID + "&FolderValues=" + lstrFolderValues);
                    break;
                case "4":
                    Session["ActionType"] = "c";
                    Server.Transfer("MasterContent.aspx?Action=c&Values=" + strSelectedID + "&DocName=" + larrstrVal[1].ToString() + "&FolderId=" + Convert.ToString(ViewState["FOLDERID"]) + "&FromFolder=" + strFromFolder + "&SiteID=" + strSiteID + "&FolderValues=" + lstrFolderValues + "&DocID=" + larrstrVal[3].ToString());
                    break;
                case "5":
                    Session["ActionType"] = "m";
                    if (IsDocumentCheckedOut(larrstrVal[3].ToString(), "Doc"))
                    {
                        lblErrorMessage.Text = ViewState["CHKDOUTDOCSCANNOTBEMOVED"].ToString();
                        lblErrorMessage.Visible = true;
                        return;
                    }
                    Server.Transfer("MasterContent.aspx?Action=m&Values=" + strSelectedID + "&DocName=" + larrstrVal[1].ToString() + "&FolderId=" + Convert.ToString(ViewState["FOLDERID"]) + "&FromFolder=" + strFromFolder + "&SiteID=" + strSiteID + "&FolderValues=" + lstrFolderValues + "&DocID=" + larrstrVal[3].ToString());
                    break;
                case "6":
                    Session["ActionType"] = "d";
                    Server.Transfer("MasterContent.aspx?Action=d&Values=" + strSelectedID + "&DocName=" + larrstrVal[1].ToString() + "&FolderId=" + Convert.ToString(ViewState["FOLDERID"]) + "&FromFolder=" + strFromFolder + "&SiteID=" + strSiteID + "&FolderValues=" + lstrFolderValues + "&DocID=" + larrstrVal[3].ToString());
                    break;
                case "8":
                    Server.Transfer("DocumentProperties.aspx?Values=" + strSelectedID + "&DocName=" + larrstrVal[1].ToString() + "&FolderId=" + Convert.ToString(ViewState["FOLDERID"]) + "&SiteID=" + strSiteID + "&FromPage=" + strFromFolder);
                    break;
                case "9":
                    Server.Transfer("FolderAuditLog.aspx?Values=" + strSelectedID + "&DocName=" + larrstrVal[1].ToString() + "&FolderId=" + Convert.ToString(ViewState["FOLDERID"]) + "&FromDoc=1");
                    break;

            }
        }

        protected void imbClipbpoard_Click(object sender, ImageClickEventArgs e)
        {
            if (strContainsData == "1")
            {
                Server.Transfer("ClipboardContent.aspx?FromFolder=" + strFromFolder + "&FolderID=" + Convert.ToString(ViewState["FOLDERID"]) + "&SiteID=" + strSiteID);
            }
            else
            {
                GetFolderPath();
            }
        }

        protected void cmdCopy_Click(object sender, EventArgs e)
        {
            CopyMove("c");
        }

        protected void cmdMove_Click(object sender, EventArgs e)
        {
            CopyMove("m");
        }

        #region CopyMove
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CopyMove
        Description   : This Method is used to insert into clippboard to cpoy or move
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void CopyMove(string pstrAction)
        {
            string lstrCopyDetails = string.Empty;
            string lstrFolderDetails = string.Empty;
            string lstrDocDetails = string.Empty;
            string lstrFolderName = string.Empty;
            string lstrFolderID = string.Empty;
            string lstrSiteID = string.Empty;
            string lstrDocFolderId = string.Empty;
            string lstrDocNameExt = string.Empty;
            string lstrDocName = string.Empty;
            string lstrDocId = string.Empty;
            string lstrDocVer = string.Empty;
            string lstrLtsVer = string.Empty;
            string lstrDocCheckState = string.Empty;
            string lstrDispType = string.Empty;
            bool lblnStatus = false;

            try
            {
                ViewState["DOCID"] = null;
                CoreLibrary.Document objDocument = new CoreLibrary.Document();
                for (int count = 0; count < dbgMasterContent.Rows.Count; count++)
                {
                    if (((CheckBox)dbgMasterContent.Rows[count].FindControl("chkSelect")).Checked)
                    {
                        lstrFolderName = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lnkName")).Text;
                        lstrFolderID = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhFolderID")).Value;
                        lstrSiteID = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhSiteID")).Value;
                        lstrDocNameExt = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lnkName")).Text;
                        lstrDocName = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhDocName")).Value;
                        lstrDocId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhDocId")).Value;
                        lstrDocVer = ((Label)dbgMasterContent.Rows[count].FindControl("lblVersion")).Text;
                        lstrLtsVer = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhLatestVerID")).Value;
                        lstrDocCheckState = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhCheckState")).Value;
                        lstrDocFolderId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhFolderId")).Value;
                        lstrDispType = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhDispType")).Value;

                        if (lstrDispType == "F")
                        {
                            if (lstrFolderDetails == "")
                                lstrFolderDetails = lstrFolderID + "*" + lstrFolderName + "*" + lstrSiteID + "*" + lstrFolderID + "*" + "F" + "**";
                            else
                                lstrFolderDetails = lstrFolderDetails + "," + lstrFolderID + "*" + lstrFolderName + "*" + lstrSiteID + "*" + lstrFolderID + "*" + "F" + "***";
                        }
                        else
                        {
                            if (lstrDocDetails == "")
                            {
                                lstrDocDetails = lstrDocName + "*" + lstrDocNameExt + "*" + lstrDocId + "*" + lstrLtsVer + "*" + "D" + "*" + lstrDocCheckState + "*" + lstrDocVer + "*" + lstrDocFolderId;
                                ViewState["DOCID"] = lstrDocId;
                            }
                            else
                            {
                                lstrDocDetails = lstrDocDetails + "," + lstrDocName + "*" + lstrDocNameExt + "*" + lstrDocId + "*" + lstrLtsVer + "*" + "D" + "*" + lstrDocCheckState + "*" + lstrDocVer + "*" + lstrDocFolderId;
                                ViewState["DOCID"] = ViewState["DOCID"].ToString() + "," + lstrDocId;
                            }
                        }
                    }
                }
                if (lstrDocDetails != "" && lstrFolderDetails != "")
                    lstrCopyDetails = lstrFolderDetails + "," + lstrDocDetails;
                else if (lstrDocDetails == "" && lstrFolderDetails != "")
                    lstrCopyDetails = lstrFolderDetails;
                else if (lstrDocDetails != "" && lstrFolderDetails == "")
                    lstrCopyDetails = lstrDocDetails;
                if (ViewState["DOCID"] != null)
                {
                    if (IsDocumentCheckedOut(ViewState["DOCID"].ToString(), "Doc"))
                    {
                        lblErrorMessage.Text = ViewState["CHKDOUTDOCSCANNOTBEMOVED"].ToString();
                        lblErrorMessage.Visible = true;
                        return;
                    }
                }
                if (lstrCopyDetails != "")
                    lblnStatus = objDocument.SetClipboardInfo(strTrialName, strLoginID, pstrAction, Session["SESSIONID"].ToString(), lstrCopyDetails, strSiteID);
                else
                {
                    if (pstrAction == "c")
                        lblErrorMessage.Text = ViewState["CopyMsg"].ToString();
                    else
                        lblErrorMessage.Text = ViewState["MoveMsg"].ToString();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (lblnStatus)
                    Server.Transfer("MasterContent.aspx");
            }
        }
        #endregion


        #region Filter
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Filter
        Description   : This Method is used to filter the Report List
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Filter()
        {
            DataTable dtblFolder = null;
            CoreLibrary.Document objDocument = null;
            string strUserSearchText = string.Empty;
            GridViewRow gvRow = dbgMasterContent.HeaderRow;
            TextBox txtFilter = (TextBox)gvRow.Cells[1].FindControl("txtFilter");
            if (txtFilter.Text.Trim() != string.Empty)
            {
                ViewState["AdditionalWhereConditionFolder"] = " WHERE UPPER(NAME) LIKE UPPER('" + txtFilter.Text.Trim().Replace('*', '%') + "')";
                ViewState["AdditionalWhereCondition"] = " AND UPPER(F.NAME) LIKE UPPER('" + txtFilter.Text.Trim().Replace('*', '%') + "')";
                ViewState["DOCFILTERNAME"] = txtFilter.Text;
            }
            else
            {
                ViewState["AdditionalWhereConditionFolder"] = string.Empty;
                ViewState["AdditionalWhereCondition"] = "";
                ViewState["DOCFILTERNAME"] = "";
            }
            strFlag = "1";
            dtblFolder = new DataTable();
            objDocument = new CoreLibrary.Document();
            if (Convert.ToString(ViewState["FOLDERID"]) == string.Empty)
                ViewState["FOLDERID"] = "0";
            dtblFolder = objDocument.GetFolders(strTrialName, strLoginID, Convert.ToString(ViewState["FOLDERID"]), Convert.ToString(ViewState["AdditionalWhereCondition"]), Convert.ToString(ViewState["DOCFILTERNAME"]), "F");
            if (dtblFolder.Rows.Count == 0)
            {
                lblErrorMessage.Text = Convert.ToString(ViewState["RES_LBL_SEARCHCRITERIANOTFOUND"]);
                lblErrorMessage.Visible = true;
            }
            else
                lblErrorMessage.Visible = false;
            LoadPage();
        }
        #endregion


        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            Filter();
        }

        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            DeleteVersions("B");
            strFlag = "1";
            LoadPage();

        }
        protected void dbgDocVersions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string strDocID = string.Empty;
            GridView dbg = (GridView)sender;
            if (e.CommandName == "Copy")
            {
                strDocID = e.CommandArgument.ToString();
                Session["ActionType"] = "c";
                GetClipboardInfo(strSiteID, Convert.ToString(ViewState["FOLDERID"]), strDocID);
                strFlag = "1";
                LoadPage();
                CheckClipboard();
            }
        }

        private bool IsDocumentCheckedOut(string pstrDocID, string pstrDocFolder)
        {
            bool blnStatus = false;
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            int intCount = -1;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                if (pstrDocFolder == "Doc")
                {
                    strSQL = "SELECT COUNT(*) FROM DOCCHECKOUT WHERE DOCID IN (" + pstrDocID + ")";
                }
                else
                {
                    strSQL = "SELECT COUNT(*) FROM DOCCHECKOUT WHERE FOLDERID IN (" + pstrDocID + ")";
                }
                intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (intCount > 0)
                {
                    blnStatus = true;
                }

                return blnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return blnStatus;
            }
        }

        #region GetSiteListForAUser
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSiteListForAUser
        Description   : This Method is used to get the site list for the user
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSiteListForAUser(string pstrLoginId,ref string pstrAssignedSiteID)
        {
            string lstrSQL = string.Empty;
            string strAssignedSiteIDs = string.Empty;
            DBHelper objDBHelper = null;
            Site objSite = new Site();
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginId + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS varchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginId + "' FOR XML PATH('')),2,200000) AS SingleCol";
                strAssignedSiteIDs = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));
                strAssignedSiteIDs = strAssignedSiteIDs.Trim().TrimEnd(',');
                pstrAssignedSiteID = strAssignedSiteIDs;
                if (strAssignedSiteIDs == string.Empty)
                    strAssignedSiteIDs = objSite.GetUsersGroupSiteIDs(pstrLoginId, objDBHelper);

                if (strAssignedSiteIDs != "-10000")
                    strAssignedSiteIDs = " AND SITEID IN (" + strAssignedSiteIDs + ") ";
                else
                    strAssignedSiteIDs = "";

                return strAssignedSiteIDs;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return strAssignedSiteIDs;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }

        }

        #endregion

        #region GetSiteList

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSiteList
        Description   : This Method is used to get the site list
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */

        private void GetSiteList()
        {
            string lstrRole = string.Empty;
            string lstrINVFlag = string.Empty;
            DataTable dtblSiteList = null;
            SiteTreeNameHelper objSiteTreeName = null;
            try
            {
                if (Convert.ToString(ViewState["ViewAllSitesAndCancel"]) == "1" || Convert.ToString(ViewState["AssignedSiteIds"]) == "")
                    lstrRole = "All";
                dtblSiteList = new DataTable();
                objSiteTreeName = new SiteTreeNameHelper();
                if (radInvestigator.Checked)
                    lstrINVFlag = "INVNAME";
                dtblSiteList = objSiteTreeName.GetSiteList(strTrialName, strLoginID, lstrRole, Convert.ToString(ViewState["AssignedSiteIds"]), Convert.ToString(ViewState["AdditionalWhereCondition"]), lstrINVFlag);
                DataRow drow = dtblSiteList.NewRow();
                dtblSiteList.Rows.InsertAt(drow, 0);
                dtblSiteList.Rows[0]["SITEIDENTIFIER"] = "Global";
                dtblSiteList.Rows[0]["INVNAME"] = "Global";
                dtblSiteList.Rows[0]["SITEID"] = "0";
                dtblSiteList.AcceptChanges();
                cboSiteList.DataSource = dtblSiteList;
                if (radSite.Checked)
                    cboSiteList.DataTextField = "SITEIDENTIFIER";
                else
                    cboSiteList.DataTextField = "INVNAME";

                cboSiteList.DataValueField = "SITEID";
                if (strSiteID == "")
                {
                    strSiteID = "0";
                }
                cboSiteList.DataBind();
                cboSiteList.SelectedValue = strSiteID;

                lblCount.Text = Convert.ToString(dtblSiteList.Rows.Count - 1);
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName, exLocalization);
            }
            finally
            {
                if (objSiteTreeName != null)
                {
                    objSiteTreeName = null;
                }
                if (dtblSiteList != null)
                {
                    dtblSiteList.Dispose();
                }
            }
        }

        #endregion

        private void FilterString(string strFlag)
        {
            if (txtFilter.Text.Trim() != "")
            {
                Session["txtFilter"] = txtFilter.Text;

                if (radSite.Checked)
                    ViewState["AdditionalWhereCondition"] = " AND UPPER(SITEIDENTIFIER) LIKE UPPER('" + txtFilter.Text.Trim().Replace('*', '%') + "')";
                else if (radInvestigator.Checked)
                    ViewState["AdditionalWhereCondition"] = " AND UPPER(INVNAME) LIKE UPPER('" + txtFilter.Text.Trim().Replace('*', '%') + "')";

            }
            else
            {
                ViewState["AdditionalWhereCondition"] = string.Empty;
                Session["txtFilter"] = string.Empty;
            }
            GetSiteList();
        }

        protected void radSite_CheckedChanged(object sender, EventArgs e)
        {
            if (radSite.Checked == true)
            {
                Session["radSelected"] = "Site";
                lblFilterName.Text = strSite;
                lblSelectedOption.Text = strSite + " - ";
                lblTotal.Text = ViewState["TOTALSITES"].ToString() + " :";
                strFlag = "1";
                ViewState["AdditionalWhereCondition"] = string.Empty;
                GetSiteList();
                Server.Transfer("MasterContent.aspx");
            }
        }

        protected void radInvestigator_CheckedChanged(object sender, EventArgs e)
        {
            if (radInvestigator.Checked == true)
            {
                Session["radSelected"] = null;
                lblFilterName.Text = ViewState["INVESTIGATOR"].ToString();
                lblSelectedOption.Text = ViewState["INVESTIGATOR"].ToString() + " - ";
                lblTotal.Text = ViewState["TOTALINVESTIGATOR"].ToString() + " :";
                strFlag = "1";
                ViewState["AdditionalWhereCondition"] = string.Empty;
                GetSiteList();
                Server.Transfer("MasterContent.aspx");
            }
        }

        protected void imbFilter_Click(object sender, ImageClickEventArgs e)
        {
            FilterString("0");
        }

        protected void cboSiteList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSiteList.SelectedValue == "0")
            {
                Server.Transfer("MasterContent.aspx?Module=Docs");
            }
            else
            {
                Server.Transfer("MasterContent.aspx?FromPage=Site&FromFolder=Site&FolderName=" + cboSiteList.SelectedItem.Text + "&SiteID=" + cboSiteList.SelectedValue);
            }
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            GridViewRow gvRow = dbgMasterContent.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtFilter = (TextBox)gvRow.Cells[0].FindControl("txtFilter");
                txtFilter.Text = string.Empty;
                ViewState["DOCFILTERNAME"] = string.Empty;
            }
            GetFolders("0");
        }     
    }
}