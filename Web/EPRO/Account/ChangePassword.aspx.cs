//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : ChangePassword.aspx.cs
//   CLASS NAME(S)	    : ChangePassword
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 20-Oct-2010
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
using System.Web.UI.WebControls;
using EProCommonLib;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Globalization;
using System.Data;
using System.Web.Security;
using System.Collections.Generic;
using Acceliant.LogHandler;

namespace Acceliant.EPRO.Account
{
    public partial class ChangePassword : EPROBasePage
    {
        string errorMsg = string.Empty;
        bool res = false;

        /// <summary>
        /// This method is used to fill the secret questions and label text.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                // Retrive the label names based on the user selected Language/Culture.
                //ResourceManager resourceManager = new ResourceManager(Session["TrialName"].ToString());
                string errorMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errorMsg);
                string languageCode = CultureInfo.CurrentUICulture.Name;
                if (resources.Count > 0)
                {
                    spnChangePassword.Text = resources["RES_LBL_CHNGPWD"];
                    CurrentPasswordLabel.Text = resources["RES_LBL_OLDPWD"];
                    NewPasswordLabel.Text = resources["RES_LBL_NEWPWD"];
                    ConfirmNewPasswordLabel.Text = resources["RES_LBL_CNFRMNEWPWD"];
                    lblSecQuestins.Text = resources["RES_LBL_SECRQUESTIONS"];
                    lblSecretQuestion1.Text = resources["RES_LBL_SECRQUESTION1"];
                    lblSecretAns1.Text = resources["RES_LBL_SECRANS1"];
                    lblSecretQuestion2.Text = resources["RES_LBL_SECRQUESTION2"];
                    lblSecretAns2.Text = resources["RES_LBL_SECRANS2"];

                    CancelPushButton.Text = resources["RES_BTN_CANCEL"];
                    ChangePasswordPushButton.Text = resources["RES_BTN_UPDATE"];

                    PWDEXPIRYWARNMSG = resources["RES_MSG_PWDEXPIRYWARNMSG"];
                    OLDPWDREQUIRED = resources["RES_VALMSG_OLDPWDREQUIRED"];
                    PWDSHLDHAVNUMBER = resources["RES_VALMSG_PWDSHLDHAVNUMBER"];
                    OLDANDNEWPWDSHLDNTSAME = resources["RES_VALMSG_OLDANDNEWPWDSHLDNTSAME"];
                    PWDWITHNUMBERS = resources["RES_VALMSG_PWDWITHNUMBERS"];
                    NEWPWDREQUIRED = resources["RES_VALMSG_NEWPWDREQUIRED"];
                    CONFIRMPWDSHLDMATCHWITHNEWPWD = resources["RES_VALMSG_CONFIRMPWDSHLDMATCHWITHNEWPWD"];
                    CONFIRMPWDREQUIRED = resources["RES_VALMSG_CONFIRMPWDREQUIRED"];
                    SECANSWERSREQUIRED = resources["RES_VALMSG_SECANSWERSREQUIRED"];


                    if (!IsPostBack)
                    {

                        EProCommon objEProCommon = new EProCommon();
                        DataTable SecretQuestion1 = new DataTable();
                        DataTable SecretQuestion2 = new DataTable();
                        //Retrive teh secret questions and display in dropdown.
                        res = objEProCommon.GetEproSecQtns(Session["TrialName"].ToString(), ref errorMsg, out SecretQuestion1, out SecretQuestion2);
                        for (int i = 0; i < SecretQuestion1.Rows.Count; i++)
                        {
                            drpdnlSecretQuestion1.Items.Add(new ListItem(SecretQuestion1.Rows[i][1].ToString(), SecretQuestion1.Rows[i][0].ToString()));
                        }
                        for (int i = 0; i < SecretQuestion2.Rows.Count; i++)
                        {
                            drpdnlSecretQuestion2.Items.Add(new ListItem(SecretQuestion2.Rows[i][1].ToString(), SecretQuestion2.Rows[i][0].ToString()));
                        }
                        drpdnlSecretQuestion1.DataBind();
                        drpdnlSecretQuestion2.DataBind();


                        if (!Convert.ToBoolean(Session["FirstTimeLogin"]) && !Convert.ToBoolean(Session["PwdExp"]) && !Convert.ToBoolean(Session["PwdExpWarning"]))
                        {
                            if (Request.QueryString["ChangeSecQuestion"] == "Yes")
                            {
                                spnChangePassword.Text = resources["RES_LBL_CNHGSECRQUESTION"];
                                hdnMenu.Value = "ChangeSecQuestion";
                                tblChngPwd.Visible = false;
                                tblSecQuestions.Visible = true;
                            }
                            else
                            {
                                hdnMenu.Value = "ChangePwd";
                                tblChngPwd.Visible = true;
                                tblSecQuestions.Visible = false;
                            }
                        }
                        else
                        {
                            tblChngPwd.Visible = true;
                            if (!Convert.ToBoolean(Session["PwdExp"]) && !Convert.ToBoolean(Session["PwdExpWarning"]))
                            {
                                tblSecQuestions.Visible = true;
                            }
                            else
                            {
                                tblSecQuestions.Visible = false;
                            }
                            if (!Convert.ToBoolean(Session["PwdExpWarning"]))
                            {
                                Page.RegisterStartupScript("OnPageLoad", "<script language=JavaScript> alert('" + resources["RES_MSG_PWDEXPIRED"] + "'); </script>");
                            }
                        }
                    }
                }
                else
                {

                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExPageLoad);
            }

        }

        #region Properties
        public string PWDEXPIRYWARNMSG
        {
            get;
            set;
        }
        public string OLDPWDREQUIRED
        {
            get;
            set;
        }
        public string PWDSHLDHAVNUMBER
        {
            get;
            set;
        }
        public string OLDANDNEWPWDSHLDNTSAME
        {
            get;
            set;
        }
        public string PWDWITHNUMBERS
        {
            get;
            set;
        }
        public string NEWPWDREQUIRED
        {
            get;
            set;
        }
        public string CONFIRMPWDSHLDMATCHWITHNEWPWD
        {
            get;
            set;
        }
        public string CONFIRMPWDREQUIRED
        {
            get;
            set;
        }
        public string SECANSWERSREQUIRED
        {
            get;
            set;
        }

        #endregion
        /// <summary>
        /// This method is used to change the user password.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void ChangePasswordPushButton_Click(object sender, EventArgs e)
        {
            bool lblnRedirect = false;
            try
            {
                EProCommon objEProCommon = new EProCommon();
                string changePwdMsg = string.Empty;
                lblMessage.Visible = false;

                if (msgHdn.Value == "")
                {

                    if (Convert.ToBoolean(Session["FirstTimeLogin"]))
                    {
                        string secQue1 = drpdnlSecretQuestion1.SelectedValue;
                        string secQue2 = drpdnlSecretQuestion2.SelectedValue;
                        string secAns1 = txtSecretAns1.Text;
                        string secAns2 = txtSecretAns2.Text;

                        // Call the change password method by providing Trial Name, User Name, Current password , New Password, 2 Secret questions and answers for the same.
                        res = objEProCommon.ChangeEproPassword(Session["TrialName"].ToString(), Session["UserName"].ToString(), "", CurrentPassword.Text, txtNewPassword.Text, secQue1, secQue2, secAns1, secAns2, ref errorMsg, out changePwdMsg);
                        if (res)
                        {
                            Session["FirstTimeLogin"] = false;
                            //Response.Redirect("../PatientHome.aspx");
                            lblnRedirect = true;

                        }
                    }
                    else if (hdnMenu.Value == "ChangeSecQuestion")
                    {
                        string secQue1 = drpdnlSecretQuestion1.SelectedValue;
                        string secQue2 = drpdnlSecretQuestion2.SelectedValue;
                        string secAns1 = txtSecretAns1.Text;
                        string secAns2 = txtSecretAns2.Text;
                        // Call the change password method by providing Trial Name, User Name, Current password , New Password, 2 Secret questions and answers for the same.
                        res = objEProCommon.UpdateSecretQtns(Session["TrialName"].ToString(), Session["UserName"].ToString(), secQue1, secQue2, secAns1, secAns2, ref errorMsg);
                        if (res)
                        {
                            string errMsg = string.Empty;
                            EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                            Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                            changePwdMsg = resources["RES_MSG_SECQUSTIONUPDATED"];
                        }
                    }
                    else
                    {
                        // Call the change password method by providing Trial Name, User Name, Current password , New Password, 2 Secret questions and answers for the same.
                        res = objEProCommon.ChangeEproPassword(Session["TrialName"].ToString(), Session["UserName"].ToString(), "C", CurrentPassword.Text, txtNewPassword.Text, "", "", "", "", ref errorMsg, out changePwdMsg);
                    }

                    if (res)
                    {
                        if (Convert.ToBoolean(Session["PwdExp"]))
                        {
                            Session["PwdExp"] = false;
                            //Response.Redirect("../PatientHome.aspx");
                            lblnRedirect = true;
                        }
                        else if (Convert.ToBoolean(Session["PwdExpWarning"]))
                        {
                            Session["PwdExpWarning"] = false;
                            Session["PwdExpWarningDays"] = "";
                            //Response.Redirect("../PatientHome.aspx");
                            lblnRedirect = true;
                        }
                        else
                        {
                            lblMessage.Visible = true;
                            lblMessage.ForeColor = System.Drawing.Color.Green;
                            lblMessage.Text = changePwdMsg;
                        }
                    }
                    else
                    {
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        if (errorMsg != "")
                        {
                            lblMessage.Text = errorMsg;
                        }
                        else
                        {
                            lblMessage.Text = changePwdMsg;
                        }
                    }
                }
                msgHdn.Value = "";
            }
            catch (Exception ExChangePasswordPushButton)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExChangePasswordPushButton.Message);
                lblMessage.Visible = true;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = ExChangePasswordPushButton.Message;
                lblnRedirect = false;
            }

            if (lblnRedirect)
            {
                if (Session["UserType"].ToString() == "ADMIN")
                {
                    Response.Redirect("../Home.aspx");
                }
                else
                {
                    Response.Redirect("../PatientHome.aspx");
                }
            }
        }

        /// <summary>
        /// Cancels the change password action
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void CancelPushButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToBoolean(Session["FirstTimeLogin"]) || Convert.ToBoolean(Session["PwdExp"]))
                {
                    string trialName = string.Empty;
                    string loginName = string.Empty;
                    if (Session["TrialName"] != null)
                    {
                        trialName = Session["TrialName"].ToString();
                    }
                    if (Session["UserName"] != null)
                    {
                        loginName = Session["UserName"].ToString();
                    }
                    Session.RemoveAll();
                    Session.Abandon();
                    FormsAuthentication.SignOut();
                    Response.Redirect("Login.aspx?TrialName=" + trialName + "&LA=Y");

                }
                else
                {
                    if (Session["UserType"] != null)
                    {
                        if (Session["UserType"].ToString() != "ADMIN")
                        {
                            Session["PwdExpWarning"] = false;
                            Session["PwdExpWarningDays"] = "";
                            Response.Redirect("../PatientHome.aspx");
                        }
                        else
                        {
                            Response.Redirect("../Home.aspx");
                        }
                    }
                }
            }
            catch (Exception ExCancelPushButton)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExCancelPushButton.Message);
                lblMessage.Visible = true;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = ExCancelPushButton.Message;
            }

        }
    }
}
