/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Trial Creation
File Name : Login.aspx.cs
Type :  
Description : This page is used to login to create the trial
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 14-Jun-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using System.IO;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.DataHandler;
using System.Security.Cryptography;

namespace TrialCreation
{
    public partial class Login : System.Web.UI.Page
    {
        string strLanguage = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Blue";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            strLanguage = System.Configuration.ConfigurationManager.AppSettings["LANGUAGE"];
            if (!IsPostBack)
            {
                Localization();
                cmdLoginIn.Attributes.Add("onclick", "javascript:return ValidateLogin('" + ViewState["ErrorMsg"].ToString() + "')");
            }
        }
        private void Localization()
        {
            DataTable dtblResources = new DataTable();
            GlobalizationManager objGlobalization = new GlobalizationManager();
            try
            {
                string[] strarrResourceId = new string[7];
                strarrResourceId[0] = "RES_LBL_USERNAME";
                strarrResourceId[1] = "RES_LBL_PASSWORD";
                strarrResourceId[2] = "RES_LBL_TRIALCREATION";
                strarrResourceId[3] = "RES_LBL_USERNAMEEMPTY";
                strarrResourceId[4] = "RES_LBL_PWDEMPTY";
                strarrResourceId[5] = "RES_LBL_INVALID";
                strarrResourceId[6] = "RES_MSG_SUMMARYHEADING";

                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblUserName.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblPassword.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblTrialName.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["InValid"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                vsumGroups.HeaderText = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException("", ExLocalization);
            }
            finally
            {
                objGlobalization = null;
                dtblResources.Dispose();
            }
        }
        protected void cmdLoginIn_Click(object sender, EventArgs e)
        {
            bool blnLoginIn = LoginUser();
            if (blnLoginIn == true)
            {
                Server.Transfer("CreateTrial.aspx");
            }
        }
        private bool LoginUser()
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            string strConnection = string.Empty;
            string strPWD = string.Empty;
            try
            {
                strPWD = GetEncryptedPassword("", txtPassword.Text);
                strSQL = "";
                strSQL = "SELECT COUNT(*) FROM TRIALUSERS WHERE USERNAME='"+ txtLoginID.Text +"' AND PASSWORD='"+strPWD+"' AND ACCESSMODE=0";
                int intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (intCount == 0)
                {
                    lblMessage.Text = "";
                    lblMessage.Text = ViewState["InValid"].ToString();
                    txtLoginID.Text = "";
                    txtPassword.Text = "";
                    return false;
                }
                return true;
            }
            catch (Exception ExLogin)
            {
                AccLogHandler.LogMessage("", "Failed while login into Trial Creation : " + ExLogin);
                return false;
            }

        }
        public string GetEncryptedPassword(string pstrTrialName, string pstrPassword)
        {
            try
            {
                Byte[] bytOrgBytes;
                Byte[] bytEncBytes;
                MD5 md5 = new MD5CryptoServiceProvider();
                bytOrgBytes = ASCIIEncoding.Default.GetBytes(pstrPassword);
                bytEncBytes = md5.ComputeHash(bytOrgBytes);
                return BitConverter.ToString(bytEncBytes).Replace("-", "");
            }
            catch (Exception exPassword)
            {
                AccLogHandler.LogMessage("", "Failed while getting encrypted password : " + exPassword);
                return null;
            }
        }
    }
}