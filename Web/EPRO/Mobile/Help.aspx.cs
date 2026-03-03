using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace Acceliant.EPRO.Mobile
{
    public partial class Mobile_Help : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                String Str = Convert.ToString(Session["mobilePage"]);
                ContentPlaceHolder cphBody = (ContentPlaceHolder)this.Master.FindControl("MainContent");
                Panel pnlId = (Panel)cphBody.FindControl(Str);
                pnlId.Visible = true;
            }
        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
            String Url = Convert.ToString(Session["URL"]);
            Response.Redirect(Url);
        }
    }
}