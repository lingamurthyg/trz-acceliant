/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Portal
File Name : SecretQuestion.aspx.cs
Type : User Interface
Description : This class is used to verify and update the Secret Question for password reset
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 1.0
Created on : 28-Aug-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         28-Aug-2012     Trianz          Initial version     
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
    public partial class SecretQuestion : System.Web.UI.Page
    {

        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strLanguage = string.Empty;
        string strClientID = string.Empty;
        public string strSecretQuestionSet1 = string.Empty;
        public string strSecretQuestionSet2 = string.Empty;
        public string strSecretQuestionAnswer = string.Empty;
        public string strAlertEnterSecretAnswer1 = string.Empty;
        public string strAlertEnterSecretAnswer2 = string.Empty;
        string[] strarrAnswerIndex = new string[2];
        public string strSpecialCharactersNotAllowed = string.Empty;
         protected void Page_PreInit(object sender, EventArgs e)
         {
             Page.Theme = "Default";
         }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                txtUserName.Text = Convert.ToString(Session["LoginID"]);
                Localization();
                if (!IsPostBack)
                {
                    GetSecretQuestions();
                    GetSecretQuestionFromConfigFile();                   
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            txtSecretAnswer1.Focus();
            txtSecretAnswer1.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            txtSecretAnswer2.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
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
               string[] arrstrResourceLabel = {"RES_LBL_FORGOTPASSWORD",
                                                "RES_LBL_USERNAME",
                                                "RES_LBL_SECRETQ1",
                                                "RES_LBL_SECRETA1",
                                                "RES_LBL_SECRETQ2",
                                                "RES_LBL_SECRETA2",
                                                "RES_LBL_CHECKTHEANSPROVIDEDWHILECHANGINGPWD",
                                                "RES_MSG_ENTERSECRETANS1",
                                                "RES_MSG_ENTERSECRETANS2",
                                                "RES_BTN_SUBMIT",
                                                "RES_LBL_CANCEL",
                                                "RES_MSG_VAL_JSCRIPT_VALSPECCHAR"
                                              };
                objGlobalization = new GlobalizationManager();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    lblForgotPassword.Text = dtblReourceList.Rows[0][1].ToString();
                    lblUserName.Text = dtblReourceList.Rows[1][1].ToString();
                    lblSecretQuestion1.Text = dtblReourceList.Rows[2][1].ToString();
                    lblSecretAnswer1.Text = dtblReourceList.Rows[3][1].ToString();
                    lblSecretQuestion2.Text = dtblReourceList.Rows[4][1].ToString();
                    lblSecretAnswer2.Text = dtblReourceList.Rows[5][1].ToString();
                    lblErrorMessage.Text = dtblReourceList.Rows[6][1].ToString();
                    strAlertEnterSecretAnswer1 = dtblReourceList.Rows[7][1].ToString();
                    strAlertEnterSecretAnswer2 = dtblReourceList.Rows[8][1].ToString();
                    cmdSubmit.Text = dtblReourceList.Rows[9][1].ToString();
                    cmdCancel.Text = dtblReourceList.Rows[10][1].ToString();
                    strSpecialCharactersNotAllowed = dtblReourceList.Rows[11][1].ToString();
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
        Description   : Method is used to get the Secret Questions from DB
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetSecretQuestions()
        {
            string strSQL = string.Empty;
            CoreLibrary.Login objLogin = null;
            try
            {
                objLogin = new CoreLibrary.Login();
                strSecretQuestionAnswer = objLogin.GetUserSeqQtns(txtUserName.Text, strClientID);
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

        #region Get Configuration Information for LMS
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSecretQuestionFromConfigFile
        Description   : Method is used to get the Secret Questions from Configuration file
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
                string[] strarrIndex = new string[2];
                objCommon = new Common();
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
                cboSecretQuestion2.SelectedIndex = Convert.ToInt32(Convert.ToInt32(strarrIndex[1]) - 1);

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

        #region Validating the Secret Question answers
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : ValidateSecretQuestionAnswer
        Description   : Method is used to validateSecret Question and Answer
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        public bool ValidateSecretQuestionAnswer()
        {
            string[] strIndex = new string[2];
            string[] strSecQtn = new string[2];           
            bool blnStatus = false;
            string strQuery = string.Empty;
            Int64 strUserCount = 0;
            User objUser = new User();
            try
            {
                string lstrsecAns1 = Common.DecodeString(hdnFldSecAnswer1.Value);
                string lstrsecAns2 = Common.DecodeString(hdnFldSecAnswer2.Value);
                strUserCount = Convert.ToInt64(objUser.ValidateSecretQuestionAndAnswer(Convert.ToString(txtUserName.Text).Trim(), strClientID, lstrsecAns1.Trim(), lstrsecAns2.Trim()));
                 if (strUserCount > 0)
                    blnStatus = true;
                else
                    blnStatus = false;

                return blnStatus;
            }
            catch (Exception exValidate)
            {
                AccLogHandler.LogPageException(strTrialName, exValidate);
                return false;
            }
        }
        #endregion

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            bool blnStatus = false;
            lblErrorMessage.Visible = false;
            string lstrRedirectPath=string.Empty;
            try
            {
                if (ValidateSecretQuestionAnswer())
                {
                    blnStatus = true;
                }
                else
                {
                    lblErrorMessage.Visible = true;
                }
               lstrRedirectPath="../Portal/ResetPassword.aspx";
            }
            catch (Exception exSecretQuestion)
            {
                AccLogHandler.LogPageException(strTrialName, exSecretQuestion);
            }
            finally
            {
                if (blnStatus)
                    Server.Transfer(lstrRedirectPath, false);
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("../Portal/Login.aspx");
        }
    }
}