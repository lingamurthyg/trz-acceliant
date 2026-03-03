/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : NotesAttachments
File Name : Notes.aspx.cs
Type : Subject Interface 
Description : This page is used to Add/View notes based on Subject/Visit/Section/Field
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 02-May-2013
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
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;

namespace Acceliant.NotesAttachments
{
    public partial class Notes : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLockStatus = string.Empty;
        string strFromPage = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        double intTimeZoneDiff = 0;
        string strSubjectID = string.Empty;
        string strInitials = string.Empty;
        string strStatus = string.Empty;
        string strRowLockStatus = string.Empty;
        string strVisitStatus = string.Empty;
        string strVisitLockStatus = string.Empty;
        string strSectionLockStatus = string.Empty;
        string strFieldRowLockStatus = string.Empty;
        string strFreezeStatus = string.Empty;
        string strRowFreezeStatus = string.Empty;
        string strVisitFreezeStatus = string.Empty;
        string strSectionFreezeStatus = string.Empty;
        string strFieldRowFreezeStatus = string.Empty;
        public string strColor = string.Empty;
        public string strNotesMsg = string.Empty;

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
                if (Request.QueryString["LOCKSTATUS"] != null)
                    strLockStatus = Request.QueryString["LOCKSTATUS"].ToString();
                if (Request.QueryString["STATUS"] != null)
                    strStatus = Request.QueryString["STATUS"].ToString();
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
                if (Request.QueryString["NOTESFIELDID"] != null)
                    ViewState["NOTESFIELDID"] = Request.QueryString["NOTESFIELDID"];
                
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

                    GetNotesList(1);
                    ViewState["SortExpression"] = "TIMESTAMP DESC";
                    dbgNotesList.Attributes["SortExpression"] = "TIMESTAMP DESC,";
                }
                //cmdDelete.Attributes.Add("onclick", "javascript:return CheckSelect('" + lblStatusMsg.ClientID + "','" + ViewState["SELECTATLEASTONE"].ToString() + "','" + ViewState["SURETODEL"].ToString() + "')");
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
                Role objRole = new Role();
                pnlNotes.Visible = true;
                ViewState["LockFreezeOption"] = "1";
                #region "Gets Permission"                
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                
                dtblRole = new DataTable();
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2104,2119,2126");
                if (dtblRole.Rows.Count > 0)
                {
                    ViewState["NotesPermission"] = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["AddNotesPermission"] = dtblRole.Rows[1]["PERMISSION"].ToString();
                    ViewState["DeleteNotesPermission"] = dtblRole.Rows[2]["PERMISSION"].ToString();
                    if (ViewState["AddNotesPermission"].ToString() != "1")
                    {
                        pnlNotes.Visible = false;
                    }
                }
                #endregion "Gets Permission"

                #region "GetSubjectInfo"
                Subject objSubject = new Subject();
                dtblSubjects = new DataTable();
                dtblSubjects = objSubject.GetSubjectinfo(strTrialName, hinhCRFObjectID.Value);                
                if(dtblSubjects.Rows[0]["SUBJECTID"].ToString() != "")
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
                        if (strStatus == "T" || strLockStatus == "L" || strFreezeStatus =="Z")
                        {
                            pnlNotes.Visible = false;
                            ViewState["LockFreezeOption"] = "0";
                        }
                        break;
                    case "VISIT":
                        VisitManagement objVisit = new VisitManagement();
                        objVisit.GetVisitStatus(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, ref strVisitStatus);
                        if (strVisitStatus == VisitStatus.Cancelled.ToString())
                        {
                            lblStatusMsg.Text = "";
                            lblStatusMsg.Text = ViewState["CancelledVisitNotes"].ToString();
                            pnlNotes.Visible = false;
                        }
                        if (strLockStatus == "L" || strVisitLockStatus == "L" || strFreezeStatus == "Z" || strVisitFreezeStatus == "Z")
                        {
                            pnlNotes.Visible = false;
                            ViewState["LockFreezeOption"] = "0";
                        }
                        break;
                    case "SECTION":
                        if (strLockStatus == "L" || strVisitLockStatus == "L" || strSectionLockStatus == "L" || strFreezeStatus == "Z" || strVisitFreezeStatus == "Z" || strSectionFreezeStatus == "Z")
                        {
                            pnlNotes.Visible = false;
                            ViewState["LockFreezeOption"] = "0";
                        }                        
                        break;
                    case "FIELD":
                        if (strLockStatus == "L" || strVisitLockStatus == "L" || strSectionLockStatus == "L" || strFieldRowLockStatus == "L" || strFreezeStatus == "Z" || strVisitFreezeStatus == "Z" || strSectionFreezeStatus == "Z" || strFieldRowFreezeStatus == "Z")
                        {
                            pnlNotes.Visible = false;
                            ViewState["LockFreezeOption"] = "0";
                        }
                        break;
                    case "ROW":
                        if (strLockStatus == "L" || strVisitLockStatus == "L" || strSectionLockStatus == "L" || strFieldRowLockStatus == "L" || strFreezeStatus == "Z" || strVisitFreezeStatus == "Z" || strSectionFreezeStatus == "Z" || strFieldRowFreezeStatus == "Z")
                        {
                            pnlNotes.Visible = false;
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
                string[] strarrResourceId = new string[15];
                strarrResourceId[0] = "RES_LBL_NOTES";
                strarrResourceId[1] = "RES_BTN_SUBJECTID";
                strarrResourceId[2] = "RES_LBL_INITIALS";
                strarrResourceId[3] = "RES_LBL_QUERYHIST_USR";
                strarrResourceId[4] = "RES_LBL_DATEANDTIME";
                strarrResourceId[5] = "RES_LBL_COMMENTS";
                strarrResourceId[6] = "RES_BTN_ENTERNOTE_ADDNOTE";
                strarrResourceId[7] = "RES_BTN_SUBMIT";
                strarrResourceId[8] = "RES_LBL_CANCEL";
                strarrResourceId[9] = "RES_RETFORMNOTES_PAGE_MSG";
                strarrResourceId[10] = "RES_RETVISNOTES_ALRT_ADDNOTESFAIL";
                strarrResourceId[11] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[12] = "RES_MSG_ENTERNOTE_ALRT_INPNOTE";
                strarrResourceId[13] = "RES_LBL_REASONEXCEEDS1000CHARS";
                strarrResourceId[14] = "RES_MSG_DELETENOTE";
                //strarrResourceId[14] = "RES_MSG_PLZSELECTONEITEM";
                //strarrResourceId[15] = "RES_MSG_DELSELECTEDITEMSCONFIRMATION";
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblTitle.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " -";
                lblSubjectID.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + ":";
                lblInitials.Text = "| " + dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + ":";
                ViewState["UserName"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["Date"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + " ( " + strTimeZone + " )";
                ViewState["Description"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblResonHeading.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdSubmit.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();                
                ViewState["EmptyDataText"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["CancelledVisitNotes"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                vsumMessage.HeaderText = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[12]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblSubjectIDVal.Text = strSubjectID;
                lblInitailsVal.Text = strInitials;
                strNotesMsg = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                //ViewState["SELECTATLEASTONE"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                //ViewState["SURETODEL"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
            }
            finally
            {
                if(dtblResources!=null)
                    dtblResources.Dispose();                
            }
        }
        private void GetNotesList(int pintCurrPage)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblNotesList = null;         
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT NOTEID, A.CRFOBJECTID,A.NOTES,A.LOGINID,B.FIRSTNAME,B.LASTNAME,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("TO_CHAR((TIMESTAMP + " + intTimeZoneDiff + "/24), 'DD-MON-YYYY HH24:MI:SS') TSTAMP");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("REPLACE(CONVERT(VARCHAR, DATEADD(mi,(" + intTimeZoneDiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(VARCHAR, DATEADD(mi,(" + intTimeZoneDiff + "*60),TIMESTAMP),108) AS TSTAMP ");
                }
                switch (strFromPage)
                {
                    case "SUBJECT":                        
                        strQuery.Append(" FROM FORMNOTES A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID ='" + hinhCRFObjectID.Value + "'");
                        break;
                    case "VISIT":                        
                        strQuery.Append(" ,A.VISITID FROM VISITNOTES A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID = ");
                        strQuery.Append("'" + hinhCRFObjectID.Value + "'");
                        strQuery.Append(" AND VISITID = ");
                        strQuery.Append("'" + hinhVisitID.Value + "' ");
                        
                        break;
                    case "SECTION":                        
                        strQuery.Append(" ,A.VISITID,A.SECTIONID FROM SECTIONNOTES A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID = ");
                        strQuery.Append("'" + hinhCRFObjectID.Value + "'");
                        strQuery.Append(" AND VISITID = ");
                        strQuery.Append("'" + hinhVisitID.Value + "' ");
                        strQuery.Append(" AND SECTIONID = ");
                        strQuery.Append("'" + hinhSectionID.Value + "' ");
                        strQuery.Append(" AND PRIORITY = 'S'");
                        break;
                    case "FIELD":
                        if (hinhFieldID.Value != "")
                        {
                            if (Convert.ToInt32(hinhRowID.Value) == 0)
                            {
                                strQuery.Append(" ,A.VISITID, A.SECTIONID,A.FIELDID FROM FIELDNOTES A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID = ");
                                strQuery.Append("'" + hinhCRFObjectID.Value + "'");
                                strQuery.Append(" AND VISITID = ");
                                strQuery.Append("'" + hinhVisitID.Value + "' ");
                                strQuery.Append(" AND SECTIONID = ");
                                strQuery.Append("'" + hinhSectionID.Value + "' ");
                                strQuery.Append(" AND FIELDID = ");
                                strQuery.Append("'" + hinhFieldID.Value + "'");
                                strQuery.Append(" AND PRIORITY IS NULL");
                            }
                            else
                            {
                                strQuery.Append(" ,A.VISITID, A.SECTIONID,A.FIELDID,A.MR_ROWID FROM MRFIELDNOTES A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID = ");
                                strQuery.Append("'" + hinhCRFObjectID.Value + "'");
                                strQuery.Append(" AND VISITID = ");
                                strQuery.Append("'" + hinhVisitID.Value + "' ");
                                strQuery.Append(" AND SECTIONID = ");
                                strQuery.Append("'" + hinhSectionID.Value + "' ");
                                strQuery.Append(" AND FIELDID = ");
                                strQuery.Append("'" + hinhFieldID.Value + "'");
                                strQuery.Append(" AND MR_ROWID = ");
                                strQuery.Append("'" + hinhRowID.Value + "'");
                                strQuery.Append(" AND PRIORITY IS NULL");
                            }
                        }
                        break;
                    case "ROW":                          
                            strQuery.Append(" ,A.VISITID, A.SECTIONID,A.MR_ROWID FROM MRROWNOTES A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID = ");
                            strQuery.Append("'" + hinhCRFObjectID.Value + "'");
                            strQuery.Append(" AND VISITID = ");
                            strQuery.Append("'" + hinhVisitID.Value + "' ");
                            strQuery.Append(" AND SECTIONID = ");
                            strQuery.Append("'" + hinhSectionID.Value + "' ");
                            strQuery.Append(" AND MR_ROWID = ");
                            strQuery.Append("'" + hinhRowID.Value + "'");
                            strQuery.Append(" AND PRIORITY IS NULL");
                        break;
                }
                strQuery.Append(" ORDER BY TIMESTAMP DESC");
                dtblNotesList = new DataTable();
                dtblNotesList = objDBHelper.FillDataTable(strQuery.ToString());
                dbgNotesList.EmptyDataText = Convert.ToString(ViewState["EmptyDataText"]);
                if (Convert.ToString(ViewState["NOTESFIELDID"]) != string.Empty)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), Guid.NewGuid().ToString(), "SetNotesImage('" + Convert.ToString(ViewState["NOTESFIELDID"]) + "'," + dtblNotesList.Rows.Count.ToString() + ");", true);
                }
                if (strFromPage == "SECTION")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), Guid.NewGuid().ToString(), "SetSectionNotesImage(" + dtblNotesList.Rows.Count.ToString() + ");", true);
                }
                dbgNotesList.DataSource = dtblNotesList;
                dbgNotesList.DataBind();
                if (Convert.ToString(ViewState["LockFreezeOption"]) == "0")
                    dbgNotesList.Columns[3].Visible = false;
            }
            catch (Exception ExGetNotesList)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetNotesList);
            }
            finally
            {
                if(dtblNotesList !=null)
                    dtblNotesList.Dispose();            
            }
        }
        protected void dbgNotesList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblUserName = (Label)e.Row.Cells[0].FindControl("lblUserName");
                    Label lblDateTime = (Label)e.Row.Cells[1].FindControl("lblDateTime");
                    Label lblDesc = (Label)e.Row.Cells[2].FindControl("lblDesc");

                    lblUserName.Text = Convert.ToString(ViewState["UserName"]);
                    lblDateTime.Text = Convert.ToString(ViewState["Date"]);
                    lblDesc.Text = Convert.ToString(ViewState["Description"]);                    
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    
                    Label lblLoginID = (Label)e.Row.Cells[0].FindControl("lblLoginID");
                    Label lblDate = (Label)e.Row.Cells[1].FindControl("lblDate");
                    Label lblDescription = (Label)e.Row.Cells[2].FindControl("lblDescription");
                    ImageButton imgDelete = (ImageButton)e.Row.Cells[3].FindControl("imgDelete");
                    HiddenField hinhNoteId = (HiddenField)e.Row.Cells[3].FindControl("hinhNoteId");
                    hinhNoteId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOTEID"));                    
                    lblLoginID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME"));
                    lblDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TSTAMP"));                    
                    lblDescription.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOTES"));
                    imgDelete.ImageUrl = "../Images/delete.png";
                    if (Convert.ToString(ViewState["DeleteNotesPermission"]) == "1")
                        imgDelete.Visible = true;
                    else
                        imgDelete.Visible = false;
                    if(Convert.ToString(ViewState["LockFreezeOption"]) == "0")
                        imgDelete.Visible = false;
                }
            }
            catch (Exception ExNotesLog)
            {
                AccLogHandler.LogPageException(strTrialName, ExNotesLog);
            }
            finally
            {
            }
        }
        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            bool blnAddNotes = AddNotes();
            if (blnAddNotes != true)
            {
                LogInErrorMessage();
            }
            GetNotesList(1);
            txtResonValue.Text = "";
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteNote
        Description : This Method is used to delete Note
        Author : GOWRISHANKAR S
        Arguments : string pstrNoteID
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool DeleteNote(string pstrNoteID)
        {
            string lstrNoteIds = string.Empty;
            bool lblnResult = false;
            try
            {
                DBNotesAttachments objDBNotesAttachments = new DBNotesAttachments();
                txtResonValue.Text = txtResonValue.Text.Replace("'", "''");
                lblnResult = objDBNotesAttachments.DeleteNote(strTrialName, strLoginID, strLanguage, strFromPage, pstrNoteID, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, hinhRowID.Value,"Desktop");
                GetNotesList(1);
                txtResonValue.Text = string.Empty;
            }
            catch(Exception ExDeleteNotes)
            {
                AccLogHandler.LogPageException(strTrialName, ExDeleteNotes);  
            }
            return lblnResult;
        }
        private bool AddNotes()
        {
            string strDate = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconNotes = null;
            IDbTransaction dtrNotes = null;     
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strDescription = string.Empty;
            string strVersionID = string.Empty;
            string strValue = string.Empty;
            string strComments = string.Empty;
            bool blnResult = false;
            string lstrSeqQuery = string.Empty;
            int lintNoteID = 0;
            try
            {
                txtResonValue.Text = txtResonValue.Text.Replace("'", "''");

                strQuery.Length = 0;
                strQuery.Append("SELECT VERSIONID FROM DEPLOYEDFORMDTLS");
                objDBHelper = new DBHelper(strTrialName);
                strVersionID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));

                strValue = txtResonValue.Text;

                #region "Insert Notes"
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSeqQuery = "SELECT {0}.NEXTVAL FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSeqQuery = "SELECT NEXT VALUE FOR {0}";
                
                switch (strFromPage)
                {
                    case "SUBJECT":
                        lstrSeqQuery = string.Format(lstrSeqQuery, "FORMNOTESEQ");
                        lintNoteID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSeqQuery));
                        strDescription = "RES_LBL_ECRFNOTES";
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO FORMNOTES(NOTEID, CRFOBJECTID, NOTES, LOGINID, TIMESTAMP) VALUES(");

                        strQuery.Append("'" + lintNoteID.ToString() + "',");                        
                        strQuery.Append("'" + hinhCRFObjectID.Value + "',");                        
                        break;
                    case "VISIT":
                        lstrSeqQuery = string.Format(lstrSeqQuery, "VISITNOTESEQ");
                        lintNoteID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSeqQuery));
                        strDescription = "RES_LBL_VISITNOTES";
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO VISITNOTES(NOTEID, CRFOBJECTID, VISITID, NOTES,LOGINID,TIMESTAMP) VALUES(");
                        strQuery.Append("'" + lintNoteID.ToString() + "',");                        
                        strQuery.Append("'" + hinhCRFObjectID.Value + "',");
                        strQuery.Append("'" + hinhVisitID.Value + "',");                        
                        break;
                    case "SECTION":
                        lstrSeqQuery = string.Format(lstrSeqQuery, "SECTIONNOTESEQ");
                        lintNoteID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSeqQuery));
                        strDescription = "RES_LBL_SECNOTES";
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO SECTIONNOTES(NOTEID, CRFOBJECTID, VISITID,SECTIONID, NOTES,LOGINID,TIMESTAMP) VALUES(");
                        strQuery.Append("'" + lintNoteID.ToString() + "',");                        
                        strQuery.Append("'" + hinhCRFObjectID.Value + "',");
                        strQuery.Append("'" + hinhVisitID.Value + "',");
                        strQuery.Append("'" + hinhSectionID.Value + "',");                        
                        break;
                    case "FIELD":
                        if (hinhFieldID.Value != "")
                        {
                            strDescription = "RES_LBL_FIELDNOTES";
                            if (Convert.ToInt32(hinhRowID.Value) == 0)
                            {
                                lstrSeqQuery = string.Format(lstrSeqQuery, "FIELDNOTESEQ");
                                lintNoteID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSeqQuery));
                                strQuery.Length = 0;
                                strQuery.Append("INSERT INTO FIELDNOTES(NOTEID, CRFOBJECTID, VISITID, SECTIONID, FIELDID, NOTES,LOGINID,TIMESTAMP) VALUES(");
                                strQuery.Append("'" + lintNoteID.ToString() + "',");                        
                                strQuery.Append("'" + hinhCRFObjectID.Value + "',");
                                strQuery.Append("'" + hinhVisitID.Value + "',");
                                strQuery.Append("'" + hinhSectionID.Value + "',");
                                strQuery.Append("'" + hinhFieldID.Value + "',");
                            }
                            else
                            {
                                lstrSeqQuery = string.Format(lstrSeqQuery, "MRFIELDNOTESEQ");
                                lintNoteID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSeqQuery));
                                strQuery.Length = 0;
                                strQuery.Append("INSERT INTO MRFIELDNOTES(NOTEID, CRFOBJECTID, VISITID, SECTIONID, FIELDID,MR_ROWID, NOTES,LOGINID,TIMESTAMP) VALUES(");
                                strQuery.Append("'" + lintNoteID.ToString() + "',");                        
                                strQuery.Append("'" + hinhCRFObjectID.Value + "',");
                                strQuery.Append("'" + hinhVisitID.Value + "',");
                                strQuery.Append("'" + hinhSectionID.Value + "',");
                                strQuery.Append("'" + hinhFieldID.Value + "',");
                                strQuery.Append("'" + hinhRowID.Value + "',");
                            }
                        }
                        break;
                    case "ROW":
                        lstrSeqQuery = string.Format(lstrSeqQuery, "MRROWNOTESEQ");
                        lintNoteID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSeqQuery));
                        strDescription = "RES_LBL_ROWNOTES";
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO MRROWNOTES(NOTEID, CRFOBJECTID, VISITID, SECTIONID,MR_ROWID, NOTES,LOGINID,TIMESTAMP) VALUES(");
                        strQuery.Append("'" + lintNoteID.ToString() + "',");                        
                        strQuery.Append("'" + hinhCRFObjectID.Value + "',");
                        strQuery.Append("'" + hinhVisitID.Value + "',");
                        strQuery.Append("'" + hinhSectionID.Value + "',");
                        strQuery.Append("'" + hinhRowID.Value + "',");                        
                        break;
                }               
                #endregion "Insert Notes"

                strQuery.Append("'" + txtResonValue.Text + "',");
                strQuery.Append("'" + strLoginID + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append("convert(datetime,'" + strUTCDateTime + "') ");
                strQuery.Append(")");

                dconNotes = objDBHelper.GetConnObject();
                dtrNotes = dconNotes.BeginTransaction();                
                int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrNotes);
                AuditTrails objAuditTrial = new AuditTrails();
                objAuditTrial.LogCRFAuditTrails(strTrialName, strLanguage, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, hinhRowID.Value, strVersionID, strLoginID, "A", "DeskTop", strValue, "", strDescription, strComments, objDBHelper, dtrNotes);
                dtrNotes.Commit();
                blnResult= true;
            }
            catch (Exception ExAddNotes)
            {
                blnResult = false;
                if(dtrNotes!=null)
                    dtrNotes.Rollback();
                AccLogHandler.LogPageException(strTrialName, ExAddNotes);                
            }
            finally
            {
                if(objDBHelper!=null)
                    dtrNotes.Dispose();
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;                
            }
            return blnResult;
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
                        strDescriptions = "RES_LBL_FAILEDFORMNOTES";
                        objEventNotiFier.LogNonCRFMessage(strTrialName, "Form Notes", "F", strLoginID, strUTCDateTime, "Form Notes Added", "", strDescriptions, QueueName.AuditLogQueue);
                        break;
                    case "VISIT":
                        strDescriptions = "RES_LBL_FAILEDVISITNOTES";
                        objEventNotiFier.LogNonCRFMessage(strTrialName, "Visit Notes", "F", strLoginID, strUTCDateTime, "Visit Notes Added", "", strDescriptions, QueueName.AuditLogQueue);
                        break;
                    case "SECTION":
                        strDescriptions = "RES_LBL_FAILEDSECTIONNOTES";
                        objEventNotiFier.LogNonCRFMessage(strTrialName, "Section Notes", "F", strLoginID, strUTCDateTime, "Section Notes Added", "", strDescriptions, QueueName.AuditLogQueue);
                        break;
                    case "FIELD":
                        strDescriptions = "RES_LBL_FAILEDFIELDNOTES";
                        objEventNotiFier.LogNonCRFMessage(strTrialName, "Field Notes", "F", strLoginID, strUTCDateTime, "Field Notes Added", "", strDescriptions, QueueName.AuditLogQueue);
                        break;
                    case "ROW":
                        strDescriptions = "RES_LBL_FAILEDROWNOTES";
                        objEventNotiFier.LogNonCRFMessage(strTrialName, "Row Notes", "F", strLoginID, strUTCDateTime, "Row Notes Added", "", strDescriptions, QueueName.AuditLogQueue);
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

        protected void dbgNotesList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteNote")
            {
                DeleteNote(e.CommandArgument.ToString());
            }
        }

    }
}