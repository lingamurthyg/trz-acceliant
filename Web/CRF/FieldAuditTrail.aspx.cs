/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Visits.cs
Type : Business Object 
Description : This class displays field audit trail.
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

namespace Acceliant.CRF
{
    public partial class FieldAuditTrail : System.Web.UI.Page
    {
        GlobalizationManager objGlobal = new GlobalizationManager();
        string strResourceDesc = string.Empty;
        string strResourceValue = string.Empty;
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
                if (!IsPostBack)
                {
                    ViewState["LOGINID"] = Session["LoginID"];
                    ViewState["TRIALNAME"] = Session["TrialName"];
                    ViewState["LANGUAGE"] = Session["Language"];
                    ViewState["ROLEID"] = Session["RoleID"];
                    ViewState["TIMEZONE"] = Session["USERTIMEZONE"];
                    strColor = Session["COLOR"].ToString();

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

                    ViewState["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"];
                    ViewState["SECTIONID"] = Request.QueryString["SECTIONID"];
                    ViewState["VISITID"] = Request.QueryString["VISITID"];
                    ViewState["FIELDID"] = Request.QueryString["FIELDID"];
                    ViewState["MRROWID"] = Request.QueryString["MRROWID"];
                    ViewState["FROMPAGE"] = Request.QueryString["FROMPAGE"];

                    Localization();
                    GetFieldAuditTrails();
                }
            }
            catch(Exception exPageLoad)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(),exPageLoad);
            }
        }

        private void GetFieldAuditTrails()
        {
            AuditTrails objAudit = new AuditTrails();
            DataTable dtblFieldAudit = new DataTable();
            FieldManagement objFieldMgmt = new FieldManagement();
            string lstrControlType = string.Empty;
            DataTable ldtblField = new DataTable();
            string lstrFieldIDs = string.Empty;
            int lintFieldLoop = 0;
            try
            {
                string lstrVersionID = string.Empty;
                SectionManagement objSection = new SectionManagement();
                objSection.GetDeployedVersionID(ViewState["TRIALNAME"].ToString(), ref lstrVersionID);
                lstrControlType = objFieldMgmt.GetControlTypeForFieldID(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["SECTIONID"]), Convert.ToString(ViewState["FIELDID"]), Convert.ToInt32(lstrVersionID));
                if (lstrControlType.ToUpper() == "IMAGEMAP")
                {
                    lstrFieldIDs = string.Empty;
                    objFieldMgmt.GetImageFieldInfo(ViewState["TRIALNAME"].ToString(), Convert.ToString(ViewState["SECTIONID"]), lstrVersionID, ref ldtblField);
                    for (lintFieldLoop = 0; lintFieldLoop < ldtblField.Rows.Count; lintFieldLoop++)
                    {
                        lstrFieldIDs = lstrFieldIDs + Convert.ToInt32(ldtblField.Rows[lintFieldLoop]["FIELDID"]) + ",";
                    }
                    lstrFieldIDs = lstrFieldIDs.Trim().TrimEnd(',');
                }
                else
                    lstrFieldIDs = ViewState["FIELDID"].ToString();
                objAudit.GetFieldAuditTrail(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                    ViewState["SECTIONID"].ToString(), lstrFieldIDs, ViewState["MRROWID"].ToString(), ref dtblFieldAudit);
                if(dtblFieldAudit!=null)
                    if (dtblFieldAudit.Rows.Count > 0)
                    {
                        IEnumerable<DataRow> rows = dtblFieldAudit.Rows.Cast<DataRow>().Where(r => r["DESCRIPTION"].ToString() == "Data Changed through Adjudication.");
                        rows.ToList().ForEach(r => r.SetField("OLDVALUE", string.Empty));
                    }
                dbgFieldAudit.DataSource = dtblFieldAudit;
                dbgFieldAudit.DataBind();
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), exPageLoad);
            }
        }

        private void Localization()
        {
            string[] arrResourcelabels = { "RES_HEADER_FIELDAUDIT", "RES_MSG_CRFFLDAUDTRL_NOAUTRL"};
            try
            {
                DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), arrResourcelabels);
                lblHeader.Text = dtblResources.Select("RESOURCEID = 'RES_HEADER_FIELDAUDIT'")[0][1].ToString();
                dbgFieldAudit.EmptyDataText = dtblResources.Select("RESOURCEID = 'RES_MSG_CRFFLDAUDTRL_NOAUTRL'")[0][1].ToString();
            }
            catch (Exception exLocalization)
            {
                throw exLocalization;
            }
        }

        protected void dbgFieldAudit_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    string[] strarrGridHeaderResourceId = { "RES_LBL_USER", "RES_LBL_DATEANDTIME", "RES_LBL_CRFFLDAUDTRL_DEVC", "RES_LBL_VERSION", "RES_LBL_VISIT", "RES_LBL_SECTION", "RES_LBL_FIELD", "RES_LBL_RPTOLDVALUE", "RES_LBL_RPTNEWVALUE", "RES_LBL_STATUS", "RES_LBL_COMMENT" };
                    DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), strarrGridHeaderResourceId);
                    e.Row.Cells[0].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_USER'")[0][1].ToString();
                    e.Row.Cells[1].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_DATEANDTIME'")[0][1].ToString();
                    e.Row.Cells[2].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_CRFFLDAUDTRL_DEVC'")[0][1].ToString();
                    e.Row.Cells[3].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_VERSION'")[0][1].ToString();
                    e.Row.Cells[4].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_RPTOLDVALUE'")[0][1].ToString();
                    e.Row.Cells[5].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_RPTNEWVALUE'")[0][1].ToString();
                    e.Row.Cells[6].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_STATUS'")[0][1].ToString();
                    e.Row.Cells[7].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_COMMENT'")[0][1].ToString();
                }

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
                    int lintMinutes = Convert.ToInt32(pdbltzdiff * 60);
                    TimeZoneConversions objTZConversion = new TimeZoneConversions();
                    e.Row.Cells[0].Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME")) +
                                          "<BR> ( " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID")) + " )";
                    e.Row.Cells[1].Text = Convert.ToDateTime(e.Row.Cells[1].Text).AddMinutes(lintMinutes).ToString("dd-MMM-yyyy HH:mm:ss") + " " + ViewState["TIMEZONE"].ToString();
                }

            }
            catch (Exception ExdbgGridDataBound)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExdbgGridDataBound);
            }
        }
    }
}