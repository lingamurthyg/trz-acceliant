/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Visits.cs
Type : Business Object 
Description : This class is used to perform missing data operations.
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
    public partial class MissingData : System.Web.UI.Page
    {
        GlobalizationManager objGlobal = new GlobalizationManager();
        string strResourceDesc = string.Empty;
        string strResourceValue = string.Empty;
        public string strColor = string.Empty;


        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Convert.ToString(Session["LoginID"]) == string.Empty && Convert.ToString(Session["TrialName"]) == string.Empty)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), Guid.NewGuid().ToString(), "window.parent.location.href='../Portal/SessionExpiry.aspx';", true);
                        return;
                    }
                    ViewState["LOGINID"] = Session["LoginID"];
                    ViewState["TRIALNAME"] = Session["TrialName"];
                    ViewState["LANGUAGE"] = Session["Language"];
                    ViewState["ROLEID"] = Session["RoleID"];
                    //Validate Session
                    CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    bool blnStatus = false;

                    blnStatus = objLogin.ValidateSession(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToString(ViewState["LOGINID"]), Convert.ToString(Session["SESSIONID"]));
                    if (!blnStatus)
                    {
                        Session["TranID"] = "CTP004";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + ViewState["TRIALNAME"].ToString() + "');", true);
                        return;
                    }
                    strColor = Session["COLOR"].ToString();
                    ViewState["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"];
                    ViewState["SECTIONID"] = Request.QueryString["SECTIONID"];
                    ViewState["VISITID"] = Request.QueryString["VISITID"];
                    ViewState["MISSINGFLDID"] = Request.QueryString["MISSINGFLDID"];
                    ViewState["MISSINGFLDREASONID"] = Request.QueryString["MISSINGFLDREASONID"];
                    ViewState["FROMPAGE"] = Request.QueryString["FROMPAGE"];
                    ViewState["ROWID"] = Request.QueryString["ROWID"];

                    SetMissingOptions();
                    Localization();

                    cmdSubmit.Attributes.Add("onclick", "return SetMissing('" + radUNK.ClientID + "','" + radNA.ClientID + "','" + radND.ClientID + "','" + radOTH.ClientID + "','" + txtMissingReason.ClientID + "','" + ViewState["MISSINGFLDID"].ToString() + "','" + ViewState["MISSINGFLDREASONID"].ToString() + "')");

                    radUNK.Attributes.Add("onclick", "radioCheck(this)");
                    radNA.Attributes.Add("onclick", "radioCheck(this)");
                    radND.Attributes.Add("onclick", "radioCheck(this)");
                    radOTH.Attributes.Add("onclick", "radioCheck(this)");
                    radUNK.Attributes.Add("onchange", "return ShowHideReason('" + txtMissingReason.ClientID + "',0)");
                    radNA.Attributes.Add("onchange", "return ShowHideReason('" + txtMissingReason.ClientID + "',0)");
                    radND.Attributes.Add("onchange", "return ShowHideReason('" + txtMissingReason.ClientID + "',0)");
                    radOTH.Attributes.Add("onchange", "return ShowHideReason('" + txtMissingReason.ClientID + "',1)");
                }
            }
            catch(Exception exPageLoad)
            {
                AccLogHandler.LogPageException(Convert.ToString(ViewState["TRIALNAME"]),exPageLoad);
            }
        }

        private void SetMissingOptions()
        {
            FieldManagement objFldMgmt = new FieldManagement();
            DataTable dtblMisingTable = new DataTable();
            if (Convert.ToString(ViewState["FROMPAGE"]) != "MRE")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "LoadMissing('" + radUNK.ClientID + "','" + radNA.ClientID + "','" + radND.ClientID + "','" + radOTH.ClientID + "','" + txtMissingReason.ClientID + "','" + ViewState["MISSINGFLDID"].ToString() + "','" + ViewState["MISSINGFLDREASONID"].ToString() + "','SRE','0')", true);
            }
            else
            {
                objFldMgmt.GetMissingValueforRowMRE(Convert.ToString(ViewState["TRIALNAME"]),ViewState["CRFOBJECTID"].ToString(),ViewState["VISITID"].ToString(),ViewState["SECTIONID"].ToString(),Convert.ToInt16(ViewState["ROWID"]),ref dtblMisingTable);
                if(dtblMisingTable.Rows.Count>0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "LoadMissing('" + radUNK.ClientID + "','" + radNA.ClientID + "','" + radND.ClientID + "','" + radOTH.ClientID + "','" + txtMissingReason.ClientID + "','" + dtblMisingTable.Rows[0]["MISSINGVALUE"].ToString() + "','" + dtblMisingTable.Rows[0]["MISSINGREASON"].ToString() + "','MRE','1')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "LoadMissing('" + radUNK.ClientID + "','" + radNA.ClientID + "','" + radND.ClientID + "','" + radOTH.ClientID + "','" + txtMissingReason.ClientID + "','" + ViewState["MISSINGFLDID"].ToString().ToString() + "','" + ViewState["MISSINGFLDREASONID"].ToString() + "','MRE','0')", true);
                }
            }

        }

        private void Localization()
        {
            string[] arrResourcelabels = { "RES_BTN_SUBMIT", "RES_LBL_SUBCHANGEDATA_REASON","RES_MISSINGDATA_CTRLUNKWN",
                                         "RES_MISSINGDATA_CTRLNA", "RES_MISSINGDATA_CTRLNDN","RES_MISSINGDATA_CTRLOTH",
                                         "RES_MISSINGDATA_PAGE_TITLE","RES_SUBSECDEL_ALRT_INPUTCOM"};
            try
            {
                DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), arrResourcelabels);
                cmdSubmit.Text = dtblResources.Select("RESOURCEID = 'RES_BTN_SUBMIT'")[0][1].ToString();
                lblReason.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_SUBCHANGEDATA_REASON'")[0][1].ToString();
                lblHeader.Text = dtblResources.Select("RESOURCEID = 'RES_MISSINGDATA_PAGE_TITLE'")[0][1].ToString();
                radUNK.Text = dtblResources.Select("RESOURCEID = 'RES_MISSINGDATA_CTRLUNKWN'")[0][1].ToString();
                radNA.Text = dtblResources.Select("RESOURCEID = 'RES_MISSINGDATA_CTRLNA'")[0][1].ToString();
                radND.Text = dtblResources.Select("RESOURCEID = 'RES_MISSINGDATA_CTRLNDN'")[0][1].ToString();
                radOTH.Text = dtblResources.Select("RESOURCEID = 'RES_MISSINGDATA_CTRLOTH'")[0][1].ToString();
                hinhErrMsg.Value = Convert.ToString(dtblResources.Select("RESOURCEID = 'RES_SUBSECDEL_ALRT_INPUTCOM'")[0][1]);
            }
            catch (Exception exLocalization)
            {
                throw exLocalization;
            }
        }
    }
}