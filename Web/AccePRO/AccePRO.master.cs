/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AccePRO
File Name : AccePRO.master.cs
Type : User Interface 
Description : Thsi page is used to diaplay the AccePRO master details
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 11-Feb-2013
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

namespace Acceliant.AccePRO
{
    public partial class AccePROMaster : System.Web.UI.MasterPage
    {
        public string PageSelected = string.Empty;
        public string ImageSelected = string.Empty;
        
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        public string strBackFillEnrollment = string.Empty;
        public string strBackFillePROUser = string.Empty;
        public string strBackFillForms = string.Empty;
        public string strBackFillMessages = string.Empty;
        public string strBackFillCreateUser = string.Empty;
        public string strBackFillImportPatients = string.Empty;
        string strSelectedItems = string.Empty;
        public string strEnrollPermission = string.Empty;
        public string strePROUserListPermission = string.Empty;
        public string strCreateUsersPermission = string.Empty;
        public string strImportPermission = string.Empty;
        public string strMessagesPermission = string.Empty;
        public string strSectionListPermission = string.Empty;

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
                if (Convert.ToString(ViewState["strePROUserListPermission"]) == string.Empty || Convert.ToString(ViewState["strEnrollPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strePROUserListPermission = ViewState["strePROUserListPermission"].ToString();
                    strEnrollPermission = ViewState["strEnrollPermission"].ToString();
                    strSectionListPermission = ViewState["strSectionListPermission"].ToString();
                    strMessagesPermission = ViewState["strMessagesPermission"].ToString();
                    strImportPermission = ViewState["strImportPermission"].ToString();
                    strCreateUsersPermission = ViewState["strCreateUsersPermission"].ToString();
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
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "3400,3401,3402,3403,3404,3405,3406");
                //3400 - Accept and Enroll / Reject ePRO Users.  
                //3401 - Activate and Deactivate ePRO users
                //3402 - Create ePRO users for existing subjects
                //3403 - Import ePRO Patients
                //3404 - View Subjects and Enter data into forms.  
                //3405 - Send Messages.  
                //3406 - Configure ePRO forms.  
                if (dtblRole.Rows.Count > 0)
                {
                    strEnrollPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strePROUserListPermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    strCreateUsersPermission = dtblRole.Rows[2]["PERMISSION"].ToString();
                    strImportPermission = dtblRole.Rows[3]["PERMISSION"].ToString();
                    strMessagesPermission = dtblRole.Rows[5]["PERMISSION"].ToString();
                    strSectionListPermission = dtblRole.Rows[6]["PERMISSION"].ToString();
                    ViewState["strePROUserListPermission"] = strePROUserListPermission;
                    ViewState["strEnrollPermission"] = strEnrollPermission;
                    ViewState["strSectionListPermission"] = strSectionListPermission;
                    ViewState["strMessagesPermission"] = strMessagesPermission;
                    ViewState["strImportPermission"] = strImportPermission;
                    ViewState["strCreateUsersPermission"] = strCreateUsersPermission;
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
                string[] strarrResourceId = new string[7];
                //strarrResourceId[0] = "RES_LBL_EPRO";
                //strarrResourceId[1] = "RES_LBL_EPROENROLLMENT";
                //strarrResourceId[2] = "RES_LBL_EPROUSERS";
                //strarrResourceId[3] = "RES_LBL_EPROFORMS";
                //strarrResourceId[4] = "RES_LBL_EPROMESSAGES";
                //strarrResourceId[5] = "RES_LBL_EPROCREATEUSER";
                //strarrResourceId[6] = "RES_LBL_EPROIMPORTPATIENTS";
                strarrResourceId[0] = "RES_LBL_EPRO";
                strarrResourceId[1] = "RES_LBL_EENROLLMENT";
                strarrResourceId[2] = "RES_LBL_EUSERS";
                strarrResourceId[3] = "RES_LBL_EFORMS";
                strarrResourceId[4] = "RES_LBL_EMESSAGES";
                strarrResourceId[5] = "RES_LBL_ECREATEUSER";
                strarrResourceId[6] = "RES_LBL_EIMPORTPATIENTS";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                //lblModuleName.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                strBackFillEnrollment = "../Images/BackFill_"+Convert.ToString(Session["Theme"])+".png";
                strBackFillePROUser = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                strBackFillForms = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                strBackFillMessages = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                strBackFillCreateUser = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                strBackFillImportPatients = "../Images/BackFill_" + Convert.ToString(Session["Theme"]) + ".png";
                if (hinhDisplayFlag.Value.Trim() == "Enrollment" || hinhDisplayFlag.Value.Trim() == string.Empty || hinhDisplayFlag.Value.Trim() == "LMSFORCEPASS")
                {
                    PageSelected = "Enrollment";
                    //lblModuleName.Text = lblModuleName.Text +" - " + dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    strBackFillEnrollment = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "ePROUser")
                {
                    PageSelected = "ePROUser";
                    //lblModuleName.Text = lblModuleName.Text + " - " + dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    strBackFillePROUser = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "SectionList")
                {
                    PageSelected = "SectionList";
                    //lblModuleName.Text = lblModuleName.Text + " - " + dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    strBackFillForms = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "Messages")
                {
                    PageSelected = "Messages";
                    //lblModuleName.Text = lblModuleName.Text + " - " + dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    strBackFillMessages = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "CreateUser")
                {
                    PageSelected = "CreateUser";
                    //lblModuleName.Text = lblModuleName.Text + " - " + dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    strBackFillCreateUser = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "ImportPatients")
                {
                    PageSelected = "ImportPatients";
                    //lblModuleName.Text = lblModuleName.Text + " - " + dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    strBackFillImportPatients = strBackFill;
                }
                lnkEnrollment.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lnkePROUsers.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lnkSectionList.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lnkMessages.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lnkCreateUser.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lnkImportPatients.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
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