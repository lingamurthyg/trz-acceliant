//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : Login.aspx.cs
//   CLASS NAME(S)	    : Login
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 20-Sep-2010
//   Current Version #	: <1.000>
//
/////////////////////////////////////// REVISIONS ////////////////////////////////
//
// Date		     Name			         Version#    Description
// -----------	----------------------- ----------  ------------------------------
// 
//////////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using Acceliant.Epro.Presenters;
using Acceliant.Domain.Epro.Entities;
using EProCommonLib;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Globalization;
using System.Data;
using Acceliant.LogHandler;

/// <summary>
/// This class is used to authenticate the user.
/// </summary>
namespace Acceliant.EPRO.Mobile
{
    public partial class Login : EPROBasePage
    {
        //ResourceManager resourceManager;

        /// <summary>
        /// This method is used to check whethere the user is logging un first time or not 
        /// and whethere the session is expired or not and responds accordingly.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            string errorMsg = string.Empty;
            EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
            Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errorMsg);

            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["SessionExpired"]))
                {
                    FormsAuthentication.SignOut();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = resources["RES_MSG_SESSIONEXPIRED"];
                }
                if (!string.IsNullOrEmpty(Request.QueryString["TrialName"]))
                {
                    Session["TrialName"] = Request.QueryString["TrialName"].ToString();
                }
            }
            if (Session["TrialName"] == null)
            {
                lblMessage.Visible = true;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = resources["RES_VALMSG_TRIALINQUERYSTRING"];
            }


            string languageCode = CultureInfo.CurrentUICulture.Name;

            //I18 Support
            ((Label)LoginUser.Controls[0].FindControl("UserNameLabel")).Text = resources["RES_LBL_USERNAME"];
            ((Label)LoginUser.Controls[0].FindControl("PasswordLabel")).Text = resources["RES_LBL_PWD"];
            ((Button)LoginUser.Controls[0].FindControl("LoginButton")).Text = resources["RES_BTN_LOGIN"];
            ((LinkButton)LoginUser.Controls[0].FindControl("lnkForgotPassword")).Text = resources["RES_LNK_FORGOTPWD"];
            ((Label)LoginUser.Controls[0].FindControl("lblAccountInfo")).Text = resources["RES_LBL_ACCINFO"];
            lblHeaderLogInInfo.Text = resources["RES_BTN_LOGIN"];
        }

        /// <summary>
        /// This method validates the user against credential provided by user. 
        /// If user provides correct credentials system will allow to Login else displays the appropriate user message.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void LoginUser_Authenticate(object sender, AuthenticateEventArgs e)
        {
            try
            {
                string errorMessage = string.Empty;
                string loginMessage = string.Empty;
                string sessionID = string.Empty;
                EProCommon objEpro = new EProCommon(Convert.ToString(Session["Language"]));
                string noOfDays = string.Empty;
                DataTable dtKeyValue = new DataTable();
                bool res = objEpro.ValidateEproLogin(Session["TrialName"].ToString(), UserName, Password, ref errorMessage, out loginMessage, out sessionID, out noOfDays, out dtKeyValue);

                string errorMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errorMsg);

                if (!res)
                {
                    e.Authenticated = false;
                    if (!string.IsNullOrEmpty(loginMessage) && loginMessage != "-1")
                    {
                        string loginFailMessage = string.Empty;
                        switch (loginMessage)
                        {
                            case "1":
                                //loginFailMessage = "Invalid Entry. Note that the username and passwords are case-sensitive.";
                                loginFailMessage = resources["RES_ERRMSG_INVALIDENTRY"];
                                break;
                            case "3":
                                //loginFailMessage = "Suspended/Inactive user tried to login";
                                loginFailMessage = resources["RES_ERRMSG_SUSPENDORINACTIVEUSER"];
                                break;
                            case "4":
                                //loginFailMessage = "User suspended/locked after crossing allowed login attempts. Please contact the Help Desk to unlock the user";
                                loginFailMessage = resources["RES_ERRMSG_SUSPENDORLOCKEDUSER"];
                                break;
                            case "5":
                                //loginFailMessage = "No data found/Invalid User";
                                loginFailMessage = resources["RES_ERRMSG_NODATAFOUND"];
                                break;
                            case "6":
                                //loginFailMessage = "Deleted user tried to login";
                                loginFailMessage = resources["RES_ERRMSG_DELETEDUSER"];
                                break;
                            default:
                                loginFailMessage = loginMessage;
                                break;
                        }
                        LoginUser.FailureText = loginFailMessage;
                    }
                    else
                    {
                        LoginUser.FailureText = errorMessage;
                    }
                }
                else
                {
                    if (loginMessage == "200")
                    {
                        Session["FirstTimeLogin"] = true;
                    }
                    else
                    {
                        Session["FirstTimeLogin"] = false;
                    }
                    e.Authenticated = res;
                    Session["UserSessionID"] = sessionID;
                    Session["UserName"] = UserName;

                    string patientId = string.Empty;
                    string userType = string.Empty;
                    res = objEpro.GetPatientUserType(Session["TrialName"].ToString(), UserName, ref patientId, ref userType, ref errorMessage);
                    Session["UserType"] = userType;
                    Session["PatientID"] = patientId;
                    //For Mobile devices the number of questions displayed is 1.
                    Session["NoOfQuestions"] = "1";
                    if (Session["UserType"] != null)
                    {
                        if (Session["UserType"].ToString() == "ADMIN")
                        {
                            e.Authenticated = false;
                            FormsAuthentication.SignOut();
                            LoginUser.FailureText = resources["RES_ERRMSG_LOGINUSERFAILURE"];
                        }
                    }
                    if (!string.IsNullOrEmpty(noOfDays))
                    {
                        string PwdExpiryDays = string.Empty;
                        string PwdExpiryWarningDays = string.Empty;
                        for (int i = 0; i < dtKeyValue.Rows.Count; i++)
                        {
                            if (string.Compare(dtKeyValue.Rows[i][0].ToString(), "PwdExpiryDays", true) == 0)
                            {
                                PwdExpiryDays = dtKeyValue.Rows[i][1].ToString();
                            }
                            if (string.Compare(dtKeyValue.Rows[i][0].ToString(), "PwdExpiryWarningDays", true) == 0)
                            {
                                PwdExpiryWarningDays = dtKeyValue.Rows[i][1].ToString();
                            }
                        }
                        if (Convert.ToInt32(noOfDays) > Convert.ToInt32(PwdExpiryDays))
                        {
                            Session["PwdExp"] = true;
                        }
                        else
                        {
                            Session["PwdExp"] = false;
                            if (Convert.ToInt32(noOfDays) > Convert.ToInt32(PwdExpiryWarningDays))
                            {
                                Session["PwdExpWarning"] = true;
                                Session["PwdExpWarningDays"] = Convert.ToInt32(PwdExpiryDays) - Convert.ToInt32(noOfDays);
                            }
                            else
                            {
                                Session["PwdExpWarning"] = false;
                                Session["PwdExpWarningDays"] = "";
                            }
                        }
                    }
                }
            }
            catch (Exception ExLoginUserAuthenticate)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExLoginUserAuthenticate.Message);
                LoginUser.FailureText = ExLoginUserAuthenticate.Message;
            }
        }

        /// <summary>
        /// This method is used to navigate the appropriate page after successful login.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void LoginUser_LoggedIn(object sender, EventArgs e)
        {
            FormsAuthentication.RedirectFromLoginPage(LoginUser.UserName, false);
            if (Convert.ToBoolean(Session["FirstTimeLogin"]) || Convert.ToBoolean(Session["PwdExp"]))
            {
                Response.Redirect("Account/ChangePassword.aspx");
            }
            else
            {
                Session["DeviceType"] = "Mobile";
                Session["NoOfQuestions"] = "1";
                Response.Redirect("Home.aspx");
            }
        }

        #region Interface Members

        public string UserName
        {
            get { return LoginUser.UserName; }
            set { LoginUser.UserName = value; }
        }

        public string Password
        {
            get { return LoginUser.Password; }
        }
        public string NewPassword
        {
            get { return ""; }
        }



        #endregion
    }
}
