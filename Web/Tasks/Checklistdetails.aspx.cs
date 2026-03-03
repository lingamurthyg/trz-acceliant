/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Mail
File Name : Checklistdetails.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the Checklistdetails
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 21-Dec-2012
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
namespace Acceliant.Tasks
{
    public partial class Checklistdetails : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strTimeZone = string.Empty;
        double dblTimeDiff = 0;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strSearchDisp = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        string strAllLocalized = string.Empty;
        private int intTotalRecords = 0;
        delegate void DelMethodWithParam(int strParam);
        string strCreatePermission = string.Empty;
        int intExeucteResult = 0;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strTimeZone = Convert.ToString(Session["USERTIMEZONE"]);
                dblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT "]);
                Initialize();
                ViewState["ASSIGNEELOGINID"] = Convert.ToString(Request.QueryString["ASSIGNEELOGINID"]);
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = "1";
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();                 
                    ViewState["SortExpression"] = "DUEDATE ASC";
                    ShowFolders();
                    GetTaskList(1);
                    if (Convert.ToString(ViewState["FOLDERTYPE"]) == "0")//CHECKLISTID
                        dbgTaskList.Attributes["SortExpression"] = "DUEDATE ASC,";
                    else
                        dbgTaskList.Attributes["SortExpression"] = "datecreated ASC,";

                    #region "Folder Info"
                    cboFolders.Items.Clear();
                    ListItem liInbox = new ListItem(Convert.ToString(ViewState["RES_LBL_TASKINBOX"]), "1");
                    ListItem liSentItems = new ListItem(Convert.ToString(ViewState["RES_LBL_SENTTASKS"]), "2");
                    ListItem liDueToday = new ListItem(Convert.ToString(ViewState["RES_LNK_TAKSDUETODAY"]), "0");
                    ListItem liOverDue = new ListItem(Convert.ToString(ViewState["RES_LBL_TASKSOVERDUE"]), "-1");
                    cboFolders.Items.Add(liInbox);
                    cboFolders.Items.Add(liSentItems);
                    cboFolders.Items.Add(liDueToday);
                    cboFolders.Items.Add(liOverDue);
                    CoreLibrary.Tasks objTask = new CoreLibrary.Tasks();
                    DataTable dtblMailFolders = objTask.ShowFolders(strTrialName, strLoginID);
                    if (dtblMailFolders.Rows.Count > 0)
                    {
                        for (int intFolderLoop = 0; intFolderLoop < dtblMailFolders.Rows.Count; intFolderLoop++)
                        {
                            ListItem liFolder = new ListItem(Convert.ToString(dtblMailFolders.Rows[intFolderLoop]["CHECKLISTNAME"]), Convert.ToString(dtblMailFolders.Rows[intFolderLoop]["ChecklistID"]));
                            cboFolders.Items.Add(liFolder);
                        }
                    }
                    if (Convert.ToInt32(ViewState["CHECKLISTID"]) > 2)
                        cboFolders.SelectedValue = Convert.ToString(ViewState["CHECKLISTID"]);
                    else if (Convert.ToString(ViewState["FOLDERTYPE"]) == "1" || Convert.ToString(ViewState["CHECKLISTID"]) == String.Empty)
                        cboFolders.SelectedValue = "1";
                    else if (Convert.ToString(ViewState["FOLDERTYPE"]) == "2")
                        cboFolders.SelectedValue = "2";
                    else if (Convert.ToString(ViewState["FOLDERTYPE"]) == "0")
                        cboFolders.SelectedValue = "0";
                    else if (Convert.ToString(ViewState["FOLDERTYPE"]) == "-1")
                        cboFolders.SelectedValue = "-1";
                    #endregion "Folder Info"
                }
                cmdMoveTo.Attributes.Add("onclick", "javascript:return ValidateFolderMove('" + cboTaskFolder.ClientID + "','" + Convert.ToString(ViewState["RES_MSG_SELECTAFOLDERTOMOVETASK"]) + "', '" + Convert.ToString(ViewState["RES_MSG_PLZSELECTATLEASTONETASK"]) + "')");
                cmdDeleteList.Attributes.Add("onclick", "javascript:return ValidateDelete('" + Convert.ToString(ViewState["RES_MSG_PLZSELECTATLEASTONETASK"]) + "','" + Convert.ToString(ViewState["RES_MSG_DELETETASKPERMANENTLY"]) + "')");
                cmdDelete.Attributes.Add("onclick", "return confirm('" + Convert.ToString(ViewState["RES_MSG_DELETETASKPERMANENTLY"]) + "')");
                cmdStopRecurring.Attributes.Add("onclick", "return confirm('" + Convert.ToString(ViewState["RES_MSG_ACTIONPREVENTSOCCURENCEOFTASK"]) + "')");
                cmdForwardList.Attributes.Add("onclick", "javascript:return checkEditBoxStatus('" + lblErrorMessage.ClientID + "','" + Convert.ToString(ViewState["RES_MSG_PLZSELECTATLEASTONETASK"]) + "','" + Convert.ToString(ViewState["RES_MSG_SELECTONETASKTOBEFORWARDED"]) + "');");
                if (Convert.ToString(ViewState["CreatePermission"]) == "1")
                {
                    cmdAssignTask.Visible = true;
                }
                else
                {
                    cmdAssignTask.Visible = false;
                }

                GridViewRow gvRow = dbgTaskList.HeaderRow;
                TextBox txtAssignerLoginId = null;
                TextBox txtTaskName = null;
                if (gvRow != null)
                {
                    txtAssignerLoginId = (TextBox)gvRow.Cells[0].FindControl("txtAssignerLoginId");
                    txtTaskName = (TextBox)gvRow.Cells[0].FindControl("txtTaskName");
                }
            }
            catch (Exception ExPageLoadTaskList)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoadTaskList);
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
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "1500");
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
                if (Request.QueryString["FROMPAGE"] != null)
                    ViewState["FROMPAGE"] = Request.QueryString["FROMPAGE"].ToString();
                if (Request.QueryString["CHECKLISTID"] != null)
                    ViewState["CHECKLISTID"] = Request.QueryString["CHECKLISTID"].ToString();
                else
                    ViewState["CHECKLISTID"] = "1";
                
                if (Request.QueryString["Type"] != null)
                    ViewState["Type"] = Request.QueryString["Type"].ToString();
                if (Request.QueryString["ORIGINALCHKID"] != null)
                    ViewState["ORIGINALCHKID"] = Request.QueryString["ORIGINALCHKID"].ToString();
                if (Request.QueryString["SelectedTaskId"] != null)
                    hinhSelectedTaskId.Value = Request.QueryString["SelectedTaskId"].ToString();

                if (Request.QueryString["ASSIGNEELOGINID"] != null)
                    ViewState["ASSIGNEELOGINID"] = Request.QueryString["ASSIGNEELOGINID"].ToString();
                if (Request.QueryString["STATUS"] != null)
                    ViewState["STATUS"] = Request.QueryString["STATUS"].ToString();
                if (Request.QueryString["FOLDERTYPE"] != null)
                    ViewState["FOLDERTYPE"] = Request.QueryString["FOLDERTYPE"].ToString();
                else
                    ViewState["FOLDERTYPE"] = "0";
                DelMethodWithParam delParam = new DelMethodWithParam(GetTaskList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                if (Convert.ToString(ViewState["CreatePermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    
                    strCreatePermission = ViewState["CreatePermission"].ToString();
                }
                cmdCheckNewTask.Visible = true;
                cboTaskFolder.Visible = true;
                cboTaskDetailFolder.Visible = true;
                cmdMoveTo.Visible = true;
                cmdTaskMoveTo.Visible = true;
                if (Convert.ToString(ViewState["FOLDERTYPE"]) == "-1")
                {
                    cmdCheckNewTask.Visible = false;
                    cboTaskFolder.Visible = false;
                    cboTaskDetailFolder.Visible = false;
                    cmdMoveTo.Visible = false;
                    cmdTaskMoveTo.Visible = false;
                }
                if (Convert.ToString(ViewState["FOLDERTYPE"]) == "2")
                {
                    cmdCheckNewTask.Visible = false;
                }
                if (Convert.ToString(ViewState["FOLDERTYPE"]) == "0")
                {
                    cboTaskFolder.Visible = false;
                    cboTaskDetailFolder.Visible = false;
                    cmdMoveTo.Visible = false;
                    cmdTaskMoveTo.Visible = false;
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
                string[] strarrResourceId = new string[65];
                strarrResourceId[0] = "RES_LBL_CHECKLISTDETAILS";
                strarrResourceId[1] = "RES_MSG_NOTASKTODELETE";
                strarrResourceId[2] = "RES_MSG_PLZSELECTATLEASTONETASK";
                strarrResourceId[3] = "RES_MSG_SELECTAFOLDERTOMOVETASK";
                strarrResourceId[4] = "RES_MSG_SELECTONETASKTOBEFORWARDED";
                strarrResourceId[5] = "RES_MSG_DELETETASKPERMANENTLY";
                strarrResourceId[6] = "RES_LBL_TASKINBOX";
                strarrResourceId[7] = "RES_LBL_SENTTASKS";
                strarrResourceId[8] = "RES_BTN_CHECKFORNEWTASKS";
                strarrResourceId[9] = "RES_BTN_FORWARD";
                strarrResourceId[10] = "RES_LNK_DELETE";
                strarrResourceId[11] = "RES_LNK_MOVETO";
                strarrResourceId[12] = "RES_LBL_SELECTFOLDER";
                strarrResourceId[13] = "RES_LBL_NEW";
                strarrResourceId[14] = "RES_LBL_COMPLETED";
                strarrResourceId[15] = "RES_LBL_ACCEPTED";
                strarrResourceId[16] = "RES_LBL_REJECTED";
                strarrResourceId[17] = "RES_LBL_OVERDUE";
                strarrResourceId[18] = "RES_MSG_CANNOTDELETEOUTSTANDINGTASKS";
                strarrResourceId[19] = "RES_MSG_NOTASKTOMOVE";
                strarrResourceId[20] = "RES_MSG_NOFOLDERSEXIST";
                strarrResourceId[21] = "RES_LBL_FILTER";
                strarrResourceId[22] = "RES_LBL_RESET";
                strarrResourceId[23] = "RES_LBL_ACCEPTED";
                strarrResourceId[24] = "RES_LBL_REJECTED";
                strarrResourceId[25] = "RES_LBL_NEW";
                strarrResourceId[26] = "RES_LBL_COMPLETED";
                strarrResourceId[27] = "RES_LBL_OVERDUE";
                strarrResourceId[28] = "RES_LBL_TASKDETAILSPAGETITLE";
                strarrResourceId[29] = "RES_MSG_TASKUPDATED";
                strarrResourceId[30] = "RES_LBL_TASK";
                strarrResourceId[31] = "RES_LBL_ACCEPT";
                strarrResourceId[32] = "RES_LBL_DECLINE";
                strarrResourceId[33] = "RES_BTN_FORWARD";
                strarrResourceId[34] = "RES_BTN_DELETE";
                strarrResourceId[35] = "RES_LBL_MOVETO";
                strarrResourceId[36] = "RES_BTN_STOPRECURRING";
                strarrResourceId[37] = "RES_LBL_STATUS";
                strarrResourceId[38] = "RES_LBL_DATESENT";
                strarrResourceId[39] = "RES_LBL_PRIORITY";
                strarrResourceId[40] = "RES_LBL_DATEDUE";
                strarrResourceId[41] = "RES_LBL_REPEAT";
                strarrResourceId[42] = "RES_LBL_TITLE";
                strarrResourceId[43] = "RES_MSG_ACTIONPREVENTSOCCURENCEOFTASK";
                strarrResourceId[44] = "RES_MSG_DELETETHESELECTEDTASKPERMANENTLY";
                strarrResourceId[45] = "RES_MSG_MARKTASKASCOMPLETED";
                strarrResourceId[46] = "RES_LBL_FROM";
                strarrResourceId[47] = "RES_LBL_NONE";
                strarrResourceId[48] = "RES_LBL_HIGH";
                strarrResourceId[49] = "RES_LBL_MEDIUM";
                strarrResourceId[50] = "RES_LBL_LOW";
                strarrResourceId[51] = "RES_LBL_UNTIL";
                strarrResourceId[52] = "RES_MSG_CANNOTDELETEOUTSTANDINGTASKS";
                strarrResourceId[53] = "RES_LBL_EVERY";
                strarrResourceId[54] = "RES_LBL_DAY";
                strarrResourceId[55] = "RES_LBL_WEEK";
                strarrResourceId[56] = "RES_LBL_MONTH";
                strarrResourceId[57] = "RES_LBL_DUETODAYPAGETITLE";
                strarrResourceId[58] = "RES_LNK_TAKSDUETODAY";
                strarrResourceId[59] = "RES_LBL_TASKSOVERDUE";
                strarrResourceId[60] = "RES_LBL_TASKS";
                strarrResourceId[61] = "RES_LBL_TO";
                strarrResourceId[62] = "RES_LNK_ASSIGNTASK";
                strarrResourceId[63] = "RES_LNK_MANAGEFOLDER";
                strarrResourceId[64] = "RES_MSG_FILTERNOSPECIALCHARS";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                cmdFilter.Text = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_TASKINBOX"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SENTTASKS"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_TAKSDUETODAY"] = dtblResources.Rows[58]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_TASKSOVERDUE"] = dtblResources.Rows[59]["RESOURCEVALUE"].ToString();

                if (Convert.ToInt32(ViewState["CHECKLISTID"]) > 2)
                    lblTaskListHeading.Text = GetFolderName(Convert.ToInt32(ViewState["CHECKLISTID"]));
                else if (Convert.ToString(ViewState["FOLDERTYPE"]) == "1" || Convert.ToString(ViewState["CHECKLISTID"]) == String.Empty)
                {
                    lblTaskListHeading.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();//"Inbox";
                }
                else if (Convert.ToString(ViewState["FOLDERTYPE"]) == "2")
                {
                    lblTaskListHeading.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString(); //"Sent Items";
                }
                else if (Convert.ToString(ViewState["FOLDERTYPE"]) == "0")
                {
                    lblTaskListHeading.Text = dtblResources.Rows[58]["RESOURCEVALUE"].ToString(); //"Sent Items";
                }
                else if (Convert.ToString(ViewState["FOLDERTYPE"]) == "-1")
                {
                    lblTaskListHeading.Text = dtblResources.Rows[59]["RESOURCEVALUE"].ToString(); //"Sent Items";
                }
                ViewState["lblTaskListHeading"] = lblTaskListHeading.Text.Trim();
                this.Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();

                ViewState["SelectFolder"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_TASKS"] = dtblResources.Rows[60]["RESOURCEVALUE"].ToString();

                lblTaskDetailsTitle.Text = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                
                cmdDeleteList.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                cmdDelete.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                cmdMoveTo.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                cmdTaskMoveTo.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();

                cmdCheckNewTask.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdForwardList.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                cmdAssignTask.Text = dtblResources.Rows[62]["RESOURCEVALUE"].ToString();
                cmdManageFolder.Text = dtblResources.Rows[63]["RESOURCEVALUE"].ToString();

                cmdAccept.Text = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                cmdDecline.Text = dtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                cmdComplete.Text = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                cmdForward.Text = dtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                cmdStopRecurring.Text = dtblResources.Rows[36]["RESOURCEVALUE"].ToString();

                lblFromLabel.Text = dtblResources.Rows[46]["RESOURCEVALUE"].ToString();
                lblStatusLabel.Text = dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                lblDateSentLabel.Text = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                lblPriorityLabel.Text = dtblResources.Rows[39]["RESOURCEVALUE"].ToString();
                lblDueDateLabel.Text = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                lblRepeatLabel.Text = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                lblTaskTileLabel.Text = dtblResources.Rows[42]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_TITLE"] = dtblResources.Rows[42]["RESOURCEVALUE"].ToString();
                ViewState["MsgSelectFolder"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["MsgSelectAtleastOne"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_DELETETHESELECTEDTASKPERMANENTLY"] = dtblResources.Rows[44]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_PLZSELECTATLEASTONETASK"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_SELECTAFOLDERTOMOVETASK"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_SELECTONETASKTOBEFORWARDED"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_DELETETASKPERMANENTLY"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_ACTIONPREVENTSOCCURENCEOFTASK"] = dtblResources.Rows[43]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_TO"]= dtblResources.Rows[61]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_FROM"] = dtblResources.Rows[46]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_NONE"] = dtblResources.Rows[47]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_HIGH"] = dtblResources.Rows[48]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_MEDIUM"] = dtblResources.Rows[49]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_LOW"] = dtblResources.Rows[50]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_UNTIL"] = dtblResources.Rows[51]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_CANNOTDELETEOUTSTANDINGTASKS"] = dtblResources.Rows[52]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_EVERY"] = dtblResources.Rows[53]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DAY"] = dtblResources.Rows[54]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_WEEK"] = dtblResources.Rows[55]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_MONTH"] = dtblResources.Rows[56]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_NEW"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_COMPLETED"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ACCEPTED"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_REJECTED"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_OVERDUE"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[64]["RESOURCEVALUE"].ToString();
                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_PRIORITY", "RES_LNK_FROM", "RES_LNK_TO", "RES_LBL_TASKTITLE", "RES_LBL_ISSUEDATESMALL", "RES_LBL_DUEDATE", "RES_LBL_STATUS", "RES_LBL_COMPLETEDDATE", "RES_LBL_SEARCHCRITERIANOTFOUND" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["RES_LBL_PRIORITY"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_FROM"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_TO"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_TASKTITLE"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ISSUEDATESMALL"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + "(" + Session["USERTIMEZONE"].ToString() + ")";
                ViewState["RES_LBL_DUEDATE"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString() + "(" + Session["USERTIMEZONE"].ToString() + ")";
                ViewState["RES_LBL_STATUS"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_COMPLETEDDATE"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + "(" + Session["USERTIMEZONE"].ToString() + ")";
                dbgTaskList.EmptyDataText = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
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
            ViewState["txtAssigneeLoginId"] = string.Empty;
            ViewState["txtAssignerLoginId"] = string.Empty;
            ViewState["txtTaskName"] = string.Empty;
            GetTaskList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterUsers
        Description : This Method is used to filter the user list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterTasks()
        {
            strAdditionalWhereCondition = string.Empty;
            string strSearchText = string.Empty;
            string strStatus = string.Empty;
            int pintFolderType = Convert.ToInt32(ViewState["FOLDERTYPE"]);
            try
            {
                GridViewRow gvRow = dbgTaskList.HeaderRow;
                if (gvRow != null)
                {
                    TextBox txtAssigneeLoginId = (TextBox)gvRow.Cells[3].FindControl("txtAssigneeLoginId");
                    TextBox txtAssignerLoginId = (TextBox)gvRow.Cells[4].FindControl("txtAssignerLoginId");
                    TextBox txtTaskName = (TextBox)gvRow.Cells[5].FindControl("txtTaskName");
                    if (txtAssigneeLoginId.Text.Trim() != string.Empty || txtAssignerLoginId.Text.Trim() != string.Empty)
                    {
                        if (pintFolderType == 0 || pintFolderType == -1)
                        {
                            strSearchText = txtAssigneeLoginId.Text.Replace('*', '%');
                            strAdditionalWhereCondition = " and upper(ASSIGNERLOGINID) like upper('" + strSearchText + "') ";
                        }
                        else if (Convert.ToInt32(ViewState["CHECKLISTID"]) > 2)
                        {
                            strSearchText = txtAssignerLoginId.Text.Replace('*', '%');
                            strAdditionalWhereCondition = " AND  (ASSIGNEELOGINID  like '" + strSearchText + "' OR (ASSIGNERLOGINID like '" + strSearchText + "' AND ORIGINALCHECKLISTID = 2))";
                        }
                        else
                        {
                            if (Convert.ToInt32(ViewState["CHECKLISTID"]) == 2)
                            {
                                strSearchText = txtAssigneeLoginId.Text.Replace('*', '%');
                                strAdditionalWhereCondition = " and ASSIGNEELOGINID like '" + strSearchText + "' ";
                            }
                            else
                            {
                                strSearchText = txtAssignerLoginId.Text.Replace('*', '%');
                                strAdditionalWhereCondition = " and ASSIGNERLOGINID like '" + strSearchText + "' ";
                            }
                        }
                    }
                    if (txtTaskName.Text.Trim() != string.Empty)
                    {
                        strSearchText = txtTaskName.Text.Replace('*', '%');
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " and upper(TASKNAME) like upper('" + strSearchText + "') ";
                    }
                    ViewState["txtAssigneeLoginId"] = txtAssigneeLoginId.Text.Trim();
                    ViewState["txtAssignerLoginId"] = txtAssignerLoginId.Text.Trim();
                    ViewState["txtTaskName"] = txtTaskName.Text.Trim();
                }
                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                GetTaskList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ExFilterTasks)
            {
                AccLogHandler.LogException(strTrialName, ExFilterTasks);
            }
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFolderName
        Description : This Method is used to get folder name
        Author : GOWRISHANKAR S
        Arguments : pintFolderId
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetFolderName(int pintFolderId)
        {
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            string lstrFolderName = string.Empty;
            try
            {
                strSelectQuery = "SELECT CHECKLISTNAME FROM CHECKLISTMASTER WHERE LOGINID = '" + strLoginID + "' AND ISDELETED = '0' AND CHECKLISTID > '2' AND CHECKLISTID = '" + Convert.ToString(ViewState["CHECKLISTID"]) + "'";
                    lstrFolderName = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
            }
            catch (Exception ExGetFolderName)
            {
                AccLogHandler.LogException(strTrialName, ExGetFolderName);
            }
            finally
            {
                objDBHelper = null;
            }
            return lstrFolderName;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteMessages
        Description : This Method is used to delete messages from one folder
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DeleteTasks(bool pblnList, string pstrTaskIds)
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            string lstrOriginalCheckListIds = string.Empty;
            bool lblnSend = false;
            int lintTaskCount = 0;
            try
            {
                if (pblnList)
                {
                    foreach (GridViewRow dbgRow in dbgTaskList.Rows)
                    {
                        lblnSend = ((CheckBox)dbgRow.FindControl("chkSelect")).Checked;

                        if (lblnSend)
                        {
                            pstrTaskIds += ((HiddenField)dbgRow.FindControl("hinhTaskId")).Value + ",";
                            lstrOriginalCheckListIds += ((HiddenField)dbgRow.FindControl("hinhOriginalCheckListId")).Value + ",";
                        }
                    }
                }
                else
                {
                    lstrOriginalCheckListIds = Convert.ToString(ViewState["CHECKLISTID"]);
                }
                if (pstrTaskIds.Length > 0)
                {

                    pstrTaskIds = pstrTaskIds.TrimEnd(',');
                    lstrOriginalCheckListIds = lstrOriginalCheckListIds.TrimEnd(',');
                    if (pblnList)
                    {
                        //lstrQuery = "SELECT Count(TASKID) CHECKLISTDETAILS  WHERE loginid='" + strLoginID + "' AND assigneeloginid='" + strLoginID + "' AND CHECKLISTID='" + Convert.ToString(ViewState["CHECKLISTID"]) + "' AND ORIGINALCHECKLISTID in (" + lstrOriginalCheckListIds + ") AND TASKID IN ( " + pstrTaskIds + ") AND status in ('n', 'd', '0')";
                        lstrQuery = "SELECT Count(TASKID) FROM CHECKLISTDETAILS  WHERE loginid='" + strLoginID + "' AND ";
                        if(Convert.ToString(ViewState["CHECKLISTID"])=="2")
                            lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNERLOGINID ";
                        else
                            lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNEELOGINID ";
                        if (Convert.ToInt32(ViewState["FOLDERTYPE"]) <= 0)
                            lstrQuery = lstrQuery + " = '" + strLoginID + "' AND ORIGINALCHECKLISTID= 1 AND TASKID IN ( " + pstrTaskIds + ") AND status in ('n', 'd', '0')";
                        else
                            lstrQuery = lstrQuery + " = '" + strLoginID + "' AND CHECKLISTID='" + Convert.ToString(ViewState["CHECKLISTID"]) + "' AND TASKID IN ( " + pstrTaskIds + ") AND status in ('n', 'd', '0')";
                        lintTaskCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                        if (lintTaskCount > 0)
                        {
                            lblErrorMessage.Visible = true;
                            lblErrorMessage.Text = Convert.ToString(ViewState["RES_MSG_CANNOTDELETEOUTSTANDINGTASKS"]);
                        }
                        else
                        {
                            //lstrQuery = "UPDATE CHECKLISTDETAILS SET ISDELETED = 1 WHERE loginid='" + strLoginID + "' AND assigneeloginid='" + strLoginID + "' AND CHECKLISTID='" + Convert.ToString(ViewState["CHECKLISTID"]) + "' AND ORIGINALCHECKLISTID in (" + lstrOriginalCheckListIds + ") AND TASKID IN ( " + pstrTaskIds + ") AND status not in ('n', 'd', '0')";
                            lstrQuery = "UPDATE CHECKLISTDETAILS SET ISDELETED = 1 WHERE loginid='" + strLoginID + "' AND ";
                            if (Convert.ToString(ViewState["CHECKLISTID"]) == "2")
                                lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNERLOGINID ";
                            else
                                lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNEELOGINID ";
                            if (Convert.ToInt32(ViewState["FOLDERTYPE"]) <= 0)
                                lstrQuery = lstrQuery + " = '" + strLoginID + "' AND ORIGINALCHECKLISTID= 1 AND TASKID IN ( " + pstrTaskIds + ") AND status in ('n', 'd', '0')";
                            else
                                lstrQuery = lstrQuery + " = '" + strLoginID + "' AND CHECKLISTID='" + Convert.ToString(ViewState["CHECKLISTID"]) + "' AND TASKID IN ( " + pstrTaskIds + ") "; // AND status in ('n', 'd', '0')";
                            intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                        }
                    }
                    else
                    {
                        //lstrQuery = "UPDATE CHECKLISTDETAILS SET ISDELETED = '1' WHERE CHECKLISTID='" + Convert.ToString(ViewState["CHECKLISTID"]) + "' AND ORIGINALCHECKLISTID='" + Convert.ToString(ViewState["ORIGINALCHKID"]) + "' AND TASKID = '" + hinhSelectedTaskId.Value + "' AND LOGINID = '" + strLoginID + "'";
                        lstrQuery = "UPDATE CHECKLISTDETAILS SET ISDELETED = 1 WHERE CHECKLISTID='" + Convert.ToString(ViewState["CHECKLISTID"]) + "' AND TASKID = '" + hinhSelectedTaskId.Value + "' AND ";
                        if(Convert.ToString(ViewState["CHECKLISTID"])=="2")
                            lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNERLOGINID ";
                        else
                            lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNEELOGINID ";
                        lstrQuery = lstrQuery + " = '" + strLoginID + "'";
                        intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                    }
                    
                }
            }
            catch (Exception ExDeleteTasks)
            {
                AccLogHandler.LogException(strTrialName, ExDeleteTasks);
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : StopRecurring
        Description : This Method is used to stop recurring
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void StopRecurring()
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            IDbConnection dconMeeting = objDBHelper.GetConnObject();
            IDbTransaction dtrMeeting = dconMeeting.BeginTransaction();
            string lstrOriginalCheckListIds = string.Empty;
            try
            {
                lstrQuery = "UPDATE CHECKLISTDETAILS SET ISDELETED= 1 WHERE TASKID = '" + hinhSelectedTaskId.Value + "'";
                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery, dtrMeeting);
                lstrQuery = "UPDATE TASKDETAILS SET ISDELETED= 1 WHERE TASKID = '" + hinhSelectedTaskId.Value + "'";
                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery, dtrMeeting);
                dtrMeeting.Commit();
            }
            catch (Exception ExAcceptTasks)
            {
                dtrMeeting.Rollback();
                dtrMeeting.Dispose();
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
                AccLogHandler.LogException(strTrialName, ExAcceptTasks);
            }
            finally
            {
                dtrMeeting.Dispose();
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : AcceptTasks
        Description : This Method is used to accept a task
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void AcceptTasks()
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            string lstrOriginalCheckListIds = string.Empty;
            try
            {
                lstrQuery = "UPDATE CHECKLISTDETAILS SET STATUS = '0' WHERE TASKID = '" + hinhSelectedTaskId.Value + "' AND ";
                if (Convert.ToString(ViewState["CHECKLISTID"]) == "2")
                    lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNERLOGINID ";
                else
                    lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNEELOGINID ";
                lstrQuery = lstrQuery + " = '" + strLoginID + "'";
                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
            }
            catch (Exception ExAcceptTasks)
            {
                AccLogHandler.LogException(strTrialName, ExAcceptTasks);
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeclineTasks
        Description : This Method is used to decline a task
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DeclineTasks()
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            string lstrOriginalCheckListIds = string.Empty;
            try
            {
                lstrQuery = "UPDATE CHECKLISTDETAILS SET STATUS = 'r' WHERE TASKID = '" + hinhSelectedTaskId.Value + "' AND ";
                if (Convert.ToString(ViewState["CHECKLISTID"]) == "2")
                    lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNERLOGINID ";
                else
                    lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNEELOGINID ";
                lstrQuery = lstrQuery + " = '" + strLoginID + "'"; intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
            }
            catch (Exception ExAcceptTasks)
            {
                AccLogHandler.LogException(strTrialName, ExAcceptTasks);
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CompleteTasks
        Description : This Method is used to complete a task
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void CompleteTasks()
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            string lstrOriginalCheckListIds = string.Empty;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            try
            {
                lstrQuery = "UPDATE CHECKLISTDETAILS SET STATUS = '1', ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = lstrQuery + " COMPLETEDDATE=TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS') ";
                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = lstrQuery + " COMPLETEDDATE=CONVERT(DATETIME,'" + lstrUTCDateTime + "',110) ";
                lstrQuery = lstrQuery + " WHERE TASKID = '" + hinhSelectedTaskId.Value + "' AND ";
                if(Convert.ToString(ViewState["CHECKLISTID"])=="2")
                    lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNERLOGINID ";
                else
                    lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNEELOGINID ";
                lstrQuery = lstrQuery + " = '" + strLoginID + "'";
                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
            }
            catch (Exception ExAcceptTasks)
            {
                AccLogHandler.LogException(strTrialName, ExAcceptTasks);
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : MoveToFolder
        Description : This Method is used to move messages from one folder to another folder
        Author : GOWRISHANKAR S
        Arguments : pstrType
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void MoveToFolder(string pstrType)
        {
            string strSelectQuery = string.Empty;
            DataTable dtblFolder = new DataTable();
            DBHelper objDBHelper = new DBHelper(strTrialName);
            string lstrTaskIds = string.Empty;
            string lstrOriginalCheckListIds = string.Empty;
            bool lblnSend = false;
            try
            {
                if (pstrType == "M")
                {
                    foreach (GridViewRow dbgRow in dbgTaskList.Rows)
                    {
                        lblnSend = ((CheckBox)dbgRow.FindControl("chkSelect")).Checked;

                        if (lblnSend)
                        {
                            lstrTaskIds += ((HiddenField)dbgRow.FindControl("hinhTaskId")).Value + ",";
                            lstrOriginalCheckListIds += ((HiddenField)dbgRow.FindControl("hinhOriginalCheckListId")).Value + ",";
                        }
                    }
                    if (lstrTaskIds.Length > 0)
                    {

                        lstrTaskIds = lstrTaskIds.TrimEnd(',');
                        lstrOriginalCheckListIds = lstrOriginalCheckListIds.TrimEnd(',');
                        //strSelectQuery = "UPDATE CHECKLISTDETAILS SET CHECKLISTID= '" + cboTaskFolder.SelectedValue.ToString() + "' WHERE LOGINID= '" + strLoginID + "' AND ORIGINALCHECKLISTID in (" + lstrOriginalCheckListIds + ") AND CHECKLISTID= '" + Convert.ToString(ViewState["CHECKLISTID"]) + "' AND TASKID in (" + lstrTaskIds + ") ";
                        strSelectQuery = "UPDATE CHECKLISTDETAILS SET CHECKLISTID= '" + cboTaskFolder.SelectedValue.ToString() + "' WHERE LOGINID= '" + strLoginID + "' AND CHECKLISTID= '" + Convert.ToString(ViewState["CHECKLISTID"]) + "' AND TASKID in (" + lstrTaskIds + ") ";
                        intExeucteResult = objDBHelper.ExecuteNonQuery(strSelectQuery);
                    }
                }
                else if (pstrType=="S")
                {
                    //strSelectQuery = "UPDATE CHECKLISTDETAILS SET CHECKLISTID= '" + cboTaskDetailFolder.SelectedValue.ToString() + "' WHERE LOGINID= '" + strLoginID + "' AND ORIGINALCHECKLISTID in (" + Convert.ToString(ViewState["ORIGINALCHKID"]) + ") AND CHECKLISTID= '" + Convert.ToString(ViewState["CHECKLISTID"]) + "' AND TASKID in (" + hinhSelectedTaskId.Value + ") ";
                    strSelectQuery = "UPDATE CHECKLISTDETAILS SET CHECKLISTID= '" + cboTaskDetailFolder.SelectedValue.ToString() + "' WHERE LOGINID= '" + strLoginID + "' AND CHECKLISTID= '" + Convert.ToString(ViewState["CHECKLISTID"]) + "' AND TASKID in (" + hinhSelectedTaskId.Value + ") ";
                    intExeucteResult = objDBHelper.ExecuteNonQuery(strSelectQuery);
                }
            }
            catch (Exception ExUpdateControls)
            {
                AccLogHandler.LogException(strTrialName, ExUpdateControls);
            }
            finally
            {
                dtblFolder.Dispose();
                objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ShowFolders
        Description : This Method is used to show folder controls
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ShowFolders()
        {
            DBHelper objDBHelper = new DBHelper(strTrialName);
            string lstrQuery = string.Empty;
            try
            {
                lstrQuery = "SELECT ChecklistID, CHECKLISTNAME FROM CHECKLISTMASTER WHERE LOGINID = '" + strLoginID + "' AND ISDELETED = '0' AND CHECKLISTID > '2' AND CHECKLISTID != '" + Convert.ToString(ViewState["CHECKLISTID"]) + "'";
                cboTaskFolder.DataSource = objDBHelper.FillDataTable(lstrQuery);
                cboTaskFolder.DataValueField = "ChecklistID";
                cboTaskFolder.DataTextField = "CHECKLISTNAME";
                cboTaskFolder.DataBind();
                cboTaskFolder.Items.Insert(0, new ListItem(Convert.ToString(ViewState["SelectFolder"]), "0"));
                cboTaskDetailFolder.DataSource = objDBHelper.FillDataTable(lstrQuery);
                cboTaskDetailFolder.DataValueField = "ChecklistID";
                cboTaskDetailFolder.DataTextField = "CHECKLISTNAME";
                cboTaskDetailFolder.DataBind();
                cboTaskDetailFolder.Items.Insert(0, new ListItem(Convert.ToString(ViewState["SelectFolder"]), "0"));
            }
            catch (Exception ExUpdateControls)
            {
                AccLogHandler.LogException(strTrialName, ExUpdateControls);
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Showreadreceipt
        Description : This Method is used to set read receipt
        Author : GOWRISHANKAR S
        Arguments : pintTaskId
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        private void ShowTasksDetails(int pintTaskId)
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            DataTable ldtblTasks = new DataTable();
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            string lstrStatus = string.Empty;
            try
            {
                if (Convert.ToInt32(ViewState["FOLDERTYPE"]) <= 0)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = lstrQuery + "SELECT TO_CHAR(TASKMASTER.DATESENT,'dd-Mon-yyyy')DATESENT,TO_CHAR(TASKMASTER.DUEDATE,'dd-Mon-yyyy')DUEDATE,TASKMASTER.REPEATFREQUENCY || ' ' || TASKMASTER.REPEATFREQUENCYTIMEUNITS AS REPEAT,TO_CHAR(TASKMASTER.REPEATUNTILDATE,'dd-Mon-yyyy')REPEATUNTILDATE,";
                    if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = lstrQuery + "SELECT REPLACE(CONVERT(Varchar,TASKMASTER.DATESENT,106),' ','-') DATESENT,REPLACE(CONVERT(Varchar,TASKMASTER.DUEDATE,106),' ','-') DUEDATE,TASKMASTER.REPEATFREQUENCY + ' ' + TASKMASTER.REPEATFREQUENCYTIMEUNITS AS REPEAT,REPLACE(CONVERT(Varchar,TASKMASTER.REPEATUNTILDATE,106),' ','-') REPEATUNTILDATE,";
                    lstrQuery = lstrQuery + " TASKMASTER.TASKID,TASKMASTER.TASKNAME,TASKMASTER.COMMENTS,TASKMASTER.PRIORITY,TASKMASTER.DATECREATED,TASKMASTER.ASSIGNERLOGINID, CHECKLISTDETAILS.STATUS FROM TASKMASTER INNER JOIN CHECKLISTDETAILS ON CHECKLISTDETAILS.TASKID = TASKMASTER.TASKID ";
                    lstrQuery = lstrQuery + " WHERE TASKMASTER.TASKID = '" + pintTaskId.ToString() + "' AND ";
                    lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNEELOGINID ";
                    lstrQuery = lstrQuery + " = '" + strLoginID + "' AND ORIGINALCHECKLISTID = 1";
                }
                else if (Convert.ToInt32(ViewState["CHECKLISTID"]) > 2)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = lstrQuery + "SELECT TO_CHAR(TASKMASTER.DATESENT,'dd-Mon-yyyy')DATESENT,TO_CHAR(TASKMASTER.DUEDATE,'dd-Mon-yyyy')DUEDATE,TASKMASTER.REPEATFREQUENCY || ' ' || TASKMASTER.REPEATFREQUENCYTIMEUNITS AS REPEAT,TO_CHAR(TASKMASTER.REPEATUNTILDATE,'dd-Mon-yyyy')REPEATUNTILDATE,";
                    if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = lstrQuery + "SELECT REPLACE(CONVERT(Varchar,TASKMASTER.DATESENT,106),' ','-') DATESENT,REPLACE(CONVERT(Varchar,TASKMASTER.DUEDATE,106),' ','-') DUEDATE,TASKMASTER.REPEATFREQUENCY + ' ' + TASKMASTER.REPEATFREQUENCYTIMEUNITS AS REPEAT,REPLACE(CONVERT(Varchar,TASKMASTER.REPEATUNTILDATE,106),' ','-') REPEATUNTILDATE,";
                    lstrQuery = lstrQuery + " TASKMASTER.TASKID,TASKMASTER.TASKNAME,TASKMASTER.COMMENTS,TASKMASTER.PRIORITY,TASKMASTER.DATECREATED,TASKMASTER.ASSIGNERLOGINID, CHECKLISTDETAILS.STATUS FROM TASKMASTER INNER JOIN CHECKLISTDETAILS ON CHECKLISTDETAILS.TASKID = TASKMASTER.TASKID ";
                    lstrQuery = lstrQuery + " WHERE TASKMASTER.TASKID = '" + pintTaskId.ToString() + "' AND ";
                    lstrQuery = lstrQuery + " CHECKLISTDETAILS.CHECKLISTID = '" + Convert.ToString(ViewState["CHECKLISTID"]) + "' ";
                    lstrQuery = lstrQuery + " AND  (CHECKLISTDETAILS.ASSIGNEELOGINID  = '" + strLoginID + "' OR (CHECKLISTDETAILS.ASSIGNERLOGINID = '" + strLoginID + "' AND CHECKLISTDETAILS.ORIGINALCHECKLISTID = 2)) ";
                }
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = lstrQuery + "SELECT TO_CHAR(TASKMASTER.DATESENT,'dd-Mon-yyyy')DATESENT,TO_CHAR(TASKMASTER.DUEDATE,'dd-Mon-yyyy')DUEDATE,TASKMASTER.REPEATFREQUENCY || ' ' || TASKMASTER.REPEATFREQUENCYTIMEUNITS AS REPEAT,TO_CHAR(TASKMASTER.REPEATUNTILDATE,'dd-Mon-yyyy')REPEATUNTILDATE,";
                    if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = lstrQuery + "SELECT REPLACE(CONVERT(Varchar,TASKMASTER.DATESENT,106),' ','-') DATESENT,REPLACE(CONVERT(Varchar,TASKMASTER.DUEDATE,106),' ','-') DUEDATE,TASKMASTER.REPEATFREQUENCY + ' ' + TASKMASTER.REPEATFREQUENCYTIMEUNITS AS REPEAT,REPLACE(CONVERT(Varchar,TASKMASTER.REPEATUNTILDATE,106),' ','-') REPEATUNTILDATE,";
                    lstrQuery = lstrQuery + " TASKMASTER.TASKID,TASKMASTER.TASKNAME,TASKMASTER.COMMENTS,TASKMASTER.PRIORITY,TASKMASTER.DATECREATED,TASKMASTER.ASSIGNERLOGINID, CHECKLISTDETAILS.STATUS FROM TASKMASTER INNER JOIN CHECKLISTDETAILS ON CHECKLISTDETAILS.TASKID = TASKMASTER.TASKID ";
                    lstrQuery = lstrQuery + " WHERE TASKMASTER.TASKID = '" + pintTaskId.ToString() + "' AND ";
                    if (Convert.ToString(ViewState["CHECKLISTID"]) == "2")
                        lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNERLOGINID ";
                    else
                        lstrQuery = lstrQuery + " CHECKLISTDETAILS.ASSIGNEELOGINID ";
                    lstrQuery = lstrQuery + " = '" + strLoginID + "' AND CHECKLISTID = " + Convert.ToString(ViewState["CHECKLISTID"]);
                }
                ldtblTasks = objDBHelper.FillDataTable(lstrQuery);
                cmdAccept.Visible = false;
                cmdDecline.Visible = false;
                cmdComplete.Visible = false;
                cmdDelete.Visible = false;
                cmdForward.Visible = false;
                cmdStopRecurring.Visible = false;
                cmdTaskMoveTo.Visible = true;
                cboTaskDetailFolder.Visible = true;

                if (ldtblTasks.Rows.Count > 0)
                {

                    lblFromLabel.Text = Convert.ToString(ViewState["RES_LBL_FROM"]);
                    lblFrom.Text =  Convert.ToString(ldtblTasks.Rows[0]["ASSIGNERLOGINID"]);
                    if (Convert.ToString(ViewState["FOLDERTYPE"]) == "2")
                    {
                        lblFromLabel.Text = Convert.ToString(ViewState["RES_LBL_TO"]);
                        lblFrom.Text = Convert.ToString(ViewState["ASSIGNEELOGINID"]);
                    }
					lblDateSent.Text = Convert.ToString(ldtblTasks.Rows[0]["DATESENT"]);
                    if (Convert.ToString(ldtblTasks.Rows[0]["DUEDATE"]) != String.Empty && Convert.ToString(ldtblTasks.Rows[0]["DUEDATE"]) != " ")
                        lblDueDate.Text = Convert.ToString(ldtblTasks.Rows[0]["DUEDATE"]);
                    else
                    {
                        lblDueDate.Text =  Convert.ToString(ViewState["RES_LBL_NONE"]);
                    }
					lblTaskTile.Text = Convert.ToString(ldtblTasks.Rows[0]["TASKNAME"]);
					lblTaskDetailsTitle.Text = Convert.ToString(ViewState["RES_LBL_TITLE"]) + " : " + Convert.ToString(ldtblTasks.Rows[0]["TASKNAME"]);

                    lstrStatus = Convert.ToString(ldtblTasks.Rows[0]["STATUS"]);

                    
                    if (lstrStatus == "n" || lstrStatus == "New")
                    {
                        lblStatus.Text = Convert.ToString(ViewState["RES_LBL_NEW"]);
                        cmdAccept.Visible = true;
                        cmdDecline.Visible = true;
                        cmdForward.Visible = true;
                    }
                    else if (lstrStatus == "0" || lstrStatus == "Accepted")
                    {
                        lblStatus.Text = Convert.ToString(ViewState["RES_LBL_ACCEPTED"]);
                        cmdComplete.Visible = true;
                        cmdForward.Visible = true;
                    }
                    else if (lstrStatus == "r" || lstrStatus == "Rejected")
                    {
                        lblStatus.Text = Convert.ToString(ViewState["RES_LBL_REJECTED"]);
                        cmdForward.Visible = true;
                        cmdTaskMoveTo.Visible = true;
                        cboTaskDetailFolder.Visible = true;
                    }
                    else if (lstrStatus == "d" || lstrStatus == "Overdue")
                    {
                        lblStatus.Text = Convert.ToString(ViewState["RES_LBL_OVERDUE"]);
                        cmdComplete.Visible = true;
                        cmdForward.Visible = true;
                    }
                    else if (lstrStatus == "1")
                    {
                        lblStatus.Text = Convert.ToString(ViewState["RES_LBL_COMPLETED"]);
                        cmdDelete.Visible = true;
                        cmdForward.Visible = true;
                    }

                    if (Convert.ToString(ViewState["FOLDERTYPE"]) == "0" || Convert.ToString(ViewState["FOLDERTYPE"]) == "-1")
                    {
                        cmdTaskMoveTo.Visible = false;
                        cboTaskDetailFolder.Visible = false;
                    }
                    else
                    {
                        if (lstrStatus == "n" || lstrStatus == "0" || lstrStatus == "r")
                        {
                            cmdTaskMoveTo.Visible = true;
                            cboTaskDetailFolder.Visible = true;
                        }
                        else
                        {
                            cmdTaskMoveTo.Visible = false;
                            cboTaskDetailFolder.Visible = false;
                        }
                    }
                    if (Convert.ToString(ldtblTasks.Rows[0]["ASSIGNERLOGINID"]) == strLoginID)
                    {
                        cmdAccept.Visible = false;
                        cmdDecline.Visible = false;
                        cmdComplete.Visible = false;
                    }
                    if(Convert.ToString(ldtblTasks.Rows[0]["PRIORITY"])== "H")
                        lblPriority.Text = Convert.ToString(ViewState["RES_LBL_HIGH"]);
					if(Convert.ToString(ldtblTasks.Rows[0]["PRIORITY"])== "M")
                        lblPriority.Text = Convert.ToString(ViewState["RES_LBL_MEDIUM"]);
					if(Convert.ToString(ldtblTasks.Rows[0]["PRIORITY"])== "L")
                        lblPriority.Text = Convert.ToString(ViewState["RES_LBL_LOW"]);
					if(Convert.ToString(ldtblTasks.Rows[0]["REPEAT"])!= String.Empty && Convert.ToString(ldtblTasks.Rows[0]["REPEAT"])!= " ")
                        lblRepeat.Text = GetLocalizedFrequency(Convert.ToString(ldtblTasks.Rows[0]["REPEAT"]));
					else
                        lblRepeat.Text = Convert.ToString(ViewState["RES_LBL_NONE"]);

					if(Convert.ToString(ldtblTasks.Rows[0]["REPEATUNTILDATE"])!= String.Empty)
                        lblRepeat.Text += " , " + Convert.ToString(ViewState["RES_LBL_UNTIL"]) + Convert.ToString(ldtblTasks.Rows[0]["REPEATUNTILDATE"]);
                    lblMsgBody.Text = Convert.ToString(ldtblTasks.Rows[0]["COMMENTS"]);

                    if (lblRepeat.Text.Trim() != Convert.ToString(ViewState["RES_LBL_NONE"]) && Convert.ToString(ViewState["FOLDERTYPE"]) == "2")
                        cmdStopRecurring.Visible = true;
                    else
                        cmdStopRecurring.Visible = false;
				}
            }
            catch (Exception ExShowReadReceipt)
            {
                AccLogHandler.LogException(strTrialName, ExShowReadReceipt);
            }
            finally
            {
                ldtblTasks.Dispose();
                objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetLocalizedFrequency
        Description : This Method is used to get the sent item names
        Author : GOWRISHANKAR S
        Arguments : strRepeatFreq
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetLocalizedFrequency(string strRepeatFreq)
        {
            string result = "";

            string[] words = strRepeatFreq.Split(' ');
            int i = 0;
            foreach (string word in words)
            {
                if (i == 0)
                    result = GetLocalizedString(word);
                else
                {
                    if (strLanguage.ToUpper()=="ENGLISH")
                        result = result + " " + GetLocalizedString(word);
                    else
                        result = result + GetLocalizedString(word);
                }
                i++;
            }
            return result;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetLocalizedString
        Description : This Method is used to get the sent item names
        Author : GOWRISHANKAR S
        Arguments : strUnLocalizedString
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetLocalizedString(string strUnLocalizedString)
        {
            string strResult = "";
            switch (strUnLocalizedString)
            {
                case "Every":
                    strResult = Convert.ToString(ViewState["RES_LBL_EVERY"]);
                    break;
                case "Day":
                    strResult = Convert.ToString(ViewState["RES_LBL_DAY"]);
                    break;
                case "Week":
                    strResult = Convert.ToString(ViewState["RES_LBL_WEEK"]);
                    break;
                case "Month":
                    strResult = Convert.ToString(ViewState["RES_LBL_MONTH"]);
                    break;
                default:
                    strResult = strUnLocalizedString;
                    break;
            }

            return strResult;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ForwardTasks
        Description : This Method is used to forward a task
        Author : GOWRISHANKAR S
        Arguments : pchrType
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ForwardTasks(char pchrType)
        {
            int lintSelectedTaskId = 0;
            int lintOriginalCheckListId = 0;
            bool lblnSend = false;
            if (pchrType == 'L')
            {
                foreach (GridViewRow dbgRow in dbgTaskList.Rows)
                {
                    lblnSend = ((CheckBox)dbgRow.FindControl("chkSelect")).Checked;
                    if (lblnSend)
                    {
                        lintSelectedTaskId = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhTaskId")).Value);
                        lintOriginalCheckListId = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhOriginalCheckListId")).Value);
                    }
                }
            }
            else if (pchrType == 'D')
            {
                lintSelectedTaskId = Convert.ToInt32(hinhSelectedTaskId.Value);
                lintOriginalCheckListId = Convert.ToInt32(ViewState["ORIGINALCHKID"]);
            }
            string lstrRedirectPath = "~/Tasks/Newtask.aspx?PageSelected=Tasks&TASKID=" + lintSelectedTaskId.ToString() + "&FormName=Taskdetails&CHECKLISTID=" + Convert.ToString(ViewState["CHECKLISTID"]) + "&ORIGINALCHKID=" + lintOriginalCheckListId.ToString();
            Response.Redirect(lstrRedirectPath);
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetMailList
        Description : This Method is used to get Mail list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetTaskList(int pIntCurrentPage)
        {
            DataTable dtblTasks = new DataTable();
            string strResourceDesc = string.Empty;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            int intStartNum = 0;
            int intEndNum = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                CoreLibrary.Tasks objTasks = new CoreLibrary.Tasks();
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblTasks = objTasks.GetTaskList(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords, Convert.ToString(ViewState["FROMPAGE"]), pdbltzdiff.ToString(), Convert.ToInt32(ViewState["FolderID"]), strLoginID, Convert.ToInt32(ViewState["CHECKLISTID"]), Convert.ToInt32(ViewState["FOLDERTYPE"]));
                lblTaskListHeading.Text = Convert.ToString(ViewState["lblTaskListHeading"]) + " (" + intTotalRecords.ToString() + ")";
                //lblTasksFound.Text = ": " + Convert.ToString(ViewState["RES_LBL_TASKS"]) + ": " + intTotalRecords.ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgTaskList.DataSource = dtblTasks;
                dbgTaskList.DataBind();
                dbgTaskList.Columns[1].Visible = false;
                if (Convert.ToString(ViewState["FOLDERTYPE"]) == "2" || Convert.ToString(ViewState["CHECKLISTID"]) == "2")//Sent Items -- ORIGINALCHKID
                {
                    dbgTaskList.Columns[3].Visible = true;
                    dbgTaskList.Columns[4].Visible = false;
                }
                else if (Convert.ToString(ViewState["FOLDERTYPE"]) == "0")//Due Today -- ORIGINALCHKID
                {
                    //dbgTaskList.Columns[2].Visible = false;
                    dbgTaskList.Columns[3].Visible = false;
                    dbgTaskList.Columns[4].Visible = true;
                    dbgTaskList.Columns[9].Visible = false;
                }
                else if (Convert.ToString(ViewState["FOLDERTYPE"]) == "-1")//Over Due -- ORIGINALCHKID
                {
                    //dbgTaskList.Columns[2].Visible = false;
                    dbgTaskList.Columns[3].Visible = false;
                    dbgTaskList.Columns[4].Visible = true;
                    dbgTaskList.Columns[9].Visible = false;
                }
                else if (Convert.ToString(ViewState["CHECKLISTID"]) == "1" || Convert.ToInt32(ViewState["CHECKLISTID"]) > 2)
                {
                    dbgTaskList.Columns[3].Visible = false;
                    dbgTaskList.Columns[4].Visible = true;
                }
                //else
                //{
                //    dbgTaskList.Columns[3].Visible = true;
                //    dbgTaskList.Columns[4].Visible = false;
                //}

                if (dtblTasks.Rows.Count == 0 || hinhSelectedTaskId.Value.Trim() == string.Empty)
                    pnlTaskDetail.Visible = false;
                else
                    pnlTaskDetail.Visible = true;
                if (hinhSelectedTaskId.Value != string.Empty)
                {
                    ShowTasksDetails(Convert.ToInt32(hinhSelectedTaskId.Value));
                }
            }
            catch (Exception ExGetTaskList)
            {
                Response.Write("ExGetTaskList = " + ExGetTaskList.Message);
            }
            finally
            {
                dtblTasks.Dispose();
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
            DisplaySortedData(GetSortExpression(dbgTaskList, e));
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
            GetTaskList(1);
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

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            FilterTasks();
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void lkbMoveTo_Click(object sender, EventArgs e)
        {
            MoveToFolder("M");
            FilterTasks();
            cboTaskFolder.SelectedIndex = -1;
        }

        protected void dbgTaskList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string lstrStatus=string.Empty;
            string lstrPriority=string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgTaskList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    if (ViewState["FROMPAGE"] != null && ViewState["FROMPAGE"].ToString() == "EPRO")
                        chkHeader.Visible = false;

                    LinkButton lkbPriority = (LinkButton)e.Row.Cells[2].FindControl("lkbPriority");
                    LinkButton lkbAssigneeLoginId = (LinkButton)e.Row.Cells[3].FindControl("lkbAssigneeLoginId");
                    LinkButton lkbAssignerLoginId = (LinkButton)e.Row.Cells[4].FindControl("lkbAssignerLoginId");
                    LinkButton lkbTaskName = (LinkButton)e.Row.Cells[5].FindControl("lkbTaskName");
                    LinkButton lkbDateCreated = (LinkButton)e.Row.Cells[6].FindControl("lkbDateCreated");
                    LinkButton lkbDueDate = (LinkButton)e.Row.Cells[7].FindControl("lkbDueDate");
                    LinkButton lkbTaskStatus = (LinkButton)e.Row.Cells[8].FindControl("lkbTaskStatus");
                    LinkButton lkbCompletedDate = (LinkButton)e.Row.Cells[8].FindControl("lkbCompletedDate");
                    lkbPriority.Text = ViewState["RES_LBL_PRIORITY"].ToString();
                    lkbAssigneeLoginId.Text = ViewState["RES_LNK_TO"].ToString();
                    lkbAssignerLoginId.Text = ViewState["RES_LNK_FROM"].ToString();
                    lkbTaskName.Text = ViewState["RES_LBL_TASKTITLE"].ToString();
                    lkbDateCreated.Text = ViewState["RES_LBL_ISSUEDATESMALL"].ToString();
                    lkbDueDate.Text = ViewState["RES_LBL_DUEDATE"].ToString();
                    lkbTaskStatus.Text = ViewState["RES_LBL_STATUS"].ToString();
                    lkbCompletedDate.Text = ViewState["RES_LBL_COMPLETEDDATE"].ToString();

                    TextBox txtAssigneeLoginId = (TextBox)e.Row.Cells[3].FindControl("txtAssigneeLoginId");
                    TextBox txtAssignerLoginId = (TextBox)e.Row.Cells[4].FindControl("txtAssignerLoginId");
                    TextBox txtTaskName = (TextBox)e.Row.Cells[5].FindControl("txtTaskName");
                    txtAssigneeLoginId.Text = Convert.ToString(ViewState["txtAssigneeLoginId"]);
                    txtAssignerLoginId.Text = Convert.ToString(ViewState["txtAssignerLoginId"]);
                    txtTaskName.Text = Convert.ToString(ViewState["txtTaskName"]);

                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    if (ViewState["FROMPAGE"] != null && ViewState["FROMPAGE"].ToString() == "EPRO")
                        chkSelect.Visible = false;
                    chkSelect.Attributes.Add("onclick", "javascript:return ChildClick('" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgTaskList.ClientID + "')");
                    HiddenField hinhTaskId = (HiddenField)e.Row.Cells[0].FindControl("hinhTaskId");
                    HiddenField hinhCheckListId = (HiddenField)e.Row.Cells[0].FindControl("hinhCheckListId");
                    HiddenField hinhOriginalCheckListId = (HiddenField)e.Row.Cells[0].FindControl("hinhOriginalCheckListId");
                    HiddenField hinhTaskStatus = (HiddenField)e.Row.Cells[0].FindControl("hinhTaskStatus");
                    HiddenField hinhAssignee = (HiddenField)e.Row.Cells[0].FindControl("hinhAssignee");
                    
                    HyperLink lnkTaskName = (HyperLink)e.Row.Cells[5].FindControl("lnkTaskName");
                    Label lblPriority = (Label)e.Row.Cells[2].FindControl("lblPriority");
                    Label lblAssigneeLoginId = (Label)e.Row.Cells[3].FindControl("lblAssigneeLoginId");
                    Label lblAssignerLoginId = (Label)e.Row.Cells[4].FindControl("lblAssignerLoginId");
                    Label lblDateCreated = (Label)e.Row.Cells[6].FindControl("lblDateCreated");
                    Label lblDueDate = (Label)e.Row.Cells[7].FindControl("lblDueDate");
                    Label lblTaskStatus = (Label)e.Row.Cells[8].FindControl("lblTaskStatus");
                    Label lblCompletedDate = (Label)e.Row.Cells[9].FindControl("lblCompletedDate");

                    hinhTaskId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "taskid"));
                    hinhCheckListId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "checklistid"));
                    hinhOriginalCheckListId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "originalchecklistid"));
                    hinhTaskStatus.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));
                    hinhAssignee.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "assigneeloginid"));

                    lstrStatus = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));
                    lstrPriority = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PRIORITY"));
                    
                    lblAssigneeLoginId.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "assigneeloginid"));
                    lblAssignerLoginId.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ASSIGNERLOGINID"));
                    lblDateCreated.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "datecreatedToDisp"));
                    lblDueDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DUEDATEToDisp"));
                    lblCompletedDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "completeddateToDisp"));

                    lnkTaskName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TASKNAME"));
                    lnkTaskName.NavigateUrl = "Checklistdetails.aspx?PageSelected=Tasks&SelectedPage=Tasks&SelectedTaskId=" + hinhTaskId.Value + "&CHECKLISTID=" + hinhCheckListId.Value + "&ORIGINALCHKID=" + hinhOriginalCheckListId.Value + "&ASSIGNEELOGINID=" + hinhAssignee.Value + "&STATUS=" + lstrStatus + "&FOLDERTYPE=" + Convert.ToString(ViewState["FOLDERTYPE"]);

                    if (lstrPriority == "H")
                        lblPriority.Text = Convert.ToString(ViewState["RES_LBL_HIGH"]);
                    if (lstrPriority == "M")
                        lblPriority.Text = Convert.ToString(ViewState["RES_LBL_MEDIUM"]);
                    if (lstrPriority == "L")
                        lblPriority.Text = Convert.ToString(ViewState["RES_LBL_LOW"]);
                        
                    if(lstrStatus=="n")
                        lblTaskStatus.Text = Convert.ToString(ViewState["RES_LBL_NEW"]); 
				    if(lstrStatus=="1")
                        lblTaskStatus.Text = Convert.ToString(ViewState["RES_LBL_COMPLETED"]); 
				    if(lstrStatus=="0")
                        lblTaskStatus.Text = Convert.ToString(ViewState["RES_LBL_ACCEPTED"]);
				    if(lstrStatus=="r")
                        lblTaskStatus.Text = Convert.ToString(ViewState["RES_LBL_REJECTED"]);
				    if(lstrStatus=="d")
                        lblTaskStatus.Text = Convert.ToString(ViewState["RES_LBL_OVERDUE"]);

                     
                    

                    if (hinhSelectedTaskId.Value.Trim() == string.Empty)
                    {
                        hinhSelectedTaskId.Value = hinhTaskId.Value;
                        ViewState["ASSIGNEELOGINID"] = hinhAssignee.Value;
                    }
                    if(lstrStatus=="n")
                    {
                        lnkTaskName.Font.Bold = true;
                        lblPriority.Font.Bold = true;
                        lblAssigneeLoginId.Font.Bold = true;
                        lblAssignerLoginId.Font.Bold = true;
                        lblDateCreated.Font.Bold = true;
                        lblTaskStatus.Font.Bold = true;
                        lblCompletedDate.Font.Bold = true;
                        lblDueDate.Font.Bold = true;
                    }
                    else
                    {
                        lnkTaskName.Font.Bold = false;
                        lblPriority.Font.Bold = false;
                        lblAssigneeLoginId.Font.Bold = false;
                        lblAssignerLoginId.Font.Bold = false;
                        lblDateCreated.Font.Bold = false;
                        lblTaskStatus.Font.Bold = false;
                        lblCompletedDate.Font.Bold = false;
                        lblDueDate.Font.Bold = false;
                    }
                    if(hinhCheckListId.Value=="2")
                    {
                        lnkTaskName.Font.Bold = false;
                        lblPriority.Font.Bold = false;
                        lblAssigneeLoginId.Font.Bold = false;
                        lblAssignerLoginId.Font.Bold = false;
                        lblDateCreated.Font.Bold = false;
                        lblTaskStatus.Font.Bold = false;
                        lblCompletedDate.Font.Bold = false;
                        lblDueDate.Font.Bold = false;
                    }

                }
            }
            catch (Exception ExdbgtaskListRowDataBound)
            {
               AccLogHandler.LogException(strTrialName, ExdbgtaskListRowDataBound);
            }
            finally
            {
            }

        }

        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            DeleteTasks(false,hinhSelectedTaskId.Value);
            hinhSelectedTaskId.Value = string.Empty;
            FilterTasks();
        }

        protected void cmdMoveTo_Click(object sender, EventArgs e)
        {
            MoveToFolder("M");
            FilterTasks();
            cboTaskFolder.SelectedIndex = -1;
        }

        protected void cmdForward_Click(object sender, EventArgs e)
        {
            ForwardTasks('D');
        }

        protected void cmdAccept_Click(object sender, EventArgs e)
        {
            AcceptTasks();
            FilterTasks();
        }
        protected void cmdDecline_Click(object sender, EventArgs e)
        {
            DeclineTasks();
            FilterTasks();
        }
        protected void cmdComplete_Click(object sender, EventArgs e)
        {
            CompleteTasks();
            FilterTasks();
        }
        protected void cmdTaskMoveTo_Click(object sender, EventArgs e)
        {
            string strPath = "Checklistdetails.aspx?SelectedPage=Tasks&CHECKLISTID=" + Convert.ToString(ViewState["CHECKLISTID"]);
            MoveToFolder("S");
            Response.Redirect(strPath);
        }
        protected void cmdStopRecurring_Click(object sender, EventArgs e)
        {
            StopRecurring();
            FilterTasks();
        }


        protected void cmdCheckNewTask_Click(object sender, EventArgs e)
        {
            FilterTasks();
        }

        protected void cmdForwardList_Click(object sender, EventArgs e)
        {
            ForwardTasks('L');
        }

        protected void cmdDeleteList_Click(object sender, EventArgs e)
        {
            DeleteTasks(true, "");
            FilterTasks();
        }
        protected void cboFolders_SelectedIndexChanged(object sender, EventArgs e)
        {
            string lstrSelectedMenuValue = cboFolders.SelectedValue.Trim();
            string strUrl = string.Empty;
            if (Convert.ToInt32(lstrSelectedMenuValue) > 2)
                strUrl = "~/Tasks/Checklistdetails.aspx?PageSelected=Tasks&FOLDERTYPE=1&CHECKLISTID=" + lstrSelectedMenuValue;
            else if (lstrSelectedMenuValue == "1")
                strUrl = "~/Tasks/Checklistdetails.aspx?PageSelected=Tasks&CHECKLISTID=1&FOLDERTYPE=1";
            else if (lstrSelectedMenuValue == "2")
                strUrl = "~/Tasks/Checklistdetails.aspx?PageSelected=Tasks&CHECKLISTID=2&FOLDERTYPE=2";
            else if (lstrSelectedMenuValue == "0")
                strUrl = "~/Tasks/Checklistdetails.aspx?PageSelected=Tasks&CHECKLISTID=1&FOLDERTYPE=0";
            else if (lstrSelectedMenuValue == "-1")
                strUrl = "~/Tasks/Checklistdetails.aspx?PageSelected=Tasks&CHECKLISTID=1&FOLDERTYPE=-1";
            Response.Redirect(strUrl);
        }
    }
}