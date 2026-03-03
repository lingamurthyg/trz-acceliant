/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : FreezeUnFreeze
File Name : FreezeUnFreeze.aspx.cs
Type : Subject Interface 
Description : This page is used to c/UnFreeze based on Subject/Visit/Section/Field
Author : GOWRISHANKAR S
Copyright : Trianz
Current Version : 0.00
Created on : 15-Oct-2015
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
//using Acceliant.GlobalUpdate;

namespace Acceliant.FreezeUnFreeze
{
    public partial class FreezeUnFreeze : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strDeviceType = string.Empty;
        string strFormFreezeStatus = string.Empty;
        public string strFromPage = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        double intTimeZoneDiff = 0;
        string strSubjectID = string.Empty;
        string strInitials = string.Empty;
        string strDocName = string.Empty;
        string FileExt = string.Empty;
        string strVisitStatus = string.Empty;
        string strSectionFreezeStatus = string.Empty;
        string strFieldFreezeStatus = string.Empty;
        string strVisitFreezeStatus = string.Empty;
        string strQryProgress = string.Empty;
        string strSiteType = string.Empty;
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
                strDeviceType = Session["DEVICETYPE"].ToString();
                if (Request.QueryString["CRFOBJECTID"] != null)
                    hinhCRFObjectID.Value = Request.QueryString["CRFOBJECTID"].ToString();
                if (Request.QueryString["FORMFREEZESTATUS"] != null)
                    strFormFreezeStatus = Request.QueryString["FORMFREEZESTATUS"].ToString();
                if (Request.QueryString["FROMPAGE"] != null)
                    strFromPage = Request.QueryString["FROMPAGE"].ToString().ToUpper();
                if (Request.QueryString["QUERYPROGRESS"] != null)
                    strQryProgress = Request.QueryString["QUERYPROGRESS"].ToString();
                if (Request.QueryString["SITETYPE"] != null)
                    strSiteType = Request.QueryString["SITETYPE"].ToString();
                if (Request.QueryString["VISITID"] != null)
                    hinhVisitID.Value = Request.QueryString["VISITID"].ToString();
                if (Request.QueryString["SECTIONID"] != null)
                    hinhSectionID.Value = Request.QueryString["SECTIONID"].ToString();
                if (Request.QueryString["VISITSTATUS"] != null)
                    strVisitStatus = Request.QueryString["VISITSTATUS"].ToString();
                if (Request.QueryString["VISITFREEZESTATUS"] != null)
                    strVisitFreezeStatus = Request.QueryString["VISITFREEZESTATUS"].ToString();
                if (Request.QueryString["SECTIONFREEZESTATUS"] != null)
                    strSectionFreezeStatus = Request.QueryString["SECTIONFREEZESTATUS"].ToString();
                if (Request.QueryString["FIELDID"] != null)
                    hinhFieldID.Value = Request.QueryString["FIELDID"].ToString();
                if (Request.QueryString["ROWID"] != null)
                    hinhRowID.Value = Request.QueryString["ROWID"].ToString();
                ViewState["strFormFreezeStatus"] = strFormFreezeStatus;
                ViewState["strFieldRowFreezeStatus"] = strFieldRowFreezeStatus;
                ViewState["strSectionFreezeStatus"] = strSectionFreezeStatus;
                ViewState["strVisitFreezeStatus"] = strVisitFreezeStatus;
                hinhClose.Value = "0";
                GetPermissions();
                Localization();
                GetJobCodingStatus();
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

                    GetAuditList(1);
                    CheckOpenQueries();
                    ViewState["SortExpression"] = "TIMESTAMP DESC";
                    dbgLockUnLockList.Attributes["SortExpression"] = "TIMESTAMP DESC,";
                }                
                cmdLockSubject.Attributes.Add("onclick", "javascript:return SubjectValidate('" + strQryProgress + "');");
                cmdLockVisit.Attributes.Add("onclick", "javascript:return Validate();");
                cmdLockSection.Attributes.Add("onclick", "javascript:return Validate();");
                cmdLockField.Attributes.Add("onclick", "javascript:return Validate();");
                cmdUnLock.Attributes.Add("onclick", "javascript:return Validate();");                
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogPageException(strTrialName, ExPageLoad);
            }

        }
        private void CheckOpenQueries()
        {
            string strHasQueries = string.Empty;
            string strHasAnswerQueries = string.Empty;            
            try
            {
                Query objQuery = new Query();
                switch (strFromPage)
                {
                    case "SUBJECT":
                        objQuery.CheckOpenQueries(strTrialName, hinhCRFObjectID.Value, "", "", "","", "0", ref strHasQueries, ref strHasAnswerQueries);
                        hinhHasQueries.Value = strHasQueries;
                        hinhHasAnswerQueries.Value = strHasAnswerQueries;
                        break;
                    case "VISIT":
                        objQuery.CheckOpenQueries(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, "", "","", "1", ref strHasQueries, ref strHasAnswerQueries);
                        hinhHasQueries.Value = strHasQueries;
                        hinhHasAnswerQueries.Value = strHasAnswerQueries;
                        break;
                    case "SECTION":
                        objQuery.CheckOpenQueries(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, "","", "2", ref strHasQueries, ref strHasAnswerQueries);
                        hinhHasQueries.Value = strHasQueries;
                        hinhHasAnswerQueries.Value = strHasAnswerQueries;
                        break;
                    case "FIELD":
                        if (hinhFieldID.Value != "")
                        {
                            if (Convert.ToInt32(hinhRowID.Value) == 0)
                            {
                                objQuery.CheckOpenQueries(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, hinhRowID.Value, "3", ref strHasQueries, ref strHasAnswerQueries);
                            }
                            else
                            {
                                objQuery.CheckOpenQueries(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, hinhRowID.Value, "5", ref strHasQueries, ref strHasAnswerQueries);
                            }
                        }
                        
                        hinhHasQueries.Value = strHasQueries;
                        hinhHasAnswerQueries.Value = strHasAnswerQueries;
                        break;
                    case "ROW":
                        objQuery.CheckOpenQueries(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value,"", hinhRowID.Value, "4", ref strHasQueries, ref strHasAnswerQueries);
                        hinhHasQueries.Value = strHasQueries;
                        hinhHasAnswerQueries.Value = strHasAnswerQueries;
                        break;
                }
            }
            catch (Exception ExCheckOpenQueries)
            {
                AccLogHandler.LogPageException(strTrialName, ExCheckOpenQueries);
            }
            finally
            {                
            }
        }
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            int intRoleId = 0;
            DataTable dtblSubjects = null;
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);                
                Role objRole = new Role();
                dtblRole = new DataTable();
                
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2124");
                if (dtblRole.Rows.Count > 0)
                {
                    ViewState["FreezeUnFreezePermission"] = dtblRole.Rows[0]["PERMISSION"].ToString();
                    if (ViewState["FreezeUnFreezePermission"].ToString() == "1")
                    {
                        pnlLockUnLock.Visible = true;
                    }
                    else
                    {
                        pnlLockUnLock.Visible = false;
                    }
                }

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
                    Acceliant.CoreLibrary.FreezeUnFreeze objFreezeUnFreeze = new CoreLibrary.FreezeUnFreeze();
                    objFreezeUnFreeze.GetFreezeUnFreezeStatus(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, hinhRowID.Value, ref strFieldRowFreezeStatus);
                    ViewState["strFieldRowFreezeStatus"] = strFieldRowFreezeStatus;
                }
                #endregion "Get FieldLockStatus and RowLockStatus"
                if (hinhFieldID.Value.Trim() != string.Empty)
                {
                    ViewState["strFormFreezeStatus"] = dtblSubjects.Rows[0]["FREEZESTATUS"].ToString() == "Z" ? "Z" : "X";

                    SectionManagement objSecMgmt = new SectionManagement();
                    int pintCurrentSec = 0;
                    objSecMgmt.GetSectionStatus(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, ref strSectionFreezeStatus, ref pintCurrentSec);
                    ViewState["strSectionFreezeStatus"] = strSectionFreezeStatus == SectionStatus.Freeze.ToString() ? "Z" : "X";

                    VisitManagement objVisits = new VisitManagement();
                    objVisits.GetVisitStatus(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, ref strVisitFreezeStatus);
                    ViewState["strVisitFreezeStatus"] = strVisitFreezeStatus == FreezeStatus.Freeze.ToString() ? "Z" : "X";
                }
                cmdLockSubject.Visible = false;
                cmdLockVisit.Visible = false;
                cmdLockSection.Visible = false;
                cmdLockField.Visible = false;
                cmdUnLock.Visible = true;
                strFormFreezeStatus = Convert.ToString(ViewState["strFormFreezeStatus"]);
                strFieldRowFreezeStatus = Convert.ToString(ViewState["strFieldRowFreezeStatus"]);
                strSectionFreezeStatus = Convert.ToString(ViewState["strSectionFreezeStatus"]);
                strVisitFreezeStatus = Convert.ToString(ViewState["strVisitFreezeStatus"]);
                switch (strFromPage)
                {
                    case "SUBJECT":
                        if (strFormFreezeStatus != "Z")
                        {
                            cmdLockSubject.Visible = true;
                            cmdUnLock.Visible = false;
                        }
                        break;
                    case "VISIT":
                        if (strVisitFreezeStatus != "Z")
                        {
                            cmdLockVisit.Visible = true;
                            cmdUnLock.Visible = false;
                        }                        
                        break;
                    case "SECTION":
                        if (strSectionFreezeStatus != "Z")
                        {
                            cmdLockSection.Visible = true;
                            cmdUnLock.Visible = false;
                        }                        
                        break;
                    case "FIELD":
                        if (strFieldRowFreezeStatus != "Z")
                        {
                            cmdLockField.Visible = true;
                            cmdUnLock.Visible = false;
                        }                        
                        break;
                    case "ROW":
                        if (strFieldRowFreezeStatus != "Z")
                        {
                            cmdLockField.Visible = true;
                            cmdUnLock.Visible = false;
                        }                        
                        break;
                }                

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
                string[] strarrResourceId = new string[43];
                strarrResourceId[0] = "RES_FRZUNFREEZE_FREEZE";
                strarrResourceId[1] = "RES_FRZUNFREEZE_PAGE_HEADER";
                strarrResourceId[2] = "RES_BTN_SUBJECTID";
                strarrResourceId[3] = "RES_LBL_INITIALS";
                strarrResourceId[4] = "RES_LBL_QUERYHIST_USR";
                strarrResourceId[5] = "RES_LBL_DATEANDTIME";
                strarrResourceId[6] = "RES_LBL_QUERYHIST_ACTION";
                strarrResourceId[7] = "RES_SHWUNSCHCRTINFO_REASON";
                strarrResourceId[8] = "RES_LBL_CANCEL";
                strarrResourceId[9] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[10] = "RES_FRZUNFREEZE_ALRT_AUTOFREEZEDATA_I";
                strarrResourceId[11] = "RES_FRZUNFREEZE_ALRT_AUTOFREEZEDATA_II";
                strarrResourceId[12] = "RES_FRZUNFREEZE_ALRT_RESOLVCRF";
                strarrResourceId[13] = "RES_LBL_CONFFRZ_MSG_I";
                strarrResourceId[14] = "RES_LBL_CONFFRZ_MSG_II";
                strarrResourceId[15] = "RES_LBL_CONFFRZ_MSG_III";
                strarrResourceId[16] = "RES_LBL_SUBJECTLOCK_PAGE_TITLE_II";
                strarrResourceId[17] = "RES_MSG_FRZUNFZSUB_NOFREEZE";
                strarrResourceId[18] = "RES_MSG_FRZUNFREEZESEC_NOFREEZESEC";
                strarrResourceId[19] = "RES_MSG_CRFFLDFRZUNFRZ_FLDNOFREEZE";
                strarrResourceId[20] = "RES_MSG_FRZUNFRZSUB_FRZSUBFAIL";
                strarrResourceId[21] = "RES_FRZUNFRZ_ALRT_NODATAMODF_I";
                strarrResourceId[22] = "RES_FRZUNFRZ_ALRT_NODATAMODF_II";
                strarrResourceId[23] = "RES_FRZUNFRZ_ALRT_CRFUNLFREEZED";
                strarrResourceId[24] = "RES_MSG_LCKUNLKSUB_LCKSUBFAIL";
                strarrResourceId[25] = "RES_MSG_FRZUNFRZSEC_NODATAINP";
                strarrResourceId[26] = "RES_MSG_FRZUNFRZSEC_CONTFRZSEC";
                strarrResourceId[27] = "RES_MSG_FRZUNFRZSEC_CRFRELEASE";
                strarrResourceId[28] = "RES_MSG_FRZUNFRZSEC_VISRELEASE";
                strarrResourceId[29] = "RES_MSG_CRFFLDFRZUNFRZ_FRZDATA";
                strarrResourceId[30] = "RES_MSG_CRFFLDFRZUNFRZ_FRZFLD";
                strarrResourceId[31] = "RES_MSG_FRZUNFRZMRE_CONTROWFRZ";
                strarrResourceId[32] = "RES_MSG_CRFFLDFRZUNFRZ_CRFFRZED";
                strarrResourceId[33] = "RES_MSG_CRFFLDFRZUNFRZ_VISFRZED";
                strarrResourceId[34] = "RES_MSG_CRFFLDFRZUNFRZ_SECFRZED";
                strarrResourceId[35] = "RES_MSG_CRFFLDFRZUNFRZ_SUBSEC";
                strarrResourceId[36] = "RES_SUBMONTR_ALRT_ENTERREASON";
                strarrResourceId[37] = "RES_LBL_REASONEXCEEDS1000CHARS";
                strarrResourceId[38] = "RES_MSG_CODINGFLDFRZ";
                strarrResourceId[39] = "RES_MSG_CODINGROWFRZ";
                strarrResourceId[40] = "RES_MSG_CODINGSECTIONFRZ";
                strarrResourceId[41] = "RES_MSG_CODINGVISITFRZ";
                strarrResourceId[42] = "RES_MSG_CODINGSUBJECTFRZ";

                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                cmdLockVisit.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdLockSection.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdLockField.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdLockSubject.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdUnLock.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();   
                
                lblSubjectID.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + ":";
                lblInitials.Text = "| " +dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + ":";
                ViewState["UserName"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["Date"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString() + " ( " + strTimeZone + " )";
                ViewState["Action"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["Reason"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblResonHeading.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();                
                lblSubjectIDVal.Text = strSubjectID;
                lblInitailsVal.Text = strInitials;
                vsumMessage.HeaderText = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                hinhQryClose.Value = dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + "\n\n" + dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                hinhQryResolve.Value = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                switch (strFromPage)
                {
                    case "SUBJECT":
                        hinhLockMsg.Value = dtblResources.Rows[13]["RESOURCEVALUE"].ToString() + dtblResources.Rows[16]["RESOURCEVALUE"].ToString() + dtblResources.Rows[14]["RESOURCEVALUE"].ToString() + "\n\n" + dtblResources.Rows[15]["RESOURCEVALUE"].ToString() + dtblResources.Rows[16]["RESOURCEVALUE"].ToString() + "?";
                        if (strFormFreezeStatus == "Z")
                        {
                            lblTitle.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " -";
                            hinhMode.Value = "X";
                        }
                        else
                        {
                            lblTitle.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " -";
                            hinhMode.Value = "Z";
                        }
                        break;
                    case "VISIT":
                        hinhLockMsg.Value = dtblResources.Rows[21]["RESOURCEVALUE"].ToString() + "\n\n" + dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                        if (strVisitFreezeStatus == "Z")
                        {
                            lblTitle.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " -";
                            hinhMode.Value = "X";
                        }
                        else
                        {
                            lblTitle.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " -";
                            hinhMode.Value = "Z";
                        }
                        break;
                    case "SECTION":
                        hinhLockMsg.Value = dtblResources.Rows[25]["RESOURCEVALUE"].ToString() + "\n\n" + dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                        if (strSectionFreezeStatus == "Z")
                        {
                            lblTitle.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " -";
                            hinhMode.Value = "X";
                        }
                        else
                        {
                            lblTitle.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " -";
                            hinhMode.Value = "Z";
                        }
                        break;
                    case "FIELD":
                        if (hinhFieldID.Value != "")
                        {
                            hinhLockMsg.Value = dtblResources.Rows[29]["RESOURCEVALUE"].ToString() + "\n\n" + dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                            if (strFieldRowFreezeStatus == "Z")
                            {
                                lblTitle.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " -";
                                hinhMode.Value = "X";
                            }
                            else
                            {
                                lblTitle.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " -";
                                hinhMode.Value = "Z";
                            }
                        }
                        break;
                    case "ROW":
                        hinhLockMsg.Value = dtblResources.Rows[29]["RESOURCEVALUE"].ToString() + "\n\n" + dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                        if (strFieldRowFreezeStatus == "Z")
                        {
                            lblTitle.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " -";
                            hinhMode.Value = "X";
                        }
                        else
                        {
                            lblTitle.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " -";
                            hinhMode.Value = "Z";
                        }
                        break;                        
                }                
                ViewState["SubjectGlobalUpdate"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["SectionGlobalUpdate"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                ViewState["FieldGlobalUpdate"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["SubjectAdjudication"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["VisitUnFreezeSubjectError"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                ViewState["SectionUnFreezeSubjectError"] = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                ViewState["SectionUnFreezeVisitError"] = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                ViewState["FieldUnFreezeSubjectError"] = dtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                ViewState["FieldUnFreezeVisitError"] = dtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                ViewState["FieldUnFreezeSectionError"] = dtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                ViewState["FieldPassStatusError"] = dtblResources.Rows[35]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[36]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                ViewState["CodingFieldLock"] = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                ViewState["CodingRowLock"] = dtblResources.Rows[39]["RESOURCEVALUE"].ToString();
                ViewState["CodingSectionLock"] = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                ViewState["CodingVisitLock"] = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                ViewState["CodingSubjectLock"] = dtblResources.Rows[42]["RESOURCEVALUE"].ToString();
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
        private void GetJobCodingStatus()
        {
            string strJobStatusCompleted = string.Empty;
            try
            {
                Acceliant.CoreLibrary.Coding objCoding = new Acceliant.CoreLibrary.Coding(); 
                objCoding.CheckCodingStatus(strTrialName, hinhCRFObjectID.Value.Trim(), hinhSectionID.Value.Trim(), hinhVisitID.Value.Trim(), hinhRowID.Value.Trim(), hinhFieldID.Value.Trim(), strFromPage, ref strJobStatusCompleted);
                if (strJobStatusCompleted == "NO")
                {
                    pnlLockUnLock.Visible = false;
                    lblStatusMsg.Text = "";
                    switch (strFromPage)
                    {
                        case "SUBJECT":
                            lblStatusMsg.Text = ViewState["CodingSubjectLock"].ToString();
                            break;
                        case "VISIT":
                            lblStatusMsg.Text = ViewState["CodingVisitLock"].ToString();
                            break;
                        case "SECTION":
                            lblStatusMsg.Text = ViewState["CodingSectionLock"].ToString();
                            break;
                        case "FIELD":
                            lblStatusMsg.Text = ViewState["CodingFieldLock"].ToString();
                            break;
                        case "ROW":
                            lblStatusMsg.Text = ViewState["CodingRowLock"].ToString();
                            break;
                    }
                }
            }
            catch (Exception ExGetJobCodingStatus)
            {
                AccLogHandler.LogException(strTrialName, ExGetJobCodingStatus);
            }
            finally
            {
            }
        }
        private void GetAuditList(int pintCurrPage)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblAuditList = null;       
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT A.FIRSTNAME,A.LASTNAME, B.LOGINID,B.DESCRIPTION, B.COMMENTS,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("TO_CHAR((TIMESTAMP + " + intTimeZoneDiff + "/24), 'DD-MON-YYYY HH24:MI:SS') TSTAMP");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("REPLACE(CONVERT(VARCHAR, DATEADD(mi,(" + intTimeZoneDiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(VARCHAR, DATEADD(mi,(" + intTimeZoneDiff + "*60),TIMESTAMP),108) AS TSTAMP");
                }
                strQuery.Append(" FROM CTUSER A, CRFAUDITTRAILS B WHERE A.LOGINID = B.LOGINID AND B.CRFOBJECTID = ");
                strQuery.Append("'" + hinhCRFObjectID.Value + "' ");

                switch (strFromPage)
                {
                    case "SUBJECT":
                        strQuery.Append(" AND B.VISITID IS NULL AND B.SECTIONID IS NULL AND B.FIELDID IS NULL ");
                        break;
                    case "VISIT":
                        strQuery.Append(" AND B.VISITID = ");
                        strQuery.Append("'" + hinhVisitID.Value + "' ");
                        strQuery.Append(" AND B.SECTIONID IS NULL AND B.FIELDID IS NULL  ");
                        break;
                    case "SECTION":
                        strQuery.Append(" AND B.VISITID = ");
                        strQuery.Append("'" + hinhVisitID.Value + "' ");
                        strQuery.Append(" AND B.SECTIONID = ");
                        strQuery.Append("'" + hinhSectionID.Value + "' ");
                        strQuery.Append(" AND B.FIELDID IS NULL ");
                        break;
                    case "FIELD":
                        if (hinhFieldID.Value != "")
                        {
                            if (Convert.ToInt32(hinhRowID.Value) == 0)
                            {
                                strQuery.Append(" AND B.VISITID = ");
                                strQuery.Append("'" + hinhVisitID.Value + "' ");
                                strQuery.Append(" AND B.SECTIONID = ");
                                strQuery.Append("'" + hinhSectionID.Value + "' ");
                                strQuery.Append(" AND B.FIELDID = ");
                                strQuery.Append("'" + hinhFieldID.Value + "'");
                            }
                            else
                            {
                                strQuery.Append(" AND B.VISITID = ");
                                strQuery.Append("'" + hinhVisitID.Value + "' ");
                                strQuery.Append(" AND B.SECTIONID = ");
                                strQuery.Append("'" + hinhSectionID.Value + "' ");
                                strQuery.Append(" AND B.FIELDID = ");
                                strQuery.Append("'" + hinhFieldID.Value + "'");
                                strQuery.Append(" AND B.MR_ROWID = ");
                                strQuery.Append("'" + hinhRowID.Value + "'");
                            }
                        }
                        break;
                    case "ROW":
                            strQuery.Append(" AND B.VISITID = ");
                            strQuery.Append("'" + hinhVisitID.Value + "' ");
                            strQuery.Append(" AND B.SECTIONID = ");
                            strQuery.Append("'" + hinhSectionID.Value + "' ");
                            strQuery.Append(" AND B.MR_ROWID = ");
                            strQuery.Append("'" + hinhRowID.Value + "'");
                        break;
                }
                strQuery.Append(" AND B.ACTIONTYPE IN ('Z','X') ORDER BY B.TIMESTAMP DESC");
                DBHelper objDBHelper = new DBHelper(strTrialName);
                dtblAuditList = new DataTable();     
                dtblAuditList = objDBHelper.FillDataTable(strQuery.ToString());
                dbgLockUnLockList.EmptyDataText = Convert.ToString(ViewState["EmptyDataText"]);
                dbgLockUnLockList.DataSource = dtblAuditList;
                dbgLockUnLockList.DataBind();
            }
            catch (Exception ExGetAuditList)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetAuditList);
            }
            finally
            {
                if(dtblAuditList!=null)
                    dtblAuditList.Dispose();                
            }
        }
        protected void dbgLockUnLockList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblHeaderUserName = (Label)e.Row.Cells[0].FindControl("lblHeaderUserName");
                    Label lblHeaderAction = (Label)e.Row.Cells[1].FindControl("lblHeaderAction");
                    Label lblHeaderDateTime = (Label)e.Row.Cells[2].FindControl("lblHeaderDateTime");
                    Label lblHeaderReason = (Label)e.Row.Cells[3].FindControl("lblHeaderReason");

                    lblHeaderUserName.Text = Convert.ToString(ViewState["UserName"]);
                    lblHeaderAction.Text = Convert.ToString(ViewState["Action"]);
                    lblHeaderDateTime.Text = Convert.ToString(ViewState["Date"]);
                    lblHeaderReason.Text = Convert.ToString(ViewState["Reason"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblLoginID = (Label)e.Row.Cells[0].FindControl("lblLoginID");
                    Label lblAction = (Label)e.Row.Cells[1].FindControl("lblAction");
                    Label lblDate = (Label)e.Row.Cells[2].FindControl("lblDate");
                    Label lblReason = (Label)e.Row.Cells[3].FindControl("lblReason");

                    lblLoginID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME"));
                    lblAction.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DESCRIPTION"));
                    lblDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TSTAMP"));
                    lblReason.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENTS"));
                }
            }
            catch (Exception ExLockUnLock)
            {
                AccLogHandler.LogException(strTrialName, ExLockUnLock);
            }            
        }
        protected void cmdLockSubject_Click(object sender, EventArgs e)
        {
            bool blnUpdateLock = UpdateFreezeStatus("Z");
            if (blnUpdateLock == true)
            {
                pnlLockUnLock.Visible = false;
                GetAuditList(1);
                txtResonValue.Text = "";
                Session["CRFOBJECTID"] = hinhCRFObjectID.Value;
                hinhClose.Value = "1";                
            }
        }
        protected void cmdLockVisit_Click(object sender, EventArgs e)
        {
            bool blnUpdateLock = UpdateFreezeStatus("Z");
            if (blnUpdateLock == true)
            {
                pnlLockUnLock.Visible = false;
                GetAuditList(1);
                txtResonValue.Text = "";
                Session["CRFOBJECTID"] = hinhCRFObjectID.Value;
                hinhClose.Value = "1";
            }
        }
        protected void cmdLockSection_Click(object sender, EventArgs e)
        {
            bool blnUpdateLock = UpdateFreezeStatus("Z");
            if (blnUpdateLock == true)
            {
                pnlLockUnLock.Visible = false;
                GetAuditList(1);
                txtResonValue.Text = "";
                Session["CRFOBJECTID"] = hinhCRFObjectID.Value;
                hinhClose.Value = "1";
            }
        }
        protected void cmdLockField_Click(object sender, EventArgs e)
        {
            bool blnUpdateLock = UpdateFreezeStatus("Z");
            if (blnUpdateLock == true)
            {
                pnlLockUnLock.Visible = false;
                GetAuditList(1);
                txtResonValue.Text = "";
                Session["CRFOBJECTID"] = hinhCRFObjectID.Value;
                hinhClose.Value = "1";
            }
        }
        protected void cmdUnLock_Click(object sender, EventArgs e)
        {
            bool blnUpdateUnLock = UpdateFreezeStatus("X");
            if (blnUpdateUnLock == true)
            {
                pnlLockUnLock.Visible = false;
                GetAuditList(1);
                txtResonValue.Text = "";
                Session["CRFOBJECTID"] = hinhCRFObjectID.Value;
                hinhClose.Value = "1";
            }
        }
        public bool UpdateFreezeStatus(string strStatus)
        {
            string strDate = string.Empty;
            string strHasGlobalUpdate = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;          
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strDescription = string.Empty;
            string strVersionID = string.Empty;
            string strValue = string.Empty;
            string strComments = string.Empty;            
            bool blnSend;
            bool blnReturn = false;
            bool blnResult = true;
            strFormFreezeStatus = Convert.ToString(ViewState["strFormFreezeStatus"]);
            strFieldRowFreezeStatus = Convert.ToString(ViewState["strFieldRowFreezeStatus"]);
            strSectionFreezeStatus = Convert.ToString(ViewState["strSectionFreezeStatus"]);
            strVisitFreezeStatus = Convert.ToString(ViewState["strVisitFreezeStatus"]);
            try
            {
                txtResonValue.Text = txtResonValue.Text.Replace("'", "''");
                strComments = txtResonValue.Text;
                lblStatusMsg.Text = "";
                string[] strarr = hinhErrMsg.Value.Split('|');
                if (txtResonValue.Text == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = vsumMessage.HeaderText;
                    lblStatusMsg.Text = strarr[0];
                    return false;
                }

                strQuery.Length = 0;
                strQuery.Append("SELECT VERSIONID FROM DEPLOYEDFORMDTLS");
                objDBHelper = new DBHelper(strTrialName); 
                strVersionID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));

                NotifyGroup objNotifyGroup = new NotifyGroup();
                CoreLibrary.FreezeUnFreeze objFreeze = new CoreLibrary.FreezeUnFreeze();
                Query objQuery = new Query();
                CoreLibrary.GlobalUpdate objGlobalUpdate = new CoreLibrary.GlobalUpdate();
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();      

                switch (strFromPage)
                {
                    case "SUBJECT":
                        if (strStatus=="Z")
                            strDescription = "RES_LBL_CRFFROZE";
                        else
                            strDescription = "RES_LBL_CRFUNFROZE";
                        objGlobalUpdate.CheckGlobalUpdate(strTrialName, hinhCRFObjectID.Value, "", "", "", "0", ref strHasGlobalUpdate);
                        if (strHasGlobalUpdate == "true")
                        {
                            lblStatusMsg.Text = "";
                            lblStatusMsg.Text = ViewState["SubjectGlobalUpdate"].ToString();
                            blnResult = false;
                        }
                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE PASSSTATUS <>'R' AND CRFOBJECTID='" + hinhCRFObjectID.Value + "' AND SECTIONID <> 0");                        
                        int intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));

                        if (intCount > 0 && strSiteType == "P")
                        {
                            lblStatusMsg.Text = "";
                            lblStatusMsg.Text = ViewState["SubjectAdjudication"].ToString();
                            blnResult = false;
                        }
                        if (blnResult)
                        {
                            if (strStatus == "Z")
                                objQuery.CloseQueriesDuringFreeze(strTrialName, strLoginID, hinhCRFObjectID.Value, "", "", "", "", strFromPage, objDBHelper, dtrUpdate);
                            hinhSectionID.Value = "";
                            objFreeze.FreezeSubject(strTrialName, hinhCRFObjectID.Value, strStatus, objDBHelper, dtrUpdate);
                        }
                        break;
                    case "VISIT":
                        if (strStatus == "X")
                        {
                            if (strFormFreezeStatus == "Z")
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["VisitUnFreezeSubjectError"].ToString();
                                blnResult = false;
                            }
                        }
                        if (blnResult)
                        {
                            if (strStatus == "Z")
                                strDescription = "RES_LBL_VISITFROZE";
                            else
                                strDescription = "RES_LBL_VISITUNFROZE";
                            hinhSectionID.Value = "";
                            if (strStatus == "Z")
                                objQuery.CloseQueriesDuringFreeze(strTrialName, strLoginID, hinhCRFObjectID.Value, hinhVisitID.Value, "", "", "", strFromPage, objDBHelper, dtrUpdate);
                            objFreeze.FreezeVisit(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, strStatus, objDBHelper, dtrUpdate);
                            if (strStatus == "Z")
                                blnSend = objNotifyGroup.NotifyGroupVisit(hinhVisitID.Value, hinhCRFObjectID.Value, "", strStatus, strTrialName);
                        }
                        break;
                    case "SECTION":
                        if (strStatus == "X")
                        {
                            if (strFormFreezeStatus == "Z")
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["SectionUnFreezeSubjectError"].ToString();
                                blnResult = false;
                            }
                            if (strVisitFreezeStatus == "Z")
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["SectionUnFreezeVisitError"].ToString();
                                blnResult = false;
                            }
                        }
                        if (blnResult)
                        {
                            if (strStatus == "Z")
                                strDescription = "RES_LBL_SECTIONFROZE";
                            else
                                strDescription = "RES_LBL_SECTIONUNFROZE";
                            objGlobalUpdate.CheckGlobalUpdate(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, "", "2", ref strHasGlobalUpdate);
                            if (strHasGlobalUpdate == "true")
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["SectionGlobalUpdate"].ToString();
                                blnResult = false;
                            }
                            if (strStatus == "Z")
                                objQuery.CloseQueriesDuringFreeze(strTrialName, strLoginID, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, "", "", strFromPage, objDBHelper, dtrUpdate);
                            objFreeze.FreezeSection(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, strStatus, objDBHelper, dtrUpdate);
                            if (strStatus == "Z")
                                blnSend = objNotifyGroup.NotifyGroupSection(hinhSectionID.Value, hinhVisitID.Value, hinhCRFObjectID.Value, "", strStatus, strTrialName);
                        }
                        break;
                    case "FIELD":
                        if (strStatus == "X")
                        {
                            if (strFormFreezeStatus == "Z")
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["FieldUnFreezeSubjectError"].ToString();
                                blnResult = false;
                            }
                            if (strVisitFreezeStatus == "Z")
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["FieldUnFreezeVisitError"].ToString();
                                blnResult = false;
                            }
                            if (strSectionFreezeStatus == "Z")
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["FieldUnFreezeSectionError"].ToString();
                                blnResult = false;
                            }
                        }
                        if (blnResult)
                        {
                            if (strStatus == "Z")
                                strDescription = "RES_LBL_DATAFROZE";
                            else
                                strDescription = "RES_LBL_DATAUNFROZE";
                            objGlobalUpdate.CheckGlobalUpdate(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, "3", ref strHasGlobalUpdate);
                            if (strHasGlobalUpdate == "true")
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["FieldGlobalUpdate"].ToString();
                                blnResult = false;
                            }
                            if (strSiteType == "P")
                            {
                                strQuery.Length = 0;
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                {
                                    strQuery.Append("SELECT NVL(PASSSTATUS,' ') PASSSTATUS ");
                                }
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                {
                                    strQuery.Append("SELECT ISNULL(PASSSTATUS,' ') PASSSTATUS ");
                                }
                                strQuery.Append(" FROM CRFVISITSECTIONS WHERE CRFOBJECTID= '" + hinhCRFObjectID.Value + "' AND VISITID='" + hinhVisitID.Value + "' AND SECTIONID = '" + hinhSectionID.Value + "'");
                                string strPassStatus = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                                if (strPassStatus != "R")
                                {
                                    lblStatusMsg.Text = "";
                                    lblStatusMsg.Text = ViewState["FieldPassStatusError"].ToString();
                                    blnResult = false;
                                }
                            }
                            if (hinhFieldID.Value != "")
                            {
                                if (Convert.ToInt32(hinhRowID.Value) == 0)
                                {
                                    if (strStatus == "Z")
                                        objQuery.CloseQueriesDuringFreeze(strTrialName, strLoginID, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, "", strFromPage, objDBHelper, dtrUpdate);
                                    objFreeze.FreezeField(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, strStatus, objDBHelper, dtrUpdate);
                                }
                                else
                                {
                                    if (strStatus == "Z")
                                        objQuery.CloseQueriesDuringFreeze(strTrialName, strLoginID, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, "", strFromPage, objDBHelper, dtrUpdate);
                                    objFreeze.FreezeMREField(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, hinhRowID.Value, strStatus, objDBHelper, dtrUpdate);
                                }
                            }
                        }
                        break;
                    case "ROW":
                        if (strStatus == "X")
                        {
                            if (strFormFreezeStatus == "Z")
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["FieldUnFreezeSubjectError"].ToString();
                                blnResult = false;
                            }
                            if (strVisitFreezeStatus == "Z")
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["FieldUnFreezeVisitError"].ToString();
                                blnResult = false;
                            }
                            if (strSectionFreezeStatus == "Z")
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["FieldUnFreezeSectionError"].ToString();
                                blnResult = false;
                            }
                        }
                        if (blnResult)
                        {
                            if (strStatus == "Z")
                                objQuery.CloseQueriesDuringFreeze(strTrialName, strLoginID, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, "", hinhRowID.Value, strFromPage, objDBHelper, dtrUpdate);
                            objFreeze.FreezeRow(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhRowID.Value, strStatus, strVersionID, objDBHelper, dtrUpdate);
                        }
                        break;
                }
                if (blnResult)
                {
                    AuditTrails objAuditTrial = new AuditTrails();
                    objAuditTrial.LogCRFAuditTrails(strTrialName, strLanguage, hinhCRFObjectID.Value, hinhVisitID.Value, hinhSectionID.Value, hinhFieldID.Value, hinhRowID.Value, strVersionID, strLoginID, strStatus, strDeviceType, strValue, "", strDescription, strComments, objDBHelper, dtrUpdate);
                    if (strStatus == "Z")
                    {
                        if (strFromPage == "SUBJECT")
                        {
                            blnSend = objNotifyGroup.NotifyGroupSubject(hinhCRFObjectID.Value, "", strStatus, strTrialName, objDBHelper, dtrUpdate);
                        }
                    }
                    dtrUpdate.Commit();
                    blnReturn = true;
                }
            }
            catch (Exception ExUpdateLockStatus)
            {
                blnResult = false;
                blnReturn = false;
                if(dtrUpdate!=null)
                    dtrUpdate.Rollback();
                LogInErrorAuditTrials();
                AccLogHandler.LogPageException(strTrialName, ExUpdateLockStatus);
            }
            finally
            {
                if(objDBHelper != null)
                    dtrUpdate.Dispose();
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnReturn;
        }
        
        private void LogInErrorAuditTrials()
        {
            string strDescriptions = string.Empty;
            try
            {
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                EventNotifier objEventNotiFier = new EventNotifier();
                string lstrpstrComponentName = string.Empty;
                string lstrpstrEventType = string.Empty;
                switch (strFromPage)
                {
                    case "SUBJECT":
                        strDescriptions = "RES_LBL_FAILEDLOCKUNFREEZECRF";
                        lstrpstrComponentName = "Form Freeze/UnFreeze";
                        lstrpstrEventType = "Form Freeze/UnFreeze";
                        break;
                    case "VISIT":
                        strDescriptions = "RES_LBL_FAILEDLOCKUNFREEZEVISIT";
                        lstrpstrComponentName = "Visit Freeze/UnFreeze";
                        lstrpstrEventType = "Visit Freeze/UnFreeze";
                        break;
                    case "SECTION":
                        strDescriptions = "RES_LBL_FAILEDLOCKUNFREEZESECTION";
                        lstrpstrComponentName = "Section Freeze/UnFreeze";
                        lstrpstrEventType = "Section Freeze/UnFreeze";
                        break;
                    case "FIELD":
                        strDescriptions = "RES_LBL_FAILEDLOCKUNFREEZEFIELD";
                        lstrpstrComponentName = "Field Freeze/UnFreeze";
                        lstrpstrEventType = "Field Freeze/UnFreeze";
                        break;
                    case "ROW":
                        strDescriptions = "RES_LBL_FAILEDLOCKUNFREEZEROW";
                        lstrpstrComponentName = "Row Freeze/UnFreeze";
                        lstrpstrEventType = "Row Freeze/UnFreeze";
                        break;
                }
                objEventNotiFier.LogNonCRFMessage(strTrialName, lstrpstrComponentName, "F", strLoginID, strUTCDateTime, lstrpstrEventType, "", strDescriptions, QueueName.AuditLogQueue);
            }
            catch (Exception ExLogInAuditTrials)
            {
                AccLogHandler.LogPageException(strTrialName, ExLogInAuditTrials);
            }
            finally
            {               
            }
        }
    }
}