using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace Acceliant.Portal
{
    public class Global : System.Web.HttpApplication
    {
        string strTrialName = string.Empty;
        private static string strSession;
        protected void Application_Start(object sender, EventArgs e)
        {

        }

        protected void Session_Start(object sender, EventArgs e)
        {
            if (strSession!=null)
            {
                string strTrialName = strSession;
                strSession = null;
                Session["TranID"] = "CTP004";
                HttpContext.Current.Response.Redirect("../Portal/Login.aspx");                  
            }
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
         
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {
            strSession = Convert.ToString(Session["TrialName"]);
        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}