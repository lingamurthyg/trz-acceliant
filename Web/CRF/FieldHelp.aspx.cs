using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.IO;
using System.Data;

namespace Acceliant.CRF
{
    public partial class FieldHelp : System.Web.UI.Page
    {
        GlobalizationManager objGlobal = new GlobalizationManager();
        string strResourceDesc = string.Empty;
        string strResourceValue = string.Empty;

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Session["Theme"] == null)
                Session["Theme"] = "Blue";
            Page.Theme = Session["Theme"].ToString();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    ViewState["LOGINID"] = Session["LoginID"];
                    ViewState["TRIALNAME"] = Session["TrialName"];
                    ViewState["LANGUAGE"] = Session["Language"];
                    ViewState["ROLEID"] = Session["RoleID"];

                    ShowHelp(Request.QueryString["HELPFILENAME"]);
                }
            }
            catch(Exception exPageLoad)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(),exPageLoad);
            }
        }

        private void ShowHelp(string pstrHelpFileName)
        {
            try
            {

            }
            catch(Exception exShowHelp)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(),exShowHelp);
            }
        }
      
    }
}