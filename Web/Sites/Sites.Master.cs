using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Sites
{
    public partial class SitesMaster : System.Web.UI.MasterPage
    {
      
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strClientID = string.Empty;
        int intRecPerPage = 0;
        string strLanguage = string.Empty; 
        string strSelectedItems = string.Empty;
        public string strCreateSitePermission = string.Empty;
        public string strViewSitePermission = string.Empty;
        public string strCreateGroupPermission = string.Empty;
        public string strViewGroupPermission = string.Empty;
        public string strImportExportPermission = string.Empty;
        public string strBackFillSiteList = string.Empty;
        public string strBackFillCreateSite = string.Empty;
        public string strBackFillCRFConfigure = string.Empty;
        public string strBackFillSiteGroup = string.Empty;
        public string strBackFillCreateGroup = string.Empty;
        public string strBackFillExportImport = string.Empty;     
        public string strCreateList = string.Empty;
        public string strSiteConfigPermission = string.Empty;
        public string strViewSiteAdminPermission = string.Empty;               
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {              
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                if (Request["FromPage"] != null)
                    ViewState["FromPage"] = Convert.ToString(Request["FromPage"]);
                if (Request["PageSelected"] != null)
                    hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                hinhCurrMenu.Value = hinhDisplayFlag.Value;
                #region "Code to Select Checkbox"
                Localization();
                GetPermissions();    
                if (!IsPostBack)
                {                                        
                    strSelectedItems = Convert.ToString(Session["Selected"]);                   
                }
                #endregion "Code to Select Checkbox"              
            }
            catch (Exception ExSiteMasterPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExSiteMasterPageLoad);
            }
        }
        /*
    --------------------------------------------------------------------------------------------------------------------------------
    Function Name : GetPermissions
    Description : This Method is used to get permission for the users
    Author : Prakash Natarajan
    Arguments : N/A
    Returns : N/A
    --------------------------------------------------------------------------------------------------------------------------------
    */
        private void GetPermissions()
        {                
            try
            {
                int lintRoleId = 0;   
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    lintRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, strClientID, "3000,3001,3003,3009"))
                {
                    if (ldtblRole.Rows.Count > 0)
                    {
                        strViewSitePermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        strViewSiteAdminPermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        strCreateSitePermission = ldtblRole.Rows[1]["PERMISSION"].ToString();
                        strImportExportPermission = ldtblRole.Rows[2]["PERMISSION"].ToString();                      
                        strSiteConfigPermission = ldtblRole.Rows[3]["PERMISSION"].ToString();
                    }
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
           
        }
        private void Localization()
        {            
            string lstrPageSelected = string.Empty;        
            try
            {
                string[] lstrarrResourceId = new string[17];
                lstrarrResourceId[0] = "RES_LBL_SITES";
                lstrarrResourceId[1] = "RES_LBL_SITELIST";
                lstrarrResourceId[2] = "RES_LBL_CREATESITE";
                lstrarrResourceId[3] = "RES_LBL_SITEGROUPS";
                lstrarrResourceId[4] = "RES_LBL_EXPORTIMPORTSITES";
                lstrarrResourceId[5] = "RES_LBL_STATUS";
                lstrarrResourceId[6] = "RES_LBL_ALL";
                lstrarrResourceId[7] = "RES_LBL_ACTIVE";
                lstrarrResourceId[8] = "RES_LBL_OPEN";
                lstrarrResourceId[9] = "RES_LBL_ENROLLMENTCLOSED";
                lstrarrResourceId[10] = "RES_LBL_SITECLOSED";
                lstrarrResourceId[11] = "RES_LBL_SITELIST";
                lstrarrResourceId[12] = "RES_LBL_CREATESITE";
                lstrarrResourceId[13] = "RES_LBL_SITEGROUPLIST";
                lstrarrResourceId[14] = "RES_LBL_EXPORTIMPORTSITES";
                lstrarrResourceId[15] = "RES_LBL_CREATENEWGROUP";
                lstrarrResourceId[16] = "RES_LBL_SITECRFCONFIGURATION";
                GlobalizationManager objGlobalization = new GlobalizationManager();
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        lnkSiteList.Text = ldtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                        lnkSiteListMaster.Text = ldtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                        lnkSiteGroupList.Text = ldtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                        lnkExportImport.Text = ldtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                        lnkCreateGroup.Text = ldtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                        lnkSiteConfigure.Text = ldtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                    }
                }

                if (hinhDisplayFlag.Value.Trim() == "")                
                    hinhDisplayFlag.Value = "SiteList";               
                switch (hinhDisplayFlag.Value.Trim())
                {
                    case "SiteList": 
                        lstrPageSelected = "SiteList";
                        strBackFillSiteList = "selectedlist-bg";
                        break;
                    case "SiteListMaster":
                        lstrPageSelected = "SiteListMaster";
                        strBackFillSiteList = "selectedlist-bg";
                        break;
                    case "CreateSite":
                        lstrPageSelected = "CreateSite";
                        strBackFillCreateSite = "selectedlist-bg";
                        break;
                    case "SiteConfigure":
                        lstrPageSelected = "SiteConfigure";
                        strBackFillCRFConfigure = "selectedlist-bg";
                        break;
                    case "SiteGroup":
                        lstrPageSelected = "SiteGroupList";
                        strBackFillSiteGroup = "selectedlist-bg";
                        break;
                    case "CreateSiteGroup":
                        lstrPageSelected = "CreateSiteGroup";
                        strBackFillCreateGroup = "selectedlist-bg";
                        break;
                    case "ExportImport":
                        lstrPageSelected = "ExportImport";
                        strBackFillExportImport = "selectedlist-bg";
                        break;
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }           
        } 
    }
}
