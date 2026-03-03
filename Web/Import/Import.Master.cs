using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Import
{
    public partial class ImportMaster : System.Web.UI.MasterPage
    {
        //  private string mstrLoginID = string.Empty;
        private string mstrTrialName = string.Empty;
        private string mstrLanguage = string.Empty;
        public string strBackFillMaplist = string.Empty;
        public string strBackFillcreatemap = string.Empty;
        public string strBackFillimportdata = string.Empty;
        public string strBackFillschedule = string.Empty;
        public string strBackFillImportLog = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                //   mstrLoginID = Convert.ToString(Session["LoginID"]);
                mstrTrialName = Convert.ToString(Session["TrialName"]);
                mstrLanguage = Convert.ToString(Session["Language"]);
                if (Request["PageSelected"] != null)
                    hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                hinhCurrMenu.Value = hinhDisplayFlag.Value;
                Localization();
            }
            catch (Exception EX)
            {
                AccLogHandler.LogException(mstrTrialName, EX);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : Raguvaran
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            // string lstrBackFill = "selectedlist-bg";
            string lstrPageSelected = string.Empty;
            GlobalizationManager lobjGlobalization = new GlobalizationManager();
            DataTable ldtblResources = new DataTable();
            try
            {
                string[] lstrarrResourceId = new string[5];
                lstrarrResourceId[0] = "RES_LBL_IMPORTMAPLIST";
                lstrarrResourceId[1] = "RES_LBL_CREATEIMPORT";
                lstrarrResourceId[2] = "RES_LBL_IMPORTDATA";
                lstrarrResourceId[3] = "RES_LBL_IMPORTSCHEDULE";
                lstrarrResourceId[4] = "RES_LBL_IMPORTLOG";
                ldtblResources = lobjGlobalization.GetMultipleResourceLabels(mstrLanguage, lstrarrResourceId);
                lnkCreateImportMap.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lnkImportMaplist.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lnkImportData.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lnkImportSchedule.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lnkImportLogList.Text = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                strBackFillImportLog = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                if (hinhDisplayFlag.Value.Trim() == "")
                    hinhDisplayFlag.Value = "ImportMaplist";
                switch (hinhDisplayFlag.Value.Trim())
                {
                    case "ImportMaplist":
                        strBackFillMaplist = "selectedlist-bg";
                        break;
                    case "CreateImportMap":
                        strBackFillcreatemap = "selectedlist-bg";
                        break;
                    case "ImportData":
                        strBackFillimportdata = "selectedlist-bg";
                        break;
                    case "ImportSchedule":
                        strBackFillschedule = "selectedlist-bg";
                        break;
                    case "ImportLog":
                        strBackFillImportLog = "selectedlist-bg";
                        break;
                }
               
            }
            catch (Exception EX)
            {
                AccLogHandler.LogException(mstrTrialName, EX);
            }
        }
    }
}