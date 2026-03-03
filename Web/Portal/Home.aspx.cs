/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Portal
File Name : Home.aspx.cs
Type : User Interface
Description : This class is used to display the Home Page based on user privileges
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 1.0
Created on : 09-Sep-2012
Last Modified on : 21-Nov-2013
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         09-Sep-2012     Trianz          Initial version     
1.1         09-Aug-2018     PY              CR2151
-------------------------------------------------------------------------------------------------------------------------------
 */

using Acceliant.CoreLibrary;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace Acceliant.Portal
{
    public partial class Home : System.Web.UI.Page
    {
        public string strColor = string.Empty;
        public string strMessagesBackColor = string.Empty;
        public string strNewsBackColor = string.Empty;
        public string strCalendarBackColor = string.Empty;
        public string strForumBackColor = string.Empty;
        public string strTasksBackColor = string.Empty;
        public string strVisitReminderBackColor = string.Empty;
        public string strVisitReminderPermission = string.Empty;
        public string strTeamSitePermission = string.Empty;
        public string strPrintPermission = string.Empty;
        public string strQueryChartsData = string.Empty;
        public string strSitePieChartsData = string.Empty;
        public string strSubjectEDCChartsData = string.Empty;
        public string strSubjectPaperChartsData = string.Empty;
        public string strTrialEDCStatus = string.Empty;
        public string strTrialPaperStatus = string.Empty;
        //
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strLanguage = string.Empty;
        string strTranID = string.Empty;
        // For Subjects Chart
        string strSubjectScreening = string.Empty;
        string strSubjectScreeningFailure = string.Empty;
        string strSubjectEnrolled = string.Empty;
        string strSubjectCompleted = string.Empty;
        string strSubjectSignatureRequired = string.Empty;
        string strSubjectSigned = string.Empty;
        string strSubjectVisitReminder = string.Empty;
        public string strClientID = string.Empty;
        int intTodaysAppointments = 0;
        int intMeetingInvitation = 0;
        int intUnreadMessagesCount = 0;

        DataTable dtblEDCSubjectStatus = new DataTable();
        DataTable dtblPaperSubjectStatus = new DataTable();
        DataTable dtblQueryStatus = null;
        DataTable dtblSiteStatus = null;


        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        int intRoleId = 0;
        string strTimeZone = string.Empty;
        public string strTrialType = string.Empty;
        public string strUserType = string.Empty;
        string strFromDocs = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 5;
        int intChecked = 0;
        int intTotalRecords = 0;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);

        protected void Page_Load(object sender, EventArgs e)
        {
            string strSearchValue = string.Empty;
            strColor = Convert.ToString(Session["COLOR"]);
            GlobalizationManager objGlobalization = null;
            try
            {
                strClientID = Convert.ToString(Session["ClientID"]);
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strUserType = Session["UserType"].ToString();
                strFromDocs = Convert.ToString(Request.QueryString["FromDocs"]);
                GetPermissions();
                if (strFromDocs == "1")
                {
                    string strMessage = string.Empty;
                    string strDesc = string.Empty;
                    objGlobalization = new GlobalizationManager();
                    strMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_NOPERMISSIONTOVIEWDOCS", ref strDesc);
                    MessageBox.Show(strMessage);
                }
                if (Convert.ToString(Session["TranId"]) != null)
                    strTranID = Session["TranId"].ToString().Trim();
                else
                    strTranID = Request.QueryString["TRANID"].ToString();
                Localization();
                LoadHomePage();
                DelMethodWithParam delParam = new DelMethodWithParam(GetSiteList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    ViewState["SortExpression"] = "SITEIDENTIFIER ASC";
                    dbgSiteList.Attributes["SortExpression"] = "SITEIDENTIFIER ASC,";
                    GetSiteList(1);
                }
                GetDataFromConfig();


            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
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
            int intRoleId = 0;
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(intRoleId, strClientID, "2800,2801,1100"))
                {
                    if (ldtblRole.Rows.Count > 0)
                    {
                        strVisitReminderPermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        strPrintPermission = ldtblRole.Rows[1]["PERMISSION"].ToString();
                        strTeamSitePermission = ldtblRole.Rows[2]["PERMISSION"].ToString();
                        ViewState["strVisitReminderPermission"] = strVisitReminderPermission;
                        ViewState["strPrintPermission"] = strPrintPermission;
                        ViewState["strTeamSitePermission"] = strTeamSitePermission;
                    }
                }

            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
        }
        protected void lkbMessages_Click(object sender, EventArgs e)
        {
            strMessagesBackColor = "selectedlist-bg";
            Server.Transfer("~/Mail/Folderdetails.aspx?PageSelected=Mail&fromFolderID=1");
        }

        protected void lkbNews_Click(object sender, EventArgs e)
        {
            strNewsBackColor = "selectedlist-bg";
            Server.Transfer("~/News/PublishedNewsList.aspx?PageSelected=News&MenuItem=PublishedNews");
        }

        protected void lkbCalendar_Click(object sender, EventArgs e)
        {
            strCalendarBackColor = "selectedlist-bg";
            Server.Transfer("~/Calendar/InvitedMeetings.aspx?PageSelected=Calendar&CalMenuItem=InviteMeetings");
        }

        protected void lkbForum_Click(object sender, EventArgs e)
        {
            strForumBackColor = "selectedlist-bg";
            Server.Transfer("~/Forum/TopicList.aspx?PageSelected=Forum");
        }

        protected void lkbTasks_Click(object sender, EventArgs e)
        {
            strTasksBackColor = "selectedlist-bg";
            Server.Transfer("~/Tasks/Checklistdetails.aspx?PageSelected=Tasks&CHECKLISTID=1&FOLDERTYPE=0");
        }

        protected void lkbVisitReminder_Click(object sender, EventArgs e)
        {
            strVisitReminderBackColor = "selectedlist-bg";
            Server.Transfer("VisitReminderList.aspx?PageSelected=Normal&Module=VisitReminder");
        }
        #region  Loding Home Page
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : LoadHomePage
        Description   : Method is used to load Home page
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void LoadHomePage()
        {
            string strUserTime = Convert.ToString(Session["TimeDiffGMT"]);
            try
            {
                GetUserPreferences();
                GetTrialType();
                SetPrivilege();
                GetPersonalizedSummaryForCalendar(strLoginID, strTrialName, strUserTime);
                GetPersonalizedSummaryForMail(strLoginID, strTrialName, strUserTime);
                GetPersonalizedSummaryForNews(strLoginID, strTrialName, strUserTime);
                GetPersonalizedSummaryForForum(strLoginID, strTrialName, strUserTime);
                GetPersonalizedSummaryForTasks(strLoginID, strTrialName, strUserTime);
                GetPersonalizedSummaryForSubjectStatus(strTrialName, "P");
                GetSiteStatus(strTrialName);
                LoadAllCharts();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion

        #region Get the Trial Type
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetTrialType
        Description   : Method is used to get the trial type
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetTrialType()
        {
            int intTrialID = -1;
            CTAdmin objCTAdmin = null;
            try
            {
                objCTAdmin = new CTAdmin();
                intTrialID = objCTAdmin.GetTrialID(strTrialName);
                objCTAdmin.GetTrialType(strTrialName, ref strTrialEDCStatus, ref strTrialPaperStatus);
            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException(strTrialName, exTrialID);
            }
            finally
            {
                if (objCTAdmin != null)
                {
                    objCTAdmin = null;
                }
            }
        }
        #endregion

        #region Loading Charts
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : LoadAllCharts
        Description   : Method is used to load all the charts in Home page
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void LoadAllCharts()
        {
            if (Convert.ToString(Session["RoleID"]) != string.Empty)
                intRoleId = Convert.ToInt32(Session["RoleID"]);
            DataTable dtblViewPrivilege = null;
            Role objCommonRole = null;
            try
            {

                objCommonRole = new Role();
                CoreLibrary.Role _objCommonRole = new CoreLibrary.Role();
                dtblViewPrivilege = _objCommonRole.GetPrivilege(strTrialName, intRoleId, "2000,2100,3000,60102,60104,60106");

                #region Charts-Subjects

                if (dtblViewPrivilege.Rows[1]["PERMISSION"].ToString() == "1")
                {
                    //Subjects Paper

                    string lstrJsonHeaderPaper = string.Empty;
                    string lstrJsonValuesPaper = string.Empty;

                    string[] lstrarrChartPaperHeader = { Convert.ToString(strSubjectEnrolled), Convert.ToString(strSubjectCompleted) };
                    string[] lstrarrChartPaperValues = { Convert.ToString(dtblPaperSubjectStatus.Rows[0]["Enrolled"]), Convert.ToString(dtblPaperSubjectStatus.Rows[0]["Completed"]) };
                    lstrJsonHeaderPaper = new JavaScriptSerializer().Serialize(lstrarrChartPaperHeader);
                    lstrJsonValuesPaper = new JavaScriptSerializer().Serialize(lstrarrChartPaperValues);
                    hdnFldPatientPaper.Value = lstrJsonHeaderPaper + '|' + lstrJsonValuesPaper;
                }
                else
                {
                    //pnlEDC.Visible = false;
                    pnlPaper.Visible = false;
                }
                #endregion Charts-Subjects

                #region Charts-Sites
                if (dtblViewPrivilege.Rows[2]["PERMISSION"].ToString() == "1")
                {
                    string[] lstrarrChartSitesHeader = new string[4];
                    string[] lstrarrChartSitesValues = new string[4];
                    string lstrJsonHeaderSites = string.Empty;
                    string lstrJsonValuesSites = string.Empty;

                    lstrarrChartSitesHeader[0] = Convert.ToString(ViewState["ACTIVE"]);
                    lstrarrChartSitesValues[0] = Convert.ToString(dtblSiteStatus.Rows[0]["ACTIVE"]);

                    lstrarrChartSitesHeader[1] = Convert.ToString(ViewState["ENROLLMENTCLOSED"]);
                    lstrarrChartSitesValues[1] = Convert.ToString(dtblSiteStatus.Rows[0]["ENROLLMENTCLOSED"]);

                    lstrarrChartSitesHeader[2] = Convert.ToString(ViewState["SITECLOSED"]);
                    lstrarrChartSitesValues[2] = Convert.ToString(dtblSiteStatus.Rows[0]["SITECLOSED"]);

                    lstrarrChartSitesHeader[3] = Convert.ToString(ViewState["OPEN"]);
                    lstrarrChartSitesValues[3] = Convert.ToString(dtblSiteStatus.Rows[0]["SITEOPEN"]);

                    lstrJsonHeaderSites = new JavaScriptSerializer().Serialize(lstrarrChartSitesHeader);
                    lstrJsonValuesSites = new JavaScriptSerializer().Serialize(lstrarrChartSitesValues);
                    hdnFldSites.Value = lstrJsonHeaderSites + '|' + lstrJsonValuesSites;
                }
                else
                {
                    pnlSite.Visible = false;
                }
                #endregion Charts-Sites

                if (dtblViewPrivilege.Rows[0]["PERMISSION"].ToString() == "1")
                {
                    pnlQuerySitewiseChart.Visible = true;
                    GetChartDetailsForQueriesBySite();
                }
                else
                    pnlQuerySitewiseChart.Visible = false;

                if (dtblViewPrivilege.Rows[1]["PERMISSION"].ToString() == "1")
                {
                    pnlEDCSitewiseChart.Visible = true;
                    GetChartDetailsForEDCBySite();
                }
                else
                    pnlEDCSitewiseChart.Visible = false;
                if (dtblViewPrivilege.Rows[3]["PERMISSION"].ToString() == "1" ||
                    dtblViewPrivilege.Rows[4]["PERMISSION"].ToString() == "1" ||
                    dtblViewPrivilege.Rows[5]["PERMISSION"].ToString() == "1")
                {
                    pnlIPMSitewiseChart.Visible = true;
                    GetChartDetailsForIPMBySite();
                }
                else
                    pnlIPMSitewiseChart.Visible = false;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion

        #region SetPrivilege
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : SetPrivilege
        Description   : Method is used to set the Privilege
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void SetPrivilege()
        {
            //pnlEDC.Visible = false;
            pnlPaper.Visible = false;
            if (hinhQueries.Value != "Show")
            {
                //   pnlQuery.Visible = false;
                pnlQuerySitewise.Visible = false;
            }
            if (hinhSiteStatus.Value != "Show")
                pnlSite.Visible = false;
            if (hinhSubjectsEDC.Value != "Show")
            {
                //   pnlEDC.Visible = false;
                pnlPaper.Visible = false;
                pnlEDCSitewise.Visible = false;
            }
            else
            {
                if (strTrialPaperStatus == "PAPER")
                {
                    pnlPaper.Visible = true;
                }
                if (strTrialEDCStatus == "EDC")
                {
                    //     pnlEDC.Visible = true;
                    pnlEDCSitewise.Visible = true;
                }
            }
            if (hinhIPMInventory.Value != "Show")
                pnlIPMSitewise.Visible = false;
        }
        #endregion

        #region Localization
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : Method is used to get the localized string for globalization
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblReourceList = null;
            try
            {
                string[] arrstrResourceLabel = {"RES_LNK_CHANGEPASSWORD",   
                                                "RES_LNK_PREFERENCES",      
                                                // Queries
                                                "RES_LNK_QUERIESTOREVIEW",  
                                                "RES_LNK_QUERIESTOANSWER",  
                                                "RES_LNK_QUERIESTOAPPROVE", 
                                                "RES_LNK_QUERIESTOCOMMIT",  
                                                "RES_LNK_QUERIESTOPRINT",   
                                                "RES_LNK_QUERIESTOQC",      
                                                // Subjects
                                                "RES_LBL_SCREENING",       
                                                "RES_LBL_SCREENFAILURE",    
                                                "RES_LBL_ENROLLED",             
                                                "RES_LBL_COMPLETED",    
                                                "RES_LBL_SIGNATUREREQUIRED",        
                                                "RES_LBL_SIGNED",               
                                                "RES_LBL_FORUM",                    
                                                "RES_LBL_NEWS",                    
                                                "RES_LBL_MSGS",                    
                                                "RES_LNK_VISITREMINDER",           
                                                "RES_LBL_DASHBOARDVIEW",            
                                                "RES_LBL_SITESTATUS",              
                                                "RES_LBL_PATIENTSUMMARYEDC",        
                                                "RES_LBL_QUERYSTATUS",            
                                                "RES_LBL_CALENDARTITLE",            
                                                "RES_LNK_FORMSTOBESIGNED",          
                                                "RES_LBL_TOTALNOSITES",             
                                                "RES_LBL_TOTALNOSUBJECTS",          
                                                // Theme
                                                "RES_LBL_COLORTHEMES",              
                                                "RES_LBL_THEMES",                   
                                                "RES_LBL_PRIMARYCOLOR",             
                                                "RES_LBL_SELECT",                   
                                                "RES_LBL_RESET",                    
                                                "RES_LBL_GREEN",                    
                                                "RES_LBL_PURPLE",                   
                                                "RES_LBL_PATIENTSUMMARYPAPER",
                                                "RES_LBL_NOSUBJECTS",
                                                "RES_LBL_NOOFQUERIES",
                                                "RES_LBL_TOTALNOQUERIES",
                                                "RES_LBL_ENROLLMENTCLOSED",
                                                "RES_LBL_SITECLOSED",
                                                "RES_LBL_OPEN",
                                                "RES_LBL_ACTIVE", 
                                                "RES_LBL_TASKS",
                                                "RES_LBL_RPTSITEIDENTIFIER",
                                                "RES_LBL_SITELISTSITESFOUND",
                                                "RES_LBL_SEARCHCRITERIANOTFOUND",
                                                "RES_LBL_FILTER", 
                                                "RES_LBL_RESET",
                                                "RES_LBL_WILDCHARSEARCHFORSITEIDS"
                                              };
                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    //  lnkChangePassword.Text = dtblReourceList.Rows[0][1].ToString();
                    //lnkPreferences.Text = dtblReourceList.Rows[1][1].ToString();
                    ViewState["QUERIESTOREVIEW"] = dtblReourceList.Rows[2][1].ToString();
                    ViewState["QUERIESTOANSWER"] = dtblReourceList.Rows[3][1].ToString();
                    ViewState["QUERIESTOAPPROVE"] = dtblReourceList.Rows[4][1].ToString();
                    ViewState["QUERIESTOCOMMIT"] = dtblReourceList.Rows[5][1].ToString();
                    ViewState["QUERIESTOPRINT"] = dtblReourceList.Rows[6][1].ToString();
                    ViewState["QUERIESTOQC"] = dtblReourceList.Rows[7][1].ToString();
                    strSubjectScreening = dtblReourceList.Rows[8][1].ToString();
                    strSubjectScreeningFailure = dtblReourceList.Rows[9][1].ToString();
                    strSubjectEnrolled = dtblReourceList.Rows[10][1].ToString();
                    strSubjectCompleted = dtblReourceList.Rows[11][1].ToString();
                    strSubjectSignatureRequired = dtblReourceList.Rows[12][1].ToString();
                    strSubjectSigned = dtblReourceList.Rows[13][1].ToString();
                    ViewState["FORUMCOUNT"] = dtblReourceList.Rows[14][1].ToString();
                    ViewState["NEWSCOUNT"] = dtblReourceList.Rows[15][1].ToString();
                    ViewState["MESSAGESCOUNT"] = dtblReourceList.Rows[16][1].ToString();
                    ViewState["VISITREMINDER"] = dtblReourceList.Rows[17][1].ToString();
                    strSubjectVisitReminder = dtblReourceList.Rows[17][1].ToString();
                    lblPageHeading.Text = dtblReourceList.Rows[18][1].ToString();
                    lblSiteStatus.Text = dtblReourceList.Rows[19][1].ToString();
                    // lblPatientSummary.Text = dtblReourceList.Rows[20][1].ToString();
                    //  lblQueries.Text = dtblReourceList.Rows[21][1].ToString();
                    ViewState["CALENDARCOUNT"] = dtblReourceList.Rows[22][1].ToString();
                    ViewState["TOTALSITECOUNT"] = dtblReourceList.Rows[24][1].ToString();
                    ViewState["TOTALNOSUBJECTS"] = dtblReourceList.Rows[25][1].ToString();
                    lblPatientSummaryPaper.Text = dtblReourceList.Rows[33][1].ToString();
                    ViewState["NOSUBJECTS"] = dtblReourceList.Rows[34][1].ToString();
                    ViewState["NOOFQUERIES"] = dtblReourceList.Rows[35][1].ToString();
                    ViewState["TOTALNOQUERIES"] = dtblReourceList.Rows[36][1].ToString();
                    ViewState["ENROLLMENTCLOSED"] = dtblReourceList.Rows[37][1].ToString();
                    ViewState["SITECLOSED"] = dtblReourceList.Rows[38][1].ToString();
                    ViewState["OPEN"] = dtblReourceList.Rows[39][1].ToString();
                    ViewState["ACTIVE"] = dtblReourceList.Rows[40][1].ToString();
                    ViewState["Tasks"] = dtblReourceList.Rows[41][1].ToString();
                    ViewState["SiteID"] = dtblReourceList.Rows[42][1].ToString();
                    ViewState["SitesNotFound"] = dtblReourceList.Rows[43][1].ToString();
                    ViewState["SearchCriteriaNotFound"] = dtblReourceList.Rows[44][1].ToString();
                    cmdFilter.Text = dtblReourceList.Rows[45][1].ToString();
                    cmdReset.Text = dtblReourceList.Rows[46][1].ToString();
                    lblWildcardSearch.Text = dtblReourceList.Rows[47][1].ToString();
                }
            }
            catch (Exception exReource)
            {
                AccLogHandler.LogException(strTrialName, exReource);
            }
            finally
            {

                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblReourceList != null)
                {
                    dtblReourceList.Dispose();
                }
            }
        }
        #endregion

        #region GetUserPreferences
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetUserPreferences
        Description   : Method is used to get the user preferences
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetUserPreferences()
        {
            DBHelper objDBHelper = null;
            DataTable dtblUserPreferences = null;
            CoreLibrary.Login objLogin = null;
            hinhQueries.Value = "0";
            hinhSiteStatus.Value = "0";
            hinhSubjectsEDC.Value = "0";
            hinhIPMInventory.Value = "0";
            try
            {
                objDBHelper = new DBHelper();
                dtblUserPreferences = new DataTable();
                objLogin = new CoreLibrary.Login();
                string strQuery = "SELECT RESOURCEID,RESOURCENAME FROM USERPAGELAYOUT WHERE LOGINID ='" + strLoginID + "' AND CLIENTID=" + strClientID + "";
                dtblUserPreferences = objDBHelper.FillDataTable(strQuery);
                if (dtblUserPreferences.Rows.Count > 0)
                {
                    foreach (DataRow drowResource in dtblUserPreferences.Rows)
                    {
                        if (drowResource["RESOURCENAME"].ToString() == "Queries")//Queries
                            hinhQueries.Value = "Show";
                        else if (drowResource["RESOURCENAME"].ToString() == "Sites")//Sites
                            hinhSiteStatus.Value = "Show";
                        else if (drowResource["RESOURCENAME"].ToString() == "Subjects")//EDC and Paper
                            hinhSubjectsEDC.Value = "Show";
                        else if (drowResource["RESOURCENAME"].ToString() == "IPM")//EDC
                            hinhIPMInventory.Value = "Show";
                    }
                }

            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException(strTrialName, exTrialID);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objLogin != null)
                {
                    objLogin = null;
                }
                if (dtblUserPreferences != null)
                {
                    dtblUserPreferences.Dispose();
                }
            }
        }
        #endregion

        #region Get PersonalizedsummaryForCalendar
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetPersonalizedSummaryForCalendar()
       Description   : Method is used to Get the Personalized Summary For Calendar for a user
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetPersonalizedSummaryForCalendar(string pstrLoginID, string pstrTrialName, string pstrtzdiff)
        {
            string strSQL = string.Empty;
            Double dblTimeDiff;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dblTimeDiff = Convert.ToDouble(pstrtzdiff);
                GetMeetingInvitations(pstrLoginID, pstrTrialName, pstrtzdiff);
                strSQL = "SELECT COUNT(MEETINGID) AS MEETINGCOUNT FROM MEETINGDETAILS WHERE INVITEELOGINID = '" + pstrLoginID + "' AND ACCEPTANCESTATUS =1";
                intTodaysAppointments = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                lkbCalendar.Text = ViewState["CALENDARCOUNT"].ToString() + "<b> " + intTodaysAppointments + "<b>";


            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {

                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion

        #region GetMeetingInvitations
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetMeetingInvitations()
       Description   : Method is used to Get the Meeting Invitation for a user
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        private void GetMeetingInvitations(string pstrLoginID, string pstrTrialName, string pstrtzdiff)
        {
            string strMeetPrivacyType = string.Empty;
            string strRepeatFrequency = string.Empty;
            string strRepeatFrequencyTimeUnits = string.Empty;
            int intStatusRepeat = 1;
            int intMeetingCount = 0;
            string strQuery = string.Empty;
            DBHelper objDBHelper = null;
            RepeatFrequency RepeatFreq = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                IDbConnection connection = objDBHelper.GetConnObject();
                IDataReader reader = null;
                string strDate = System.DateTime.UtcNow.ToShortDateString();
                DateTime StartEventDate;

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery = " SELECT to_char(STARTEVENTDATE+(" + pstrtzdiff + "/24),'hh24:mi') as STARTTIME,DURATION,EVENTNAME,TO_CHAR(STARTEVENTDATE,'hh:mm'),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, (STARTEVENTDATE+" + pstrtzdiff + "/24) as STARTEVENTDATE FROM CALENDARSCHEDULE ";
                    strQuery += " WHERE ISDELETED = 0 AND LOGINID='" + pstrLoginID + "' AND ";
                    strQuery += " (((((REPEATUNTILDATE+" + pstrtzdiff + "/24)-TO_DATE('" + strDate + "','MM/DD/YYYY'))>=0 OR ";
                    strQuery += " ((REPEATUNTILDATE+(DURATION-30)/1440+" + pstrtzdiff + "/24)-TO_DATE('" + strDate + "','MM/DD/YYYY'))>=0) AND ";
                    strQuery += " (TO_DATE('" + strDate + "','MM/DD/YYYY')-(STARTEVENTDATE+" + pstrtzdiff + "/24))>=0 ) OR ";
                    strQuery += " (TO_CHAR((STARTEVENTDATE+" + pstrtzdiff + "/24),'MM/DD/YYYY')='" + strDate + "'  OR ";
                    strQuery += " TO_CHAR((STARTEVENTDATE+((DURATION-30)/1440)+" + pstrtzdiff + "/24),'MM/DD/YYYY')='" + strDate + "')) ";
                    strQuery += " ORDER BY (STARTEVENTDATE+" + pstrtzdiff + "/24)";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery = "SELECT CONVERT(varchar(5),DATEADD(mi,(" + pstrtzdiff + "*60),STARTEVENTDATE),108) as STARTTIME,DURATION,EVENTNAME,LEFT(right(CONVERT(datetime,STARTEVENTDATE, 109),8),6),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, DATEADD(mi,(" + pstrtzdiff + "*60),STARTEVENTDATE) as STARTEVENTDATE FROM CALENDARSCHEDULE ";
                    strQuery += "WHERE ISDELETED = 0 AND LOGINID='" + pstrLoginID + "' ";
                    strQuery += "AND ";
                    strQuery += "(((DATEDIFF(dd,CONVERT(DATETIME,'" + strDate + "',110),DATEADD(mi,(" + pstrtzdiff + "*60),REPEATUNTILDATE)) >=0 OR ";
                    strQuery += "DATEDIFF(dd,CONVERT(DATETIME,'" + strDate + "',110),DATEADD(mi,(DURATION-30)+(" + pstrtzdiff + "*60),REPEATUNTILDATE))>=0) AND ";
                    strQuery += "DATEDIFF(dd,DATEADD(mi,(" + pstrtzdiff + "*60),STARTEVENTDATE),CONVERT(DATETIME,'" + strDate + "',110))>=0) OR ";
                    strQuery += "(ISNULL(STARTEVENTDATE,' ')=' ' OR ";
                    strQuery += "CONVERT(Varchar(10),DATEADD(mi,(DURATION-30)+(" + pstrtzdiff + "*60),REPEATUNTILDATE),101)='" + strDate + "')) ";
                    strQuery += "ORDER BY (DATEADD(mi,(" + pstrtzdiff + "*60),STARTEVENTDATE))";
                }

                reader = objDBHelper.ExecuteDataReader(strQuery, connection);
                RepeatFreq = new RepeatFrequency();
                while (reader.Read())
                {
                    strMeetPrivacyType = reader["TYPE"].ToString();
                    strRepeatFrequency = Convert.ToString(reader["REPEATFREQUENCY"]);
                    strRepeatFrequencyTimeUnits = Convert.ToString(reader["REPEATFREQUENCYTIMEUNITS"]);
                    StartEventDate = Convert.ToDateTime(reader["STARTEVENTDATE"]);
                    intStatusRepeat = RepeatFreq.getRepeatFrequencyTimeUnitsBP(strRepeatFrequency, strRepeatFrequencyTimeUnits, Convert.ToDateTime(strDate), StartEventDate);
                    if (strRepeatFrequency == "" || intStatusRepeat == 0)
                    {
                        intMeetingCount++;
                    }
                }
                intMeetingInvitation = intMeetingCount;
                reader.Close();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (RepeatFreq != null)
                {
                    RepeatFreq = null;
                }
            }

        }
        #endregion

        #region Get Personalized summary For Mail
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetPersonalizedSummaryForMail()
       Description   : Method is used to Get the Personalized Summary For Unread messages
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetPersonalizedSummaryForMail(string pstrLoginID, string pstrTrialName, string pstrtzdiff)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                strSQL = "SELECT COUNT(*) FROM FOLDERDETAILS WHERE LOGINID='" + pstrLoginID + "' AND ISDELETED=0 AND FOLDERID=1 AND ISNEWMESSAGE='n'";
                intUnreadMessagesCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                lkbMessages.Text = ViewState["MESSAGESCOUNT"].ToString() + "<b> " + intUnreadMessagesCount + "<b>";
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion


        #region Get Personalized summary For News
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetPersonalizedSummaryForNews()
       Description   : Method is used to Get the Personalized Summary For News 
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetPersonalizedSummaryForNews(string pstrLoginID, string pstrTrialName, string pstrtzdiff)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            int intNewsCount = 0;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                strSQL = "SELECT COUNT(NEWSITEMID) AS COUNT FROM NEWSPAGEPUBLISHED";
                intNewsCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                lkbNews.Text = ViewState["NEWSCOUNT"].ToString() + "<b> " + intNewsCount + "<b>";
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion

        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetPersonalizedSummaryForTasks()
       Description   : Method is used to Get the Personalized Summary For News 
       Author        : Gowrishankar S
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetPersonalizedSummaryForTasks(string pstrLoginID, string pstrTrialName, string pstrtzdiff)
        {
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            int intTasksCount = 0;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                strSelectQuery = "Select COUNT(LOGINID) as COUNT FROM CHECKLISTDETAILS WHERE ISDELETED= 0 AND ";
                strSelectQuery = strSelectQuery + "ASSIGNEELOGINID = '" + pstrLoginID + "' AND ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + " TO_CHAR(duedate,'mm/dd/yyyy') = TO_CHAR(SYSDATE,'mm/dd/yyyy') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + " CONVERT(date,duedate,110) = CONVERT(date,GETDATE(),110) ";
                strSelectQuery = strSelectQuery + " AND status IN ('n','0') AND CHECKLISTDETAILS.CHECKLISTID <> 2 ";
                intTasksCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
                lkbTasks.Text = ViewState["Tasks"].ToString() + "<b> " + intTasksCount + "<b>";
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        #region Get Personalized summary For Forum
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetPersonalizedSummaryForForum()
       Description   : Method is used to Get the Personalized Summary For Forum 
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetPersonalizedSummaryForForum(string pstrLoginID, string pstrTrialName, string pstrtzdiff)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            int intForumCount = 0;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                strSQL = "SELECT COUNT(*) FROM FORUMARTICLE WHERE DELETED ='N' AND SUMMARY IS NOT NULL";
                intForumCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                lkbForum.Text = ViewState["FORUMCOUNT"].ToString() + "<b> " + intForumCount + "<b>";
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion


        #region GetPersonalizedSummaryForQueries
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetPersonalizedSummaryForQueries()
       Description   : Method is used to Get the Personalized Summary For Queries
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetPersonalizedSummaryForQueries(string pstrLoginID)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            User objUser = null;
            string lstrSiteIds = string.Empty;
            try
            {
                dtblQueryStatus = new DataTable();
                objUser = new User();
                lstrSiteIds = objUser.GetUserSiteIds(strTrialName, pstrLoginID);
                objDBHelper = new DBHelper(strTrialName);
                objUser = new User();

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "SELECT NVL(SUM(CASE STATUS WHEN 'A' THEN 1 ELSE 0 END),0) NEWQRY,";
                    strSQL += " NVL(SUM(CASE STATUS WHEN 'P' THEN 1 ELSE 0 END),0) PENDQRY,";
                    strSQL += " NVL(SUM(CASE STATUS WHEN 'U' THEN 1 ELSE 0 END),0) UPDQRY,";
                    strSQL += " NVL(SUM(CASE STATUS WHEN 'R' THEN 1 ELSE 0 END),0) RESQRY,";
                    strSQL += " NVL(SUM(CASE STATUS WHEN 'Q' THEN 1 ELSE 0 END),0) PRNQRY,";
                    strSQL += " NVL(SUM(CASE STATUS WHEN 'B' THEN 1 ELSE 0 END),0) QCQRY";
                    strSQL += " FROM QUERYMASTER WHERE QUERYID IN ( SELECT QD.QUERYID FROM CRFDATA CRFD, QUERYDETAILS QD WHERE";
                    strSQL += " QD.CRFOBJECTID = CRFD.CRFOBJECTID ";
                    if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                    {
                        strSQL += " AND SITEID IN (";
                        strSQL += lstrSiteIds;
                        strSQL += ")";
                    }
                    strSQL += ")";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "SELECT ISNULL(SUM(CASE STATUS WHEN 'A' THEN 1 ELSE 0 END),0) NEWQRY,";
                    strSQL += " ISNULL(SUM(CASE STATUS WHEN 'P' THEN 1 ELSE 0 END),0) PENDQRY,";
                    strSQL += " ISNULL(SUM(CASE STATUS WHEN 'U' THEN 1 ELSE 0 END),0) UPDQRY,";
                    strSQL += " ISNULL(SUM(CASE STATUS WHEN 'R' THEN 1 ELSE 0 END),0) RESQRY,";
                    strSQL += " ISNULL(SUM(CASE STATUS WHEN 'Q' THEN 1 ELSE 0 END),0) PRNQRY,";
                    strSQL += " ISNULL(SUM(CASE STATUS WHEN 'B' THEN 1 ELSE 0 END),0) QCQRY";
                    strSQL += " FROM QUERYMASTER WHERE QUERYID IN ( SELECT QD.QUERYID FROM CRFDATA CRFD, QUERYDETAILS QD WHERE";
                    strSQL += " QD.CRFOBJECTID = CRFD.CRFOBJECTID ";
                    if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                    {
                        strSQL += " AND SITEID IN (";
                        strSQL += lstrSiteIds;
                        strSQL += ")";
                    }
                    strSQL += ")";
                }
                dtblQueryStatus = objDBHelper.FillDataTable(strSQL);
                int intCount = 0;
                foreach (DataRow drow in dtblQueryStatus.Rows)
                {
                    intCount = Convert.ToInt32(drow["NEWQRY"].ToString()) + Convert.ToInt32(drow["PENDQRY"].ToString()) + Convert.ToInt32(drow["UPDQRY"].ToString()) + Convert.ToInt32(drow["RESQRY"].ToString()) + Convert.ToInt32(drow["PRNQRY"].ToString()) + Convert.ToInt32(drow["QCQRY"].ToString());
                }
                //lblQueriesCount.Text = ViewState["TOTALNOQUERIES"].ToString() + " " + intCount;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objUser != null)
                {
                    objUser = null;
                }
            }
        }
        #endregion

        #region Get Site Status
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetSiteStatus()
       Description   : Method is used to Get the site status
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetSiteStatus(string pstrTrialName)
        {
            StringBuilder strSQL = new StringBuilder();
            DBHelper objDBHelper = null;
            int intCount = 0;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL.Append(" SELECT NVL(SUM(CASE STATUS WHEN 'O' THEN 1 ELSE 0 END),0) SITEOPEN, ");
                    strSQL.Append(" NVL(SUM(CASE STATUS WHEN 'A' THEN 1 ELSE 0 END),0) ACTIVE,  ");
                    strSQL.Append(" NVL(SUM(CASE STATUS WHEN 'E' THEN 1 ELSE 0 END),0) ENROLLMENTCLOSED,  ");
                    strSQL.Append(" NVL(SUM(CASE STATUS WHEN 'C' THEN 1 ELSE 0 END),0) SITECLOSED  , ");
                    strSQL.Append(" NVL(SUM(CASE STATUS WHEN NULL THEN 0 ELSE 1 END),0) TOTALSITECOUNT   ");
                    strSQL.Append(" FROM SITE where deleted='N'");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL.Append(" SELECT ISNULL(SUM(CASE STATUS WHEN 'O' THEN 1 ELSE 0 END),0) SITEOPEN, ");
                    strSQL.Append(" ISNULL(SUM(CASE STATUS WHEN 'A' THEN 1 ELSE 0 END),0) ACTIVE,  ");
                    strSQL.Append(" ISNULL(SUM(CASE STATUS WHEN 'E' THEN 1 ELSE 0 END),0) ENROLLMENTCLOSED,  ");
                    strSQL.Append(" ISNULL(SUM(CASE STATUS WHEN 'C' THEN 1 ELSE 0 END),0) SITECLOSED  , ");
                    strSQL.Append(" ISNULL(SUM(CASE STATUS WHEN NULL THEN 0 ELSE 1 END),0) TOTALSITECOUNT   ");
                    strSQL.Append(" FROM SITE where deleted='N'");
                }
                dtblSiteStatus = objDBHelper.FillDataTable(strSQL.ToString());


                if (dtblSiteStatus != null && dtblSiteStatus.Rows.Count > 0)
                {
                    intCount = Convert.ToInt32(dtblSiteStatus.Rows[0]["TOTALSITECOUNT"].ToString());
                    dtblSiteStatus.Columns.Remove("TOTALSITECOUNT");
                }
                lblTotalSites.Text = ViewState["TOTALSITECOUNT"].ToString() + " " + intCount;


            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSiteIds
        Description : This Method is used to get assigned site
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSiteIds()
        {
            string lstrSiteIds = string.Empty;
            User objUser = null;
            try
            {
                objUser = new User();
                lstrSiteIds = objUser.GetUserSiteIds(strTrialName, strLoginID);
                objUser = null;
                return lstrSiteIds;
            }
            catch (Exception ExPrintVisitReminderList)
            {
                objUser = null;
                AccLogHandler.LogException(strTrialName, ExPrintVisitReminderList);
                return lstrSiteIds;
            }
            finally
            {
                if (objUser != null)
                {
                    objUser = null;
                }
            }
        }
        #region GetPersonalizedSummaryForSubjectStatus
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetPersonalizedSummaryForSubjectStatus()
       Description   : Method is used to Get the Personalized Summary For Subjects both EDC and Paper
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetPersonalizedSummaryForSubjectStatus(string pstrTrialName, string strSubjectType)
        {
            string lstrSiteIds = string.Empty;
            int lintVisitReminderCount = 0;
            string strSQL = string.Empty;
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            int intCount = 0;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    if (strSubjectType == "E")
                    {
                        strSQL = "SELECT NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Screening' THEN 1 ELSE 0 END),0) SCREENING,";
                        strSQL += " NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Screen Failure' THEN 1 ELSE 0 END),0) SCREENFAILURE,";
                        strSQL += " NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Enrolled' THEN 1 ELSE 0 END),0) ENROLLED,";
                        strSQL += " NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Completed' THEN 1 ELSE 0 END),0) Completed,";
                        strSQL += " NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Signature Required' THEN 1 ELSE 0 END),0) SIGNATUREREQUIRED,";
                        strSQL += " NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Signed' THEN 1 ELSE 0 END),0) SIGNED,'' AS VISITREMINDER";
                        strSQL += " FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID WHERE SITE.SITETYPE = '" + strSubjectType + "'";
                    }
                    else if (strSubjectType == "P")
                    {
                        strSQL = "SELECT NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Enrolled' THEN 1 ELSE 0 END),0) ENROLLED,";
                        strSQL += " NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Completed' THEN 1 ELSE 0 END),0) Completed";
                        strSQL += " FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID WHERE SITE.SITETYPE = '" + strSubjectType + "'";
                    }
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    if (strSubjectType == "E")
                    {
                        strSQL = "SELECT ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Screening' THEN 1 ELSE 0 END),0) SCREENING,";
                        strSQL += " ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Screen Failure' THEN 1 ELSE 0 END),0) SCREENFAILURE,";
                        strSQL += " ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Enrolled' THEN 1 ELSE 0 END),0) ENROLLED,";
                        strSQL += " ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Completed' THEN 1 ELSE 0 END),0) Completed,";
                        strSQL += " ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Signature Required' THEN 1 ELSE 0 END),0) SIGNATUREREQUIRED,";
                        strSQL += " ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Signed' THEN 1 ELSE 0 END),0) SIGNED,'' AS VISITREMINDER";
                        strSQL += " FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID WHERE SITE.SITETYPE = '" + strSubjectType + "'";
                    }
                    else if (strSubjectType == "P")
                    {
                        strSQL = "SELECT ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Enrolled' THEN 1 ELSE 0 END),0) ENROLLED,";
                        strSQL += " ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Completed' THEN 1 ELSE 0 END),0) Completed";
                        strSQL += " FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID WHERE SITE.SITETYPE = '" + strSubjectType + "'";
                    }
                }
                lstrSiteIds = GetSiteIds();

                if (lstrSiteIds != string.Empty)
                {
                    lstrQuery.Append("SELECT Count(SUBJECTID) FROM ");
                    lstrQuery.Append("(SELECT SITE.SITEID, SITE.SITEIDENTIFIER,CRFDATA.SUBJECTID ,ALLVISITLIST.VISITNAME as VISITNAME, CRFVISITS.VISITID, ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery.Append("(SELECT TO_CHAR(SYSDATE,'mm/dd/yyyy')FROM DUAL) ");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery.Append("(SELECT CONVERT(VARCHAR(23), GETDATE(), 101)) ");
                    lstrQuery.Append(" AS CURRENTDATE, CRFDATA.CRFOBJECTID FROM CRFDATA ");
                    lstrQuery.Append("INNER JOIN CRFVISITS ON CRFVISITS.CRFOBJECTID = CRFDATA.CRFOBJECTID INNER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = CRFVISITS.VISITID ");
                    lstrQuery.Append("INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery.Append("WHERE ALLVISITLIST.VISITTYPE IN(0,1) AND NVL(ALLVISITLIST.DAYSFROMENROLLMENT,0) <> 0 AND ALLVISITLIST.REMINDERREQUIRED = 1 ");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery.Append("WHERE ALLVISITLIST.VISITTYPE IN(0,1) AND ISNULL(ALLVISITLIST.DAYSFROMENROLLMENT,0) <> 0 AND ALLVISITLIST.REMINDERREQUIRED = 1 ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery.Append("AND TO_CHAR((CRFDATA.ENROLLMENTDATE + ALLVISITLIST.DAYSFROMENROLLMENT),'mm/dd/yyyy') = (SELECT TO_CHAR(SYSDATE,'mm/dd/yyyy') FROM DUAL) ");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery.Append("AND CONVERT(VARCHAR(23), dateadd(day,ALLVISITLIST.DAYSFROMENROLLMENT,CRFDATA.ENROLLMENTDATE), 101)  = (SELECT CONVERT(VARCHAR(23), GETDATE(), 101)) ");
                    if (lstrSiteIds != "-10000")
                        lstrQuery.Append("AND SITE.SITEID IN (" + lstrSiteIds + " ) ");
                    lstrQuery.Append(" AND CRFDATA.CRFOBJECTID NOT IN( ");
                    lstrQuery.Append("SELECT d.CRFOBJECTID FROM CRFDATA a, SITE b, CRFVISITS c, VISITREMINDERLIST d, ");
                    lstrQuery.Append("ALLVISITLIST e WHERE d.REMINDERDATE IS NOT NULL AND e.REMINDERREQUIRED = 1 AND e.VISITID = d.VISITID AND b.SITEID = a.SITEID AND c.CRFOBJECTID = a.CRFOBJECTID AND d.CRFOBJECTID = a.CRFOBJECTID ");
                    lstrQuery.Append("AND c.VISITID = d.VISITID ");
                    if (lstrSiteIds != "-10000")
                        lstrQuery.Append("AND b.SITEID IN (" + lstrSiteIds + " ) ");
                    lstrQuery.Append(") UNION  SELECT b.siteid, b.SITEIDENTIFIER,a.SUBJECTID ,e.VISITNAME as VISITNAME, d.VISITID , ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery.Append("(SELECT TO_CHAR(SYSDATE,'mm/dd/yyyy')FROM DUAL) ");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery.Append("(SELECT CONVERT(VARCHAR(23), GETDATE(), 101)) ");
                    lstrQuery.Append("AS CURRENTDATE, a.CRFOBJECTID FROM CRFDATA a, SITE b, CRFVISITS c, VISITREMINDERLIST d,ALLVISITLIST e ");
                    lstrQuery.Append("WHERE d.REMINDERDATE IS NOT NULL AND e.REMINDERREQUIRED = 1 AND e.VISITID = d.VISITID AND b.SITEID = a.SITEID AND c.CRFOBJECTID = a.CRFOBJECTID AND d.CRFOBJECTID = a.CRFOBJECTID ");
                    lstrQuery.Append("AND c.VISITID = d.VISITID AND ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery.Append(" TO_CHAR((d.REMINDERDATE),'mm/dd/yyyy') = (SELECT TO_CHAR(SYSDATE,'mm/dd/yyyy')FROM DUAL) ");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery.Append(" CONVERT(VARCHAR(23), (d.REMINDERDATE), 101) = (SELECT CONVERT(VARCHAR(23), GETDATE(), 101)) ");
                    if (lstrSiteIds != "-10000")
                        lstrQuery.Append("AND b.SITEID IN (" + lstrSiteIds + " ) ");
                    lstrQuery.Append(" ) A ");
                    lintVisitReminderCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
                    lkbVisitReminder.Text = ViewState["VISITREMINDER"].ToString() + " <b>" + Convert.ToString(lintVisitReminderCount) + "</b>";
                    if (strSubjectType == "E")
                    {
                        dtblEDCSubjectStatus = new DataTable();
                        dtblEDCSubjectStatus = objDBHelper.FillDataTable(strSQL);
                        dtblEDCSubjectStatus.Rows[0]["VisitReminder"] = Convert.ToString(lintVisitReminderCount);
                        dtblEDCSubjectStatus.AcceptChanges();

                        if (!string.IsNullOrEmpty(dtblEDCSubjectStatus.Rows[0]["Screening"].ToString()))
                        {
                            intCount = Convert.ToInt32(dtblEDCSubjectStatus.Rows[0]["Screening"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dtblEDCSubjectStatus.Rows[0]["SCREENFAILURE"].ToString()))
                        {
                            intCount += Convert.ToInt32(dtblEDCSubjectStatus.Rows[0]["SCREENFAILURE"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dtblEDCSubjectStatus.Rows[0]["ENROLLED"].ToString()))
                        {
                            intCount += Convert.ToInt32(dtblEDCSubjectStatus.Rows[0]["ENROLLED"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dtblEDCSubjectStatus.Rows[0]["Completed"].ToString()))
                        {
                            intCount += Convert.ToInt32(dtblEDCSubjectStatus.Rows[0]["Completed"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dtblEDCSubjectStatus.Rows[0]["SIGNATUREREQUIRED"].ToString()))
                        {
                            intCount += Convert.ToInt32(dtblEDCSubjectStatus.Rows[0]["SIGNATUREREQUIRED"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dtblEDCSubjectStatus.Rows[0]["SIGNED"].ToString()))
                        {
                            intCount += Convert.ToInt32(dtblEDCSubjectStatus.Rows[0]["SIGNED"].ToString());
                        }
                        //lblTotalSubjects.Text = ViewState["TOTALNOSUBJECTS"].ToString() + " " + intCount;
                    }
                    else
                    {
                        dtblPaperSubjectStatus = new DataTable();
                        dtblPaperSubjectStatus = objDBHelper.FillDataTable(strSQL);
                        intCount = 0;
                        if (!string.IsNullOrEmpty(dtblPaperSubjectStatus.Rows[0]["Enrolled"].ToString()))
                        {
                            intCount = Convert.ToInt32(dtblPaperSubjectStatus.Rows[0]["Enrolled"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dtblPaperSubjectStatus.Rows[0]["Completed"].ToString()))
                        {
                            intCount += Convert.ToInt32(dtblPaperSubjectStatus.Rows[0]["Completed"].ToString());
                        }
                        lblTotalPaperCount.Text = ViewState["TOTALNOSUBJECTS"].ToString() + " " + intCount;
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion


        #region GetSiteList
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSiteList
        Description : This Method is used to get assigned sites
        Author : Prakash Natarajan
        Arguments : N/A
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetSiteList(int pIntCurrentPage)
        {
            DataTable dtblSites = null;
            try
            {
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblSites = new DataTable();
                Site objSiteList = new Site();
                dtblSites = objSiteList.GetSiteList(strTrialName, strLoginID, Convert.ToString(ViewState["AdditionalWhereCondition"]), Convert.ToString(ViewState["SortExpression"]), intStartNum, intEndNum, ref intTotalRecords);
                lblTitle.Text = Convert.ToString(ViewState["SitesNotFound"]) + " " + intTotalRecords;
                dbgSiteList.EmptyDataText = Convert.ToString(ViewState["SearchCriteriaNotFound"]);
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgSiteList.DataSource = dtblSites;
                dbgSiteList.DataBind();
            }
            catch (Exception ExSiteList)
            {
                AccLogHandler.LogPageException(strTrialName, ExSiteList);
            }
            finally
            {
                if (dtblSites != null)
                    dtblSites.Dispose();
            }
        }
        #endregion GetSiteList

        protected void dbgSiteList_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkHeaderSiteID = (LinkButton)e.Row.Cells[0].FindControl("lnkHeaderSiteID");
                    TextBox txtsiteid = (TextBox)e.Row.Cells[0].FindControl("txtsiteid");
                    lnkHeaderSiteID.Text = ViewState["SiteID"].ToString();
                    txtsiteid.Text = Convert.ToString(ViewState["SiteIDText"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lnkSiteIdentifier = (HyperLink)e.Row.Cells[0].FindControl("lnkSiteIdentifier");
                    lnkSiteIdentifier.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    lnkSiteIdentifier.NavigateUrl = "../Subjects/SubjectList.aspx?FromPage=Home&SiteInfo=" + lnkSiteIdentifier.Text;
                }
            }
            catch (Exception ExdbgSiteListRowDataBound)
            {
                AccLogHandler.LogPageException(strTrialName, ExdbgSiteListRowDataBound);
            }
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            Filter();
        }
        private void Filter()
        {
            string strAdditionalWhereCondition = string.Empty;
            string strSiteIDSearchText = string.Empty;
            GridViewRow gvRow = dbgSiteList.HeaderRow;
            TextBox txtsiteid = (TextBox)gvRow.Cells[0].FindControl("txtsiteid");
            ViewState["SiteIDText"] = "";
            if (txtsiteid.Text.Trim() != string.Empty)
            {
                strSiteIDSearchText = txtsiteid.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(siteidentifier) like lower('" + strSiteIDSearchText + "') ";
                ViewState["SiteIDText"] = txtsiteid.Text;
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetSiteList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        private void Reset()
        {
            ViewState["SiteIDText"] = string.Empty;
            ViewState["AdditionalWhereCondition"] = string.Empty;
            GetSiteList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }

        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the user list
        Author : SARANYADEVI G
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgSiteList, e));

        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the user list
        Author : SARANYADEVI G
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSortExpression(GridView dbgView, GridViewSortEventArgs e)
        {
            string[] sortColumns = null;
            string sortAttribute = dbgView.Attributes["SortExpression"];
            //Check to See if we have an existing Sort Order already in the Grid.	
            //If so get the Sort Columns into an array
            if (sortAttribute != String.Empty)
            {
                sortColumns = sortAttribute.Split(",".ToCharArray());
            }
            //if User clicked on the columns in the existing sort sequence.
            //Toggle the sort order or remove the column from sort appropriately
            if (sortAttribute.IndexOf(e.SortExpression) > 0 || sortAttribute.StartsWith(e.SortExpression))
                sortAttribute = ModifySortExpression(sortColumns, e.SortExpression);
            else
                sortAttribute = e.SortExpression + " ASC,";
            dbgView.Attributes["SortExpression"] = sortAttribute;
            return sortAttribute;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortedData
        Description : This Method is used to display sorted data for the user list
        Author : SARANYADEVI G
        Arguments : pstrSortExpressions
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            GetSiteList(1);
            //dviwUserList.Sort = sortExpression;
            //dbgUserList.DataSource = dviwUserList;
            //dbgUserList.DataBind();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the user list
        Author : SARANYADEVI G
        Arguments : string array sortColumns, pstrSortExpressions
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string ModifySortExpression(string[] sortColumns, string pstrSortExpressions)
        {
            string ascSortExpression = String.Concat(pstrSortExpressions, " ASC");
            string descSortExpression = String.Concat(pstrSortExpressions, " DESC");
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (ascSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = descSortExpression;
                else if (descSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = ascSortExpression;
            }
            return String.Join(",", sortColumns).Replace(",,", ",").TrimStart(",".ToCharArray());
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description : This Method is used to Search in the sort expression
        Author : SARANYADEVI G
        Arguments : string array sortColumns, pstrSortColumn, pstrSortOrder, pintSortOrderNo
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SearchSortExpression(string[] sortColumns, string pstrSortColumn, out string pstrSortOrder, out int pintSortOrderNo)
        {
            pstrSortOrder = "";
            pintSortOrderNo = -1;
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (sortColumns[i].StartsWith(pstrSortColumn))
                {
                    pintSortOrderNo = i + 1;
                    pstrSortOrder = sortColumns[i].Substring(pstrSortColumn.Length).Trim();
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortOrderImages
        Description : This Method is used to show sorted order image
        Author : SARANYADEVI G
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            string[] sortColumns = pstrSortExpression.Split(',');
            for (int i = 0; i < dbgRow.Cells.Count; i++)
            {
                //LinkButton lnkSite = (LinkButton)dbgRow.Cells[i].FindControl("lnkSite");

                int indx = 0;
                foreach (Control ctrl in dbgRow.Cells[i].Controls)
                {
                    if (ctrl is LinkButton)
                        break;
                    indx++;
                }
                if (dbgRow.Cells[i].Controls.Count > 0 && dbgRow.Cells[i].Controls[indx] is LinkButton)
                {
                    string sortOrder;
                    int sortOrderNo;
                    string column = ((LinkButton)dbgRow.Cells[i].Controls[indx]).CommandArgument;
                    ((LinkButton)dbgRow.Cells[i].Controls[indx]).CssClass = "GridHeaderLink";
                    SearchSortExpression(sortColumns, column, out sortOrder, out sortOrderNo);
                    if (sortOrderNo > 0)
                    {
                        if (sortOrder.Equals("ASC"))
                        {
                            System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                            imgUp.ImageUrl = "~/images/SortUp.png";
                            dbgRow.Cells[i].Controls.AddAt(indx + 1, imgUp);
                        }
                        else if (sortOrder.Equals("DESC"))
                        {
                            System.Web.UI.WebControls.Image imgDown = new System.Web.UI.WebControls.Image();
                            imgDown.ImageUrl = "~/images/SortDown.png";
                            dbgRow.Cells[i].Controls.AddAt(indx + 1, imgDown);
                        }
                    }
                }
            }
        }
        #endregion "Sorting Methods"

        #region GetDataFromConfig
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetDataFromConfig
        Description : This Method is used to Get the config file data
        Author : Prakash Natarajan
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetDataFromConfig()
        {
            try
            {
                string strResult = string.Empty;
                Common objCommon = new Common();
                XmlDocument xmlConfigFile = new XmlDocument();
                objCommon.GetDataFromConfig(strTrialName, ref xmlConfigFile);
                if (xmlConfigFile.SelectSingleNode("configuration/globalization/Language") != null)
                {
                    if (xmlConfigFile.SelectSingleNode("configuration/HomePageSiteCustomization/active") != null)
                        strResult = Convert.ToString(xmlConfigFile.SelectSingleNode("configuration/HomePageSiteCustomization/active").InnerText).ToUpper();
                }
                if (strResult == "YES")
                    pnlSiteList.Visible = true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion GetDataFromConfig


        #region GetChartDetailsForQueriesBySite
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetChartDetailsForQueriesBySite()
       Description   : Method is used to Get the chart details For Queries by Site
       Author        : PY
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetChartDetailsForQueriesBySite()
        {
            StringBuilder strSQL = new StringBuilder();
            DBHelper objDBHelper = null;
            User objUser = null;
            string lstrSiteIds = string.Empty;


            try
            {
                objUser = new User();
                lstrSiteIds = objUser.GetUserSiteIds(strTrialName, strLoginID);

                DataTable dtblQueryStatus = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL.Length = 0;
                    strSQL.Append("SELECT NVL(SUM(CASE QM.STATUS WHEN 'A' THEN 1 ELSE 0 END),0) \"Pending\", ");
                    strSQL.Append("NVL(SUM(CASE QM.STATUS WHEN 'P' THEN 1 ELSE 0 END),0) \"Raised\",  ");
                    strSQL.Append("NVL(SUM(CASE QM.STATUS WHEN 'U' THEN 1 ELSE 0 END),0) \"Answered\",   ");
                    strSQL.Append("NVL(SUM(CASE QM.STATUS WHEN 'R' THEN 1 ELSE 0 END),0) \"Approved\",   ");
                    strSQL.Append("NVL(SUM(CASE QM.STATUS WHEN 'Q' THEN 1 ELSE 0 END),0) \"Print Queue\",   ");
                    strSQL.Append("NVL(SUM(CASE QM.STATUS WHEN 'B' THEN 1 ELSE 0 END),0) \"QC Pending\" ,  ");
                    strSQL.Append("SITEIDENTIFIER FROM (SELECT DISTINCT QUERYID,S.SITEIDENTIFIER  FROM QUERYDETAILS QD  ");
                    strSQL.Append("INNER JOIN CRFDATA CRFD ON QD.CRFOBJECTID = CRFD.CRFOBJECTID  ");
                    if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                    {
                        strSQL.Append(" AND SITEID IN (");
                        strSQL.Append(lstrSiteIds);
                        strSQL.Append(") ");
                    }
                    strSQL.Append("INNER JOIN SITE S ON S.SITEID = CRFD.SITEID  ");
                    strSQL.Append("WHERE QUERYID IN (SELECT DISTINCT QUERYID FROM QUERYMASTER QM))A ");
                    strSQL.Append("INNER JOIN QUERYMASTER QM ON QM.QUERYID = A.QUERYID GROUP BY SITEIDENTIFIER ");
                    dtblQueryStatus = objDBHelper.FillDataTable(strSQL.ToString());
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL.Length = 0;
                    strSQL.Append("SELECT ISNULL(SUM(CASE QM.STATUS WHEN 'A' THEN 1 ELSE 0 END),0) Pending, ");
                    strSQL.Append("ISNULL(SUM(CASE QM.STATUS WHEN 'P' THEN 1 ELSE 0 END),0) Raised, ");
                    strSQL.Append("ISNULL(SUM(CASE QM.STATUS WHEN 'U' THEN 1 ELSE 0 END),0) Answered,  ");
                    strSQL.Append("ISNULL(SUM(CASE QM.STATUS WHEN 'R' THEN 1 ELSE 0 END),0) Approved,  ");
                    strSQL.Append("ISNULL(SUM(CASE QM.STATUS WHEN 'Q' THEN 1 ELSE 0 END),0) 'Print Queue',  ");
                    strSQL.Append("ISNULL(SUM(CASE QM.STATUS WHEN 'B' THEN 1 ELSE 0 END),0) 'QC Pending' , ");
                    strSQL.Append("SITEIDENTIFIER FROM (SELECT DISTINCT QUERYID,S.SITEIDENTIFIER  FROM QUERYDETAILS QD ");
                    strSQL.Append("INNER JOIN CRFDATA CRFD ON QD.CRFOBJECTID = CRFD.CRFOBJECTID  ");
                    if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                    {
                        strSQL.Append(" AND SITEID IN (");
                        strSQL.Append(lstrSiteIds);
                        strSQL.Append(") ");
                    }
                    strSQL.Append("INNER JOIN SITE S ON S.SITEID = CRFD.SITEID  ");
                    strSQL.Append("WHERE QUERYID IN (SELECT DISTINCT QUERYID FROM QUERYMASTER QM))A ");
                    strSQL.Append("INNER JOIN QUERYMASTER QM ON QM.QUERYID = A.QUERYID GROUP BY SITEIDENTIFIER ");
                    dtblQueryStatus = objDBHelper.FillDataTable(strSQL.ToString());
                }

                List<string> lstrarrCategories = dtblQueryStatus.AsEnumerable().Select(row => row.Field<string>("SITEIDENTIFIER")).ToList();
                lstrarrCategories.Add("Total");

                dtblQueryStatus.Columns.Remove("SITEIDENTIFIER");
                List<string> lstrarrNames = (from dc in dtblQueryStatus.Columns.Cast<DataColumn>()
                                             select dc.ColumnName).ToList();
                lstrarrNames.Reverse();
                string lstrJsonCategories = string.Empty;
                string lstrJsonNames = string.Empty;

                JavaScriptSerializer objJSS = new JavaScriptSerializer();

                lstrJsonCategories = objJSS.Serialize(lstrarrCategories);
                lstrJsonNames = objJSS.Serialize(lstrarrNames);
                hdnQueriesBySite.Value = lstrJsonCategories + '|' + lstrJsonNames;

                for (int i = lstrarrNames.Count - 1; i >= 0; i--)
                {
                    List<int> liarrDatas = dtblQueryStatus.AsEnumerable().Select(row => row.Field<Int32>(i)).ToList();
                    liarrDatas.Add(liarrDatas.Sum());
                    string lstrJsonDatas = string.Empty;
                    lstrJsonDatas = objJSS.Serialize(liarrDatas);
                    hdnQueriesBySite.Value = hdnQueriesBySite.Value + '|' + lstrJsonDatas;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }

            }
        }
        #endregion

        #region GetChartDetailsForEDCBySite
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetChartDetailsForEDCBySite()
       Description   : Method is used to Get the chart details For EDC by Site
       Author        : PY
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetChartDetailsForEDCBySite()
        {
            StringBuilder strSQL = new StringBuilder();
            DBHelper objDBHelper = null;
            User objUser = null;
            string lstrSiteIds = string.Empty;


            try
            {
                objUser = new User();
                lstrSiteIds = objUser.GetUserSiteIds(strTrialName, strLoginID);

                DataTable dtblEDCStatus = new DataTable();
                DataTable dtblVisitReminder = new DataTable();
                objDBHelper = new DBHelper(strTrialName);


                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL.Length = 0;
                    strSQL.Append("SELECT NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Screening' THEN 1 ELSE 0 END),0) \"Screening\",  ");
                    strSQL.Append("NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Screen Failure' THEN 1 ELSE 0 END),0) \"Screen Failure\",  ");
                    strSQL.Append("NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Enrolled' THEN 1 ELSE 0 END),0) \"Enrolled\",  ");
                    strSQL.Append("NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Completed' THEN 1 ELSE 0 END),0) \"Completed\",   ");
                    strSQL.Append("NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Signature Required' THEN 1 ELSE 0 END),0) \"Signature Required\",  ");
                    strSQL.Append("NVL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Signed' THEN 1 ELSE 0 END),0) \"Signed\",0  AS \"Visit Reminder\" , ");
                    strSQL.Append("SITEIDENTIFIER FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ");
                    if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                    {
                        strSQL.Append(" AND SITE.SITEID IN (");
                        strSQL.Append(lstrSiteIds);
                        strSQL.Append(") ");
                    }
                    strSQL.Append(" WHERE SITE.SITETYPE = 'E' ");
                    strSQL.Append("GROUP BY SITEIDENTIFIER ");

                    dtblEDCStatus = objDBHelper.FillDataTable(strSQL.ToString());
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL.Length = 0;
                    strSQL.Append("SELECT ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Screening' THEN 1 ELSE 0 END),0) 'Screening', ");
                    strSQL.Append("ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Screen Failure' THEN 1 ELSE 0 END),0) 'Screen Failure',  ");
                    strSQL.Append("ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Enrolled' THEN 1 ELSE 0 END),0) 'Enrolled',  ");
                    strSQL.Append("ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Completed' THEN 1 ELSE 0 END),0) 'Completed',  ");
                    strSQL.Append("ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Signature Required' THEN 1 ELSE 0 END),0) 'Signature Required',  ");
                    strSQL.Append("ISNULL(SUM(CASE CRFDATA.SUBJECTSTATUS WHEN 'Signed' THEN 1 ELSE 0 END),0) 'Signed',0  AS 'Visit Reminder' ,SITEIDENTIFIER ");
                    strSQL.Append("FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ");
                    if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                    {
                        strSQL.Append(" AND SITE.SITEID IN (");
                        strSQL.Append(lstrSiteIds);
                        strSQL.Append(") ");
                    }
                    strSQL.Append(" WHERE SITE.SITETYPE = 'E' ");
                    strSQL.Append("GROUP BY SITEIDENTIFIER ");

                    dtblEDCStatus = objDBHelper.FillDataTable(strSQL.ToString());
                }
                StringBuilder lstrQuery = new StringBuilder();
                lstrQuery.Append("SELECT SITEIDENTIFIER,count(CRFOBJECTID) VisitReminder FROM ");
                lstrQuery.Append("(SELECT SITE.SITEIDENTIFIER, CRFDATA.CRFOBJECTID FROM CRFDATA ");
                lstrQuery.Append("INNER JOIN CRFVISITS ON CRFVISITS.CRFOBJECTID = CRFDATA.CRFOBJECTID INNER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = CRFVISITS.VISITID ");
                lstrQuery.Append("INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery.Append("WHERE ALLVISITLIST.VISITTYPE IN(0,1) AND NVL(ALLVISITLIST.DAYSFROMENROLLMENT,0) <> 0 AND ALLVISITLIST.REMINDERREQUIRED = 1 ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery.Append("WHERE ALLVISITLIST.VISITTYPE IN(0,1) AND ISNULL(ALLVISITLIST.DAYSFROMENROLLMENT,0) <> 0 AND ALLVISITLIST.REMINDERREQUIRED = 1 ");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery.Append("AND TO_CHAR((CRFDATA.ENROLLMENTDATE + ALLVISITLIST.DAYSFROMENROLLMENT),'mm/dd/yyyy') = (SELECT TO_CHAR(SYSDATE,'mm/dd/yyyy') FROM DUAL) ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery.Append("AND CONVERT(VARCHAR(23), dateadd(day,ALLVISITLIST.DAYSFROMENROLLMENT,CRFDATA.ENROLLMENTDATE), 101)  = (SELECT CONVERT(VARCHAR(23), GETDATE(), 101)) ");
                if (lstrSiteIds != "-10000")
                    lstrQuery.Append("AND SITE.SITEID IN (" + lstrSiteIds + " ) ");
                lstrQuery.Append(" AND CRFDATA.CRFOBJECTID NOT IN( ");
                lstrQuery.Append("SELECT d.CRFOBJECTID FROM CRFDATA a, SITE b, CRFVISITS c, VISITREMINDERLIST d, ");
                lstrQuery.Append("ALLVISITLIST e WHERE d.REMINDERDATE IS NOT NULL AND e.REMINDERREQUIRED = 1 AND e.VISITID = d.VISITID AND b.SITEID = a.SITEID AND c.CRFOBJECTID = a.CRFOBJECTID AND d.CRFOBJECTID = a.CRFOBJECTID ");
                lstrQuery.Append("AND c.VISITID = d.VISITID ");
                if (lstrSiteIds != "-10000")
                    lstrQuery.Append("AND b.SITEID IN (" + lstrSiteIds + " ) ");
                lstrQuery.Append(")  ANd  SITE.SITETYPE = 'E' UNION  SELECT b.SITEIDENTIFIER, a.CRFOBJECTID FROM CRFDATA a, SITE b, CRFVISITS c, VISITREMINDERLIST d,ALLVISITLIST e ");
                lstrQuery.Append("WHERE d.REMINDERDATE IS NOT NULL AND e.REMINDERREQUIRED = 1 AND e.VISITID = d.VISITID AND b.SITEID = a.SITEID AND c.CRFOBJECTID = a.CRFOBJECTID AND d.CRFOBJECTID = a.CRFOBJECTID ");
                lstrQuery.Append("AND c.VISITID = d.VISITID AND ");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery.Append(" TO_CHAR((d.REMINDERDATE),'mm/dd/yyyy') = (SELECT TO_CHAR(SYSDATE,'mm/dd/yyyy')FROM DUAL) ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery.Append(" CONVERT(VARCHAR(23), (d.REMINDERDATE), 101) = (SELECT CONVERT(VARCHAR(23), GETDATE(), 101)) ");
                if (lstrSiteIds != "-10000")
                    lstrQuery.Append("AND b.SITEID IN (" + lstrSiteIds + " ) ");
                lstrQuery.Append(" AND b.SITETYPE = 'E' ) A group by SITEIDENTIFIER ");

                dtblVisitReminder = objDBHelper.FillDataTable(lstrQuery.ToString());

                if (dtblVisitReminder.Rows.Count > 0)
                {
                    for (int i = 0; i < dtblVisitReminder.Rows.Count; i++)
                    {
                        int iSelectedIndex;
                        if (dtblEDCStatus.Select(" SITEIDENTIFIER = '" + dtblVisitReminder.Rows[i]["SITEIDENTIFIER"].ToString() + "' ").Count() > 0)
                        {
                            iSelectedIndex = dtblEDCStatus.Rows.IndexOf(dtblEDCStatus.Select(" SITEIDENTIFIER = '" + dtblVisitReminder.Rows[i]["SITEIDENTIFIER"].ToString() + "' ")[0]);
                            dtblEDCStatus.Rows[iSelectedIndex]["Visit Reminder"] = dtblVisitReminder.Rows[i]["VisitReminder"].ToString();
                        }
                    }

                }

                // lkbVisitReminder.Text
                List<string> lstrarrCategories = dtblEDCStatus.AsEnumerable().Select(row => row.Field<string>("SITEIDENTIFIER")).ToList();
                lstrarrCategories.Add("Total");

                dtblEDCStatus.Columns.Remove("SITEIDENTIFIER");
                List<string> lstrarrNames = (from dc in dtblEDCStatus.Columns.Cast<DataColumn>()
                                             select dc.ColumnName).ToList();
                lstrarrNames.Reverse();
                string lstrJsonCategories = string.Empty;
                string lstrJsonNames = string.Empty;

                JavaScriptSerializer objJSS = new JavaScriptSerializer();

                lstrJsonCategories = objJSS.Serialize(lstrarrCategories);
                lstrJsonNames = objJSS.Serialize(lstrarrNames);
                hdnEDCBySite.Value = lstrJsonCategories + '|' + lstrJsonNames;

                for (int i = lstrarrNames.Count - 1; i >= 0; i--)
                {
                    List<int> liarrDatas = dtblEDCStatus.AsEnumerable().Select(row => row.Field<Int32>(i)).ToList();
                    liarrDatas.Add(liarrDatas.Sum());
                    string lstrJsonDatas = string.Empty;
                    lstrJsonDatas = objJSS.Serialize(liarrDatas);
                    hdnEDCBySite.Value = hdnEDCBySite.Value + '|' + lstrJsonDatas;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }

            }
        }
        #endregion

        #region GetChartDetailsForIPMBySite
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetChartDetailsForIPMBySite()
       Description   : Method is used to Get the chart details For IPM by Site
       Author        : PY
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetChartDetailsForIPMBySite()
        {
            StringBuilder strSQL = new StringBuilder();
            DBHelper objDBHelper = null;

            User objUser = null;
            string lstrSiteIds = string.Empty;


            try
            {
                objUser = new User();
                lstrSiteIds = objUser.GetUserSiteIds(strTrialName, strLoginID);
                DataTable dtblIPMStatus = new DataTable();
                objDBHelper = new DBHelper(strTrialName);


                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL.Length = 0;
                    strSQL.Append(" SELECT NVL(count(DC.DSMDrugContainerID),0) \"Total\",  ");
                    strSQL.Append("NVL(count(DC.DSMDrugContainerID),0) - NVL(SUM(CASE DC.STATUS WHEN 'CREATED' THEN 1 ELSE 0 END),0)  \"Dispatched\",  ");
                    strSQL.Append("NVL(SUM(CASE DC.STATUS WHEN 'INTACT' THEN 1 ELSE 0 END),0) + NVL(SUM(CASE DC.STATUS WHEN 'ALLOCATED' THEN 1 ELSE 0 END),0) +  ");
                    strSQL.Append("NVL(SUM(CASE DC.STATUS WHEN 'DISPENSED' THEN 1 ELSE 0 END),0) + NVL(SUM(CASE DC.STATUS WHEN 'NOTUSED' THEN 1 ELSE 0 END),0) +  ");
                    strSQL.Append("NVL(SUM(CASE DC.STATUS WHEN 'DAMAGED' THEN 1 ELSE 0 END),0) \"Acknowledged\",  ");
                    strSQL.Append("NVL(SUM(CASE DC.STATUS WHEN 'DAMAGED' THEN 1 ELSE 0 END),0) \"Damage\",  ");
                    strSQL.Append("NVL(SUM(CASE DC.STATUS WHEN 'INTACT' THEN 1 ELSE 0 END),0) \"Available\", ");
                    strSQL.Append("NVL(SUM(CASE DC.STATUS WHEN 'ALLOCATED' THEN 1 ELSE 0 END),0) +  ");
                    strSQL.Append("NVL(SUM(CASE DC.STATUS WHEN 'DISPENSED' THEN 1 ELSE 0 END),0) +  ");
                    strSQL.Append("NVL(SUM(CASE DC.STATUS WHEN 'NOTUSED' THEN 1 ELSE 0 END),0) \"Dispensed\",  ");
                    strSQL.Append("SITEIDENTIFIER FROM DSMDRUGCONTAINER DC INNER JOIN SITE ON SITE.SITEID = DC.SITEID  ");
                    if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                    {
                        strSQL.Append(" AND SITE.SITEID IN (");
                        strSQL.Append(lstrSiteIds);
                        strSQL.Append(") ");
                    }
                    strSQL.Append("GROUP BY SITEIDENTIFIER   ");
                    dtblIPMStatus = objDBHelper.FillDataTable(strSQL.ToString());
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL.Length = 0;
                    strSQL.Append("SELECT ISNULL(count(DC.DSMDrugContainerID),0) 'Total', ");
                    strSQL.Append("ISNULL(count(DC.DSMDrugContainerID),0) - ISNULL(SUM(CASE DC.STATUS WHEN 'CREATED' THEN 1 ELSE 0 END),0)  'Dispatched', ");
                    strSQL.Append("ISNULL(SUM(CASE DC.STATUS WHEN 'INTACT' THEN 1 ELSE 0 END),0) + ");
                    strSQL.Append("ISNULL(SUM(CASE DC.STATUS WHEN 'ALLOCATED' THEN 1 ELSE 0 END),0) + ");
                    strSQL.Append("ISNULL(SUM(CASE DC.STATUS WHEN 'DISPENSED' THEN 1 ELSE 0 END),0) + ");
                    strSQL.Append("ISNULL(SUM(CASE DC.STATUS WHEN 'NOTUSED' THEN 1 ELSE 0 END),0) + ");
                    strSQL.Append("ISNULL(SUM(CASE DC.STATUS WHEN 'DAMAGED' THEN 1 ELSE 0 END),0) 'Acknowledged', ");
                    strSQL.Append("ISNULL(SUM(CASE DC.STATUS WHEN 'DAMAGED' THEN 1 ELSE 0 END),0) 'Damage',  ");
                    strSQL.Append("ISNULL(SUM(CASE DC.STATUS WHEN 'INTACT' THEN 1 ELSE 0 END),0) 'Available', ");
                    strSQL.Append("ISNULL(SUM(CASE DC.STATUS WHEN 'ALLOCATED' THEN 1 ELSE 0 END),0) + ");
                    strSQL.Append("ISNULL(SUM(CASE DC.STATUS WHEN 'DISPENSED' THEN 1 ELSE 0 END),0) + ");
                    strSQL.Append("ISNULL(SUM(CASE DC.STATUS WHEN 'NOTUSED' THEN 1 ELSE 0 END),0) 'Dispensed', ");
                    strSQL.Append("SITEIDENTIFIER FROM DSMDRUGCONTAINER DC INNER JOIN SITE ON SITE.SITEID = DC.SITEID ");
                    if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                    {
                        strSQL.Append(" AND SITE.SITEID IN (");
                        strSQL.Append(lstrSiteIds);
                        strSQL.Append(") ");
                    }
                    strSQL.Append("GROUP BY SITEIDENTIFIER   ");
                    dtblIPMStatus = objDBHelper.FillDataTable(strSQL.ToString());
                }

                string[] lstrarrNames = dtblIPMStatus.AsEnumerable().Select(row => row.Field<string>("SITEIDENTIFIER")).ToArray();

                dtblIPMStatus.Columns.Remove("SITEIDENTIFIER");

                string[] lstrarrCategories = (from dc in dtblIPMStatus.Columns.Cast<DataColumn>()
                                              select dc.ColumnName).ToArray();

                string lstrJsonCategories = string.Empty;
                string lstrJsonNames = string.Empty;

                JavaScriptSerializer objJSS = new JavaScriptSerializer();

                lstrJsonCategories = objJSS.Serialize(lstrarrCategories);
                lstrJsonNames = objJSS.Serialize(lstrarrNames);
                hdnIPMBySite.Value = lstrJsonCategories + '|' + lstrJsonNames;

                for (int i = 0; i < lstrarrNames.Length; i++)
                {
                    int[] liarrDatas = Array.ConvertAll(dtblIPMStatus.Rows[i].ItemArray, (p => Convert.ToInt32(p)));
                    string lstrJsonDatas = string.Empty;
                    lstrJsonDatas = objJSS.Serialize(liarrDatas);
                    hdnIPMBySite.Value = hdnIPMBySite.Value + '|' + lstrJsonDatas;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }

            }
        }
        #endregion
    }
}