/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subject
File Name : RevokeEsignature.aspx.cs
Type : Subject Interface 
Description : This page is used for to revoke E-Signature info
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 0.00
Created on : 26-Jun-2013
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

namespace Acceliant.Subjects
{
    public partial class RevokeEsignature : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public string strColor = string.Empty;
       

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                CoreLibrary.Login objLogin = new CoreLibrary.Login();
                bool blnStatus = false;
                blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                cmdCancel.Attributes.Add("onclick", "javascript:return CloseWindow();");
                if (!blnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }

                if (!IsPostBack)
                {
                    Initialize();
                    Localization();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }


         /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : Initialize
         Description   : This method is used to Initialize all the entry level variables and controls
         Author        : R.SaravanaPerumal
         Arguments     : N/A
         Returns       : N/A
         --------------------------------------------------------------------------------------------------------------------------------
         */
        private void Initialize()
        {
            try
            {
                if (Request.QueryString["CRFOBJECTID"] != null)
                    ViewState["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"].ToString();
                if (Request.QueryString["VISITID"] != null)
                    ViewState["VISITID"] = Request.QueryString["VISITID"].ToString();
                if (Request.QueryString["SUBJECTID"] != null)
                    ViewState["SUBJECTID"] = Request.QueryString["SUBJECTID"].ToString();
                if (Request.QueryString["SECTIONID"] != null)
                    ViewState["SECTIONID"] = Request.QueryString["SECTIONID"].ToString();
                if (Request.QueryString["SECTIONNAME"] != null)
                    ViewState["SECTIONNAME"] = Request.QueryString["SECTIONNAME"].ToString();
                if (Request.QueryString["VERSIONID"] != null)
                    ViewState["VERSIONID"] = Request.QueryString["VERSIONID"].ToString();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : This Method is used to assign localized text for controls and alerts
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();
            DataTable dtblResources = new DataTable();
            try
            {
                string[] strarrResourceId = new string[8];
                strarrResourceId[0] = "RES_LBL_REVOKESIGN_PAGE_HEADER";
                strarrResourceId[1] = "RES_LBL_REVOKESIGN_PAGE_MSG";
                strarrResourceId[2] = "RES_LBL_CANCEL";
                strarrResourceId[3] = "RES_BTN_OK";
                strarrResourceId[4] = "RES_MSG_SECSIGREVOKE";
                strarrResourceId[5] = "RES_MSG_REVOKESIGN_REVSIGN";
                strarrResourceId[6] = "RES_MSG_REVOKESIGN_INPUT_COMMENT";
                strarrResourceId[7] = "RES_MSG_REVOKESIGN_VALIDATE_COMMENT";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                lblRevokeESignatureHeader.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblComments.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdOk.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["AUDITREVOKEMSG"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["SUBJECTALREADYSIGNED"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[6]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
       
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
            }
        }

   
        private bool RevokeEsignatureStatus()
        {
            DBHelper objDBHelper = null;
            StringBuilder strQuery = null;
            bool blnStatus = false;
            string strSectionType = string.Empty;
            string strDescription = string.Empty;
            string strCrfStatus = string.Empty;
            string strSectionName = string.Empty;
            string strHashedString = string.Empty;
            string strRevokeComments = string.Empty;
            string strEsigStatus = string.Empty;
            AuditTrails objAuditTrail = null;
            string strSQL = string.Empty;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            int intDBStatus = -1;
            Subject objSubject = null;
            try
            {
                string strSCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(strTrialName);
                strQuery = new StringBuilder();
                objAuditTrail = new AuditTrails();
                objSubject = new Subject();
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                strSQL = "SELECT ESIGSTATUS FROM CRFDATA WHERE CRFOBJECTID = '" + ViewState["CRFOBJECTID"].ToString() + "'";
                strEsigStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));

                if (strEsigStatus.Equals("SD"))
                {
                    lblStatusMsg.Text = ViewState["SUBJECTALREADYSIGNED"].ToString();
                    lblStatusMsg.Visible = true;
                    return blnStatus;
                }
                else
                    lblStatusMsg.Visible = false;
                strSQL = "";
                strSQL = "UPDATE CRFVISITSECTIONS SET ESIGSTATUS = 'RQ' WHERE CRFOBJECTID = '" + ViewState["CRFOBJECTID"].ToString() + "' AND VISITID = '" + ViewState["VISITID"].ToString() + "' AND SECTIONID = '" + ViewState["SECTIONID"].ToString() + "'";
                intDBStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrUpdate);

                strQuery.Append("INSERT INTO ESIGREVOKEINFO(CRFOBJECTID,VISITID,SECTIONID,LOGINID,TIMESTAMP) VALUES(");
                strQuery.Append("'" + ViewState["CRFOBJECTID"].ToString() + "',");
                strQuery.Append("'" + ViewState["VISITID"].ToString() + "',");
                strQuery.Append("'" + ViewState["SECTIONID"].ToString() + "',");
                strQuery.Append("'" + strLoginID + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'))");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append("convert(datetime,'" + strSCDateTime + "'))");

                intDBStatus = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                objSubject.UpdateSubjectStatus(strTrialName, ViewState["CRFOBJECTID"].ToString(), Convert.ToInt32(ViewState["VISITID"]), objDBHelper, dtrUpdate);
                if (intDBStatus != -1)
                {
                    string strDeviceType = Request.UserAgent.IndexOf("Windows NT") > -1 ? "Desktop" : "Tablet PC";
                    objAuditTrail.LogCRFAuditTrails(strTrialName, strLanguage, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), string.Empty, string.Empty, ViewState["VERSIONID"].ToString(),
                                                      strLoginID, "U", strDeviceType, string.Empty, string.Empty, "RES_AUDIT_REVOKESIGN", txtReason.Text, objDBHelper, dtrUpdate);

                    blnStatus = true;
                }
                dtrUpdate.Commit();
                return blnStatus;
           
            }
            catch (Exception ex)
            {
                dtrUpdate.Rollback();
                AccLogHandler.LogPageException(strTrialName, ex);
                return blnStatus;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objAuditTrail != null)
                {
                    objAuditTrail = null;
                }
                if (dconUpdate != null)
                {
                    dconUpdate = null;
                }
                if (dtrUpdate != null)
                {
                    dtrUpdate = null;
                }
            }
        }

        protected void cmdOk_Click(object sender, EventArgs e)
        {
            if (RevokeEsignatureStatus())
            {
                hinhClose.Value = "1";
                hinhCRFObjectID.Value = ViewState["CRFOBJECTID"].ToString();
                hinhVisitID.Value = ViewState["VISITID"].ToString();
                hinhSectionId.Value = ViewState["SECTIONID"].ToString();
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            hinhClose.Value = "1";
            hinhCRFObjectID.Value = ViewState["CRFOBJECTID"].ToString();
            hinhVisitID.Value = ViewState["VISITID"].ToString();
            hinhSectionId.Value = ViewState["SECTIONID"].ToString();
        }
    }
}