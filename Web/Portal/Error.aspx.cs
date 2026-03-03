/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Portal
File Name : Error.aspx.cs
Type : User Interface
Description : Page is used to display the error captured
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 1.0
Created on : 24-Oct-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         24-Oct-2012     Trianz          Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Acceliant.GlobalizationHandler;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using System.IO;

namespace Acceliant.Portal
{
    public partial class Error : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strLanguage = string.Empty;

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
            {
                Session["Theme"] = "Default";
            }
            Page.Theme = Convert.ToString(Session["Theme"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["LoginID"] == null && Session["TrialName"] == null)
            {
                strLanguage = "english";
                GlobalizationManager objGlobalization = null;
                string lstrResourceDesc = string.Empty;
                try
                {
                    objGlobalization = new GlobalizationManager();
                    lblErrorOcurred.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ERROROCCURRED", ref lstrResourceDesc);
                    lblMessage.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SESSIONEXPIREDLOGIN", ref lstrResourceDesc);
                    lblErrorMessage.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_ERROR_MSG", ref lstrResourceDesc);
                }
                catch
                {
                }
                GetCustomerCareInfoFromConfig();
            }
            else
            {
                Localization();
                GetCustomerCareInfoFromConfig();
            }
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
            GlobalizationManager objGlobalization = new GlobalizationManager();
            DataTable dtblReourceList = new DataTable();
            try
            {
                string[] arrstrResourceLabel = { "RES_LBL_ERROROCCURRED", "RES_LBL_MESSAGE","RES_ERROR_MSG" };
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    lblErrorOcurred.Text = dtblReourceList.Rows[0][1].ToString();
                    lblMessage.Text = Session["Exception"].ToString();//dtblReourceList.Rows[1][1].ToString();
                    lblErrorMessage.Text = dtblReourceList.Rows[2][1].ToString();
                }
            }
            catch (Exception exReource)
            {
                AccLogHandler.LogMessage(strTrialName, exReource.ToString());
            }
            finally
            {
                objGlobalization = null;
                if (dtblReourceList != null)
                    dtblReourceList.Dispose();
            }
        }
        #endregion

        #region GetCustomerCareInfoFromConfig
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetCustomerCareInfoFromConfig
        Description   : Method is used to get the Customer care info from config file
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetCustomerCareInfoFromConfig()
        {
            try
            {
                XmlDocument xmlConfigFile = new XmlDocument();
                string strGetPath = string.Empty;
                string strdefaultConfigFile = string.Empty;
                string[] strarrPath;
                strGetPath = Request.ServerVariables["PATH_INFO"];
                strarrPath = strGetPath.Split('/');
                if (Request.QueryString["TrialName"] != null)
                    strTrialName = Request.QueryString["TrialName"];
                if (Convert.ToBoolean(File.Exists(Server.MapPath("\\" + strarrPath[1].ToString()) + "\\TrialConfigFiles\\" + strTrialName + ".Config").ToString()))
                    strdefaultConfigFile = @"~\\TrialConfigFiles\\" + strTrialName + ".Config";
                else
                    strdefaultConfigFile = @"~\\TrialConfigFiles\\Default.Config";
                xmlConfigFile.Load(HttpContext.Current.Server.MapPath(strdefaultConfigFile));
                lblCustomerCareInfo.Text = xmlConfigFile.SelectSingleNode("configuration/customercaresettings/customercareinfo").InnerText;
            }
            catch (Exception exError)
            {
                AccLogHandler.LogMessage(strTrialName, exError.ToString());
            }
        }
        #endregion
    }
}