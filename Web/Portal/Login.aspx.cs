/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Portal
File Name : Login.aspx.cs
Type : User Interface
Description : This class is used to Login a user by validating the username and password and the status of the user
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
using System.Text;
using System.Web.Script.Serialization;
using Acceliant.AcceliantSMSLibrary;
using System.Net;

namespace Acceliant.Portal
{
    public partial class Login : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        int intExist = 0;
        string strPasswordExpiryWarning = string.Empty;
        string strURLforLMS = string.Empty;
        public string strAlertEnterValidUserName = string.Empty;
        public string strAlertEnterValidClientCode = string.Empty;
        public string strAlertEnterValidPwd = string.Empty;
        string strTranID = string.Empty;
        string strURLToBeRedirected = string.Empty;
        public string strClientID = string.Empty;
        static string strComponentName = string.Empty;
        string strIdentityID = string.Empty;
        public string strInvalidCredentials = string.Empty;
        public string strSpecialCharactersNotAllowed = string.Empty;
        public string strAlertNoSpecialCharacters = string.Empty;
        public string strOTPCode = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            Page.Theme = "Default";
            Session["Theme"] = "Default";
        }

        protected void Page_Load(object sender, EventArgs e)
        {          
            try
            {             
                Session["TrialName"] = strTrialName;
                strTrialName = "CTADMIN";
                strClientID = Convert.ToString(Session["ClientID"]);
                GetDataFromConfig();
                Localization();
                strComponentName = Common.CheckDeviceType();
                if (!IsPostBack)
                {
                    pnlUserID.Visible = true;
                    pnlClientCode.Visible = true;
                    pnlMessage.Visible = false;
                    pnlOTP.Visible = false;
                    pnlInvalidTrial.Visible = false;
                    if (Request.QueryString["accVal"] == "2")
                        OTPGeneration(); 
                }                        
                SetTransaction();
                Session["DEVICETYPE"] = Request.UserAgent.IndexOf("Windows NT") > -1 ? "Desktop" : "Tablet PC";                           
                imbLogin.Attributes.Add("onclick", "javascript:return ClientValidationUserName();");
               
            }
            catch (Exception exTransaction)
            {
                AccLogHandler.LogPageException(strTrialName, exTransaction);
            }
        }


        #region SetTransaction
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : SetTransaction
        Description   : Method is used to set the Transaction based on Transaction ID's
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void SetTransaction()
        {

            try
            {
                if (Convert.ToString(Session["TranID"]) != string.Empty)
                {
                    strTranID = Session["TranID"].ToString();
                }
                else
                {
                    strTranID = "CTP001";
                }

                switch (strTranID)
                {
                    case "CTP003":
                        {
                            LogoutSession();
                            Session["TranID"] = "CTP001";
                            break;
                        }
                    case "CTP004":
                        {
                            Session["TranID"] = "CTP001";
                            MessageBox.Show(ViewState["SESSIONEXPIREDLOGIN"].ToString());
                            break;
                        }
                    case "CTP005":
                        {
                            Session["TranID"] = "CTP001";
                            MessageBox.Show(ViewState["INVALIDSESSIONRELOGIN"].ToString());
                            break;
                        }
                    case "CTP007":
                        {
                            Session["TranID"] = "CTP001";
                            txtLoginID.Text = "";
                            MessageBox.Show(ViewState["ACCOUNTNOTVALID"].ToString());
                            break;
                        }
                    case "CTP009":
                        {
                            HideControls();
                            txtPassword.Focus();
                            Page.Form.DefaultButton = imbLogin.UniqueID;
                            break;
                        }
                    case "CTP011":
                        {
                            pnlOTPVerify.Visible = false;
                            pnlOTP.Visible = true;
                            imbCancel.Visible = true;
                            Page.Form.DefaultButton = imbLogin.UniqueID;
                            break;
                        }
                    default:
                        Session["TranID"] = "CTP001";
                        break;
                }

            }
            catch (Exception exTransaction)
            {
                AccLogHandler.LogPageException(strTrialName, exTransaction);
            }
            finally
            {

            }
        }
        #endregion

        #region HideControls
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : HideControls
        Description   : Method is used to hide the controls and show only the password entry screen
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void HideControls()
        {
            try
            {
                pnlUserID.Visible = false;
                pnlClientCode.Visible = false;             
                pnlMessage.Visible = true;
                imbCancel.Visible = true;
                lkbForgotPassword.Visible = false;
                txtLoginID.Text = Session["LoginID"].ToString();
                lblSessionInfo.Visible = true;
                lblMessage.Visible = true;
                lblMessage.Text = ViewState["ACTIVESESSION"].ToString();
                intExist = 1;
            }
            catch (Exception exLogin)
            {
                AccLogHandler.LogPageException(strTrialName, exLogin);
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
            EventNotifier objEventNotifier = null;
            CoreLibrary.Login objCommonLogin = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrType = string.Empty;
            try
            {
                objEventNotifier = new EventNotifier();
                objCommonLogin = new CoreLibrary.Login();
                strIdentityID = "CTMS_" + Convert.ToString(Session["ClientID"]);
                objCommonLogin.DeleteSession(Session["LoginID"].ToString(), Session["SESSIONID"].ToString(), Convert.ToString(Session["ClientID"]));
                objEventNotifier.LogNonCRFMessage("CTADMIN", strComponentName, "S", Session["LoginID"].ToString(), strUTCDateTime, "Logout", strIdentityID, ViewState["USERLOGGEDOUT"].ToString(), QueueName.AuditLogQueue);
                strTranID = "";

            }
            catch (Exception exLogout)
            {
                AccLogHandler.LogPageException(strTrialName, exLogout);
            }
            finally
            {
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

        #region Get Configuration Information from Default.config
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetDataFromConfig
        Description   : Method is used to get the data from configuration file
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void GetDataFromConfig()
        {
            string strContactNumber = string.Empty;
            string strEMailID = string.Empty;
            string strdefaultConfigFile = string.Empty;
            string lstrUserIPAddress = string.Empty;
            string[] lstrarrUserIPAddress = null;
            string[] lstrarrIPAddressConfig = null;
            string[] lstrarrIPConfig1 = null;
            string[] lstrarrIPConfig2 = null;            
            Common objCommon = null;
            try
            {
                objCommon = new Common();
                XmlDocument xmlConfigFile = new XmlDocument();
                objCommon.GetDataFromConfig(strTrialName, ref xmlConfigFile);
                XmlNodeList objXMLNodeList = xmlConfigFile.SelectNodes("configuration/TrustedIP/IPAddress");
                if (xmlConfigFile.SelectSingleNode("configuration/globalization/Language") != null)
                {
                    strLanguage = xmlConfigFile.SelectSingleNode("configuration/globalization/Language").InnerText;
                    Session["RecordsPerPage"] = xmlConfigFile.SelectSingleNode("configuration/userinterface/recordsperpage").InnerText;
                    strEMailID = xmlConfigFile.SelectSingleNode("configuration/login/LoginDialogCustomerCareInfo").InnerText;
                    strContactNumber = xmlConfigFile.SelectSingleNode("configuration/login/LoginDialogCustomerCarePhone").InnerText;
                    lnkHelpDeskEMail.NavigateUrl = "mailto:" + strEMailID;
                    lnkHelpDeskEMail.Text = strEMailID;
                    lblContactNumber.Text = strContactNumber;
                    Session["LMSActive"] = Convert.ToString(xmlConfigFile.SelectSingleNode("configuration/lms/active").InnerText).ToUpper();
                    strURLforLMS = xmlConfigFile.SelectSingleNode("configuration/lms/url").InnerText;
                    Session["LMSWEBSERVICEURL"] = xmlConfigFile.SelectSingleNode("configuration/lms/webservice").InnerText;
                    Session["LMSURL"] = strURLforLMS;
                    Session["Language"] = strLanguage;
                    Session["SMSActive"] = Convert.ToString(xmlConfigFile.SelectSingleNode("configuration/sms/active").InnerText).ToUpper();
                    Session["OTP"] = string.Empty;
                    if (Convert.ToString(Session["SMSActive"]) == "YES")
                    {
                        Session["OTP"] = "YES";
                        lstrUserIPAddress = CoreLibrary.Login.GetUserIPAddress();
                       // lstrUserIPAddress = "172.16.64.22";
                        if (lstrUserIPAddress != string.Empty && lstrUserIPAddress !="::1")
                        {
                            lstrarrUserIPAddress = lstrUserIPAddress.Split('.');
                            lstrUserIPAddress = lstrarrUserIPAddress[0] + "." + lstrarrUserIPAddress[1] + "." + lstrarrUserIPAddress[2];
                        }
                        foreach (XmlNode xmlNode in objXMLNodeList)
                        {
                            if (xmlNode.InnerText != string.Empty)
                            {
                                lstrarrIPAddressConfig = xmlNode.InnerText.Split('-');
                                lstrarrIPConfig1 = lstrarrIPAddressConfig[0].Split('.');
                                lstrarrIPConfig2 = lstrarrIPAddressConfig[1].Split('.');
                                if (lstrUserIPAddress == lstrarrIPConfig1[0] + "." + lstrarrIPConfig1[1] + "." + lstrarrIPConfig1[2] && lstrUserIPAddress == lstrarrIPConfig2[0] + "." + lstrarrIPConfig2[1] + "." + lstrarrIPConfig2[2])
                                {

                                    if (Convert.ToInt32(lstrarrUserIPAddress[3]) >= Convert.ToInt32(lstrarrIPConfig1[3]) && Convert.ToInt32(lstrarrUserIPAddress[3]) <= Convert.ToInt32(lstrarrIPConfig2[3]))
                                    {
                                        Session["OTP"] = "NO";
                                        break;
                                    }
                                }
                            }
                        }
                    }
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
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblReourceList = null;
            try
            {

                string[] arrstrResourceLabel = {"RES_LBL_LOGINCAPS",
                                             "RES_LBL_USERNAME",
                                             "RES_LBL_PASSWORDSMALL",
                                             "RES_LNK_GO",
                                             "RES_LBL_FORGOTPASSWORD",
                                             "RES_LBL_FORQUERIESPLZCONTACT",
                                             "RES_AUDIT_USERLOGGEDOUT",
                                             "RES_LBL_ACCOUNTACTIVESESSION",
                                             "RES_MSG_ACCOUNTNOTVALID",
                                             "RES_MSG_ESIGN_INVLDENTRY",
                                             "RES_MSG_PWDEXPIRYDAYSCHANGEPWD",
                                             "RES_MSG_PWDEXPIREDCHANGENOW",
                                             "RES_MSG_PLEASELOGINAGAIN",
                                             "RES_MSG_TRIALNOTAVAILABLE",
                                             "RES_LBL_RPTCLINICALTRIAL",
                                             "RES_MSG_LOGINIDDELETED",
                                             "RES_MSG_ENTERVALIDUSERNAME",
                                             "RES_MSG_ENTERVALIDPASSWORD",
                                             "RES_MSG_SESSIONEXPIREDLOGIN",
                                             "RES_SUBMONTR_PAGE_TITLE_III",
                                             "RES_MSG_SESSIONEXPIREDLOGIN",
                                             "RES_FAILUREINVALIDSESSIONRELOGIN",
                                             "RES_MSG_LOGINISSUSPENDED",
                                             "RES_AUDIT_USERLOGINSUSPENDEDAFTERINVALIDATTEMPTS",
                                             "RES_MSG_UNABLETOVALIDATELOGINID",
                                             "RES_AUDIT_LOGINSUCCESS",
                                             "RES_BTN_SUBMIT",
                                             "RES_LBL_CANCEL",
                                             "RES_LBL_CRFPRNTPREVW_TRLNAME",
                                             "RES_MSG_EPROISINVALID",
                                             "RES_LBL_CLIENTCODE",
                                             "RES_MSG_ENTERVALIDCLIENTCODE",
                                             "RES_MSG_INVALIDCREDENTIALS",
                                             "RES_MSG_VAL_JSCRIPT_VALSPECCHAR",
                                             "RES_MSG_PWDNOSPECIALCHARS",
                                             "RES_LBL_REGENERATE",
                                             "RES_LBL_OTPCODE",
                                             "RES_MSG_PHONENONOTREG"
                                             };
                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    lblLoginHeader.Text = dtblReourceList.Rows[0][1].ToString();
                    txtLoginID.Attributes["placeholder"] = dtblReourceList.Rows[1][1].ToString();
                    txtPassword.Attributes["placeholder"] = dtblReourceList.Rows[2][1].ToString();
                    lkbForgotPassword.Text = dtblReourceList.Rows[4][1].ToString() + "?";
                    lblQueriesContact.Text = dtblReourceList.Rows[5][1].ToString();
                    ViewState["USERLOGGEDOUT"] = dtblReourceList.Rows[6][1].ToString();
                    ViewState["ACTIVESESSION"] = dtblReourceList.Rows[7][1].ToString();
                    ViewState["ACCOUNTNOTVALID"] = dtblReourceList.Rows[8][1].ToString();
                    ViewState["INVALIDENTRY"] = dtblReourceList.Rows[9][1].ToString();
                    strPasswordExpiryWarning = dtblReourceList.Rows[10][1].ToString();
                    ViewState["TRIALNOTAVAILABLE"] = dtblReourceList.Rows[13][1].ToString();
                    ViewState["RES_MSG_LOGINIDDELETED"] = dtblReourceList.Rows[15][1].ToString();
                    strAlertEnterValidUserName = dtblReourceList.Rows[16][1].ToString();
                    strAlertEnterValidPwd = dtblReourceList.Rows[17][1].ToString();
                    this.Page.Title = dtblReourceList.Rows[19][1].ToString() + " : " + dtblReourceList.Rows[14][1].ToString();
                    ViewState["SESSIONEXPIREDLOGIN"] = dtblReourceList.Rows[20][1].ToString();
                    ViewState["INVALIDSESSIONRELOGIN"] = dtblReourceList.Rows[21][1].ToString();
                    ViewState["LOGINISSUSPENDED"] = dtblReourceList.Rows[22][1].ToString();
                    ViewState["USERLOGINSUSPENDED"] = dtblReourceList.Rows[23][1].ToString();
                    ViewState["UNABLETOVALIDATELOGINID"] = dtblReourceList.Rows[24][1].ToString();
                    ViewState["LOGINSUCCESS"] = dtblReourceList.Rows[25][1].ToString();
                    imbLogin.Text = dtblReourceList.Rows[26][1].ToString();
                    imbCancel.Text = dtblReourceList.Rows[27][1].ToString();
                    txtLoginID.Attributes["placeholder"] = dtblReourceList.Rows[1][1].ToString();
                    ViewState["InvalidTrialName"] = dtblReourceList.Rows[28][1].ToString() + " " + dtblReourceList.Rows[29][1].ToString();
                    txtClientCode.Attributes["placeholder"] = dtblReourceList.Rows[30][1].ToString();
                    ViewState["RES_MSG_ENTERVALIDCLIENTCODE"] = dtblReourceList.Rows[31][1].ToString();
                    strAlertEnterValidClientCode = dtblReourceList.Rows[31][1].ToString();
                    ViewState["RES_MSG_INVALIDCREDENTIALS"] = dtblReourceList.Rows[32][1].ToString();
                    strInvalidCredentials = dtblReourceList.Rows[32][1].ToString();
                    strSpecialCharactersNotAllowed = dtblReourceList.Rows[33][1].ToString();
                    strAlertNoSpecialCharacters = dtblReourceList.Rows[34][1].ToString();
                    lnkRegenOTP.Text = dtblReourceList.Rows[35][1].ToString();
                    strOTPCode = dtblReourceList.Rows[36][1].ToString();
                    txtOTP.Attributes["placeholder"] = dtblReourceList.Rows[36][1].ToString();
                    ViewState["RES_MSG_PHONENONOTREG"] = dtblReourceList.Rows[37][1].ToString();
                     
                }
            }
            catch (Exception exResource)
            {
                AccLogHandler.LogPageException(strTrialName, exResource);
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

     

        #region Create Session
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : CreateSession
        Description   : Method is used to create a session
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : bool 
        ----------------------------------------------------------------------------------------------
        */
        private bool CreateSession()
        {
            bool blnSession = false;
            string strSessionID = string.Empty;
            CoreLibrary.Login objCommonLogin = null;
            try
            {
                objCommonLogin = new CoreLibrary.Login();
                blnSession = objCommonLogin.CreateSession(txtLoginID.Text.ToString().Trim(), "I", strClientID, ref strSessionID);
                Session["SESSIONID"] = strSessionID;
                return blnSession;
            }
            catch (Exception exError)
            {
                AccLogHandler.LogPageException(strTrialName, exError);
                return false;
            }
            finally
            {
                if (objCommonLogin != null)
                {
                    objCommonLogin = null;
                }
            }
        }

        #endregion

        #region Loading User details
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : LoadUserDetails
        Description   : Method is used to load the user details and store in session
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        private bool LoadUserDetails()
        {
            User objUser = null;
            DataTable dtblUserStatus = null;
            bool blnStatus = false;
            try
            {
                dtblUserStatus = new DataTable();
                objUser = new User();
                dtblUserStatus = objUser.GetGlobalUserInfo(Session["LoginID"].ToString(), strClientID);
                if (dtblUserStatus.Rows.Count > 0)
                {
                    Session["COLOR"] = dtblUserStatus.Rows[0]["USERTHEME"].ToString();
                    if (Convert.ToString(Session["COLOR"]) == string.Empty)
                        Session["COLOR"] = "#178a7b";
                    Session["RoleID"] = dtblUserStatus.Rows[0]["ROLEID"].ToString();
                    if (dtblUserStatus.Rows[0]["ALLOWSCROLL"].ToString() == "Y")
                        Session["ALLOWSCROLL"] = "scroll";
                    else
                        Session["ALLOWSCROLL"] = "noscroll";
                    Session["USERTIMEZONE"] = dtblUserStatus.Rows[0]["TIMEZONE"].ToString();
                    Session["UserType"] = dtblUserStatus.Rows[0]["USERTYPE"].ToString();
                    blnStatus = true;
                }

                return blnStatus;
            }
            catch (Exception exError)
            {
                AccLogHandler.LogPageException(strTrialName, exError);
                return blnStatus;
            }
            finally
            {
                if (objUser != null)
                {
                    objUser = null;
                }
                if (dtblUserStatus != null)
                {
                    dtblUserStatus.Dispose();
                }
            }
        }
        #endregion

        private void CredentialsMisMatch()
        {
            if (Request.QueryString["Flag"] == "1")
            {
                strURLToBeRedirected = "../TrialManagement/TrialList.aspx";

                ClientScript.RegisterStartupScript(typeof(Page), "../TrialManagement/UserTrialList.aspx", "<script type='text/JavaScript'>window.close();</script>");
            }
            else { strURLToBeRedirected = "Login.aspx"; }
        }

        #region Validating the user name and password
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : ValidateUserName
        Description   : Method is used to the user name and password and check user status and session etc
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void ValidateUserName()
        {
            CoreLibrary.Login objCommonLogin = null;
            EventNotifier objEventNotifier = null;
            try
            {
                objCommonLogin = new CoreLibrary.Login();
                objEventNotifier = new EventNotifier();
                string strFlag = string.Empty;
                int pintLoginAttempts = 0;
                int intPwdWarningDays = 0;
                int pintSession = 0;
                string strRedirectUrl = string.Empty;
                string strLogMessage = string.Empty;
                string strResourceDesc = string.Empty;
                string strIsLocked = string.Empty;
                string lstrLMSStatus = string.Empty;
                string lstrLMSPassStatus = string.Empty;
                bool blnValUsrPwd = false;
                ViewState["OTHERMODULE"] = "N";
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                lstrLMSStatus = Convert.ToString(Session["LMSActive"]);
                string lstrPassword = string.Empty;
                strIdentityID = "CTMS_" + Convert.ToString(Session["ClientID"]);              
                lstrPassword = Common.DecodeString(txtPassword.Text);
                blnValUsrPwd = objCommonLogin.ValidateUserNameAndPassword(strTrialName, Session["LoginID"].ToString(), strClientID, lstrPassword, Convert.ToString(intExist), lstrLMSStatus, ref strFlag, ref pintLoginAttempts, ref intPwdWarningDays, ref pintSession, ref strRedirectUrl, ref lstrLMSPassStatus);
                switch (strFlag)
                {
                    case "1":  // Invalid User Name
                        MessageBox.Show(ViewState["INVALIDENTRY"].ToString());
                        objEventNotifier.LogNonCRFMessage("CTADMIN", strComponentName, "F", Session["LoginID"].ToString(), strUTCDateTime, "Login", strIdentityID, ViewState["UNABLETOVALIDATELOGINID"].ToString(), QueueName.AuditLogQueue);
                        txtLoginID.Text = "";
                        txtLoginID.Focus();
                        Session["TranID"] = "CTP001";
                        strURLToBeRedirected = "Login.aspx";
                        break;

                    case "2": // Invalid Password
                        txtLoginID.Text = "";
                        MessageBox.Show(ViewState["INVALIDENTRY"].ToString());
                        strURLToBeRedirected = "Login.aspx";
                        break;
                    case "10": // User Locked
                        txtLoginID.Text = "";
                        MessageBox.Show(ViewState["ACCOUNTNOTVALID"].ToString());
                        strURLToBeRedirected = "Login.aspx";
                        break;

                    case "3": // User Inactive
                        MessageBox.Show(ViewState["ACCOUNTNOTVALID"].ToString());
                        strURLToBeRedirected = "Login.aspx";
                        break;
                    case "4": // User Deleted
                        MessageBox.Show(ViewState["RES_MSG_LOGINIDDELETED"].ToString());
                        strURLToBeRedirected = "Login.aspx";
                        break;
                    case "5": // User Locked
                        MessageBox.Show(ViewState["ACCOUNTNOTVALID"].ToString());
                        strURLToBeRedirected = "Login.aspx";
                        break;
                    case "6": // Session Already Exist
                        Session["TranId"] = "CTP009";
                        strURLToBeRedirected = "Login.aspx";
                        txtPassword.Focus();
                        break;
                    case "7": // First Login
                        LoadUserDetails();
                        strURLToBeRedirected = "ChangePassword.aspx";
                        break;
                    case "8": // Password Expired
                        LoadUserDetails();
                        strURLToBeRedirected = "ChangePassword.aspx?PasswordExpired=1";
                        break;
                    case "9": // Warning to change password
                        strPasswordExpiryWarning = strPasswordExpiryWarning.Replace("%%1%%", Convert.ToString(intPwdWarningDays));
                        LoadUserDetails();
                        CreateSession();
                        Session["TranId"] = "CTP010";
                        Session["Message"] = strPasswordExpiryWarning;
                        strURLToBeRedirected = "ExpiryChangePassword.aspx";
                        break;
                    case "0":
                        if (!LoadUserDetails())
                        {
                            MessageBox.Show(ViewState["INVALIDENTRY"].ToString());
                            Session["TranID"] = "CTP001";
                            strURLToBeRedirected = "Login.aspx";
                        }
                        else
                        {
                            CreateSession();                            
                            strLogMessage = ViewState["LOGINSUCCESS"].ToString();
                            objEventNotifier.LogNonCRFMessage("CTADMIN", strComponentName, "S", Session["LoginID"].ToString(), strUTCDateTime, "Login", strIdentityID, strLogMessage, QueueName.AuditLogQueue);
                            if (strRedirectUrl == "Acceliant")
                            {
                                if (Convert.ToString(Session["OTP"]) == "YES")
                                    OTPGeneration();
                                else
                                {
                                    Session["TranId"] = "CTP006";
                                    if (Convert.ToInt32(Session["RoleID"]) != 12)
                                    {
                                        if (Convert.ToString(Session["ClientCode"]).ToUpper() == "ACC_1")
                                            strURLToBeRedirected = "~/TrialManagement/ClientList.aspx?Module=ClientList";
                                        else
                                            strURLToBeRedirected = "~/TrialManagement/DashBoard.aspx?Module=Home";
                                    }
                                    else
                                    {
                                        Session["TrialName"] = CoreLibrary.Login.GetUsersTrial(Convert.ToString(Session["LoginID"]), strClientID);
                                        strURLToBeRedirected = "~/Subjects/SubjectList.aspx";
                                    }
                                }
                            }
                            else if (strRedirectUrl == "ePRO")
                            {
                                ViewState["OTHERMODULE"] = "Y";
                                strURLToBeRedirected = Request.Url.AbsoluteUri;
                                strURLToBeRedirected = strURLToBeRedirected.Remove(strURLToBeRedirected.LastIndexOf('/'));
                                strURLToBeRedirected = strURLToBeRedirected + "/epro/default.aspx?TrialName=" + strTrialName;
                            }
                            else if (strRedirectUrl == "LMS")
                            {
                                if (Session["LMSActive"].ToString() == "YES")
                                {
                                    ViewState["OTHERMODULE"] = "Y";
                                    strURLToBeRedirected = strURLforLMS + "?TrialName=" + Server.UrlEncode(strTrialName) + "&UserID=" + Server.UrlEncode(txtLoginID.Text.Trim()) + "&Login=" + Server.UrlEncode("True");
                                }
                                else
                                {
                                    Session["TranId"] = "CTP006";
                                    if (Convert.ToString(Session["OTP"]) == "YES")
                                        OTPGeneration();
                                    else
                                    {
                                        if (Convert.ToInt32(Session["RoleID"]) != 12)
                                            strURLToBeRedirected = "~/TrialManagement/DashBoard.aspx?Module=Home";
                                        else
                                        {
                                            Session["TrialName"] = CoreLibrary.Login.GetUsersTrial(Convert.ToString(Session["LoginID"]), strClientID);
                                            strURLToBeRedirected = "~/Subjects/SubjectList.aspx";
                                        }
                                    }
                                }
                            }
                        }
                        break;
                }
            }
            catch (Exception exError)
            {
                AccLogHandler.LogPageException(strTrialName, exError);
            }
            finally
            {
                if (objCommonLogin != null)
                {
                    objCommonLogin = null;
                }
                if (objEventNotifier != null)
                {
                    objEventNotifier = null;
                }
            }
        }
        #endregion

        protected void imbLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToString(Session["TranID"]) == "CTP011")
                    OTPVerification();
                else
                {
                    Session["TrialName"] = string.Empty;
                    Session["Module"] = string.Empty;
                    string lstrClientCode = string.Empty;
                    lstrClientCode = Common.DecodeString(txtClientCode.Text);
                    CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    if (txtLoginID.Text != string.Empty)
                        Session["LoginID"] = txtLoginID.Text;
                    if (lstrClientCode != string.Empty)
                    {
                        strClientID = objLogin.GetClientID(lstrClientCode);
                        if (strClientID == string.Empty)
                        {
                            txtLoginID.Text = string.Empty;
                            txtPassword.Text = string.Empty;
                            MessageBox.Show(Convert.ToString(ViewState["RES_MSG_INVALIDCREDENTIALS"]));
                            return;
                        }
                        Session["ClientID"] = strClientID;
                        Session["ClientCode"] = lstrClientCode;
                    }
                    ValidateUserName();
                }
            }
            catch (Exception exError)
            {
                AccLogHandler.LogPageException(strTrialName, exError);
            }
            if (Convert.ToString(ViewState["OTHERMODULE"]) == "Y")
            {
                if (strURLToBeRedirected.Contains(strURLforLMS))
                    Response.AddHeader("REFRESH", "0;URL=" + strURLToBeRedirected);
                else
                    Response.Redirect(strURLToBeRedirected.Trim(), false);
            }
            else
                Server.Transfer(strURLToBeRedirected);
        }

        protected void lkbForgotPassword_Click(object sender, EventArgs e)
        {
            Response.Redirect("ForgotPassword.aspx");
        }

        protected void imbCancel_Click(object sender, EventArgs e)
        {
            Session["TranId"] = "CTP001";
            Server.Transfer("Login.aspx");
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
                strURLToBeRedirected = "Login.aspx";
            }
            catch (Exception exOTPGeneration)
            {
                AccLogHandler.LogPageException(strTrialName, exOTPGeneration);
            }
        }
        #endregion OTPGeneration


        #region OTPVerification
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : OTPVerification
        Description   : Method is used to verify the OTP
        Author        : Prakash Natarajan
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        protected void OTPVerification()
        {
            try
            {
                string lstrString = string.Empty;
                CoreLibrary.Login objLogin = new CoreLibrary.Login();
                bool lblnResult = objLogin.VerifyOTP(strClientID, txtOTP.Text.Trim(), Convert.ToString(Session["LoginID"]), strLanguage, ref lstrString);
                if (lblnResult)
                {
                    if (Convert.ToInt32(Session["RoleID"]) != 12)
                        strURLToBeRedirected = "~/TrialManagement/DashBoard.aspx?Module=Home";
                    else
                    {
                        Session["TrialName"] = CoreLibrary.Login.GetUsersTrial(Convert.ToString(Session["LoginID"]), strClientID);
                        strURLToBeRedirected = "~/Subjects/SubjectList.aspx";
                    }
                }
                else
                {
                    MessageBox.Show(lstrString);
                    Session["TranID"] = "CTP011";
                    strURLToBeRedirected = "Login.aspx";
                }
            }
            catch (Exception exOTPVerification)
            {
                AccLogHandler.LogPageException(strTrialName, exOTPVerification);
            }
        }
        #endregion OTPVerification

        protected void lnkRegenOTP_Click(object sender, EventArgs e)
        {
            OTPGeneration();
        }

        
    }
}