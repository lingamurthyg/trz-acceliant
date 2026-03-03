using System;
using System.Collections.Generic;
using System.Web;
using System.Text;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.EventHandler;
using Acceliant.CoreLibrary;
using System.Collections;
namespace Acceliant.Queries
{
    public class DBQuery
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetUserSiteList
        Description : This Method is used to get site list for the logged in user
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginID, pstrAdditionalWhereCondition
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetUserSiteList(string pstrTrialName, string pstrLoginID, string pstrAdditionalWhereCondition)
        {
            DataTable dtblSites = new DataTable();
            string lstrSelectQuery = string.Empty;
            string lstrSiteIds = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                User objUser = new User();
                lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrLoginID);

                lstrSelectQuery = "SELECT SITEID, SITENAME, SITEIDENTIFIER, INVNAME FROM SITE WHERE STATUS = 'A' ";
                if(lstrSiteIds!="-10000")
                    lstrSelectQuery = lstrSelectQuery + " AND SITEID IN (" + lstrSiteIds + ")";
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    lstrSelectQuery = lstrSelectQuery + " " + pstrAdditionalWhereCondition;
                }
                dtblSites = objDBHelper.FillDataTable(lstrSelectQuery);
            }
            catch (Exception ExGetUserSiteIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetUserSiteIds);
            }
            finally
            {
            }
            return dtblSites;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllQueryList
        Description : To List selected queries for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetAllQueryList(string pstrTrialName, string pstrLoginID, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblQueries = new DataTable();
            string strSelectQuery = string.Empty;
            string strSelectQueryCount = string.Empty;
            string lstrSiteIds = string.Empty;
            try
            {
                //Fixed the issue "Single Query is shown as TWO when MRE & SRE Rules fired. bvelu, Aug 2nd,2016.
                User objUser = new User();
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrLoginID);
                strSelectQuery = "SELECT  QUERYID,RULEID,QUERYDESCRIPTION,NEEDSREVIEW,STATUS,STATUSNAME,PRIORITY,QRYENTRYTIMESTAMP,QRYRESVDTIMESTAMP,PREVSTATUS,PATIENTID, CRFOBJECTID,SUBJECTINITIALS, DAYSOPEN,DAYSOPENDATAORDER,";
                strSelectQuery = strSelectQuery + "RULENAME, SITEIDENTIFIER,INVNAME, SITETYPE, GLOBALUPDATEID, RANK FROM (";
                strSelectQuery = strSelectQuery + "SELECT QUERYID,RULEID,QUERYDESCRIPTION,NEEDSREVIEW,STATUS,STATUSNAME,PRIORITY,QRYENTRYTIMESTAMP,QRYRESVDTIMESTAMP,PREVSTATUS,PATIENTID, CRFOBJECTID,";
                strSelectQuery = strSelectQuery + "SUBJECTINITIALS, DAYSOPEN,DAYSOPENDATAORDER, RULENAME, SITEIDENTIFIER,INVNAME, SITETYPE, GLOBALUPDATEID,row_number() OVER(ORDER BY " + pstrSortExpression + ") AS RANK  FROM (";
                strSelectQuery = strSelectQuery + "SELECT DISTINCT QUERYID, RULEID, QUERYDESCRIPTION, NEEDSREVIEW, STATUS, STATUSNAME, PRIORITY, QRYENTRYTIMESTAMP, QRYRESVDTIMESTAMP, PREVSTATUS, ";
                strSelectQuery = strSelectQuery + "PATIENTID, CRFOBJECTID, SUBJECTINITIALS, DAYSOPEN, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "case IS_NUMBER(DAYSOPEN) when 1 THEN  concat(rpad('0', Length('0') * 5- Length(rtrim(DAYSOPEN)), '0'),DAYSOPEN) ELSE DAYSOPEN END AS DAYSOPENDATAORDER,";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "case ISNUMERIC(DAYSOPEN) when 1 THEN  Replicate('0', 5- Len(DAYSOPEN)) + DAYSOPEN ELSE DAYSOPEN END AS DAYSOPENDATAORDER,";
                strSelectQuery = strSelectQuery + "RULENAME, SITEIDENTIFIER, INVNAME, SITETYPE, GLOBALUPDATEID FROM ";
                strSelectQuery = strSelectQuery + "(SELECT DISTINCT QUERYID, RULEID, QUERYDESCRIPTION, NEEDSREVIEW, STATUS, STATUSNAME, PRIORITY, QRYENTRYTIMESTAMP, QRYRESVDTIMESTAMP, PREVSTATUS, ";
                strSelectQuery = strSelectQuery + "PATIENTID, CRFOBJECTID, SUBJECTINITIALS, DAYSOPEN, RULENAME, SITEIDENTIFIER, INVNAME, SITETYPE, MR_ROWID, GLOBALUPDATEID FROM (";
                strSelectQuery = strSelectQuery + "SELECT DISTINCT QUERYID, RULEID, QUERYDESCRIPTION, NEEDSREVIEW, STATUS, STATUSNAME, PRIORITY, QRYENTRYTIMESTAMP, QRYRESVDTIMESTAMP,";
                strSelectQuery = strSelectQuery + "PREVSTATUS, PATIENTID, CRFOBJECTID, SUBJECTINITIALS, DAYSOPEN, RULENAME, SITEIDENTIFIER, INVNAME, SITETYPE, MR_ROWID, GLOBALUPDATEID FROM";
                strSelectQuery = strSelectQuery + "(SELECT DISTINCT QUERYID, RULEID, QUERYDESCRIPTION, NEEDSREVIEW, STATUS, STATUSNAME, PRIORITY, ";
                strSelectQuery = strSelectQuery + "QRYENTRYTIMESTAMP, QRYRESVDTIMESTAMP, PREVSTATUS, PATIENTID, CRFOBJECTID, SUBJECTINITIALS, DAYSOPEN, RULENAME, ";
                strSelectQuery = strSelectQuery + "SITEIDENTIFIER, INVNAME, SITETYPE, MR_ROWID, GLOBALUPDATEID FROM ";
                strSelectQuery = strSelectQuery + "(SELECT DISTINCT QUERYMASTER.QUERYID, QUERYMASTER.RULEID, QUERYMASTER.QUERYDESCRIPTION, QUERYMASTER.NEEDSREVIEW, QUERYMASTER.STATUS, QUERYWORKFLOW.STATUSNAME, ";
                strSelectQuery = strSelectQuery + "QUERYMASTER.PRIORITY, QUERYMASTER.QRYENTRYTIMESTAMP, QUERYMASTER.QRYRESVDTIMESTAMP, QUERYMASTER.PREVSTATUS, ";
                strSelectQuery = strSelectQuery + "CASE WHEN CRFDATA.SUBJECTID IS NULL THEN ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "CRFDATA.SCREENINGID||'(s)' ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "CRFDATA.SCREENINGID+'(s)' ";
                strSelectQuery = strSelectQuery + "ELSE CRFDATA.SUBJECTID END AS PATIENTID, ";
                strSelectQuery = strSelectQuery + "QUERYDETAILS.CRFOBJECTID, CRFDATA.SUBJECTINITIALS, CASE QUERYMASTER.STATUS WHEN 'F' THEN 'N/A' WHEN 'J' THEN 'N/A' WHEN 'S' THEN ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSelectQuery = strSelectQuery + " TO_CHAR(ROUND(QRYRESVDTIMESTAMP - QRYENTRYTIMESTAMP)) ";
                    strSelectQuery = strSelectQuery + "ELSE TO_CHAR(ROUND(sysdate - QRYENTRYTIMESTAMP)) ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSelectQuery = strSelectQuery + " CAST(DATEDIFF(dd,QRYENTRYTIMESTAMP,QRYRESVDTIMESTAMP) AS VARCHAR) ";
                    strSelectQuery = strSelectQuery + " ELSE CAST(DATEDIFF(dd,QRYENTRYTIMESTAMP,GETDATE()) AS VARCHAR) ";
                }
                strSelectQuery = strSelectQuery + "END AS DAYSOPEN, SITE.SITEIDENTIFIER, SITE.INVNAME, SITE.SITETYPE, ";
                strSelectQuery = strSelectQuery + "RULEDETAILS.RULENAME, QUERYDETAILS.VISITID, QUERYDETAILS.SECTIONID, QUERYDETAILS.FIELDID, ";
                strSelectQuery = strSelectQuery + "QUERYDETAILS.MR_ROWID, GLOBALUPDATESITES.GLOBALUPDATEID ";
                strSelectQuery = strSelectQuery + "FROM QUERYMASTER ";
                strSelectQuery = strSelectQuery + "INNER JOIN QUERYDETAILS ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID ";
                strSelectQuery = strSelectQuery + "INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID ";
                strSelectQuery = strSelectQuery + " INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ";
                if (lstrSiteIds != "-10000")
                {
                    strSelectQuery = strSelectQuery + " AND CRFDATA.SITEID IN(" + lstrSiteIds + ") ";
                }
                strSelectQuery = strSelectQuery + " LEFT OUTER JOIN QUERYWORKFLOW ON QUERYWORKFLOW.TRIALTYPE = SITE.SITETYPE ";
                strSelectQuery = strSelectQuery + " AND QUERYWORKFLOW.STATUS = QUERYMASTER.STATUS ";
                strSelectQuery = strSelectQuery + "LEFT OUTER JOIN RULEDETAILS ON RULEDETAILS.RULEID = QUERYMASTER.RULEID ";
                strSelectQuery = strSelectQuery + "LEFT OUTER JOIN  GLOBALUPDATESITES ON QUERYMASTER.QUERYID = GLOBALUPDATESITES.QUERYID ";
                strSelectQuery = strSelectQuery + ") F ";
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                }
                strSelectQuery = strSelectQuery + ") A ";
                strSelectQuery = strSelectQuery + " ) B ";
                strSelectQueryCount = strSelectQuery + " ) C ) D ) E  ";
                strSelectQuery = strSelectQuery + " ) C ) D ) E ";
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                dtblQueries = objDBHelper.FillDataTable(strSelectQueryCount);
                intTotalRecords = dtblQueries.Rows.Count;
                dtblQueries = null;
                dtblQueries = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
            return dtblQueries;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllQueriesforBulkClose
        Description : To List selected queries for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, intTotalRecords
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetAllQueriesforBulkClose(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblQueries = new DataTable();
            string strSelectQuery = string.Empty;
            string strSelectQueryCount = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT QUERYID, RULEID, QUERYDESCRIPTION, NEEDSREVIEW, STATUS, STATUSNAME, PRIORITY, QRYENTRYTIMESTAMP, QRYRESVDTIMESTAMP, PREVSTATUS, ";
                strSelectQuery = strSelectQuery + "PATIENTID, CRFOBJECTID, SUBJECTINITIALS, DAYSOPEN, RULENAME, SITEIDENTIFIER, INVNAME, SITETYPE, MR_ROWID, GLOBALUPDATEID, VISITNAME, SECTIONNAME, RANK FROM ";
                strSelectQuery = strSelectQuery + "(SELECT QUERYID, RULEID, QUERYDESCRIPTION, NEEDSREVIEW, STATUS, STATUSNAME, PRIORITY, QRYENTRYTIMESTAMP, QRYRESVDTIMESTAMP, PREVSTATUS, ";
                strSelectQuery = strSelectQuery + "PATIENTID, CRFOBJECTID, SUBJECTINITIALS, DAYSOPEN, RULENAME, SITEIDENTIFIER, INVNAME, SITETYPE, MR_ROWID, GLOBALUPDATEID, VISITNAME, SECTIONNAME, row_number() OVER(ORDER BY " + pstrSortExpression + ") AS RANK FROM ";
                strSelectQuery = strSelectQuery + "(SELECT DISTINCT QUERYID, RULEID, QUERYDESCRIPTION, NEEDSREVIEW, STATUS, STATUSNAME, PRIORITY, ";
                strSelectQuery = strSelectQuery + "QRYENTRYTIMESTAMP, QRYRESVDTIMESTAMP, PREVSTATUS, PATIENTID, CRFOBJECTID, SUBJECTINITIALS, DAYSOPEN, RULENAME, ";
                strSelectQuery = strSelectQuery + "SITEIDENTIFIER, INVNAME, SITETYPE, MR_ROWID, GLOBALUPDATEID, VISITNAME, SECTIONNAME FROM ";
                strSelectQuery = strSelectQuery + "(SELECT DISTINCT QUERYMASTER.QUERYID, QUERYMASTER.RULEID, QUERYMASTER.QUERYDESCRIPTION, QUERYMASTER.NEEDSREVIEW, QUERYMASTER.STATUS, QUERYWORKFLOW.STATUSNAME, ";
                strSelectQuery = strSelectQuery + "QUERYMASTER.PRIORITY, QUERYMASTER.QRYENTRYTIMESTAMP, QUERYMASTER.QRYRESVDTIMESTAMP, QUERYMASTER.PREVSTATUS, ";
                strSelectQuery = strSelectQuery + "CASE WHEN CRFDATA.SUBJECTID IS NULL THEN ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "CRFDATA.SCREENINGID||'(s)' ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "CRFDATA.SCREENINGID+'(s)' ";
                strSelectQuery = strSelectQuery + "ELSE CRFDATA.SUBJECTID END AS PATIENTID, ";
                strSelectQuery = strSelectQuery + "QUERYDETAILS.CRFOBJECTID, CRFDATA.SUBJECTINITIALS, CASE QUERYMASTER.STATUS WHEN 'F' THEN 'N/A' WHEN 'J' THEN 'N/A' WHEN 'S' THEN ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSelectQuery = strSelectQuery + " TO_CHAR(ROUND(QRYRESVDTIMESTAMP - QRYENTRYTIMESTAMP)) ";
                    strSelectQuery = strSelectQuery + "ELSE TO_CHAR(ROUND(sysdate - QRYENTRYTIMESTAMP)) ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSelectQuery = strSelectQuery + " CAST(DATEDIFF(dd,QRYENTRYTIMESTAMP,QRYRESVDTIMESTAMP) AS VARCHAR) ";
                    strSelectQuery = strSelectQuery + " ELSE CAST(DATEDIFF(dd,QRYENTRYTIMESTAMP,GETDATE()) AS VARCHAR) ";
                }
                strSelectQuery = strSelectQuery + "END AS DAYSOPEN, SITE.SITEIDENTIFIER, SITE.INVNAME, SITE.SITETYPE, ";
                strSelectQuery = strSelectQuery + "RULEDETAILS.RULENAME, QUERYDETAILS.VISITID, QUERYDETAILS.SECTIONID, QUERYDETAILS.FIELDID, ";
                strSelectQuery = strSelectQuery + "QUERYDETAILS.MR_ROWID, GLOBALUPDATESITES.GLOBALUPDATEID, ALLVISITLIST.VISITNAME, ALLSECTIONLIST.SECTIONNAME ";
                strSelectQuery = strSelectQuery + "FROM QUERYMASTER ";
                strSelectQuery = strSelectQuery + "INNER JOIN QUERYDETAILS ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID ";
                strSelectQuery = strSelectQuery + "INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID ";
                strSelectQuery = strSelectQuery + " INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ";
                strSelectQuery = strSelectQuery + " LEFT OUTER JOIN QUERYWORKFLOW ON QUERYWORKFLOW.TRIALTYPE = SITE.SITETYPE ";
                strSelectQuery = strSelectQuery + " AND QUERYWORKFLOW.STATUS = QUERYMASTER.STATUS ";
                strSelectQuery = strSelectQuery + "LEFT OUTER JOIN RULEDETAILS ON RULEDETAILS.RULEID = QUERYMASTER.RULEID ";
                strSelectQuery = strSelectQuery + "LEFT OUTER JOIN  GLOBALUPDATESITES ON QUERYMASTER.QUERYID = GLOBALUPDATESITES.QUERYID ";
                strSelectQuery = strSelectQuery + "INNER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = QUERYDETAILS.VISITID ";
                strSelectQuery = strSelectQuery + "INNER JOIN ALLSECTIONLIST ON ALLSECTIONLIST.SECTIONID = QUERYDETAILS.SECTIONID ";
              //  strSelectQuery = strSelectQuery + " WHERE QUERYMASTER.RULEID IS NOT NULL ";//Exclude manual queries
                strSelectQuery = strSelectQuery + ") F ";
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                }
                strSelectQuery = strSelectQuery + ") A ";
                strSelectQuery = strSelectQuery + " ) B ";
                strSelectQueryCount = strSelectQuery;
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " ORDER BY RANK ASC ";
                dtblQueries = objDBHelper.FillDataTable(strSelectQueryCount);
                intTotalRecords = dtblQueries.Rows.Count;
                dtblQueries = null;
                dtblQueries = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
            return dtblQueries;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetBulkClosedQueriesList
        Description : To List selected Bulk Closed queries for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintStartNum, pintEndNum, intTotalRecords
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetBulkClosedQueriesList(string pstrTrialName, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords, string pstrTzdiff)
        {
            DataTable dtblQueries = new DataTable();
            StringBuilder lstrSqlQuery = new StringBuilder();
            string strSelectQueryCount = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSqlQuery.Append(" SELECT QUERYID, SUBJECTID, SUBJECTINITIALS, SITEIDENTIFIER, SITEID, STATUS, QUERYDESCRIPTION, QRYENTRYTIMESTAMP, CRFOBJECTID, RULEID, ");
                lstrSqlQuery.Append("RULENAME, SITETYPE, VISITNAME, SECTIONNAME, TIMESTAMP, LOGINID, COMMENTS, ");
                lstrSqlQuery.Append(" row_number() OVER(ORDER BY " + pstrSortExpression + ") AS RANK FROM (");
                lstrSqlQuery.Append(" SELECT DISTINCT QUERYMASTER.QUERYID, CASE "); 
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSqlQuery.Append(" NVL ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSqlQuery.Append(" ISNULL ");
                lstrSqlQuery.Append("(CRFDATA.SUBJECTID, ' ') WHEN ' ' THEN CRFDATA.SCREENINGID ");
                lstrSqlQuery.Append(" ELSE CRFDATA.SUBJECTID END AS SUBJECTID, CRFDATA.SUBJECTINITIALS, SITE.SITEIDENTIFIER, SITE.SITEID,  ");
                lstrSqlQuery.Append(" CASE QUERYMASTER.STATUS WHEN 'U' THEN 'Answered' WHEN 'R' THEN 'Approved' WHEN 'S' THEN 'Resolved'  ");
                lstrSqlQuery.Append(" WHEN 'F' THEN 'Closed' WHEN 'A'THEN 'Pending' WHEN 'Q' THEN 'Printqueue' WHEN 'D'THEN 'Printed' WHEN 'M'THEN 'Marksent' ");
                lstrSqlQuery.Append(" WHEN 'N'THEN 'Received' WHEN 'E' THEN 'QCFinal' WHEN 'J' THEN 'Deleted'   END AS STATUS, ");
                lstrSqlQuery.Append(" QUERYMASTER.QUERYDESCRIPTION,QUERYMASTER.QRYENTRYTIMESTAMP,QUERYDETAILS.CRFOBJECTID,QUERYMASTER.RULEID, ");
                lstrSqlQuery.Append(" RULEDETAILS.RULENAME,SITE.SITETYPE, ");
                lstrSqlQuery.Append(" ALLVISITLIST.VISITNAME AS VISITNAME, ALLSECTIONLIST.SECTIONLABEL AS SECTIONNAME,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSqlQuery.Append(" TO_CHAR(QUERYTRAILS.TIMESTAMP+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)   
                    lstrSqlQuery.Append("Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),QUERYTRAILS.TIMESTAMP),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),QUERYTRAILS.TIMESTAMP),108) ");
                lstrSqlQuery.Append(" AS TIMESTAMP ,QUERYTRAILS.LOGINID,QUERYTRAILS.COMMENTS FROM QUERYMASTER ");
                lstrSqlQuery.Append(" INNER JOIN QUERYDETAILS ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID LEFT JOIN ");
                lstrSqlQuery.Append(" RULEDETAILS ON QUERYMASTER.RULEID=RULEDETAILS.RULEID INNER JOIN CRFDATA ON QUERYDETAILS.CRFOBJECTID = CRFDATA.CRFOBJECTID INNER ");
                lstrSqlQuery.Append(" JOIN SITE ON CRFDATA.SITEID = SITE.SITEID INNER JOIN CRFVISITSECTIONS ON ");
                lstrSqlQuery.Append(" CRFVISITSECTIONS.VISITID = QUERYDETAILS.VISITID AND CRFVISITSECTIONS.SECTIONID = QUERYDETAILS.SECTIONID ");
                lstrSqlQuery.Append(" AND CRFVISITSECTIONS.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID INNER JOIN CRFVISITS ");
                lstrSqlQuery.Append(" ON QUERYDETAILS.crfobjectid = CRFVISITS.crfobjectid AND QUERYDETAILS.VISITID = CRFVISITS.VISITID INNER ");
                lstrSqlQuery.Append(" JOIN CRFVISITFIELDS ON CRFVISITFIELDS.VISITID = QUERYDETAILS.VISITID AND ");
                lstrSqlQuery.Append(" CRFVISITFIELDS.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID AND CRFVISITFIELDS.SECTIONID = QUERYDETAILS.SECTIONID AND ");
                lstrSqlQuery.Append(" QUERYDETAILS.FIELDID = CRFVISITFIELDS.FIELDID AND QUERYDETAILS.MR_ROWID = CRFVISITFIELDS.ROW_ID ");
                lstrSqlQuery.Append(" LEFT JOIN GLOBALUPDATESITES ON QUERYMASTER.QUERYID=GLOBALUPDATESITES.QUERYID ");
                lstrSqlQuery.Append(" INNER JOIN ALLSECTIONLIST ON ALLSECTIONLIST.SECTIONID = QUERYDETAILS.SECTIONID");
                lstrSqlQuery.Append(" INNER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = QUERYDETAILS.VISITID");
                lstrSqlQuery.Append(" LEFT JOIN QUERYDETAILSCODEVAL ON QUERYDETAILSCODEVAL.QUERYID= QUERYMASTER.QUERYID AND ");
                lstrSqlQuery.Append(" QUERYDETAILS.CRFOBJECTID = QUERYDETAILSCODEVAL.crfobjectid AND QUERYDETAILS.VISITID = QUERYDETAILSCODEVAL.visitid ");
                lstrSqlQuery.Append(" AND QUERYDETAILS.SECTIONID = QUERYDETAILSCODEVAL.sectionid AND QUERYDETAILS.FIELDID = QUERYDETAILSCODEVAL.fieldid ");
                lstrSqlQuery.Append(" AND QUERYDETAILS.MR_ROWID = QUERYDETAILSCODEVAL.MR_ROWID AND QUERYDETAILS.PAGENUM = QUERYDETAILSCODEVAL.PAGENUM ");
                lstrSqlQuery.Append(" INNER JOIN QUERYTRAILS ON  QUERYMASTER.QUERYID=QUERYTRAILS.QUERYID WHERE QUERYTRAILS.COMMENTS ");
                lstrSqlQuery.Append(" LIKE 'Bulk Query Close%' AND QUERYMASTER.STATUS IN('F') ");
                lstrSqlQuery.Append( ") A ");
                dtblQueries = null;
                dtblQueries = objDBHelper.FillDataTable(lstrSqlQuery.ToString());
                intTotalRecords = dtblQueries.Rows.Count;
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
            return dtblQueries;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : BulkQueryClose
        Description : To List selected queries for a particular page
        Author : GOWRISHANKAR S
        Arguments : string pstrTrialName, string pstrLoginID, DataTable pdtblQueries, string pstrComments
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool BulkQueryClose(string pstrTrialName, string pstrLoginID, DataTable pdtblQueries, string pstrComments)
        {
            bool lblnReturn = true;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrSqlQuery = string.Empty;
            string lstrDescription = string.Empty;
            string lstrQueryID = string.Empty;
            string lstrUpdateQueryIDs = string.Empty;
            int intExeucteResult = 0;
            DBHelper objDBHelper = null;
            IDbConnection dconQuery = null;
            IDbTransaction dtrQuery = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconQuery = objDBHelper.GetConnObject();
                dtrQuery = dconQuery.BeginTransaction();
                for (int lintQueriesLoop = 0; lintQueriesLoop < pdtblQueries.Rows.Count; lintQueriesLoop++)
                {
                    lstrQueryID = Convert.ToString(pdtblQueries.Rows[lintQueriesLoop]["QUERYID"]);
                    lstrUpdateQueryIDs = lstrUpdateQueryIDs + lstrQueryID + ",";
                    lstrSqlQuery = "INSERT INTO QUERYTRAILS(TIMESTAMP,QUERYID,DESCRIPTION,COMMENTS,LOGINID) VALUES (";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSqlQuery = lstrSqlQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSqlQuery = lstrSqlQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110) ";
                    lstrSqlQuery = lstrSqlQuery + " , " + lstrQueryID + ",'" + Convert.ToString(pdtblQueries.Rows[lintQueriesLoop]["DESCRIPTION"]) + "','" + pstrComments + "','" + pstrLoginID + "')";
                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrSqlQuery, dtrQuery);
                }
                lstrUpdateQueryIDs = lstrUpdateQueryIDs.Trim().TrimEnd(',');
                lstrSqlQuery = "UPDATE QUERYMASTER SET STATUS = 'F', PREVSTATUS = STATUS WHERE QueryID IN (" + lstrUpdateQueryIDs + ")";
                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrSqlQuery, dtrQuery);
                dtrQuery.Commit();
                lblnReturn = true;          
            }
            catch (Exception ExBulkQueryClose)
            {
                if (dtrQuery != null)
                {
                    dtrQuery.Rollback();
                    dconQuery.Dispose();
                }
                lblnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExBulkQueryClose);
            }
            return lblnReturn;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : BulkQueryClose
        Description : To update bulk close status for selected option
        Author : GOWRISHANKAR S
        Arguments : string pstrTrialName, string pstrLoginID, string pstrOptionSelected, string pstrWhereConditionValue, string pstrComments
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool BulkQueryClose(string pstrTrialName, string pstrLoginID, string pstrOptionSelected, string pstrWhereConditionValue, string pstrComments, ref int pintUpdateCount)
        {
            bool lblnReturn = true;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrSqlQuery = string.Empty;
            string lstrUpdateSql = string.Empty;
            string lstrQueryDescription = string.Empty;
            string lstrQueryID = string.Empty;
            string lstrUpdateQueryIDs = string.Empty;
            string[] lstrarrQueryID=null;
            int intExeucteResult = 0;
            DBHelper objDBHelper = null;
            IDbConnection dconQuery = null;
            IDbTransaction dtrQuery = null;
            DataTable ldtblQueries = new DataTable();
            int lintPendigStatusCount=0;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconQuery = objDBHelper.GetConnObject();
                dtrQuery = dconQuery.BeginTransaction();
                lintPendigStatusCount = Convert.ToInt32(VerifyStatus(pstrTrialName, "E", 'P'));
                if (pstrOptionSelected != "QUERIES")
                {
                    lstrSqlQuery = "SELECT QUERYMASTER.QUERYID, QUERYMASTER.QUERYDESCRIPTION FROM QUERYMASTER ";
                    lstrSqlQuery = lstrSqlQuery + "INNER JOIN QUERYDETAILS ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID ";
                    lstrSqlQuery = lstrSqlQuery + "INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID ";
                    lstrSqlQuery = lstrSqlQuery + "INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ";
                    lstrSqlQuery = lstrSqlQuery + "WHERE QUERYMASTER.STATUS IN ('A','Q','D','B','P') ";
                    //AND QUERYMASTER.RULEID IS NOT NULL ";//Exclude manual queries
                    if (pstrOptionSelected == "SITE")
                        lstrSqlQuery = lstrSqlQuery + "AND SITE.SITEID IN (" + pstrWhereConditionValue + ") ";
                    if (pstrOptionSelected == "SUBJECT")
                        lstrSqlQuery = lstrSqlQuery + "AND CRFDATA.CRFOBJECTID IN (" + pstrWhereConditionValue + ") ";

                    if (lintPendigStatusCount == 0)
                    {
                        lstrSqlQuery = lstrSqlQuery + " UNION ";
                        lstrSqlQuery = lstrSqlQuery + "SELECT QUERYMASTER.QUERYID, QUERYMASTER.QUERYDESCRIPTION FROM QUERYMASTER ";
                        lstrSqlQuery = lstrSqlQuery + "INNER JOIN QUERYDETAILS ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID ";
                        lstrSqlQuery = lstrSqlQuery + "INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID ";
                        lstrSqlQuery = lstrSqlQuery + "INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ";
                        lstrSqlQuery = lstrSqlQuery + "WHERE QUERYMASTER.STATUS IN ('P') ";
                        //AND QUERYMASTER.RULEID IS NOT NULL ";//Exclude manual queries
                        if (pstrOptionSelected == "SITE")
                        {
                            lstrSqlQuery = lstrSqlQuery + "AND SITE.SITEID IN (" + pstrWhereConditionValue + ")" + " AND SITE.SITETYPE ='P'";
                        }

                        if (pstrOptionSelected == "SUBJECT")
                        {
                            lstrSqlQuery = lstrSqlQuery + "AND CRFDATA.CRFOBJECTID IN (" + pstrWhereConditionValue + ")" + " AND SITE.SITETYPE ='P'";
                        }
                    }
                        DBParameterCollection objDBParam = new DBParameterCollection();
                        IDataReader objIDReader = objDBHelper.ExecuteDataReader(lstrSqlQuery, objDBParam, dtrQuery);
                        ldtblQueries.Load(objIDReader);
                        pintUpdateCount = ldtblQueries.Rows.Count;
                }
                else
                {
                    lstrarrQueryID = pstrWhereConditionValue.Split(',');
                    pintUpdateCount = lstrarrQueryID.Length;
                    lstrUpdateQueryIDs = pstrWhereConditionValue;
                }
                for (int lintQueriesLoop = 0; lintQueriesLoop < pintUpdateCount; lintQueriesLoop++)
                {
                    lstrSqlQuery = string.Empty;
                    if (pstrOptionSelected != "QUERIES")                   
                        lstrQueryID = Convert.ToString(ldtblQueries.Rows[lintQueriesLoop]["QUERYID"]);                
                    else
                        lstrQueryID = lstrarrQueryID[lintQueriesLoop];
                    lstrSqlQuery = "INSERT INTO QUERYTRAILS(TIMESTAMP,QUERYID,DESCRIPTION,COMMENTS,LOGINID) VALUES (";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSqlQuery = lstrSqlQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSqlQuery = lstrSqlQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110) ";
                    lstrSqlQuery = lstrSqlQuery + " , " + lstrQueryID + ",'Bulk Query Close',' ";                  
                    lstrSqlQuery = lstrSqlQuery + pstrComments + "','" + pstrLoginID + "')";
                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrSqlQuery, dtrQuery);
                    lstrUpdateSql = "UPDATE QUERYMASTER SET STATUS = 'F', PREVSTATUS = STATUS WHERE QueryID =" + lstrQueryID;
                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrUpdateSql, dtrQuery);
                }
                dtrQuery.Commit();
                lblnReturn = true;
            }
            catch (Exception ExBulkQueryClose)
            {
                if (dtrQuery != null)
                {
                    dtrQuery.Rollback();
                    dconQuery.Dispose();
                }
                lblnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExBulkQueryClose);
            }
            return lblnReturn;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPrintLog
        Description : To List print log for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetPrintLog(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblPrintLog = new DataTable();
            string strSelectQuery = string.Empty;
            string strSelectQueryCount = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT PRINTID, PRINTEDBY, PRINTEDDATETIME, PRINTEDTIME, ";

                strSelectQuery = strSelectQuery + "NOOFPAGES, PRINTNAME, PRINTMODE, FILENAME, RANK FROM (SELECT PRINTID, PRINTEDBY, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(PRINTEDTIME, 'DD-MON-YYYY HH24:MI:SS') AS PRINTEDDATETIME, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "CONVERT(DATETIME,PRINTEDTIME) AS PRINTEDDATETIME, ";
                strSelectQuery = strSelectQuery + "PRINTEDTIME, NOOFPAGES, PRINTNAME, PRINTMODE, FILENAME, row_number() OVER(ORDER BY " + pstrSortExpression + ") AS RANK FROM PRINTQUERYLOG ";
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                }
                strSelectQuery = strSelectQuery + ") A ";
                strSelectQueryCount = strSelectQuery;
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " ORDER BY RANK ASC ";
                dtblPrintLog = objDBHelper.FillDataTable(strSelectQueryCount);
                intTotalRecords = dtblPrintLog.Rows.Count;
                dtblPrintLog.Clear();
                dtblPrintLog = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
            return dtblPrintLog;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalUpdateList
        Description : To List Global Update for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords, pstrTzdiff
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetGlobalUpdateList(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords, string pstrTzdiff)
        {
            DataTable dtblGlobalUpdate = new DataTable();
            string strSelectQuery = string.Empty;
            string strSelectQueryCount = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT GLOBALUPDATEID, LOGINID, FIRSTNAME, LASTNAME, UPDATEDDATETIME, TIMESTAMP, ALLORSOMESITES, STATUS, DESCRIPTION, RANK FROM ";
                strSelectQuery = strSelectQuery + "(SELECT GLOBALUPDATEID, GLOBALUPDATEJOBLIST.LOGINID, CTUSER.FIRSTNAME, CTUSER.LASTNAME,  ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(TIMESTAMP+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),108) ";
                strSelectQuery = strSelectQuery + "AS UPDATEDDATETIME, TIMESTAMP, ALLORSOMESITES, STATUS, DESCRIPTION, row_number() OVER(ORDER BY " + pstrSortExpression + ") AS RANK  FROM GLOBALUPDATEJOBLIST ";
                strSelectQuery = strSelectQuery + "INNER JOIN CTUSER ON CTUSER.LOGINID = GLOBALUPDATEJOBLIST.LOGINID ";
                strSelectQuery = strSelectQuery + "WHERE GLOBALUPDATEID <> '0') A ";
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                }
                strSelectQueryCount = strSelectQuery;
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " AND RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                else
                    strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " ORDER BY RANK ASC ";
                dtblGlobalUpdate = objDBHelper.FillDataTable(strSelectQueryCount);
                intTotalRecords = dtblGlobalUpdate.Rows.Count;
                dtblGlobalUpdate.Clear();
                dtblGlobalUpdate = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
            return dtblGlobalUpdate;
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetQueryAuditTrial
        Description : To List Global Update Audit Trial Entries
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintGlobalUpdateId,pstrTzdiff, pchrType
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetQueryAuditTrial(string pstrTrialName, int pintGlobalUpdateId, string pstrTzdiff, char pchrType, int pintQueryID)
        {
            DataTable dtblAuditTrial = new DataTable();
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (pchrType == 'G')
                {
                    strSelectQuery = "SELECT CTUSER.FIRSTNAME, CTUSER.LASTNAME, GLOBALUPDATEAUDITTRIALS.LOGINID, DESCRIPTION, ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = strSelectQuery + "TO_CHAR(TIMESTAMP+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),108) ";
                    strSelectQuery = strSelectQuery + " AS TIMESTAMP, COMMENTS FROM GLOBALUPDATEAUDITTRIALS ";
                    strSelectQuery = strSelectQuery + " LEFT OUTER JOIN CTUSER ON CTUSER.LOGINID = GLOBALUPDATEAUDITTRIALS.LOGINID ";
                    strSelectQuery = strSelectQuery + " WHERE GLOBALUPDATEID = " + pintGlobalUpdateId.ToString();
                }
                else if (pchrType == 'Q')
                {
                    strSelectQuery = "SELECT CTUSER.FIRSTNAME, CTUSER.LASTNAME, QUERYTRAILS.LOGINID, DESCRIPTION, TIMESTAMP AS ORIGINALTIMESTAMP, ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = strSelectQuery + "TO_CHAR(TIMESTAMP+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),108) ";
                    strSelectQuery = strSelectQuery + " AS TIMESTAMP, COMMENTS,RESPONSEPROVIDED FROM QUERYTRAILS ";
                    strSelectQuery = strSelectQuery + " LEFT OUTER JOIN CTUSER ON CTUSER.LOGINID = QUERYTRAILS.LOGINID ";
                    strSelectQuery = strSelectQuery + " WHERE QUERYID = " + pintQueryID.ToString();
                    strSelectQuery = strSelectQuery + " ORDER BY ORIGINALTIMESTAMP DESC ";
                }
                dtblAuditTrial = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
            return dtblAuditTrial;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetQueryDetail
        Description : To get Query IDetails for a QueryID
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintQueryID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetQueryDetail(string pstrTrialName, int pintQueryID)
        {
            DataTable ldtblQueryDetail = new DataTable();
            DataTable ldtblQueryField = new DataTable();
            string lstrSelectQuery = string.Empty;
            int lintFieldID = 0;
            try
            {

                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                ldtblQueryField = objDBHelper.FillDataTable("SELECT DISTINCT FIELDID FROM QUERYDETAILS WHERE QUERYID = " + pintQueryID.ToString());
                if (ldtblQueryField.Rows.Count > 0)
                {
                    lintFieldID = Convert.ToInt32(ldtblQueryField.Rows[0]["FIELDID"]);
                }

                //lstrSelectQuery = "SELECT DISTINCT QUERYDETAILS.CRFOBJECTID, QUERYDETAILS.VISITID, CRFVISITS.VISITNAME, QUERYDETAILS.SECTIONID, ";
                lstrSelectQuery = "SELECT DISTINCT QUERYDETAILS.CRFOBJECTID, QUERYDETAILS.VISITID, CRFVISITS.VISITNAME, QUERYDETAILS.SECTIONID, ";
                lstrSelectQuery = lstrSelectQuery + "CRFVISITSECTIONS.SECTIONNAME,CRFVISITSECTIONS.SECTIONLABEL, QUERYDETAILS.FIELDID, ALLFIELDLIST.FIELDNAME, ALLFIELDLIST.FIELDLABEL, ALLFIELDLIST.CODELIST, ALLFIELDLIST.DATATYPE, QUERYDETAILS.ORIGINALVALUE, QUERYDETAILS.NEWVALUE, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrSelectQuery = lstrSelectQuery + "GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.ORIGINALVALUE) AS ORIGINALVALUEDISP, ";
                    lstrSelectQuery = lstrSelectQuery + "GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.NEWVALUE) AS NEWVALUEDISP, ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrSelectQuery = lstrSelectQuery + "dbo.GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.ORIGINALVALUE) AS ORIGINALVALUEDISP, ";
                    lstrSelectQuery = lstrSelectQuery + "dbo.GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.NEWVALUE) AS NEWVALUEDISP, ";
                }
                lstrSelectQuery = lstrSelectQuery + "SITE.SITEIDENTIFIER, SITE.SITEID, QUERYMASTER.QUERYDESCRIPTION, SITE.SITETYPE, QUERYMASTER.STATUS, CRFDATA.CURRVERSIONID AS VERSIONID, QUERYMASTER.RULEID, QUERYDETAILS.MR_ROWID,ALLFIELDLIST.TABORDER FROM QUERYDETAILS ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CRFVISITS ON CRFVISITS.VISITID = QUERYDETAILS.VISITID  AND CRFVISITS.CRFOBJECTID =  QUERYDETAILS.CRFOBJECTID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CRFVISITSECTIONS ON CRFVISITSECTIONS.SECTIONID = QUERYDETAILS.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND CRFVISITSECTIONS.VISITID = QUERYDETAILS.VISITID ";
                lstrSelectQuery = lstrSelectQuery + "AND CRFVISITSECTIONS.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLFIELDLIST ON ALLFIELDLIST.FIELDID = QUERYDETAILS.FIELDID ";
                if(lintFieldID<=700)
                    lstrSelectQuery = lstrSelectQuery + "AND ALLFIELDLIST.SECTIONID = QUERYDETAILS.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND ALLFIELDLIST.VERSIONID = CRFDATA.CURRVERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND ALLFIELDLIST.CONTROLTYPE != 'ImageMap' ";
                lstrSelectQuery = lstrSelectQuery + "WHERE QUERYDETAILS.QUERYID = " + pintQueryID.ToString();
                lstrSelectQuery = lstrSelectQuery + " UNION ";
                lstrSelectQuery = lstrSelectQuery + "SELECT DISTINCT QUERYDETAILS.CRFOBJECTID,"; 
                lstrSelectQuery = lstrSelectQuery + "QUERYDETAILS.VISITID, CRFVISITS.VISITNAME, QUERYDETAILS.SECTIONID, ";
                lstrSelectQuery = lstrSelectQuery + "CRFVISITSECTIONS.SECTIONNAME, CRFVISITSECTIONS.SECTIONLABEL, QUERYDETAILS.FIELDID, ALLFIELDLIST.FIELDNAME, ALLFIELDLIST.FIELDLABEL, ALLFIELDLIST.CODELIST, ALLFIELDLIST.DATATYPE, QUERYDETAILS.ORIGINALVALUE, QUERYDETAILS.NEWVALUE, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrSelectQuery = lstrSelectQuery + "GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.ORIGINALVALUE) AS ORIGINALVALUEDISP, ";
                    lstrSelectQuery = lstrSelectQuery + "GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.NEWVALUE) AS NEWVALUEDISP, ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrSelectQuery = lstrSelectQuery + "dbo.GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.ORIGINALVALUE) AS ORIGINALVALUEDISP, ";
                    lstrSelectQuery = lstrSelectQuery + "dbo.GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.NEWVALUE) AS NEWVALUEDISP, ";
                }
                lstrSelectQuery = lstrSelectQuery + "SITE.SITEIDENTIFIER, SITE.SITEID, QUERYMASTER.QUERYDESCRIPTION, SITE.SITETYPE, QUERYMASTER.STATUS, CRFDATA.CURRVERSIONID AS VERSIONID, QUERYMASTER.RULEID, QUERYDETAILS.MR_ROWID,ALLFIELDLIST.TABORDER FROM QUERYDETAILS ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CRFVISITS ON CRFVISITS.VISITID = QUERYDETAILS.VISITID AND CRFVISITS.CRFOBJECTID =  QUERYDETAILS.CRFOBJECTID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CRFVISITSECTIONS ON CRFVISITSECTIONS.SECTIONID = QUERYDETAILS.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND CRFVISITSECTIONS.VISITID = QUERYDETAILS.VISITID ";
                lstrSelectQuery = lstrSelectQuery + "AND CRFVISITSECTIONS.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLFIELDLIST ON ALLFIELDLIST.FIELDID = QUERYDETAILS.FIELDID ";
                if (lintFieldID <= 700)
                    lstrSelectQuery = lstrSelectQuery + "AND ALLFIELDLIST.SECTIONID = QUERYDETAILS.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND ALLFIELDLIST.VERSIONID = CRFDATA.CURRVERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND ALLFIELDLIST.CONTROLTYPE = 'ImageMap' ";
                lstrSelectQuery = lstrSelectQuery + "WHERE QUERYDETAILS.QUERYID = " + pintQueryID.ToString();
                lstrSelectQuery = lstrSelectQuery + " AND QUERYDETAILS.FIELDID IN ((SELECT ";
                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + " TOP 1 ";
                lstrSelectQuery = lstrSelectQuery + " FIELDID FROM QUERYDETAILS WHERE QUERYID = " + pintQueryID.ToString();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + " AND ROWNUM = 1 ";
                lstrSelectQuery = lstrSelectQuery + "))";
                lstrSelectQuery = lstrSelectQuery + " UNION ";
                //lstrSelectQuery = lstrSelectQuery + "SELECT DISTINCT QUERYDETAILS.CRFOBJECTID, QUERYDETAILS.VISITID, CRFVISITS.VISITNAME, QUERYDETAILS.SECTIONID, ";
                lstrSelectQuery = lstrSelectQuery + "SELECT DISTINCT QUERYDETAILS.CRFOBJECTID, QUERYDETAILS.VISITID, CRFVISITS.VISITNAME, QUERYDETAILS.SECTIONID, ";
                lstrSelectQuery = lstrSelectQuery + "CRFVISITSECTIONS.SECTIONNAME,CRFVISITSECTIONS.SECTIONLABEL,  QUERYDETAILS.FIELDID, ALLMRTABLECOLUMNDETAILS.COLUMNNAME AS FIELDNAME, ";
                lstrSelectQuery = lstrSelectQuery + "ALLMRTABLECOLUMNDETAILS.COLUMNLABEL AS FIELDLABEL, ALLMRTABLECOLUMNDETAILS.COLUMNCODELISTNAME AS CODELIST, ALLMRTABLECOLUMNDETAILS.COLUMNFIELDDATATYPE AS DATATYPE, QUERYDETAILS.ORIGINALVALUE, QUERYDETAILS.NEWVALUE, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrSelectQuery = lstrSelectQuery + "GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.ORIGINALVALUE) AS ORIGINALVALUEDISP, ";
                    lstrSelectQuery = lstrSelectQuery + "GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.NEWVALUE) AS NEWVALUEDISP, ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrSelectQuery = lstrSelectQuery + "dbo.GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.ORIGINALVALUE) AS ORIGINALVALUEDISP, ";
                    lstrSelectQuery = lstrSelectQuery + "dbo.GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.NEWVALUE) AS NEWVALUEDISP, ";
                }
                lstrSelectQuery = lstrSelectQuery + "SITE.SITEIDENTIFIER, SITE.SITEID, QUERYMASTER.QUERYDESCRIPTION, SITE.SITETYPE, ";
                lstrSelectQuery = lstrSelectQuery + "QUERYMASTER.STATUS, CRFDATA.VERSIONID, QUERYMASTER.RULEID, QUERYDETAILS.MR_ROWID,ALLMRTABLECOLUMNDETAILS.COLUMNID as TABORDER FROM QUERYDETAILS ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CRFVISITS ON CRFVISITS.VISITID = QUERYDETAILS.VISITID AND CRFVISITS.CRFOBJECTID =  QUERYDETAILS.CRFOBJECTID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CRFVISITSECTIONS ON CRFVISITSECTIONS.SECTIONID = QUERYDETAILS.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND CRFVISITSECTIONS.VISITID = QUERYDETAILS.VISITID AND CRFVISITSECTIONS.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLMRTABLEDETAILS ON ALLMRTABLEDETAILS.SECTIONID = QUERYDETAILS.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND ALLMRTABLEDETAILS.VERSIONID = CRFDATA.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLMRTABLECOLUMNDETAILS ON ALLMRTABLECOLUMNDETAILS.TABLEID = ALLMRTABLEDETAILS.TABLEID ";
                lstrSelectQuery = lstrSelectQuery + "AND ALLMRTABLECOLUMNDETAILS.VERSIONID = CRFDATA.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND QUERYDETAILS.FIELDID = ALLMRTABLECOLUMNDETAILS.COLUMNID ";
                lstrSelectQuery = lstrSelectQuery + "WHERE QUERYDETAILS.QUERYID = " + pintQueryID.ToString();
                lstrSelectQuery = lstrSelectQuery + " ORDER BY SECTIONID,TABORDER ASC ";
                ldtblQueryDetail = objDBHelper.FillDataTable(lstrSelectQuery);                    
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            finally
            {
            }
            return ldtblQueryDetail;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCRFObjectIDforQueryID
        Description : To get CRFObjectID for a QueryID
        Author : GOWRISHANKAR S
        Arguments : string pstrTrialName, string pstrQueryID, string pstrGlobalUpdateID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetCRFObjectIDforQueryID(string pstrTrialName, string pstrQueryID, string pstrGlobalUpdateID, string pstrSiteID)
        {
            DataTable ldtbldisabledFields = new DataTable();
            string lstrSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (pstrGlobalUpdateID.Trim()==string.Empty)
                {
                    lstrSelectQuery = "SELECT DISTINCT CRFOBJECTID FROM QUERYDETAILS WHERE QueryID = " + pstrQueryID;
                }
                else
                {
                    lstrSelectQuery = "SELECT DISTINCT CRFOBJECTID FROM GLOBALUPDATESITESUBJECTS WHERE GLOBALUPDATEID = " + pstrGlobalUpdateID+ " AND SITEID = " +  pstrSiteID;
                }
                
                ldtbldisabledFields = objDBHelper.FillDataTable(lstrSelectQuery);
            }
            catch (Exception ExGetDisableFieldDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetDisableFieldDetails);
            }
            finally
            {
            }
            return ldtbldisabledFields;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetQueryNextStatus
        Description : To get Query Next Status
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintFieldID, pintSectionID, pstrSectionName
        Returns : datatable
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public DataTable GetDisableFieldDetails(string pstrTrialName, int pintRuleID, int pintSectionID, int pintVersionID)
        {
            DataTable ldtbldisabledFields = new DataTable();
            string lstrSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT FIELDID, ENTIREROW, ENTIRECOLUMN, ENTIRETABLE, ROWNAME, COLUMNNAME, ROWIDCF, COLUMNID FROM CFRULEDISABLEDFIELDS ";
                lstrSelectQuery += " WHERE RULEID = '" + pintRuleID.ToString() + "' ";
                lstrSelectQuery += " AND SECTIONID = '" + pintSectionID.ToString() + "' ";
                lstrSelectQuery += " AND VERSIONID = '" + pintVersionID.ToString() + "' ";
                ldtbldisabledFields = objDBHelper.FillDataTable(lstrSelectQuery);
            }
            catch (Exception ExGetDisableFieldDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetDisableFieldDetails);
            }
            finally
            {
            }
            return ldtbldisabledFields;
        }

        public DataTable GetColumnDetails(string pstrTrialName, int pintRuleID, int pintSectionID, string strMRTableName, int pintVersionID)
        {
            DataTable ldtblColumnDetails = new DataTable();
            string lstrSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT COLUMNID FROM MRTABLECOLUMNDETAILS MRCOL, MRTABLEDETAILS MRTAB WHERE MRCOL.TABLEID = MRTAB.TABLEID AND ";
                lstrSelectQuery += " UPPER(MRTAB.TABLENAME) = UPPER('" + strMRTableName + "') AND MR_COL_LABEL IN(SELECT COLUMNNAME FROM CFRULEDISABLEDFIELDS ";
                lstrSelectQuery += " WHERE RULEID = " + pintRuleID.ToString() + " AND SECTIONID = " + pintSectionID.ToString() + ")";
                ldtblColumnDetails = objDBHelper.FillDataTable(lstrSelectQuery);
            }
            catch (Exception ExGetDisableFieldDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetDisableFieldDetails);
            }
            finally
            {
            }
            return ldtblColumnDetails;
        }

        public string[] GetQueryIDList(string pstrTrialName, DataTable dtFieldDetails, int pintCrfObjectID, int pintVisitID, int pintSectionID, int pintSourceFieldID, int pintMRRowID)
        {
            DataTable ldtblColumnDetails = new DataTable();
            string lstrSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT DISTINCT QD.QUERYID FROM QUERYDETAILS QD, QUERYMASTER QM";
                lstrSelectQuery += " WHERE CRFOBJECTID = '" + pintCrfObjectID + "'";
                lstrSelectQuery += " AND VISITID = '" + pintVisitID + "' AND SECTIONID = '" + pintSectionID + "'";
                lstrSelectQuery += " AND MR_ROWID = '" + pintMRRowID.ToString() + "' AND FIELDID in (";
                foreach (DataRow drow in dtFieldDetails.Rows)
                {
                    string strTempSQL = string.Empty;
                    if (pintMRRowID != 0)
                        strTempSQL = drow["columnid"].ToString();
                    else
                    {
                        strTempSQL = drow["fieldid"].ToString();
                        strTempSQL = strTempSQL.Remove(0, pintSectionID.ToString().Length - 1);
                    }
                    lstrSelectQuery += strTempSQL + ",";
                }
                //strSQL = strSQL.TrimEnd(',');
                lstrSelectQuery += "" + pintSourceFieldID + ")";
                //Commented by Satya
                //strSQL += " AND qd.queryid = qm.queryid AND qm.status <> 'F'";
                lstrSelectQuery += " AND QD.QUERYID = QM.QUERYID AND QM.STATUS <> 'S' AND QM.STATUS <> 'E' AND QM.STATUS <> 'F'";
                DataTable dtQueryID = objDBHelper.FillDataTable(lstrSelectQuery);
                string[] strQueryIDs = new string[dtQueryID.Rows.Count];
                for (int i = 0; i < dtQueryID.Rows.Count; i++)
                {
                    strQueryIDs[i] = dtQueryID.Rows[i]["queryid"].ToString();
                }
                return strQueryIDs;
            }
            catch (Exception ExGetDisableFieldDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetDisableFieldDetails);
                return null;
            }
            finally
            {
            }
        }

        public void UpdateCFRuleFieldsValue(string pstrTrialName, string pstrLoginID, string pstrLanguage, int pintCrfObjectID, int pintVisitID, int pintFieldID, int pintSectionID, string pstrSectionName, int pintVersionID, int pintRowID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            DataTable ldtblQueryCFRuleDetail = new DataTable();
            string lstrSelectQuery = string.Empty;
            StringBuilder lstrCRFAuditInsertQuery = new StringBuilder();
            string lstrTableName = "CRF_" + pstrSectionName;
            int lintLoop = 0;
            string lstrFieldName = string.Empty;
            string lstrUIFieldOldValue = string.Empty;
            int lintExecuteResult = 0;
            string lstrUTCDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            string lstrComments = string.Empty;
            string lstrDescription = "RES_MSG_AFTEREXECUTINGUIRULE";
            try
            {
                AuditTrails objAuditTrials = new AuditTrails();
                lstrSelectQuery = "SELECT CFRULEDISABLEDFIELDS.FIELDID, CFRULESECTIONFILEDLIST.TABLEID, CFRULESECTIONFILEDLIST.TABLENAME, ";
                lstrSelectQuery = lstrSelectQuery + "CFRULESECTIONFILEDLIST.COLUMNID, CFRULESECTIONFILEDLIST.RULEOPERAND, CFRULES.RULETEXT, CFRULESECTIONFILEDLIST.RULEID, FROM CFRULESECTIONFILEDLIST ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CFRULEDISABLEDFIELDS ON CFRULEDISABLEDFIELDS.RULEID = CFRULESECTIONFILEDLIST.RULEID ";
                lstrSelectQuery = lstrSelectQuery + "AND CFRULESECTIONFILEDLIST.SECTIONID = CFRULEDISABLEDFIELDS.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND CFRULEDISABLEDFIELDS.VERSIONID =  CFRULESECTIONFILEDLIST.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CFRULES ON CFRULES.RULEID = CFRULESECTIONFILEDLIST.RULEID ";
                lstrSelectQuery = lstrSelectQuery + "AND CFRULES.VERSIONID = CFRULESECTIONFILEDLIST.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "WHERE CFRULESECTIONFILEDLIST.SECTIONID = " + pintSectionID.ToString() + " AND CFRULESECTIONFILEDLIST.FIELDID = " + pintFieldID.ToString();
                ldtblQueryCFRuleDetail = pobjDBHelper.FillDataTable(lstrSelectQuery);
                if (ldtblQueryCFRuleDetail.Rows.Count > 0)
                {

                    for (lintLoop = 0; lintLoop < ldtblQueryCFRuleDetail.Rows.Count; lintLoop++)
                    {
                        if (Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["TABLENAME"]) != string.Empty)
                        {
                            lstrTableName = Convert.ToString(ldtblQueryCFRuleDetail.Rows[0]["TABLENAME"]);
                            lstrSelectQuery = "SELECT COLUMNNAME FROM ALLMRTABLECOLUMNDETAILS WHERE COLUMNID = " + Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["COLUMNID"]) + " AND TABLEID = " + Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["TABLEID"]) + " AND VERSIONID = " + pintVersionID.ToString();
                        }
                        else
                            lstrSelectQuery = "SELECT FIELDNAME FROM ALLFIELDLIST WHERE FIELDID = " + Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["FIELDID"]) + " AND SECTIONID = " + pintSectionID.ToString() + " AND VERSIONID = " + pintVersionID.ToString(); ;
                        lstrFieldName = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));

                        lstrSelectQuery = "SELECT " + lstrFieldName + " FROM " + lstrTableName + " WHERE CRFOBJECTID = " + pintCrfObjectID.ToString() + " AND VISITID  = " + pintVisitID.ToString();
                        if (Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["TABLENAME"]) != string.Empty)
                            lstrSelectQuery = lstrSelectQuery + "AND SECTIONID = " + pintSectionID.ToString();
                        lstrUIFieldOldValue = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));

                        objAuditTrials.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pintCrfObjectID.ToString(), pintVisitID.ToString(), pintSectionID.ToString(), Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["FIELDID"]),
                            pintRowID.ToString(), pintVersionID.ToString(), pstrLoginID, "", "Desktop", "", lstrUIFieldOldValue, lstrDescription, lstrComments, pobjDBHelper, pobjTrans);
                    }
                }
            }
            catch (Exception ExGetQueryCFRuleDetail)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetQueryCFRuleDetail);
            }
            finally
            {
            }
        }

        public DataTable GetQueryCFRuleDetail(string pstrTrialName, int pintCrfObjectID, int pintVisitID, int pintFieldID, int pintSectionID, string pstrSectionName, int pintVersionID)
        {
            DataTable ldtblQueryCFRuleDetail = new DataTable();
            DataTable ldtblCFRuleDetail = new DataTable();
            DataTable ldtblTemp = new DataTable();
            string lstrSelectQuery = string.Empty;
            string lstrFieldName = string.Empty;
            string lstrFieldDataType = string.Empty;
            string lstrUIFieldValue = string.Empty;
            int lintLoop = 0;
            string lstrTableName = "CRF_"+pstrSectionName;
            ldtblCFRuleDetail.Columns.Add("RULETEXT");
            ldtblCFRuleDetail.Columns.Add("RULEID");
            ldtblCFRuleDetail.Columns.Add("RULEOPERAND");
            ldtblCFRuleDetail.Columns.Add("FIELDVALUE");
            ldtblCFRuleDetail.Columns.Add("DATATYPE");
            DataRow drowField;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT CFRULEDISABLEDFIELDS.FIELDID, CFRULESECTIONFILEDLIST.TABLEID, CFRULESECTIONFILEDLIST.TABLENAME, ";
                lstrSelectQuery = lstrSelectQuery + "CFRULESECTIONFILEDLIST.COLUMNID, CFRULESECTIONFILEDLIST.RULEOPERAND, CFRULES.RULETEXT, CFRULESECTIONFILEDLIST.RULEID FROM CFRULESECTIONFILEDLIST ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CFRULEDISABLEDFIELDS ON CFRULEDISABLEDFIELDS.RULEID = CFRULESECTIONFILEDLIST.RULEID ";
                lstrSelectQuery = lstrSelectQuery + "AND CFRULESECTIONFILEDLIST.SECTIONID = CFRULEDISABLEDFIELDS.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND CFRULEDISABLEDFIELDS.VERSIONID =  CFRULESECTIONFILEDLIST.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CFRULES ON CFRULES.RULEID = CFRULESECTIONFILEDLIST.RULEID ";
                lstrSelectQuery = lstrSelectQuery + "AND CFRULES.VERSIONID = CFRULESECTIONFILEDLIST.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "WHERE CFRULESECTIONFILEDLIST.SECTIONID = "+pintSectionID.ToString()+" AND CFRULESECTIONFILEDLIST.FIELDID = " + pintFieldID.ToString();
                ldtblQueryCFRuleDetail = objDBHelper.FillDataTable(lstrSelectQuery);
                if (ldtblQueryCFRuleDetail.Rows.Count > 0)
                {
                    
                    for (lintLoop = 0; lintLoop < ldtblQueryCFRuleDetail.Rows.Count; lintLoop++)
                    {
                        if (Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["TABLENAME"]) != string.Empty)
                        {
                            lstrTableName = Convert.ToString(ldtblQueryCFRuleDetail.Rows[0]["TABLENAME"]);
                            lstrSelectQuery = "SELECT COLUMNNAME, COLUMNDATATYPE AS DATATYPE FROM ALLMRTABLECOLUMNDETAILS WHERE COLUMNID = " + Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["COLUMNID"]) + " AND TABLEID = " + Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["TABLEID"]) + " AND VERSIONID = " + pintVersionID.ToString();
                        }
                        else
                            lstrSelectQuery = "SELECT FIELDNAME, DATATYPE FROM ALLFIELDLIST WHERE FIELDID = " + Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["FIELDID"]) + " AND SECTIONID = " + pintSectionID.ToString() + " AND VERSIONID = " + pintVersionID.ToString(); ;
                        ldtblTemp.Rows.Clear();
                        ldtblTemp = objDBHelper.FillDataTable(lstrSelectQuery);
                        if (ldtblTemp.Rows.Count > 0)
                        {
                            lstrFieldName = ldtblTemp.Rows[0]["FIELDNAME"].ToString();
                            lstrFieldDataType = ldtblTemp.Rows[0]["DATATYPE"].ToString();
                        }

                        lstrSelectQuery = "SELECT " + lstrFieldName + " FROM " + lstrTableName + " WHERE CRFOBJECTID = " + pintCrfObjectID.ToString() + " AND VISITID  = " + pintVisitID.ToString();
                        if (Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["TABLENAME"]) != string.Empty)
                            lstrSelectQuery = lstrSelectQuery + "AND SECTIONID = " + pintSectionID.ToString();
                        lstrUIFieldValue = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                        drowField = ldtblCFRuleDetail.NewRow();
                        drowField["RULETEXT"] = Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["RULETEXT"]);
                        drowField["RULEID"] = Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["RULEID"]);
                        drowField["RULEOPERAND"] = Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["RULEOPERAND"]);
                        drowField["FIELDVALUE"] = lstrUIFieldValue;
                        drowField["DATATYPE"] = lstrFieldDataType;
                        ldtblCFRuleDetail.Rows.Add(drowField);
                    }
                }
            }
            catch (Exception ExGetQueryCFRuleDetail)
            {
                throw ExGetQueryCFRuleDetail;
            }
            finally
            {
            }
            return ldtblCFRuleDetail;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetQueryNextStatus
        Description : To get Query Next Status
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrTrialType, pchrCurrentQueryStatus
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public string GetQueryNextStatus(string pstrTrialName, string pstrTrialType, string pstrCurrentQueryStatus)
        {
            string lstrSelectQuery = string.Empty;
            string pstrNextQueryStatus = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT STATUS FROM ";
                lstrSelectQuery = lstrSelectQuery + "(SELECT ";
                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + " TOP 100 PERCENT ";
                lstrSelectQuery = lstrSelectQuery + " STATUSID, STATUS, STATUSNAME, row_number() OVER(ORDER BY STATUSID) AS RANK ";
                lstrSelectQuery = lstrSelectQuery + "FROM QUERYWORKFLOW WHERE ISCHECKED = 1 AND TRIALTYPE = '"+pstrTrialType+"' ";
                lstrSelectQuery = lstrSelectQuery + "AND STATUSID > (SELECT DISTINCT STATUSID FROM QUERYWORKFLOW WHERE ISCHECKED = 1 ";
                lstrSelectQuery = lstrSelectQuery + "AND TRIALTYPE = '"+pstrTrialType+"' AND STATUS='"+pstrCurrentQueryStatus.ToString()+"') ";
                lstrSelectQuery = lstrSelectQuery + "ORDER BY STATUSID) A WHERE RANK = 1 ";
                pstrNextQueryStatus = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery)).Trim();
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            finally
            {
            }
            return pstrNextQueryStatus;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSingleCRFObjectIDForQueryID
        Description : To get Single CRFObjectID for QueryID
        Author : GOWRISHANKAR S
        Arguments : string pstrTrialName, int pintQueryID
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public string GetSingleCRFObjectIDForQueryID(string pstrTrialName, int pintQueryID)
        {
            string lstrSelectQuery = string.Empty;
            string pstrCrfObjectID = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT CRFOBJECTID FROM QUERYDETAILS WHERE QUERYID = " + pintQueryID.ToString();
                pstrCrfObjectID = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery)).Trim();
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            finally
            {
            }
            return pstrCrfObjectID;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : VerifyResolvedStatus
        Description : To get Query Details for a QueryID
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrTrialType
        Returns : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public int VerifyStatus(string pstrTrialName, string pstrTrialType, char pchrQueryStatus)
        {
            string lstrSelectQuery = string.Empty;
            int lintStatusCount = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT Count(*) FROM QUERYWORKFLOW WHERE ISCHECKED = 1 AND TRIALTYPE = '" + pstrTrialType + "' AND STATUS='" + pchrQueryStatus .ToString()+ "' ";
                lintStatusCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSelectQuery));
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            finally
            {
            }
            return lintStatusCount;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : IsStatusEnabled
        Description : To get Query Details for a QueryID
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrTrialType
        Returns : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public int IsStatusEnabled(string pstrTrialName, string pstrTrialType, char pchrQueryStatus)
        {
            string lstrSelectQuery = string.Empty;
            int lintIsChecked = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT DISTINCT ISCHECKED FROM QUERYWORKFLOW WHERE TRIALTYPE = '" + pstrTrialType + "' AND STATUS='" + pchrQueryStatus + "' ";
                lintIsChecked = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSelectQuery));
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            finally
            {
            }
            return lintIsChecked;
        }

        

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPrintedQueryIds
        Description : To get Query Ids for a parrticular print Id
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintPrintId
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetPrintedQueryIds(string pstrTrialName, int pintPrintId)
        {
            string lstrPrintedQueryIds = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrPrintedQueryIds = Convert.ToString(objDBHelper.ExecuteScalar("SELECT QUERYLIST FROM PRINTQUERYLOG WHERE PRINTID = " + pintPrintId.ToString()));
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            finally
            {
            }
            return lstrPrintedQueryIds;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetQueriesCount
        Description : To get Query Ids count for a selected status
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrQueryIDs, pstrQueryStatus
        Returns : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public int GetQueriesCount(string pstrTrialName, string pstrQueryIDs, string pstrQueryStatus)
        {
            string lstrSelectQuery = string.Empty;
            int lintQueriesCount = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT COUNT(*) AS COUNT FROM QUERYMASTER ";
                lstrSelectQuery = lstrSelectQuery + "WHERE QUERYID IN ( " + pstrQueryIDs + " ) ";
                lstrSelectQuery = lstrSelectQuery + "AND STATUS IN (" + pstrQueryStatus + ")";
                lintQueriesCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSelectQuery));
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                lintQueriesCount = 0;
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            finally
            {
            }
            return lintQueriesCount;
        }



        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetApprovalStatus
        Description : To get Query Ids count for a selected status
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintQueryID
        Returns : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public int GetApprovalStatus(string pstrTrialName, int pintQueryID)
        {
            string lstrSelectQuery = string.Empty;
            int lintApprovalStatus = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT APPROVALREQ FROM RULEDETAILS where RULEID in (SELECT RULEID from QUERYMASTER where queryid = "+ pintQueryID.ToString() +")"; 
                lintApprovalStatus = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSelectQuery));
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                lintApprovalStatus = 0;
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            finally
            {
            }
            return lintApprovalStatus;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalUpdateInfo
        Description : To get Global Update Information for a particluar global update id
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintPrintId
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetGlobalUpdateInfo(string pstrTrialName, int pintGlobalUpdateId, ref string pstrVisitName, ref string pstrSectionName, ref string pstrFieldName,  ref string pstrNewValue, ref string pstrDescription, ref string pstrVersionID)
        {
            string lstrSelectQuery = string.Empty;
            DataTable dtblSiteInfo = new DataTable();
            IDataReader drdrGlobalUpdate = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                IDbConnection dconGlobalUpdate = objDBHelper.GetConnObject();

                lstrSelectQuery = "SELECT DISTINCT ALLVISITLIST.VISITNAME, ALLSECTIONLIST.SECTIONNAME, ALLFIELDLIST.FIELDNAME, ALLFIELDLIST.FIELDLABEL, ";
                lstrSelectQuery = lstrSelectQuery + "GLOBALUPDATEJOBLIST.DESCRIPTION, GLOBALUPDATEJOBLIST.NEWVALUE, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + "GETDECODEVALUE(null,GLOBALUPDATEJOBLIST.VISITID,GLOBALUPDATEJOBLIST.SECTIONID,GLOBALUPDATEJOBLIST.FIELDID,GLOBALUPDATEJOBLIST.NEWVALUE) AS NEWVALUEDISP, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + "dbo.GETDECODEVALUE(null,GLOBALUPDATEJOBLIST.VISITID,GLOBALUPDATEJOBLIST.SECTIONID,GLOBALUPDATEJOBLIST.FIELDID,GLOBALUPDATEJOBLIST.NEWVALUE) AS NEWVALUEDISP, ";
                lstrSelectQuery = lstrSelectQuery + "DEPLOYEDFORMDTLS.VERSIONID  ";
                lstrSelectQuery = lstrSelectQuery + "FROM GLOBALUPDATEJOBLIST ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = GLOBALUPDATEJOBLIST.VISITID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLSECTIONLIST ON ALLSECTIONLIST.SECTIONID = GLOBALUPDATEJOBLIST.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLFIELDLIST ON ALLFIELDLIST.FIELDID = GLOBALUPDATEJOBLIST.FIELDID ";
                lstrSelectQuery = lstrSelectQuery + "AND ALLFIELDLIST.SECTIONID = GLOBALUPDATEJOBLIST.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN DEPLOYEDFORMDTLS ON DEPLOYEDFORMDTLS.VERSIONID = ALLSECTIONLIST.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "WHERE GLOBALUPDATEJOBLIST.GLOBALUPDATEID = " + pintGlobalUpdateId.ToString();
                lstrSelectQuery = lstrSelectQuery + " UNION ";
                lstrSelectQuery = lstrSelectQuery + "SELECT DISTINCT ALLVISITLIST.VISITNAME, ALLSECTIONLIST.SECTIONNAME, ";
                lstrSelectQuery = lstrSelectQuery + "ALLMRTABLECOLUMNDETAILS.COLUMNNAME AS FIELDNAME, ALLMRTABLECOLUMNDETAILS.COLUMNLABEL AS FIELDLABEL, ";
                lstrSelectQuery = lstrSelectQuery + "GLOBALUPDATEJOBLIST.DESCRIPTION, ";
                lstrSelectQuery = lstrSelectQuery + "GLOBALUPDATEJOBLIST.NEWVALUE, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + "GETDECODEVALUE(null,GLOBALUPDATEJOBLIST.VISITID,GLOBALUPDATEJOBLIST.SECTIONID,GLOBALUPDATEJOBLIST.FIELDID,GLOBALUPDATEJOBLIST.NEWVALUE) AS NEWVALUEDISP, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + "dbo.GETDECODEVALUE(null,GLOBALUPDATEJOBLIST.VISITID,GLOBALUPDATEJOBLIST.SECTIONID,GLOBALUPDATEJOBLIST.FIELDID,GLOBALUPDATEJOBLIST.NEWVALUE) AS NEWVALUEDISP, ";
                lstrSelectQuery = lstrSelectQuery + "DEPLOYEDFORMDTLS.VERSIONID FROM GLOBALUPDATEJOBLIST ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = GLOBALUPDATEJOBLIST.VISITID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLSECTIONLIST ON ALLSECTIONLIST.SECTIONID = GLOBALUPDATEJOBLIST.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLMRTABLEDETAILS ON ALLMRTABLEDETAILS.SECTIONID = ALLSECTIONLIST.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND ALLMRTABLEDETAILS.VERSIONID = ALLSECTIONLIST.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLMRTABLECOLUMNDETAILS ON ALLMRTABLECOLUMNDETAILS.TABLEID = ALLMRTABLEDETAILS.TABLEID ";
                lstrSelectQuery = lstrSelectQuery + "AND ALLMRTABLECOLUMNDETAILS.VERSIONID = ALLSECTIONLIST.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN DEPLOYEDFORMDTLS ON DEPLOYEDFORMDTLS.VERSIONID = ALLSECTIONLIST.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "WHERE GLOBALUPDATEJOBLIST.GLOBALUPDATEID = " + pintGlobalUpdateId.ToString();

                drdrGlobalUpdate = objDBHelper.ExecuteDataReader(lstrSelectQuery, dconGlobalUpdate);
                while (drdrGlobalUpdate.Read())
                {
                    pstrVisitName = Convert.ToString(drdrGlobalUpdate["VISITNAME"]).Trim();
                    pstrSectionName = Convert.ToString(drdrGlobalUpdate["SECTIONNAME"]).Trim();
                    pstrFieldName = Convert.ToString(drdrGlobalUpdate["FIELDLABEL"]).Trim();
                    pstrNewValue = Convert.ToString(drdrGlobalUpdate["NEWVALUEDISP"]).Trim();
                    pstrDescription = Convert.ToString(drdrGlobalUpdate["DESCRIPTION"]).Trim();
                    pstrVersionID = Convert.ToString(drdrGlobalUpdate["VERSIONID"]).Trim();
                }
                drdrGlobalUpdate.Close();

                lstrSelectQuery = "SELECT DISTINCT G.GLOBALUPDATEID, S.SITEID, S.APPROVALREQUIRED, S.ALLORSOME, S.QUERYID, SM.SITEIDENTIFIER, ";
                lstrSelectQuery = lstrSelectQuery + " '' AS SUBJECTID   FROM GLOBALUPDATEJOBLIST G, GLOBALUPDATESITES S, GLOBALUPDATESITESUBJECTS J, SITE SM, CRFDATA CD ";
                lstrSelectQuery = lstrSelectQuery + "WHERE J.SITEID = S.SITEID AND J.GLOBALUPDATEID = S.GLOBALUPDATEID AND S.GLOBALUPDATEID  = G.GLOBALUPDATEID ";
                lstrSelectQuery = lstrSelectQuery + "AND SM.SITEID = S.SITEID AND CD.CRFOBJECTID = J.CRFOBJECTID AND G.globalupdateid = " + pintGlobalUpdateId.ToString();

                dtblSiteInfo = objDBHelper.FillDataTable(lstrSelectQuery);
                string lstrSubjectID = string.Empty;
                if (dtblSiteInfo.Rows.Count > 0)
                {
                    for (int lintSiteLoop = 0; lintSiteLoop < dtblSiteInfo.Rows.Count; lintSiteLoop++)
                    {
                        lstrSelectQuery = string.Empty;
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            lstrSelectQuery = lstrSelectQuery + "SELECT XMLAGG(XMLELEMENT(e,DECODE(SUBJECTID, NULL, SCREENINGID, SUBJECTID) || ',')).EXTRACT('//text()').GetClobVal() FROM CRFDATA INNER JOIN ";
                            lstrSelectQuery = lstrSelectQuery + "GLOBALUPDATESITESUBJECTS ON GLOBALUPDATESITESUBJECTS.CRFOBJECTID = CRFDATA.CRFOBJECTID ";
                            lstrSelectQuery = lstrSelectQuery + " AND GLOBALUPDATESITESUBJECTS.SITEID = " + dtblSiteInfo.Rows[lintSiteLoop]["SITEID"].ToString() + " ";
                            lstrSelectQuery = lstrSelectQuery + " AND GLOBALUPDATESITESUBJECTS.GLOBALUPDATEID = " + pintGlobalUpdateId.ToString() + " ";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            lstrSelectQuery = lstrSelectQuery + "SELECT SUBSTRING((SELECT ',' + CAST(RTRIM(CASE ISNULL(SUBJECTID,'') WHEN '' THEN SCREENINGID ELSE SUBJECTID END) AS varchar) ";
                            lstrSelectQuery = lstrSelectQuery + "FROM CRFDATA INNER JOIN  GLOBALUPDATESITESUBJECTS ON GLOBALUPDATESITESUBJECTS.CRFOBJECTID = CRFDATA.CRFOBJECTID ";
                            lstrSelectQuery = lstrSelectQuery + " AND GLOBALUPDATESITESUBJECTS.SITEID = " + dtblSiteInfo.Rows[lintSiteLoop]["SITEID"].ToString() + " ";
                            lstrSelectQuery = lstrSelectQuery + " AND GLOBALUPDATESITESUBJECTS.GLOBALUPDATEID = " + pintGlobalUpdateId.ToString() + " FOR XML PATH('')),2,200000) ";
                        }
                         lstrSubjectID =Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                         dtblSiteInfo.Rows[lintSiteLoop]["SUBJECTID"] = lstrSubjectID.TrimEnd(',');
                    }
                }
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            finally
            {
                if (drdrGlobalUpdate!=null)
                    drdrGlobalUpdate.Dispose();
            }
            return dtblSiteInfo;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateQueryStatus
        Description : To update query status
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrQueryIDs, pstrNewQueryStatus, pstrExistQueryStatus
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateQueryStatus(string pstrTrialName, string pstrQueryIDs, string pstrNewQueryStatus, string pstrExistQueryStatus, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            int lintExecuteResult = 0;
            bool lblnUpdateStatus = false;
            try
            {
                if (pstrExistQueryStatus.Length == 1)
                    pstrExistQueryStatus = "'" + pstrExistQueryStatus + "'";
                lstrSelectQuery = "UPDATE QUERYMASTER SET STATUS = '" + pstrNewQueryStatus + "' WHERE QueryID IN (" + pstrQueryIDs + ")";
                if (pstrExistQueryStatus.Trim() != string.Empty)
                {
                    lstrSelectQuery = lstrSelectQuery + " AND STATUS IN(" + pstrExistQueryStatus + ") ";
                }
                lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);
                lblnUpdateStatus = true;
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            return lblnUpdateStatus;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateOtherQueryStatusForField
        Description : To update other query status for same field
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrQueryIDs, pstrNewQueryStatus, pstrExistQueryStatus
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void UpdateOtherQueryStatusForField(string pstrTrialName, int pintQueryID, int pintCrfobjectID, int pintVisitID, int pintSectionID, int pintFieldID, int pintMRRowID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            int lintExecuteResult = 0;
            string lstrOtherQueryIds = string.Empty;
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,QUERYMASTER.QUERYID || ',')).EXTRACT('//text()').GetClobVal() QUERYID ";
                    lstrSelectQuery = lstrSelectQuery + " FROM QUERYDETAILS INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID ";
                    lstrSelectQuery = lstrSelectQuery + " WHERE QUERYMASTER.QUERYID <> " + pintQueryID.ToString();
                    lstrSelectQuery = lstrSelectQuery + " AND CRFOBJECTID = " + pintCrfobjectID.ToString() + " AND VISITID = " + pintVisitID.ToString();
                    lstrSelectQuery = lstrSelectQuery + " AND SECTIONID = " + pintSectionID.ToString() + " AND FIELDID = " + pintFieldID.ToString();
                    lstrSelectQuery = lstrSelectQuery + " AND MR_ROWID = " + pintMRRowID.ToString();
                    lstrSelectQuery = lstrSelectQuery + " AND QUERYMASTER.STATUS NOT IN ('U','S','F') ";
                    lstrOtherQueryIds = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));
                }
                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[Queryid] AS varchar)  ";
                    lstrSelectQuery = lstrSelectQuery + "FROM QUERYDETAILS T  ";
                    lstrSelectQuery = lstrSelectQuery + "INNER JOIN [dbo].[QueryMaster] QM ON QM.QUERYID = T.QUERYID  WHERE T.QUERYID <> " + pintQueryID.ToString() + " ";
                    lstrSelectQuery = lstrSelectQuery + "AND CRFOBJECTID = " + pintCrfobjectID.ToString() + " AND VISITID = " + pintVisitID.ToString() + " AND SECTIONID = " + pintSectionID.ToString() + " AND FIELDID = " + pintFieldID.ToString() + " AND MR_ROWID = " + pintMRRowID.ToString() + " ";
                    lstrSelectQuery = lstrSelectQuery + "AND QM.STATUS NOT IN ('U','S','F') ";
                    lstrSelectQuery = lstrSelectQuery + "FOR XML PATH('')),2,200000) AS SingleCol ";
                    lstrOtherQueryIds = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery,pobjTrans));
                }
                
                lstrOtherQueryIds = lstrOtherQueryIds.Trim().TrimEnd(',');
                if (lstrOtherQueryIds.Length > 0)
                {
                    lstrSelectQuery = "UPDATE QUERYMASTER SET STATUS = 'F', NEEDSREVIEW = 0 WHERE QueryID IN (" + lstrOtherQueryIds + ") ";
                    lstrSelectQuery = lstrSelectQuery + "AND QueryID <> " + pintQueryID.ToString();
                    lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);

                    lstrSelectQuery = "SELECT COUNT(*) as COUNT from querydetails where (originalvalue != newvalue or newvalue is null ) and queryid in (" + lstrOtherQueryIds;
			        lstrSelectQuery = lstrSelectQuery +") AND QueryID <> " + pintQueryID.ToString();
                    lintExecuteResult = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));
                    if (lintExecuteResult > 0)
                    {
                        lstrSelectQuery = "UPDATE QUERYMASTER SET PREVSTATUS = STATUS, STATUS = 'S', NEEDSREVIEW = 0 WHERE QUERYID in ("+lstrOtherQueryIds+") ";
                        lstrSelectQuery = lstrSelectQuery +"AND STATUS IN  ('A','P','M','Q') AND ";
                        lstrSelectQuery = lstrSelectQuery +"PREVSTATUS IS NULL ";
                        lstrSelectQuery = lstrSelectQuery + "AND QueryID <> " + pintQueryID.ToString();
                        lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);
                    }
                }
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateQueryDetails
        Description : To update query status
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintQueryID, pintCrfobjectID, pintVisitID, pintSectionID, pintFieldID, pintMRRowID, pstrNewFieldValue
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateQueryDetails(string pstrTrialName, int pintQueryID, int pintCrfobjectID, int pintVisitID, int pintSectionID, int pintFieldID, int pintMRRowID, string pstrNewFieldValue, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            // While updating Resolve all other queries related to the fieldid
            string lstrSelectQuery = string.Empty;
            int lintExecuteResult = 0;
            bool lblnUpdateStatus = false;
            int lintCount = 0;
            try
            {
                lstrSelectQuery = "SELECT COUNT(*) FROM QUERYDETAILS WHERE QUERYID = " + pintQueryID.ToString();
                lstrSelectQuery = lstrSelectQuery + " AND CRFOBJECTID = " + pintCrfobjectID.ToString();
                lstrSelectQuery = lstrSelectQuery + " AND VISITID = " + pintVisitID.ToString();
                lstrSelectQuery = lstrSelectQuery + " AND SECTIONID = " + pintSectionID.ToString();
                lstrSelectQuery = lstrSelectQuery + " AND FIELDID = " + pintFieldID.ToString();
                lstrSelectQuery = lstrSelectQuery + " AND MR_ROWID = " + pintMRRowID.ToString();
                lintCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));
                if (lintCount > 0)
                {
                    lstrSelectQuery = "UPDATE QUERYDETAILS SET NEWVALUE = '" + pstrNewFieldValue + "' WHERE QUERYID = " + pintQueryID.ToString();
                    lstrSelectQuery = lstrSelectQuery + " AND CRFOBJECTID = " + pintCrfobjectID.ToString();
                    lstrSelectQuery = lstrSelectQuery + " AND VISITID = " + pintVisitID.ToString();
                    lstrSelectQuery = lstrSelectQuery + " AND SECTIONID = " + pintSectionID.ToString();
                    lstrSelectQuery = lstrSelectQuery + " AND FIELDID = " + pintFieldID.ToString();
                    lstrSelectQuery = lstrSelectQuery + " AND MR_ROWID = " + pintMRRowID.ToString();
                    lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);
                }
                else
                {
                    lstrSelectQuery = "INSERT INTO QUERYDETAILS(QUERYID, CRFOBJECTID, VISITID, SECTIONID , FIELDID, MR_ROWID, PAGENUM, ORIGINALVALUE, NEWVALUE) VALUES (";
                    lstrSelectQuery = lstrSelectQuery + pintQueryID.ToString() + "," + pintCrfobjectID.ToString() + "," + pintVisitID.ToString() + "," + pintSectionID.ToString() + "," + pintFieldID.ToString() + ",";
                    lstrSelectQuery = lstrSelectQuery + pintMRRowID.ToString() + ",0,null,'" + pstrNewFieldValue + "'";
                    lstrSelectQuery = lstrSelectQuery + ")";
                    lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);
                }
                lblnUpdateStatus = true;
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            return lblnUpdateStatus;
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ApproveOrUpdateQuery
        Description : To update query status
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintQueryID, pintCrfobjectID, pintVisitID, pstrType, pstrNewQueryStatus
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void ApproveOrUpdateQuery(string pstrTrialName, int pintQueryID, string pstrType, string pstrNewQueryStatus,string pstrSiteType, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            // While updating Resolve all other queries related to the fieldid
            string lstrSelectQuery = string.Empty;
            //DBHelper objDBHelper = new DBHelper(pstrTrialName);
            int lintExecuteResult = 0;
            string strUTCDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            try
            {
                //if (pstrType == "Accept" || pstrType == "Reject")
                if (pstrType == "Reject")
                {
                    lstrSelectQuery = "UPDATE QUERYDETAILS SET NEWVALUE=NULL WHERE QUERYID =" + pintQueryID.ToString();
                    lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);

                    lstrSelectQuery = "SELECT STATUS FROM QUERYWORKFLOW WHERE ISCHECKED = 1 and TRIALTYPE = '" + pstrSiteType + "'";
                    DataTable dtStatus = pobjDBHelper.FillDataTable(lstrSelectQuery.ToString());
                    string lstrStatus = string.Empty;
                    for (int i = 0; i < dtStatus.Rows.Count; i++)
                    {
                        lstrStatus = lstrStatus + dtStatus.Rows[i]["STATUS"].ToString() + ",";
                    }
                    if (lstrStatus.Contains("P") == true)
                    {
                        pstrNewQueryStatus = "P";
                    }
                    else if (lstrStatus.Contains("A") == true)
                    {
                        pstrNewQueryStatus = "A";
                    }
                }
                lstrSelectQuery = "UPDATE QUERYMASTER SET STATUS = '" + pstrNewQueryStatus + "', ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + "QRYRESVDTIMESTAMP = to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + "QRYRESVDTIMESTAMP = convert(datetime,'" + strUTCDateTime + "')";
                lstrSelectQuery = lstrSelectQuery + " WHERE QUERYID = " + pintQueryID.ToString();
                lstrSelectQuery = lstrSelectQuery + "AND STATUS IN ('U','R') ";
                lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
        }



        /*
        -------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateFieldIDValue
        Description : To update query status
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintQueryID, pintCrfobjectID, pintVisitID, pintSectionID, pintFieldID, pintMRRowID, pstrNewFieldValue, pstrSectionName
        Returns : bool
        -------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateFieldIDValue(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrDeviceType, int pintQueryID, int pintCrfobjectID, int pintVisitID, int pintSectionID, int pintFieldID, int pintMRRowID, string pstrOldFieldValue, string pstrNewFieldValue, string pstrSectionName, int pintVersionID, string pstrFieldName, string pstrFieldLabel, string pstrColdeList, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrResourceDesc = string.Empty;
            string lstrSelectQuery = string.Empty;
            int lintExecuteResult = 0;
            bool lblnUpdateStatus = false;
            string lstrTableName = string.Empty;
            string lstrFileXMLMRFileName = string.Empty;
            char lchrStatus = 'U';
            string strUTCDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            string lstrComments = string.Empty;
            string lstrFieldName = pstrFieldName;
            string lstrFieldLabel = pstrFieldLabel;
            string lstrColdeList = pstrColdeList;
            DataTable dtblFieldInfo = new DataTable();
            pstrOldFieldValue = pstrOldFieldValue.Replace("'", "''");
            pstrNewFieldValue = pstrNewFieldValue.Replace("'", "''");
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                AuditTrails objAuditTrials = new AuditTrails();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string lstrDescription = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_RESOLVEDQUERY", ref lstrResourceDesc); //"Resolved Query";
                if (pintMRRowID > 0)
                {
                    lstrSelectQuery = "SELECT DISTINCT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID = " + pintSectionID + " AND VERSIONID=" + pintVersionID;
                    lstrTableName = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));
                }
                else
                {
                    if (Convert.ToInt32(pintFieldID) > 700)
                    {
                        lstrTableName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, "0", pintVersionID.ToString());
                        lstrTableName = "CRF_" + lstrTableName;
                    }
                    else
                        lstrTableName = "CRF_" + pstrSectionName;
                }

                // Update the field value to set this to the correct table
                lstrSelectQuery = "UPDATE " + lstrTableName + " SET " + lstrFieldName;
                if (pstrNewFieldValue!=string.Empty)
                    lstrSelectQuery = lstrSelectQuery + " = '" + pstrNewFieldValue + "' ";
                else
                    lstrSelectQuery = lstrSelectQuery + " = null ";
                lstrSelectQuery = lstrSelectQuery + " WHERE CRFOBJECTID = " + Convert.ToString(pintCrfobjectID);
                lstrSelectQuery = lstrSelectQuery + " AND VISITID = " + pintVisitID.ToString();
                if (pintMRRowID > 0)
                {
                    lstrSelectQuery = lstrSelectQuery + " AND SECTIONID = " + pintSectionID.ToString();
                    lstrSelectQuery = lstrSelectQuery + " AND ROW_ID = " + pintMRRowID.ToString();
                }

                lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);

                lstrSelectQuery = "UPDATE CRFVISITFIELDS SET STATUS = '" + lchrStatus.ToString() + "'";
                //lstrSelectQuery = lstrSelectQuery + ", VALUE_STATUS = '" + lstrValueStatus + "'";
                lstrSelectQuery = lstrSelectQuery + " WHERE CRFOBJECTID = " + Convert.ToString(pintCrfobjectID);
                lstrSelectQuery = lstrSelectQuery + " AND VISITID = " + pintVisitID.ToString();
                lstrSelectQuery = lstrSelectQuery + " AND SECTIONID = " + pintSectionID.ToString();
                lstrSelectQuery = lstrSelectQuery + " AND FIELDID = " + pintFieldID.ToString();
                if (pintMRRowID > 0)
                    lstrSelectQuery = lstrSelectQuery + " AND ROW_ID = " + pintMRRowID.ToString();
               
                lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery,pobjTrans);
                //Compare old value and new value, if there is any difference, go for inserting into CRFAuditTrail
                if (pstrOldFieldValue != pstrNewFieldValue)
                {
                    // Create the Audittrail record	
                    #region "CreateTrailForField"
                    objAuditTrials.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pintCrfobjectID.ToString(), pintVisitID.ToString(), pintSectionID.ToString(),
                        pintFieldID.ToString(), pintMRRowID.ToString(), pintVersionID.ToString(), pstrLoginID, "",
                        pstrDeviceType, pstrNewFieldValue, pstrOldFieldValue, "RES_LBL_RESOLVEDQUERY", lstrComments, pobjDBHelper, pobjTrans);
                    #endregion "CreateTrailForField"
                }
                lblnUpdateStatus = true;
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            return lblnUpdateStatus;
        }


        public bool UpdateMREMissingField(string pstrTrialName, string pstrLoginID, string pstrLanguage, int pintCRFObjectID, int pintVisitID, int pintSectionID, int pintRowID, int pintVersionID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            StringBuilder lstrSelectQuery = new StringBuilder();
            StringBuilder query = new StringBuilder();
            bool lblnUpdateStatus = false;
            string strOldValue = string.Empty;
            string lstrComments = string.Empty;
            string lstrDescription = string.Empty;
            int lintExecuteResult = 0;
            string lstrUTCDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            string lstrMRETableName = string.Empty;
            try
            {
                AuditTrails objAuditTrials = new AuditTrails();

                lstrMRETableName = Convert.ToString(pobjDBHelper.ExecuteScalar("SELECT DISTINCT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID = " + pintSectionID));
             
                lstrSelectQuery.Append("SELECT VALUE_STATUS FROM " + lstrMRETableName.Trim() + " WHERE CRFOBJECTID = " + pintCRFObjectID + " AND VISITID = " + pintVisitID + " AND SECTIONID = " + pintSectionID + " AND ROW_ID =" + pintRowID);
                strOldValue = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery.ToString()));
                lstrComments = "PageNo.1:ROW" + pintRowID + ":";
                lstrDescription = "RES_MSG_MISSINGDATAREMOVEDFORROW";

                if (strOldValue==string.Empty)
                    return true;
                lstrSelectQuery.Length = 0;
                if (strOldValue.Trim() != string.Empty)
                {
                    lstrSelectQuery.Append("UPDATE " + lstrMRETableName.Trim() + " SET VALUE_STATUS = '' WHERE CRFOBJECTID = " + pintCRFObjectID + " AND VISITID = " + pintVisitID + " AND SECTIONID = " + pintSectionID + " AND ROW_ID =" + pintRowID);
                    lintExecuteResult = Convert.ToInt32(pobjDBHelper.ExecuteNonQuery(lstrSelectQuery.ToString(), pobjTrans));

                    objAuditTrials.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pintCRFObjectID.ToString(), pintVisitID.ToString(), pintSectionID.ToString(), 
                        "", pintRowID.ToString(), pintVersionID.ToString(), pstrLoginID, "",
                        "Desktop", "", strOldValue, lstrDescription, lstrComments, pobjDBHelper, pobjTrans);
                    lblnUpdateStatus = true;
                }
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            return lblnUpdateStatus;
        }
        //ExecuteCFRules
        /*
        -------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : ExecuteCFRules
        Description : To execute UI rules
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintQueryID, pintCrfobjectID, pintVisitID, pintSectionID, pintFieldID, pintMRRowID, pstrNewFieldValue, pstrSectionName
        Returns : bool
        -------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public bool ExecuteCFRules(string pstrTrialName, string pstrLoginID, string pstrLanguage, int pintQueryID, int pintCrfobjectID, int pintVisitID, int pintSectionID, int pintFieldID, int pintMRRowID, string pstrSectionName, int pintVersionID, string pstrDescription, string pstrComments, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            CoreLibrary.Query objQuery = null;
            bool lblnUpdateStatus = false;
            string lstrSelectQuery = string.Empty;
            string[,] lstrarrRule;
            int lintCFFieldLoop = 0;
            DataTable ldtblCFRuleDetail = new DataTable();
            string[] strQueryIdList = null;
            string lstrRuleText = string.Empty;
            int lintRuleResult = 0;
            int lintRuleID  = 0;
            string lstrMRTableName = string.Empty;
            string lstrRuleResult = string.Empty;
            int lintExecuteResult = 0;
            try
            {
                Acceliant.ExpressionEvalutor.CRuleInterpreter objCFRule = new ExpressionEvalutor.CRuleInterpreter();
                ldtblCFRuleDetail = GetQueryCFRuleDetail(pstrTrialName, pintCrfobjectID, pintVisitID, pintFieldID, pintSectionID, pstrSectionName, pintVersionID);
                if (ldtblCFRuleDetail.Rows.Count > 0)
                {
                    lstrarrRule = new string[3, ldtblCFRuleDetail.Rows.Count];
                    lstrRuleText = ldtblCFRuleDetail.Rows[lintCFFieldLoop]["RULEOPERAND"].ToString();
                    lstrarrRule = new string[3, ldtblCFRuleDetail.Rows.Count];
                    for (lintCFFieldLoop = 0; lintCFFieldLoop < ldtblCFRuleDetail.Rows.Count; lintCFFieldLoop++)
                    {
                        lstrarrRule[0, lintCFFieldLoop] = ldtblCFRuleDetail.Rows[lintCFFieldLoop]["RULEOPERAND"].ToString();
                        lstrarrRule[1, lintCFFieldLoop] = ldtblCFRuleDetail.Rows[lintCFFieldLoop]["FIELDVALUE"].ToString();
                        lstrarrRule[2, lintCFFieldLoop] = ldtblCFRuleDetail.Rows[lintCFFieldLoop]["DATATYPE"].ToString();
                    }

                    objCFRule.ExecuteRule(lstrRuleText, (object)lstrarrRule, out lintRuleResult, out lstrRuleResult);
                    if (lintRuleResult == 1)
                    {
                        if (ldtblCFRuleDetail.Rows.Count > 0)
                        {
                            for (lintCFFieldLoop = 0; lintCFFieldLoop < ldtblCFRuleDetail.Rows.Count; lintCFFieldLoop++)
                            {
                                lintRuleID = Convert.ToInt32(ldtblCFRuleDetail.Rows[lintCFFieldLoop]["RULEID"]);
                                DataTable dtDisableFieldDetails = GetDisableFieldDetails(pstrTrialName, lintRuleID, pintSectionID, pintVersionID);
                                if (pintMRRowID != 0)
                                {
                                    lstrSelectQuery = "SELECT DISTINCT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID = " + pintSectionID;
                                    lstrMRTableName = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));
                                    DataTable dtColumnDetails = GetColumnDetails(pstrTrialName, lintRuleID, pintSectionID, lstrMRTableName, pintVersionID);
                                    strQueryIdList = GetQueryIDList(pstrTrialName, dtColumnDetails, pintCrfobjectID, pintVisitID, pintSectionID, pintFieldID, pintMRRowID);
                                }
                                else
                                    strQueryIdList = GetQueryIDList(pstrTrialName, dtDisableFieldDetails, pintCrfobjectID, pintVisitID, pintSectionID, pintFieldID, pintMRRowID);

                                // Update cf fields with null value
                                lstrSelectQuery = "UPDATE QUERYMASTER SET PREVSTATUS=STATUS,STATUS='S' ";
                                lstrSelectQuery += " WHERE QUERYID IN(";
                                foreach (string strQueryId in strQueryIdList)
                                {
                                    lstrSelectQuery += strQueryId + ",";
                                }
                                lstrSelectQuery = lstrSelectQuery.TrimEnd(',');
                                lstrSelectQuery += ")";
                                lintExecuteResult = Convert.ToInt32(pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans));
                                if (!strQueryIdList.Equals(""))
                                {
                                    objQuery = new CoreLibrary.Query();
                                    for (int iQueryLoop = 0; iQueryLoop < strQueryIdList.Length - 1; iQueryLoop++)
                                        objQuery.LogQueryTrails(pstrTrialName, Convert.ToInt32(strQueryIdList[iQueryLoop]), pstrDescription, pstrComments, pstrLoginID, pobjDBHelper, pobjTrans);
                                }
                            }
                        }
                        UpdateCFRuleFieldsValue(pstrTrialName, pstrLoginID, pstrLanguage, pintCrfobjectID, pintVisitID, pintFieldID, pintSectionID, pstrSectionName, pintVersionID, pintMRRowID, pobjDBHelper, pobjTrans);
                    }
                }
                lblnUpdateStatus = true;
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                throw ExGetPrintedQueryIds;
            }
            finally
            {
                if (objQuery != null)
                    objQuery = null;
            }
            return lblnUpdateStatus;
        }

        
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateQueryStatus
        Description : To update query status
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrQueryIDs, pstrNewQueryStatus, pstrExistQueryStatus
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void SubmitRuleChanges(string pstrTrialName, int pintQueryID, string pstrQueryDescription)
        {
            string lstrSelectQuery = string.Empty;
            int lintExecuteResult = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "UPDATE QUERYMASTER SET QUERYDESCRIPTION = '" + pstrQueryDescription + "' WHERE QUERYID = " + pintQueryID.ToString();
                lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrSelectQuery);
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            finally
            {
            }
        }


        
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPrintedQueryIds
        Description : To get Query Ids for a parrticular print Id
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintPrintId
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetPrintSeqID(string pstrTrialName, int pintPrintId)
        {
            string lstrPrintedQueryIds = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrPrintedQueryIds = Convert.ToString(objDBHelper.ExecuteScalar("SELECT QUERYLIST FROM PRINTQUERYLOG WHERE PRINTID = " + pintPrintId.ToString()));
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            finally
            {
            }
            return lstrPrintedQueryIds;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : MakePrintLog
        Description : To log print
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrQueryIDs, pintNoOfPages, pstrPrintname, pstrPrintMode, pstrQueryList, pstrFileName
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void MakePrintLog(string pstrTrialName, string pstrLoginID, int pintNoOfPages, string pstrPrintName, string pstrPrintMode, string pstrQueryList, string pstrFileName, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            int lintExecuteResult = 0;
            int lintPrintQueryID = 0;
            string strUTCDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT PRINTQUERYID_SEQ.NEXTVAL NEXTQUERYID FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT NEXT VALUE FOR PRINTQUERYID_SEQ AS NEXTQUERYID";
                lintPrintQueryID = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSelectQuery));
                lstrSelectQuery = "INSERT INTO PRINTQUERYLOG(PRINTID, PRINTEDBY ,   PRINTEDTIME,   NOOFPAGES,  PRINTNAME,  PRINTMODE,  QUERYLIST, FILENAME) VALUES (";
                lstrSelectQuery = lstrSelectQuery + lintPrintQueryID.ToString();
                lstrSelectQuery = lstrSelectQuery + ",'"+pstrLoginID+"',";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + "to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + "convert(datetime,'" + strUTCDateTime + "')";
                lstrSelectQuery = lstrSelectQuery + ",'"+pintNoOfPages.ToString()+"'";
                lstrSelectQuery = lstrSelectQuery + ",'"+pstrPrintName+"'";
                lstrSelectQuery = lstrSelectQuery + ",'"+pstrPrintMode+"'";
                lstrSelectQuery = lstrSelectQuery + ",'"+pstrQueryList+"'";
                lstrSelectQuery = lstrSelectQuery + ",'"+pstrFileName+"')";
                lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery,pobjTrans);
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UndoGlobalUpdate
        Description : To Undo Global Update 
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintGlobalUpdateId, pstrSectionName, pstrTzdiff
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UndoGlobalUpdate(string pstrTrialName, string pstrLoginID, string pstrLanguage, int pintGlobalUpdateId, string pstrSectionName, string pstrDeviceType, string pstrUndoComments, int pintVersionID)
        {
            DataTable ldtblGlobalUpdateView = new DataTable();
            DataTable ldtblGlobalUpdateQuery = new DataTable();
            DataTable ldtblHeaderGlobalUpdate = new DataTable();
            DataTable ldtblSelectedSubjects = new DataTable();
            DataTable ldtblEntriestoAuditTrial = new DataTable();
            string lstrSelectQuery = string.Empty;
            IDataReader drdrGlobalUpdate = null;
            int lintCrfObjectID = 0;
            int lintVisitID = 0;
            int lintSectionID = 0;
            int lintFieldID = 0;
            int lintMRRowID = 0;
            int lintSiteID = 0;
            int lintCurrentVersionID = 0;
            string lstrFieldName = string.Empty;
            string lstrOldValue = string.Empty;
            string lstrTempOldValue = string.Empty;
            string lstrNewValue = string.Empty;
            bool lblnUndo = true;
            string lstrTableName = string.Empty;
            string lstrFileXMLMRFileName = string.Empty;
            int lintLoop = 0;
            int lintHeaderLoop = 0;
            int lintQueryId = 0;
            int lintPrevGlobalUdpateId = 0;
            char lchrQueryStatus = ' ';
            char lchrStatus = ' ';
            string lstrValueStatus = string.Empty;
            int lintExecuteResult = 0;
            string strUTCDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            string lstrJobStatus = "InProgress";
            int lintHeaderFlag = 0;
            string lstrSectionStatus = string.Empty;
            int lintStatus = -1;
            int lintTempVisitId = 99;
            int lintTempSectionId = 0;
            string lstrDescription = string.Empty;
            string lstrSectionName = string.Empty;
            string lstrComments = "Global Update";
            string lstrActionType = "E";
            IDbTransaction objTrans = null;
            string lstrResourceDesc = string.Empty;
            string lstrUndoGlobalUpdateCompelted = string.Empty;
            string lstrRestoreComments = string.Empty;
            string lstrRestoreUndoGlobalUpdateDone = string.Empty;
            string lstrOldMissingFieldValue = string.Empty;
            string lstrOldMissingFieldReason = string.Empty;
            try
            {
                DataTable ldtblSREMissingData = null;
                DataTable ldtblMREMissingData = null;
                DataTable ldtblSREFieldList = null;
                CRFHandler objCRFHandler = null;
                GlobalUpdate objGlobalUpdate = new GlobalUpdate();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                lstrUndoGlobalUpdateCompelted = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_UNDOGLOBALUPDATECOMPLETE", ref lstrResourceDesc);
                lstrRestoreUndoGlobalUpdateDone = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_RESTOREDUNDOGLOBALUPDATE", ref lstrResourceDesc);
                lstrRestoreComments = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_RESTOREDQUERY", ref lstrResourceDesc);
                FieldManagement objField = new FieldManagement();
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                IDbConnection dconGlobalUpdate = objDBHelper.GetConnObject();
                
                AuditTrails objAuditTrials = new AuditTrails();
                lstrSelectQuery = "SELECT DISTINCT QD.CRFOBJECTID, QD.VISITID, QD.SECTIONID, QD.FIELDID, QD.MR_ROWID FROM ";
                lstrSelectQuery = lstrSelectQuery + " QUERYDETAILS QD, GLOBALUPDATESITES GU WHERE QD.QUERYID = GU.QUERYID ";
                lstrSelectQuery = lstrSelectQuery + " AND GU.GLOBALUPDATEID = " + pintGlobalUpdateId.ToString();
                drdrGlobalUpdate = objDBHelper.ExecuteDataReader(lstrSelectQuery, dconGlobalUpdate);
                while (drdrGlobalUpdate.Read())
                {
                    lintCrfObjectID = Convert.ToInt32(drdrGlobalUpdate["CRFOBJECTID"]);
                    lintVisitID = Convert.ToInt32(drdrGlobalUpdate["VISITID"]);
                    lintSectionID = Convert.ToInt32(drdrGlobalUpdate["SECTIONID"]);
                    lintFieldID = Convert.ToInt32(drdrGlobalUpdate["FIELDID"]);
                    lintMRRowID = Convert.ToInt32(drdrGlobalUpdate["MR_ROWID"]);
                }
                drdrGlobalUpdate.Close();
                if (lintMRRowID > 0)
                {
                    lstrSelectQuery = "SELECT DISTINCT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID = " + lintSectionID.ToString() + " AND VERSIONID=" + pintVersionID.ToString();
                    lstrTableName = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                }
                else
                    lstrTableName = "CRF_" + pstrSectionName;
                objTrans = dconGlobalUpdate.BeginTransaction();
                #region "UndoGlobalUpdateQueryProcess"
                lstrSelectQuery = " SELECT QUERYID, QUERYSTATUS AS STATUS, PREVSGLOBALUPDATEID AS GLOBALUPDATEID FROM GLOBALUPDATEQUERYDETAILS ";
                lstrSelectQuery = lstrSelectQuery + "WHERE GLOBALUPDATEID = " + pintGlobalUpdateId.ToString();
                IDataReader objIDReader2 = objDBHelper.ExecuteDataReader(lstrSelectQuery, new DBParameterCollection(), objTrans);
                ldtblGlobalUpdateQuery.Load(objIDReader2);
                objIDReader2.Close();
                //ldtblGlobalUpdateQuery = objDBHelper.FillDataTable(lstrSelectQuery);
                for (lintLoop = 0; lintLoop < ldtblGlobalUpdateQuery.Rows.Count; lintLoop++)
                {
                    lintQueryId = Convert.ToInt32(ldtblGlobalUpdateQuery.Rows[lintLoop]["QUERYID"]);
                    lintPrevGlobalUdpateId = Convert.ToInt32(ldtblGlobalUpdateQuery.Rows[lintLoop]["GLOBALUPDATEID"]);
                    lchrQueryStatus = Convert.ToChar(ldtblGlobalUpdateQuery.Rows[lintLoop]["STATUS"]);
                    #region "GlobalUpdateUpdateQueryStatus"
                    lstrSelectQuery = "UPDATE QUERYMASTER SET STATUS = '" + lchrQueryStatus.ToString() + "' WHERE QUERYID = " + lintQueryId.ToString();
                    lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrSelectQuery, objTrans);

                    lstrSelectQuery = "INSERT INTO QUERYTRAILS(TIMESTAMP,QUERYID,DESCRIPTION,COMMENTS,LOGINID) VALUES (";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery = lstrSelectQuery + "to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery = lstrSelectQuery + "convert(datetime,'" + strUTCDateTime + "')";
                    lstrSelectQuery = lstrSelectQuery + "," + lintQueryId.ToString() + ",'"+lstrRestoreComments+"','"+lstrRestoreUndoGlobalUpdateDone+"','" + pstrLoginID + "')";
                    lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrSelectQuery, objTrans);
                    if (lintPrevGlobalUdpateId != 0)
                    {
                        lstrSelectQuery = "UPDATE GLOBALUPDATEJOBLIST SET STATUS = '" + lstrJobStatus + "' WHERE GLOBALUPDATEID = " + lintPrevGlobalUdpateId.ToString();
                        lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrSelectQuery, objTrans);
                        objGlobalUpdate.LogInGlobalUpdateAuditTrial(pstrTrialName, pstrLoginID, lintPrevGlobalUdpateId.ToString(), lstrJobStatus, lstrRestoreUndoGlobalUpdateDone,
                            objDBHelper, objTrans);
                    }
                    #endregion "GlobalUpdateUpdateQueryStatus"
                }
                #endregion "UndoGlobalUpdateQueryProcess"


                lstrSelectQuery = "SELECT G.GLOBALUPDATEID, G.VISITID, G.SECTIONID, G.FIELDID, S.SITEID, S.APPROVALREQUIRED, S.ALLORSOME, S.QUERYID, J.CRFOBJECTID, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + "NVL(J.OLDVALUE,'') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + "ISNULL(J.OLDVALUE,'') ";
                lstrSelectQuery = lstrSelectQuery + "AS OLDVALUE, SM.SITEIDENTIFIER, CD.SUBJECTID, CD.CURRVERSIONID AS VERSIONID, G.MR_ROWID AS MRROWID, G.PAGENUM, AF.FIELDNAME, AF.FIELDLABEL, CF.CODELISTNAME, S.HEADERFLAG, S.SECTIONID AS CURRENTSECTIONID, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + "NVL(G.NEWVALUE,'') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + "ISNULL(G.NEWVALUE,'') ";
                lstrSelectQuery = lstrSelectQuery + "AS NEWVALUE, J.OLDMISSINGVALUE, J.OLDMISSINGREASON FROM GLOBALUPDATEJOBLIST G ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN GLOBALUPDATESITES S ON S.GLOBALUPDATEID  = G.GLOBALUPDATEID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN GLOBALUPDATESITESUBJECTS J ON J.SITEID = S.SITEID AND J.GLOBALUPDATEID = S.GLOBALUPDATEID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN SITE SM ON SM.SITEID = S.SITEID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CRFDATA CD ON CD.CRFOBJECTID = J.CRFOBJECTID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CRFVISITFIELDS CF ON G.FIELDID = CF.FIELDID AND G.SECTIONID = CF.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLFIELDLIST AF ON AF.FIELDID = G.FIELDID AND AF.SECTIONID = G.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND G.GLOBALUPDATEID = " + pintGlobalUpdateId.ToString();
                lstrSelectQuery = lstrSelectQuery + " UNION ";
                lstrSelectQuery = lstrSelectQuery + "SELECT G.GLOBALUPDATEID, G.VISITID, G.SECTIONID, G.FIELDID, S.SITEID, S.APPROVALREQUIRED, S.ALLORSOME, S.QUERYID, J.CRFOBJECTID, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + "NVL(J.OLDVALUE,'') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + "ISNULL(J.OLDVALUE,'') ";
                lstrSelectQuery = lstrSelectQuery + " AS OLDVALUE, SM.SITEIDENTIFIER, CD.SUBJECTID, CD.CURRVERSIONID AS VERSIONID, ";
                lstrSelectQuery = lstrSelectQuery + "G.MR_ROWID AS MRROWID, G.PAGENUM, ALLMRTABLECOLUMNDETAILS.COLUMNNAME AS FIELDNAME, ";
                lstrSelectQuery = lstrSelectQuery + "ALLMRTABLECOLUMNDETAILS.COLUMNLABEL AS FIELDLABEL, ALLMRTABLECOLUMNDETAILS.COLUMNCODELISTNAME AS CODELISTNAME, ";
                lstrSelectQuery = lstrSelectQuery + "S.HEADERFLAG, S.SECTIONID AS CURRENTSECTIONID, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + "NVL(G.NEWVALUE,'') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + "ISNULL(G.NEWVALUE,'') ";
                lstrSelectQuery = lstrSelectQuery + "AS NEWVALUE, J.OLDMISSINGVALUE, J.OLDMISSINGREASON FROM GLOBALUPDATEJOBLIST G ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN GLOBALUPDATESITES S ON S.GLOBALUPDATEID  = G.GLOBALUPDATEID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN GLOBALUPDATESITESUBJECTS J ON J.SITEID = S.SITEID AND J.GLOBALUPDATEID = S.GLOBALUPDATEID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN SITE SM ON SM.SITEID = S.SITEID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CRFDATA CD ON CD.CRFOBJECTID = J.CRFOBJECTID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CRFVISITFIELDS CF ON G.FIELDID = CF.FIELDID AND G.SECTIONID = CF.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLMRTABLEDETAILS ON ALLMRTABLEDETAILS.SECTIONID = G.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND ALLMRTABLEDETAILS.VERSIONID = CD.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLMRTABLECOLUMNDETAILS ON ALLMRTABLECOLUMNDETAILS.TABLEID = ALLMRTABLEDETAILS.TABLEID ";
                lstrSelectQuery = lstrSelectQuery + "AND ALLMRTABLECOLUMNDETAILS.VERSIONID = CD.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND ALLMRTABLECOLUMNDETAILS.COLUMNID = G.FIELDID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN ALLFIELDLIST AF ON AF.FIELDID = G.FIELDID AND AF.SECTIONID = G.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND G.GLOBALUPDATEID = " + pintGlobalUpdateId.ToString();
                //ldtblGlobalUpdateView = objDBHelper.FillDataTable(lstrSelectQuery);
                IDataReader objIDReader3 = objDBHelper.ExecuteDataReader(lstrSelectQuery, new DBParameterCollection(), objTrans);
                ldtblGlobalUpdateView.Load(objIDReader3);
                objIDReader3.Close();

                for (lintLoop = 0; lintLoop < ldtblGlobalUpdateView.Rows.Count; lintLoop++)
                {
                    lintCrfObjectID = Convert.ToInt32(ldtblGlobalUpdateView.Rows[lintLoop]["CRFOBJECTID"]);
                    lintVisitID = Convert.ToInt32(ldtblGlobalUpdateView.Rows[lintLoop]["VISITID"]);
                    lintSectionID = Convert.ToInt32(ldtblGlobalUpdateView.Rows[lintLoop]["SECTIONID"]);
                    lintFieldID = Convert.ToInt32(ldtblGlobalUpdateView.Rows[lintLoop]["FIELDID"]);
                    lintMRRowID = Convert.ToInt32(ldtblGlobalUpdateView.Rows[lintLoop]["MRROWID"]);
                    lstrFieldName = Convert.ToString(ldtblGlobalUpdateView.Rows[lintLoop]["FIELDNAME"]);
                    lintSiteID = Convert.ToInt32(ldtblGlobalUpdateView.Rows[lintLoop]["SITEID"]);

                    lintQueryId = Convert.ToInt32(ldtblGlobalUpdateView.Rows[lintLoop]["QUERYID"]);
                    lintHeaderFlag = Convert.ToInt32(ldtblGlobalUpdateView.Rows[lintLoop]["HEADERFLAG"]);
                    lstrOldValue = Convert.ToString(ldtblGlobalUpdateView.Rows[lintLoop]["OLDVALUE"]);
                    lstrNewValue = Convert.ToString(ldtblGlobalUpdateView.Rows[lintLoop]["NEWVALUE"]);
                    lstrOldMissingFieldValue = Convert.ToString(ldtblGlobalUpdateView.Rows[lintLoop]["OLDMISSINGVALUE"]);
                    lstrOldMissingFieldReason = Convert.ToString(ldtblGlobalUpdateView.Rows[lintLoop]["OLDMISSINGREASON"]);
                    lintCurrentVersionID = Convert.ToInt32(ldtblGlobalUpdateView.Rows[lintLoop]["VERSIONID"]);
                    #region "GetQueryStatus"
                    if (Convert.ToString(lintQueryId) != string.Empty)
                    {
                        lstrSelectQuery = "SELECT STATUS FROM QUERYMASTER WHERE QUERYID = " + lintQueryId.ToString();
                        lchrQueryStatus = Convert.ToChar(objDBHelper.ExecuteScalar(lstrSelectQuery,objTrans));
                        lstrSelectQuery = " UPDATE QUERYMASTER SET STATUS = 'J' WHERE QueryID = " + lintQueryId.ToString();
                        lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrSelectQuery, objTrans);
                    }
                    #endregion "GetQueryStatus"
                    if ((lintHeaderFlag == 1) || (lintHeaderFlag == 2) || (lintHeaderFlag == 3))
                    {
                        lstrSelectQuery = "SELECT DISTINCT HDRSECTIONID, HDRVISITID, HDRFLDOLDVALUE, HDRFLDOLDMISSINGREASON, HDRFLDOLDMISSINGVALUE FROM HEADERGLOBALUPDATEDETAILS WHERE GLOBALUPDATEID = " + pintGlobalUpdateId.ToString();
                        lstrSelectQuery = lstrSelectQuery + "AND HEADERFLAG = " + lintHeaderFlag.ToString() + " AND SITEID = " + lintSiteID.ToString();
                        //ldtblHeaderGlobalUpdate = objDBHelper.FillDataTable(lstrSelectQuery);
                        IDataReader objIDReader4 = objDBHelper.ExecuteDataReader(lstrSelectQuery, new DBParameterCollection(), objTrans);
                        ldtblHeaderGlobalUpdate.Load(objIDReader4);
                        objIDReader4.Close();

                        if (ldtblHeaderGlobalUpdate.Rows.Count > 0)
                        {
                            for (int lintHDLoop = 0; lintHDLoop < ldtblHeaderGlobalUpdate.Rows.Count; lintHDLoop++)
                            {
                                lintTempVisitId = Convert.ToInt32(ldtblHeaderGlobalUpdate.Rows[lintHDLoop]["HDRVISITID"]);
                                lintTempSectionId = Convert.ToInt32(ldtblHeaderGlobalUpdate.Rows[lintHDLoop]["HDRSECTIONID"]);
                                lstrTempOldValue = Convert.ToString(ldtblHeaderGlobalUpdate.Rows[lintHDLoop]["HDRFLDOLDVALUE"]);
                                lstrOldMissingFieldValue = Convert.ToString(ldtblHeaderGlobalUpdate.Rows[lintHDLoop]["HDRFLDOLDMISSINGVALUE"]);
                                lstrOldMissingFieldReason = Convert.ToString(ldtblHeaderGlobalUpdate.Rows[lintHDLoop]["HDRFLDOLDMISSINGREASON"]);
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    lstrSelectQuery = "SELECT GETSECTIONSTATUS(" + lintCrfObjectID.ToString() + "," + lintTempVisitId.ToString() + "," + lintTempSectionId.ToString() + ") FROM DUAL";
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    lstrSelectQuery = "SELECT DBO.GETSECTIONSTATUS(" + lintCrfObjectID.ToString() + "," + lintTempVisitId.ToString() + "," + lintTempSectionId.ToString() + ")";
                                lstrSectionStatus = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery,objTrans));
                                if (lstrSectionStatus == "Locked" || lstrSectionStatus == "Deleted")
                                    lintStatus = 1;
                                else
                                    lintStatus = 0;
                                if (lintStatus == 0)
                                {
                                    //RES_GLBL_UPDTUNDO_PAGE_HEADER   
                                    objField.UpdateFieldValue(pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, lintCrfObjectID.ToString(), lintTempVisitId.ToString(), lintTempSectionId.ToString(),
                                        lintFieldID.ToString(), lstrFieldName, lintMRRowID.ToString(), lintCurrentVersionID.ToString(), lstrTempOldValue, pstrUndoComments, "U", "RES_GLBL_UPDTUNDO_PAGE_HEADER", lstrOldMissingFieldValue, lstrOldMissingFieldReason, objDBHelper, objTrans);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrSelectQuery = "SELECT GETSECTIONSTATUS(" + lintCrfObjectID.ToString() + "," + lintVisitID.ToString() + "," + lintSectionID.ToString() + ") FROM DUAL";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrSelectQuery = "SELECT DBO.GETSECTIONSTATUS(" + lintCrfObjectID.ToString() + "," + lintVisitID.ToString() + "," + lintSectionID.ToString() + ")";
                        lstrSectionStatus = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery,objTrans));
                        if (lstrSectionStatus == "Locked" || lstrSectionStatus == "Deleted")
                            lintStatus = 1;
                        else
                            lintStatus = 0;
                        if (lintStatus == 0)
                        {
                            //RES_GLBL_UPDTUNDO_PAGE_HEADER   
                            objField.UpdateFieldValue(pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, lintCrfObjectID.ToString(), lintVisitID.ToString(), lintSectionID.ToString(),
                                lintFieldID.ToString(), lstrFieldName, lintMRRowID.ToString(), lintCurrentVersionID.ToString(), lstrOldValue, pstrUndoComments, "U", "RES_GLBL_UPDTUNDO_PAGE_HEADER", lstrOldMissingFieldValue, lstrOldMissingFieldReason, objDBHelper, objTrans);
                        }
                    }
                }

                lstrSelectQuery = "UPDATE GLOBALUPDATEJOBLIST SET STATUS = 'Reversed' WHERE GLOBALUPDATEID = " + pintGlobalUpdateId.ToString();
                lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrSelectQuery, objTrans);
                objGlobalUpdate.LogInGlobalUpdateAuditTrial(pstrTrialName, pstrLoginID, pintGlobalUpdateId.ToString(), lstrUndoGlobalUpdateCompelted, pstrUndoComments,
                    objDBHelper, objTrans);
                objTrans.Commit();
            }
            catch (Exception ExUndoGlobalUpdate)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                lblnUndo = false;
                throw ExUndoGlobalUpdate;
            }
            finally
            {
                if (drdrGlobalUpdate != null)
                    drdrGlobalUpdate.Dispose();
            }
            return lblnUndo;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ShowReportTemplates
        Description : To show avaialble report template
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable ShowReportTemplates(string pstrTrialName)
        {
            DataTable ldtblReport = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                ldtblReport = objDBHelper.FillDataTable("SELECT RPTFILENAME FROM QUERYREPORTDEFINITIONS ORDER BY REPORTDEFNNAME");
            }
            catch (Exception ExShowReportTemplates)
            {
                throw ExShowReportTemplates;
            }
            finally
            {
            }
            return ldtblReport;
        }

        /*
        ------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFaxLog
        Description : to Get Fax Log entries from Database
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginID, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, intTotalRecords
        Returns : DataTable
        ------------------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetFaxLog(string pstrTrialName, string pstrLoginID, string pstrTzdiff, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblFaxLog = new DataTable();
            string strSelectQuery = string.Empty;
            string strSelectQueryCount = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT FAXLOGID, FAXEDBY, FAXEDDATETIME, FAXTYPE, FAXEDQUERIES, RANK FROM ";
                strSelectQuery = strSelectQuery + "(SELECT FAXLOGID, FAXEDBY, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(FaxedDateTime+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),FaxedDateTime),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),FaxedDateTime),108) ";
                strSelectQuery = strSelectQuery + " FaxedDateTime, FaxType, FaxedQueries, row_number() OVER(ORDER BY " + pstrSortExpression + ") AS RANK ";
                strSelectQuery = strSelectQuery + " FROM FAXLOG) A WHERE FaxedBy = '" + pstrLoginID.Trim() + "' ";
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                }
                strSelectQueryCount = strSelectQuery;
                strSelectQuery = strSelectQuery + " AND RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " ORDER BY RANK ASC ";
                dtblFaxLog = objDBHelper.FillDataTable(strSelectQueryCount);
                intTotalRecords = dtblFaxLog.Rows.Count;
                dtblFaxLog.Clear();
                dtblFaxLog = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
            return dtblFaxLog;
        }

        public void SendFaxInfoToQueue(string pstrTrialName, string pstrLoginID, string pstrLanguage, int pintFaxType, string pstrSelectedReport, string pstrSiteorSiubjectorQueryIDs)
        {
            string  lstrParamString = string.Empty;
            string lstrExportFormat = "2";
            EventNotifier objEventNotifier = null;
            try
            {
                lstrParamString = "1600;FAX;" + pstrTrialName + ";" + pstrLoginID + ";" + pstrLanguage + ";" + pstrSelectedReport + ";" + lstrExportFormat + ";" + pintFaxType.ToString() + ";" + pstrSiteorSiubjectorQueryIDs;
                objEventNotifier = new EventNotifier();
                objEventNotifier.PostMessage(pstrTrialName, QueueName.FaxQueue, lstrParamString);
            }
            catch (Exception ExSendFaxInfoToQueue)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExSendFaxInfoToQueue.ToString());
            }
            finally
            {
                if (objEventNotifier != null)
                    objEventNotifier = null;
            }
        }

        public string IsAssociatedSubject(string pstrTrialName, string pstrUserLoginID, string pstrSubjectId)
        {
            int SubjectCount = 0;
            string lstrSelectQuery = string.Empty;
            string lstrAssignedSiteorSubjectIDs = string.Empty;
            string lstrSubjectsSiteID = string.Empty;
            string lstrCrfObjectID = string.Empty;
            DataTable ldtblSubject = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                User objUser = new User();
                lstrAssignedSiteorSubjectIDs = objUser.GetUserSiteIds(pstrTrialName, pstrUserLoginID);
                if (lstrAssignedSiteorSubjectIDs == "-10000")
                {
                    SubjectCount = 1;
                }
                else
                {
                    lstrSelectQuery = "SELECT CRFOBJECTID, SITEID FROM CRFDATA WHERE ((SubjectID IS NOT NULL AND (SubjectID = '" + pstrSubjectId + "')) ";
                    lstrSelectQuery = lstrSelectQuery + "OR (SubjectID IS NULL AND (ScreeningID = '" + pstrSubjectId + "'))) ";
                    ldtblSubject = objDBHelper.FillDataTable(lstrSelectQuery);
                    lstrSubjectsSiteID = Convert.ToString(ldtblSubject.Rows[0]["SITEID"]);
                    lstrCrfObjectID = Convert.ToString(ldtblSubject.Rows[0]["CRFOBJECTID"]);

                    if (lstrAssignedSiteorSubjectIDs.Contains(lstrSubjectsSiteID))
                        SubjectCount = 1;
                    else if (lstrAssignedSiteorSubjectIDs.Contains(lstrCrfObjectID))
                        SubjectCount = 1;
                }
                return SubjectCount.ToString();
            }
            catch (Exception exIsAssociatedSubject)
            {
                AccLogHandler.LogMessage(pstrTrialName, exIsAssociatedSubject.ToString());
                return "Error";
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ApprovalQueryStatus
        Description : To update query status
        Author : JHANSI S
        Arguments : pstrTrialName, pstrQueryIDs, pstrNewQueryStatus, pstrExistQueryStatus
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool ApprovalQueryStatus(string pstrTrialName, string pstrQueryIDs, string pstrNewQueryStatus, string pstrExistQueryStatus, string pstrQueryNeedsApproval, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            int lintExecuteResult = 0;
            bool lblnUpdateStatus = false;
            try
            {
                lstrSelectQuery = "UPDATE QUERYMASTER SET NEEDSREVIEW = '" + pstrQueryNeedsApproval + "' WHERE QueryID IN (" + pstrQueryIDs + ")";
                lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);
                lblnUpdateStatus = true;
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            return lblnUpdateStatus;
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetNeedsReviewValue
       Description : To GetNeedsReview value from QueryMaster Table
       Author : JHANSI S
       Arguments : pstrTrialName, pstrQueryIDs
       Returns : string
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public string GetNeedsReviewValue(string pstrTrialName, string pstrQueryIDs)
        {
            string lstrSelectQuery = string.Empty;
            string lstrtExecuteResult = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                lstrSelectQuery = "SELECT NEEDSREVIEW FROM QUERYMASTER WHERE QueryID = '" + pstrQueryIDs + "'";
                lstrtExecuteResult = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
            return lstrtExecuteResult;
        }


        #region GetQueryList
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetQueryList
        Description : To Get the QueryList which are in Status Pending ,Raised and QC pending
        Author : Prakash Natarajan
        Arguments : string pstrTrialName, string pstrLoginID, string pstrAdditionalWhereCondition,
                    string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetQueryList(string pstrTrialName, string pstrLoginID, string pstrAdditionalWhereCondition,
                                      string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable ldtblQueries = new DataTable();
            StringBuilder lstrQuery = new StringBuilder();
            string lstrSiteIds = string.Empty;
            int lintPendigStatusCount = 0;
            try
            {
                lintPendigStatusCount =Convert.ToInt32(VerifyStatus(pstrTrialName, "E", 'A'));
                User objUser = new User();
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrLoginID);
                lstrQuery.Append("SELECT QUERYID,STATUSNAME,RULEID, RULENAME,RULEDESC,QUERYDESCRIPTION,STATUS,PREVSTATUS,RANK,TOTALROWCOUNT FROM (");
                lstrQuery.Append("SELECT QUERYID,STATUSNAME,RULEID, RULENAME,RULEDESC,QUERYDESCRIPTION,STATUS,PREVSTATUS,row_number() ");
                lstrQuery.Append("OVER(ORDER BY " + pstrSortExpression + ") AS RANK,COUNT(QUERYID) OVER ( ORDER BY QUERYID RANGE BETWEEN UNBOUNDED PRECEDING ");
                lstrQuery.Append("AND UNBOUNDED FOLLOWING ) as TOTALROWCOUNT FROM ( SELECT DISTINCT QUERYMASTER.QUERYID,QUERYWORKFLOW.STATUSNAME,");
                lstrQuery.Append("QUERYMASTER.RULEID, RULEDETAILS.RULENAME,RULEDETAILS.RULEDESC,QUERYMASTER.QUERYDESCRIPTION,QUERYMASTER.STATUS,");
                lstrQuery.Append("QUERYMASTER.PREVSTATUS,SITEIDENTIFIER FROM QUERYMASTER INNER JOIN QUERYDETAILS ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID ");
                lstrQuery.Append("INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ");
                if (lstrSiteIds != "-10000")
                    lstrQuery.Append(" AND CRFDATA.SITEID IN(" + lstrSiteIds + ") ");                
                lstrQuery.Append("LEFT OUTER JOIN QUERYWORKFLOW ON QUERYWORKFLOW.TRIALTYPE = SITE.SITETYPE AND QUERYWORKFLOW.STATUS = QUERYMASTER.STATUS ");
                lstrQuery.Append("LEFT OUTER JOIN RULEDETAILS ON RULEDETAILS.RULEID = QUERYMASTER.RULEID WHERE QUERYMASTER.STATUS IN ('A','Q','D','B','P')");
                if (lintPendigStatusCount == 0)
                {
                    lstrQuery.Append(" UNION ");
                    lstrQuery.Append("SELECT DISTINCT QUERYMASTER.QUERYID,QUERYWORKFLOW.STATUSNAME,");
                    lstrQuery.Append("QUERYMASTER.RULEID, RULEDETAILS.RULENAME,RULEDETAILS.RULEDESC,QUERYMASTER.QUERYDESCRIPTION,QUERYMASTER.STATUS,");
                    lstrQuery.Append("QUERYMASTER.PREVSTATUS,SITEIDENTIFIER FROM QUERYMASTER INNER JOIN QUERYDETAILS ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID ");
                    lstrQuery.Append("INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID  ");
                    if (lstrSiteIds != "-10000")
                        lstrQuery.Append(" AND CRFDATA.SITEID IN(" + lstrSiteIds + ") ");
                    lstrQuery.Append("LEFT OUTER JOIN QUERYWORKFLOW ON QUERYWORKFLOW.TRIALTYPE = 'E' AND QUERYWORKFLOW.STATUS = QUERYMASTER.STATUS ");
                    lstrQuery.Append("LEFT OUTER JOIN RULEDETAILS ON RULEDETAILS.RULEID = QUERYMASTER.RULEID WHERE QUERYMASTER.STATUS IN ('P')");
                }
                lstrQuery.Append(") A");
                  if (pstrAdditionalWhereCondition.Length > 0)            
                    lstrQuery.Append(pstrAdditionalWhereCondition);
                  lstrQuery.Append(" )B "); 
                lstrQuery.Append("WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum);
                ldtblQueries = objDBHelper.FillDataTable(lstrQuery.ToString());
                if (ldtblQueries.Rows.Count > 0)
                    intTotalRecords = Convert.ToInt32(ldtblQueries.Rows[0]["TOTALROWCOUNT"]);
            }
            catch (Exception)
            {
                throw;
            }
            return ldtblQueries;
        }
        #endregion GetQueryList

        public void GetRuleIDAndRoleID(string pstrTrialName, string pstrQueryID,ref string strRuleID, ref string strRoleID)
        {
            DataTable ldtblQueryDet = new DataTable();
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                lstrQuery.Append("SELECT RULEID,ROLEID FROM QUERYMASTER WHERE QueryID = '" + pstrQueryID + "'");
                ldtblQueryDet = objDBHelper.FillDataTable(lstrQuery.ToString());
                strRuleID = Convert.ToString(ldtblQueryDet.Rows[0]["RULEID"]);
                strRoleID = Convert.ToString(ldtblQueryDet.Rows[0]["ROLEID"]);
                return;
            }
            catch (Exception exGetRuleIDAndRoleID)
            {
                AccLogHandler.LogMessage(pstrTrialName, exGetRuleIDAndRoleID.ToString());
                return;
            }
        }
    }
}
