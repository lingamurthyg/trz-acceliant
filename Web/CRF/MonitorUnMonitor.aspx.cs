/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : MonitorUnMonitor.aspx.cs
Type : Subject Interface 
Description : This page is used to Monitor/UnMonitor based on Section/Field
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 03-Jun-2013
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

namespace Acceliant.CRF
{
    public partial class MonitorUnMonitor : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strFormLockStatus = string.Empty;
        string strFromPage = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        double intTimeZoneDiff = 0;
        string strCRFObjectID = string.Empty;        
        string strMonitorStatus = string.Empty;        
        string strVisitID = string.Empty;
        string strSectionID = string.Empty;
        string strFieldID = string.Empty;
        string strRowID = string.Empty;
        string strSectionMonitorStatus = string.Empty;
        string strSectionLockStatus = string.Empty;
        string strFieldRowLockStatus = string.Empty;
        string strSectionFreezeStatus = string.Empty;
        string strFieldRowFreezeStatus = string.Empty;
        public string strColor = string.Empty;
        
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
                    strCRFObjectID = Request.QueryString["CRFOBJECTID"].ToString(); 
                if (Request.QueryString["FROMPAGE"] != null)
                    strFromPage = Request.QueryString["FROMPAGE"].ToString().ToUpper();
                if (Request.QueryString["SECTIONLOCKSTATUS"] != null)
                    strSectionLockStatus = Request.QueryString["SECTIONLOCKSTATUS"].ToString();
                if (Request.QueryString["VISITID"] != null)
                    strVisitID = Request.QueryString["VISITID"].ToString();
                if (Request.QueryString["SECTIONID"] != null)
                    strSectionID = Request.QueryString["SECTIONID"].ToString();
                if (Request.QueryString["FIELDID"] != null)
                    strFieldID = Request.QueryString["FIELDID"].ToString();
                if (Request.QueryString["ROWID"] != null)
                    strRowID = Request.QueryString["ROWID"].ToString();                

                hinhClose.Value = "0";
                GetPermissions();
                GetMonitorStatus();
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

                    Localization();
                    GetAuditList(1);
                }
                cmdMonitor.Attributes.Add("onclick","javascript:return Validate('" + strFromPage + "','" + strMonitorStatus + "','" +chkStatus.ClientID+ "')");
                cmdUnMonitor.Attributes.Add("onclick", "javascript:return Validate('" + strFromPage + "','" + strMonitorStatus + "','" + chkStatus.ClientID + "')");
                cmdCancel.Attributes.Add("onclick", "javascript:return fnCancel();");
                if (strFieldRowLockStatus == "L" || strFieldRowFreezeStatus == "Z")
                    pnlMonitorUnMonitor.Visible = false;
            }
             catch (Exception ExPageLoad)
             {
                 AccLogHandler.LogException(strTrialName, ExPageLoad);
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
                #region "Gets Permission"
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = new DataTable();
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2121");
                if (dtblRole.Rows.Count > 0)
                {
                    ViewState["AddMonitorNotes"] = dtblRole.Rows[0]["PERMISSION"].ToString();
                    if (ViewState["AddMonitorNotes"].ToString() != "1")
                    {
                        pnlMonitorUnMonitor.Visible = false;
                    }
                }
                #endregion "Gets Permission"
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (dtblRole != null)
                    dtblRole.Dispose();
                if (dtblSubjects != null)
                    dtblSubjects.Dispose();
            }
        }
        private void GetMonitorStatus()
        {
            try
            {
                Subject objSubject = new Subject();
                objSubject.GetMonitorStatus(strFromPage,strTrialName, strCRFObjectID, strVisitID, strSectionID, strFieldID, strRowID,ref strSectionMonitorStatus, ref strMonitorStatus);

                if(strFromPage != "SECTION")
                {
                    LockUnLock objLockUnLock = new LockUnLock();
                    objLockUnLock.GetLockUnLockStatus(strTrialName, strCRFObjectID, strVisitID, strSectionID, strFieldID, strRowID, ref strFieldRowLockStatus);
                    FreezeUnFreeze objFreezeUnFreeze = new FreezeUnFreeze();
                    objFreezeUnFreeze.GetFreezeUnFreezeStatus(strTrialName, strCRFObjectID, strVisitID, strSectionID, strFieldID, strRowID, ref strFieldRowFreezeStatus);
                }
            }
            catch (Exception ExGetMonitorStatus)
            {
                AccLogHandler.LogException(strTrialName, ExGetMonitorStatus);
            }
            finally
            {                
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[47];
                strarrResourceId[0] = "RES_MSG_MONUNMON";
                strarrResourceId[1] = "RES_SUBMONTR_PAGE_MSG_MNTR";
                strarrResourceId[2] = "RES_SUBMONTR_PAGE_MSG_UNMNTR";
                strarrResourceId[3] = "RES_SUBMONTR_SEC_MNTRD";
                strarrResourceId[4] = "RES_SUBMONTR_SEC_NOTMONTRD";
                strarrResourceId[5] = "RES_SUBMONTR_SEC_UNMNTRD";
                strarrResourceId[6] = "RES_SUBMONTR_SEC_NOTUNMONTRD";
                strarrResourceId[7] = "RES_SHWUNSCHCRTINFO_REASON";
                strarrResourceId[8] = "RES_SUBMONTR_PAGE_TITLE_I";
                strarrResourceId[9] = "RES_SUBMONTR_PAGE_TITLE_II";
                strarrResourceId[10] = "RES_FLDMONTR_MNTR";
                strarrResourceId[11] = "RES_FLDMONTR_UNMNTR";
                strarrResourceId[12] = "RES_SUBMONTR_FLD_MNTRD";
                strarrResourceId[13] = "RES_SUBMONTR_FLD_NOTMONTRD";
                strarrResourceId[14] = "RES_SUBMONTR_FLD_UNMNTRD";
                strarrResourceId[15] = "RES_SUBMONTR_FLD_NOTUNMNTRD";
                strarrResourceId[16] = "RES_SUBMONTR_ROW_MNTRD";
                strarrResourceId[17] = "RES_SUBMONTR_ROW_NOTMONTRD";
                strarrResourceId[18] = "RES_SUBMONTR_ROW_UNMNTRD";
                strarrResourceId[19] = "RES_SUBMONTR_ROW_NOTUNMNTRD";
                strarrResourceId[20] = "RES_ROWMONTR_MNTR";
                strarrResourceId[21] = "RES_ROWMONTR_UNMNTR";
                strarrResourceId[22] = "RES_LBL_QUERYHIST_USR";
                strarrResourceId[23] = "RES_LBL_DATEANDTIME";
                strarrResourceId[24] = "RES_LBL_QUERYHIST_ACTION";
                strarrResourceId[25] = "RES_LBL_CANCEL";
                strarrResourceId[26] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[27] = "RES_MSG_SECMON";
                strarrResourceId[28] = "RES_SUBMONTR_ALRT_ENTERREASON";
                strarrResourceId[29] = "RES_LBL_REASONEXCEEDS1000CHARS";
                strarrResourceId[30] = "RES_MSG_LOCKMON";
                strarrResourceId[31] = "RES_MSG_LOCKMONROW";
                strarrResourceId[32] = "RES_SUBMONTR_ALRT_SECMONTR_I";
                strarrResourceId[33] = "RES_SUBMONTR_ALRT_SECMONTR_II";
                strarrResourceId[34] = "RES_SUBMONTR_ALRT_SECUNMONTR_I";
                strarrResourceId[35] = "RES_SUBMONTR_ALRT_SECUNMONTR_II";
                strarrResourceId[36] = "RES_SUBMONTR_ALRT_FLDMONTR_I";
                strarrResourceId[37] = "RES_SUBMONTR_ALRT_FLDMONTR_II";
                strarrResourceId[38] = "RES_SUBMONTR_ALRT_FLDUNMONTR_I";
                strarrResourceId[39] = "RES_SUBMONTR_ALRT_FLDUNMONTR_II";
                strarrResourceId[40] = "RES_SUBMONTR_ALRT_ROWMONTR_I";
                strarrResourceId[41] = "RES_SUBMONTR_ALRT_ROWMONTR_II";
                strarrResourceId[42] = "RES_SUBMONTR_ALRT_ROWUNMONTR_I";
                strarrResourceId[43] = "RES_SUBMONTR_ALRT_ROWUNMONTR_II";
                strarrResourceId[44] = "RES_RETFORMNOTES_PAGE_MSG";
                strarrResourceId[45] = "RES_MSG_FRZMON";
                strarrResourceId[46] = "RES_MSG_FRZMONROW";
                
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                if (strMonitorStatus != "M")
                {
                    lblTitle.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    switch (strFromPage)
                    {
                        case "SECTION":
                            lblMsg.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                            chkStatus.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                            lblCheckStatus.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                            hinhConfirmMsg.Value = dtblResources.Rows[32]["RESOURCEVALUE"].ToString() + "\n" + dtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                            break;
                        case "FIELD":
                            lblMsg.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                            chkStatus.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                            lblCheckStatus.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                            hinhConfirmMsg.Value = dtblResources.Rows[36]["RESOURCEVALUE"].ToString() + "\n" + dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                            break;
                        case "ROW":
                                lblMsg.Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                                chkStatus.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                                lblCheckStatus.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                                hinhConfirmMsg.Value = dtblResources.Rows[40]["RESOURCEVALUE"].ToString() + "\n" + dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                                break;
                    }
                    cmdMonitor.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    cmdUnMonitor.Visible = false;
                    txtResonValue.Text = "I have Monitored this section.";
                }
                else
                {
                    lblTitle.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    cmdUnMonitor.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    cmdMonitor.Visible = false;
                    txtResonValue.Text = "I have UnMonitored this section.";
                    switch (strFromPage)
                    {
                        case "SECTION":
                            lblMsg.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                            chkStatus.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                            lblCheckStatus.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                            hinhConfirmMsg.Value = dtblResources.Rows[34]["RESOURCEVALUE"].ToString() + "\n" + dtblResources.Rows[35]["RESOURCEVALUE"].ToString();
                            break;
                        case "FIELD":
                            lblMsg.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                            chkStatus.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                            lblCheckStatus.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                            hinhConfirmMsg.Value = dtblResources.Rows[38]["RESOURCEVALUE"].ToString() + "\n" + dtblResources.Rows[39]["RESOURCEVALUE"].ToString();
                            break;
                        case "ROW":
                            lblMsg.Text = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                            chkStatus.Text = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                            lblCheckStatus.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                            hinhConfirmMsg.Value = dtblResources.Rows[42]["RESOURCEVALUE"].ToString() + "\n" + dtblResources.Rows[43]["RESOURCEVALUE"].ToString();
                            break;
                    }                    
                }
                ViewState["UserName"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["Date"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString() + " ( " + strTimeZone + " )";
                ViewState["Action"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                ViewState["Reason"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblResonHeading.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                vsumMessage.HeaderText = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                ViewState["SectionMonitorError"] = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                ViewState["EnterReason"] = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                ViewState["Reason1000Chars"] = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                ViewState["LockError"] = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                ViewState["RowLockError"] = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                ViewState["EmptyDataText"] = dtblResources.Rows[44]["RESOURCEVALUE"].ToString();
                ViewState["FreezeError"] = dtblResources.Rows[45]["RESOURCEVALUE"].ToString();
                ViewState["RowFreezeError"] = dtblResources.Rows[46]["RESOURCEVALUE"].ToString();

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
        private void GetAuditList(int pintCurrPage)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblAuditList = null;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT A.FIRSTNAME,A.LASTNAME, B.LOGINID,B.NOTES, ");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("TO_CHAR((TIMESTAMP + " + intTimeZoneDiff + "/24), 'DD-MON-YYYY HH24:MI:SS') TSTAMP");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("REPLACE(CONVERT(VARCHAR, DATEADD(mi,(" + intTimeZoneDiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(VARCHAR, DATEADD(mi,(" + intTimeZoneDiff + "*60),TIMESTAMP),108) AS TSTAMP");
                }
                strQuery.Append(" FROM CTUSER A, ");
                switch (strFromPage)
                {
                    case "SECTION":
                        strQuery.Append(" SECTIONNOTES B WHERE A.LOGINID = B.LOGINID AND ");
                        strQuery.Append(" B.CRFOBJECTID = '"+strCRFObjectID+"' AND");
                        strQuery.Append(" B.VISITID = '"+ strVisitID +"' AND ");
                        strQuery.Append(" B.SECTIONID = '"+strSectionID +"' AND"); 
                        break;
                    case "FIELD":
                        if (strFieldID != "")
                        {
                            if (Convert.ToInt32(strRowID) == 0)
                            {
                                strQuery.Append(" FIELDNOTES B WHERE A.LOGINID = B.LOGINID AND ");
                                strQuery.Append(" B.CRFOBJECTID = '" + strCRFObjectID + "' AND");
                                strQuery.Append(" B.VISITID = '" + strVisitID + "' AND ");
                                strQuery.Append(" B.SECTIONID = '" + strSectionID + "' AND");
                                strQuery.Append(" B.FIELDID = '" + strFieldID + "' AND");
                            }
                            else
                            {
                                strQuery.Append(" MRFIELDNOTES B WHERE A.LOGINID = B.LOGINID AND ");
                                strQuery.Append(" B.CRFOBJECTID = '" + strCRFObjectID + "' AND");
                                strQuery.Append(" B.VISITID = '" + strVisitID + "' AND ");
                                strQuery.Append(" B.SECTIONID = '" + strSectionID + "' AND");
                                strQuery.Append(" B.FIELDID = '" + strFieldID + "' AND");
                                strQuery.Append(" B.MR_ROWID = '" + strRowID + "' AND");
                            }
                        }
                        break;
                    case "ROW":
                        strQuery.Append(" MRROWNOTES B WHERE A.LOGINID = B.LOGINID AND ");
                        strQuery.Append(" B.CRFOBJECTID = '" + strCRFObjectID + "' AND");
                        strQuery.Append(" B.VISITID = '" + strVisitID + "' AND ");
                        strQuery.Append(" B.SECTIONID = '" + strSectionID + "' AND");
                        strQuery.Append(" B.MR_ROWID = '" + strRowID + "' AND");
                        break;
                }               
                strQuery.Append(" PRIORITY IN('M','N') ORDER BY B.TIMESTAMP DESC");
                DBHelper objDBHelper = new DBHelper(strTrialName);
                dtblAuditList = objDBHelper.FillDataTable(strQuery.ToString());
                dbgMonitorList.EmptyDataText = Convert.ToString(ViewState["EmptyDataText"]);
                dbgMonitorList.DataSource = dtblAuditList;
                dbgMonitorList.DataBind();
            }
            catch (Exception ExGetAuditList)
            {
                AccLogHandler.LogException(strTrialName, ExGetAuditList);
            }
            finally
            {
                if(dtblAuditList !=null)
                    dtblAuditList.Dispose();
            }
        }
        protected void dbgMonitorList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string[] strarrNotes = null;
            string strMonList = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {                   

                    Label lblUserName = (Label)e.Row.Cells[0].FindControl("lblUserName");
                    Label lblHeaderAction = (Label)e.Row.Cells[1].FindControl("lblHeaderAction");
                    Label lblHeaderDate = (Label)e.Row.Cells[2].FindControl("lblHeaderDate");
                    Label lblHeaderReason = (Label)e.Row.Cells[3].FindControl("lblHeaderReason");
                   
                    lblUserName.Text = Convert.ToString(ViewState["UserName"]);
                    lblHeaderAction.Text = Convert.ToString(ViewState["Action"]);
                    lblHeaderDate.Text = Convert.ToString(ViewState["Date"]);
                    lblHeaderReason.Text = Convert.ToString(ViewState["Reason"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblLoginID = (Label)e.Row.Cells[0].FindControl("lblLoginID");
                    Label lblAction = (Label)e.Row.Cells[1].FindControl("lblAction");
                    Label lblDate = (Label)e.Row.Cells[2].FindControl("lblDate");
                    Label lblReason = (Label)e.Row.Cells[3].FindControl("lblReason");
                    
                    lblLoginID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME"));
                    lblDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TSTAMP"));
                    strMonList = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOTES"));
                    strMonList = strMonList.Replace("$#%$", "~");
                    strarrNotes = strMonList.Split('~');
                    lblAction.Text = strarrNotes[0];
                    lblReason.Text = strarrNotes[1];
                }
            }
            catch (Exception ExMonitor)
            {
                AccLogHandler.LogException(strTrialName, ExMonitor);
            }
            finally
            {
                strarrNotes = null;
            }
        }
        protected void cmdMonitor_Click(object sender, EventArgs e)
        {
            bool blnUpdateMonitor = UpdateMonitorStatus("M");
            if (blnUpdateMonitor == true)
            {
                pnlMonitorUnMonitor.Visible = false;
                GetAuditList(1);
                txtResonValue.Text = "";
                hinhClose.Value = "1";
                hinhCRFObjectID.Value = strCRFObjectID;
                hinhVisitID.Value = strVisitID;
                hinhSectionID.Value = strSectionID;
            }
        }
        protected void cmdUnMonitor_Click(object sender, EventArgs e)
        {
            bool blnUpdateUnMonitor = UpdateMonitorStatus("N");
            if (blnUpdateUnMonitor == true)
            {
                pnlMonitorUnMonitor.Visible = false;
                GetAuditList(1);
                txtResonValue.Text = "";
                hinhClose.Value = "1";
                hinhCRFObjectID.Value = strCRFObjectID;
                hinhVisitID.Value = strVisitID;
                hinhSectionID.Value = strSectionID;
            }
        }
        private bool UpdateMonitorStatus(string pstrStatus)
        {
            StringBuilder strQuery = new StringBuilder();            
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strDescription = string.Empty;
            string strVersionID = string.Empty;
            string strValue = string.Empty;
            string strComments = string.Empty;
            string strMonNotes = string.Empty;
            DataTable dtblTableName = null;
            bool blnResult = false;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            try
            {
                lblStatusMsg.Text = "";
                txtResonValue.Text = txtResonValue.Text.Replace("'", "''");
                strComments = txtResonValue.Text;

                if (txtResonValue.Text == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["EnterReason"].ToString();
                    blnResult = false;
                    return blnResult;
                }

                if (txtResonValue.Text.Length > 1000)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["Reason1000Chars"].ToString();
                    blnResult = false;
                    return blnResult;
                }
                                           

                if (chkStatus.Checked == true)
                {
                    if (pstrStatus == "M")
                    {
                        strDescription = "RES_LBL_MONITORED";
                        strMonNotes = "Monitored$#%$"+strComments;
                    }
                    else
                    {
                        strDescription = "RES_LBL_UNMONITORED";
                        strMonNotes = "Un-Monitored$#%$"+strComments;
                    }
                }
                else
                {
                    if (pstrStatus == "M")
                    {
                        strDescription = "RES_LBL_CRFPRNTPREVW_NOTSMONTR";
                        strMonNotes = "Monitoring Notes$#%$"+ strComments;
                    }
                    else
                    {
                        strDescription = "RES_LBL_UNMONITORINGNOTES";
                        strMonNotes = "Un-Monitoring Notes$#%$" + strComments;
                    }
                }

                strQuery.Length = 0;
                strQuery.Append("SELECT VERSIONID FROM DEPLOYEDFORMDTLS");
                objDBHelper = new DBHelper(strTrialName);                
                strVersionID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                dtblTableName = new DataTable();
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                AuditTrails objAuditTrial = new AuditTrails();
                NotifyGroup objNotifyGroup = new NotifyGroup();
                switch (strFromPage)
                {
                    case "SECTION":
                        if (strSectionLockStatus == "L")
                        {
                            lblStatusMsg.Text = "";
                            lblStatusMsg.Text = ViewState["LockError"].ToString();
                            blnResult = false;
                            return blnResult;
                        }
                        if (chkStatus.Checked == true)
                        {
                            strQuery.Length = 0;
                            strQuery.Append("UPDATE CRFVISITSECTIONS SET MONITORSTATUS = '" + pstrStatus + "' WHERE CRFOBJECTID='" + strCRFObjectID + "'");
                            strQuery.Append(" AND VISITID='" + strVisitID + "'");
                            strQuery.Append(" AND SECTIONID='" + strSectionID + "'");
                            int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        }
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO SECTIONNOTES(CRFOBJECTID,VISITID,SECTIONID,TIMESTAMP,NOTES,PRIORITY,LOGINID) VALUES(");
                        strQuery.Append(" '"+ strCRFObjectID +"',");
                        strQuery.Append(" '" + strVisitID + "',");
                        strQuery.Append(" '" + strSectionID + "',");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "')");
                        strQuery.Append(" ,'" + strMonNotes + "',");
                        strQuery.Append(" '" + pstrStatus + "','" + strLoginID + "'");
                        strQuery.Append(" )");
                        int intResult1 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                        if (pstrStatus == "M")
                        {
                            objNotifyGroup.NotifyGroupSection(strSectionID, strVisitID, strCRFObjectID, "", pstrStatus, strTrialName);
                        }
                        break;
                    case "FIELD":
                        if (strSectionMonitorStatus == "M")
                        {
                            lblStatusMsg.Text = "";
                            lblStatusMsg.Text = ViewState["SectionMonitorError"].ToString();
                            return false;
                        }
                        if (strFieldID != "")
                        {
                            if (strSectionLockStatus == "L")
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["LockError"].ToString();
                                blnResult =  false;
                            }
                            if (Convert.ToInt32(strRowID) == 0)
                            {
                                if (chkStatus.Checked == true)
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append("SELECT COUNT(*) FROM FIELDMONITOR WHERE CRFOBJECTID='" + strCRFObjectID + "' AND VISITID='" + strVisitID + "' AND SECTIONID='" + strSectionID + "' AND FIELDID='" + strFieldID + "'");
                                    int intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                                    if (intCount > 0)
                                    {
                                        strQuery.Length = 0;
                                        strQuery.Append("UPDATE FIELDMONITOR SET MONITORSTATUS = '" + pstrStatus + "' WHERE ");
                                        strQuery.Append("CRFOBJECTID ='" + strCRFObjectID + "' AND ");
                                        strQuery.Append("VISITID ='" + strVisitID + "' AND ");
                                        strQuery.Append("SECTIONID ='" + strSectionID + "' AND ");
                                        strQuery.Append("FIELDID ='" + strFieldID + "'");
                                    }
                                    else
                                    {
                                        strQuery.Length = 0;
                                        strQuery.Append("INSERT INTO FIELDMONITOR(CRFOBJECTID,VISITID,SECTIONID,FIELDID,MONITORSTATUS)VALUES(");
                                        strQuery.Append("'" + strCRFObjectID + "',");
                                        strQuery.Append("'" + strVisitID + "',");
                                        strQuery.Append("'" + strSectionID + "',");
                                        strQuery.Append("'" + strFieldID + "',");
                                        strQuery.Append("'" + pstrStatus + "')");
                                    }
                                    int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                                }

                                strQuery.Length = 0;
                                strQuery.Append("INSERT INTO FIELDNOTES(CRFOBJECTID, VISITID, SECTIONID, FIELDID, NOTES,LOGINID,TIMESTAMP,PRIORITY) VALUES(");
                                strQuery.Append("'" + strCRFObjectID + "',");
                                strQuery.Append("'" + strVisitID + "',");
                                strQuery.Append("'" + strSectionID + "',");
                                strQuery.Append("'" + strFieldID + "',");
                                strQuery.Append("'" + strMonNotes + "',");
                                strQuery.Append("'" + strLoginID + "',");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ");
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    strQuery.Append("convert(datetime,'" + strUTCDateTime + "') ");
                                strQuery.Append(",'" + pstrStatus + "' )");
                                int intResult2 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                            }
                            else
                            {                                
                                if (chkStatus.Checked == true)
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append("SELECT COUNT(*) FROM MRFIELDMONITOR WHERE CRFOBJECTID='" + strCRFObjectID + "' AND VISITID='" + strVisitID + "' AND SECTIONID='" + strSectionID + "' AND FIELDID='" + strFieldID + "' AND MR_ROWID ='" + strRowID + "'");
                                    int intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));

                                    if (intCount > 0)
                                    {
                                        strQuery.Length = 0;
                                        strQuery.Append("UPDATE MRFIELDMONITOR SET MONITORSTATUS = '" + pstrStatus + "' WHERE ");
                                        strQuery.Append("CRFOBJECTID ='" + strCRFObjectID + "' AND ");
                                        strQuery.Append("VISITID ='" + strVisitID + "' AND ");
                                        strQuery.Append("SECTIONID ='" + strSectionID + "' AND ");
                                        strQuery.Append("FIELDID ='" + strFieldID + "' AND ");
                                        strQuery.Append("MR_ROWID ='" + strRowID + "'");
                                    }
                                    else
                                    {
                                        strQuery.Length = 0;
                                        strQuery.Append("INSERT INTO MRFIELDMONITOR(CRFOBJECTID,VISITID,SECTIONID,FIELDID,MR_ROWID,MONITORSTATUS)VALUES(");
                                        strQuery.Append("'" + strCRFObjectID + "',");
                                        strQuery.Append("'" + strVisitID + "',");
                                        strQuery.Append("'" + strSectionID + "',");
                                        strQuery.Append("'" + strFieldID + "',");
                                        strQuery.Append("'" + strRowID + "',");
                                        strQuery.Append("'" + pstrStatus + "')");
                                    }
                                    int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                                }
                                strQuery.Length = 0;
                                strQuery.Append("INSERT INTO MRFIELDNOTES(CRFOBJECTID,VISITID,SECTIONID,TIMESTAMP,FIELDID,MR_ROWID,NOTES,PRIORITY,LOGINID) VALUES(");
                                strQuery.Append(" '" + strCRFObjectID + "',");
                                strQuery.Append(" '" + strVisitID + "',");
                                strQuery.Append(" '" + strSectionID + "',");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    strQuery.Append("convert(datetime,'" + strUTCDateTime + "')");
                                strQuery.Append(" ,'" + strFieldID + "',");
                                strQuery.Append("'" + strRowID + "',");
                                strQuery.Append("'" + strMonNotes + "',");
                                strQuery.Append(" '" + pstrStatus + "','" + strLoginID + "'");
                                strQuery.Append(" )");
                                int intResult2 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                            }
                        }
                        break;
                    case "ROW":
                        if (strSectionMonitorStatus == "M")
                        {
                            lblStatusMsg.Text = "";
                            lblStatusMsg.Text = ViewState["SectionMonitorError"].ToString();
                            return false;
                        }
                        if (strFieldRowLockStatus == "L")
                        {
                            lblStatusMsg.Text = "";
                            lblStatusMsg.Text = ViewState["RowLockError"].ToString();
                            blnResult = false;
                        }

                        if (chkStatus.Checked == true)
                        {
                            strQuery.Length = 0;
                            strQuery.Append("SELECT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID='" + strSectionID + "' AND VERSIONID='" + strVersionID + "'");                            
                            dtblTableName = objDBHelper.FillDataTable(strQuery.ToString());

                            if (dtblTableName.Rows.Count > 0)
                            {
                                strQuery.Length = 0;
                                strQuery.Append("UPDATE " + dtblTableName.Rows[0]["TABLENAME"].ToString() + " SET MONITORSTATUS='" + pstrStatus + "' WHERE CRFOBJECTID ='" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "' AND SECTIONID='" + strSectionID + "' AND ROW_ID ='" + strRowID + "'");
                                int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                            }
                        }

                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO MRROWNOTES(CRFOBJECTID, VISITID, SECTIONID,TIMESTAMP,NOTES,PRIORITY,LOGINID, MR_ROWID) VALUES(");
                        strQuery.Append("'" + strCRFObjectID + "',");
                        strQuery.Append("'" + strVisitID + "',");
                        strQuery.Append("'" + strSectionID + "',");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "') ");
                        strQuery.Append(" ,'" + strMonNotes + "',");
                        strQuery.Append(" '" + pstrStatus + "','" + strLoginID + "',");
                        strQuery.Append("'" + strRowID + "')");
                        int intResult3 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        break;
                }
                objAuditTrial.LogCRFAuditTrails(strTrialName, strLanguage, strCRFObjectID, strVisitID, strSectionID, strFieldID, strRowID, strVersionID, strLoginID, pstrStatus, "DeskTop", strValue, "", strDescription, strComments, objDBHelper, dtrUpdate);
                dtrUpdate.Commit();
                blnResult =  true;
            }
            catch (Exception ExUpdateMonitorStatus)
            {
                blnResult = false;
                if(dtrUpdate!=null)
                    dtrUpdate.Rollback();
                LogInErrorAuditTrials();
                AccLogHandler.LogException(strTrialName, ExUpdateMonitorStatus);                
            }            
            return blnResult;
        }

        private void LogInErrorAuditTrials()
        {
            string strDescriptions = string.Empty;
            try
            {
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                EventNotifier objEventNotiFier = new EventNotifier();
                switch (strFromPage)
                {
                    case "SECTION":
                        strDescriptions = "RES_LBL_FAILEDMONITORUNMONITORSECTION";
                        objEventNotiFier.LogNonCRFMessage(strTrialName, "Section Monitor/UnMonitor", "F", strLoginID, strUTCDateTime, "Section Monitor/UnMonitor", "", strDescriptions, QueueName.AuditLogQueue);
                        break;
                    case "FIELD":
                        strDescriptions = "RES_LBL_FAILEDMONITORUNMONITORFIELD";
                        objEventNotiFier.LogNonCRFMessage(strTrialName, "Field Monitor/UnMonitor", "F", strLoginID, strUTCDateTime, "Field Monitor/UnMonitor", "", strDescriptions, QueueName.AuditLogQueue);
                        break;
                    case "ROW":
                        strDescriptions = "RES_LBL_FAILEDMONITORUNMONITORROW";
                        objEventNotiFier.LogNonCRFMessage(strTrialName, "Row Monitor/UnMonitor", "F", strLoginID, strUTCDateTime, "Row Monitor/UnMonitor", "", strDescriptions, QueueName.AuditLogQueue);
                        break;
                }
            }
            catch (Exception ExLogInAuditTrials)
            {
                AccLogHandler.LogException(strTrialName, ExLogInAuditTrials);
            }
            finally
            {                
            }
        }             
    }
}