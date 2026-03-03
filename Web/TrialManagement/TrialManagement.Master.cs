/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TrialManagement
File Name : TrialManagement.Master.cs
Type : Trial Interface 
Description : This page is used as the master page for trialmanagement module
Author : Prakash Natarajan   
Copyright : Trianz
Current Version : 0.00
Created on : 17-May-2016
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              ChangeDescription
0.01     10-April-2016    Prakash Natarajan   CodeReview comments Fixed
--------------------------------------------------------------------------------------------------------------------------------
*/

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.TrialManagement
{
    public enum Permission
    {
        Teamsite = 101,
        Subjects = 201,
        Queries = 200,
        Coding = 208,
        Export = 206,
        Spider = 400,
        Reports = 204,
        Docs = 205,
        Sites = 300,
        Users = 303,
        ePRo = 304,
        LMS = 305,
        SDTM = 211,
        DSM = 601
    };
    public partial class TrialManagementMaster : System.Web.UI.MasterPage
    {
        public string strViewTrialPermission = string.Empty;
        public string strCreateTrialPermission = string.Empty;
        public string strViewBackupTrialPermission = string.Empty;
        public string strCreateBackupTrialPermission = string.Empty;
        public string strModifyBackupTrialPermission = string.Empty;
        public string strBackFillTrialList = string.Empty;
        public string strBackFillCreateTrial = string.Empty;
        public string strBackFillBackupTrial = string.Empty;
        public string strBackFillCreateBackupTrial = string.Empty;
        public string strBackFillBackupLog = string.Empty;
        public string strViewClientPermission = string.Empty;
        public string strCreateAndModifyClientPermission = string.Empty;
        public string strBackFillCreateClient = string.Empty;
        public string strSDTMImportSpec = string.Empty;
        public string strModule = string.Empty;
        public string strLanguage = string.Empty;
        public string strClientID = string.Empty;
        public string strBackFillClientList = string.Empty;
        public string strBackFillSDTMImport = string.Empty;

        int intUserRoleID = 0;
        int iSiteVisible = 0;
        int iUserVisible = 0;

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        public void GetPermittedActionForResources()
        {
            string strUserName = string.Empty;
            string strQuery = string.Empty;
            DataTable dtblPrivilege = null;
            Role objCommonRole = null;
            try
            {
                dtblPrivilege = new DataTable();
                objCommonRole = new Role();

                int lintRoleId = 0;
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    lintRoleId = Convert.ToInt32(Session["RoleID"]);

                // Queries
                if (lintRoleId != 12)
                {
                    // Sites
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege("", strClientID, Convert.ToInt32(lintRoleId), Convert.ToInt32(Permission.Sites));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            iSiteVisible = 1;
                    }
                    dtblPrivilege = null;
                    // Users
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege("", strClientID, Convert.ToInt32(lintRoleId), Convert.ToInt32(Permission.Users));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            iUserVisible = 1;
                    }
                    dtblPrivilege = null;

                }

            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException("", exTrialID);
                dtblPrivilege = null;
            }
            finally
            {
                if (objCommonRole != null)
                {
                    objCommonRole = null;
                }
                if (dtblPrivilege != null)
                {
                    dtblPrivilege.Dispose();
                }
            }
        }
        protected override void OnPreRender(EventArgs e)
        {
            if (Convert.ToString(Session["ClientCode"]).ToUpper() == "ACC_1")
            {
                Master.FindControl("pnlClientList").Visible = true;
                Master.FindControl("lblTrialName").Visible = false;
                Master.FindControl("pnlTrial1").Visible = false;
                Master.FindControl("pnlTrial2").Visible = false;
                Master.FindControl("pnlTrial3").Visible = false;
                Master.FindControl("pnlTrial4").Visible = false;
                Master.FindControl("pnlTrialList").Visible = false;
                Master.FindControl("pnlSiteMaster").Visible = false;
                Master.FindControl("pnlUserImg").Visible = false;
            }
            else
            {
                Master.FindControl("lblTrialName").Visible = false;
                Master.FindControl("pnlTrial1").Visible = false;
                Master.FindControl("pnlTrial2").Visible = false; 
                Master.FindControl("pnlTrial3").Visible = false;

                if (iSiteVisible == 1)
                {
                    Master.FindControl("pnlTrialList").Visible = true;
                    Master.FindControl("pnlSiteMaster").Visible = true;
                }
                if (iUserVisible == 1)
                    Master.FindControl("pnluserimg").Visible = true;
            }
            base.OnPreRender(e);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                GetPermissions();
                if (!IsPostBack)
                {
                    GetPermittedActionForResources();
                    Localization();
                }
            }
            catch (Exception ExTrialManagementMasterPageLoad)
            {
                AccLogHandler.LogException(strClientID, ExTrialManagementMasterPageLoad);
            }
        }

        #region Initialize
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : Initialize
       Description : This method is used to Initialize all the entry level variables and controls
       Author : PRAKASH NATARAJAN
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
                hinhCurrMenu.Value = hinhDisplayFlag.Value;
                if (Request["Module"] != null)
                    strModule = Convert.ToString(Request["Module"]);
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strClientID, exInitialize);
            }
        }
        #endregion

        #region GetPermissions
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetPermissions
       Description : This Method is used to get permission for the Sites
       Author : PRAKASH NATARAJAN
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
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, strClientID, "3700,3701,3703,3704,3708,3709,21005"))
                {
                    if (ldtblRole !=null && ldtblRole.Rows.Count > 0)
                    {
                        strViewClientPermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        strCreateAndModifyClientPermission = ldtblRole.Rows[1]["PERMISSION"].ToString();
                        strViewTrialPermission = ldtblRole.Rows[2]["PERMISSION"].ToString();
                        strCreateTrialPermission = ldtblRole.Rows[3]["PERMISSION"].ToString();
                        strViewBackupTrialPermission = ldtblRole.Rows[4]["PERMISSION"].ToString();
                        strCreateBackupTrialPermission = ldtblRole.Rows[5]["PERMISSION"].ToString();
                        strSDTMImportSpec = ldtblRole.Rows[6]["PERMISSION"].ToString();
                    }
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strClientID, ExGetPermissions);
            }
        }
        #endregion

        #region Localization
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : Localization
      Description   : Method is used to get the localized string for globalization
      Author        : PRAKASH NATARAJAN
      Arguments     : N/A
      Returns       : void
      ----------------------------------------------------------------------------------------------
      */
        private void Localization()
        {
            try
            {
                string lstrPageSelected = string.Empty;
                string[] lstrarrResourceId = new string[5];
                lstrarrResourceId[0] = "RES_LBL_TRIALLIST";
                lstrarrResourceId[1] = "RES_LBL_CREATETRIAL";
                lstrarrResourceId[2] = "RES_LBL_BACKUPTRIAL";
                lstrarrResourceId[3] = "RES_LBL_CREATEBACKUPTRIAL";
                lstrarrResourceId[4] = "RES_LBL_BACKUPLOG";
                GlobalizationManager objGlobalization = new GlobalizationManager();
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        lnkTrialList.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        lnkCreateTrial.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        lnkBackupTrial.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        lnkCreateBackupTrial.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                        lnkBackupLog.Text = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    }
                }
                if (hinhDisplayFlag.Value.Trim() == "")
                    hinhDisplayFlag.Value = "TrialList";
                switch (hinhDisplayFlag.Value.Trim())
                {
                    case "TrialList":
                        lstrPageSelected = "TrialList";
                        strBackFillTrialList = "selectedlist-bg";
                        break;
                    case "CreateTrial":
                        lstrPageSelected = "CreateTrial";
                        strBackFillCreateTrial = "selectedlist-bg";
                        break;
                    case "BackupTrial":
                        lstrPageSelected = "BackupTrial";
                        strBackFillBackupTrial = "selectedlist-bg";
                        break;
                    case "CreateBackupTrial":
                        lstrPageSelected = "CreateBackupTrial";
                        strBackFillCreateBackupTrial = "selectedlist-bg";
                        break;
                    case "BackupLog":
                        lstrPageSelected = "BackupLog";
                        strBackFillBackupLog = "selectedlist-bg";
                        break;
                    case "ClientList":
                        lstrPageSelected = "ClientList";
                        strBackFillClientList = "selectedlist-bg";
                        break;                        
                    case "CreateClient":
                        lstrPageSelected = "CreateClient";
                        strBackFillCreateClient = "selectedlist-bg";
                        break;
                    case "SDTMImport":
                        lstrPageSelected = "SDTMImport";
                        strBackFillSDTMImport = "selectedlist-bg";
                        break;

                        
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strClientID, ExLocalization);
            }
        }
        #endregion
    }
}


