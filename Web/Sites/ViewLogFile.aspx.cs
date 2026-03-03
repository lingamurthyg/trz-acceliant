using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.DataHandler;
using System.Data;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;

namespace Sites
{
    public partial class ViewLogFile : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strLanguage = string.Empty;

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Blue";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                if (!IsPostBack)
                {
                    Localization();
                    GetFile();
                }
            }           
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            string[] strarrResourceID = { "RES_LBL_IMPORTLOG" };
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                lblTitle.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();              
            }
        }
        protected void GetFile()
        {
            string strDirBasePath = string.Empty;            
            try
            {
                CTAdmin objAdmin = new CTAdmin();
                strDirBasePath = objAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strDirBasePath = strDirBasePath + strTrialName + "\\AdminImport\\ImportLog.txt";
                StreamReader myFile = new StreamReader(strDirBasePath);
                string myString = myFile.ReadToEnd();
                lblMsg.Text = myString;
            }
            catch (Exception ExGetFile)
            {
                AccLogHandler.LogException(strTrialName, ExGetFile);
            }
            finally
            {                
            }
        }
    }
}