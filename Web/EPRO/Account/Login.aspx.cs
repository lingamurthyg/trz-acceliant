//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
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
//
//////////////////////////////////////////////////////////////////////////////////
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.Security;

using Acceliant.Domain.Epro.Entities;

using EProCommonLib;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Globalization;
using System.Data;
using Acceliant.Epro.Presenters;
using Acceliant.LogHandler;
namespace Acceliant.EPRO.Account
{
    /// <summary>
    /// This class is used to authenticate the user.
    /// </summary>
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

            try
            {
                RegisterHyperLink.NavigateUrl = "~/TermsAndCondition.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.QueryString["ReturnUrl"]);
                string languageCode = CultureInfo.CurrentUICulture.Name;
                string errorMsg = string.Empty;
                //resourceManager = new ResourceManager(Session["TrialName"].ToString());
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errorMsg);

                if (resources.Count > 0)
                {
                    //Retrive the label names based on the user selected Language/Culture.

                    ((Label)LoginUser.Controls[0].FindControl("UserNameLabel")).Text = resources["RES_LBL_USERNAME"];
                    ((Label)LoginUser.Controls[0].FindControl("PasswordLabel")).Text = resources["RES_LBL_PWD"];
                    ((Button)LoginUser.Controls[0].FindControl("LoginButton")).Text = resources["RES_BTN_LOGIN"];
                    lnkForgotPassword.Text = resources["RES_LNK_FORGOTPWD"];
                    ((Label)LoginUser.Controls[0].FindControl("lblAccountInfo")).Text = resources["RES_LBL_ACCINFO"];
                    lblHeaderLogInInfo.Text = resources["RES_BTN_LOGIN"];

                    ((RequiredFieldValidator)LoginUser.Controls[0].FindControl("UserNameRequired")).ErrorMessage = resources["RES_VALMSG_USERNAME_REQ"];
                    ((RequiredFieldValidator)LoginUser.Controls[0].FindControl("UserNameRequired")).ToolTip = resources["RES_VALMSG_USERNAME_REQ"];
                    ((RequiredFieldValidator)LoginUser.Controls[0].FindControl("PasswordRequired")).ErrorMessage = resources["RES_VALMSG_PWD_REQ"];
                    ((RequiredFieldValidator)LoginUser.Controls[0].FindControl("PasswordRequired")).ToolTip = resources["RES_VALMSG_PWD_REQ"];
                    spnUserNameMessage.Text = resources["RES_ERRMSG_USERANDPWD"];
                    RegisterHyperLink.Text = resources["RES_LNK_REGISTER"];
                    spnRegisterMessage.Text = resources["RES_LBL_NOACC"];

                    if (!IsPostBack)
                    {
                        //FormsAuthentication.SignOut();
                        if (!string.IsNullOrEmpty(Request.QueryString["SessionExpired"]))
                        {
                            FormsAuthentication.SignOut();//To Clear the Login information
                            string lstrPath = FullyQualifiedApplicationPath + "/Account/Login.aspx?SE=Y&TrialName=" + Request.Cookies["TrialName"].Value;
                            Server.Transfer(lstrPath);
                        }
                        if (!string.IsNullOrEmpty(Request.QueryString["TrialName"]))
                        {
                            Session["TrialName"] = Request.QueryString["TrialName"].ToString();
                        }

                    }
                    if (!string.IsNullOrEmpty(Request.QueryString["SE"]))
                    {
                        Page.RegisterClientScriptBlock("SessionExpire", "<script language=JavaScript> alert('" + resources["RES_MSG_SESSIONEXPIRED"] + "');</script>");
                    }
                    //If Trial Name is null, Redirect to Default page.
                    if (Session["TrialName"] == null)
                    {
                        Response.Redirect("../Default.aspx");
                        return;
                    }

                    if (Request.QueryString["LA"] == "Y")
                    {
                        Page.RegisterClientScriptBlock("LoginAgain", "<script language=JavaScript> alert('" + resources["RES_MSG_LOGINAGAIN"] + "'); </script>");
                    }

                }
                else
                {
                    if (!string.IsNullOrEmpty(errorMsg))
                    {
                        LoginUser.FailureText = errorMsg;
                    }
                }


            }
            catch (Exception ExLoginUserLoggedIn)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExLoginUserLoggedIn.Message);
            }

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
                string noOfDays = string.Empty;
                DataTable dtKeyValue = new DataTable();
                EProCommon objEpro = new EProCommon(Convert.ToString(Session["Language"]));
                bool res = objEpro.ValidateEproLogin(Session["TrialName"].ToString(), UserName, Password, ref errorMessage, out loginMessage, out sessionID, out noOfDays, out dtKeyValue);

                string errorMsg = string.Empty;
                //resourceManager = new ResourceManager(Session["TrialName"].ToString());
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
                    //If User logs in successfully, Get the user type and patient id to get the No.Of questions per page, which is configured by patient, 
                    //from database and put it into session, Which is used while displaying the question in Dataform.
                    res = objEpro.GetPatientUserType(Session["TrialName"].ToString(), UserName, ref patientId, ref userType, ref errorMessage);
                    Session["UserType"] = userType;
                    Session["PatientID"] = patientId;
                    if (Convert.ToString(Session["UserType"]) != "ADMIN")
                    {
                        PatientPreseter patientPreseter = new PatientPreseter();
                        Patient patient = patientPreseter.RetrieveProfile(Session["TrialName"].ToString(), patientId);
                        if (patient.NoOfQuestionsInVisitPage > 0)
                        {
                            Session["NoOfQuestions"] = patient.NoOfQuestionsInVisitPage;
                        }
                        else
                        {
                            Session["NoOfQuestions"] = "0";
                        }
                    }
                    if (!string.IsNullOrEmpty(noOfDays) && !Convert.ToBoolean(Session["FirstTimeLogin"]))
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
            }
        }

        /// <summary>
        /// This method is used to navigate the appropriate page after successful login.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void LoginUser_LoggedIn(object sender, EventArgs e)
        {
            if (Session["UserType"] != null)
            {
                if (Session["UserType"].ToString() == "ADMIN")
                {
                    if (Convert.ToBoolean(Session["FirstTimeLogin"]) || Convert.ToBoolean(Session["PwdExp"]) || Convert.ToBoolean(Session["PwdExpWarning"]))
                    {
                        Response.Redirect("ChangePassword.aspx");
                    }
                    else
                    {
                        Response.Redirect("../Home.aspx");
                    }
                }
                else if (Convert.ToBoolean(Session["FirstTimeLogin"]) || Convert.ToBoolean(Session["PwdExp"]) || Convert.ToBoolean(Session["PwdExpWarning"]))
                {
                    Response.Redirect("ChangePassword.aspx");
                }
                else
                {
                    Response.Redirect("../PatientHome.aspx");
                }
            }
            else
            {
                Response.Redirect("../PatientHome.aspx");
            }
        }

        /// <summary>
        /// This method is used to navigate the forgot password page.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void lnkForgotPassword_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Account/ForgotPassword.aspx");
        }

        public string FullyQualifiedApplicationPath
        {
            get
            {
                //Return variable declaration
                string appPath = null;

                //Getting the current context of HTTP request
                HttpContext context = HttpContext.Current;

                //Checking the current context content
                if (context != null)
                {
                    //Formatting the fully qualified website url/name
                    appPath = string.Format("{0}://{1}{2}{3}", context.Request.Url.Scheme, context.Request.Url.Host, context.Request.Url.Port == 80 ? string.Empty : ":" + context.Request.Url.Port, context.Request.ApplicationPath);

                }

                return appPath;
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
