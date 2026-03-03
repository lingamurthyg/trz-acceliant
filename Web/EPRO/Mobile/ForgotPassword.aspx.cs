using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EProCommonLib;
using System.Globalization;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Data;
using Acceliant.LogHandler;

namespace Acceliant.EPRO.Mobile
{
    public partial class ForgotPassword : EPROBasePage
    {
        string errorMsg = string.Empty;
        bool res = false;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Session["mobilePage"] = "pnlForgotPwd";
                string errorMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errorMsg);
                string languageCode = CultureInfo.CurrentUICulture.Name;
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
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogEproMobileException(Convert.ToString(Session["TrialName"]), ExPageLoad);                
            }
        }

        public string usernamereq
        {
            get;
            set;
        }

        protected void ResetButton_Click(object sender, EventArgs e)
        {
            try
            {
                EProCommon objEProCommon = new EProCommon();
                if (txtUserName.Text == "")
                {
                    string errorMsg = string.Empty;
                    EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                    Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errorMsg);
                    FailureText.Text = resources["RES_VALMSG_FAILUREMSG"];
                    return;
                }
                else if (!trSecQuestion.Visible)
                {

                    FailureText.Text = "";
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
                else
                {
                    string msg = string.Empty;
                    res = objEProCommon.ResetEproPassword(Session["TrialName"].ToString(), txtUserName.Text, drpdnlSecretQuestion1.SelectedValue, drpdnlSecretQuestion2.SelectedValue, txtSecretAns1.Text, txtSecretAns2.Text, ref errorMsg, out msg);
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