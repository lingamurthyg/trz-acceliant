/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Home Page - change Password
File Name : PreferencesChangePassword.aspx.cs
Type : User Interface
Description : This class is used to display the Preferences Page
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 1.0
Created on : 06-Oct-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         06-Oct-2012     Trianz          Initial version     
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
    public partial class PreferencesChangePassword : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strLanguage = string.Empty;
        public string strInvalidPassword = string.Empty;
        public string strPasswordExpiredPlsChange = string.Empty;
        public string strAlertEnterValidOldPwd = string.Empty;
        public string strAlertEnterValidNewPwd = string.Empty;
        public string strAlertEnterValidConfirmPwd = string.Empty;
        public string strAlertOldPwdAndNewPwdShouldNotBeSame = string.Empty;
        public string strAlertNewPwdValidation = string.Empty;
        public string strAlertNewPwdConfirmNotMatch = string.Empty;
        public string strAlertPwdShouldHaveOneNumber = string.Empty;
        public string strAlertSecretAnswerForForgotPwd = string.Empty;
        public string strAlertNoSpecialCharacters = string.Empty;
        public string strWrongOldPassword = string.Empty;
        public string strAlertPwdChar6to50 = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strClientID = string.Empty;
        public string strSpecialCharactersNotAllowed = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
            {
                Session["Theme"] = "Default";
            }
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                Localization();
                txtOldPassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                txtNewPassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                txtConfirmPassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }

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
                                                "RES_BTN_SAVECHANGES",
                                                "RES_LBL_CANCEL",
                                                "RES_AUDIT_WRONGOLDPWDPASSWORDCANNOTBECHANGED",
                                                "RES_MSG_PWDCHARRANGE6TO50",
                                                "RES_MSG_PASSWORDCHANGESUCCESS",
                                                "RES_MSG_VAL_JSCRIPT_VALSPECCHAR"
                                                };
                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);
                if (dtblReourceList.Rows.Count > 0)
                {
                    lblChangePassword.Text = dtblReourceList.Rows[0][1].ToString();
                    lblChangePasswordHeader.Text = dtblReourceList.Rows[0][1].ToString();
                    lblOldPassword.Text = dtblReourceList.Rows[2][1].ToString();
                    lblNewPassword.Text = dtblReourceList.Rows[3][1].ToString();
                    lblConfirmPassword.Text = dtblReourceList.Rows[4][1].ToString();

                    strInvalidPassword = dtblReourceList.Rows[10][1].ToString();
                    strPasswordExpiredPlsChange = dtblReourceList.Rows[1][1].ToString();

                    strAlertEnterValidOldPwd = dtblReourceList.Rows[11][1].ToString();
                    strAlertEnterValidNewPwd = dtblReourceList.Rows[12][1].ToString();
                    strAlertEnterValidConfirmPwd = dtblReourceList.Rows[13][1].ToString();
                    strAlertOldPwdAndNewPwdShouldNotBeSame = dtblReourceList.Rows[14][1].ToString();
                    strAlertNewPwdValidation = dtblReourceList.Rows[15][1].ToString();
                    strAlertNewPwdConfirmNotMatch = dtblReourceList.Rows[16][1].ToString();
                    strAlertPwdShouldHaveOneNumber = dtblReourceList.Rows[17][1].ToString();
                    strAlertSecretAnswerForForgotPwd = dtblReourceList.Rows[18][1].ToString();
                    strAlertNoSpecialCharacters = dtblReourceList.Rows[19][1].ToString();
                    cmdSavePassword.Text = dtblReourceList.Rows[20][1].ToString();
                    cmdCancel.Text = dtblReourceList.Rows[21][1].ToString();
                    strWrongOldPassword = dtblReourceList.Rows[22][1].ToString();
                    strAlertPwdChar6to50 = dtblReourceList.Rows[23][1].ToString();
                    ViewState["PASSWORDCHANGE"] = dtblReourceList.Rows[24][1].ToString();
                    strSpecialCharactersNotAllowed = dtblReourceList.Rows[25][1].ToString();
                }
            }
            catch (Exception exReource)
            {
                AccLogHandler.LogException(strTrialName, exReource);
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

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("../TrialManagement/DashBoard.aspx", false);
        }

        #region ChangePassword
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : ChangePassword
        Description   : Method to change password of the user
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void ChangePassword()
        {
            bool lblnStatus = false;
            try
            {
                Acceliant.CoreLibrary.Login objLogin = new Acceliant.CoreLibrary.Login();
                string lstrOldPassword = Common.DecodeString(txtOldPassword.Text);
                string lstrConfirmPassword = Common.DecodeString(txtConfirmPassword.Text);
                lblnStatus = objLogin.ChangePassword(strLoginID, strTrialName, strClientID, lstrOldPassword, lstrConfirmPassword, strLanguage);
                if (!lblnStatus)
                {
                    lblErrorMessage.Text = strWrongOldPassword;
                    lblErrorMessage.Visible = true;
                    txtOldPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (lblnStatus)
                    Server.Transfer("../TrialManagement/DashBoard.aspx");
            }

        }
        #endregion

        protected void cmdSavePassword_Click(object sender, EventArgs e)
        {
            ChangePassword();
        }
    }
}