/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : NotesAttachments
File Name : Attachments.aspx.cs
Type : Subject Interface 
Description : This page is used to Add/View attachments based on Subject/Visit/Section/Field
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 06-May-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.IO;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;

namespace Acceliant.NotesAttachments
{
    public partial class Attachments : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLockStatus = string.Empty;
        string strFreezeStatus = string.Empty;
        string strFromPage = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        double intTimeZoneDiff = 0;
        string strSubjectID = string.Empty;
        string strInitials = string.Empty;
        string strDocName = string.Empty;
        string FileExt = string.Empty;
        string strStatus = string.Empty;        
        string strVisitStatus = string.Empty;
        string strVisitLockStatus = string.Empty;
        string strVisitFreezeStatus = string.Empty;
        string strSectionLockStatus = string.Empty;
        string strSectionFreezeStatus = string.Empty;
        string strFieldRowLockStatus = string.Empty;
        string strFieldRowFreezeStatus = string.Empty;
        public string strColor = string.Empty;
        public string strAttachmentMsg = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToString(Session["LoginID"]) == string.Empty && Convert.ToString(Session["TrialName"]) == string.Empty)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), Guid.NewGuid().ToString(), "window.parent.location.href='../Portal/SessionExpiry.aspx';", true);
                    return;
                }
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strTimeZone = Session["USERTIMEZONE"].ToString();
                intTimeZoneDiff = Convert.ToDouble(Session["TimeDiffGMT"]);

                if (Request.QueryString["CRFOBJECTID"] != null)
                    hinhCRFObjectID.Value = Request.QueryString["CRFOBJECTID"].ToString();
                if (Request.QueryString["STATUS"] != null)
                    strStatus = Request.QueryString["STATUS"].ToString();
                if (Request.QueryString["LOCKSTATUS"] != null)
                    strLockStatus = Request.QueryString["LOCKSTATUS"].ToString();
                if (Request.QueryString["FREEZESTATUS"] != null)
                    strFreezeStatus = Request.QueryString["FREEZESTATUS"].ToString();
                if (Request.QueryString["FROMPAGE"] != null)
                    strFromPage = Request.QueryString["FROMPAGE"].ToString().ToUpper();                
                if (Request.QueryString["VISITID"] != null)
                    hinhVisitID.Value = Request.QueryString["VISITID"].ToString();
                if (Request.QueryString["SECTIONID"] != null)
                    hinhSectionID.Value = Request.QueryString["SECTIONID"].ToString();                
                if (Request.QueryString["VISITLOCKSTATUS"] != null)
                    strVisitLockStatus = Request.QueryString["VISITLOCKSTATUS"].ToString();
                if (Request.QueryString["VISITFREEZESTATUS"] != null)
                    strVisitFreezeStatus = Request.QueryString["VISITFREEZESTATUS"].ToString();
                if (Request.QueryString["SECTIONLOCKSTATUS"] != null)
                    strSectionLockStatus = Request.QueryString["SECTIONLOCKSTATUS"].ToString();
                if (Request.QueryString["SECTIONFREEZESTATUS"] != null)
                    strSectionFreezeStatus = Request.QueryString["SECTIONFREEZESTATUS"].ToString();                
                if (Request.QueryString["FIELDID"] != null)
                    hinhFieldID.Value = Request.QueryString["FIELDID"].ToString();
                if (Request.QueryString["ROWID"] != null)
                    hinhRowID.Value = Request.QueryString["ROWID"].ToString();
                if (Request.QueryString["ATTACHFIELDID"] != null)
                    ViewState["ATTACHFIELDID"] = Request.QueryString["ATTACHFIELDID"];
                Localization();
                GetPermissions();
                lblSubjectIDVal.Text = strSubjectID;
                lblInitailsVal.Text = strInitials;
                if (!IsPostBack)
                {
                    CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    bool blnStatus = false;
                    blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                    if (!blnStatus)
                    {
                        Session["TranID"] = "CTP004";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                        return;
                    }
                    GetAttachmentList(1);
                    ViewState["SortExpression"] = "TIMESTAMP DESC";
                    dbgAttachmentsList.Attributes["SortExpression"] = "TIMESTAMP DESC,";
                }
                
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogPageException(strTrialName, ExPageLoad);
            }
        }
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            DataTable dtblSubjects = null;
            int intRoleId = 0;            
            try
            {
                ViewState["LockFreezeOption"] = "1";
                #region "Gets Permission"
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = new DataTable();
                Role objRole = new Role();
                
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2120,2127");

                if (dtblRole.Rows.Count > 0)
                {
                    ViewState["AttachmentsPermission"] = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["DeletePermission"] = dtblRole.Rows[1]["PERMISSION"].ToString();
                    if (ViewState["AttachmentsPermission"].ToString() == "0")
                    {
                        pnlAttachments.Visible = false;
                    }
                }
                #endregion "Gets Permission"

                #region "GetSubjectInfo"
                Subject objSubject = new Subject();
                dtblSubjects = new DataTable();
                dtblSubjects = objSubject.GetSubjectinfo(strTrialName, hinhCRFObjectID.Value);
                if (dtblSubjects.Rows[0]["SUBJECTID"].ToString() != "")
                {
                    strSubjectID = dtblSubjects.Rows[0]["SUBJECTID"].ToString();
                }
                else
                {
                    strSubjectID = dtblSubjects.Rows[0]["SCREENINGID"].ToString();
                }
                strInitials = dtblSubjects.Rows[0]["SUBJECTINITIALS"].ToString();
                #endregion "GetSubjectInfo"

                #region "Get FieldLockStatus and RowLockStatus"
                if (strFromPage == "FIELD" || strFromPage == "ROW")
                {
                    LockUnLock objLockUnLock = new LockUnLock();
                    objLockUnLock.GetLockUnLockStatus(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, hinhRowID.Value, ref strFieldRowLockStatus);
                    FreezeUnFreeze objFreezeUnFreeze = new FreezeUnFreeze();
                    objFreezeUnFreeze.GetFreezeUnFreezeStatus(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, hinhRowID.Value, ref strFieldRowFreezeStatus);
                }
                #endregion "Get FieldLockStatus and RowLockStatus"

                #region "Enable based on Condition"
                switch (strFromPage)
                {
                    case "SUBJECT":
                        if (strStatus == "T" || strLockStatus == "L" ||strFreezeStatus =="Z")
                        {
                            pnlAttachments.Visible = false;
                            ViewState["LockFreezeOption"] = "0";
                        }
                        break;
                    case "VISIT":
                        VisitManagement objVisit = new VisitManagement();
                        objVisit.GetVisitStatus(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, ref strVisitStatus);
                        if (strVisitStatus == VisitStatus.Cancelled.ToString())
                        {
                            lblStatusMsg.Text = "";
                            lblStatusMsg.Text = ViewState["CancelledVisitMsg"].ToString();
                            pnlAttachments.Visible = false;
                        }
                        if (strFreezeStatus == "Z" || strVisitFreezeStatus == "Z")
                        {
                            pnlAttachments.Visible = false;
                            ViewState["LockFreezeOption"] = "0";
                        }

                        if (strLockStatus == "L" || strVisitLockStatus == "L")
                        {
                            pnlAttachments.Visible = false;
                            ViewState["LockFreezeOption"] = "0";
                        }
                        break;
                    case "SECTION":
                        if (strLockStatus == "L" || strVisitLockStatus == "L" || strSectionLockStatus == "L" || strFreezeStatus == "Z" || strVisitFreezeStatus == "Z" || strSectionFreezeStatus == "Z")
                        {
                            pnlAttachments.Visible = false;
                            ViewState["LockFreezeOption"] = "0";
                        }                        
                        break;
                    case "FIELD":
                        if (strLockStatus == "L" || strVisitLockStatus == "L" || strSectionLockStatus == "L" || strFieldRowLockStatus == "L" || strFreezeStatus == "Z" || strVisitFreezeStatus == "Z" || strSectionFreezeStatus == "Z" || strFieldRowFreezeStatus =="Z")
                        {
                            pnlAttachments.Visible = false;
                            ViewState["LockFreezeOption"] = "0";
                        }                        
                        break;
                    case "ROW":
                        if (strLockStatus == "L" || strVisitLockStatus == "L" || strSectionLockStatus == "L" || strFieldRowLockStatus == "L" || strFreezeStatus == "Z" || strVisitFreezeStatus == "Z" || strSectionFreezeStatus == "Z" || strFieldRowFreezeStatus == "Z")
                        {
                            pnlAttachments.Visible = false;
                            ViewState["LockFreezeOption"] = "0";
                        }                        
                        break;
                }
                
                #endregion "Enable based on Condition"
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if(dtblRole!=null)
                    dtblRole.Dispose();
                if (dtblSubjects != null)
                    dtblSubjects.Dispose();
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[18];
                strarrResourceId[0] = "RES_RTRVISATTCHMNT_ALRT_ATTACHMENT";
                strarrResourceId[1] = "RES_BTN_SUBJECTID";
                strarrResourceId[2] = "RES_LBL_INITIALS";
                strarrResourceId[3] = "RES_LBL_QUERYHIST_USR";
                strarrResourceId[4] = "RES_RTRVISATTCHMNT_UPLOADDTTIM";
                strarrResourceId[5] = "RES_RTRVISATTCHMNT_FILNM";
                strarrResourceId[6] = "RES_LBL_COMMENTS";
                strarrResourceId[7] = "RES_BTN_SUBMIT";
                strarrResourceId[8] = "RES_LBL_CANCEL";
                strarrResourceId[9] = "RES_RETVISNOTES_ATCHMNNOTAVAIL";
                strarrResourceId[10] = "RES_RTRVISATTCHMNT_VWDWN";
                strarrResourceId[11] = "RES_MSG_FAILEDUPLOADINGATTACHMENT";
                strarrResourceId[12] = "RES_SUBMONTR_ALRT_ENTERREASON";
                strarrResourceId[13] = "RES_LBL_REASONEXCEEDS1000CHARS";
                strarrResourceId[14] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[15] = "RES_LBL_FILEATTACH";
                strarrResourceId[16] = "RES_RTRVISATTCHMNT_ALRT_ADDFILEFAIL";
                strarrResourceId[17] = "RES_MSG_DELETEATTACHMENT";
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblTitle.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " -";
                lblSubjectID.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + ":";
                lblInitials.Text = "| " + dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + ":";
                ViewState["UserName"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["Date"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + " ( " + strTimeZone + " )";
                ViewState["FileName"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblFile.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["Description"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblResonHeading.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdSubmit.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                
                ViewState["EmptyDataText"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["ViewDownLoad"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblSubjectIDVal.Text = strSubjectID;
                lblInitailsVal.Text = strInitials;
                ViewState["UploadError"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[12]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                vsumMessage.HeaderText = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["FileAttachError"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["CancelledVisitMsg"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString(); ;
                strAttachmentMsg = dtblResources.Rows[17]["RESOURCEVALUE"].ToString(); 
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
            }
        }
        private void GetAttachmentList(int pintCurrPage)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblAttachmentsList = null;          
            try
            {              
                dtblAttachmentsList = new DataTable();       
                Subject objSubject = new Subject();
                dtblAttachmentsList = objSubject.GetAttachmentList(strTrialName, strFromPage, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, hinhRowID.Value, Convert.ToString(intTimeZoneDiff));   
                dbgAttachmentsList.EmptyDataText = Convert.ToString(ViewState["EmptyDataText"]);
                if (Convert.ToString(ViewState["ATTACHFIELDID"]) != string.Empty)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), Guid.NewGuid().ToString(), "SetAttachImage('" + Convert.ToString(ViewState["ATTACHFIELDID"]) + "'," + dtblAttachmentsList.Rows.Count.ToString() + ");", true);
                }
                if (strFromPage == "SECTION")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), Guid.NewGuid().ToString(), "SetSectionAttachImage(" + dtblAttachmentsList.Rows.Count.ToString() + ");", true);
                }
                dbgAttachmentsList.DataSource = dtblAttachmentsList;
                dbgAttachmentsList.DataBind();
                if (Convert.ToString(ViewState["LockFreezeOption"]) == "0")
                    dbgAttachmentsList.Columns[5].Visible = false;
            }
            catch (Exception ExGetAttachmentsList)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetAttachmentsList);
            }
            finally
            {
                if(dtblAttachmentsList!=null)
                    dtblAttachmentsList.Dispose();                
            }
        }
        protected void dbgAttachmentsList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strDirBasePath = string.Empty;            
            string strFileNames = string.Empty;
            try
            {
                CTAdmin objAdmin = new CTAdmin();
                strDirBasePath = objAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strDirBasePath = strDirBasePath + strTrialName + "\\CTForms\\UPLOAD\\";
                hinhDirPath.Value = strDirBasePath;
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblUserName = (Label)e.Row.Cells[0].FindControl("lblUserName");
                    Label lblDateTime = (Label)e.Row.Cells[1].FindControl("lblDateTime");
                    Label lblFile = (Label)e.Row.Cells[2].FindControl("lblFile");
                    Label lblDownLoad = (Label)e.Row.Cells[3].FindControl("lblDownLoad");
                    Label lblDesc = (Label)e.Row.Cells[4].FindControl("lblDesc");

                    lblUserName.Text = Convert.ToString(ViewState["UserName"]);
                    lblDateTime.Text = Convert.ToString(ViewState["Date"]);
                    lblFile.Text = Convert.ToString(ViewState["FileName"]);
                    lblDownLoad.Text = Convert.ToString(ViewState["ViewDownLoad"]);
                    lblDesc.Text = Convert.ToString(ViewState["Description"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblLoginID = (Label)e.Row.Cells[0].FindControl("lblLoginID");
                    Label lblDate = (Label)e.Row.Cells[1].FindControl("lblDate");
                    Label lblFileName = (Label)e.Row.Cells[2].FindControl("lblFileName");
                    HyperLink lnkViewDownloads = (HyperLink)e.Row.Cells[3].FindControl("lnkViewDownloads");
                    HiddenField hinhFileNamewithPath = (HiddenField)e.Row.Cells[3].FindControl("hinhFileNamewithPath");
                    
                    Label lblDescription = (Label)e.Row.Cells[4].FindControl("lblDescription");
                    ImageButton imgDelete = (ImageButton)e.Row.Cells[5].FindControl("imgDelete");
                    lblLoginID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME"));
                    lblDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TSTAMP"));
                    lblFileName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ATTACHMENTFILENAME"));                    
                    if (lblFileName.Text != "")
                    {
                        strDocName = System.IO.Path.GetFileNameWithoutExtension(lblFileName.Text);
                        FileExt = System.IO.Path.GetExtension(lblFileName.Text);
                        lnkViewDownloads.Text = strDocName + "_" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DOCID")) + FileExt;
                        lnkViewDownloads.Text = Convert.ToString(ViewState["ViewDownLoad"]);
                        string strFileName = hinhDirPath.Value + strDocName + "_" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DOCID")) + FileExt; ;
                        hinhFileNamewithPath.Value = strFileName;
                        lnkViewDownloads.NavigateUrl = "~/DownloadFile.aspx?FilePath=" + Server.UrlEncode(strFileName);
                    }
                    lblDescription.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ATTACHMENTNAME"));
                    imgDelete.ImageUrl = "../Images/delete.png";
                    if (Convert.ToString(ViewState["DeletePermission"]) == "1")
                        imgDelete.Visible = true;
                    else
                        imgDelete.Visible = false;
                    if (Convert.ToString(ViewState["LockFreezeOption"]) == "0")
                        imgDelete.Visible = false;
                }
            }
            catch (Exception ExAttachmentsLog)
            {
                AccLogHandler.LogPageException(strTrialName, ExAttachmentsLog);
            }
            finally
            {               
            }
        }
        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                string lstrVersionID = string.Empty;
                string lstrStatusMessage = string.Empty;
                string strError = string.Empty;
                StringBuilder strQuery = new StringBuilder();
                bool blnResult = true;

                DBHelper objDBHelper = new DBHelper(strTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT VERSIONID FROM DEPLOYEDFORMDTLS");
                lstrVersionID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));

                blnResult = UploadFile(ref strError);
                Subject objSubject = new Subject();
                bool blnAddAttachments = objSubject.AddAttachment(strTrialName, strLanguage, strLoginID, strFromPage, lstrVersionID, hinhCRFObjectID.Value,
                                                           hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, hinhRowID.Value, hinhFileName.Value,
                                                           "DeskTop", txtResonValue.Text, hinhDocID.Value, blnResult, strError, ref lstrStatusMessage);
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = lstrStatusMessage;
                if (!blnResult)
                    lblStatusMsg.Visible = true;
                if (blnAddAttachments != true)
                    LogInErrorMessage();               
                GetAttachmentList(1);
                txtResonValue.Text = "";
            }
            catch (Exception ExAddAttachments)
            {               
                AccLogHandler.LogPageException(strTrialName, ExAddAttachments);
            }
        }
       
        private bool UploadFile(ref string strError)
        {
            string lstrError = string.Empty;
            string strFileName = string.Empty;
            string strDirBasePath = string.Empty;
            string strFileNametoUpload = string.Empty;
            string strDocIdTimeStamp = string.Empty;            
            DateTime dtTemp = DateTime.UtcNow;
            bool blnUpload = true;
            try
            {
                strFileName = System.IO.Path.GetFileName(fuFileUpload.PostedFile.FileName);
                if (strFileName == "")
                {
                   
                    strError = "1";
                    blnUpload = false;
                }
                if (blnUpload == true)
                {
                    strDocName = System.IO.Path.GetFileNameWithoutExtension(strFileName);
                    FileExt = System.IO.Path.GetExtension(strFileName);
                    CTAdmin objAdmin = new CTAdmin();
                    strDirBasePath = objAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                    strDirBasePath = strDirBasePath + strTrialName + "\\CTForms\\UPLOAD\\";
                    hinhFileName.Value = strFileName;

                    strDocIdTimeStamp = dtTemp.Year.ToString() + dtTemp.Month.ToString() + dtTemp.Day.ToString();
                    strDocIdTimeStamp = strDocIdTimeStamp + dtTemp.Hour.ToString() + dtTemp.Minute.ToString() + dtTemp.Second.ToString() + dtTemp.Millisecond.ToString();
                    hinhDocID.Value = strDocIdTimeStamp;
                    strFileNametoUpload = strDocName + "_" + strDocIdTimeStamp + FileExt;
                    fuFileUpload.SaveAs(strDirBasePath + @"\" + strFileNametoUpload);
                    blnUpload = true;
                }
            }
            catch (Exception ExUploadFile)
            {
                strError = "2";
                blnUpload = false;
                AccLogHandler.LogPageException(strTrialName, ExUploadFile);
            }
            finally
            {
            }
            return blnUpload;
        }
        private void LogInErrorMessage()
        {
            string strDescriptions = string.Empty;
            try
            {
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                EventNotifier objEventNotiFier = new EventNotifier();
                switch (strFromPage)
                {
                    case "SUBJECT":
                        strDescriptions = "RES_LBL_FAILEDFORMATTACH";
                        objEventNotiFier.LogNonCRFMessage(strTrialName, "Form Attachments", "F", strLoginID, strUTCDateTime, "Form Attachments Added", "", strDescriptions, QueueName.AuditLogQueue);
                        break;
                    case "VISIT":
                        strDescriptions = "RES_LBL_FAILEDVISITATTACH";
                        objEventNotiFier.LogNonCRFMessage(strTrialName, "Visit Attachments", "F", strLoginID, strUTCDateTime, "Visit Attachments Added", "", strDescriptions, QueueName.AuditLogQueue);
                        break;
                    case "SECTION":
                        strDescriptions = "RES_LBL_FAILEDSECTIONATTACH";
                        objEventNotiFier.LogNonCRFMessage(strTrialName, "Section Attachments", "F", strLoginID, strUTCDateTime, "Section Attachments Added", "", strDescriptions, QueueName.AuditLogQueue);
                        break;
                    case "FIELD":
                        strDescriptions = "RES_LBL_FAILEDFIELDATTACH";
                        objEventNotiFier.LogNonCRFMessage(strTrialName, "Field Attachments", "F", strLoginID, strUTCDateTime, "Field Attachments Added", "", strDescriptions, QueueName.AuditLogQueue);
                        break;
                    case "ROW":
                        strDescriptions = "RES_LBL_FAILEDROWATTACH";
                        objEventNotiFier.LogNonCRFMessage(strTrialName, "Row Attachments", "F", strLoginID, strUTCDateTime, "Row Attachments Added", "", strDescriptions, QueueName.AuditLogQueue);
                        break;
                } 
            }
            catch (Exception ExLogInAuditTrials)
            {
                AccLogHandler.LogPageException(strTrialName, ExLogInAuditTrials);
            }
            finally
            {                
            }
        }
        public enum VisitStatus
        {
            Cancelled = 1,
            Incomplete = 2,
            Submitted = 3
        }

        protected void dbgAttachmentsList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteAttachment")
            {
                GridViewRow row = (GridViewRow)(((ImageButton)e.CommandSource).NamingContainer);
                HiddenField hinhFileNamewithPath = (HiddenField)row.FindControl("hinhFileNamewithPath");
                DeleteAttachment(e.CommandArgument.ToString(), hinhFileNamewithPath.Value.Trim());
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteAttachment
        Description : This Method is used to delete attachment
        Author : GOWRISHANKAR S
        Arguments : string pstrNoteID, string pstrFileNamewithPath
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool DeleteAttachment(string pstrNoteID, string pstrFileNamewithPath)
        {
            string lstrNoteIds = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            string lstrVersionID=string.Empty;
            bool lblnResult = false;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT VERSIONID FROM DEPLOYEDFORMDTLS");
                lstrVersionID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));

                Subject objSubject = new Subject();
                txtResonValue.Text = txtResonValue.Text.Replace("'", "''");
                lblnResult = objSubject.DeleteAttachment(strTrialName, strLoginID, strLanguage, lstrVersionID, strFromPage, pstrFileNamewithPath, pstrNoteID, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, hinhRowID.Value, "Desktop");             
                GetAttachmentList(1);
                txtResonValue.Text = string.Empty;
            }
            catch (Exception ExDeleteNotes)
            {
                AccLogHandler.LogPageException(strTrialName, ExDeleteNotes);
            }
            return lblnResult;
        }
    }
}