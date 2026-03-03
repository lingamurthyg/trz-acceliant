/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Portal
File Name : ResetPassword.aspx.cs
Type : User Interface
Description : This class is used to reset the new password
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 1.0
Created on : 27-Aug-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         27-Aug-2012     Trianz          Initial version     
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
using System.Text;


namespace Acceliant.Portal
{
    public partial class ResetPassword : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strLanguage = string.Empty;
        string strClientID = string.Empty;
        public string strAlertPasswordCannotBeEmpty = string.Empty;
        public string strAlertConfirmPasswordCannotBeEmpty = string.Empty;
        public string strAlertshoulContainOneNumber= string.Empty;
        public string strAlertNoSpecialCharacters = string.Empty;
        public string strAlertPwdShouldContainOneNumber = string.Empty;
        public string strAlertPwdNotCorrectlyConfirmed = string.Empty;
        public string strAlertPwdChar6to50 = string.Empty;
        public string strAlertValueForConfirmPassword = string.Empty;        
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
                txtNewPassword.Focus();
                Localization();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            txtNewPassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            txtConfirmPassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            cmdSubmit.Attributes.Add("onclick", "javascript:return EncryptedValue()");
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
               string[] arrstrResourceLabel = {"RES_LBL_INFORMATION",
                                                "RES_LBL_NEWPASSWORD",
                                                "RES_LBL_CONFIRMPASSWORD",
                                                "RES_MSG_PASSWORDCANNOTBEEMPTY",
                                                "RES_MSG_PWDNOSPECIALCHARS",
                                                "RES_MSG_PWDSHLDCONTAINATLEASTONENUM",
                                                "RES_MSG_NEWPWDNOTCORRECTLYCONFIRMED",
                                                "RES_MSG_PWDCHARRANGE6TO50",
                                                "RES_MSG_ENTERVALIDCONFIRMPWD",
                                                "RES_AUDIT_USERPASSWORDCHANGED",
                                                "RES_AUDIT_FAILEDTOCHANGEPASSWORD",
                                                "RES_BTN_SUBMIT",
                                                "RES_LBL_CANCEL"
                                               };
               objGlobalization = new GlobalizationManager();
               dtblReourceList = new DataTable();
               dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    lblInformation.Text = dtblReourceList.Rows[0][1].ToString();
                    lblNewPassword.Text = dtblReourceList.Rows[1][1].ToString();
                    lblConfirmPassword.Text = dtblReourceList.Rows[2][1].ToString();
                    strAlertPasswordCannotBeEmpty = dtblReourceList.Rows[3][1].ToString();
                    strAlertConfirmPasswordCannotBeEmpty = dtblReourceList.Rows[3][1].ToString();
                    strAlertNoSpecialCharacters = dtblReourceList.Rows[4][1].ToString();
                    strAlertPwdShouldContainOneNumber = dtblReourceList.Rows[5][1].ToString();
                    strAlertPwdNotCorrectlyConfirmed = dtblReourceList.Rows[6][1].ToString();
                    strAlertPwdChar6to50 = dtblReourceList.Rows[7][1].ToString();
                    strAlertValueForConfirmPassword = dtblReourceList.Rows[8][1].ToString();
                    ViewState["USERPASSWORDCHANGED"] = dtblReourceList.Rows[9][1].ToString();
                    ViewState["FAILEDTOCHANGEPASSWORD"] = dtblReourceList.Rows[10][1].ToString();
                    cmdSubmit.Text = dtblReourceList.Rows[11][1].ToString();
                    cmdCancel.Text = dtblReourceList.Rows[12][1].ToString();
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
  

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                string strMessage = string.Empty;
                Acceliant.CoreLibrary.Login objLogin = new Acceliant.CoreLibrary.Login();              
                string lstrConfirmPassword = Common.DecodeString(txtConfirmPassword.Text);
                if (objLogin.UpdateUserPassword(strLoginID, lstrConfirmPassword, strClientID, strLanguage, ref strMessage))
                {
                    MessageBox.Show(strMessage);
                    Session["TranId"] = "CTP001";
                }
            }
            catch (Exception exReset)
            {
                AccLogHandler.LogPageException(strTrialName, exReset);
            }
            finally
            {
                Server.Transfer("../Portal/Login.aspx");
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("../Portal/Login.aspx");
        }
    }
}