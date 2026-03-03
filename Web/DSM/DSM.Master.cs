/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DSM
File Name : DSM.Master.cs
Type : Trial Interface 
Description : This page is used as the master page for DSM module
Author : PY 
Copyright : Trianz
Current Version : 0.00
Created on : 17-May-2016
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              ChangeDescription

--------------------------------------------------------------------------------------------------------------------------------
*/

using Acceliant.CoreLibrary;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using System;
using System.Data;
using System.Web.UI;

namespace Acceliant.DSM
{
    public partial class DSMMaster : System.Web.UI.MasterPage
    {
        public string strViewDrugMaster = string.Empty;
        public string strViewDrugDispatch = string.Empty;
        public string strCreateDrugMaster = string.Empty;
        public string strCreateDrugDispatch = string.Empty;
        public string strViewSiteReceipt = string.Empty;
        public string strCreateSiteReceipt = string.Empty;
     

        public string strBackFillDrugMasterList = string.Empty;
        public string strBackFillDrugDispatchList = string.Empty;
        public string strBackFillDrugMasterCU = string.Empty;
        public string strBackFillDrugDispatchCU = string.Empty;
        public string strBackFillSiteReceiptList = string.Empty;
        public string strBackFillSiteReceiptCU = string.Empty;
   

        public string strModule = string.Empty;
        public string strLanguage = string.Empty;
        public string strClientID = string.Empty;
        public string strTrialName = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                GetPermissions();
                Localization();
            }
            catch (System.Threading.ThreadAbortException)
            {

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        #region Initialize
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : Initialize
       Description : This method is used to Initialize all the entry level variables and controls
       Author : PY
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Initialize()
        {
            try
            {
                if (Request["PageSelected"] != null)
                    hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                strTrialName = Session["TrialName"].ToString();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region GetPermissions
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetPermissions
       Description : This Method is used to get permission for the Sites
       Author : PY
       Arguments : N/A
       Returns : N/A
       Create Drug Master,View Drug Master ,Create Drug Dispatch,View Drug Dispatch ,Site Acknowledgement,View Site Receipt//60101,60102,60103,60104,60105,60106
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void GetPermissions()
        {
            try
            {
                int lintRoleId = 0;
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    lintRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, strClientID, "60101,60102,60103,60104,60105,60106,60107,60109,60110"))
                {
                    if (ldtblRole != null && ldtblRole.Rows.Count > 0)
                    {
                        strCreateDrugMaster = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        strViewDrugMaster = ldtblRole.Rows[1]["PERMISSION"].ToString();

                        strCreateDrugDispatch = ldtblRole.Rows[2]["PERMISSION"].ToString();
                        strViewDrugDispatch = ldtblRole.Rows[3]["PERMISSION"].ToString();

                        strCreateSiteReceipt = ldtblRole.Rows[4]["PERMISSION"].ToString();
                        strViewSiteReceipt = ldtblRole.Rows[5]["PERMISSION"].ToString();

                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Localization
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : Localization
      Description   : Method is used to get the localized string for globalization
      Author        : PY
      Arguments     : N/A
      Returns       : void
      ----------------------------------------------------------------------------------------------
      */
        private void Localization()
        {
            try
            {
                string lstrPageSelected = string.Empty;
                string[] lstrarrResourceId ={ "RES_LBL_DRUGMASTERLIST",     
                                              "RES_LBL_DRUGDISPATCHLIST",
                                              "RES_LBL_SITERECEIPT",        
                                              "RES_LBL_DRUGALLOCAT",
                                              "RES_LBL_DRUGMASTERCREATE",   
                                              "RES_LBL_DRUGDISPATCHCREATE", 
                                              "RES_LBL_SITERECEIPTCREATE",  
                                              "RES_LBL_DRUGALLOCAT",
                                              "RES_LBL_DRUGDISPENSE"
                                            };

                GlobalizationManager objGlobalization = new GlobalizationManager();
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId))
                {
                    lnkDrugMasterList.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    lnkDrugDispatchList.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lnkSiteReceipt.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();

                    lnkDrugMasterCU.Text = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    lnkDrugDispatchCU.Text = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lnkSiteReceiptCU.Text = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();

                   
                }

                if (hinhDisplayFlag.Value.Trim() == "")
                    hinhDisplayFlag.Value = "DrugMasterList";
                switch (hinhDisplayFlag.Value.Trim())
                {
                    case "DrugMasterList":
                        lstrPageSelected = "DrugMasterList";
                        strBackFillDrugMasterList = "selectedlist-bg";
                        break;
                    case "CreateUpdateDrugMaster":
                        lstrPageSelected = "CreateUpdateDrugMaster";
                        strBackFillDrugMasterCU = "selectedlist-bg";
                        break;
                    case "DrugDispatchList":
                        lstrPageSelected = "DrugDispatchList";
                        strBackFillDrugDispatchList = "selectedlist-bg";
                        break;
                    case "CreateUpdateDrugDispatch":
                        lstrPageSelected = "CreateUpdateDrugDispatch";
                        strBackFillDrugDispatchCU = "selectedlist-bg";
                        break;
                    case "SiteReceiptList":
                        lstrPageSelected = "SiteReceiptList";
                        strBackFillSiteReceiptList = "selectedlist-bg";
                        break;
                    case "CreateUpdateSiteReceipt":
                        lstrPageSelected = "CreateUpdateSiteReceipt";
                        strBackFillSiteReceiptCU = "selectedlist-bg";
                        break;                 
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}


