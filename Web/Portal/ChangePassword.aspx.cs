/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Portal
File Name : ChangePassword.aspx.cs
Type : User Interface
Description : This change the password for a user
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 1.0
Created on : 20-Aug-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         20-Aug-2012     Trianz          Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */


using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.IO;
using Acceliant.GlobalizationHandler;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;

namespace Acceliant.Portal
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strLanguage = string.Empty;
        string strSecretQuestionAnswer = string.Empty;
        string strOtherModule = string.Empty;
        string strClientID = string.Empty;
        public string strPasswordExpiredPlsChange = string.Empty;
        public string strAlertEnterValidOldPwd = string.Empty;
        public string strAlertEnterValidConfirmPwd = string.Empty;
        public string strAlertNewPwdValidation = string.Empty;
        public string strAlertNewPwdConfirmNotMatch = string.Empty;
        public string strAlertSecretAnswerForForgotPwd = string.Empty;
        public string strSpecialCharactersNotAllowed = string.Empty;
        public string strAlertNoSpecialCharacters = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        protected void Page_PreInit(object sender, EventArgs e)
        {
            Page.Theme = "Default";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            strClientID = Convert.ToString(Session["ClientID"]);
            if (Convert.ToString(Request.QueryString["PasswordExpired"]) == "1")
                pnlQuestion.Visible = false;
            if (!IsPostBack)
            {              
                txtOldPassword.Focus();
                GetSecretQuestions();
                GetSecretQuestionFromConfigFile();
                Localization();
            }            
            txtOldPassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            txtNewPassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            txtConfirmPassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            txtSecretAnswer1.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            txtSecretAnswer2.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            strAlertEnterValidOldPwd = Convert.ToString(ViewState["INVALIDOLDPSWD"]);
            strAlertEnterValidConfirmPwd = Convert.ToString(ViewState["INVALIDCONFIRMPSWD"]);
            strAlertNewPwdValidation = Convert.ToString(ViewState["INVALIDNEWPSWD"]);
        }

        #region Localization
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : Method is used to get the localized string for globalization
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblReourceList = null;
            try
            {

                string[] arrstrResourceLabel = {"RES_LNK_CHANGEPASSWORD",
                                                "RES_MSG_PWDEXPIREDCHANGENOW",
                                                "RES_LBL_OLDPASSWORD",
                                                "RES_LBL_NEWPASSWORD",
                                                "RES_LBL_CONFIRMPASSWORD",
                                                "RES_LBL_SECRETQ1",
                                                "RES_LBL_SECRETA1",
                                                "RES_LBL_SECRETQ2",
                                                "RES_LBL_SECRETA2",
                                                "RES_LBL_CHECKTHEANSPROVIDEDWHILECHANGINGPWD",
                                                "RES_MSG_INVALIDCURRENTPWDCASESENSITIVE",
                                                "RES_MSG_ENTERVALIDOLDPWD",
                                                "RES_MSG_ENTERVALIDNEWPWD",
                                                "RES_MSG_ENTERVALIDCONFIRMPWD",
                                                "RES_MSG_NEWPWDCURRENTPWDSHOULDNOTBESAME",
                                                "RES_MSG_NEWPWDVALIDATION",
                                                "RES_MSG_NEWPWDCONFIRMPWDNOMATCH",
                                                "RES_MSG_PWDHAVEATLEASTONENUMBER",
                                                "RES_MSG_SECRETANSFORFORGOTPASSWORD",
                                                "RES_MSG_PWDNOSPECIALCHARS",
                                                "RES_MSG_PWDCHARRANGE6TO50",
                                                "RES_SUBMONTR_PAGE_TITLE_III",
                                                "RES_LBL_RPTCLINICALTRIAL",
                                                "RES_AUDIT_USERPASSWORDCHANGED",
                                                "RES_AUDIT_WRONGOLDPWDPASSWORDCANNOTBECHANGED",
                                                "RES_AUDIT_FAILEDTOCHANGEPASSWORD",
                                                "RES_BTN_SUBMIT",
                                                "RES_LBL_CANCEL",
                                                "RES_MSG_VAL_JSCRIPT_VALSPECCHAR",
                                                "RES_MSG_PWDNOSPECIALCHARS",
                                                "RES_MSG_PHONENONOTREG"
                                                };

                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    lblChangePassword.Text = dtblReourceList.Rows[0][1].ToString();
                    lblOldPassword.Text = dtblReourceList.Rows[2][1].ToString();
                    lblNewPassword.Text = dtblReourceList.Rows[3][1].ToString();
                    lblConfirmPassword.Text = dtblReourceList.Rows[4][1].ToString();
                    lblSecretQuestion1.Text = dtblReourceList.Rows[5][1].ToString();
                    lblSecretAnswer1.Text = dtblReourceList.Rows[6][1].ToString();
                    lblSecretQuestion2.Text = dtblReourceList.Rows[7][1].ToString();
                    lblSecretAnswer2.Text = dtblReourceList.Rows[8][1].ToString();
                    ViewState["INVALIDPASSWORD"] = dtblReourceList.Rows[10][1].ToString();
                    strPasswordExpiredPlsChange = dtblReourceList.Rows[1][1].ToString();
                    ViewState["INVALIDOLDPSWD"] = dtblReourceList.Rows[11][1].ToString();
                    strAlertEnterValidOldPwd =Convert.ToString(ViewState["INVALIDOLDPSWD"]);
                    ViewState["INVALIDCONFIRMPSWD"] = dtblReourceList.Rows[13][1].ToString();
                    strAlertEnterValidConfirmPwd = Convert.ToString(ViewState["INVALIDCONFIRMPSWD"]);
                    ViewState["INVALIDNEWPSWD"] = dtblReourceList.Rows[15][1].ToString();
                    strAlertNewPwdValidation = Convert.ToString(ViewState["INVALIDNEWPSWD"]);
                    strAlertNewPwdConfirmNotMatch = dtblReourceList.Rows[16][1].ToString();
                    strAlertSecretAnswerForForgotPwd = dtblReourceList.Rows[18][1].ToString();
                    this.Page.Title = dtblReourceList.Rows[21][1].ToString() + " : " + dtblReourceList.Rows[22][1].ToString();
                    ViewState["USERPASSWORDCHANGED"] = dtblReourceList.Rows[23][1].ToString();
                    ViewState["WRONGOLDPWDPASSWORD"] = dtblReourceList.Rows[24][1].ToString();
                    ViewState["FAILEDTOCHANGEPASSWORD"] = dtblReourceList.Rows[25][1].ToString();
                    hinhErrorMsg.Value = dtblReourceList.Rows[12][1].ToString() + "|" + dtblReourceList.Rows[19][1].ToString() + "|" + dtblReourceList.Rows[17][1].ToString() + "|" + dtblReourceList.Rows[20][1].ToString() + "|" + dtblReourceList.Rows[14][1].ToString();
                    cmdSubmit.Text = dtblReourceList.Rows[26][1].ToString();
                    cmdCancel.Text = dtblReourceList.Rows[27][1].ToString();
                    strSpecialCharactersNotAllowed = dtblReourceList.Rows[28][1].ToString();
                    strAlertNoSpecialCharacters = dtblReourceList.Rows[29][1].ToString();
                    ViewState["RES_MSG_PHONENONOTREG"] = dtblReourceList.Rows[30][1].ToString();
                }
            }
            catch (Exception exReource)
            {
                AccLogHandler.LogPageException(strTrialName, exReource);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblReourceList != null)
                {
                    dtblReourceList.Dispose();
                }
            }
        }
        #endregion

        #region Get the secret questions and answers
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSecretQuestions
        Description   : Method is used to get secret question and answer
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetSecretQuestions()
        {
            string lstrSQL = string.Empty;
            CoreLibrary.Login objLogin = null;
            string lstrUserName = Convert.ToString(Session["LoginID"]);
            try
            {
                objLogin = new CoreLibrary.Login();
                strSecretQuestionAnswer = objLogin.GetUserSeqQtns(lstrUserName, strClientID);
            }
            catch (Exception exSecretQuestion)
            {
                AccLogHandler.LogPageException(strTrialName, exSecretQuestion);
            }
            finally
            {
                if (objLogin != null)
                {
                    objLogin = null;
                }

            }
        }
        #endregion

        #region GetSecretQuestionFromConfigFile
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSecretQuestionFromConfigFile
        Description   : Method is used to get secret question for configuration file
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetSecretQuestionFromConfigFile()
        {
            Common objCommon = null;
            try
            {
                objCommon = new Common();
                string[] strarrSecQtn = new string[2];
                string[] strarrIndex = new string[2];
                string[] strarrAnswerIndex = new string[2];
                XmlDocument xmlConfigFile = new XmlDocument();
                objCommon.GetDataFromConfig(strTrialName, ref xmlConfigFile);
                XmlNodeList xmlnodeSecretQuestion1 = xmlConfigFile.GetElementsByTagName("ForgotPasswordItem1");
                XmlNodeList xmlnodeSecretQuestion2 = xmlConfigFile.GetElementsByTagName("ForgotPasswordItem2");
                int index1 = 0;
                if (strSecretQuestionAnswer != "~" && strSecretQuestionAnswer != "")
                {
                    strarrIndex = Convert.ToString(strSecretQuestionAnswer).Split('~');
                }
                foreach (XmlNode xn in xmlnodeSecretQuestion1)
                {
                    string[] arrTest = xn.InnerText.Split('.');
                    cboSecretQuestion1.Items.Add(arrTest[1].ToString());
                    cboSecretQuestion1.Items[index1].Value = arrTest[0].ToString();
                    index1++;
                }
                index1 = 0;
                foreach (XmlNode xn in xmlnodeSecretQuestion2)
                {
                    string[] arrTest = xn.InnerText.Split('.');
                    cboSecretQuestion2.Items.Add(arrTest[1].ToString());
                    cboSecretQuestion2.Items[index1].Value = arrTest[0].ToString();
                    index1++;
                }
                cboSecretQuestion1.SelectedIndex = Convert.ToInt32(Convert.ToInt32(strarrIndex[0]) - 1);
                hinhSecretQuestion1.Value = cboSecretQuestion1.SelectedValue;
                cboSecretQuestion2.SelectedIndex = Convert.ToInt32(Convert.ToInt32(strarrIndex[1]) - 1);
                hinhSecretQuestion2.Value = cboSecretQuestion2.SelectedValue;
                if (strSecretQuestionAnswer != "~" && strSecretQuestionAnswer != "")
                {
                    txtSecretAnswer1.Text = strarrAnswerIndex[0];
                    txtSecretAnswer2.Text = strarrAnswerIndex[1];
                }
            }
            catch (Exception exLogin)
            {
                AccLogHandler.LogPageException(strTrialName, exLogin);
            }
            finally
            {
                if (objCommon != null)
                {
                    objCommon = null;
                }
            }
        }
        #endregion


        #region ChangePassword and Secret Question
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : ChangePasswordSecretQuestion
        Description   : Method is used to updated the secret Question and Answer and password
        Author        : R.SaravanaPerumal
        Arguments     : TrialName, Login ID and  Old password
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void ChangePasswordSecretQuestion()
        {
            string strModule = string.Empty;
            string strSessionId = string.Empty;
            string strLogMessage = string.Empty;
            string strTableName = string.Empty;
            string strResourceDesc = string.Empty;
            string strURLTORedirect = string.Empty;
            string strQuery = string.Empty;
            string lstrOldPassword = string.Empty;
            string strPasswordAcc = string.Empty;
            string strPasswordEpro = string.Empty;
            string strEncrptedPassword = string.Empty;
            string lstrNewPassword = string.Empty;
            bool blnFlag = false;
            EventNotifier objEventNotifier = null;
            string strUTCDateTime = null;
            CoreLibrary.Login objLogin = null;
            DBHelper objDBHelper = null;
            DataTable dtblUserDetails = null;
            try
            {
                objDBHelper = new DBHelper();
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objEventNotifier = new EventNotifier();
                objLogin = new CoreLibrary.Login();
                // Checkong Old Password
                strQuery = "SELECT PASSWORD,LMSPASSSTATUS FROM CTUSER WHERE LOGINID = '" + strLoginID.ToString().Trim() + "' AND CLIENTID=" + strClientID + "";
                dtblUserDetails = objDBHelper.FillDataTable(strQuery);
                lstrOldPassword = Common.DecodeString(txtOldPassword.Text);
                lstrNewPassword = Common.DecodeString(txtNewPassword.Text);
                if (dtblUserDetails.Rows.Count > 0)
                {

                    strPasswordAcc = dtblUserDetails.Rows[0]["PASSWORD"].ToString();
                    if (dtblUserDetails.Rows[0]["LMSPASSSTATUS"].ToString() == "0")
                        strModule = "LMS";
                    else
                        strModule = "Acceliant";

                    if (Convert.ToString(Session["LMSActive"]) != "YES")
                    {
                        strModule = "Acceliant";
                    }
                    strTableName = "CTUSER";
                }
                if (strPasswordAcc == string.Empty)
                {
                    strQuery = "SELECT PASSWORD FROM EPRO_CTUSER WHERE LOGINID = '" + strLoginID.ToString().Trim() + "' AND CLIENTID=" + strClientID + "";
                    strPasswordEpro = objDBHelper.ExecuteScalar(strQuery).ToString();
                    strModule = "ePRO";
                    strTableName = "EPRO_CTUSER";
                }
                strEncrptedPassword = objLogin.GetEncryptedPassword(strTrialName, lstrOldPassword);
                if (strEncrptedPassword == strPasswordAcc || strEncrptedPassword == strPasswordEpro)
                {

                    string strEncrPwd = objLogin.GetEncryptedPassword(strTrialName, lstrNewPassword);
                    string strSCDateTime = TimeZoneUtility.GetUTC();
                    strQuery = "UPDATE " + strTableName + " SET SEQQTNID = '" + cboSecretQuestion1.SelectedValue.ToString() + "', SEQQTNID2 = '" + cboSecretQuestion2.SelectedValue.ToString() + "', SEQANS = '" + txtSecretAnswer1.Text + "',SEQANS2 = '" + txtSecretAnswer2.Text + "',PASSWORD = '" + strEncrPwd + "', ISFIRSTLOGIN ='0', PASSWORDCHANGEDATE = ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery = strQuery + " TO_DATE('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS') ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery = strQuery + " CONVERT(datetime,'" + strSCDateTime + "') ";
                    strQuery = strQuery + " WHERE LOGINID = '" + strLoginID + "' AND CLIENTID=" + strClientID + "";

                    int intNoOfRecAff = objDBHelper.ExecuteNonQuery(strQuery);
                    if (intNoOfRecAff > 0)
                    {
                        objEventNotifier.LogNonCRFMessage("CTADMIN", "CTMS_" + strClientID, "F", strLoginID, strUTCDateTime, "MODIFY", Common.CheckDeviceType(), ViewState["USERPASSWORDCHANGED"].ToString(), QueueName.AuditLogQueue);
                        switch (strModule)
                        {
                            case "Acceliant":
                                objLogin.CreateSession(strLoginID, "I", strClientID, ref strSessionId);
                                Session["SESSIONID"] = strSessionId;
                                Session["TranId"] = "CTP006";
                                if (Convert.ToString(Session["OTP"]) == "YES")
                                {
                                    OTPGeneration();
                                    strURLTORedirect = "../Portal/Login.aspx?FromPage=changepassword";
                                }
                                else
                                {
                                    if (Convert.ToInt32(Session["RoleID"]) != 12)                                   
                                            strURLTORedirect = "../TrialManagement/DashBoard.aspx";                                   
                                    else
                                    {
                                        Session["TrialName"] = CoreLibrary.Login.GetUsersTrial(Convert.ToString(Session["LoginID"]), strClientID);
                                        strURLTORedirect = "~/Subjects/SubjectList.aspx";
                                    }
                                }
                                break;
                            case "ePRO":
                                strURLTORedirect = "http://" + System.Environment.MachineName + "/epro/default.aspx?TrialName=" + strTrialName;
                                break;
                            case "LMS":
                                if (Convert.ToString(Session["LMSActive"]) == "YES")
                                {
                                    strOtherModule = "1";
                                    strURLTORedirect = Session["LMSURL"].ToString();
                                    Session.Remove("LMSURL");
                                }
                                else
                                {
                                    if (Convert.ToString(Session["OTP"]) == "YES")
                                    {
                                        OTPGeneration();
                                        strURLTORedirect = "../Portal/Login.aspx?FromPage=changepassword&TrialName=" + strTrialName;
                                    }
                                    else
                                    {
                                        if (Convert.ToInt32(Session["RoleID"]) != 12)
                                            strURLTORedirect = "../TrialManagement/DashBoard.aspx";
                                        else
                                        {
                                            Session["TrialName"] = CoreLibrary.Login.GetUsersTrial(Convert.ToString(Session["LoginID"]), strClientID);
                                            strURLTORedirect = "~/Subjects/SubjectList.aspx";
                                        }
                                    }
                                }
                                break;
                        }
                    }
                    blnFlag = true;
                }
                else
                {
                    blnFlag = false;
                    objEventNotifier.LogNonCRFMessage("CTADMIN", "CTMS_" + strClientID, "F", strLoginID, strUTCDateTime, "MODIFY", Common.CheckDeviceType(), ViewState["WRONGOLDPWDPASSWORD"].ToString(), QueueName.AuditLogQueue);
                    lblErrorMessage.Text = ViewState["INVALIDPASSWORD"].ToString();
                    lblErrorMessage.Visible = true;
                }
            }
            catch (Exception exSource)
            {
                strLogMessage = ViewState["FAILEDTOCHANGEPASSWORD"].ToString().Replace("%%1%%", exSource.ToString());
                objEventNotifier.LogNonCRFMessage("CTADMIN", "CTMS_" + strClientID, "F", strLoginID, strUTCDateTime, "MODIFY", Common.CheckDeviceType(), ViewState["WRONGOLDPWDPASSWORD"].ToString(), QueueName.AuditLogQueue);
                AccLogHandler.LogPageException(strClientID, exSource);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objEventNotifier != null)
                {
                    objEventNotifier = null;
                }
                if (objLogin != null)
                {
                    objLogin = null;
                }
                if (dtblUserDetails != null)
                {
                    dtblUserDetails.Dispose();
                }
                if (strUTCDateTime != null)
                {
                    strUTCDateTime = null;
                }
                if (blnFlag)
                {
                    if (strOtherModule == "1")
                        Response.Redirect(strURLTORedirect);
                    else
                        Server.Transfer(strURLTORedirect);
                }
            }
        }
        #endregion

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            ChangePasswordSecretQuestion();
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("../Portal/Login.aspx", false);
        }
        #region OTPGeneration
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : OTPGeneration
        Description   : Method is used to generate the OTP
        Author        : Prakash Natarajan
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        protected void OTPGeneration()
        {
            try
            {
                string lstrOTP = CoreLibrary.Login.GenerateOTP();
                CoreLibrary.Login objLogin = new CoreLibrary.Login();
                bool lblnResult = objLogin.UpdateOTP(strClientID, lstrOTP, Convert.ToString(Session["LoginID"]), strLanguage);
                if (lblnResult)
                    Session["TranID"] = "CTP011";
                else
                    MessageBox.Show(Convert.ToString(ViewState["RES_MSG_PHONENONOTREG"]));
            }
            catch (Exception exOTPGeneration)
            {
                AccLogHandler.LogPageException(strTrialName, exOTPGeneration);
            }
        }
        #endregion OTPGeneration
    }
}