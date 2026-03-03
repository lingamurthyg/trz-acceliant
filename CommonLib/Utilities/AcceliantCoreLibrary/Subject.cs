/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subject
File Name : Subject.cs
Type : Subject Interface 
Description : This class is used to display all common methods
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 12-Feb-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.EventHandler;
using System.IO;

namespace Acceliant.CoreLibrary
{
    public class Subject
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetAuditList
       Description : This method used to get the audit list
       Author : SARANYADEVI G
       Arguments : pstrTrialName, pstrLoginId,pstrCRFObjectID, pstrActualWhere, pstrSortExpression, pintStartNum, pintEndNum
       Returns : DataTable, intTotalCount
       --------------------------------------------------------------------------------------------------------------------------------
       */

        public DataTable GetAuditList(string pstrTrialName, string pstrLoginID, double pdbltzdiff, string pstrCRFObjectID, string pstrActualWhere, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalCount)
        {
            string strSQL = string.Empty;
            DataTable dtblSubjectList = new DataTable();
            DBHelper objDBHelper = null;
            string strSQL1 = string.Empty;
            try
            {
                strSQL = "";
                strSQL = "SELECT FIRSTNAME, LASTNAME,LOGINID,TIMESTAMP,CRFOBJECTID,VISITID,SECTIONID,FIELDID,DEVICETYPE,VERSIONID,VISITNAME,SECTIONLABEL,";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = strSQL + "CASE FIELDNAME WHEN 'ROW:' THEN '' ELSE FIELDNAME END AS FIELDNAME,";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = strSQL + "FIELDNAME,";
                strSQL = strSQL + "  OLDVALUE,VALUE,DESCRIPTION,COMMENTS,MR_ROWID, RANK FROM ( ";
                strSQL = strSQL + " SELECT FIRSTNAME, LASTNAME,LOGINID,TIMESTAMP,CRFOBJECTID,VISITID,SECTIONID,FIELDID,DEVICETYPE,VERSIONID,VISITNAME,SECTIONLABEL,FIELDNAME,OLDVALUE,VALUE,DESCRIPTION,COMMENTS,MR_ROWID, ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + " ) AS RANK FROM ( ";
                strSQL = strSQL + " SELECT  CTUSER.FIRSTNAME, CTUSER.LASTNAME,CRFAUDITTRAILS.LOGINID, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = strSQL + " TO_CHAR(TIMESTAMP+(" + pdbltzdiff.ToString() + "/24),'dd-Mon-yyyy hh24:mi:ss') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = strSQL + "Replace(CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff.ToString() + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff.ToString() + "*60),TIMESTAMP),108) ";
                strSQL = strSQL + " AS TIMESTAMP, CRFAUDITTRAILS.TIMESTAMP AS CRFTIMESTAMP,CRFAUDITTRAILS.DEVICETYPE, CRFAUDITTRAILS.VERSIONID, CRFAUDITTRAILS.CRFOBJECTID,CRFAUDITTRAILS.VISITID, ";
                strSQL = strSQL + " ALLVISITLIST.VISITNAME, CRFAUDITTRAILS.SECTIONID,";
                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = strSQL + " CASE WHEN ALLFIELDLIST.FIELDID >700 THEN ALLSECTIONLIST.SECTIONLABEL + '_Header' ELSE ALLSECTIONLIST.SECTIONLABEL END AS SECTIONLABEL,";
                    strSQL = strSQL + "CASE ISNULL(ALLFIELDLIST.FIELDNAME,' ') WHEN ' ' THEN 'ROW'+ CAST(CRFAUDITTRAILS.MR_ROWID as varchar) +':' + ISNULL(ALLMRTABLECOLUMNDETAILS.COLUMNNAME,'') ELSE ALLFIELDLIST.FIELDNAME END AS FIELDNAME, ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = strSQL + " CASE WHEN ALLFIELDLIST.FIELDID >700 THEN ALLSECTIONLIST.SECTIONLABEL || '_Header' ELSE ALLSECTIONLIST.SECTIONLABEL END AS SECTIONLABEL,";
                    strSQL = strSQL + " CASE NVL(ALLFIELDLIST.FIELDNAME,' ') WHEN ' ' THEN 'ROW'|| TO_CHAR(CRFAUDITTRAILS.MR_ROWID) || ':' || ALLMRTABLECOLUMNDETAILS.COLUMNNAME ELSE ALLFIELDLIST.FIELDNAME END AS FIELDNAME, ";
                } 
                strSQL = strSQL + " CRFAUDITTRAILS.FIELDID,CRFAUDITTRAILS.OLDVALUE,CRFAUDITTRAILS.VALUE,CRFAUDITTRAILS.DESCRIPTION,CRFAUDITTRAILS.COMMENTS,";
                strSQL = strSQL + " CRFAUDITTRAILS.MR_ROWID FROM CTUSER INNER JOIN CRFAUDITTRAILS ON ";
                strSQL = strSQL + " CTUSER.LOGINID =  CRFAUDITTRAILS.LOGINID LEFT OUTER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = CRFAUDITTRAILS.VISITID AND ALLVISITLIST.VERSIONID = CRFAUDITTRAILS.VERSIONID ";
                strSQL = strSQL + " LEFT OUTER JOIN ALLSECTIONLIST ON ALLSECTIONLIST.SECTIONID = CRFAUDITTRAILS.SECTIONID AND ALLSECTIONLIST.VERSIONID = CRFAUDITTRAILS.VERSIONID ";
                strSQL = strSQL + " LEFT OUTER JOIN ALLFIELDLIST ON ALLFIELDLIST.FIELDID = CRFAUDITTRAILS.FIELDID AND ";
                strSQL = strSQL + " CASE WHEN ALLFIELDLIST.FIELDID <=700 AND ALLFIELDLIST.SECTIONID = CRFAUDITTRAILS.SECTIONID THEN 1 ";
                strSQL = strSQL + " WHEN ALLFIELDLIST.FIELDID >700 AND CRFAUDITTRAILS.SECTIONID = CRFAUDITTRAILS.SECTIONID THEN 1 ELSE 0  END =1 AND ALLFIELDLIST.VERSIONID = CRFAUDITTRAILS.VERSIONID ";
                strSQL = strSQL + " LEFT OUTER JOIN ALLMRTABLEDETAILS ON ALLMRTABLEDETAILS.SECTIONID = CRFAUDITTRAILS.SECTIONID AND ALLMRTABLEDETAILS.VERSIONID = CRFAUDITTRAILS.VERSIONID";
                strSQL = strSQL + " LEFT OUTER JOIN  ALLMRTABLECOLUMNDETAILS ON ALLMRTABLECOLUMNDETAILS.COLUMNID = CRFAUDITTRAILS.FIELDID AND ALLMRTABLECOLUMNDETAILS.TABLEID = ALLMRTABLEDETAILS.TABLEID  AND ALLMRTABLEDETAILS.VERSIONID = ALLMRTABLEDETAILS.VERSIONID";
                strSQL = strSQL + " WHERE CRFAUDITTRAILS.CRFOBJECTID='" + pstrCRFObjectID + "'";

                strSQL = strSQL + " UNION ";
                strSQL = strSQL + " SELECT  EPRO_CTUSER.FIRSTNAME, EPRO_CTUSER.LASTNAME,CRFAUDITTRAILS.LOGINID, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = strSQL + " TO_CHAR(TIMESTAMP+(" + pdbltzdiff.ToString() + "/24),'dd-Mon-yyyy hh24:mi:ss') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = strSQL + "Replace(CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff.ToString() + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff.ToString() + "*60),TIMESTAMP),108) ";

                strSQL = strSQL + " AS TIMESTAMP, CRFAUDITTRAILS.TIMESTAMP AS CRFTIMESTAMP,CRFAUDITTRAILS.DEVICETYPE, CRFAUDITTRAILS.VERSIONID, CRFAUDITTRAILS.CRFOBJECTID,CRFAUDITTRAILS.VISITID, ";
                strSQL = strSQL + " ALLVISITLIST.VISITNAME, CRFAUDITTRAILS.SECTIONID,";
                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = strSQL + " CASE WHEN ALLFIELDLIST.FIELDID >700 THEN ALLSECTIONLIST.SECTIONLABEL + '_Header' ELSE ALLSECTIONLIST.SECTIONLABEL END AS SECTIONLABEL,";
                    strSQL = strSQL + "CASE ISNULL(ALLFIELDLIST.FIELDNAME,' ') WHEN ' ' THEN 'ROW'+ CAST(CRFAUDITTRAILS.MR_ROWID as varchar) +':' + ISNULL(ALLMRTABLECOLUMNDETAILS.COLUMNNAME,'') ELSE ALLFIELDLIST.FIELDNAME END AS FIELDNAME, ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = strSQL + " CASE WHEN ALLFIELDLIST.FIELDID >700 THEN ALLSECTIONLIST.SECTIONLABEL || '_Header' ELSE ALLSECTIONLIST.SECTIONLABEL END AS SECTIONLABEL,";
                    strSQL = strSQL + " CASE NVL(ALLFIELDLIST.FIELDNAME,' ') WHEN ' ' THEN 'ROW'|| TO_CHAR(CRFAUDITTRAILS.MR_ROWID) || ':' || ALLMRTABLECOLUMNDETAILS.COLUMNNAME ELSE ALLFIELDLIST.FIELDNAME END AS FIELDNAME, ";
                }   

                strSQL = strSQL + " CRFAUDITTRAILS.FIELDID,CRFAUDITTRAILS.OLDVALUE,CRFAUDITTRAILS.VALUE,CRFAUDITTRAILS.DESCRIPTION,CRFAUDITTRAILS.COMMENTS,";
                strSQL = strSQL + " CRFAUDITTRAILS.MR_ROWID FROM EPRO_CTUSER INNER JOIN CRFAUDITTRAILS ON ";
                strSQL = strSQL + " EPRO_CTUSER.LOGINID =  CRFAUDITTRAILS.LOGINID LEFT OUTER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = CRFAUDITTRAILS.VISITID AND ALLVISITLIST.VERSIONID = CRFAUDITTRAILS.VERSIONID ";
                strSQL = strSQL + " LEFT OUTER JOIN ALLSECTIONLIST ON ALLSECTIONLIST.SECTIONID = CRFAUDITTRAILS.SECTIONID AND ALLSECTIONLIST.VERSIONID = CRFAUDITTRAILS.VERSIONID ";
                strSQL = strSQL + " LEFT OUTER JOIN ALLFIELDLIST ON ALLFIELDLIST.FIELDID = CRFAUDITTRAILS.FIELDID AND ";
                strSQL = strSQL + " CASE WHEN ALLFIELDLIST.FIELDID <=700 AND ALLFIELDLIST.SECTIONID = CRFAUDITTRAILS.SECTIONID THEN 1 ";
                strSQL = strSQL + " WHEN ALLFIELDLIST.FIELDID >700 AND CRFAUDITTRAILS.SECTIONID = CRFAUDITTRAILS.SECTIONID THEN 1 ELSE 0  END =1 AND ALLFIELDLIST.VERSIONID = CRFAUDITTRAILS.VERSIONID ";
                strSQL = strSQL + " LEFT OUTER JOIN ALLMRTABLEDETAILS ON ALLMRTABLEDETAILS.SECTIONID = CRFAUDITTRAILS.SECTIONID AND ALLMRTABLEDETAILS.VERSIONID = CRFAUDITTRAILS.VERSIONID";
                strSQL = strSQL + " LEFT OUTER JOIN  ALLMRTABLECOLUMNDETAILS ON ALLMRTABLECOLUMNDETAILS.COLUMNID = CRFAUDITTRAILS.FIELDID AND ALLMRTABLECOLUMNDETAILS.TABLEID = ALLMRTABLEDETAILS.TABLEID  AND ALLMRTABLEDETAILS.VERSIONID = ALLMRTABLEDETAILS.VERSIONID";
                strSQL = strSQL + " WHERE CRFAUDITTRAILS.CRFOBJECTID='" + pstrCRFObjectID + "'";
                strSQL = strSQL + " )SUBJECTTABLE ";
                if (pstrActualWhere.Length > 0)
                {
                    strSQL = strSQL + " WHERE 1 = 1 " + pstrActualWhere;
                }
                strSQL = strSQL + " ) A ";
                objDBHelper = new DBHelper(pstrTrialName);
                dtblSubjectList = objDBHelper.FillDataTable(strSQL, "SubjectList");
                intTotalCount = dtblSubjectList.Rows.Count;

                dtblSubjectList = null;
                strSQL1 = strSQL + "WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum + "  ORDER BY RANK ASC";
                dtblSubjectList = objDBHelper.FillDataTable(strSQL1, "SubjectList");

            }
            catch (Exception ExGetAuditList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetAuditList);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return dtblSubjectList;
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPopUpSubjectList
        Description : To List subjects for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords, pstrFromPage
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetPopUpSubjectList(string pstrTrialName, string pstrAdditionalWhereCondition, int pintStartNum, int pintEndNum, ref int intTotalRecords, string pstrFromPage, string pstrLoginId)
        {
            DataTable dtblSubject = new DataTable();
            string strSelectQuery = string.Empty;
            string lstrSiteIds = string.Empty;
            string strSelectQueryCount = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            User objUser = new User();
            try
            {
                if (pstrFromPage == "GLOBAPUPDATE")
                {
                    strSelectQuery = "SELECT CRFOBJECTID, SUBJECTID, SITEIDENTIFIER, RANK FROM ";
                    strSelectQuery += "(SELECT DISTINCT CRFDATA.CRFOBJECTID, CRFDATA.SUBJECTID, SITE.SITEIDENTIFIER, CRFDATA.CURRVERSIONID, CRFDATA.SITEID, ";
                    strSelectQuery += " ROW_NUMBER() OVER(ORDER BY SUBJECTID ASC) AS RANK FROM CRFDATA, CRFVISITSECTIONS B, SITE ";
                    strSelectQuery += " WHERE CRFDATA.LOCKSTATUS <> 'L' AND CRFDATA.STATUS NOT IN ('T','H') ";
                    strSelectQuery += " AND B.STATUS IN ('I','C') AND B.ESIGSTATUS <> 'SD' AND B.LOCKSTATUS <> 'L' AND CRFDATA.CRFOBJECTID = B.CRFOBJECTID ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery += " AND NVL(CRFDATA.ESIGSTATUS,' ') <> 'SD' ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery += " AND ISNULL(CRFDATA.ESIGSTATUS,' ') <> 'SD' ";
                    strSelectQuery += " AND SITE.SITEID = CRFDATA.SITEID ";
                    if (pstrAdditionalWhereCondition.Length > 0)
                        strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                    strSelectQuery = strSelectQuery + " ) A ";
                }
                else
                {
                    lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrLoginId);
                    strSelectQuery = "SELECT CRFOBJECTID, SUBJECTID, SITEIDENTIFIER, RANK FROM ";
                    strSelectQuery = strSelectQuery + "(SELECT CRFOBJECTID, CASE ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = strSelectQuery + "NVL(SUBJECTID,' ') ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = strSelectQuery + "ISNULL(SUBJECTID,' ') ";
                    strSelectQuery = strSelectQuery + "WHEN ' ' THEN SCREENINGID ELSE SUBJECTID END AS SUBJECTID, ";
                    strSelectQuery = strSelectQuery + "SITE.SITEIDENTIFIER, ROW_NUMBER() OVER(ORDER BY SUBJECTID ASC) AS RANK  FROM CRFDATA ";
                    strSelectQuery = strSelectQuery + "INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ";
                    strSelectQuery = strSelectQuery + "AND SITE.STATUS = 'A' ";
                 //   strSelectQuery = strSelectQuery + "AND SITE.SITETYPE = 'E' ";
                    if (lstrSiteIds != "-10000")
                        strSelectQuery = strSelectQuery + "AND SITE.SITEID IN (" + lstrSiteIds + ") ";
                    if (pstrAdditionalWhereCondition.Length > 0)
                        strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                    strSelectQuery = strSelectQuery + " ) A ";
                }
                strSelectQueryCount = strSelectQuery;
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " ORDER BY RANK ASC ";
                dtblSubject = objDBHelper.FillDataTable(strSelectQueryCount);
                intTotalRecords = dtblSubject.Rows.Count;
                dtblSubject.Clear();
                dtblSubject = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
                objDBHelper = null;
            }
            return dtblSubject;
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetSubjectList
       Description : This method used to get the subject list
       Author : SARANYADEVI G
       Arguments : pstrTrialName, pstrLoginId,pstrCRFObjectID, pstrActualWhere, pstrSortExpression, pintStartNum, pintEndNum
       Returns : DataTable, intTotalCount
       --------------------------------------------------------------------------------------------------------------------------------
       */

        public DataTable GetSubjectList(string pstrTrialName, string pstrLoginID, string pstrSubjectIDs, string pstrActualWhere, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalCount)
        {
            string strSQL = string.Empty;
            string lstrCountQuery = string.Empty;
            DataTable dtblSubjectList = new DataTable();
            DBHelper objDBHelper = null;
            string lstrSiteIds = string.Empty;
            try
            {
                User objUser = new User();
                objDBHelper = new DBHelper(pstrTrialName);
                lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrLoginID);
                String strcondition = "";
                strSQL = "";
                strSQL = "SELECT DISTINCT CRFOBJECTID, SITEIDENTIFIER, INVNAME, SITETYPE, SITESTATUS, A.SITEID, SUBJECTID, SCREENINGID,";
                strSQL = strSQL + "SUBJECTINITIALS, STATUS, SUBSTATUS, A.VERSIONID, A.CURRVERSIONID, EDATE, QUERYSTATUS, LOCKSTATUS, FREEZESTATUS, SUBQUERYSTATUS, ";
                strSQL = strSQL + "DELETEDSTATUS, CODINGSTATUS, (SELECT COUNT(*) FROM FORMNOTES FN WHERE FN.CRFOBJECTID = A.CRFOBJECTID) HASNOTES,";
                strSQL = strSQL + "(SELECT COUNT(*) FROM FORMATTACHMENTS FA WHERE FA.CRFOBJECTID = A.CRFOBJECTID) HASATTACHMENTS, RANK FROM ";
                strSQL = strSQL + "(SELECT DISTINCT A.CRFOBJECTID, B.SITEIDENTIFIER, B.INVNAME, B.SITETYPE, B.STATUS AS SITESTATUS, A.SITEID, A.SUBJECTID, A.SCREENINGID, ";


                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    //strSQL = strSQL + "A.SUBJECTINITIALS, A.STATUS, Getsubjectstatus(A.CRFOBJECTID) AS SUBSTATUS, A.VERSIONID,";
                    strSQL = strSQL + "A.SUBJECTINITIALS, A.STATUS, SUBJECTSTATUS AS SUBSTATUS, A.VERSIONID, A.CURRVERSIONID,";
                    strSQL = strSQL + " TO_CHAR(A.ENROLLMENTDATE,'dd-Mon-yyyy')EDATE,";
                    strSQL = strSQL + " QUERYSTATUSUPDATE(CRFOBJECTID) AS QUERYSTATUS,A.LOCKSTATUS, A.FREEZESTATUS, ";
                    strSQL = strSQL + " GETSUBJECTQUERYSTATUS(CRFOBJECTID) AS SUBQUERYSTATUS, ";
                    strSQL = strSQL + " GETSUBJECTDELETEDSTATUS(CRFOBJECTID) AS DELETEDSTATUS,";
                    strSQL = strSQL + " GETCODINGSTATUS(CRFOBJECTID) AS CODINGSTATUS,";
                    //strSQL = strSQL + " ROW_NUMBER() OVER(ORDER BY A.CRFOBJECTID ASC) AS RANK ";
                    if (pstrSortExpression.Contains("ENROLLMENTDATE"))
                    {
                        strcondition = pstrSortExpression.Substring(pstrSortExpression.Length - 4);
                        strSQL = strSQL + "ROW_NUMBER() OVER(ORDER BY  TO_CHAR(A.ENROLLMENTDATE,'dd-Mon-yyyy') " + strcondition + ") AS RANK ";
                    }
                    else if (pstrSortExpression.Contains("QUERYSTATUS"))
                    {
                        strcondition = pstrSortExpression.Substring(pstrSortExpression.Length - 4);
                        strSQL = strSQL + "ROW_NUMBER() OVER(ORDER BY   QUERYSTATUSUPDATE(CRFOBJECTID) " + strcondition + ") AS RANK";
                    }
                    else
                    {                     
                        strSQL = strSQL + "ROW_NUMBER() OVER (ORDER BY " + pstrSortExpression + ") AS RANK ";
                    }
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    //strSQL = strSQL + "A.SUBJECTINITIALS, A.STATUS, DBO.Getsubjectstatus(A.CRFOBJECTID) AS SUBSTATUS, A.VERSIONID,";
                    strSQL = strSQL + "A.SUBJECTINITIALS, A.STATUS, SUBJECTSTATUS AS SUBSTATUS, A.VERSIONID, A.CURRVERSIONID,";
                    strSQL = strSQL + "Replace(CONVERT(varchar, A.ENROLLMENTDATE,106),' ','-') EDATE, ";
                    strSQL = strSQL + "dbo.QUERYSTATUSUPDATE(CRFOBJECTID) AS QUERYSTATUS, A.LOCKSTATUS, A.FREEZESTATUS, dbo.GETSUBJECTQUERYSTATUS(CRFOBJECTID) AS SUBQUERYSTATUS,  ";
                    strSQL = strSQL + "dbo.GETSUBJECTDELETEDSTATUS(CRFOBJECTID) AS DELETEDSTATUS, ";
                    strSQL = strSQL + "dbo.GETCODINGSTATUS(CRFOBJECTID) AS CODINGSTATUS,";
                    //strSQL = strSQL + "ROW_NUMBER() OVER (ORDER BY A.CRFOBJECTID ASC) AS RANK ";
                    if (pstrSortExpression.Contains("QUERYSTATUS"))
                    {
                        strcondition = pstrSortExpression.Substring(pstrSortExpression.Length - 4);
                        strSQL = strSQL + "ROW_NUMBER() OVER(ORDER BY dbo.QUERYSTATUSUPDATE(CRFOBJECTID)" + strcondition + ") AS RANK";
                    }
                    else
                    {
                        strSQL = strSQL + "ROW_NUMBER() OVER (ORDER BY " + pstrSortExpression + ") AS RANK ";
                    }
                }

               
                strSQL = strSQL + " FROM CRFDATA A, SITE B WHERE A.SITEID = B.SITEID ";

                lstrCountQuery = "SELECT COUNT(*) AS SUBJECTCOUNT FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID WHERE 1 = 1 ";

                if (pstrSubjectIDs == "")
                {
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + pstrActualWhere;
                        lstrCountQuery = lstrCountQuery + pstrActualWhere;
                    }

                    if (lstrSiteIds != "-10000")
                    {
                        strSQL = strSQL + " AND A.SITEID IN(" + lstrSiteIds + ") ";
                        lstrCountQuery = lstrCountQuery + " AND CRFDATA.SITEID IN(" + lstrSiteIds + ") ";
                    }
                }
                else
                {
                    if (lstrSiteIds != "-10000")
                    {
                        strSQL = strSQL + " AND A.CRFOBJECTID IN(" + lstrSiteIds + ") ";
                        lstrCountQuery = lstrCountQuery + " AND CRFDATA.CRFOBJECTID IN(" + lstrSiteIds + ") ";
                    }
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + pstrActualWhere + "S.SITEID = C.SITEID";
                    }
                }
                strSQL = strSQL + " ) A ";
                //dtblSubjectList = objDBHelper.FillDataTable(lstrCountQuery, "SubjectList");
                //intTotalCount = dtblSubjectList.Rows.Count;
                intTotalCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrCountQuery));
                dtblSubjectList.Dispose();
                strSQL = strSQL + "WHERE A.RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                strSQL = strSQL + " ORDER BY RANK ASC";

                dtblSubjectList = objDBHelper.FillDataTable(strSQL, "SubjectList");
            }
            catch (Exception ExGetSubjectList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSubjectList);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return dtblSubjectList;
        }
        /*
     --------------------------------------------------------------------------------------------------------------------------------
     Function Name : GetSubjectinfo
     Description : This method used to get the details of subjects
     Author : SARANYADEVI G
     Arguments : pstrTrialName, pstrCRFObjectID
     Returns : DataTable
     --------------------------------------------------------------------------------------------------------------------------------
     */
        public DataTable GetSubjectinfo(string pstrTrialName, string pstrCRFObjectID)
        {
            string strSQL = string.Empty;
            DataTable dtblSubjectList = new DataTable();
            DBHelper objDBHelper = null;
            try
            {
                strSQL = " SELECT CRF.SUBJECTID,case  {0}(CRF.SUBJECTID,' ') when ' ' then CRF.SCREENINGID else CRF.SUBJECTID end as DISPSUBJECTID, CRF.SUBJECTINITIALS, CRF.SITEID,CRF.SCREENINGID, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL += " TO_CHAR(CRF.SCREENINGDATE, 'dd-Mon-yyyy')SCREENINGDATE,TO_CHAR(CRF.ENROLLMENTDATE , 'dd-Mon-yyyy')ENROLLMENTDATE";
                    strSQL = string.Format(strSQL, "nvl");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL += " REPLACE(CONVERT(VARCHAR,crf.SCREENINGDATE, 106),' ', '-')SCREENINGDATE,REPLACE(CONVERT(VARCHAR,crf.ENROLLMENTDATE ,106),' ','-')ENROLLMENTDATE";
                    strSQL = string.Format(strSQL, "isnull");
                }

                strSQL += " ,S.SITEIDENTIFIER, S.STATUS, CRF.LOCKSTATUS, " +
                         " CRF.STATUS SUBJECTSTATUS, CRF.SUBJECTSTATUS DISPSUBJECTSTATUS, S.SITEIDENTIFIER,CRF.VERSIONID, CRF.CURRVERSIONID,CRF.ESIGSTATUS, CRF.FREEZESTATUS FROM CRFData CRF, SITE S WHERE " +
                         " CRF.CRFObjectID =" + pstrCRFObjectID + " AND CRF.SiteID = S.SiteID";

                objDBHelper = new DBHelper(pstrTrialName);
                dtblSubjectList = objDBHelper.FillDataTable(strSQL, "SubjectInfo");
            }
            catch (Exception ExGetSubjectList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSubjectList);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
                dtblSubjectList.Dispose();
            }
            return dtblSubjectList;
        }
        /*
    --------------------------------------------------------------------------------------------------------------------------------
    Function Name : SubjectMigrationbtSites
    Description : This method used to get the MaxSubjectIdSeq While subject is migrating between sites
    Author : Jhansi  S
    Arguments : pstrTrialName, pstrLoginId,pstrSites,pstrDelimiter
    Returns : string
    --------------------------------------------------------------------------------------------------------------------------------
    */


        public void SubjectMigrationbtSites(string pstrTrialName, string strFixedSubjectIdLength, string pstrAllowUserToChangeSubjectId, string pstrGenerateUniqueSeqForSite,
            string pstrAppendSiteId, string pstrAppendText, string pstrAppendTextDelimiter, int pintSiteID, string pstrSiteIdentifier, string pstrCRFObjectID, string pstrOldValue, ref string pstrNewSubjectID)
        {
            DBHelper objDBHelper = null;
            string strSQL = string.Empty;
            DataTable dtblSubjectList = new DataTable();
            string lstrSubjectID = string.Empty;
            string lstrScreeningID = string.Empty;
            string lstrTemp = string.Empty;
            string lstrTempSubjectID = string.Empty;
            string[] lstrarrSubjectID = null;
            int lintTempSubjectID = 0;
            string strNewSiteSubCount = string.Empty;
            string strSubIdTemp = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                if (pstrAllowUserToChangeSubjectId == "NO")
                {

                    strSQL = "SELECT SUBJECTID, SCREENINGID FROM CRFDATA WHERE CRFOBJECTID = (SELECT MAX(CRFOBJECTID) FROM CRFDATA ";
                    if (pstrGenerateUniqueSeqForSite == "YES")
                    {
                        strSQL = strSQL + "WHERE SITEID = " + Convert.ToString(pintSiteID);
                    }
                    strSQL = strSQL + ")";
                    dtblSubjectList = objDBHelper.FillDataTable(strSQL);
                    if (dtblSubjectList.Rows.Count > 0)
                    {
                        lstrSubjectID = Convert.ToString(dtblSubjectList.Rows[0]["SUBJECTID"]);
                        lstrScreeningID = Convert.ToString(dtblSubjectList.Rows[0]["SCREENINGID"]);
                    }
                    else
                    {
                        lstrSubjectID = "0";
                        lstrScreeningID = "0";
                    }
                    lstrTemp = lstrSubjectID;
                    if (lstrSubjectID == string.Empty)
                        lstrTemp = lstrScreeningID;
                    if (lstrSubjectID != "0")
                    {
                        lstrarrSubjectID = lstrTemp.Split(Convert.ToChar(pstrAppendTextDelimiter));
                        if (lstrarrSubjectID.Length > 1)
                        {
                            lstrTempSubjectID = Convert.ToString(lstrarrSubjectID[1]);
                            lintTempSubjectID = Convert.ToInt32(lstrTempSubjectID) + 1;
                            strNewSiteSubCount = lintTempSubjectID.ToString();
                        }
                        else
                        {
                            lstrTempSubjectID = Convert.ToString(lstrarrSubjectID[0]);
                            lintTempSubjectID = Convert.ToInt32(lstrTempSubjectID) + 1;
                            strNewSiteSubCount = lintTempSubjectID.ToString();
                        }

                    }
                    else
                    {
                        lintTempSubjectID = Convert.ToInt32(lstrSubjectID) + 1;
                        strNewSiteSubCount = "1";
                    }
                    if (strFixedSubjectIdLength != "-1" && strFixedSubjectIdLength != "" && strFixedSubjectIdLength != "0")
                    {
                        int intCount;
                        int intSubLength = strNewSiteSubCount.Length;
                        intCount = Convert.ToInt32(strFixedSubjectIdLength) - intSubLength;
                        for (int intIndex = 0; intIndex < intCount; intIndex++)
                        {
                            strSubIdTemp = strSubIdTemp + "0";
                        }
                    }
                    if (pstrAppendSiteId == "YES")
                    {
                        lstrTempSubjectID = strSubIdTemp + strNewSiteSubCount;
                        pstrNewSubjectID = pstrSiteIdentifier + pstrAppendTextDelimiter + lstrTempSubjectID;
                    }
                    else if (pstrAppendText != string.Empty)
                    {
                        lstrTempSubjectID = strSubIdTemp + strNewSiteSubCount;
                        pstrNewSubjectID = pstrAppendText + pstrAppendTextDelimiter + lstrTempSubjectID;
                    }
                    else
                    {
                        lstrTempSubjectID = strSubIdTemp + strNewSiteSubCount;
                        pstrNewSubjectID = lstrTempSubjectID;
                    }
                }
                else
                    pstrNewSubjectID = pstrOldValue;
            }
            catch (Exception SubjectMigrationbtSites)
            {
                AccLogHandler.LogException(pstrTrialName, SubjectMigrationbtSites);
            }
            finally
            {
                dtblSubjectList.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }


        private void WriteToLog(string logMessage)
        {

            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText("D:\\Acclog\\test.txt");
                logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), logMessage);
                logStreamWriter.Close();
            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }

        }
        /*
     --------------------------------------------------------------------------------------------------------------------------------
     Function Name : GetMaxSubjectIdSeqForSites
     Description : This method used to get the MaxSubjectIdSeq ForSites
     Author : SARANYADEVI G
     Arguments : pstrTrialName, pstrLoginId,pstrSites,pstrDelimiter
     Returns : string
     --------------------------------------------------------------------------------------------------------------------------------
     */
        public string GetMaxSubjectIdSeqForSites(string pstrTrialName, string pstrSites, string pstrDelimiter, ref string strString, string pstrInfixText = "")
        {
            DBHelper objDBHelper = null;
            string strSQL = string.Empty;
            DataTable dtblSubjectList = new DataTable();
            string strSubjectId = string.Empty;
            string strScreeningID = string.Empty;           
            int intMaxSubjectSeq = 0;
            try
            {
                if (pstrDelimiter == "")
                {
                    if (pstrInfixText.Length > 0)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strSQL = " SELECT B.SITEID, B.SITEIDENTIFIER,CASE WHEN  B.SITETYPE ='E' then MAX(SUBSTR(SUBJECTID,LENGTH(RTRIM(SITEIDENTIFIER))+1,LENGTH(RTRIM(SUBJECTID)))) ELSE MAX(SUBJECTID) END AS SUBJECTID, ";
                            strSQL = strSQL + "CASE WHEN  B.SITETYPE ='E' then MAX(SUBSTR(SCREENINGID,LENGTH(RTRIM(SITEIDENTIFIER))+1,length(rtrim(SCREENINGID)))) ELSE MAX(SCREENINGID) END AS ";
                            strSQL = strSQL + "SCREENINGID,B.SITETYPE FROM SITE B LEFT OUTER JOIN  CRFDATA A ON A.SITEID =  B.SITEID  WHERE  B.SITEID IN (" + pstrSites + ") GROUP BY B.SITEID, B.SITEIDENTIFIER,B.SITETYPE ";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            strSQL = "SELECT B.SITEID, B.SITEIDENTIFIER,CASE WHEN  B.SITETYPE ='E' then MAX(SUBSTRING(SUBJECTID,LEN(SITEIDENTIFIER)+1,LEN(SUBJECTID))) ELSE MAX(SUBJECTID) END AS SUBJECTID, ";
                            strSQL = strSQL + "CASE WHEN  B.SITETYPE ='E' then MAX(SUBSTRING(SCREENINGID,LEN(SITEIDENTIFIER)+1,len(SCREENINGID))) ELSE MAX(SCREENINGID) END AS  SCREENINGID,B.SITETYPE FROM SITE B LEFT OUTER JOIN  CRFDATA A ";
                            strSQL = strSQL + "ON A.SITEID =  B.SITEID  WHERE  B.SITEID IN (" + pstrSites + ") GROUP BY B.SITEID, B.SITEIDENTIFIER,B.SITETYPE ";
                        }
                    }
                    else
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strSQL = "SELECT B.SITEID, B.SITEIDENTIFIER, MAX(LTRIM(SUBJECTID, SITEIDENTIFIER)) SUBJECTID, MAX(LTRIM(SCREENINGID, SITEIDENTIFIER)) SCREENINGID,B.SITETYPE FROM CRFDATA A, SITE B  WHERE A.SITEID = B.SITEID AND B.SITEID IN (" + pstrSites + ") GROUP BY B.SITEID, B.SITEIDENTIFIER,B.SITETYPE";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            strSQL = "SELECT B.SITEID, B.SITEIDENTIFIER, MAX(REPLACE(SUBJECTID, SITEIDENTIFIER,'')) SUBJECTID, MAX(REPLACE(SCREENINGID, SITEIDENTIFIER,'')) SCREENINGID,B.SITETYPE FROM CRFDATA A, SITE B  WHERE A.SITEID = B.SITEID AND B.SITEID IN (" + pstrSites + ") GROUP BY B.SITEID, B.SITEIDENTIFIER,B.SITETYPE";
                        }
                    }
                }
                else
                {
                    if (pstrDelimiter.Length > 0)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strSQL = " SELECT B.SITEID, B.SITEIDENTIFIER,CASE WHEN  B.SITETYPE ='E' then MAX(SUBSTR(SUBJECTID,LENGTH(RTRIM(SITEIDENTIFIER))+2,LENGTH(RTRIM(SUBJECTID)))) ELSE MAX(SUBJECTID) END AS SUBJECTID, ";
                            strSQL = strSQL + "CASE WHEN  B.SITETYPE ='E' then MAX(SUBSTR(SCREENINGID,LENGTH(RTRIM(SITEIDENTIFIER))+2,length(rtrim(SCREENINGID)))) ELSE MAX(SCREENINGID) END AS ";
                            strSQL = strSQL + "SCREENINGID,B.SITETYPE FROM SITE B LEFT OUTER JOIN  CRFDATA A ON A.SITEID =  B.SITEID  WHERE  B.SITEID IN (" + pstrSites + ") GROUP BY B.SITEID, B.SITEIDENTIFIER,B.SITETYPE ";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            strSQL = "SELECT B.SITEID, B.SITEIDENTIFIER,CASE WHEN  B.SITETYPE ='E' then MAX(SUBSTRING(SUBJECTID,LEN(SITEIDENTIFIER)+2,LEN(SUBJECTID))) ELSE MAX(SUBJECTID) END AS SUBJECTID, ";
                            strSQL = strSQL + "CASE WHEN  B.SITETYPE ='E' then MAX(SUBSTRING(SCREENINGID,LEN(SITEIDENTIFIER)+2,len(SCREENINGID))) ELSE MAX(SCREENINGID) END AS  SCREENINGID,B.SITETYPE FROM SITE B LEFT OUTER JOIN  CRFDATA A ";
                            strSQL = strSQL + "ON A.SITEID =  B.SITEID  WHERE  B.SITEID IN (" + pstrSites + ") GROUP BY B.SITEID, B.SITEIDENTIFIER,B.SITETYPE ";
                        }
                    }
                }
                objDBHelper = new DBHelper(pstrTrialName);

                dtblSubjectList = objDBHelper.FillDataTable(strSQL.ToString());

                for (int j = 0; j < dtblSubjectList.Rows.Count; j++)
                {
                    strSubjectId = dtblSubjectList.Rows[j]["SUBJECTID"].ToString();
                    strScreeningID = dtblSubjectList.Rows[j]["SCREENINGID"].ToString();

                    if (pstrDelimiter != "")
                    {
                    if (strSubjectId.Contains('_'))
                    {
                        strSubjectId = strSubjectId.Substring(strSubjectId.IndexOf("_"));
                        strScreeningID = strScreeningID.Substring(strScreeningID.IndexOf("_"));
                    }
                    else if (strSubjectId.Contains('-'))
                    {
                        strSubjectId = strSubjectId.Substring(strSubjectId.IndexOf("-"));
                        strScreeningID = strScreeningID.Substring(strScreeningID.IndexOf("-"));
                    }
                    }
                    else
                    {
                        if (pstrInfixText.Length > 0)
                        {
                            strSubjectId = strSubjectId.Replace(pstrInfixText, "");
                            strScreeningID = strScreeningID.Replace(pstrInfixText, "");
                        }
                    }

                    if (strSubjectId != "")
                    {
                        if (strScreeningID != "")
                        {
                            if (Convert.ToInt32(strSubjectId) >= Convert.ToInt32(strScreeningID))
                            {
                                intMaxSubjectSeq = Convert.ToInt32(strSubjectId);
                            }
                            else
                            {
                                intMaxSubjectSeq = Convert.ToInt32(strScreeningID);
                            }
                        }
                        else
                        {
                            intMaxSubjectSeq = Convert.ToInt32(strSubjectId);
                        }
                    }
                    else
                    {
                        if (strScreeningID == "")
                            intMaxSubjectSeq = 0;
                        else
                            intMaxSubjectSeq = Convert.ToInt32(strScreeningID);

                    }

                    if (strString == "")
                    {
                        strString = dtblSubjectList.Rows[j]["SITEID"].ToString() + ":" + dtblSubjectList.Rows[j]["SITEIDENTIFIER"].ToString() + ":" + (intMaxSubjectSeq + 1).ToString() + ":" + dtblSubjectList.Rows[j]["SITETYPE"].ToString();
                    }
                    else
                    {
                        strString = strString + "~" + dtblSubjectList.Rows[j]["SITEID"].ToString() + ":" + dtblSubjectList.Rows[j]["SITEIDENTIFIER"].ToString() + ":" + (intMaxSubjectSeq + 1).ToString() + ":" + dtblSubjectList.Rows[j]["SITETYPE"].ToString();
                    }
                }
            }
            catch (Exception ExGetMaxSubjectIdSeqForSites)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetMaxSubjectIdSeqForSites);
            }
            finally
            {
                dtblSubjectList.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return strString;
        }


        public void UpdateSubjectStatus(string pstrTrialName, string pstrCRFObjectID, string pstrSubjectStatus, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string strSQL = " UPDATE CRFDATA SET PREVSTATUS= STATUS,STATUS = '" + pstrSubjectStatus + "' WHERE " +
                                " CRFOBJECTID =" + pstrCRFObjectID;

                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
            }
            catch (Exception exUpdateSubjectStatus)
            {
                throw exUpdateSubjectStatus;
            }
        }


        public void UpdateSubjectStatus(string pstrTrialName, string pstrCRFObjectID, int pintVisitID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string strSQL = string.Empty;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = "SELECT Getsubjectstatus(CRFOBJECTID) FROM CRFDATA WHERE CRFOBJECTID = '" + pstrCRFObjectID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = "SELECT dbo.Getsubjectstatus(CRFOBJECTID) FROM CRFDATA WHERE CRFOBJECTID = '" + pstrCRFObjectID + "'";
                string strSubSts = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                bool lblnCompletedMailStatus = false;
                switch (strSubSts)
                {
                    case "Completed":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'C', SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            NotifyGroup objNotify = new NotifyGroup();
                            objNotify.NotifyGroupSubject(pstrCRFObjectID, string.Empty, "C", pstrTrialName, pobjDBHelper, pobjTrans);                          
                            lblnCompletedMailStatus = true;
                            break;
                        }
                    case "Enrolled":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'Q', SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            break;
                        }
                    case "Signed":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'C', ESIGSTATUS='SD', SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            break;

                        }
                    case "Signature Required":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            break;

                        }
                    case "Subject Deleted":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'H',SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            break;

                        }
                    case "Deleted":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'Q',SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            break;

                        }
                    case "Screening":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'S',SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            break;

                        }
                }

                strSQL = "SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' {0} AND STATUS NOT IN ('I','C','O','K') AND SECTIONID <> 0";
                //string strTempSQL = string.Format(strSQL, " AND VISITID = " + pintVisitID);
                //int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strTempSQL, pobjTrans));
                strSQL = string.Format(strSQL, string.Empty);
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                if (intCount == 0)
                {
                    strSQL = "SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND ESIGSTATUS IN('RQ','IV')";
                    int lintSecESignCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                    if (lintSecESignCount == 0)
                    {
                        strSQL = " UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'C',SUBJECTSTATUS='Completed' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'" +
                                    " AND STATUS = 'Q' AND ESIGSTATUS <> 'RQ' ";
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                       if (!lblnCompletedMailStatus)
                        {
                            //Notify Subject                            
                            NotifyGroup objNotify = new NotifyGroup();
                            objNotify.NotifyGroupSubject(pstrCRFObjectID, string.Empty, "C", pstrTrialName, pobjDBHelper, pobjTrans);
                           lblnCompletedMailStatus = true;
                        }
                    }
                }

                //Merging from Acceliant 7.0.1.5 to Acceliant 7.0.2 - bvelu, Mar 23,2017.
                strSQL = "select Count(visitid) from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('E','H') AND FORCECOMPLETE != 'Y'";
                int intOpenVisitCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                if (intOpenVisitCount > 0)
                {
                    strSQL = "SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND FORCECOMPLETE != 'Y' AND SECTIONID <> 0";
                    string lstrQuerysql= "SELECT SITETYPE from SITE where SITEID =( SELECT SITEID FROM CRFDATA WHERE CRFOBJECTID='" + pstrCRFObjectID + "')";
                    string lstrSiteType = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrQuerysql, pobjTrans)); 
                    if (lstrSiteType.ToUpper() == "P")
                    {
                        strSQL += " AND ((PASSSTATUS  IS NULL AND	CRFTRACKPAGESTATUS  IS NULL AND STATUS IN ('M')) ";
                        strSQL += "OR (PASSSTATUS  <> 'R' AND	CRFTRACKPAGESTATUS  IS NOT NULL	and CRFTRACKPAGESTATUS <> 2 and CRFTRACKPAGESTATUS<>3) ";
                        strSQL +=  "OR	(CRFTRACKPAGESTATUS  IN ( 1  )))";
                    }
                    else
                        strSQL += " AND STATUS IN ('M')";
                    int intOpenSectionCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                    if (intOpenSectionCount > 0)
                    {
                        strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'Q', SUBJECTSTATUS='Enrolled' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                    }
                }
                //Formflow Screening skip start
                strSQL = "select Count(visitid) from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('R')";
                int lintScreeningVisitCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                strSQL="SELECT FORMFLOWAPPLICABLE FROM DEPLOYEDFORMDTLS";
                int lintFormFlowApplicable = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL));
                bool lbFormflowScreen=false;
                if(lintScreeningVisitCount > 0&&lintFormFlowApplicable == 1)
                {
                   lbFormflowScreen =true;
                }
                if (!lbFormflowScreen)
                {
                    strSQL = "select Count(visitid) from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('E','H')";
                    int lintInCompleteVisitCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                    if (lintInCompleteVisitCount == 0)
                    {
                        strSQL = "select Count(SectionID) from crfvisitsections where crfobjectid = " + pstrCRFObjectID + " and ESIGSTATUS in ('RQ','IV') and visitid in (select visitid from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('C'))";
                        int lintVisitSectionCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                        if (lintVisitSectionCount == 0)
                        {
                            strSQL = "select Count(*) from crfvisitsections where crfobjectid = " + pstrCRFObjectID + " and ESIGSTATUS in ('RQ','IV') and visitid not in (select visitid from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('A'))";
                            int lintCancelVisitSectionCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                            if (lintCancelVisitSectionCount == 0)
                            {
                                strSQL = "select ESIGSTATUS from crfdata where crfobjectid = " + pstrCRFObjectID;
                                string lstrSubjectEsigStatus = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                                strSQL = "UPDATE CRFDATA SET PREVSUBJECTSTATUS = SUBJECTSTATUS, PREVSTATUS = STATUS, ";
                                if (lstrSubjectEsigStatus == "RQ")
                                    strSQL = strSQL + "SUBJECTSTATUS='Signature Required' ";
                                if (lstrSubjectEsigStatus == "SD")
                                    strSQL = strSQL + "SUBJECTSTATUS='Signed' ";
                                if (lstrSubjectEsigStatus == "NA")
                                    strSQL = strSQL + " STATUS = 'C', SUBJECTSTATUS='Completed' ";
                                strSQL = strSQL + " where crfobjectid = " + pstrCRFObjectID;
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                if (lstrSubjectEsigStatus == "NA" && !lblnCompletedMailStatus)
                                {
                                    NotifyGroup objNotify = new NotifyGroup();
                                    objNotify.NotifyGroupSubject(pstrCRFObjectID, string.Empty, "C", pstrTrialName, pobjDBHelper, pobjTrans);
                                    lblnCompletedMailStatus = true;
                                }
                            }
                        }
                    }
                }
                //Formflow Screening skip end
                //To check query present for particular sub 
                strSQL = "SELECT  COUNT( DISTINCT QUERYMASTER.STATUS) AS QUERYCOUNT FROM QUERYDETAILS INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID" +
                           " INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID INNER JOIN CRFVISITS ON CRFVISITS.VISITID = QUERYDETAILS.VISITID" +
                           " INNER JOIN CRFVISITSECTIONS ON CRFVISITSECTIONS.SECTIONID = QUERYDETAILS.SECTIONID  AND CRFVISITSECTIONS.VISITID = QUERYDETAILS.VISITID AND CRFVISITSECTIONS.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID" +
                           " INNER JOIN ALLFIELDLIST ON ALLFIELDLIST.FIELDID = QUERYDETAILS.FIELDID AND ALLFIELDLIST.SECTIONID = QUERYDETAILS.SECTIONID AND ALLFIELDLIST.VERSIONID = CRFDATA.VERSIONID" +
                           " LEFT OUTER JOIN RULEDETAILS ON RULEDETAILS.RULEID = QUERYMASTER.RULEID" +
                           " WHERE  CRFVISITSECTIONS.CRFOBJECTID=" + pstrCRFObjectID + " AND QUERYMASTER.STATUS NOT IN ('S','F','J')";
                int lintQuerycnt = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                if (lintQuerycnt > 0)
                {
                    strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'Q', SUBJECTSTATUS='Enrolled' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                }
            }
            catch (Exception exUpdateSectionStatus)
            {
                throw exUpdateSectionStatus;
            }
        }
        public void UpdateSubjectStatusForMarkComplete(string pstrTrialName, string pstrCRFObjectID, int pintVisitID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string strSQL = string.Empty;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = "SELECT Getsubjectstatus(CRFOBJECTID) FROM CRFDATA WHERE CRFOBJECTID = '" + pstrCRFObjectID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = "SELECT dbo.Getsubjectstatus(CRFOBJECTID) FROM CRFDATA WHERE CRFOBJECTID = '" + pstrCRFObjectID + "'";
                string strSubSts = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                bool lblnCompletedMailStatus = false;
                switch (strSubSts)
                {
                    case "Completed":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'C', SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            NotifyGroup objNotify = new NotifyGroup();
                            objNotify.NotifyGroupSubject(pstrCRFObjectID, string.Empty, "C", pstrTrialName, pobjDBHelper, pobjTrans);
                            lblnCompletedMailStatus = true;
                            break;
                        }
                    case "Enrolled":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'Q', SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            break;
                        }
                    case "Signed":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'C', ESIGSTATUS='SD', SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            break;

                        }
                    case "Signature Required":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            break;

                        }
                    case "Subject Deleted":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'H',SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            break;

                        }
                    case "Deleted":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'Q',SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            break;

                        }
                    case "Screening":
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'S',SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            break;

                        }
                }

                strSQL = "SELECT COUNT(CRFOBJECTID) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' {0} AND STATUS NOT IN ('I','C','O','K') AND SECTIONID <> 0";
                //string strTempSQL = string.Format(strSQL, " AND VISITID = " + pintVisitID);
                //int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strTempSQL, pobjTrans));
                strSQL = string.Format(strSQL, string.Empty);
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                if (intCount == 0)
                {
                    strSQL = "SELECT COUNT(CRFOBJECTID) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND ESIGSTATUS IN('RQ','IV')";
                    int lintSecESignCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                    if (lintSecESignCount == 0)
                    {
                        strSQL = " UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'C',SUBJECTSTATUS='Completed' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'" +
                                    " AND STATUS = 'Q' AND ESIGSTATUS <> 'RQ' ";
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                        if (!lblnCompletedMailStatus)
                        {
                            //Notify Subject                            
                            NotifyGroup objNotify = new NotifyGroup();
                            objNotify.NotifyGroupSubject(pstrCRFObjectID, string.Empty, "C", pstrTrialName, pobjDBHelper, pobjTrans);
                            lblnCompletedMailStatus = true;
                        }
                    }
                }

                //Merging from Acceliant 7.0.1.5 to Acceliant 7.0.2 - bvelu, Mar 23,2017.
                strSQL = "select Count(visitid) from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('E','H') AND FORCECOMPLETE != 'Y'";
                int intOpenVisitCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                if (intOpenVisitCount > 0)
                {
                    //strSQL = "SELECT COUNT(CRFOBJECTID) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND STATUS IN ('M') AND FORCECOMPLETE != 'Y' AND SECTIONID <> 0";
                    strSQL = "SELECT COUNT(CRFOBJECTID) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND FORCECOMPLETE != 'Y' AND SECTIONID <> 0";
                    string lstrQuerysql = "SELECT SITETYPE from SITE where SITEID =( SELECT SITEID FROM CRFDATA WHERE CRFOBJECTID='" + pstrCRFObjectID + "')";
                    string lstrSiteType = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrQuerysql, pobjTrans));
                    if (lstrSiteType.ToUpper() == "P")
                    {
                        strSQL += " AND ((PASSSTATUS  IS NULL AND	CRFTRACKPAGESTATUS  IS NULL AND STATUS IN ('M')) ";
                        strSQL += "OR (PASSSTATUS  <> 'R' AND	CRFTRACKPAGESTATUS  IS NOT NULL	and CRFTRACKPAGESTATUS <> 2 and CRFTRACKPAGESTATUS<>3) ";
                        strSQL += "OR	(CRFTRACKPAGESTATUS  IN ( 1  )))";
                    }
                    else
                        strSQL += " AND STATUS IN ('M')";
                    int intOpenSectionCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                    if (intOpenSectionCount > 0)
                    {
                        strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'Q', SUBJECTSTATUS='Enrolled' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                    }
                }
                //Formflow Screening skip start
                strSQL = "select Count(visitid) from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('R')";
                int lintScreeningVisitCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                strSQL = "SELECT FORMFLOWAPPLICABLE FROM DEPLOYEDFORMDTLS";
                int lintFormFlowApplicable = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL));
                bool lbFormflowScreen = false;
                if (lintScreeningVisitCount > 0 && lintFormFlowApplicable == 1)
                {
                    lbFormflowScreen = true;
                }
                if (!lbFormflowScreen)
                {
                    strSQL = "select Count(visitid) from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('E','H')";
                    int lintInCompleteVisitCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                    if (lintInCompleteVisitCount == 0)
                    {
                        strSQL = "select Count(SectionID) from crfvisitsections where crfobjectid = " + pstrCRFObjectID + " and ESIGSTATUS in ('RQ','IV') and visitid in (select visitid from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('C'))";
                        int lintVisitSectionCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                        if (lintVisitSectionCount == 0)
                        {
                            strSQL = "select Count(CRFOBJECTID) from crfvisitsections where crfobjectid = " + pstrCRFObjectID + " and ESIGSTATUS in ('RQ','IV') and visitid not in (select visitid from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('A'))";
                            int lintCancelVisitSectionCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                            if (lintCancelVisitSectionCount == 0)
                            {
                                strSQL = "select ESIGSTATUS from crfdata where crfobjectid = " + pstrCRFObjectID;
                                string lstrSubjectEsigStatus = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                                strSQL = "UPDATE CRFDATA SET PREVSUBJECTSTATUS = SUBJECTSTATUS, PREVSTATUS = STATUS, ";
                                if (lstrSubjectEsigStatus == "RQ")
                                    strSQL = strSQL + "SUBJECTSTATUS='Signature Required' ";
                                if (lstrSubjectEsigStatus == "SD")
                                    strSQL = strSQL + "SUBJECTSTATUS='Signed' ";
                                if (lstrSubjectEsigStatus == "NA")
                                    strSQL = strSQL + " STATUS = 'C', SUBJECTSTATUS='Completed' ";
                                strSQL = strSQL + " where crfobjectid = " + pstrCRFObjectID;
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                if (lstrSubjectEsigStatus == "NA" && !lblnCompletedMailStatus)
                                {
                                    NotifyGroup objNotify = new NotifyGroup();
                                    objNotify.NotifyGroupSubject(pstrCRFObjectID, string.Empty, "C", pstrTrialName, pobjDBHelper, pobjTrans);
                                    lblnCompletedMailStatus = true;
                                }
                            }
                        }
                    }
                }
                //Formflow Screening skip end               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /*
        -------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : BulkSubjectMarkComplete
        Description : To change subject status as mark complete
        Author : Gowrishankar S
        Arguments : pstrTrialName, pstrLoginID, pstrCRFObjectIDs
        Returns : N/A
        -------------------------------------------------------------------------------------------------------------------------------------------------
        */

        public void BulkSubjectMarkComplete(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrDeviceType, string pstrCRFObjectIDs, char pchrSeleted, string pstrComments, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string[] lstrCRFObjectIDs = pstrCRFObjectIDs.Split(',');
            int lintSubjectLoop = 0;
            string lstrSQL = string.Empty;
            string lstrCRFObjectID = string.Empty;
            string lstrVisitIDs = string.Empty;
            string lstrSectionIDs = string.Empty;
            string lstrVersionID = string.Empty;
            string lstrResourceID = string.Empty;
            try
            {
                if (pchrSeleted == 'M')
                {
                    lstrResourceID = "RES_AUDIT_MARKCOMPLETE";
                    lstrSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, PREVSUBJECTSTATUS = SUBJECTSTATUS, STATUS = 'C',SUBJECTSTATUS='Completed', FORCECOMPLETE='Y' WHERE CRFOBJECTID IN (" + pstrCRFObjectIDs + ")";
                }
                else
                {
                    lstrResourceID = "RES_AUDIT_MARKCOMPLETERESTORED";
                    lstrSQL = "UPDATE CRFDATA SET STATUS = PREVSTATUS, SUBJECTSTATUS = PREVSUBJECTSTATUS, FORCECOMPLETE='N' WHERE CRFOBJECTID IN (" + pstrCRFObjectIDs + ")";
                }
                pobjDBHelper.ExecuteNonQuery(lstrSQL, pobjTrans);

                AuditTrails objAudit = new AuditTrails();
                for (lintSubjectLoop = 0; lintSubjectLoop < lstrCRFObjectIDs.Length; lintSubjectLoop++)
                {
                    lstrCRFObjectID = lstrCRFObjectIDs[lintSubjectLoop].ToString();
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        lstrSQL = "SELECT XMLAGG(XMLELEMENT(e,CRFVISITS.VISITID || ',')).EXTRACT('//text()').GetClobVal() VISITID FROM CRFVISITS WHERE CRFOBJECTID = " + lstrCRFObjectID + " AND ";
                        if (pchrSeleted == 'M')
                            lstrSQL = lstrSQL + " FORCECOMPLETE <> 'Y' AND STATUS NOT IN ('C') ";
                        else
                            lstrSQL = lstrSQL + " FORCECOMPLETE = 'Y' ";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        lstrSQL = "SELECT SUBSTRING((SELECT ',' + CAST([VISITID] AS varchar)  FROM CRFVISITS WHERE CRFOBJECTID = " + lstrCRFObjectID + " AND ";
                        if (pchrSeleted == 'M')
                            lstrSQL = lstrSQL + " FORCECOMPLETE <> 'Y' AND STATUS NOT IN ('C') ";
                        else
                            lstrSQL = lstrSQL + " FORCECOMPLETE = 'Y' ";
                        lstrSQL = lstrSQL + " FOR XML PATH('')),2,200000) AS SingleCol";
                    }
                    lstrVisitIDs = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSQL, pobjTrans));
                    lstrVisitIDs = lstrVisitIDs.Trim().TrimEnd(',');
                    if (lstrVisitIDs != string.Empty)
                    {
                        BulkSubjectVisitMarkComplete(pstrTrialName, pstrLoginID, pstrLanguage, pstrDeviceType, lstrCRFObjectID, lstrVisitIDs, pchrSeleted, pstrComments, pobjDBHelper, pobjTrans);
                    }
                    lstrSQL = "SELECT VERSIONID FROM CRFDATA WHERE CRFOBJECTID = " + lstrCRFObjectID;
                    lstrVersionID = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSQL, pobjTrans));
                    objAudit.LogCRFAuditTrails(pstrTrialName, pstrLanguage, lstrCRFObjectID, string.Empty, string.Empty, string.Empty, string.Empty, lstrVersionID, pstrLoginID, "M",
                                               pstrDeviceType, string.Empty, string.Empty, lstrResourceID, pstrComments, pobjDBHelper, pobjTrans);
                }
            }
            catch (Exception exUpdateSubjectStatus)
            {
                throw exUpdateSubjectStatus;
            }
        }
        /*
        -------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : BulkSubjectVisitMarkComplete
        Description : To change visit status as mark complete
        Author : Gowrishankar S
        Arguments : pstrTrialName, pstrLoginID, pstrCRFObjectIDs
        Returns : N/A
        -------------------------------------------------------------------------------------------------------------------------------------------------
        */

        public void BulkSubjectVisitMarkComplete(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrDeviceType, string pstrCRFObjectID, string pstrVisitIDs, char pchrSeleted, string pstrComments, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string[] lstrVisitIDs = pstrVisitIDs.Split(',');
            int lintVisitLoop = 0;
            string lstrSQL = string.Empty;
            string lstrVisitID = string.Empty;
            string lstrSectionIDs = string.Empty;
            string lstrVersionID = string.Empty;
            string lstrResourceID = string.Empty;
            try
            {
                lstrSQL = "UPDATE CRFVISITS SET FORCECOMPLETE={0} WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID IN(" + pstrVisitIDs + ")";
                if (pchrSeleted == 'M')
                {
                    lstrResourceID = "RES_AUDIT_VISITMARKCOMPLETE";
                    lstrSQL = string.Format(lstrSQL, "'Y'");
                }
                else
                {
                    lstrResourceID = "RES_AUDIT_MARKCOMPLETERESTORED";
                    lstrSQL = string.Format(lstrSQL, "'N'");
                }
                pobjDBHelper.ExecuteNonQuery(lstrSQL, pobjTrans);

                lstrSQL = "SELECT VERSIONID FROM CRFDATA WHERE CRFOBJECTID = " + pstrCRFObjectID;
                lstrVersionID = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSQL, pobjTrans));
                AuditTrails objAudit = new AuditTrails();
                for (lintVisitLoop = 0; lintVisitLoop < lstrVisitIDs.Length; lintVisitLoop++)
                {
                    lstrVisitID = lstrVisitIDs[lintVisitLoop].ToString();
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        lstrSQL = "SELECT XMLAGG(XMLELEMENT(e,CRFVISITSECTIONS.SECTIONID || ',')).EXTRACT('//text()').GetClobVal() VISITID FROM CRFVISITSECTIONS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + lstrVisitID + " AND ";
                        if (pchrSeleted == 'M')
                            lstrSQL = lstrSQL + " FORCECOMPLETE <> 'Y' AND STATUS NOT IN ('I','C') AND ESIGSTATUS <> ('SD') AND NVL(FREEZESTATUS,' ') <> ('Z') AND LOCKSTATUS <> 'L' ";
                        else
                            lstrSQL = lstrSQL + " FORCECOMPLETE = 'Y' ";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        lstrSQL = "SELECT SUBSTRING((SELECT ',' + CAST([SECTIONID] AS varchar)  FROM CRFVISITSECTIONS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + lstrVisitID + " AND ";
                        if (pchrSeleted == 'M')
                            lstrSQL = lstrSQL + " FORCECOMPLETE <> 'Y' AND STATUS NOT IN ('I','C') AND ESIGSTATUS <> ('SD')";
                        else
                            lstrSQL = lstrSQL + " FORCECOMPLETE = 'Y' ";
                        lstrSQL = lstrSQL + " FOR XML PATH('')),2,200000) AS SingleCol";
                    }
                    lstrSectionIDs = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSQL, pobjTrans));
                    lstrSectionIDs = lstrSectionIDs.Trim().TrimEnd(',');
                    if (lstrSectionIDs != string.Empty)
                    {
                        BulkSubjectSectionMarkComplete(pstrTrialName, pstrLoginID, pstrLanguage, pstrDeviceType, pstrCRFObjectID, lstrVisitID, lstrSectionIDs, pchrSeleted, pstrComments, pobjDBHelper, pobjTrans);
                    }
                    objAudit.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, lstrVisitID, string.Empty, string.Empty, string.Empty, lstrVersionID, pstrLoginID, "M",
                                               pstrDeviceType, string.Empty, string.Empty, lstrResourceID, pstrComments, pobjDBHelper, pobjTrans);
                }
            }
            catch (Exception exUpdateSubjectStatus)
            {
                throw exUpdateSubjectStatus;
            }
        }

        /*
        -------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : BulkSubjectSectionMarkComplete
        Description : To change section status as mark complete
        Author : Gowrishankar S
        Arguments : pstrTrialName, pstrLoginID, pstrCRFObjectIDs
        Returns : N/A
        -------------------------------------------------------------------------------------------------------------------------------------------------
        */

        public void BulkSubjectSectionMarkComplete(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrDeviceType, string pstrCRFObjectID, string pstrVisitID, string pstrSectionIDs, char pchrSeleted, string pstrComments, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string[] lstrSectionIDs = pstrSectionIDs.Split(',');
            int lintSectionLoop = 0;
            string lstrSQL = string.Empty;
            string lstrSectionID = string.Empty;
            string lstrVersionID = string.Empty;
            string lstrResourceID = string.Empty;
            try
            {
                lstrSQL = "UPDATE CRFVISITSECTIONS SET FORCECOMPLETE={0} WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID IN (" + pstrSectionIDs + ")";
                if (pchrSeleted == 'M')
                {
                    lstrResourceID = "RES_AUDIT_SECTIONMARKCOMPLETE";
                    lstrSQL = string.Format(lstrSQL, "'Y'");
                }
                else
                {
                    lstrResourceID = "RES_AUDIT_MARKCOMPLETERESTORED";
                    lstrSQL = string.Format(lstrSQL, "'N'");
                }
                pobjDBHelper.ExecuteNonQuery(lstrSQL, pobjTrans);

                lstrSQL = "SELECT VERSIONID FROM CRFDATA WHERE CRFOBJECTID = " + pstrCRFObjectID;
                lstrVersionID = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSQL, pobjTrans));
                AuditTrails objAudit = new AuditTrails();
                for (lintSectionLoop = 0; lintSectionLoop < lstrSectionIDs.Length; lintSectionLoop++)
                {
                    lstrSectionID = lstrSectionIDs[lintSectionLoop].ToString();
                    objAudit.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, lstrSectionID, string.Empty, string.Empty, lstrVersionID, pstrLoginID, "M",
                                               pstrDeviceType, string.Empty, string.Empty, lstrResourceID, pstrComments, pobjDBHelper, pobjTrans);
                }
            }
            catch (Exception exUpdateSubjectStatus)
            {
                throw exUpdateSubjectStatus;
            }
        }

        /*
    --------------------------------------------------------------------------------------------------------------------------------
    Function Name : GetSubjectsCountForSites
    Description : This method used to get the SubjectsCount For Sites
    Author : SARANYADEVI G
    Arguments : pstrTrialName, pstrLoginId,pstrSites
    Returns : string
    --------------------------------------------------------------------------------------------------------------------------------
    */
        public string GetSubjectsCountForSites(string pstrTrialName, string pstrSites, ref string strString)
        {
            DBHelper objDBHelper = null;
            string strSQL = string.Empty;
            DataTable dtblSubjectList = new DataTable();
            try
            {
                strSQL = "SELECT B.SITEID, B.SITEIDENTIFIER, COUNT(*) + 1 SUBSEQ,B.SITETYPE FROM CRFDATA A, SITE B WHERE A.SITEID = B.SITEID AND B.SITEID IN (" + pstrSites + ") GROUP BY B.SITEID, B.SITEIDENTIFIER,B.SITETYPE";
                objDBHelper = new DBHelper(pstrTrialName);
                dtblSubjectList = objDBHelper.FillDataTable(strSQL.ToString());

                for (int j = 0; j < dtblSubjectList.Rows.Count; j++)
                {
                    if (strString == "")
                    {
                        strString = dtblSubjectList.Rows[j]["SITEID"].ToString() + ":" + dtblSubjectList.Rows[j]["SITEIDENTIFIER"].ToString() + ":" + dtblSubjectList.Rows[j]["SUBSEQ"].ToString() + ":" + dtblSubjectList.Rows[j]["SITETYPE"].ToString();
                    }
                    else
                    {
                        strString = strString + "~" + dtblSubjectList.Rows[j]["SITEID"].ToString() + ":" + dtblSubjectList.Rows[j]["SITEIDENTIFIER"].ToString() + ":" + dtblSubjectList.Rows[j]["SUBSEQ"].ToString() + ":" + dtblSubjectList.Rows[j]["SITETYPE"].ToString();
                    }
                }
            }
            catch (Exception ExGetMaxSubjectIdSeqForSites)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetMaxSubjectIdSeqForSites);
            }
            finally
            {
                dtblSubjectList.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return strString;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCRFObjectId
        Description : To Get CRF Object Id Using Subject ID for offline mobile app using trial  name
        Author : Bhavya D
        Arguments : pstrTrialName
        Returns : 
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public void GetCRFObjectId(string pstrTrialName, string pstrSubjectId, ref string pstrCRFObjectId)
        {
            DBHelper objDBHelper = null;
            string strQuery = string.Empty;

            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery = "SELECT CRFOBJECTID FROM CRFDATA WHERE SUBJECTID = '" + pstrSubjectId + "' OR SCREENINGID = '" + pstrSubjectId + "'";
                pstrCRFObjectId = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));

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

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CreateSubject
        Description : This method used to create the subject
        Author : SARANYADEVI G
        Arguments : pstrTrialName, pstrScreeningID, pstrEnrollmentDate, pstrInitials, pstrSiteID, pstrCRFObjectID, psstrLoginID, pstrDevice, pstrSiteIdentifier, pstrFromPage)
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool CreateSubject(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrScreeningID, string pstrEnrollmentDate, string pstrInitials, string pstrSiteID,
                                  string pstrCRFObjectID, string pstrDevice, string pstrSiteIdentifier, string pstrFromPage, DBHelper pobjDBHelper, IDbTransaction dtrCreate, ref string strError)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblLastVisitAndSection = new DataTable();
            DataTable dtblOptionalSection = new DataTable();
            DataTable dtblSectionIDs = new DataTable();
            string strLastVisitID = string.Empty;
            string strLastSectionID = string.Empty;
            string strOptionalSectionIDs = string.Empty;
            int intVersionID = 0;
            int intFormFlowApplicable = 0;
            string strESignRequired = string.Empty;
            bool blnflag;
            bool blnTransaction = false;
            bool blnDBHelperOnly = false;
            IDbConnection dconCreate = null;
            try
            {
                if (pobjDBHelper != null && dtrCreate == null)
                {
                    blnDBHelperOnly = true;
                }
                if (pobjDBHelper == null)
                {
                    pobjDBHelper = new DBHelper(pstrTrialName);
                    dconCreate = pobjDBHelper.GetConnObject();
                    dtrCreate = dconCreate.BeginTransaction();
                    blnTransaction = true;
                }
                if (dtrCreate == null)
                {
                    dconCreate = pobjDBHelper.GetConnObject();
                    dtrCreate = dconCreate.BeginTransaction();
                    blnTransaction = true;
                }
                #region "IsSubjectExists"
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM CRFDATA WHERE SUBJECTID = '" + pstrScreeningID + "' OR SCREENINGID = '" + pstrScreeningID + "'");
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrCreate));
                if (intCount > 0)
                {
                    strError = "SCREENINGIDALREADYEXIST";
                    return false;
                }
                #endregion "IsSubjectExists"

                #region "GetSiteCRFVersion"
                strQuery.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("SELECT DECODE(SITECRFVERSION,'',0,SITECRFVERSION) FROM SITE WHERE SITEID=" + pstrSiteID);
                }
                else
                {
                    strQuery.Append("SELECT CASE WHEN SITECRFVERSION IS NULL THEN 0 ELSE SITECRFVERSION END FROM SITE WHERE SITEID=" + pstrSiteID);
                }
                intVersionID = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString()));
                if (intVersionID == 0)
                {
                    strError = "SITENOTCONFIGURED";
                    return false;
                }
                #endregion "GetSiteCRFVersion"

                #region "IsFormFlowApplicable"
                strQuery.Length = 0;
                strQuery.Append("SELECT FORMFLOWAPPLICABLE FROM DEPLOYEDFORMDTLS");
                intFormFlowApplicable = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString()));
                #endregion "IsFormFlowApplicable"

                #region "IsESignRequired"
                strQuery.Length = 0;
                strQuery.Append("SELECT ESIGREQ FROM DEPLOYEDFORMSECDTLS WHERE VERSIONID = " + intVersionID);
                strESignRequired = Convert.ToString(pobjDBHelper.ExecuteScalar(strQuery.ToString()));
                #endregion "IsESignRequired"

                #region "IsScreeningVisitPresent"
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM ALLVISITLIST WHERE VISITTYPE=0");
                int intScreeningVisitPresent = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString()));
                if (intScreeningVisitPresent > 0)
                {
                    blnflag = true;
                }
                else
                {
                    blnflag = false;
                }
                #endregion "IsScreeningVisitPresent"

                #region "GetLastViewedVisitAndSectionID"
                strQuery.Length = 0;
                if (blnflag == true)
                {
                    strQuery.Append("SELECT A.VISITID, A.SECTIONID FROM ALLVISITSECTIONSLIST A, ALLVISITLIST B WHERE A.VISITID = B.VISITID AND B.VISITTYPE= 0 AND TABORDER = 1 AND B.VERSIONID=" + intVersionID);
                }
                else
                {
                    strQuery.Append("SELECT A.VISITID, A.SECTIONID FROM ALLVISITSECTIONSLIST A, ALLVISITLIST B WHERE A.VISITID = B.VISITID AND B.VISITTYPE= 1 AND TABORDER = 1 AND B.VERSIONID=" + intVersionID);
                }
                dtblLastVisitAndSection = pobjDBHelper.FillDataTable(strQuery.ToString());
                if (dtblLastVisitAndSection.Rows.Count > 0)
                {
                    strLastVisitID = dtblLastVisitAndSection.Rows[0]["VISITID"].ToString();
                    strLastSectionID = dtblLastVisitAndSection.Rows[0]["SECTIONID"].ToString();
                }
                #endregion "GetLastViewedVisitAndSectionID"

                strOptionalSectionIDs = GetOptionalSections(pstrTrialName, pstrSiteID, intVersionID.ToString());

                CreateSubject(pstrTrialName, pstrLoginID, pstrLanguage, pstrScreeningID, pstrEnrollmentDate, pstrInitials, pstrSiteID, pstrCRFObjectID, pstrDevice, pstrSiteIdentifier,
                                            intVersionID, intFormFlowApplicable, strESignRequired, blnflag, strLastVisitID, strLastSectionID, strOptionalSectionIDs, pstrFromPage, pobjDBHelper, dtrCreate);

                blnflag = true;
                if (blnTransaction == true)
                {
                    dtrCreate.Commit();
                }
            }
            catch (Exception ExCreateSubject)
            {
                AccLogHandler.LogException(pstrTrialName, ExCreateSubject);
                if (dtrCreate != null)
                    dtrCreate.Rollback();
                blnflag = false;
            }
            finally
            {
                if (blnTransaction == true)
                {
                    if (!blnDBHelperOnly)
                    {
                        if (pobjDBHelper != null)
                            dtrCreate = null;
                        pobjDBHelper.GetConnObject().Close();
                        pobjDBHelper = null;
                    }
                }
                dtblOptionalSection.Dispose();
                dtblLastVisitAndSection.Dispose();
                dtblSectionIDs.Dispose();
            }
            return blnflag;
        }

        private string GetOptionalSections(string pstrTrialName, string pstrSiteID, string pintVersionID)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
            DataTable dtblOptionalSection = new DataTable();
            string strOptionalSectionIDs = string.Empty;
            try
            {
                string strQuery = "SELECT SITEID,SECTIONID FROM SITEOPTSECTIONS WHERE SITEID=" + pstrSiteID;
                dtblOptionalSection = objDBHelper.FillDataTable(strQuery.ToString());
                if (dtblOptionalSection.Rows.Count > 0)
                {
                    for (int i = 0; i < dtblOptionalSection.Rows.Count; i++)
                    {
                        if (dtblOptionalSection.Rows[i]["SECTIONID"].ToString() == "-10000")
                        {

                            strQuery = "SELECT SECTIONID FROM ALLSECTIONLIST WHERE OPTIONAL = 1 AND VERSIONID =" + pintVersionID;
                            DataTable dtblSectionIDs = objDBHelper.FillDataTable(strQuery.ToString());
                            for (int j = 0; j < dtblSectionIDs.Rows.Count; j++)
                            {
                                strOptionalSectionIDs = strOptionalSectionIDs + dtblSectionIDs.Rows[j]["SECTIONID"].ToString() + ",";
                            }
                        }
                        else
                        {
                            strOptionalSectionIDs = strOptionalSectionIDs + dtblOptionalSection.Rows[i]["SECTIONID"].ToString() + ",";
                        }
                    }
                    strOptionalSectionIDs = strOptionalSectionIDs.TrimEnd(',');
                }
                return strOptionalSectionIDs;
            }
            catch (Exception exGetOptionalSections)
            {
                throw exGetOptionalSections;
            }
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : CreateSubject
       Description : This method used to create the subject
       Author : SARANYADEVI G
       Arguments : pstrTrialName, pstrScreeningID, pstrEnrollmentDate, pstrInitials, pstrSiteID, pstrCRFObjectID, psstrLoginID, pstrDevice, pstrSiteIdentifier, pstrFromPage)
       Returns : string
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void CreateSubject(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrScreeningID, string pstrEnrollmentDate, string pstrInitials, string pstrSiteID, string pstrCRFObjectID, string pstrDevice, string pstrSiteIdentifier,
                                   int pintVersionID, int pintFormFlowApplicable, string pstrESignRequired, bool pblnFlag, string pstrLastVisitID, string pstrLastSectionID, string pstrOptionalSections, string pstrFromPage, DBHelper pobjDBHelper, IDbTransaction dtrCreate)
        {
            String strSQL = string.Empty;
            string strVisitType = string.Empty;
            string strProtocol = string.Empty;           
            AuditTrails objAuditTrails = new AuditTrails();
            try
            {
                //FormFlow is not applicable for paper. So we are making formflowapplicable as 0.
                //esignature is not applicable for paper. so we are making it as NA

                int lintRandomization=Convert.ToInt32(pobjDBHelper.ExecuteScalar("SELECT COUNT(RNDMID) FROM RNDMPLAN",dtrCreate));              
                if (pstrFromPage == "PAPER")
                {
                    pintFormFlowApplicable = 0;
                    strVisitType = "1";
                    pstrESignRequired = "NA";
                    strProtocol = "0";
                }
                else if (pstrFromPage == "EDC")
                {
                    strVisitType = "0";
                    strProtocol = "1";
                }

                if (pstrFromPage == "EDC" || pstrFromPage == "PAPER")
                {
                    #region "Insert into CRFDATA"
                    strSQL = "INSERT INTO {0}(CRFOBJECTID,SUBJECTID,SUBJECTINITIALS,ENROLLMENTDATE,SITEID,";
                    if (pstrLastVisitID != string.Empty)
                        strSQL += "LASTVISITID, ";
                    strSQL += " LASTVISITTYPE, ";
                    if (pstrLastSectionID != string.Empty)
                        strSQL += "LASTSECTIONID,";
                    strSQL += "PROTOCOLENFORCEMENT, VISITWINDOW, STATUS,LOCKSTATUS,SCREENINGID,SCREENINGDATE,ESIGSTATUS{1}) VALUES (";
                    strSQL += pstrCRFObjectID + ",'{2}', '" + pstrInitials + "',{3},";
                    strSQL += pstrSiteID;
                    if (pstrLastVisitID != string.Empty)
                        strSQL += ",'" + pstrLastVisitID + "'";
                    strSQL += "," + strVisitType;
                    if (pstrLastSectionID != string.Empty)
                        strSQL += ",'" + pstrLastSectionID + "'";
                    strSQL += ",'" + strProtocol + "'," + '0' + ",'{4}','" + 'O' + "'," + "'" + pstrScreeningID + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL += "to_date('" + pstrEnrollmentDate + "','DD-MON-YYYY HH24:MI'),'" + pstrESignRequired + "'{5})";
                    }
                    else
                    {
                        strSQL += "CONVERT(DATETIME,'" + pstrEnrollmentDate + "',110),'" + pstrESignRequired + "'{5})";
                    }

                    string strTempSQL1 = string.Empty;
                    if (pintFormFlowApplicable == 0)
                    {
                        if (lintRandomization > 0 && pstrFromPage == "EDC")
                        {
                            strTempSQL1 = string.Format(strSQL, "CRFDATA", ",VERSIONID,CURRVERSIONID,SUBJECTSTATUS", "NULL", "NULL", "S", ",'" + pintVersionID + "','" + pintVersionID + "','Screening'");
                            strTempSQL1 = strTempSQL1.Replace("'NULL'", "NULL");
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strTempSQL1 = string.Format(strSQL, "CRFDATA", ",VERSIONID,CURRVERSIONID,SUBJECTSTATUS", pstrScreeningID, "to_date('" + pstrEnrollmentDate + "','DD-MON-YYYY HH24:MI')", "Q", ",'" + pintVersionID + "','" + pintVersionID + "','Enrolled'");
                        }
                        else
                        {
                            strTempSQL1 = string.Format(strSQL, "CRFDATA", ",VERSIONID,CURRVERSIONID,SUBJECTSTATUS", pstrScreeningID, "CONVERT(DATETIME,'" + pstrEnrollmentDate + "',110)", "Q", ",'" + pintVersionID + "','" + pintVersionID + "','Enrolled'");
                        }
                    }
                    else
                    {
                        if (pblnFlag == true)
                        {
                            strTempSQL1 = string.Format(strSQL, "CRFDATA", ",VERSIONID,CURRVERSIONID,SUBJECTSTATUS", "NULL", "NULL", "S", ",'" + pintVersionID + "','" + pintVersionID + "','Screening'");
                            strTempSQL1 = strTempSQL1.Replace("'NULL'", "NULL");
                        }
                        else
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            {
                                strTempSQL1 = string.Format(strSQL, "CRFDATA", ",VERSIONID,CURRVERSIONID,SUBJECTSTATUS", pstrScreeningID, "to_date('" + pstrEnrollmentDate + "','DD-MON-YYYY HH24:MI')", "Q", ",'" + pintVersionID + "','" + pintVersionID + "','Enrolled'");
                            }
                            else
                            {
                                strTempSQL1 = string.Format(strSQL, "CRFDATA", ",VERSIONID,CURRVERSIONID,SUBJECTSTATUS", pstrScreeningID, "CONVERT(DATETIME,'" + pstrEnrollmentDate + "',110)", "Q", ",'" + pintVersionID + "','" + pintVersionID + "','Enrolled'");
                            }
                        }
                    }
                    int intCRFData = pobjDBHelper.ExecuteNonQuery(strTempSQL1, dtrCreate);
                    #endregion "Insert into CRFDATA"

                    #region "Insert into CRFDATADEL"
                    if (pintFormFlowApplicable == 0)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strSQL = string.Format(strSQL, "CRFDATAFORDEL", "", pstrScreeningID, "to_date('" + pstrEnrollmentDate + "','DD-MON-YYYY HH24:MI')", "Q", "");
                        }
                        else
                        {
                            strSQL = string.Format(strSQL, "CRFDATAFORDEL", "", pstrScreeningID, "CONVERT(DATETIME,'" + pstrEnrollmentDate + "',110)", "Q", "");
                        }
                    }
                    else
                    {
                        strSQL = string.Format(strSQL, "CRFDATAFORDEL", "", "NULL", "NULL", "S", "");
                        strSQL = strSQL.Replace("'NULL'", "NULL");
                    }
                    int intCRFDataDel = pobjDBHelper.ExecuteNonQuery(strSQL, dtrCreate);
                    #endregion "Insert into CRFDATA"
                }

                //putting entries in crfvisits
                #region "Insert into CRFVISITS"
                strSQL = "";
                strSQL = "INSERT INTO CRFVISITS (CRFOBJECTID, VISITID, VISITNAME, VISITWINDOW, STATUS, NUMDAYSFROMENROLLMENT, ";
                strSQL += "VISITTYPE, REMINDERREQUIRED, LOCKSTATUS, CREATIONDETAILS, PREVSTATUS, VISITORDER, SUBVISITORDER) ";
                strSQL += "SELECT " + pstrCRFObjectID + ",VISITID,VISITNAME, VISITWINDOW,'{0}',DAYSFROMENROLLMENT,VISITTYPE,REMINDERREQUIRED,'O','','',VISITORDER,0 FROM ALLVISITLIST WHERE VISITTYPE {1} {2} AND VERSIONID=" + pintVersionID;
                if (pintFormFlowApplicable == 0)
                {
                    if (pstrFromPage == "PAPER")
                    {
                        strSQL = string.Format(strSQL, "E", "<4", "");
                    }
                    else
                    {
                        strSQL = string.Format(strSQL, "E", "<4", " AND VISITID <> 99");
                    }
                }
                else
                {
                    if (pstrFromPage == "EDC")
                    {
                        if (pblnFlag == true)
                        {
                            strSQL = string.Format(strSQL, "R", "=0", " AND VISITID <> 99");
                        }
                        else
                        {
                            strSQL = string.Format(strSQL, "R", ">0 AND VISITTYPE <4", " AND VISITID <> 99");
                        }
                    }
                    else
                    {
                        strSQL = string.Format(strSQL, "R", ">0 AND VISITTYPE <4", " AND VISITID <> 99");
                    }
                }
                int intCRFVisits = pobjDBHelper.ExecuteNonQuery(strSQL, dtrCreate);
                #endregion "Insert into CRFVISITS"

                #region "Insert into CRFVISITSECTIONS"
                strSQL = "";
                strSQL = "INSERT INTO CRFVISITSECTIONS (SECTIONID, VISITID, CRFOBJECTID,TABORDER, SECTIONNAME, SECTIONLABEL, ";
                strSQL += " REMINDERREQUIRED, STATUS, ISCURRENT, LOCKSTATUS, ";
                strSQL += "ESIGSTATUS, MONITORSTATUS, HASHKEY, CRFTRACKPAGESTATUS, PASSSTATUS, PREVSTATUS, QUERYCOMPLETE, PAGENO)";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL += "SELECT B.SECTIONID,C.VISITID ," + pstrCRFObjectID + ",A.TABORDER,B.SECTIONNAME,B.SECTIONLABEL,A.SECREMINDERREQUIRED,";
                    strSQL += "DECODE(B.OPTIONAL||B.HIDDEN,'00',{0},'10','O','01','K'),{1},'O',{2},'N','',{3},'','',0,B.PAGENO FROM ALLVISITSECTIONSLIST A, ALLSECTIONLIST B , ALLVISITLIST C WHERE A.SECTIONID = B.SECTIONID ";
                    strSQL += "AND A.VISITID = C.VISITID AND C.VISITTYPE {4} {5} AND A.VERSIONID=B.VERSIONID AND C.VERSIONID = B.VERSIONID  AND A.VERSIONID =C.VERSIONID AND C.VERSIONID = " + pintVersionID;
                }
                else
                {
                    strSQL += "SELECT B.SECTIONID,C.VISITID ," + pstrCRFObjectID + ",A.TABORDER,B.SECTIONNAME,B.SECTIONLABEL,A.SECREMINDERREQUIRED,";
                    strSQL += "CASE CAST(B.OPTIONAL AS VARCHAR) + CAST(B.HIDDEN AS VARCHAR) WHEN '00' THEN {0} WHEN '10' THEN 'O' WHEN '01' THEN 'K' END,{1},'O',{2},'N','',{3},'','',0,B.PAGENO FROM ALLVISITSECTIONSLIST A, ALLSECTIONLIST B , ALLVISITLIST C WHERE A.SECTIONID = B.SECTIONID ";
                    strSQL += "AND A.VISITID = C.VISITID AND C.VISITTYPE {4} {5} AND A.VERSIONID=B.VERSIONID AND C.VERSIONID = B.VERSIONID  AND A.VERSIONID =C.VERSIONID AND C.VERSIONID = " + pintVersionID;
                }

                if (pintFormFlowApplicable == 0)
                {
                    if (pstrFromPage == "PAPER")
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strSQL = string.Format(strSQL, "'M'", "DECODE(A.SECTIONID,0,0,1)", "'NA'", "DECODE(A.SECTIONID,0,'1','')", "<4", "");
                        }
                        else
                        {
                            strSQL = string.Format(strSQL, "'M'", "CASE A.SECTIONID WHEN 0 THEN 0 ELSE 1 END", "'NA'", "CASE A.SECTIONID WHEN 0 THEN 1 ELSE NULL END", "<4", "");
                        }
                    }
                    else
                    {
                        strSQL = string.Format(strSQL, "'M'", "1", "B.ESIGREQ", "''", "<4", " AND C.VISITID <> 99");
                    }
                }
                else
                {
                    if (pstrFromPage == "EDC")
                    {
                        if (pblnFlag == true)
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            {
                                strSQL = string.Format(strSQL, "DECODE(A.SECTIONID," + pstrLastSectionID + ",'M','N')", "DECODE(A.SECTIONID," + pstrLastSectionID + ",0,1)", "B.ESIGREQ", "''", "=0", " AND C.VISITID <> 99");
                            }
                            else
                            {
                                strSQL = string.Format(strSQL, "CASE A.SECTIONID WHEN " + pstrLastSectionID + " THEN 'M' ELSE 'N' END", "CASE A.SECTIONID WHEN " + pstrLastSectionID + " THEN 0 ELSE 1 END", "B.ESIGREQ", "''", "=0", " AND C.VISITID <> 99");
                            }
                        }
                        else
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            {
                                strSQL = string.Format(strSQL, "DECODE(A.SECTIONID," + pstrLastSectionID + ",'M','N')", " DECODE(A.VISITID, " + pstrLastVisitID + ", DECODE(A.SECTIONID," + pstrLastSectionID + ",0,1),1)", "B.ESIGREQ", "''", " >0 AND VISITTYPE <4 ", "  AND C.VISITID <> 99");
                            }
                            else
                            {
                                strSQL = string.Format(strSQL, "CASE A.SECTIONID WHEN " + pstrLastSectionID + "THEN 'M' ELSE 'N' END", " CASE A.VISITID WHEN " + pstrLastVisitID + " THEN CASE A.SECTIONID WHEN " + pstrLastSectionID + " THEN 0 ELSE 1 END ELSE 1 END ", "B.ESIGREQ", "''", " >0 AND VISITTYPE <4 ", "  AND C.VISITID <> 99");
                            }
                        }
                    }
                    else
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strSQL = string.Format(strSQL, "DECODE(A.SECTIONID," + pstrLastSectionID + ",'M','N')", "DECODE(A.SECTIONID," + pstrLastSectionID + ",0,1)", "B.ESIGREQ", "''", " >0 AND VISITTYPE <4 ", "  AND C.VISITID <> 99");
                        }
                        else
                        {
                            strSQL = string.Format(strSQL, "CASE A.SECTIONID WHEN " + pstrLastSectionID + " THEN 'M' ELSE 'N' END", "CASE A.SECTIONID WHEN " + pstrLastSectionID + " THEN 0 ELSE 1 END", "B.ESIGREQ", "''", " >0 AND VISITTYPE <4 ", "  AND C.VISITID <> 99");
                        }
                    }
                }
                int intCRFVisitSections = pobjDBHelper.ExecuteNonQuery(strSQL, dtrCreate);
                #endregion "Insert into CRFVISITSECTIONS"

                #region "Insert into ESIGINFO"
                if (pstrFromPage == "EDC")
                {
                    strSQL = "";
                    strSQL = "INSERT INTO ESIGINFO (CRFOBJECTID,VISITID,SECTIONID,CONTEXT)";
                    strSQL += "SELECT " + pstrCRFObjectID + ",NULL, NULL, ESIGTEXT FROM DEPLOYEDFORMSECDTLS WHERE ESIGREQ = 'RQ' AND VERSIONID=" + pintVersionID;
                    strSQL += "UNION ";
                    strSQL += "SELECT " + pstrCRFObjectID + ",A.VISITID, B.SECTIONID, ESIGTEXT FROM ALLVISITSECTIONSLIST A, ALLSECTIONLIST B, ALLVISITLIST C WHERE A.SECTIONID = B.SECTIONID ";
                    strSQL += "AND A.VISITID = C.VISITID AND C.VISITID <> 99 AND C.VISITTYPE {0} AND ESIGREQ = 'RQ' AND A.VERSIONID=B.VERSIONID AND C.VERSIONID = B.VERSIONID  AND A.VERSIONID =C.VERSIONID AND C.VERSIONID = " + pintVersionID;
                    if (pintFormFlowApplicable == 0)
                    {
                        strSQL = string.Format(strSQL, "<4");
                    }
                    else
                    {
                        if (pblnFlag == true)
                        {
                            strSQL = string.Format(strSQL, "=0");
                        }
                        else
                        {
                            strSQL = string.Format(strSQL, ">0 AND VISITTYPE <4");
                        }
                    }
                    int intEsigInfo = pobjDBHelper.ExecuteNonQuery(strSQL, dtrCreate);
                }
                #endregion "Insert into ESIGINFO"

                #region "Update Hidden & Optional Sections"
                if (!pstrOptionalSections.Equals(""))
                {
                    strSQL = "";
                    string[] arrOptSec = pstrOptionalSections.Split(',');
                    for (int sec = 0; sec < arrOptSec.Length; sec++)
                    {
                        strSQL = "SELECT HIDDEN FROM ALLSECTIONLIST WHERE SECTIONID = " + arrOptSec[sec] + " AND VERSIONID=" + pintVersionID;
                        string strHiddenSec = pobjDBHelper.ExecuteScalar(strSQL).ToString();

                        strSQL = "UPDATE CRFVISITSECTIONS SET STATUS = ";
                        if (strHiddenSec == "1")
                            strSQL += "'K' ";
                        else
                            strSQL += "'M' ";
                        strSQL += " WHERE CRFOBJECTID= " + pstrCRFObjectID + " AND SECTIONID = " + arrOptSec[sec];
                        int intHiddenOptional = pobjDBHelper.ExecuteNonQuery(strSQL, dtrCreate);
                    }
                }
                #endregion "Update Hidden & Optional Sections"


                GlobalizationManager objGlobal = new GlobalizationManager();
                string strResourceDesc = string.Empty;
                string strSubInitials = objGlobal.GetResourceLabel(pstrLanguage, "RES_LBL_SUBJECTINITIALS", ref strResourceDesc);
                string strSiteID = objGlobal.GetResourceLabel(pstrLanguage, "RES_LBL_RPTSITEID", ref strResourceDesc);
                string strCreatedDate = objGlobal.GetResourceLabel(pstrLanguage, "RES_LBL_RPTCREATEDDATE", ref strResourceDesc);
                strCreatedDate = strCreatedDate.TrimEnd(':');
                string strSubID = objGlobal.GetResourceLabel(pstrLanguage, "RES_LBL_SUBJECTID", ref strResourceDesc);
                string strEnrollmentDate = objGlobal.GetResourceLabel(pstrLanguage, "RES_LBL_UPDSUBDTLS_ENROLMNTDATE", ref strResourceDesc);

                objAuditTrails.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, "", "", "", "", Convert.ToString(pintVersionID), pstrLoginID, "A", "DeskTop", pstrInitials, "", "RES_LBL_INITIALENTRY", strSubInitials, pobjDBHelper, dtrCreate);
                objAuditTrails.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, "", "", "", "", Convert.ToString(pintVersionID), pstrLoginID, "A", "DeskTop", pstrSiteID, "", "RES_LBL_INITIALENTRY", strSiteID, pobjDBHelper, dtrCreate);
                objAuditTrails.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, "", "", "", "", Convert.ToString(pintVersionID), pstrLoginID, "A", "DeskTop", pstrEnrollmentDate, "", "RES_LBL_INITIALENTRY", strCreatedDate, pobjDBHelper, dtrCreate);
                objAuditTrails.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, "", "", "", "", Convert.ToString(pintVersionID), pstrLoginID, "A", "DeskTop", pstrScreeningID, "", "RES_LBL_INITIALENTRY", strSubID, pobjDBHelper, dtrCreate);
                if (pintFormFlowApplicable == 0)
                {
                    objAuditTrails.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, "", "", "", "", Convert.ToString(pintVersionID), pstrLoginID, "A", "DeskTop", pstrScreeningID, "", "RES_LBL_ENROLLMENT", strSubID, pobjDBHelper, dtrCreate);
                }
                else
                {
                    objAuditTrails.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, "", "", "", "", Convert.ToString(pintVersionID), pstrLoginID, "A", "DeskTop", pstrEnrollmentDate, "", "RES_LBL_ENROLLMENT", strEnrollmentDate, pobjDBHelper, dtrCreate);
                }

                strSQL = "";
                strSQL = "UPDATE SITE SET STATUS='A' WHERE SITEID='" + pstrSiteID + "' AND STATUS='O'";
                int intResult = pobjDBHelper.ExecuteNonQuery(strSQL, dtrCreate);

                ////Updating the pstrCRFOBJECTID into the RANDPLAN Table 
                ////Select Top 1 Randid from Randplan where crfobjectid is null;
                //int lintRandID = Convert.ToInt32(pobjDBHelper.ExecuteScalar("SELECT TOP 1 RANDID FROM RANDPLAN WHERE CRFOBJECTID IS NULL", dtrCreate));
                //if (lintRandID > 0)
                //{
                //    //Update the CRFOBJECTID into the corresponding RandPlan
                //    //Update RANDPLAN SET CRFOBJECTID = 1 where RANDID = 1;
                //    strSQL = "UPDATE RANDPLAN SET CRFOBJECTID='" + pstrCRFObjectID + "' WHERE RANDID = " + lintRandID.ToString();
                //    intResult = pobjDBHelper.ExecuteNonQuery(strSQL, dtrCreate);
                //}
            }
            catch (Exception ExCreateSubject)
            {
                AccLogHandler.LogException(pstrTrialName, ExCreateSubject);
                string strDescriptions = "Failed to create a subject on Screening Date " + pstrScreeningID + " at Site " + pstrSiteID + " with Initials " + pstrInitials;
                objAuditTrails.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, "", "", "", "", "", pstrLoginID, "E", "DeskTop", "", "", strDescriptions, "", pobjDBHelper, dtrCreate);
            }
            finally
            {
                objAuditTrails = null;
            }
        }
        public void DisQualifySubject(string pstrTrialName, string strLanguage, string pstrCRFObjectID, string pstrVersionID, string pstrLoginID, string pstrDeviceType, string pstrComments)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection objConn = objDBHelper.GetConnObject();
            IDbTransaction objTrans = null;
            CRFHandler objCRFHandler = new CRFHandler();
            string strSQL = string.Empty;
            DataTable dtblQuery = new DataTable();
            string strFinalStatus = string.Empty;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            try
            {
                objTrans = objConn.BeginTransaction();
                Query objQuery = new Query();
                strFinalStatus = objQuery.GetFinalQueryStatus(pstrTrialName, "E", objDBHelper);
                strQuery.Length = 0;
                strQuery.Append("UPDATE QUERYMASTER SET PREVSTATUS = STATUS,STATUS='F' WHERE QUERYMASTER.QUERYID IN ");
                strQuery.Append("(SELECT QD.QUERYID FROM QUERYDETAILS QD, QUERYMASTER QM WHERE QD.CRFOBJECTID ='" + pstrCRFObjectID + "'");
                strQuery.Append("AND QM.STATUS NOT IN ('" + strFinalStatus + "') AND QM.QUERYID = QD.QUERYID)");
                int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), objTrans);

                strQuery.Length = 0;
                strQuery.Append("SELECT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID ='" + pstrCRFObjectID + "'");
                dtblQuery = objDBHelper.FillDataTable(strQuery.ToString());

                for (int intQry = 0; intQry < dtblQuery.Rows.Count; intQry++)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES( ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'), ");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strUTCDateTime + "'), ");
                    strQuery.Append("'" + dtblQuery.Rows[intQry]["QUERYID"].ToString() + "',");
                    strQuery.Append("'Closed when subject failed screening','Query Closed','" + pstrLoginID + "')");
                    int intResult1 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), objTrans);
                }

                strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS,PREVSUBJECTSTATUS=SUBJECTSTATUS, STATUS = 'T',SUBJECTSTATUS='Screen Failure' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                objDBHelper.ExecuteNonQuery(strSQL, objTrans);
                objCRFHandler.CreateAuditTrail(pstrTrialName, strLanguage, pstrCRFObjectID, string.Empty, string.Empty, string.Empty, string.Empty,
                                               string.Empty, pstrLoginID, "F", pstrDeviceType, "", "", "RES_LBL_DISQUALIFIED", pstrComments,
                                               objDBHelper, objTrans);
                objTrans.Commit();
            }
            catch (Exception exDisQualifySubject)
            {
                objTrans.Rollback();
                throw exDisQualifySubject;
            }
            finally
            {
                objDBHelper = null;
            }
        }

        public void ReinstateSubject(string pstrTrialName, string pstrCRFObjectID, string pstrVersionID, string pstrLoginID, string pstrDeviceType)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            CRFHandler objCRFHandler = new CRFHandler();
            string strSQL = string.Empty;
            DataTable dtblQuery = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            IDbTransaction objTrans = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            try
            {
                strQuery.Append("UPDATE QUERYMASTER SET STATUS = PREVSTATUS, PREVSTATUS = 'F'  WHERE QUERYID IN ");
                strQuery.Append("(SELECT DISTINCT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = " + pstrCRFObjectID);
                strQuery.Append(")");
                int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), objTrans);


                // Insert into Query Auditrail table - QUERYTRAILS
                strQuery.Length = 0;
                strQuery.Append("(SELECT DISTINCT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = " + pstrCRFObjectID);
                strQuery.Append(")");
                dtblQuery = objDBHelper.FillDataTable(strQuery.ToString());
                foreach (DataRow dRow in dtblQuery.Rows)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES(");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strUTCDateTime + "')");

                    strQuery.Append(",'" + dRow["QUERYID"].ToString() + "',");
                    strQuery.Append("'',");
                    strQuery.Append("'',");
                    strQuery.Append("'" + pstrLoginID + "')");
                    objDBHelper.ExecuteNonQuery(strQuery.ToString(), objTrans);
                }

                strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS,SUBJECTSTATUS=PREVSUBJECTSTATUS,PREVSUBJECTSTATUS = 'Screen Failure', STATUS = PREVSTATUS  WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                objDBHelper.ExecuteNonQuery(strSQL);
                // objCRFHandler.CreateAuditTrail(pstrTrialName, pstrCRFObjectID, string.Empty, string.Empty, string.Empty, string.Empty,
                //                               string.Empty, pstrLoginID, "U", pstrDeviceType, "", "", "Subject Re-instated", "Subject Re-instated",
                //                               null, null);
            }
            catch (Exception exReinstateSubject)
            {
                throw exReinstateSubject;
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : ChangeDateFormat
       Description : This method used to change the date format as per config file.
       Author : SARANYADEVI G
       Arguments : pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrTableName
       Returns : string
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public string ChangeDateFormat(string pstrTrialName, string pstrEDate)
        {
            string strDateFormat = string.Empty;
            Common objCommon = new Common();
            string strValues = string.Empty;
            string strScreeningDateFormat = string.Empty;
            string[] strarrDateParts = null;
            string strMonth = string.Empty;
            string strDate = string.Empty;
            string strFinalDate = string.Empty;
            string strFinalYear = string.Empty;
            string strFinalMonth = string.Empty;
            try
            {
                objCommon.GetInfoFromConfigFile(pstrTrialName, ref strValues);
                string[] strarrVal = strValues.Split('&');
                strScreeningDateFormat = strarrVal[6];
                strarrDateParts = pstrEDate.Split('-');
                strFinalDate = strarrDateParts[0];
                strFinalYear = strarrDateParts[2];
                switch (strarrDateParts[1])
                {
                    case "Jan":
                        strMonth = "1";
                        break;
                    case "Feb":
                        strMonth = "2";
                        break;
                    case "Mar":
                        strMonth = "3";
                        break;
                    case "Apr":
                        strMonth = "4";
                        break;
                    case "May":
                        strMonth = "5";
                        break;
                    case "Jun":
                        strMonth = "6";
                        break;
                    case "Jul":
                        strMonth = "7";
                        break;
                    case "Aug":
                        strMonth = "8";
                        break;
                    case "Sep":
                        strMonth = "9";
                        break;
                    case "Oct":
                        strMonth = "10";
                        break;
                    case "Nov":
                        strMonth = "11";
                        break;
                    case "Dec":
                        strMonth = "12";
                        break;
                }

                if (strScreeningDateFormat == "DD/MM/YYYY")
                {
                    strDateFormat = strFinalDate + "/" + strMonth + "/" + strFinalYear;
                }
                else if (strScreeningDateFormat == "MM/DD/YYYY")
                {
                    strDateFormat = strMonth + "/" + strFinalDate + "/" + strFinalYear;
                }
                else if (strScreeningDateFormat == "DD-MON-YYYY")
                {
                    strDateFormat = pstrEDate;
                }
                else if (strScreeningDateFormat == "YYYY/MM/DD")
                {
                    strDateFormat = strFinalYear + "/" + strMonth + "/" + strFinalDate;
                }
                strDateFormat = strDateFormat + "&" + strScreeningDateFormat;
            }
            catch (Exception ExChangeDateFormat)
            {
                AccLogHandler.LogException(pstrTrialName, ExChangeDateFormat);
            }
            finally
            {
                objCommon = null;
            }
            return strDateFormat;
        }
        public void GetSubjectSiteType(string pstrTrialName, string pstrCrfobjectID, ref string strSiteType)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strSQL = "SELECT SITETYPE FROM SITE S,CRFDATA C WHERE C.CRFOBJECTID = " + pstrCrfobjectID + " AND S.SITEID = C.SITEID";
                strSiteType = objDBHelper.ExecuteScalar(strSQL).ToString();
            }
            catch (Exception ExGetSubjectSiteType)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSubjectSiteType);
            }
        }

        public string GetSubjectVersion(string pstrTrialName, string pstrCrfobjectID)
        {
            string strSQL = string.Empty;
            string strVersionID = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strSQL = "SELECT CURRVERSIONID FROM CRFDATA WHERE CRFOBJECTID = " + pstrCrfobjectID;
                strVersionID = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                return strVersionID;
            }
            catch (Exception ExGetSubjectVersion)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSubjectVersion);
                return null;
            }
            
        }

        public string GetSubjectEsigStatus(string pstrTrialName, string pstrCrfobjectID)
        {
            string strSQL = string.Empty;
            string SubjectEsigStatus = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strSQL = "SELECT ESIGSTATUS FROM CRFDATA WHERE CRFOBJECTID = " + pstrCrfobjectID;
                SubjectEsigStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                return SubjectEsigStatus;
            }
            catch (Exception GetSubjectEsigStatus)
            {
                AccLogHandler.LogException(pstrTrialName, GetSubjectEsigStatus);
                return null;
            }
        }

        public void EnrollSubject(string pstrTrialName, string pstrCRFObjectID, string pstrSiteID,
                         string pstrSubjectID, string pstrEnrollmentDate, string pstrVersionID)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
            IDbConnection objConn = objDBHelper.GetConnObject();
            IDbTransaction objTrans = null;
            SectionManagement objSecMgmt = new SectionManagement();
            try
            {
                string strOptionalSections = GetOptionalSections(pstrTrialName, pstrSiteID, pstrVersionID);


                string strSQL = "UPDATE CRFDATA SET STATUS='Q',SUBJECTSTATUS='Enrolled', SUBJECTID = '" + pstrSubjectID + "', ENROLLMENTDATE = ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL += "to_date('" + pstrEnrollmentDate + "','DD-MON-YYYY HH24:MI') ";
                }
                else
                {
                    strSQL += "CONVERT(DATETIME,'" + pstrEnrollmentDate + "',110) ";
                }
                strSQL += " WHERE CRFOBJECTID= '" + pstrCRFObjectID + "'";
                objTrans = objConn.BeginTransaction();
                objDBHelper.ExecuteNonQuery(strSQL, objTrans);

                strSQL = "INSERT INTO CRFVISITS (CRFOBJECTID, VISITID, VISITNAME, VISITWINDOW, STATUS, NUMDAYSFROMENROLLMENT, ";
                strSQL += "VISITTYPE, REMINDERREQUIRED, LOCKSTATUS, PREVSTATUS, VISITORDER, SUBVISITORDER) ";
                strSQL += "SELECT " + pstrCRFObjectID + ",VISITID,VISITNAME, VISITWINDOW,'N',DAYSFROMENROLLMENT,VISITTYPE,REMINDERREQUIRED," +
                          "'O',NULL,VISITORDER,0 FROM ALLVISITLIST WHERE VISITTYPE >0 AND VISITTYPE < 3 AND VISITID <> 99 AND VERSIONID=" + pstrVersionID;

                objDBHelper.ExecuteNonQuery(strSQL, objTrans);

                strSQL = "INSERT INTO CRFVISITS (CRFOBJECTID, VISITID, VISITNAME, VISITWINDOW, STATUS, NUMDAYSFROMENROLLMENT, ";
                strSQL += "VISITTYPE, REMINDERREQUIRED, LOCKSTATUS, PREVSTATUS, VISITORDER, SUBVISITORDER) ";
                strSQL += "SELECT " + pstrCRFObjectID + ",VISITID,VISITNAME, VISITWINDOW,'E',DAYSFROMENROLLMENT,VISITTYPE,REMINDERREQUIRED," +
                          "'O',NULL,VISITORDER,0 FROM ALLVISITLIST WHERE VISITTYPE =3  AND VISITID <> 99 AND VERSIONID=" + pstrVersionID;

                objDBHelper.ExecuteNonQuery(strSQL, objTrans);

                strSQL = "INSERT INTO CRFVISITSECTIONS (SECTIONID, VISITID, CRFOBJECTID, ";
                strSQL += "REMINDERREQUIRED, STATUS, ISCURRENT, LOCKSTATUS,  ";
                strSQL += "ESIGSTATUS, MONITORSTATUS, HASHKEY, CRFTRACKPAGESTATUS, PASSSTATUS, PREVSTATUS, QUERYCOMPLETE, PAGENO,SECTIONLABEL,SECTIONNAME,TABORDER)";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL += "SELECT B.SECTIONID,C.VISITID ," + pstrCRFObjectID + ",REMINDERREQUIRED,";
                    strSQL += "DECODE(B.OPTIONAL||B.HIDDEN,'00','N','10','O','01','K'),1,'O',B.ESIGREQ,'N',NULL,NULL,NULL,NULL,0,B.PAGENO,B.SECTIONLABEL,B.SECTIONNAME,A.TABORDER FROM ALLVISITSECTIONSLIST A, ALLSECTIONLIST B , ALLVISITLIST C WHERE A.SECTIONID = B.SECTIONID ";
                    strSQL += "AND A.VISITID = C.VISITID AND C.VISITTYPE >0 AND C.VISITTYPE < 4 AND C.VISITID <> 99 AND A.VERSIONID=B.VERSIONID AND C.VERSIONID = B.VERSIONID  AND A.VERSIONID =C.VERSIONID AND C.VERSIONID = " + pstrVersionID;
                }
                else
                {
                    strSQL += "SELECT B.SECTIONID,C.VISITID ," + pstrCRFObjectID + ",REMINDERREQUIRED,";
                    strSQL += "CASE CAST(B.OPTIONAL AS VARCHAR) + CAST(B.HIDDEN AS VARCHAR) WHEN '00' THEN 'N' WHEN '10' THEN 'O' WHEN '01' THEN 'K' END,1,'O',B.ESIGREQ,'N',NULL,NULL,NULL,NULL,0,B.PAGENO,B.SECTIONLABEL,B.SECTIONNAME,A.TABORDER FROM ALLVISITSECTIONSLIST A, ALLSECTIONLIST B , ALLVISITLIST C WHERE A.SECTIONID = B.SECTIONID ";
                    strSQL += "AND A.VISITID = C.VISITID AND C.VISITTYPE >0 AND C.VISITTYPE < 4 AND C.VISITID <> 99 AND A.VERSIONID=B.VERSIONID AND C.VERSIONID = B.VERSIONID  AND A.VERSIONID =C.VERSIONID AND C.VERSIONID = " + pstrVersionID;
                }

                objDBHelper.ExecuteNonQuery(strSQL, objTrans);

                strSQL = "INSERT INTO ESIGINFO (CRFOBJECTID,VISITID,SECTIONID,CONTEXT)";
                //strSQL += "SELECT " + pstrCRFObjectID + ",NULL, NULL, ESIGTEXT FROM DEPLOYEDFORMSECDTLS WHERE ESIGREQ = 'RQ' AND VERSIONID=" + pstrVersionID;
                //strSQL += "UNION ";
                strSQL += "SELECT " + pstrCRFObjectID + ",A.VISITID, B.SECTIONID, ESIGTEXT FROM ALLVISITSECTIONSLIST A, ALLSECTIONLIST B, ALLVISITLIST C WHERE A.SECTIONID = B.SECTIONID ";
                strSQL += "AND A.VISITID = C.VISITID AND C.VISITID <> 99 AND C.VISITTYPE >0 AND C.VISITTYPE < 4 AND ESIGREQ = 'RQ' AND A.VERSIONID=B.VERSIONID AND C.VERSIONID = B.VERSIONID  AND A.VERSIONID =C.VERSIONID AND C.VERSIONID = " + pstrVersionID;

                objDBHelper.ExecuteNonQuery(strSQL, objTrans);


                if (!strOptionalSections.Equals(""))
                {
                    strSQL = "";
                    string[] arrOptSec = strOptionalSections.Split(',');
                    for (int sec = 0; sec < arrOptSec.Length; sec++)
                    {
                        strSQL = "SELECT HIDDEN FROM ALLSECTIONLIST WHERE SECTION_ID = " + arrOptSec[sec] + " AND VERSIONID=" + pstrVersionID;
                        string strHiddenSec = objDBHelper.ExecuteScalar(strSQL).ToString();

                        strSQL = "UPDATE CRFVISITSECTIONS SET STATUS = ";
                        if (strHiddenSec == "1")
                            strSQL += "'K' ";
                        else
                            strSQL += "'N' ";
                        strSQL += " WHERE CRFOBJECTID= " + pstrCRFObjectID + " AND SECTIONID = " + arrOptSec[sec];
                        objDBHelper.ExecuteNonQuery(strSQL, objTrans);
                    }
                }

                strSQL = "SELECT VISITID FROM CRFVISITS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITORDER = 2";
                object objVisitID = objDBHelper.ExecuteScalar(strSQL, objTrans);
                if (objVisitID != null)
                {
                    strSQL = "SELECT SECTIONID FROM CRFVISITSECTIONS WHERE  CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID=" + objVisitID.ToString() +
                            " AND STATUS NOT IN('O','K') ORDER BY TABORDER ASC";
                    object objSectionID = objDBHelper.ExecuteScalar(strSQL, objTrans);

                    if (objSectionID != null)
                        objSecMgmt.UpdateCurrentSection(pstrTrialName, pstrCRFObjectID, objVisitID.ToString(), objSectionID.ToString(), objDBHelper, objTrans);
                }

                objTrans.Commit();
            }
            catch (Exception exEnrollSubject)
            {
                objTrans.Rollback();
                AccLogHandler.LogException(pstrTrialName, exEnrollSubject);
            }
        }
        public void GetMonitorStatus(string pstrFromPage, string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, ref string pstrSectionMonitorStatus, ref string pstrMonitorStatus)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblTableName = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Length = 0;
                strQuery.Append("SELECT MONITORSTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'");
                pstrSectionMonitorStatus = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));

                strQuery.Length = 0;
                switch (pstrFromPage)
                {
                    case "SECTION":
                        strQuery.Append("SELECT MONITORSTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'");
                        break;
                    case "FIELD":
                        if (pstrFieldID != "")
                        {
                            if (pstrRowID == "0")
                            {
                                strQuery.Append("SELECT MONITORSTATUS FROM FIELDMONITOR WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "'");
                            }
                            else
                            {
                                strQuery.Append("SELECT MONITORSTATUS FROM MRFIELDMONITOR WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "' AND MR_ROWID='" + pstrRowID + "'");
                            }
                        }
                        break;
                    case "ROW":
                        strQuery.Length = 0;
                        strQuery.Append("SELECT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID='" + pstrSectionID + "'");
                        dtblTableName = new DataTable();
                        dtblTableName = objDBHelper.FillDataTable(strQuery.ToString());

                        strQuery.Length = 0;
                        strQuery.Append("SELECT MONITORSTATUS FROM " + dtblTableName.Rows[0]["TABLENAME"].ToString() + " WHERE CRFOBJECTID ='" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID ='" + pstrRowID + "'");
                        break;
                }
                pstrMonitorStatus = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
            }
            catch (Exception ExGetMonitorStatus)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetMonitorStatus);
            }
            finally
            {
                if (dtblTableName != null)
                    dtblTableName.Dispose();
            }
        }
        public void IsCRFDeployed(string pstrTrialName, ref int intCRFDeployed)
        {
            StringBuilder strQuery = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(FORMTYPE) FROM DEPLOYEDFORMDTLS");
                intCRFDeployed = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
            }
            catch (Exception ExIsCRFDeployed)
            {
                AccLogHandler.LogException(pstrTrialName, ExIsCRFDeployed);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetInCompleteSubjectList
        Description : To List InComplete Subject List for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords, pstrFromPage
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetInCompleteSubjectList(string pstrTrialName, string pstrAdditionalWhereCondition, int pintStartNum, int pintEndNum, ref int intTotalRecords, string pstrLoginID, char pchrSelected)
        {
            DataTable ldtblSubjects = new DataTable();
            StringBuilder lstrSelectQuery = new StringBuilder();
            string lstrCountQuery = string.Empty;
            int lintQCFinal = 0;
            string lstrQueryStatus = "'F','J'";
            string lstrSiteIds = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                User objUser = new User();
                objDBHelper = new DBHelper(pstrTrialName);
                lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrLoginID);
                lstrSelectQuery.Append("SELECT ISCHECKED FROM QUERYWORKFLOW WHERE STATUS = 'E'");
                lintQCFinal = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSelectQuery.ToString()));
                if (lintQCFinal == 1)
                    lstrQueryStatus = lstrQueryStatus + ",'E'";
                else
                    lstrQueryStatus = lstrQueryStatus + ",'S'";
                lstrSelectQuery.Length = 0;
                lstrSelectQuery.Append("SELECT SITEID, SITEIDENTIFIER, CRFOBJECTID, SUBJECTID, SUBJECTINITIALS, SUBJECTSTATUS,QRYCOUNT, RANK FROM ");
                lstrSelectQuery.Append("(SELECT SITEID, SITEIDENTIFIER, CRFOBJECTID, SUBJECTID, SUBJECTINITIALS, SUBJECTSTATUS,QRYCOUNT, row_number() over(Order BY SITEIDENTIFIER ASC) as Rank FROM ");
                lstrSelectQuery.Append("(SELECT  DISTINCT CRFDATA.SITEID, SITE.SITEIDENTIFIER,CRFDATA.CRFOBJECTID, ");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery.Append("NVL");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery.Append("ISNULL");
                lstrSelectQuery.Append("(SUBJECTID, SCREENINGID) AS SUBJECTID, SUBJECTINITIALS, ");
                lstrSelectQuery.Append("CRFDATA.SUBJECTSTATUS ,count(QUERYMASTER.QUERYID) as QRYCOUNT FROM ");
                lstrSelectQuery.Append("CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ");
                lstrSelectQuery.Append("LEFT OUTER JOIN QUERYDETAILS ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID ");
                lstrSelectQuery.Append("LEFT OUTER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID ");
                if (pchrSelected != 'M')
                {
                    lstrSelectQuery.Append("INNER JOIN CRFVISITS ON CRFVISITS.CRFOBJECTID = CRFDATA.CRFOBJECTID ");
                    lstrSelectQuery.Append("INNER JOIN CRFVISITSECTIONS ON CRFVISITSECTIONS.CRFOBJECTID = CRFDATA.CRFOBJECTID ");
                    lstrSelectQuery.Append("AND CRFVISITSECTIONS.VISITID = CRFVISITS.VISITID AND CRFVISITSECTIONS.FORCECOMPLETE = 'Y' ");
                }
                if (pchrSelected == 'M')
                {
                    lstrSelectQuery.Append("AND QUERYMASTER.STATUS NOT IN (" + lstrQueryStatus + ") ");
                    /*Allow deleted sections to markcomplete*/
                    lstrSelectQuery.Append("INNER JOIN CRFVISITSECTIONS ON CRFVISITSECTIONS.CRFOBJECTID = CRFDATA.CRFOBJECTID AND CRFVISITSECTIONS.STATUS NOT IN ('I','C','O','K') ");
                    //lstrSelectQuery.Append("INNER JOIN CRFVISITSECTIONS ON CRFVISITSECTIONS.CRFOBJECTID = CRFDATA.CRFOBJECTID AND CRFVISITSECTIONS.STATUS NOT IN ('I','C','H','O','K') ");
                }
                lstrSelectQuery.Append("WHERE SITE.SITETYPE = 'E' ");

                if (pchrSelected == 'M')
                {
                    lstrSelectQuery.Append("AND (UPPER(SUBJECTSTATUS) like UPPER('ENROLLED') OR UPPER(SUBJECTSTATUS) like UPPER('SCREEN FAILURE') OR UPPER(SUBJECTSTATUS) like UPPER('SIGNATURE REQUIRED')");
                    lstrSelectQuery.Append("OR UPPER(SUBJECTSTATUS) like UPPER('SCREENING')) AND ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery.Append("NVL");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery.Append("ISNULL");
                    lstrSelectQuery.Append("(CRFDATA.FORCECOMPLETE,' ') <> 'Y' ");
                }
                //else
                //{
                //    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                //        lstrSelectQuery.Append(" AND NVL");
                //    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                //        lstrSelectQuery.Append(" AND ISNULL");
                //    lstrSelectQuery.Append("(FORCECOMPLETE,' ') = 'Y'");
                //}

                if (pstrAdditionalWhereCondition.Length > 0)
                    lstrSelectQuery.Append(pstrAdditionalWhereCondition);

                if (lstrSiteIds != "-10000")
                {
                    lstrSelectQuery.Append(" AND SITE.SITEID IN(" + lstrSiteIds + ") ");
                }
                lstrSelectQuery.Append(" group by CRFDATA.SITEID, SITE.SITEIDENTIFIER,CRFDATA.CRFOBJECTID, SCREENINGID,SUBJECTID,SUBJECTINITIALS, CRFDATA.SUBJECTSTATUS ");

                lstrSelectQuery.Append(") A ) B ");
                lstrCountQuery = "SELECT COUNT(*) AS COUNT FROM(";
                lstrCountQuery = lstrCountQuery + lstrSelectQuery.ToString();
                lstrCountQuery = lstrCountQuery + ") C";
                lstrSelectQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                lstrSelectQuery.Append(" ORDER BY RANK ASC ");
                ldtblSubjects = objDBHelper.FillDataTable(lstrSelectQuery.ToString());
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrCountQuery));

            }
            catch (Exception ExGetInCompleteSubjectList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetInCompleteSubjectList);
            }
            finally
            {
            }
            return ldtblSubjects;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSubjectForceCompleteStatus
        Description : To get force complete status for a subject
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintCRFObjectID, pchrForceCompleteStatus
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetSubjectForceCompleteStatus(string pstrTrialName, int pintCRFObjectID, ref char pchrForceCompleteStatus)
        {
            string lstrSelectQuery = string.Empty;
            try
            {
                lstrSelectQuery = "SELECT ";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + " NVL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + " ISNULL";
                lstrSelectQuery = lstrSelectQuery + "(FORCECOMPLETE,' ') AS FORCECOMPLETE FROM CRFDATA WHERE CRFOBJECTID = " + pintCRFObjectID.ToString();
                pchrForceCompleteStatus = Convert.ToChar(objDBHelper.ExecuteScalar(lstrSelectQuery));
            }
            catch (Exception ExGetSubjectForceCompleteStatus)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSubjectForceCompleteStatus);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSectionForceCompleteStatus
        Description : To get force complete status for a subject
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintCRFObjectID, pintVisitID, pintSectionID, pchrForceCompleteStatus
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetSectionForceCompleteStatus(string pstrTrialName, int pintCRFObjectID, int pintVisitID, int pintSectionID, ref string pchrForceCompleteStatus)
        {
            string lstrSelectQuery = string.Empty;
            try
            {
                lstrSelectQuery = "SELECT ";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + " NVL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + " ISNULL";
                lstrSelectQuery = lstrSelectQuery + "(FORCECOMPLETE,' ') AS FORCECOMPLETE FROM CRFVISITSECTIONS WHERE CRFOBJECTID = " + pintCRFObjectID.ToString() + " AND VISITID = " + pintVisitID.ToString() + " AND SECTIONID = " + pintSectionID.ToString();
                pchrForceCompleteStatus = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
            }
            catch (Exception ExGetSubjectForceCompleteStatus)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSubjectForceCompleteStatus);
            }
        }      
    
                /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetRandomizationParameters
        Description : To get Randomization parameters
        Author : GOWRISHANKAR S
        Arguments : string pstrTrialName, ref DataTable pdtblRandomParameters, ref DataTable pdtblWeights
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetRandomizationParameters(string pstrTrialName, ref DataTable pdtblRandomParameters, ref DataTable pdtblWeights, ref DataTable pdtblPermutationsType)
        {
            string lstrSelectQuery = string.Empty;
            string lstrReplace = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                lstrSelectQuery = "SELECT {0}(NOOFSUBJECTS,' ') AS NOOFSUBJECTS, {0}(NOOFTREATMENTORARMS,' ') AS NOOFTREATMENTORARMS, {0}(NOOFSETSORBLOCKS,' ') AS NOOFSETSORBLOCKS, {0}(PERMUTATIONS,' ') AS PERMUTATIONS FROM RANDOMIZATIONPARAMETERS";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrReplace = "NVL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrReplace = "ISNULL";
                lstrSelectQuery = string.Format(lstrSelectQuery, lstrReplace);
                pdtblRandomParameters = objDBHelper.FillDataTable(lstrSelectQuery);

                lstrSelectQuery = "SELECT WEIGHTAGEID, VISITID, RANDOMIZATIONWEIGHTS.SECTIONID, RANDOMIZATIONWEIGHTS.FIELDID, ";
                lstrSelectQuery= lstrSelectQuery+"ALLSECTIONLIST.SECTIONNAME, ALLFIELDLIST.FIELDNAME, WEIGHTS FROM RANDOMIZATIONWEIGHTS ";
                lstrSelectQuery= lstrSelectQuery+"INNER JOIN ALLSECTIONLIST ON ALLSECTIONLIST.SECTIONID = RANDOMIZATIONWEIGHTS.SECTIONID ";
                lstrSelectQuery= lstrSelectQuery+"INNER JOIN ALLFIELDLIST ON ALLFIELDLIST.FIELDID = RANDOMIZATIONWEIGHTS.FIELDID ";
                lstrSelectQuery = lstrSelectQuery + "AND ALLFIELDLIST.SECTIONID = RANDOMIZATIONWEIGHTS.SECTIONID ";
                pdtblWeights = objDBHelper.FillDataTable(lstrSelectQuery);
                if (pdtblWeights.Rows.Count == 0)
                {

                }
                lstrSelectQuery = "SELECT PERMUTATIONID, PERMUTATION FROM PERMUTATIONSTYPE";
                pdtblPermutationsType = objDBHelper.FillDataTable(lstrSelectQuery);
            }
            catch (Exception ExGetRandomizationParameters)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetRandomizationParameters);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetVisitforRandomization
        Description : To get Randomization parameters
        Author : GOWRISHANKAR S
        Arguments : string pstrTrialName, ref DataTable pdtblRandomParameters, ref DataTable pdtblWeights
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetVisitforRandomization(string pstrTrialName, ref DataTable pdtblRandomVisit, ref DataTable pdtblRandomVisitSections)
        {
            string lstrSelectQuery = string.Empty;
            string lstrReplace = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                lstrSelectQuery = "SELECT VISITID, VISITNAME FROM ALLVISITLIST WHERE VISITORDER = 1";
                pdtblRandomVisit = objDBHelper.FillDataTable(lstrSelectQuery);
                if (pdtblRandomVisit.Rows.Count > 0)
                {
                    lstrSelectQuery = "SELECT ALLSECTIONLIST.SECTIONID, ALLSECTIONLIST.SECTIONNAME FROM ALLSECTIONLIST INNER JOIN ALLVISITSECTIONSLIST ON ALLVISITSECTIONSLIST.SECTIONID = ALLSECTIONLIST.SECTIONID WHERE VISITID = " + pdtblRandomVisit.Rows[0]["VISITID"].ToString();
                    pdtblRandomVisitSections = objDBHelper.FillDataTable(lstrSelectQuery);
                }
            }
            catch (Exception ExGetRandomizationParameters)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetRandomizationParameters);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SaveRandomizationParameters
        Description : To save Randomization parameters
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintCRFObjectID, pintVisitID, pintSectionID, pchrForceCompleteStatus
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool SaveRandomizationParameters(string pstrTrialName, string pstrNoOfSubjects, string pstrNoOfTreatmentorArms, string pstrNoOfSetsorBlocks, string pstrPermutation, DataTable pdtblWeights)
        {
            bool lblnReturn = false;
            string lstrQuery = string.Empty;
            int lintCount = 0;
            try
            {
                DBHelper lobjDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                lstrQuery = "SELECT COUNT(*) FROM RANDOMIZATIONPARAMETERS";
                lintCount = Convert.ToInt32(lobjDBHelper.ExecuteScalar(lstrQuery));
                if(lintCount==0)
                {
                    lstrQuery  = "INSERT INTO RANDOMIZATIONPARAMETERS(NOOFSUBJECTS,NOOFTREATMENTORARMS,NOOFSETSORBLOCKS,PERMUTATIONS) VALUES(";
                    lstrQuery = lstrQuery + pstrNoOfSubjects+","+pstrNoOfTreatmentorArms+","+pstrNoOfSetsorBlocks+","+pstrPermutation;
                    lstrQuery = lstrQuery + ");";
                }
                else
                    lstrQuery  = "UPDATE RANDOMIZATIONPARAMETERS SET NOOFSUBJECTS"+ pstrNoOfSubjects+",NOOFTREATMENTORARMS="+pstrNoOfTreatmentorArms+",NOOFSETSORBLOCKS="+pstrNoOfSetsorBlocks+",PERMUTATIONS="+pstrPermutation;
                lobjDBHelper.ExecuteNonQuery(lstrQuery);
                lstrQuery = "DELETE FROM RANDOMIZATIONWEIGHTS";
                lobjDBHelper.ExecuteNonQuery(lstrQuery);
                if (pdtblWeights.Rows.Count > 0)
                {
                    for (int lintWeightsLoop = 0; lintWeightsLoop < pdtblWeights.Rows.Count; lintWeightsLoop++)
                    {
                        if (lintCount == 0)
                        {
                            //lstrQuery  = "INSERT INTO RANDOMIZATIONWEIGHTS(WEIGHTAGEID, VISITID, SECTIONID, FIELDID, WEIGHTS) ";
                            lstrQuery = "INSERT INTO RANDOMIZATIONWEIGHTS(SECTIONID, FIELDID, CODEVALUE, WEIGHTS) ";
                            //lstrQuery = lstrQuery + "VALUES(" + Convert.ToString(pdtblWeights.Rows[lintWeightsLoop]["WEIGHTAGEID"]);
                            //lstrQuery = lstrQuery + "," + Convert.ToString(pdtblWeights.Rows[lintWeightsLoop]["VISITID"]);
                            lstrQuery = lstrQuery + "," + Convert.ToString(pdtblWeights.Rows[lintWeightsLoop]["SECTIONID"]);
                            lstrQuery = lstrQuery + "," + Convert.ToString(pdtblWeights.Rows[lintWeightsLoop]["FIELDID"]);
                            lstrQuery = lstrQuery + "," + Convert.ToString(pdtblWeights.Rows[lintWeightsLoop]["CODEVALUE"]);
                            lstrQuery = lstrQuery + "," + Convert.ToString(pdtblWeights.Rows[lintWeightsLoop]["WEIGHTS"]);
                            lstrQuery = lstrQuery + ")";
                        }
                        lobjDBHelper.ExecuteNonQuery(lstrQuery);
                    }
                }
                lblnReturn = true;
            }
            catch (Exception ExSaveRandomizationParameters)
            {
                AccLogHandler.LogException(pstrTrialName, ExSaveRandomizationParameters);
            }
            return lblnReturn;
        }

        public DataTable GetSubjectRandomizationList(string pstrTrialName, string pstrLoginID, string pstrActualWhere, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalCount)
        {
            string strSQL = string.Empty;
            string lstrCountQuery = string.Empty;
            DataTable dtblSubjectList = new DataTable();
            DBHelper objDBHelper = null;
            string lstrSiteIds = string.Empty;
            try
            {
                User objUser = new User();
                objDBHelper = new DBHelper(pstrTrialName);
                lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrLoginID);
                dtblSubjectList = objDBHelper.FillDataTable(strSQL, "SubjectList");
            }
            catch (Exception ExGetSubjectList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSubjectList);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return dtblSubjectList;
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : AddNotes
       Description : This method used to Add notes
       Author : Gowrishankar S
       Arguments : string pstrTrialName, string pstrLoginID, string strLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason, DBHelper pobjDBHelper, IDbTransaction dtrCreate
       Returns : boolean
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public bool AddNotes(string pstrTrialName, string pstrLoginID, string strLanguage,string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason)
        {
            string lstrDate = string.Empty;
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper lobjDBHelper = null;
            IDbConnection ldconNotes = null;
            IDbTransaction ldtrNotes = null;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrDescription = string.Empty;
            string lstrVersionID = string.Empty;
            string lstrValue = string.Empty;
            string lstrComments = string.Empty;
            bool lblnResult = false;
            try
            {
                pstrReason = pstrReason.Replace("'", "''");
                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT VERSIONID FROM DEPLOYEDFORMDTLS");
                lobjDBHelper = new DBHelper(pstrTrialName);
                lstrVersionID = Convert.ToString(lobjDBHelper.ExecuteScalar(lstrQuery.ToString()));

                lstrValue = pstrReason;

                #region "Insert Notes"
                switch (pstrFromPage)
                {
                    case "SUBJECT":
                        lstrDescription = "RES_LBL_ECRFNOTES";
                        lstrQuery.Length = 0;
                        lstrQuery.Append("INSERT INTO FORMNOTES( CRFOBJECTID, NOTES,LOGINID, TIMESTAMP) VALUES(");
                        lstrQuery.Append("'" + pstrCRFObjectID + "',");
                        break;
                    case "VISIT":
                        lstrDescription = "RES_LBL_VISITNOTES";
                        lstrQuery.Length = 0;
                        lstrQuery.Append("INSERT INTO VISITNOTES( CRFOBJECTID, VISITID, NOTES,LOGINID,TIMESTAMP) VALUES(");
                        lstrQuery.Append("'" + pstrCRFObjectID + "',");
                        lstrQuery.Append("'" + pstrVisitID + "',");
                        break;
                    case "SECTION":
                        lstrDescription = "RES_LBL_SECNOTES";
                        lstrQuery.Length = 0;
                        lstrQuery.Append("INSERT INTO SECTIONNOTES( CRFOBJECTID, VISITID,SECTIONID, NOTES,LOGINID,TIMESTAMP) VALUES(");
                        lstrQuery.Append("'" + pstrCRFObjectID + "',");
                        lstrQuery.Append("'" + pstrVisitID + "',");
                        lstrQuery.Append("'" + pstrSectionID + "',");
                        break;
                    case "FIELD":
                        if (pstrFieldID != "")
                        {
                            lstrDescription = "RES_LBL_FIELDNOTES";
                            if (Convert.ToInt32(pstrRowID) == 0)
                            {
                                lstrQuery.Length = 0;
                                lstrQuery.Append("INSERT INTO FIELDNOTES(CRFOBJECTID, VISITID, SECTIONID, FIELDID, NOTES,LOGINID,TIMESTAMP) VALUES(");
                                lstrQuery.Append("'" + pstrCRFObjectID + "',");
                                lstrQuery.Append("'" + pstrVisitID + "',");
                                lstrQuery.Append("'" + pstrSectionID + "',");
                                lstrQuery.Append("'" + pstrFieldID + "',");
                            }
                            else
                            {
                                lstrQuery.Length = 0;
                                lstrQuery.Append("INSERT INTO MRFIELDNOTES(CRFOBJECTID, VISITID, SECTIONID, FIELDID,MR_ROWID, NOTES,LOGINID,TIMESTAMP) VALUES(");
                                lstrQuery.Append("'" + pstrCRFObjectID + "',");
                                lstrQuery.Append("'" + pstrVisitID + "',");
                                lstrQuery.Append("'" + pstrSectionID + "',");
                                lstrQuery.Append("'" + pstrFieldID + "',");
                                lstrQuery.Append("'" + pstrRowID + "',");
                            }
                        }
                        break;
                    case "ROW":
                        lstrDescription = "RES_LBL_ROWNOTES";
                        lstrQuery.Length = 0;
                        lstrQuery.Append("INSERT INTO MRROWNOTES(CRFOBJECTID, VISITID, SECTIONID,MR_ROWID, NOTES,LOGINID,TIMESTAMP) VALUES(");
                        lstrQuery.Append("'" + pstrCRFObjectID + "',");
                        lstrQuery.Append("'" + pstrVisitID + "',");
                        lstrQuery.Append("'" + pstrSectionID + "',");
                        lstrQuery.Append("'" + pstrRowID + "',");
                        break;
                }
                #endregion "Insert Notes"

                lstrQuery.Append("'" + pstrReason + "',");
                lstrQuery.Append("'" + pstrLoginID + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery.Append("convert(datetime,'" + lstrUTCDateTime + "') ");
                lstrQuery.Append(")");

                ldconNotes = lobjDBHelper.GetConnObject();
                ldtrNotes = ldconNotes.BeginTransaction();
                int intResult = lobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrNotes);
                AuditTrails objAuditTrial = new AuditTrails();
                objAuditTrial.LogCRFAuditTrails(pstrTrialName, strLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, lstrVersionID, pstrLoginID, pstrActionType, pstrDeviceType, lstrValue, "", lstrDescription, lstrComments, lobjDBHelper, ldtrNotes);
                ldtrNotes.Commit();
                lblnResult = true;
            }
            catch (Exception ExAddNotes)
            {
                lblnResult = false;
                if (ldtrNotes != null)
                    ldtrNotes.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExAddNotes);
            }
            finally
            {
                if (lobjDBHelper != null)
                    ldtrNotes.Dispose();
                lobjDBHelper.GetConnObject().Close();
                lobjDBHelper = null;
            }
            return lblnResult;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetNotesList
        Description : This method used to get notes list
        Author : Gowrishankar S
        Arguments : string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, int pintTimeZoneDiff, int pintCurrPage
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetNotesList(string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, int pintTimeZoneDiff, int pintCurrPage)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DataTable ldtblNotesList = null;
            try
            {
                DBHelper lobjDBHelper = new DBHelper(pstrTrialName);
                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT A.CRFOBJECTID,A.NOTES,A.LOGINID,B.FIRSTNAME,B.LASTNAME,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrQuery.Append("TO_CHAR((TIMESTAMP + " + pintTimeZoneDiff + "/24), 'DD-MON-YYYY HH24:MI:SS') TSTAMP");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrQuery.Append("REPLACE(CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),TIMESTAMP),108) AS TSTAMP");
                }
                switch (pstrFromPage)
                {
                    case "SUBJECT":
                        lstrQuery.Append(" FROM FORMNOTES A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID ='" + pstrCRFObjectID + "'");
                        break;
                    case "VISIT":
                        lstrQuery.Append(" ,A.VISITID FROM VISITNOTES A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID = ");
                        lstrQuery.Append("'" + pstrCRFObjectID + "'");
                        lstrQuery.Append(" AND VISITID = ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");

                        break;
                    case "SECTION":
                        lstrQuery.Append(" ,A.VISITID,A.SECTIONID FROM SECTIONNOTES A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID = ");
                        lstrQuery.Append("'" + pstrCRFObjectID + "'");
                        lstrQuery.Append(" AND VISITID = ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");
                        lstrQuery.Append(" AND SECTIONID = ");
                        lstrQuery.Append("'" + pstrSectionID + "' ");
                        lstrQuery.Append(" AND PRIORITY = 'S'");
                        break;
                    case "FIELD":
                        if (pstrFieldID != "")
                        {
                            if (Convert.ToInt32(pstrRowID) == 0)
                            {
                                lstrQuery.Append(" ,A.VISITID, A.SECTIONID,A.FIELDID FROM FIELDNOTES A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID = ");
                                lstrQuery.Append("'" + pstrCRFObjectID + "'");
                                lstrQuery.Append(" AND VISITID = ");
                                lstrQuery.Append("'" + pstrVisitID + "' ");
                                lstrQuery.Append(" AND SECTIONID = ");
                                lstrQuery.Append("'" + pstrSectionID + "' ");
                                lstrQuery.Append(" AND FIELDID = ");
                                lstrQuery.Append("'" + pstrFieldID + "'");
                                lstrQuery.Append(" AND PRIORITY IS NULL");
                            }
                            else
                            {
                                lstrQuery.Append(" ,A.VISITID, A.SECTIONID,A.FIELDID,A.MR_ROWID FROM MRFIELDNOTES A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID = ");
                                lstrQuery.Append("'" + pstrCRFObjectID + "'");
                                lstrQuery.Append(" AND VISITID = ");
                                lstrQuery.Append("'" + pstrVisitID + "' ");
                                lstrQuery.Append(" AND SECTIONID = ");
                                lstrQuery.Append("'" + pstrSectionID + "' ");
                                lstrQuery.Append(" AND FIELDID = ");
                                lstrQuery.Append("'" + pstrFieldID + "'");
                                lstrQuery.Append(" AND MR_ROWID = ");
                                lstrQuery.Append("'" + pstrRowID + "'");
                                lstrQuery.Append(" AND PRIORITY IS NULL");
                            }
                        }
                        break;
                    case "ROW":
                        lstrQuery.Append(" ,A.VISITID, A.SECTIONID,A.MR_ROWID FROM MRROWNOTES A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID = ");
                        lstrQuery.Append("'" + pstrCRFObjectID + "'");
                        lstrQuery.Append(" AND VISITID = ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");
                        lstrQuery.Append(" AND SECTIONID = ");
                        lstrQuery.Append("'" + pstrSectionID + "' ");
                        lstrQuery.Append(" AND MR_ROWID = ");
                        lstrQuery.Append("'" + pstrRowID + "'");
                        lstrQuery.Append(" AND PRIORITY IS NULL");
                        break;
                }
                lstrQuery.Append(" ORDER BY TIMESTAMP DESC");
                ldtblNotesList = new DataTable();
                ldtblNotesList = lobjDBHelper.FillDataTable(lstrQuery.ToString());
            }
            catch (Exception ExGetNotesList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetNotesList);
            }
            return ldtblNotesList;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetMonitorNotesList
        Description : This method used to get monitor notes list
        Author : Gowrishankar S
        Arguments : string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, int pintTimeZoneDiff, int pintCurrPage
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetMonitorNotesList(string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, int pintTimeZoneDiff, int pintCurrPage)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DataTable ldtblNotesList = null;
            try
            {
                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT A.FIRSTNAME,A.LASTNAME, B.LOGINID,B.DESCRIPTION, B.COMMENTS,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrQuery.Append("TO_CHAR((TIMESTAMP + " + pintTimeZoneDiff + "/24), 'DD-MON-YYYY HH24:MI:SS') TSTAMP");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrQuery.Append("REPLACE(CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),TIMESTAMP),108) AS TSTAMP");
                }
                lstrQuery.Append(" FROM CTUSER A, CRFAUDITTRAILS B WHERE A.LOGINID = B.LOGINID AND B.CRFOBJECTID = ");
                lstrQuery.Append("'" + pstrCRFObjectID + "' ");

                switch (pstrFromPage)
                {
                    case "SECTION":
                        lstrQuery.Append(" AND B.VISITID = ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");
                        lstrQuery.Append(" AND B.SECTIONID = ");
                        lstrQuery.Append("'" + pstrSectionID + "' ");
                        lstrQuery.Append(" AND B.FIELDID IS NULL ");
                        break;
                    case "FIELD":
                        if (pstrFieldID != "")
                        {
                            if (Convert.ToInt32(pstrRowID) == 0)
                            {
                                lstrQuery.Append(" AND B.VISITID = ");
                                lstrQuery.Append("'" + pstrVisitID + "' ");
                                lstrQuery.Append(" AND B.SECTIONID = ");
                                lstrQuery.Append("'" + pstrSectionID + "' ");
                                lstrQuery.Append(" AND B.FIELDID = ");
                                lstrQuery.Append("'" + pstrFieldID + "'");
                            }
                            else
                            {
                                lstrQuery.Append(" AND B.VISITID = ");
                                lstrQuery.Append("'" + pstrVisitID + "' ");
                                lstrQuery.Append(" AND B.SECTIONID = ");
                                lstrQuery.Append("'" + pstrSectionID + "' ");
                                lstrQuery.Append(" AND B.FIELDID = ");
                                lstrQuery.Append("'" + pstrFieldID + "'");
                                lstrQuery.Append(" AND B.MR_ROWID = ");
                                lstrQuery.Append("'" + pstrRowID + "'");
                            }
                        }
                        break;
                    case "ROW":
                        lstrQuery.Append(" AND B.VISITID = ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");
                        lstrQuery.Append(" AND B.SECTIONID = ");
                        lstrQuery.Append("'" + pstrSectionID + "' ");
                        lstrQuery.Append(" AND B.MR_ROWID = ");
                        lstrQuery.Append("'" + pstrRowID + "'");
                        break;
                }
                lstrQuery.Append(" AND B.ACTIONTYPE IN ('M','N') ORDER BY B.TIMESTAMP DESC");
                DBHelper lobjDBHelper = new DBHelper(pstrTrialName);
                ldtblNotesList = lobjDBHelper.FillDataTable(lstrQuery.ToString());

            }
            catch (Exception ExGetMonitorNotesList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetMonitorNotesList);
            }
            return ldtblNotesList;
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : UpdateMonitorStatus
       Description : This method used to Update Monitor Status
       Author : Gowrishankar S
       Arguments : string pstrTrialName, string pstrLoginID, string strLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason, DBHelper pobjDBHelper, IDbTransaction dtrCreate
       Returns : boolean
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public bool UpdateMonitorStatus(string pstrTrialName, string pstrLoginID, string strLanguage,string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason, bool lblnMonitorUnMonitor, string pstrStatus)
        {
            StringBuilder lstrQuery = new StringBuilder();
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrDescription = string.Empty;
            string lstrVersionID = string.Empty;
            string lstrValue = string.Empty;
            string lstrComments = string.Empty;
            string lstrMonNotes = string.Empty;
            DataTable ldtblTableName = null;
            bool lblnResult = false;
            DBHelper lobjDBHelper = null;
            IDbConnection ldconUpdate = null;
            IDbTransaction ldtrUpdate = null;
            try
            {
                pstrReason = pstrReason.Replace("'", "''");
                lstrComments = pstrReason;

                if (lblnMonitorUnMonitor)
                {
                    if (pstrStatus == "M")
                    {
                        lstrDescription = "RES_LBL_MONITORED";
                        lstrMonNotes = "Monitored$#%$" + lstrComments;
                    }
                    else
                    {
                        lstrDescription = "RES_LBL_UNMONITORED";
                        lstrMonNotes = "Un-Monitored$#%$" + lstrComments;
                    }
                }
                else
                {
                    if (pstrStatus == "M")
                    {
                        lstrDescription = "RES_LBL_CRFPRNTPREVW_NOTSMONTR";
                        lstrMonNotes = "Monitoring Notes$#%$" + lstrComments;
                    }
                    else
                    {
                        lstrDescription = "RES_LBL_UNMONITORINGNOTES";
                        lstrMonNotes = "Un-Monitoring Notes$#%$" + lstrComments;
                    }
                }

                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT VERSIONID FROM DEPLOYEDFORMDTLS");
                lobjDBHelper = new DBHelper(pstrTrialName);
                lstrVersionID = Convert.ToString(lobjDBHelper.ExecuteScalar(lstrQuery.ToString()));
                ldtblTableName = new DataTable();
                ldconUpdate = lobjDBHelper.GetConnObject();
                ldtrUpdate = ldconUpdate.BeginTransaction();
                AuditTrails objAuditTrial = new AuditTrails();
                NotifyGroup objNotifyGroup = new NotifyGroup();
                switch (pstrFromPage)
                {
                    case "SECTION":
                        if (lblnMonitorUnMonitor)
                        {
                            lstrQuery.Length = 0;
                            lstrQuery.Append("UPDATE CRFVISITSECTIONS SET MONITORSTATUS = '" + pstrStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
                            lstrQuery.Append(" AND VISITID='" + pstrVisitID + "'");
                            lstrQuery.Append(" AND SECTIONID='" + pstrSectionID + "'");
                            int intResult = lobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);
                        }
                        lstrQuery.Length = 0;
                        lstrQuery.Append("INSERT INTO SECTIONNOTES(CRFOBJECTID,VISITID,SECTIONID,TIMESTAMP,NOTES,PRIORITY,LOGINID) VALUES(");
                        lstrQuery.Append(" '" + pstrCRFObjectID + "',");
                        lstrQuery.Append(" '" + pstrVisitID + "',");
                        lstrQuery.Append(" '" + pstrSectionID + "',");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery.Append("convert(datetime,'" + lstrUTCDateTime + "')");
                        lstrQuery.Append(" ,'" + lstrMonNotes + "',");
                        lstrQuery.Append(" '" + pstrStatus + "','" + pstrLoginID + "'");
                        lstrQuery.Append(" )");
                        int intResult1 = lobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);

                        if (pstrStatus == "M")
                        {
                            objNotifyGroup.NotifyGroupSection(pstrSectionID, pstrVisitID, pstrCRFObjectID, "", pstrStatus, pstrTrialName);
                        }
                        break;
                    case "FIELD":
                        if (pstrFieldID != "")
                        {
                            if (Convert.ToInt32(pstrRowID) == 0)
                            {
                                if (lblnMonitorUnMonitor)
                                {
                                    lstrQuery.Length = 0;
                                    lstrQuery.Append("SELECT COUNT(*) FROM FIELDMONITOR WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "'");
                                    int intCount = Convert.ToInt32(lobjDBHelper.ExecuteScalar(lstrQuery.ToString()));
                                    if (intCount > 0)
                                    {
                                        lstrQuery.Length = 0;
                                        lstrQuery.Append("UPDATE FIELDMONITOR SET MONITORSTATUS = '" + pstrStatus + "' WHERE ");
                                        lstrQuery.Append("CRFOBJECTID ='" + pstrCRFObjectID + "' AND ");
                                        lstrQuery.Append("VISITID ='" + pstrVisitID + "' AND ");
                                        lstrQuery.Append("SECTIONID ='" + pstrSectionID + "' AND ");
                                        lstrQuery.Append("FIELDID ='" + pstrFieldID + "'");
                                    }
                                    else
                                    {
                                        lstrQuery.Length = 0;
                                        lstrQuery.Append("INSERT INTO FIELDMONITOR(CRFOBJECTID,VISITID,SECTIONID,FIELDID,MONITORSTATUS)VALUES(");
                                        lstrQuery.Append("'" + pstrCRFObjectID + "',");
                                        lstrQuery.Append("'" + pstrVisitID + "',");
                                        lstrQuery.Append("'" + pstrSectionID + "',");
                                        lstrQuery.Append("'" + pstrFieldID + "',");
                                        lstrQuery.Append("'" + pstrStatus + "')");
                                    }
                                    int intResult = lobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);
                                }

                                lstrQuery.Length = 0;
                                lstrQuery.Append("INSERT INTO FIELDNOTES(CRFOBJECTID, VISITID, SECTIONID, FIELDID, NOTES,LOGINID,TIMESTAMP,PRIORITY) VALUES(");
                                lstrQuery.Append("'" + pstrCRFObjectID + "',");
                                lstrQuery.Append("'" + pstrVisitID + "',");
                                lstrQuery.Append("'" + pstrSectionID + "',");
                                lstrQuery.Append("'" + pstrFieldID + "',");
                                lstrQuery.Append("'" + lstrMonNotes + "',");
                                lstrQuery.Append("'" + pstrLoginID + "',");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    lstrQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ");
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    lstrQuery.Append("convert(datetime,'" + lstrUTCDateTime + "') ");
                                lstrQuery.Append(",'" + pstrStatus + "' )");
                                int intResult2 = lobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);
                            }
                            else
                            {
                                if (lblnMonitorUnMonitor)
                                {
                                    lstrQuery.Length = 0;
                                    lstrQuery.Append("SELECT COUNT(*) FROM MRFIELDMONITOR WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "' AND MR_ROWID ='" + pstrRowID + "'");
                                    int intCount = Convert.ToInt32(lobjDBHelper.ExecuteScalar(lstrQuery.ToString()));

                                    if (intCount > 0)
                                    {
                                        lstrQuery.Length = 0;
                                        lstrQuery.Append("UPDATE MRFIELDMONITOR SET MONITORSTATUS = '" + pstrStatus + "' WHERE ");
                                        lstrQuery.Append("CRFOBJECTID ='" + pstrCRFObjectID + "' AND ");
                                        lstrQuery.Append("VISITID ='" + pstrVisitID + "' AND ");
                                        lstrQuery.Append("SECTIONID ='" + pstrSectionID + "' AND ");
                                        lstrQuery.Append("FIELDID ='" + pstrFieldID + "' AND ");
                                        lstrQuery.Append("MR_ROWID ='" + pstrRowID + "'");
                                    }
                                    else
                                    {
                                        lstrQuery.Length = 0;
                                        lstrQuery.Append("INSERT INTO MRFIELDMONITOR(CRFOBJECTID,VISITID,SECTIONID,FIELDID,MR_ROWID,MONITORSTATUS)VALUES(");
                                        lstrQuery.Append("'" + pstrCRFObjectID + "',");
                                        lstrQuery.Append("'" + pstrVisitID + "',");
                                        lstrQuery.Append("'" + pstrSectionID + "',");
                                        lstrQuery.Append("'" + pstrFieldID + "',");
                                        lstrQuery.Append("'" + pstrRowID + "',");
                                        lstrQuery.Append("'" + pstrStatus + "')");
                                    }
                                    int intResult = lobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);
                                }
                                lstrQuery.Length = 0;
                                lstrQuery.Append("INSERT INTO MRFIELDNOTES(CRFOBJECTID,VISITID,SECTIONID,TIMESTAMP,FIELDID,MR_ROWID,NOTES,PRIORITY,LOGINID) VALUES(");
                                lstrQuery.Append(" '" + pstrCRFObjectID + "',");
                                lstrQuery.Append(" '" + pstrVisitID + "',");
                                lstrQuery.Append(" '" + pstrSectionID + "',");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    lstrQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    lstrQuery.Append("convert(datetime,'" + lstrUTCDateTime + "')");
                                lstrQuery.Append(" ,'" + pstrFieldID + "',");
                                lstrQuery.Append("'" + pstrRowID + "',");
                                lstrQuery.Append("'" + lstrMonNotes + "',");
                                lstrQuery.Append(" '" + pstrStatus + "','" + pstrLoginID + "'");
                                lstrQuery.Append(" )");
                                int intResult2 = lobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);
                            }
                        }
                        break;
                    case "ROW":
                        if (lblnMonitorUnMonitor)
                        {
                            lstrQuery.Length = 0;
                            lstrQuery.Append("SELECT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID='" + pstrSectionID + "' AND VERSIONID='" + lstrVersionID + "'");
                            ldtblTableName = lobjDBHelper.FillDataTable(lstrQuery.ToString());

                            if (ldtblTableName.Rows.Count > 0)
                            {
                                lstrQuery.Length = 0;
                                lstrQuery.Append("UPDATE " + ldtblTableName.Rows[0]["TABLENAME"].ToString() + " SET MONITORSTATUS='" + pstrStatus + "' WHERE CRFOBJECTID ='" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID ='" + pstrRowID + "'");
                                int intResult = lobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);
                            }
                        }

                        lstrQuery.Length = 0;
                        lstrQuery.Append("INSERT INTO MRROWNOTES(CRFOBJECTID, VISITID, SECTIONID,TIMESTAMP,NOTES,PRIORITY,LOGINID, MR_ROWID) VALUES(");
                        lstrQuery.Append("'" + pstrCRFObjectID + "',");
                        lstrQuery.Append("'" + pstrVisitID + "',");
                        lstrQuery.Append("'" + pstrSectionID + "',");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery.Append("convert(datetime,'" + lstrUTCDateTime + "') ");
                        lstrQuery.Append(" ,'" + lstrMonNotes + "',");
                        lstrQuery.Append(" '" + pstrStatus + "','" + pstrLoginID + "',");
                        lstrQuery.Append("'" + pstrRowID + "')");
                        int intResult3 = lobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);
                        break;
                }
                objAuditTrial.LogCRFAuditTrails(pstrTrialName, strLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, lstrVersionID, pstrLoginID, pstrStatus, pstrDeviceType, lstrValue, "", lstrDescription, lstrComments, lobjDBHelper, ldtrUpdate);
                ldtrUpdate.Commit();
                lblnResult = true;
            }
            catch (Exception ExUpdateMonitorStatus)
            {
                lblnResult = false;
                if (ldtrUpdate != null)
                    ldtrUpdate.Rollback();
                EventNotifier objEventNotiFier = new EventNotifier();
                string lstrComponentName = string.Empty;
                switch (pstrFromPage)
                {
                    case "SECTION":
                        lstrDescription = "RES_LBL_FAILEDMONITORUNMONITORSECTION";
                        lstrComponentName = "Section Monitor/UnMonitor";
                        break;
                    case "FIELD":
                        lstrDescription = "RES_LBL_FAILEDMONITORUNMONITORFIELD";
                        lstrComponentName = "Field Monitor/UnMonitor";
                        break;
                    case "ROW":
                        lstrDescription = "RES_LBL_FAILEDMONITORUNMONITORROW";
                        lstrComponentName = "Row Monitor/UnMonitor";
                        break;
                }
                objEventNotiFier.LogNonCRFMessage(pstrTrialName, lstrComponentName, "F", pstrLoginID, lstrUTCDateTime, lstrComponentName, "", lstrDescription, QueueName.AuditLogQueue);
                AccLogHandler.LogException(pstrTrialName, ExUpdateMonitorStatus);
            }
            finally
            {
                if (lobjDBHelper != null)
                    ldtrUpdate = null;
                lobjDBHelper.GetConnObject().Close();
                lobjDBHelper = null;
                if (ldtblTableName != null)
                    ldtblTableName.Dispose();
            }
            return lblnResult;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetLockNotesList
        Description : This method used to get lock notes list
        Author : Gowrishankar S
        Arguments : string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, int pintTimeZoneDiff, int pintCurrPage
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetLockNotesList(string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, int pintTimeZoneDiff, int pintCurrPage)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DataTable ldtblAuditList = null;
            try
            {
                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT A.FIRSTNAME,A.LASTNAME, B.LOGINID,B.DESCRIPTION, B.COMMENTS,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrQuery.Append("TO_CHAR((TIMESTAMP + " + pintTimeZoneDiff + "/24), 'DD-MON-YYYY HH24:MI:SS') TSTAMP");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrQuery.Append("REPLACE(CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),TIMESTAMP),108) AS TSTAMP");
                }
                lstrQuery.Append(" FROM CTUSER A, CRFAUDITTRAILS B WHERE A.LOGINID = B.LOGINID AND B.CRFOBJECTID = ");
                lstrQuery.Append("'" + pstrCRFObjectID + "' ");

                switch (pstrFromPage)
                {
                    case "SUBJECT":
                        lstrQuery.Append(" AND B.VISITID IS NULL AND B.SECTIONID IS NULL AND B.FIELDID IS NULL ");
                        break;
                    case "VISIT":
                        lstrQuery.Append(" AND B.VISITID = ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");
                        lstrQuery.Append(" AND B.SECTIONID IS NULL AND B.FIELDID IS NULL  ");
                        break;
                    case "SECTION":
                        lstrQuery.Append(" AND B.VISITID = ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");
                        lstrQuery.Append(" AND B.SECTIONID = ");
                        lstrQuery.Append("'" + pstrSectionID + "' ");
                        lstrQuery.Append(" AND B.FIELDID IS NULL ");
                        break;
                    case "FIELD":
                        if (pstrFieldID != "")
                        {
                            if (Convert.ToInt32(pstrRowID) == 0)
                            {
                                lstrQuery.Append(" AND B.VISITID = ");
                                lstrQuery.Append("'" + pstrVisitID + "' ");
                                lstrQuery.Append(" AND B.SECTIONID = ");
                                lstrQuery.Append("'" + pstrSectionID + "' ");
                                lstrQuery.Append(" AND B.FIELDID = ");
                                lstrQuery.Append("'" + pstrFieldID + "'");
                            }
                            else
                            {
                                lstrQuery.Append(" AND B.VISITID = ");
                                lstrQuery.Append("'" + pstrVisitID + "' ");
                                lstrQuery.Append(" AND B.SECTIONID = ");
                                lstrQuery.Append("'" + pstrSectionID + "' ");
                                lstrQuery.Append(" AND B.FIELDID = ");
                                lstrQuery.Append("'" + pstrFieldID + "'");
                                lstrQuery.Append(" AND B.MR_ROWID = ");
                                lstrQuery.Append("'" + pstrRowID + "'");
                            }
                        }
                        break;
                    case "ROW":
                        lstrQuery.Append(" AND B.VISITID = ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");
                        lstrQuery.Append(" AND B.SECTIONID = ");
                        lstrQuery.Append("'" + pstrSectionID + "' ");
                        lstrQuery.Append(" AND B.MR_ROWID = ");
                        lstrQuery.Append("'" + pstrRowID + "'");
                        break;
                }
                lstrQuery.Append(" AND B.ACTIONTYPE IN ('L','O') ORDER BY B.TIMESTAMP DESC");
                DBHelper lobjDBHelper = new DBHelper(pstrTrialName);
                ldtblAuditList = new DataTable();
                ldtblAuditList = lobjDBHelper.FillDataTable(lstrQuery.ToString());
            }
            catch (Exception ExGetLockNotesList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetLockNotesList);
            }
            return ldtblAuditList;    
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateLockStatus
        Description : This method used to Update Lock Status
        Author : Gowrishankar S
        Arguments : string pstrTrialName, string pstrLoginID, string strLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason, DBHelper pobjDBHelper, IDbTransaction dtrCreate
        Returns : boolean
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateLockStatus(string pstrTrialName, string pstrLoginID, string strLanguage, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason, bool lblnMonitorUnMonitor, string pstrStatus)
        {
            string lstrDate = string.Empty;
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper lobjDBHelper = null;
            IDbConnection ldconUpdate = null;
            IDbTransaction ldtrUpdate = null;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrDescription = string.Empty;
            string lstrVersionID = string.Empty;
            string lstrValue = string.Empty;
            string lstrComments = string.Empty;
            bool lblnSend;
            bool lblnReturn = false;
            try
            {
                pstrReason = pstrReason.Replace("'", "''");
                lstrComments = pstrReason;

                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT VERSIONID FROM DEPLOYEDFORMDTLS");
                lobjDBHelper = new DBHelper(pstrTrialName);
                lstrVersionID = Convert.ToString(lobjDBHelper.ExecuteScalar(lstrQuery.ToString()));

                NotifyGroup objNotifyGroup = new NotifyGroup();
                CoreLibrary.LockUnLock lobjLock = new CoreLibrary.LockUnLock();
                Query objQuery = new Query();
                GlobalUpdate objGlobalUpdate = new GlobalUpdate();
                ldconUpdate = lobjDBHelper.GetConnObject();
                ldtrUpdate = ldconUpdate.BeginTransaction();

                switch (pstrFromPage)
                {
                    case "SUBJECT":
                        if (pstrStatus == "L")
                        {
                            lstrDescription = "RES_LBL_CRFLOCKED";
                            lstrQuery.Length = 0;
                            lstrQuery.Append("SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE PASSSTATUS <>'R' AND CRFOBJECTID='" + pstrCRFObjectID + "' AND SECTIONID <> 0");
                            int intCount = Convert.ToInt32(lobjDBHelper.ExecuteScalar(lstrQuery.ToString()));


                            objQuery.CloseQueriesDuringLock(pstrTrialName, pstrLoginID, pstrCRFObjectID, "", "", "", "", pstrFromPage, lobjDBHelper, ldtrUpdate);
                            pstrSectionID = "";
                            lobjLock.LockSubject(pstrTrialName, pstrCRFObjectID, pstrStatus, lobjDBHelper, ldtrUpdate);
                        }
                        else
                        {
                            lstrDescription = "RES_LBL_CRFUNLOCKED";
                            lobjLock.UnLockSubject(pstrTrialName, pstrCRFObjectID, pstrStatus, lobjDBHelper, ldtrUpdate);
                        }
                        //blnSend = objNotifyGroup.NotifyGroupSubject(hinhCRFObjectID.Value, "", "L", strTrialName);
                        break;
                    case "VISIT":
                        if (pstrStatus == "L")
                        {
                            lstrDescription = "RES_LBL_VISITLOCKED";
                            pstrSectionID = "";
                            objQuery.CloseQueriesDuringLock(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, "", "", "", pstrFromPage, lobjDBHelper, ldtrUpdate);
                            lobjLock.LockVisit(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrStatus, lobjDBHelper, ldtrUpdate);
                            lblnSend = objNotifyGroup.NotifyGroupVisit(pstrVisitID, pstrCRFObjectID, "", pstrStatus, pstrTrialName);
                        }
                        else
                        {
                            lstrDescription = "RES_LBL_VISITUNLOCKED";
                            lobjLock.UnLockVisit(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrStatus, lobjDBHelper, ldtrUpdate);
                        }
                        break;
                    case "SECTION":
                        if (pstrStatus == "L")
                        {
                            lstrDescription = "RES_LBL_SECTIONLOCKED";
                            objQuery.CloseQueriesDuringLock(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, "", "", pstrFromPage, lobjDBHelper, ldtrUpdate);
                            lobjLock.LockSection(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrStatus, lobjDBHelper, ldtrUpdate);
                            lblnSend = objNotifyGroup.NotifyGroupSection(pstrSectionID, pstrVisitID, pstrCRFObjectID, "", pstrStatus, pstrTrialName);
                        }
                        else
                        {
                            lstrDescription = "RES_LBL_SECTIONUNLOCKED";
                            lobjLock.UnLockSection(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrStatus, lobjDBHelper, ldtrUpdate);
                        }
                        break;
                    case "FIELD":
                        if (pstrStatus == "L")
                        {
                            lstrDescription = "RES_LBL_DATALOCKED";
                            if (pstrFieldID != "")
                            {
                                if (Convert.ToInt32(pstrRowID) == 0)
                                {
                                    objQuery.CloseQueriesDuringLock(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, "", pstrFromPage, lobjDBHelper, ldtrUpdate);
                                    lobjLock.LockField(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrStatus, lobjDBHelper, ldtrUpdate);
                                }
                                else
                                {
                                    objQuery.CloseQueriesDuringLock(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, "", pstrFromPage, lobjDBHelper, ldtrUpdate);
                                    lobjLock.LockMREField(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrStatus, lobjDBHelper, ldtrUpdate);
                                }
                            }
                        }
                        else
                        {
                            lstrDescription = "RES_LBL_DATAUNLOCKED";
                            if (pstrFieldID != "")
                            {
                                if (Convert.ToInt32(pstrRowID) == 0)
                                {
                                    lobjLock.UnLockField(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrStatus, lobjDBHelper, ldtrUpdate);
                                }
                                else
                                {
                                    lobjLock.UnLockMREField(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrStatus, lobjDBHelper, ldtrUpdate);
                                }
                            }
                        }
                        break;
                    case "ROW":
                        if (pstrStatus == "L")
                        {
                            objQuery.CloseQueriesDuringLock(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, "", pstrRowID, pstrFromPage, lobjDBHelper, ldtrUpdate);
                            lobjLock.LockRow(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrRowID, pstrStatus, lstrVersionID, lobjDBHelper, ldtrUpdate);
                        }
                        else
                        {
                            lstrDescription = "RES_LBL_DATAUNLOCKED";
                            lobjLock.UnLockRow(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrRowID, pstrStatus, lstrVersionID, lobjDBHelper, ldtrUpdate);
                        }
                        break;
                }
                AuditTrails objAuditTrial = new AuditTrails();
                objAuditTrial.LogCRFAuditTrails(pstrTrialName, strLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, lstrVersionID, pstrLoginID, pstrStatus, pstrDeviceType, lstrValue, "", lstrDescription, lstrComments, lobjDBHelper, ldtrUpdate);

                if (pstrFromPage == "SUBJECT")
                {
                    lblnSend = objNotifyGroup.NotifyGroupSubject(pstrCRFObjectID, "", pstrStatus, pstrTrialName, lobjDBHelper, ldtrUpdate);
                }
                ldtrUpdate.Commit();
                lblnReturn = true;
            }
            catch (Exception ExUpdateLockStatus)
            {
                lblnReturn = false;
                if (ldtrUpdate != null)
                    ldtrUpdate.Rollback();
                EventNotifier objEventNotiFier = new EventNotifier();
                string lstrComponentName = string.Empty;
                switch (pstrFromPage)
                {
                    case "SUBJECT":
                        lstrDescription = "RES_LBL_FAILEDLOCKUNLOCKCRF";
                        lstrComponentName = "Form Lock/UnLock";
                        break;
                    case "VISIT":
                        lstrDescription = "RES_LBL_FAILEDLOCKUNLOCKVISIT";
                        lstrComponentName = "Visit Lock/UnLock";
                        break;
                    case "SECTION":
                        lstrDescription = "RES_LBL_FAILEDLOCKUNLOCKSECTION";
                        lstrComponentName = "Section Lock/UnLock";
                        break;
                    case "FIELD":
                        lstrDescription = "RES_LBL_FAILEDLOCKUNLOCKFIELD";
                        lstrComponentName = "Field Lock/UnLock";
                        break;
                    case "ROW":
                        lstrDescription = "RES_LBL_FAILEDLOCKUNLOCKROW";
                        lstrComponentName = "Row Lock/UnLock";
                        break;
                }
                objEventNotiFier.LogNonCRFMessage(pstrTrialName, lstrComponentName, "F", pstrLoginID, lstrUTCDateTime, lstrComponentName, "", lstrDescription, QueueName.AuditLogQueue);
                AccLogHandler.LogException(pstrTrialName, ExUpdateLockStatus);
            }
            finally
            {
                if (lobjDBHelper != null)
                    ldtrUpdate.Dispose();
                lobjDBHelper.GetConnObject().Close();
                lobjDBHelper = null;
            }
            return lblnReturn;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFreezeNotesList
        Description : This method used to get freeze notes list
        Author : Gowrishankar S
        Arguments : string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, int pintTimeZoneDiff, int pintCurrPage
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetFreezeNotesList(string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, int pintTimeZoneDiff, int pintCurrPage)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DataTable ldtblAuditList = null;
            try
            {
                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT A.FIRSTNAME,A.LASTNAME, B.LOGINID,B.DESCRIPTION, B.COMMENTS,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrQuery.Append("TO_CHAR((TIMESTAMP + " + pintTimeZoneDiff + "/24), 'DD-MON-YYYY HH24:MI:SS') TSTAMP");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrQuery.Append("REPLACE(CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),TIMESTAMP),108) AS TSTAMP");
                }
                lstrQuery.Append(" FROM CTUSER A, CRFAUDITTRAILS B WHERE A.LOGINID = B.LOGINID AND B.CRFOBJECTID = ");
                lstrQuery.Append("'" + pstrCRFObjectID + "' ");

                switch (pstrFromPage)
                {
                    case "SUBJECT":
                        lstrQuery.Append(" AND B.VISITID IS NULL AND B.SECTIONID IS NULL AND B.FIELDID IS NULL ");
                        break;
                    case "VISIT":
                        lstrQuery.Append(" AND B.VISITID = ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");
                        lstrQuery.Append(" AND B.SECTIONID IS NULL AND B.FIELDID IS NULL  ");
                        break;
                    case "SECTION":
                        lstrQuery.Append(" AND B.VISITID = ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");
                        lstrQuery.Append(" AND B.SECTIONID = ");
                        lstrQuery.Append("'" + pstrSectionID + "' ");
                        lstrQuery.Append(" AND B.FIELDID IS NULL ");
                        break;
                    case "FIELD":
                        if (pstrFieldID != "")
                        {
                            if (Convert.ToInt32(pstrRowID) == 0)
                            {
                                lstrQuery.Append(" AND B.VISITID = ");
                                lstrQuery.Append("'" + pstrVisitID + "' ");
                                lstrQuery.Append(" AND B.SECTIONID = ");
                                lstrQuery.Append("'" + pstrSectionID + "' ");
                                lstrQuery.Append(" AND B.FIELDID = ");
                                lstrQuery.Append("'" + pstrFieldID + "'");
                            }
                            else
                            {
                                lstrQuery.Append(" AND B.VISITID = ");
                                lstrQuery.Append("'" + pstrVisitID + "' ");
                                lstrQuery.Append(" AND B.SECTIONID = ");
                                lstrQuery.Append("'" + pstrSectionID + "' ");
                                lstrQuery.Append(" AND B.FIELDID = ");
                                lstrQuery.Append("'" + pstrFieldID + "'");
                                lstrQuery.Append(" AND B.MR_ROWID = ");
                                lstrQuery.Append("'" + pstrRowID + "'");
                            }
                        }
                        break;
                    case "ROW":
                        lstrQuery.Append(" AND B.VISITID = ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");
                        lstrQuery.Append(" AND B.SECTIONID = ");
                        lstrQuery.Append("'" + pstrSectionID + "' ");
                        lstrQuery.Append(" AND B.MR_ROWID = ");
                        lstrQuery.Append("'" + pstrRowID + "'");
                        break;
                }
                lstrQuery.Append(" AND B.ACTIONTYPE IN ('Z','X') ORDER BY B.TIMESTAMP DESC");
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                ldtblAuditList = new DataTable();
                ldtblAuditList = objDBHelper.FillDataTable(lstrQuery.ToString());
            }
            catch (Exception ExGetFreezeNotesList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetFreezeNotesList);
            }
            return ldtblAuditList;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateFreezeStatus
        Description : This method used to Update Freeze Status
        Author : Gowrishankar S
        Arguments : string pstrTrialName, string pstrLoginID, string strLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason, DBHelper pobjDBHelper, IDbTransaction dtrCreate
        Returns : boolean
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateFreezeStatus(string pstrTrialName, string pstrLoginID, string strLanguage, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason, bool lblnMonitorUnMonitor, string pstrStatus)
        {
            string lstrDate = string.Empty;
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper lobjDBHelper = null;
            IDbConnection ldconUpdate = null;
            IDbTransaction ldtrUpdate = null;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrDescription = string.Empty;
            string lstrVersionID = string.Empty;
            string lstrValue = string.Empty;
            string lstrComments = string.Empty;
            bool lblnSend;
            bool lblnReturn = false;
            bool lblnResult = true;
            try
            {
                pstrReason = pstrReason.Replace("'", "''");
                lstrComments = pstrReason;
                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT VERSIONID FROM DEPLOYEDFORMDTLS");
                lobjDBHelper = new DBHelper(pstrTrialName);
                lstrVersionID = Convert.ToString(lobjDBHelper.ExecuteScalar(lstrQuery.ToString()));

                NotifyGroup objNotifyGroup = new NotifyGroup();
                CoreLibrary.FreezeUnFreeze objFreeze = new CoreLibrary.FreezeUnFreeze();
                Query objQuery = new Query();
                CoreLibrary.GlobalUpdate objGlobalUpdate = new CoreLibrary.GlobalUpdate();
                ldconUpdate = lobjDBHelper.GetConnObject();
                ldtrUpdate = ldconUpdate.BeginTransaction();

                switch (pstrFromPage)
                {
                    case "SUBJECT":
                        if (pstrStatus == "Z")
                            lstrDescription = "RES_LBL_CRFFROZE";
                        else
                            lstrDescription = "RES_LBL_CRFUNFROZE";
                        if (pstrStatus == "Z")
                            objQuery.CloseQueriesDuringFreeze(pstrTrialName, pstrLoginID, pstrCRFObjectID, "", "", "", "", pstrFromPage, lobjDBHelper, ldtrUpdate);
                        pstrSectionID = "";
                        objFreeze.FreezeSubject(pstrTrialName, pstrCRFObjectID, pstrStatus, lobjDBHelper, ldtrUpdate);
                        break;
                    case "VISIT":
                        if (pstrStatus == "Z")
                            lstrDescription = "RES_LBL_VISITFROZE";
                        else
                            lstrDescription = "RES_LBL_VISITUNFROZE";
                        pstrSectionID = "";
                        if (pstrStatus == "Z")
                            objQuery.CloseQueriesDuringFreeze(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, "", "", "", pstrFromPage, lobjDBHelper, ldtrUpdate);
                        objFreeze.FreezeVisit(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrStatus, lobjDBHelper, ldtrUpdate);
                        if (pstrStatus == "Z")
                            lblnSend = objNotifyGroup.NotifyGroupVisit(pstrVisitID, pstrCRFObjectID, "", pstrStatus, pstrTrialName);
                        break;
                    case "SECTION":
                        if (pstrStatus == "Z")
                            lstrDescription = "RES_LBL_SECTIONFROZE";
                        else
                            lstrDescription = "RES_LBL_SECTIONUNFROZE";
                        objFreeze.FreezeSection(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrStatus, lobjDBHelper, ldtrUpdate);
                        if (pstrStatus == "Z")
                            lblnSend = objNotifyGroup.NotifyGroupSection(pstrSectionID, pstrVisitID, pstrCRFObjectID, "", pstrStatus, pstrTrialName);
                        break;
                    case "FIELD":
                            if (pstrStatus == "Z")
                                lstrDescription = "RES_LBL_DATAFROZE";
                            else
                                lstrDescription = "RES_LBL_DATAUNFROZE";
                            if (pstrFieldID != "")
                            {
                                if (Convert.ToInt32(pstrRowID) == 0)
                                {
                                    if (pstrStatus == "Z")
                                        objQuery.CloseQueriesDuringFreeze(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, "", pstrFromPage, lobjDBHelper, ldtrUpdate);
                                    objFreeze.FreezeField(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrStatus, lobjDBHelper, ldtrUpdate);
                                }
                                else
                                {
                                    if (pstrStatus == "Z")
                                        objQuery.CloseQueriesDuringFreeze(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, "", pstrFromPage, lobjDBHelper, ldtrUpdate);
                                    objFreeze.FreezeMREField(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrStatus, lobjDBHelper, ldtrUpdate);
                                }
                            }
                        break;
                    case "ROW":
                        if (pstrStatus == "Z")
                            objQuery.CloseQueriesDuringFreeze(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, "", pstrRowID, pstrFromPage, lobjDBHelper, ldtrUpdate);
                        objFreeze.FreezeRow(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrRowID, pstrStatus, lstrVersionID, lobjDBHelper, ldtrUpdate);
                        break;
                }
                if (lblnResult)
                {
                    AuditTrails objAuditTrial = new AuditTrails();
                    objAuditTrial.LogCRFAuditTrails(pstrTrialName, strLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, lstrVersionID, pstrLoginID, pstrStatus, pstrDeviceType, lstrValue, "", lstrDescription, lstrComments, lobjDBHelper, ldtrUpdate);
                    if (pstrStatus == "Z")
                    {
                        if (pstrFromPage == "SUBJECT")
                        {
                            lblnSend = objNotifyGroup.NotifyGroupSubject(pstrCRFObjectID, "", pstrStatus, pstrTrialName, lobjDBHelper, ldtrUpdate);
                        }
                    }
                    ldtrUpdate.Commit();
                    lblnReturn = true;
                }
            }
            catch (Exception ExUpdateLockStatus)
            {
                lblnResult = false;
                lblnReturn = false;
                if (ldtrUpdate != null)
                    ldtrUpdate.Rollback();
                string lstrpstrComponentName = string.Empty;
                string lstrpstrEventType = string.Empty;
                EventNotifier objEventNotiFier = new EventNotifier();
                switch (pstrFromPage)
                {
                    case "SUBJECT":
                        lstrDescription = "RES_LBL_FAILEDLOCKUNFREEZECRF";
                        lstrpstrComponentName = "Form Freeze/UnFreeze";
                        lstrpstrEventType = "Form Freeze/UnFreeze";
                        break;
                    case "VISIT":
                        lstrDescription = "RES_LBL_FAILEDLOCKUNFREEZEVISIT";
                        lstrpstrComponentName = "Visit Freeze/UnFreeze";
                        lstrpstrEventType = "Visit Freeze/UnFreeze";
                        break;
                    case "SECTION":
                        lstrDescription = "RES_LBL_FAILEDLOCKUNFREEZESECTION";
                        lstrpstrComponentName = "Section Freeze/UnFreeze";
                        lstrpstrEventType = "Section Freeze/UnFreeze";
                        break;
                    case "FIELD":
                        lstrDescription = "RES_LBL_FAILEDLOCKUNFREEZEFIELD";
                        lstrpstrComponentName = "Field Freeze/UnFreeze";
                        lstrpstrEventType = "Field Freeze/UnFreeze";
                        break;
                    case "ROW":
                        lstrDescription = "RES_LBL_FAILEDLOCKUNFREEZEROW";
                        lstrpstrComponentName = "Row Freeze/UnFreeze";
                        lstrpstrEventType = "Row Freeze/UnFreeze";
                        break;
                }
                objEventNotiFier.LogNonCRFMessage(pstrTrialName, lstrpstrComponentName, "F", pstrLoginID, lstrUTCDateTime, lstrpstrEventType, "", lstrDescription, QueueName.AuditLogQueue);
                AccLogHandler.LogPageException(pstrTrialName, ExUpdateLockStatus);
            }
            finally
            {
                if (lobjDBHelper != null)
                    ldtrUpdate.Dispose();
                lobjDBHelper.GetConnObject().Close();
                lobjDBHelper = null;
            }
            return lblnReturn;
        }

        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateEsigInfo
        Description   : Method is used to update the esignature
        Author        : Bhavya D
        Arguments     : string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrSectionID, 
                 *      string pstrSectionName, string pstrVisitID, string pstrVersionId, string pstrESignStatus, 
                 *      string pstrEsignType, string pstrDeviceType, string pstrContext, string pstrAuditLogMsgSection, string pstrAuditLogECRF, string pstrESignature
        Returns       : bool
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateEsigInfo(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrSectionID, string pstrSectionName, string pstrVisitID, string pstrVersionId, string pstrESignStatus, string pstrEsignType, string pstrDeviceType, string pstrContext, string pstrAuditLogMsgSection, string pstrAuditLogECRF, string pstrESignature)
        {
            DBHelper objDBHelper = null;
            SectionManagement objSecMgmt = null;
            StringBuilder strQuery = null;
            bool blnStatus = false;
            string lstrDescription = string.Empty;
            string lstrCrfStatus = string.Empty;
            string lstrHashedString = string.Empty;
            string lstrRevokeComments = string.Empty;
            string lstrSRESectionData = string.Empty;
            string lstrMRESectionData = string.Empty;
            string lstrPureMRESectionData = string.Empty;
            string lstrEntireSectionData = string.Empty;
            string lstrEsigStatus = string.Empty;

            CoreLibrary.Esignature objEsignature = null;

            try
            {
                string strSCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(pstrTrialName);
                objSecMgmt = new SectionManagement();
                strQuery = new StringBuilder();
                objEsignature = new CoreLibrary.Esignature();
                strSCDateTime = TimeZoneUtility.GetUTC();

                if (pstrESignStatus == "Revoke")
                {
                    lstrEsigStatus = "RQ";
                    lstrCrfStatus = "Signature Required";
                }
                else
                {
                    lstrEsigStatus = "SD";
                    lstrCrfStatus = "Signed";
                }

                if (pstrEsignType == "SECTION")
                {
                    objEsignature.GenerateHashValueForSectionData(pstrTrialName, pstrCRFObjectID, pstrSectionID, pstrVisitID, pstrSectionName, pstrVersionId, ref lstrHashedString);

                    lstrDescription = pstrAuditLogMsgSection;
                    blnStatus = objEsignature.SignUnsignSection(pstrTrialName, pstrLanguage, pstrLoginID, "Sign", lstrEsigStatus, lstrHashedString, Convert.ToInt32(pstrCRFObjectID), Convert.ToInt32(pstrVisitID), Convert.ToInt32(pstrSectionID), lstrDescription, pstrDeviceType, pstrVersionId, pstrContext);
                }
                else
                {
                    lstrDescription = pstrAuditLogECRF;
                    blnStatus = objEsignature.SignSubject(pstrTrialName, pstrLanguage, pstrLoginID, lstrEsigStatus, lstrCrfStatus, Convert.ToInt32(pstrCRFObjectID), lstrDescription, pstrDeviceType, pstrVersionId, pstrESignature);
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(pstrTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objSecMgmt != null)
                {
                    objSecMgmt = null;
                }
                if (strQuery != null)
                {
                    strQuery = null;
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
            return blnStatus;
        }

        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAttachmentList
        Description   : Method is used to get attachment list in subject
        Author        : Bhavya D
        Arguments     : string pstrTrialName, string pstrCRFObjectID, string pstrSectionID, string pstrVisitID, pstrFieldID, pstrRowID, pintTimeZoneDiff
        Returns       : Datatable
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetAttachmentList(string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pintTimeZoneDiff)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DataTable ldtblAttachmentList = null;
            try
            {
                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT ATTACHMENTID, A.CRFOBJECTID,A.ATTACHMENTNAME,A.ATTACHMENTFILENAME,A.DOCID,A.LOGINID,B.FIRSTNAME,B.LASTNAME,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrQuery.Append("TO_CHAR((TIMESTAMP + " + pintTimeZoneDiff + "/24), 'DD-MON-YYYY HH24:MI:SS') TSTAMP");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrQuery.Append("REPLACE(CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),TIMESTAMP),108) AS TSTAMP");
                }

                switch (pstrFromPage)
                {
                    case "SUBJECT":
                        lstrQuery.Append(" ,A.DOCID FROM FORMATTACHMENTS A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID ='" + pstrCRFObjectID + "'");
                        break;
                    case "VISIT":
                        lstrQuery.Append(" ,A.VISITID,A.DOCID FROM VISITATTACHMENTS A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID =");
                        lstrQuery.Append("'" + pstrCRFObjectID + "' ");
                        lstrQuery.Append(" AND VISITID =  ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");
                        break;
                    case "SECTION":
                        lstrQuery.Append(" ,A.VISITID,A.SECTIONID,A.DOCID FROM SECTIONATTACHMENTS A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID =");
                        lstrQuery.Append("'" + pstrCRFObjectID + "' ");
                        lstrQuery.Append(" AND VISITID =  ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");
                        lstrQuery.Append(" AND SECTIONID =  ");
                        lstrQuery.Append("'" + pstrSectionID + "' ");
                        break;
                    case "FIELD":
                        if (pstrFieldID != "")
                        {
                            if (Convert.ToInt32(pstrRowID) == 0)
                            {
                                lstrQuery.Append(" ,A.VISITID,A.SECTIONID,A.FIELDID,A.DOCID FROM FIELDATTACHMENTS A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID =");
                                lstrQuery.Append("'" + pstrCRFObjectID + "' ");
                                lstrQuery.Append(" AND VISITID =  ");
                                lstrQuery.Append("'" + pstrVisitID + "' ");
                                lstrQuery.Append(" AND SECTIONID =  ");
                                lstrQuery.Append("'" + pstrSectionID + "' ");
                                lstrQuery.Append(" AND FIELDID = ");
                                lstrQuery.Append("'" + pstrFieldID + "'");
                            }
                            else
                            {
                                lstrQuery.Append(" ,A.VISITID,A.SECTIONID,A.FIELDID,A.MR_ROWID,A.DOCID FROM MRFIELDATTACHMENTS A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID =");
                                lstrQuery.Append("'" + pstrCRFObjectID + "' ");
                                lstrQuery.Append(" AND VISITID =  ");
                                lstrQuery.Append("'" + pstrVisitID + "'");
                                lstrQuery.Append(" AND SECTIONID =  ");
                                lstrQuery.Append("'" + pstrSectionID + "'");
                                lstrQuery.Append(" AND FIELDID = ");
                                lstrQuery.Append("'" + pstrFieldID + "'");
                                lstrQuery.Append(" AND MR_ROWID = ");
                                lstrQuery.Append("'" + pstrRowID + "'");
                            }
                        }
                        break;
                    case "ROW":
                        lstrQuery.Append(" ,A.VISITID,A.SECTIONID,A.MR_ROWID,A.DOCID FROM MRROWATTACHMENTS A,CTUSER B WHERE A.LOGINID=B.LOGINID AND CRFOBJECTID =");
                        lstrQuery.Append("'" + pstrCRFObjectID + "' ");
                        lstrQuery.Append(" AND VISITID =  ");
                        lstrQuery.Append("'" + pstrVisitID + "' ");
                        lstrQuery.Append(" AND SECTIONID =  ");
                        lstrQuery.Append("'" + pstrSectionID + "' ");
                        lstrQuery.Append(" AND MR_ROWID = ");
                        lstrQuery.Append("'" + pstrRowID + "'");
                        break;
                }
                lstrQuery.Append(" ORDER BY TIMESTAMP DESC ");
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                ldtblAttachmentList = new DataTable();
                ldtblAttachmentList = objDBHelper.FillDataTable(lstrQuery.ToString());
            }
            catch (Exception ExGetFreezeNotesList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetFreezeNotesList);
            }
            return ldtblAttachmentList;
        }

        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : AddAttachment
        Description   : Method is used to add attachment in subject
        Author        : Bhavya D
        Arguments     : string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrSectionID, 
                 *      string pstrSectionName, string pstrVisitID, string pstrVersionId, string pstrESignStatus, 
                 *      string pstrEsignType, string pstrDeviceType, string pstrContext, string pstrAuditLogMsgSection, string pstrAuditLogECRF, string pstrESignature
        Returns       : Datatable
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public bool AddAttachment(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrFromPage, string pstrVersionID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrAttachmentFileName, string pstrDeviceType, string pstrReason, string pstrDocID, bool pblnUploadFile, string pstrUploadErr, ref string pstrlblStatusMsg)
        {
            string lstrDate = string.Empty;
            StringBuilder lstrQuery = new StringBuilder();
            GlobalizationManager objGlobal = new GlobalizationManager();
            DBHelper objDBHelper = null;
            IDbConnection ldconAttachments = null;
            IDbTransaction ldtrAttachments = null;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrDescription = string.Empty;
            string lstrVersionID = string.Empty;
            string lstrValue = string.Empty;
            string lstrComments = string.Empty;
            bool lblnResult = true;
            string lstrError = string.Empty;
            string lstrSeqQuery = string.Empty;
            string strResourceDesc = string.Empty;
            int lintAttachID = 0;
            try
            {
                #region "UploadDoc"
                if (pblnUploadFile == false)
                {
                    if (pstrUploadErr == "1")
                    {
                        pstrlblStatusMsg = "";
                        pstrlblStatusMsg = objGlobal.GetResourceLabel(pstrLanguage, "RES_LBL_FILEATTACH", ref strResourceDesc);
                    }
                    else
                    {
                        pstrlblStatusMsg = "";
                        pstrlblStatusMsg = objGlobal.GetResourceLabel(pstrLanguage, "RES_MSG_FAILEDUPLOADINGATTACHMENT", ref strResourceDesc);
                    }
                    lblnResult = false;
                }
                #endregion "UploadDoc"
                objDBHelper = new DBHelper(pstrTrialName);
                if (lblnResult == true)
                {
                    pstrReason = pstrReason.Replace("'", "''");
                    lstrQuery.Length = 0;

                    lstrValue = pstrAttachmentFileName;
                    lstrComments = pstrReason;
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSeqQuery = "SELECT {0}.NEXTVAL FROM DUAL";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSeqQuery = "SELECT NEXT VALUE FOR {0}";
                    #region "Insert Attachments"
                    switch (pstrFromPage)
                    {
                        case "SUBJECT":
                            lstrSeqQuery = string.Format(lstrSeqQuery, "FORMATTSEQ");
                            lintAttachID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSeqQuery));
                            lstrDescription = "RES_LBL_ECRFATTACHMENT";
                            lstrQuery.Length = 0;
                            lstrQuery.Append("INSERT INTO FORMATTACHMENTS(ATTACHMENTID, CRFOBJECTID,ATTACHMENTNAME,ATTACHMENTFILENAME,DOCID,LOGINID,TIMESTAMP) VALUES(");
                            lstrQuery.Append("'" + lintAttachID.ToString() + "',");
                            lstrQuery.Append("'" + pstrCRFObjectID + "',");
                            break;
                        case "VISIT":
                            lstrSeqQuery = string.Format(lstrSeqQuery, "VISITATTSEQ");
                            lintAttachID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSeqQuery));
                            lstrDescription = "RES_LBL_VISITATTACHMENT";
                            lstrQuery.Length = 0;
                            lstrQuery.Append("INSERT INTO VISITATTACHMENTS(ATTACHMENTID, CRFOBJECTID,VISITID,ATTACHMENTNAME,ATTACHMENTFILENAME,DOCID,LOGINID,TIMESTAMP) VALUES(");
                            lstrQuery.Append("'" + lintAttachID.ToString() + "',");
                            lstrQuery.Append("'" + pstrCRFObjectID + "',");
                            lstrQuery.Append("'" + pstrVisitID + "',");
                            break;
                        case "SECTION":
                            lstrSeqQuery = string.Format(lstrSeqQuery, "SECTIONATTSEQ");
                            lintAttachID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSeqQuery));
                            lstrDescription = "RES_LBL_SECTIONATTACHMENT";
                            lstrQuery.Length = 0;
                            lstrQuery.Append("INSERT INTO SECTIONATTACHMENTS(ATTACHMENTID, CRFOBJECTID,VISITID,SECTIONID,ATTACHMENTNAME,ATTACHMENTFILENAME,DOCID,LOGINID,TIMESTAMP) VALUES(");
                            lstrQuery.Append("'" + lintAttachID.ToString() + "',");
                            lstrQuery.Append("'" + pstrCRFObjectID + "',");
                            lstrQuery.Append("'" + pstrVisitID + "',");
                            lstrQuery.Append("'" + pstrSectionID + "',");
                            break;
                        case "FIELD":
                            if (pstrFieldID != "")
                            {
                                lstrDescription = "RES_LBL_FIELDATTACHMENT";
                                if (Convert.ToInt32(pstrRowID) == 0)
                                {
                                    lstrSeqQuery = string.Format(lstrSeqQuery, "FIELDATTSEQ");
                                    lintAttachID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSeqQuery));
                                    lstrQuery.Length = 0;
                                    lstrQuery.Append("INSERT INTO FIELDATTACHMENTS(ATTACHMENTID, CRFOBJECTID,VISITID,SECTIONID,FIELDID,ATTACHMENTNAME,ATTACHMENTFILENAME,DOCID,LOGINID,TIMESTAMP) VALUES(");
                                    lstrQuery.Append("'" + lintAttachID.ToString() + "',");
                                    lstrQuery.Append("'" + pstrCRFObjectID + "',");
                                    lstrQuery.Append("'" + pstrVisitID + "',");
                                    lstrQuery.Append("'" + pstrSectionID + "',");
                                    lstrQuery.Append("'" + pstrFieldID + "',");
                                }
                                else
                                {
                                    lstrSeqQuery = string.Format(lstrSeqQuery, "MRFIELDATTSEQ");
                                    lintAttachID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSeqQuery));
                                    lstrQuery.Length = 0;
                                    lstrQuery.Append("INSERT INTO MRFIELDATTACHMENTS(ATTACHMENTID, CRFOBJECTID,VISITID,SECTIONID,FIELDID,MR_ROWID,ATTACHMENTNAME,ATTACHMENTFILENAME,DOCID,LOGINID,TIMESTAMP) VALUES(");
                                    lstrQuery.Append("'" + lintAttachID.ToString() + "',");
                                    lstrQuery.Append("'" + pstrCRFObjectID + "',");
                                    lstrQuery.Append("'" + pstrVisitID + "',");
                                    lstrQuery.Append("'" + pstrSectionID + "',");
                                    lstrQuery.Append("'" + pstrFieldID + "',");
                                    lstrQuery.Append("'" + pstrRowID + "',");
                                }
                            }
                            break;
                        case "ROW":
                            lstrSeqQuery = string.Format(lstrSeqQuery, "MRROWATTSEQ");
                            lintAttachID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSeqQuery));
                            lstrDescription = "RES_LBL_ROWATTACHMENT";
                            lstrQuery.Length = 0;
                            lstrQuery.Append("INSERT INTO MRROWATTACHMENTS(ATTACHMENTID, CRFOBJECTID,VISITID,SECTIONID,MR_ROWID,ATTACHMENTNAME,ATTACHMENTFILENAME,DOCID,LOGINID,TIMESTAMP) VALUES(");
                            lstrQuery.Append("'" + lintAttachID.ToString() + "',");
                            lstrQuery.Append("'" + pstrCRFObjectID + "',");
                            lstrQuery.Append("'" + pstrVisitID + "',");
                            lstrQuery.Append("'" + pstrSectionID + "',");
                            lstrQuery.Append("'" + pstrRowID + "',");
                            break;
                    }
                    lstrQuery.Append("'" + pstrReason + "',");
                    lstrQuery.Append("'" + pstrAttachmentFileName + "',");
                    lstrQuery.Append("'" + pstrDocID + "',");
                    lstrQuery.Append("'" + pstrLoginID + "',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery.Append("convert(datetime,'" + lstrUTCDateTime + "') ");
                    lstrQuery.Append(")");
                    #endregion "Insert Attachments"

                    ldconAttachments = objDBHelper.GetConnObject();
                    ldtrAttachments = ldconAttachments.BeginTransaction();
                    int intResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrAttachments);
                    AuditTrails objAuditTrial = new AuditTrails();
                    objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrVersionID, pstrLoginID, "A", pstrDeviceType, lstrValue, "", lstrDescription, lstrComments, objDBHelper, ldtrAttachments);
                    ldtrAttachments.Commit();
                    lblnResult = true;
                }
            }
            catch (Exception ExAddNotes)
            {
                lblnResult = false;
                if (ldtrAttachments != null)
                    ldtrAttachments.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExAddNotes);
            }
            finally
            {
                if (objDBHelper != null)
                    ldtrAttachments.Dispose();
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return lblnResult;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteAttachment
        Description : This Method is used to delete attachment
        Author : Bhavya D
        Arguments : pstrTrialName, pstrLoginID, pstrLanguage, pstrVersionID, pstrFromPage, pstrAttachmentID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrDeviceType
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool DeleteAttachment(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrVersionID, string pstrFromPage, string pstrFileNamewithPath, string pstrAttachmentID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrDeviceType)
        {
            string lstrQuery = string.Empty;
            int lintExecuteResult = 0;
            string lstrResourceDesc = string.Empty;
            string lstrComments = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection dconAttchment = null;
            IDbTransaction dtrAttchment = null;
            try
            {
                lstrQuery = "DELETE FROM ";
                switch (pstrFromPage)
                {
                    case "SUBJECT":
                        lstrQuery = lstrQuery + " FORMATTACHMENTS ";
                        break;
                    case "VISIT":
                        lstrQuery = lstrQuery + " VISITATTACHMENTS ";
                        break;
                    case "SECTION":
                        lstrQuery = lstrQuery + " SECTIONATTACHMENTS ";
                        break;
                    case "FIELD":
                        if (Convert.ToInt32(pstrRowID) == 0)
                        {
                            lstrQuery = lstrQuery + " FIELDATTACHMENTS ";
                        }
                        else
                        {
                            lstrQuery = lstrQuery + " MRFIELDATTACHMENTS ";
                        }
                        break;
                    case "ROW":
                        lstrQuery = lstrQuery + " MRROWATTACHMENTS ";
                        break;
                }
                lstrQuery = lstrQuery + " WHERE ATTACHMENTID IN(" + pstrAttachmentID + ")";
                dconAttchment = objDBHelper.GetConnObject();
                dtrAttchment = dconAttchment.BeginTransaction();
                lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery, dtrAttchment);
                AuditTrails objAuditTrial = new AuditTrails();
                objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrVersionID, pstrLoginID, "A", pstrDeviceType, string.Empty, "", "RES_MSG_ATTACHDELETED", lstrComments, objDBHelper, dtrAttchment);
                dtrAttchment.Commit();
                if (File.Exists(pstrFileNamewithPath))
                {
                    File.Delete(pstrFileNamewithPath);
                }
                return true;
            }
            catch (Exception ExDeleteAttachment)
            {
                AccLogHandler.LogException(pstrTrialName, ExDeleteAttachment);
                return false;
            }
        }

        #region GetSubjectStatus
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSubjectStatus
        Description   : Method is used to get the subjectstatus
        Author        : Prakash Natarajan
        Arguments     : pstrTrialName,pstrCrfobjectID
        Returns       : string
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetSubjectStatus(string pstrTrialName, string pstrCrfobjectID)
        {
            string lstrstrSQL = string.Empty;
            string lstrSubjectStatus = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                lstrstrSQL = "SELECT STATUS FROM CRFDATA WHERE CRFOBJECTID = " + pstrCrfobjectID;
                lstrSubjectStatus = Convert.ToString(objDBHelper.ExecuteScalar(lstrstrSQL));
                return lstrSubjectStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
                return null;
            }
        }
        #endregion GetSubjectStatus
        #region GetSubjectVisitSectionStatus
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSubjectVisitSectionStatus
        Description   : Method is used to get the Subject ,Visit and Section status,lock,freeze and esign Status
        Author        : Prakash Natarajan
        Arguments     : pstrTrialName,pstrCrfobjectID,pstrVisitID,pstrSectionID
        Returns       : N/A
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public static bool GetSubjectVisitSectionStatus(string pstrTrialName, string pstrCrfobjectID, string pstrVisitID, string pstrSectionID)
        {
            StringBuilder lstrSQL = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            int lintSubjectStatus = 0;
            int lintVisitStatus = 0;
            int lintSectionStatus = 0;
            try
            {
                lstrSQL.Length = 0;
                lstrSQL.Append("SELECT COUNT(*) FROM CRFDATA WHERE (STATUS <>'D' OR STATUS IS NULL) AND (LOCKSTATUS <>'L' OR LOCKSTATUS IS NULL)");
                lstrSQL.Append(" AND (ESIGSTATUS <> 'SD' OR ESIGSTATUS IS NULL) AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL) AND CRFOBJECTID='" + pstrCrfobjectID + "'");
                lintSubjectStatus = Convert.ToInt32(objDBHelper.ExecuteScalar(Convert.ToString(lstrSQL)));

                lstrSQL.Length = 0;
                lstrSQL.Append("SELECT COUNT(*) FROM CRFVISITS WHERE (STATUS <>'D' OR STATUS IS NULL) AND (LOCKSTATUS <>'L' OR LOCKSTATUS IS NULL)");
                lstrSQL.Append(" AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL) AND CRFOBJECTID='" + pstrCrfobjectID + "' AND VISITID=" + pstrVisitID + "");
                lintVisitStatus = Convert.ToInt32(objDBHelper.ExecuteScalar(Convert.ToString(lstrSQL)));

                lstrSQL.Length = 0;
                lstrSQL.Append("SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE (STATUS <>'D' OR STATUS IS NULL) AND (LOCKSTATUS <>'L' OR LOCKSTATUS IS NULL)");
                lstrSQL.Append(" AND (ESIGSTATUS <> 'SD' OR ESIGSTATUS IS NULL) AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL) AND CRFOBJECTID='" + pstrCrfobjectID + "' AND VISITID=" + pstrVisitID + " AND SECTIONID=" + pstrSectionID + "");
                lintSectionStatus = Convert.ToInt32(objDBHelper.ExecuteScalar(Convert.ToString(lstrSQL)));

                if (lintSubjectStatus == 0 || lintVisitStatus == 0 || lintSectionStatus == 0)
                    return false;
                else
                    return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
                return false;
            }
        }
        #endregion GetSubjectStatus

        #region RevokeForceCompleteStatus
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : RevokeForceCompleteStatus
        Description   : Method is used to revoke the forcecomplete status of the subject,visit and section
        Author        : Prakash Natarajan
        Arguments     : pstrTrialName,pstrCrfobjectID,pstrVisitID,pstrSectionID
        Returns       : N/A
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public static int RevokeForceCompleteStatus(string pstrTrialName, string pstrCrfobjectID, string pstrVisitID,
            string pstrSectionID, string pstrLanguage, string pstrDeviceType, string pstrLoginID)
        {
            StringBuilder lstrSQL = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection objConn = objDBHelper.GetConnObject();
            IDbTransaction objTrans = objConn.BeginTransaction();
            GlobalizationManager objGlobal = new GlobalizationManager();
            AuditTrails objAudit = new AuditTrails();
            string lstrResourceID = "RES_MSG_SECREVOKEMARKCOMPLETED";
            string lstrVersionID = string.Empty;
            string lstrResourceDesc = string.Empty;
            string lstrSecComments = objGlobal.GetResourceLabel(pstrLanguage, "RES_MSG_SECTIONREVOKEMARKCOMPLETED", ref lstrResourceDesc);
            // string lstrVisitComments = objGlobal.GetResourceLabel(pstrLanguage, "RES_LBL_BULKMARKRESTREDVISIT", ref lstrResourceDesc);
            // string lstrSubComments = objGlobal.GetResourceLabel(pstrLanguage, "RES_LBL_BULKMARKRESTREDSUBJECTS", ref lstrResourceDesc);
            int lintResult = 0;
            try
            {
                lstrSQL.Length = 0;
                lstrSQL.Append(" UPDATE CRFVISITSECTIONS SET FORCECOMPLETE='N' WHERE CRFOBJECTID='" + pstrCrfobjectID + "' AND VISITID=" + pstrVisitID + " AND SECTIONID=" + pstrSectionID + "");
                lintResult = objDBHelper.ExecuteNonQuery(Convert.ToString(lstrSQL), objTrans);

                //lstrSQL.Length = 0;
                //lstrSQL.Append(" UPDATE CRFVISITS SET FORCECOMPLETE='N' WHERE CRFOBJECTID='" + pstrCrfobjectID + "' AND VISITID=" + pstrVisitID + "");
                //lintResult = objDBHelper.ExecuteNonQuery(Convert.ToString(lstrSQL), objTrans);

                //lstrSQL.Length = 0;
                //lstrSQL.Append(" UPDATE CRFDATA SET FORCECOMPLETE='N' WHERE CRFOBJECTID='" + pstrCrfobjectID + "' ");
                //lintResult = objDBHelper.ExecuteNonQuery(Convert.ToString(lstrSQL), objTrans);

                lstrSQL.Length = 0;
                lstrSQL.Append("SELECT VERSIONID FROM CRFDATA WHERE CRFOBJECTID = " + pstrCrfobjectID);
                lstrVersionID = Convert.ToString(objDBHelper.ExecuteScalar(Convert.ToString(lstrSQL), objTrans));

                objAudit.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCrfobjectID, pstrVisitID, pstrSectionID, string.Empty, string.Empty, lstrVersionID, pstrLoginID, "M",
                                            pstrDeviceType, string.Empty, string.Empty, lstrResourceID, lstrSecComments, objDBHelper, objTrans);
                objTrans.Commit();
                return lintResult;

            }
            catch (Exception ex)
            {
                objTrans.Rollback();
                AccLogHandler.LogException(pstrTrialName, ex);
                return lintResult;
            }
        }
        #endregion


        #region EnrollRandomizedSubject
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : EnrollRandomizedSubject
        Description : This Method is used to enroll the randomized subject
        Author : Prakash Natarajan
        Arguments :string pstrTrialName, string pstrCRFObjectID, string pstrSiteID, string pstrSubjectID, string pstrEnrollmentDate, string pstrVersionID
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void EnrollRandomizedSubject(string pstrTrialName, string pstrCRFObjectID, string pstrSiteID,
                        string pstrSubjectID, string pstrEnrollmentDate, string pstrVersionID)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
            IDbConnection objConn = objDBHelper.GetConnObject();
            IDbTransaction objTrans = null;
            SectionManagement objSecMgmt = new SectionManagement();
            try
            {
                string lstrSQL = "UPDATE CRFDATA SET STATUS='Q',SUBJECTSTATUS='Enrolled', SUBJECTID = '" + pstrSubjectID + "', ENROLLMENTDATE = ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrSQL += "to_date('" + pstrEnrollmentDate + "','DD-MON-YYYY HH24:MI') ";
                }
                else
                {
                    lstrSQL += "CONVERT(DATETIME,'" + pstrEnrollmentDate + "',110) ";
                }
                lstrSQL += " WHERE CRFOBJECTID= '" + pstrCRFObjectID + "'";
                objTrans = objConn.BeginTransaction();
                objDBHelper.ExecuteNonQuery(lstrSQL, objTrans);         
                objTrans.Commit();
            }
            catch (Exception)
            {
                objTrans.Rollback();
                throw;
            }
        }
        #endregion EnrollRandomizedSubject

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPopUpSubjectListForBulkMonitorUnMonitor
        Description : To List subjects for Bulk Monitor/UnMonitor page
        Author : GIRIDHARAN SIVARAMAN
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords, pstrLoginId, pstrbulkmonitorMode
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetPopUpSubjectListForBulkMonitorUnMonitor(string pstrTrialName, string pstrAdditionalWhereCondition, int pintStartNum, int pintEndNum, ref int intTotalRecords, string pstrLoginId, string pstrbulkmonitorMode)
        {
            DataTable dtblSubject = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            string lstrSiteIds = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            User objUser = new User();
            try
            {


                strQuery.Length = 0;
                lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrLoginId);
                strQuery.Append(" SELECT  A.CRFOBJECTID, SUBJECTID, SITEIDENTIFIER, RANK,TOTALROWCOUNT FROM (SELECT  A.CRFOBJECTID, SUBJECTID, SITE.SITEIDENTIFIER, ROW_NUMBER() OVER(ORDER BY SUBJECTID ASC) AS RANK,");

                strQuery.Append(" COUNT(SUBJECTID) OVER (ORDER BY SUBJECTID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) TOTALROWCOUNT FROM");
                strQuery.Append(" (SELECT CRFOBJECTID, CASE ");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append(" NVL(SUBJECTID,' ') ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append(" ISNULL(SUBJECTID,' ') ");
                strQuery.Append(" WHEN ' ' THEN SCREENINGID ELSE SUBJECTID END AS SUBJECTID,SCREENINGID,SITEID FROM CRFDATA WHERE ");
                strQuery.Append(" LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL OR FREEZESTATUS = 'X')  ) A INNER JOIN SITE ON SITE.SITEID = A.SITEID AND SITE.STATUS = 'A'");
                strQuery.Append(" INNER JOIN (SELECT DISTINCT CRFOBJECTID FROM CRFVISITS WHERE STATUS <> 'A' )CV ON CV.CRFOBJECTID = A.CRFOBJECTID");
                strQuery.Append(" INNER JOIN (SELECT DISTINCT CRFOBJECTID FROM CRFVISITSECTIONS C1 WHERE (EXISTS (SELECT * FROM (SELECT SUM(RECCOUNT) CT FROM(");
                strQuery.Append(" SELECT COUNT(CRFOBJECTID) RECCOUNT FROM CRFADJUDICATIONLOG WHERE CRFOBJECTID = C1.CRFOBJECTID AND VISITID = C1.VISITID AND SECTIONID = C1.SECTIONID UNION");
                strQuery.Append(" SELECT COUNT(CRFOBJECTID) RECCOUNT FROM  CRFMREADJUDICATIONLOG WHERE CRFOBJECTID = C1.CRFOBJECTID AND VISITID = C1.VISITID AND SECTIONID = C1.SECTIONID)S");
                strQuery.Append(" )D WHERE CT = 0 OR EXISTS(SELECT * FROM CRFVISITSECTIONS WHERE CRFOBJECTID = C1.CRFOBJECTID AND VISITID = C1.VISITID AND SECTIONID = C1.SECTIONID AND PASSSTATUS = 'R' )))");
                strQuery.Append(" AND ((LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL OR FREEZESTATUS = 'X') AND STATUS IN ('I','C')) OR (STATUS IN ('M','K') AND FORCECOMPLETE = 'Y' AND ESIGSTATUS IN('RQ','IV','SD','NA')))");
                if (pstrbulkmonitorMode != null)
                {
                    if (pstrbulkmonitorMode == "M")
                    {
                        strQuery.Append(" AND MONITORSTATUS IN ('N')  ) B ON B.CRFOBJECTID  = A.CRFOBJECTID");
                    }
                    else if (pstrbulkmonitorMode == "N")
                    {
                        strQuery.Append(" AND MONITORSTATUS IN ('M')  ) B ON B.CRFOBJECTID  = A.CRFOBJECTID");
                    }
                } 
                if (lstrSiteIds != "-10000")
                    strQuery.Append(" AND SITE.SITEID IN (" + lstrSiteIds + ") ");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" " + pstrAdditionalWhereCondition);
                strQuery.Append(" ) A ");
                strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" ORDER BY RANK ASC ");
                dtblSubject = objDBHelper.FillDataTable(strQuery.ToString());

                if (dtblSubject != null && dtblSubject.Rows.Count > 0)
                {
                    intTotalRecords = Convert.ToInt32(dtblSubject.Rows[0]["TOTALROWCOUNT"]);
                    dtblSubject.Columns.Remove("TOTALROWCOUNT");
                }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                objDBHelper = null;
            }
            return dtblSubject;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : BulkMonitorUnMonitorForSubjects
        Description : To bulk monitor/unmonitor subjects for selected subjects
        Author : GIRIDHARAN SIVARAMAN
        Arguments : string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrStatus, string pstrWhereConditionValue, string pstrComments, ref int pintUpdateCount
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool BulkMonitorUnMonitorForSubjects(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrStatus, string pstrWhereConditionValue, string pstrComments, ref int pintUpdateCount)
        {
            bool lblnResult = true;
            string strFieldID = string.Empty;
            string strRowID = string.Empty;
            string strValue = string.Empty;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrSqlQuery = string.Empty;

            string strDescription = string.Empty;
            string strVisitID = string.Empty;
            string strSectionID = string.Empty;
            string strVersionID = string.Empty;
            string strCRFObjectID = string.Empty;
            string strMonNotes = string.Empty;

            DBHelper objDBHelper = null;
            DataTable ldtblVisitSections = new DataTable();
            StringBuilder strQuery = new StringBuilder();

            IDbConnection dconCRFVisitSections = null;
            IDbTransaction dtrCRFVisitSections = null;


            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                lstrSqlQuery = " SELECT  B.CRFOBJECTID, B.VISITID, B.SECTIONID FROM (SELECT CRFOBJECTID,SITEID FROM CRFDATA";
                lstrSqlQuery = lstrSqlQuery + " WHERE CRFOBJECTID IN (" + pstrWhereConditionValue + ")";
                lstrSqlQuery = lstrSqlQuery + " AND LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL OR FREEZESTATUS = 'X')  ) A";
                lstrSqlQuery = lstrSqlQuery + " INNER JOIN SITE ON SITE.SITEID = A.SITEID AND SITE.STATUS = 'A' INNER JOIN (SELECT DISTINCT CRFOBJECTID FROM CRFVISITS";
                lstrSqlQuery = lstrSqlQuery + " WHERE CRFOBJECTID IN (" + pstrWhereConditionValue + ")";
                lstrSqlQuery = lstrSqlQuery + " AND STATUS <> 'A' )CV ON CV.CRFOBJECTID = A.CRFOBJECTID INNER JOIN (SELECT  CRFOBJECTID, VISITID, SECTIONID FROM CRFVISITSECTIONS C1";
                lstrSqlQuery = lstrSqlQuery + " WHERE CRFOBJECTID IN (" + pstrWhereConditionValue + ")";
                lstrSqlQuery = lstrSqlQuery + " AND (EXISTS (SELECT * FROM (SELECT SUM(RECCOUNT) CT FROM (SELECT COUNT(CRFOBJECTID) RECCOUNT FROM CRFADJUDICATIONLOG";
                lstrSqlQuery = lstrSqlQuery + " WHERE CRFOBJECTID = C1.CRFOBJECTID AND VISITID = C1.VISITID AND SECTIONID = C1.SECTIONID UNION SELECT COUNT(CRFOBJECTID) RECCOUNT FROM  CRFMREADJUDICATIONLOG";
                lstrSqlQuery = lstrSqlQuery + " WHERE CRFOBJECTID = C1.CRFOBJECTID AND VISITID = C1.VISITID AND SECTIONID = C1.SECTIONID)S )D WHERE CT = 0 OR EXISTS(SELECT * FROM CRFVISITSECTIONS";
                lstrSqlQuery = lstrSqlQuery + " WHERE CRFOBJECTID = C1.CRFOBJECTID AND VISITID = C1.VISITID AND SECTIONID = C1.SECTIONID AND PASSSTATUS = 'R' )))";
                lstrSqlQuery = lstrSqlQuery + " AND ((LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL OR FREEZESTATUS = 'X') AND STATUS IN ('I','C')) OR (STATUS IN ('M','K') AND FORCECOMPLETE = 'Y' AND ESIGSTATUS IN('RQ','IV','SD','NA')))";
                lstrSqlQuery = lstrSqlQuery + " AND MONITORSTATUS NOT IN ('" + pstrStatus + "') ) B ON B.CRFOBJECTID  = A.CRFOBJECTID ";

                dconCRFVisitSections = objDBHelper.GetConnObject();
                dtrCRFVisitSections = dconCRFVisitSections.BeginTransaction();
                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = objDBHelper.ExecuteDataReader(lstrSqlQuery, objDBParam, dtrCRFVisitSections);
                ldtblVisitSections.Load(objIDReader);

                pintUpdateCount = ldtblVisitSections.Rows.Count;

                if (pstrStatus == "M")
                {
                    strDescription = "RES_LBL_MONITORED";
                    strMonNotes = "Monitored$#%$" + pstrComments;
                }
                else
                {
                    strDescription = "RES_LBL_UNMONITORED";
                    strMonNotes = "Un-Monitored$#%$" + pstrComments;
                }

                strQuery.Length = 0;
                strQuery.Append("SELECT VERSIONID FROM DEPLOYEDFORMDTLS");

                objDBHelper = new DBHelper(pstrTrialName);

                strVersionID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));

                AuditTrails objAuditTrial = new AuditTrails();

                for (int lintVistSecLoop = 0; lintVistSecLoop < ldtblVisitSections.Rows.Count; lintVistSecLoop++)
                {

                    strVisitID = Convert.ToString(ldtblVisitSections.Rows[lintVistSecLoop]["VISITID"]);
                    strSectionID = Convert.ToString(ldtblVisitSections.Rows[lintVistSecLoop]["SECTIONID"]);
                    strCRFObjectID = Convert.ToString(ldtblVisitSections.Rows[lintVistSecLoop]["CRFOBJECTID"]);

                    strQuery.Length = 0;
                    strQuery.Append("UPDATE CRFVISITSECTIONS SET MONITORSTATUS = '" + pstrStatus + "' WHERE CRFOBJECTID='" + strCRFObjectID + "'");
                    strQuery.Append(" AND VISITID='" + strVisitID + "'");
                    strQuery.Append(" AND SECTIONID='" + strSectionID + "'");
                    int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCRFVisitSections);

                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO SECTIONNOTES(CRFOBJECTID,VISITID,SECTIONID,TIMESTAMP,NOTES,PRIORITY,LOGINID) VALUES(");
                    strQuery.Append(" '" + strCRFObjectID + "',");
                    strQuery.Append(" '" + strVisitID + "',");
                    strQuery.Append(" '" + strSectionID + "',");

                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strUTCDateTime + "')");

                    strQuery.Append(" ,'" + strMonNotes + "',");
                    strQuery.Append(" '" + pstrStatus + "','" + pstrLoginID + "'");
                    strQuery.Append(" )");

                    int intResult1 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCRFVisitSections);
                    objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrLanguage, strCRFObjectID, strVisitID, strSectionID, strFieldID, strRowID, strVersionID, pstrLoginID, pstrStatus, "DeskTop", strValue, "", strDescription, pstrComments, objDBHelper, dtrCRFVisitSections);

                }
                dtrCRFVisitSections.Commit();

            }
            catch (Exception ex)
            {
                if (dtrCRFVisitSections != null)
                {
                    dtrCRFVisitSections.Rollback();
                    dconCRFVisitSections.Dispose();
                }

                lblnResult = false;
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                if(objDBHelper != null)
                    dtrCRFVisitSections.Dispose();
                dconCRFVisitSections.Close();
                objDBHelper = null;
                ldtblVisitSections = null;

            }
            return lblnResult;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSubjectsForSites
        Description : To get all subjects for selected sites
        Author : GIRIDHARAN SIVARAMAN
        Arguments : string pstrTrialName, string pstrWhereCondition
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public string GetSubjectsForSites(string pstrTrialName, string pstrWhereCondition)
        {
            int lintSubjectCount = 0;
            string lstrresult = string.Empty;
            string lstrstrSQL = string.Empty;
            string lstrCRFObjectID = string.Empty;
            DataTable ldtblSubjectList = new DataTable();
            IDbConnection dconCRFVisitSections = null;
            IDbTransaction dtrCRFVisitSections = null;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                lstrstrSQL = "SELECT CRFOBJECTID FROM CRFDATA INNER JOIN SITE ON CRFDATA.SITEID = SITE.SITEID AND SITE.STATUS IN ('A') WHERE CRFDATA.SITEID IN (" + pstrWhereCondition + ") AND CRFDATA.LOCKSTATUS <> 'L' AND (CRFDATA.FREEZESTATUS <> 'Z' OR CRFDATA.FREEZESTATUS IS NULL OR CRFDATA.FREEZESTATUS = 'X')";
                dconCRFVisitSections = objDBHelper.GetConnObject();
                dtrCRFVisitSections = dconCRFVisitSections.BeginTransaction();
                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = objDBHelper.ExecuteDataReader(lstrstrSQL, objDBParam, dtrCRFVisitSections);
                ldtblSubjectList.Load(objIDReader);

                lintSubjectCount = ldtblSubjectList.Rows.Count;

                for (int lintSiteLoop = 0; lintSiteLoop < lintSubjectCount; lintSiteLoop++)
                {
                    lstrCRFObjectID = Convert.ToString(ldtblSubjectList.Rows[lintSiteLoop]["CRFOBJECTID"]);
                    lstrresult = lstrresult + lstrCRFObjectID + ",";
                }
            }
            catch (Exception ex)
            {
                if (dtrCRFVisitSections != null)
                {
                    dtrCRFVisitSections.Rollback();
                    dconCRFVisitSections.Dispose();
                }
                lstrresult = string.Empty;
                AccLogHandler.LogException(pstrTrialName, ex);

            }
            finally
            {
                if (objDBHelper != null)
                    dtrCRFVisitSections.Dispose();
                dconCRFVisitSections.Close();
                objDBHelper = null;
                ldtblSubjectList = null;
            }
            return lstrresult;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSubjectsVersionList
        Description : To get a List of subjects and their versions 
        Author : GIRIDHARAN SIVARAMAN
        Arguments : pstrTrialName, plstrCrfobjectIDs
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetSubjectsVersionList(string pstrTrialName, string plstrCrfobjectIDs)
        {
            string strSQL = string.Empty;
            string strVersionID = string.Empty;
            DataTable dtblSubjectVersion = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strSQL = "SELECT CRFOBJECTID,CURRVERSIONID FROM CRFDATA WHERE CRFOBJECTID IN( " + plstrCrfobjectIDs + ")";
                dtblSubjectVersion = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ExGetSubjectVersion)
            {
                dtblSubjectVersion = null;
                AccLogHandler.LogException(pstrTrialName, ExGetSubjectVersion);
            }
            finally
            {
                objDBHelper = null;
            }
            return dtblSubjectVersion;
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPopUpSubjectListForBulkEsignRevoke
        Description : To List subjects for Bulk E-sign/Revoke page
        Author : GIRIDHARAN SIVARAMAN
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords, pstrLoginId, pstrbulkEsignMode
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetPopUpSubjectListForBulkEsignRevoke(string pstrTrialName, string pstrAdditionalWhereCondition, int pintStartNum, int pintEndNum, ref int intTotalRecords,string pstrLoginId, string pstrbulkEsignMode)
        {
            DataTable dtblSubject = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            string lstrSiteIds = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            User objUser = new User();
            try
            {


                strQuery.Length = 0;
                lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrLoginId);
                strQuery.Append(" SELECT CRFOBJECTID, SUBJECTID, SITEIDENTIFIER, RANK, TOTALROWCOUNT FROM ( SELECT A.CRFOBJECTID, SUBJECTID, SITE.SITEIDENTIFIER, ROW_NUMBER() OVER(ORDER BY SUBJECTID ASC) AS RANK,");

                strQuery.Append(" COUNT (SUBJECTID) OVER (ORDER BY SUBJECTID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) TOTALROWCOUNT FROM ( SELECT CRFOBJECTID, CASE");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append(" NVL(SUBJECTID,' ') ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append(" ISNULL(SUBJECTID,' ') ");
                strQuery.Append(" WHEN ' ' THEN SCREENINGID ELSE SUBJECTID END AS SUBJECTID, SCREENINGID, SITEID FROM CRFDATA WHERE STATUS <> 'T'");
                strQuery.Append(" AND LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL OR FREEZESTATUS = 'X')");
                if (pstrbulkEsignMode != null)
                {
                    if (pstrbulkEsignMode == "E")
                    {
                        strQuery.Append(" AND ESIGSTATUS = 'RQ'");
                    }
                    else if (pstrbulkEsignMode == "R")
                    {
                        strQuery.Append(" AND ESIGSTATUS = 'SD'");
                    }
                }
                strQuery.Append(" ) A INNER JOIN SITE ON SITE.SITEID = A.SITEID AND SITE.STATUS = 'A' WHERE ( EXISTS ( SELECT * FROM (");
                strQuery.Append(" SELECT COUNT(*) CT FROM CRFVISITSECTIONS SA, CRFVISITS SB WHERE SA.CRFOBJECTID = A.CRFOBJECTID AND SB.STATUS <> 'A' AND");
                strQuery.Append(" (( SA.STATUS NOT IN('I','C','O','K') AND SA.FORCECOMPLETE != 'Y') OR (SA.ESIGSTATUS NOT IN ('NA','SD') AND SA.STATUS NOT IN('O'))");
                strQuery.Append(" OR UPPER(SA.LOCKSTATUS) = 'L' OR UPPER(SA.FREEZESTATUS) = 'Z') AND SA.CRFOBJECTID = SB.CRFOBJECTID AND SA.VISITID=SB.VISITID ) E");
                strQuery.Append(" WHERE CT = 0 ) AND EXISTS ( SELECT * FROM (SELECT COUNT(*) CQ FROM QUERYMASTER QA, QUERYDETAILS QB WHERE QB.CRFOBJECTID=A.CRFOBJECTID");
                strQuery.Append(" AND QA.STATUS NOT IN ('F','J', 'S') AND QA.QUERYID = QB.QUERYID) E WHERE CQ = 0 ))");
                
                if (lstrSiteIds != "-10000")
                    strQuery.Append(" AND SITE.SITEID IN (" + lstrSiteIds + ") ");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" " + pstrAdditionalWhereCondition);
                strQuery.Append(" ) A ");
                if (!(pintEndNum == -1 || pintStartNum == -1))
                {
                    strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                    strQuery.Append(" ORDER BY RANK ASC ");
                }
                dtblSubject = objDBHelper.FillDataTable(strQuery.ToString());

                if (dtblSubject != null && dtblSubject.Rows.Count > 0)
                {
                    intTotalRecords = Convert.ToInt32(dtblSubject.Rows[0]["TOTALROWCOUNT"]);
                    dtblSubject.Columns.Remove("TOTALROWCOUNT");
                }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                objDBHelper = null;
            }
            return dtblSubject;
        }

        public void UpdateBulkSubjectStatusForMarkComplete(string pstrTrialName, string[] pstrCrfObjectIDs, int pintVisitID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string strSQL = string.Empty;
                foreach (string pstrCRFObjectID in pstrCrfObjectIDs)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSQL = "SELECT Getsubjectstatus(CRFOBJECTID) FROM CRFDATA WHERE CRFOBJECTID = '" + pstrCRFObjectID + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSQL = "SELECT dbo.Getsubjectstatus(CRFOBJECTID) FROM CRFDATA WHERE CRFOBJECTID = '" + pstrCRFObjectID + "'";
                    string strSubSts = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                    bool lblnCompletedMailStatus = false;
                    switch (strSubSts)
                    {
                        case "Completed":
                            {
                                strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'C', SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                NotifyGroup objNotify = new NotifyGroup();
                                objNotify.NotifyGroupSubject(pstrCRFObjectID, string.Empty, "C", pstrTrialName, pobjDBHelper, pobjTrans);
                                lblnCompletedMailStatus = true;
                                break;
                            }
                        case "Enrolled":
                            {
                                strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'Q', SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                break;
                            }
                        case "Signed":
                            {
                                strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'C', ESIGSTATUS='SD', SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                break;

                            }
                        case "Signature Required":
                            {
                                strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                break;

                            }
                        case "Subject Deleted":
                            {
                                strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'H',SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                break;

                            }
                        case "Deleted":
                            {
                                strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'Q',SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                break;

                            }
                        case "Screening":
                            {
                                strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'S',SUBJECTSTATUS='" + strSubSts + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                break;

                            }
                    }

                    strSQL = "SELECT COUNT(CRFOBJECTID) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' {0} AND STATUS NOT IN ('I','C','O','K') AND SECTIONID <> 0";
                    //string strTempSQL = string.Format(strSQL, " AND VISITID = " + pintVisitID);
                    //int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strTempSQL, pobjTrans));
                    strSQL = string.Format(strSQL, string.Empty);
                    int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                    if (intCount == 0)
                    {
                        strSQL = "SELECT COUNT(CRFOBJECTID) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND ESIGSTATUS IN('RQ','IV')";
                        int lintSecESignCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                        if (lintSecESignCount == 0)
                        {
                            strSQL = " UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'C',SUBJECTSTATUS='Completed' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'" +
                                        " AND STATUS = 'Q' AND ESIGSTATUS <> 'RQ' ";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            if (!lblnCompletedMailStatus)
                            {
                                //Notify Subject                            
                                NotifyGroup objNotify = new NotifyGroup();
                                objNotify.NotifyGroupSubject(pstrCRFObjectID, string.Empty, "C", pstrTrialName, pobjDBHelper, pobjTrans);
                                lblnCompletedMailStatus = true;
                            }
                        }
                    }

                    //Merging from Acceliant 7.0.1.5 to Acceliant 7.0.2 - bvelu, Mar 23,2017.
                    strSQL = "select Count(visitid) from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('E','H') AND FORCECOMPLETE != 'Y'";
                    int intOpenVisitCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                    if (intOpenVisitCount > 0)
                    {
                        //strSQL = "SELECT COUNT(CRFOBJECTID) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND STATUS IN ('M') AND FORCECOMPLETE != 'Y' AND SECTIONID <> 0";
                        strSQL = "SELECT COUNT(CRFOBJECTID) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND FORCECOMPLETE != 'Y' AND SECTIONID <> 0";
                        string lstrQuerysql = "SELECT SITETYPE from SITE where SITEID =( SELECT SITEID FROM CRFDATA WHERE CRFOBJECTID='" + pstrCRFObjectID + "')";
                        string lstrSiteType = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrQuerysql, pobjTrans));
                        if (lstrSiteType.ToUpper() == "P")
                        {
                            strSQL += " AND ((PASSSTATUS  IS NULL AND	CRFTRACKPAGESTATUS  IS NULL AND STATUS IN ('M')) ";
                            strSQL += "OR (PASSSTATUS  <> 'R' AND	CRFTRACKPAGESTATUS  IS NOT NULL	and CRFTRACKPAGESTATUS <> 2 and CRFTRACKPAGESTATUS<>3) ";
                            strSQL += "OR	(CRFTRACKPAGESTATUS  IN ( 1  )))";
                        }
                        else
                            strSQL += " AND STATUS IN ('M')";
                        int intOpenSectionCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                        if (intOpenSectionCount > 0)
                        {
                            strSQL = "UPDATE CRFDATA SET PREVSTATUS = STATUS, STATUS = 'Q', SUBJECTSTATUS='Enrolled' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                        }
                    }
                    //Formflow Screening skip start
                    strSQL = "select Count(visitid) from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('R')";
                    int lintScreeningVisitCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                    strSQL = "SELECT FORMFLOWAPPLICABLE FROM DEPLOYEDFORMDTLS";
                    int lintFormFlowApplicable = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL));
                    bool lbFormflowScreen = false;
                    if (lintScreeningVisitCount > 0 && lintFormFlowApplicable == 1)
                    {
                        lbFormflowScreen = true;
                    }
                    if (!lbFormflowScreen)
                    {
                        strSQL = "select Count(visitid) from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('E','H')";
                        int lintInCompleteVisitCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                        if (lintInCompleteVisitCount == 0)
                        {
                            strSQL = "select Count(SectionID) from crfvisitsections where crfobjectid = " + pstrCRFObjectID + " and ESIGSTATUS in ('RQ','IV') and visitid in (select visitid from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('C'))";
                            int lintVisitSectionCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                            if (lintVisitSectionCount == 0)
                            {
                                strSQL = "select Count(CRFOBJECTID) from crfvisitsections where crfobjectid = " + pstrCRFObjectID + " and ESIGSTATUS in ('RQ','IV') and visitid not in (select visitid from crfvisits where crfobjectid = " + pstrCRFObjectID + " and status in ('A'))";
                                int lintCancelVisitSectionCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                                if (lintCancelVisitSectionCount == 0)
                                {
                                    strSQL = "select ESIGSTATUS from crfdata where crfobjectid = " + pstrCRFObjectID;
                                    string lstrSubjectEsigStatus = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                                    strSQL = "UPDATE CRFDATA SET PREVSUBJECTSTATUS = SUBJECTSTATUS, PREVSTATUS = STATUS, ";
                                    if (lstrSubjectEsigStatus == "RQ")
                                        strSQL = strSQL + "SUBJECTSTATUS='Signature Required' ";
                                    if (lstrSubjectEsigStatus == "SD")
                                        strSQL = strSQL + "SUBJECTSTATUS='Signed' ";
                                    if (lstrSubjectEsigStatus == "NA")
                                        strSQL = strSQL + " STATUS = 'C', SUBJECTSTATUS='Completed' ";
                                    strSQL = strSQL + " where crfobjectid = " + pstrCRFObjectID;
                                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                    if (lstrSubjectEsigStatus == "NA" && !lblnCompletedMailStatus)
                                    {
                                        NotifyGroup objNotify = new NotifyGroup();
                                        objNotify.NotifyGroupSubject(pstrCRFObjectID, string.Empty, "C", pstrTrialName, pobjDBHelper, pobjTrans);
                                        lblnCompletedMailStatus = true;
                                    }
                                }
                            }
                        }
                    }
                
                }
                //Formflow Screening skip end               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetLatestVersion(string pstrTrialName)
        {
            string strSQL = string.Empty;
            string strVersionID = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strSQL = "select max(VERSIONID) as versionid from DEPLOYEDFORMDTLS";
                strVersionID = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                return strVersionID;
            }
            catch (Exception ExGetSubjectVersion)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSubjectVersion);
                return null;
            }
        } 

    }
}
