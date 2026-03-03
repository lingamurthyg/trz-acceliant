/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : CheckListContent.aspx.cs
Type : User Interface 
Description : This class is used to display the Global/Site Task content
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 20-Feb-2013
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
    public partial class CheckListContent : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strFolderName = string.Empty;
        string strFromFolder = string.Empty;
        string strSiteID = string.Empty;
        string strCheckListId = string.Empty;
        string strCheckListName = string.Empty;
        string strFromWhere = string.Empty;
        string strSelectOneOrMore = string.Empty;
       
        public string strGFViewPermission = string.Empty;
        public string strGFModifyPermission = string.Empty;
        public string strSiteViewPermission = string.Empty;
        public string strModifyPermission = string.Empty;
        public string strDeleteErrMsg = string.Empty;
        string strPath = string.Empty;
     
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();

                strFromFolder = Convert.ToString(Request.QueryString["FromFolder"]);
                strSiteID = Convert.ToString(Request.QueryString["SiteID"]);
                strFolderName = Convert.ToString(Request.QueryString["FolderName"]);
                strCheckListId = Convert.ToString(Request.QueryString["CheckListId"]);
                strCheckListName = Convert.ToString(Request.QueryString["CheckListName"]);
                if (Convert.ToString(ViewState["GFViewPermission"]) == string.Empty)
                    GetPermissions();

                SetPrivilege();
                Localization();
                if (!IsPostBack)
                {
                    if (strFromFolder == "GlobalCheckList")
                        GetTasksCL(strTrialName, "G", strCheckListId);
                    else
                        GetTasksCL(strTrialName, strSiteID, strCheckListId);
                }
            }
            catch (Exception ex)
            {
              AccLogHandler.LogException(strTrialName, ex);
            }
            cmdCopyCheckListTo.Attributes.Add("onclick", "javascript:return ClientCheck('" + dbgMasterContent.ClientID + "','" + ViewState["CopyCheckList"].ToString() + "')");
            cmdDelete.Attributes.Add("onclick", "javascript:return ConfirmDelete('" + dbgMasterContent.ClientID + "','" + strDeleteErrMsg + "','" + ViewState["DeleteConfirmMsg"].ToString() + "')");
            cmdDeleteTask.Attributes.Add("onclick", "javascript:return ClientCheck('" + dbgMasterContent.ClientID + "','" + ViewState["DeleteTaskMsg"].ToString() + "')");
            cmdAssignMultipleTasks.Attributes.Add("onclick", "javascript:return ClientCheck('" + dbgMasterContent.ClientID + "','" + strSelectOneOrMore + "')");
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
                    cmdDelete.Visible = false;                    
                    cmdAddTask.Visible = false;
                    cmdAssignMultipleTasks.Visible = false;
                    cmdDeleteTask.Visible = false;
                }
                else if (strSiteViewPermission == "1" && strFromFolder == "CheckList")
                {
                    cmdAddTask.Visible = false;
                    cmdDelete.Visible = false;                    
                    cmdAddTask.Visible = false;
                    cmdAssignMultipleTasks.Visible = false;
                    cmdCopyCheckListTo.Visible = false;
                }
                else if (strModifyPermission == "1" && strFromFolder == "CheckList")
                {
                    cmdCopyCheckListTo.Visible = false;
                    cmdAssignMultipleTasks.Visible = false;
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
            DataTable dtblRole = null;
            int intRoleId = 0;
            Role objRole = null;
            try
            {
                dtblRole = new DataTable();
                objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "25002,25003,25101,25102");
                if (dtblRole.Rows.Count > 0)
                {
                    strGFViewPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strGFModifyPermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    strSiteViewPermission = dtblRole.Rows[2]["PERMISSION"].ToString();
                    strModifyPermission = dtblRole.Rows[3]["PERMISSION"].ToString();
                    ViewState["GFViewPermission"] = strGFViewPermission;
                    ViewState["SiteViewPermission"] = strSiteViewPermission;
                    ViewState["ModifyPermission"] = strModifyPermission;

                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (dtblRole != null)
                {
                    dtblRole.Dispose();
                }
                if (objRole != null)
                {
                    objRole = null;
                }
            }
        }
        #endregion

        #region GetGlobalCheckList

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetTasksCL
        Description   : This Method is used to get list of Global CheckList Task
        Author        : R.SaravanaPerumal
        Arguments     : pIntCurrentPage
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetTasksCL(string strTrialName, string strSiteId, string strCheckListId)
        {
            string lstrTempTableCheckList = string.Empty;
            string lstrTempTableTask = string.Empty;
            string lstrQuery = string.Empty;
            DataTable dtblTaskList = null;
            DBHelper objDBHelper = null;
            try
            {
                dtblTaskList = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                if (strSiteId == "G")
                       lstrTempTableTask = "GLOBALCHECKLISTTASK";
                else
                       lstrTempTableTask = "SITECHECKLISTTASK";
               

                lstrQuery = "SELECT TASKID,TASKNAME,TASKDESCRIPTION FROM "+lstrTempTableTask+" WHERE DELETED='N' AND CHECKLISTID=" + strCheckListId;
                dtblTaskList = objDBHelper.FillDataTable(lstrQuery);

                dbgMasterContent.DataSource = dtblTaskList;
                dbgMasterContent.DataBind();
            }
            catch (Exception ex)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblTaskList != null)
                {
                    dtblTaskList.Dispose();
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
                string[] strarrResourceId = new string[17];
                strarrResourceId[0] = "RES_LBL_GLOBAL";
                strarrResourceId[1] = "RES_LBL_CHECKLISTPAGETITLE";
                strarrResourceId[2] = "RES_BTN_RENAME";
                strarrResourceId[3] = "RES_BTN_COPYCHKLISTTO";
                strarrResourceId[4] = "RES_BTN_DELETE";
                strarrResourceId[5] = "RES_LBL_ADDTASK";
                strarrResourceId[6] = "RES_BTN_DELETETASK";
                strarrResourceId[7] = "RES_BTN_ASSIGNMULTIPLETASKS";
                strarrResourceId[8] = "RES_LBL_CLICKONTASKSTOASSIGN";
                strarrResourceId[9] = "RES_MSG_SELECTCHKLISTTODELETE";
                strarrResourceId[10] = "RES_MSG_SELECT2ORMORETASKS";
                strarrResourceId[11] = "RES_MSG_DELSELECTEDCHKLSTCONFIRMATION";
                strarrResourceId[12] = "RES_MSG_SELECTATLEASTONETASK";
                strarrResourceId[13] = "RES_MSG_NOTASKSELECTEDFORDELETION";
                strarrResourceId[14] = "RES_LBL_TASK";
                strarrResourceId[15] = "RES_LBL_DESCRIPTION";
                strarrResourceId[16] = "RES_MSG_PLZSELECTATLEASTONETASKDELETE";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                if (strFromFolder == "GlobalCheckList")
                    lblMasterContentHeader.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " : "+ strCheckListName;
                else
                    lblMasterContentHeader.Text = strFolderName + " " + dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " : " + strCheckListName;
               
                cmdDelete.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdDelete.ToolTip = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdAddTask.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdAddTask.ToolTip = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCopyCheckListTo.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdCopyCheckListTo.ToolTip = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdDeleteTask.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdDeleteTask.ToolTip = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdAssignMultipleTasks.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdAssignMultipleTasks.ToolTip = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblUserMessage.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["strMsgCheckBox"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["strMsgDeleteMsg"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                strSelectOneOrMore = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["DeleteConfirmMsg"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["CopyCheckList"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["DeleteTaskMsg"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["TASK"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                dbgMasterContent.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["DESCRIPTION"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                dbgMasterContent.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["DeleteErrMsg"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                strDeleteErrMsg = Convert.ToString(ViewState["DeleteErrMsg"]);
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
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgMasterContent.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    Label lblHeaderTask = (Label)e.Row.Cells[1].FindControl("lblHeaderTask");
                    Label lblHeaderDesc = (Label)e.Row.Cells[2].FindControl("lblHeaderDesc");
                    lblHeaderTask.Text = ViewState["TASK"].ToString();
                    lblHeaderDesc.Text = ViewState["DESCRIPTION"].ToString();
                  
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lnkName = (HyperLink)e.Row.Cells[1].FindControl("lnkName");
                    HiddenField hinhTaskID = (HiddenField)e.Row.Cells[1].FindControl("hinhTaskID");
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    Label lblDescription = (Label)e.Row.Cells[2].FindControl("lblDescription");
                    hinhTaskID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TASKID"));
                    lnkName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TASKNAME"));
                    lblDescription.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TASKDESCRIPTION"));
                    if(strFromFolder == "GlobalCheckList")
                        strFromWhere = "Global";
                    else
                        strFromWhere = "SITE";

                    lnkName.NavigateUrl = "Newtask.aspx?CHECKLISTID=" + strCheckListId + "&TASKID=" + hinhTaskID.Value + "&SiteID=" + strSiteID + "&FromWhere=" + strFromWhere + "&Description=" + lblDescription.Text + "&TName=" + lnkName.Text;
                                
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

        protected void cmdCreateCheckList_Click(object sender, EventArgs e)
        {
           Server.Transfer("CreateCheckList.aspx?FromFolder="+strFromFolder+"&SiteID="+strSiteID+"&FolderName=" + strFolderName);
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
                    strCheckListId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhTaskID")).Value;
                    strCheckListName = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lnkName")).Text;
                    if (strCheckListURL == "")
                        strCheckListURL = strCheckListId+"*"+strCheckListName;
                    else
                        strCheckListURL = strCheckListURL + "," + strCheckListId + "*" + strCheckListName;
                }
            }
            strPath = string.Empty;
            strPath = "CopyCheckList.aspx?CheckList=" + strCheckListURL;
            Server.Transfer(strPath);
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
                    strCheckListId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhTaskID")).Value;
                    strCheckListName = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lnkName")).Text;
                    if (strCheckListURL == "")
                        strCheckListURL = strCheckListId + "*" + strCheckListName;
                    else
                        strCheckListURL = strCheckListURL + "," + strCheckListId + "*" + strCheckListName;
                }
            }
            if (strCheckListURL != string.Empty)
            {
                DeleteTask(strTrialName, "", strFromFolder, "C");
            }
        }

        #region DeleteTask

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteTask
        Description   : This Method is used to Delete all the tasks
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool DeleteTask(string pstrTrialName, string pstrTaskId, string pstrFromFolder, string pstrFrom)
        {
            string lstrQuery = string.Empty;
            string lstrTempTableCheckList = string.Empty;
            bool lblnStatus = false;
            string lstrColumnName = string.Empty;
            string lstrTempTableTask = string.Empty;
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

                if (pstrFromFolder == "GlobalCheckList")
                 lstrTempTableTask = "GLOBALCHECKLISTTASK";
                else
                  lstrTempTableTask = "SITECHECKLISTTASK";

                if (pstrFrom == "C")
                {
                    lstrQuery = "";
                    lstrQuery = "UPDATE " + lstrTempTableTask + " SET DELETED='Y' WHERE CHECKLISTID = " + strCheckListId + " AND DELETED ='N'";
                    lintCheckListCount =objDBHelper.ExecuteNonQuery(lstrQuery, dtrDocument);
                }
                else
                {
                    lstrQuery = "";
                    lstrQuery = "UPDATE " + lstrTempTableTask + " SET DELETED='Y' WHERE TASKID IN( " + pstrTaskId + ") AND DELETED ='N'";
                    lintCheckListCount = objDBHelper.ExecuteNonQuery(lstrQuery, dtrDocument);
                }

                if (lintCheckListCount != -1)
                {
                    lblnStatus = true;
                    dtrDocument.Commit();
                }
                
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
               // Server.Transfer("CheckListContent.aspx");
                string lstrRedirectPath="CheckListContent.aspx?CheckListId=" + strCheckListId + "&FromFolder=" + strFromFolder;
                Response.Redirect(lstrRedirectPath, false);
                System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }
        #endregion

        protected void cmdRename_Click(object sender, EventArgs e)
        {
            Server.Transfer("RenameCheckList.aspx?CheckListId=" + strCheckListId + "&CheckListName=" + strCheckListName + "&SiteID=" + strSiteID + "&FromFolder=" + strFromFolder);
        }

        protected void cmdAddTask_Click(object sender, EventArgs e)
        {
            Server.Transfer("AddTask.aspx?CheckListId=" + strCheckListId + "&CheckListName=" + strCheckListName + "&SiteID=" + strSiteID + "&FromFolder=" + strFromFolder);
        }

        protected void cmdAssignMultipleTasks_Click(object sender, EventArgs e)
        {
            string lstrTaskId = string.Empty;
            string lstrTaskName = string.Empty;
            string lstrTaskURL = string.Empty;
            string lstrDescription = string.Empty;
            string lstrFinalDescription = string.Empty;

            try
            {
                for (int count = 0; count < dbgMasterContent.Rows.Count; count++)
                {
                    if (((CheckBox)dbgMasterContent.Rows[count].FindControl("chkSelect")).Checked)
                    {
                        lstrTaskId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhTaskID")).Value;
                        lstrTaskName = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lnkName")).Text;
                        lstrDescription = ((Label)dbgMasterContent.Rows[count].FindControl("lblDescription")).Text;



                        if (lstrTaskURL == "")
                        {
                            lstrTaskURL = lstrTaskId;
                            lstrFinalDescription = lstrDescription;
                        }
                        else
                        {
                            lstrFinalDescription = lstrFinalDescription + "," + lstrDescription;
                            lstrTaskURL = lstrTaskURL + "," + lstrTaskId;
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
                strPath = string.Empty;
                strPath = "Newtask.aspx?CHECKLISTID=" + strCheckListId + "&ChklisName=" + strCheckListName + "&TASKID=" + lstrTaskURL + "&SiteID=" + strSiteID + "&FromWhere=Doc" + "&Description=" + lstrFinalDescription;
                Server.Transfer(strPath);
            }
        }

        protected void cmdDeleteTask_Click(object sender, EventArgs e)
        {
            string lstrTaskId = string.Empty;
            string lstrTaskName = string.Empty;
            string lstrTaskURL = string.Empty;
            try
            {
                for (int count = 0; count < dbgMasterContent.Rows.Count; count++)
                {
                    if (((CheckBox)dbgMasterContent.Rows[count].FindControl("chkSelect")).Checked)
                    {
                        lstrTaskId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhTaskID")).Value;
                        lstrTaskName = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lnkName")).Text;
                        if (lstrTaskURL == "")
                            lstrTaskURL = lstrTaskId;
                        else
                            lstrTaskURL = lstrTaskURL + "," + lstrTaskId;
                    }
                }
                if (lstrTaskURL == "")
                {
                    lblErrorMessage.Text = Convert.ToString(ViewState["DeleteErrMsg"]);
                }
                else
                    DeleteTask(strTrialName, lstrTaskURL, strFromFolder, "T");
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            
        }

        protected void cmdCopyCheckListTo_Click(object sender, EventArgs e)
        {
            string lstrTaskId = string.Empty;
            string lstrTaskName = string.Empty;
            string lstrTaskURL = string.Empty;

            try
            {
                for (int count = 0; count < dbgMasterContent.Rows.Count; count++)
                {
                    if (((CheckBox)dbgMasterContent.Rows[count].FindControl("chkSelect")).Checked)
                    {
                        lstrTaskId = ((HiddenField)dbgMasterContent.Rows[count].FindControl("hinhTaskID")).Value;
                        lstrTaskName = ((HyperLink)dbgMasterContent.Rows[count].FindControl("lnkName")).Text;
                        if (lstrTaskURL == "")
                            lstrTaskURL = lstrTaskId;
                        else
                            lstrTaskURL = lstrTaskURL + "," + lstrTaskId;
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                strPath = string.Empty;
                strPath = "CopyCheckList.aspx?TaskList=" + lstrTaskURL + "&CheckListID= " + strCheckListId + "&CheckListName= " + strCheckListName;
                Server.Transfer(strPath);
            }
        }
    }
}