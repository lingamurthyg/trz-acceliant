/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Sites
File Name : Site.cs
Type : Site Interface 
Description : This class is used to display all common methods
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 28-Aug-2012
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

namespace Acceliant.CoreLibrary
{
    public class Site
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strSiteID = string.Empty;
        string strOptionalSections = string.Empty;
        string strOptionalSectionsID = string.Empty;
        public DataTable GetAllSites(string pstrTrialName)
        {
            string strSQL = string.Empty;
            DataTable dtblAllSites = null;
            string lstrSiteIds = string.Empty;
            string strSiteAccess = string.Empty;
            try
            {
                strSQL = "";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSQL = "";
                strSQL = "SELECT A.SITEID, A.SITEIDENTIFIER, A.SITETYPE,CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN' WHEN 'E' THEN 'ENROLLMENT CLOSED'";
                strSQL = strSQL + " WHEN 'C' THEN 'SITE CLOSED' END AS STATUS FROM SITEVIEW A, CTUSER B ";
                strSQL = strSQL + " WHERE A.STATUS <>'Y' AND B.ISACTIVE = 1";

                dtblAllSites = new DataTable();
                dtblAllSites = objDBHelper.FillDataTable(strSQL, "AllSites");
            }
            catch (Exception ExAllSites)
            {
                AccLogHandler.LogException(pstrTrialName, ExAllSites);
            }
            finally
            {
            }
            return dtblAllSites;
        }
        public DataTable GetAllSites(string pstrTrialName, string pstrLoginID)
        {
            string strSQL = string.Empty;
            DataTable dtblAllSites = null;
            string lstrSiteIds = string.Empty;
            string strSiteAccess = string.Empty;
            try
            {
                strSQL = "";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                strSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                strSiteAccess = strSiteAccess.Trim().TrimEnd(',');
                if (strSiteAccess == string.Empty)
                    strSiteAccess = GetUsersGroupSiteIDs(pstrLoginID, objDBHelper);
                lstrSiteIds = strSiteAccess;
                strSQL = "";
                strSQL = "SELECT A.SITEID, A.SITEIDENTIFIER, A.SITETYPE FROM SITEVIEW A, CTUSER B ";
                if (lstrSiteIds != "-10000")
                {
                    strSQL = strSQL + " ,CTUSERSITE CT";
                }
                strSQL = strSQL + " WHERE A.STATUS <>'Y' AND B.LOGINID='" + pstrLoginID + "' AND B.ISACTIVE = 1";
                if (lstrSiteIds != "-10000")
                {
                    strSQL = strSQL + " AND A.SITEID IN(" + lstrSiteIds + ")";
                    strSQL = strSQL + " AND A.SITEID=CT.SITEID AND B.LOGINID=CT.LOGINID";
                }
                dtblAllSites = new DataTable();
                dtblAllSites = objDBHelper.FillDataTable(strSQL, "AllSites");
            }
            catch (Exception ExAllSites)
            {
                AccLogHandler.LogException(pstrTrialName, ExAllSites);
            }
            finally
            {
            }
            return dtblAllSites;
        }
        public DataTable GetAllSites(string pstrTrialName, string pstrLoginID, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            string strSQL = string.Empty;
            DataTable dtblAllSites = null;
            string lstrSiteIds = string.Empty;
            string strSiteAccess = string.Empty;
            try
            {
                strSQL = "";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                strSiteAccess = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL, dtrUpdate));
                strSiteAccess = strSiteAccess.Trim().TrimEnd(',');
                lstrSiteIds = strSiteAccess;

                strSQL = "";
                strSQL = "SELECT A.SITEID, A.SITEIDENTIFIER, A.SITETYPE FROM SITEVIEW A, CTUSER B ";
                if (lstrSiteIds != "-10000")
                {
                    strSQL = strSQL + " ,CTUSERSITE CT";
                }
                strSQL = strSQL + " WHERE A.STATUS <>'Y' AND B.LOGINID='" + pstrLoginID + "' AND B.ISACTIVE = 1";
                if (lstrSiteIds != "-10000")
                {
                    strSQL = strSQL + " AND A.SITEID IN(" + lstrSiteIds + ")";
                    strSQL = strSQL + " AND A.SITEID=CT.SITEID AND B.LOGINID=CT.LOGINID";
                }
                dtblAllSites = new DataTable();
                dtblAllSites = pobjDBHelper.FillDataTable(strSQL, "AllSites");
            }
            catch (Exception ExAllSites)
            {
                AccLogHandler.LogException(pstrTrialName, ExAllSites);
            }
            finally
            {
            }
            return dtblAllSites;
        }
        public DataTable GetAllSites(string pstrTrialName, string pstrLoginID, string pstrSelectedSiteIdentifierList, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            string strSQL = string.Empty;
            DataTable dtblAllSites = null;
            string lstrSiteIdentifiers = string.Empty;
            string strSiteAccess = string.Empty;
            try
            {
                string[] strarrSiteIdentifiers = pstrSelectedSiteIdentifierList.Split(',');
                for (int i = 0; i < strarrSiteIdentifiers.Length; i++)
                {
                    lstrSiteIdentifiers = lstrSiteIdentifiers + "'" + strarrSiteIdentifiers[i] + "',";
                }
                if (lstrSiteIdentifiers.Length > 0)
                {
                    lstrSiteIdentifiers = lstrSiteIdentifiers.Trim().TrimEnd(',');
                }
                strSQL = "SELECT A.SITEID, A.SITEIDENTIFIER, A.SITETYPE FROM SITEVIEW A ";
                strSQL = strSQL + " WHERE A.STATUS <>'Y' ";
                if (pstrSelectedSiteIdentifierList != "-10000")
                {
                    if (pstrSelectedSiteIdentifierList != "ALL")
                        strSQL = strSQL + " AND A.SITEIDENTIFIER IN(" + lstrSiteIdentifiers + ")";
                }
                dtblAllSites = new DataTable();
                dtblAllSites = pobjDBHelper.FillDataTable(strSQL, "AllSites");
            }
            catch (Exception ExAllSites)
            {
                AccLogHandler.LogException(pstrTrialName, ExAllSites);
            }
            finally
            {
            }
            return dtblAllSites;
        }


        public string GetUsersGroupSiteIDs(string pstrLoginID, DBHelper pobjDBHelper)
        {
            string lstrSiteAccess = string.Empty;
            string lstrSQL = string.Empty;
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL = "SELECT XMLAGG(XMLELEMENT(e,GROUPSITES.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITEGROUP LEFT INNER JOIN GROUPSITES ON CTUSERSITEGROUP.SITEGROUPID = GROUPSITES.GROUPID WHERE LOGINID = '" + pstrLoginID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL = "SELECT SUBSTRING((SELECT ',' + CAST([SITEID] AS nvarchar)  FROM CTUSERSITEGROUP INNER JOIN GROUPSITES ON CTUSERSITEGROUP.SITEGROUPID = GROUPSITES.GROUPID WHERE LOGINID = '" + pstrLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                lstrSiteAccess = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSQL));
                lstrSiteAccess = lstrSiteAccess.Trim().TrimEnd(',');
            }
            catch
            {
            }
            return lstrSiteAccess;
        }
        public DataTable GetSiteList(string pstrTrialName, string pstrLoginID, string pstrActualWhere, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalCount)
        {
            string strSQL = string.Empty;
            DataTable dtblSiteList = null;
            string lstrSiteIds = string.Empty;
            string strSiteAccess = string.Empty;
            try
            {
                strSQL = "";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);                      
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                strSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                strSiteAccess = strSiteAccess.Trim().TrimEnd(',');
                lstrSiteIds = strSiteAccess;
                strSQL = "";
                strSQL = "SELECT COUNT(*) FROM SITE WHERE STATUS <>'Y' AND DELETED <>'Y' ";
                if (pstrActualWhere.Length > 0)
                {
                    strSQL = strSQL + " " + pstrActualWhere;
                }
                if (lstrSiteIds != "-10000")
                {
                    strSQL = strSQL + " AND SITEID IN(" + lstrSiteIds + ")";
                }
                intTotalCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL.ToString()));

                strSQL = "";
                if (pstrSortExpression != "SITEIDENTIFIER ASC" || pstrSortExpression != "SITEIDENTIFIER DESC")
                {
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,RTRIM(STATUS) AS STATUS,SITENAME,SITECRFVERSION,INVNAME,CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE,RANK FROM  ( ";
                    strSQL = strSQL + " SELECT A.SITEID, A.SITEIDENTIFIER,A.INVNAME, CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN' WHEN 'E' THEN 'ENROLLMENT CLOSED'";
                    strSQL = strSQL + " WHEN 'C' THEN 'SITE CLOSED' END AS STATUS,A.SITENAME,CASE WHEN A.SITECRFVERSION IS NULL";
                    strSQL = strSQL + " THEN 0 ELSE A.SITECRFVERSION END AS SITECRFVERSION,A.SITETYPE, ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + " ) AS RANK FROM SITEVIEW A,CTUSER B ";
                    strSQL = strSQL + " WHERE A.STATUS <>'Y' AND A.DELETED <>'Y' AND B.LOGINID  = '" + pstrLoginID + "' AND B.ISACTIVE = 1";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    if (lstrSiteIds != "-10000")
                    {
                        strSQL = strSQL + " AND A.SITEID IN(" + lstrSiteIds + ") ";                       
                    }
                    strSQL = strSQL + " )SITETABLE  WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum + " Order By Rank ASC";
                }
                else
                {
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,RTRIM(STATUS) AS STATUS,SITENAME,SITECRFVERSION,INVNAME,CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE,RANK FROM  ( ";
                    strSQL = strSQL + " SELECT A.SITEID, A.SITEIDENTIFIER,A.INVNAME, CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN' WHEN 'E' THEN 'ENROLLMENT CLOSED'";
                    strSQL = strSQL + " WHEN 'C' THEN 'SITE CLOSED' END AS STATUS,A.SITENAME,CASE WHEN A.SITECRFVERSION IS NULL";
                    strSQL = strSQL + " THEN 0 ELSE A.SITECRFVERSION END AS SITECRFVERSION,A.SITETYPE, ROWNUM AS RANK FROM SITEVIEW A,CTUSER B";
                    strSQL = strSQL + " WHERE A.STATUS <>'Y' AND A.DELETED <>'Y' AND B.LOGINID  = ''" + pstrLoginID + "' AND B.ISACTIVE = 1";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    if (lstrSiteIds != "-10000")
                    {
                        strSQL = strSQL + " AND A.SITEID IN(" + lstrSiteIds + ") ";                       
                    }
                    strSQL = strSQL + "  ) SITETABLE  WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum + " Order By Rank ";
                    strSQL = strSQL + pstrSortExpression.Replace("SITEIDENTIFIER ", "");

                }
                dtblSiteList = new DataTable();
                dtblSiteList = objDBHelper.FillDataTable(strSQL, "SiteList");
                dtblSiteList.Columns.Add(new DataColumn("SECTIONNAME", typeof(string)));
                dtblSiteList.Columns.Add(new DataColumn("SECTIONID", typeof(string)));
                dtblSiteList.Columns.Add(new DataColumn("SUBJECTFLAG", typeof(string)));
                GetSiteOptionalSections(pstrTrialName, ref dtblSiteList);
            }
            catch (Exception ExGetSiteList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSiteList);
            }
            finally
            {
            }
            return dtblSiteList;
        }
        public DataTable GetSiteListForSiteType(string pstrTrialName, string pstrLoginID, string pstrActualWhere, string pstrSiteType, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalCount)
        {
            string strSQL = string.Empty;
            DataTable dtblSiteList = null;
            string lstrSiteIds = string.Empty;
            string strSiteAccess = string.Empty;
            try
            {
                strSQL = "";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                strSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                strSiteAccess = strSiteAccess.Trim().TrimEnd(',');
                lstrSiteIds = strSiteAccess;

                strSQL = "";
                strSQL = "SELECT COUNT(*) FROM SITE WHERE STATUS <>'Y' AND (STATUS='A' OR STATUS='O') ";
                if (pstrActualWhere.Length > 0)
                {
                    strSQL = strSQL + " " + pstrActualWhere;
                }
                if (lstrSiteIds != "-10000")
                {
                    strSQL = strSQL + " AND SITEID IN(" + lstrSiteIds + ")";
                }
                intTotalCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL.ToString()));

                if (pstrSortExpression != "SITEIDENTIFIER ASC" || pstrSortExpression != "SITEIDENTIFIER DESC")
                {
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,RTRIM(STATUS) AS STATUS,INVNAME,SITENAME,CPNAME,SITEPHONE,SITECRFVERSION,CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE,RANK FROM  ( ";
                    strSQL = strSQL + " SELECT A.SITEID, A.SITEIDENTIFIER, CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN' WHEN 'E' THEN 'ENROLLMENT CLOSED'";
                    strSQL = strSQL + " WHEN 'C' THEN 'SITE CLOSED' END AS STATUS,A.INVNAME,A.SITENAME, A.CPNAME,A.SITEPHONE,CASE WHEN A.SITECRFVERSION IS NULL";
                    strSQL = strSQL + " THEN 0 ELSE A.SITECRFVERSION END AS SITECRFVERSION,A.SITETYPE, ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + " ) AS RANK FROM SITEVIEW A,CTUSER B ";
                    if (lstrSiteIds != "-10000")
                    {
                        strSQL = strSQL + " ,CTUSERSITE CT";
                    }
                    strSQL = strSQL + " WHERE A.STATUS <>'Y' AND B.LOGINID  = '" + pstrLoginID + "' AND B.ISACTIVE = 1 AND ";
                    if (pstrSiteType != "")
                    {
                        strSQL = strSQL + " SITETYPE='" + pstrSiteType + "' AND ";
                    }
                    if (lstrSiteIds != "-10000")
                    {
                        strSQL = strSQL + " A.SITEID IN(" + lstrSiteIds + ") AND";
                        strSQL = strSQL + " A.SITEID=CT.SITEID AND B.LOGINID=CT.LOGINID AND ";
                    }
                    strSQL = strSQL + " (A.STATUS='A' OR A.STATUS='O')";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + "  ) SITETABLE  WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum + " Order By Rank ASC";
                }
                else
                {
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,RTRIM(STATUS) AS STATUS,INVNAME,SITENAME,CPNAME,SITEPHONE,SITECRFVERSION,CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE,RANK FROM  ( ";
                    strSQL = strSQL + " SELECT A.SITEID, A.SITEIDENTIFIER, CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN' WHEN 'E' THEN 'ENROLLMENT CLOSED'";
                    strSQL = strSQL + " WHEN 'C' THEN 'SITE CLOSED' END AS STATUS,A.INVNAME,A.SITENAME, A.CPNAME,A.SITEPHONE,CASE WHEN A.SITECRFVERSION IS NULL";
                    strSQL = strSQL + " THEN 0 ELSE A.SITECRFVERSION END AS SITECRFVERSION,A.SITETYPE, ROWNUM AS RANK FROM SITEVIEW A,CTUSER B";
                    if (lstrSiteIds != "-10000")
                    {
                        strSQL = strSQL + " ,CTUSERSITE CT";
                    }
                    strSQL = strSQL + " WHERE A.STATUS <>'Y' AND B.LOGINID  = ''" + pstrLoginID + "' AND B.ISACTIVE = 1 AND ";
                    if (pstrSiteType != "")
                    {
                        strSQL = strSQL + " SITETYPE='" + pstrSiteType + "' AND ";
                    }
                    if (lstrSiteIds != "-10000")
                    {
                        strSQL = strSQL + " A.SITEID IN(" + lstrSiteIds + ") AND";
                        strSQL = strSQL + " A.SITEID=CT.SITEID AND B.LOGINID=CT.LOGINID AND ";
                    }
                    strSQL = strSQL + " (A.STATUS='A' OR A.STATUS='O')";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + "  ) SITETABLE  WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum + " Order By Rank ";
                    strSQL = strSQL + pstrSortExpression.Replace("SITEIDENTIFIER ", "");
                }
                dtblSiteList = new DataTable();
                dtblSiteList = objDBHelper.FillDataTable(strSQL, "SiteList");
            }
            catch (Exception ExGetSiteList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSiteList);
            }
            finally
            {
            }
            return dtblSiteList;
        }
        public DataTable GetSitesForSiteType(string pstrTrialName, string pstrLoginID, string pstrSiteType, ref int intTotalCount)
        {
            string strSQL = string.Empty;
            DataTable dtblSiteList = null;
            string lstrSiteIds = string.Empty;
            string strSiteAccess = string.Empty;
            try
            {
                User objUser = new User();
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrLoginID);

                strSQL = "";
                strSQL = "SELECT COUNT(*) FROM SITE WHERE STATUS <>'Y' AND (STATUS='A' OR STATUS='O')";
                if (pstrSiteType != "")
                {
                    strSQL = strSQL + "AND SITETYPE='" + pstrSiteType + "'";
                }
                if (lstrSiteIds != "-10000")
                {
                    strSQL = strSQL + " AND SITEID IN(" + lstrSiteIds + ")";
                }
                intTotalCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL.ToString()));
                strSQL = "SELECT DISTINCT SITEID,SITEIDENTIFIER,COMBINEDNAME,COMBINEDVALUE,STATUS,INVNAME,SITENAME,SITECRFVERSION,CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE FROM(";
                strSQL = strSQL + "SELECT A.SITEID, A.SITEIDENTIFIER, ";
                if (Configuration.DefaultConnection == strOracle)
                {
                    strSQL = strSQL + "A.SITEIDENTIFIER || ':' || A.INVNAME AS COMBINEDNAME,A.SITEIDENTIFIER || '^' || A.SITEID || '^' || A.SITETYPE AS COMBINEDVALUE, ";
                }
                else if (Configuration.DefaultConnection == strSqlServer)
                {
                    strSQL = strSQL + "CAST(A.SITEIDENTIFIER AS NVARCHAR) + ':' + CAST(A.INVNAME AS NVARCHAR) AS COMBINEDNAME,CAST(A.SITEIDENTIFIER AS NVARCHAR) + '^' + CAST(A.SITEID AS NVARCHAR) + '^' + CAST(A.SITETYPE AS NVARCHAR) AS COMBINEDVALUE, ";
                }
                strSQL = strSQL + " CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN'";
                strSQL = strSQL + " WHEN 'E' THEN 'ENROLLMENT CLOSED' WHEN 'C' THEN 'SITE CLOSED' END AS STATUS,A.INVNAME,A.SITENAME, ";
             
                strSQL = strSQL + " CASE WHEN A.SITECRFVERSION IS NULL THEN 0 ELSE A.SITECRFVERSION END AS SITECRFVERSION,A.SITETYPE, ";
                strSQL = strSQL + " ROW_NUMBER() OVER(ORDER BY A.SITEID ASC ) AS RANK FROM SITE A,CTUSER B";
                if (lstrSiteIds != "-10000")
                {
                    strSQL = strSQL + ",CTUSERSITE CT ";
                }
                strSQL = strSQL + " WHERE A.STATUS <>'Y' AND B.LOGINID  = '" + pstrLoginID + "' AND B.ISACTIVE = 1 AND ";
                if (pstrSiteType != "")
                {
                    strSQL = strSQL + "SITETYPE='" + pstrSiteType + "' AND";
                }
                if (lstrSiteIds != "-10000")
                {
                    strSQL = strSQL + " A.SITEID IN(" + lstrSiteIds + ") AND";
                }
                strSQL = strSQL + " (A.STATUS='A' OR A.STATUS='O') )A ";
                dtblSiteList = new DataTable();
                dtblSiteList = objDBHelper.FillDataTable(strSQL, "SiteList");
            }
            catch (Exception ExGetSiteList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSiteList);
            }
            finally
            {
            }
            return dtblSiteList;
        }
        public DataTable GetSiteGroupList(string pstrTrialName, string pstrSortExpression)
        {
            string strSQL = string.Empty;
            DataTable dtblList = null;
            try
            {
                strSQL = "SELECT GROUPID, GROUPNAME FROM GROUPS  ORDER BY " + pstrSortExpression + "";
                // strSQL = strSQL + " FROM GROUPSITES A, GROUPS B, (SELECT SITEIDENTIFIER, SITEID FROM SITE) SUBQRY1 WHERE SUBQRY1.SITEID = A.SITEID AND A.GROUPID = B.GROUPID GROUP BY B.GROUPID, B.GROUPNAME ORDER BY " + pstrSortExpression + "";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dtblList = new DataTable();
                dtblList = objDBHelper.FillDataTable(strSQL, "GroupList");
            }
            catch (Exception ExGrpList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGrpList);
            }
            finally
            {
            }
            return dtblList;
        }
        public DataTable GetSiteInfo(string pstrTrialName, string pstrSiteID)
        {
            DataTable dtblSites = null;
            string strSQL = string.Empty;
            try
            {
                strSQL = "SELECT SITEID ,SITENAME ,SITECITY ,SITESTATE,SITECOUNTRY,SITEZIPCODE,SITEPHONE,SITEFAXNO, CPFIRSTNAME ,CPLASTNAME,CPOTHERPHONE,CPWORKPHONE,CPMOBILE ,CPFAXNO,CPEMAIL,SITETRIALEXP,STATUS,SITEIDENTIFIER,INVNAME,SITEOTHERPHONE,CPTITLE,SITETYPE,SITEADDRESS1,SITEADDRESS2 FROM SITE WHERE SITEID ='" + pstrSiteID + "'";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dtblSites = new DataTable();
                dtblSites = objDBHelper.FillDataTable(strSQL, "Sites");
            }
            catch (Exception ExGetSiteInfo)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSiteInfo);

            }
            finally
            {
            }
            return dtblSites;
        }
        public DataTable GetSiteGroupInfo(string pstrTrialName, string pstrGroupID)
        {
            DataTable dtblSites = null;
            string strSQL = string.Empty;
            try
            {
                strSQL = "SELECT B.GROUPNAME, RTRIM(XMLAGG(XMLELEMENT(E, SUBQRY1.SITEIDENTIFIER || ',')).EXTRACT('//text()'),',') LISTOFSITES FROM GROUPSITES A, GROUPS B, (SELECT SITEIDENTIFIER, SITEID FROM SITE) SUBQRY1 WHERE SUBQRY1.SITEID = A.SITEID AND A.GROUPID = B.GROUPID AND B.GROUPID = '" + pstrGroupID + "' GROUP BY B.GROUPID, B.GROUPNAME";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dtblSites = new DataTable();
                dtblSites = objDBHelper.FillDataTable(strSQL, "SiteGroup");
            }
            catch (Exception ExGetSiteInfo)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSiteInfo);
            }
            finally
            {
            }
            return dtblSites;
        }
        public DataTable GetSiteStatus(string pstrTrialName, string pstrLoginID, string pstrActualWhere, string pstrSortExpression, string pstrStatus, int pintStartNum, int pintEndNum, ref int intTotalCount)
        {
            string strSQL = string.Empty;
            DataTable dtblSiteList = null;
            try
            {
                if (pstrStatus == "U")
                {
                    strSQL = " SELECT COUNT(SITEID) FROM (SELECT B.SITEID FROM BULKLOCKVIEW B,SITE A WHERE A.SITEID = B.SITEID AND COMPLETED+SIGNED = LOCKEDCOUNT AND (COMPLETED >0 OR SIGNED>0) and SCREENING+ENROLLED+SIGNATUREREQUIRED=0 ";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " ) SITETABLE";
                }
                else if (pstrStatus == "L")
                {
                    strSQL = " SELECT COUNT(SITEID) FROM (SELECT B.SITEID FROM BULKLOCKVIEW B,SITE A WHERE A.SITEID = B.SITEID AND (COMPLETED+SIGNED+ENROLLED+SIGNATUREREQUIRED+SCREENING <> LOCKEDCOUNT OR LOCKEDCOUNT=0) AND (SCREENING+ENROLLED+COMPLETED+SIGNATUREREQUIRED+SIGNED+COMPLETED>0) AND SCREENFAILURE=0 ";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " ) SITETABLE";
                }
                else if (pstrStatus == "X")
                {
                    strSQL = " SELECT COUNT(SITEID) FROM (SELECT B.SITEID FROM BULKFREEZEVIEW B,SITE A WHERE A.SITEID = B.SITEID AND COMPLETED+SIGNED = FREEZECOUNT AND (COMPLETED >0 OR SIGNED>0) and SCREENING+ENROLLED+SIGNATUREREQUIRED=0 ";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " ) SITETABLE";
                }
                else if (pstrStatus == "Z")
                {
                    strSQL = " SELECT COUNT(SITEID) FROM (SELECT B.SITEID FROM BULKFREEZEVIEW B,SITE A WHERE A.SITEID = B.SITEID AND (COMPLETED+SIGNED+ENROLLED+SIGNATUREREQUIRED+SCREENING <> FREEZECOUNT OR FREEZECOUNT=0) AND (SCREENING+ENROLLED+COMPLETED+SIGNATUREREQUIRED+SIGNED+COMPLETED>0) AND SCREENFAILURE=0 ";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " ) SITETABLE";
                }

                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                intTotalCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL.ToString()));

                if (pstrStatus == "U")
                {
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,INVNAME,";
                    strSQL = strSQL + " RANK FROM (SELECT B.SITEID,B.SITEIDENTIFIER,A.INVNAME,ROW_NUMBER() OVER(ORDER BY A.SITEID ASC ) AS RANK FROM BULKLOCKVIEW B,SITE A WHERE";
                    strSQL = strSQL + " A.SITEID = B.SITEID AND COMPLETED+SIGNED = LOCKEDCOUNT AND (COMPLETED >0 OR SIGNED>0)  and SCREENING+ENROLLED+SIGNATUREREQUIRED=0 ";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " )SITETABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                }
                else if (pstrStatus == "L")
                {
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,INVNAME,";
                    strSQL = strSQL + " RANK FROM (SELECT B.SITEID,B.SITEIDENTIFIER,A.INVNAME,ROW_NUMBER() OVER(ORDER BY A.SITEID ASC ) AS RANK FROM BULKLOCKVIEW B,SITE A WHERE";
                    strSQL = strSQL + " A.SITEID = B.SITEID AND (COMPLETED+SIGNED+ENROLLED+SIGNATUREREQUIRED+SCREENING <> LOCKEDCOUNT OR LOCKEDCOUNT=0) AND (SCREENING+ENROLLED+COMPLETED+SIGNATUREREQUIRED+SIGNED+COMPLETED>0) AND SCREENFAILURE=0  ";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " )SITETABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                }

                else if (pstrStatus == "X")
                {
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,INVNAME,";
                    strSQL = strSQL + " RANK FROM (SELECT B.SITEID,B.SITEIDENTIFIER,A.INVNAME,ROW_NUMBER() OVER(ORDER BY A.SITEID ASC ) AS RANK FROM BULKFREEZEVIEW B,SITE A WHERE";
                    strSQL = strSQL + " A.SITEID = B.SITEID AND COMPLETED+SIGNED = FREEZECOUNT AND (COMPLETED >0 OR SIGNED>0)  and SCREENING+ENROLLED+SIGNATUREREQUIRED=0 ";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " )SITETABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                }
                else if (pstrStatus == "Z")
                {
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,INVNAME,";
                    strSQL = strSQL + " RANK FROM (SELECT B.SITEID,B.SITEIDENTIFIER,A.INVNAME,ROW_NUMBER() OVER(ORDER BY A.SITEID ASC ) AS RANK FROM BULKFREEZEVIEW B,SITE A WHERE";
                    strSQL = strSQL + " A.SITEID = B.SITEID AND (COMPLETED+SIGNED+ENROLLED+SIGNATUREREQUIRED+SCREENING <> FREEZECOUNT OR FREEZECOUNT=0) AND (SCREENING+ENROLLED+COMPLETED+SIGNATUREREQUIRED+SIGNED+COMPLETED>0) AND SCREENFAILURE=0  ";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " )SITETABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                }

                dtblSiteList = new DataTable();
                dtblSiteList = objDBHelper.FillDataTable(strSQL, "SiteList");
            }
            catch (Exception ExGetSiteList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSiteList);
            }
            finally
            {
            }
            return dtblSiteList;
        }


        #region CreateNewSite
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : CreateNewSite
        Description   : Method is used to Create New Site 
        Author        : Mohammed Kabir Rebai
        Arguments     : pstrTrialName,pstrLoginId,pstrSiteType,pstrInvestigatorName,pstrSiteName,pstrSiteIdentifier,pstrTrialExp,pstrAddress1,pstrAddress2
         *              pstrCity,pstrState,pstrCountry,pstrZipcode,pstrWork,pstrFax,pstrOther,pstrFirstName,pstrLastName,pstrTitle,pstrEmail,pstrWork2,
         *              pstrFax2,pstrMobile,pstrOther2,pstrOptionalSections
        Returns       : 
        ----------------------------------------------------------------------------------------------
        */
        public bool CreateNewSite(string pstrLoginId, string pstrClientID, string pstrSiteType, string pstrInvestigatorName,
            string pstrSiteName, string pstrSiteIdentifier, string pstrTrialExp, string pstrAddress1, string pstrAddress2, string pstrCity,
            string pstrState, string pstrCountry, string pstrZipcode, string pstrWork, string pstrFax, string pstrOther,
            string pstrFirstName, string pstrLastName, string pstrTitle, string pstrEmail, string pstrWork2, string pstrFax2, string pstrMobile, string pstrOther2, string pstrOptionalSections, ref string pstrCreateSiteMessage)
        {
            int lintResult = 0;
            int lintCount = 0;
            int lintValue = 0;
            StringBuilder lstrQuery = new StringBuilder();
            string lstrSiteStatus = string.Empty;
            string lstrSectionIds = string.Empty;
            DBHelper objDBHelper = null;       
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrSectionIDs = pstrOptionalSections.TrimEnd(',');
            string[] strarrSectionIDs = lstrSectionIDs.Split(',');
            bool lblnResult = true;
            try
            {
                pstrInvestigatorName = DBNull.Value.ToString();
                lstrSiteStatus = "O"; //First Time Status will be Open
                objDBHelper = new DBHelper();
                #region "Verify SiteID"
                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT COUNT(SITEIDENTIFIER) FROM SITE WHERE UPPER(SITEIDENTIFIER)=UPPER('" + pstrSiteIdentifier + "') AND CLIENTID = '" + pstrClientID + "'");
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
                if (lintCount > 0)
                {
                    lblnResult = false;
                    pstrCreateSiteMessage = "SITEID can not be Duplicate";
                }
                #endregion "Verify SiteID"
                if (lblnResult == true)
                {
                    #region "Sequence from Dual"
                    lstrQuery.Length = 0;
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        lstrQuery.Append("SELECT SITEID_SEQ.NEXTVAL FROM DUAL");
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        lstrQuery.Append("SELECT NEXT VALUE FOR SITEID_SEQ");
                    }
                    lintValue = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
                    #endregion "Sequence from Dual"

                    #region "Insert Site Info"
                    lstrQuery.Length = 0;
                    lstrQuery.Append("INSERT INTO SITE(SITEID,CLIENTID,SITENAME,SITEIDENTIFIER,SITETYPE,SITETRIALEXP,SITEADDRESS1,SITEADDRESS2,SITECITY,SITESTATE,SITECOUNTRY,SITEZIPCODE,SITEPHONE,SITEFAXNO,SITEOTHERPHONE,CPFIRSTNAME,CPLASTNAME,CPTITLE,CPEMAIL,CPWORKPHONE,CPFAXNO,CPMOBILE,CPOTHERPHONE,STATUS,DELETED)");
                    lstrQuery.Append("VALUES('" + lintValue + "','" + pstrClientID + "','" + pstrSiteName + "','" + pstrSiteIdentifier + "','" + pstrSiteType + "','" + pstrTrialExp + "','" + pstrAddress1 + "','" + pstrAddress2 + "', '" + pstrCity + "','" + pstrState + "','" + pstrCountry + "','" + pstrZipcode + "',");
                    lstrQuery.Append("'" + pstrWork + "','" + pstrFax + "','" + pstrOther + "', '" + pstrFirstName + "','" + pstrLastName + "','" + pstrTitle + "', '" + pstrEmail + "', '" + pstrWork2 + "','" + pstrFax2 + "','" + pstrMobile + "','" + pstrOther2 + "','" + lstrSiteStatus + "','N')");
                    lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString());
                    #endregion "Insert Site Info"                
                    lblnResult = true;
                }
            }
            catch (Exception Excreatesite)
            {
                lblnResult = false;
                pstrCreateSiteMessage = Excreatesite.Message;
                AccLogHandler.LogException(pstrClientID, Excreatesite);
            }
            finally
            { 
                objDBHelper = null;
            }
            return lblnResult;
        }

        #endregion

        #region UpdateSite
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UpdateSite
        Description   : Method is used to Update the Site Information
        Author        : Mohammed Kabir Rebai
        Arguments     : pstrTrialName,pstrSiteId,pstrStatus,pstrInvestigatorName,pstrSiteName,pstrSiteIdentifier,pstrTrialExp,pstrAddress1,pstrAddress2,
          *             pstrCity,pstrState,pstrCountry,pstrZipcode,pstrWork,pstrFax,pstrOther,pstrFirstName,pstrLastName,pstrTitle,pstrEmail,pstrWork2,pstrFax2
          *             pstrMobile,pstrOther2,pstrOptionalSections
        Returns       : 
        ----------------------------------------------------------------------------------------------
        */

        public bool UpdateSite(string pstrSiteId, string pstrClientID, string pstrStatus, string pstrSiteName,
             string pstrSiteIdentifier, string pstrTrialExp, string pstrAddress1, string pstrAddress2, string pstrCity,
             string pstrState, string pstrCountry, string pstrZipcode, string pstrWork, string pstrFax, string pstrOther,
             string pstrFirstName, string pstrLastName, string pstrTitle, string pstrEmail, string pstrWork2, string pstrFax2,
            string pstrMobile, string pstrOther2, string pstrOptionalSections, string strSiteType, ref string pstrUpdateSiteMessage)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection ldconUpdateSite = null;
            IDbTransaction ldtrUpdateSite = null;
            int lintCount = 0;
            int lintResult = 0;
            bool lblnResult = true;
            try
            {
                objDBHelper = new DBHelper();

                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT COUNT(SITEIDENTIFIER) FROM SITE WHERE UPPER(SITEIDENTIFIER)=UPPER('" + pstrSiteIdentifier + "') AND CLIENTID = '" + pstrClientID + "' AND SITEID NOT IN('" + pstrSiteId + "')");
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
                if (lintCount > 0)
                {
                    lblnResult = false;
                    pstrUpdateSiteMessage = "SITEID can not be Duplicate";
                }

                if (lblnResult == true)
                {
                    lstrQuery.Length = 0;
                    lstrQuery.Append("UPDATE SITE SET ");
                    lstrQuery.Append("SITENAME = '" + pstrSiteName + "',");
                    lstrQuery.Append("SITEIDENTIFIER = '" + pstrSiteIdentifier + "',");
                    lstrQuery.Append("SITETRIALEXP = '" + pstrTrialExp + "',");
                    lstrQuery.Append("SITEADDRESS1 = '" + pstrAddress1 + "',");
                    lstrQuery.Append("SITEADDRESS2 = '" + pstrAddress2 + "',");
                    lstrQuery.Append("SITECITY = '" + pstrCity + "',");
                    lstrQuery.Append("SITESTATE = '" + pstrState + "',");
                    lstrQuery.Append("SITECOUNTRY = '" + pstrCountry + "',");
                    lstrQuery.Append("SITEZIPCODE = '" + pstrZipcode + "',");
                    lstrQuery.Append("SITEPHONE = '" + pstrWork + "',");
                    lstrQuery.Append("SITEFAXNO = '" + pstrFax + "',");
                    lstrQuery.Append("SITEOTHERPHONE = '" + pstrOther + "',");
                    lstrQuery.Append("CPFIRSTNAME = '" + pstrFirstName + "',");
                    lstrQuery.Append("CPLASTNAME = '" + pstrLastName + "',");
                    lstrQuery.Append("CPTITLE = '" + pstrTitle + "',");
                    lstrQuery.Append("CPEMAIL = '" + pstrEmail + "',");
                    lstrQuery.Append("CPWORKPHONE = '" + pstrWork2 + "',");
                    lstrQuery.Append("CPFAXNO = '" + pstrFax2 + "',");
                    lstrQuery.Append("CPMOBILE = '" + pstrMobile + "',");
                    lstrQuery.Append("CPOTHERPHONE = '" + pstrOther2 + "',");
                    lstrQuery.Append("STATUS = '" + pstrStatus + "'");
                    lstrQuery.Append("WHERE SITEID = '" + pstrSiteId + "'");

                    ldconUpdateSite = objDBHelper.GetConnObject();
                    ldtrUpdateSite = ldconUpdateSite.BeginTransaction();
                    lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdateSite);
                    ldtrUpdateSite.Commit();

                    #region Update Site in Trials
                    lstrQuery.Length = 0;
                    lstrQuery.Append("SELECT COUNT(SITEID) FROM CTTRIALSITES WHERE SITEID= '" + pstrSiteId + "'");
                    lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
                    if (lintCount > 0)
                    {
                        UpdateTrialsSite(pstrSiteId, pstrSiteName, pstrSiteIdentifier, strSiteType);
                    }

                    #endregion Update Site in Trials
                    lblnResult = true;
                }
            }
            catch (Exception ExUpdateSite)
            {
                lblnResult = false;
                pstrUpdateSiteMessage = ExUpdateSite.Message;
                if (ldtrUpdateSite != null)
                    ldtrUpdateSite.Rollback();
            }
            finally
            {
                if (objDBHelper != null)
                    ldtrUpdateSite = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return lblnResult;
        }

        #endregion
        #region DeleteSite
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : DeleteSite
        Description   : Method is used to Delete the Site Information
        Author        : Bhavya D
        Arguments     : pstrTrialName,pstrSiteId,strLanguage
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */

        public bool DeleteSite(string strLanguage, string strSiteID, ref string strMessage)
        {
            DBHelper objDBHelper = null;
            IDbConnection ldconDeleteSite = null;
            IDbTransaction ldtrDeleteSite = null;
            StringBuilder strQuery = new StringBuilder();
            GlobalizationManager objGlobalization = null;
            int intResult = 0;
            int intChkCount = 0;
            int intFolderCount = 0;
            //int intUserCount = 0;
            int intCrfCount = 0;
            bool blnResult = true;
            string strResourceDesc = string.Empty;
            DBHelper objDBHelperTrial = null;
            IDbConnection ldconCheckSite = null;
            IDbTransaction ldtrCheckSite = null;
            string pstrQuery = string.Empty;
            try
            {
                DataTable dtblTrials = new DataTable();
                objDBHelper = new DBHelper();
                objGlobalization = new GlobalizationManager();
                #region "Sites in TrialList"
                strQuery.Length = 0;
                strQuery.Append("SELECT CTTRIALSITES.TRIALID,CTTRIALS.TRIALNAME FROM CTTRIALSITES JOIN CTTRIALS ON CTTRIALSITES.TRIALID=CTTRIALS.TRIALID WHERE SITEID =" + strSiteID + "");
                dtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                #endregion "Sites in TrialList"

                if (dtblTrials.Rows.Count > 0)
                {

                    for (int i = 0; i < dtblTrials.Rows.Count; i++)
                    {
                        string TrialName = Convert.ToString(dtblTrials.Rows[i]["TRIALNAME"]);
                        objDBHelperTrial = new DBHelper(TrialName);
                        ldconCheckSite = objDBHelperTrial.GetConnObject();

                        #region "Sites in CRFDATA"
                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(*) FROM CRFDATA WHERE SITEID ='" + strSiteID + "'");
                        intCrfCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery.ToString()));
                        if (intCrfCount > 0)
                        {
                            strMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_CANNOTDELSITEASSOCIATEDWITHTRIALS", ref strResourceDesc);
                            return blnResult = false;
                        }
                        #endregion "Sites in CRFDATA"

                        #region "Sites in CheckList and Folders"
                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(CHECKLISTID) CHKCOUNT FROM SITECHECKLIST WHERE DELETED='N' AND SITEID='" + strSiteID + "'");
                        intChkCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery.ToString()));
                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(*) FROM DOCUMENTVERSION JOIN FOLDER ON DOCUMENTVERSION.FOLDERID=FOLDER.FOLDERID AND FOLDER.SITEID='" + strSiteID + "'");
                        intFolderCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery.ToString()));
                        if (intChkCount > 0 || intFolderCount > 0)
                        {
                            strMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_CANNOTDELSITECONTAININGDOCS", ref strResourceDesc);
                            return blnResult = false;
                        }
                        #endregion "Sites in CheckList and Folders"

                        //#region "Sites associated Users"
                        //strQuery.Length = 0;
                        //strQuery.Append("SELECT COUNT(DISTINCT A.LOGINID) USERCOUNT FROM CTUSERSITE A, CTUSER D WHERE A.LOGINID = D.LOGINID AND D.ISACTIVE = 1 AND A.SITEID='" + strSiteID + "'");
                        //intUserCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery.ToString()));
                        //if (intUserCount > 0)
                        //{
                        //    strMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_CANNOTDELSITEASSIGNEDUSERS", ref strResourceDesc);                        
                        //    return blnResult = false;
                        //}
                        //#endregion "Sites associated Users"

                        ldconCheckSite.Close();
                    }
                    #region "Delete Site with in Trials"
                    if (blnResult == true)
                    {
                        for (int i = 0; i < dtblTrials.Rows.Count; i++)
                        {
                            string TrialName = Convert.ToString(dtblTrials.Rows[i]["TRIALNAME"]);
                            objDBHelperTrial = new DBHelper(TrialName);
                            ldconCheckSite = objDBHelperTrial.GetConnObject();
                            ldtrCheckSite = objDBHelperTrial.BeginTransaction();
                            strQuery.Length = 0;
                            strQuery.Append("UPDATE SITE SET DELETED='Y' WHERE SITEID = '" + strSiteID + "'");
                            intResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrCheckSite);
                            ldtrCheckSite.Commit();
                            ldconCheckSite.Close();
                            blnResult = true;
                        }
                    }
                    #endregion "Delete Site with in Trials"
                }
                #region "Delete Site in CTAdmin"
                if (blnResult == true)
                {
                    ldconDeleteSite = objDBHelper.GetConnObject();
                    ldtrDeleteSite = ldconDeleteSite.BeginTransaction();
                    strQuery.Length = 0;
                    strQuery.Append("DELETE FROM CTTRIALSITES WHERE SITEID = '" + strSiteID + "'");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrDeleteSite);
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE SITE SET DELETED='Y' WHERE SITEID = '" + strSiteID + "'");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrDeleteSite);
                    ldtrDeleteSite.Commit();
                    blnResult = true;
                }
                #endregion "Delete Site in CTAdmin"
            }
            catch (Exception ExDeleteSite)
            {
                blnResult = false;
                if (ldtrDeleteSite != null)
                    ldtrDeleteSite.Rollback();
                strMessage = ExDeleteSite.Message;
                AccLogHandler.LogException("CTMSADMIN", ExDeleteSite);
            }
            finally
            {
                if (objDBHelper != null)
                    ldtrDeleteSite = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        #endregion


        #region UpdateSiteLMS
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UpdateSiteLMS
        Description   : Method is used to Update the SiteLMS Information
        Author        : Mohammed Kabir Rebai
        Arguments     :  pstrTrialName,  pstrLMSActive,  pstrLMSUrl,  pstrSiteIdentifier,  pstrSiteName
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        public bool UpdateSiteLMS(string pstrLMSActive, string pstrLMSUrl, string pstrSiteIdentifier, string pstrSiteName)
        {
            StringBuilder strQuery = new StringBuilder();
            int intSiteID = 0;
            bool blnResult = false;
            string lstrReturn = string.Empty;
            gyaansolLMS.GyaanEduTRIANZServices objLMS = null;
            try
            {
                objLMS = new gyaansolLMS.GyaanEduTRIANZServices();
                #region "LMS"
                strQuery.Length = 0;
                strQuery.Append("SELECT SITEID FROM SITE WHERE SITEIDENTIFIER='" + pstrSiteIdentifier + "'");
                DBHelper objDBHelper = new DBHelper();
                intSiteID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));

                if (intSiteID != 0 && pstrSiteIdentifier != "")
                {
                    objLMS.Url = Convert.ToString(pstrLMSUrl);
                    lstrReturn = objLMS.UpdateSite("ctadmin", Convert.ToString(intSiteID), pstrSiteIdentifier, pstrSiteName);
                }
                #endregion "LMS"

                blnResult = true;
            }
            catch (Exception ExLMS)
            {
                blnResult = false;
            }
            finally
            {
                if (objLMS != null)
                    objLMS = null;
            }
            return blnResult;
        }

        #endregion

        #region Check Subjects associated with site

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : CheckSubjectAssociatewithSite
        Description   : Method is Check Subject associate with Site
        Author        : Mohammed Kabir Rebai
        Arguments     :  pstrTrialName,  objDBHelper,  pstrSiteID,  pintCRFCount,  pstrOptionalSectionText,pstrOptionalSectionValue
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */

        public void CheckSubjectAssociatewithSite(string pstrTrailName, DBHelper objDBHelper, string pstrSiteID, ref int pintCRFCount, ref string pstrOptionalSectionText, ref string pstrOptionalSectionValue)
        {
            objDBHelper = new DBHelper(pstrTrailName, SchemaName.ADMIN);
            DataTable dtblSections = null;
            string strSQL = string.Empty;
            string strOptional = string.Empty;
            string strSectionsList = string.Empty;
            int intCount = 0;
            try
            {

                strSQL = "SELECT COUNT(*) FROM CRFDATA WHERE SITEID = '" + pstrSiteID + "'";
                intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (intCount > 0)
                {
                    pintCRFCount = 1;
                }
                else
                {
                    strSQL = "SELECT A.SECTIONID, B.SECTIONNAME FROM SITEOPTSECTIONS A, ALLSECTIONLIST B WHERE A.SITEID = '" + pstrSiteID + "' AND A.SECTIONID = B.SECTIONID";
                    strSQL = strSQL + " UNION SELECT SECTIONID, '-10000' SECTIONNAME FROM SITEOPTSECTIONS WHERE SITEID = '" + pstrSiteID + "' AND SECTIONID = '-10000'";

                    dtblSections = new DataTable();
                    dtblSections = objDBHelper.FillDataTable(strSQL);
                    if (dtblSections.Rows.Count > 0)
                    {
                        if (dtblSections.Rows[0]["SECTIONID"].ToString() == "-10000")
                        {
                            pstrOptionalSectionText = "All";
                            pstrOptionalSectionValue = "-10000";
                        }
                        else
                        {
                            for (int isec = 0; isec < dtblSections.Rows.Count; isec++)
                            {
                                strOptional = strOptional + dtblSections.Rows[isec]["SECTIONID"].ToString() + ",";
                                strSectionsList = strSectionsList + dtblSections.Rows[isec]["SECTIONNAME"].ToString() + ",";

                            }
                            pstrOptionalSectionValue = strOptional;
                            strSectionsList = strSectionsList.TrimEnd(',');
                            pstrOptionalSectionText = strSectionsList;
                        }
                    }
                }
            }
            catch (Exception exCheckSubjectAssociatewithSite)
            {
                AccLogHandler.LogException(pstrTrailName, exCheckSubjectAssociatewithSite);
            }
        }

        #endregion

        #region GetSiteGroupListForSqlServer
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSiteGroupListForSqlServer
        Description   : Method is used to Get the Site GroupList for SqlServer
        Author        : Mohammed Kabir Rebai
        Arguments     : pstrTrialName,pstrSortExpression
        Returns       : DataTable
        ----------------------------------------------------------------------------------------------
        */


        public DataTable GetSiteGroupListForSqlServer(string pstrTrialName, string pstrSortExpression)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable ldtblGrplist = new DataTable();
            DataTable ldtblGrpListItem = new DataTable();
            try
            {
                strQuery.Append("SELECT GROUPID,GROUPNAME,ROW_NUMBER() OVER(ORDER BY GroupName ASC ) AS rank FROM GROUPS " + pstrSortExpression + "");
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                ldtblGrplist = objDBHelper.FillDataTable(Convert.ToString(strQuery));
                ldtblGrplist.Columns.Add("LISTOFSITES");
                ldtblGrplist.Columns.Add("SITEID");


                if (ldtblGrplist.Rows.Count > 0)
                {
                    for (var i = 0; i <= ldtblGrplist.Rows.Count; i++)
                    {
                        string strSQL = string.Empty;
                        string lstrSiteIds = string.Empty;
                        string lstrSiteList = string.Empty;
                        strSQL = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS varchar)  FROM GROUPSITES T WHERE GROUPID ='" + ldtblGrplist.Rows[i][0] + "' FOR XML PATH('')),2,200000) AS SITEID";
                        lstrSiteIds = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                        strSQL = string.Empty;
                        strSQL = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEIDENTIFIER] AS nvarchar)  FROM SITE T WHERE SITEID IN(" + lstrSiteIds + ") FOR XML PATH('')),2,200000) AS LISTOFSITES";
                        lstrSiteList = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                        ldtblGrplist.Rows[i][2] = lstrSiteList;
                        ldtblGrplist.Rows[i][3] = lstrSiteIds;
                    }
                }
            }
            catch (Exception exGetSiteGroupListForSqlServer)
            {
                AccLogHandler.LogException(pstrTrialName, exGetSiteGroupListForSqlServer);
            }
            return ldtblGrplist;
        }
        #endregion


        public DataTable GetSitesForBulkFreeze(string pstrTrialName, string pstrLoginID, string pstrStatus, ref string pstrSiteIDs)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DataTable ldtblSites = new DataTable();
            string lstrSiteIDs = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (pstrSiteIDs.Trim() == "")
                {
                    lstrQuery.Length = 0;
                    lstrQuery.Append("SELECT SITEID FROM SITE WHERE SITECRFVERSION IS NOT NULL");
                    ldtblSites = objDBHelper.FillDataTable(lstrQuery.ToString());

                    for (int isite = 0; isite < ldtblSites.Rows.Count; isite++)
                    {
                        lstrQuery.Length = 0;
                        lstrQuery.Append("SELECT COUNT(*) FROM CRFDATA WHERE SITEID = " + ldtblSites.Rows[isite]["SITEID"].ToString() + " AND FREEZESTATUS = 'O' OR FREEZESTATUS != " + "'" + pstrStatus + "'");
                        int lintCountCRF = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
                        if (lintCountCRF > 0)
                        {
                            lstrSiteIDs = lstrSiteIDs + ldtblSites.Rows[isite]["SITEID"].ToString() + ",";
                        }
                    }
                }
                else
                {
                    lstrQuery.Length = 0;
                    lstrQuery.Append("SELECT SITEID FROM SITE WHERE SITEID IN(" + pstrSiteIDs + ")");
                    ldtblSites = objDBHelper.FillDataTable(lstrQuery.ToString());
                    lstrSiteIDs = pstrSiteIDs;
                }
                pstrSiteIDs = lstrSiteIDs;
            }
            catch (Exception ExGetSitesForBulkFreeze)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSitesForBulkFreeze);
            }
            return ldtblSites;
        }


        # region UpdateSiteStatus
        /// <summary>
        /// Update Site Status
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool UpdateSiteStatus(string pstrTrialName, int pintSiteID, string pstrstatus, string pstrOptionalSections, string pstrInvName, ref string strErrorMsg)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            StringBuilder lstrQuery = new StringBuilder();
            IDbConnection ldconUpdateSite = null;
            IDbTransaction ldtrUpdateSite = null;
            int lintResult = 0;
            string lstrSectionIDs = string.Empty;
            string[] lstrarrSectionIDs = null;
            string lstrOptionalSectionValue = string.Empty;
            string strQuery = string.Empty;
            try
            {
                strQuery = "UPDATE SITE SET STATUS = '" + pstrstatus + "',INVNAME='" + pstrInvName + "'  WHERE SITEID =";
                strQuery = strQuery + pintSiteID;

                ldconUpdateSite = objDBHelper.GetConnObject();
                ldtrUpdateSite = ldconUpdateSite.BeginTransaction();
                lintResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateSite);

                lstrSectionIDs = pstrOptionalSections.TrimEnd(',');

                if (lstrSectionIDs == "")
                {
                    lstrOptionalSectionValue = "";
                }
                else
                {
                    lstrOptionalSectionValue = "1";
                    lstrarrSectionIDs = lstrSectionIDs.Split(',');
                }

                lstrQuery.Length = 0;
                lstrQuery.Append("DELETE FROM SITEOPTSECTIONS WHERE SITEID='" + pintSiteID + "'");
                lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdateSite);

                if (lstrOptionalSectionValue == "1")
                {
                    for (int j = 0; j < lstrarrSectionIDs.Length; j++)
                    {
                        lstrQuery.Length = 0;
                        lstrQuery.Append("INSERT INTO SITEOPTSECTIONS(SITEID,SECTIONID)VALUES('" + pintSiteID + "', '" + lstrarrSectionIDs[j] + "' )");
                        lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdateSite);
                    }
                }
                ldtrUpdateSite.Commit();
                strQuery = "";
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSiteOptionalSections
        Description : This method used to Retrieve a selected  Site optional sections
        Author : PRAKASH NATARAJAN
        Arguments : pstrTrialName, dtblSites
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public void GetSiteOptionalSections(string pstrTrialName, ref DataTable dtblSites)
        {
            string strSiteAccess = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            string strExcludedSites = string.Empty;
            string strAssignedSites = string.Empty;
            string strAssignedGroupIds = string.Empty;
            string strAssignedGroups = string.Empty;
            string strAssignedSubjectIds = string.Empty;
            string strAssignedSubjects = string.Empty;
            int lintSubjectFlagCount = 0;
            DataTable dtblSiteAccess = new DataTable();
            string strLoginID = string.Empty;
            int lintUserLoop = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                for (lintUserLoop = 0; lintUserLoop < dtblSites.Rows.Count; lintUserLoop++)
                {
                    strSiteID = dtblSites.Rows[lintUserLoop]["SITEID"].ToString();
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SECTIONNAME || ',')).EXTRACT('//text()').GetClobVal() SECTIONNAME FROM SITEOPTSECTIONS LEFT OUTER JOIN ALLSECTIONLIST ON ALLSECTIONLIST.SECTIONID = SITEOPTSECTIONS.SECTIONID WHERE SITEID = '" + strSiteID + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(B.[SECTIONNAME] AS nvarchar)  FROM SITEOPTSECTIONS A LEFT OUTER JOIN ALLSECTIONLIST B ON  B.SECTIONID = A.SECTIONID WHERE A.SITEID = '" + strSiteID + "' FOR XML PATH('')),2,200000) AS SECTIONNAME";
                    strOptionalSections = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strOptionalSections = strOptionalSections.Trim().TrimEnd(',');

                    strSelectQuery = string.Empty;
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SECTIONID || ',')).EXTRACT('//text()').GetClobVal() SECTIONID FROM SITEOPTSECTIONS WHERE SITEID = '" + strSiteID + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(SECTIONID AS nvarchar)  FROM SITEOPTSECTIONS WHERE SITEID = '" + strSiteID + "' FOR XML PATH('')),2,200000) AS SECTIONID";
                    strOptionalSectionsID = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strOptionalSectionsID = strOptionalSectionsID.Trim().TrimEnd(',');

                    strSelectQuery = string.Empty;
                    strSelectQuery = "SELECT COUNT(*) FROM CRFDATA WHERE SITEID = '" + strSiteID + "'";
                    lintSubjectFlagCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));

                    if (lintSubjectFlagCount > 0)
                    {
                        dtblSites.Rows[lintUserLoop]["SUBJECTFLAG"] = "Y";
                    }
                    else
                    {
                        dtblSites.Rows[lintUserLoop]["SUBJECTFLAG"] = "N";
                    }

                    dtblSites.Rows[lintUserLoop]["SECTIONNAME"] = strOptionalSections;
                    dtblSites.Rows[lintUserLoop]["SECTIONID"] = strOptionalSectionsID;
                }
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
        }


        public DataTable GetGlobalSiteList(string pstrLoginID, string pstrActualWhere, string pstrSortExpression, string pstrClientID, int pintStartNum, int pintEndNum, ref int intTotalCount)
        {
            StringBuilder strSQL = new StringBuilder();
            DataTable dtblSiteList = null;
            string lstrSiteIds = string.Empty;
            string strSiteAccess = string.Empty;
            try
            {
                strSQL.Length = 0;
                DBHelper objDBHelper = new DBHelper();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL.Append("SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "'");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL.Append("SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol");
                strSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(strSQL.ToString()));
                strSiteAccess = strSiteAccess.Trim().TrimEnd(',');
                lstrSiteIds = strSiteAccess;
                strSQL.Length = 0;
                strSQL.Append("SELECT COUNT(*) FROM SITE WHERE STATUS <>'Y' AND DELETED <>'Y' ");
                if (pstrActualWhere.Length > 0)
                    strSQL.Append(" " + pstrActualWhere);
                if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                    strSQL.Append(" AND SITEID IN(" + lstrSiteIds + ")");
                intTotalCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL.ToString()));

                strSQL.Length = 0;
                if (pstrSortExpression != "SITEIDENTIFIER ASC" || pstrSortExpression != "SITEIDENTIFIER DESC")
                {
                    strSQL.Append(" SELECT SITEID,SITEIDENTIFIER,RTRIM(STATUS) AS STATUS,SITENAME,CPNAME,SITEPHONE,CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE,RANK FROM  ( ");
                    strSQL.Append(" SELECT A.SITEID, A.SITEIDENTIFIER, CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN' WHEN 'E' THEN 'ENROLLMENT CLOSED '");
                    strSQL.Append(" WHEN 'C' THEN 'SITE CLOSED' END AS STATUS,A.SITENAME, A.CPNAME,A.SITEPHONE, ");
                    strSQL.Append(" A.SITETYPE, ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + " ) AS RANK FROM SITEVIEW A,CTUSER B ");
                    strSQL.Append(" WHERE A.STATUS <>'Y' AND A.DELETED <>'Y' AND B.CLIENTID= '" + pstrClientID + "' AND B.LOGINID  = '" + pstrLoginID + "' AND B.ISACTIVE = 1 ");
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL.Append(" " + pstrActualWhere);
                    }
                    if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                    {
                        strSQL.Append(" AND A.SITEID IN(" + lstrSiteIds + ") ");
                    }
                    strSQL.Append("  ) SITETABLE  WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum + " Order By Rank ASC");
                }
                else
                {
                    strSQL.Append(" SELECT SITEID,SITEIDENTIFIER,RTRIM(STATUS) AS STATUS,SITENAME,CPNAME,SITEPHONE,CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE,RANK FROM  ( ");
                    strSQL.Append(" SELECT A.SITEID, A.SITEIDENTIFIER, CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN' WHEN 'E' THEN 'ENROLLMENT CLOSED '");
                    strSQL.Append(" WHEN 'C' THEN 'SITE CLOSED' END AS STATUS,A.SITENAME, A.CPNAME,A.SITEPHONE,");
                    strSQL.Append(" A.SITETYPE, ROWNUM AS RANK FROM SITEVIEW A,CTUSER B ");
                    strSQL.Append(" WHERE A.STATUS <>'Y' AND A.DELETED <>'Y' AND B.CLIENTID= '" + pstrClientID + "' AND B.LOGINID  = ''" + pstrLoginID + "' AND B.ISACTIVE = 1 ");
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL.Append(" " + pstrActualWhere);
                    }
                    if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                    {
                        strSQL.Append(" AND A.SITEID IN(" + lstrSiteIds + ") ");
                    }
                    strSQL.Append("  ) SITETABLE  WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum + " Order By Rank ");
                    strSQL.Append(pstrSortExpression.Replace("SITEIDENTIFIER ", ""));

                }
                dtblSiteList = new DataTable();
                dtblSiteList = objDBHelper.FillDataTable(strSQL.ToString(), "SiteList");
            }
            catch (Exception ExGetSiteList)
            {
                AccLogHandler.LogException(pstrClientID, ExGetSiteList);
            }
            finally
            {
            }
            return dtblSiteList;
        }

        public void UpdateTrialsSite(string pstrSiteId, string pstrSiteName, string pstrSiteIdentifier, string pstrSiteType)
        {
            string pstrTrialName = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            DBHelper objDBHelperTrial = null;
            IDbConnection ldconUpdateSite = null;
            string strQuery = string.Empty;
            try
            {
                DataTable dtblTrials = objDBHelper.FillDataTable("SELECT TOP 2 TRIALID,TRIALNAME FROM CTTRIALS ORDER BY TRIALNAME");

                if (dtblTrials.Rows.Count > 0)
                {
                    for (int i = 0; i < dtblTrials.Rows.Count; i++)
                    {
                        pstrTrialName = Convert.ToString(dtblTrials.Rows[i]["TRIALNAME"]);
                        objDBHelperTrial = new DBHelper(pstrTrialName);
                        ldconUpdateSite = objDBHelperTrial.GetConnObject();
                        strQuery = "UPDATE SITE SET SITENAME='" + pstrSiteName + "',SITEIDENTIFIER='" + pstrSiteIdentifier + "',SITETYPE='" + pstrSiteType + "' WHERE SITEID=" + pstrSiteId + "";
                        int lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery);
                        ldconUpdateSite.Close();
                    }

                }
            }
            catch (Exception ExUpdateTrialsSite)
            {
                AccLogHandler.LogException(pstrTrialName, ExUpdateTrialsSite);
            }
            finally
            {
            }
        }

        public DataTable GetGlobalSites(string pstrLoginID)
        {
            string strSQL = string.Empty;
            DataTable dtblAllSites = null;
            string lstrSiteIds = string.Empty;
            string strSiteAccess = string.Empty;
            try
            {
                strSQL = "";
                DBHelper objDBHelper = new DBHelper();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                strSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                strSiteAccess = strSiteAccess.Trim().TrimEnd(',');
                lstrSiteIds = strSiteAccess;
                strSQL = "";
                strSQL = "SELECT A.SITEID, A.SITEIDENTIFIER, A.SITETYPE FROM SITEVIEW A, CTUSER B ";
                if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                {
                    strSQL = strSQL + " ,CTUSERSITE CT";
                }
                strSQL = strSQL + " WHERE A.STATUS <>'Y' AND B.LOGINID='" + pstrLoginID + "' AND B.ISACTIVE = 1";
                if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                {
                    strSQL = strSQL + " AND A.SITEID IN(" + lstrSiteIds + ")";
                    strSQL = strSQL + " AND A.SITEID=CT.SITEID AND B.LOGINID=CT.LOGINID";
                }
                dtblAllSites = new DataTable();
                dtblAllSites = objDBHelper.FillDataTable(strSQL, "AllSites");
            }
            catch (Exception ExAllSites)
            {
                AccLogHandler.LogException("CTMSADMIN", ExAllSites);
            }
            finally
            {
            }
            return dtblAllSites;
        }

        public DataTable GetSiteInformation(string pstrClientID, string pstrSiteID)
        {
            DataTable dtblSites = null;
            string strSQL = string.Empty;
            try
            {
                strSQL = "SELECT SITEID ,SITENAME ,SITECITY ,SITESTATE,SITECOUNTRY,SITEZIPCODE,SITEPHONE,SITEFAXNO, CPFIRSTNAME ,CPLASTNAME,CPOTHERPHONE,CPWORKPHONE,CPMOBILE ,CPFAXNO,CPEMAIL,SITETRIALEXP,STATUS,SITEIDENTIFIER,SITEOTHERPHONE,CPTITLE,SITETYPE,SITEADDRESS1,SITEADDRESS2 FROM SITE WHERE SITEID ='" + pstrSiteID + "' AND CLIENTID='" + pstrClientID + "'";
                DBHelper objDBHelper = new DBHelper();
                dtblSites = new DataTable();
                dtblSites = objDBHelper.FillDataTable(strSQL, "Sites");
            }
            catch (Exception ExGetSiteInfo)
            {
                AccLogHandler.LogException(pstrClientID, ExGetSiteInfo);

            }
            finally
            {
            }
            return dtblSites;
        }

        public DataTable GetOptionalSectionList(string pstrTrialName, string pstrAdditionalWhere, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblOptionalSections = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM ALLSECTIONLIST WHERE OPTIONAL='1'");
                if (Convert.ToInt32(pstrAdditionalWhere.Length) > 0)
                {
                    strQuery.Append("" + pstrAdditionalWhere + "");
                }
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));

                strQuery.Length = 0;
                strQuery.Append("SELECT SECTIONID,SECTIONNAME,SECTIONLABEL,RANK FROM (SELECT SECTIONID,SECTIONNAME,SECTIONLABEL,ROW_NUMBER() OVER(ORDER BY SECTIONID ASC) AS RANK FROM ALLSECTIONLIST WHERE OPTIONAL='1'");
                if (Convert.ToInt32(pstrAdditionalWhere.Length) > 0)
                {
                    strQuery.Append("" + pstrAdditionalWhere + "");
                }
                strQuery.Append(" )OPTIONAL");
                strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" ORDER BY RANK ASC ");
                dtblOptionalSections = new DataTable();
                dtblOptionalSections = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetOptionalSectionList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetOptionalSectionList);
            }
            finally
            {
            }
            return dtblOptionalSections;
        }
    }
}
