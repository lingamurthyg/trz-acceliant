using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.GlobalizationHandler;
using System.Data;
using System.Xml;
using System.IO;
using Acceliant.LogHandler;


namespace Acceliant.Portal
{
    public partial class LoginTopMenu : System.Web.UI.UserControl
    {
        string strLanguage = string.Empty;
        string strTrialName = string.Empty;

        protected void Page_PreInit(object sender, EventArgs e)
        {
            Page.Theme = "Default";
        }
     
        protected void Page_Load(object sender, EventArgs e)
        {
            string strResourceLabel = string.Empty;
            DataTable dtblResources = null;
            GlobalizationManager objGlobalization = null;
            try
            {
                dtblResources = new DataTable();
                objGlobalization = new GlobalizationManager();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                string[] strarrResourceId = { "RES_LBL_CLINICALTRIALSOLUTIONPAGETITLE", "RES_LBL_TRIAL"};
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                if (dtblResources.Rows.Count > 0)
                {
                    lblAcceliantClinicalTrial.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    //lblTrial.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                }
               // lblTrialName.Text = strTrialName;
            }
            catch (Exception exTopMenu)
            {
                AccLogHandler.LogException(strTrialName, exTopMenu);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
            }
        }
    }
}