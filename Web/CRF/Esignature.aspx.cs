/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subject
File Name : Esignature.aspx.cs
Type : Subject Interface 
Description : This page is used for Esignature info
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
    public partial class Esignature : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
        string strClientID = string.Empty;
        public enum SectionType
        {
            SRE = 1,
            MRE = 2,
            PUREMRE = 3,
        };

       
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                CoreLibrary.Login objLogin = new CoreLibrary.Login();
                bool blnStatus = false;
                blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                if (!blnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }
                cmdCancel.Attributes.Add("onclick", "javascript:return ClosePopup();");
                hinhClose.Value = "0";
                Initialize();
                Localization();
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
            DataTable dtblEsigInfo = new DataTable();
            CoreLibrary.Esignature objEsignature = null;
            string strSQL = string.Empty;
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
                if (Request.QueryString["ESIGTYPE"] != null)
                    ViewState["ESIGTYPE"] = Request.QueryString["ESIGTYPE"].ToString();
                if (Request.QueryString["ESIGSTATUS"] != null)
                    ViewState["ESIGSTATUS"] = Request.QueryString["ESIGSTATUS"].ToString();
                if (Request.QueryString["VERSIONID"] != null)
                    ViewState["VERSIONID"] = Request.QueryString["VERSIONID"].ToString();

                hinhEsigType.Value = ViewState["ESIGTYPE"].ToString();
                if (ViewState["ESIGSTATUS"].ToString() == "Sign")
                {
                    pnlSignSection.Visible = true;
                    pnlSignedSection.Visible = false;
                    pnlSignedCRF.Visible = false;
                }
                else if (ViewState["ESIGSTATUS"].ToString() == "Revoke")
                {
                    pnlSignSection.Visible = false;
                    pnlSignedSection.Visible = false;
                    pnlSignedCRF.Visible = true;
                }
                dtblEsigInfo = new DataTable();
                objEsignature = new CoreLibrary.Esignature();
                if (ViewState["ESIGTYPE"].ToString() != "SUBJECT")
                {
                    dtblEsigInfo = objEsignature.GetEsignatureInfo(strTrialName, Convert.ToInt32(ViewState["CRFOBJECTID"]), Convert.ToInt32(ViewState["VISITID"]), Convert.ToInt32(ViewState["SECTIONID"]), Convert.ToDouble(Session["TimeDiffGMT"]));
                }
                else
                {
                    dtblEsigInfo = objEsignature.GetEsignatureInfoForForm(strTrialName, Convert.ToInt32(ViewState["CRFOBJECTID"]),Convert.ToDouble(Session["TimeDiffGMT"]));
                }

                if (dtblEsigInfo.Rows.Count > 0)
                {

                    lblSignedAtDateTime.Text = dtblEsigInfo.Rows[0]["TSTAMP"].ToString();
                    lblSignedByName.Text = dtblEsigInfo.Rows[0]["SIGNERNAME"].ToString();
                    lblSectionName.Text = dtblEsigInfo.Rows[0]["CONTEXT"].ToString();
                    ViewState["SIGNERNAME"] = dtblEsigInfo.Rows[0]["SIGNERNAME"].ToString();
                    ViewState["CONTEXT"] = dtblEsigInfo.Rows[0]["CONTEXT"].ToString();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (objEsignature != null)
                {
                    objEsignature = null;
                }
                if (dtblEsigInfo != null)
                {
                    dtblEsigInfo.Dispose();
                }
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
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                string[] strarrResourceId = new string[27];
                strarrResourceId[0] = "RES_LBL_ESIGN_PAGE_HEADER";
                strarrResourceId[1] = "RES_LBL_SECTION";
                strarrResourceId[2] = "RES_LBL_LOGINIDWITHSPACE";
                strarrResourceId[3] = "RES_LBL_PASSWORDSMALL";
                strarrResourceId[4] = "RES_MSG_ESIGN_INVLDENTRY";
                strarrResourceId[5] = "RES_MSG_ESIGN_VALIDLOGIN";
                strarrResourceId[6] = "RES_MSG_ESIGN_REENTERPWD";
                strarrResourceId[7] = "RES_MSG_ESIGN_INVALIDLOGIN";
                strarrResourceId[8] = "RES_MSG_ESIGN_PAGE_TITLE";
                strarrResourceId[9] = "RES_MSG_ESIGN_MAILBDY";
                strarrResourceId[10] = "RES_MSG_ESIGN_ACCSIGN";
                strarrResourceId[11] = "RES_MSG_ESIGN_SUSPUSR";
                strarrResourceId[12] = "RES_BTN_ESIGN_SGN";
                strarrResourceId[13] = "RES_LBL_CANCEL";
                strarrResourceId[14] = "RES_MSG_ACCOUNTNOTVALID";
                strarrResourceId[15] = "RES_LBL_ECRFSIGNED";
                strarrResourceId[16] = "RES_LBL_SECTIONSIGNED";
                strarrResourceId[17] = "RES_BTN_OK";
                strarrResourceId[18] = "RES_LBL_ESIGN_SGNBY";
                strarrResourceId[19] = "RES_LBL_ESIGN_SGNAT";
                strarrResourceId[20] = "RES_BTN_REVOKESIGN";
                strarrResourceId[21] = "RES_LBL_ESIGNATURE";
                strarrResourceId[22] = "RES_MSG_LOGINIDEMPTY";
                strarrResourceId[23] = "RES_MSG_PASSWORDCANNOTBEEMPTY";
                strarrResourceId[24] = "RES_MSG_LOGINISSUSPENDED";
                strarrResourceId[25] = "RES_AUDIT_USERLOGINSUSPENDEDAFTERINVALIDATTEMPTS";
                strarrResourceId[26] = "RES_LBL_ECRFSIGNREVOKED";
                

                
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                lblESignatureHeader.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblLoginId.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblPassword.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblMessage.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblSignedBy.Text = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                lblSignedAt.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                cmdSign.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                cmdOk.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                cmdRevoke.Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["INVALIDUSER"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["ACCOUNTNOTVALID"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["VALIDUSERLOGIN"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["USERSUSPENDED"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["AUDITLOGMSGECRF"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["AUDITLOGMSGSECTION"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["ESIGNATURE"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                hinhLoginID.Value = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                hinhPassword.Value = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                ViewState["LOGINISSUSPENDED"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                ViewState["USERLOGINSUSPENDED"] = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["AUDITLOGMSGECRFREVOKE"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
              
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

        protected void cmdSign_Click(object sender, EventArgs e)
        {
            ValidateUserName();
        }


        #region Checking the number of Login attempts
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : CheckLoginAttempts
        Description   : Method is used to check the number of login attempts made
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        private bool CheckLoginAttempts(int intAllowedAttempts, ref string strAttemptFailed)
        {
            int intLoginAttempted = 0;
            string strSQL = string.Empty;
            string strMsgSubject = string.Empty;
            string strMessageBody = string.Empty;
            string strResourceDesc = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconLogin = null;
            IDbTransaction dtrLogin = null;
            string strUTCDateTime = null;
            CoreLibrary.Login objCommonLogin = null;
            CoreLibrary.Mail objMail = null;
            strAttemptFailed = "0";
            try
            {
                DateTime strGMTDateTime = Convert.ToDateTime(CoreLibrary.TimeZoneUtility.GetUTC());
                objDBHelper = new DBHelper(strTrialName);
                dconLogin = objDBHelper.GetConnObject();
                dtrLogin = dconLogin.BeginTransaction();
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objCommonLogin = new CoreLibrary.Login();
                objMail = new CoreLibrary.Mail();


                strSQL = "SELECT ATTEMPTS FROM USERLOGINATTEMPTS WHERE LOGINID = '" + txtLogin.Text.ToString().Trim() + "'";
                intLoginAttempted = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (intLoginAttempted >= intAllowedAttempts)
                {
                    strSQL = "UPDATE CTUSER SET ISACTIVE = 0, LOCKED = 1 WHERE LOGINID = '" + txtLogin.Text.ToString().Trim() + "'";
                    objDBHelper.ExecuteNonQuery(strSQL, dtrLogin);

                    strSQL = "DELETE FROM USERLOGINATTEMPTS WHERE LOGINID = '" + txtLogin.Text.ToString().Trim() + "'";
                    objDBHelper.ExecuteNonQuery(strSQL, dtrLogin);
                    dtrLogin.Commit();
                    strAttemptFailed = "1";
                    strMsgSubject = ViewState["LOGINISSUSPENDED"].ToString().Replace("%%1%%", txtLogin.Text.ToString());
                    strMessageBody = ViewState["USERLOGINSUSPENDED"].ToString().Replace("%%1%%", txtLogin.Text.ToString());
                    objMail.SendMailFromCTForms("", strTrialName, txtLogin.Text, "Admin", strMsgSubject, strMessageBody, Convert.ToString(strGMTDateTime));
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                dtrLogin.Rollback();
                AccLogHandler.LogPageException(strTrialName, ex);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconLogin != null)
                {
                    dconLogin = null;
                }
                if (dtrLogin != null)
                {
                    dtrLogin = null;
                }
                if (objCommonLogin != null)
                {
                    objCommonLogin = null;
                }
                if (objMail != null)
                {
                    objMail = null;
                }
            }
        }
        #endregion

        #region LogoutSession
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : LogoutSession
        Description   : Method is used to clean the session info after logout
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void LogoutSession()
        {
            string strLogMessage = string.Empty;
            string strResourceDesc = string.Empty;
            GlobalizationManager objGlobalization = null;
            EventNotifier objEventNotifier = null;
            CoreLibrary.Login objCommonLogin = null;
            try
            {
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                objGlobalization = new GlobalizationManager();
                objEventNotifier = new EventNotifier();
                objCommonLogin = new CoreLibrary.Login();
                strLogMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_AUDIT_USERLOGGEDOUT", ref strResourceDesc);
                objCommonLogin.DeleteSession(Session["TrialName"].ToString(), Session["LoginID"].ToString(), Session["SESSIONID"].ToString());
                objEventNotifier.LogNonCRFMessage(strTrialName, "Login", "S", strLoginID, strUTCDateTime, "Logout", "", strLogMessage, QueueName.AuditLogQueue);
            }
            catch (Exception exLogout)
            {
                AccLogHandler.LogMessage(strTrialName, exLogout.ToString());
                Server.Transfer("PortalError.aspx", false);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (objEventNotifier != null)
                {
                    objEventNotifier = null;
                }
                if (objCommonLogin != null)
                {
                    objCommonLogin = null;
                }
            }
        }
        #endregion


        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UpdateEsigInfo
        Description   : Method is used to update the esignature
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void UpdateEsigInfo()
        {
            DBHelper objDBHelper = null;
            SectionManagement objSecMgmt = null;
            StringBuilder strQuery = null;
            bool blnStatus = false;
            string strSectionType = string.Empty;
            string strDescription = string.Empty;
            string strCrfStatus = string.Empty;
            string strSectionName = string.Empty;
            string strHashedString = string.Empty;
            string strRevokeComments = string.Empty;
            string strSRESectionData = string.Empty;
            string strMRESectionData = string.Empty;
            string strPureMRESectionData = string.Empty;
            string strEntireSectionData = string.Empty;
            string strEsigStatus = string.Empty;
            CoreLibrary.Esignature objEsignature = null;
            Subject objSubject = null;
            IDbTransaction objTrans = null;
            IDbConnection objConn = null;
            try
            {
                lblStatusMsg.Text = string.Empty;
                string strSCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(strTrialName);
                objSecMgmt = new SectionManagement();
                strQuery = new StringBuilder();
                objEsignature = new CoreLibrary.Esignature();
                strSCDateTime = TimeZoneUtility.GetUTC();
                objSubject = new Subject();

                if (ViewState["ESIGSTATUS"].ToString() == "Revoke")
                {
                    strEsigStatus = "RQ";
                    strCrfStatus = "Signature Required";
                }
                else
                {
                    strEsigStatus = "SD";
                    strCrfStatus = "Signed";
                }

                if (ViewState["ESIGTYPE"].ToString() == "SECTION")
                {
                    strSectionName = ViewState["SECTIONNAME"].ToString();
                    objEsignature.GenerateHashValueForSectionData(strTrialName, ViewState["CRFOBJECTID"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["VISITID"].ToString(), strSectionName, ViewState["VERSIONID"].ToString(), ref strHashedString);
                  
                    strDescription = ViewState["AUDITLOGMSGSECTION"].ToString();
                    blnStatus = objEsignature.SignUnsignSection(strTrialName,strLanguage,strLoginID, "Sign", strEsigStatus, strHashedString, Convert.ToInt32(ViewState["CRFOBJECTID"]), Convert.ToInt32(ViewState["VISITID"]), Convert.ToInt32(ViewState["SECTIONID"]), strDescription,Convert.ToString(Session["DEVICETYPE"]), ViewState["VERSIONID"].ToString(), ViewState["CONTEXT"].ToString());

                    objConn = objDBHelper.GetConnObject();
                    objTrans = objConn.BeginTransaction();
                    objSubject.UpdateSubjectStatus(strTrialName, ViewState["CRFOBJECTID"].ToString(), Convert.ToInt32(ViewState["VISITID"]), objDBHelper, objTrans);
                    objTrans.Commit();
                }
                else
                {
                    if (ViewState["ESIGSTATUS"].ToString() != "Revoke")
                    {
                        strDescription = ViewState["AUDITLOGMSGECRF"].ToString();
                    }
                    else
                    {
                        strDescription = ViewState["AUDITLOGMSGECRFREVOKE"].ToString();
                    }
                    blnStatus = objEsignature.SignSubject(strTrialName,strLanguage, strLoginID, strEsigStatus, strCrfStatus, Convert.ToInt32(ViewState["CRFOBJECTID"]),strDescription,Convert.ToString(Session["DEVICETYPE"]),ViewState["VERSIONID"].ToString(), ViewState["ESIGNATURE"].ToString());
                    objSubject.UpdateSubjectStatus(strTrialName, ViewState["CRFOBJECTID"].ToString(), -1, objDBHelper, objTrans);
                }
            }
            catch (Exception ex)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                pnlSignSection.Visible = false;
                if (ViewState["ESIGTYPE"].ToString() == "SECTION")
                {
                    pnlSignedSection.Visible = true;
                    pnlSignedCRF.Visible = false;
                }
                if (ViewState["ESIGTYPE"].ToString() == "SUBJECT")
                {
                    pnlSignedCRF.Visible = true;
                    pnlSignedSection.Visible = false;
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objSecMgmt != null)
                {
                    objSecMgmt = null;
                }
                if (strQuery != null)
                {
                    strQuery = null;
                }
                hinhCRFObjectID.Value = ViewState["CRFOBJECTID"].ToString();
                hinhVisitID.Value = ViewState["VISITID"].ToString();
                hinhSectionId.Value = ViewState["SECTIONID"].ToString();
                if(hinhEsigType.Value == "SUBJECT")
                    hinhClose.Value = "1";    
           }
        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : ValidateUserName
        Description   : Method is used to valiadate the user name and password
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void ValidateUserName()
        {
            string strFlag = string.Empty;
            int pintLoginAttempts = 0;
            int intPwdWarningDays = 0;
            int pintSession = 0;
            string strRedirectUrl = string.Empty;
            string strLogMessage = string.Empty;
            string strResourceDesc = string.Empty;
            string strIsLocked = string.Empty;
            string lstrLMSPassStatus = string.Empty;
            bool blnValUsrPwd = false;
            CoreLibrary.Login objLogin = null;
            try
            {
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                objLogin = new CoreLibrary.Login();
                if (txtLogin.Text.ToUpper() != strLoginID.ToUpper())
                {
                    lblStatusMsg.Text = ViewState["VALIDUSERLOGIN"].ToString();
                    return;
                }
               string lstrLMSStatus = Convert.ToString(Session["LMSActive"]);
               blnValUsrPwd = objLogin.ValidateUserNameAndPassword(strTrialName, txtLogin.Text, strClientID, txtPassword.Text, "ESIG", lstrLMSStatus, ref strFlag, ref pintLoginAttempts, ref intPwdWarningDays, ref pintSession, ref strRedirectUrl, ref lstrLMSPassStatus);
                switch (strFlag)
                {
                    case "1":  // Invalid User Name
                        lblStatusMsg.Text = ViewState["INVALIDUSER"].ToString();
                        break;

                    case "2": // Invalid Password
                        CheckLoginAttempts(pintLoginAttempts, ref strIsLocked);
                        if (strIsLocked == "1")
                        {
                            lblStatusMsg.Text = ViewState["USERSUSPENDED"].ToString(); // User has been suspended due to more number of invalid login password attempts
                            LogoutSession();
                        }
                        else
                            lblStatusMsg.Text = ViewState["INVALIDUSER"].ToString();
                        break;

                    case "0": // Successful login
                        UpdateEsigInfo();
                        break;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (objLogin != null)
                {
                    objLogin = null;
                }
            }
        }

       protected void cmdRevoke_Click(object sender, EventArgs e)
       {
           try
           {
               pnlSignSection.Visible = true;
               pnlSignedCRF.Visible = false;
               pnlSignedSection.Visible = false;
               ViewState["ESIGSTATUS"] = "Revoke";
           }
           catch (Exception ex)
           {
               AccLogHandler.LogPageException(strTrialName, ex);
           }
           finally
           {
               
           }
       }

       protected void cmdOk_Click(object sender, EventArgs e)
       {
           hinhCRFObjectID.Value = ViewState["CRFOBJECTID"].ToString();
           hinhVisitID.Value = ViewState["VISITID"].ToString();
           hinhSectionId.Value = ViewState["SECTIONID"].ToString();
           hinhClose.Value = "1";     
       }
   }
}