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
                if (strSiteAccess == string.Empty)
                    strSiteAccess = GetUsersGroupSiteIDs(pstrLoginID, pobjDBHelper);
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

        public DataTable GetAllSites(string pstrTrialName, string pstrLoginID,string pstrClientID, string pstrSelectedSiteIdentifierList, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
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
                strSQL = strSQL + " WHERE A.STATUS <>'Y'";
                if (pstrClientID != "0")
                    strSQL = strSQL + "AND CLIENTID='" + pstrClientID + "'";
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
        public DataTable GetSiteList(string pstrTrialName, string pstrLoginID, string pstrActualWhere, string pstrSortExpression,int pintStartNum, int pintEndNum, ref int intTotalCount)
        {
            string strSQL = string.Empty;
            DataTable dtblSiteList = null;
            string lstrSiteIds = string.Empty;
            string strSiteAccess = string.Empty;
            StringBuilder lstrSQL = new StringBuilder();
            string lstrExcludedSite = string.Empty;
            string lstrExcludedSiteIds = string.Empty;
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
                if (lstrSiteIds == string.Empty)
                    return dtblSiteList = new DataTable();

                lstrSQL.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL.Append("SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'E' AND LOGINID = '" + pstrLoginID + "'");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL.Append("SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'E' AND LOGINID = '" + pstrLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol");
                lstrExcludedSite = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL.ToString()));
                lstrExcludedSite = lstrExcludedSite.Trim().TrimEnd(',');
                lstrExcludedSiteIds = lstrExcludedSite;             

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
                if (lstrExcludedSiteIds != string.Empty)
                {
                    strSQL = strSQL + " AND SITEID NOT IN(" + lstrExcludedSiteIds + ") ";
                }
                intTotalCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL.ToString()));

                strSQL = "";
                if (pstrSortExpression != "SITEIDENTIFIER ASC" || pstrSortExpression != "SITEIDENTIFIER DESC")
                {
                    strSQL = " SELECT SITEID,SITEIDENTIFIER, STATUS,SITENAME,SITECRFVERSION,INVNAME, SITETYPE,RANK FROM  ";
                    strSQL = strSQL + " (SELECT SITEID,SITEIDENTIFIER,RTRIM(STATUS) AS STATUS,SITENAME,SITECRFVERSION,INVNAME,SITETYPE,ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + " ) AS RANK FROM ";
                    strSQL = strSQL + " (SELECT A.SITEID, A.SITEIDENTIFIER,A.INVNAME, CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN' WHEN 'E' THEN 'ENROLLMENT CLOSED' WHEN 'C' THEN 'SITE CLOSED' END AS STATUS,";
                    strSQL = strSQL + " A.SITENAME,CASE WHEN A.SITECRFVERSION IS NULL THEN 0 ELSE A.SITECRFVERSION END AS SITECRFVERSION, CASE A.SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE ";
                    strSQL = strSQL + "  FROM SITEVIEW A,CTUSER B  WHERE A.DELETED <>'Y' AND B.LOGINID  = '" + pstrLoginID + "' AND B.ISACTIVE = 1 ";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                     strSQL = strSQL + " )A  WHERE A.STATUS <>'Y' ";                   
                    if (lstrSiteIds != "-10000")
                    {
                        strSQL = strSQL + " AND A.SITEID IN(" + lstrSiteIds + ") ";
                    }
                    if (lstrExcludedSiteIds != string.Empty)
                    {
                        strSQL = strSQL + " AND A.SITEID NOT IN(" + lstrExcludedSiteIds + ") ";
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
                    if (lstrExcludedSiteIds != string.Empty)
                    {
                        strSQL = strSQL + " AND A.SITEID NOT IN(" + lstrExcludedSiteIds + ") ";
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
            return dtblSiteList;
        }
        public DataTable GetSiteListForSiteType(string pstrTrialName, string pstrLoginID, string pstrActualWhere,string pstrSiteType, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalCount)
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
                strSQL = "SELECT COUNT(*) FROM SITE WHERE STATUS <>'Y' AND DELETED = 'N' AND (STATUS='A' OR STATUS='O')";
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
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,RTRIM(STATUS) AS STATUS,INVNAME,SITENAME,SITECRFVERSION,CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE,RANK FROM  ( ";
                    strSQL = strSQL + " SELECT A.SITEID, A.SITEIDENTIFIER, CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN' WHEN 'E' THEN 'ENROLLMENT CLOSED'";
                    strSQL = strSQL + " WHEN 'C' THEN 'SITE CLOSED' END AS STATUS,A.INVNAME,A.SITENAME,CASE WHEN A.SITECRFVERSION IS NULL";
                    strSQL = strSQL + " THEN 0 ELSE A.SITECRFVERSION END AS SITECRFVERSION,A.SITETYPE, ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + " ) AS RANK FROM SITEVIEW A,CTUSER B ";
                    if (lstrSiteIds != "-10000")
                    {
                        strSQL = strSQL + " ,CTUSERSITE CT";
                    }
                    strSQL = strSQL + " WHERE A.STATUS <>'Y' AND A.DELETED = 'N' AND B.LOGINID  = '" + pstrLoginID + "' AND B.ISACTIVE = 1 AND ";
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
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,RTRIM(STATUS) AS STATUS,INVNAME,SITENAME,SITECRFVERSION,CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE,RANK FROM  ( ";
                    strSQL = strSQL + " SELECT A.SITEID, A.SITEIDENTIFIER, CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN' WHEN 'E' THEN 'ENROLLMENT CLOSED'";
                    strSQL = strSQL + " WHEN 'C' THEN 'SITE CLOSED' END AS STATUS,A.INVNAME,A.SITENAME,CASE WHEN A.SITECRFVERSION IS NULL";
                    strSQL = strSQL + " THEN 0 ELSE A.SITECRFVERSION END AS SITECRFVERSION,A.SITETYPE, ROWNUM AS RANK FROM SITEVIEW A,CTUSER B";
                    if (lstrSiteIds != "-10000")
                    {
                        strSQL = strSQL + " ,CTUSERSITE CT";
                    }
                    strSQL = strSQL + " WHERE A.STATUS <>'Y' AND A.DELETED = 'N' AND B.LOGINID  = ''" + pstrLoginID + "' AND B.ISACTIVE = 1 AND ";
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
                    strSQL = strSQL + "CAST(A.SITEIDENTIFIER AS NVARCHAR) + ':' + ISNULL(CAST(A.INVNAME AS NVARCHAR),'') AS COMBINEDNAME,CAST(A.SITEIDENTIFIER AS NVARCHAR) + '^' + CAST(A.SITEID AS NVARCHAR) + '^' + CAST(A.SITETYPE AS NVARCHAR) AS COMBINEDVALUE, ";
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
        public DataTable GetSiteGroupList(string pstrTrialName,string pstrSortExpression)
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
                strSQL = "SELECT SITEID,SITENAME,STATUS,SITEIDENTIFIER,INVNAME,SITETYPE FROM SITE WHERE SITEID ='" + pstrSiteID + "'";
               // strSQL = "SELECT SITEID ,SITENAME ,SITECITY ,SITESTATE,SITECOUNTRY,SITEZIPCODE,SITEPHONE,SITEFAXNO, CPFIRSTNAME ,CPLASTNAME,CPOTHERPHONE,CPWORKPHONE,CPMOBILE ,CPFAXNO,CPEMAIL,SITETRIALEXP,STATUS,SITEIDENTIFIER,INVNAME,SITEOTHERPHONE,CPTITLE,SITETYPE,SITEADDRESS1,SITEADDRESS2 FROM SITE WHERE SITEID ='" + pstrSiteID + "'";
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

                if (!(pstrStatus == "M" || pstrStatus == "N" || pstrStatus == "E" || pstrStatus == "R"))
                {
                    intTotalCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL.ToString()));
                }

                if (pstrStatus == "U")
                {
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,INVNAME,SITETYPE,";
                    strSQL = strSQL + " RANK FROM (SELECT B.SITEID,B.SITEIDENTIFIER,A.INVNAME,CASE A.SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE,ROW_NUMBER() OVER(ORDER BY A.SITEID ASC ) AS RANK FROM BULKLOCKVIEW B,SITE A WHERE";
                    strSQL = strSQL + " A.SITEID = B.SITEID AND COMPLETED+SIGNED = LOCKEDCOUNT AND (COMPLETED >0 OR SIGNED>0)  and SCREENING+ENROLLED+SIGNATUREREQUIRED=0 ";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " )SITETABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                }
                else if (pstrStatus == "L")
                {
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,INVNAME,SITETYPE,";
                    strSQL = strSQL + " RANK FROM (SELECT B.SITEID,B.SITEIDENTIFIER,A.INVNAME,CASE A.SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE,ROW_NUMBER() OVER(ORDER BY A.SITEID ASC ) AS RANK FROM BULKLOCKVIEW B,SITE A WHERE";
                    strSQL = strSQL + " A.SITEID = B.SITEID AND (COMPLETED+SIGNED+ENROLLED+SIGNATUREREQUIRED+SCREENING <> LOCKEDCOUNT OR LOCKEDCOUNT=0) AND (SCREENING+ENROLLED+COMPLETED+SIGNATUREREQUIRED+SIGNED+COMPLETED>0) AND SCREENFAILURE=0  ";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " )SITETABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                }

                else if (pstrStatus == "X")
                {
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,INVNAME,SITETYPE,";
                    strSQL = strSQL + " RANK FROM (SELECT B.SITEID,B.SITEIDENTIFIER,A.INVNAME,CASE A.SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE,ROW_NUMBER() OVER(ORDER BY A.SITEID ASC ) AS RANK FROM BULKFREEZEVIEW B,SITE A WHERE";
                    strSQL = strSQL + " A.SITEID = B.SITEID AND COMPLETED+SIGNED = FREEZECOUNT AND (COMPLETED >0 OR SIGNED>0)  and SCREENING+ENROLLED+SIGNATUREREQUIRED=0 ";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " )SITETABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                }
                else if (pstrStatus == "Z")
                {
                    strSQL = " SELECT SITEID,SITEIDENTIFIER,INVNAME,SITETYPE,";
                    strSQL = strSQL + " RANK FROM (SELECT B.SITEID,B.SITEIDENTIFIER,A.INVNAME,CASE A.SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE,ROW_NUMBER() OVER(ORDER BY A.SITEID ASC ) AS RANK FROM BULKFREEZEVIEW B,SITE A WHERE";
                    strSQL = strSQL + " A.SITEID = B.SITEID AND (COMPLETED+SIGNED+ENROLLED+SIGNATUREREQUIRED+SCREENING <> FREEZECOUNT OR FREEZECOUNT=0) AND (SCREENING+ENROLLED+COMPLETED+SIGNATUREREQUIRED+SIGNED+COMPLETED>0) AND SCREENFAILURE=0  ";
                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " )SITETABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                }
                else if (pstrStatus == "M")
                {
                    strSQL = " SELECT *, COUNT(SITEID) OVER (ORDER BY SITEID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) TOTALROWCOUNT";
                    strSQL = strSQL + " FROM (SELECT *,ROW_NUMBER() OVER(ORDER BY SITEID ASC ) AS RANK FROM (SELECT DISTINCT A.SITEID,A.SITEIDENTIFIER,";
                    strSQL = strSQL + " A.INVNAME,A.SITETYPE,A.SITECRFVERSION";
                    strSQL = strSQL + " FROM (SELECT CRFOBJECTID,SITEID FROM CRFDATA WHERE LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z'";
                    strSQL = strSQL + " OR FREEZESTATUS IS NULL OR FREEZESTATUS = 'X')  ) A1 INNER JOIN (SELECT SITEID, SITEIDENTIFIER,STATUS, INVNAME, CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE, SITECRFVERSION FROM SITE) A ON A.SITEID = A1.SITEID AND A.STATUS = 'A'";
                    strSQL = strSQL + " INNER JOIN (SELECT DISTINCT CRFOBJECTID FROM CRFVISITS WHERE STATUS <> 'A' )CV ON CV.CRFOBJECTID = A1.CRFOBJECTID";
                    strSQL = strSQL + " INNER JOIN (SELECT DISTINCT CRFOBJECTID FROM CRFVISITSECTIONS C1 WHERE (EXISTS (SELECT * FROM (SELECT SUM(RECCOUNT) CT FROM(";
                    strSQL = strSQL + " SELECT COUNT(CRFOBJECTID) RECCOUNT FROM CRFADJUDICATIONLOG WHERE CRFOBJECTID = C1.CRFOBJECTID AND VISITID = C1.VISITID AND";
                    strSQL = strSQL + " SECTIONID = C1.SECTIONID UNION SELECT COUNT(CRFOBJECTID) RECCOUNT FROM  CRFMREADJUDICATIONLOG";
                    strSQL = strSQL + " WHERE CRFOBJECTID = C1.CRFOBJECTID AND VISITID = C1.VISITID AND SECTIONID = C1.SECTIONID) S) D WHERE CT = 0";
                    strSQL = strSQL + " OR EXISTS(SELECT * FROM CRFVISITSECTIONS WHERE CRFOBJECTID = C1.CRFOBJECTID AND VISITID = C1.VISITID AND SECTIONID = C1.SECTIONID AND PASSSTATUS = 'R' )))";
                    strSQL = strSQL + " AND ((LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL OR FREEZESTATUS = 'X') AND STATUS IN ('I','C')) OR (STATUS IN ('M','K') AND FORCECOMPLETE = 'Y' AND ESIGSTATUS IN('RQ','IV','SD','NA'))) AND MONITORSTATUS IN ('N')  ) B ON B.CRFOBJECTID  = A1.CRFOBJECTID";

                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " ) A)SITETABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                }
                else if (pstrStatus == "N")
                {
                    strSQL = " SELECT *, COUNT(SITEID) OVER (ORDER BY SITEID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) TOTALROWCOUNT";
                    strSQL = strSQL + " FROM (SELECT *,ROW_NUMBER() OVER(ORDER BY SITEID ASC ) AS RANK FROM (SELECT DISTINCT A.SITEID,A.SITEIDENTIFIER,";
                    strSQL = strSQL + " A.INVNAME,A.SITETYPE,A.SITECRFVERSION";
                    strSQL = strSQL + " FROM (SELECT CRFOBJECTID,SITEID FROM CRFDATA WHERE LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z'";
                    strSQL = strSQL + " OR FREEZESTATUS IS NULL OR FREEZESTATUS = 'X')  ) A1 INNER JOIN (SELECT SITEID, SITEIDENTIFIER,STATUS, INVNAME, CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE, SITECRFVERSION FROM SITE)  A ON A.SITEID = A1.SITEID AND A.STATUS = 'A'";
                    strSQL = strSQL + " INNER JOIN (SELECT DISTINCT CRFOBJECTID FROM CRFVISITS WHERE STATUS <> 'A' )CV ON CV.CRFOBJECTID = A1.CRFOBJECTID";
                    strSQL = strSQL + " INNER JOIN (SELECT DISTINCT CRFOBJECTID FROM CRFVISITSECTIONS C1 WHERE (EXISTS (SELECT * FROM (SELECT SUM(RECCOUNT) CT FROM(";
                    strSQL = strSQL + " SELECT COUNT(CRFOBJECTID) RECCOUNT FROM CRFADJUDICATIONLOG WHERE CRFOBJECTID = C1.CRFOBJECTID AND VISITID = C1.VISITID AND";
                    strSQL = strSQL + " SECTIONID = C1.SECTIONID UNION SELECT COUNT(CRFOBJECTID) RECCOUNT FROM  CRFMREADJUDICATIONLOG";
                    strSQL = strSQL + " WHERE CRFOBJECTID = C1.CRFOBJECTID AND VISITID = C1.VISITID AND SECTIONID = C1.SECTIONID) S) D WHERE CT = 0";
                    strSQL = strSQL + " OR EXISTS(SELECT * FROM CRFVISITSECTIONS WHERE CRFOBJECTID = C1.CRFOBJECTID AND VISITID = C1.VISITID AND SECTIONID = C1.SECTIONID AND PASSSTATUS = 'R' )))";
                    strSQL = strSQL + " AND ((LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL OR FREEZESTATUS = 'X') AND STATUS IN ('I','C')) OR (STATUS IN ('M','K') AND FORCECOMPLETE = 'Y' AND ESIGSTATUS IN('RQ','IV','SD','NA'))) AND MONITORSTATUS IN ('M')  ) B ON B.CRFOBJECTID  = A1.CRFOBJECTID";

                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " ) A)SITETABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                }
                else if (pstrStatus == "E")
                {
                    strSQL = " SELECT *, COUNT(SITEID) OVER (ORDER BY SITEID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) TOTALROWCOUNT";
                    strSQL = strSQL + " FROM (SELECT *,ROW_NUMBER() OVER(ORDER BY SITEID ASC ) AS RANK";
                    strSQL = strSQL + " FROM (SELECT DISTINCT A.SITEID,A.SITEIDENTIFIER, A.INVNAME,SITETYPE,A.SITECRFVERSION FROM (SELECT CRFOBJECTID,SITEID FROM CRFDATA";
                    strSQL = strSQL + " WHERE STATUS <> 'T' AND LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL OR FREEZESTATUS = 'X') AND ESIGSTATUS = 'RQ' ) A1";
                    strSQL = strSQL + " INNER JOIN (SELECT SITEID, SITEIDENTIFIER,STATUS, INVNAME, CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE, SITECRFVERSION FROM SITE)";
                    strSQL = strSQL + " A ON A.SITEID = A1.SITEID AND A.STATUS = 'A'  WHERE ( EXISTS ( SELECT * FROM ( SELECT COUNT(*) CT FROM CRFVISITSECTIONS SA, CRFVISITS SB";
                    strSQL = strSQL + " WHERE SA.CRFOBJECTID = A1.CRFOBJECTID AND SB.STATUS <> 'A' AND (( SA.STATUS NOT IN('I','C','O','K') AND SA.FORCECOMPLETE != 'Y')";
                    strSQL = strSQL + " OR (SA.ESIGSTATUS NOT IN ('NA','SD') AND SA.STATUS NOT IN('O')) OR UPPER(SA.LOCKSTATUS) = 'L' OR UPPER(SA.FREEZESTATUS) = 'Z')";
                    strSQL = strSQL + " AND SA.CRFOBJECTID = SB.CRFOBJECTID AND SA.VISITID=SB.VISITID ) E WHERE CT = 0 ) AND EXISTS ( SELECT * FROM (";
                    strSQL = strSQL + " SELECT COUNT(*) CQ FROM QUERYMASTER QA, QUERYDETAILS QB WHERE QB.CRFOBJECTID=A1.CRFOBJECTID  AND QA.STATUS NOT IN ('F','J', 'S')";
                    strSQL = strSQL + " AND QA.QUERYID = QB.QUERYID) E WHERE CQ = 0 ) )";

                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " ) A)SITETABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                }
                else if (pstrStatus == "R")
                {
                    strSQL = " SELECT *, COUNT(SITEID) OVER (ORDER BY SITEID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) TOTALROWCOUNT";
                    strSQL = strSQL + " FROM (SELECT *,ROW_NUMBER() OVER(ORDER BY SITEID ASC ) AS RANK";
                    strSQL = strSQL + " FROM (SELECT DISTINCT A.SITEID,A.SITEIDENTIFIER, A.INVNAME,SITETYPE,A.SITECRFVERSION FROM (SELECT CRFOBJECTID,SITEID FROM CRFDATA";
                    strSQL = strSQL + " WHERE STATUS <> 'T' AND LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL OR FREEZESTATUS = 'X') AND ESIGSTATUS = 'SD' ) A1";
                    strSQL = strSQL + " INNER JOIN (SELECT SITEID, SITEIDENTIFIER,STATUS, INVNAME, CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE, SITECRFVERSION FROM SITE)";
                    strSQL = strSQL + " A ON A.SITEID = A1.SITEID AND A.STATUS = 'A'  WHERE ( EXISTS ( SELECT * FROM ( SELECT COUNT(*) CT FROM CRFVISITSECTIONS SA, CRFVISITS SB";
                    strSQL = strSQL + " WHERE SA.CRFOBJECTID = A1.CRFOBJECTID AND SB.STATUS <> 'A' AND (( SA.STATUS NOT IN('I','C','O','K') AND SA.FORCECOMPLETE != 'Y')";
                    strSQL = strSQL + " OR (SA.ESIGSTATUS NOT IN ('NA','SD') AND SA.STATUS NOT IN('O')) OR UPPER(SA.LOCKSTATUS) = 'L' OR UPPER(SA.FREEZESTATUS) = 'Z')";
                    strSQL = strSQL + " AND SA.CRFOBJECTID = SB.CRFOBJECTID AND SA.VISITID=SB.VISITID ) E WHERE CT = 0 ) AND EXISTS ( SELECT * FROM (";
                    strSQL = strSQL + " SELECT COUNT(*) CQ FROM QUERYMASTER QA, QUERYDETAILS QB WHERE QB.CRFOBJECTID=A1.CRFOBJECTID  AND QA.STATUS NOT IN ('F','J', 'S')";
                    strSQL = strSQL + " AND QA.QUERYID = QB.QUERYID) E WHERE CQ = 0 ) )";

                    if (pstrActualWhere.Length > 0)
                    {
                        strSQL = strSQL + " " + pstrActualWhere;
                    }
                    strSQL = strSQL + " ) A)SITETABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                }
                dtblSiteList = new DataTable();
                dtblSiteList = objDBHelper.FillDataTable(strSQL, "SiteList");
                if (pstrStatus == "M" || pstrStatus == "N" || pstrStatus == "E" || pstrStatus == "R")
                {
                    if (dtblSiteList != null && dtblSiteList.Rows.Count > 0)
                    {
                        intTotalCount = Convert.ToInt32(dtblSiteList.Rows[0]["TOTALROWCOUNT"]);
                        dtblSiteList.Columns.Remove("TOTALROWCOUNT");
                    }
                    else
                    {
                        intTotalCount = 0;
                    }
                }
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
            string pstrFirstName, string pstrLastName, string pstrTitle, string pstrEmail, string pstrWork2, string pstrFax2, string pstrMobile,
            string pstrOther2, string pstrOptionalSections, string pstrLanguage, ref string pstrCreateSiteMessage)
        {
            int lintResult = 0;
            int lintCount = 0;
            int lintValue = 0;
            StringBuilder lstrQuery = new StringBuilder();
            string lstrSiteStatus = string.Empty;
            string lstrSectionIds = string.Empty;
            DBHelper objDBHelper = null;
            GlobalizationManager objGlobalization = null;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrSectionIDs = pstrOptionalSections.TrimEnd(',');
            string[] strarrSectionIDs = lstrSectionIDs.Split(',');
            bool lblnResult = true;
            string strResourceDesc = string.Empty;
            try
            {
                pstrInvestigatorName = DBNull.Value.ToString();
                lstrSiteStatus = "O"; //First Time Status will be Open
                objDBHelper = new DBHelper();
                objGlobalization = new GlobalizationManager();
                #region "Verify SiteID"
                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT COUNT(SITEIDENTIFIER) FROM SITE WHERE UPPER(SITEIDENTIFIER)=UPPER('" + pstrSiteIdentifier + "') AND CLIENTID = '" + pstrClientID + "'");
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
                if (lintCount > 0)
                {
                    lblnResult = false;
                    pstrCreateSiteMessage = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_SITEIDDUPLICATE", ref strResourceDesc);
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
            string pstrMobile, string pstrOther2, string pstrOptionalSections, string strSiteType, string pstrLanguage, ref string pstrUpdateSiteMessage)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection ldconUpdateSite = null;
            IDbTransaction ldtrUpdateSite = null;
            GlobalizationManager objGlobalization = null;
            int lintCount = 0;
            int lintResult = 0;
            bool lblnResult = true;
            string strResourceDesc = string.Empty;
            try
            {
                objDBHelper = new DBHelper();
                objGlobalization = new GlobalizationManager();
                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT COUNT(SITEIDENTIFIER) FROM SITE WHERE UPPER(SITEIDENTIFIER)=UPPER('" + pstrSiteIdentifier + "') AND CLIENTID = '" + pstrClientID + "' AND SITEID NOT IN('" + pstrSiteId + "')");
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
                if (lintCount > 0)
                {
                    lblnResult = false;
                    pstrUpdateSiteMessage = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_SITEIDDUPLICATE", ref strResourceDesc);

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
                        UpdateTrialsSite(pstrSiteId, pstrSiteName, pstrSiteIdentifier, strSiteType,pstrClientID);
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
            bool lblnResult = true;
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
                            return lblnResult = false;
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
                            return lblnResult = false;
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
                    if (lblnResult)
                    {
                        for (int i = 0; i < dtblTrials.Rows.Count; i++)
                        {
                            string TrialName = Convert.ToString(dtblTrials.Rows[i]["TRIALNAME"]);
                            objDBHelperTrial = new DBHelper(TrialName);
                            ldconCheckSite = objDBHelperTrial.GetConnObject();
                            ldtrCheckSite = objDBHelperTrial.BeginTransaction();
                            strQuery.Length = 0;
                            strQuery.Append("DELETE FROM FOLDER WHERE SITEID = '" + strSiteID + "'");
                            intResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrCheckSite);
                            strQuery.Length = 0;
                            strQuery.Append("DELETE FROM SITE WHERE SITEID = '" + strSiteID + "'");
                            intResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrCheckSite);
                            ldtrCheckSite.Commit();
                            ldconCheckSite.Close();
                            lblnResult = true;
                        }
                    }
                    #endregion "Delete Site with in Trials"
                }
                #region "Delete Site in CTAdmin"
                if (lblnResult)
                {
                    ldconDeleteSite = objDBHelper.GetConnObject();
                    ldtrDeleteSite = ldconDeleteSite.BeginTransaction();
                    strQuery.Length = 0;
                    strQuery.Append("DELETE FROM CTTRIALSITES WHERE SITEID = '" + strSiteID + "'");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrDeleteSite);
                    strQuery.Length = 0;
                    strQuery.Append("DELETE FROM SITE WHERE SITEID = '" + strSiteID + "'");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrDeleteSite);
                    ldtrDeleteSite.Commit();
                    lblnResult = true;
                }
                #endregion "Delete Site in CTAdmin"
            }
            catch (Exception ExDeleteSite)
            {
                lblnResult = false;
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
            return lblnResult;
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


        public DataTable GetSiteGroupListForSqlServer(string pstrTrialName,string pstrSortExpression)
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
                        lstrQuery.Append("SELECT COUNT(*) FROM CRFDATA WHERE SITEID = " + ldtblSites.Rows[isite]["SITEID"].ToString() + " AND ISNULL(FREEZESTATUS,' ') != " + "'" + pstrStatus + "'");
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
                pstrSiteIDs = lstrSiteIDs.Trim().TrimEnd(',');
            }
            catch (Exception ExGetSitesForBulkFreeze)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSitesForBulkFreeze);
            }
            return ldtblSites;
        }


        # region UpdateSiteStatus
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateSiteStatus
        Description : This method used to Update the Site Status,Inv Name and assign Optional Sections
        Author : PRAKASH NATARAJAN
        Arguments : pstrTrialName, pintSiteID, pstrstatus, pstrOptionalSections, pstrInvName,ref strErrorMsg
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateSiteStatus(string pstrTrialName, int pintSiteID, string pstrstatus, string pstrOptionalSections, string pstrInvName, ref string strErrorMsg)
        {
            int lintResult = 0;
            string lstrSectionIDs = string.Empty;
            string[] lstrarrSectionIDs = null;
            bool lblnOptionalSectionValue = true;
            DBHelper objDBHelper = null;
            StringBuilder lstrQuery = new StringBuilder();
            IDbConnection ldconUpdateSite = null;
            IDbTransaction ldtrUpdateSite = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                lstrQuery.Length = 0;
                lstrQuery.Append("UPDATE SITE SET STATUS = '" + pstrstatus + "',INVNAME='" + pstrInvName + "'  WHERE SITEID = " + pintSiteID + "");
                ldconUpdateSite = objDBHelper.GetConnObject();
                ldtrUpdateSite = ldconUpdateSite.BeginTransaction();
                lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdateSite);
                lstrSectionIDs = pstrOptionalSections.TrimEnd(',');
                if (lstrSectionIDs == "")
                    lblnOptionalSectionValue = false;
                else
                {
                    lblnOptionalSectionValue = true;
                    lstrarrSectionIDs = lstrSectionIDs.Split(',');
                }

                lstrQuery.Length = 0;
                lstrQuery.Append("DELETE FROM SITEOPTSECTIONS WHERE SITEID='" + pintSiteID + "'");
                lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdateSite);
                if (lblnOptionalSectionValue)
                {
                    for (int j = 0; j < lstrarrSectionIDs.Length; j++)
                    {
                        lstrQuery.Length = 0;
                        lstrQuery.Append("INSERT INTO SITEOPTSECTIONS(SITEID,SECTIONID)VALUES('" + pintSiteID + "', '" + lstrarrSectionIDs[j] + "' )");
                        lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdateSite);
                    }
                }
                ldtrUpdateSite.Commit();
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


        #region GetSiteOptionalSections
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
            StringBuilder lstrSelectQuery = new StringBuilder();
            string lstrSiteID = string.Empty;
            string lstrOptionalSections = string.Empty;
            string lstrOptionalSectionsID = string.Empty;
            int lintSubjectFlagCount = 0;
            int lintUserLoop = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                for (lintUserLoop = 0; lintUserLoop < dtblSites.Rows.Count; lintUserLoop++)
                {
                    lstrSelectQuery.Length = 0;
                    lstrSiteID = dtblSites.Rows[lintUserLoop]["SITEID"].ToString();
                    if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                        lstrSelectQuery.Append("SELECT XMLAGG(XMLELEMENT(e,SECTIONNAME || ',')).EXTRACT('//text()').GetClobVal() SECTIONNAME FROM SITEOPTSECTIONS LEFT OUTER JOIN ALLSECTIONLIST ON ALLSECTIONLIST.SECTIONID = SITEOPTSECTIONS.SECTIONID WHERE SITEID = '" + lstrSiteID + "'");
                    else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                        lstrSelectQuery.Append("SELECT SUBSTRING((SELECT ',' + CAST(B.[SECTIONNAME] AS nvarchar)  FROM SITEOPTSECTIONS A LEFT OUTER JOIN ALLSECTIONLIST B ON  B.SECTIONID = A.SECTIONID WHERE A.SITEID = '" + lstrSiteID + "' FOR XML PATH('')),2,200000) AS SECTIONNAME");
                    lstrOptionalSections = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery.ToString()));
                    lstrOptionalSections = lstrOptionalSections.Trim().TrimEnd(',');

                    lstrSelectQuery.Length = 0;
                    if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                        lstrSelectQuery.Append("SELECT XMLAGG(XMLELEMENT(e,SECTIONID || ',')).EXTRACT('//text()').GetClobVal() SECTIONID FROM SITEOPTSECTIONS WHERE SITEID = '" + lstrSiteID + "'");
                    else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                        lstrSelectQuery.Append("SELECT SUBSTRING((SELECT ',' + CAST(SECTIONID AS nvarchar)  FROM SITEOPTSECTIONS WHERE SITEID = '" + lstrSiteID + "' FOR XML PATH('')),2,200000) AS SECTIONID");
                    lstrOptionalSectionsID = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery.ToString()));
                    lstrOptionalSectionsID = lstrOptionalSectionsID.Trim().TrimEnd(',');

                    lstrSelectQuery.Length = 0;
                    lstrSelectQuery.Append("SELECT COUNT(*) FROM CRFDATA WHERE SITEID = '" + lstrSiteID + "'");
                    lintSubjectFlagCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSelectQuery.ToString()));

                    if (lintSubjectFlagCount > 0)
                    {
                        dtblSites.Rows[lintUserLoop]["SUBJECTFLAG"] = "Y";
                    }
                    else
                    {
                        dtblSites.Rows[lintUserLoop]["SUBJECTFLAG"] = "N";
                    }

                    dtblSites.Rows[lintUserLoop]["SECTIONNAME"] = lstrOptionalSections;
                    dtblSites.Rows[lintUserLoop]["SECTIONID"] = lstrOptionalSectionsID;
                }
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
        }

        #endregion GetSiteOptionalSections

        #region GetGlobalSiteList
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalSiteList
        Description : This method used to get all the sites for the respective client
        Author : PRAKASH NATARAJAN
        Arguments : pstrLoginID, pstrActualWhere, pstrSortExpression, pstrClientID, pintStartNum, pintEndNum, ref intTotalCount
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public DataTable GetGlobalSiteList(string pstrLoginID, string pstrTrialID, string pstrActualWhere, string pstrSortExpression, string pstrClientID, int pintStartNum, int pintEndNum, ref int intTotalCount)
        {
            StringBuilder lstrSQL = new StringBuilder();
            DataTable ldtblSiteList = null;
            DataTable ldtblTrialType = null;
            string lstrSiteIds = string.Empty;
            string lstrSiteAccess = string.Empty;
            string lstrSiteType = string.Empty;
            string lstrExcludedSite = string.Empty;
            string lstrExcludedSiteIds = string.Empty;
            try
            {
                lstrSQL.Length = 0;
                DBHelper objDBHelper = new DBHelper();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL.Append("SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "' AND SITE.CLIENTID = '" + pstrClientID + "'");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL.Append("SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "' AND SITE.CLIENTID = '" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol");
                lstrSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL.ToString()));
                lstrSiteAccess = lstrSiteAccess.Trim().TrimEnd(',');
                lstrSiteIds = lstrSiteAccess;

                lstrSQL.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL.Append("SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'E' AND LOGINID = '" + pstrLoginID + "' AND SITE.CLIENTID = '" + pstrClientID + "'");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL.Append("SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'E' AND LOGINID = '" + pstrLoginID + "' AND SITE.CLIENTID = '" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol");
                lstrExcludedSite = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL.ToString()));
                lstrExcludedSite = lstrExcludedSite.Trim().TrimEnd(',');
                lstrExcludedSiteIds = lstrExcludedSite;

                if (pstrTrialID != string.Empty)
                {
                    lstrSQL.Length = 0;
                    lstrSQL.Append("SELECT KEYNAME,KEYVALUE FROM CTTRIALTERMS WHERE KEYNAME IN('TRIALEDC','TRIALPAPER') AND TRIALID=" + pstrTrialID + "");
                    ldtblTrialType = objDBHelper.FillDataTable(lstrSQL.ToString());
                    if (Convert.ToString(ldtblTrialType.Rows[0]["KEYVALUE"]) == "No")
                        lstrSiteType = "E";
                    else if (Convert.ToString(ldtblTrialType.Rows[1]["KEYVALUE"]) == "No")
                        lstrSiteType = "P";
                }

                lstrSQL.Length = 0;
                lstrSQL.Append("SELECT COUNT(*) FROM SITE WHERE STATUS <>'Y' AND DELETED <>'Y' AND SITE.CLIENTID = '" + pstrClientID + "'");
                if (pstrActualWhere.Length > 0)
                    lstrSQL.Append(" " + pstrActualWhere);
                if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                    lstrSQL.Append(" AND SITEID IN(" + lstrSiteIds + ")");
                if (lstrExcludedSiteIds != string.Empty)
                    lstrSQL.Append(" AND SITEID NOT IN(" + lstrExcludedSiteIds + ") ");
                if (lstrSiteType != string.Empty)
                    lstrSQL.Append("AND SITETYPE <> '" + lstrSiteType + "'");
                intTotalCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL.ToString()));

                

                lstrSQL.Length = 0;
                if (pstrSortExpression != "SITEIDENTIFIER ASC" || pstrSortExpression != "SITEIDENTIFIER DESC")
                {
                    lstrSQL.Append(" SELECT SITEID,SITEIDENTIFIER,STATUS,SITENAME,CPNAME,SITEPHONE,SITETYPE,RANK FROM ");
                    lstrSQL.Append(" (SELECT SITEID,SITEIDENTIFIER,RTRIM(STATUS) AS STATUS,SITENAME,CPNAME,SITEPHONE,SITETYPE,ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + " ) AS RANK FROM ");
                    lstrSQL.Append(" (SELECT A.SITEID, A.SITEIDENTIFIER, CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN' WHEN 'E' THEN 'ENROLLMENT CLOSED ' WHEN 'C' THEN 'SITE CLOSED' END AS STATUS, ");
                    lstrSQL.Append(" A.SITENAME, A.CPNAME,A.SITEPHONE, CASE  A.SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE FROM SITEVIEW A,CTUSER B ");
                    lstrSQL.Append(" WHERE A.CLIENTID=B.CLIENTID AND A.DELETED <>'Y'AND A.CLIENTID= '" + pstrClientID + "'");
                    if (lstrSiteType != string.Empty)
                        lstrSQL.Append("AND SITETYPE <> '" + lstrSiteType + "'");
                     lstrSQL.Append("AND B.LOGINID  = '" + pstrLoginID + "' AND B.ISACTIVE = 1)A WHERE A.STATUS <>'Y' ");
                     if (pstrActualWhere.Length > 0)
                         lstrSQL.Append(" " + pstrActualWhere);
                     if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                         lstrSQL.Append(" AND A.SITEID IN(" + lstrSiteIds + ") ");
                     if (lstrExcludedSiteIds != string.Empty)
                         lstrSQL.Append(" AND A.SITEID NOT IN(" + lstrExcludedSiteIds + ") ");
                     lstrSQL.Append("  ) B WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum + " Order By Rank ASC");
                
                }
                else
                {
                    lstrSQL.Append(" SELECT SITEID,SITEIDENTIFIER,RTRIM(STATUS) AS STATUS,SITENAME,CPNAME,SITEPHONE,CASE SITETYPE WHEN 'E' THEN 'EDC' WHEN 'P' THEN 'PAPER' END AS SITETYPE,RANK FROM  ( ");
                    lstrSQL.Append(" SELECT A.SITEID, A.SITEIDENTIFIER, CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN' WHEN 'E' THEN 'ENROLLMENT CLOSED '");
                    lstrSQL.Append(" WHEN 'C' THEN 'SITE CLOSED' END AS STATUS,A.SITENAME, A.CPNAME,A.SITEPHONE,");
                    lstrSQL.Append(" A.SITETYPE, ROWNUM AS RANK FROM SITEVIEW A,CTUSER B ");
                    lstrSQL.Append(" WHERE A.CLIENTID=B.CLIENTID AND A.STATUS <>'Y' AND A.DELETED <>'Y' AND A.CLIENTID= '" + pstrClientID + "'");
                    if (lstrSiteType != string.Empty)
                        lstrSQL.Append("AND SITETYPE <> '" + lstrSiteType + "'");
                    lstrSQL.Append("AND B.LOGINID  = '" + pstrLoginID + "' AND B.ISACTIVE = 1"); 
                    if (pstrActualWhere.Length > 0)                  
                        lstrSQL.Append(" " + pstrActualWhere);                   
                    if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)                  
                        lstrSQL.Append(" AND A.SITEID IN(" + lstrSiteIds + ") ");
                    if (lstrExcludedSiteIds != string.Empty)
                        lstrSQL.Append(" AND A.SITEID NOT IN(" + lstrExcludedSiteIds + ") ");
                    lstrSQL.Append("  ) SITETABLE  WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum + " Order By Rank ");
                    lstrSQL.Append(pstrSortExpression.Replace("SITEIDENTIFIER ", ""));

                }
                ldtblSiteList = new DataTable();
                ldtblSiteList = objDBHelper.FillDataTable(lstrSQL.ToString(), "SiteList");
                return ldtblSiteList;
            }
            catch (Exception ExGetSiteList)
            {
                AccLogHandler.LogException(pstrClientID, ExGetSiteList);
            }
            return new DataTable();
        }
        #endregion GetGlobalSiteList

        #region UpdateTrialsSite
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateTrialsSite
        Description : This method used to update the trials sites
        Author : PRAKASH NATARAJAN
        Arguments :pstrSiteId, pstrSiteName, pstrSiteIdentifier, pstrSiteType
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void UpdateTrialsSite(string pstrSiteId, string pstrSiteName, string pstrSiteIdentifier, string pstrSiteType,string pstrClientID)
        {
            DBHelper objDBHelper = null;
            DBHelper objDBHelperTrial = null;
            string lpstrTrialName = string.Empty;
            IDbConnection ldconUpdateSite = null;
            string lstrQuery = string.Empty;
            try
            {
                objDBHelper = new DBHelper();
                lstrQuery = "SELECT CTTRIALS.TRIALID,TRIALNAME FROM CTTRIALS INNER JOIN CTTRIALSITES ON CTTRIALS.TRIALID =CTTRIALSITES.TRIALID ";
                lstrQuery = lstrQuery + "WHERE STATUS='P' AND CTTRIALSITES.SITEID= " + pstrSiteId + " AND CTTRIALS.CLIENTID = " + pstrClientID + " AND CTTRIALS.TRIALID <> 0 ORDER BY TRIALNAME";
                DataTable dtblTrials = objDBHelper.FillDataTable(lstrQuery);
                if (dtblTrials.Rows.Count > 0)
                {
                    for (int i = 0; i < dtblTrials.Rows.Count; i++)
                    {
                        lpstrTrialName = Convert.ToString(dtblTrials.Rows[i]["TRIALNAME"]);
                        objDBHelperTrial = new DBHelper(lpstrTrialName);
                        ldconUpdateSite = objDBHelperTrial.GetConnObject();
                        lstrQuery = "UPDATE SITE SET SITENAME='" + pstrSiteName + "',SITEIDENTIFIER='" + pstrSiteIdentifier + "',SITETYPE='" + pstrSiteType + "' WHERE SITEID=" + pstrSiteId + "";
                        int lintResult = objDBHelperTrial.ExecuteNonQuery(lstrQuery);
                        ldconUpdateSite.Close();
                    }
                }
            }
            catch (Exception ExUpdateTrialsSite)
            {
                AccLogHandler.LogException(lpstrTrialName, ExUpdateTrialsSite);
            }
        }
        #endregion UpdateTrialsSite

        #region GetGlobalSites
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalSites
        Description : This method used to get the Site List
        Author : PRAKASH NATARAJAN
        Arguments :pstrLoginID,pstrClientID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetGlobalSites(string pstrLoginID, string pstrClientID)
        {
            StringBuilder lstrSQL = new StringBuilder();
            DataTable ldtblAllSites = null;
            string lstrSiteIds = string.Empty;
            string lstrSiteAccess = string.Empty;
            try
            {
                lstrSQL.Length = 0;
                DBHelper objDBHelper = new DBHelper();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL.Append("SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "' AND SITE.CLIENTID = '" + pstrClientID + "'");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL.Append("SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "' AND SITE.CLIENTID = '" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol");
                lstrSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL.ToString()));
                lstrSiteAccess = lstrSiteAccess.Trim().TrimEnd(',');
                lstrSiteIds = lstrSiteAccess;

                lstrSQL.Length = 0;
                lstrSQL.Append("SELECT A.SITEID, A.SITEIDENTIFIER, A.SITETYPE FROM SITEVIEW A, CTUSER B ");
                if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                {
                    lstrSQL.Append(" ,CTUSERSITE CT");
                }
                lstrSQL.Append(" WHERE A.CLIENTID=B.CLIENTID AND A.STATUS <>'Y' AND B.LOGINID='" + pstrLoginID + "' AND B.ISACTIVE = 1 AND B.CLIENTID= " + pstrClientID + "");
                if (lstrSiteIds != "-10000" && lstrSiteIds != string.Empty)
                {
                    lstrSQL.Append(" AND A.SITEID IN(" + lstrSiteIds + ")");
                    lstrSQL.Append(" AND A.SITEID=CT.SITEID AND B.LOGINID=CT.LOGINID");
                }
                ldtblAllSites = new DataTable();
                ldtblAllSites = objDBHelper.FillDataTable(lstrSQL.ToString());
                return ldtblAllSites;
            }
            catch (Exception ExAllSites)
            {
                AccLogHandler.LogException("CTMSADMIN", ExAllSites);
            }
            return new DataTable();
        }
        #endregion GetGlobalSites

        #region GetSiteInformation
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSiteInformation
        Description : This method used to get the Site Information
        Author : PRAKASH NATARAJAN
        Arguments :pstrSiteID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public DataTable GetSiteInformation(string pstrSiteID)
        {
            DBHelper objDBHelper = null;
            DataTable ldtblSites = null;
            StringBuilder lstrSQL = new StringBuilder();
            try
            {
                lstrSQL.Length = 0;
                lstrSQL.Append("SELECT SITEID ,SITENAME ,SITECITY ,SITESTATE,SITECOUNTRY,SITEZIPCODE,SITEPHONE,SITEFAXNO,");
                lstrSQL.Append(" CPFIRSTNAME,CPLASTNAME,CPOTHERPHONE,CPWORKPHONE,CPMOBILE ,CPFAXNO,CPEMAIL,SITETRIALEXP,STATUS,");
                lstrSQL.Append("SITEIDENTIFIER,SITEOTHERPHONE,CPTITLE,SITETYPE,SITEADDRESS1,SITEADDRESS2 ");
                lstrSQL.Append("FROM SITE WHERE SITEID ='" + pstrSiteID + "'");
                objDBHelper = new DBHelper();               
                ldtblSites = objDBHelper.FillDataTable(lstrSQL.ToString());
                return ldtblSites;
            }
            catch (Exception ExGetSiteInfo)
            {
                AccLogHandler.LogException("CTMSADMIN", ExGetSiteInfo);

            }
            return new DataTable();
        }
        #endregion GetSiteInformation

        #region GetOptionalSectionList
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetOptionalSectionList
        Description : This method used to get the optionalSection List
        Author : PRAKASH NATARAJAN
        Arguments :pstrSiteID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetOptionalSectionList(string pstrTrialName, string pstrAdditionalWhere, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DBHelper objDBHelper = null;
            StringBuilder lstrQuery = new StringBuilder();
            DataTable ldtblOptionalSections = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT COUNT(*) FROM ALLSECTIONLIST WHERE OPTIONAL='1'");
                if (Convert.ToInt32(pstrAdditionalWhere.Length) > 0)
                {
                    lstrQuery.Append("" + pstrAdditionalWhere + "");
                }
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));

                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT SECTIONID,SECTIONNAME,SECTIONLABEL,RANK FROM (SELECT SECTIONID,SECTIONNAME,SECTIONLABEL,ROW_NUMBER() OVER(ORDER BY SECTIONID ASC) AS RANK FROM ALLSECTIONLIST WHERE OPTIONAL='1'");
                if (Convert.ToInt32(pstrAdditionalWhere.Length) > 0)
                {
                    lstrQuery.Append("" + pstrAdditionalWhere + "");
                }
                lstrQuery.Append(" )OPTIONAL");
                lstrQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                lstrQuery.Append(" ORDER BY RANK ASC ");
                ldtblOptionalSections = new DataTable();
                ldtblOptionalSections = objDBHelper.FillDataTable(lstrQuery.ToString());
                return ldtblOptionalSections;
            }
            catch (Exception ExGetOptionalSectionList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetOptionalSectionList);
            }
            finally
            {
            }
            return new DataTable();
        }

        #endregion GetOptionalSectionList
    }
}
