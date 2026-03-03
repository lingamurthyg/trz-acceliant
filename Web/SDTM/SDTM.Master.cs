/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : SDTM
File Name : SDTM.master.cs
Type : User Interface 
Description : This page is used to diaplay the SDTM Deyails
Author : Vasanth M 
Copyright : Trianz
Current Version : 0.00
Created on : 02-Feb-2017
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using Acceliant.CoreLibrary;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Acceliant.SDTM
{
    public partial class SDTM : System.Web.UI.MasterPage
    {
        public string strPageSelected = string.Empty;
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        public string strBackFillSdtmSectionMapping = string.Empty;
        public string strBackFillCodeListMapping = string.Empty;
        public string strBackFillSDTMExport = string.Empty;
        
        string strSelectedItems = string.Empty;
        public string strSdtmSectionMappingPermission = string.Empty;
        public string strCodeListMappingPermission = string.Empty;
        public string strSDTMExportPermission = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                Subject objSubject = new Subject();
                int intCount = -1;
                bool lbStatus = GetMappedStatus();
                objSubject.IsCRFDeployed(strTrialName, ref intCount);
                if (lbStatus & intCount > 0)
                {
                    pnlMessage.Visible = false;
                    pnlSDTMPageDetail.Visible = true;
                    if (Request["PageSelected"] != null)
                        hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                    hinhCurrMenu.Value = hinhDisplayFlag.Value;                   
                    if (Convert.ToString(ViewState["SdtmSectionMappingPermission"]) == string.Empty || Convert.ToString(ViewState["CodeListMappingPermission"]) == string.Empty || Convert.ToString(ViewState["strSDTMExportPermission"]) == string.Empty)//v
                        GetPermissions();
                    else
                    {
                        strSdtmSectionMappingPermission = ViewState["SdtmSectionMappingPermission"].ToString();
                        strCodeListMappingPermission = ViewState["CodeListMappingPermission"].ToString();
                        strSDTMExportPermission = ViewState["strSDTMExportPermission"].ToString();
                    }
                    Localization();
                }
                else
                {
                    pnlMessage.Visible = true;
                    pnlSDTMPageDetail.Visible = false;
                    MessageDetail(lbStatus,intCount);
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetPermissions
       Description : This Method is used to get permission for the users
       Author : Vasanth M
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        #region GetPermissions
        private void GetPermissions()
        {
            DataTable dtblRole = new DataTable();
            int intRoleId = 0;
            Role objRole = new Role();
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "21007,21006,21008");
                if (dtblRole.Rows.Count > 0)
                {                  
                    strSdtmSectionMappingPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strCodeListMappingPermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    strSDTMExportPermission = dtblRole.Rows[2]["PERMISSION"].ToString();
                    ViewState["SdtmSectionMappingPermission"] = strSdtmSectionMappingPermission;
                    ViewState["CodeListMappingPermission"] = strCodeListMappingPermission;
                    ViewState["strSDTMExportPermission"] = strSDTMExportPermission;
                    
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
            finally
            {
                dtblRole.Dispose();
            }
        }
        #endregion
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : Vasanth M
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        #region Localization
        private void Localization()
        {
            string strBackFill = "selectedlist-bg";
            GlobalizationManager objGlobalization = new GlobalizationManager();
            DataTable dtblResources = new DataTable();
            try
            {
                string[] strarrResourceId = new string[3];
                strarrResourceId[0] = "RES_LBL_SDTMSECTIONMAPPING";
                strarrResourceId[1] = "RES_LBL_CODELISTMAPPING";
                strarrResourceId[2] = "RES_LBL_SDTMEXPORT";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                strBackFillSdtmSectionMapping = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                strBackFillCodeListMapping = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                strBackFillSDTMExport = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";

                if (hinhDisplayFlag.Value.Trim() == "SdtmSectionMapping"|| hinhDisplayFlag.Value.Trim() == string.Empty)
                {
                    strPageSelected = "SdtmSectionMapping";
                    strBackFillSdtmSectionMapping = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "CodeListMapping")
                {
                    strPageSelected = "CodeListMapping";
                    strBackFillCodeListMapping = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "SDTMExport")
                {
                    strPageSelected = "SDTMExport";
                    strBackFillSDTMExport = strBackFill;
                }
                lnkSdtmSectionMapping.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lnkCodeListMapping.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lnkSdtmExport.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
            finally
            {
                dtblResources.Dispose();
                objGlobalization = null;
            }
        }
        #endregion
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetMappedStatus
        Description : This Method is used to get the mapped status
        Author : Vasanth M
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        #region GetMappedStatus
        private bool GetMappedStatus()
        {           
            bool bMapstatus = false;
            try
            {
                SectionManagement objSection = new SectionManagement();
                bMapstatus = objSection.MappingCheck();
                return bMapstatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                bMapstatus = false;
                return bMapstatus;
            }
        }
        #endregion
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : MessageDetail
        Description : This Method is used to get the Message details
        Author : Vasanth M
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        #region MessageDetail
        private void MessageDetail(bool status,int intcnt)
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();
            DataTable dtblResources = new DataTable();
            try
            {
                if (status == false)
                {
                    string[] strarrResourceId = new string[1];
                    strarrResourceId[0] = "RES_LBL_SDTM_Map_Message";
                    dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                    lblDeployedMsg.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    string[] strarrResourceId = new string[1];
                    strarrResourceId[0] = "RES_MSG_ECRFNOTAVAILABLEFORANYSITE";
                    dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                    lblDeployedMsg.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
            finally
            {
                dtblResources.Dispose();
                objGlobalization = null;
                
            }

        }
        #endregion
    }
}