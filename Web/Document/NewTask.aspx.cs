/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : Newtask.aspx.cs
Type : User Interface 
Description : This class is used to send new task
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 20-Dec-2012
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
using System.IO;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Documents
{
    public partial class NewTask : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        char chrMode = 'N';
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        int intTaskId = 0;
        string strFromPage = string.Empty;
        string strCreatePermission = string.Empty;
        public string strFromPageToAddressBook = "TEAMSITE";

       
        protected void Page_Load(object sender, EventArgs e)
        {
            string strTaskID = string.Empty;
            try
            {
                Initialize();
                if (!IsPostBack)
                {
                    Localization();
                    if (Convert.ToString(ViewState["FromWhere"]).ToUpper() == "SITE")
                    {
                        txtTaskTitle.Text = Convert.ToString(Request.QueryString["TName"]);
                        txtMsgBody.Text = Convert.ToString(ViewState["MessageBody"]);
                        if (Request.QueryString["SID"] != null)
                            ViewState["SID"] = Request.QueryString["SID"].ToString();
                    }
                    else
                    {
                        if (Convert.ToString(ViewState["TASKID"]) != string.Empty)
                        {
                            strTaskID = Convert.ToString(ViewState["TASKID"]);
                            if (strTaskID.IndexOf(',') > 0)
                            {
                                string[] strarrTaskID = { };
                                strarrTaskID = strTaskID.Split(',');
                                for (int intCount = 0; intCount < strarrTaskID.Length; intCount++)
                                    GetTaskDetails(Convert.ToInt32(strarrTaskID[intCount]));
                            }
                            else
                            {
                                GetTaskDetails(Convert.ToInt32(strTaskID));
                            }
                        }
                    }
                }
                cmdSelectSendTo.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtTaskTo.ClientID + "','" + hinhSendToID.ClientID + "');");
                txtTaskTo.Attributes.Add("readonly", "readonly");
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
       }
        #region "User Defined Functions"


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetTaskDetails
        Description : This Method is used to get task details
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetTaskDetails(int pintTaskID)
        {
            DBHelper objDBHelper = null;
            IDbConnection dconTask = null;
            IDataReader drdrTask = null;
            string lstrSelectQuery = string.Empty;
            intTaskId = pintTaskID;
            string lstrDueDate = string.Empty;
            DateTime ldteDueDate = System.DateTime.Now;
            string lstrUntilDate = string.Empty;
            DateTime ldteUntilDate = System.DateTime.Now;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dconTask = objDBHelper.GetConnObject();
                lstrSelectQuery = "SELECT TASKID, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + "TO_CHAR(DATESENT,'mm/dd/yyyy') DATESENT, TO_CHAR(DUEDATE,'mm/dd/yyyy') DUEDATE, TO_CHAR(REPEATUNTILDATE,'mm/dd/yyyy') REPEATUNTILDATE ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + "CONVERT(varchar,DATESENT,101) DATESENT, CONVERT(Varchar,DUEDATE,101) DUEDATE, CONVERT(Varchar,REPEATUNTILDATE,101) REPEATUNTILDATE ";
                lstrSelectQuery = lstrSelectQuery + ",TASKNAME,COMMENTS,PRIORITY,REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS FROM TASKMASTER WHERE TASKID = '" + intTaskId.ToString() + "'";
                drdrTask = objDBHelper.ExecuteDataReader(lstrSelectQuery, dconTask);
               
                    while (drdrTask.Read())
                    {
                        txtTaskTitle.Text = Convert.ToString(drdrTask["TASKNAME"]);
                        rdlPriority.SelectedValue = Convert.ToString(drdrTask["PRIORITY"]);
                        txtMsgBody.Text = Convert.ToString(ViewState["MessageBody"]);
                        if (Convert.ToString(drdrTask["DUEDATE"]) != String.Empty)
                        {
                            lstrDueDate = Convert.ToString(drdrTask["DUEDATE"]);
                            rdlDueDate.Items[1].Selected = true;
                            ldteDueDate = Convert.ToDateTime(lstrDueDate);
                            txtDueDate.Text = String.Format("{0:dd-MMM-yyyy}", ldteDueDate);
                        }
                        if (Convert.ToString(drdrTask["REPEATFREQUENCY"]) != String.Empty)
                        {
                            cboEvery.SelectedValue = Convert.ToString(drdrTask["REPEATFREQUENCY"]);
                            cboDuration.SelectedValue = Convert.ToString(drdrTask["REPEATFREQUENCYTIMEUNITS"]);
                            cboEvery.Enabled = true;
                            cboDuration.Enabled = true;
                            rdlRepeat.Items[1].Selected = true;
                        }
                        if (Convert.ToString(drdrTask["REPEATUNTILDATE"]) != String.Empty)
                        {
                            lstrUntilDate = Convert.ToString(drdrTask["REPEATUNTILDATE"]);
                            rdlDuration.Items[1].Selected = true;
                            ldteUntilDate = Convert.ToDateTime(lstrUntilDate);
                            txtUntilDate.Text = String.Format("{0:dd-MMM-yyyy}", ldteUntilDate);
                        }


                    }
               
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (drdrTask != null)
                {
                   drdrTask = null;
                }
                if (dconTask != null)
                {
                    dconTask = null;
                }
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
            int intRoleId = 0;
            DataTable dtblRole = null;
            Role objRole = null;
            try
            {
                dtblRole = new DataTable();
                objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "1100");
                if (dtblRole.Rows.Count > 0)
                {
                    strCreatePermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["CreatePermission"] = strCreatePermission;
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

                if (Request.QueryString["CHECKLISTID"] != null)
                    ViewState["CHECKLISTID"] = Request.QueryString["CHECKLISTID"].ToString();
                if (Request.QueryString["TASKID"] != null)
                {
                    ViewState["TASKID"] = Request.QueryString["TASKID"].ToString();
                    chrMode = 'E';
                }
                if (Request.QueryString["Description"] != null)
                    ViewState["MessageBody"] = Request.QueryString["Description"].ToString();

                if (Request.QueryString["FromWhere"] != null)
                    ViewState["FromWhere"] = Request.QueryString["FromWhere"].ToString();
                strFromPage = Convert.ToString(ViewState["FromWhere"]);
                if (Request.QueryString["Send"] != null)
                    ViewState["Send"] = Request.QueryString["Send"].ToString();

                if (Request.QueryString["ChklisName"] != null)
                    ViewState["ChklisName"] = Convert.ToString(Request.QueryString["ChklisName"]);
                GetPermissions();
            }
            catch (Exception ExInitialize)
            {
                AccLogHandler.LogException(strTrialName, ExInitialize);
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
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[41];
                strarrResourceId[0] = "RES_LBL_NEWTASK";
                strarrResourceId[1] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                strarrResourceId[2] = "RES_LBL_ASSIGNTASK";
                strarrResourceId[3] = "RES_LBL_ASSIGNTASKTOUSERS";
                strarrResourceId[4] = "RES_LBL_TO";
                strarrResourceId[5] = "RES_BTN_SELECTUSERS";
                strarrResourceId[6] = "RES_LBL_TASKTITLE";
                strarrResourceId[7] = "RES_LBL_PRIORITY";
                strarrResourceId[8] = "RES_LBL_DUEDATE";
                strarrResourceId[9] = "RES_LBL_DATEFORMATDDMMMYYYY";
                strarrResourceId[10] = "RES_LBL_REPEAT";
                strarrResourceId[11] = "RES_LBL_DURATION";
                strarrResourceId[12] = "RES_LBL_MESSAGE";
                strarrResourceId[13] = "RES_BTN_SEND";
                strarrResourceId[14] = "RES_LBL_CANCEL";
                strarrResourceId[15] = "RES_LBL_HIGH";
                strarrResourceId[16] = "RES_LBL_MEDIUM";
                strarrResourceId[17] = "RES_LBL_LOW";
                strarrResourceId[18] = "RES_LBL_NODUEDATE";
                strarrResourceId[19] = "RES_LBL_DUEONCOLON";
                strarrResourceId[20] = "RES_LBL_NOREPEAT";
                strarrResourceId[21] = "RES_LBL_REPEATCOLON";
                strarrResourceId[22] = "RES_LBL_EVERY";
                strarrResourceId[23] = "RES_LBL_EVERY2";
                strarrResourceId[24] = "RES_LBL_EVERY3";
                strarrResourceId[25] = "RES_LBL_DAY";
                strarrResourceId[26] = "RES_LBL_WEEK";
                strarrResourceId[27] = "RES_LBL_MONTH";
                strarrResourceId[28] = "RES_LBL_FOREVER";
                strarrResourceId[29] = "RES_LBL_UNTILCOLON";
                strarrResourceId[30] = "RES_MSG_NOUSERSSELECTED";
                strarrResourceId[31] = "RES_MSG_INVALIDUSERNOMSESSAGESEND";
                strarrResourceId[32] = "RES_MSG_TITLEFORTASK";
                strarrResourceId[33] = "RES_MSG_EMPTYSELECTEDDATE";
                strarrResourceId[34] = "RES_MSG_DUEDATENOTLESSTHANCURRENTDATE";
                strarrResourceId[35] = "RES_MSG_EMPTYSELECTEDDATE";
                strarrResourceId[36] = "RES_MSG_UNTILDATENOTLESSTHANCURRENTDATE";
                strarrResourceId[37] = "RES_MSG_UNTILDATENOTLESSTHANDUEDATE";
                strarrResourceId[38] = "RES_MSG_TASKSENDSUCCESSFULLY";
                strarrResourceId[39] = "RES_MSG_ENTERVALIDDATEINFORMATDDMMYYYY";
                strarrResourceId[40] = "RES_MSG_SUMMARYHEADING";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                vsumTask.HeaderText = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                lblHeader.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                this.Page.Title =  dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblMsgMandatory.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblNewTaskMsg.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblTaskTo.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdSelectSendTo.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdSelectSendTo.ToolTip = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblTaskTitle.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblPriority.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblDueDate.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                lblDateFormat1.Text = "("+dtblResources.Rows[9]["RESOURCEVALUE"].ToString()+")";
                lblDateFormat2.Text = "(" + dtblResources.Rows[9]["RESOURCEVALUE"].ToString() + ")";
                lblRepeat.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblDuration.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblMsgBody.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdSave.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                cmdSave.ToolTip = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                cmdCancel.ToolTip = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                rdlPriority.Items[0].Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                rdlPriority.Items[1].Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                rdlPriority.Items[2].Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                rdlDueDate.Items[0].Text = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                rdlDueDate.Items[1].Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                rdlRepeat.Items[0].Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                rdlRepeat.Items[1].Text = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                cboEvery.Items[0].Text = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                cboEvery.Items[1].Text = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                cboEvery.Items[2].Text = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                cboDuration.Items[0].Text = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                cboDuration.Items[1].Text = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                cboDuration.Items[2].Text = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                rdlDuration.Items[0].Text = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                rdlDuration.Items[1].Text = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                hinhSendToErrMsg.Value = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_INVALIDUSERNOMSESSAGESEND"] = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                hinhTitleErrMsg.Value = dtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_EMPTYSELECTEDDATE"] = dtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_DUEDATENOTLESSTHANCURRENTDATE"] = dtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_EMPTYSELECTEDDATE"] = dtblResources.Rows[35]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_UNTILDATENOTLESSTHANCURRENTDATE"] = dtblResources.Rows[36]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_UNTILDATENOTLESSTHANDUEDATE"] = dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_TASKSENDSUCCESSFULLY"] = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_ENTERVALIDDATEINFORMATDDMMYYYY"] = dtblResources.Rows[39]["RESOURCEVALUE"].ToString();
                rdlPriority.Items[0].Selected = true;
                rdlDueDate.Items[0].Selected = true;
                rdlRepeat.Items[0].Selected = true;
                rdlDuration.Items[0].Selected = true;
                txtDueDate.Text = string.Empty;
                cboEvery.Enabled = false;
                cboDuration.Enabled = false;
                rdlDuration.Enabled = false;
                txtUntilDate.Text = "";
            }
            catch (Exception ExLocalization)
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
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NavigateToList
        Description : This Method is used to Navigate away from the current page
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void NavigateToList()
        {
            Server.Transfer("FolderCheckListContent.aspx?FromFolder=GlobalCheckList");
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ControlValidate
        Description : This Method is used to Validate Controls
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool ControlValidate()
        {
            DBHelper objDBHelper = null;
            string lstrQuery = string.Empty;
            string[] lstrarrValidUsers = null;
            int lintUserLoop = 0;
            lblMessage.Visible = true;
            DateTime ldteDueDate = System.DateTime.Now;
            DateTime ldteUntilDate = System.DateTime.Now;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                if (txtDueDate.Text.Trim() != "")
                    ldteDueDate = Convert.ToDateTime(txtDueDate.Text.Trim());
            }
            catch (Exception ExDueDate)
            {
                lblMessage.Visible = true;
                lblMessage.Text = Convert.ToString(ViewState["RES_MSG_ENTERVALIDDATEINFORMATDDMMYYYY"]);
                return false;
            }
            try
            {
            if (txtUntilDate.Text.Trim() != "")
                ldteUntilDate = Convert.ToDateTime(txtUntilDate.Text.Trim());
            }
            catch (Exception ExUntilDate)
            {
                lblMessage.Visible = true;
                lblMessage.Text = Convert.ToString(ViewState["RES_MSG_ENTERVALIDDATEINFORMATDDMMYYYY"]);
                return false;
            }
            if (txtTaskTo.Text == string.Empty)
            {
                lblMessage.Text = Convert.ToString(ViewState["RES_MSG_NOUSERSSELECTED"]);
                return false;
            }
            else
            {
                lstrarrValidUsers = txtTaskTo.Text.Split(',');
                for (lintUserLoop = 0; lintUserLoop < lstrarrValidUsers.Length; lintUserLoop++)
                {
                    if (ViewState["FromWhere"] != null && ViewState["FromWhere"].ToString() == "EPRO")
                        lstrQuery = "SELECT COUNT(*) FROM EPRO_CTUSER WHERE LOGINID = '" + lstrarrValidUsers[lintUserLoop] + "'";
                    else
                        lstrQuery = "SELECT COUNT(*) FROM CTUSER WHERE LOGINID = '" + lstrarrValidUsers[lintUserLoop] + "'";
                    if (Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery)) == 0)
                    {
                        lblMessage.Text = Convert.ToString(ViewState["RES_MSG_INVALIDUSERNOMSESSAGESEND"]);
                        return false;
                    }
                }
            }
            if (txtTaskTitle.Text == string.Empty)
            {
                lblMessage.Text = Convert.ToString(ViewState["RES_MSG_TITLEFORTASK"]);
                return false;
            }
            if (rdlDueDate.SelectedValue == "1" && txtDueDate.Text.Trim() == string.Empty)
            {
                lblMessage.Text = Convert.ToString(ViewState["RES_MSG_EMPTYSELECTEDDATE"]);
                return false;
            }
            if (rdlDueDate.SelectedValue == "1" && txtDueDate.Text.Trim() != string.Empty)
            {
                ldteDueDate = Convert.ToDateTime(txtDueDate.Text.Trim());
                if (rdlDueDate.SelectedValue == "1" && ldteDueDate < Convert.ToDateTime(System.DateTime.Now.ToShortDateString()))
                {
                    lblMessage.Text = Convert.ToString(ViewState["RES_MSG_DUEDATENOTLESSTHANCURRENTDATE"]);
                    return false;
                }
            }
            if (rdlDuration.SelectedValue == "1" && txtUntilDate.Text.Trim() == string.Empty)
            {
                if (rdlDuration.Items[1].Selected == true)
                {
                    lblMessage.Text = Convert.ToString(ViewState["RES_MSG_EMPTYSELECTEDDATE"]);
                    return false;
                }
            }

            if (rdlDuration.SelectedValue == "1" && txtUntilDate.Text.Trim() != string.Empty)
            {
                ldteUntilDate = Convert.ToDateTime(txtUntilDate.Text.Trim());
                if (rdlDuration.SelectedValue == "1" && ldteUntilDate < Convert.ToDateTime(System.DateTime.Now.ToShortDateString()))
                {
                    lblMessage.Text = Convert.ToString(ViewState["RES_MSG_UNTILDATENOTLESSTHANCURRENTDATE"]);
                    return false;
                }
                if (ldteUntilDate < ldteDueDate)
                {
                    lblMessage.Text = Convert.ToString(ViewState["RES_MSG_UNTILDATENOTLESSTHANDUEDATE"]);
                    return false;
                }
            }
            objDBHelper = null;
            lblMessage.Visible = false;
            return true;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SendTask
        Description : This Method is used to Send the Task
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SendTask()
        {
            string lstrUTCDateTime = null;
            string[] lstrSendTo = null;
            DBHelper objDBHelper = null;
           
            try
            {
                lstrUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(strTrialName);
                int intExeucteResult = 0;
                string lstrQuery = string.Empty;
                string lstrTaskTitle = txtTaskTitle.Text.Trim().Replace("'", "''");
                string lstrTaskMsgBody = txtMsgBody.Text.Trim().Replace("'", "''");
                if (ControlValidate() == false) return;
                if (txtTaskTo.Text != string.Empty)
                {
                    lstrSendTo = txtTaskTo.Text.Split(',');
                }
                DateTime ldteDueDate = System.DateTime.Now;
                DateTime ldteUntilDate = System.DateTime.Now;

                if (txtDueDate.Text.Trim() != "")
                    ldteDueDate = Convert.ToDateTime(txtDueDate.Text.Trim());
                if (txtUntilDate.Text.Trim() != "")
                    ldteUntilDate = Convert.ToDateTime(txtUntilDate.Text.Trim());
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = "SELECT NVL(MAX(TASKID),0)+ 1 FROM TASKMASTER";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = "SELECT ISNULL(MAX(TASKID),0)+ 1 FROM TASKMASTER";
                intTaskId = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = "INSERT INTO TASKMASTER(TASKID,DATESENT,TASKNAME,COMMENTS,PRIORITY,ACKNOWLEDGE,RECEIVERTYPE,DATECREATED,ASSIGNERLOGINID) values('" + intTaskId.ToString() + "',TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),'" + lstrTaskTitle + "','" + lstrTaskMsgBody + "','" + rdlPriority.SelectedValue + "','0','1',TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),'" + strLoginID + "')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = "INSERT INTO TASKMASTER(TASKID,DATESENT,TASKNAME,COMMENTS,PRIORITY,ACKNOWLEDGE,RECEIVERTYPE,DATECREATED,ASSIGNERLOGINID) values('" + intTaskId.ToString() + "',Convert(Datetime,'" + lstrUTCDateTime + "',110),'" + lstrTaskTitle + "','" + lstrTaskMsgBody + "','" + rdlPriority.SelectedValue + "','0','1',Convert(Datetime,'" + lstrUTCDateTime + "',110),'" + strLoginID + "')";

                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString());

                if (rdlDueDate.Items[1].Selected == true)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = "UPDATE TASKMASTER SET DUEDATE =  TO_DATE('" + String.Format("{0:MM/dd/yyyy}", ldteDueDate) + "','mm/dd/yyyy')  WHERE TASKID='" + intTaskId.ToString() + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = "UPDATE TASKMASTER SET DUEDATE =  Convert(Datetime,'" + String.Format("{0:MM/dd/yyyy}", ldteDueDate) + "',110)  WHERE TASKID='" + intTaskId.ToString() + "'";

                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString());
                }
                if (rdlRepeat.Items[1].Selected == true)
                {
                    lstrQuery = "UPDATE TASKMASTER SET REPEATFREQUENCY='" + cboEvery.SelectedValue + "',REPEATFREQUENCYTIMEUNITS='" + cboDuration.SelectedValue + "' WHERE TASKID='" + intTaskId.ToString() + "'";
                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString());
                }
                if (rdlDuration.Items[1].Selected == true)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = "UPDATE TASKMASTER SET REPEATUNTILDATE = TO_DATE('" + String.Format("{0:MM/dd/yyyy}", ldteUntilDate) + "','mm/dd/yyyy') WHERE TASKID='" + intTaskId.ToString() + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = "UPDATE TASKMASTER SET REPEATUNTILDATE = Convert(Datetime,'" + String.Format("{0:MM/dd/yyyy}", ldteUntilDate) + "',110) WHERE TASKID='" + intTaskId.ToString() + "'";

                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString());
                }
                for (int i = 0; i < lstrSendTo.Length; i++)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = "INSERT INTO CHECKLISTDETAILS (loginid, checklistid, originalchecklistid, taskid, assigneeloginid, assignerloginid, taskname,  status, datecreated, priority,datesent,IsDeleted) values('" + lstrSendTo[i] + "','1','1','" + intTaskId.ToString() + "','" + lstrSendTo[i] + "','" + strLoginID + "','" + lstrTaskTitle + "','n',TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),'" + rdlPriority.SelectedValue + "',TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),'0')";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = "INSERT INTO CHECKLISTDETAILS (loginid, checklistid, originalchecklistid, taskid, assigneeloginid, assignerloginid, taskname,  status, datecreated, priority,datesent,IsDeleted) values('" + lstrSendTo[i] + "','1','1','" + intTaskId.ToString() + "','" + lstrSendTo[i] + "','" + strLoginID + "','" + lstrTaskTitle + "','n',Convert(Datetime,'" + lstrUTCDateTime + "',110),'" + rdlPriority.SelectedValue + "',Convert(Datetime,'" + lstrUTCDateTime + "',110),'0')";

                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString());
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = "INSERT INTO CHECKLISTDETAILS (loginid, checklistid, originalchecklistid, taskid, assigneeloginid, assignerloginid, taskname, status, datecreated, priority,datesent,IsDeleted) values('" + strLoginID + "','2','2','" + intTaskId.ToString() + "','" + lstrSendTo[i] + "','" + strLoginID + "','" + lstrTaskTitle + "','n',TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),'" + rdlPriority.SelectedValue + "',TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),'0')";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = "INSERT INTO CHECKLISTDETAILS (loginid, checklistid, originalchecklistid, taskid, assigneeloginid, assignerloginid, taskname, status, datecreated, priority,datesent,IsDeleted) values('" + strLoginID + "','2','2','" + intTaskId.ToString() + "','" + lstrSendTo[i] + "','" + strLoginID + "','" + lstrTaskTitle + "','n',Convert(Datetime,'" + lstrUTCDateTime + "',110),'" + rdlPriority.SelectedValue + "',Convert(Datetime,'" + lstrUTCDateTime + "',110),'0')";

                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString());

                    if (rdlDueDate.Items[1].Selected == true)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = "UPDATE CHECKLISTDETAILS SET duedate= TO_DATE('" + String.Format("{0:MM/dd/yyyy}", ldteDueDate) + "','mm/dd/yyyy') where taskid='" + intTaskId.ToString() + "' and checklistid = '1'";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = "UPDATE CHECKLISTDETAILS SET duedate= Convert(Datetime,'" + String.Format("{0:MM/dd/yyyy}", ldteDueDate) + "',110) where taskid='" + intTaskId.ToString() + "' and checklistid = '1'";

                        intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString());

                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = "UPDATE CHECKLISTDETAILS SET duedate= TO_DATE('" + String.Format("{0:MM/dd/yyyy}", ldteDueDate) + "','mm/dd/yyyy') where taskid='" + intTaskId.ToString() + "' and checklistid = '2'";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = "UPDATE CHECKLISTDETAILS SET duedate= Convert(Datetime,'" + String.Format("{0:MM/dd/yyyy}", ldteDueDate) + "',110) where taskid='" + intTaskId.ToString() + "' and checklistid = '2'";

                        intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString());
                    }
                    lstrQuery = "INSERT INTO TASKDETAILS (TASKID,ASSIGNEELOGINID,ISDELETED) VALUES ('" + intTaskId.ToString() + "','" + lstrSendTo[i] + "','0')";
                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString());
                    if (strFromPage.ToUpper() != "SITES")
                    {
                        #region "Clear Controls"
                        txtTaskTo.Text = string.Empty;
                        txtTaskTitle.Text = string.Empty;
                        rdlPriority.SelectedIndex = 0;
                        rdlDueDate.SelectedIndex = 0;
                        txtDueDate.Text = string.Empty;
                        rdlRepeat.SelectedIndex = 0;
                        rdlDuration.SelectedIndex = 0;
                        cboDuration.SelectedIndex = 0;
                        cboEvery.SelectedIndex = 0;
                        cboEvery.Enabled = false;
                        cboDuration.Enabled = false;
                        rdlDuration.Enabled = false;
                        txtUntilDate.Text = string.Empty;
                        txtMsgBody.Text = string.Empty;
                        #endregion "Clear Controls"           
                        lblMessage.Visible = true;
                        lblMessage.Text = Convert.ToString(ViewState["RES_MSG_TASKSENDSUCCESSFULLY"]);
                    }
                }
            }
            catch (Exception ExSendTask)
            {
                AccLogHandler.LogException(strTrialName, ExSendTask);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion "User Defined Functions"

        protected void cmdSave_Click(object sender, EventArgs e)
        {
            SendTask();
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("CheckListContent.aspx?CheckListId="+Convert.ToString(ViewState["CHECKLISTID"] )+"&FromFolder=GlobalCheckList&FolderName=&CheckListName="+Convert.ToString(ViewState["ChklisName"])+"&SiteID=");
        }

        protected void rdlDueDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdlDueDate.SelectedValue == "0")
                txtDueDate.Text = string.Empty;
        }

        protected void rdlRepeat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdlRepeat.Items[1].Selected == true)
            {
                cboEvery.Enabled = true;
                cboDuration.Enabled = true;
                rdlDuration.Enabled = true;
            }
            if (rdlRepeat.Items[0].Selected == true)
            {
                cboEvery.Enabled = false;
                cboDuration.Enabled = false;
                rdlDuration.Enabled = false;
                txtUntilDate.Text = "";
            }

        }

        protected void rdlDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdlDuration.SelectedValue == "0")
                txtUntilDate.Text = string.Empty;
        }
    }
}
