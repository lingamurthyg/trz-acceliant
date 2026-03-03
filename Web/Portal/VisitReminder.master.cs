/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : VisitReminder.master.cs
Type : User Interface 
Description : Thsi page is used to diaplay the Visit Reminder Master Page details
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 07-May-2013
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

namespace Acceliant.Portal 
{
    public partial class VisitReminderMaster : System.Web.UI.MasterPage
    {
        public string PageSelected = string.Empty;
        public string ImageSelected = string.Empty;
        string strLanguage = string.Empty;
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strBackFillNormal = string.Empty;
        public string strBackFillWeekly = string.Empty;
        public string strBackFillAll = string.Empty;
        public string strBackFillPrint = string.Empty;
        string strSelectedItems = string.Empty;
        public string strVisitReminderPermission = string.Empty;
        public string strPrintPermission = string.Empty;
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
                if (Request["PageSelected"] != null)
                    hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                hinhCurrMenu.Value = hinhDisplayFlag.Value;
                if (Convert.ToString(ViewState["strVisitReminderPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strVisitReminderPermission = ViewState["strVisitReminderPermission"].ToString();
                    strPrintPermission = ViewState["strPrintPermission"].ToString();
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
            DataTable ldtblRole = new DataTable();
            int intRoleId = 0;
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                ldtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2800,2801");
                if (ldtblRole.Rows.Count > 0)
                {
                    strVisitReminderPermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                    strPrintPermission = ldtblRole.Rows[1]["PERMISSION"].ToString();
                    ViewState["strVisitReminderPermission"] = strVisitReminderPermission;
                    ViewState["strPrintPermission"] = strPrintPermission;
                }
                objRole = null;
                ldtblRole.Dispose();
            }
            catch (Exception ExGetPermissions)
            {
                ldtblRole.Dispose();
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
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
            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[5];
                strarrResourceId[0] = "RES_LNK_VISITREMINDER";
                strarrResourceId[1] = "RES_BTN_ALLVISRMLST_NORVIEW";
                strarrResourceId[2] = "RES_VISRMNDRLIST_BTN_TXTII";
                strarrResourceId[3] = "RES_VISRMNDRLIST_BTN_TXTI";
                strarrResourceId[4] = "RES_LBL_PRINT";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lnkNormalView.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lnkWeeklyView.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lnkAllView.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lnkPrint.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                strBackFillNormal = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                strBackFillWeekly = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                strBackFillAll = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                strBackFillPrint = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                if (hinhDisplayFlag.Value.Trim() == "Normal" || hinhDisplayFlag.Value.Trim() == string.Empty)
                {
                    PageSelected = "Normal";
                    strBackFillNormal = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "Weekly")
                {
                    PageSelected = "Weekly";
                    strBackFillWeekly = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "All")
                {
                    PageSelected = "All";
                    strBackFillAll = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "Print")
                {
                    PageSelected = "Print";
                    strBackFillPrint = strBackFill;
                }
                dtblResources.Dispose();
                objGlobalization = null;
            }
            catch (Exception ExLocalization)
            {
                dtblResources.Dispose();
                AccLogHandler.LogException(strTrialName,ExLocalization);
            }
        }
    }
}