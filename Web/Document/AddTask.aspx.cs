/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : AddTask.aspx.cs
Type : User Interface 
Description : This class is used to Add a Task
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 14-Feb-2013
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
using System.IO;

namespace Acceliant.Documents
{
    public partial class AddTask : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strFromPage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strFolderName = string.Empty;
        string strCheckListId = string.Empty;
        string strCheckListName = string.Empty;
        string strFromFolder = string.Empty;
        string strTaskNameExist = string.Empty;
        public string strErrorMesg = string.Empty;
     

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();

                strFromFolder = Convert.ToString(Request.QueryString["FromFolder"]);
                strFromPage = Convert.ToString(Request.QueryString["FromPage"]);
                strFolderName = Convert.ToString(Request.QueryString["FolderName"]);
                strCheckListId = Convert.ToString(Request.QueryString["CheckListId"]);
                strCheckListName = Convert.ToString(Request.QueryString["CheckListName"]);
              
                if (!IsPostBack)
                {
                  Localization();
                }
                
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }

            this.txtDescription.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.txtTaskName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
        }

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
                string[] strarrResourceId = new string[12];
                strarrResourceId[0] = "RES_LBL_ADDTASK";
                strarrResourceId[1] = "RES_LBL_ADDTASKTOCHECKLIST";
                strarrResourceId[2] = "RES_LBL_TASKNAME";
                strarrResourceId[3] = "RES_LBL_DESCRIPTION";
                strarrResourceId[4] = "RES_LBL_ADDMORETASKS";
                strarrResourceId[5] = "RES_LBL_CANCEL";
                strarrResourceId[6] = "RES_MSG_PROVIDEDIFFTASKNAME";
                strarrResourceId[7] = "RES_MSG_COMPLETEALLTHEDETAILS";
                strarrResourceId[8] = "RES_MSG_TASKNAMEALPHANUMVALIDATION";
                strarrResourceId[9] = "RES_MSG_TASKNAMEEXCEED30CHARS";
                strarrResourceId[10] = "RES_MSG_TASKDESCEXCEED150CHARS";
                strarrResourceId[11] = "RES_MSG_TASKDESCALPHANUMVALIDATION";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                hinhErrorMesgForDesc.Value = dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                hinhErrorMesgForName.Value = dtblResources.Rows[7]["RESOURCEVALUE"].ToString()+"|"+dtblResources.Rows[8]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
               
                lblHeader.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();

                if (strFromFolder == "GlobalCheckList")
                    lblAddTaskSubHeader.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString().Replace("%%1%%", strCheckListName);
                else
                {
                    lblAddTaskSubHeader.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString().Replace("%%1%%", strCheckListName);
                    lblAddTaskSubHeader.Text = lblAddTaskSubHeader.Text.Replace("%%2%%", strFolderName);
                }

                lblDescription.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblName.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["TaskNameExist"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdAddTask.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdAddTask.ToolTip = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdAddMoreTask.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdAddMoreTask.ToolTip = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.ToolTip = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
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

        protected void cmdAddTask_Click(object sender, EventArgs e)
        {
            bool blnStatus = true;
            try
            {
                if (strFromFolder == "GlobalCheckList")
                   blnStatus = AddNewTask(strTrialName, "G");
                else
                   blnStatus = AddNewTask(strTrialName, "S");
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName, exLocalization);
            }
            finally
            {
                if (blnStatus)
                    Server.Transfer("CheckListContent.aspx");
            }
        }

        #region AddNewTask
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : AddNewTask
        Description   : This Method is used to Add a Task
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool AddNewTask(string pstrTrialName, string pstrFromPage)
        {
            string lstrQuery = string.Empty;
            string lstrSQL = string.Empty;
            string lstrTempTableName = string.Empty;
            StringBuilder lstrInstQuery = new StringBuilder();
            int lintCount = 0;
            int lintQueryStatus = 0;
            int lintTaskID = 0;
            bool lblnStatus = false;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                if (pstrFromPage == "G")
                    lstrTempTableName = "GLOBALCHECKLISTTASK";
                else
                    lstrTempTableName = "SITECHECKLISTTASK";

                lstrQuery = "SELECT COUNT(TASKNAME) CHKCOUNT FROM " + lstrTempTableName + " WHERE DELETED='N' AND LOWER(TASKNAME)=LOWER('" + txtTaskName.Text + "')";

                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));

                if (lintCount > 0)
                {
                    lblErrorMessage.Text = ViewState["TaskNameExist"].ToString();
                    return lblnStatus;
                }

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL = "SELECT SITECHECKLIST_SEQ.NEXTVAL NEXTVERID FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL = "SELECT NEXT VALUE FOR SITECHECKLIST_SEQ";

                lintTaskID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));

                lstrInstQuery.Append("INSERT INTO " + lstrTempTableName + "(TASKID,TASKNAME,TASKDESCRIPTION,CHECKLISTID,DELETED) VALUES ('");
                lstrInstQuery.Append(lintTaskID);
                lstrInstQuery.Append("','");
                lstrInstQuery.Append(txtTaskName.Text);
                lstrInstQuery.Append("','");
                lstrInstQuery.Append(txtDescription.Text);
                lstrInstQuery.Append("','");
                lstrInstQuery.Append(strCheckListId+"','N')");

                lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString());
                
                if (lintQueryStatus != -1)
                    lblnStatus = true;

                return lblnStatus;

            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName, exLocalization);
                return lblnStatus;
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


        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("CheckListContent.aspx");
        }

        protected void cmdAddMoreTask_Click(object sender, EventArgs e)
        {
            try
            {
                if (strFromFolder == "GlobalCheckList")
                    AddNewTask(strTrialName, "G");
                else
                    AddNewTask(strTrialName, "S");

                txtTaskName.Text = "";
                txtDescription.Text = "";
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName, exLocalization);
            }
        }
    }
}