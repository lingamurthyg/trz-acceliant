/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Visits.cs
Type : Business Object 
Description : This class is used delete MRE rows.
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
    public partial class DeleteRow : System.Web.UI.Page
    {
        GlobalizationManager objGlobal = new GlobalizationManager();
        string strResourceDesc = string.Empty;
        string strResourceValue = string.Empty;
        public string strColor = string.Empty;

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Session["Theme"] == null)
                Session["Theme"] = "Blue";
            Page.Theme = Session["Theme"].ToString();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string strEditRowID = string.Empty;
                string strMRTableName = string.Empty;
                string strErrorMsg = string.Empty;
                if (!IsPostBack)
                {
                    ViewState["LOGINID"] = Session["LoginID"];
                    ViewState["TRIALNAME"] = Session["TrialName"];
                    ViewState["LANGUAGE"] = Session["Language"];
                    ViewState["ROLEID"] = Session["RoleID"];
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
                    Localization();
                    cboReason.Attributes.Add("onchange", "return AutoFillReason('" + cboReason.ClientID + "','" + txtReason.ClientID + "')");
                    strResourceValue = objGlobal.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_SUBCHANGEDATA_ALRT_P_I", ref strResourceDesc);
                    strErrorMsg = objGlobal.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_SUBDEL_ALRT_INPRSN", ref strResourceDesc);

                    cmdSubmit.Attributes.Add("onclick", "return SubmitReason('"+ Request.QueryString["BTNID"].ToString() +"',"+
                                             "'" + txtReason.ClientID + "','" + strResourceValue + "','" + strErrorMsg + "')");
                }
            }
            catch(Exception exPageLoad)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(),exPageLoad);
            }
        }

        private void Localization()
        {
            string[] arrResourcelabels = { "RES_BTN_SUBMIT", "RES_BTN_DELETEROW", "RES_LBL_SUBCHANGEDATA_REASON",
                                           "RES_CBO_SUBCHANGEDATA_SELECT", "RES_CBO_SUBCHANGEDATA_DENTRYERR","RES_CBO_SUBCHANGEDATA_REVCOMM",
                                           "RES_CBO_SUBCHANGEDATA_VALVALD","RES_CBO_SUBCHANGEDATA_UNKWNERR"
                                         };
            try
            {
                DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), arrResourcelabels);
                cmdSubmit.Text = dtblResources.Select("RESOURCEID = 'RES_BTN_SUBMIT'")[0][1].ToString();
                lblHeader.Text = dtblResources.Select("RESOURCEID = 'RES_BTN_DELETEROW'")[0][1].ToString(); 
                lblReason.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_SUBCHANGEDATA_REASON'")[0][1].ToString(); 
                cboReason.Items.Add(dtblResources.Select("RESOURCEID = 'RES_CBO_SUBCHANGEDATA_SELECT'")[0][1].ToString());
                cboReason.Items.Add(dtblResources.Select("RESOURCEID = 'RES_CBO_SUBCHANGEDATA_DENTRYERR'")[0][1].ToString());
                cboReason.Items.Add(dtblResources.Select("RESOURCEID = 'RES_CBO_SUBCHANGEDATA_REVCOMM'")[0][1].ToString());
                cboReason.Items.Add(dtblResources.Select("RESOURCEID = 'RES_CBO_SUBCHANGEDATA_VALVALD'")[0][1].ToString());
                cboReason.Items.Add(dtblResources.Select("RESOURCEID = 'RES_CBO_SUBCHANGEDATA_UNKWNERR'")[0][1].ToString()); 
            }
            catch (Exception exLocalization)
            {
                throw exLocalization;
            }
        }
    }
}