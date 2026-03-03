using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace Acceliant.EPRO.Help
{
    public partial class HelpEnglish : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            String str2 = String.Empty;
            String Str = Convert.ToString(Session["pageInfo"]);

            if (Str != str2)
            {

                ContentPlaceHolder cphBody = (ContentPlaceHolder)this.Master.FindControl("MainContent");

                Panel pnlId = (Panel)cphBody.FindControl(Str);

                pnlId.Visible = true;

                pnlRight.Controls.Add(pnlId);

                Session.Remove("pageInfo");
            }

        }
        protected void lbnHome_Click(object sender, EventArgs e)
        {

            pnlHome.Visible = true;
            pnlRight.Controls.Add(pnlHome);

        }
        protected void lbnPatientHome_Click(object sender, EventArgs e)
        {
            pnlPatientHome.Visible = true;
            pnlRight.Controls.Add(pnlPatientHome);

        }
        protected void lbnReports_Click(object sender, EventArgs e)
        {
            pnlReports.Visible = true;
            pnlRight.Controls.Add(pnlReports);
        }
        protected void lbnPatientRegView_Click(object sender, EventArgs e)
        {
            pnlPatientRegView.Visible = true;
            pnlRight.Controls.Add(pnlPatientRegView);
        }
        protected void lbnVisits_Click(object sender, EventArgs e)
        {
            pnlVisits.Visible = true;
            pnlRight.Controls.Add(pnlVisits);
        }
        protected void lbnMessages_Click(object sender, EventArgs e)
        {
            pnlMessages.Visible = true;
            pnlRight.Controls.Add(pnlMessages);
        }
        protected void lbnPatientReg_Click(object sender, EventArgs e)
        {
            pnlPatientReg.Visible = true;
            pnlRight.Controls.Add(pnlPatientReg);
        }
        protected void lbnContactUs_Click(object sender, EventArgs e)
        {
            pnlContactUs.Visible = true;
            pnlRight.Controls.Add(pnlContactUs);
        }
        protected void lbnDataForm_Click(object sender, EventArgs e)
        {
            pnlDataForm.Visible = true;
            pnlRight.Controls.Add(pnlDataForm);
        }
    }
}