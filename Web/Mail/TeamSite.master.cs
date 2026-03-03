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
        public string strTeamSitePermission = string.Empty;
        public string strCreateNewsPermission = string.Empty;
        public string strPublishNewsPermission = string.Empty;
        public string strEditNewsPermission = string.Empty;
        public string strDeleteNewsPermission = string.Empty;
        public string strViewForumsPermission = string.Empty;
        public string strCreateForumsPermission = string.Empty;
        public string strDeleteForumsPermission = string.Empty;
        public string strCreateAppointmentPermission = string.Empty;
        public string strCreateTaskPermission = string.Empty;
        public string datevalue = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            bool blnChecked = true;
            try
            {
                datevalue = String.Format("{0:MM/dd/yyyy}", DateTime.Now.Date);
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                if (Request["PageSelected"] != null)
                    hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                hinhCurrMenu.Value = hinhDisplayFlag.Value;
                if (Convert.ToString(ViewState["strTeamSitePermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strTeamSitePermission = ViewState["strTeamSitePermission"].ToString();
                    strCreateNewsPermission = ViewState["strCreateNewsPermission"].ToString();
                    strPublishNewsPermission = ViewState["strPublishNewsPermission"].ToString();
                    strEditNewsPermission = ViewState["strEditNewsPermission"].ToString();
                    strDeleteNewsPermission = ViewState["strDeleteNewsPermission"].ToString();
                    strViewForumsPermission = ViewState["strViewForumsPermission"].ToString();
                    strCreateForumsPermission = ViewState["strCreateForumsPermission"].ToString();
                    strDeleteForumsPermission = ViewState["strDeleteForumsPermission"].ToString();
                    strCreateAppointmentPermission = ViewState["strCreateAppointmentPermission"].ToString();
                    strCreateTaskPermission = ViewState["strCreateTaskPermission"].ToString();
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
        Function Name : ShowFolders
        Description : This Method is used to show folders
        Author : GOWRISHANKAR S
        Arguments : pstrType
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ShowMailFolders(string pstrType)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                if (pstrType == "Mail")
                {
                    //rptMailFolder.DataSource = objDBHelper.FillDataTable("SELECT FOLDERID, FOLDERNAME FROM FOLDERS WHERE LOGINID = '" + strLoginID + "' AND ISDELETED = '0'");
                    //rptMailFolder.DataBind();
                }
                if (pstrType == "Tasks")
                {
                    //rptTasksFolder.DataSource = objDBHelper.FillDataTable("SELECT ChecklistID, CHECKLISTNAME FROM CHECKLISTMASTER WHERE LOGINID = '" + strLoginID + "' AND ISDELETED = '0' AND CHECKLISTID > '2'");
                    //rptTasksFolder.DataBind();
                }
            }
            catch (Exception ExUpdateControls)
            {
                AccLogHandler.LogException(strTrialName, ExUpdateControls);
            }
            finally
            {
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
                if(Convert.ToString(Session["RoleID"])!=string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                ldtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "1100,1200,1201,1202,1203,1302,1303,1400,1500");
                if (ldtblRole.Rows.Count > 0)
                {
                    strTeamSitePermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                    strCreateNewsPermission = ldtblRole.Rows[1]["PERMISSION"].ToString();
                    strPublishNewsPermission = ldtblRole.Rows[2]["PERMISSION"].ToString();
                    strEditNewsPermission = ldtblRole.Rows[3]["PERMISSION"].ToString();
                    strDeleteNewsPermission = ldtblRole.Rows[4]["PERMISSION"].ToString();
                    //strViewForumsPermission = ldtblRole.Rows[5]["PERMISSION"].ToString();
                    strCreateForumsPermission = ldtblRole.Rows[5]["PERMISSION"].ToString();
                    strDeleteForumsPermission = ldtblRole.Rows[6]["PERMISSION"].ToString();
                    strCreateAppointmentPermission = ldtblRole.Rows[7]["PERMISSION"].ToString();
                    strCreateTaskPermission = ldtblRole.Rows[8]["PERMISSION"].ToString();
                    ViewState["strTeamSitePermission"] = strTeamSitePermission;
                    ViewState["strCreateNewsPermission"] = strCreateNewsPermission;
                    ViewState["strPublishNewsPermission"] = strPublishNewsPermission;
                    ViewState["strEditNewsPermission"] = strEditNewsPermission;
                    ViewState["strDeleteNewsPermission"] = strDeleteNewsPermission;
                    ViewState["strViewForumsPermission"] = strViewForumsPermission;
                    ViewState["strCreateForumsPermission"] = strCreateForumsPermission;
                    ViewState["strDeleteForumsPermission"] = strDeleteForumsPermission;
                    ViewState["strCreateAppointmentPermission"] = strCreateAppointmentPermission;
                    ViewState["strCreateTaskPermission"] = strCreateTaskPermission;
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
            string strBackFill = "selectedlist-bg";
            string lstrMenuItem = string.Empty;
            string lstrCalMenuItem = string.Empty;
            if (Request["MenuItem"] != null)
                lstrMenuItem = Convert.ToString(Request["MenuItem"]);
            if (Request["CalMenuItem"] != null)
                lstrCalMenuItem = Convert.ToString(Request["CalMenuItem"]);

            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[6];
                strarrResourceId[0] = "RES_LBL_TEAMSITE";
                strarrResourceId[1] = "RES_LBL_MAIL";
                strarrResourceId[2] = "RES_LBL_CALENDARTITLE";
                strarrResourceId[3] = "RES_LBL_TASKS";
                strarrResourceId[4] = "RES_LBL_FORUM";
                strarrResourceId[5] = "RES_LBL_NEWS";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lnkMail.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lnkCalendar.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lnkTasks.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lnkForum.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lnkNews.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                pnlMail.Visible = false;
                pnlTasks.Visible = false;
                pnlNews.Visible = false;
                pnlCalendar.Visible = false;
                pnlForum.Visible = false;
                if (hinhDisplayFlag.Value.Trim() == "Mail" || hinhDisplayFlag.Value.Trim() == string.Empty)
                {
                    pnlMail.Visible = true;
                    PageSelected = "Mail";
                    strBackFillMail = strBackFill;
                    ShowMailFolders("Mail");
                    string[] strarrMailResourceId = { "RES_LBL_INBOX", "RES_LBL_SENTITEMS", "RES_LBL_DELETEDITEMS", "RES_LNK_GROUPLISTS", "RES_LNK_MANAGEFOLDER" };
                    dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrMailResourceId);
                    //lnkInBox.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    //lnkSentItems.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    //lnkDeletedItems.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    //lnkGroupList.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    //lnkManageFolder.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                }
                else if (hinhDisplayFlag.Value.Trim() == "Calendar")
                {
                    pnlCalendar.Visible = true;
                    PageSelected = "Calendar";
                    strBackFillCalendar = strBackFill;
                    string[] strarrCalendarResourceId = new string[11];
                    strarrCalendarResourceId[0] = "RES_BTN_DAY";
                    strarrCalendarResourceId[1] = "RES_BTN_WEEK";
                    strarrCalendarResourceId[2] = "RES_BTN_MONTH";
                    strarrCalendarResourceId[3] = "RES_BTN_YEAR";
                    strarrCalendarResourceId[4] = "RES_LBL_TODAYIS";
                    strarrCalendarResourceId[5] = "RES_LNK_NEWAPPOINTMENT";
                    strarrCalendarResourceId[6] = "RES_LNK_TODAYSCALENDAR";
                    strarrCalendarResourceId[7] = "RES_LNK_INVITEDMEETINGS";
                    strarrCalendarResourceId[8] = "RES_LNK_TAKSDUETODAY";
                    strarrCalendarResourceId[9] = "RES_LBL_VIEW";
                    strarrCalendarResourceId[10] = "RES_LNK_TAKSDUETODAY";
                    dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrCalendarResourceId);
                    //cmdDay.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    //cmdWeek.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    //cmdMonth.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    //cmdYear.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    //lnkCreateAppointment.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    //lnkTodaysCalendar.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    //lnkInvitedMeetings.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    //lnkTaskdueToday.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    lblCalnedarView.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    radCreateAppointment.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    radInvitedMeetings.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    radTaskDueToday.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                    radDay.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    radWeek.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    radMonth.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    radYear.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    if (lstrCalMenuItem == "CreateApp")
                        radCreateAppointment.Checked = true;
                    if (lstrCalMenuItem == "InviteMeetings")
                        radInvitedMeetings.Checked = true;
                    if (lstrCalMenuItem == "Day")
                        radDay.Checked = true;
                    if (lstrCalMenuItem == "Week")
                        radWeek.Checked = true;
                    if (lstrCalMenuItem == "Month")
                        radMonth.Checked = true;
                    if (lstrCalMenuItem == "Year")
                        radYear.Checked = true;
                }
                else if (hinhDisplayFlag.Value.Trim() == "Tasks")
                {
                    pnlTasks.Visible = true;
                    PageSelected = "Tasks";
                    strBackFillTasks = strBackFill;
                    ShowMailFolders("Tasks");
                    string[] strarrMailResourceId = { "RES_LNK_ASSIGNTASK", "RES_LBL_TASKINBOX", "RES_LBL_SENTTASKS", "RES_LNK_DUETODAY", "RES_LNK_OVERDUE", "RES_LNK_MANAGEFOLDER" };
                    dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrMailResourceId);
                    //lnkAssignTask.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    //lnkTasksInBox.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    //lnkTasksSentItems.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    //lnkDueToday.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    //lnkOverDue.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    //lnkTasksManageFolder.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                }
                else if (hinhDisplayFlag.Value.Trim() == "Forum")
                {
                    pnlForum.Visible = true;
                    PageSelected = "Forum";
                    strBackFillForum = strBackFill;
                    string[] strarrMailResourceId = { "RES_LBL_ALL", "RES_LBL_PUBLIC", "RES_LBL_PRIVATE", "RES_LBL_TYPE"};
                    dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrMailResourceId);
                    //chlType.Items[0].Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    //chlType.Items[1].Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    //chlType.Items[2].Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    //lblType.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                }
                else if (hinhDisplayFlag.Value.Trim() == "News")
                {
                    pnlNews.Visible = true;
                    PageSelected = "News";
                    strBackFillNews = strBackFill;
                    string[] strarrNewsResourceId = { "RES_LNK_PUBLISHEDNEWS", "RES_LNK_MYDRAFTARTICLES", "RES_LNK_CREATEARTICLE", "RES_LNK_REVIEWANDPUBLISH", "RES_LBL_VIEW" };
                    dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrNewsResourceId);
                    //lnkPublishedNews.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    //lnkMyDraftArticles.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    //lnkCreateArticle.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    //lnkReviewandPublish.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    //if (!IsPostBack)
                    //{
                    //    ListItem liPublishedNews = new ListItem(dtblResources.Rows[0]["RESOURCEVALUE"].ToString(), "PublishedNews");
                    //    ListItem liMyDraftArticles = new ListItem(dtblResources.Rows[1]["RESOURCEVALUE"].ToString(), "MyDraftArticles");
                    //    ListItem liCreateArticle = new ListItem(dtblResources.Rows[2]["RESOURCEVALUE"].ToString(), "CreateArticle");
                    //    ListItem liReviewandPublish = new ListItem(dtblResources.Rows[3]["RESOURCEVALUE"].ToString(), "ReviewandPublish");
                    //    cboNewsMenu.Items.Clear();
                    //    cboNewsMenu.Items.Add(liPublishedNews);
                    //    if (strEditNewsPermission == "1")
                    //        cboNewsMenu.Items.Add(liMyDraftArticles);
                    //    if (strCreateNewsPermission == "1")
                    //        cboNewsMenu.Items.Add(liCreateArticle);
                    //    if (strPublishNewsPermission == "1")
                    //        cboNewsMenu.Items.Add(liReviewandPublish);
                    //    if (Request["MenuItem"] != null)
                    //        cboNewsMenu.SelectedValue = Convert.ToString(Request["MenuItem"]);
                    //}
                    radPublishedNews.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    radReviewandPublish.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    radMyDraftArticles.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblView.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    if (lstrMenuItem == "PublishedNews")
                        radPublishedNews.Checked = true;
                    if (lstrMenuItem == "ReviewandPublish")
                        radReviewandPublish.Checked = true;
                    if (lstrMenuItem == "MyDraftArticles")
                        radMyDraftArticles.Checked = true;
                }
                if (strTeamSitePermission == "0")
                    pnlMail.Visible = false;
                if (strCreateForumsPermission == "0")
                    pnlForum.Visible = false;
                if (strCreateTaskPermission == "0")
                    pnlTasks.Visible = false;
                if (strEditNewsPermission == "0")
                    pnlNews.Visible = false;
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName,ExLocalization);
            }
            finally
            {
            }
        }

        protected void rptMailFolder_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            try
            {
                if (e.Item.ItemType != ListItemType.Header && e.Item.ItemType != ListItemType.Footer)
                {

                    HyperLink lnkFolder = (HyperLink)e.Item.FindControl("lnkFolder");
                    lnkFolder.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "FOLDERNAME"));
                    lnkFolder.NavigateUrl = "FolderDetails.aspx?PageSelected=Mail&FromFolderId=" + Convert.ToString(DataBinder.Eval(e.Item.DataItem, "FOLDERID")); 
                }
            }
            catch (Exception ExrptPrivilegeItemDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExrptPrivilegeItemDataBound);
            }
            finally
            {
            }
        }

        protected void rptTasksFolder_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            try
            {
                if (e.Item.ItemType != ListItemType.Header && e.Item.ItemType != ListItemType.Footer)
                {
                    HyperLink lnkTasksFolder = (HyperLink)e.Item.FindControl("lnkTasksFolder");
                    lnkTasksFolder.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "CHECKLISTNAME"));
                    lnkTasksFolder.NavigateUrl = "~/Tasks/Checklistdetails.aspx?PageSelected=Tasks&FOLDERTYPE=1&CHECKLISTID=" + Convert.ToString(DataBinder.Eval(e.Item.DataItem, "ChecklistID"));
                }
            }
            catch (Exception ExrptPrivilegeItemDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExrptPrivilegeItemDataBound);
            }
            finally
            {
            }
        }

        protected void chlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SetFilterStatus();                
            }
            catch (Exception ExUserStatus)
            {
                AccLogHandler.LogException(strTrialName, ExUserStatus);
            }
            Server.Transfer("TopicList.aspx?PageSelected=Forum&SearchStatus=-1000&SearchValue=" + Convert.ToString(ViewState["Selected"]));
        }
        private void SetFilterStatus()
        {
            string strStatus = string.Empty;
            try
            {

                //#region "Last Selected Item"
                //string value = string.Empty;
                //string result = Request.Form["__EVENTTARGET"];
                //string[] checkedBox = result.Split('$'); ;
                //int index = int.Parse(checkedBox[checkedBox.Length - 1]);
                //if (chlType.Items[index].Selected)
                //{
                //    value = chlType.Items[index].Value;
                //}
                //#endregion "Last Selected Item"
                //if (value == "ALL")
                //{
                //    chlType.Items[1].Selected = false;
                //    chlType.Items[2].Selected = false;                    
                //    strStatus = "ALL";
                //}
                //if (chlType.Items[1].Selected)
                //    strStatus = "'F',";
                //if (chlType.Items[2].Selected)
                //    strStatus = strStatus + "'T',";                
                //strStatus = strStatus.TrimEnd(',');
                //if (strStatus == "F,T" || strStatus == string.Empty)
                //{
                //    strStatus = "ALL";
                //    chlType.Items[0].Selected = true;
                //    chlType.Items[1].Selected = false;
                //    chlType.Items[2].Selected = false;                   
                //}
                //else
                //{
                //    chlType.Items[0].Selected = false;
                //}
                //ViewState["Selected"] = strStatus;
                //Session["Selected"] = strStatus;
            }
            catch (Exception ExSetFilterStatus)
            {
                AccLogHandler.LogException(strTrialName, ExSetFilterStatus);
            }
        }

        protected void radPublishedNews_CheckedChanged(object sender, EventArgs e)
        {
            if(radPublishedNews.Checked)
                Response.Redirect("~/News/PublishedNewsList.aspx?PageSelected=News&MenuItem=PublishedNews");
        }

        protected void radReviewandPublish_CheckedChanged(object sender, EventArgs e)
        {
            if(radReviewandPublish.Checked)
                Response.Redirect("~/News/ReviewNewsList.aspx?PageSelected=News&MenuItem=ReviewandPublish");
        }

        protected void radMyDraftArticles_CheckedChanged(object sender, EventArgs e)
        {
            if(radMyDraftArticles.Checked)
                Response.Redirect("~/News/MyDraftNewsList.aspx?PageSelected=News&MenuItem=MyDraftArticles");
        }

        protected void radCreateAppointment_CheckedChanged(object sender, EventArgs e)
        {
            Response.Redirect("~/Calendar/NewMeeting.aspx?PageSelected=Calendar&Mode=N&CalMenuItem=CreateApp");
        }

        protected void radInvitedMeetings_CheckedChanged(object sender, EventArgs e)
        {
            Response.Redirect("~/Calendar/InvitedMeetings.aspx?PageSelected=Calendar&CalMenuItem=InviteMeetings");
        }

        protected void radDay_CheckedChanged(object sender, EventArgs e)
        {
            Response.Redirect("DayEvents.aspx?PageSelected=Calendar&CalMenuItem=Day&date=" + datevalue);
        }

        protected void radWeek_CheckedChanged(object sender, EventArgs e)
        {
            Response.Redirect("WeeklyEvents.aspx?PageSelected=Calendar&CalMenuItem=Week&CURRENTDATE=" + datevalue);
        }

        protected void radMonth_CheckedChanged(object sender, EventArgs e)
        {
            Response.Redirect("CalendarMonth.aspx?PageSelected=Calendar&CalMenuItem=Month&format=m&controlfrom=month&date=" + datevalue);
        }

        protected void radYear_CheckedChanged(object sender, EventArgs e)
        {
            Response.Redirect("CalendarYear.aspx?PageSelected=Calendar&CalMenuItem=Year&format=y&TRANID=GW112&controlfrom=year&date=" + datevalue);
        }

        protected void radTaskDueToday_CheckedChanged(object sender, EventArgs e)
        {
            Response.Redirect("~/Tasks/Checklistdetails.aspx?PageSelected=Tasks&CHECKLISTID=1&FOLDERTYPE=0");
        }

        //protected void cboNewsMenu_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    string lstrSelectedNewsMenu = cboNewsMenu.SelectedValue.Trim();
        //    if (lstrSelectedNewsMenu == "PublishedNews")
        //    {
        //        Response.Redirect("~/News/PublishedNewsList.aspx?PageSelected=News&MenuItem=PublishedNews");
        //    }
        //    if (lstrSelectedNewsMenu == "MyDraftArticles")
        //    {
        //        Response.Redirect("~/News/MyDraftNewsList.aspx?PageSelected=News&MenuItem=MyDraftArticles");
        //    }
        //    if (lstrSelectedNewsMenu == "CreateArticle")
        //    {
        //        Response.Redirect("~/News/CreateNews.aspx?PageSelected=News&MenuItem=CreateArticle");
        //    }
        //    if (lstrSelectedNewsMenu == "ReviewandPublish")
        //    {
        //        Response.Redirect("~/News/ReviewNewsList.aspx?PageSelected=News&MenuItem=ReviewandPublish");
        //    }
        //}
    }
}