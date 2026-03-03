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

namespace Acceliant.Users
{
    public partial class UserMaster : System.Web.UI.MasterPage
    {
        public string PageSelected = string.Empty;
        public string ImageSelected = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            strLanguage = Convert.ToString(Session["Language"]);
            if(Request["PageSelected"]!=null)
                hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
            hinhCurrMenu.Value = hinhDisplayFlag.Value;
            //ClientScriptManager cs = Page.ClientScript;
            //Type cstype = this.GetType();
            //String csname1 = "PopupScript";
            //if (!cs.IsStartupScriptRegistered(cstype, csname1))
            //{
            //    StringBuilder cstext1 = new StringBuilder();
            //    cstext1.Append("<script type=text/javascript> SetCurrentMenuImage('',''); </");
            //    cstext1.Append("script>");
            //    cs.RegisterStartupScript(cstype, csname1, cstext1.ToString());
            //}
            Localization();
         }

        private void Localization()
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();
            DataTable dtblResources = new DataTable();
            int i = 0;
            try
            {
                string[] strarrResourceId = new string[15];
                strarrResourceId[0] = "RES_LBL_USERS";
                strarrResourceId[1] = "RES_LBL_USERLIST";
                strarrResourceId[2] = "RES_LBL_CREATEROLEFWCAPS";
                strarrResourceId[3] = "RES_LBL_CREATEUSER";
                strarrResourceId[4] = "RES_LBL_ROLELIST";
                strarrResourceId[5] = "RES_LBL_NOTIFICATIONGROUPS";
                strarrResourceId[6] = "RES_LBL_RENOTIFY";
                strarrResourceId[7] = "RES_LBL_STATUS";
                strarrResourceId[8] = "RES_LBL_ALL"; 
                strarrResourceId[9] = "RES_LBL_ACTIVE";
                strarrResourceId[10] = "RES_LBL_SUSPENDED";
                strarrResourceId[11] = "RES_LBL_DELETED";
                strarrResourceId[12] = "RES_LBL_CREATEAROLE";
                strarrResourceId[13] = "RES_LBL_NOTIFICATIONGROUPS";
                strarrResourceId[14] = "RES_LBL_RENOTIFY";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblModuleName.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblStatus.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lnkAll.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                lnkActive.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                lnkSuspended.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lnkDeleted.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                pnlUserFilter.Visible = false;
                //if (hinhDisplayFlag.Value.Trim() == "UserList" || hinhDisplayFlag.Value.Trim() == "")
                if (hinhDisplayFlag.Value.Trim() == "UserList")
                {
                    pnlUserFilter.Visible = true;
                    PageSelected = "User List";
                    lblPageSelected.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                }
                else if (hinhDisplayFlag.Value.Trim() == "CreateUser")
                {
                    PageSelected = "Create User";
                    lblPageSelected.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    
                }
                else if (hinhDisplayFlag.Value.Trim() == "RoleList")
                {
                    PageSelected = "Role List";
                    lblPageSelected.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                }
                else if (hinhDisplayFlag.Value.Trim() == "CreateRole")
                {
                    PageSelected = "Create Role";
                    lblPageSelected.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                }
                else if (hinhDisplayFlag.Value.Trim() == "NotifyGroupList")
                {
                    PageSelected = "Notify Group List";
                    lblPageSelected.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                }
                else if (hinhDisplayFlag.Value.Trim() == "NotifyMailList")
                {
                    PageSelected = "Notify Mail List";
                    lblPageSelected.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                }
                if (hinhCurrMenu.Value == "")
                    ImageSelected = "UserList";
                lnkUserList.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lnkCreateUser.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lnkRoleList.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lnkCreateRole.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                lnkNotifyGroupList.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lnkNotifyMailList.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName,ExLocalization);
            }
            finally
            {
                objGlobalization = null;
            }
        }

       /* protected void imgBtnCreateSite_Click(object sender, ImageClickEventArgs e)
        {
            Session["PageSelected"] = "Create Site";
            Server.Transfer("Create Site.aspx");
        }*/
    }
}