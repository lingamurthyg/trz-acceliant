/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Mail
File Name : Folderdetails.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the Folderdetails
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 29-Nov-2012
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

namespace Acceliant.Mail
{
    public partial class Folderdetails : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        double dblTimeDiff = 0;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strSearchDisp = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        private int intTotalRecords = 0;
        delegate void DelMethodWithParam(int strParam);
        DBHelper objDBHelperSites = null;
        string strCreatePermission = string.Empty;
        int intExeucteResult = 0;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strFromPageToAddressBook = "TEAMSITE";
        public string strExportedFileBasePath=string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strTimeZone = Convert.ToString(Session["USERTIMEZONE"]);
                dblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT"]);
                Initialize();
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = "1";
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    ViewState["SortExpression"] = "DATERECEIVED DESC";
                    ShowFolders();
                    GetMailList(1);
                    dbgMailList.Attributes["SortExpression"] = "DATERECEIVED DESC,";
                    #region "Folder Info"
                    cboFolders.Items.Clear();
                    ListItem liInbox = new ListItem(Convert.ToString(ViewState["RES_LBL_INBOX"]), "1");
                    ListItem liSentItems = new ListItem(Convert.ToString(ViewState["RES_LBL_SENTITEMS"]), "2");
                    ListItem liDeletedItems = new ListItem(Convert.ToString(ViewState["RES_LBL_DELETEDITEMS"]), "3");
                    cboFolders.Items.Add(liInbox);
                    cboFolders.Items.Add(liSentItems);
                    cboFolders.Items.Add(liDeletedItems);
                    CoreLibrary.Mail objMail = new CoreLibrary.Mail();
                    DataTable dtblMailFolders = objMail.ShowFolders(strTrialName, strLoginID);
                    if (dtblMailFolders.Rows.Count > 0)
                    {
                        for (int intFolderLoop = 0; intFolderLoop < dtblMailFolders.Rows.Count; intFolderLoop++)
                        {
                            ListItem liMailFolder = new ListItem(Convert.ToString(dtblMailFolders.Rows[intFolderLoop]["FOLDERNAME"]), Convert.ToString(dtblMailFolders.Rows[intFolderLoop]["FOLDERID"]));
                            cboFolders.Items.Add(liMailFolder);
                        }
                    }
                    cboFolders.SelectedValue = Convert.ToString(ViewState["FromFolderId"]);
                    #endregion "Folder Info"
                }
                cmdMoveTo.Attributes.Add("onclick", "javascript:return ValidateFolderMove('" + cboMailFolder.ClientID + "','" + Convert.ToString(ViewState["MsgSelectFolder"]) + "', '" + Convert.ToString(ViewState["MsgSelectAtleastOne"]) + "')");
                cmdDeleteList.Attributes.Add("onclick", "javascript:return ValidateDelete('" + Convert.ToString(ViewState["MsgSelectAtleastOne"]) + "','" + ViewState["MsgDeleteConfirm"].ToString() + "')");
                cmdDelete.Attributes.Add("onclick", "return confirm('" + ViewState["MsgDeleteConfirm"].ToString() + "')");
                GridViewRow gvRow = dbgMailList.HeaderRow;
                TextBox txtMsgFrom = null;
                TextBox txtSubject = null;              
                if (gvRow != null)
                {
                    txtMsgFrom = (TextBox)gvRow.Cells[0].FindControl("txtMsgFrom");
                    txtSubject = (TextBox)gvRow.Cells[0].FindControl("txtSubject");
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
            try
            {
                Role objRole = new Role();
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
                if (Request.QueryString["FromFolderId"] != null)
                    ViewState["FolderID"] = Request.QueryString["FromFolderId"].ToString();
                else
                    ViewState["FolderID"] = "1";
                if (Request.QueryString["FromFolderId"] != null)
                    ViewState["FromFolderId"] = Request.QueryString["FromFolderId"].ToString();

                
                if (Request.QueryString["Type"] != null)
                    ViewState["Type"] = Request.QueryString["Type"].ToString();
                if (Request.QueryString["IsRead"] != null)
                    ViewState["IsRead"] = Request.QueryString["IsRead"].ToString();
                if (Request.QueryString["ReadReceiptRequired"] != null)
                    ViewState["ReadReceiptRequired"] = Request.QueryString["ReadReceiptRequired"].ToString();
                if (Request.QueryString["SelectedMessageId"] != null)
                    hinhSelectedMessageId.Value = Request.QueryString["SelectedMessageId"].ToString();
                
                DelMethodWithParam delParam = new DelMethodWithParam(GetMailList);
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
                CTAdmin objCTAdmin = new CTAdmin();
                string[] strarrResourceId = new string[48];
                strarrResourceId[0] = "RES_LBL_FOLDERDETIALSPAGETITLE";
                strarrResourceId[1] = "RES_MSG_PLZSELECTATLEASTONEMSG";
                strarrResourceId[2] = "RES_MSG_WANTTODELETETHEMSGS";
                strarrResourceId[3] = "RES_LBL_MESSAGES";
                strarrResourceId[4] = "RES_LBL_SELECT";
                strarrResourceId[5] = "RES_LBL_ALL";
                strarrResourceId[6] = "RES_LBL_CLEAR";
                strarrResourceId[7] = "RES_LBL_INBOX";
                strarrResourceId[8] = "RES_LBL_SENTITEMS";
                strarrResourceId[9] = "RES_LBL_DELETEDITEMS";
                strarrResourceId[10] = "RES_LBL_CHECK";
                strarrResourceId[11] = "RES_LBL_MSGS";
                strarrResourceId[12] = "RES_LNK_COMPOSE";
                strarrResourceId[13] = "RES_LBL_COMPOSENEWMESSAGE";
                strarrResourceId[14] = "RES_LBL_PATIENTMSG";
                strarrResourceId[15] = "RES_LNK_DELETE";
                strarrResourceId[16] = "RES_LNK_MOVETO";
                strarrResourceId[17] = "RES_LBL_BACKTOTOP";
                strarrResourceId[18] = "RES_LBL_SUBJECT";
                strarrResourceId[19] = "RES_LBL_SELECTFOLDER";
                strarrResourceId[20] = "RES_MSG_SELECTFOLDERTOMOVEMSG";
                strarrResourceId[21] = "RES_MSG_NOFOLDERSEXIST";
                strarrResourceId[22] = "RES_MSG_PLZSELECTATLEASTONEMSG";
                strarrResourceId[23] = "RES_LBL_READRECEIPT";
                strarrResourceId[24] = "RES_MSG_MAILREADBY";
                strarrResourceId[25] = "RES_LBL_MESSAGEDETAILSPAGETITLE";
                strarrResourceId[26] = "RES_MSG_PRESSOKCANCEL";
                strarrResourceId[27] = "RES_BTN_REPLY";
                strarrResourceId[28] = "RES_LBL_REPLIESTOSENDEROFMSG";
                strarrResourceId[29] = "RES_BTN_REPLYALL";
                strarrResourceId[30] = "RES_LBL_SENDSREPLYTOALL";
                strarrResourceId[31] = "RES_BTN_FORWARD";
                strarrResourceId[32] = "RES_LBL_FORWARDTHEMSG";
                strarrResourceId[33] = "RES_BTN_DELETE";
                strarrResourceId[34] = "RES_LBL_DELETESTHESELECTEDMSG";
                strarrResourceId[35] = "RES_LBL_TO";
                strarrResourceId[36] = "RES_LBL_ATTACHMENTS";
                strarrResourceId[37] = "RES_LBL_CC";
                strarrResourceId[38] = "RES_LBL_SUBJECT";
                strarrResourceId[39] = "RES_MSG_WANTTODELETEMSG";
                strarrResourceId[40] = "RES_LBL_FROM";
                strarrResourceId[41] = "RES_LBL_DATE";
                strarrResourceId[42] = "RES_LBL_FILTER";
                strarrResourceId[43] = "RES_LBL_RESET";
                strarrResourceId[44] = "RES_LBL_SYSTEM";
                strarrResourceId[45] = "RES_LNK_GROUPLISTS";
                strarrResourceId[46] = "RES_LNK_MANAGEFOLDER";
                strarrResourceId[47] = "RES_MSG_FILTERNOSPECIALCHARS";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                cmdFilter.Text = dtblResources.Rows[42]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[43]["RESOURCEVALUE"].ToString();
                if (ViewState["FolderID"].ToString() == "1" || ViewState["FolderID"].ToString()  == String.Empty)
                    lblMailListHeading.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();//"Inbox";
                else if (ViewState["FolderID"].ToString()  == "2")
                    lblMailListHeading.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString(); //"Sent Items";
                else if (ViewState["FolderID"].ToString()  == "3")
                    lblMailListHeading.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString(); //"Deleted Items";
                else
                    lblMailListHeading.Text = GetFolderName(Convert.ToInt32(ViewState["FolderID"]));
                if (ViewState["FROMPAGE"] != null && ViewState["FROMPAGE"].ToString() == "EPRO")
                {
                    lblMailListHeading.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString() + lblMailListHeading.Text;
                    cmdCompose.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                }
                else
                    cmdCompose.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["lblHeading"] = lblMailListHeading.Text.Trim();
                ViewState["RES_LBL_INBOX"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SENTITEMS"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DELETEDITEMS"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                if (ViewState["FolderID"].ToString() != "1")
                {
                    cmdCheckMessages.Visible = false;
                }

                this.Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["Messages"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["SelectFolder"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();

                cmdCheckMessages.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                
                cmdDeleteList.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                cmdMoveTo.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                cmdReply.Text = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                cmdReply.ToolTip = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                cmdReplyAll.Text = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                cmdReplyAll.ToolTip = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                cmdForward.Text = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                cmdForward.ToolTip = dtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                cmdDelete.Text = dtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                cmdDelete.ToolTip = dtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                lblToLabel.Text = dtblResources.Rows[35]["RESOURCEVALUE"].ToString();
                lblAttach.Text = dtblResources.Rows[36]["RESOURCEVALUE"].ToString();
                lblCcLabel.Text = dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                lblSubjectLabel.Text = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                ViewState["SubjectLabel"] = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                lblFromLabel.Text = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                lblDateLabel.Text = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();

                ViewState["MsgSelectFolder"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["MsgSelectAtleastOne"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["MsgReadReceipt"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                ViewState["MsgMailReadBy"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                ViewState["MsgDeleteConfirm"] = dtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SYSTEM"] = dtblResources.Rows[44]["RESOURCEVALUE"].ToString();
                
                lblMessageDetailsTitle.Text = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                cmdGroupList.Text = dtblResources.Rows[45]["RESOURCEVALUE"].ToString();
                cmdManageFolder.Text = dtblResources.Rows[46]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[47]["RESOURCEVALUE"].ToString();
                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LNK_FROM", "RES_LNK_TO", "RES_LBL_SUBJECT", "RES_LBL_RECEIVEDON", "RES_LBL_SENTON", "RES_LBL_SEARCHCRITERIANOTFOUND" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["RES_LNK_FROM"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_TO"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SUBJECT"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_RECEIVEDON"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + "(" + Session["USERTIMEZONE"].ToString() + ")";
                ViewState["RES_LBL_SENTON"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + "(" + Session["USERTIMEZONE"].ToString() + ")"; 
                dbgMailList.EmptyDataText = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                #endregion "Grid Header Localization"
                strExportedFileBasePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                //strExportedFileBasePath += strTrialName + "\\DataManager\\";
                strExportedFileBasePath += strTrialName;
                hinhBasePath.Value = strExportedFileBasePath;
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
            try
            {
                ViewState["AdditionalWhereCondition"] = string.Empty;
                ViewState["txtMsgFrom"] = string.Empty;
                ViewState["txtSubject"] = string.Empty;
                GetMailList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch(Exception ExReset)
            {
                AccLogHandler.LogException(strTrialName, ExReset);
            }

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
        private void FilterMails()
        {
            strAdditionalWhereCondition = string.Empty;
            string strUserSearchText = string.Empty;
            string strStatus = string.Empty;
            try
            {
                GridViewRow gvRow = dbgMailList.HeaderRow;
                if (gvRow != null)
                {
                    TextBox txtMsgFrom = (TextBox)gvRow.Cells[2].FindControl("txtMsgFrom");
                    TextBox txtSubject = (TextBox)gvRow.Cells[3].FindControl("txtSubject");
                    if (txtMsgFrom.Text.Trim() != string.Empty)
                    {
                        strUserSearchText = txtMsgFrom.Text.Replace('*', '%');
                        if (Convert.ToString(ViewState["FolderID"]) == "2")
                            strAdditionalWhereCondition = " AND upper(FOLDERDETAILS.TOLOGINID) like upper('" + strUserSearchText + "') ";
                        else
                            strAdditionalWhereCondition = " AND upper(FOLDERDETAILS.FROMLOGINID) like upper('" + strUserSearchText + "') ";
                    }
                    if (txtSubject.Text.Trim() != string.Empty)
                    {
                        strUserSearchText = txtSubject.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(FOLDERDETAILS.MESSAGESUBJECT) like upper('" + strUserSearchText + "') ";
                        else
                            strAdditionalWhereCondition = " AND upper(FOLDERDETAILS.MESSAGESUBJECT) like upper('" + strUserSearchText + "') ";
                    }
                    ViewState["txtMsgFrom"] = txtMsgFrom.Text.Trim();
                    ViewState["txtSubject"] = txtSubject.Text.Trim();
                } 
                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                GetMailList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ExFilterMails)
            {
                AccLogHandler.LogException(strTrialName, ExFilterMails);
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
            string lstrFolderName = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strSelectQuery = "SELECT FOLDERNAME FROM FOLDERS WHERE LOGINID = '" + strLoginID + "' AND ISDELETED = '0' AND FOLDERID = '" + ViewState["FolderID"].ToString() + "'";
                lstrFolderName = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
            }
            catch (Exception ExGetFolderName)
            {
                AccLogHandler.LogException(strTrialName, ExGetFolderName);
            }
            finally
            {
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
        private void DeleteMessages(bool pblnList, string pstrMessageIds)
        {
            string lstrQuery = string.Empty;
            string lstrFromFolderIds = string.Empty;
            bool lblnSend = false;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                if (pblnList)
                {
                    foreach (GridViewRow dbgRow in dbgMailList.Rows)
                    {
                        lblnSend = ((CheckBox)dbgRow.FindControl("chkSelect")).Checked;

                        if (lblnSend)
                        {
                            pstrMessageIds += ((HiddenField)dbgRow.FindControl("hinhMessageId")).Value + ",";
                            lstrFromFolderIds += ((HiddenField)dbgRow.FindControl("hinhFromFolderId")).Value + ",";
                        }
                    }
                }
                else
                {
                    lstrFromFolderIds = Convert.ToString(ViewState["FromFolderId"]);
                }
                if (pstrMessageIds.Length > 0)
                {

                    pstrMessageIds = pstrMessageIds.TrimEnd(',');
                    lstrFromFolderIds = lstrFromFolderIds.TrimEnd(',');
                    if (ViewState["FolderID"].ToString() == "3")
                        lstrQuery = "DELETE FROM FOLDERDETAILS WHERE FOLDERID='" + ViewState["FolderID"].ToString() + "' AND MESSAGEID IN ( " + pstrMessageIds + ") AND LOGINID = '" + strLoginID + "'";
                    else
                        lstrQuery = "UPDATE FOLDERDETAILS SET FOLDERID = '3' WHERE FOLDERID='" + ViewState["FolderID"].ToString() + "' AND FROMFOLDERID in (" + lstrFromFolderIds + ") AND MESSAGEID IN ( " + pstrMessageIds + ") AND LOGINID = '" + strLoginID + "'";															
                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                }
            }
            catch (Exception ExUpdateControls)
            {
                AccLogHandler.LogException(strTrialName, ExUpdateControls);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : MoveToFolder
        Description : This Method is used to move messages from one folder to another folder
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void MoveToFolder()
        {
            string strSelectQuery = string.Empty;
            DataTable dtblFolder = new DataTable();
            string lstrMessageIds = string.Empty;
            string lstrFromFolderIds = string.Empty;
            bool lblnSend = false;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                foreach (GridViewRow dbgRow in dbgMailList.Rows)
                {
                    lblnSend = ((CheckBox)dbgRow.FindControl("chkSelect")).Checked;

                    if (lblnSend)
                    {
                        lstrMessageIds += ((HiddenField)dbgRow.FindControl("hinhMessageId")).Value + ",";
                        lstrFromFolderIds += ((HiddenField)dbgRow.FindControl("hinhFromFolderId")).Value + ",";
                    }
                }
                if (lstrMessageIds.Length > 0)
                {

                    lstrMessageIds = lstrMessageIds.TrimEnd(',');
                    lstrFromFolderIds = lstrFromFolderIds.TrimEnd(',');
                    strSelectQuery = "UPDATE FOLDERDETAILS SET FOLDERID= '" + cboMailFolder.SelectedValue.ToString() + "' WHERE LOGINID= '" + strLoginID + "' AND FROMFOLDERID in (" + lstrFromFolderIds + ") AND FOLDERID = '" + ViewState["FolderID"].ToString() + "' AND MESSAGEID in (" + lstrMessageIds + ") ";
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
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                cboMailFolder.DataSource = objDBHelper.FillDataTable("SELECT FOLDERID, FOLDERNAME FROM FOLDERS WHERE LOGINID = '" + strLoginID + "' AND ISDELETED = '0' AND FOLDERID != '" + Convert.ToString(ViewState["FolderID"]) + "'");
                cboMailFolder.DataValueField = "FOLDERID";
                cboMailFolder.DataTextField = "FOLDERNAME";
                cboMailFolder.DataBind();
                cboMailFolder.Items.Insert(0, new ListItem(Convert.ToString(ViewState["SelectFolder"]), "0"));
            }
            catch (Exception ExUpdateControls)
            {
                AccLogHandler.LogException(strTrialName, ExUpdateControls);
            }
            finally
            {
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Showreadreceipt
        Description : This Method is used to set read receipt
        Author : GOWRISHANKAR S
        Arguments : pintMessageId,  pstrIsRead, pstrReadReceiptRequired
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        private void ShowReadReceipt(int pintMessageId, string pstrIsRead, string pstrReadReceiptRequired)
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = null;
            DBHelper objDBHelperDT = null;
            IDbConnection dconMeeting = null;
            IDbTransaction dtrMeeting = null;
            DataTable ldtblMessage = new DataTable();
            //bool lblnSend = false;
            string lstrSendTo = string.Empty;
            int lintNewMessageId = 0;
            int lintAlreadyRead = 0;
            string lstrMsgSubject = string.Empty;
            string lstrMsgBody = string.Empty;
            lstrMsgSubject = ViewState["MsgReadReceipt"].ToString();
            lstrMsgBody = Convert.ToString(ViewState["MsgMailReadBy"]).Replace("%%1%%", strLoginID);
            string lstrUTCDateTime = string.Empty;
            string lstrMessageFlag = "0";
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            int lintAttachmentSerialNo = 0;
            string lstrFirstFileWithPath = string.Empty;
            string lstrSecondFileWithPath = string.Empty;
            string lstrBaseFilePath = string.Empty;
            string lstrAttachmentDirectory = string.Empty;
            string lstrAttachmentSubDirectory = string.Empty;
            string lstrToUserIds = string.Empty;
            string lstrCCUserIds = string.Empty;
            string lstrSystem = Convert.ToString(ViewState["RES_LBL_SYSTEM"]);
            CTAdmin objCTAdmin = new CTAdmin();
            try
            {
                lstrUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(strTrialName);
                objDBHelperDT = new DBHelper(strTrialName);
                dconMeeting = objDBHelper.GetConnObject();
                dtrMeeting = dconMeeting.BeginTransaction();

                if (ViewState["FROMPAGE"] != null && ViewState["FROMPAGE"].ToString() == "EPRO")
                    lstrMessageFlag = "1";
                lstrQuery = "SELECT COUNT(*) FROM FOLDERDETAILS  WHERE MESSAGEID='" + pintMessageId.ToString() + "' AND LOGINID = '" + strLoginID + "' AND ISREAD='r'";
                lintAlreadyRead = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMeeting));
                if (lintAlreadyRead <= 0)
                {
                    lstrQuery = "UPDATE FOLDERDETAILS SET ISREAD = 'r' WHERE MESSAGEID='" + pintMessageId.ToString() + "' AND LOGINID = '" + strLoginID + "'";
                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery, dtrMeeting);
                    if (pstrIsRead.ToUpper() == "N" && pstrReadReceiptRequired.ToUpper() == "T")
                    {
                        lstrQuery = "SELECT FROMLOGINID FROM FOLDERDETAILS  WHERE MESSAGEID='" + pintMessageId.ToString() + "' AND LOGINID = '" + strLoginID + "' AND ISREAD='r' AND FROMFOLDERID='1'";
                        lstrSendTo = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery, dtrMeeting));
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = "SELECT MESSAGEIDSEQ.NEXTVAL FROM DUAL";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = "SELECT NEXT VALUE FOR MESSAGEIDSEQ";
                        lintNewMessageId = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                        //intExeucteResult = objDBHelper.ExecuteNonQuery("{Call CREATEMESSAGES(?,?,?,?,?,?,?,?,?,?,?,?)}", objDraftParam);
                        lstrQuery = "INSERT INTO MESSAGES(MESSAGEID,DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,ISSMTPMESSAGE,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO) ";
                        lstrQuery = lstrQuery + "VALUES(" + lintNewMessageId.ToString() + ", ";
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110) ";
                        lstrQuery = lstrQuery + ", '" + lstrMsgSubject + "', '" + lstrMsgBody + "', 'n', 'n', '" + lstrSystem + "',  '', 0, '', 0, 0)";
                        intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMeeting);

                        lstrQuery = "INSERT  INTO FOLDERDETAILS (LOGINID,FOLDERID,FROMFOLDERID,MESSAGEID,TOLOGINID,FROMLOGINID,MESSAGESUBJECT,DATERECEIVED,DATESENT,ISREAD,READRECEIPTREQUIRED,ISNEWMESSAGE,ISDELETED,MESSAGEFLAG) VALUES('" + lstrSendTo + "','1','1','" + lintNewMessageId.ToString() + "','" + lstrSendTo + "','" + lstrSystem + "','" + lstrMsgSubject + "',";
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110),CONVERT(DATETIME,'" + lstrUTCDateTime + "',110)";
                        lstrQuery = lstrQuery + ",'n','n','n','0','" + lstrMessageFlag + "')";
                        intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMeeting);
                    }
                }
                #region "Showmessagedetails"
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = "SELECT TO_CHAR(DATESENT+(" + pdbltzdiff.ToString() + "/24),'dd-Mon-yyyy hh24:mi:ss') DATESENT ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = "SELECT Replace(CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff.ToString() + "*60),DATESENT),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff.ToString() + "*60),DATESENT),108) AS DATESENT ";
                    lstrQuery = lstrQuery + ",MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO FROM MESSAGES WHERE MESSAGEID = '" + hinhSelectedMessageId.Value + "'";
                    ldtblMessage = objDBHelperDT.FillDataTable(lstrQuery);
                    if (ldtblMessage.Rows.Count > 0)
                    {
                        lblDate.Text = ldtblMessage.Rows[0]["DATESENT"].ToString();
                        lblSubject.Text = ldtblMessage.Rows[0]["MESSAGESUBJECT"].ToString();
                        lblMessageDetailsTitle.Text = Convert.ToString(ViewState["SubjectLabel"]) + " : " + lblSubject.Text;
                        lblmsgbody.Text = ldtblMessage.Rows[0]["MESSAGEBODY"].ToString().Replace("**", "<br>").Replace("\n", "<br>");
                        lblFrom.Text = ldtblMessage.Rows[0]["FROMLOGINID"].ToString();

                        if (lblFrom.Text.Trim().ToUpper() == lstrSystem)
                        {
                            cmdReply.Visible = false;
                            cmdReplyAll.Visible = false;
                            cmdForward.Visible = false;
                        }

                        lkbAttachtext1.Text = ldtblMessage.Rows[0]["ATTACHMENTNAME1"].ToString();
                        lkbAttachtext2.Text = ldtblMessage.Rows[0]["ATTACHMENTNAME2"].ToString();
                        if ((lkbAttachtext1.Text != "") || (lkbAttachtext1.Text != "null") || (lkbAttachtext2.Text.Trim() != "") || (lkbAttachtext2.Text.Trim() != "null"))
                        {
                            lstrBaseFilePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                            lstrAttachmentDirectory = lstrBaseFilePath + strTrialName + "/" + "Mail/";
                            
                            //txtAID1.Value = ldtblMessage.Rows[0]["ATTACHMENTID1"].ToString();
                            lintAttachmentSerialNo = Convert.ToInt32(ldtblMessage.Rows[0]["ATTACHMENTSERIALNO"]);
                            lstrAttachmentSubDirectory = lstrAttachmentDirectory + lintAttachmentSerialNo.ToString() + "/";

                            lstrFirstFileWithPath = lstrAttachmentSubDirectory + lkbAttachtext1.Text.Trim();
                            lstrSecondFileWithPath = lstrAttachmentSubDirectory + lkbAttachtext2.Text.Trim();
                            if ((lkbAttachtext1.Text.Trim() != "") || (lkbAttachtext1.Text.Trim() != "null"))
                            {
                                lkbAttachtext1.Attributes.Add("onclick", "return popnew('../DownloadFile.aspx?FileAction=Save&FILENAME=" + Server.UrlEncode(lkbAttachtext1.Text.Trim()) + "&FilePath=" + Server.UrlEncode(lstrFirstFileWithPath) + "')");
                                if (lkbAttachtext1.Text == "null")
                                    lkbAttachtext1.Visible = false;
                            }
                            if ((lkbAttachtext2.Text.Trim() != "") || (lkbAttachtext2.Text.Trim() != "null"))
                            {
                                lkbAttachtext2.Attributes.Add("onclick", "return popnew('../DownloadFile.aspx?FileAction=Save&FILENAME=" + Server.UrlEncode(lkbAttachtext2.Text.Trim()) + "&FilePath=" + Server.UrlEncode(lstrSecondFileWithPath) + "')");
                                if (lkbAttachtext2.Text == "null")
                                    lkbAttachtext2.Visible = false;
                            }
                        }
                        else
                        {
                            lkbAttachtext1.Text = "";
                            lkbAttachtext2.Text = "";
                        }

                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = "SELECT XMLAGG(XMLELEMENT(e,TOLOGINID || ',')).EXTRACT('//text()').GetClobVal() TOLOGINID FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + pintMessageId.ToString() + "' AND TYPE='t'";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TOLOGINID] AS varchar)  FROM MESSAGERECIPIENTS T WHERE MESSAGEID = '" + pintMessageId.ToString() + "' AND TYPE='t'  FOR XML PATH('')),2,200000) AS SingleCol";
                        lstrToUserIds = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));
                        lblTo.Text = lstrToUserIds.Trim().TrimEnd(',');

                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = "SELECT XMLAGG(XMLELEMENT(e,TOLOGINID || ',')).EXTRACT('//text()').GetClobVal() TOLOGINID FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + pintMessageId.ToString() + "' AND TYPE='c'";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TOLOGINID] AS varchar)  FROM MESSAGERECIPIENTS T WHERE MESSAGEID = '" + pintMessageId.ToString() + "' AND TYPE='c'  FOR XML PATH('')),2,200000) AS SingleCol";
                        lstrCCUserIds = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));
                        lblCc.Text = lstrCCUserIds.Trim().TrimEnd(',');
                    }
                #endregion "Showmessagedetails"
                dtrMeeting.Commit();
            }
            catch (Exception ExShowReadReceipt)
            {
                if (dtrMeeting != null)
                {
                    dtrMeeting.Rollback();
                    dtrMeeting.Dispose();
                }
                AccLogHandler.LogException(strTrialName, ExShowReadReceipt);
            }
            finally
            {
                if (ldtblMessage!=null)
                    ldtblMessage.Dispose();
            }
        }

        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GetSentItemNames
Description : This Method is used to get the sent item names
Author : GOWRISHANKAR S
Arguments : pstrMessageId
Returns : string
--------------------------------------------------------------------------------------------------------------------------------
*/
        private string GetSentItemNames(string pstrMessageId)
        {
            DBHelper objDBHelper = null;
            IDbConnection dconGroup = null;
            IDataReader drdrGroup = null;
            string strSelectQuery = string.Empty;
            string strUsers = string.Empty;
            int lintUserCount = 0;
            string lstrToIds = string.Empty;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dconGroup = objDBHelper.GetConnObject();
                strSelectQuery = "SELECT TOLOGINID FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + pstrMessageId + "' AND TYPE='t'";
                drdrGroup = objDBHelper.ExecuteDataReader(strSelectQuery, dconGroup);
                while (drdrGroup.Read())
                {
                    if (lintUserCount < 3)
                    {
                        lstrToIds += Convert.ToString(drdrGroup["TOLOGINID"]);
                        lstrToIds += ",";
                    }
                    if (lintUserCount == 3)
                    {
                        if (lstrToIds.Length > 0)
                            lstrToIds = lstrToIds.Substring(0, lstrToIds.Length - 1);
                        lstrToIds += "...";
                    }

                    lintUserCount++;
                }
                lstrToIds = lstrToIds.TrimEnd(',');
                drdrGroup.Dispose();
                drdrGroup = null;
                dconGroup.Close();
                objDBHelper = null;
            }
            catch (Exception ExGetGroupInfo)
            {
                AccLogHandler.LogException(strTrialName, ExGetGroupInfo);
            }
            finally
            {
            }
            return lstrToIds;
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
        private void GetMailList(int pIntCurrentPage)
        {
            DataTable dtblMail = new DataTable();
            string strResourceDesc = string.Empty;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            int intStartNum = 0;
            int intEndNum = 0;
            string lstrSortExpression = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                CoreLibrary.Mail objMail = new CoreLibrary.Mail();
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                lstrSortExpression = Convert.ToString(ViewState["SortExpression"]).Trim();
                if (lstrSortExpression.Contains("FROMLOGINID"))
                {
                    if (Convert.ToString(ViewState["FromFolderId"]) != "2")
                        lstrSortExpression = Convert.ToString(ViewState["SortExpression"]);
                    else
                        lstrSortExpression = Convert.ToString(ViewState["SortExpression"]).Replace("FROMLOGINID", "TOLOGINID");
                }
                dtblMail = objMail.GetMailList(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), lstrSortExpression, intStartNum, intEndNum, ref intTotalRecords, Convert.ToString(ViewState["FROMPAGE"]), pdbltzdiff.ToString(), Convert.ToInt32(ViewState["FolderID"]), strLoginID);
                lblMailListHeading.Text = Convert.ToString(ViewState["lblHeading"]) + " (" + intTotalRecords.ToString() + ")";
                //lblMailsFound.Text =  ": " + intTotalRecords.ToString() + " " + Convert.ToString(ViewState["Messages"]);
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                objDBHelperSites = new DBHelper(strTrialName);
                dbgMailList.DataSource = dtblMail;
                dbgMailList.DataBind();
                if (dtblMail.Rows.Count == 0 || hinhSelectedMessageId.Value.Trim() == string.Empty)
                    pnlMessageDetail.Visible = false;
                else
                    pnlMessageDetail.Visible = true;
                if (hinhSelectedMessageId.Value != string.Empty)
                {
                    ShowReadReceipt(Convert.ToInt32(hinhSelectedMessageId.Value), Convert.ToString(ViewState["IsRead"]), Convert.ToString(ViewState["ReadReceiptRequired"]));
                }
            }
            catch (Exception ExGetUserList)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetUserList);
            }
            finally
            {
                dtblMail.Dispose();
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
            DisplaySortedData(GetSortExpression(dbgMailList, e));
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
            GetMailList(1);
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
            FilterMails();
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void lkbMoveTo_Click(object sender, EventArgs e)
        {
            MoveToFolder();
            FilterMails();
            cboMailFolder.SelectedIndex = -1;
        }

        protected void lkbCompose_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Mail/ComposeSendMail.aspx?FROMPAGETOADD=" + strFromPageToAddressBook + "&PageSelected=Mail");
        }

        protected void dbgMailList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lkbMsgFrom = (LinkButton)e.Row.Cells[2].FindControl("lkbMsgFrom");
                    LinkButton lkbSubject = (LinkButton)e.Row.Cells[3].FindControl("lkbSubject");
                    LinkButton lkbDateReceived = (LinkButton)e.Row.Cells[4].FindControl("lkbDateReceived");
                    if (Convert.ToString(ViewState["FromFolderId"]) != "2")
                    {
                        lkbMsgFrom.Text = Convert.ToString(ViewState["RES_LNK_FROM"]);
                        lkbDateReceived.Text = Convert.ToString(ViewState["RES_LBL_RECEIVEDON"]);
                    }
                    else
                    {
                        lkbMsgFrom.Text = Convert.ToString(ViewState["RES_LNK_TO"]);
                        lkbDateReceived.Text = Convert.ToString(ViewState["RES_LBL_SENTON"]);
                    }
                    lkbSubject.Text = Convert.ToString(ViewState["RES_LBL_SUBJECT"]);
                    TextBox txtMsgFrom = (TextBox)e.Row.Cells[2].FindControl("txtMsgFrom");
                    TextBox txtSubject = (TextBox)e.Row.Cells[3].FindControl("txtSubject");
                    txtMsgFrom.Text = Convert.ToString(ViewState["txtMsgFrom"]);
                    txtSubject.Text = Convert.ToString(ViewState["txtSubject"]);

                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgMailList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    if (ViewState["FROMPAGE"] != null && ViewState["FROMPAGE"].ToString() == "EPRO")
                        chkHeader.Visible = false;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    if (ViewState["FROMPAGE"] != null && ViewState["FROMPAGE"].ToString() == "EPRO")
                        chkSelect.Visible = false;
                    chkSelect.Attributes.Add("onclick", "javascript:return ChildClick('" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgMailList.ClientID + "')");
                    HiddenField hinhMessageId = (HiddenField)e.Row.Cells[1].FindControl("hinhMessageId");
                    HiddenField hinhReadReceiptRequired = (HiddenField)e.Row.Cells[1].FindControl("hinhReadReceiptRequired");
                    HiddenField hinhIsRead = (HiddenField)e.Row.Cells[1].FindControl("hinhIsRead");
                    HiddenField hinhFolderId = (HiddenField)e.Row.Cells[1].FindControl("hinhFolderId");
                    HiddenField hinhFromFolderId = (HiddenField)e.Row.Cells[1].FindControl("hinhFromFolderId");
                    HiddenField hinhIsNewMessage = (HiddenField)e.Row.Cells[1].FindControl("hinhIsNewMessage");
                    HyperLink lnkMessageSubject = (HyperLink)e.Row.Cells[3].FindControl("lnkMessageSubject");
                    Label lblFromLoginID = (Label)e.Row.Cells[2].FindControl("lblFromLoginID");
                    Label lblMsgReceivedDateTime = (Label)e.Row.Cells[4].FindControl("lblMsgReceivedDateTime");
                     
                    hinhMessageId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MESSAGEID"));
                    hinhReadReceiptRequired.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "READRECEIPTREQUIRED"));
                    hinhIsRead.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ISREAD"));
                    hinhFolderId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FOLDERID"));
                    hinhFromFolderId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FROMFOLDERID"));
                    hinhIsNewMessage.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ISNEWMESSAGE"));
                    lnkMessageSubject.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MESSAGESUBJECT"));
                    lnkMessageSubject.NavigateUrl = "FolderDetails.aspx?SelectedPage=Mail&IsRead=" + hinhIsRead.Value + "&ReadReceiptRequired=" + hinhReadReceiptRequired.Value + "&SelectedMessageId=" + hinhMessageId.Value + "&FromFolderId=" + hinhFolderId.Value;//FromFolderID replaced with FolderID
                    lblFromLoginID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FROMLOGINID"));
                    lblMsgReceivedDateTime.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MessageReceivedDateTime"));
                    if (hinhSelectedMessageId.Value.Trim() == string.Empty)
                    {
                        hinhSelectedMessageId.Value = hinhMessageId.Value;
                        lblFromLoginID.Font.Bold = false;
                        lblMsgReceivedDateTime.Font.Bold = false;
                        lnkMessageSubject.Font.Bold = false;
                        System.Web.UI.WebControls.Image imgread = new System.Web.UI.WebControls.Image();
                        imgread.ImageUrl = "~/Images/read.png";
                        e.Row.Cells[1].Controls.Add(imgread);
                    }
                    else
                    {
                        if (hinhIsRead.Value.Trim().ToUpper() == "R")
                        {
                            lblFromLoginID.Font.Bold = false;
                            lblMsgReceivedDateTime.Font.Bold = false;
                            lnkMessageSubject.Font.Bold = false;
                            System.Web.UI.WebControls.Image imgread = new System.Web.UI.WebControls.Image();
                            imgread.ImageUrl = "~/Images/read.png";
                            e.Row.Cells[1].Controls.Add(imgread);
                        }
                        else
                        {
                            lblFromLoginID.Font.Bold = true;
                            lblMsgReceivedDateTime.Font.Bold = true;
                            lnkMessageSubject.Font.Bold = true;
                            System.Web.UI.WebControls.Image imgread = new System.Web.UI.WebControls.Image();
                            imgread.ImageUrl = "~/Images/unread.png";
                            e.Row.Cells[1].Controls.Add(imgread);
                        }
                    }
                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "AttachmentSerialNo")) != "0")
                    {
                        System.Web.UI.WebControls.Image imgread = new System.Web.UI.WebControls.Image();
                        imgread.ImageUrl = "~/Images/Attch.png";
                        e.Row.Cells[1].Controls.Add(imgread);
                    }
                    if (hinhFromFolderIdToPass.Value.Trim() == string.Empty)
                        hinhFromFolderIdToPass.Value = hinhFromFolderId.Value;
                    if (Convert.ToString(ViewState["IsRead"]) == string.Empty)
                        ViewState["IsRead"] = hinhIsRead.Value;
                    if(Convert.ToString(ViewState["ReadReceiptRequired"])==string.Empty)
                        ViewState["ReadReceiptRequired"] = hinhReadReceiptRequired.Value;
                    if (hinhFolderId.Value == "2")
                    {
                        lblFromLoginID.Text = GetSentItemNames(hinhMessageId.Value);
                        e.Row.Cells[3].Wrap = true;
                    }
                }
            }
            catch (Exception ExdbgGroupListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgGroupListRowDataBound);
            }
            finally
            {
            }

        }

        protected void cmdReply_Click(object sender, EventArgs e)
        {
            string lstrSelectedMsgId=hinhSelectedMessageId.Value;
            Server.Transfer("ComposeSendMail.aspx?FROMPAGETOADD=" + strFromPageToAddressBook + "&Send=Reply&fromFolderID=" + Convert.ToString(ViewState["FromFolderId"]) + "&MsgId=" + lstrSelectedMsgId);
        }

        protected void cmdReplyAll_Click(object sender, EventArgs e)
        {
            string lstrSelectedMsgId = hinhSelectedMessageId.Value;
            Server.Transfer("ComposeSendMail.aspx?FROMPAGETOADD=" + strFromPageToAddressBook + "&Send=Replyall&fromFolderID=" + Convert.ToString(ViewState["FromFolderId"]) + "&MsgId=" + lstrSelectedMsgId);
        }

        protected void cmdForward_Click(object sender, EventArgs e)
        {
            string lstrSelectedMsgId = hinhSelectedMessageId.Value;
            Server.Transfer("ComposeSendMail.aspx?FROMPAGETOADD=" + strFromPageToAddressBook + "&Send=Fwd&fromFolderID=" + Convert.ToString(ViewState["FromFolderId"]) + "&MsgId=" + lstrSelectedMsgId);
        }

        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            DeleteMessages(false,hinhSelectedMessageId.Value);
            hinhSelectedMessageId.Value = string.Empty;
            FilterMails();
        }

        protected void cmdMoveTo_Click(object sender, EventArgs e)
        {
            MoveToFolder();
            FilterMails();
        }

        protected void cmdDeleteList_Click(object sender, EventArgs e)
        {
            DeleteMessages(true,"");
            hinhSelectedMessageId.Value = string.Empty;
            FilterMails();
        }

        protected void cmdCompose_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Mail/ComposeSendMail.aspx?PageSelected=Mail");
        }

        protected void cmdCheckMessages_Click(object sender, EventArgs e)
        {
            FilterMails();
        }

        protected void cboFolders_SelectedIndexChanged(object sender, EventArgs e)
        {
            string lstrSelectedMenuValue = cboFolders.SelectedValue.Trim();
            string strUrl = "FolderDetails.aspx?PageSelected=Mail&FromFolderID=" + lstrSelectedMenuValue;
            Response.Redirect(strUrl);
        }
    }
}