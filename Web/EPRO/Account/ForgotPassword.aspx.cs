//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : ForgotPassword.aspx.cs
//   CLASS NAME(S)	    : ForgotPassword
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 25-Sep-2010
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
using System.Globalization;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Data;
using System.Collections.Generic;
using Acceliant.LogHandler;
namespace Acceliant.EPRO.Account
{
    public partial class ForgotPassword : EPROBasePage
    {
        #region Varible declaration
        string errorMsg = string.Empty;
        bool res = false;
        //ResourceManager resourceManager;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {

            string languageCode = CultureInfo.CurrentUICulture.Name;
            string errorMsg = string.Empty;
            EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
            Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errorMsg);
            //resourceManager = new ResourceManager(Session["TrialName"].ToString());

            // Retrive the label names based on the user selected Language/Culture.
            UserNameLabel.Text = resources["RES_LBL_USERNAME"];
            ResetButton.Text = resources["RES_BTN_RESET"];

            lblSecretQuestion1.Text = resources["RES_LBL_SECRQUESTION1"];
            lblSecretAns1.Text = resources["RES_LBL_SECRANS1"];
            lblSecretQuestion2.Text = resources["RES_LBL_SECRQUESTION2"];
            lblSecretAns2.Text = resources["RES_LBL_SECRANS2"];

            lblResetInfo.Text = resources["RES_LBL_RESETINFO"];
            lblHeaderForgotPwd.Text = resources["RES_LNK_FORGOTPWD"];
            usernamereq = resources["RES_VALMSG_USERNAME_REQ"];
        }

        public string usernamereq
        {
            get;
            set;
        }
        /// <summary>
        /// This method is used to reset the use password.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void ResetButton_Click(object sender, EventArgs e)
        {
            try
            {
                EProCommon objEProCommon = new EProCommon();
                FailureText.Text = "";
                //If user enters the user name, display the secret questions for that user.
                if (!trSecQuestion.Visible)
                {
                    DataTable SecretQuestions = new DataTable();
                    res = objEProCommon.GetEproSecQtnsForUser(Session["TrialName"].ToString(), txtUserName.Text, "", ref errorMsg, out SecretQuestions);
                    if (res)
                    {
                        trSecQuestion.Visible = true;
                        drpdnlSecretQuestion1.Items.Add(new ListItem(SecretQuestions.Rows[0][1].ToString(), SecretQuestions.Rows[0][0].ToString()));
                        drpdnlSecretQuestion1.Enabled = false;

                        drpdnlSecretQuestion2.Items.Add(new ListItem(SecretQuestions.Rows[1][1].ToString(), SecretQuestions.Rows[1][0].ToString()));
                        drpdnlSecretQuestion2.Enabled = false;
                    }
                    else
                    {
                        trSecQuestion.Visible = false;
                        FailureText.Text = errorMsg;
                    }

                }
                else //If user enters the user name and answers for secret questions, call the reset password method which will send password to patient mail ID.
                {
                    string msg = string.Empty;
                    res = objEProCommon.ResetEproPassword( Session["TrialName"].ToString(), txtUserName.Text, drpdnlSecretQuestion1.SelectedValue, drpdnlSecretQuestion2.SelectedValue, txtSecretAns1.Text, txtSecretAns2.Text, ref errorMsg, out msg);
                    if (res)
                    {
                        tblResetPassword.Visible = false;
                        FailureText.Text = msg;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(msg))
                        {
                            FailureText.Text = errorMsg;
                        }
                        else
                        {
                            FailureText.Text = msg;
                        }

                    }
                }
            }
            catch (Exception ExResetButton)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExResetButton.Message);
                FailureText.Text = ExResetButton.Message;
            }
        }
    }
}