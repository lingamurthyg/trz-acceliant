using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using Acceliant.LogHandler;

namespace Acceliant.EPRO
{
    public partial class ProviderFAQ : EPROBasePage
    {
        public string strProviderFAQ = string.Empty;
        public string strPatientFAQ = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(Session["TrialName"].ToString());
                StreamReader fp;

                if (File.Exists(eproConfigItems.DataFilePath + "\\EPRO\\FAQ\\Provider\\ProviderFAQ_" + CultureInfo.CurrentCulture.Name + ".txt"))
                {
                    fp = File.OpenText(eproConfigItems.DataFilePath + "\\EPRO\\FAQ\\Provider\\ProviderFAQ_" + CultureInfo.CurrentCulture.Name + ".txt");
                    lblFaq.Text = fp.ReadToEnd();
                    fp.Close();
                }
                else
                {
                    lblFaq.Text = "There is no FAQ's available in " + CultureInfo.CurrentCulture.EnglishName + " language";
                }
                string errMsg = string.Empty;
                //EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                //Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                //strPatientFAQ = resources["RES_PROVIDER_FAQ"];
                //strProviderFAQ = resources["RES_PROVIDER_FAQ"];
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExPageLoad);
            }
        }
    }
}