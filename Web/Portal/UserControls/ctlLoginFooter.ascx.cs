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

namespace Acceliant.Portal
{
    public partial class LoginFooter : System.Web.UI.UserControl
    {
        string strLanguage = string.Empty;
        string strTrialName = string.Empty;

        protected void Page_PreInit(object sender, EventArgs e)
        {
          Page.Theme = "Default";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            
            strLanguage = Session["Language"].ToString();
            strTrialName = Session["TrialName"].ToString();
            GetResourceIDS();
        }

        public void GetResourceIDS()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblReourceList = null;
            try
            {
               
                string[] arrstrResourceLabel = new string[4];
                arrstrResourceLabel[0] = "RES_LBL_TERMSCONDITIONS";
                arrstrResourceLabel[1] = "RES_LBL_ALLRIGHTSRESERVED";
                arrstrResourceLabel[2] = "RES_LBL_PRIVACYSECURITYSTATEMENT";
                arrstrResourceLabel[3] = "RES_LBL_BESTVIEWEDRESOLUTION";
                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);
                if (dtblReourceList.Rows.Count > 0)
                {
                    lblTermsConditions.Text = dtblReourceList.Rows[0][1].ToString();
                    lblAllRightsReserved.Text = dtblReourceList.Rows[1][1].ToString() + " | ";
                    lblPrivicySecurityStatement.Text = dtblReourceList.Rows[2][1].ToString() + " | ";
                    lblBestViewedResolution.Text = dtblReourceList.Rows[3][1].ToString();
                }
            }
            catch (Exception exResource)
            {
                AccLogHandler.LogPageException(strTrialName, exResource);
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
    }
}