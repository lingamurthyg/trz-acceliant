using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.LogHandler;
namespace Acceliant.EPRO
{
    public partial class EproSiteFooter : System.Web.UI.UserControl
    {
        public string strAllRightsReserved = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            string errMsg = string.Empty;
            try
            {
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                strAllRightsReserved = resources["RES_LBL_ALLRIGHTSRESERVED"];
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExPageLoad);
            }
        }
    }
}