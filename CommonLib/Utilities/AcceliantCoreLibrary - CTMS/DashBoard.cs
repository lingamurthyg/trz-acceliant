using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.EventHandler;

namespace Acceliant.CoreLibrary
{
    public class DashBoard
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        #region GetPersonalizedSummaryForQueries
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetPersonalizedSummaryForQueries()
       Description   : Method is used to Get the Personalized Summary For Queries
       Author        : S.Mohammed Kabir Rebai
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetPersonalizedSummaryForQueries(string pstrTrialName, string pstrLoginID, ref DataTable dtblQueryStatus)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            User objUser = null;
            string lstrSiteIds = string.Empty;
        //    DataTable dtblQueryStatus = null;
            try
            {
             //   dtblQueryStatus = new DataTable();
                objUser = new User();
                lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrLoginID);
                objDBHelper = new DBHelper(pstrTrialName);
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
               // lblQueriesCount.Text = ViewState["TOTALNOQUERIES"].ToString() + " " + intCount;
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
       Author        : S.Mohammed Kabir Rebai
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetSiteStatus(string pstrTrialName, ref DataTable dtblSiteStatus)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;          
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "SELECT * FROM (SELECT COUNT(*) AS SITEOPEN FROM SITE WHERE STATUS='O'),(SELECT COUNT(*) AS ACTIVE FROM SITE WHERE STATUS='A'), ";
                    strSQL += " (SELECT COUNT(*) AS ENROLLMENTCLOSED FROM SITE WHERE STATUS='E'), ";
                    strSQL += " (SELECT COUNT(*) AS SITECLOSED FROM SITE WHERE STATUS='C') SITE";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "SELECT * FROM (	SELECT COUNT(*) AS SITEOPEN FROM  SITE 	WHERE	 STATUS  = 'O' 	) SITEOPEN, ";
                    strSQL += "(SELECT COUNT(*) AS ACTIVE 	FROM  SITE 	WHERE	 STATUS  = 'A' 	) ACTIVE, 	(	SELECT COUNT(*) AS ENROLLMENTCLOSED ";
                    strSQL += "FROM  SITE 	WHERE	 STATUS  = 'E' ) ENROLLMENTCLOSED, (	SELECT COUNT(*) AS SITECLOSED FROM  SITE WHERE STATUS  = 'C' ) SITE ";
                }
                dtblSiteStatus = objDBHelper.FillDataTable(strSQL);
                int intCount = 0;
                foreach (DataRow drow in dtblSiteStatus.Rows)
                {
                    intCount = Convert.ToInt32(drow["SITEOPEN"].ToString()) + Convert.ToInt32(drow["ACTIVE"].ToString()) + Convert.ToInt32(drow["ENROLLMENTCLOSED"].ToString()) + Convert.ToInt32(drow["SITECLOSED"].ToString());
                }
               /// lblTotalSites.Text = ViewState["TOTALSITECOUNT"].ToString() + " " + intCount;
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
        public void GetPersonalizedSummaryForSubjectStatus(string pstrTrialName, string strSubjectType, string pstrLoginID, ref DataTable dtblSubjectStatus)
        {
            string lstrSiteIds = string.Empty;
            int lintVisitReminderCount = 0;
            string strSQL = string.Empty;
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            int intCount = 0;           
          
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    if (strSubjectType == "E")
                    {
                        strSQL = "SELECT NVL(SUM(CASE GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Screening' THEN 1 ELSE 0 END),0) SCREENING,";
                        strSQL += " NVL(SUM(CASE GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Screen Failure' THEN 1 ELSE 0 END),0) SCREENFAILURE,";
                        strSQL += " NVL(SUM(CASE GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Enrolled' THEN 1 ELSE 0 END),0) ENROLLED,";
                        strSQL += " NVL(SUM(CASE GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Completed' THEN 1 ELSE 0 END),0) Completed,";
                        strSQL += " NVL(SUM(CASE GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Signature Required' THEN 1 ELSE 0 END),0) SIGNATUREREQUIRED,";
                        strSQL += " NVL(SUM(CASE GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Signed' THEN 1 ELSE 0 END),0) SIGNED,'' AS VISITREMINDER";
                        strSQL += " FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID WHERE SITE.SITETYPE = '" + strSubjectType + "'";
                    }
                    else if (strSubjectType == "P")
                    {
                        strSQL = "SELECT NVL(SUM(CASE GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Enrolled' THEN 1 ELSE 0 END),0) ENROLLED,";
                        strSQL += " NVL(SUM(CASE GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Completed' THEN 1 ELSE 0 END),0) Completed";
                        strSQL += " FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID WHERE SITE.SITETYPE = '" + strSubjectType + "'";
                    }
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    if (strSubjectType == "E")
                    {
                        strSQL = "SELECT ISNULL(SUM(CASE DBO.GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Screening' THEN 1 ELSE 0 END),0) SCREENING,";
                        strSQL += " ISNULL(SUM(CASE DBO.GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Screen Failure' THEN 1 ELSE 0 END),0) SCREENFAILURE,";
                        strSQL += " ISNULL(SUM(CASE DBO.GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Enrolled' THEN 1 ELSE 0 END),0) ENROLLED,";
                        strSQL += " ISNULL(SUM(CASE DBO.GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Completed' THEN 1 ELSE 0 END),0) Completed,";
                        strSQL += " ISNULL(SUM(CASE DBO.GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Signature Required' THEN 1 ELSE 0 END),0) SIGNATUREREQUIRED,";
                        strSQL += " ISNULL(SUM(CASE DBO.GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Signed' THEN 1 ELSE 0 END),0) SIGNED,'' AS VISITREMINDER";
                        strSQL += " FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID WHERE SITE.SITETYPE = '" + strSubjectType + "'";
                    }
                    else if (strSubjectType == "P")
                    {
                        strSQL = "SELECT ISNULL(SUM(CASE DBO.GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Enrolled' THEN 1 ELSE 0 END),0) ENROLLED,";
                        strSQL += " ISNULL(SUM(CASE DBO.GETSUBJECTSTATUS(CRFOBJECTID) WHEN 'Completed' THEN 1 ELSE 0 END),0) Completed";
                        strSQL += " FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID WHERE SITE.SITETYPE = '" + strSubjectType + "'";
                    }
                }
                lstrSiteIds = GetSiteIds(pstrTrialName, pstrLoginID);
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
            //    lkbVisitReminder.Text = ViewState["VISITREMINDER"].ToString() + " <b>" + Convert.ToString(lintVisitReminderCount) + "</b>";
                if (strSubjectType == "E")
                {
                    dtblSubjectStatus = new DataTable();
                    dtblSubjectStatus = objDBHelper.FillDataTable(strSQL);
                    dtblSubjectStatus.Rows[0]["VisitReminder"] = Convert.ToString(lintVisitReminderCount);
                    dtblSubjectStatus.AcceptChanges();

                    if (!string.IsNullOrEmpty(dtblSubjectStatus.Rows[0]["Screening"].ToString()))
                    {
                        intCount = Convert.ToInt32(dtblSubjectStatus.Rows[0]["Screening"].ToString());
                    }
                    if (!string.IsNullOrEmpty(dtblSubjectStatus.Rows[0]["SCREENFAILURE"].ToString()))
                    {
                        intCount += Convert.ToInt32(dtblSubjectStatus.Rows[0]["SCREENFAILURE"].ToString());
                    }
                    if (!string.IsNullOrEmpty(dtblSubjectStatus.Rows[0]["ENROLLED"].ToString()))
                    {
                        intCount += Convert.ToInt32(dtblSubjectStatus.Rows[0]["ENROLLED"].ToString());
                    }
                    if (!string.IsNullOrEmpty(dtblSubjectStatus.Rows[0]["Completed"].ToString()))
                    {
                        intCount += Convert.ToInt32(dtblSubjectStatus.Rows[0]["Completed"].ToString());
                    }
                    if (!string.IsNullOrEmpty(dtblSubjectStatus.Rows[0]["SIGNATUREREQUIRED"].ToString()))
                    {
                        intCount += Convert.ToInt32(dtblSubjectStatus.Rows[0]["SIGNATUREREQUIRED"].ToString());
                    }
                    if (!string.IsNullOrEmpty(dtblSubjectStatus.Rows[0]["SIGNED"].ToString()))
                    {
                        intCount += Convert.ToInt32(dtblSubjectStatus.Rows[0]["SIGNED"].ToString());
                    }
                  //  lblTotalSubjects.Text = ViewState["TOTALNOSUBJECTS"].ToString() + " " + intCount;
                }
                else
                {
                    dtblSubjectStatus = new DataTable();
                    dtblSubjectStatus = objDBHelper.FillDataTable(strSQL);
                    intCount = 0;
                    if (!string.IsNullOrEmpty(dtblSubjectStatus.Rows[0]["Enrolled"].ToString()))
                    {
                        intCount = Convert.ToInt32(dtblSubjectStatus.Rows[0]["Enrolled"].ToString());
                    }
                    if (!string.IsNullOrEmpty(dtblSubjectStatus.Rows[0]["Completed"].ToString()))
                    {
                        intCount += Convert.ToInt32(dtblSubjectStatus.Rows[0]["Completed"].ToString());
                    }
                   // lblTotalPaperCount.Text = ViewState["TOTALNOSUBJECTS"].ToString() + " " + intCount;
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

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSiteIds
        Description : This Method is used to get assigned site
        Author : Mohammed Kabir Rebai 
        Arguments : N/A
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSiteIds(string pstrTrialName,string pstrLoginID)
        {
            string lstrSiteIds = string.Empty;
            User objUser = null;
            try
            {
                objUser = new User();
                lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrLoginID);
                objUser = null;
                return lstrSiteIds;
            }
            catch (Exception ExPrintVisitReminderList)
            {
                objUser = null;
                AccLogHandler.LogException(pstrTrialName, ExPrintVisitReminderList);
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


        #region Get Personalized summary For Mail
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetPersonalizedSummaryForMail()
       Description   : Method is used to Get the Personalized Summary For Unread messages
       Author        : S.Mohammed Kabir Rebai
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        public void GetPersonalizedSummaryForMail(string pstrLoginID, string pstrTrialName, ref Int32 intUnreadMessagesCount)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;            
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSQL = "SELECT COUNT(*) FROM FOLDERDETAILS WHERE LOGINID='" + pstrLoginID + "' AND ISDELETED=0 AND FOLDERID=1 AND ISNEWMESSAGE='n'";
                intUnreadMessagesCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));                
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
    }
}
