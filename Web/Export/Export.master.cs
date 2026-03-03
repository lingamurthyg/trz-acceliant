/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : Users.master.cs
Type : User Interface 
Description : Thsi page is used to diaplay the users
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 23-Aug-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Export
{
    public partial class ExportMaster : System.Web.UI.MasterPage
    {
        public string PageSelected = string.Empty;
        public string ImageSelected = string.Empty;
        
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        public string strBackFillExport = string.Empty;
        public string strBackFillExportLogList = string.Empty;
        public string strBackFillImportLog = string.Empty;
        string strSelectedItems = string.Empty;
        public string strCreateExportPermission = string.Empty;
        public string strViewImportLogPermission = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                if (Request["PageSelected"] != null)
                    hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                hinhCurrMenu.Value = hinhDisplayFlag.Value;
                if (Convert.ToString(ViewState["CreateExportPermission"]) == string.Empty || Convert.ToString(ViewState["ViewImportLogPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strCreateExportPermission = ViewState["CreateExportPermission"].ToString();
                    strViewImportLogPermission = ViewState["ViewImportLogPermission"].ToString();
                }
                Localization();
            }
            catch (Exception ExUserMasterPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExUserMasterPageLoad);
            }

         }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description : This Method is used to get permission for the users
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            DataTable dtblRole = new DataTable();
            int intRoleId = 0;
            Role objRole = new Role();
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2600,2601");
                if (dtblRole.Rows.Count > 0)
                {
                    strCreateExportPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strViewImportLogPermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    ViewState["CreateExportPermission"] = strCreateExportPermission;
                    ViewState["ViewImportLogPermission"] = strViewImportLogPermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                dtblRole.Dispose();
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            string strBackFill = "selectedlist-bg";
            GlobalizationManager objGlobalization = new GlobalizationManager();
            DataTable dtblResources = new DataTable();
            try
            {
                string[] strarrResourceId = new string[4];
                strarrResourceId[0] = "RES_LBL_EXPORT";
                strarrResourceId[1] = "RES_LBL_EXPORT";
                strarrResourceId[2] = "RES_LBL_SCHEDULELIST";
                strarrResourceId[3] = "RES_LBL_IMPORT";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                strBackFillExport = "../Images/BackFill_"+Convert.ToString(Session["Theme"])+".png";
                strBackFillExportLogList = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                strBackFillImportLog = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                if (hinhDisplayFlag.Value.Trim() == "Export" || hinhDisplayFlag.Value.Trim() == string.Empty)
                {
                    PageSelected = "Export";
                    strBackFillExport = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "ExportJobList")
                {
                    PageSelected = "ExportJobList";
                    strBackFillExportLogList = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "Import")
                {
                    PageSelected = "Role List";
                    strBackFillImportLog = strBackFill;
                }
                lnkCreateExport.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lnkExportLoglist.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lnkImportLogList.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName,ExLocalization);
            }
            finally
            {
                dtblResources.Dispose();
                objGlobalization = null;
            }
        }
    }
}