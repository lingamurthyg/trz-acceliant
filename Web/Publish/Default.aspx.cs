using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Acceliant.Publish
{
    public partial class Default : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {               
                Response.Redirect("portal/Login.aspx");
            }
            catch (Exception ExPageLoad)
            {
                Response.Write(ExPageLoad.Message);
            }
        }
    }
}