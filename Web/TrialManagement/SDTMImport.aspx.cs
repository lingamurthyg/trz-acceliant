using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using Acceliant.DataHandler;
using System.Data;
using System.Text;
using System.Web.UI.WebControls;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;

namespace TrialManagement
{
    public partial class SDTMImport : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        public string strAccDataPath = System.Configuration.ConfigurationManager.AppSettings["DataFolderPath"].Trim();

        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            Localization();

        }

        private void Initialize()
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
            } 
        }

        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            Common objCommon = null;
            try
            {
                objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[8];
                strarrResourceId[0] = "RES_BTN_IMPORT";
                strarrResourceId[1] = "RES_LBL_CANCEL";
                strarrResourceId[2] = "RES_LBL_SDTMIIMPHEADING";
                strarrResourceId[3] = "RES_LBL_SDTMIMPDASHBOARD";
                strarrResourceId[4] = "RES_LBL_FILELOCATION";
                strarrResourceId[5] = "RES_MSG_ONLYXLSALLOWED";
                strarrResourceId[6] = "RES_MSG_FILESIMPSUCESS";
                strarrResourceId[7] = "RES_MSG_FILEERROR";
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId))
                {
                    cmdCreate.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblTitle.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lblSDTMImport.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblFileLocation.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    hinFileErrMsg.Value = dtblResources.Rows[5]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    ViewState["ImpSucess"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName, exLocalization);
            } 
        }

        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            lblStatusMsg.Text = "";
            cmdCreate.Enabled = false;
            UploadFileToDisk();
            SdtmImportData o1 = new SdtmImportData();
            o1.ImportData(strAccDataPath + "\\datafiles\\" + fuReportFile.FileName);
            lblStatusMsg.Text = ViewState["ImpSucess"].ToString();
            cmdCreate.Enabled = true;

        }

        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : UploadFileToDisk
         Description : This Method is used to upload image file to 
         Author : Venkatesan k
         Arguments : N/A
         Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
       */
        private bool UploadFileToDisk()
        {
            string strImage = string.Empty;
            string strUploadPath = string.Empty;
            try
            {
                if (fuReportFile.PostedFile.ContentLength > 0)
                {
                    strUploadPath = strAccDataPath + "\\datafiles\\" + fuReportFile.FileName;
                    fuReportFile.SaveAs(strUploadPath);
                    return true;
                }
                return true;
            }
            catch (Exception exUploadFileToDisk)
            {
                AccLogHandler.LogException("CTADMIN", exUploadFileToDisk);
                return false;
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("ClientList.aspx?PageSelected=TrialList&Module=ClientList");
        }

       
    }
}