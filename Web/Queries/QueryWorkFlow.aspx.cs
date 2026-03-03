/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Queries
File Name : QueryWorkFlow.aspx.cs
Type : User Interface 
Description : This page is used to update query work flow
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Jun-2013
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
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;
using Acceliant.DataHandler;
using System.IO;
using System.Xml;

namespace Acceliant.Queries
{
    public partial class QueryWorkFlow : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        string strViewPermission = string.Empty;
        int intQueryID = 0;
        CRFHandler objCRFHandler = null;
        public string strColor = string.Empty;
        public string strChangeMissingFieldId = string.Empty;
        public string strResponseProv = string.Empty;
        public string strISMRASSRE = string.Empty;
        public string strMRASSREFieldID = string.Empty;
        public bool bRoleBasedQueryConfig = false;
        public bool bAnswerCommit = false;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                CoreLibrary.Login objLogin = new CoreLibrary.Login();
                bool blnStatus = false;
                blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                if (!blnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }
                Initialize();
                if (!IsPostBack)
                {
                    hinhCloseWindow.Value = "0";
                    Localization();
                    GetQueryDetail();
                    GetAuditTrialLogInfo();
                    CheckSecFieldMonitored();
                }
                cmdOk.Attributes.Add("onclick", "javascript:return fnClose();");
                cmdPrint.Attributes.Add("onclick", "javascript:return fnPrint();");
                cmdCancel.Attributes.Add("onclick", "javascript:return fnClose();");
                cboComments.Attributes.Add("onchange", "javascript:ChangeComments();");
                cmdCommit.Attributes.Add("onclick", "javascript:return ClientValidationCommit('" + Convert.ToString(ViewState["RES_MSG_QUERYEXISTSFORDISAPPEARFIELDS"]) + "');");
                cmdCancel.Visible = false;
            }
            catch (Exception ExPageLoadQueryWorkFlow)
            {
                AccLogHandler.LogPageException(strTrialName, ExPageLoadQueryWorkFlow);
            }

        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetGlobalUpdateInfo()
       Description : This Method is used to get Monitor Status of Section and field for a query
       Author : Venkatesan k
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */

        private void CheckSecFieldMonitored()
        {
            FieldManagement objFldMgmt = new FieldManagement();
            string strSectionMonitored = string.Empty;
            string strFieldMonitored = string.Empty;
            try
            {
                objFldMgmt.CheckMonitorStatus(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]),Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["FIELDID"]), ref strSectionMonitored, ref strFieldMonitored);
                hinhSectionMonitored.Value = strSectionMonitored;
                hinhFieldMonitored.Value = strFieldMonitored;
            }
            catch (Exception ExCheckSecFieldMonitored)
            {
                AccLogHandler.LogPageException(strTrialName, ExCheckSecFieldMonitored);
            }

        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalUpdateInfo()
        Description : This Method is used to get Global Update Detail
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetQueryDetail()
        {
            string lstrNextQueryStatus = string.Empty;
            string lstrCurrentQueryStatus = string.Empty;
            try
            {
                DBQuery objDBQuery = new DBQuery();
                objCRFHandler = new CRFHandler();
                ViewState["CRFOBJECTID"] = objDBQuery.GetSingleCRFObjectIDForQueryID(strTrialName, intQueryID);
                dbgFieldList.DataSource = objDBQuery.GetQueryDetail(strTrialName, intQueryID);
                dbgFieldList.DataBind();
                lstrCurrentQueryStatus = Convert.ToString(ViewState["STATUS"]).Trim();
                lblDescription.Text = Convert.ToString(ViewState["QUERYDESCRIPTION"]);
                lblHeading.Text = Convert.ToString(ViewState["RES_LBL_PQRYLST_QRYID"]) + " - " + Convert.ToString(intQueryID) + " | " + "Site" + " - " + Convert.ToString(ViewState["SITEIDENTIFIER"]);
                lstrNextQueryStatus = objDBQuery.GetQueryNextStatus(strTrialName, Convert.ToString(ViewState["SITETYPE"]), lstrCurrentQueryStatus);
                string lintNeedsReview = objDBQuery.GetNeedsReviewValue(strTrialName, Convert.ToString(ViewState["QUERYID"]));
                if (lintNeedsReview == "0" && lstrNextQueryStatus == "R")
                    lstrNextQueryStatus = objDBQuery.GetQueryNextStatus(strTrialName, Convert.ToString(ViewState["SITETYPE"]), lstrNextQueryStatus);
                ViewState["NEXTQUERYSTATUS"] = lstrNextQueryStatus;
                pnlApproval.Visible = false;
                cmdCommit.Visible = false;
                cmdSave.Visible = false;
                cmdOk.Visible = false;
                cmdAccept.Visible = false;
                cmdReject.Visible = false;
                cmdClose.Visible = false;
                cmdPrint.Visible = false;
                cmdSubmit.Visible = false;
                cboComments.Visible = false;
                txtComments.Enabled = true;
                txtComments.ReadOnly = false;
                lblComments.Text = Convert.ToString(ViewState["RES_LBL_COMMENTS"])+":";

                string strRuleID = "";
                string strExpectedRoleID = "";
                objDBQuery.GetRuleIDAndRoleID(strTrialName, Convert.ToString(ViewState["QUERYID"]), ref strRuleID, ref strExpectedRoleID);
                bool bRoleBasedCommit = false;
                string strCurrRoleID = Convert.ToString(Session["RoleID"]);
                bRoleBasedCommit = (strCurrRoleID == strExpectedRoleID) ? true : false; 
                if (Convert.ToString(ViewState["SITETYPE"]) == "P")
                {
                    rdlApprovalRequired.Visible = false;
                }
                switch (lstrNextQueryStatus)
                {
                    case "B":
                        {
                            lblSubHeading.Text = Convert.ToString(ViewState["RES_LBL_QCPENDING"]);
                            if (Convert.ToInt32(ViewState["ADDCOMMENTS"]) == 1)
                                cmdSave.Visible = true;
                            if (Convert.ToInt32(ViewState["REVIEWAUTOMATIC"]) == 1)
                                cmdAccept.Visible = true;
                            if (Convert.ToInt32(ViewState["PRINT"]) == 1)
                                cmdPrint.Visible = true;
                            if (Convert.ToInt32(ViewState["CLOSE"]) == 1)
                                cmdClose.Visible = true;
                            break;
                        }
                    case "P":
                        {
                            lblSubHeading.Text = Convert.ToString(ViewState["RES_LBL_QRYREVW_REVQR"]);
                            pnlApproval.Visible = true;
                            //Save, Accept, Print, Close, Cancel
                            if (Convert.ToInt32(ViewState["ADDCOMMENTS"]) == 1)
                                cmdSave.Visible = true;
                            if (Convert.ToInt32(ViewState["REVIEWAUTOMATIC"]) == 1)
                                cmdAccept.Visible = true;
                            if (Convert.ToInt32(ViewState["PRINT"]) == 1)
                                cmdPrint.Visible = true;
                            if (Convert.ToInt32(ViewState["CLOSE"]) == 1)
                                cmdClose.Visible = true;
                            break;
                        }
                    case "U":
                        {
                            lblSubHeading.Text = Convert.ToString(ViewState["RES_LBL_ANSWERQUERY"]);
                            if (Convert.ToString(ViewState["SITETYPE"]) == "E")
                            {
                                lblValueChangedMessage.Text = Convert.ToString(ViewState["RES_LBL_VALUESCHANGEDQUERYRAISED"]) + "( )";
                            }
                            txtComments.Attributes.Add("readonly", "readonly");
                            if (Convert.ToInt32(ViewState["ADDCOMMENTS"]) == 1)
                                cboComments.Visible = true;
                            if (Convert.ToInt32(ViewState["ANSWER"]) == 1)
                                cmdSubmit.Visible = true;
                            //For Manual Queries Show Close button if no permission to Answer (provided close permission else view only)
                            else if (string.IsNullOrEmpty(Convert.ToString(ViewState["RULEID"])))//Manual Query
                            {
                                if (Convert.ToInt32(ViewState["CLOSE"]) == 1)//show close button if close permission is there
                                {
                                    if (bRoleBasedQueryConfig && strRuleID == "")
                                    {
                                        if (bRoleBasedCommit)
                                        {
                                            lblSubHeading.Text = Convert.ToString(ViewState["RES_LBL_QRYCLS_PAGE_HEADER"]);
                                            cboComments.Visible = false;
                                            txtComments.Attributes.Remove("readonly");
                                            cmdClose.Visible = true;
                                            cmdCancel.Visible = false;
                                        }
                                        else
                                        {
                                            cboComments.Visible = true;
                                        }
                                    }
                                    else
                                    {
                                        lblSubHeading.Text = Convert.ToString(ViewState["RES_LBL_QRYCLS_PAGE_HEADER"]);
                                        cboComments.Visible = false;
                                        txtComments.Attributes.Remove("readonly");
                                        cmdClose.Visible = true;
                                        cmdCancel.Visible = false;
                                    }
                                    
                                }
                                else
                                {
                                    lblSubHeading.Text = Convert.ToString(ViewState["RES_LBL_PAPQRY_PAGE_HEADER"]);
                                    cboComments.Visible = false; 
                                    cmdCancel.Visible = false;
                                    txtComments.Visible = false;
                                }
                            }
                            break;
                        }
                    case "R":
                        {
                            lblSubHeading.Text = Convert.ToString(ViewState["RES_LBL_APPROVEANSWER"]);
                            if (Convert.ToInt32(ViewState["APPROVE"]) == 1)
                            {
                                txtComments.Attributes.Remove("readonly");
                                cmdAccept.Visible = true;
                                cmdReject.Visible = true;
                            }
                            break;
                        }
                    case "S":
                        {
                            lblSubHeading.Text = Convert.ToString(ViewState["RES_LBL_COMMITTODB"]);
                            //Changes applicable only when RoleBased Manual Query access, bvelu July24th 2020.
                            if (bRoleBasedQueryConfig && strRuleID == "")
                            {
                                if (bRoleBasedCommit)
                                {
                                    txtComments.Attributes.Remove("readonly");
                                    cmdCommit.Visible = true;
                                    cmdReject.Visible = true;
                                    lblwarningMonitor.Text = Convert.ToString(ViewState["RES_LBL_UNMONITORQUERYCOMMIT"]);
                                    lblwarningMonitor.Visible = true;
                                }
                                else
                                {
                                    cboComments.Visible = true;
                                }
                            }
                            else if (Convert.ToInt32(ViewState["COMMIT"]) == 1)                         
                            {
                                txtComments.Attributes.Remove("readonly");
                                cmdCommit.Visible = true;
                                cmdReject.Visible = true;
                                lblwarningMonitor.Text = Convert.ToString(ViewState["RES_LBL_UNMONITORQUERYCOMMIT"]);
                                lblwarningMonitor.Visible = true;

                            }
                            break;
                        }
                    case "E":
                        {
                            lblSubHeading.Text = Convert.ToString(ViewState["RES_LBL_QCFINAL"]);
                            if (Convert.ToInt32(ViewState["QUERYREQUIRESQC"]) == 1)
                            {
                                cmdAccept.Visible = true;
                                cmdReject.Visible = true;
                            }
                            if (Convert.ToInt32(ViewState["PRINT"]) == 1)
                                cmdPrint.Visible = true;
                            break;
                        }
                    default:
                        {
                            lblSubHeading.Text = Convert.ToString(ViewState["RES_LBL_PAPQRY_PAGE_HEADER"]);
                            cmdCancel.Visible = false;
                            txtComments.Visible = false;
                            break;
                        }
                }
                //Paper Query View
                if (Convert.ToString(ViewState["SITETYPE"]) == "P" && (lstrCurrentQueryStatus == "Q" || lstrCurrentQueryStatus == "D"))
                {
                    cmdEdit.Visible = true;
                    cmdCancel.Visible = false;
                    if (Convert.ToInt32(ViewState["ADDCOMMENTS"]) == 1)
                        cmdSave.Visible = true;
                    cmdOk.Visible = true;
                    if (Convert.ToInt32(ViewState["CLOSE"]) == 1)
                        cmdClose.Visible = true;
                    if (Convert.ToInt32(ViewState["PRINT"]) == 1)
                        cmdPrint.Visible = true;
                    txtComments.Visible = true;
                    txtComments.Attributes.Remove("readonly");
                    lblComments.Text = Convert.ToString(ViewState["RES_LBL_PAPQRY_ADDMORE"]) + ":";
                }
                if (Convert.ToString(ViewState["SITETYPE"]) == "P" && lstrCurrentQueryStatus == "A")
                {
                    cmdEdit.Visible = true;
                    cmdCancel.Visible = true;
                    if (Convert.ToInt32(ViewState["ADDCOMMENTS"]) == 1)
                        cmdSave.Visible = true;
                    //cmdOk.Visible = true;
                    cmdAccept.Visible = true;
                    if (Convert.ToInt32(ViewState["CLOSE"]) == 1)
                        cmdClose.Visible = true;
                    if (Convert.ToInt32(ViewState["PRINT"]) == 1)
                        cmdPrint.Visible = true;
                    txtComments.Visible = true;
                    txtComments.Attributes.Remove("readonly");
                    lblComments.Text = Convert.ToString(ViewState["RES_LBL_PAPQRY_ADDMORE"]) + ":";
                }
            }
            catch (Exception ExGetQueryDetail)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetQueryDetail);
            }
            finally
            {
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateQueryStatus
        Description : This Method is used to get Globsal Update Audit Trial
        Author : GOWRISHANKAR S
        Arguments : pstrType
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void UpdateQueryStatus(string pstrType)
        {
            //AccLogHandler.LogMessage(strTrialName, "Inside UpdateQueryStatus Status = " + pstrType);
            bool lblnUpdate = true;
            bool lblnUpdateStatus = false;
            string lstrDescription = txtComments.Text.Trim().Replace("'", "''");
            string lstrComments = string.Empty;
            string lstrQueryStatus = string.Empty;
            string lstrStatustoUpdate = string.Empty;
            CoreLibrary.Query objQuery = null;
            string lstrResourceDesc = string.Empty;
            string lstrOldValue = string.Empty;
            string lstrNewValue = string.Empty;
            //int lintCrfobjectID = Convert.ToInt32(ViewState["CRFOBJECTID"]);
            int lintCrfobjectID = 0;
            int lintVisitID = 0;
            int lintSectionID = 0;
            int lintFieldID = 0;
            string lstrFieldName = string.Empty;
            string lstrFieldLabel = string.Empty;
            string lstrFieldCodeList = string.Empty;
            int lintMRRowID = 0;
            int lintVersionID = Convert.ToInt32(ViewState["VERSIONID"]);
            string lstrFieldDataType = string.Empty;
            string lstrSectionName = string.Empty;
            int lintApprovedStatusCount = 0;
            int lintResolvedStatusCount = 0;
            int lintQCFinalStatusCount = 0;
            bool lblnUpdateFieldValue = false;
            bool lblnReturn = false;
            bool lblnIsDerivedField = false;
            bool lblnDFUpdate = false;
            bool lblnCFRules = false;
            string lstrRuleText =string.Empty;
            bool lblnDBUpdate = false;
            bool lblnEventNotifier = false;
            string lstrFieldIDTogetValue = string.Empty;
            string lstrMissingFieldValue = string.Empty;
            string lstrMissingFieldReason = string.Empty;
            string strQueueMessage = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection objConn = null;
            IDbTransaction objTrans = null;
            DataTable ldtblCFRuleDetail = new DataTable();
            DataTable dtblCSRules = new DataTable();
            DataTable dtblHiddenSections = new DataTable();
            DataTable ldtblSREMissingData = null;
            DataTable ldtblMREMissingData = null;
            DataTable ldtblSREFieldList = null;
            CRFHandler objCRFHandler = null;
            AuditTrails objAudit = new AuditTrails();
            FieldManagement objFieldMgmt = new FieldManagement();
            string lstrControlType = string.Empty;
            DataTable ldtblField = new DataTable();
            int lintFieldLoop = 0;
            string lstrImageMapNewFieldValue = string.Empty;
            bool lblnCommitAfterAccept = false;
            bool lblnIsNumeric = false;
            int lintCheck;
            string lstrCodeName = string.Empty;
            try
            {
                if (!bAnswerCommit)
                {
                    if (lstrDescription == string.Empty)
                    {
                        vcstComments.IsValid = false;
                        vcstComments.ErrorMessage = hinhCommentsErrMsg.Value;
                        return;
                    }
                }
                
                objCRFHandler = new CRFHandler();
                objDBHelper = new DBHelper(strTrialName, SchemaName.TRIAL);
                objConn = objDBHelper.GetConnObject();
                DBQuery objDBQuery = new DBQuery();
                DerivedField objDerivedField = new DerivedField();
                EventNotifier objEventNotifier = new EventNotifier();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                SectionManagement objSecMgmt = new SectionManagement();
                GlobalUpdate objGlobalUpdate = new GlobalUpdate();
                
                if (pstrType == "Commit")
                {
                    if (Convert.ToString(ViewState["QUERYREQUIRESQC"]) == "1")
                    {
                        lintQCFinalStatusCount = objDBQuery.VerifyStatus(strTrialName, Convert.ToString(ViewState["SITETYPE"]), 'E');
                        lblnCommitAfterAccept = lintQCFinalStatusCount!=0?true:false;
                    }
                    else
                        lblnCommitAfterAccept = false;
                }

                objQuery = new CoreLibrary.Query();

                objTrans = objConn.BeginTransaction();
                if (pstrType == "Save")
                {
                    //if (Convert.ToString(ViewState["SITETYPE"]) == "P")
                    //lstrStatustoUpdate = Convert.ToString(ViewState["NEXTQUERYSTATUS"]);
                    lblnUpdate = false;
                    lstrComments = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_COMMENT", ref lstrResourceDesc); //"Comment";
                }
                else if (pstrType == "Accept")
                {
                    if (Convert.ToString(ViewState["SITETYPE"]) == "P" && Convert.ToString(ViewState["STATUS"]) == "A")
                    {
                        lstrStatustoUpdate = Convert.ToString(ViewState["NEXTQUERYSTATUS"]);
                        lstrComments = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PRINTQUEUEDESC", ref lstrResourceDesc); //"Print Queue.";
                        lblnUpdate = false;
                    }
                    else
                    {
                        lstrStatustoUpdate = Convert.ToString(ViewState["NEXTQUERYSTATUS"]);
                        if (lstrStatustoUpdate == "P")
                            lstrComments = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RAISEDQUERY", ref lstrResourceDesc); //"Raised Query.";
                        else if (lstrStatustoUpdate == "R")
                            lstrComments = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_APPROVEDANSWER", ref lstrResourceDesc); //"Raised Query.";
                        else if (lstrStatustoUpdate == "B")
                            lstrComments = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_QCCHECKPENDING", ref lstrResourceDesc);
                        else if (lstrStatustoUpdate == "E")
                        {
                            lstrStatustoUpdate = Convert.ToString(ViewState["NEXTQUERYSTATUS"]);
                            lstrComments = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_FINALQC", ref lstrResourceDesc); //"Raised Query.";
                            lblnCommitAfterAccept = true;
                            lblnUpdateFieldValue = true;
                        }
                    }

                }
                else if (pstrType == "Reject")
                {
                    lstrStatustoUpdate = "P";
                    lstrStatustoUpdate = Convert.ToString(ViewState["NEXTQUERYSTATUS"]);
                    if (lstrStatustoUpdate == "E" && Convert.ToString(ViewState["SITETYPE"]) == "P")
                    {
                        lstrStatustoUpdate = "M";
                    }
                    if (lstrStatustoUpdate == "S" && Convert.ToString(ViewState["SITETYPE"]) == "P")
                    {
                        lstrStatustoUpdate = "Q";
                    }
                    //(lstrStatustoUpdate == "E" || lstrStatustoUpdate == "R")
                    if (Convert.ToString(ViewState["SITETYPE"]) == "E")
                    {
                        lstrStatustoUpdate = "P";
                    }
                    lstrComments = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_REJECTEDANSWER", ref lstrResourceDesc); //"Rejected answer";
                    lblnCommitAfterAccept = false;
                }
                else if (pstrType == "Answer")
                {
                    lstrStatustoUpdate = "U";
                    lstrStatustoUpdate = Convert.ToString(ViewState["NEXTQUERYSTATUS"]);
                    lstrComments = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ANSWEREDQUERY", ref lstrResourceDesc); //"Answered Query";
                    lblnUpdateFieldValue = true;
                }
                else if (pstrType == "Commit" && !lblnCommitAfterAccept)
                {
                    lstrStatustoUpdate = Convert.ToString(ViewState["NEXTQUERYSTATUS"]);
                    lstrComments = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_COMMITTEDTODATABASE", ref lstrResourceDesc); //"Answered Query";
                    lblnUpdateFieldValue = true;
                }
                else if (pstrType == "Commit" && lblnCommitAfterAccept)
                {
                    lstrStatustoUpdate = Convert.ToString(ViewState["NEXTQUERYSTATUS"]);
                    lstrComments = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_COMMITTEDTODATABASE", ref lstrResourceDesc); //"Answered Query";
                    lblnUpdateFieldValue = false;
                }
                else if (pstrType == "Close")
                {
                    lstrStatustoUpdate = "F";
                    lstrComments = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CLOSEDQUERY", ref lstrResourceDesc); //"Closed Query.";
                }
                if (lstrStatustoUpdate != "" && pstrType != "Reject")
                    lblnUpdateStatus = objDBQuery.UpdateQueryStatus(strTrialName, Convert.ToString(ViewState["QUERYID"]), lstrStatustoUpdate, Convert.ToString(ViewState["STATUS"]), objDBHelper, objTrans);
                if (lstrStatustoUpdate == "P" && Convert.ToString(ViewState["SITETYPE"]) == "E")
                    lblnUpdateStatus = objDBQuery.ApprovalQueryStatus(strTrialName, Convert.ToString(ViewState["QUERYID"]), lstrStatustoUpdate, Convert.ToString(ViewState["STATUS"]), Convert.ToString(rdlApprovalRequired.SelectedValue), objDBHelper, objTrans);

                if (pstrType == "Accept" || pstrType == "Reject")
                {
                    string strSiteType = Convert.ToString(ViewState["SITETYPE"]);
                    objDBQuery.ApproveOrUpdateQuery(strTrialName, Convert.ToInt32(ViewState["QUERYID"]), pstrType, lstrStatustoUpdate, strSiteType,objDBHelper, objTrans);
                }

                #region For log the field name and value in Query Audit Trial
                if (pstrType == "Answer")
                {
                    foreach (GridViewRow dbgRow in dbgFieldList.Rows)
                    {
                        lstrCodeName = string.Empty;
                        lintFieldID = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhFieldID")).Value);
                        lintVisitID = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhVisitID")).Value);
                        lintSectionID = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhSectionID")).Value);
                        lintMRRowID = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhMRROWID")).Value);
                        lstrFieldDataType = Convert.ToString(((HiddenField)dbgRow.FindControl("hinhFieldDataType")).Value);
                        lstrFieldName = Convert.ToString(((HiddenField)dbgRow.FindControl("hinhFieldName")).Value);
                        lstrFieldLabel = Convert.ToString(((HiddenField)dbgRow.FindControl("hinhFieldLabel")).Value);
                        lstrFieldCodeList = Convert.ToString(((HiddenField)dbgRow.FindControl("hinhFieldCodeList")).Value);
                        lstrOldValue = ((HiddenField)dbgRow.FindControl("hinhOriginalValue")).Value.Trim();
                        lstrNewValue = ((HiddenField)dbgRow.FindControl("hinhNewValue")).Value.Trim();
                        lstrControlType = objFieldMgmt.GetControlTypeForFieldID(strTrialName, lintSectionID, lintFieldID.ToString(), lintVersionID);
                        strResponseProv = strResponseProv + lstrFieldLabel + " : ";
                        if (lstrControlType.ToUpper() == "IMAGEMAP")
                        {
                            objFieldMgmt.GetImageFieldInfo(strTrialName, lintSectionID.ToString(), lintVersionID.ToString(), ref ldtblField);
                            for (lintFieldLoop = 0; lintFieldLoop < ldtblField.Rows.Count; lintFieldLoop++)
                            {
                                lintFieldID = Convert.ToInt32(ldtblField.Rows[lintFieldLoop]["FIELDID"]);
                                lstrFieldName = Convert.ToString(ldtblField.Rows[lintFieldLoop]["FIELDNAME"]);
                                lstrFieldIDTogetValue = lstrFieldName + lintSectionID.ToString() + lintVisitID.ToString();
                                lstrMissingFieldValue = string.Empty;
                                lstrMissingFieldReason = string.Empty;
                                if (lstrStatustoUpdate == "U" && Convert.ToString(ViewState["GlobalUpdateID"]) == string.Empty)
                                {
                                    lstrNewValue = Request[lstrFieldIDTogetValue];
                                    lblnIsNumeric = int.TryParse(lstrNewValue, out lintCheck);
                                    if (lblnIsNumeric)
                                        lstrCodeName = objQuery.GetFieldCodeName(strTrialName, lstrFieldCodeList, lstrNewValue, objDBHelper, objTrans);
                                    lstrNewValue = lstrCodeName != string.Empty ? lstrCodeName : lstrNewValue;
                                }
                                else
                                {
                                    lstrNewValue = ((HiddenField)dbgRow.FindControl("hinhNewValue")).Value.Trim();
                                    lblnIsNumeric = int.TryParse(lstrNewValue, out lintCheck);
                                    if (lblnIsNumeric)
                                        lstrCodeName = objQuery.GetFieldCodeName(strTrialName, lstrFieldCodeList, lstrNewValue, objDBHelper, objTrans);
                                    lstrNewValue = lstrCodeName != string.Empty ? lstrCodeName : lstrNewValue;
                                }
                                if (lstrNewValue != string.Empty && lstrNewValue != null)
                                {
                                    if (lstrNewValue.Trim() != "")
                                    {
                                        if (Convert.ToString(Session["INSERTDATACASE"]).ToUpper() == "UPPER")
                                            lstrNewValue = lstrNewValue.ToUpper();
                                        else if (Convert.ToString(Session["INSERTDATACASE"]).ToUpper() == "LOWER")
                                            lstrNewValue = lstrNewValue.ToLower();
                                    }
                                }
                                strResponseProv = strResponseProv + lstrNewValue;
                            }
                        }
                        if (lstrControlType.ToUpper() != "IMAGEMAP")
                        {
                            if (lintMRRowID == 0)
                            {
                                lstrFieldIDTogetValue = lstrFieldName + lintSectionID.ToString() + lintVisitID.ToString();
                                lstrMissingFieldValue = Request["MissingData_" + lstrFieldIDTogetValue];
                                lstrMissingFieldReason = Request["MissingReason_" + lstrFieldIDTogetValue];
                            }
                            else
                            {
                                lstrFieldIDTogetValue = "MRSR_" + lstrFieldName + "_" + lintFieldID.ToString() + "_" + lintVisitID.ToString() + "_" + lintSectionID.ToString() + "_" + lintMRRowID.ToString();
                                string lstrFieldID = lintFieldID.ToString() + "_" + lintVisitID.ToString() + "_" + lintSectionID.ToString() + "_" + lintMRRowID.ToString();
                                lstrMissingFieldValue = Request["MRSRMissingData_Col_" + lstrFieldID];
                                lstrMissingFieldReason = Request["MRSRMissingReason_Col_" + lstrFieldID];
                            }
                            if (lstrStatustoUpdate == "U" && Convert.ToString(ViewState["GlobalUpdateID"]) == string.Empty)
                            {

                                lstrNewValue = Request[lstrFieldIDTogetValue];
                                lblnIsNumeric = int.TryParse(lstrNewValue, out lintCheck);
                                if (lblnIsNumeric)
                                    lstrCodeName = objQuery.GetFieldCodeName(strTrialName, lstrFieldCodeList, lstrNewValue, objDBHelper, objTrans);
                                lstrNewValue = lstrCodeName != string.Empty ? lstrCodeName : lstrNewValue;
                            }
                            else
                            {
                                lstrNewValue = ((HiddenField)dbgRow.FindControl("hinhNewValue")).Value.Trim();
                                lblnIsNumeric = int.TryParse(lstrNewValue, out lintCheck);
                                if (lblnIsNumeric)
                                    lstrCodeName = objQuery.GetFieldCodeName(strTrialName, lstrFieldCodeList, lstrNewValue, objDBHelper, objTrans);
                                lstrNewValue = lstrCodeName != string.Empty ? lstrCodeName : lstrNewValue;
                            }
                            //Grouping Slider Value
                            if (lstrControlType.ToUpper() == "GROUPING SLIDER")
                            {
                                objFieldMgmt.GetGroupingSliderCodeValue(strTrialName, lintFieldID.ToString(), lintSectionID.ToString(), lintVersionID.ToString(), ref lstrNewValue, objDBHelper, objTrans);
                                lblnIsNumeric = int.TryParse(lstrNewValue, out lintCheck);
                                if (lblnIsNumeric)
                                    lstrCodeName = objQuery.GetFieldCodeName(strTrialName, lstrFieldCodeList, lstrNewValue, objDBHelper, objTrans);
                                lstrNewValue = lstrCodeName != string.Empty ? lstrCodeName : lstrNewValue;
                            }
                            if (lstrNewValue != string.Empty && lstrNewValue != null)
                            {
                                if (lstrNewValue.Trim() != "")
                                {
                                    if (Convert.ToString(Session["INSERTDATACASE"]).ToUpper() == "UPPER")
                                        lstrNewValue = lstrNewValue.ToUpper();
                                    else if (Convert.ToString(Session["INSERTDATACASE"]).ToUpper() == "LOWER")
                                        lstrNewValue = lstrNewValue.ToLower();
                                }
                            }
                            strResponseProv = strResponseProv + lstrNewValue;
                        }
                        strResponseProv = strResponseProv + ";";
                    }
                }
                #endregion For log the field name and value in Query Audit Trial
                objQuery.LogQueryTrails(strTrialName, Convert.ToInt32(ViewState["QUERYID"]), lstrComments, lstrDescription, strLoginID,strResponseProv,objDBHelper, objTrans);

                //Comments equal to Action
                if (lblnUpdateFieldValue == true)
                {
                    DataTable ldtblCrfObjectsforQuery = new DataTable();
                    ldtblCrfObjectsforQuery = objDBQuery.GetCRFObjectIDforQueryID(strTrialName, Convert.ToString(ViewState["QUERYID"]), Convert.ToString(ViewState["GlobalUpdateID"]), Convert.ToString(ViewState["SITEID"]));
                    foreach (GridViewRow dbgRow in dbgFieldList.Rows)
                    {
                        for(int lintCrfObjectLoop=0;lintCrfObjectLoop<ldtblCrfObjectsforQuery.Rows.Count;lintCrfObjectLoop++)
                        {
                            lintCrfobjectID = Convert.ToInt32(ldtblCrfObjectsforQuery.Rows[lintCrfObjectLoop]["CRFOBJECTID"]);
                            lintFieldID = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhFieldID")).Value);
                            lintVisitID = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhVisitID")).Value);
                            lintSectionID = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhSectionID")).Value);
                            lintMRRowID = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhMRROWID")).Value);
                            lstrFieldDataType = Convert.ToString(((HiddenField)dbgRow.FindControl("hinhFieldDataType")).Value);
                            lstrFieldName = Convert.ToString(((HiddenField)dbgRow.FindControl("hinhFieldName")).Value);
                            lstrFieldLabel = Convert.ToString(((HiddenField)dbgRow.FindControl("hinhFieldLabel")).Value);
                            lstrFieldCodeList = Convert.ToString(((HiddenField)dbgRow.FindControl("hinhFieldCodeList")).Value);

                            lstrOldValue = ((HiddenField)dbgRow.FindControl("hinhOriginalValue")).Value.Trim();
                            lstrNewValue = ((HiddenField)dbgRow.FindControl("hinhNewValue")).Value.Trim();
                            //lstrOldValue = ((Label)dbgRow.FindControl("lblOriginalValue")).Text.Trim();
                            //lstrNewValue = ((Label)dbgRow.FindControl("lblNewValue")).Text.Trim();
                            lstrControlType = objFieldMgmt.GetControlTypeForFieldID(strTrialName, lintSectionID, lintFieldID.ToString(), lintVersionID);
                            if (lstrStatustoUpdate == "U")
                            {

                                if (lstrControlType.ToUpper() == "IMAGEMAP")
                                {

                                    objFieldMgmt.GetImageFieldInfo(strTrialName, lintSectionID.ToString(), lintVersionID.ToString(), ref ldtblField);
                                    for (lintFieldLoop = 0; lintFieldLoop < ldtblField.Rows.Count; lintFieldLoop++)
                                    {
                                        lintFieldID = Convert.ToInt32(ldtblField.Rows[lintFieldLoop]["FIELDID"]);
                                        lstrFieldName = Convert.ToString(ldtblField.Rows[lintFieldLoop]["FIELDNAME"]);
                                        lstrFieldIDTogetValue = lstrFieldName + lintSectionID.ToString() + lintVisitID.ToString();
                                        lstrMissingFieldValue = string.Empty;
                                        lstrMissingFieldReason = string.Empty;
                                        if (lstrStatustoUpdate == "U" && Convert.ToString(ViewState["GlobalUpdateID"]) == string.Empty)
                                        {
                                            lstrNewValue = Request[lstrFieldIDTogetValue];
                                        }
                                        else
                                        {
                                            lstrNewValue = ((HiddenField)dbgRow.FindControl("hinhNewValue")).Value.Trim();
                                        }
                                        if (lstrNewValue != null)
                                        {
                                            switch (Convert.ToString(Session["INSERTDATACASE"]).ToUpper())
                                            {
                                                case "UPPER":
                                                    lstrNewValue = lstrNewValue.ToUpper();
                                                    break;
                                                case "LOWER":
                                                    lstrNewValue = lstrNewValue.ToLower();
                                                    break;
                                            }
                                        }
                                        //lstrImageMapNewFieldValue = lstrImageMapNewFieldValue + lstrNewValue + ",";
                                        lblnUpdateStatus = objDBQuery.UpdateQueryDetails(strTrialName, Convert.ToInt32(ViewState["QUERYID"]), lintCrfobjectID, lintVisitID, lintSectionID, lintFieldID, lintMRRowID, lstrNewValue, objDBHelper, objTrans);
                                    }
                                    //lstrImageMapNewFieldValue = lstrImageMapNewFieldValue.Trim().TrimEnd(',');
                                }
                                if (lstrControlType.ToUpper() != "IMAGEMAP")
                                {
                                    if (lintMRRowID == 0)
                                    {
                                        lstrFieldIDTogetValue = lstrFieldName + lintSectionID.ToString() + lintVisitID.ToString();
                                        lstrMissingFieldValue = Request["MissingData_" + lstrFieldIDTogetValue];
                                        lstrMissingFieldReason = Request["MissingReason_" + lstrFieldIDTogetValue];
                                    }
                                    else
                                    {
                                        lstrFieldIDTogetValue = "MRSR_" + lstrFieldName + "_" + lintFieldID.ToString() + "_" + lintVisitID.ToString() + "_" + lintSectionID.ToString() + "_" + lintMRRowID.ToString();
                                        string lstrFieldID = lintFieldID.ToString() + "_" + lintVisitID.ToString() + "_" + lintSectionID.ToString() + "_" + lintMRRowID.ToString();
                                        lstrMissingFieldValue = Request["MRSRMissingData_Col_" + lstrFieldID];
                                        lstrMissingFieldReason = Request["MRSRMissingReason_Col_" + lstrFieldID];
                                    }
                                    if (lstrStatustoUpdate == "U" && Convert.ToString(ViewState["GlobalUpdateID"]) == string.Empty)
                                    {
                                        lstrNewValue = Request[lstrFieldIDTogetValue];
                                    }
                                    else
                                    {
                                        lstrNewValue = ((HiddenField)dbgRow.FindControl("hinhNewValue")).Value.Trim();
                                    }
                                    //Grouping Slider Value
                                    if (lstrControlType.ToUpper() == "GROUPING SLIDER")
                                    {
                                        objFieldMgmt.GetGroupingSliderCodeValue(strTrialName, lintFieldID.ToString(), lintSectionID.ToString(), lintVersionID.ToString(), ref lstrNewValue, objDBHelper, objTrans);
                                    }
                                    if (lstrNewValue != null)
                                    {
                                        switch (Convert.ToString(Session["INSERTDATACASE"]).ToUpper())
                                        {
                                            case "UPPER":
                                                lstrNewValue = lstrNewValue.ToUpper();
                                                break;
                                            case "LOWER":
                                                lstrNewValue = lstrNewValue.ToLower();
                                                break;
                                        }
                                    }
                                    if (lstrNewValue == string.Empty || lstrNewValue == null)
                                    {
                                        ldtblSREFieldList = new DataTable();
                                        ldtblSREFieldList.Columns.Add("FIELDID");
                                        ldtblSREFieldList.Columns.Add("FIELDNAME");
                                        DataRow drowSREField = ldtblSREFieldList.NewRow();
                                        drowSREField["FIELDID"] = lintFieldID.ToString();
                                        drowSREField["FIELDNAME"] = lstrFieldName;
                                        ldtblSREFieldList.Rows.Add(drowSREField);
                                        ldtblSREMissingData = new DataTable();
                                        if (lintMRRowID == 0 && !string.IsNullOrEmpty(lstrMissingFieldValue))
                                        {
                                            ldtblSREMissingData.Columns.Add("FIELDNAME");
                                            ldtblSREMissingData.Columns.Add("MISSINGVALUE");
                                            ldtblSREMissingData.Columns.Add("MISSINGREASON");
                                            DataRow drowSRE = ldtblSREMissingData.NewRow();
                                            drowSRE["FIELDNAME"] = lstrFieldName;
                                            drowSRE["MISSINGVALUE"] = lstrMissingFieldValue;
                                            drowSRE["MISSINGREASON"] = lstrMissingFieldReason;
                                            ldtblSREMissingData.Rows.Add(drowSRE);
                                        }
                                        else if (!string.IsNullOrEmpty(lstrMissingFieldValue))
                                        {
                                            ldtblMREMissingData = new DataTable();
                                            ldtblMREMissingData.Columns.Add("ROW_ID");
                                            ldtblMREMissingData.Columns.Add("MISSINGVALUE");
                                            ldtblMREMissingData.Columns.Add("MISSINGREASON");
                                            ldtblMREMissingData.Columns.Add("FIELDID");
                                            DataRow drowMRE = ldtblMREMissingData.NewRow();
                                            drowMRE["ROW_ID"] = lintMRRowID.ToString();
                                            drowMRE["MISSINGVALUE"] = lstrMissingFieldValue;
                                            drowMRE["MISSINGREASON"] = lstrMissingFieldReason;
                                            drowMRE["FIELDID"] = lintFieldID.ToString();
                                            ldtblMREMissingData.Rows.Add(drowMRE);
                                        }
                                        if ((ldtblSREMissingData != null && ldtblSREMissingData.Rows.Count > 0) || (ldtblMREMissingData != null && ldtblMREMissingData.Rows.Count > 0))
                                        {
                                            if (CRFHandler.GetMREASSREConfigurationData(strTrialName) == "YES" && Convert.ToString(lintMRRowID) !="0")
                                                objCRFHandler.CreateMissingDataEntriesMRASSRE(lintCrfobjectID.ToString(), lintVisitID.ToString(), lintSectionID.ToString(), ldtblSREMissingData, ldtblMREMissingData, ldtblSREFieldList, Convert.ToString(lintMRRowID), string.Empty, objDBHelper, objTrans);
                                            else
                                                objCRFHandler.CreateMissingDataEntries(lintCrfobjectID.ToString(), lintVisitID.ToString(), lintSectionID.ToString(), ldtblSREMissingData, ldtblMREMissingData, ldtblSREFieldList, string.Empty, objDBHelper, objTrans);
                                            string strQuery = "SELECT VERSIONID FROM DEPLOYEDFORMDTLS";
                                            string strVersionID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                                            objAudit.LogCRFAuditTrails(strTrialName, strLanguage, Convert.ToString(lintCrfobjectID), Convert.ToString(lintVisitID), Convert.ToString(lintSectionID), Convert.ToString(drowSREField["FIELDID"]), Convert.ToString(lintMRRowID), strVersionID, strLoginID, "U", Convert.ToString(Session["DEVICETYPE"]),
                                               lstrMissingFieldValue, lstrOldValue, "RES_LBL_RESOLVEDQUERY", "", objDBHelper, objTrans);
                                        }
                                    }
                                } // End of if (lstrControlType.ToUpper() != "IMAGEMAP")
                            } // End of if (lstrStatustoUpdate == "U")
                            if (lstrControlType.ToUpper() != "IMAGEMAP")
                                lblnUpdateStatus = objDBQuery.UpdateQueryDetails(strTrialName, Convert.ToInt32(ViewState["QUERYID"]), lintCrfobjectID, lintVisitID, lintSectionID, lintFieldID, lintMRRowID, lstrNewValue, objDBHelper, objTrans);
                            //UpdateQueryDetails While updating Resolve all other queries related to the fieldid
                            if (pstrType == "Answer")
                            {
                                //Verify RESOLVED is there in the flow, if it is not there then do the db operation, if it is there then update the status and 
                                //update new value old value in the querydetails table
                                lintResolvedStatusCount = objDBQuery.VerifyStatus(strTrialName, Convert.ToString(ViewState["SITETYPE"]), 'S');
                                lintApprovedStatusCount = objDBQuery.VerifyStatus(strTrialName, Convert.ToString(ViewState["SITETYPE"]), 'R');
                                if (lintResolvedStatusCount == 0 && lintApprovedStatusCount == 0)
                                {
                                    lblnDBUpdate = true;
                                }
                            }
                            else if (pstrType == "Commit" && lblnCommitAfterAccept)
                            {
                                lblnDBUpdate = false;
                            }
                            else if (pstrType == "Commit" && !lblnCommitAfterAccept)
                            {
                                lblnDBUpdate = true;
                            }
                            else if (pstrType == "Accept" && lblnCommitAfterAccept)
                            {
                                lblnDBUpdate = true;
                            }
                            if (lblnDBUpdate == true)
                            {
                                if (lstrControlType.ToUpper() == "IMAGEMAP")
                                {
                                    //string[] lstrarrImageValue = lstrImageMapNewFieldValue.Split(',');
                                    objFieldMgmt.GetImageFieldInfo(strTrialName, lintSectionID.ToString(), lintVersionID.ToString(), ref ldtblField);
                                    for (lintFieldLoop = 0; lintFieldLoop < ldtblField.Rows.Count; lintFieldLoop++)
                                    {
                                        lintFieldID = Convert.ToInt32(ldtblField.Rows[lintFieldLoop]["FIELDID"]);
                                        lstrFieldName = Convert.ToString(ldtblField.Rows[lintFieldLoop]["FIELDNAME"]);
                                        objFieldMgmt.GetCRFValueForField(strTrialName, lintCrfobjectID.ToString(), lintVisitID.ToString(), lintSectionID.ToString(), Convert.ToString(ldtblField.Rows[lintFieldLoop]["FIELDNAME"]), lintVersionID.ToString(), ref lstrOldValue, objDBHelper, objTrans);
                                        objFieldMgmt.GetQueryNewValueForImageField(strTrialName, lintCrfobjectID, lintVisitID, lintSectionID, lintFieldID, Convert.ToInt32(ViewState["QUERYID"]), lintVersionID, ref lstrNewValue, objDBHelper, objTrans);
                                        objDBQuery.UpdateOtherQueryStatusForField(strTrialName, Convert.ToInt32(ViewState["QUERYID"]), lintCrfobjectID, lintVisitID, lintSectionID, lintFieldID, lintMRRowID, objDBHelper, objTrans);
                                        lblnReturn = objDBQuery.UpdateFieldIDValue(strTrialName, strLoginID, strLanguage, Convert.ToString(Session["DEVICETYPE"]), Convert.ToInt32(ViewState["QUERYID"]), lintCrfobjectID, lintVisitID, lintSectionID, lintFieldID, lintMRRowID, lstrOldValue, lstrNewValue, Convert.ToString(ViewState["SECTIONNAME"]), lintVersionID, lstrFieldName, lstrFieldLabel, lstrFieldCodeList, objDBHelper, objTrans);
                                        string lstrTremFieldData = lstrFieldName + " = " + lstrNewValue.Replace("'","");
                                        objCRFHandler.UpdateChangeStatus(Convert.ToString(lintCrfobjectID), Convert.ToString(lintVisitID), Convert.ToString(lintSectionID), string.Empty, Convert.ToString(lintMRRowID), objDBHelper, objTrans, lstrTremFieldData);
                                        lblnIsDerivedField = objDerivedField.IsDerivedFieldFormulaSourceField(strTrialName, lintFieldID.ToString(), lintSectionID.ToString(), lintVisitID.ToString(), lintMRRowID, lintVersionID.ToString(), objDBHelper, objTrans);
                                        if (lblnIsDerivedField)
                                        {
                                            lblnDFUpdate = objDerivedField.UpdateDerivedFieldValue(strTrialName, lintFieldID.ToString(), lintSectionID.ToString(), lintVisitID.ToString(), lintVersionID.ToString(), Convert.ToString(ViewState["SECTIONNAME"]), lstrNewValue, strLoginID, lintCrfobjectID.ToString(), lintMRRowID, false, strLanguage, objDBHelper, objTrans);
                                        }
                                        CFRules objCFRules = new CFRules();
                                        lblnCFRules = objCFRules.ExecuteCFRules(strTrialName, strLoginID, strLanguage, lintCrfobjectID, lintVisitID, lintSectionID, lintFieldID, lintMRRowID, Convert.ToString(ViewState["SECTIONNAME"]), lintVersionID, lstrDescription, lstrComments, objDBHelper, objTrans);
                                    }
                                    lblnEventNotifier = true;
                                }
                                if (lstrControlType.ToUpper() != "IMAGEMAP")
                                {
                                    //objDBQuery.UpdateOtherQueryStatusForField(strTrialName, Convert.ToInt32(ViewState["QUERYID"]), lintCrfobjectID, lintVisitID, lintSectionID, lintFieldID, lintMRRowID, objDBHelper, objTrans);
                                    lstrSectionName = objSecMgmt.GetSectionNameForSectionID(strTrialName, lintSectionID.ToString(), lintVersionID.ToString());
                                    lblnReturn = objDBQuery.UpdateFieldIDValue(strTrialName, strLoginID, strLanguage, Convert.ToString(Session["DEVICETYPE"]), Convert.ToInt32(ViewState["QUERYID"]), lintCrfobjectID, lintVisitID, lintSectionID, lintFieldID, lintMRRowID, lstrOldValue, lstrNewValue, lstrSectionName, lintVersionID, lstrFieldName, lstrFieldLabel, lstrFieldCodeList, objDBHelper, objTrans);
                                    // For Grouping Slider
                                    if (Convert.ToString(ViewState["GlobalUpdateID"]) != string.Empty)
                                    {
                                        //Copy Global Update entry to selected field value in table groupsliderfieldvalue
                                        string lstrTempFieldValue = lstrNewValue;
                                        if (lstrControlType.ToUpper() == "GROUPING SLIDER")
                                            objFieldMgmt.UpdateGUGroupingSliderFieldValue(lintCrfobjectID.ToString(), lintVisitID.ToString(), lintSectionID.ToString(), lintVersionID.ToString(), lstrFieldName, ref lstrTempFieldValue, objDBHelper, objTrans);
                                    }
                                    string lstrTremFieldData = lstrFieldName + " = " + lstrNewValue.Replace("'", "");
                                    objCRFHandler.UpdateChangeStatus(Convert.ToString(lintCrfobjectID), Convert.ToString(lintVisitID), Convert.ToString(lintSectionID), string.Empty, Convert.ToString(lintMRRowID), objDBHelper, objTrans, lstrTremFieldData);
                                    lblnIsDerivedField = objDerivedField.IsDerivedFieldFormulaSourceField(strTrialName, lintFieldID.ToString(), lintSectionID.ToString(), lintVisitID.ToString(), lintMRRowID, lintVersionID.ToString(), objDBHelper, objTrans);
                                    if (lblnIsDerivedField)
                                    {
                                        //lblnDFUpdate = objDerivedField.UpdateDerivedFieldValue(strTrialName, lintFieldID.ToString(), lintSectionID.ToString(), lintVisitID.ToString(), lintVersionID.ToString(), Convert.ToString(ViewState["SECTIONNAME"]), lstrNewValue, strLoginID, lintCrfobjectID.ToString(), lintMRRowID, false, strLanguage, objDBHelper, objTrans);
                                        lblnDFUpdate = objDerivedField.UpdateDerivedFieldValue(strTrialName, lintFieldID.ToString(), lintSectionID.ToString(), lintVisitID.ToString(), lintVersionID.ToString(), lstrSectionName, lstrNewValue, strLoginID, lintCrfobjectID.ToString(), lintMRRowID, false, strLanguage, objDBHelper, objTrans);
                                    }
                                    //if (lintMRRowID > 0)
                                    //{
                                    //    lblnReturn = objDBQuery.UpdateMREMissingField(strTrialName, strLoginID, strLanguage, lintCrfobjectID, lintVisitID, lintSectionID, lintMRRowID, lintVersionID, objDBHelper, objTrans);
                                    //}
                                    if (lintSectionID == 0)
                                    {

                                        lstrSectionName = objSecMgmt.GetSectionNameForSectionID(strTrialName, lintSectionID.ToString(), lintVersionID.ToString());
                                        objQuery.RaiseHeaderQuery(strTrialName, strLoginID, strLanguage, lintCrfobjectID.ToString(), lintVisitID.ToString(), lintSectionID.ToString(), lintVersionID.ToString(), lintFieldID.ToString(), lstrNewValue, lstrSectionName, objDBHelper, objTrans);
                                    }
                                    CFRules objCFRules = new CFRules();
                                    lblnCFRules = objCFRules.ExecuteCFRules(strTrialName, strLoginID, strLanguage, lintCrfobjectID, lintVisitID, lintSectionID, lintFieldID, lintMRRowID, lstrSectionName, lintVersionID, lstrDescription, lstrComments, objDBHelper, objTrans);
                                    lblnEventNotifier = true;
                                }
                            }
                        }
                    }  // End of For Loop Fields
                    if (Convert.ToString(ViewState["GlobalUpdateID"])!=string.Empty)
                    {
                        objGlobalUpdate.UpdateGlobalUpdateStatus(strTrialName, strLanguage, Convert.ToString(ViewState["QUERYID"]), strLoginID, objDBHelper, objTrans);
                    }

                    //Executing CS Rules when resolving for the query for the field leve, bvelu
                    //if (pstrType == "Commit")
                    if (lblnUpdateFieldValue && lblnEventNotifier)
                    {
                        objSecMgmt.GetCSRules(strTrialName, lintVisitID.ToString(), lintSectionID.ToString(), lintVersionID.ToString(), objDBHelper, ref dtblCSRules);
                        if (dtblCSRules.Rows.Count > 0)
                        {
                            //FieldManagement objFldMgmt = new FieldManagement();
                            DataTable pdtblData = new DataTable();
                            //objFldMgmt.GetFieldInfo(strTrialName, lintSectionID.ToString(), lintVersionID.ToString(), ref dtblSREFieldList, objDBHelper);
                            objSecMgmt.ExecuteCSRules(strTrialName, lintCrfobjectID.ToString(), lintVisitID.ToString(), lintSectionID.ToString(), lintVersionID.ToString(),
                                dtblCSRules, null, pdtblData, objDBHelper, objTrans);
                        }
                    }
                    //To UnMonitor a monitored Section or field when query has been committed
                    if (pstrType == "Commit")
                    {
                        if (lstrOldValue != lstrNewValue)
                        {
                            FieldManagement objFldMgmt = new FieldManagement();
                            if (hinhSectionMonitored.Value == "true")
                                objFldMgmt.UnMonitor(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["FIELDID"]), strLoginID, strLanguage, "SECTION", "Un-Monitored$#%$ Due To Query Commmit", Convert.ToString(ViewState["VERSIONID"]), Convert.ToString(ViewState["RES_MSG_UNMONITORQUERYCOMMIT"]), objTrans);
                            if (hinhFieldMonitored.Value == "true")
                                objFldMgmt.UnMonitor(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["FIELDID"]), strLoginID, strLanguage, "FIELD", "Un-Monitored$#%$ Due To Query Commmit", Convert.ToString(ViewState["VERSIONID"]), Convert.ToString(ViewState["RES_MSG_UNMONITORQUERYCOMMIT"]), objTrans);
                        }
                    }
                    //To UnMonitor a monitored Section or field when query has been committed
                    if (pstrType == "Accept" && lblnCommitAfterAccept)
                    {
                        if (lstrOldValue != lstrNewValue)
                        {
                            FieldManagement objFldMgmt = new FieldManagement();
                            if (hinhSectionMonitored.Value == "true")
                                objFldMgmt.UnMonitor(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["FIELDID"]), strLoginID, strLanguage, "SECTION", "Un-Monitored$#%$ Due To Query Commmit", Convert.ToString(ViewState["VERSIONID"]), Convert.ToString(ViewState["RES_MSG_UNMONITORQUERYCOMMIT"]), objTrans);
                            if (hinhFieldMonitored.Value == "true")
                                objFldMgmt.UnMonitor(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["FIELDID"]), strLoginID, strLanguage, "FIELD", "Un-Monitored$#%$ Due To Query Commmit", Convert.ToString(ViewState["VERSIONID"]), Convert.ToString(ViewState["RES_MSG_UNMONITORQUERYCOMMIT"]), objTrans);
                        }
                    }
                } // End of IF statement to Udpate field
                objTrans.Commit();
                //CR#1492 - Cross section queries for SRE and MRE are getting resolved when resolving other queries in the section
                //bvelu, May 6th,2016
                string strQueueMsg = string.Empty;
                //Resolve all the queries and 
                if (lblnUpdateFieldValue && lblnEventNotifier)
                {
                    string strQueryID = Convert.ToString(ViewState["QUERYID"]);
                    //Close the Queries asssociated with the fields (Cross-Sectional Queries)
                    objQuery.CloseSourceQueries(strTrialName, strQueryID, lstrComments, strLoginID, objDBHelper, ref strQueueMsg);
                }

                if (lblnUpdateFieldValue == true)
                {
                    if (lblnEventNotifier)
                    {
                        if (strQueueMsg != "")
                        {
                            int nLen = strQueueMsg.Length;
                            strQueueMsg = strQueueMsg.Remove(nLen - 1);
                            string[] strSplit = strQueueMsg.Split('#');
                            int iSplitCnt = strSplit.Count();
                            if (iSplitCnt > 0)
                            {
                                for (int i = 0; i < iSplitCnt; i++)
                                {
                                    objEventNotifier.PostMessage(strTrialName, QueueName.EventQueue, strSplit[i].ToString());
                                }
                            }
                        }
                        else
                        {
                            strQueueMessage = "1000;EDITCHECKS;" + lintCrfobjectID.ToString() + ";" + strTrialName + ";" + lintVisitID.ToString() + ";" + lintSectionID.ToString();
                            //if (lintMRRowID > 0)
                            strQueueMessage = strQueueMessage + ";0;2";
                            objEventNotifier.PostMessage(strTrialName, QueueName.EventQueue, strQueueMessage);
                        }

                    }
                }
            }
            catch (Exception ExUpdateQueryStatus)
            {
                if (objTrans!=null)
                    objTrans.Rollback();
                AccLogHandler.LogPageException(strTrialName, ExUpdateQueryStatus);
            }
            finally
            {
            }
            cboComments.SelectedIndex = -1;
            txtComments.Text = string.Empty;
            Localization();
            GetQueryDetail();
            GetAuditTrialLogInfo();
            Session["QRYACTIONDONE"] = "YES";
            //hinhCloseWindow.Value = "1";
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAuditTrialLogInfo
        Description : This Method is used to get Globsal Update Audit Trial
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetAuditTrialLogInfo()
        {
            try
            {
                DBQuery objDBQuery = new DBQuery();
                dbgAuditTrial.DataSource = objDBQuery.GetQueryAuditTrial(strTrialName, 0, Convert.ToString(Session["TimeDiffGMT"]), 'Q', Convert.ToInt32(ViewState["QUERYID"]));
                dbgAuditTrial.DataBind();
            }
            catch (Exception ExGetAuditTrialLogInfo)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetAuditTrialLogInfo);
            }
            finally
            {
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
            //2000	1	View queries.
            //2001	2	Raise queries.  
            //2002	3	Review automatic queries
            //2003	4	Print queries.
            //2004	5	Close queries.  
            //2005	6	Answer queries.  
            //2006	7	Approve queries.  
            //2007	8	Commit queries.  
            //2008	9	Add Comments to Queries.  
            //2009	10	Query Requires QC .  
            //2010	11	Final QC.  
            //2011	12	Change Printed Status 
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2000,2001,2002,2003,2004,2005,2006,2007,2008,2009,2011");
                if (dtblRole.Rows.Count > 0)
                {
                    strViewPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["ViewPermission"] = strViewPermission;
                    ViewState["RAISE"] = dtblRole.Rows[1]["PERMISSION"].ToString();
                    ViewState["REVIEWAUTOMATIC"] = dtblRole.Rows[2]["PERMISSION"].ToString();
                    ViewState["PRINT"] = dtblRole.Rows[3]["PERMISSION"].ToString();
                    ViewState["CLOSE"] = dtblRole.Rows[4]["PERMISSION"].ToString();
                    ViewState["ANSWER"] = dtblRole.Rows[5]["PERMISSION"].ToString();
                    ViewState["APPROVE"] = dtblRole.Rows[6]["PERMISSION"].ToString();
                    ViewState["COMMIT"] = dtblRole.Rows[7]["PERMISSION"].ToString();
                    ViewState["ADDCOMMENTS"] = dtblRole.Rows[8]["PERMISSION"].ToString();
                    ViewState["QUERYREQUIRESQC"] = dtblRole.Rows[9]["PERMISSION"].ToString();
                    //ViewState["FINALQC"] = dtblRole.Rows[10]["PERMISSION"].ToString();
                    ViewState["CHANGEPRINTEDSTATUS"] = dtblRole.Rows[10]["PERMISSION"].ToString();
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetPermissions);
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
                //ViewState["RULEID"] = string.Empty;
                //ViewState["QUERYID"] = "0";
                if (Convert.ToString(Request["QUERYID"]) != null)
                    ViewState["QUERYID"] = Convert.ToString(Request["QUERYID"]);
                if (Convert.ToString(Request["GlobalUpdateID"]) != null)
                    ViewState["GlobalUpdateID"] = Convert.ToString(Request["GlobalUpdateID"]);

                ViewState["PageType"] = string.Empty;
                if (Convert.ToString(Request["PageType"]) != null)
                    ViewState["PageType"] = Convert.ToString(Request["PageType"]);
                intQueryID = Convert.ToInt32(ViewState["QUERYID"]);
                if (Convert.ToString(ViewState["ViewPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strViewPermission = ViewState["ViewPermission"].ToString();
                }
                if (ViewState["PageType"].ToString() == "PAPERQUERYVIEW")
                    cmdEdit.Visible = true;
                else
                    cmdEdit.Visible = false;
                pnlApproval.Visible = false;
                if (Session["QRYACTIONDONE"] != null)
                    Session.Remove("QRYACTIONDONE");

                #region RoleBasedQueryAccess
                
                Common objCommon = new Common();
                XmlDocument objXMLDoc = new XmlDocument();
                objCommon.GetDataFromConfig(strTrialName, ref objXMLDoc);
                XmlNode objXmlNode = objXMLDoc.SelectSingleNode("configuration/crf/rolebasedquery");
                if (objXmlNode != null)
                { 
                    if(objXmlNode.InnerText.Trim().ToUpper() == "YES")
                        bRoleBasedQueryConfig = true;
                }
                #endregion

                XmlNode objXmlNode1 = objXMLDoc.SelectSingleNode("configuration/crf/answer-commit");
                if (objXmlNode1 != null)
                {
                    if (objXmlNode1.InnerText.Trim().ToUpper() == "YES")
                        bAnswerCommit = true;
                }
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogPageException(strTrialName, exInitialize);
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
            int lintLoop = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources.Rows.Clear();
                string[] strarrResourceId = new string[47];
                strarrResourceId[0] = "RES_GLBLUPD_FORM_PAGE_HEADER";
                strarrResourceId[1] = "RES_LBL_EDITDESCRIPTION";
                strarrResourceId[2] = "RES_LBL_QRYCLS_FLDS";
                strarrResourceId[3] = "RES_LBL_EDTQRY_ORVAL";
                strarrResourceId[4] = "RES_LBL_EDTQRY_NEWVAL";
                strarrResourceId[5] = "RES_GLBLUPD_AUDTRL";
                strarrResourceId[6] = "RES_LBL_PQRYLST_QRYID";
                strarrResourceId[7] = "RES_GLBL_UPDTUNDO_BTN_TXT";
                strarrResourceId[8] = "RES_LBL_CANCEL";
                strarrResourceId[9] = "RES_MSG_CLOSEQUERY_ALERT";
                strarrResourceId[10] = "RES_LBL_EDTQRY_QRYDESC";
                strarrResourceId[11] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[12] = "RES_LBL_EDIT";
                strarrResourceId[13] = "RES_LBL_RADIOYES";
                strarrResourceId[14] = "RES_LBL_RADIONO";
                strarrResourceId[15] = "RES_LBL_QCHK_APPR";
                strarrResourceId[16] = "RES_LBL_QRYREVW_REVQR";
                strarrResourceId[17] = "RES_LBL_ANSWERQUERY";
                strarrResourceId[18] = "RES_LBL_APPROVEANSWER";
                strarrResourceId[19] = "RES_LBL_COMMITTODB";
                strarrResourceId[20] = "RES_LBL_QCFINAL";
                strarrResourceId[21] = "RES_LBL_PAPQRY_PAGE_HEADER";
                strarrResourceId[22] = "RES_LBL_QCPENDING";
                strarrResourceId[23] = "RES_LBL_VALUESCHANGEDQUERYRAISED";
                strarrResourceId[24] = "RES_LBL_QCHK_PAGE_HEADER"; //QC Check
                strarrResourceId[25] = "RES_MSG_QUERYEXISTSFORDISAPPEARFIELDS"; //Commit Confirm Message
                strarrResourceId[26] = "RES_BTN_SAVE";
                strarrResourceId[27] = "RES_BTN_OK";
                strarrResourceId[28] = "RES_LBL_COMMIT";
                strarrResourceId[29] = "RES_LBL_ACCEPT";
                strarrResourceId[30] = "RES_BTN_REJECT";
                strarrResourceId[31] = "RES_BTN_CLOSE";
                strarrResourceId[32] = "RES_LBL_PRINT";
                strarrResourceId[33] = "RES_BTN_SUBMIT";
                strarrResourceId[34] = "RES_LBL_SELECT";
                strarrResourceId[35] = "RES_LBL_DATAENTRYERROR";
                strarrResourceId[36] = "RES_LBL_DATANOTAVAILABLE";
                strarrResourceId[37] = "RES_LBL_CHANGEDINFO";
                strarrResourceId[38] = "RES_LBL_DATAISCORRECT";
                strarrResourceId[39] = "RES_LBL_OTHERSSPECIFYREASON";
                strarrResourceId[40] = "RES_LBL_PAPQRY_ADDMORE";
                strarrResourceId[41] = "RES_LBL_COMMENTS";
                strarrResourceId[42] = "RES_LBL_ROW";
                strarrResourceId[43] = "RES_LBL_UNMONITORQUERYCOMMIT";
                strarrResourceId[44] = "RES_MSG_UNMONITORQUERYCOMMIT";
                strarrResourceId[45] = "RES_MSG_RESPPROVD";
                strarrResourceId[46] = "RES_LBL_QRYCLS_PAGE_HEADER";
                //RES_LBL_QRYREVW_REVQR
                //RES_LBL_ANSWERQUERY
                //RES_LBL_APPROVEANSWER
                //RES_LBL_COMMITTODB  -  Current Status - Approved (R) and Next Staus - Resolved (S)
                //RES_LBL_QCFINAL - Current Staus - Resolved (S) and Next Staus - QCFINAL (E)
                //RES_LBL_PAPQRY_PAGE_HEADER  - Current Staus QCFINAL (E) and No more Next Status


                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblSubHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_EDITDESCRIPTION"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgFieldList.Columns[0].HeaderText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                dbgFieldList.Columns[1].HeaderText = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                dbgFieldList.Columns[2].HeaderText = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblAuditTrial.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_PQRYLST_QRYID"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                hinhCommentsErrMsg.Value = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                lblDescription.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                vsumGlobalUpdate.HeaderText = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblSubHeading.Text = ViewState["RES_LBL_EDITDESCRIPTION"].ToString();
                cmdEdit.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                rdlApprovalRequired.Items[0].Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                rdlApprovalRequired.Items[1].Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                lblApprovalRequired.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_QRYREVW_REVQR"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ANSWERQUERY"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_APPROVEANSWER"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_COMMITTODB"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_QCFINAL"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_PAPQRY_PAGE_HEADER"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_QCPENDING"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_VALUESCHANGEDQUERYRAISED"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_QCHK_PAGE_HEADER"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_QUERYEXISTSFORDISAPPEARFIELDS"] = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();

                cmdSave.Text = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                cmdOk.Text = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                cmdCommit.Text = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                cmdAccept.Text = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                cmdReject.Text = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                cmdClose.Text = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                cmdPrint.Text = dtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                cmdSubmit.Text = dtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                ListItem liSelect = new ListItem(dtblResources.Rows[34]["RESOURCEVALUE"].ToString(), "Select");
                ListItem liDataEntryError = new ListItem(dtblResources.Rows[35]["RESOURCEVALUE"].ToString(), "Data Entry Error");
                ListItem liDatanotAvailable = new ListItem(dtblResources.Rows[36]["RESOURCEVALUE"].ToString(), "Data Not Available");
                ListItem liChangedInformation = new ListItem(dtblResources.Rows[37]["RESOURCEVALUE"].ToString(), "Changed Information");
                ListItem liDataIsCorrect = new ListItem(dtblResources.Rows[38]["RESOURCEVALUE"].ToString(), "Data is Correct");
                ListItem liOther = new ListItem(dtblResources.Rows[39]["RESOURCEVALUE"].ToString(), "If Other, Specify reason in comments below");
                ViewState["RES_LBL_PAPQRY_ADDMORE"] = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_COMMENTS"] = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ROW"] = dtblResources.Rows[42]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_UNMONITORQUERYCOMMIT"] = dtblResources.Rows[43]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_UNMONITORQUERYCOMMIT"] = dtblResources.Rows[44]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_RESPPROVD"] = dtblResources.Rows[45]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_QRYCLS_PAGE_HEADER"] = dtblResources.Rows[46]["RESOURCEVALUE"].ToString();
                cboComments.Items.Clear();
                cboComments.Items.Add(liSelect);
                cboComments.Items.Add(liDataEntryError);
                cboComments.Items.Add(liDatanotAvailable);
                cboComments.Items.Add(liChangedInformation);
                cboComments.Items.Add(liDataIsCorrect);
                cboComments.Items.Add(liOther);

                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_USERNAME", "RES_LBL_QUERYHIST_ACTION", "RES_LBL_DATEANDTIME", "RES_LBL_QUERYHIST_COMMENT" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                for (lintLoop = 0; lintLoop < dtblResources.Rows.Count; lintLoop++)
                {
                    dbgAuditTrial.Columns[lintLoop].HeaderText = dtblResources.Rows[lintLoop]["RESOURCEVALUE"].ToString();
                }
                #endregion "Grid Header Localization"
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
            }
            finally
            {
                dtblResources.Dispose();
            }
        }
        protected void dbgAuditTrial_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblUserName = (Label)e.Row.Cells[0].FindControl("lblUserName");
                    Label lblAction = (Label)e.Row.Cells[1].FindControl("lblAction");
                    Label lblDateTime = (Label)e.Row.Cells[2].FindControl("lblDateTime");
                    Label lblComment = (Label)e.Row.Cells[3].FindControl("lblComment");

                    lblUserName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME"));
                    if (lblUserName.Text.Trim() == string.Empty)
                    {
                        lblUserName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    }
                    lblAction.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DESCRIPTION"));
                    lblDateTime.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TIMESTAMP"));

                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RESPONSEPROVIDED")) != string.Empty)
                        lblComment.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENTS")) + "." + Convert.ToString(ViewState["RES_MSG_RESPPROVD"]) + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RESPONSEPROVIDED"));
                    else
                        lblComment.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENTS"));
                }
            }
            catch(Exception ExdbgAuditTrialRowDataBound)
            {
                AccLogHandler.LogPageException(strTrialName, ExdbgAuditTrialRowDataBound);
            }
        }

        protected void dbgFieldList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strField = string.Empty;
            string lstrNextQueryStatus = string.Empty;
            DBQuery objDBQuery = new DBQuery();
            FieldManagement objFieldMgmt = new FieldManagement();
            string lstrControlType = string.Empty;
            string lstrCRFOBjectID = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    Label lblFields = (Label)e.Row.Cells[0].FindControl("lblFields");
                    //HiddenField hinhCRFObjectID = (HiddenField)e.Row.Cells[0].FindControl("hinhCRFObjectID");
                    HiddenField hinhFieldID = (HiddenField)e.Row.Cells[0].FindControl("hinhFieldID");
                    HiddenField hinhVisitID = (HiddenField)e.Row.Cells[0].FindControl("hinhVisitID");
                    HiddenField hinhSectionID = (HiddenField)e.Row.Cells[0].FindControl("hinhSectionID");
                    HiddenField hinhSourceField = (HiddenField)e.Row.Cells[0].FindControl("hinhSourceField");
                    HiddenField hinhFieldDataType = (HiddenField)e.Row.Cells[0].FindControl("hinhFieldDataType");
                    HiddenField hinhFieldName = (HiddenField)e.Row.Cells[0].FindControl("hinhFieldName");
                    HiddenField hinhFieldLabel = (HiddenField)e.Row.Cells[0].FindControl("hinhFieldLabel");
                    HiddenField hinhFieldCodeList = (HiddenField)e.Row.Cells[0].FindControl("hinhFieldCodeList");
                    HiddenField hinhGlobalUpdateID = (HiddenField)e.Row.Cells[0].FindControl("hinhGlobalUpdateID ");
                    HiddenField hinhMRROWID = (HiddenField)e.Row.Cells[0].FindControl("hinhMRROWID");

                    PlaceHolder plhField = (PlaceHolder)e.Row.Cells[2].FindControl("plhField");
                    Label lblOriginalValue = (Label)e.Row.Cells[1].FindControl("lblOriginalValue");
                    HiddenField hinhOriginalValue = (HiddenField)e.Row.Cells[1].FindControl("hinhOriginalValue");
                    Label lblNewValue = (Label)e.Row.Cells[2].FindControl("lblNewValue");
                    HiddenField hinhNewValue = (HiddenField)e.Row.Cells[2].FindControl("hinhNewValue");
                    // lblFields.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITNAME")) + " >> " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME")) + " >> " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDLABEL"));
                    hinhFieldID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDID"));
                    ViewState["FIELDID"] = hinhFieldID.Value;
                    hinhVisitID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITID"));
                    ViewState["VISITID"] = hinhVisitID.Value;
                    hinhSectionID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONID"));
                    ViewState["SECTIONID"] = hinhSectionID.Value;
                    hinhFieldDataType.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DATATYPE"));

                    hinhOriginalValue.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ORIGINALVALUE"));
                    hinhNewValue.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NEWVALUE"));

                    lblOriginalValue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ORIGINALVALUEDISP"));
                    lblNewValue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NEWVALUEDISP"));

                    //ViewState["CRFOBJECTID"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CRFOBJECTID"));
                    //hinhCRFObjectID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CRFOBJECTID"));
                    hinhFieldName.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDNAME"));
                    hinhFieldLabel.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDLABEL"));
                    hinhFieldCodeList.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CODELIST"));
                    hinhMRROWID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MR_ROWID"));
                    ViewState["QUERYDESCRIPTION"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYDESCRIPTION"));
                    ViewState["SITEIDENTIFIER"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    ViewState["SITEID"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    ViewState["SITETYPE"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITETYPE"));
                    ViewState["STATUS"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));
                    ViewState["SECTIONNAME"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME"));
                    ViewState["VERSIONID"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID"));
                    ViewState["RULEID"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RULEID"));
                    lstrCRFOBjectID = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CRFOBJECTID"));
                    lstrNextQueryStatus = objDBQuery.GetQueryNextStatus(strTrialName, Convert.ToString(ViewState["SITETYPE"]), Convert.ToString(ViewState["STATUS"]));
                    lstrControlType = objFieldMgmt.GetControlTypeForFieldID(strTrialName, Convert.ToInt32(hinhSectionID.Value), Convert.ToString(hinhFieldID.Value), Convert.ToInt32(ViewState["VERSIONID"]));
                    lblFields.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITNAME")) + " >> " +
                                   Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONLABEL")) + " >> " +
                                   Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDLABEL"));
                    if (Convert.ToInt32(hinhMRROWID.Value) > 0)
                        lblFields.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITNAME")) + " >> " +
                                   Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONLABEL")) + " >> " +
                                   Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDLABEL")) + " >> " + Convert.ToString(ViewState["RES_LBL_ROW"]) + hinhMRROWID.Value;
                    ViewState["IMAGEVISITID"] = string.Empty;
                    if (lstrControlType.ToUpper() == "IMAGEMAP")
                    {
                        ViewState["IMAGEVISITID"] = hinhVisitID.Value.Trim();
                        string lstrOriginalValue = string.Empty;
                        string lstrNewValue = string.Empty;
                        objFieldMgmt.GetDecodedQueryValueForImageFields(strTrialName, lstrCRFOBjectID, Convert.ToString(hinhSectionID.Value), Convert.ToInt32(ViewState["QUERYID"]), Convert.ToString(ViewState["VERSIONID"]), ref lstrOriginalValue, ref lstrNewValue);
                        lblOriginalValue.Text = lstrOriginalValue;
                        lblNewValue.Text = lstrNewValue;
                    }
                    if (Convert.ToInt32(ViewState["ANSWER"]) == 1 && lstrNextQueryStatus == "U" && Convert.ToString(ViewState["GlobalUpdateID"]) == string.Empty)
                    {
                        objCRFHandler.GetField(strTrialName, Convert.ToInt32(ViewState["CRFOBJECTID"]), Convert.ToInt32(hinhVisitID.Value), Convert.ToInt32(hinhSectionID.Value), Convert.ToInt32(hinhFieldID.Value), Convert.ToInt32(ViewState["VERSIONID"]), Convert.ToInt32(hinhMRROWID.Value), hinhFieldName.Value.Trim(),ResolvePage.QueryResolve, ref strField);
                        if (strField != string.Empty)
                            lblNewValue.Text = strField;

                        if (Convert.ToInt32(hinhMRROWID.Value) == 0)
                        {
                            strISMRASSRE = "0";
                            strChangeMissingFieldId = hinhFieldName.Value.Trim() + Convert.ToString(ViewState["SECTIONID"]) + Convert.ToString(ViewState["VISITID"]);
                        }
                        else
                        {
                            strISMRASSRE = "1";
                            strChangeMissingFieldId = "MRSR_" + hinhFieldName.Value.Trim() + "_" + Convert.ToString(ViewState["FIELDID"]) + "_" + Convert.ToString(ViewState["VISITID"]) + "_" + Convert.ToString(ViewState["SECTIONID"]) + "_" + Convert.ToString(hinhMRROWID.Value);
                            strMRASSREFieldID = Convert.ToString(ViewState["FIELDID"]) + "_" + Convert.ToString(ViewState["VISITID"]) + "_" + Convert.ToString(ViewState["SECTIONID"]) + "_" + Convert.ToString(hinhMRROWID.Value);
                        }
                    }
                }
            }
            catch (Exception ExdbgFieldListRowDataBound)
            {
                AccLogHandler.LogPageException(strTrialName, ExdbgFieldListRowDataBound);
            }
            finally
            {
                objDBQuery = null;
            }
        }

        protected void cmdSave_Click(object sender, EventArgs e)
        {
            UpdateQueryStatus("Save");
        }

        protected void cmdAccept_Click(object sender, EventArgs e)
        {
            UpdateQueryStatus("Accept");
        }

        protected void cmdReject_Click(object sender, EventArgs e)
        {
            UpdateQueryStatus("Reject");
        }

        protected void cmdClose_Click(object sender, EventArgs e)
        {
            UpdateQueryStatus("Close");
        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            UpdateQueryStatus("Answer");
            if(bAnswerCommit)
                UpdateQueryStatus("Commit");
        }

        protected void cmdCommit_Click(object sender, EventArgs e)
        {
            UpdateQueryStatus("Commit");
        }

        protected void cmdEdit_Click(object sender, EventArgs e)
        {
            string strPath = "EditQuery.aspx?QUERYID=" + Convert.ToString(ViewState["QUERYID"]);
            Response.Redirect(strPath);
        }

        private void WriteToLog(string p_logMessage)
        {

            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText(@"C:\\QueryWorkFlow.txt");
                logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), p_logMessage);
                logStreamWriter.Close();
            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }

        }
    }
}