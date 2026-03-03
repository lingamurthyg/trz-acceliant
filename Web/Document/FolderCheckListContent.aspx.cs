/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : FolderCheckListContent.aspx.cs
Type : User Interface 
Description : This class is used to display the Global/Site CheckList content
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 12-Feb-2013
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
    public partial class FolderCheckListContent : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strCheckList = string.Empty;
        string strFolderName = string.Empty;
        string strFromFolder = string.Empty;
        string strFlag = string.Empty;
        string strSiteID = string.Empty;
        public string strAdminPermission = string.Empty;
        public string strGFNonePermission = string.Empty;
        public string strGFViewPermission = string.Empty;
        public string strGFModifyPermission = string.Empty;
        public string strGFDeletePermission = string.Empty;
        public string strSiteNonePermission = string.Empty;
        public string strSiteViewPermission = string.Empty;
        public string strModifyPermission = string.Empty;
        public string strDeletePermission = string.Empty;


        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strFlag = "1";
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strFromFolder = Convert.ToString(Request.QueryString["FromFolder"]);
                strSiteID = Convert.ToString(Request.QueryString["SiteID"]);
                strFolderName = Convert.ToString(Request.QueryString["FolderName"]);

                if (Convert.ToString(ViewState["AdminPermission"]) == string.Empty)
                    GetPermissions();

                SetPrivilege();
                Localization();
                if (!IsPostBack)
                {
                    if (strFromFolder == "GlobalCheckList")
                        GetGlobalCheckList(strTrialName, "G");
                    else
                        GetGlobalCheckList(strTrialName, strSiteID);
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            cmdCopycheckList.Attributes.Add("onclick", "javascript:return CopyCheckList('" + dbgMasterContent.ClientID + "','" + ViewState["strMsgCheckBox"].ToString() + "')");
            cmdDelete.Attributes.Add("onclick", "javascript:return ClientCheck('" + dbgMasterContent.ClientID + "','" + ViewState["strMsgDeleteMsg"].ToString() + "')");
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
                if (strGFViewPermission == "1" && strFromFolder == "GlobalCheckList")
                {
                    cmdCreateCheckList.Visible = false;
                    cmdDelete.Visible = false;

                }
                else if (strSiteViewPermission == "1" && strFromFolder == "CheckList")
                {
                    cmdCopycheckList.Visible = false;
                    cmdDelete.Visible = false;
                    cmdCreateCheckList.Visible = false;
                    cmdRename.Visible = false;
                }
                else if (strModifyPermission == "1" && strFromFolder == "CheckList")
                {
                    cmdCopycheckList.Visible = false;
                    cmdRename.Visible = false;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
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
            DataTable dtblRole = new DataTable();
            int intRoleId = 0;
            Role objRole = new Role();
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2500,25001,25002,25003,25004,25100,25101,25102,25103");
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
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
        }
        #endregion

        #region GetGlobalCheckList

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalCheckList
        Description   : This Method is used to get list of Global CheckList
        Author        : R.SaravanaPerumal
        Arguments     : pIntCurrentPage
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetGlobalCheckList(string strTrialName, string strSiteId)
        {
            DataTable dtblFolder = null;
            SiteTreeNameHelper objSiteTreeName = null;
            string strResourceDesc = string.Empty;
            string strWhereCondition = string.Empty;
            string strRoleId = string.Empty;
            try
            {
                dtblFolder = new DataTable();
                objSiteTreeName = new SiteTreeNameHelper();
                dtblFolder = objSiteTreeName.GetGlobalCheckList(strTrialName, strSiteId);
                dbgMasterContent.DataSource = dtblFolder;
                dbgMasterContent.DataBind();
            }
            catch (Exception ex)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objSiteTreeName != null)
                {
                    objSiteTreeName = null;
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
                string[] strarrResourceId = new string[19];
                strarrResourceId[0] = "RES_LBL_GLOBAL";
                strarrResourceId[1] = "RES_LBL_CHECKLISTPAGETITLE";
                strarrResourceId[2] = "RES_LBL_CREATECHKLIST";
                strarrResourceId[3] = "RES_BTN_COPYCHKLISTTO";
                strarrResourceId[4] = "RES_BTN_DELETE";
                strarrResourceId[5] = "RES_LBL_PATH";
                strarrResourceId[6] = "RES_MSG_NOCHKLSTSTASKSSELECTEDTOCOPY";
                strarrResourceId[7] = "RES_MSG_SELECTCHKLISTTODELETE";
                strarrResourceId[8] = "RES_MSG_NOPERMISSIONTOVIEWGLOBALCHKLSTS";
                strarrResourceId[9] = "RES_MSG_NOPERMISSIONTOVIEWSITECHKLSTS";
                strarrResourceId[10] = "RES_LBL_NAME";
                strarrResourceId[11] = "RES_LBL_CLICKONTASKSTOASSIGN";

                strarrResourceId[12] = "RES_LBL_CLICKTOCOPYCHKLIST";
                strarrResourceId[13] = "RES_LBL_CLICKTOCREATECHKLIST";
                strarrResourceId[14] = "RES_LBL_CLICKTODELCHKLIST";
                strarrResourceId[15] = "RES_LNK_CHECKLISTS";
                strarrResourceId[16] = "RES_MSG_DELSELECTEDCHKLSTCONFIRMATION";
                strarrResourceId[17] = "RES_MSG_PLZSELECTONECHECKLISTMSG";
                strarrResourceId[18] = "RES_BTN_RENAME";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);


                strCheckList = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdCreateCheckList.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdCreateCheckList.ToolTip = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdCopycheckList.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdCopycheckList.ToolTip = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdDelete.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdDelete.ToolTip = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();

                ViewState["strMsgCheckBox"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["strMsgDeleteMsg"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + "*" + dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["strMsgDeleteonlyMsg"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["strChecklistMsg"] = Convert.ToString(dtblResources.Rows[17]["RESOURCEVALUE"]);
 
                //lblMasterContentHeader.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblPath.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();

                if (strGFNonePermission == "1")
                    lblGlobalPermission.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                else if (strSiteNonePermission == "1")
                    lblGlobalPermission.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                cmdRename.Text = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                cmdRename.ToolTip = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                if (strFromFolder == "GlobalCheckList")
                {
                    HyperLink lnkPath = new HyperLink();
                    lnkPath.ControlStyle.CssClass = "GridHeaderLink";
                    lnkPath.Text = "[" + dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " : " + dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + "]";
                    lnkPath.NavigateUrl = "MasterContent.aspx";
                    pnlPath.Controls.Add(lnkPath);
                }
                else
                {
                    HyperLink lnkPath = new HyperLink();
                    lnkPath.ControlStyle.CssClass = "GridHeaderLink";
                    lnkPath.Text = "[" + strFolderName + " : " + dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + "]";
                    pnlPath.Controls.Add(lnkPath);
                }

                ViewState["LBLNAME"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                dbgMasterContent.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["LBLCLICK"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                dbgMasterContent.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["DELETEMESG"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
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


        protected void dbgMasterContent_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;

            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgMasterContent.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    Label lblName = (Label)e.Row.Cells[1].FindControl("lblName");
                    Label lblHeaderClickTask = (Label)e.Row.Cells[2].FindControl("lblHeaderClickTask");
                    lblName.Text = ViewState["LBLNAME"].ToString();
                    lblHeaderClickTask.Text = ViewState["LBLCLICK"].ToString();

                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lknName = (HyperLink)e.Row.Cells[1].FindControl("lknName");
                    HiddenField hinhCheckListID = (HiddenField)e.Row.Cells[1].FindControl("hinhCheckListID");
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    Label lblClickTask = (Label)e.Row.Cells[2].FindControl("lblClickTask");
                    Image imgFolder = (Image)e.Row.Cells[1].FindControl("imgFolder");

                    lknName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NAME"));
                    hinhCheckListID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CHECKLISTID"));
                    imgFolder.ImageUrl = "../Images/checklistfolder.png";
                    lknName.NavigateUrl = "CheckListContent.aspx?CheckListId=" + hinhCheckListID.Value + "&FromFolder=" + strFromFolder + "&FolderName=" + strFolderName + "&CheckListName=" + lknName.Text + "&SiteID=" + strSiteID;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {

            }
        }

        protected void cmdCreateCheckList_Click(object sender, EventArgs e)
        {
            Server.Transfer("CreateCheckList.aspx?FromFolder=" + strFromFolder + "&SiteID=" + strSiteID + "&FolderName=" + strFolderName);
        }

        protected void cmdCopycheckList_Click(object sender, EventArgs e)
        {
            string strCheckListId = string.Empty;
            string strCheckListName = string.Empty;
            string strCheckListURL = string.Empty;

            for (int count = 0; count < dbgMasterContent.Rows.Count; count++)
            {
                if (((CheckBox)dbgMasterContent.Rows[count].FindControl("chkSelect")).Checked)
                {
                    strCheckListId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhCheckListID")).Value;
                    strCheckListName = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lknName")).Text;
                    if (strCheckListURL == "")
                        strCheckListURL = strCheckListId + "*" + strCheckListName;
                    else
                        strCheckListURL = strCheckListURL + "," + strCheckListId + "*" + strCheckListName;
                }
            }
            //Server.Transfer("CopyCheckList.aspx?CheckList=" + strCheckListURL);
            if (strCheckListURL =="")
            {
                lblErrorMessage.Text = Convert.ToString(ViewState["strChecklistMsg"]);
            }
            else
            {
                Server.Transfer("CopyCheckList.aspx?CheckList=" + strCheckListURL+"&CheckListName="+strCheckListName, false);
            }

        }

        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            string strCheckListId = string.Empty;
            string strCheckListName = string.Empty;
            string strCheckListURL = string.Empty;

            for (int count = 0; count < dbgMasterContent.Rows.Count; count++)
            {
                if (((CheckBox)dbgMasterContent.Rows[count].FindControl("chkSelect")).Checked)
                {
                    strCheckListId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhCheckListID")).Value;
                    strCheckListName = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lknName")).Text;
                    if (strCheckListURL == "")
                        strCheckListURL = strCheckListId;
                    else
                        strCheckListURL = strCheckListURL + "," + strCheckListId;
                }
            }
            DeleteCheckList(strTrialName, strCheckListURL, strFromFolder);
        }

        #region DeleteCheckList

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteCheckList
        Description   : This Method is used to Delete the Checklist
        Author        : R.SaravanaPerumal
        Arguments     : pIntCurrentPage
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool DeleteCheckList(string pstrTrialName, string pstrCheckListId, string pstrFromFolder)
        {
            string lstrQuery = string.Empty;
            string lstrTempTableCheckList = string.Empty;
            bool lblnStatus = false;
            string lstrTempTableTask = string.Empty;
            string[] strarrCheckList = { };
            int lintCheckListCount = 0;
            string strarrCheckListID = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconDocument = null;
            IDbTransaction dtrDocument = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconDocument = objDBHelper.GetConnObject();
                dtrDocument = dconDocument.BeginTransaction();
                if (pstrCheckListId.IndexOf(',') > 0)
                {
                    strarrCheckList = pstrCheckListId.Split(',');
                    lintCheckListCount = strarrCheckList.Length;
                }
                else
                {
                    lintCheckListCount = 1;
                }

                if (pstrFromFolder == "GlobalCheckList")
                {
                    lstrTempTableCheckList = "GLOBALCHECKLIST";
                    lstrTempTableTask = "GLOBALCHECKLISTTASK";
                }
                else
                {
                    lstrTempTableCheckList = "SITECHECKLIST";
                    lstrTempTableTask = "SITECHECKLISTTASK";
                }
                if (lintCheckListCount != 1)
                {
                    for (int intCount = 0; intCount < lintCheckListCount; intCount++)
                    {
                        lstrQuery = "UPDATE " + lstrTempTableCheckList + " SET DELETED='Y' WHERE CHECKLISTID = " + Convert.ToInt32(strarrCheckList[intCount]) + " AND DELETED ='N'";
                        objDBHelper.ExecuteNonQuery(lstrQuery, dtrDocument);
                        lstrQuery = "";
                        lstrQuery = "UPDATE " + lstrTempTableTask + " SET DELETED='Y' WHERE CHECKLISTID = " + Convert.ToInt32(strarrCheckList[intCount]) + " AND DELETED ='N'";
                        objDBHelper.ExecuteNonQuery(lstrQuery, dtrDocument);
                    }
                }
                else
                {
                    if (pstrCheckListId != "")
                    {
                        lstrQuery = "UPDATE " + lstrTempTableCheckList + " SET DELETED='Y' WHERE CHECKLISTID = " + Convert.ToInt32(pstrCheckListId) + " AND DELETED ='N'";
                        objDBHelper.ExecuteNonQuery(lstrQuery, dtrDocument);
                        lstrQuery = "";
                        lstrQuery = "UPDATE " + lstrTempTableTask + " SET DELETED='Y' WHERE CHECKLISTID = " + Convert.ToInt32(pstrCheckListId) + " AND DELETED ='N'";
                        objDBHelper.ExecuteNonQuery(lstrQuery, dtrDocument);
                    }
                    else
                    {
                        MessageBox.Show(ViewState["strMsgDeleteonlyMsg"].ToString ());                                           
                    }
                }
                dtrDocument.Commit();
                lblnStatus = true;
                return lblnStatus;

            }
            catch (Exception ex)
            {
                dtrDocument.Rollback();
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconDocument != null)
                {
                    dconDocument = null;
                }
                if (dtrDocument != null)
                {
                    dtrDocument = null;
                }
                Server.Transfer("FolderCheckListContent.aspx");
            }
        }
        #endregion
        protected void cmdRename_Click(object sender, EventArgs e)
        {
            string strCheckListId = string.Empty;
            string strCheckListName = string.Empty;
            string strCheckListURL = string.Empty;

            for (int count = 0; count < dbgMasterContent.Rows.Count; count++)
            {
                if (((CheckBox)dbgMasterContent.Rows[count].FindControl("chkSelect")).Checked)
                {
                    strCheckListId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhCheckListID")).Value;
                    strCheckListName = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lknName")).Text;
                    if (strCheckListURL == "")
                        strCheckListURL = strCheckListId;
                    else
                        strCheckListURL = strCheckListURL + "," + strCheckListId;
                }
            }
            //Server.Transfer("CopyCheckList.aspx?CheckList=" + strCheckListURL);
            if (strCheckListURL == "")
            {
                lblErrorMessage.Text = Convert.ToString(ViewState["strChecklistMsg"]);
            }
            else
            {
                Server.Transfer("RenameCheckList.aspx?CheckListId=" + strCheckListId + "&CheckListName=" + strCheckListName + "&SiteID=" + strSiteID + "&FromFolder=" + strFromFolder);
            }

        }
    }
}