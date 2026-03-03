/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : SiteTreeName.cs
Type : User Interface 
Description : Thsi page is a Helper class for treeview of site/investigator
Author : R.SaravanaPerumal 
Copyright : Trianz
Current Version : 0.00
Created on : 07-Feb-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;
using System.Collections;

namespace Acceliant.Documents
{
    public class SiteTreeNameHelper
    {
        public string strTrialName = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";


        /*
         -----------------------------------------------------------------------------
         Function Name : GetSiteList 
         Description   : Gets the site list
         Author        : R.SaravanaPerumal
         Arguments     : pstrTrialName
         Returns       : DataTable
         -----------------------------------------------------------------------------
         */
        public DataTable GetSiteList(string pstrTrialName, string pstrLoginId, string pstrRoleID, string pstrSiteList, string pstrWhereCondition, string pstrINVFlag)
        {
            string strCountQuery = string.Empty;
            string strQuery = string.Empty;
            DataTable dtblSiteList = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
            try
            {
                if (pstrRoleID == "All")
                {
                    strQuery = "SELECT A.SITENAME,A.SITEID,A.STATUS,A.SITEIDENTIFIER,A.INVNAME FROM SITEVIEW A, CTUSER B WHERE A.STATUS<>'Y' AND B.LOGINID='" + pstrLoginId + "' AND B.ISACTIVE = 1";
                    if (pstrINVFlag == "INVNAME")
                        strQuery += " AND A.INVNAME <>'NULL' ";
                   if (pstrSiteList != string.Empty)
                        strQuery += pstrSiteList + " ";
                   if (pstrWhereCondition != string.Empty)
                       strQuery += pstrWhereCondition; 
                }
                else
                {
                    strQuery = "SELECT SITEID,SITEIDENTIFIER,RTRIM(STATUS) AS STATUS,INVNAME,SITENAME,SITECRFVERSION,RANK FROM (SELECT A.SITEID, A.SITEIDENTIFIER, CASE A.STATUS WHEN 'A' THEN 'ACTIVE' WHEN 'O' THEN 'OPEN' WHEN 'E' THEN 'ENROLLMENT CLOSED' WHEN 'C' THEN 'SITE CLOSED' END AS STATUS,A.INVNAME,A.SITENAME,CASE WHEN A.SITECRFVERSION IS NULL THEN 0 ELSE A.SITECRFVERSION END AS SITECRFVERSION, ROW_NUMBER() OVER(ORDER BY SITEIDENTIFIER ASC) AS RANK FROM SITEVIEW A,CTUSER B WHERE A.STATUS <>'Y' AND B.LOGINID  = '" + pstrLoginId + "' AND B.ISACTIVE = 1";
                    if (pstrINVFlag == "INVNAME")
                        strQuery += " AND A.INVNAME <>'NULL' ";
                    if (pstrSiteList != string.Empty)
                        strQuery += pstrSiteList + " ";
                    if (pstrWhereCondition != string.Empty)
                        strQuery += pstrWhereCondition;
                    strQuery += ") A";
                }
                dtblSiteList = objDBHelper.FillDataTable(strQuery);
                return dtblSiteList;
            }
            catch (Exception exSiteList)
            {
                AccLogHandler.LogException(pstrTrialName, exSiteList);
                return null;
            }
            finally
            {
                objDBHelper = null;
                dtblSiteList.Dispose();
            }
        }

        /*
         -----------------------------------------------------------------------------
         Function Name : GetGlobalCheckList 
         Description   : Gets the list of default Global Checklist
         Author        : R.SaravanaPerumal
         Arguments     : pstrTrialName
         Returns       : DataTable
         -----------------------------------------------------------------------------
         */
        public DataTable GetGlobalCheckList(string pstrTrialName, string pstrSiteID)
        {
            string strCountQuery = string.Empty;
            string strQuery = string.Empty;
            DataTable dtblGCheckList = null;
            DBHelper objDBHelper = null;
            try
            {
                dtblGCheckList = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
                if(pstrSiteID == "G")
                    strQuery = "SELECT CHECKLISTID,NAME FROM GLOBALCHECKLIST WHERE DELETED='N'";
                else
                    strQuery = "SELECT CHECKLISTID,NAME FROM SITECHECKLIST WHERE SITEID = "+ pstrSiteID + " AND DELETED='N'";


                dtblGCheckList = objDBHelper.FillDataTable(strQuery);
                return dtblGCheckList;

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
                return null;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblGCheckList != null)
                {
                    dtblGCheckList.Dispose();
                }
            }
        }

        /*
        -----------------------------------------------------------------------------
        Function Name : GetFolders 
        Description   : Gets the list of folders for a parent folder
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName,pstrLoginId,pstrRoleID,strStatus
        Returns       : DataTable
        -----------------------------------------------------------------------------
        */
        public DataTable GetFoldersForSite(string pstrTrialName, string pstrLoginId, string pstrSiteID, string pstrWhereCondition)
        {
            string strCountQuery = string.Empty;
            string strQuery = string.Empty;
            int intFolderID = 0;
            DataTable dtblFolderList = null;
            DBHelper objDBHelper = null;
            try
            {
                dtblFolderList = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = "SELECT NVL(FOLDERID,0) AS FOLDERID FROM FOLDER WHERE SITEID = " + pstrSiteID + " AND FOLDERID = PARENTFOLDERID AND DELETED = 'N'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = "SELECT ISNULL(FOLDERID,0) AS FOLDERID FROM FOLDER WHERE SITEID = " + pstrSiteID + " AND FOLDERID = PARENTFOLDERID AND DELETED = 'N'";

                intFolderID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                if (intFolderID != 0)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strQuery = "SELECT FOLDERID,PARENTFOLDERID,HEIGHT,CREATEDTIME,CREATORNAME,LASTMODIFIED,NAME,SITEID,DELETED,CHECKSTATE,FILENAME,";
                        strQuery += " DATEDELETED,DOCID,LATESTVER,DATEOUT,DATEIN,UPLOADEDBY,INITIALUPLOADED,COMMENTS,DATEUPLOADED, DISPTYPE FROM";
                        strQuery += " (SELECT FOLDERID,PARENTFOLDERID,HEIGHT,CREATEDTIME,CREATORNAME,LASTMODIFIED,NAME,SITEID,DELETED,";
                        strQuery += " ' ' AS CHECKSTATE, ' ' AS FILENAME, ' ' AS DATEDELETED, 0 AS DOCID, 0 AS LATESTVER, ' ' AS DATEOUT, ' ' AS DATEIN,";
                        strQuery += " ' ' AS UPLOADEDBY, ' ' AS INITIALUPLOADED,' ' AS COMMENTS, CREATEDTIME AS DATEUPLOADED, 'F' AS DISPTYPE FROM FOLDER WHERE PARENTFOLDERID = " + intFolderID + "  AND FOLDERID <> " + intFolderID + "  AND DELETED = 'N'";
                        strQuery += " UNION ALL";
                        strQuery += " SELECT D.FOLDERID AS FOLDERID,0 AS PARENTFOLDERID, 0 AS HEIGHT,sysdate AS CREATEDTIME,' ' AS CREATORNAME,";
                        strQuery += " sysdate AS LASTMODIFIED, D.NAME, 0 AS SITEID, D.DELETED, DECODE(C.CHECKSTATE,NULL,'I','O')  AS CHECKSTATE, ";
                        strQuery += " GETLATESTFILENAME(D.DOCID) AS FILENAME, TO_CHAR(D.DATEDELETED,'mm/dd/yyyy hh24:mi:ss') AS DATEDELETED,";
                        strQuery += " D.DOCID,GETLATESTVERID(D.DOCID) LATESTVER, TO_CHAR(C.DATEOUT,'mm/dd/yyyy hh24:mi:ss') as DATEOUT,";
                        strQuery += " TO_CHAR(C.DATEIN,'mm/dd/yyyy hh24:mi:ss') AS DATEIN,C.UPLOADEDBY, D.UPLOADEDBY AS INITIALUPLOADED,D.VERSIONCOMMENTS AS COMMENTS,D.DATEUPLOADED, 'D' AS DISPTYPE ";
                        strQuery += " FROM DOCUMENTVERSION D, DOCCHECKOUT C WHERE D.DOCID=C.DOCID(+) AND D.PARENTDOCID = D.DOCID AND D.FOLDERID= " + intFolderID;
                        strQuery += " AND D.DELETED != 'M' AND D.DELETED != 'Y' ) A ";
                        if (pstrWhereCondition != string.Empty)
                            strQuery += pstrWhereCondition;
                        strQuery += " ORDER BY DISPTYPE DESC, NAME ASC";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strQuery = "SELECT FOLDERID,PARENTFOLDERID,HEIGHT,CREATEDTIME,CREATORNAME,LASTMODIFIED,NAME,SITEID,DELETED,CHECKSTATE,FILENAME,DATEDELETED,DOCID,LATESTVER,DATEOUT,DATEIN,UPLOADEDBY, INITIALUPLOADED,COMMENTS,DATEUPLOADED, DISPTYPE ";
                        strQuery += " FROM (SELECT FOLDERID,PARENTFOLDERID,HEIGHT,CREATEDTIME,CREATORNAME,LASTMODIFIED,NAME,SITEID,DELETED,' ' AS CHECKSTATE,' ' AS FILENAME,' ' AS DATEDELETED,0 AS DOCID,0 AS LATESTVER,' ' AS DATEOUT,' ' AS DATEIN, ";
                        strQuery += " ' ' AS UPLOADEDBY, ' ' AS INITIALUPLOADED,' ' AS COMMENTS, CREATEDTIME AS DATEUPLOADED, 'F' AS DISPTYPE FROM FOLDER WHERE PARENTFOLDERID = " + intFolderID + " AND FOLDERID <> " + intFolderID + " AND DELETED = 'N' ";
                        strQuery += " UNION ALL";
                        strQuery += " SELECT  D.FOLDERID AS FOLDERID, 0 AS PARENTFOLDERID,0 AS HEIGHT, GETDATE() AS CREATEDTIME, ' ' AS CREATORNAME, GETDATE() AS LASTMODIFIED, D.NAME, 0 AS SITEID, ";
                        strQuery += " D.DELETED, CASE  WHEN C.CHECKSTATE IS NULL THEN 'I'  ELSE 'O' END AS CHECKSTATE, DBO.GETLATESTFILENAME(D.DOCID) AS FILENAME, ";
                        strQuery += " CONVERT(VARCHAR(23), D.DATEDELETED, 101) + ' ' + CONVERT(VARCHAR, D.DATEDELETED, 108) AS DATEDELETED,";
                        strQuery += " D.DOCID,DBO.GETLATESTVERID(D.DOCID) LATESTVER,CONVERT(VARCHAR(23), C.DATEOUT, 101) + ' ' + CONVERT(VARCHAR, C.DATEOUT, 108) AS DATEOUT, ";
                        strQuery += " CONVERT(VARCHAR(23), C.DATEIN, 101) + ' ' + CONVERT(VARCHAR, C.DATEIN, 108) AS DATEIN,C.UPLOADEDBY, D.UPLOADEDBY AS INITIALUPLOADED,D.VERSIONCOMMENTS AS COMMENTS,D.DATEUPLOADED, 'D' AS DISPTYPE ";
                        strQuery += " FROM  DOCUMENTVERSION D  LEFT OUTER JOIN  DOCCHECKOUT C  ON  D.DOCID  = C.DOCID  WHERE	 D.PARENTDOCID  = D.DOCID ";
                        strQuery += " AND D.FOLDERID  = " +intFolderID+ " AND	D.DELETED  != 'M' AND	D.DELETED  != 'Y' ) A ";
                        if (pstrWhereCondition != string.Empty)
                            strQuery += pstrWhereCondition;
                        strQuery += " ORDER BY DISPTYPE DESC, NAME ASC";
                    }
                  dtblFolderList = objDBHelper.FillDataTable(strQuery);
                }
                return dtblFolderList;
            }
            catch (Exception exFolderList)
            {
                AccLogHandler.LogException(pstrTrialName, exFolderList);
                return null;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblFolderList != null)
                {
                    dtblFolderList.Dispose();
                }
        
            }
        }
    }
}