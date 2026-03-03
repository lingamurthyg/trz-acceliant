/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : Reports.master.cs
Type : User Interface 
Description : Thsi page is the Master page for Reports
Author : R.SaravanaPerumal 
Copyright : Trianz
Current Version : 0.00
Created on : 07-Nov-2012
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

namespace Acceliant.Reports
{
    public partial class ReportMaster : System.Web.UI.MasterPage
    {
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string PageSelected = string.Empty;
        public string strBackFillReportList = string.Empty;
        public string strBackFillDefinitions = string.Empty;
        public string strBackFillCreateReport = string.Empty;
        public string strBackFillImportDefinition = string.Empty;
        public string strBackFillCRFUpload = string.Empty;
        public string strCreateAndModify = string.Empty;
        public string strViewReportDefn = string.Empty;
        public string strImportDefinition = string.Empty;
        public string strUploadCRFTempPermission = string.Empty;
        public string strClassName = string.Empty;
              
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
            {
                Session["Theme"] = "Default";
            }
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["ALLOWSCROLL"].ToString() == "Y")
                    strClassName = "scroll";
                else
                    strClassName = "noscroll";

                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
               
                if (Request["PageSelected"] != null)
                    hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                else
                    hinhDisplayFlag.Value = "ReportList";

                if (Convert.ToString(ViewState["CreateAndModify"]) == string.Empty || Convert.ToString(ViewState["ViewReportDefinition"]) == string.Empty || Convert.ToString(ViewState["ImportDefinition"]) == string.Empty)
                {
                    GetPermissions();
                }
                else
                {
                    strCreateAndModify = ViewState["CreateAndModify"].ToString();
                    strViewReportDefn = ViewState["ViewReportDefinition"].ToString();
                    strImportDefinition = ViewState["ImportDefinition"].ToString();
                    strUploadCRFTempPermission = ViewState["UploadCRFTempPermission"].ToString();
                }
                Localization();
            }
            catch (Exception exReportMasterPage)
            {
              AccLogHandler.LogException(strTrialName, exReportMasterPage);
            }

         }

        #region GetPermissions
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description   : This Method is used to get permission for the users to view reports
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            int intRoleId = -1;
            Role objRole = null;
            try
            {
                dtblRole = new DataTable();
                objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);

                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2401,2403,2404,2407");
                if (dtblRole.Rows.Count > 0)
                {
                    strCreateAndModify = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strViewReportDefn = dtblRole.Rows[1]["PERMISSION"].ToString();
                    strImportDefinition = dtblRole.Rows[2]["PERMISSION"].ToString();
                    strUploadCRFTempPermission = dtblRole.Rows[3]["PERMISSION"].ToString();
                    ViewState["CreateAndModify"] = strCreateAndModify;
                    ViewState["ViewReportDefinition"] = strViewReportDefn;
                    ViewState["ImportDefinition"] = strImportDefinition;
                    ViewState["UploadCRFTempPermission"] = strUploadCRFTempPermission;
                }
            }
            catch (Exception exGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, exGetPermissions);
            }
            finally
            {
                if (objRole != null)
                {
                    objRole = null;
                }
                if (dtblRole != null)
                {
                    dtblRole.Dispose();
                }
            }
        }
        #endregion

        #region Localization
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : This Method is used to assign localized text for controls and alerts
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[6];
                strarrResourceId[0] = "RES_LBL_REPORT";
                strarrResourceId[1] = "RES_LBL_REPORTLIST";
                strarrResourceId[2] = "RES_LBL_TEMPLATES";
                strarrResourceId[3] = "RES_LBL_ADDREPORT";
                strarrResourceId[4] = "RES_LBL_IMPORTTEMPLATES";
                strarrResourceId[5] = "RES_LBL_UPLOADCRFTEMPLATES";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                //lblModuleName.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                            
                strBackFillReportList = "../Images/BackFill_"+ Session["Theme"].ToString()+".png";
                strBackFillDefinitions = "../Images/BackFill_" + Session["Theme"].ToString() + ".png";
                strBackFillCreateReport = "../Images/BackFill_" + Session["Theme"].ToString() + ".png";
                strBackFillImportDefinition = "../Images/BackFill_" + Session["Theme"].ToString() + ".png";
                strBackFillCRFUpload = "../Images/BackFill_" + Session["Theme"].ToString() + ".png";

                if (hinhDisplayFlag.Value.Trim() == "ReportList")
                {
                    PageSelected = "ReportList";
                   // lblModuleName.Text = lblModuleName.Text +" - " + dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    strBackFillReportList = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "ReportDefinitions")
                {
                    PageSelected = "Definitions";
                  //  lblModuleName.Text = lblModuleName.Text + " - " + dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    strBackFillDefinitions = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "CreateReport")
                {
                    PageSelected = "CreateReport";
                 //   lblModuleName.Text = lblModuleName.Text + " - " + dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    strBackFillCreateReport = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "ImportReportDefinitions")
                {
                    PageSelected = "ImportReportDefinitions";
                 //   lblModuleName.Text = lblModuleName.Text + " - " + dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    strBackFillImportDefinition = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "UploadCRFReport")
                {
                    PageSelected = "UploadCRFReport";
               //     lblModuleName.Text = lblModuleName.Text + " - " + dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    strBackFillCRFUpload = "selectedlist-bg";
                }


                lnkReportList.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lnkReportDefinitions.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lnkCreateReport.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lnkImportDefinition.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lnkCRFUpload.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName,exLocalization);
            }
            finally
            {

                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
            }
        }
        #endregion

   }
}