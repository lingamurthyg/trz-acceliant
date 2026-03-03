/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Portal
File Name : LogoutSession.aspx.cs
Type : Middle Interface
Description : This class is used as a middle interface to redirect to Appropriate Page
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 1.0
Created on : 03-Oct-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         03-Oct-2012     Trianz          Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;
using System.Text;


namespace Acceliant.Portal
{
    public partial class Temp : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToString(Session["LoginID"]) == string.Empty && Convert.ToString(Session["TrialName"]) == string.Empty)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), Guid.NewGuid().ToString(), "window.parent.location.href='../Portal/SessionExpiry.aspx';", true);
                    return;
                }              
                if (Convert.ToString(Session["Flag"]) == "1" || Convert.ToString(Session["Flag"]) == "9")
                {
                    LogoutSession();
                    Server.Transfer("Login.aspx");
                  //  ClientScript.RegisterStartupScript(typeof(Page), "LogoutSession.aspx", "<script type='text/JavaScript'>window.close();</script>");
                   // Server.Transfer("../TrialManagement/TrialList.aspx");
                }
                else
                {
                    strTrialName = Session["TrialName"].ToString();
                    Session["TranId"] = "CTP003";
                    Session["Module"] = "";
                    string jScript = "<script>window.close();</script>";
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "keyClientBlock", jScript);
                    Server.Transfer("Login.aspx");
                }
            }
            catch
            {
            }
        }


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
            CoreLibrary.Login objCommonLogin = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            try
            {
                objCommonLogin = new CoreLibrary.Login();
                objCommonLogin.DeleteSession(Session["LoginID"].ToString(), Session["SESSIONID"].ToString(), Convert.ToString(Session["ClientID"]));            
            }
            catch (Exception exLogout)
            {
                AccLogHandler.LogPageException(strTrialName, exLogout);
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
    }
}