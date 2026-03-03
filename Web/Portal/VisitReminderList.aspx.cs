/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Portal
File Name : VisitReminderList.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the Visit Reminder
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 09-May-2013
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
using System.Data;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Portal
{
    public partial class VisitReminderList : System.Web.UI.Page
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        public static string strSiteInfo = string.Empty;
        string strSearchDisp = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        private int intTotalRecords = 0;
        delegate void DelMethodWithParam(int strParam);
        public string strVisitReminderPermission = string.Empty;
        public string strPrintPermission = string.Empty;
        string strType = string.Empty;
        string strSiteIds = string.Empty;
        DataTable dtblSchedule = new DataTable();
        int intUpdateCount = 0;
        int intVisitCompletedCount = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                Initialize();
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = "1";
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    GetSiteIds();
                    if (strSearchValue != "" && strSearchValue.ToUpper() != "ALL")
                    {
                        strAdditionalWhereCondition = " where IsActive in (" + strSearchValue + ") ";
                        ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                   }
                    if (strSiteInfo != "")
                    {
                        strAdditionalWhereCondition = " and upper(SiteIdentifier) like upper('" + strSiteInfo + "')";
                        ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                    } 
                    ViewState["SortExpression"] = "SUBJECTID ASC";
                    cmdCreate.Visible = false;
                    cmdUpdate.Visible = false;
                    lblNote.Visible = false;
                    GetVisitReminderInfo(1);
                    dbgVisitReminderList.Attributes["SortExpression"] = "SUBJECTID ASC,";
                }
            }
            catch (Exception ExPageLoadUserList)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoadUserList);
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
            Role objRole = new Role();
            try
            {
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
                objRole = null;
                ldtblRole.Dispose();
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                CTAdmin objAdmin = new CTAdmin();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                if (Request["PageSelected"] != null)
                    ViewState["pstrType"] = Convert.ToString(Request["PageSelected"]);
                strType = Convert.ToString(ViewState["pstrType"]);
                if (strType == string.Empty)
                {
                    strType = "Normal";
                    ViewState["pstrType"] = strType;
                }

                DelMethodWithParam delParam = new DelMethodWithParam(GetVisitReminderInfo);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                if (Convert.ToString(Request["SiteInfo"]) != null)
                    strSiteInfo = Convert.ToString(Request["SiteInfo"]);                
                if (Convert.ToString(ViewState["strVisitReminderPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strVisitReminderPermission = ViewState["strVisitReminderPermission"].ToString();
                    strPrintPermission = ViewState["strPrintPermission"].ToString();
                }
                ViewState["SubjectVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "Subject");
                ViewState["InvestigatorVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "Investigator");
                objAdmin = null;
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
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
            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[37];
                strarrResourceId[0] = "RES_LNK_VISITREMINDER";
                strarrResourceId[1] = "RES_LBL_ALLVISRMLST_REMSTAT";
                strarrResourceId[2] = "RES_LBL_ENTRIESFOUND";
                strarrResourceId[3] = "RES_MSG_SELECTATLEASTONEAPPOINTMENTTOCREATE";
                strarrResourceId[4] = "RES_MSG_SELECTATLEASTONEAPPOINTMENTTOUPDATE";
                strarrResourceId[5] = "RES_MSG_PLZSELECTAPPOINTMENTDATEFORSUBJECT";
                strarrResourceId[6] = "RES_MSG_PLZSELECTAPPOINTMENTDURATIONFORSUBJECT";
                strarrResourceId[7] = "RES_MSG_PLZSELECTUSERFORSUBJECT";
                strarrResourceId[8] = "RES_MSG_INVALIDSITECRITERIAINSUBJECTID";
                strarrResourceId[9] = "RES_MSG_INVALIDSITECRITERIAININVESTIGATOR";
                strarrResourceId[10] = "RES_MSG_DATECANNOTLESSTHANTODAYSDATE";
                strarrResourceId[11] = "RES_LBL_APPOINTMENTCANNOTBECREATEDUPDATEDFORVISIT";
                strarrResourceId[12] = "RES_LBL_VISIT";
                strarrResourceId[13] = "RES_LBL_CREATEAPPOINTMENT";
                strarrResourceId[14] = "RES_LBL_UPDATEAPPOINTMENT";
                strarrResourceId[15] = "RES_LBL_FILTER";
                strarrResourceId[16] = "RES_LBL_RESET";
                strarrResourceId[17] = "RES_LBL_SITE";
                strarrResourceId[18] = "RES_LBL_ID";
                strarrResourceId[19] = "RES_LBL_VISITNAME";
                strarrResourceId[20] = "RES_LBL_VISITDATE";
                strarrResourceId[21] = "RES_LNK_OVERDUE";
                strarrResourceId[22] = "RES_LBL_APPOINTMENTDATE";
                strarrResourceId[23] = "RES_LBL_STARTTIME";
                strarrResourceId[24] = "RES_LBL_DURATION";
                strarrResourceId[25] = "RES_LBL_USER";
                strarrResourceId[26] = "RES_LBL_DAY";
                strarrResourceId[27] = "RES_LBL_DAYS";
                strarrResourceId[28] = "RES_LBL_DISPLAYSALLUSERS";
                strarrResourceId[29] = "RES_MSG_APPOINTMENTSCREATED";
                strarrResourceId[30] = "RES_MSG_APPOINTMENTSUPDATED";
                strarrResourceId[31] = "RES_MSG_APPOINTMENTSCHEDULEDPASTTIME";
                strarrResourceId[32] = "RES_MSG_SECTIONSUBMITTEDFORSUBJECT";
                strarrResourceId[33] = "RES_MSG_INVALIDDATEFORSUBJECT";
                strarrResourceId[34] = "RES_VISRMNDRLIST_PAGE_MSG";
                strarrResourceId[35] = "RES_LBL_REMINDER";
                strarrResourceId[36] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                this.Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["Heading"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["EntriesFound"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["EntriesFound"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdCreate.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                cmdUpdate.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                cmdFilter.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_SELECTATLEASTONEAPPOINTMENTTOCREATE"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_SELECTATLEASTONEAPPOINTMENTTOUPDATE"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_PLZSELECTAPPOINTMENTDATEFORSUBJECT"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString().Replace("%%1%%", Convert.ToString(ViewState["SubjectVal"]));
                ViewState["RES_MSG_PLZSELECTAPPOINTMENTDURATIONFORSUBJECT"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString().Replace("%%1%%", Convert.ToString(ViewState["SubjectVal"]));
                ViewState["RES_MSG_PLZSELECTUSERFORSUBJECT"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString().Replace("%%1%%", Convert.ToString(ViewState["SubjectVal"]));
                ViewState["RES_MSG_APPOINTMENTSCHEDULEDPASTTIME"] = dtblResources.Rows[31]["RESOURCEVALUE"].ToString().Replace("%%1%%", Convert.ToString(ViewState["SubjectVal"]));
                ViewState["RES_MSG_INVALIDSITECRITERIAINSUBJECTID"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_INVALIDSITECRITERIAININVESTIGATOR"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_DATECANNOTLESSTHANTODAYSDATE"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_APPOINTMENTCANNOTBECREATEDUPDATEDFORVISIT"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblNote.Text = Convert.ToString(ViewState["RES_LBL_APPOINTMENTCANNOTBECREATEDUPDATEDFORVISIT"]);
                ViewState["RES_LBL_VISIT"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SITE"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ID"] = ViewState["SubjectVal"] + " " + dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_VISITNAME"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_VISITDATE"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["RES_LNK_OVERDUE"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_APPOINTMENTDATE"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_STARTTIMECAPS"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DURATION"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_USER"] = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DAY"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DAYS"] = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DISPLAYSALLUSERS"] = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_APPOINTMENTSCREATED"] = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_APPOINTMENTSUPDATED"] = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_SECTIONSUBMITTEDFORSUBJECT"] = dtblResources.Rows[32]["RESOURCEVALUE"].ToString().Replace("%%1%%", Convert.ToString(ViewState["SubjectVal"]));
                ViewState["RES_MSG_INVALIDDATEFORSUBJECT"] = dtblResources.Rows[33]["RESOURCEVALUE"].ToString().Replace("%%1%%", Convert.ToString(ViewState["SubjectVal"]));
                ViewState["ForSubject"] = dtblResources.Rows[34]["RESOURCEVALUE"].ToString() + " " + Convert.ToString(ViewState["SubjectVal"]) + " ";
                lblHeading.Text = Convert.ToString(ViewState["Heading"]) + " " + System.DateTime.Now.ToUniversalTime().ToString("MM/dd/yyyy");
                dbgVisitReminderList.EmptyDataText = dtblResources.Rows[36]["RESOURCEVALUE"].ToString();
                dtblResources.Dispose();
                objGlobalization = null;
            }
            catch (Exception ExLocalization)
            {
                dtblResources.Dispose();
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSiteIds
        Description : This Method is used to get assigned site
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetSiteIds()
        {
            try
            {
                User objUser = new User();
                strSiteIds = objUser.GetUserSiteIds(strTrialName, strLoginID);
                objUser = null;
            }
            catch (Exception ExPrintVisitReminderList)
            {
                AccLogHandler.LogException(strTrialName, ExPrintVisitReminderList);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetUserList
        Description : This Method is used to get group list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetVisitReminderInfo(int pIntCurrentPage)
        {
            DataTable dtblVisitReminder = new DataTable();
            string strResourceDesc = string.Empty;
            StringBuilder lstrQuery = new StringBuilder();
            string pstrAdditionalWhereCondition = string.Empty;
            string pstrSortExpression = string.Empty;
            string lstrCrfObjectIds = string.Empty;
            int intStartNum = 0;
            int intEndNum = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                User objUser = new User();
                GetSiteIds();
                pstrAdditionalWhereCondition = Convert.ToString(ViewState["AdditionalWhereCondition"]);
                pstrSortExpression = Convert.ToString(ViewState["SortExpression"]);
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                //dtblVisitReminder = GetAllUserInfo(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                lstrQuery.Length = 0;
                #region "Visit Reminder Query"
                if (strType == "Normal")
                {
                    lstrQuery.Append("SELECT SITEID, SITEIDENTIFIER, SUBJECTID , VISITNAME, VISITID, CURRENTDATE, CRFOBJECTID, RANK FROM ");
                    lstrQuery.Append("(SELECT SITEID, SITEIDENTIFIER, SUBJECTID , VISITNAME, VISITID, CURRENTDATE, CRFOBJECTID, row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM ");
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
                    if (strSiteIds != "-10000")
                        lstrQuery.Append("AND SITE.SITEID IN (" + strSiteIds + " ) ");
                    lstrQuery.Append(" AND CRFDATA.CRFOBJECTID NOT IN( ");
                    lstrQuery.Append("SELECT d.CRFOBJECTID FROM CRFDATA a, SITE b, CRFVISITS c, VISITREMINDERLIST d, ");
                    lstrQuery.Append("ALLVISITLIST e WHERE d.REMINDERDATE IS NOT NULL AND e.REMINDERREQUIRED = 1 AND e.VISITID = d.VISITID AND b.SITEID = a.SITEID AND c.CRFOBJECTID = a.CRFOBJECTID AND d.CRFOBJECTID = a.CRFOBJECTID ");
                    lstrQuery.Append("AND c.VISITID = d.VISITID ");
                    if (strSiteIds != "-10000")
                        lstrQuery.Append("AND b.SITEID IN (" + strSiteIds + " ) ");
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
                    if (strSiteIds != "-10000")
                        lstrQuery.Append("AND b.SITEID IN (" + strSiteIds + " )  ");
                    lstrQuery.Append("  ) A where 1=1 ");
                    if (pstrAdditionalWhereCondition.Length > 0)
                        lstrQuery.Append(pstrAdditionalWhereCondition);
                    lstrQuery.Append("  ) B ");
                    //lstrQuery.Append(" WHERE RANK BETWEEN " + intStartNum.ToString() + " AND " + intEndNum);
                    //lstrQuery.Append(" Order By Rank ASC ");
                }
                else if (strType == "Weekly")
                {
                    lstrQuery.Append("SELECT SITEID, SITEIDENTIFIER, SUBJECTID, VISITNAME, VISITID, CURRENTDATE, VISITDATE, OVERDUEDAYS, STATUS, ORDERBYVISITDATE, CRFOBJECTID, ");
                    lstrQuery.Append("LOGINID, APPOINTMENTDATE, Rank FROM ");
                    lstrQuery.Append("(SELECT SITEID, SITEIDENTIFIER, SUBJECTID, VISITNAME, VISITID, CURRENTDATE, VISITDATE, OVERDUEDAYS, STATUS, ORDERBYVISITDATE, CRFOBJECTID, ");
                    lstrQuery.Append(" LOGINID, APPOINTMENTDATE,  row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery.Append(" WEEKLYREMINDERVIEW ");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery.Append(" [dbo].[WEEKLYREMINDERVIEW] ");
                    lstrQuery.Append(" WHERE 1 = 1 ");
                    if (strSiteIds != "-10000")
                        lstrQuery.Append("AND SITEID IN (" + strSiteIds + " ) ");
                    if (pstrAdditionalWhereCondition.Length > 0)
                        lstrQuery.Append(pstrAdditionalWhereCondition);
                    lstrQuery.Append(" ) A ");
                    //lstrQuery.Append(" WHERE RANK BETWEEN " + intStartNum.ToString() + " AND " + intEndNum);
                    //lstrQuery.Append(" Order By Rank ASC ");
                }
                else if (strType == "All")
                {
                    lstrQuery.Append("SELECT SITEID, SITEIDENTIFIER, SUBJECTID, VISITNAME, VISITID, CURRENTDATE, VISITDATE, OVERDUEDAYS, ORDERBYVISITDATE, CRFOBJECTID, Rank FROM ");
                    lstrQuery.Append("(");
                    lstrQuery.Append("SELECT SITEID, SITEIDENTIFIER, SUBJECTID, VISITNAME, VISITID, CURRENTDATE, VISITDATE, OVERDUEDAYS, ORDERBYVISITDATE, CRFOBJECTID, row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM ");
                    lstrQuery.Append("(");
                    lstrQuery.Append("SELECT SITE.SITEID,  SITE.SITEIDENTIFIER, CRFDATA.SUBJECTID ,ALLVISITLIST.VISITNAME AS VISITNAME, CRFVISITS.VISITID, ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        lstrQuery.Append("(SELECT TO_CHAR(SYSDATE,'mm/dd/yyyy')FROM DUAL) AS CURRENTDATE, ");
                        lstrQuery.Append("TO_CHAR((CRFDATA.ENROLLMENTDATE + ALLVISITLIST.DAYSFROMENROLLMENT),'mm/dd/yyyy') AS VISITDATE, ");
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        lstrQuery.Append("CONVERT(varchar(10),GETDATE(),101) AS CURRENTDATE, ");
                        lstrQuery.Append("CONVERT(varchar(10),DATEADD(dd,ALLVISITLIST.DAYSFROMENROLLMENT,CRFDATA.ENROLLMENTDATE),101) AS VISITDATE, ");
                    }
                    lstrQuery.Append("CASE WHEN UPPER(CRFVISITS.STATUS) = 'E' THEN ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        lstrQuery.Append("FLOOR((SELECT SYSDATE FROM DUAL) -(CRFDATA.ENROLLMENTDATE + ALLVISITLIST.DAYSFROMENROLLMENT)) ");
                        lstrQuery.Append("ELSE 0 END AS OVERDUEDAYS, UPPER(CRFVISITS.STATUS) AS STATUS, (CRFDATA.ENROLLMENTDATE + ALLVISITLIST.DAYSFROMENROLLMENT) AS ORDERBYVISITDATE, CRFDATA.CRFOBJECTID ");
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        lstrQuery.Append("FLOOR(DATEDIFF(dd,DATEADD(dd,ALLVISITLIST.DAYSFROMENROLLMENT,CRFDATA.ENROLLMENTDATE),GETDATE())) ");
                        lstrQuery.Append("ELSE 0 END AS OVERDUEDAYS, UPPER(CRFVISITS.STATUS) AS STATUS, DATEADD(dd,ALLVISITLIST.DAYSFROMENROLLMENT,CRFDATA.ENROLLMENTDATE) AS ORDERBYVISITDATE, CRFDATA.CRFOBJECTID ");
                    }
                    lstrQuery.Append("FROM CRFDATA ");
                    lstrQuery.Append("INNER JOIN CRFVISITS ON CRFVISITS.CRFOBJECTID = CRFDATA.CRFOBJECTID ");
                    lstrQuery.Append("INNER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = CRFVISITS.VISITID ");
                    lstrQuery.Append("INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery.Append("WHERE ALLVISITLIST.VISITTYPE IN(0,1) AND NVL(ALLVISITLIST.DAYSFROMENROLLMENT,0) <> 0 AND ALLVISITLIST.REMINDERREQUIRED = 1 ");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery.Append("WHERE ALLVISITLIST.VISITTYPE IN(0,1) AND ISNULL(ALLVISITLIST.DAYSFROMENROLLMENT,0) <> 0 AND ALLVISITLIST.REMINDERREQUIRED = 1 ");
                    //if (pstrAdditionalWhereCondition.Length > 0)
                    //    lstrQuery.Append(pstrAdditionalWhereCondition);
                    if (strSiteIds != "-10000")
                        lstrQuery.Append(" AND CRFDATA.SITEID IN (" + strSiteIds + " ) ");
                    lstrQuery.Append(" AND CRFDATA.CRFOBJECTID NOT IN( ");
                    lstrQuery.Append("SELECT d.CRFOBJECTID FROM CRFDATA a, SITE b, CRFVISITS c, VISITREMINDERLIST d, ALLVISITLIST e ");
                    lstrQuery.Append("WHERE d.REMINDERDATE IS NOT NULL AND e.REMINDERREQUIRED = 1 AND e.VISITID = d.VISITID AND b.SITEID = a.SITEID AND c.CRFOBJECTID = a.CRFOBJECTID AND d.CRFOBJECTID = a.CRFOBJECTID ");
                    lstrQuery.Append("AND c.VISITID = d.VISITID ");
                    //if (pstrAdditionalWhereCondition1.Length > 0)
                    //    lstrQuery.Append(pstrAdditionalWhereCondition1);
                    if (strSiteIds != "-10000")
                        lstrQuery.Append("AND a.SITEID IN (" + strSiteIds + " ) ");
                    lstrQuery.Append(") UNION  SELECT b.SITEID, b.SITEIDENTIFIER,a.SUBJECTID ,e.VISITNAME AS VISITNAME, d.VISITID , ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        lstrQuery.Append("(SELECT TO_CHAR(SYSDATE,'mm/dd/yyyy')FROM DUAL) AS CURRENTDATE, ");
                        lstrQuery.Append("TO_CHAR((d.REMINDERDATE),'mm/dd/yyyy') AS VISITDATE, ");
                        lstrQuery.Append("CASE WHEN UPPER(c.STATUS) = 'E' THEN FLOOR((SELECT SYSDATE FROM DUAL) -d.REMINDERDATE) ");
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        lstrQuery.Append("CONVERT(varchar(10),GETDATE(),101) AS CURRENTDATE, ");
                        lstrQuery.Append("CONVERT(varchar(10),d.REMINDERDATE,101) AS VISITDATE, ");
                        lstrQuery.Append("CASE WHEN UPPER(c.STATUS) = 'E' THEN FLOOR(DATEDIFF(dd,d.REMINDERDATE,GETDATE())) ");
                    }
                    lstrQuery.Append("ELSE 0 END AS OVERDUEDAYS, UPPER(c.STATUS) AS STATUS, d.REMINDERDATE AS ORDERBYVISITDATE, a.CRFOBJECTID  ");
                    lstrQuery.Append(" FROM CRFDATA a, SITE b, CRFVISITS c, VISITREMINDERLIST d,ALLVISITLIST e ");
                    lstrQuery.Append("WHERE d.REMINDERDATE IS NOT NULL AND e.REMINDERREQUIRED = 1 AND e.VISITID = d.VISITID AND b.SITEID = a.SITEID AND c.CRFOBJECTID = a.CRFOBJECTID AND d.CRFOBJECTID = a.CRFOBJECTID ");
                    lstrQuery.Append("AND c.VISITID = d.VISITID ");
                    //if (pstrAdditionalWhereCondition1.Length > 0)
                    //    lstrQuery.Append(pstrAdditionalWhereCondition1);
                    if (strSiteIds != "-10000")
                        lstrQuery.Append("AND a.SITEID IN (" + strSiteIds + " ) ");
                    lstrQuery.Append(") A  WHERE 1= 1 ");
                    if (pstrAdditionalWhereCondition.Length > 0)
                        lstrQuery.Append(pstrAdditionalWhereCondition);
                    lstrQuery.Append(") B ");
                    //lstrQuery.Append(" WHERE RANK BETWEEN " + intStartNum.ToString() + " AND " + intEndNum);
                    //lstrQuery.Append(" Order By Rank ASC ");
                }
                #endregion "Visit Reminder Query"
                dtblVisitReminder = objDBHelper.FillDataTable(lstrQuery.ToString());
                intTotalRecords = dtblVisitReminder.Rows.Count;
                lstrQuery.Append(" WHERE RANK BETWEEN " + intStartNum.ToString() + " AND " + intEndNum);
                lstrQuery.Append(" Order By Rank ASC ");
                dtblVisitReminder = objDBHelper.FillDataTable(lstrQuery.ToString());
                if (strType == "Weekly")
                {
                    if (dtblVisitReminder.Rows.Count > 0)
                    {
                        for (int lintLoop = 0; lintLoop < dtblVisitReminder.Rows.Count; lintLoop++)
                        {
                            lstrCrfObjectIds = lstrCrfObjectIds + Convert.ToString(dtblVisitReminder.Rows[lintLoop]["CRFOBJECTID"]) + ",";
                        }
                        lstrCrfObjectIds = lstrCrfObjectIds.TrimEnd(',');
                        GetCalendarSchedule(lstrCrfObjectIds);
                    }
                }
                //GetCalendarSchedule
                lblHeading.Text = Convert.ToString(ViewState["Heading"]) + " " + System.DateTime.Now.ToUniversalTime().ToString("MM/dd/yyyy") + " (" + intTotalRecords.ToString() + ")";
                //lblFound.Text = Convert.ToString(ViewState["EntriesFound"]) + " : " + intTotalRecords.ToString();
                dbgVisitReminderList.Columns[5].HeaderText = ViewState["RES_LBL_APPOINTMENTDATE"].ToString();
                dbgVisitReminderList.Columns[6].HeaderText = ViewState["RES_LBL_STARTTIMECAPS"].ToString();
                dbgVisitReminderList.Columns[7].HeaderText = ViewState["RES_LBL_DURATION"].ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgVisitReminderList.DataSource = dtblVisitReminder;
                dbgVisitReminderList.DataBind();
                cmdCreate.Visible = false;
                cmdUpdate.Visible = false;
                lblNote.Visible = false;
                if (strType == "Normal")
                {
                    dbgVisitReminderList.Columns[3].Visible = false;
                    dbgVisitReminderList.Columns[4].Visible = false;
                    dbgVisitReminderList.Columns[5].Visible = false;
                    dbgVisitReminderList.Columns[6].Visible = false;
                    dbgVisitReminderList.Columns[7].Visible = false;
                    dbgVisitReminderList.Columns[8].Visible = false;
                }
                else if (strType == "All")
                {
                    dbgVisitReminderList.Columns[5].Visible = false;
                    dbgVisitReminderList.Columns[6].Visible = false;
                    dbgVisitReminderList.Columns[7].Visible = false;
                    dbgVisitReminderList.Columns[8].Visible = false;
                }
                else if (strType == "Weekly")
                {
                    dbgVisitReminderList.Columns[5].HeaderText = ViewState["RES_LBL_APPOINTMENTDATE"].ToString();
                    dbgVisitReminderList.Columns[6].HeaderText = ViewState["RES_LBL_STARTTIMECAPS"].ToString();
                    dbgVisitReminderList.Columns[7].HeaderText = ViewState["RES_LBL_DURATION"].ToString();
                    lblNote.Visible = true;
                    cmdCreate.Visible = true;
                    cmdUpdate.Visible = true;
                    if (intUpdateCount <= 0)
                        cmdUpdate.Visible = false;
                    if (intUpdateCount == intVisitCompletedCount)
                        cmdUpdate.Visible = false;
                    if (dbgVisitReminderList.Rows.Count == intVisitCompletedCount)
                        cmdCreate.Visible = false;
                }
                dtblVisitReminder.Dispose();
                objDBHelper = null;
                objUser = null;
            }
            catch (Exception ExGetUserList)
            {
                dtblVisitReminder.Dispose();
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetUserList);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Reset
        Description : This Method is used to reset the selection
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Reset()
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            ViewState["txtSiteIdentifier"] = string.Empty;
            ViewState["txtSubjectId"] = string.Empty;
            ViewState["txtVisitName"] = string.Empty;
            ViewState["txtVisitDate"] = string.Empty;
            ViewState["txtAppointmentDate"] = string.Empty;
            ViewState["txtUser"] = string.Empty;
            GetVisitReminderInfo(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterUsers
        Description : This Method is used to filter the user list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterReminder()
        {
            strAdditionalWhereCondition = string.Empty;
            string strSearchText = string.Empty;
            GridViewRow gvRow = dbgVisitReminderList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtSiteIdentifier = (TextBox)gvRow.Cells[0].FindControl("txtSiteIdentifier");
                TextBox txtSubjectId = (TextBox)gvRow.Cells[1].FindControl("txtSubjectId");
                TextBox txtVisitName = (TextBox)gvRow.Cells[2].FindControl("txtVisitName");
                TextBox txtVisitDate = (TextBox)gvRow.Cells[3].FindControl("txtVisitDate");
                TextBox txtAppointmentDate = (TextBox)gvRow.Cells[5].FindControl("txtAppointmentDate");
                TextBox txtUser = (TextBox)gvRow.Cells[8].FindControl("txtUser");
                if (txtSiteIdentifier.Text.Trim() != string.Empty)
                {
                    strSearchText = txtSiteIdentifier.Text.Replace('*', '%');
                    strAdditionalWhereCondition = " and upper(SiteIdentifier) like upper('" + strSearchText + "') ";
                }
                ViewState["txtSiteIdentifier"] = txtSiteIdentifier.Text.Trim();
                if (txtSubjectId.Text.Trim() != string.Empty)
                {
                    strSearchText = txtSubjectId.Text.Replace('*', '%');
                    string[] lstrarrSubjectIDs = strSearchText.Split(',');
                    strSearchText = string.Empty;
                    for (int lintSubLoop = 0; lintSubLoop < lstrarrSubjectIDs.Length; lintSubLoop++)
                    {
                        strSearchText = strSearchText + " SubjectID like ('" + lstrarrSubjectIDs[lintSubLoop] + "')" + " OR ";
                    }
                    if (strSearchText != string.Empty)
                    {
                        strSearchText = strSearchText.Trim();
                        strSearchText = strSearchText.Substring(0, strSearchText.Length - 3);
                    }
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and (" + strSearchText + " )";

                }
                ViewState["txtSubjectId"] = txtSubjectId.Text.Trim();
                if (txtVisitName.Text.Trim() != string.Empty)
                {
                    strSearchText = txtVisitName.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and upper(VISITNAME) like upper('" + strSearchText + "') ";
                }

                if (txtVisitDate.Text.Trim() != string.Empty)
                {
                    strSearchText = txtVisitDate.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and VISITDATE like '" + strSearchText + "' ";
                }

                if (txtAppointmentDate.Text.Trim() != string.Empty)
                {
                    strSearchText = txtAppointmentDate.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and APPOINTMENTDATE like '" + strSearchText + "' ";
                }

                if (txtUser.Text.Trim() != string.Empty)
                {
                    strSearchText = txtUser.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and upper(LOGINID) like upper('" + strSearchText + "') ";
                }
                ViewState["txtVisitName"] = txtVisitName.Text.Trim();
                ViewState["txtVisitDate"] = txtVisitDate.Text.Trim();
                ViewState["txtAppointmentDate"] = txtAppointmentDate.Text.Trim();
                ViewState["txtUser"] = txtUser.Text.Trim();
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetVisitReminderInfo(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void dbgVisitReminderList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lkbSite = (LinkButton)e.Row.Cells[0].FindControl("lkbSite");
                    LinkButton lkbSubject = (LinkButton)e.Row.Cells[1].FindControl("lkbSubject");
                    LinkButton lkbVisitName = (LinkButton)e.Row.Cells[2].FindControl("lkbVisitName");
                    LinkButton lkbVisitDate = (LinkButton)e.Row.Cells[3].FindControl("lkbVisitDate");
                    LinkButton lkbOverDue = (LinkButton)e.Row.Cells[4].FindControl("lkbOverDue");
                    Label lblAppointmentDate = (Label)e.Row.Cells[5].FindControl("lblAppointmentDate");
                    Label lblStateTime = (Label)e.Row.Cells[6].FindControl("lblStateTime");
                    Label lblDuration = (Label)e.Row.Cells[7].FindControl("lblDuration");
                    Label lblUser = (Label)e.Row.Cells[8].FindControl("lblUser");
                    lkbSite.Text = Convert.ToString(ViewState["RES_LBL_SITE"]);
                    lkbSubject.Text = Convert.ToString(ViewState["RES_LBL_ID"]);
                    lkbVisitName.Text = Convert.ToString(ViewState["RES_LBL_VISIT"]);
                    lkbVisitDate.Text = Convert.ToString(ViewState["RES_LBL_VISITDATE"]);
                    lkbOverDue.Text = Convert.ToString(ViewState["RES_LNK_OVERDUE"]);
                    lblAppointmentDate.Text = Convert.ToString(ViewState["RES_LBL_APPOINTMENTDATE"]);
                    lblStateTime.Text = Convert.ToString(ViewState["RES_LBL_STARTTIMECAPS"]);
                    lblDuration.Text = Convert.ToString(ViewState["RES_LBL_DURATION"]);
                    lblUser.Text = Convert.ToString(ViewState["RES_LBL_USER"]);

                    TextBox txtSiteIdentifier = (TextBox)e.Row.Cells[0].FindControl("txtSiteIdentifier");
                    TextBox txtSubjectId = (TextBox)e.Row.Cells[1].FindControl("txtSubjectId");
                    TextBox txtVisitName = (TextBox)e.Row.Cells[2].FindControl("txtVisitName");
                    TextBox txtVisitDate = (TextBox)e.Row.Cells[3].FindControl("txtVisitDate");
                    TextBox txtAppointmentDate = (TextBox)e.Row.Cells[5].FindControl("txtAppointmentDate");
                    TextBox txtUser = (TextBox)e.Row.Cells[8].FindControl("txtUser");

                    txtSiteIdentifier.Text = Convert.ToString(ViewState["txtSiteIdentifier"]);
                    txtSubjectId.Text = Convert.ToString(ViewState["txtSubjectId"]);
                    txtVisitName.Text = Convert.ToString(ViewState["txtVisitName"]);
                    txtVisitDate.Text = Convert.ToString(ViewState["txtVisitDate"]);
                    txtAppointmentDate.Text = Convert.ToString(ViewState["txtAppointmentDate"]);
                    txtUser.Text = Convert.ToString(ViewState["txtUser"]);
                    txtVisitDate.Attributes.Add("readonly", "readonly");
                    txtAppointmentDate.Attributes.Add("readonly", "readonly");
                    Image imgVisitCal = (Image)e.Row.Cells[3].FindControl("imgVisitCal");
                    Image imgAppCal = (Image)e.Row.Cells[5].FindControl("imgAppCal");
                    imgVisitCal.Attributes.Add("onmouseover", "javascript:return fnInitCalendar(this, '" + txtVisitDate.ClientID + "', 'style=instance=single,close=true', '6')");
                    imgAppCal.Attributes.Add("onmouseover", "javascript:return fnInitCalendar(this, '" + txtAppointmentDate.ClientID + "', 'style=instance=single,close=true', '6')");
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string lstrStatus = string.Empty;

                    Label lblSiteIdentifier = (Label)e.Row.Cells[0].FindControl("lblSiteIdentifier");
                    HiddenField hinhSiteId = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteId");
                    HiddenField hinhCurrentDate = (HiddenField)e.Row.Cells[0].FindControl("hinhCurrentDate");

                    LinkButton lnkSubjectId = (LinkButton)e.Row.Cells[1].FindControl("lnkSubjectId");
                    HiddenField hinhcrfObjectIdId = (HiddenField)e.Row.Cells[1].FindControl("hinhcrfObjectIdId");
                    Label lblVisitName = (Label)e.Row.Cells[2].FindControl("lblVisitName");
                    HiddenField hinVisitId = (HiddenField)e.Row.Cells[2].FindControl("hinVisitId");

                    Label lblVisitDate = (Label)e.Row.Cells[3].FindControl("lblVisitDate");
                    Label lblOverDue = (Label)e.Row.Cells[4].FindControl("lblOverDue");


                    CheckBox chkUpdateApp = (CheckBox)e.Row.Cells[5].FindControl("chkUpdateApp");
                    chkUpdateApp.Visible = false;
                    TextBox txtAppDate = (TextBox)e.Row.Cells[5].FindControl("txtAppDate");
                    txtAppDate.Attributes.Add("readonly", "readonly");
                    Image imgCal = (Image)e.Row.Cells[5].FindControl("imgCal");
                    Label lblVisitCompleted = (Label)e.Row.Cells[5].FindControl("lblVisitCompleted");
                    HiddenField hinhStatus = (HiddenField)e.Row.Cells[5].FindControl("hinhStatus");

                    DropDownList cboStartHour = (DropDownList)e.Row.Cells[6].FindControl("cboStartHour");
                    DropDownList cboStartMin = (DropDownList)e.Row.Cells[6].FindControl("cboStartMin");
                    DropDownList cboDurationHour = (DropDownList)e.Row.Cells[7].FindControl("cboDurationHour");
                    DropDownList cboDurationMin = (DropDownList)e.Row.Cells[7].FindControl("cboDurationMin");

                    HiddenField hinhLoginId = (HiddenField)e.Row.Cells[8].FindControl("hinhLoginId");
                    TextBox txtLoginId = (TextBox)e.Row.Cells[8].FindControl("txtLoginId");
                    txtLoginId.Attributes.Add("readonly", "readonly");
                    Button cmdSelectUser = (Button)e.Row.Cells[8].FindControl("cmdSelectUser");

                    lblSiteIdentifier.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    hinhSiteId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    hinhCurrentDate.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CURRENTDATE"));
                    lnkSubjectId.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTID"));
                    hinhcrfObjectIdId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CRFOBJECTID"));
                    lblVisitName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITNAME"));
                    hinVisitId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITID"));
                    if (strType != "Normal")
                    {
                        lblVisitDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITDATE"));
                        if (Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "OVERDUEDAYS")) > 0)
                        {
                            if (Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "OVERDUEDAYS")) == 1)
                                lblOverDue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "OVERDUEDAYS")) + " " + Convert.ToString(ViewState["RES_LBL_DAY"]);
                            else
                                lblOverDue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "OVERDUEDAYS")) + " " + Convert.ToString(ViewState["RES_LBL_DAYS"]);
                        }
                    }
                    if (strType == "Weekly")
                    {
                        lstrStatus = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));
                        hinhStatus.Value = lstrStatus;
                        if (lstrStatus == "I" || lstrStatus == "C" || lstrStatus == "R")
                        {
                            lblVisitCompleted.Visible = true;
                            intVisitCompletedCount = intVisitCompletedCount + 1;
                            imgCal.Visible = false;
                            cboStartHour.Enabled = false;
                            cboStartMin.Enabled = false;
                            cboDurationHour.Enabled = false;
                            cboDurationMin.Enabled = false;
                            cmdSelectUser.Visible = false;
                            chkUpdateApp.Visible = false;
                        }
                        else
                        {
                            lblVisitCompleted.Visible = false;
                            imgCal.Visible = true;
                            imgCal.Attributes.Add("onmouseover", "javascript:return fnInitCalendar(this, '" + txtAppDate.ClientID + "', 'style=instance=single,close=true', '6')");
                            cboStartHour.Enabled = true;
                            cboStartMin.Enabled = true;
                            cboDurationHour.Enabled = true;
                            cboDurationMin.Enabled = true;
                            cmdSelectUser.Visible = true;
                            cmdSelectUser.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtLoginId.ClientID + "','" + hinhLoginId.ClientID + "');");
                            cmdSelectUser.ToolTip = Convert.ToString(ViewState["RES_LBL_DISPLAYSALLUSERS"]);
                        }
                        if (dtblSchedule.Rows.Count > 0)
                        {
                            for (int lintLoop = 0; lintLoop < dtblSchedule.Rows.Count; lintLoop++)
                            {
                                if (Convert.ToInt32(hinVisitId.Value) == Convert.ToInt32(dtblSchedule.Rows[lintLoop]["VISITID"]) && Convert.ToInt32(hinhcrfObjectIdId.Value) == Convert.ToInt32(dtblSchedule.Rows[lintLoop]["CRFOBJECTID"]))
                                {
                                    chkUpdateApp.Visible = true;
                                    intUpdateCount = intUpdateCount + 1;
                                    txtAppDate.Text = Convert.ToString(dtblSchedule.Rows[lintLoop]["STARTEVENTDATE"]);
                                    string[] ScheduledHourMin = Convert.ToString(dtblSchedule.Rows[lintLoop]["STARTTIME"]).Split(':');
                                    cboStartHour.SelectedValue = Convert.ToString(ScheduledHourMin[0]);
                                    cboStartMin.SelectedValue = Convert.ToString(ScheduledHourMin[1]);
                                    int lintScheduledDuration = Convert.ToInt32(dtblSchedule.Rows[lintLoop]["DURATION"]);
                                    int lintDurationHour = Convert.ToInt32(lintScheduledDuration / 60);
                                    int lintDurationMin = lintScheduledDuration - lintDurationHour * 60;
                                    cboDurationHour.SelectedValue = lintDurationHour.ToString();
                                    cboDurationMin.SelectedValue = lintDurationMin.ToString();
                                    txtLoginId.Text = Convert.ToString(dtblSchedule.Rows[lintLoop]["LOGINID"]);
                                }
                            }
                        }
                    }
                    //if (strVisitReminderPermission == "1")
                    //lnkSubjectId.NavigateUrl = "~/CRF/SectionCRF.aspx?CRFOBJECTID=" + hinhcrfObjectIdId.Value;
                }
            }
            catch (Exception ExdbgUserListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgUserListRowDataBound);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CreateCalendarSchedule
        Description : This Method is used to sort the Create Calendar Schedule for visit reminder
        Author : GOWRISHANKAR S
        Arguments : strUserLoginID, strAppointmentValues
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string CreateCalendarSchedule(string strAppointmentValues)
        {
            string strAppointmentTo = string.Empty;
            string strEventStartDate = string.Empty;
            string strStartTime = string.Empty;
            string strDuration = string.Empty;
            double dblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            int CRFObjectId = 0;
            int VisitId = 0;
            string strVisitName = string.Empty;
            string strValue = string.Empty;
            string strQuery = string.Empty;
            string strEventId = string.Empty;
            string strEventName = string.Empty;
            string strEventDescription = string.Empty;
            string strReturnValue = string.Empty;
            double dblTimeZoneDiffMins = 0;
            double DaysDiff = 0;
            int RecCount = 0;
            string strSubjectId = string.Empty;
            int lintExecuteResult = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                string[] strIndRecords = strAppointmentValues.Split('$');
                string[] strIndValues;
                for (int i = 0; i < strIndRecords.Length; i++)
                {
                    strIndValues = Convert.ToString(strIndRecords[i]).Split('~');
                    strEventStartDate = Convert.ToString(strIndValues[0]);
                    strStartTime = Convert.ToString(strIndValues[1]);
                    strDuration = Convert.ToString(strIndValues[2]);
                    strAppointmentTo = Convert.ToString(strIndValues[3]);
                    CRFObjectId = Convert.ToInt32(strIndValues[4]);
                    VisitId = Convert.ToInt32(strIndValues[5]); ;
                    strVisitName = Convert.ToString(strIndValues[6]); ;
                    strQuery = "SELECT SUBJECTID FROM CRFDATA WHERE CRFOBJECTID = " + Convert.ToString(CRFObjectId);
                    strSubjectId = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                    strQuery = "SELECT Count(CRFOBJECTID) FROM CRFVISITS WHERE CRFOBJECTID = " + Convert.ToString(CRFObjectId) + " AND VISITID = " + Convert.ToString(VisitId) + " AND Status IN('I','C')";
                    RecCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                    if (RecCount > 0)
                    {
                        strReturnValue = strReturnValue + ", " + Convert.ToString(ViewState["RES_MSG_SECTIONSUBMITTEDFORSUBJECT"]) + " " + strSubjectId + " - " + strVisitName;
                    }
                    else
                    {
                        dblTimeZoneDiffMins = (dblTimeDiff * 60) / 1440;
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strQuery = "SELECT TO_CHAR(TO_DATE('" + strEventStartDate + "','mm/dd/yyyy HH24:mi') - " + dblTimeZoneDiffMins + ",'mm/dd/yyyy HH24:mi') AS EventStartDate FROM dual";
                            strEventStartDate = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                            strQuery = "SELECT ROUND(SYSDATE - TO_DATE('" + strEventStartDate + "','mm/dd/yyyy HH24:mi'),3) FROM dual";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery = "SELECT DATEDIFF(d,CONVERT(DATETIME, '" + strEventStartDate + "', 110) - " + dblTimeZoneDiffMins + ",GETDATE())";
                        DaysDiff = Convert.ToDouble(objDBHelper.ExecuteScalar(strQuery));
                        if (DaysDiff >= 1)
                        {
                            strReturnValue = strReturnValue + ", " + Convert.ToString(ViewState["RES_MSG_INVALIDDATEFORSUBJECT"]) + " " + strSubjectId + " - " + strVisitName;
                        }
                        else
                        {
                            strQuery = "SELECT COUNT(*) FROM CALENDARSCHEDULE WHERE CRFOBJECTID = " + Convert.ToString(CRFObjectId) + " AND VISITID = " + Convert.ToString(VisitId);
                            RecCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                            strEventName = strVisitName + Convert.ToString(ViewState["ForSubject"]) + " : " + strSubjectId;
                            strEventDescription = strEventName;
                            if (RecCount == 0)
                            {
                                strQuery = string.Empty;
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                {
                                    strQuery = "INSERT INTO CALENDARSCHEDULE(EVENTID,LOGINID,EVENTNAME,SENDERLOGINID,TYPE,STARTEVENTDATE,STARTTIME,DURATION,EVENTDESCRIPTION,REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS,REMINDTIME,MEETINGID,ISDELETED,CRFOBJECTID,VISITID) ";
                                    strQuery = strQuery + "VALUES(EVENTID.NEXTVAL,'" + strAppointmentTo + "','" + strEventName + "','" + strLoginID + "','v',TO_DATE('" + strEventStartDate + "','MM/DD/YYYY HH24:MI'),'" + strStartTime + "'," + strDuration + ",'" + strEventDescription + "','','',0,0,0," + Convert.ToString(CRFObjectId) + "," + Convert.ToString(VisitId) + ")";
                                }
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                {
                                    strQuery = "INSERT INTO CALENDARSCHEDULE(EVENTID,LOGINID,EVENTNAME,SENDERLOGINID,TYPE,STARTEVENTDATE,STARTTIME,DURATION,EVENTDESCRIPTION,REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS,REMINDTIME,MEETINGID,ISDELETED,CRFOBJECTID,VISITID,RepeatUntilDate) ";
                                    strQuery = strQuery + "VALUES(NEXT VALUE FOR EVENTID,'" + strAppointmentTo + "','" + strEventName + "','" + strLoginID + "','v',CONVERT(DATETIME,'" + strEventStartDate + "',110),'" + strStartTime + "'," + strDuration + ",'" + strEventDescription + "','','',0,0,0," + Convert.ToString(CRFObjectId) + "," + Convert.ToString(VisitId) + ",CONVERT(DATETIME,'" + strEventStartDate + "',110))";
                                }
                            }
                            else
                            {
                                strQuery = string.Empty;
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    strQuery = "UPDATE CALENDARSCHEDULE SET LOGINID = '" + strAppointmentTo + "', SENDERLOGINID = '" + strLoginID + "', STARTEVENTDATE = TO_DATE('" + strEventStartDate + "','MM/DD/YYYY HH24:MI'), ";
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    strQuery = "UPDATE CALENDARSCHEDULE SET LOGINID = '" + strAppointmentTo + "', SENDERLOGINID = '" + strLoginID + "', STARTEVENTDATE = CONVERT(DATETIME,'" + strEventStartDate + "',110), ";
                                strQuery = strQuery + "STARTTIME = '" + strStartTime + "', DURATION = " + strDuration + " WHERE CRFOBJECTID = '" + Convert.ToString(CRFObjectId) + "' AND VISITID = '" + Convert.ToString(VisitId) + "'";
                            }
                            lintExecuteResult = objDBHelper.ExecuteNonQuery(strQuery);
                        }  // End of DaysDiff check
                    }
                }  // End of for loop
                if (strReturnValue.Length > 0)
                    strReturnValue = strReturnValue.Substring(1, strReturnValue.Trim().Length - 1);
                objDBHelper = null;
                return strReturnValue;
            }
            catch (Exception ExCreateCalendarSchedule)
            {
                AccLogHandler.LogMessage(strTrialName, ExCreateCalendarSchedule.ToString());
                return strReturnValue;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCalendarSchedule
        Description : This Method is used to sort the get Calendar Schedule for visit reminder
        Author : GOWRISHANKAR S
        Arguments : strUserLoginID, strAppointmentValues
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetCalendarSchedule(string strCrfObjectIds)
        {
            StringBuilder strLoginIds = new StringBuilder();
            StringBuilder strQuery = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append("SELECT LOGINID, TO_CHAR(STARTEVENTDATE,'MM/DD/YYYY') AS STARTEVENTDATE, STARTTIME, DURATION, CALENDARSCHEDULE.CRFOBJECTID, ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append("SELECT LOGINID, CONVERT(VARCHAR(23), STARTEVENTDATE, 101) AS STARTEVENTDATE, STARTTIME, DURATION, CALENDARSCHEDULE.CRFOBJECTID, ");
                strQuery.Append("CALENDARSCHEDULE.VISITID ");
                strQuery.Append("FROM CALENDARSCHEDULE ");
                strQuery.Append("INNER JOIN CRFVISITS ON  CRFVISITS.CRFOBJECTID=CALENDARSCHEDULE.CRFOBJECTID ");
                strQuery.Append("AND CRFVISITS.VISITID=CALENDARSCHEDULE.VISITID ");
                strQuery.Append("WHERE CALENDARSCHEDULE.ISDELETED = 0 AND CALENDARSCHEDULE.CRFOBJECTID IN(" + strCrfObjectIds + ")");
                strQuery.Append("ORDER BY CALENDARSCHEDULE.CRFOBJECTID, CALENDARSCHEDULE.VISITID ");
                dtblSchedule = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetCalendarSchedule)
            {
                AccLogHandler.LogMessage(strTrialName, ExGetCalendarSchedule.ToString());
            }
        }

        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the user list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgVisitReminderList, e));
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the user list
        Author : GOWRISHANKAR S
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
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpressions
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            GetVisitReminderInfo(1);
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the user list
        Author : GOWRISHANKAR S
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
        Author : GOWRISHANKAR S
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
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            string[] sortColumns = pstrSortExpression.Split(',');
            for (int i = 0; i < dbgRow.Cells.Count; i++)
            {
                int indx = 0;
                foreach (Control ctrl in dbgRow.Cells[i].Controls)
                {
                    if (ctrl is LinkButton)
                        break;
                    indx++;
                }
                if (dbgRow.Cells[i].Controls.Count > indx)
                {
                    if (dbgRow.Cells[i].Controls.Count > 0 && dbgRow.Cells[i].Controls[indx] is LinkButton)
                    {
                        string sortOrder;
                        int sortOrderNo;
                        string column = ((LinkButton)dbgRow.Cells[i].Controls[indx]).CommandArgument;
                        //((LinkButton)dbgRow.Cells[i].Controls[indx]).CssClass = "LinkStyleBold";
                        SearchSortExpression(sortColumns, column, out sortOrder, out sortOrderNo);
                        if (sortOrderNo > 0)
                        {
                            if (sortOrder.Equals("ASC"))
                            {
                                System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                                imgUp.ImageUrl = "~/images/SortUp.png";
                                Table tbl = new Table();
                                TableRow tblrow = new TableRow();
                                TableCell tblcell = new TableCell();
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
        }
        #endregion "Sorting Methods"

        private bool GetSelectedDateTimeStatus(string MeetingDate, string MeetingStartTime)
        {
            string lstrSqlQuery = string.Empty;
            double Count = 0;
            string ftzdiff = Convert.ToString(Session["TimeDiffGMT"]);
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSqlQuery = "SELECT round((TO_DATE('" + MeetingDate + " " + MeetingStartTime + "','mm/dd/yyyy HH24:mi') - (" + ftzdiff + "*60)/1440)-(sysdate - (" + ftzdiff + "*60)/1440),2) as Count FROM dual";
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSqlQuery = "SELECT DATEDIFF(d,GETUTCDATE(),DateAdd(mi,-(" + ftzdiff + "*60),CONVERT(DateTime,'" + MeetingDate + " " + MeetingStartTime + "',110)))";
                Count = Convert.ToDouble(objDBHelper.ExecuteScalar(lstrSqlQuery));
                if (Count < 0)
                    return false;
                return true;
            }
            catch (Exception ExGetSelectedDateTimeStatus)
            {
                AccLogHandler.LogException(strTrialName, ExGetSelectedDateTimeStatus);
                return false;
            }
            finally
            {
            }
        }
        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            string lstrAppDate = string.Empty;
            string lstrSendToApp = string.Empty;
            string lstrEventStartTime = string.Empty;
            int lintDurationTime = 0;
            string lstrReturn = string.Empty;
            int lintverifydata = 1;
            string strAppMessage = string.Empty;
            foreach (GridViewRow dbgRow in dbgVisitReminderList.Rows)
            {
                DropDownList cboStartHour = (DropDownList)dbgRow.FindControl("cboStartHour");
                DropDownList cboStartMin = (DropDownList)dbgRow.FindControl("cboStartMin");
                DropDownList cboDurationHour = (DropDownList)dbgRow.FindControl("cboDurationHour");
                DropDownList cboDurationMin = (DropDownList)dbgRow.FindControl("cboDurationMin");
                TextBox txtLoginId = (TextBox)dbgRow.FindControl("txtLoginId");
                HiddenField hinhcrfObjectIdId = (HiddenField)dbgRow.FindControl("hinhcrfObjectIdId");
                HiddenField hinVisitId = (HiddenField)dbgRow.FindControl("hinVisitId");
                Label lblVisitName = (Label)dbgRow.FindControl("lblVisitName");

                LinkButton lnkSubjectId = (LinkButton)dbgRow.FindControl("lnkSubjectId");
                TextBox txtAppDate = (TextBox)dbgRow.FindControl("txtAppDate");
                HiddenField hinhStatus = (HiddenField)dbgRow.FindControl("hinhStatus");
                CheckBox chkUpdateApp = (CheckBox)dbgRow.FindControl("chkUpdateApp");
                lintDurationTime = Convert.ToInt32(cboDurationHour.SelectedValue) * 60 + Convert.ToInt32(cboDurationMin.SelectedValue);
                //if (hinhStatus.Value == "I" || hinhStatus.Value == "C" || hinhStatus.Value == "R")
                //{
                lintverifydata = 1;
                if (txtAppDate.Text.Trim() == string.Empty && lintDurationTime == 0 && txtLoginId.Text.Trim() == string.Empty)
                    lintverifydata = 0;
                else if (txtAppDate.Text.Trim() == string.Empty || lintDurationTime == 0 || txtLoginId.Text.Trim() == string.Empty)
                {
                    if (txtAppDate.Text.Trim() == string.Empty)
                    {
                        lintverifydata = 0;
                        strAppMessage = strAppMessage + "<BR>" + Convert.ToString(ViewState["RES_MSG_PLZSELECTAPPOINTMENTDATEFORSUBJECT"]) + ": " + lnkSubjectId.Text + " " + Convert.ToString(ViewState["RES_LBL_VISIT"]) + ": " + lblVisitName.Text;
                    }
                    else
                    {
                        if (!(GetSelectedDateTimeStatus(txtAppDate.Text.Trim(), cboStartHour.SelectedValue + ":" + cboStartMin.SelectedValue)))
                        {
                            lintverifydata = 0;
                            strAppMessage = strAppMessage + "<BR>" + Convert.ToString(ViewState["RES_MSG_APPOINTMENTSCHEDULEDPASTTIME"]) + ": " + lnkSubjectId.Text + " " + Convert.ToString(ViewState["RES_LBL_VISIT"]) + ": " + lblVisitName.Text;
                        }
                    }
                    if (lintDurationTime == 0)
                    {
                        lintverifydata = 0;
                        strAppMessage = strAppMessage + "<BR>" + Convert.ToString(ViewState["RES_MSG_PLZSELECTAPPOINTMENTDURATIONFORSUBJECT"]) + ": " + lnkSubjectId.Text + " " + Convert.ToString(ViewState["RES_LBL_VISIT"]) + ": " + lblVisitName.Text;
                    }
                    if (txtLoginId.Text.Trim() == string.Empty)
                    {
                        lintverifydata = 0;
                        strAppMessage = strAppMessage + "<BR>" + Convert.ToString(ViewState["RES_MSG_PLZSELECTUSERFORSUBJECT"]) + ": " + lnkSubjectId.Text + " " + Convert.ToString(ViewState["RES_LBL_VISIT"]) + ": " + lblVisitName.Text;
                    }
                    if (txtAppDate.Text.Trim() == string.Empty && lintDurationTime == 0 && txtLoginId.Text.Trim() == string.Empty)
                    {
                        lintverifydata = 0;
                    }
                }
                if (lintverifydata == 1)
                {
                    if (cboStartHour.Enabled && cboStartMin.Enabled && cboDurationHour.Enabled && cboDurationMin.Enabled)
                    {
                        if (chkUpdateApp.Visible == false)
                        {
                            lstrAppDate = txtAppDate.Text.Trim();
                            lintDurationTime = Convert.ToInt32(cboDurationHour.SelectedValue) * 60 + Convert.ToInt32(cboDurationMin.SelectedValue);
                            lstrEventStartTime = cboStartHour.SelectedValue + ":" + cboStartMin.SelectedValue;
                            lstrAppDate = lstrAppDate + " " + lstrEventStartTime;
                            lstrSendToApp = lstrSendToApp + lstrAppDate + "~" + lstrEventStartTime + "~" + lintDurationTime + "~" + txtLoginId.Text.Trim() + "~" + hinhcrfObjectIdId.Value.Trim() + "~" + hinVisitId.Value.Trim() + "~" + lblVisitName.Text.Trim() + "$";
                        }
                    }
                }
                //} //End of Status Check

            }//End of For loop
            lstrSendToApp = lstrSendToApp.TrimEnd('$');
            if (strAppMessage != string.Empty)
            {
                lblMessage.Visible = true;
                lblMessage.Text = strAppMessage;
            }
            else
            {
                if (lstrSendToApp != string.Empty)
                {
                    lstrReturn = CreateCalendarSchedule(lstrSendToApp);
                    if (lstrReturn.Trim() != string.Empty)
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = lstrReturn.Trim();
                    }
                    else
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = Convert.ToString(ViewState["RES_MSG_APPOINTMENTSCREATED"]);
                    }
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = Convert.ToString(ViewState["RES_MSG_SELECTATLEASTONEAPPOINTMENTTOCREATE"]);
                }
            }

        }

        protected void cmdUpdate_Click(object sender, EventArgs e)
        {
            string lstrAppDate = string.Empty;
            string lstrSendToApp = string.Empty;
            string lstrEventStartTime = string.Empty;
            int lintDurationTime = 0;
            string lstrReturn = string.Empty;
            bool lblnCheck = false;
            string strAppMessage = string.Empty;
            foreach (GridViewRow dbgRow in dbgVisitReminderList.Rows)
            {
                DropDownList cboStartHour = (DropDownList)dbgRow.FindControl("cboStartHour");
                DropDownList cboStartMin = (DropDownList)dbgRow.FindControl("cboStartMin");
                DropDownList cboDurationHour = (DropDownList)dbgRow.FindControl("cboDurationHour");
                DropDownList cboDurationMin = (DropDownList)dbgRow.FindControl("cboDurationMin");
                TextBox txtLoginId = (TextBox)dbgRow.FindControl("txtLoginId");
                HiddenField hinhcrfObjectIdId = (HiddenField)dbgRow.FindControl("hinhcrfObjectIdId");
                HiddenField hinVisitId = (HiddenField)dbgRow.FindControl("hinVisitId");
                Label lblVisitName = (Label)dbgRow.FindControl("lblVisitName");
                CheckBox chkUpdateApp = (CheckBox)dbgRow.FindControl("chkUpdateApp");
                if (chkUpdateApp.Checked)
                {
                    LinkButton lnkSubjectId = (LinkButton)dbgRow.FindControl("lnkSubjectId");
                    TextBox txtAppDate = (TextBox)dbgRow.FindControl("txtAppDate");
                    HiddenField hinhStatus = (HiddenField)dbgRow.FindControl("hinhStatus");
                    lintDurationTime = Convert.ToInt32(cboDurationHour.SelectedValue) * 60 + Convert.ToInt32(cboDurationMin.SelectedValue);
                    //if (hinhStatus.Value == "I" || hinhStatus.Value == "C" || hinhStatus.Value == "R")
                    //{
                    if (txtAppDate.Text.Trim() == string.Empty || lintDurationTime == 0 || txtLoginId.Text.Trim() == string.Empty)
                    {
                        if (txtAppDate.Text.Trim() == string.Empty)
                        {
                            strAppMessage = Convert.ToString(ViewState["RES_MSG_PLZSELECTAPPOINTMENTDATEFORSUBJECT"]) + ": " + lnkSubjectId.Text + " " + Convert.ToString(ViewState["RES_LBL_VISIT"]) + ": " + lblVisitName.Text;
                        }
                        else
                        {
                            if (!(GetSelectedDateTimeStatus(txtAppDate.Text.Trim(), cboStartHour.SelectedValue + ":" + cboStartMin.SelectedValue)))
                                strAppMessage = strAppMessage + "<BR>" + Convert.ToString(ViewState["RES_MSG_APPOINTMENTSCHEDULEDPASTTIME"]) + ": " + lnkSubjectId.Text + " " + Convert.ToString(ViewState["RES_LBL_VISIT"]) + ": " + lblVisitName.Text;
                        }
                        if (lintDurationTime == 0)
                            strAppMessage = strAppMessage + "<BR>" + Convert.ToString(ViewState["RES_MSG_PLZSELECTAPPOINTMENTDURATIONFORSUBJECT"]) + ": " + lnkSubjectId.Text + " " + Convert.ToString(ViewState["RES_LBL_VISIT"]) + ": " + lblVisitName.Text;
                        if (txtLoginId.Text.Trim() == string.Empty)
                            strAppMessage = strAppMessage + "<BR>" + Convert.ToString(ViewState["RES_MSG_PLZSELECTUSERFORSUBJECT"]) + ": " + lnkSubjectId.Text + " " + Convert.ToString(ViewState["RES_LBL_VISIT"]) + ": " + lblVisitName.Text;
                    }
                    lblnCheck = true;
                    if (cboStartHour.Enabled && cboStartMin.Enabled && cboDurationHour.Enabled && cboDurationMin.Enabled)
                    {
                        lstrAppDate = txtAppDate.Text.Trim();
                        lintDurationTime = Convert.ToInt32(cboDurationHour.SelectedValue) * 60 + Convert.ToInt32(cboDurationMin.SelectedValue);
                        lstrEventStartTime = cboStartHour.SelectedValue + ":" + cboStartMin.SelectedValue;
                        lstrAppDate = lstrAppDate + " " + lstrEventStartTime;
                        lstrSendToApp = lstrSendToApp + lstrAppDate + "~" + lstrEventStartTime + "~" + lintDurationTime + "~" + txtLoginId.Text.Trim() + "~" + hinhcrfObjectIdId.Value.Trim() + "~" + hinVisitId.Value.Trim() + "~" + lblVisitName.Text.Trim() + "$";
                    }
                    //}
                }
            }
            lstrSendToApp = lstrSendToApp.TrimEnd('$');
            if (strAppMessage != string.Empty)
            {
                lblMessage.Visible = true;
                lblMessage.Text = strAppMessage;
            }
            else
            {

                if (lblnCheck)
                {
                    lstrReturn = CreateCalendarSchedule(lstrSendToApp);
                    if (lstrReturn.Trim() != string.Empty)
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = lstrReturn.Trim();
                    }
                    else
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = Convert.ToString(ViewState["RES_MSG_APPOINTMENTSUPDATED"]);
                    }
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = Convert.ToString(ViewState["RES_MSG_SELECTATLEASTONEAPPOINTMENTTOUPDATE"]);
                }
            }
        }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            FilterReminder();
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void dbgVisitReminderList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "NAVIGATE")
            {
                if (strVisitReminderPermission == "1")
                {
                    Session["CRFOBJECTID"] = e.CommandArgument.ToString();
                    Response.Redirect("~/CRF/CRFDetails.aspx");
                }
            }
        }
    }
}