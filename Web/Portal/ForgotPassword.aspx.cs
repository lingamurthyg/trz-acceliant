/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Portal
File Name : ForgotPassword.aspx.cs
Type : User Interface
Description : This class is used to verfiy the username for forgot password
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 1.0
Created on : 23-Aug-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         23-Aug-2012     Trianz          Initial version     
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

namespace Acceliant.Portal
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strLanguage = string.Empty;
        string strClientID = string.Empty;
        public string strAlertUserNameEmpty = string.Empty;
        public string strAlertClientCodeEmpty = string.Empty;
        public string strSpecialCharactersNotAllowed = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
           Page.Theme = "Default"; 
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(Request.QueryString["UserName"]))
                    txtUserName.Text = Request.QueryString["UserName"].ToString();

                strLoginID = txtUserName.Text;
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                Localization();
                Page.Form.DefaultFocus = txtUserName.ClientID;
                Page.Form.DefaultButton = cmdSubmit.UniqueID;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            cmdSubmit.Attributes.Add("onclick", "javascript:return ClientValidationForgotPassword();");           
            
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
                string[] arrstrResourceLabel = {
                                                "RES_LBL_FORGOTPASSWORD",
                                                "RES_LBL_PLEASEENTERUSERNAME",
                                                "RES_LBL_PLZCHECKUSERNAMEPROVIDED",
                                                "RES_MSG_PLZENTERUSERNAME",
                                                "RES_MSG_SUMMARYHEADING",
                                                "RES_SUBMONTR_PAGE_TITLE_III",
                                                "RES_LBL_RPTCLINICALTRIAL",
                                                "RES_LBL_DOMAINUSERSNOTRESETPWD",
                                                "RES_BTN_SUBMIT",
                                                "RES_LBL_CANCEL",
                                                "RES_LBL_USERSUSPENDEDDELETEDCONTACTADMIN",
                                                "RES_LBL_PLEASEENTERCLIENTCODE",
                                                "RES_MSG_PLZENTERCLIENTCODE",
                                                "RES_MSG_ENTERVALIDCLIENTCODE",
                                                "RES_MSG_VAL_JSCRIPT_VALSPECCHAR"
                                                };

                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    lblForgotPassword.Text = dtblReourceList.Rows[0][1].ToString();
                    lblUserName.Text = dtblReourceList.Rows[1][1].ToString();
                    lblMsgMandatory.Text = dtblReourceList.Rows[2][1].ToString();
                    strAlertUserNameEmpty = dtblReourceList.Rows[3][1].ToString();
                    this.Page.Title = dtblReourceList.Rows[5][1].ToString() + " : " + dtblReourceList.Rows[6][1].ToString();
                    ViewState["DOMAINUSERMSG"] = dtblReourceList.Rows[7][1].ToString();
                    cmdSubmit.Text = dtblReourceList.Rows[8][1].ToString();
                    cmdCancel.Text = dtblReourceList.Rows[9][1].ToString();
                    ViewState["USERSUSPENDEDDELETED"] = dtblReourceList.Rows[10][1].ToString();
                    lblClientCode.Text = dtblReourceList.Rows[11][1].ToString();
                    strAlertClientCodeEmpty = dtblReourceList.Rows[12][1].ToString();
                    ViewState["RES_MSG_ENTERVALIDCLIENTCODE"] = dtblReourceList.Rows[13][1].ToString();
                    strSpecialCharactersNotAllowed = dtblReourceList.Rows[14][1].ToString();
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

        #region ValidateUserName
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : ValidateUserName
        Description   : Method is used to validate the user name
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        private bool ValidateUserName()
        {
            bool blnUserName = false;
            string strModule = string.Empty;
            string strUserType = string.Empty;
            string strUserStatus = string.Empty;
            string lstrIsFirstLogin = string.Empty;
            CoreLibrary.Login objLogin = null;
            try
            {
                objLogin = new CoreLibrary.Login();
                if (txtUserName.Text != string.Empty)
                    blnUserName = objLogin.ValidateUserName(txtUserName.Text.ToString().Trim(), strClientID, ref strModule, ref strUserType, ref strUserStatus, ref lstrIsFirstLogin);

                if (blnUserName)
                {
                    if (strUserStatus != "1")
                    {
                        lblMsgMandatory.Text = ViewState["USERSUSPENDEDDELETED"].ToString();
                        lblMsgMandatory.Visible = true;
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    if (strUserType == "Domain")
                    {
                        lblMsgMandatory.Text = ViewState["DOMAINUSERMSG"].ToString();
                        lblMsgMandatory.Visible = true;
                    }
                    else
                        lblMsgMandatory.Visible = false;

                    return false;
                }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
                return false;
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

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            bool blnStatus = false;
            string lstrClientCode = string.Empty;
            try
            {
                if (txtClientCode.Text != string.Empty)
                {
                    lstrClientCode = Common.DecodeString(txtClientCode.Text);
                    CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    strClientID = objLogin.GetClientID(lstrClientCode);
                    if (strClientID == string.Empty)
                    {                       
                        MessageBox.Show(Convert.ToString(ViewState["RES_MSG_ENTERVALIDCLIENTCODE"]));
                        return;
                    }
                    Session["ClientID"] = strClientID;
                    Session["ClientCode"] = lstrClientCode.Trim();
                }
                if (ValidateUserName())
                {                   
                    lblMsgMandatory.Visible = false;
                    blnStatus = true;
                }
                else
                {
                    lblMsgMandatory.Visible = true;
                }
            }
            catch (Exception exReource)
            {
                AccLogHandler.LogPageException(strTrialName, exReource);
            }
            finally
            {
                if (blnStatus)
                {
                    Session["LoginID"] = txtUserName.Text;
                    Server.Transfer("../Portal/SecretQuestion.aspx", false);
                }
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("../Portal/Login.aspx?TRANID=CTP002");
        }
    }
}

   
