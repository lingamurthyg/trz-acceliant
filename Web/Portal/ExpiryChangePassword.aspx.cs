/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Portal
File Name : ExpiryChangePassword.aspx.cs
Type : User Interface
Description : This class is used to reset the password after giving warning to the user with the number of days of expiry
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 1.0
Created on : 27-Sep-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         27-Sep-2012     Trianz          Initial version     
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
    public partial class ExpiryChangePassword : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strLanguage = string.Empty;
        public string strAlertPasswordCannotBeEmpty = string.Empty;
        public string strAlertConfirmPasswordCannotBeEmpty = string.Empty;
        public string strAlertshoulContainOneNumber= string.Empty;
        public string strAlertNoSpecialCharacters = string.Empty;
        public string strAlertPwdShouldContainOneNumber = string.Empty;
        public string strAlertPwdNotCorrectlyConfirmed = string.Empty;
        public string strAlertPwdChar6to50 = string.Empty;
        public string strAlertValueForConfirmPassword = string.Empty;
        public string strAlertEnterValidOldPwd = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strInvalidPassword = string.Empty;
        public string strMessage = string.Empty;
        string strClientID = string.Empty;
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
                hinhOTPStatus.Value = Convert.ToString(Session["OTP"]) + "|" + Convert.ToString(Session["RoleID"]);
                if (!IsPostBack)
                {
                    strMessage = Session["Message"].ToString();
                    Session["Message"] = null;
                }
                txtOldPassword.Focus();
                Localization();
                if(Convert.ToString(Session["RoleID"]) == "12")
                    Session["TrialName"] = CoreLibrary.Login.GetUsersTrial(Convert.ToString(Session["LoginID"]), strClientID);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            this.txtOldPassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.txtNewPassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.txtConfirmPassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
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
                                                "RES_LBL_NEWPASSWORD",
                                                "RES_LBL_CONFIRMPASSWORD",
                                                "RES_MSG_PASSWORDCANNOTBEEMPTY",
                                                "RES_MSG_PWDNOSPECIALCHARS",
                                                "RES_MSG_PWDSHLDCONTAINATLEASTONENUM",
                                                "RES_MSG_NEWPWDNOTCORRECTLYCONFIRMED",
                                                "RES_MSG_PWDCHARRANGE6TO50",
                                                "RES_MSG_ENTERVALIDCONFIRMPWD",
                                                "RES_MSG_ENTERVALIDOLDPWD",
                                                "RES_MSG_INVALIDCURRENTPWDCASESENSITIVE",
                                                "RES_LBL_OLDPASSWORD",
                                                "RES_AUDIT_USERPASSWORDCHANGED",
                                                "RES_AUDIT_WRONGOLDPWDPASSWORDCANNOTBECHANGED",
                                                "RES_AUDIT_FAILEDTOCHANGEPASSWORD",
                                                "RES_BTN_SUBMIT",
                                                "RES_LBL_CANCEL",
                                                "RES_MSG_VAL_JSCRIPT_VALSPECCHAR",
                                                "RES_MSG_NEWPWDCURRENTPWDSHOULDNOTBESAME"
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
                    strAlertEnterValidOldPwd = dtblReourceList.Rows[9][1].ToString();
                    strInvalidPassword = dtblReourceList.Rows[10][1].ToString();
                    ViewState["INVALIDPASSWORD"] = dtblReourceList.Rows[10][1].ToString();
                    lblOldPassword.Text = dtblReourceList.Rows[11][1].ToString();
                    ViewState["USERPASSWORDCHANGED"] = dtblReourceList.Rows[12][1].ToString();
                    ViewState["WRONGOLDPWDPASSWORD"] = dtblReourceList.Rows[13][1].ToString();
                    ViewState["FAILEDTOCHANGEPASSWORD"] = dtblReourceList.Rows[14][1].ToString();
                    cmdSubmit.Text = dtblReourceList.Rows[15][1].ToString();
                    cmdCancel.Text = dtblReourceList.Rows[16][1].ToString();
                    strSpecialCharactersNotAllowed = dtblReourceList.Rows[17][1].ToString();
                    hinhErrorMsg.Value = dtblReourceList.Rows[18][1].ToString();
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
      

        #region Reseting the User Password
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UpdateUserPassword
        Description   : Method is used to update the User Password
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        public bool UpdateUserPassword()
        {

            string strSeqQtnId = string.Empty;
            string strSQL = string.Empty;
            string strEncryptedPassword = string.Empty;
            int intQueryStatus = 0;
            string strLogMessage = string.Empty;
            string strResourceDesc = string.Empty;
            string strModule = string.Empty;            
            string strPasswordAcc = string.Empty;
            string strPasswordEpro = string.Empty;
            string strEncrptedPassword = string.Empty;
            string strTableName = string.Empty;            
            EventNotifier objEventNotifier = null;
            string strUTCDateTime = null;
            CoreLibrary.Login objLogin = null;
            DBHelper objDBHelper = null;
            DataTable dtblUserDetails = null;
            strClientID = Convert.ToString(Session["ClientID"]);
            string lstrOldPassword = string.Empty;
            string lstrNewPassword = string.Empty;            
            try
            {
                objEventNotifier = new EventNotifier();
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objLogin = new CoreLibrary.Login();
                objDBHelper = new DBHelper();
                // Checkong Old Password
                lstrOldPassword = Common.DecodeString(txtOldPassword.Text);
                lstrNewPassword = Common.DecodeString(txtNewPassword.Text);
                strSQL = "SELECT PASSWORD,LMSPASSSTATUS FROM CTUSER WHERE LOGINID = '" + strLoginID.ToString().Trim() + "' AND CLIENTID=" + strClientID + "";
                dtblUserDetails = objDBHelper.FillDataTable(strSQL);
                if (dtblUserDetails.Rows.Count > 0)
                {
                    strPasswordAcc = dtblUserDetails.Rows[0]["PASSWORD"].ToString();
                    if (dtblUserDetails.Rows[0]["LMSPASSSTATUS"].ToString() == "0")
                        strModule = "LMS";
                    else
                        strModule = "Acceliant";

                    strTableName = "CTUSER";
                }
                if (strPasswordAcc == string.Empty)
                {
                    strSQL = "SELECT PASSWORD FROM EPRO_CTUSER WHERE LOGINID = '" + strLoginID.ToString().Trim() + "' AND CLIENTID=" + strClientID + "";
                    strPasswordEpro = objDBHelper.ExecuteScalar(strSQL).ToString();
                    strModule = "ePRO";
                    strTableName = "EPRO_CTUSER";
                }
                strEncrptedPassword = objLogin.GetEncryptedPassword(strTrialName, lstrOldPassword);
                if (strEncrptedPassword == strPasswordAcc || strEncrptedPassword == strPasswordEpro)
                {
                    string strConfiguration = Configuration.DefaultConnection;
                    string strEncrPwd = objLogin.GetEncryptedPassword(strTrialName, lstrNewPassword);

                    strSQL = "UPDATE " + strTableName + " SET PASSWORD = '" + strEncrPwd + "', PASSWORDCHANGEDATE = ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSQL = strSQL + " to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'), ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSQL = strSQL + " convert(datetime,'" + strUTCDateTime + "'), ";
                    strSQL = strSQL + " ISACTIVE = 1, LOCKED = 0, LASTUPDATEDLOGINID = '" + strLoginID + "' WHERE LOGINID = '" + strLoginID + "' AND CLIENTID=" + strClientID + "";
                    intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL);
                    if (intQueryStatus > 0)
                    {
                        objEventNotifier.LogNonCRFMessage("CTADMIN", "CTMS_" + strClientID, "S", strLoginID, strUTCDateTime, "RESET", Common.CheckDeviceType(), ViewState["USERPASSWORDCHANGED"].ToString(), QueueName.AuditLogQueue);
                        return true;
                    }
                    else
                        return false;
                }
                else
                {
                    objEventNotifier.LogNonCRFMessage("CTADMIN", "CTMS_"+strClientID, "F", strLoginID, strUTCDateTime, "MODIFY", Common.CheckDeviceType(), ViewState["WRONGOLDPWDPASSWORD"].ToString(), QueueName.AuditLogQueue);
                    lblErrorMessage.Text = Convert.ToString(ViewState["INVALIDPASSWORD"]);
                    lblErrorMessage.Visible = true;
                    return false;
                }
            }
            catch (Exception exResetPassword)
            {
                strLogMessage = ViewState["FAILEDTOCHANGEPASSWORD"].ToString().Replace("%%1%%", exResetPassword.ToString());
                objEventNotifier.LogNonCRFMessage("CTADMIN", "CTMS_"+strClientID, "F", strLoginID, strUTCDateTime, "MODIFY", Common.CheckDeviceType(), strLogMessage, QueueName.AuditLogQueue);
                AccLogHandler.LogPageException(strClientID, exResetPassword);
                return false;
            }
            finally
            {
                if (objEventNotifier != null)
                {
                    objEventNotifier = null;
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objLogin != null)
                {
                    objLogin = null;
                }
                if (dtblUserDetails != null)
                {
                    dtblUserDetails.Dispose();
                }
            }
        }
        #endregion

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            try
            {                      
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally {
                if (UpdateUserPassword())
                {
                    Session["TranId"] = "CTP006";            
                    if (Convert.ToString(Session["OTP"]) == "YES")
                    {
                        OTPGeneration();
                        Server.Transfer("../Portal/Login.aspx", false);
                    }
                    else
                    {
                        if (Convert.ToInt32(Session["RoleID"]) != 12)
                        {
                            if (Convert.ToString(Session["ClientCode"]).ToUpper() == "ACC_1")
                                Server.Transfer("~/TrialManagement/ClientList.aspx?Module=ClientList", false);
                            else
                                Server.Transfer("~/TrialManagement/DashBoard.aspx?Module=Home", false);
                        }
                        else
                        {
                            Session["TrialName"] = CoreLibrary.Login.GetUsersTrial(Convert.ToString(Session["LoginID"]), strClientID);
                            Server.Transfer("~/Subjects/SubjectList.aspx");
                        }
                    }
                }
            }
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