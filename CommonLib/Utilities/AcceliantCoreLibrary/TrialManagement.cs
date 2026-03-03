/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TrialManagement
File Name : TrialManagement.cs
Type : Business Object 
Description : This class is used to get and set Trial related activities
Author : PRAKASH NATARAJAN
Copyright : Trianz
Current Version : 0.00
Created on : 31-Mar-2016
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date               Author              Change Description
0.1         11-Sep-2012     
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using System.Xml;
using System.IO;
using System.Web;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;
using System.Web.UI;
namespace Acceliant.CoreLibrary
{
    public class TrialManagement
    {
        StringBuilder strQuery = new StringBuilder();

        #region GetTrialList
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetTrialList
       Description   : Method to Get the Triallist
       Author        : PRAKASH NATARAJAN
       Arguments     : pstrLoginID,pstrClientID, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, ref intTotalRecords
       Returns       : Datatable
       ----------------------------------------------------------------------------------------------
       */
        public DataTable GetTrialList(string pstrLoginID, string pstrClientID, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblTrials = null;
            try
            {
                if (pstrLoginID == null || pstrLoginID == string.Empty || pstrClientID == null || pstrClientID == string.Empty)
                    return new DataTable();
                DBHelper objDBHelper = new DBHelper();
                strQuery.Length = 0;
                strQuery.Append("SELECT TRIALID, TRIALNAME, TRIALSTATUS, TRIALTYPE, RANK FROM ");
                strQuery.Append("(SELECT TRIALID, TRIALNAME, TRIALSTATUS, TRIALTYPE, ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + ") AS RANK FROM ");
                strQuery.Append("(SELECT CTTRIALS.TRIALID, CTTRIALS.TRIALNAME, CASE CTTRIALS.STATUS WHEN 'P' THEN 'ACTIVE' WHEN 'R' THEN 'SUSPENDED'");
                strQuery.Append(" WHEN 'S' THEN 'CLOSED' WHEN 'T' THEN 'TERMINATED' END AS TRIALSTATUS, ");

                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    strQuery.Append("(CASE (SELECT CTTRIALTERMS.KEYVALUE FROM CTTRIALTERMS WHERE CTTRIALS.TRIALID=CTTRIALTERMS.TRIALID AND CTTRIALTERMS.KEYNAME='TRIALEDC') WHEN 'Yes' THEN 'EDC' ELSE '' END || ','|| ");
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    strQuery.Append("(CASE (SELECT CTTRIALTERMS.KEYVALUE FROM CTTRIALTERMS WHERE CTTRIALS.TRIALID=CTTRIALTERMS.TRIALID AND CTTRIALTERMS.KEYNAME='TRIALEDC') WHEN 'YES' THEN 'EDC' ELSE '' END + ','+ ");

                strQuery.Append("CASE (SELECT CTTRIALTERMS.KEYVALUE FROM CTTRIALTERMS WHERE CTTRIALS.TRIALID=CTTRIALTERMS.TRIALID AND CTTRIALTERMS.KEYNAME='TRIALPAPER') WHEN 'No' THEN '' ELSE  ");
                strQuery.Append("(SELECT CTTRIALTERMS.KEYVALUE FROM CTTRIALTERMS WHERE CTTRIALS.TRIALID=CTTRIALTERMS.TRIALID AND CTTRIALTERMS.KEYNAME='TRIALPAPER') END ) AS TRIALTYPE ");
                strQuery.Append("FROM CTTRIALS ");
                strQuery.Append("INNER JOIN CTTRIALUSERS ON CTTRIALUSERS.TRIALID = CTTRIALS.TRIALID WHERE CTTRIALS.CLIENTID= '" + pstrClientID + "' AND CTTRIALUSERS.LOGINID='" + pstrLoginID + "' AND CTTRIALUSERS.STATUS=1 ) A ");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" " + pstrAdditionalWhereCondition);
                strQuery.Append(") B ");
                dtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                intTotalRecords = dtblTrials.Rows.Count;
                strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By Rank ASC ");
                dtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                return dtblTrials;
            }
            catch (Exception ExGetTrialList)
            {
                AccLogHandler.LogException(pstrClientID, ExGetTrialList);
            }
            return new DataTable();
        }
        #endregion GetTrialList

        #region GetAllTrialList
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : GetAllTrialList
      Description   : Method to Get All Triallist
      Author        : PRAKASH NATARAJAN
      Arguments     : pstrAdditionalWhereCondition, pstrSortExpression, pstrClientID,pintStartNum, pintEndNum, ref intTotalRecords
      Returns       : Datatable
      ----------------------------------------------------------------------------------------------
      */
        public DataTable GetAllTrialList(string pstrAdditionalWhereCondition, string pstrSortExpression, string pstrClientID, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblTrials = null;
            try
            {
                if (pstrClientID == null || pstrClientID == string.Empty)
                    return new DataTable();
                DBHelper objDBHelper = new DBHelper();
                strQuery.Length = 0;
                strQuery.Append("SELECT TRIALID, TRIALNAME, TRIALSTATUS,TRIALTYPE,PLANNEDNOSITES, RANK FROM ");
                strQuery.Append("(SELECT TRIALID, TRIALNAME, TRIALSTATUS,TRIALTYPE,PLANNEDNOSITES, ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + ") AS RANK FROM ");
                strQuery.Append("(SELECT CTTRIALS.TRIALID, CTTRIALS.TRIALNAME, CASE CTTRIALS.STATUS WHEN 'P' THEN 'ACTIVE' WHEN 'R' THEN 'SUSPENDED' ");
                strQuery.Append("WHEN 'S' THEN 'CLOSED' WHEN 'T' THEN 'TERMINATED' END AS TRIALSTATUS, ");

                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    strQuery.Append("(CASE (SELECT CTTRIALTERMS.KEYVALUE FROM CTTRIALTERMS WHERE CTTRIALS.TRIALID=CTTRIALTERMS.TRIALID AND CTTRIALTERMS.KEYNAME='TRIALEDC') WHEN 'Yes' THEN 'EDC' ELSE '' END || ','|| ");
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    strQuery.Append("(CASE (SELECT CTTRIALTERMS.KEYVALUE FROM CTTRIALTERMS WHERE CTTRIALS.TRIALID=CTTRIALTERMS.TRIALID AND CTTRIALTERMS.KEYNAME='TRIALEDC') WHEN 'YES' THEN 'EDC' ELSE '' END + ','+ ");

                strQuery.Append("CASE (SELECT CTTRIALTERMS.KEYVALUE FROM CTTRIALTERMS WHERE CTTRIALS.TRIALID=CTTRIALTERMS.TRIALID AND CTTRIALTERMS.KEYNAME='TRIALPAPER') WHEN 'No' THEN '' ELSE  ");
                strQuery.Append("(SELECT CTTRIALTERMS.KEYVALUE FROM CTTRIALTERMS WHERE CTTRIALS.TRIALID=CTTRIALTERMS.TRIALID AND CTTRIALTERMS.KEYNAME='TRIALPAPER') END ) AS TRIALTYPE,PLANNEDNOSITES ");
                strQuery.Append("FROM CTTRIALS WHERE CLIENTID=" + pstrClientID + ")A ");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" " + pstrAdditionalWhereCondition);
                strQuery.Append(") B ");
                dtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                intTotalRecords = dtblTrials.Rows.Count;               
                strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By Rank ASC ");
                dtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                return dtblTrials;
            }
            catch (Exception ExGetAllTrialList)
            {
                AccLogHandler.LogException(pstrClientID, ExGetAllTrialList);
            }
            return new DataTable();
        }
        #endregion GetAllTrialList

        #region GetTrialSiteAndUserList
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetTrialSiteAndUserList
        Description : This method used to Retrieve a selected Trial sites and users
        Author : PRAKASH NATARAJAN
        Arguments : dtblSites
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public void GetTrialSitesAndUsersList(ref DataTable dtblSites)
        {
            string lstrTrialsSite = string.Empty;
            string llstrTrialsSiteID = string.Empty;
            string lstrSchBackup = string.Empty;
            string lstrTrialUsers = string.Empty;
            string lstrTrialID = string.Empty;
            string lstrLoginID = string.Empty;
            int lintUserLoop = 0;
            try
            {
                if (dtblSites.Rows.Count > 0)
                {
                    strQuery.Length = 0;
                    DBHelper objDBHelper = new DBHelper();
                    for (lintUserLoop = 0; lintUserLoop < dtblSites.Rows.Count; lintUserLoop++)
                    {
                        strQuery.Length = 0;
                        lstrTrialID = dtblSites.Rows[lintUserLoop]["TRIALID"].ToString();
                        if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                            strQuery.Append("SELECT XMLAGG(XMLELEMENT(e,SITE.SITEIDENTIFIER || ',')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM CTTRIALSITES LEFT OUTER JOIN SITE ON SITE.SITEID = CTTRIALSITES.SITEID WHERE CTTRIALSITES.TRIALID = '" + lstrTrialID + "'");
                        else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                            strQuery.Append("SELECT SUBSTRING((SELECT ',' + CAST(B.[SITEIDENTIFIER] AS nvarchar)  FROM CTTRIALSITES A LEFT OUTER JOIN SITE B ON  B.SITEID = A.SITEID WHERE A.TRIALID = '" + lstrTrialID + "' FOR XML PATH('')),2,200000) AS SITENAME");
                        lstrTrialsSite = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                        lstrTrialsSite = lstrTrialsSite.Trim().TrimEnd(',');

                        strQuery.Length = 0;
                        if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                            strQuery.Append("SELECT XMLAGG(XMLELEMENT(e,CTTRIALSITES.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTTRIALSITES WHERE TRIALID = '" + lstrTrialID + "'");
                        else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                            strQuery.Append("SELECT SUBSTRING((SELECT ',' + CAST([SITEID] AS nvarchar)  FROM CTTRIALSITES WHERE TRIALID = '" + lstrTrialID + "' FOR XML PATH('')),2,200000) AS SITEID");
                        llstrTrialsSiteID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                        llstrTrialsSiteID = llstrTrialsSiteID.Trim().TrimEnd(',');

                        strQuery.Length = 0;
                        if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                            strQuery.Append("SELECT XMLAGG(XMLELEMENT(e,CTTRIALUSERS.LOGINID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTTRIALUSERS WHERE TRIALID = '" + lstrTrialID + "' AND STATUS=1 ");
                        else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                            strQuery.Append("SELECT SUBSTRING((SELECT ',' + CAST([LOGINID] AS nvarchar)  FROM CTTRIALUSERS WHERE TRIALID = '" + lstrTrialID + "' AND STATUS=1 FOR XML PATH('')),2,200000) AS LOGINID");
                        lstrTrialUsers = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                        lstrTrialUsers = lstrTrialUsers.Trim().TrimEnd(',');

                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(*) FROM CTTRIALBACKUP WHERE TRIALID='" + lstrTrialID + "'");
                        lstrSchBackup = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                        dtblSites.Rows[lintUserLoop]["SITENAME"] = lstrTrialsSite;
                        dtblSites.Rows[lintUserLoop]["SITEID"] = llstrTrialsSiteID;
                        dtblSites.Rows[lintUserLoop]["LOGINID"] = lstrTrialUsers;
                        dtblSites.Rows[lintUserLoop]["SCHBACKUP"] = lstrSchBackup;
                    }
                }
            }
            catch (Exception ExGetTrialSitesAndUsersList)
            {
                AccLogHandler.LogException("CTMSADMIN", ExGetTrialSitesAndUsersList);
            }

        }
        #endregion GetTrialSiteAndUserList

        #region GetJobList
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : GetJobList
      Description   : Method to get the backuptrial job list 
      Author        : PRAKASH NATARAJAN
      Arguments     : pintTrialID,pstrAdditionalWhereCondition,pstrSortExpression,pintStartNum,pintEndNum,ref intTotalRecords
      Returns       : DataTable
      ----------------------------------------------------------------------------------------------
      */
        public DataTable GetJobList(int pintTrialID, string pstrAdditionalWhereCondition,string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable ldtblTrials = null;
            try
            {
                if (pintTrialID < 0)
                    return new DataTable();
                strQuery.Length = 0;
                DBHelper objDBHelper = new DBHelper();
                strQuery.Append("SELECT JOBID,JOBNAME,FREQUENCYDATE,JOBTYPE,LOGINID,JOBSTATUS,LASTUPDATEDON,RANK FROM (");
                strQuery.Append(" SELECT JOBID,JOBNAME,FREQUENCYDATE,JOBTYPE,LOGINID,JOBSTATUS,LASTUPDATEDON,ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + ") AS RANK FROM");
                strQuery.Append("(SELECT JOBID,JOBNAME,FREQUENCYDATE, CASE FREQUENCYTYPE  WHEN '0' THEN 'Daily' WHEN '1' THEN 'Weekly' WHEN '2' THEN 'Monthly' WHEN '' THEN 'OnDemand' END ");
                strQuery.Append(" AS JOBTYPE, LOGINID,BACKUPSTATUS AS JOBSTATUS,LASTUPDATEDON ");
                strQuery.Append(" FROM CTTRIALBACKUP WHERE CTTRIALBACKUP.TRIALID =" + pintTrialID + "");              
                strQuery.Append(") A ");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" " + pstrAdditionalWhereCondition);
                strQuery.Append(") B ");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                intTotalRecords = ldtblTrials.Rows.Count;
                strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By Rank ASC ");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                return ldtblTrials;
            }
            catch (Exception ExGetJobList)
            {
                AccLogHandler.LogException("CTMSADMIN", ExGetJobList);
            }
            return new DataTable();
        }

        #endregion GetJobList

        #region GetJobInfo
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetJobInfo
       Description : To List Schedule log for a particular page
       Author : PRAKASH NATARAJAN
       Arguments : pstrTrialID,pstrJobID,pstrTzdiff
       Returns : DataTable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DataTable GetJobInfo(string pstrTrialID,string pstrJobID, string pstrTzdiff)
        {
            DBHelper objDBHelper = null;
            try
            {
                strQuery.Length = 0;
                objDBHelper = new DBHelper();
                strQuery.Append("SELECT CTTRIALBACKUP.JOBID,JOBNAME,JOBDESCRIPTION,TRIALID,FREQUENCY,FREQUENCYDATE, ");
                strQuery.Append("FREQUENCYTYPE,FREQUENCYMONTH,BACKUPPATH,LOGINID,BACKUPSTATUS AS STATUS,DATEOFCREATION,LASTUPDATEDON, ");
                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                {
                    strQuery.Append("TO_CHAR(FREQUENCYDATE+(" + pstrTzdiff + "/24), 'DD-MON-YYYY HH24:MI') AS FREQUENCYDATETODISP, ");
                    strQuery.Append("TO_CHAR(DATEOFCREATION+(" + pstrTzdiff + "/24), 'DD-MON-YYYY HH24:MI') AS DATEOFCREATION, ");
                    strQuery.Append("TO_CHAR(LASTUPDATEDON+(" + pstrTzdiff + "/24), 'DD-MON-YYYY HH24:MI') AS LASTUPDATEDON, ");
                    strQuery.Append("TO_CHAR(FREQUENCYDATE+(" + pstrTzdiff + "/24), 'MM/DD/YYYY') AS STARTDATE, ");
                    strQuery.Append("TO_CHAR(FREQUENCYDATE+(" + pstrTzdiff + "/24), 'hh24:mi') AS STARTTIME, ");
                }
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                {
                    strQuery.Append("Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),FREQUENCYDATE),106),' ','-') + ' ' + CONVERT(varchar(5), DATEADD(mi,(" + pstrTzdiff + "*60),FREQUENCYDATE),108) AS FREQUENCYDATETODISP, ");
                    strQuery.Append("Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),DATEOFCREATION),106),' ','-') + ' ' + CONVERT(varchar(5), DATEADD(mi,(" + pstrTzdiff + "*60),DATEOFCREATION),108) AS DATEOFCREATION, ");
                    strQuery.Append("Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),LASTUPDATEDON),106),' ','-') + ' ' + CONVERT(varchar(5), DATEADD(mi,(" + pstrTzdiff + "*60),LASTUPDATEDON),108) AS LASTUPDATEDON, ");
                    strQuery.Append("CONVERT(varchar,DATEADD(mi,(" + pstrTzdiff + "*60),FREQUENCYDATE),101) AS STARTDATE, CONVERT(TIME(0),FREQUENCYDATE) AS STARTTIME ,");

                }
                strQuery.Append("CTTRIALBACKUPLOG.LOGSTATUS AS JOBSTATUS FROM CTTRIALBACKUP LEFT JOIN CTTRIALBACKUPLOG ON CTTRIALBACKUP.JOBID = CTTRIALBACKUPLOG.JOBID  ");
                strQuery.Append("WHERE CTTRIALBACKUP.TRIALID = " + pstrTrialID + " AND CTTRIALBACKUP.JOBID = " + pstrJobID + " ");
                return objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetJobInfo)
            {
                AccLogHandler.LogException("CTMSADMIN", ExGetJobInfo);
            }
            finally
            {
                objDBHelper = null;
            }
            return new DataTable();
        }
        #endregion GetJobInfo

        #region GetTrialsBackupLog
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : GetTrialsBackupLog
      Description   : Method to get the backuptrial Log List 
      Author        : PRAKASH NATARAJAN
      Arguments     : pstrClientID,pstrAdditionalWhereCondition,pstrSortExpression,pintStartNum,pintEndNum,ref intTotalRecords
      Returns       : DataTable
      ----------------------------------------------------------------------------------------------
      */
        public DataTable GetTrialsBackupLog(string pstrClientID,string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable ldtblTrials = null;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                strQuery.Length = 0;
                strQuery.Append("SELECT TRIALNAME,JOBNAME,BACKUPPATH,FREQUENCYTYPE,LOGSTATUS,REMARKS,TIMESTAMP, RANK FROM  ");
                strQuery.Append("(SELECT B.TRIALNAME,C.JOBNAME,C.BACKUPPATH,");
                strQuery.Append("CASE C.FREQUENCY  WHEN 'D' THEN 'OnDemand' WHEN 'R' THEN 'Recurring' END As FREQUENCYTYPE, ");
                strQuery.Append("A.LOGSTATUS,A.REMARKS,A.TIMESTAMP, ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + ") AS RANK FROM ");
                strQuery.Append("CTTRIALBACKUPLOG A,CTTRIALS B,CTTRIALBACKUP C ");          
                strQuery.Append("WHERE A.JOBID=C.JOBID AND C.TRIALID=B.TRIALID AND CLIENTID="+pstrClientID+"");
                strQuery.Append(") A ");
                if (pstrAdditionalWhereCondition.Length > 0)              
                    strQuery.Append(" " + pstrAdditionalWhereCondition);                   
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                intTotalRecords = ldtblTrials.Rows.Count;
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" AND RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                else
                    strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By Rank ASC ");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                return ldtblTrials;
            }
            catch (Exception ExGetTrialsBackupLog)
            {
                AccLogHandler.LogException("CTMSADMIN", ExGetTrialsBackupLog);
            }
            return new DataTable();
        }

        #endregion GetTrialsBackupLog

        #region GetClientID

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetClientID
        Description   : Method to Get Client ID
        Author        : PRAKASH NATARAJAN   
        Arguments     : pstrClientCode
        Returns       : ClientID
        ----------------------------------------------------------------------------------------------
        */
        public string GetClientID(string pstrClientCode)
        {
            string lstrClientID = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT CLIENTID FROM CLIENTMASTER WHERE UPPER(CLIENTCODE)=UPPER('" + pstrClientCode + "')");
                lstrClientID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
            }
            catch (Exception ExGetClientID)
            {
                AccLogHandler.LogException(lstrClientID, ExGetClientID);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return lstrClientID;
        }

        #endregion GetClientID

        #region Get Trial Status
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetTrialStatus()
       Description   : Method is used to Get the Trial status
       Author        : Prakash Natarajan
       Arguments     : N/A
       Returns       : DataTable
       ----------------------------------------------------------------------------------------------
       */

        public DataTable GetTrialStatus(string pstrLoginID, string pstrClientID, ref int intCount)
        {
            DBHelper objDBHelper = null;
            DataTable ldtblTrialStatus = null;
            try
            {
                objDBHelper = new DBHelper();
                strQuery.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                {
                    strQuery.Append(" SELECT ISNULL(SUM(CASE CTTRIALS.STATUS WHEN 'P' THEN 1 ELSE 0 END),0) AS ACTIVE, ISNULL(SUM(CASE CTTRIALS.STATUS WHEN 'R' THEN 1 ELSE 0 END),0) SUSPENDED, ");
                    strQuery.Append(" ISNULL(SUM(CASE CTTRIALS.STATUS WHEN 'S' THEN 1 ELSE 0 END),0) CLOSED, ISNULL(SUM(CASE CTTRIALS.STATUS WHEN 'T' THEN 1 ELSE 0 END),0) TERMINATED ");
                    strQuery.Append(" , ISNULL(SUM(CASE CTTRIALS.STATUS WHEN NULL THEN 0 ELSE 1 END),0) TOTAL ");
                    strQuery.Append(" FROM CTTRIALUSERS INNER JOIN CTTRIALS ON CTTRIALUSERS.TRIALID=CTTRIALS.TRIALID AND CTTRIALUSERS.STATUS=1 AND LOGINID='" + pstrLoginID + "' AND CLIENTID=" + pstrClientID);
                }
                else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                {
                    strQuery.Append(" SELECT NVL(SUM(CASE CTTRIALS.STATUS WHEN 'P' THEN 1 ELSE 0 END),0) AS ACTIVE, NVL(SUM(CASE CTTRIALS.STATUS WHEN 'R' THEN 1 ELSE 0 END),0) SUSPENDED, ");
                    strQuery.Append(" NVL(SUM(CASE CTTRIALS.STATUS WHEN 'S' THEN 1 ELSE 0 END),0) CLOSED, NVL(SUM(CASE CTTRIALS.STATUS WHEN 'T' THEN 1 ELSE 0 END),0) TERMINATED ");
                    strQuery.Append(" , NVL(SUM(CASE CTTRIALS.STATUS WHEN NULL THEN 0 ELSE 1 END),0) TOTAL ");
                    strQuery.Append(" FROM CTTRIALUSERS INNER JOIN CTTRIALS ON CTTRIALUSERS.TRIALID=CTTRIALS.TRIALID AND CTTRIALUSERS.STATUS=1 AND LOGINID='" + pstrLoginID + "' AND CLIENTID=" + pstrClientID);
                }
                ldtblTrialStatus = objDBHelper.FillDataTable(strQuery.ToString());
                if (ldtblTrialStatus != null && ldtblTrialStatus.Rows.Count > 0)
                {
                    intCount = Convert.ToInt32(ldtblTrialStatus.Rows[0]["TOTAL"].ToString());
                }
                else
                    intCount = 0;
                return ldtblTrialStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrLoginID, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
            return new DataTable();
        }
        #endregion

        #region Check And Deallocate Sites
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : CheckAndDeallocateSites
      Description   : Method to check and deallocated the sites for the respective trial
      Author        : PRAKASH NATARAJAN
      Arguments     : pstrTrialName, pstrDeallocatedSites, pintTrialID,strErrorMsg
      Returns       : bool
      ----------------------------------------------------------------------------------------------
      */
        public bool CheckAndDeallocateSites(string pstrTrialName, string pstrDeallocatedSites, int pintTrialID, string[] strErrorMsg,ref string strError)
        {         
            int lintChkCount = 0;
            int lintFolderCount = 0;
            int lintUserCount = 0;
            int lintCrfCount = 0;          
            DBHelper objDBHelper = null;
            IDbConnection ldconDeleteSite = null;
            IDbTransaction ldtrDeleteSite = null;
            DBHelper objDBHelperAdmin = null;
            IDbConnection ldconDeleteSiteAdmin = null;
            IDbTransaction ldtrDeleteSiteAdmin = null;
            string[] lstrSiteID = pstrDeallocatedSites.Split(',');
           
            try
            {
                strQuery.Length = 0;
                objDBHelper = new DBHelper(pstrTrialName);
                for (int i = 0; i < lstrSiteID.Length; i++)
                {

                    #region "Sites in CRFDATA"
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(*) FROM CRFDATA WHERE SITEID =" + lstrSiteID[i] + "");
                    lintCrfCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    #endregion "Sites in CRFDATA"

                    if (lintCrfCount > 0)
                    {
                        strError = strErrorMsg[0];
                        return false;
                    }

                    #region "Sites in CheckList"
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(CHECKLISTID) CHKCOUNT FROM SITECHECKLIST WHERE DELETED='N' AND SITEID=" + lstrSiteID[i] + "");
                    lintChkCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    #endregion "Sites in CheckList"

                    #region "Sites in Folders"
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(*) FROM DOCUMENTVERSION JOIN FOLDER ON DOCUMENTVERSION.FOLDERID=FOLDER.FOLDERID AND FOLDER.SITEID=" + lstrSiteID[i] + "");
                    lintFolderCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    #endregion "Sites in Folders"

                    if (lintChkCount > 0 || lintFolderCount > 0)
                    {
                        strError = strErrorMsg[1];                        
                        return false;
                    }

                    #region "Sites associated Users"
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(DISTINCT A.LOGINID) USERCOUNT FROM CTUSERSITE A, CTUSER D WHERE A.LOGINID = D.LOGINID AND D.ISACTIVE = 1 AND A.SITEID=" + lstrSiteID[i] + "");
                    lintUserCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    if (lintUserCount > 0)
                    {
                        strError = strErrorMsg[2];                      
                        return false;
                    }
                    #endregion "Sites associated Users"

                    ldconDeleteSite = objDBHelper.GetConnObject();
                    ldtrDeleteSite = ldconDeleteSite.BeginTransaction();
                    #region "Delete Site"
                    strQuery.Length = 0;
                    strQuery.Append("DELETE FROM DOCUMENTVERSION WHERE FOLDERID=(SELECT FOLDERID FROM FOLDER WHERE FOLDER.SITEID=" + lstrSiteID[i] + ")");
                    objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrDeleteSite);

                    strQuery.Length = 0;
                    strQuery.Append("DELETE FROM FOLDER WHERE FOLDER.SITEID=" + lstrSiteID[i] + "");
                    objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrDeleteSite);

                    strQuery.Length = 0;
                    strQuery.Append("DELETE FROM CTUSERSITE WHERE SITEID = " + lstrSiteID[i] + " AND ASSIGNTYPE='E'");
                    objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrDeleteSite);

                    strQuery.Length = 0;
                    strQuery.Append("DELETE FROM SITE WHERE SITEID = " + lstrSiteID[i] + "");
                    objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrDeleteSite);

                    #endregion "Delete Site"

                    objDBHelperAdmin = new DBHelper();
                    ldconDeleteSiteAdmin = objDBHelperAdmin.GetConnObject();
                    ldtrDeleteSiteAdmin = ldconDeleteSiteAdmin.BeginTransaction();

                    #region "Delete Site from CTADMIN"
                    strQuery.Length = 0;
                    strQuery.Append("DELETE FROM CTTRIALSITES WHERE SITEID = " + lstrSiteID[i] + " AND TRIALID='" + pintTrialID + "'");
                    objDBHelperAdmin.ExecuteNonQuery(strQuery.ToString(), ldtrDeleteSiteAdmin);
                    #endregion "Delete Site"

                    ldtrDeleteSiteAdmin.Commit();
                    ldtrDeleteSite.Commit();
                    
                }
            }
            catch (Exception ExCheckAndDeallocateSites)
            {               
                if (ldtrDeleteSiteAdmin != null)
                    ldtrDeleteSiteAdmin.Rollback();
                if (ldtrDeleteSite != null)
                    ldtrDeleteSite.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExCheckAndDeallocateSites);
            }           
            return true;
        }
        #endregion

        # region AllocateSiteForTrial
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : AllocateSitesForTrial
      Description   : Method to allocate sites for the respective trial
      Author        : PRAKASH NATARAJAN
      Arguments     : pstrTrialName, pintTrialID, pstrSiteList,pstrLoginID,ref strError
      Returns       : bool
      ----------------------------------------------------------------------------------------------
      */

        public bool AllocateSitesForTrial(string pstrTrialName, int pintTrialID, string pstrSiteList, string pstrLoginID, ref string strError)
        {
            DBHelper objDBHelper = new DBHelper();
            IDbConnection ldconAllocateSites = null;
            IDbTransaction ldtrAllocateSites = null;
            DBHelper objDBHelperTrial = new DBHelper(pstrTrialName);
            IDbConnection ldconAllocateSitesTrial = null;
            IDbTransaction ldtrAllocateSitesTrial = null;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            int lintResult = 0;
            int lintCount = 0;
            string lstrSiteIDs = string.Empty;
            string[] lstrarrSiteIDs = null;
            bool lblnSiteIDsValue = true;
            try
            {
                strQuery.Length = 0;
                ldconAllocateSites = objDBHelper.GetConnObject();
                ldtrAllocateSites = ldconAllocateSites.BeginTransaction();
                lstrSiteIDs = pstrSiteList.TrimEnd(',');

                if (lstrSiteIDs == "")
                    lblnSiteIDsValue = false;
                else
                {
                    lblnSiteIDsValue = true;
                    lstrarrSiteIDs = pstrSiteList.Split(',');
                }

                #region CTTRIALSITES insertion
              //  strQuery.Length = 0;
               // strQuery.Append("DELETE FROM CTTRIALSITES WHERE TrialID='" + pintTrialID + "'");
               // lintResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrAllocateSites);
                strQuery.Length = 0;
                if (lblnSiteIDsValue)
                {
                    for (int j = 0; j < lstrarrSiteIDs.Length; j++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO CTTRIALSITES(TRIALID,SITEID)VALUES('" + pintTrialID + "', '" + lstrarrSiteIDs[j] + "' )");
                        lintResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrAllocateSites);
                    }
                }
                #endregion CTTRIALSITES insertion
                strQuery.Length = 0;
                strQuery.Append("SELECT SITE.SITEID,SITE.SITENAME,SITE.SITEIDENTIFIER,SITE.SITEADDRESS1,SITE.SITEADDRESS2,SITE.SITECITY,SITE.SITESTATE,");
                strQuery.Append("SITE.SITECOUNTRY,SITE.SITEZIPCODE,SITE.SITEPHONE,SITE.SITEOTHERPHONE,SITE.SITEFAXNO,SITE.STATUS,SITE.CPTITLE,");
                strQuery.Append("SITE.CPFIRSTNAME,SITE.CPLASTNAME,SITE.CPOTHERPHONE,SITE.CPWORKPHONE,SITE.CPMOBILE,SITE.CPFAXNO,SITE.CPEMAIL,SITE.SITETRIALEXP,");
                strQuery.Append("SITE.SITETYPE FROM SITE INNER JOIN CTTRIALSITES ON SITE.SITEID =CTTRIALSITES.SITEID WHERE TrialID='" + pintTrialID + "'");
                DataTable dtblTrialSites = new DataTable();
                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = objDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParam, ldtrAllocateSites);
                dtblTrialSites.Load(objIDReader);
                objIDReader.Close();

                ldconAllocateSitesTrial = objDBHelperTrial.GetConnObject();
                ldtrAllocateSitesTrial = ldconAllocateSitesTrial.BeginTransaction();

                if (lblnSiteIDsValue)
                {
                    for (int j = 0; j < dtblTrialSites.Rows.Count; j++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(*) FROM SITE WHERE SITEID = " + Convert.ToString(dtblTrialSites.Rows[j]["SITEID"]) + "");
                        lintCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery.ToString(), ldtrAllocateSitesTrial));
                        if (lintCount == 0)
                        {
                            strQuery.Length = 0;
                            strQuery.Append(" INSERT INTO SITE (SITEID,SITENAME,SITEIDENTIFIER,STATUS,");
                            strQuery.Append(" SITETYPE,DELETED) VALUES (" + Convert.ToString(dtblTrialSites.Rows[j]["SITEID"]) + ",");
                            strQuery.Append(" '" + Convert.ToString(dtblTrialSites.Rows[j]["SITENAME"]) + "','" + Convert.ToString(dtblTrialSites.Rows[j]["SITEIDENTIFIER"]) + "',");
                            strQuery.Append(" '" + Convert.ToString(dtblTrialSites.Rows[j]["STATUS"]) + "','" + Convert.ToString(dtblTrialSites.Rows[j]["SITETYPE"]) + "','N' ) ");
                        }
                        lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrAllocateSitesTrial);

                        #region "Sequence from Dual For Folder"
                        strQuery.Length = 0;
                        if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                            strQuery.Append("SELECT DOCID_SEQ.NEXTVAL FROM DUAL");
                        else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                            strQuery.Append("SELECT NEXT VALUE FOR DOCID_SEQ");
                        int intFolderID = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery.ToString(), ldtrAllocateSitesTrial));
                        #endregion "Sequence from Dual For Folder"

                        #region "Insert into Folder"
                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(*) FROM FOLDER WHERE SITEID = " + Convert.ToString(dtblTrialSites.Rows[j]["SITEID"]) + "");
                        lintCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery.ToString(), ldtrAllocateSitesTrial));
                        if (lintCount == 0)
                        {
                            strQuery.Length = 0;
                            strQuery.Append("INSERT INTO FOLDER(FOLDERID,PARENTFOLDERID,HEIGHT,CREATEDTIME,CREATORNAME,LASTMODIFIED,NAME,SITEID,DELETED)");
                            strQuery.Append("VALUES('" + intFolderID + "','" + intFolderID + "','0',");
                            if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                                strQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                            else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                                strQuery.Append("convert(datetime,'" + lstrUTCDateTime + "'),");
                            strQuery.Append("'" + pstrLoginID + "',");
                            if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                                strQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                            else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                                strQuery.Append("convert(datetime,'" + lstrUTCDateTime + "'),");
                            strQuery.Append("'" + Convert.ToString(dtblTrialSites.Rows[j]["SITENAME"]) + "','" + Convert.ToString(dtblTrialSites.Rows[j]["SITEID"]) + "','N') ");
                            lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrAllocateSitesTrial);
                        }
                        #endregion "Insert into Folder"
                    }
                }
                ldtrAllocateSitesTrial.Commit();
                ldtrAllocateSites.Commit();
                strError = "";
                return true;
            }
            catch (Exception ExAllocateSitesForTrial)
            {
                if (ldtrAllocateSites != null)
                {
                    ldtrAllocateSites.Rollback();
                }
                if (ldtrAllocateSitesTrial != null)
                {
                    ldtrAllocateSitesTrial.Rollback();
                }
                AccLogHandler.LogMessage(pstrTrialName, ExAllocateSitesForTrial.Message);
                strError = ExAllocateSitesForTrial.Message.ToString();
                return false;
            }
            finally
            {
                ldconAllocateSitesTrial.Close();
                ldconAllocateSites.Close();
            }

        }
        # endregion

        # region AllocateUsersForTrial
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : AllocateUsersForTrial
      Description   : Method to allocate users for the respective trial
      Author        : PRAKASH NATARAJAN
      Arguments     : pintTrialID,pstrTrialName, pstrUserList,pstrLoginID,ref strErrorMsg
      Returns       : bool
      ----------------------------------------------------------------------------------------------
      */

        public bool AllocateUsersForTrial(int pintTrialID, string pstrTrialName, string pstrUserList, string pstrLoginID,string pstrClientID, ref string strErrorMsg)
        {
            DBHelper objDBHelper = new DBHelper();
            IDbConnection ldconAllocateUsers = null;
            IDbTransaction ldtrAllocateUsers = null;
            DBHelper objDBHelperTrial = new DBHelper(pstrTrialName);
            IDbConnection ldconAllocateUsersTrial = null;
            IDbTransaction ldtrAllocateUsersTrial = null;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrUserSubTimeStamp = string.Empty;
            int lintResult = 0;
            int lintCount = 0;
            string lstrUserIDs = string.Empty;
            string[] lstrarrUserIDs = null;
            string lstrUserIDsValue = string.Empty;
            try
            {
                strQuery.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    lstrUserSubTimeStamp = " to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    lstrUserSubTimeStamp = " convert(datetime,'" + lstrUTCDateTime + "')";
                ldconAllocateUsers = objDBHelper.GetConnObject();
                ldtrAllocateUsers = ldconAllocateUsers.BeginTransaction();
                ldconAllocateUsersTrial = objDBHelperTrial.GetConnObject();
                ldtrAllocateUsersTrial = ldconAllocateUsersTrial.BeginTransaction();
                lstrUserIDs = pstrUserList.TrimEnd(',');
                if (lstrUserIDs == "")
                    lstrUserIDsValue = "";
                else
                {
                    lstrUserIDsValue = "1";
                    lstrarrUserIDs = lstrUserIDs.Split(',');
                }

                #region CTTRIALUSER Insertion
                if (lstrUserIDsValue == "1")
                {
                    for (int j = 0; j < lstrarrUserIDs.Length; j++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(*) FROM CTTRIALUSERS WHERE LOGINID='" + lstrarrUserIDs[j] + "' AND TRIALID='" + pintTrialID + "'");
                        lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrAllocateUsers));
                        if (lintCount > 0)
                        {
                            strQuery.Length = 0;
                            strQuery.Append("UPDATE CTTRIALUSERS SET STATUS = 1,LASTUPDATEDLOGINID = '" + pstrLoginID + "', TRIALUSERTIMESTAMP=" + lstrUserSubTimeStamp + " WHERE LOGINID = '" + lstrarrUserIDs[j] + "' AND TRIALID='" + pintTrialID + "'");
                            lintResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrAllocateUsers);
                        }
                        else
                        {
                            strQuery.Length = 0;
                            strQuery.Append(" INSERT INTO CTTRIALUSERS(TRIALID,LOGINID,STATUS,LASTUPDATEDLOGINID,TRIALUSERTIMESTAMP)");
                            strQuery.Append(" VALUES('" + pintTrialID + "', '" + lstrarrUserIDs[j] + "',1,'" + pstrLoginID + "'," + lstrUserSubTimeStamp + " ) ");
                            lintResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrAllocateUsers);
                        }

                    }
                }
                #endregion CTTRIALUSER Insertion

                if (lstrUserIDsValue == "1")
                {
                    for (int i = 0; i < lstrarrUserIDs.Length; i++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append(" SELECT LASTNAME, FIRSTNAME,TITLE,LOGINID,ROLEID,ISACTIVE,ISFIRSTLOGIN,LASTUPDATEDLOGINID,GROUPNAME,TIMEZONE,");
                        strQuery.Append(" PASSWORD,PASSWORDCHANGEDATE,SEQQTNID,SEQANS,LOCKED,USERTHEME,USERTYPE,ALLOWSCROLL,SEQQTNID2,SEQANS2");
                        strQuery.Append(" FROM CTUSER WHERE LOGINID='" + lstrarrUserIDs[i] + "' AND CLIENTID=" + pstrClientID + "");
                        DataTable dtblTrialUsers = new DataTable();
                        DBParameterCollection objDBParam = new DBParameterCollection();
                        IDataReader objIDReader = objDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParam, ldtrAllocateUsers);
                        dtblTrialUsers.Load(objIDReader);
                        objIDReader.Close();
                        for (int j = 0; j < dtblTrialUsers.Rows.Count; j++)
                        {
                            strQuery.Length = 0;
                            strQuery.Append("SELECT COUNT(*) FROM CTUSER WHERE LOGINID = '" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "'");
                            lintCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery.ToString(), ldtrAllocateUsersTrial));
                            if (lintCount > 0)
                            {
                                strQuery.Length = 0;
                                strQuery.Append(" UPDATE CTUSER SET ISACTIVE=1 WHERE LOGINID= '" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "'");
                                lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrAllocateUsersTrial);
                            }
                            else
                            {
                                strQuery.Length = 0;
                                strQuery.Append(" INSERT INTO CTUSER (LOGINID,LASTNAME, FIRSTNAME,ROLEID,ISACTIVE,");
                                strQuery.Append(" USERTYPE) VALUES ('" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "',");
                                strQuery.Append(" '" + Convert.ToString(dtblTrialUsers.Rows[j]["LASTNAME"]) + "','" + Convert.ToString(dtblTrialUsers.Rows[j]["FIRSTNAME"]) + "',");
                                strQuery.Append(" " + Convert.ToString(dtblTrialUsers.Rows[j]["ROLEID"]) + ",1,");
                                strQuery.Append(" '" + Convert.ToString(dtblTrialUsers.Rows[j]["USERTYPE"]) + "')");
                                lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrAllocateUsersTrial);
                            }

                            strQuery.Length = 0;
                            strQuery.Append("SELECT COUNT(*) FROM CHECKLISTMASTER WHERE LOGINID = '" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "' AND CHECKLISTID=1");
                            lintCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery.ToString(), ldtrAllocateUsersTrial));
                            if (lintCount == 0)
                            {
                                strQuery.Length = 0;
                                strQuery.Append("INSERT INTO CHECKLISTMASTER (LOGINID,CHECKLISTID,CHECKLISTNAME,DATECREATED,ISDELETED) ");
                                strQuery.Append("VALUES('" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "',1,'INBOX',");
                                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                                    strQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                                    strQuery.Append("convert(datetime,'" + lstrUTCDateTime + "')");
                                strQuery.Append(",0) ");
                                lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrAllocateUsersTrial);
                            }

                            strQuery.Length = 0;
                            strQuery.Append("SELECT COUNT(*) FROM CHECKLISTMASTER WHERE LOGINID = '" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "' AND CHECKLISTID=2");
                            lintCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery.ToString(), ldtrAllocateUsersTrial));
                            if (lintCount == 0)
                            {
                                strQuery.Length = 0;
                                strQuery.Append("INSERT INTO CHECKLISTMASTER (LOGINID,CHECKLISTID,CHECKLISTNAME,DATECREATED,ISDELETED) ");
                                strQuery.Append("VALUES('" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "',2,'Outbox',");
                                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                                    strQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                                    strQuery.Append("convert(datetime,'" + lstrUTCDateTime + "')");
                                strQuery.Append(",0) ");
                                lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrAllocateUsersTrial);
                            }

                        }
                    }
                }
                ldtrAllocateUsersTrial.Commit();
                ldtrAllocateUsers.Commit();
                strErrorMsg = "";
                return true;
            }
            catch (Exception ExAllocateUsersForTrial)
            {
                if (ldtrAllocateUsers != null)
                {
                    ldtrAllocateUsers.Rollback();
                }
                AccLogHandler.LogMessage(pstrTrialName, ExAllocateUsersForTrial.Message);
                strErrorMsg = ExAllocateUsersForTrial.Message.ToString();
                return false;
            }
            finally
            {
                ldconAllocateUsers.Close();
            }

        }
        # endregion

        #region Check And Deallocate Users
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : CheckAndDeallocateUsers
      Description   : Method to check and deallocate the users for the respective trial
      Author        : PRAKASH NATARAJAN
      Arguments     : pstrTrialName,pstrDeallocatedUsers,pintTrialID,pstrLoginID,strErrorMsg
      Returns       : bool
      ----------------------------------------------------------------------------------------------
      */

        public bool CheckAndDeallocateUsers(string pstrTrialName, string pstrDeallocatedUsers, int pintTrialID, string pstrlstrLoginID, string[] strErrorMsg)
        {
            int lintResult = 0;
            bool lblnResult = true;
            DBHelper objDBHelper = null;
            IDbConnection ldconDeAllocateUsers = null;
            IDbTransaction ldtrDeAllocateUsers = null;
            DBHelper objDBHelperTrial = null;
            IDbConnection ldconDeAllocateUsersTrial = null;
            IDbTransaction ldtrDeAllocateUsersTrial = null;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrUserSubTimeStamp = string.Empty;
            string[] lstrLoginID = pstrDeallocatedUsers.Split(',');

            try
            {
                strQuery.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    lstrUserSubTimeStamp = " to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'), ";
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    lstrUserSubTimeStamp = " convert(datetime,'" + lstrUTCDateTime + "')";

                for (int i = 0; i < lstrLoginID.Length; i++)
                {
                    objDBHelperTrial = new DBHelper(pstrTrialName);
                    ldconDeAllocateUsersTrial = objDBHelperTrial.GetConnObject();
                    ldtrDeAllocateUsersTrial = ldconDeAllocateUsersTrial.BeginTransaction();

                    #region "DeAllocate User from CTTRIAL"
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE CTUSER SET ISACTIVE=0 WHERE LOGINID= '" + lstrLoginID[i] + "'");
                    lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrDeAllocateUsersTrial);
                    lblnResult = true;
                    #endregion "DeAllocate User"

                    if (lblnResult)
                    {
                        objDBHelper = new DBHelper();
                        ldconDeAllocateUsers = objDBHelper.GetConnObject();
                        ldtrDeAllocateUsers = ldconDeAllocateUsers.BeginTransaction();
                        #region "DeAllocate User from CTADMIN"
                        strQuery.Length = 0;
                        strQuery.Append("UPDATE CTTRIALUSERS SET STATUS = 0,LASTUPDATEDLOGINID = '" + pstrlstrLoginID + "', TRIALUSERTIMESTAMP=" + lstrUserSubTimeStamp + " WHERE LOGINID = '" + lstrLoginID[i] + "' AND TRIALID='" + pintTrialID + "'");
                        lintResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrDeAllocateUsers);
                        #endregion "DeAllocate User"
                    }
                    ldtrDeAllocateUsersTrial.Commit();
                    ldtrDeAllocateUsers.Commit();
                }
            }
            catch (Exception ExCheckAndDeallocateUsers)
            {
                lblnResult = false;
                if (ldtrDeAllocateUsers != null)
                    ldtrDeAllocateUsers.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExCheckAndDeallocateUsers);
            }
            finally
            {
                if (objDBHelper != null)
                    ldtrDeAllocateUsers = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return lblnResult;
        }
        #endregion

        # region AllocateUsersForSites
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : AllocateUsersForSites
      Description   : Method to allocate users for the respective Site
      Author        : PRAKASH NATARAJAN
      Arguments     : pintTrialID,pstrTrialName, pstrSiteList,pstrLoginID,ref strError
      Returns       : bool
      ----------------------------------------------------------------------------------------------
      */

        public bool AllocateUsersForSites(int pintTrialID, string pstrTrialName, string pstrUserList, string pstrSiteList, string pstrLoginID,string pstrClientID ,ref string strErrorMsg)
        {
            DBHelper objDBHelper = new DBHelper();
            IDbConnection ldconAllocateUsers = null;
            IDbTransaction ldtrAllocateUsers = null;
            DBHelper objDBHelperTrial = new DBHelper(pstrTrialName);
            IDbConnection ldconAllocateUsersTrial = null;
            IDbTransaction ldtrAllocateUsersTrial = null;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            int lintResult = 0;
            int lintCount = 0;
            int lintCountTrial = 0;
            int lintSiteCount = 0;
            int lintSiteCountTrial = 0;
            string lstrUserIDs = string.Empty;
            string[] lstrarrUserIDs = null;            
            string lstrSiteIDs = string.Empty;
            string[] lstrarrSiteIDs = null;
            bool lblnSiteIDsValue = true;
            bool lblnUserIDsValue = true;
            try
            {
                strQuery.Length = 0;
                ldconAllocateUsers = objDBHelper.GetConnObject();
                ldtrAllocateUsers = ldconAllocateUsers.BeginTransaction();
                ldconAllocateUsersTrial = objDBHelperTrial.GetConnObject();
                ldtrAllocateUsersTrial = ldconAllocateUsersTrial.BeginTransaction();
                lstrUserIDs = pstrUserList.TrimEnd(',');
                lstrSiteIDs = pstrSiteList.TrimEnd(',');
                if (lstrUserIDs == "")
                    lblnUserIDsValue = false;
                else
                {
                    lblnUserIDsValue = true;
                    lstrarrUserIDs = lstrUserIDs.Split(',');
                }
                if (lstrSiteIDs == "")
                    lblnSiteIDsValue = false;
                else
                {
                    lblnSiteIDsValue = true;
                    lstrarrSiteIDs = lstrSiteIDs.Split(',');
                }

                #region CTUSERSITE Insertion
                if (lblnUserIDsValue == true && lblnSiteIDsValue == true)
                {
                    for (int i = 0; i < lstrarrUserIDs.Length; i++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append(" SELECT COUNT(*) FROM CTUSERSITE WHERE LOGINID = '" + lstrarrUserIDs[i] + "' AND CLIENTID=" + pstrClientID + " AND SITEID = -10000");
                        lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrAllocateUsers));
                        strQuery.Length = 0;
                        strQuery.Append(" SELECT COUNT(*) FROM CTUSERSITE WHERE LOGINID = '" + lstrarrUserIDs[i] + "' AND SITEID = -10000");
                        lintCountTrial = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery.ToString(), ldtrAllocateUsersTrial));
                      
                        if (lintCountTrial == 0 && lintCount > 0)
                        {
                            strQuery.Length = 0;
                            strQuery.Append("INSERT INTO CTUSERSITE(LOGINID,SITEID,ASSIGNTYPE) VALUES ('" + lstrarrUserIDs[i] + "',-10000,'I') ");
                            lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrAllocateUsersTrial);
                        }
                        else if (lintCount == 0 && lintCountTrial == 0)
                        {
                            for (int j = 0; j < lstrarrSiteIDs.Length; j++)
                            {
                                strQuery.Length = 0;
                                strQuery.Append(" SELECT COUNT(*) FROM CTUSERSITE WHERE LOGINID = '" + lstrarrUserIDs[i] + "' AND CLIENTID=" + pstrClientID + " AND SITEID= '" + lstrarrSiteIDs[j] + "'");
                                lintSiteCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrAllocateUsers));
                                strQuery.Length = 0;
                                strQuery.Append("SELECT COUNT(*) FROM CTUSERSITE WHERE LOGINID = '" + lstrarrUserIDs[i] + "' AND SITEID= '" + lstrarrSiteIDs[j] + "' ");
                                lintSiteCountTrial = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery.ToString(), ldtrAllocateUsersTrial));

                                if (lintSiteCountTrial == 0 && lintSiteCount > 0)
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append("INSERT INTO CTUSERSITE(LOGINID,SITEID,ASSIGNTYPE) VALUES ('" + lstrarrUserIDs[i] + "','" + lstrarrSiteIDs[j] + "','I') ");
                                    lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrAllocateUsersTrial);
                                }
                            }
                        }
                    }
                }
                #endregion CTUSERSITE Insertion
                ldtrAllocateUsersTrial.Commit();
                ldtrAllocateUsers.Commit();
                strErrorMsg = "";
                return true;
            }
            catch (Exception ExAllocateUsersForSites)
            {
                if (ldtrAllocateUsers != null)
                {
                    ldtrAllocateUsers.Rollback();
                }
                AccLogHandler.LogMessage(pstrTrialName, ExAllocateUsersForSites.Message);
                strErrorMsg = ExAllocateUsersForSites.Message.ToString();
                return false;
            }
            finally
            {
                ldconAllocateUsersTrial.Close();
                ldconAllocateUsers.Close();
            }

        }
        # endregion
        #region InsertTrialData
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : InsertTrialData
        Description : This method used to insert trial propersties details
        Author : VENKATESAN.K
        Arguments : pstrTrialName,pstrclientcode,pstrdrugname,pdatstartdate,pdatstartdate,pdatcompletiondate,pintpatients,pintsites,pstrsponsorname,pstrprotocolnum
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public bool InsertTrialData(string pstrTrialName, string pstrclientcode, string pstrdrugname, string pdatstartdate, string pdatcompletiondate, int pintpatients, int pintsites, string pstrsponsorname, string pstrprotocolnum,
                                    string pdatprotocoldate, int pintphase, string pstrprover)
        {

            int lintResult = 0;
            bool lblnResult = true;
            DBHelper objDBHelperTrial = null;
            IDbConnection ldconInsertdataTrial = null;
            IDbTransaction ldtrInsertdataTrial = null;
            try
            {
                strQuery.Length = 0;
                objDBHelperTrial = new DBHelper(pstrTrialName);
                ldconInsertdataTrial = objDBHelperTrial.GetConnObject();
                ldtrInsertdataTrial = ldconInsertdataTrial.BeginTransaction();
                if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                {
                    strQuery.Append("INSERT INTO TRIALS(TRIALNAME,STATUS,DRUGNAME,STARTDATE,PLANNEDCOMPLETIONDATE,PLANNEDNOPATIENTS,PLANNEDNOSITES,SPONSORNAME,PHASENO,PROTOCOLNO,PROTOCOLDATE,PROTOCOLVERNO)");
                    strQuery.Append(" VALUES ('" + pstrTrialName + "','P','" + pstrdrugname + "',convert(datetime,'" + pdatstartdate + "'),convert(datetime,'" + pdatcompletiondate + "'),'" + pintpatients + "',");
                    strQuery.Append(" '" + pintsites + "','" + pstrsponsorname + "','" + pintphase + "','" + pstrprotocolnum + "',convert(datetime,'" + pdatprotocoldate + "'),'" + pstrprover + "')");
                }
                else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                {
                    strQuery.Append("INSERT INTO TRIALS(TRIALNAME,STATUS,DRUGNAME,STARTDATE,PLANNEDCOMPLETIONDATE,PLANNEDNOPATIENTS,PLANNEDNOSITES,SPONSORNAME,PHASENO,PROTOCOLNO,PROTOCOLDATE,PROTOCOLVERNO)");
                    strQuery.Append(" VALUES ('" + pstrTrialName + "','P','" + pstrdrugname + "',to_date('" + pdatstartdate + "','mm-dd-yyyy HH24:MI:SS'),to_date('" + pdatcompletiondate + "','mm-dd-yyyy HH24:MI:SS'),'" + pintpatients + "',");
                    strQuery.Append(" '" + pintsites + "','" + pstrsponsorname + "','" + pintphase + "','" + pstrprotocolnum + "',to_date('" + pdatprotocoldate + "','mm-dd-yyyy HH24:MI:SS'),'" + pstrprover + "')");
                }
                lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrInsertdataTrial);
                ldtrInsertdataTrial.Commit();
                lblnResult = true;

            }
            catch (Exception EXInserTrialData)
            {
                lblnResult = false;
                if (ldtrInsertdataTrial != null)
                    ldtrInsertdataTrial.Rollback();
                AccLogHandler.LogException(pstrTrialName, EXInserTrialData);
            }
            finally
            {
                ldconInsertdataTrial.Close();
            }
            return lblnResult;
        }

        #endregion InsertTrialData

        #region UpdateTrialStatus
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateTrialStatus
        Description : This method used to update trial status
        Author : VENKATESAN.K
        Arguments : pstrTrialName,pstrClientCode,pstrdrugname,pstrTrialStatus,pstrLoginID
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateTrialStatus(string pstrTrialName, string pstrClientCode, string pstrTrialStatus, string pstrLoginID)
        {
            EventNotifier objEventNotifier = new EventNotifier();
            DBHelper objTrialDBHelper = new DBHelper(pstrTrialName);
            DBHelper objDBHelper = new DBHelper();
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrLogMsg = string.Empty;
            string lstrStatus = string.Empty;
            string lstrCTSQL = string.Empty;
            string lstrSQL = string.Empty;
            bool lblnResult = false;
            try
            {
                lstrSQL = "";
                lstrCTSQL = "";
                lstrSQL = "UPDATE TRIALS SET  STATUS = ";
                lstrCTSQL = "UPDATE CTTRIALS SET  STATUS = ";
                if (pstrTrialStatus.ToUpper() == "S")
                {
                    lstrSQL += "'S'";
                    lstrCTSQL += "'S'";
                    lstrStatus = "Closed";
                }
                else if (pstrTrialStatus.ToUpper() == "P")
                {
                    lstrSQL += "'P'";
                    lstrCTSQL += "'P'";
                    lstrStatus = "Resumed";
                }
                else if (pstrTrialStatus.ToUpper() == "R")
                {
                    lstrSQL += "'R'";
                    lstrCTSQL += "'R'";
                    lstrStatus = "Suspended";
                }
                else if (pstrTrialStatus.ToUpper() == "T")
                {
                    lstrSQL += "'T'";
                    lstrCTSQL += "'T'";
                    lstrStatus = "Terminated";
                }
                lstrSQL += " WHERE TRIALNAME = '" + pstrTrialName + "'";
                lstrCTSQL += " WHERE TRIALNAME = '" + pstrTrialName + "' AND CLIENTID = '" + pstrClientCode + "' ";

                int intResult = objTrialDBHelper.ExecuteNonQuery(lstrSQL.ToString());
                int intCTResult = objDBHelper.ExecuteNonQuery(lstrCTSQL.ToString());
                lstrLogMsg = "Trial has been " + lstrStatus + " by User='" + pstrLoginID + "'";
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "S", pstrLoginID, lstrUTCDateTime, "Trial", "N/A", lstrLogMsg, QueueName.LogQueue);
                lblnResult = true;
            }
            catch (Exception ExUpdateTrialStatus)
            {
                lblnResult = false;
                lstrLogMsg = "Trial has been " + lstrStatus + " by User='" + pstrLoginID + "' and the error message is '" + ExUpdateTrialStatus.ToString() + "'";
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "F", pstrLoginID, lstrUTCDateTime, "Trial", "N/A", lstrLogMsg, QueueName.LogQueue);
                AccLogHandler.LogException(pstrTrialName, ExUpdateTrialStatus);
            }
            finally
            {
                objEventNotifier = null;
                objTrialDBHelper = null;
                objDBHelper = null;
            }
            return lblnResult;
        }
        #endregion UpdateTrialStatus

        #region UpdateAccessCode
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateAccessCode
        Description : This method used to update Access Code of a Trial
        Author : VENKATESAN.K
        Arguments : pstrAccessCode,pstrTrialName
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateAccessCode(string pstrAccessCode, string pstrTrialName)
        {
            bool lblnResult = false;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CTTRIALTERMS SET CTTRIALTERMS.KEYVALUE = '" + Convert.ToString(pstrAccessCode) + "' FROM CTTRIALTERMS INNER JOIN CTTRIALS ON CTTRIALS.TRIALID = CTTRIALTERMS.TRIALID ");
                strQuery.Append(" WHERE CTTRIALS.TRIALNAME = '" + Convert.ToString(pstrTrialName) + "' AND CTTRIALTERMS.KEYNAME = 'ACCESSCODE'");
                int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                lblnResult = true;
            }
            catch (Exception ExUpdateAccessCode)
            {
                lblnResult = false;
                AccLogHandler.LogException(pstrTrialName, ExUpdateAccessCode);
            }
            finally
            {
                objDBHelper = null;
            }
            return lblnResult;
        }
        #endregion UpdateAccessCode

        #region UpdatePaceServerIP
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdatePaceServerIP
        Description : This method used to update Pace Server IP
        Author : VENKATESAN.K
        Arguments : pstrPaceServerIP,pstrTrialName
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdatePaceServerIP(string pstrPaceServerIP, string pstrTrialName)
        {
            bool lblnResult = false;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CTTRIALTERMS SET CTTRIALTERMS.KEYVALUE = 'http://" +  Convert.ToString(pstrPaceServerIP) + "/CodingEngine/CodingServiceImp.svc' FROM CTTRIALTERMS INNER JOIN CTTRIALS ON CTTRIALS.TRIALID = CTTRIALTERMS.TRIALID ");
                strQuery.Append(" WHERE CTTRIALS.TRIALNAME = '" + Convert.ToString(pstrTrialName) + "' AND CTTRIALTERMS.KEYNAME = 'PACEPATH'");
                int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                lblnResult = true;
            }
            catch (Exception ExUpdateAccessCode)
            {
                lblnResult = false;
                AccLogHandler.LogException(pstrTrialName, ExUpdateAccessCode);
            }
            finally
            {
                objDBHelper = null;
            }
            return lblnResult;
        }
        #endregion UpdatePaceServerIP

        #region UpdateQueueServer
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateQueueServer
        Description : This method used to update Pace Server IP
        Author : VENKATESAN.K
        Arguments : pstrQueueServer,pstrTrialName
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateQueueServer(string pstrQueueServer, string pstrTrialName)
        {
            bool lblnResult = false;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CTQUEUEMGMTSYSTEM SET KEYVALUE = '" + Convert.ToString(pstrQueueServer) + "'  FROM CTQUEUEMGMTSYSTEM INNER JOIN CTTRIALS ON CTTRIALS.TRIALID = CTQUEUEMGMTSYSTEM.TRIALID  ");
                strQuery.Append(" WHERE CTTRIALS.TRIALNAME = '" + Convert.ToString(pstrTrialName) + "'");
                int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                lblnResult = true;
            }
            catch (Exception UpdateQueueServer)
            {
                lblnResult = false;
                AccLogHandler.LogException(pstrTrialName, UpdateQueueServer);
            }
            finally
            {
                objDBHelper = null;
            }
            return lblnResult;
        }
        #endregion UpdateQueueServer

        #region UpdatePaperType
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdatePaperType
        Description : This method used to update Paper type if paper selected for a trial
        Author : VENKATESAN.K
        Arguments : pstrTrialName,pstrClientCode,pstrPapertyep
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdatePaperType(string pstrTrialName, string pstrClientCode, string pstrPapertype)
        {
            bool lblnResult = false;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CTTRIALTERMS  SET CTTRIALTERMS.KEYVALUE = '" + Convert.ToString(pstrPapertype) + "' ");
                strQuery.Append("WHERE TRIALID = (select TRIALID from  CTTRIALS where TRIALNAME = '" + Convert.ToString(pstrTrialName) + "') AND KEYNAME = 'TRIALPAPER'");
                int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                lblnResult = true;
            }
            catch (Exception ExUpdatePaperType)
            {
                lblnResult = false;
                AccLogHandler.LogException(pstrTrialName, ExUpdatePaperType);
            }
            finally
            {
                objDBHelper = null;
            }
            return lblnResult;
        }
        #endregion UpdatePaperType

        #region UpdateEDCType
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateEDCType
        Description : This method used to update Paper type if paper selected for a trial
        Author : VENKATESAN.K
        Arguments : pstrTrialName,pstrClientCode,pstrPapertyep
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateEDCType(string pstrTrialName, string pstrClientCode, string pstrPapertype)
        {
            bool lblnResult = false;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CTTRIALTERMS  SET CTTRIALTERMS.KEYVALUE = '" + Convert.ToString(pstrPapertype) + "' ");
                strQuery.Append("WHERE TRIALID = (select TRIALID from  CTTRIALS where TRIALNAME = '" + Convert.ToString(pstrTrialName) + "') AND KEYNAME = 'TRIALEDC'");
                int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                lblnResult = true;
            }
            catch (Exception ExUpdateEDCType)
            {
                lblnResult = false;
                AccLogHandler.LogException(pstrTrialName, ExUpdateEDCType);
            }
            finally
            {
                objDBHelper = null;
            }
            return lblnResult;
        }
        #endregion UpdateEDCType

        #region UpdateTrialProperties
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : UpdateTrialProperties
         Description : This method used to update Trial Properties detaisl
         Author : VENKATESAN.K
         Arguments : pstrdrugname,pstrsponsor,pstrstratdate,pstrcompletiondate,pstrpatient,pstrsites,pstrprotocol,pstrProtocolDate,pstrProtocolVer,pstrPhaseNumber,pstrtrialname
         Returns : bool
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public bool UpdateTrialProperties(string pstrdrugname, string pstrsponsor, string pstrstartdate, string pstrcompletiondate, string pstrpatient, string pstrsites, string pstrprotocol, string pstrProtocolDate, string pstrProtocolVer, string pstrPhaseNumber, string pstrtrialname)
        {
            bool lblnResult = false;
            DBHelper objTrialDBHelper = new DBHelper(pstrtrialname);
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CTTRIALS SET DRUGNAME = '" + pstrdrugname + "',SPONSORNAME = '" + pstrsponsor + "',");
                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                {
                    strQuery.Append("STARTDATE = to_date('" + pstrstartdate + "','mm-dd-yyyy HH24:MI:SS'),PLANNEDCOMPLETIONDATE = to_date('" + pstrcompletiondate + "','mm-dd-yyyy HH24:MI:SS'),PROTOCOLDATE =  to_date('" + pstrProtocolDate + "','mm-dd-yyyy HH24:MI:SS'), ");
                }
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                {
                    if (pstrstartdate == "")
                        strQuery.Append("STARTDATE = null,");
                    else
                        strQuery.Append("STARTDATE = convert(datetime,'" + pstrstartdate + "'),");
                    if (pstrcompletiondate == "")
                        strQuery.Append("PLANNEDCOMPLETIONDATE = null,");
                    else
                         strQuery.Append("PLANNEDCOMPLETIONDATE = convert(datetime,'" + pstrcompletiondate + "'),");
                      if (pstrProtocolDate == "")
                        strQuery.Append("PROTOCOLDATE = null,");
                    else
                         strQuery.Append("PROTOCOLDATE = convert(datetime,'" + pstrProtocolDate + "'),");                     
                }
                if (pstrpatient == "")
                    strQuery.Append("PLANNEDNOPATIENTS = null,");
                else
                    strQuery.Append("PLANNEDNOPATIENTS = " + pstrpatient + ",");
                if (pstrsites == "")
                    strQuery.Append("PLANNEDNOSITES = null,");
                else
                    strQuery.Append("PLANNEDNOSITES = " + pstrsites + ",");
                if (pstrPhaseNumber == "")
                    strQuery.Append("PHASENO = null,");
                else
                    strQuery.Append("PHASENO = " + pstrPhaseNumber + ",");
                strQuery.Append("PROTOCOLNO = '" + pstrprotocol + "',PROTOCOLVERNO = '" + pstrProtocolVer + "'");
                strQuery.Append("WHERE TRIALNAME = '" + pstrtrialname + "'");
                int lintCount = objDBHelper.ExecuteNonQuery(strQuery.ToString());


                strQuery.Length = 0;
                strQuery.Append("UPDATE TRIALS SET DRUGNAME = '" + pstrdrugname + "',SPONSORNAME = '" + pstrsponsor + "',");
                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                {
                    strQuery.Append("STARTDATE = to_date('" + pstrstartdate + "','mm-dd-yyyy HH24:MI:SS'),PLANNEDCOMPLETIONDATE = to_date('" + pstrcompletiondate + "','mm-dd-yyyy HH24:MI:SS'),PROTOCOLDATE =  to_date('" + pstrProtocolDate + "','mm-dd-yyyy HH24:MI:SS'), ");
                }
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                {
                    if (pstrstartdate == "")
                        strQuery.Append("STARTDATE = null,");
                    else
                        strQuery.Append("STARTDATE = convert(datetime,'" + pstrstartdate + "'),");
                    if (pstrcompletiondate == "")
                        strQuery.Append("PLANNEDCOMPLETIONDATE = null,");
                    else
                        strQuery.Append("PLANNEDCOMPLETIONDATE = convert(datetime,'" + pstrcompletiondate + "'),");
                    if (pstrProtocolDate == "")
                        strQuery.Append("PROTOCOLDATE = null,");
                    else
                        strQuery.Append("PROTOCOLDATE = convert(datetime,'" + pstrProtocolDate + "'),");
                }
                if (pstrpatient == "")
                    strQuery.Append("PLANNEDNOPATIENTS = null,");
                else
                    strQuery.Append("PLANNEDNOPATIENTS = " + pstrpatient + ",");
                if (pstrsites == "")
                    strQuery.Append("PLANNEDNOSITES = null,");
                else
                    strQuery.Append("PLANNEDNOSITES = " + pstrsites + ",");
                if (pstrPhaseNumber == "")
                    strQuery.Append("PHASENO = null,");
                else
                    strQuery.Append("PHASENO = " + pstrPhaseNumber + ",");
                strQuery.Append("PROTOCOLNO = '" + pstrprotocol + "',PROTOCOLVERNO = '" + pstrProtocolVer + "'");
                strQuery.Append("WHERE TRIALNAME = '" + pstrtrialname + "'");
                lintCount = objTrialDBHelper.ExecuteNonQuery(strQuery.ToString());
                lblnResult = true;
            }
            catch (Exception ExUpdateTrialProperties)
            {
                lblnResult = false;
                AccLogHandler.LogException(pstrtrialname, ExUpdateTrialProperties);
            }
            finally
            {
                objDBHelper = null;
                objTrialDBHelper = null;
            }
            return lblnResult;
        }
        #endregion UpdateTrialProperties

        #region GetAllClientList

        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetAllClientList
         Description : This method used to get client list
         Author : VENKATESAN.K
         Arguments : pstrAdditionalWhereCondition,pstrSortExpression,pintStartNum,pintEndNum,pstrpatient,intTotalRecords
         Returns : bool
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public DataTable GetAllClientList(string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable ldtblTrials = null;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                strQuery.Length = 0;
                strQuery.Append("SELECT CLIENTCODE ,CLIENTNAME,CONTACTPERSON ,LOGINID,STATUS,RANK FROM( ");
                strQuery.Append(" SELECT CLIENTCODE ,CLIENTNAME,CONTACTPERSON ,LOGINID,STATUS,ROW_NUMBER() OVER (ORDER BY " + pstrSortExpression + ") AS RANK FROM ( ");
                strQuery.Append(" SELECT CLIENTMASTER.CLIENTCODE ,CLIENTNAME,CONTACTPERSON ,LOGINID,STATUS,");
                strQuery.Append(" DENSE_Rank() over (Partition BY CLIENTMASTER.CLIENTCODE  ORDER BY USERTIMESTAMP ASC) AS RanNk FROM CLIENTMASTER");
                strQuery.Append(" INNER JOIN CTUSER ON CTUSER.CLIENTID = CLIENTMASTER.CLIENTID)R  WHERE RanNk=1)A ");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" " + pstrAdditionalWhereCondition);
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                intTotalRecords = ldtblTrials.Rows.Count;
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" AND RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                else
                strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By Rank ASC ");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                return ldtblTrials;
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException("CTMSADMIN", ExGetAllClientList);
            }
            return new DataTable();
        }
        #endregion GetAllClientList

        #region SaveClientMaster
        /*
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : SaveClientMaster
          Description : This method used to SAveClient Details
          Author : VENKATESAN.K
          Arguments : pstrclientname,pstrContactPerson,pstrusername,pstrpassword,pstrClientcode,logofilename,pstrmsg
          Returns : bool
          --------------------------------------------------------------------------------------------------------------------------------
          */
        public bool SaveClientMaster(string pstrclientname, string pstrContactPerson, string pstrusername, string pstrpassword, string pstrClientcode, string logofilename,
            string strClNameDuplicate,string strClCodeDuplicate, string pstrEmailID,string pstrMobileNo,ref string pstrmsg)
        {
            bool blnResult = true;
            strQuery.Length = 0;
            DBHelper objDBHelper = new DBHelper();
            IDbConnection ldconInsertClient = null;
            IDbTransaction ldtrInsertClient = null;
            CoreLibrary.Login objLogin = null;
            objLogin = new CoreLibrary.Login();
            string strClientID = string.Empty;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string UserSubTimeStamp = string.Empty;
            int lintValue = 0;
            int lintCTMenu = 0;
            int intResult = 0;
            try
            {
                ldconInsertClient = objDBHelper.GetConnObject();
                ldtrInsertClient = ldconInsertClient.BeginTransaction();
                strQuery.Append("SELECT COUNT(CLIENTNAME) FROM CLIENTMASTER WHERE UPPER(CLIENTNAME)=UPPER('" + pstrclientname + "')");
                int lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (lintCount > 0)
                {
                    blnResult = false;
                    pstrmsg = strClNameDuplicate;
                }

                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(CLIENTCODE) FROM CLIENTMASTER WHERE UPPER(CLIENTCODE)=UPPER('" + pstrClientcode + "')");
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (lintCount > 0)
                {
                    blnResult = false;
                    pstrmsg = strClCodeDuplicate;
                }

                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM CTTRIALS WHERE UPPER(TRIALNAME)=UPPER('" + pstrClientcode + "')");
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (lintCount > 0)
                {
                    blnResult = false;
                    pstrmsg = strClCodeDuplicate;
                }

                
                if (blnResult == true)
                {
                    strQuery.Length = 0;
                    if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                        UserSubTimeStamp = " to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ";

                    else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                        UserSubTimeStamp = " convert(datetime,'" + strUTCDateTime + "')";

                    if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    {
                        strQuery.Append("SELECT CLIENTMASTER_SEQ.NEXTVAL FROM DUAL");
                        lintValue = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));

                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO CLIENTMASTER(CLIENTID,CLIENTNAME,CLIENTCODE,CONTACTPERSON,STATUS,CLIENTTYPE,LOGONAME) VALUES ");
                        strQuery.Append("(" + lintValue + ",'" + pstrclientname + "' , '" + pstrClientcode + "','" + pstrContactPerson + "','Active','S','" + logofilename + "')");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertClient);
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    {
                        strQuery.Append("INSERT INTO CLIENTMASTER(CLIENTNAME,CLIENTCODE,CONTACTPERSON,STATUS,CLIENTTYPE,LOGONAME) VALUES ");
                        strQuery.Append("('" + pstrclientname + "' , '" + pstrClientcode + "','" + pstrContactPerson + "','Active','S','" + logofilename + "')");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertClient);
                    }

                    strQuery.Length = 0;
                    strQuery.Append("SELECT CLIENTID FROM CLIENTMASTER WHERE UPPER(CLIENTNAME)=UPPER('" + pstrclientname + "')");
                    strClientID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertClient));

                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CTUSER (LOGINID,USERTIMESTAMP,CLIENTID,PASSWORD,ISACTIVE,ISFIRSTLOGIN,LASTUPDATEDLOGINID,TIMEZONE,USERTYPE,ROLEID,FIRSTNAME,LASTNAME,LMSPASSSTATUS,EMAILID,HOMEPHONENO)VALUES");
                    strQuery.Append("( '" + pstrusername + "'," + UserSubTimeStamp + ",'" + strClientID + "','" + objLogin.GetEncryptedPassword("", pstrpassword) + "',1,1,'Admin','GMT','A',1,'System','Administrator',1,'"+pstrEmailID+"','"+pstrMobileNo+"')");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertClient);

                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CTUSERSITE (CLIENTID,LOGINID,SITEID,ASSIGNTYPE)VALUES");
                    strQuery.Append("(" + strClientID + ",'" + pstrusername + "','-10000','I')");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertClient);

                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CTROLE (ROLEID,CLIENTID,ROLETIMESTAMP,ROLENAME,ISDELETED,LASTUPDATEDLOGINID)");
                    strQuery.Append("(SELECT ROLEID,'" + strClientID + "',ROLETIMESTAMP,ROLENAME,ISDELETED,LASTUPDATEDLOGINID FROM CTROLE WHERE CLIENTID = 1)");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertClient);


                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CTROLERESOURCE (ROLEID,CLIENTID,PRIVILEGEID,PERMISSION)");
                    strQuery.Append("(SELECT ROLEID,'" + strClientID + "',PRIVILEGEID,PERMISSION FROM CTROLERESOURCE WHERE CLIENTID = 1)");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertClient);

                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CTSESSIONMANAGER(CLIENTID,KEYNAME,KEYVALUE) VALUES ('" + strClientID + "','InActiveLogOutTimeInMin','20')");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertClient);

                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CTRBAC (CLIENTID,KEYNAME,KEYVALUE) values('" + strClientID + "','NoOfFailedLoginAttempts','5')");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertClient);

                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CTRBAC (CLIENTID,KEYNAME,KEYVALUE) values('" + strClientID + "','PwdExpiryDays','60')");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertClient);

                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CTRBAC (CLIENTID,KEYNAME,KEYVALUE) values('" + strClientID + "','PwdExpiryWarningDays','15')");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertClient);

                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO USERPAGELAYOUT(LOGINID,RESOURCEID,RESOURCENAME,CLIENTID) VALUES ('" + pstrusername + "',1,'Calendar','" + strClientID + "')");                 
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertClient);

                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO USERPAGELAYOUT(LOGINID,RESOURCEID,RESOURCENAME,CLIENTID) VALUES ('" + pstrusername + "',2,'Mail','" + strClientID + "')");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertClient);

                    ldtrInsertClient.Commit();
                    blnResult = true;
                }

            }
            catch (Exception ExSaveClientMaster)
            {
                blnResult = false;
                if (ldtrInsertClient != null)
                    ldtrInsertClient.Rollback();
                AccLogHandler.LogException("CTMSADMIN", ExSaveClientMaster);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }

        #endregion SaveClientMaster

        #region UpdateClientMaster
        /*
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : UpdateClientMaster
          Description : This method used to Update Client Details
          Author : VENKATESAN.K
          Arguments : pstrclientname,pstrContactPerson,pstrusername,pstrpassword,pstrClientcode,logofilename,pstrmsg,intClientID,pstrstatus
          Returns : bool
          --------------------------------------------------------------------------------------------------------------------------------
          */
        public bool UpdateClientMaster(string pstrclientname, string pstrContactPerson, string pstrusername, string pstrpassword, string pstrClientcode, string logofilename, string pstrstatus, int intClientID, string strloginid, string strClNameDuplicate, string strClCodeDuplicate,string pstrEmail,string pstrMobileNo,ref string pstrmsg)
        {
            bool lblnResult = true;
            strQuery.Length = 0;
            CoreLibrary.Login objLogin = null;
            objLogin = new CoreLibrary.Login();
            int lintExeucteResult = 0;
            int lintCount = 0;
            IDbConnection dconUpdateClient = null;
            IDbTransaction dtrUpdateClient = null;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                dconUpdateClient = objDBHelper.GetConnObject();
                dtrUpdateClient = dconUpdateClient.BeginTransaction();
                if (pstrclientname != "")
                {
                    strQuery.Append("SELECT COUNT(CLIENTNAME) FROM CLIENTMASTER WHERE UPPER(CLIENTNAME)=UPPER('" + pstrclientname + "')");
                    lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    if (lintCount > 0)
                    {
                        lblnResult = false;
                        pstrmsg = strClNameDuplicate;
                    }
                }
                if (pstrClientcode != "")
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(CLIENTCODE) FROM CLIENTMASTER WHERE UPPER(CLIENTCODE)=UPPER('" + pstrClientcode + "')");
                    lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    if (lintCount > 0)
                    {
                        lblnResult = false;
                        pstrmsg = strClCodeDuplicate;
                    }
                }

                strQuery.Length = 0;
                strQuery.Append("UPDATE CTUSER SET EMAILID ='" + pstrEmail + "',HOMEPHONENO='" + pstrMobileNo + "' WHERE CLIENTID = '" + intClientID + "' AND LOGINID = '" + pstrusername + "'");
                lintExeucteResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateClient));               

                if (pstrpassword != "")
                {
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE CTUSER SET PASSWORD ='" + objLogin.GetEncryptedPassword("", pstrpassword) + "' WHERE CLIENTID = '" + intClientID + "' AND LOGINID = '" + pstrusername + "'");
                    lintExeucteResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateClient));
                }
                if (lblnResult == true)
                {
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE CLIENTMASTER SET STATUS = '" + pstrstatus + "'");
                    if (pstrclientname != "")
                    {
                        strQuery.Append(", CLIENTNAME = '" + pstrclientname + "'");
                    }
                    strQuery.Append(", CONTACTPERSON = '" + pstrContactPerson + "'");
                    if (pstrClientcode != "")
                    {
                        strQuery.Append(", CLIENTCODE = '" + pstrClientcode + "'");
                    }
                    if (logofilename != "")
                    {
                        strQuery.Append(", LOGONAME = '" + logofilename + "'");
                    }
                    strQuery.Append(" WHERE CLIENTID = '" + intClientID + "'");
                    lintExeucteResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateClient));
                    dtrUpdateClient.Commit();
                }
                return lblnResult;
            }

            catch (Exception ExUpdateClientMaster)
            {
                lblnResult = false;
                if (dtrUpdateClient != null)
                    dtrUpdateClient.Rollback();
                AccLogHandler.LogException(Convert.ToString(intClientID), ExUpdateClientMaster);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return lblnResult;
        }

        #endregion UpdateClientMaster

        #region GetClientInfo
        /*
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : GetClientInfo
          Description : This method used to get client details
          Author : VENKATESAN.K
          Arguments : pstClientName
          Returns : DataTable
          --------------------------------------------------------------------------------------------------------------------------------
          */
        public DataTable GetClientInfo(string pstClientName)
        {
            DataTable ldtbClient = null;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strQuery.Length = 0;
                strQuery.Append(" SELECT CLIENTNAME,CLIENTMASTER.CLIENTCODE ,CONTACTPERSON ,LOGINID,STATUS,LOGONAME,CTUSER.EMAILID,CTUSER.HOMEPHONENO FROM CLIENTMASTER INNER JOIN CTUSER ON CTUSER.CLIENTID = CLIENTMASTER.CLIENTID");
                strQuery.Append(" WHERE CLIENTNAME = '" + pstClientName + "' ORDER BY USERTIMESTAMP ASC");
                ldtbClient = objDBHelper.FillDataTable(strQuery.ToString());
                return ldtbClient;
            }
            catch (Exception ExGetClientInfo)
            {
                AccLogHandler.LogException("CTMSADMIN", ExGetClientInfo);
            }
            return new DataTable();
        }

        #endregion GetClientInfo

        #region SaveUserPageLayoutForMobile
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : SaveUserPageLayoutForMobile
        Description   : Method is used to update the save user page layout 
        Author        : Bhavya D
        Arguments     : pstrClientID, pstrLoginID, pstrLanguage, pstrSecretQues1ID, pstrSecretQues2ID, pstrSecretAns1, pstrSecretAns2, strSelectedTimeZone
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        public bool SaveUserPageLayoutForMobile(string pstrClientID, string pstrLoginID, string pstrLanguage, string pstrSecretQues1ID, string pstrSecretQues2ID, string pstrSecretAns1, string pstrSecretAns2, string strSelectedTimeZone)
        {
            DBHelper objDBHelper = null;
            IDbConnection dconPreferences = null;
            IDbTransaction dtrPreferences = null;
            EventNotifier objEventNotifier = null;
            string strUTCDateTime = null;
            string strSQL = string.Empty;
            string strMessage = string.Empty;
            string strResourceDesc = string.Empty;
            int intExecuteResult = 0;
            GlobalizationManager objGlobalization = new GlobalizationManager();
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper();
                dconPreferences = objDBHelper.GetConnObject();
                dtrPreferences = dconPreferences.BeginTransaction();
                objEventNotifier = new EventNotifier();
                // Update Secret Question and Answer
                if(pstrSecretAns1 !=string.Empty &&  pstrSecretAns2 !=string.Empty)
                strSQL = "UPDATE CTUSER SET SEQQTNID = '" + pstrSecretQues1ID + "',SEQQTNID2 ='" + pstrSecretQues2ID + "', SEQANS = '" + pstrSecretAns1 + "',SEQANS2='" + pstrSecretAns2 + "', TIMEZONE = '" + strSelectedTimeZone + "' WHERE LOGINID = '" + pstrLoginID + "' AND CLIENTID=" + pstrClientID + "";
                else if (pstrSecretAns1 != string.Empty)
                    strSQL = "UPDATE CTUSER SET SEQQTNID = '" + pstrSecretQues1ID + "',SEQQTNID2 ='" + pstrSecretQues2ID + "', SEQANS = '" + pstrSecretAns1 + "', TIMEZONE = '" + strSelectedTimeZone + "' WHERE LOGINID = '" + pstrLoginID + "' AND CLIENTID=" + pstrClientID + "";
                else if (pstrSecretAns2 != string.Empty)
                    strSQL = "UPDATE CTUSER SET SEQQTNID = '" + pstrSecretQues1ID + "',SEQQTNID2 ='" + pstrSecretQues2ID + "', SEQANS2='" + pstrSecretAns2 + "', TIMEZONE = '" + strSelectedTimeZone + "' WHERE LOGINID = '" + pstrLoginID + "' AND CLIENTID=" + pstrClientID + "";
                else
                 strSQL = "UPDATE CTUSER SET SEQQTNID = '" + pstrSecretQues1ID + "',SEQQTNID2 ='" + pstrSecretQues2ID + "', TIMEZONE = '" + strSelectedTimeZone + "' WHERE LOGINID = '" + pstrLoginID + "' AND CLIENTID=" + pstrClientID + "";

                intExecuteResult = objDBHelper.ExecuteNonQuery(strSQL, dtrPreferences);
                dtrPreferences.Commit();
                return true;
            }
            catch (Exception exSaveUserPageLayoutForMobile)
            {
                dtrPreferences.Rollback();
                strMessage = objGlobalization.GetResourceLabel(pstrLanguage, "RES_AUDIT_FAILEDTOMODIFYUSERSETTINGS", ref strResourceDesc);
                objEventNotifier.LogNonCRFMessage(pstrClientID, "Groupware", "F", pstrLoginID, strUTCDateTime, "MODIFY", "", strMessage, QueueName.AuditLogQueue);
                AccLogHandler.LogException(pstrClientID, exSaveUserPageLayoutForMobile);
                return false;
            }
        }
        #endregion

        #region UpdateBackupTrialJob
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateBackupTrialJob
        Description : This method used to update trial status
        Author : Prakash Natarajan
        Arguments : pstrFreqDate,pstrFreqWeek,pstrBackupPath,pstrFreqDays,pstrStatus,pstrJobID
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateBackupTrialJob(string pstrFreqDate, string pstrFreqWeek,string pstrBackupPath, string pstrFreqDays,string pstrStatus, string pstrJobID,string pstrtzdiff,ref string pstrErrorMsg)
        {
            int lintResult = 0;                                
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            DateTime ldteFreqDate = System.DateTime.Now;      
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();           
            string lstrFreqDate = string.Empty;
            bool lblnResult = false;
            double ldbltzdiff = Convert.ToDouble(pstrtzdiff);
            try
            {
                ldteFreqDate = Convert.ToDateTime(pstrFreqDate).AddMinutes(-(ldbltzdiff) * 60);
                lstrFreqDate = String.Format("{0:MM/dd/yyyy HH:mm:ss}", ldteFreqDate);
                objDBHelper = new DBHelper();
                lstrQuery.Length = 0;
                lstrQuery.Append("UPDATE CTTRIALBACKUP SET ");
                lstrQuery.Append("FREQUENCYDATE = '" + lstrFreqDate + "',");
                lstrQuery.Append("FREQUENCYTYPE = '" + pstrFreqWeek + "',");
                lstrQuery.Append("BACKUPPATH = '" + pstrBackupPath + "',");
                lstrQuery.Append("FREQUENCYMONTH = '" + pstrFreqDays + "',");
                lstrQuery.Append("BACKUPSTATUS = '" + pstrStatus + "',");
                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    lstrQuery.Append(" LASTUPDATEDON = to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    lstrQuery.Append("LASTUPDATEDON= convert(datetime,'" + lstrUTCDateTime + "')");
                lstrQuery.Append("WHERE JOBID = " + pstrJobID + " ");
                lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString());
                if (lintResult > 0)
                    lblnResult = true;
            }
            catch (Exception exUpdateBackupTrialJob)
            {
                lblnResult = false;
                AccLogHandler.LogException("CTADMIN", exUpdateBackupTrialJob);
                pstrErrorMsg = exUpdateBackupTrialJob.Message;
            }
            return lblnResult;
        }

        #endregion UpdateTrialStatus

        #region CreateBackupTrialJob
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CreateBackupTrialJob
        Description : This method used to update trial status
        Author : Prakash Natarajan
        Arguments : pstrFreqDate,pstrFreqWeek,pstrBackupPath,pstrFreqDays,pstrStatus,pstrJobID
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool CreateBackupTrialJob(string pstrJobName, string pstrJobDesc, string pstrTrialID, string pstrFreq, string pstrFreqDate, string pstrFreqWeek,
                                           string pstrFreqDays, string pstrBackupPath, string pstrLoginID, string pstrStatus, string pstrtzdiff,ref string pstrErrorMsg)
        {
            int lintResult = 0;                  
            DBHelper objDBHelper = null;
            StringBuilder lstrQuery = new StringBuilder();
            DateTime ldteFreqDate = System.DateTime.Now;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrFreqDate = string.Empty;
            bool lblnResult = false;
            double ldbltzdiff = Convert.ToDouble(pstrtzdiff);
            try
            {
                if (pstrFreqDate != string.Empty)
                {
                    ldteFreqDate = Convert.ToDateTime(pstrFreqDate).AddMinutes(-(ldbltzdiff) * 60);
                    lstrFreqDate = String.Format("{0:MM/dd/yyyy HH:mm:ss}", ldteFreqDate);
                }
                if (pstrFreq == "D")
                    lstrFreqDate = String.Format("{0:MM/dd/yyyy HH:mm:ss}", ldteFreqDate);
                objDBHelper = new DBHelper();
                lstrQuery.Length = 0;
                lstrQuery.Append("INSERT INTO CTTRIALBACKUP(JOBNAME ,JOBDESCRIPTION,TRIALID,FREQUENCY,FREQUENCYDATE ,FREQUENCYTYPE,FREQUENCYMONTH ,");
                lstrQuery.Append(" BACKUPPATH,LOGINID,BACKUPSTATUS,DATEOFCREATION) VALUES (");
                lstrQuery.Append(" '" + pstrJobName + "', ");
                lstrQuery.Append(" '" + pstrJobDesc + "', ");
                lstrQuery.Append("  " + pstrTrialID + ", ");
                lstrQuery.Append(" '" + pstrFreq + "', ");
                lstrQuery.Append(" '" + lstrFreqDate + "', ");
                lstrQuery.Append(" '" + pstrFreqWeek + "', ");
                lstrQuery.Append(" '" + pstrFreqDays + "', ");
                lstrQuery.Append(" '" + pstrBackupPath + "',");
                lstrQuery.Append(" '" + pstrLoginID + "',");
                lstrQuery.Append(" '" + pstrStatus + "',");
                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    lstrQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    lstrQuery.Append("convert(datetime,'" + lstrUTCDateTime + "'))");
                lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString());
                if (lintResult > 0)
                    lblnResult = true;
            }
            catch (Exception exCreateBackupTrialJob)
            {
                lblnResult = false;
                AccLogHandler.LogException("CTADMIN", exCreateBackupTrialJob);
                pstrErrorMsg = exCreateBackupTrialJob.Message;
            }
            return lblnResult;
        }
        #endregion UpdateTrialStatus

        #region GetTrialSiteCount
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetTrialSiteCount
        Description : This method used to get the count of sites allocated with trial
        Author : PRAKASH NATARAJAN
        Arguments : dtblSites
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public int GetTrialSiteCount(string pstrTrialName)
        {
            int lintCount = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar("SELECT COUNT(*) FROM CTTRIALSITES INNER JOIN CTTRIALS ON CTTRIALSITES.TRIALID=CTTRIALS.TRIALID WHERE TRIALNAME= '" + pstrTrialName + "'"));
            }
            catch (Exception)
            {
                throw;
            }
            return lintCount;
        }
        #endregion GetTrialSiteCount
    }
}
