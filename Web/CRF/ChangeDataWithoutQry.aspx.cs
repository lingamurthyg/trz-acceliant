/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Visits.cs
Type : Business Object 
Description : This class is used to do change data without query.
Author : Prabhakaran.K 
Copyright : Trianz
Current Version : 0.00
Created on : 1-Aug-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.IO;
using System.Data;
using Acceliant.EventHandler;

namespace Acceliant.CRF
{
    public partial class ChangeDataWithoutQry : System.Web.UI.Page
    {
        GlobalizationManager objGlobal = new GlobalizationManager();
        string strResourceDesc = string.Empty;
        string strResourceValue = string.Empty;
        public string strColor = string.Empty;
        public string strChangeMissingFieldId = string.Empty;
        public string strISMRASSRE = string.Empty;
        public string strMRASSREFieldID = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {

            try
            {
                //hinhCloseWindow.Value = "0";
                if (Convert.ToString(Session["LoginID"]) == string.Empty && Convert.ToString(Session["TrialName"]) == string.Empty)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), Guid.NewGuid().ToString(), "window.parent.location.href='../Portal/SessionExpiry.aspx';", true);
                    return;
                }
                if (!IsPostBack)
                {
                    Initialize();
                    //Validate Session
                    CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    bool blnStatus = false;
                    blnStatus = objLogin.ValidateSession(ViewState["TRIALNAME"].ToString(), ViewState["LOGINID"].ToString(), Session["SESSIONID"].ToString());
                    if (!blnStatus)
                    {
                        Session["TranID"] = "CTP004";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + ViewState["TRIALNAME"].ToString() + "');", true);
                        return;
                    }
                    if (Request.QueryString["TRANID"] != null)
                    {
                        CheckTranID(Request.QueryString["TRANID"].ToString());
                    }
                    Localization();
                    GetFieldInfo();
                    CheckSecFieldMonitored();
                }
                cmdSubmit.Attributes.Add("onclick", "javascript:return Validate();");
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), exPageLoad);
            }
        }
        private void CheckSecFieldMonitored()
        {
            FieldManagement objFldMgmt = new FieldManagement();
            string strSectionMonitored = string.Empty;
            string strFieldMonitored = string.Empty;
            try
            {
                objFldMgmt.CheckMonitorStatus(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["FIELDID"]), ref strSectionMonitored, ref strFieldMonitored);
                hinhSectionMonitored.Value = strSectionMonitored;
                hinhFieldMonitored.Value = strFieldMonitored;
            }
            catch (Exception ExCheckSecFieldMonitored)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExCheckSecFieldMonitored);
            }

        }

        private void CheckTranID(string pstrTranID)
        {
            try
            {
                string strAlertMessage = string.Empty;
                switch (pstrTranID)
                {
                    case "CT001":
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ClosePage('" + ViewState["CRFOBJECTID"].ToString() + "'," +
                                                            "'" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "')", true);
                        break;
                }
            }
            catch (Exception ExCheckTranID)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExCheckTranID);
            }
        }

        private void GetFieldInfo()
        {
            try
            {
                FieldManagement objFldMgmt = new FieldManagement();
                DataTable dtblFieldInfo = new DataTable();
                CRFHandler objCRFHandler = new CRFHandler();
                string strField = string.Empty;
                string strFieldName = string.Empty;

                if (ViewState["FIELDID"] != null)
                {

                    if (ViewState["MRROWID"] == null)
                    {
                        if (Convert.ToString(ViewState["FROMPAGE"]).ToUpper() == "HEADER")
                        {
                            objFldMgmt.GetSREFieldDetailsForFieldID(ViewState["TRIALNAME"].ToString(), "0", ViewState["FIELDID"].ToString(),
                                        ViewState["VERSIONID"].ToString(), ref dtblFieldInfo);
                        }
                        else
                        {
                            objFldMgmt.GetSREFieldDetailsForFieldID(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["FIELDID"].ToString(),
                                                                    ViewState["VERSIONID"].ToString(), ref dtblFieldInfo);
                        }
                        lblFieldLabel.Text = dtblFieldInfo.Rows[0]["FIELDLABEL"].ToString();
                        strFieldName = dtblFieldInfo.Rows[0]["FIELDNAME"].ToString();
                        ViewState["FIELDNAME"] = strFieldName;
                        string lstrSectionId = Convert.ToString(ViewState["SECTIONID"]);
                        string lstrVisitId = Convert.ToString(ViewState["VISITID"]);
                        if (Convert.ToString(ViewState["FROMPAGE"]).ToUpper() == "HEADER")
                        {
                            if (Convert.ToString(Session["SectionIDforGU"]) != string.Empty)
                            {
                                lstrSectionId = Convert.ToString(Session["SectionIDforGU"]);
                            }
                            if (Convert.ToString(Session["VisitIDforGU"]) != string.Empty)
                            {
                                lstrVisitId = Convert.ToString(Session["VisitIDforGU"]);
                            }
                        }

                        objCRFHandler.GetField(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["CRFOBJECTID"].ToString()),
                                             Convert.ToInt32(lstrVisitId), Convert.ToInt32(lstrSectionId),
                                            Convert.ToInt32(ViewState["FIELDID"].ToString()), Convert.ToInt32(ViewState["VERSIONID"].ToString()),
                                            0, strFieldName, ResolvePage.ChangeDataWithoutQuery, ref strField);
                        strISMRASSRE = "0";
                        strChangeMissingFieldId = Convert.ToString(ViewState["FIELDNAME"]) + Convert.ToInt32(ViewState["SECTIONID"].ToString()) + Convert.ToInt32(ViewState["VISITID"].ToString());

                    }
                    else
                    {
                        string strMRFieldNames = string.Empty;
                        string strMRField = string.Empty;
                        objFldMgmt.GetMREFieldDetailsForFieldIDs(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["FIELDID"].ToString(),
                                                               ViewState["VERSIONID"].ToString(), ref dtblFieldInfo);
                        foreach (DataRow drow in dtblFieldInfo.Rows)
                        {
                            strMRField = string.Empty;
                            lblFieldLabel.Text += drow["COLUMNLABEL"].ToString() + ",";
                            strMRFieldNames += drow["COLUMNNAME"].ToString() + ",";
                            objCRFHandler.GetField(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["CRFOBJECTID"].ToString()),
                                          Convert.ToInt32(ViewState["VISITID"].ToString()), Convert.ToInt32(ViewState["SECTIONID"].ToString()),
                                          Convert.ToInt32(drow["COLUMNID"].ToString()), Convert.ToInt32(ViewState["VERSIONID"].ToString()),
                                          Convert.ToInt32(ViewState["MRROWID"].ToString()), drow["COLUMNNAME"].ToString(), ResolvePage.ChangeDataWithoutQuery, ref strMRField);
                            strField += strMRField;
                        }
                        lblFieldLabel.Text = lblFieldLabel.Text.TrimEnd(',');
                        strMRFieldNames = strMRFieldNames.TrimEnd(',');
                        ViewState["FIELDNAME"] = strMRFieldNames;
                        strISMRASSRE = "1";
                        strChangeMissingFieldId = "MRSR_" + Convert.ToString(ViewState["FIELDNAME"]) + "_" + Convert.ToString(ViewState["FIELDID"]) + "_" + Convert.ToString(ViewState["VISITID"]) + "_" + Convert.ToString(ViewState["SECTIONID"]) + "_" + Convert.ToString(ViewState["MRROWID"]);
                        strMRASSREFieldID = Convert.ToString(ViewState["FIELDID"]) + "_" + Convert.ToString(ViewState["VISITID"]) + "_" + Convert.ToString(ViewState["SECTIONID"]) + "_" + Convert.ToString(ViewState["MRROWID"]);
                    }
                    divField.InnerHtml = strField;
                }
            }
            catch (Exception ExGetFieldInfo)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExGetFieldInfo);
            }
        }

        private void Initialize()
        {
            try
            {
                ViewState["LOGINID"] = Session["LoginID"];
                ViewState["TRIALNAME"] = Session["TrialName"];
                ViewState["LANGUAGE"] = Session["Language"];
                ViewState["ROLEID"] = Session["RoleID"];
                strColor = Session["COLOR"].ToString();

                if (Convert.ToString(Request["FROMPAGE"]) != null)
                {
                    ViewState["FROMPAGE"] = Convert.ToString(Request["FROMPAGE"]);
                    hinhSectionType.Value = Convert.ToString(ViewState["FROMPAGE"]);
                }

                ViewState["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"];
                ViewState["SECTIONID"] = Request.QueryString["SECTIONID"];
                ViewState["VISITID"] = Request.QueryString["VISITID"];
                ViewState["FIELDID"] = Request.QueryString["FIELDID"];
                ViewState["DEVICETYPE"] = Request.UserAgent.IndexOf("Windows NT") > -1 ? "Desktop" : "Tablet PC";
                ViewState["MRROWID"] = Request.QueryString["MRROWID"];

                if (Convert.ToString(Request["VERSIONID"]) != null)
                    ViewState["VERSIONID"] = Convert.ToString(Request["VERSIONID"]);
                else
                {
                    string lstrVersionID = string.Empty;
                    SectionManagement objSection = new SectionManagement();
                    objSection.GetDeployedVersionID(Convert.ToString(ViewState["TRIALNAME"]), ref lstrVersionID);
                    ViewState["VERSIONID"] = lstrVersionID;
                }

                if (Convert.ToString(ViewState["FROMPAGE"]).ToUpper() == "HEADER")
                {
                    if (Convert.ToString(Session["SectionIDforGU"]) != string.Empty)
                    {
                        ViewState["SECTIONID"] = Convert.ToString(Session["SectionIDforGU"]);
                    }
                    if (Convert.ToString(Session["VisitIDforGU"]) != string.Empty)
                    {
                        ViewState["VISITID"] = Convert.ToString(Session["VisitIDforGU"]);
                    }
                }


                hinhVersionID.Value = Convert.ToString(ViewState["VERSIONID"]);

                hinhCrfObjectID.Value = Convert.ToString(ViewState["CRFOBJECTID"]);
                hinhVisitID.Value = Convert.ToString(ViewState["VISITID"]);
                hinhSectionID.Value = Convert.ToString(ViewState["SECTIONID"]);


            }
            catch (Exception ExInitialize)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExInitialize);
            }
        }

        private void Localization()
        {
            string[] arrResourcelabels = { "RES_BTN_SUBMIT", "RES_LBL_CHANGEDATAWITHOUTQRY", "RES_MSG_COMMENTSAREMANDATORY", "RES_MSG_SUMMARYHEADING", "RES_MSG_SECUNMONITORWARNING", "RES_MSG_FIELDUNMONITORWARNING", "RES_MSG_UNMONITORCHANGEDATA" };
            try
            {
                DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), arrResourcelabels);
                cmdSubmit.Text = dtblResources.Select("RESOURCEID = 'RES_BTN_SUBMIT'")[0][1].ToString();
                lblHeader.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_CHANGEDATAWITHOUTQRY'")[0][1].ToString();
                hinhUserCommentsErrMsg.Value = dtblResources.Select("RESOURCEID = 'RES_MSG_COMMENTSAREMANDATORY'")[0][1].ToString();
                vsumUser.HeaderText = dtblResources.Select("RESOURCEID = 'RES_MSG_SUMMARYHEADING'")[0][1].ToString();
                hinhSectionUnmonitorMsg.Value = dtblResources.Select("RESOURCEID = 'RES_MSG_SECUNMONITORWARNING'")[0][1].ToString();
                hinhFieldUnmonitorMsg.Value = dtblResources.Select("RESOURCEID = 'RES_MSG_FIELDUNMONITORWARNING'")[0][1].ToString();
                ViewState["UnmonitorChangeDataMsg"] = dtblResources.Select("RESOURCEID = 'RES_MSG_UNMONITORCHANGEDATA'")[0][1].ToString();
            }
            catch (Exception exLocalization)
            {
                throw exLocalization;
            }
        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {            
            bool blnNav = false;
            IDbTransaction objTrans = null;
            DBHelper objDBHelper = null;
            IDbConnection objConn = null;
            Query objQuery = new Query();
            GlobalizationManager objGlobalization = new GlobalizationManager();
            strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_QURTOCOMMIT", ref strResourceDesc);
            try
            {
                string lstrQueryIDs = objQuery.GetAnsweredandApprovedQueriesForSubject(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), Convert.ToString(ViewState["FIELDID"]), string.Empty);
                if (lstrQueryIDs != string.Empty)
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ShowAlert('" + strResourceValue + lstrQueryIDs + "')", true);
                else
                {
                objDBHelper = new DBHelper(ViewState["TRIALNAME"].ToString(), SchemaName.TRIAL);
                objConn = objDBHelper.GetConnObject();
                objTrans = objConn.BeginTransaction();
                FieldManagement objFldMgmt = new FieldManagement();
                EventNotifier objEventNotify = new EventNotifier();
                string strFieldName = string.Empty;
                string strFieldValue = string.Empty;
                string strMissingValue = string.Empty;
                string strMissingReason = string.Empty;
                string pstrSectionId = hinhSectionID.Value.Trim();
                string pstrVisitId = hinhVisitID.Value.Trim();
                if (hinhSectionType.Value.Trim() == "HEADER")
                {
                    if (Convert.ToString(Session["SectionIDforGU"]) != string.Empty)
                    {
                        pstrSectionId = Convert.ToString(Session["SectionIDforGU"]);
                    }
                    if (Convert.ToString(Session["VisitIDforGU"]) != string.Empty)
                    {
                        pstrVisitId = Convert.ToString(Session["VisitIDforGU"]);
                    }
                }
                if (ViewState["MRROWID"] == null)
                {
                    FieldManagement objFieldMgmt = new FieldManagement();
                    string lstrControlType = objFieldMgmt.GetControlTypeForFieldID(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToInt32(pstrSectionId), Convert.ToString(ViewState["FIELDID"]), Convert.ToInt32(ViewState["VERSIONID"]));
                    string lstrFieldID = string.Empty;
                    if (lstrControlType.ToUpper() == "IMAGEMAP")
                    {
                        DataTable ldtblField = new DataTable();
                        objFieldMgmt.GetImageFieldInfo(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToString(pstrSectionId), Convert.ToString(ViewState["VERSIONID"]), ref ldtblField);
                        for (int lintFieldLoop = 0; lintFieldLoop < ldtblField.Rows.Count; lintFieldLoop++)
                        {
                            strFieldName = Convert.ToString(ldtblField.Rows[lintFieldLoop]["FIELDNAME"]) + pstrSectionId + pstrVisitId;
                            lstrFieldID = Convert.ToString(ldtblField.Rows[lintFieldLoop]["FIELDID"]);
                            if (Request[strFieldName] != null)
                            {
                                strFieldValue = Request[strFieldName].Trim();
                                if (strFieldValue == string.Empty)
                                {
                                    if (Request.Form["MissingData_" + strFieldName] != null)
                                    {
                                        if (Request.Form["MissingData_" + strFieldName].Trim() != "")
                                        {
                                            strMissingValue = Request.Form["MissingData_" + strFieldName];
                                            strMissingReason = Request.Form["MissingReason_" + strFieldName];
                                        }
                                    }
                                }
                            }
                            else
                            {
                                strFieldValue = string.Empty;
                            }                         
                                objFldMgmt.UpdateFieldValue(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["LOGINID"].ToString(),
                                                               ViewState["DEVICETYPE"].ToString(), ViewState["CRFOBJECTID"].ToString(), pstrVisitId,
                                                               pstrSectionId, Convert.ToString(ldtblField.Rows[lintFieldLoop]["FIELDID"]), Convert.ToString(ldtblField.Rows[lintFieldLoop]["FIELDNAME"]),
                                                               "0", ViewState["VERSIONID"].ToString(), strFieldValue, txtUserComments.Text.Trim(), "C", "RES_LBL_DATACHANGEWITHOUTQRY",
                                                               strMissingValue, strMissingReason,
                                                               objDBHelper, objTrans);

                        }
                    }
                    else
                    {
                        strFieldName = ViewState["FIELDNAME"].ToString() + pstrSectionId + pstrVisitId;

                        if (Request[strFieldName] != null)
                        {
                            strFieldValue = Request[strFieldName].Trim();
                            if (strFieldValue == string.Empty)
                            {
                                if (Request.Form["MissingData_" + strFieldName] != null)
                                {
                                    if (Request.Form["MissingData_" + strFieldName].Trim() != "")
                                    {
                                        strMissingValue = Request.Form["MissingData_" + strFieldName];
                                        strMissingReason = Request.Form["MissingReason_" + strFieldName];
                                    }
                                }
                            }

                            objFldMgmt.UpdateFieldValue(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["LOGINID"].ToString(),
                                                           ViewState["DEVICETYPE"].ToString(), ViewState["CRFOBJECTID"].ToString(), pstrVisitId,
                                                           pstrSectionId, ViewState["FIELDID"].ToString(), ViewState["FIELDNAME"].ToString(),
                                                           "0", ViewState["VERSIONID"].ToString(), strFieldValue, txtUserComments.Text.Trim(), "C", "RES_LBL_DATACHANGEWITHOUTQRY",
                                                           strMissingValue, strMissingReason,
                                                           objDBHelper, objTrans);
                        }
                        //Added to submit Missing values for radio
                        else
                        {
                            if (Request.Form["MissingData_" + strFieldName] != null)
                            {
                                if (Request.Form["MissingData_" + strFieldName].Trim() != "")
                                {
                                    strMissingValue = Request.Form["MissingData_" + strFieldName];
                                    strMissingReason = Request.Form["MissingReason_" + strFieldName];
                                }
                                objFldMgmt.UpdateFieldValue(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["LOGINID"].ToString(),
                                                          ViewState["DEVICETYPE"].ToString(), ViewState["CRFOBJECTID"].ToString(), pstrVisitId,
                                                          pstrSectionId, ViewState["FIELDID"].ToString(), ViewState["FIELDNAME"].ToString(),
                                                          "0", ViewState["VERSIONID"].ToString(), strFieldValue, txtUserComments.Text.Trim(), "C", "RES_LBL_DATACHANGEWITHOUTQRY",
                                                          strMissingValue, strMissingReason,
                                                          null, null);
                            }
                        }
                    }
                    //After Updating the Field Value, ExecuteCSRules based on the availability of CS RULES for the given field.
                    SectionManagement objSecMgmt = new SectionManagement();
                    DataTable dtblCSRules = new DataTable();
                    objSecMgmt.GetCSRules(ViewState["TRIALNAME"].ToString(), pstrVisitId, pstrSectionId, ViewState["VERSIONID"].ToString(), objDBHelper, ref dtblCSRules);
                    if (dtblCSRules.Rows.Count > 0)
                    {
                        DataTable pdtblData = new DataTable();
                        objSecMgmt.ExecuteCSRules(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), pstrVisitId, pstrSectionId, ViewState["VERSIONID"].ToString(),
                            dtblCSRules, null, pdtblData, objDBHelper, objTrans);
                    }
                }
                else
                {
                    string[] strarrFieldNames = ViewState["FIELDNAME"].ToString().Split(',');
                    string[] strarrFieldIDs = ViewState["FIELDID"].ToString().Split(',');
                    for (int iter = 0; iter < strarrFieldNames.Length; iter++)
                    {
                        strFieldName = "MRSR_" + strarrFieldNames[iter] + "_" + strarrFieldIDs[iter] + "_" +
                                           ViewState["VISITID"].ToString() + "_" + ViewState["SECTIONID"].ToString() + "_" + ViewState["MRROWID"].ToString();
                        string lstrFieldID = string.Empty;
                        lstrFieldID = strarrFieldIDs[iter] + "_" + ViewState["VISITID"].ToString() + "_" + ViewState["SECTIONID"].ToString() + "_" + ViewState["MRROWID"].ToString();

                        if (Request[strFieldName] != null)
                        {
                            strFieldValue += Request[strFieldName].Trim() + "|";
                        }
                        if (strFieldValue.TrimEnd('|') == string.Empty)
                        {
                            if (Request.Form["MRSRMissingData_Col_" + lstrFieldID] != null)
                            {
                                if (Request.Form["MRSRMissingData_Col_" + lstrFieldID].Trim() != "")
                                {
                                    strMissingValue = Request.Form["MRSRMissingData_Col_" + lstrFieldID];
                                    strMissingReason = Request.Form["MRSRMissingReason_Col_" + lstrFieldID];
                                }
                            }
                        }
                    }
                    strFieldValue = strFieldValue.TrimEnd('|');
                    objFldMgmt.UpdateFieldValue(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["LOGINID"].ToString(),
                                                    ViewState["DEVICETYPE"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                                    ViewState["SECTIONID"].ToString(), ViewState["FIELDID"].ToString(), ViewState["FIELDNAME"].ToString(),
                                                    ViewState["MRROWID"].ToString(), ViewState["VERSIONID"].ToString(), strFieldValue, txtUserComments.Text.Trim(), "C",
                                                    "RES_LBL_DATACHANGEWITHOUTQRY",
                                                    strMissingValue, strMissingReason,
                                                    objDBHelper, objTrans);
                }

                if (hinhSectionMonitored.Value == "true")
                    objFldMgmt.UnMonitor(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["FIELDID"]), Convert.ToString(ViewState["LOGINID"]), Convert.ToString(ViewState["LANGUAGE"]), "SECTION", "Un-Monitored$#%$ Due To Change Data",Convert.ToString(ViewState["VERSIONID"]), Convert.ToString(ViewState["UnmonitorChangeDataMsg"]), null);
                if (hinhFieldMonitored.Value == "true")
                    objFldMgmt.UnMonitor(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["FIELDID"]), Convert.ToString(ViewState["LOGINID"]), Convert.ToString(ViewState["LANGUAGE"]), "FIELD", "Un-Monitored$#%$ Due To Change Data",Convert.ToString(ViewState["VERSIONID"]), Convert.ToString(ViewState["UnmonitorChangeDataMsg"]), null);

                //Post Message to message queue
                string strQueueMessage = "1000;EDITCHECKS;" + ViewState["CRFOBJECTID"].ToString() + ";" + ViewState["TRIALNAME"].ToString() + ";" + ViewState["VISITID"].ToString() + ";" + ViewState["SECTIONID"].ToString() + ";0;0";
                objEventNotify.PostMessage(ViewState["TRIALNAME"].ToString(), QueueName.EventQueue, strQueueMessage);
                objTrans.Commit();
                blnNav = true;
            }
            }
            catch (Exception ExcmdSubmitClick)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                blnNav = false;
                throw ExcmdSubmitClick;
            }
            if (blnNav)
            {
                //hinhCloseWindow.Value = "1";
                Server.Transfer("ChangeDataWithoutQry.aspx?TRANID=CT001&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&VISITID=" + ViewState["VISITID"].ToString() +
                    "&SECTIONID=" + ViewState["SECTIONID"].ToString() + "&FROMPAGE=" + Convert.ToString(ViewState["FROMPAGE"]));
            }
        }
    }
}