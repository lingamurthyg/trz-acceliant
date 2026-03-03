using System;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Globalization;
using System.Collections.Generic;
using System.Web;
using System.Xml;
using Acceliant.LogHandler;

/// <summary>
/// This class is used to dipslay the Epro home page content for mobile
/// </summary>
namespace Acceliant.EPRO.Mobile
{
    public partial class Home : EPROBasePage
    {
        
        //ResourceManager resourceManager;
        /// <summary>
        ///  This method is used to display the error message if user not provide the trial name 
        ///  else it dispalys the home page content
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["mobilePage"] = "pnlPatientHome";
            if (Request.QueryString["TrialName"] != null || Session["TrialName"] != null)
            {
                if (Request.QueryString["TrialName"] != null)
                {
                    Session["TrialName"] = Request.QueryString["TrialName"].ToString();
                }
                string errorMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                if (Session["Language"] != null)
                {
                    if (Session["Language"].ToString() == "")
                    {
                        string sysIP = string.Empty;
                        HttpContext context = HttpContext.Current;
                        sysIP = string.Format("{0}://{1}", context.Request.Url.Scheme, context.Request.Url.Host);
                        XmlDocument xmlConfigFile = new XmlDocument();
                        string defaultConfigFile = @"" + sysIP + "/Acceliant/Default_Config.xml";
                        System.Net.WebClient myWebClient = new System.Net.WebClient();
                        System.IO.Stream myStream;
                        if (exists(defaultConfigFile))
                        {
                            myStream = myWebClient.OpenRead(defaultConfigFile);
                            xmlConfigFile.Load(myStream);
                            if (xmlConfigFile.SelectSingleNode("TrialLoginUISettings").SelectSingleNode("Language") != null)
                            {
                                Session["Language"] = xmlConfigFile.SelectSingleNode("TrialLoginUISettings").SelectSingleNode("Language").InnerText;
                            }
                        }
                    }
                }
                else
                {
                    Session["Language"] = "";
                }
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errorMsg);

                if (Request.QueryString["TrialName"] == null && Session["TrialName"] == null)
                {
                    lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                    lblErrorMsg.Text = resources["RES_VALMSG_TRIALINQUERYSTRING"];
                }
            }
            else
            {
                lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                lblErrorMsg.Text = "Please provide the TrialName in the query string";
            }

        }

        private bool exists(string sPath)
        {
            System.Net.WebRequest oRequest;
            oRequest = System.Net.WebRequest.Create(sPath);

            try
            {
                System.Net.HttpWebResponse myResponse = (System.Net.HttpWebResponse)oRequest.GetResponse();
                myResponse.Close();
                return true;
            }
            catch (System.Exception Exexists)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), Exexists.Message);
                return false;
            }

        }

    }
}