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

namespace Acceliant.Users
{
    public partial class UserMaster : System.Web.UI.MasterPage
    {
		string strClientID = string.Empty;
        public string PageSelected = string.Empty;
        public string ImageSelected = string.Empty;
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;      
        public string strLanguage = string.Empty;
        public string strBackFillUserList = string.Empty;
        public string strBackFillCreateUser = string.Empty;
        public string strBackFillRoleList = string.Empty;
        public string strBackFillCreateRole = string.Empty;
        public string strBackFillNotifyGroupList = string.Empty;
        public string strBackFillCreateNotify = string.Empty;
        public string strBackFillSetNotifyStatus = string.Empty;
        public string strBackFillNotifyMailList = string.Empty;
        string strSelectedItems = string.Empty;
        public string strUserCreatePermission = string.Empty;
        public string strUserViewPermission = string.Empty;
        public string strRoleCreatePermission = string.Empty;
        public string strRoleViewPermission = string.Empty;
        public string strGroupCreatePermission = string.Empty;
        public string strGroupViewPermission = string.Empty;
        public string strSetNotifyPermission = string.Empty;
        public string strResendMailPermission = string.Empty;
        public string strFormAccessPermission = string.Empty;
        public string strBackFillFormAccess = string.Empty;
        string strTrialType = string.Empty;
        protected override void OnPreRender(EventArgs e)
        {
            if(Request["FromPage"]!=null)
            {
                ViewState["FromPage"] = Convert.ToString(Request["FromPage"]);
            }           
            base.OnPreRender(e);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            bool blnChecked = true;
            try
            {
                //Session["LoginID"] = "shankar";
                //Session["TrialName"] = "Trial5";
                //Session["Language"] = "english";
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                if (Request["PageSelected"] != null)
                    hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                hinhCurrMenu.Value = hinhDisplayFlag.Value;
                if (Convert.ToString(ViewState["UserCreatePermission"]) == string.Empty || Convert.ToString(ViewState["UserViewPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strUserViewPermission = ViewState["UserViewPermission"].ToString();
                    strUserCreatePermission = ViewState["UserCreatePermission"].ToString();
                    strGroupViewPermission = ViewState["GroupViewPermission"].ToString();
                    strGroupCreatePermission = ViewState["GroupCreatePermission"].ToString();
                    strRoleViewPermission = ViewState["RoleViewPermission"].ToString();
                    strRoleCreatePermission = ViewState["RoleCreatePermission"].ToString();
                    strSetNotifyPermission = ViewState["strSetNotifyPermission"].ToString();
                    strResendMailPermission = ViewState["strResendMailPermission"].ToString();
                    strFormAccessPermission = ViewState["strFormAccessPermission"].ToString();
                }
                Localization();
                if (strTrialName != string.Empty && strFormAccessPermission == "1")
                {
                    CTAdmin objCTAdmin = new CTAdmin();
                    strTrialType = objCTAdmin.GetTrialType(strTrialName);
                    if (strTrialType != "No")
                        strFormAccessPermission = "0";
                }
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
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, strClientID, "2117,2118,3200,3201,3300,3301,3303,3304"))
                {
                    if (ldtblRole.Rows.Count > 0)
                    {
                        strSetNotifyPermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        strResendMailPermission = ldtblRole.Rows[1]["PERMISSION"].ToString();
                        strRoleViewPermission = ldtblRole.Rows[2]["PERMISSION"].ToString();
                        strRoleCreatePermission = ldtblRole.Rows[3]["PERMISSION"].ToString();
                        strUserViewPermission = ldtblRole.Rows[4]["PERMISSION"].ToString();
                        strUserCreatePermission = ldtblRole.Rows[5]["PERMISSION"].ToString();
                        strGroupCreatePermission = ldtblRole.Rows[6]["PERMISSION"].ToString();
                        strGroupViewPermission = ldtblRole.Rows[7]["PERMISSION"].ToString();
                        strFormAccessPermission = ldtblRole.Rows[2]["PERMISSION"].ToString();
                       
                        ViewState["UserViewPermission"] = strUserViewPermission;
                        ViewState["UserCreatePermission"] = strUserCreatePermission;
                        ViewState["GroupViewPermission"] = strGroupViewPermission;
                        ViewState["GroupCreatePermission"] = strGroupCreatePermission;
                        ViewState["RoleViewPermission"] = strRoleViewPermission;
                        ViewState["RoleCreatePermission"] = strRoleCreatePermission;
                        ViewState["strSetNotifyPermission"] = strSetNotifyPermission;
                        ViewState["strResendMailPermission"] = strResendMailPermission;
                        ViewState["strFormAccessPermission"] = strFormAccessPermission;
                    }
                }
            }
            catch (Exception ExGetPermissions)
            {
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
            string lstrBackFill = "selectedlist-bg";
            string lstrPageSelected = string.Empty;            
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] lstrarrResourceId = new string[28];
                lstrarrResourceId[0] = "RES_LBL_USERS";
                lstrarrResourceId[1] = "RES_LBL_USERLIST";
                lstrarrResourceId[2] = "RES_LBL_CREATEROLEFWCAPS";
                lstrarrResourceId[3] = "RES_LBL_CREATEUSER";
                lstrarrResourceId[4] = "RES_LBL_ROLELIST";
                lstrarrResourceId[5] = "RES_LBL_NOTIFICATIONGROUPS";
                lstrarrResourceId[6] = "RES_LBL_RENOTIFY";
                lstrarrResourceId[7] = "RES_LBL_STATUS";
                lstrarrResourceId[8] = "RES_LBL_ALL";
                lstrarrResourceId[9] = "RES_LBL_ACTIVE";
                lstrarrResourceId[10] = "RES_LBL_SUSPENDED";
                lstrarrResourceId[11] = "RES_LBL_DELETED";
                lstrarrResourceId[12] = "RES_LBL_CREATEAROLE";
                lstrarrResourceId[13] = "RES_LBL_NOTIFICATIONGROUPS";
                lstrarrResourceId[14] = "RES_LBL_RENOTIFY";
                lstrarrResourceId[15] = "RES_LBL_FILTER";
                lstrarrResourceId[16] = "RES_LBL_CREATENEWGROUP";
                lstrarrResourceId[17] = "RES_BTN_SETNOTIFICATIONSTATUS";
                lstrarrResourceId[18] = "RES_LBL_USERS";
                lstrarrResourceId[19] = "RES_LBL_VISUSRLIST_ADDUSR";
                lstrarrResourceId[20] = "RES_BTN_ROLES";
                lstrarrResourceId[21] = "RES_LBL_ADDROLE";
                lstrarrResourceId[22] = "RES_LBL_GROUPS";
                lstrarrResourceId[23] = "RES_LBL_ADDGROUP";
                lstrarrResourceId[24] = "RES_LBL_SETNOTIFYSTATUS";
                //lstrarrResourceId[24] = "RES_LBL_STATUS";
                lstrarrResourceId[25] = "RES_LBL_RENOTIFYMAIL";
                lstrarrResourceId[26] = "RES_MSG_SUPERPROXYUSER";
                lstrarrResourceId[27] = "RES_LBL_FORMACCESS";
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        if (hinhDisplayFlag.Value.Trim() == "UserList" || hinhDisplayFlag.Value.Trim() == string.Empty)
                        {
                            lstrPageSelected = "User List";
                            strBackFillUserList = lstrBackFill;
                        }
                        else if (hinhDisplayFlag.Value.Trim() == "CreateUser")
                        {
                            lstrPageSelected = "Create User";
                            strBackFillCreateUser = lstrBackFill;
                        }
                        else if (hinhDisplayFlag.Value.Trim() == "RoleList")
                        {
                            lstrPageSelected = "Role List";
                            strBackFillRoleList = lstrBackFill;
                        }
                        else if (hinhDisplayFlag.Value.Trim() == "CreateRole")
                        {
                            lstrPageSelected = "Create Role";
                            strBackFillCreateRole = lstrBackFill;
                        }
                        else if (hinhDisplayFlag.Value.Trim() == "NotifyGroupList")
                        {
                            lstrPageSelected = "Notify Group List";
                            strBackFillNotifyGroupList = lstrBackFill;
                        }
                        else if (hinhDisplayFlag.Value.Trim() == "NotifyGroup")
                        {
                            lstrPageSelected = "Create Notify Group";
                            strBackFillCreateNotify = lstrBackFill;
                        }
                        else if (hinhDisplayFlag.Value.Trim() == "NotifyStatus")
                        {
                            lstrPageSelected = "Notify Status";
                            strBackFillSetNotifyStatus = lstrBackFill;
                        }
                        else if (hinhDisplayFlag.Value.Trim() == "NotifyMailList")
                        {
                            lstrPageSelected = "Notify Mail List";
                            strBackFillNotifyMailList = lstrBackFill;
                        }
                        else if (hinhDisplayFlag.Value.Trim() == "SuperProxy")
                        {
                            lstrPageSelected = "SuperProxy";
                            strBackFillUserList = lstrBackFill;
                        }
                        else if (hinhDisplayFlag.Value.Trim() == "FormAccess")
                        {
                            lstrPageSelected = "FormAccess";
                            strBackFillFormAccess = lstrBackFill;
                        }

                        lnkUserList.Text = ldtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                        lnkCreateUser.Text = ldtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                        lnkRoleList.Text = ldtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                        lnkCreateRole.Text = ldtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                        lnkNotifyGroupList.Text = ldtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                        lnkAddUpdateNotifyGroup.Text = ldtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                        lnkNotifyStatus.Text = ldtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                        lnkNotifyMailList.Text = ldtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                        lnkUserListTrial.Text = ldtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                        lnkFormAccess.Text = ldtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                    }
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }         
        }        
    }
}