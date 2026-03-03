/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Visits.cs
Type : Business Object 
Description : This class is used to enroll subjects.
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
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.CoreLibrary;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;


namespace Acceliant.CRF
{
    public partial class EnrollSubject : System.Web.UI.Page
    {
        GlobalizationManager objGlobal = new GlobalizationManager();
        string strLanguage = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
           
            try
            {
                if (!IsPostBack)
                {
                    ViewState["LOGINID"] = Session["LoginID"];
                    ViewState["TRIALNAME"] = Session["TrialName"];
                    ViewState["LANGUAGE"] = Session["Language"];
                    ViewState["ROLEID"] = Session["RoleID"];

                    ViewState["CRFOBJECTID"] = Session["CRFOBJECTID"];
                    ViewState["VERSIONID"] = Request.QueryString["VERSIONID"];
                    ViewState["SITEID"] = Request.QueryString["SITEID"];

                    lblScreeningIDVal.Text = Request.QueryString["SUBJECTID"];
                    txtSubjectID.Text = Request.QueryString["SUBJECTID"];
                    strLanguage = Convert.ToString(Session["Language"]);
                    Localization();
                    GetPermissions();
                    GetSubjectInfo();
                    CheckOpenQueries();
                    txtEnrollDate.Attributes.Add("readonly", "readonly");
                    radEnroll.Attributes.Add("onclick", "return ShowHideDisQualifySpan('" + txtDisQualifyText.ClientID + "','0')");
                    radDisqualify.Attributes.Add("onclick", "return ShowHideDisQualifySpan('" + txtDisQualifyText.ClientID + "','1')");
                }
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exPageLoad);
            }
        }
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            int intRoleId = 0;
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                Role objRole = new Role();
                dtblRole = new DataTable();
                dtblRole = objRole.GetPrivilege(ViewState["TRIALNAME"].ToString(), intRoleId, "2110");

                if (dtblRole.Rows.Count > 0)
                {
                    if (dtblRole.Rows[0]["PERMISSION"].ToString() != "1")
                    {
                        radDisqualify.Enabled = false;
                    }
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExGetPermissions);
            }
            finally
            {
                if (dtblRole != null)
                    dtblRole.Dispose();
            }
        }
        private void Localization()
        {
            string[] arrResourcelabels = { "RES_LBL_ENRLSUB_ENRSUB", "RES_LBL_SCREENINGID", "RES_LBL_SUBJECTID",
                                           "RES_LBL_ENRLSUB_ENROLDT", "RES_LBL_ENRLSUB_DISQ","RES_BTN_OK","RES_LBL_ENROLL","RES_LBL_COMMENTS",
                                         "RES_MSG_SUMMARYHEADING", "RES_MSG_SUBJECTMANDATORY", "RES_MSG_ENRLSUB_VALIDDTFRMT", "RES_MSG_ENRLSUB_NOLATERDT",
                                         "RES_MSG_ENRLSUB_NOBEFORDT","RES_SCREENFAIL_ALRT_CLSACT_I","RES_SCREENFAIL_ALRT_CLSACT_II","RES_LBL_SUBJECT"};
            try
            {
                DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), arrResourcelabels);
                lblHeader.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ENRLSUB_ENRSUB'")[0][1].ToString();
                lblLegend.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ENRLSUB_ENRSUB'")[0][1].ToString();
                lblScreeningID.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_SCREENINGID'")[0][1].ToString();
                lblSubjectID.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_SUBJECTID'")[0][1].ToString();
                lblEnrollDate.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ENRLSUB_ENROLDT'")[0][1].ToString();
                cmdOK.Text = dtblResources.Select("RESOURCEID = 'RES_BTN_OK'")[0][1].ToString();
                radEnroll.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ENROLL'")[0][1].ToString();
                radDisqualify.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ENRLSUB_DISQ'")[0][1].ToString();
                lblComments.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_COMMENTS'")[0][1].ToString();
                vsumEnroll.HeaderText = dtblResources.Select("RESOURCEID = 'RES_MSG_SUMMARYHEADING'")[0][1].ToString();
                hinhSubjectIDErrMsg.Value = dtblResources.Select("RESOURCEID = 'RES_MSG_SUBJECTMANDATORY'")[0][1].ToString();
                hinhEnrollDateErrMsg.Value = dtblResources.Select("RESOURCEID = 'RES_MSG_ENRLSUB_VALIDDTFRMT'")[0][1].ToString();
                hinhEnrollDateErrMsg.Value = hinhEnrollDateErrMsg.Value + "|" + dtblResources.Select("RESOURCEID = 'RES_MSG_ENRLSUB_NOLATERDT'")[0][1].ToString();
                hinhEnrollDateErrMsg.Value = hinhEnrollDateErrMsg.Value + "|" + dtblResources.Select("RESOURCEID = 'RES_MSG_ENRLSUB_NOBEFORDT'")[0][1].ToString();
                hinhAlertMsg.Value = dtblResources.Select("RESOURCEID = 'RES_SCREENFAIL_ALRT_CLSACT_I'")[0][1].ToString() + dtblResources.Select("RESOURCEID = 'RES_SCREENFAIL_ALRT_CLSACT_II'")[0][1].ToString() + dtblResources.Select("RESOURCEID = 'RES_LBL_SUBJECT'")[0][1].ToString();
            }
            catch (Exception exLocalization)
            {
                throw exLocalization;
            }
        }

        private void CheckOpenQueries()
        {
            DataTable dtblOpenQueries = null;
            try
            {
                Query objQuery = new Query();
                dtblOpenQueries = new DataTable();
                objQuery.GetOpenQueriesForSubject(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), "E", ref dtblOpenQueries);
                int intResult = dtblOpenQueries.Rows.Count;
                if (intResult > 0)
                {
                    hinhHasQueries.Value = "1";
                }
                else
                {
                    hinhHasQueries.Value = "0";
                }
            }
            catch (Exception ExCheckOpenQueries)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExCheckOpenQueries);
            }
            finally
            {
                if (dtblOpenQueries != null)
                    dtblOpenQueries.Dispose();
            }
        }

        private void GetSubjectInfo()
        {
            Subject objSubject = new Subject();
            DataTable dtSubject = objSubject.GetSubjectinfo(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString());
            if (dtSubject.Rows.Count == 1)
            {
                ViewState["SCREENINGDATE"] = dtSubject.Rows[0]["SCREENINGDATE"].ToString();
                hinhScreeningDate.Value = ViewState["SCREENINGDATE"].ToString();
            }
        }


        protected void cmdOK_Click(object sender, EventArgs e)
        {
            Subject objSubject = new Subject();
            string strErrorMessage = string.Empty;
            try
            {
                string strDeviceType = Request.UserAgent.IndexOf("Windows NT") > -1 ? "Desktop" : "Tablet PC";
                if (radDisqualify.Checked)
                {
                    objSubject.DisQualifySubject(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                ViewState["VERSIONID"].ToString(), ViewState["LOGINID"].ToString(), strDeviceType,
                                                txtDisQualifyText.Text.Trim().Replace("'", "''"));
                }
                else
                {
                    objSubject.EnrollSubject(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["SITEID"].ToString(),
                                            txtSubjectID.Text, txtEnrollDate.Text, ViewState["VERSIONID"].ToString());
                    Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();
                    if (true == objRandom.RandomizeSubject(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["CRFOBJECTID"].ToString()), ref strErrorMessage,strLanguage))
                    {
                        AuditTrails objAudit = new AuditTrails();
                        objAudit.LogCRFAuditTrails(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["CRFOBJECTID"].ToString(), "", "", "", "", ViewState["VERSIONID"].ToString(), ViewState["LOGINID"].ToString(), "A", Session["DEVICETYPE"].ToString(), "", "", "RES_LBL_SUBRANDOM", "Subject Randomized", null, null);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(strErrorMessage))
                            MessageBox.Show(strErrorMessage);
                    }
                }
                Server.Transfer("CRFDetails.aspx");
                return;
            }
            catch (System.Threading.ThreadAbortException ex)
            {

            }
            catch (Exception exCmdOK)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exCmdOK);
            }
        }
    }
}