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

namespace Acceliant.Mail 
{
    public partial class TeamSiteMaster : System.Web.UI.MasterPage
    {
        public string PageSelected = string.Empty;
        public string ImageSelected = string.Empty;
        
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        public string strBackFillMail = string.Empty;
        public string strBackFillCalendar = string.Empty;
        public string strBackFillTasks = string.Empty;
        public string strBackFillForum = string.Empty;
        public string strBackFillNews = string.Empty;
        string strSelectedItems = string.Empty;
        public string strCreatePermission = string.Empty;
        public string strViewPermission = string.Empty;
        
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Blue";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            bool blnChecked = true;
            try
            {
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);

                strLoginID = "Admin";
                strTrialName = "Trial3";
                strLanguage = "english";

                if (Request["PageSelected"] != null)
                    hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                hinhCurrMenu.Value = hinhDisplayFlag.Value;
                if (Convert.ToString(ViewState["CreatePermission"]) == string.Empty || Convert.ToString(ViewState["ViewPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strCreatePermission = ViewState["CreatePermission"].ToString();
                    strViewPermission = ViewState["ViewPermission"].ToString();
                }
                Localization();
                #region "Code to Select Checkbox"
                if (!IsPostBack)
                {
                }
                #endregion "Code to Select Checkbox"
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
            int intRoleId = 1;
            Role objRole = new Role();
            try
            {
                if(Convert.ToString(Session["RoleID"])!=string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "3200,3201");
                if (dtblRole.Rows.Count > 0)
                {
                    strViewPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strCreatePermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    ViewState["ViewPermission"] = strViewPermission;
                    ViewState["CreatePermission"] = strCreatePermission;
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
            GlobalizationManager objGlobalization = new GlobalizationManager();
            DataTable dtblResources = new DataTable();
            try
            {
                string[] strarrResourceId = new string[6];
                strarrResourceId[0] = "RES_LBL_TEAMSITE";
                strarrResourceId[1] = "RES_LBL_MAIL";
                strarrResourceId[2] = "RES_LBL_CALENDARTITLE";
                strarrResourceId[3] = "RES_LBL_TASKS";
                strarrResourceId[4] = "RES_LBL_FORUM";
                strarrResourceId[5] = "RES_LBL_NEWS";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblModuleName.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lnkMail.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lnkCalendar.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lnkTasks.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lnkForum.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lnkNews.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                strBackFillMail = "../Images/BackFill.png";
                strBackFillCalendar = "../Images/BackFill.png";
                strBackFillTasks = "../Images/BackFill.png";
                strBackFillForum = "../Images/BackFill.png";
                strBackFillNews = "../Images/BackFill.png";
                pnlNews.Visible = false;
                if (hinhDisplayFlag.Value.Trim() == "Mail" || hinhDisplayFlag.Value.Trim() == string.Empty)
                {
                    PageSelected = "Mail";
                    lblModuleName.Text = lblModuleName.Text +" - " + dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    strBackFillMail = "../Images/BackFillSel.png";
                }
                else if (hinhDisplayFlag.Value.Trim() == "Calendar")
                {
                    PageSelected = "Calendar";
                    lblModuleName.Text = lblModuleName.Text + " - " + dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    strBackFillCalendar = "../Images/BackFillSel.png";
                }
                else if (hinhDisplayFlag.Value.Trim() == "Tasks")
                {
                    PageSelected = "Tasks";
                    lblModuleName.Text = lblModuleName.Text + " - " + dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    strBackFillTasks = "../Images/BackFillSel.png";
                }
                else if (hinhDisplayFlag.Value.Trim() == "Forum")
                {
                    PageSelected = "Forum";
                    lblModuleName.Text = lblModuleName.Text + " - " + dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    strBackFillForum = "../Images/BackFillSel.png";
                }
                else if (hinhDisplayFlag.Value.Trim() == "News")
                {
                    pnlNews.Visible = true;
                    PageSelected = "News";
                    lblModuleName.Text = lblModuleName.Text + " - " + dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    strBackFillNews = "../Images/BackFillSel.png";
                    string[] strarrNewsResourceId = { "RES_LNK_PUBLISHEDNEWS", "RES_LNK_MYDRAFTARTICLES", "RES_LNK_CREATEARTICLE", "RES_LNK_REVIEWANDPUBLISH" };
                    dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                    lnkPublishedNews.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    lnkMyDraftArticles.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lnkCreateArticle.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lnkReviewandPublish.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                }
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

    }
}