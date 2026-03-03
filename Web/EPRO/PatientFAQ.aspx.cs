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
    public partial class PatientFAQ : EPROBasePage
    {
        public string strPatientFAQ = string.Empty;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                StreamReader fp;
                EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(Session["TrialName"].ToString());
                if (File.Exists(eproConfigItems.DataFilePath + "\\EPRO\\FAQ\\Patient\\PatientFAQ_" + CultureInfo.CurrentCulture.Name + ".txt"))
                {
                    fp = File.OpenText(eproConfigItems.DataFilePath + "\\EPRO\\FAQ\\Patient\\PatientFAQ_" + CultureInfo.CurrentCulture.Name + ".txt");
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
                //strPatientFAQ = resources["RES_PATIENT_FAQ"];
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExPageLoad);
            }
        }
    }
}