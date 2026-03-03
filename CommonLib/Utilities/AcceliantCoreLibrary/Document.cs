/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Document Module DMS
File Name : Document.cs
Type : Middle Layer Object Common methods
Description : 
Author : Trianz
Copyright : Trianz
Current Version : 1.0
Created on : 11-FEB-2013
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         11-Feb-2013     Trianz          Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;
using System.Xml;
using System.IO;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using System.Text;
using Acceliant.GlobalizationHandler;
using System.Collections;

namespace Acceliant.CoreLibrary
{
    public class Document
    {
        public string strTrialName = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        /*
         -----------------------------------------------------------------------------
         Function Name : GetFolders 
         Description   : Gets the list of folders for a parent folder
         Author        : R.SaravanaPerumal
         Arguments     : 
         Returns       : DataTable
         -----------------------------------------------------------------------------
         */
        public DataTable GetFolders(string pstrTrialName, string pstrLoginId, string pstrFolderId, string pstrWhereCondition,string pstrFilterText, string pstrFrom)
        {
            string strCountQuery = string.Empty;
            string strQuery = string.Empty;
            DataTable dtblFolderList = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                if (pstrFolderId == "" || pstrFolderId == null)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        if (pstrFrom == "F")
                        {
                            strQuery = "SELECT FOLDERID, NAME, HEIGHT, CHECKSTATE,SITEID, FILENAME, DELETED, DATEDELETED, DOCID, LATESTVER, DATEOUT, DATEIN, UPLOADEDBY,INITIALUPLOADED,COMMENTS,DATEUPLOADED, DISPTYPE ";
                            strQuery += " FROM(SELECT DISTINCT F.FOLDERID,F.NAME,F.HEIGHT,C.CHECKSTATE, '' as FILENAME, ' ' AS DELETED, ' ' as DATEDELETED, 0 as DOCID,  ";
                            strQuery += " 0 as LATESTVER, ' ' as DATEOUT, ' ' as DATEIN, ' ' as UPLOADEDBY,' ' AS INITIALUPLOADED,' ' AS COMMENTS, CREATEDTIME AS DATEUPLOADED, 'F' AS DISPTYPE  ";
                            strQuery += " FROM FOLDER F, DOCCHECKOUT C WHERE F.FOLDERID = C.FOLDERID(+) AND";
                            strQuery += " F.SITEID IS NULL AND F.DELETED ='N' AND F.PARENTFOLDERID <> F.FOLDERID AND F.PARENTFOLDERID = 0";
                            strQuery += " UNION ALL";
                            strQuery += " SELECT D.FOLDERID AS FOLDERID, D.NAME, 0 AS HEIGHT,  DECODE(C.CHECKSTATE,NULL,'I','O')  AS CHECKSTATE, ";
                            strQuery += " GETLATESTFILENAME(D.DOCID) AS FILENAME,D.DELETED,TO_CHAR(D.DATEDELETED,'mm/dd/yyyy hh24:mi:ss') AS DATEDELETED,";
                            strQuery += " D.DOCID,GETLATESTVERID(D.DOCID) LATESTVER, TO_CHAR(C.DATEOUT,'mm/dd/yyyy hh24:mi:ss') as DATEOUT,";
                            strQuery += " TO_CHAR(C.DATEIN,'mm/dd/yyyy hh24:mi:ss') as DATEIN,C.UPLOADEDBY,D.UPLOADEDBY AS INITIALUPLOADED,D.VERSIONCOMMENTS AS COMMENTS,D.DATEUPLOADED,'D' AS DISPTYPE ";
                            strQuery += " FROM DOCUMENTVERSION D, DOCCHECKOUT C WHERE D.DOCID=C.DOCID(+) AND";
                            strQuery += " D.PARENTDOCID = D.DOCID AND D.FOLDERID= 0 AND D.DELETED != 'M' AND D.DELETED != 'Y' ";
                            strQuery += " ) A ORDER BY DISPTYPE DESC, NAME ASC";
                        }
                        else
                        {
                            strQuery = "SELECT DISTINCT F.FOLDERID,F.SITEID,F.NAME,F.HEIGHT,C.CHECKSTATE FROM FOLDER F, DOCCHECKOUT C WHERE F.FOLDERID = C.FOLDERID(+) AND";
                            strQuery += " F.SITEID IS NULL AND F.DELETED ='N' AND F.PARENTFOLDERID <> F.FOLDERID AND F.PARENTFOLDERID = 0 ";
                            if (pstrWhereCondition != string.Empty)
                                strQuery += pstrWhereCondition;
                            strQuery += "ORDER BY F.NAME";
                        }
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        if (pstrFrom == "F")
                        {
                            strQuery = "SELECT FOLDERID, NAME, HEIGHT, CHECKSTATE,SITEID, FILENAME, DELETED, DATEDELETED, DOCID, LATESTVER, DATEOUT, DATEIN, UPLOADEDBY,INITIALUPLOADED,COMMENTS,DATEUPLOADED,DISPTYPE ";
                            strQuery += " FROM(SELECT DISTINCT F.FOLDERID,F.NAME,F.HEIGHT,C.CHECKSTATE, '' as FILENAME, ' ' AS DELETED, ' ' as DATEDELETED, 0 as DOCID, ";
                            strQuery += "  0 as LATESTVER, ' ' as DATEOUT, ' ' as DATEIN, ' ' as UPLOADEDBY,' ' AS INITIALUPLOADED,' ' AS COMMENTS, CREATEDTIME AS DATEUPLOADED, 'F' AS DISPTYPE ";
                            strQuery += " FROM FOLDER F LEFT OUTER JOIN DOCCHECKOUT C ON F.FOLDERID = C.FOLDERID AND ";
                            strQuery += " F.SITEID IS NULL AND F.DELETED ='N' AND F.PARENTFOLDERID <> F.FOLDERID AND F.PARENTFOLDERID = 0 ";
                            strQuery += " UNION ALL";
                            strQuery += " SELECT D.FOLDERID AS FOLDERID, D.NAME, 0 AS HEIGHT,  CASE ISNULL(C.CHECKSTATE,'N') WHEN 'N' THEN 'I' ELSE 'O' END   AS CHECKSTATE,  ";
                            strQuery += " dbo.GETLATESTFILENAME(D.DOCID) AS FILENAME,D.DELETED,CONVERT(varchar(30),D.DATEDELETED,121) AS DATEDELETED, ";
                            strQuery += " D.DOCID,dbo.GETLATESTVERID(D.DOCID) LATESTVER, CONVERT(VARCHAR(30),C.DATEOUT,121) as DATEOUT,";
                            strQuery += " CONVERT(VARCHAR(30),C.DATEIN,121) as DATEIN,C.UPLOADEDBY,D.UPLOADEDBY AS INITIALUPLOADED,D.VERSIONCOMMENTS AS COMMENTS,D.DATEUPLOADED,'D' AS DISPTYPE  ";
                            strQuery += " FROM DOCUMENTVERSION D LEFT OUTER JOIN DOCCHECKOUT C ON D.DOCID=C.DOCID  AND";
                            strQuery += " D.PARENTDOCID = D.DOCID AND D.FOLDERID= 0 AND D.DELETED != 'M' AND D.DELETED != 'Y'  ";
                            strQuery += " ) A ORDER BY DISPTYPE DESC, NAME ASC";
                        }
                        else
                        {
                            strQuery = "SELECT DISTINCT F.FOLDERID,F.SITEID,F.NAME,F.HEIGHT,C.CHECKSTATE FROM  FOLDER F  LEFT OUTER JOIN  DOCCHECKOUT C  ON  F.FOLDERID  = C.FOLDERID ";
                            strQuery += " WHERE	 F.SITEID  IS NULL AND	F.DELETED  = 'N' AND F.PARENTFOLDERID  <> F.FOLDERID AND F.PARENTFOLDERID  = 0 ";
                            if (pstrWhereCondition != string.Empty)
                                strQuery += pstrWhereCondition;
                            strQuery += "ORDER BY F.NAME";
                        }
                    }
                }
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strQuery = "SELECT FOLDERID, NAME, HEIGHT, CHECKSTATE,SITEID, FILENAME, DELETED, DATEDELETED, DOCID, LATESTVER, DATEOUT, DATEIN, UPLOADEDBY,INITIALUPLOADED,COMMENTS,DATEUPLOADED,DISPTYPE ";
                        strQuery += " FROM( SELECT F.FOLDERID,F.PARENTFOLDERID,F.HEIGHT,F.CREATEDTIME,F.CREATORNAME,F.LASTMODIFIED,F.NAME,F.SITEID,F.DELETED,";
                        strQuery += " ' ' AS CHECKSTATE, ' ' AS FILENAME, ' ' AS DATEDELETED, 0 AS DOCID, 0 AS LATESTVER, ' ' AS DATEOUT, ' ' AS DATEIN,";
                        strQuery += " ' ' AS UPLOADEDBY,' ' AS INITIALUPLOADED,' ' AS COMMENTS, CREATEDTIME AS DATEUPLOADED, 'F' AS DISPTYPE FROM FOLDER F WHERE PARENTFOLDERID = " + pstrFolderId + " AND FOLDERID <> " + pstrFolderId + " AND DELETED = 'N' ";
                        if (pstrWhereCondition != string.Empty)
                            strQuery += pstrWhereCondition;
                        strQuery += " UNION ALL";
                        strQuery += " SELECT D.FOLDERID AS FOLDERID,0 AS PARENTFOLDERID, 0 AS HEIGHT,' ' AS CREATEDTIME,' ' AS CREATORNAME,";
                        strQuery += " ' ' AS LASTMODIFIED, D.NAME, 0 AS SITEID, D.DELETED, DECODE(C.CHECKSTATE,NULL,'I','O')  AS CHECKSTATE, ";
                        strQuery += " GETLATESTFILENAME(D.DOCID) AS FILENAME, TO_CHAR(D.DATEDELETED,'mm/dd/yyyy hh24:mi:ss') AS DATEDELETED,";
                        strQuery += " D.DOCID,GETLATESTVERID(D.DOCID) LATESTVER, TO_CHAR(C.DATEOUT,'mm/dd/yyyy hh24:mi:ss') as DATEOUT,";
                        strQuery += " TO_CHAR(C.DATEIN,'mm/dd/yyyy hh24:mi:ss') as DATEIN,C.UPLOADEDBY,D.UPLOADEDBY AS INITIALUPLOADED,D.VERSIONCOMMENTS AS COMMENTS,D.DATEUPLOADED,'D' AS DISPTYPE ";
                        strQuery += " FROM DOCUMENTVERSION D, DOCCHECKOUT C WHERE D.DOCID=C.DOCID(+) AND D.PARENTDOCID = D.DOCID AND D.FOLDERID= " + pstrFolderId;
                        if (pstrWhereCondition != string.Empty)
                            strQuery += " AND UPPER(D.NAME) LIKE UPPER('" + pstrFilterText.Trim().Replace('*', '%') + "')";
                        strQuery += " AND D.DELETED != 'M' AND D.DELETED != 'Y' ) A ORDER BY DISPTYPE DESC, NAME ASC";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strQuery = "SELECT FOLDERID, NAME, HEIGHT, CHECKSTATE,SITEID, FILENAME, DELETED, DATEDELETED, DOCID, LATESTVER, DATEOUT, DATEIN, UPLOADEDBY,INITIALUPLOADED,COMMENTS,DATEUPLOADED,DISPTYPE ";
                        strQuery += " FROM( SELECT F.FOLDERID,F.PARENTFOLDERID,F.HEIGHT,F.CREATEDTIME,F.CREATORNAME,F.LASTMODIFIED,F.NAME,F.SITEID,F.DELETED,";
                        strQuery += " ' ' AS CHECKSTATE, ' ' AS FILENAME, ' ' AS DATEDELETED, 0 AS DOCID, 0 AS LATESTVER, ' ' AS DATEOUT, ' ' AS DATEIN,";
                        strQuery += " ' ' AS UPLOADEDBY,' ' AS INITIALUPLOADED,' ' AS COMMENTS, CREATEDTIME AS DATEUPLOADED, 'F' AS DISPTYPE FROM FOLDER F WHERE PARENTFOLDERID = " + pstrFolderId + " AND FOLDERID <> " + pstrFolderId + " AND DELETED = 'N' ";
                        if (pstrWhereCondition != string.Empty)
                            strQuery += pstrWhereCondition;
                        strQuery += " UNION ALL";
                        strQuery += " SELECT D.FOLDERID AS FOLDERID,0 AS PARENTFOLDERID, 0 AS HEIGHT,' ' AS CREATEDTIME,' ' AS CREATORNAME, ' ' AS LASTMODIFIED,";
                        strQuery += " D.NAME, 0 AS SITEID, D.DELETED, CASE ISNULL(C.CHECKSTATE,'N') WHEN 'N' THEN 'I' ELSE 'O' END  ";
                        strQuery += " AS CHECKSTATE,  dbo.GETLATESTFILENAME(D.DOCID) AS FILENAME, CONVERT(varchar(30),D.DATEDELETED,121) AS DATEDELETED,";
                        strQuery += " D.DOCID,dbo.GETLATESTVERID(D.DOCID) LATESTVER, CONVERT(VARCHAR(30),C.DATEOUT,121) as DATEOUT, ";
                        strQuery += " C.DATEIN as DATEIN,C.UPLOADEDBY,D.UPLOADEDBY AS INITIALUPLOADED,D.VERSIONCOMMENTS AS COMMENTS,D.DATEUPLOADED,'D' AS DISPTYPE  FROM DOCUMENTVERSION D ";
                        strQuery += " LEFT OUTER JOIN DOCCHECKOUT C ON D.DOCID=C.DOCID AND D.PARENTDOCID = D.DOCID AND D.DELETED != 'M' AND D.DELETED != 'Y' WHERE ISNULL(dbo.GETLATESTVERID(D.DOCID),0) <> 0 AND D.FOLDERID= " + pstrFolderId + "";
                        if (pstrWhereCondition != string.Empty)
                            strQuery += " AND UPPER(D.NAME) LIKE UPPER('" + pstrFilterText.Trim().Replace('*', '%') + "')";
                        strQuery += " )A ORDER BY DISPTYPE DESC, NAME ASC";
                    }
        

                }
                dtblFolderList = objDBHelper.FillDataTable(strQuery);
                return dtblFolderList;

            }
            catch (Exception exFolderList)
            {
                AccLogHandler.LogException(pstrTrialName, exFolderList);
                return null;
            }
            finally
            {
                objDBHelper = null;
                dtblFolderList.Dispose();
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : UpdateAuditLog
       Description   : This Method is used to update the audit log
       Author        : R.SaravanaPerumal
       Arguments     :
       Returns       : bool
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public bool UpdateAuditLog(string pstrTrialName, string pstrLoginID, string pstrFromPage, string pstrFolderName, int pintHeight, string pstrSiteID,int pintDocId, int pintParentFolderID, string pstrUpdateType, string pstrOriginalName,string strType, IDbTransaction dtrDocument)
        {
            string lstrTimeDiff = string.Empty;
            StringBuilder lstrInstQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            string strSCDateTime = TimeZoneUtility.GetUTC();
            int lintQueryStatus = 0;
            bool lblnStatus = false;
            try
            {
                lstrInstQuery.Append("INSERT INTO DOCAUDITTRIALS(LOGINID,DOCID,SITEID,FOLDERID,ACTION,REMARK,TIMESTAMP,AUDITFLAG) VALUES ('");
                lstrInstQuery.Append(pstrLoginID + "',");
                if (strType == "d")
                    lstrInstQuery.Append("'" + pintDocId + "',");
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrInstQuery.Append("'',");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrInstQuery.Append("null,");
                }

                if (pstrFromPage != "G" && Convert.ToString(pstrFromPage) != string.Empty && Convert.ToString(pstrFromPage) != null)
                    lstrInstQuery.Append(pstrSiteID + ",");
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrInstQuery.Append("'',");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrInstQuery.Append("null,");
                }

                lstrInstQuery.Append(pintParentFolderID + ",'");
                lstrInstQuery.Append(pstrUpdateType + "','");

                if (pstrFromPage != "G" && strType != "d")
                    lstrInstQuery.Append(pstrOriginalName + " : " + pstrFolderName + "',");
                else if (pstrFromPage == "G" && strType == "d")
                    lstrInstQuery.Append(pstrOriginalName + "',");
                else
                    lstrInstQuery.Append("',");

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrInstQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");

                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrInstQuery.Append("convert(datetime,'" + strSCDateTime + "'),");

                lstrInstQuery.Append("'" + strType + "')");
                lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString(), dtrDocument);
                if (lintQueryStatus >= 0)
                    lblnStatus = true;
                else
                    lblnStatus = false;

                return lblnStatus;
            }
            catch (Exception exUpdateAuditLog)
            {
                AccLogHandler.LogException(strTrialName, exUpdateAuditLog);
                return lblnStatus;
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetLocalTimeZone
       Description   : This Method is used to get the local time zone
       Author        : R.SaravanaPerumal
       Arguments     : 
       Returns       : string
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public string GetLocalTimeZone(DateTime dteActualTime, string pstrTimeDiff)
        {
            string lstrTimeDiff = string.Empty;
            int lintAddHour = 0;
            int lintAddMin = 0;
            string[] lstrarrTime;
            DateTime dteLocalTimeZone;
            try
            {
                lstrTimeDiff = pstrTimeDiff;

                if (lstrTimeDiff.IndexOf('.') > 0)
                {
                    lstrarrTime = lstrTimeDiff.Split('.');
                    lintAddHour = Convert.ToInt32(lstrarrTime[0]);
                    lintAddMin = Convert.ToInt32(lstrarrTime[1]);
                    if (lintAddMin == 5)
                        lintAddMin = 30;
                    else
                        lintAddMin = 0;
                }
                else
                {
                    lintAddHour = Convert.ToInt32(lstrTimeDiff);
                    lintAddMin = 0;
                }

                dteLocalTimeZone = Convert.ToDateTime(dteActualTime).Add(new TimeSpan(lintAddHour, lintAddMin, 0));

                return dteLocalTimeZone.ToString("dd-MMM-yyyy HH:mm:ss");

            }
            catch (Exception exGetLocalTimeZone)
            {
                AccLogHandler.LogException(strTrialName, exGetLocalTimeZone);
                return "";
            }
        }

      /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : GetClipboardInfo
      Description   : This Method is used to copy the content into clipboard
      Author        : R.SaravanaPerumal
      Arguments     : 
      Returns       : bool
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public bool GetClipboardInfo(string pstrTrialName, string pstrLoginId, string pstrActionType, string pstrSessionID, string pstrSiteId, string pstrFolderId, string pstrDocId)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection dconDocument = objDBHelper.GetConnObject();
            IDbTransaction dtrDocument = dconDocument.BeginTransaction();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            int intQueryStatus = 0;
            string strSQL = string.Empty;
            try
            {
                if (pstrDocId != string.Empty && pstrDocId != null)
                {
                    strSQL = "SELECT PARENTDOCID FROM  DOCUMENTVERSION WHERE DOCID='" + pstrDocId + "'";
                    string lstrParentDocID = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                    pstrDocId = lstrParentDocID;
                    strSQL = string.Empty;
                }
            

                strSQL = "DELETE FROM CLIPPBOARD WHERE SESSIONID = '" + pstrSessionID + "'";
                objDBHelper.ExecuteNonQuery(strSQL, dtrDocument);
                strQuery.Append("INSERT INTO CLIPPBOARD(SITEID,FOLDERID,DOCID,OPRFLAG,SESSIONID) VALUES(");

                if (pstrSiteId != null && pstrSiteId != "")
                    strQuery.Append(pstrSiteId + ",");
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("''" + ",");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("NULL" + ",");
                }

                if (pstrFolderId != null && pstrFolderId != "")
                    strQuery.Append(pstrFolderId + ",");
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("''" + ",");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("NULL" + ",");
                }

                if (pstrDocId != null && pstrDocId != "")
                    strQuery.Append(pstrDocId + ",");
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("''" + ",");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("NULL" + ",");
                }

                strQuery.Append("'" + pstrActionType + "',");
                strQuery.Append("'" + pstrSessionID + "')");

                intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDocument);
                dtrDocument.Commit();
                return true;
            }
            catch (Exception exGetClipboardInfo)
            {
                dtrDocument.Rollback();
                AccLogHandler.LogException(strTrialName, exGetClipboardInfo);
                return false;
            }
            finally
            {
                objDBHelper = null;
            }
        }


        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : SetClipboardInfo
      Description   : This Method is used to the set the clipboard info
      Author        : R.SaravanaPerumal
      Arguments     : 
      Returns       : bool
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public bool SetClipboardInfo(string pstrTrialName, string pstrLoginId, string pstrActionType, string pstrSessionID, string pstrContentDetails, string pstrSiteId)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection dconDocument = objDBHelper.GetConnObject();
            IDbTransaction dtrDocument = dconDocument.BeginTransaction();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            int intQueryStatus = 0;
            string strSQL = string.Empty;
            string[] strarrDetails;
            string[] strarrCopy = new string[6];
            try
            {
                strSQL = "DELETE FROM CLIPPBOARD WHERE SESSIONID = '" + pstrSessionID + "'";
                objDBHelper.ExecuteNonQuery(strSQL, dtrDocument);

                if (pstrContentDetails.IndexOf(',') > 0)
                {
                    strarrDetails = pstrContentDetails.Split(',');

                    for (int intCount = 0; intCount < strarrDetails.Length; intCount++)
                    {
                        strarrCopy = strarrDetails[intCount].Split('*');

                        strQuery.Length = 0;

                        strQuery.Append("INSERT INTO CLIPPBOARD(SITEID,FOLDERID,DOCID,OPRFLAG,SESSIONID) VALUES(");

                        if (pstrSiteId != null && pstrSiteId != "")
                            strQuery.Append(pstrSiteId + ",");
                        else
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery.Append("''" + ",");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery.Append("NULL" + ",");
                        }

                        if (strarrCopy[4].ToString() == "F")
                        {
                            if (strarrCopy[0].ToString() != string.Empty)
                                strQuery.Append(strarrCopy[0].ToString() + ",");
                            else
                            {
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    strQuery.Append("''" + ",");
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    strQuery.Append("NULL" + ",");
                            }
                        }
                        else if (strarrCopy[4].ToString() == "D")
                        {
                            if (strarrCopy[6].ToString() != string.Empty)
                                strQuery.Append(strarrCopy[7].ToString() + ",");
                            else
                            {
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    strQuery.Append("''" + ",");
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    strQuery.Append("NULL" + ",");
                            }
                        }

                        if (strarrCopy[4].ToString() == "D")
                            strQuery.Append(strarrCopy[2].ToString() + ",");
                        else
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery.Append("''" + ",");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery.Append("NULL" + ",");
                        }

                        strQuery.Append("'" + pstrActionType + "',");
                        strQuery.Append("'" + pstrSessionID + "')");

                        intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDocument);
                    }
                }
                else
                {
                    strarrCopy = pstrContentDetails.Split('*');
                    strQuery.Length = 0;

                    strQuery.Append("INSERT INTO CLIPPBOARD(SITEID,FOLDERID,DOCID,OPRFLAG,SESSIONID) VALUES(");

                    if (pstrSiteId != null && pstrSiteId != "")
                        strQuery.Append(pstrSiteId + ",");
                    else
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("''" + ",");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("NULL" + ",");
                    }

                    if (strarrCopy[4].ToString() == "F")
                    {
                        if (strarrCopy[0].ToString() != string.Empty)
                            strQuery.Append(strarrCopy[0].ToString() + ",");
                        else
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery.Append("''" + ",");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery.Append("NULL" + ",");
                        }
                    }
                    else if (strarrCopy[4].ToString() == "D")
                    {
                        if (strarrCopy[6].ToString() != string.Empty)
                            strQuery.Append(strarrCopy[7].ToString() + ",");
                        else
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery.Append("''" + ",");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery.Append("NULL" + ",");
                        }
                    }

                    if (strarrCopy[4].ToString() == "D")
                        strQuery.Append(strarrCopy[2].ToString() + ",");
                    else
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("''" + ",");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("NULL" + ",");
                    }

                    strQuery.Append("'" + pstrActionType + "',");
                    strQuery.Append("'" + pstrSessionID + "')");

                    intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDocument);
                }
                dtrDocument.Commit();
                return true;
            }
            catch (Exception exSetClipboardInfo)
            {
                dtrDocument.Rollback();
                AccLogHandler.LogException(strTrialName, exSetClipboardInfo);
                return false;
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetParentFolderID
       Description   : This Method is used to get the ParentFolderID
       Author        : R.SaravanaPerumal
       Arguments     : 
       Returns       : string
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private string GetParentFolderID(string pstrTrialName, string pstrSrcFolderId)
        {
            string lstrSQL = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                lstrSQL = "SELECT PARENTFOLDERID FROM FOLDER WHERE FOLDERID = " + pstrSrcFolderId;
                return Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return "";
            }
            finally
            {
                objDBHelper = null;
            }
        }
         /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : TakeFolderName
         Description   : This Method is used to get the FolderName
         Author        : R.SaravanaPerumal
         Arguments     : 
         Returns       : string
         --------------------------------------------------------------------------------------------------------------------------------
         */
        private string TakeFolderName(string pstrTrialName, string pstrFolderId)
        {
            string lstrSQL = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                lstrSQL = "SELECT NAME FROM FOLDER WHERE FOLDERID = '" + pstrFolderId+ "' AND DELETED = 'N'";
                return Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return "";
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : IsFolderExist
        Description   : This Method is used to check if the folder exist
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private int IsFolderExist(string pstrTrialName,string pstrFolderName,string pstrSiteId, string pstrDestFolderId)
        {
            string lstrSQL = string.Empty;
            string lstrSiteIDSQL = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                if(pstrSiteId == "")
                    lstrSiteIDSQL = "AND SITEID IS NULL";
                else
                    lstrSiteIDSQL = "AND SITEID = '"+ pstrSiteId +"'";


                if (pstrDestFolderId != "")
                    lstrSQL = "SELECT COUNT(*) FROM FOLDER WHERE PARENTFOLDERID = '" + pstrDestFolderId + "' AND DELETED = 'N' AND NAME = '" + pstrFolderName + "'";
                else
                    lstrSQL = "SELECT COUNT(*) FROM FOLDER WHERE PARENTFOLDERID = FOLDERID AND DELETED = 'N' AND NAME ='" + pstrFolderName + "'";
              

                return Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return 0;
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : TakeFileName
       Description   : This Method is used to get the FileName
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : string
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private string TakeFileName(string pstrTrialName, string pstrSrcDocId)
        {
            string lstrSQL = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                lstrSQL = "SELECT FILENAME FROM DOCUMENTVERSION WHERE DOCID = '" + pstrSrcDocId + "' AND DELETED = 'N'";
                return Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return "";
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFileName
        Description   : This Method is used to get the File Name
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetFileName(string pstrTrialName, string pstrDocName, string pstrFileName)
        {
            string lstrSQL = string.Empty;
            int lintCount = 0;
            string lstrFinalDocName = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                lstrSQL = "SELECT COUNT(*) NUM FROM DOCUMENTVERSION WHERE FOLDERID = '" + pstrDocName + "' AND NAME LIKE '" + pstrDocName + "%' AND DELETED = 'N'";
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));
                if (lintCount > 0)
                {
                    pstrDocName = pstrDocName + lintCount++;
                    lstrFinalDocName = GetDocName(pstrTrialName, pstrDocName, pstrDocName);

                }
                else
                    lstrFinalDocName = pstrDocName;

                return lstrFinalDocName;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return "";
            }
            finally
            {
                objDBHelper = null;
            }
        }


        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetDocName
       Description   : This Method is used to get the Doc Name
       Author        : R.SaravanaPerumal
       Arguments     : 
       Returns       : string
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private string GetDocName(string pstrTrialName, string pstrDestFolderId, string pstrDocName)
        {
            string lstrSQL = string.Empty;
            int lintCount = 0;
            string lstrFinalDocName = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                lstrSQL = "SELECT COUNT(*) NUM FROM DOCUMENTVERSION WHERE FOLDERID = '"+pstrDestFolderId+"' AND NAME LIKE '"+pstrDocName+"%' AND DELETED = 'N'";
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));
                if (lintCount > 0)
                {
                    pstrDocName = pstrDocName + lintCount++;
                    lstrFinalDocName = GetDocName(pstrTrialName, pstrDestFolderId, pstrDocName);
                }
                else
                    lstrFinalDocName = pstrDocName;
               
                return lstrFinalDocName;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return "";
            }
            finally
            {
                objDBHelper = null;
            }
        }


        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : HandleMove
        Description   : This Method is used to move the files
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : Void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void HandleMove(string pstrTrialName, string pstrLoginId, string pstrSrcFolderID, string pstrSrcSiteID, string pstrSrcDocID, string pstrSrcOpFlag, string pstrFolderName, string pstrDestFolderId, string pstrDestSiteID, string pintDestHeight, string pstrBasePath, bool blnFlag)
        {
            string lstrSQL = string.Empty;
            string lstrQuery = string.Empty;
            int lintNextVer = 0;
            string lstrbSource = string.Empty;
            bool lblnStatus = true;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            DataTable dtblDocInfo = new DataTable();
            Hashtable htlbSrcData = new Hashtable();
            Hashtable htlbInsertData = new Hashtable();
            Hashtable htlbAuditData = new Hashtable();
            Hashtable htlbDestData = new Hashtable();
            int lintFirstTime = 1;

            try
            {

                htlbAuditData["OprFlag"] = "m";
                htlbAuditData["FolderId"] = pstrSrcFolderID;
                htlbAuditData["SiteId"] = pstrSrcSiteID;

                htlbDestData["FolderId"] = pstrDestFolderId;
                htlbDestData["SiteId"] = pstrDestSiteID;
                htlbDestData["Height"] = pintDestHeight;

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrSQL = "SELECT DOCID,FOLDERID,NAME,VERSION,VERSIONCOMMENTS,FILENAME,DELETED,TO_CHAR(DATEUPLOADED,'mm/dd/yyyy hh24:mi:ss') DATEUPLOADED, ";
                    lstrSQL += "TO_CHAR(DATEDELETED,'mm/dd/yyyy hh24:mi:ss') DATEDELETED,UPLOADEDBY,PARENTDOCID,REVNO FROM DOCUMENTVERSION WHERE PARENTDOCID = " + pstrSrcDocID + " and FOLDERID = " + pstrSrcFolderID + " AND DELETED = 'N'";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrSQL = "SELECT DOCID,FOLDERID,NAME,VERSION,VERSIONCOMMENTS,FILENAME,DELETED, CONVERT(VARCHAR,DATEUPLOADED,110)+' '+CONVERT(VARCHAR,DATEUPLOADED,108) ";
                    lstrSQL += "DATEUPLOADED,  CONVERT(VARCHAR,DATEDELETED,110)+' '+CONVERT(VARCHAR,DATEDELETED,108) DATEDELETED,UPLOADEDBY,PARENTDOCID,REVNO ";
                    lstrSQL += "FROM DOCUMENTVERSION WHERE PARENTDOCID = '" + pstrSrcDocID + "' AND FOLDERID = '" + pstrSrcFolderID + "' AND DELETED = 'N'";
                }

                dtblDocInfo = objDBHelper.FillDataTable(lstrSQL);

                if (dtblDocInfo.Rows.Count > 0)
                {
                    foreach (DataRow dRow in dtblDocInfo.Rows)
                    {
                        htlbSrcData["DocId"] = dRow["DOCID"].ToString();
                        htlbSrcData["FolderId"] = dRow["FOLDERID"].ToString();
                        htlbSrcData["Name"] = dRow["NAME"].ToString();
                        htlbSrcData["FileName"] = dRow["FILENAME"].ToString();
                        htlbSrcData["UploadedBy"] = dRow["UPLOADEDBY"].ToString();
                        htlbSrcData["ParentDocId"] = dRow["PARENTDOCID"].ToString();
                        htlbSrcData["SiteId"] = pstrSrcSiteID;

                        if (pstrSrcOpFlag == "m")
                        {
                            htlbSrcData["Version"] = dRow["VERSION"].ToString();
                            htlbSrcData["Versioncmts"] = dRow["VERSIONCOMMENTS"].ToString();
                            htlbSrcData["DateUploaded"] = dRow["DATEUPLOADED"].ToString();
                        }

                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = "SELECT DOCID_SEQ.NEXTVAL NEXTVERID FROM DUAL";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = "SELECT NEXT VALUE FOR DOCID_SEQ";

                        lintNextVer = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));

                        htlbInsertData["NewVersion"] = Convert.ToString(lintNextVer); // Parent Docid is also the same
                        htlbInsertData["Version"] = dRow["VERSION"].ToString();
                        htlbInsertData["Notes"] = dRow["VERSIONCOMMENTS"].ToString();
                        htlbInsertData["SiteId"] = pstrDestSiteID;
                        htlbInsertData["UploadedBy"] = pstrLoginId;
                        htlbInsertData["FolderId"] = pstrDestFolderId;
                        htlbInsertData["UploadedDate"] = htlbSrcData["DateUploaded"];

                        if (lintFirstTime == 1)
                        {
                            htlbInsertData["Name"] = htlbSrcData["Name"].ToString();
                            htlbInsertData["ParentId"] = lintNextVer;
                            htlbInsertData["FileName"] = htlbSrcData["FileName"].ToString();


                            if (blnFlag == false)
                            {
                                htlbInsertData["Name"] = GetDocName(pstrTrialName, pstrDestFolderId, htlbInsertData["Name"].ToString());
                                // htlbInsertData["FileName"] = GetFileName(pstrTrialName,htlbInsertData["DocName"].ToString(), htlbInsertData["FileName"].ToString());
                            }
                            lintFirstTime = 0;
                        }
                        else
                        {
                            htlbInsertData["Name"] = htlbInsertData["Name"].ToString();
                            htlbInsertData["ParentId"] = htlbInsertData["ParentId"].ToString();
                            htlbInsertData["FileName"] = htlbInsertData["FileName"].ToString();
                        }

                        lblnStatus = PhysicalOprCopyFile(pstrTrialName, htlbSrcData, htlbInsertData, pstrBasePath);
                        if (lblnStatus)
                            CreateDocument(pstrTrialName, htlbInsertData, htlbAuditData, pstrLoginId, pstrDestFolderId, pstrDestSiteID);

                        lstrbSource = pstrBasePath;

                        if (pstrSrcSiteID != "")
                        {
                            lstrbSource += "site";
                            lstrbSource += pstrSrcSiteID;
                        }
                        else
                        {
                            lstrbSource += "GlobalFolders";
                        }
                        lstrbSource += "\\";
				        lstrbSource += "folder";
				        lstrbSource += pstrSrcFolderID;
				        lstrbSource += "\\";
				        lstrbSource += "Doc";
                        lstrbSource += htlbInsertData["Name"].ToString();
                    }
                }
                if (lblnStatus)
                    DeleteMovedDocs(pstrTrialName, htlbSrcData["Name"].ToString(), htlbSrcData["FolderId"].ToString());

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteMovedDocs
        Description   : This Method is used to sets the status as deleted on source side after moving to destination side
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool DeleteMovedDocs(string pstrTrialName, string pstrDocName, string pstrFolderId)
        {
            string lstrSQL = string.Empty;
            int lintCount = 0;
            bool lblnStatus = true;
            string lstrFinalDocName = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            string strSCDateTime = TimeZoneUtility.GetUTC();
            try
            {
                lstrSQL = "UPDATE DOCUMENTVERSION SET DELETED = 'M', ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL += "DATEDELETED = to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL += "DATEDELETED = convert(datetime,'" + strSCDateTime + "')";

                lstrSQL += " WHERE NAME = '"+ pstrDocName + "' AND FOLDERID = '"+ pstrFolderId + "'";

                lintCount = objDBHelper.ExecuteNonQuery(lstrSQL);
                if (lintCount !=  -1)
                    lblnStatus = false;

                return lblnStatus;
                
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
            finally
            {
                objDBHelper = null;
            }
        }


        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : HandleCopy
        Description   : This Method is used to copy the files
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void HandleCopy(string pstrTrialName,string pstrLoginId, string pstrSrcFolderID, string pstrSrcSiteID, string pstrSrcDocID, string pstrSrcOpFlag, string pstrFolderName, string pstrDestFolderId, string pstrDestSiteID, string pintDestHeight, string pstrBasePath)
        {
            string lstrSQL = string.Empty;
            string lstrQuery = string.Empty;
            int lintNextVer = 0;
            bool lblnStatus = true;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            DataTable dtblDocInfo = new DataTable();
            Hashtable htlbSrcData = new Hashtable();
            Hashtable htlbInsertData = new Hashtable();
            Hashtable htlbAuditData = new Hashtable();
         
            try
            {
                lstrSQL = "SELECT DOCID,FOLDERID,NAME,VERSION,VERSIONCOMMENTS,FILENAME,DELETED,DATEUPLOADED,DATEDELETED,UPLOADEDBY,PARENTDOCID,REVNO FROM DOCUMENTVERSION WHERE DOCID ='"+ pstrSrcDocID+"' AND FOLDERID = '"+pstrSrcFolderID+"' AND DELETED = 'N'";
                dtblDocInfo = objDBHelper.FillDataTable(lstrSQL);
                if (dtblDocInfo.Rows.Count > 0)
                {
                    htlbSrcData["DocId"] = dtblDocInfo.Rows[0]["DOCID"].ToString();
                    htlbSrcData["FolderId"] = dtblDocInfo.Rows[0]["FOLDERID"].ToString();
                    htlbSrcData["Name"] = dtblDocInfo.Rows[0]["NAME"].ToString();
                    htlbSrcData["FileName"] = dtblDocInfo.Rows[0]["FILENAME"].ToString();
                    htlbSrcData["UploadedBy"] = dtblDocInfo.Rows[0]["UPLOADEDBY"].ToString();
                    htlbSrcData["ParentDocId"] = dtblDocInfo.Rows[0]["PARENTDOCID"].ToString();
                    htlbSrcData["SiteId"] = pstrSrcSiteID;
                    htlbSrcData["Version"] = dtblDocInfo.Rows[0]["VERSION"].ToString();
                    htlbSrcData["Versioncmts"] = dtblDocInfo.Rows[0]["VERSIONCOMMENTS"].ToString();
                    htlbSrcData["DateUploaded"] = dtblDocInfo.Rows[0]["DATEUPLOADED"].ToString();
                }

                htlbInsertData["SiteId"] = pstrDestSiteID;
                htlbInsertData["UploadedBy"] = pstrLoginId;
                htlbInsertData["FolderId"] = pstrDestFolderId;
                htlbInsertData["Name"] = htlbSrcData["Name"].ToString();
                htlbInsertData["FileName"] = htlbSrcData["FileName"].ToString();
                if (pstrSrcOpFlag == "c")
                    htlbInsertData["UploadedDate"] = "";
                else
                    htlbInsertData["UploadedDate"] = htlbSrcData["DateUploaded"];
                

                htlbAuditData["OprFlag"] = "c";
                htlbAuditData["TrialName"] = pstrTrialName;
                htlbAuditData["VesrionNo"] = htlbSrcData["Version"];

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = "SELECT DOCID_SEQ.NEXTVAL NEXTVERID FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = "SELECT NEXT VALUE FOR DOCID_SEQ";

                lintNextVer = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));

                htlbInsertData["NewVersion"] = Convert.ToString(lintNextVer); // Parent Docid is also the same

                lblnStatus = PhysicalOprCopyFile(pstrTrialName, htlbSrcData, htlbInsertData, pstrBasePath);
                if (lblnStatus)
                    CreateDocument(pstrTrialName, htlbInsertData, htlbAuditData, pstrLoginId,pstrDestFolderId, pstrDestSiteID);

            }
            catch (Exception ex)
            {
               AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CreateDocument
        Description   : This Method is used to make the database entry after creating the physical files
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool CreateDocument(string pstrTrialName, Hashtable htlbInsertData, Hashtable htlbAuditData, string pstrLoginId, string pstrDestFolderId, string pstrDestSiteID)
        {
            string lstrQuery = string.Empty;
            string lstrActionType = string.Empty;
            string lstrSQL = string.Empty;
            string strVersionNumber = string.Empty;
            bool lblnStatus = true;
            int lintQueryStatus = 0;
            StringBuilder lstrInstQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            CoreLibrary.Document objDocument = new CoreLibrary.Document();
            //IDbConnection dconDocument = objDBHelper.GetConnObject();
            //IDbTransaction dtrDocument = dconDocument.BeginTransaction();
            string strSCDateTime = TimeZoneUtility.GetUTC();
            string strComments = string.Empty;
            int intRevNo = 0;
            string strVersionMNumber = string.Empty;
            string strSCDateTimeUpLoaded = string.Empty;
            try
            {
                if (htlbAuditData["OprFlag"].ToString() != "m")
                {
                //    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                //        lstrSQL = "SELECT DOCID_SEQ.NEXTVAL NEXTVERID FROM DUAL";
                //    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                //        lstrSQL = "SELECT NEXT VALUE FOR DOCID_SEQ";
                //    strVersionNumber = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));

                //    htlbInsertData["NewVersion"] = strVersionNumber; // Parentid is also the same as docid for the first time
                    strVersionNumber = Convert.ToString(htlbInsertData["NewVersion"]);
                }
                else
                    strVersionNumber = Convert.ToString(htlbInsertData["NewVersion"]);
                lstrSQL = "";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL = "select nvl(max(revno),0)+1 newrevno from documentversion where parentdocid='" + htlbInsertData["NewVersion"].ToString() + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL = "select isnull(max(revno),0)+1 newrevno from documentversion where parentdocid='" + htlbInsertData["NewVersion"].ToString() + "'";


                intRevNo = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));

                if (htlbAuditData["OprFlag"].ToString() == "m")
                {
                    strSCDateTimeUpLoaded = htlbInsertData["UploadedDate"].ToString();
                    lstrActionType = "Move";
                }
                else
                {
                    strSCDateTimeUpLoaded = strSCDateTime;
                    lstrActionType = "Copy";
                }
                      
                #region "Insert into Document Table"
                lstrInstQuery.Length = 0;
                lstrInstQuery.Append("INSERT INTO DocumentVersion(DOCID,NAME,Uploadedby,VERSION,VersionComments,FILENAME,FOLDERID,DELETED,DATEUPLOADED,DATEDELETED,PARENTDOCID,REVNO) Values (");
                lstrInstQuery.Append(strVersionNumber);
                lstrInstQuery.Append(",'");
                lstrInstQuery.Append(htlbInsertData["Name"].ToString());
                lstrInstQuery.Append("','");
                lstrInstQuery.Append(pstrLoginId);
                lstrInstQuery.Append("','");
                if (htlbAuditData["OprFlag"].ToString() == "m")
                    lstrInstQuery.Append(htlbInsertData["Version"].ToString() + "'");
                else
                    lstrInstQuery.Append("1.0'");
                lstrInstQuery.Append(",'");
                lstrInstQuery.Append("'");
                lstrInstQuery.Append(",'");
                lstrInstQuery.Append(htlbInsertData["FileName"].ToString());
                lstrInstQuery.Append("',");
                lstrInstQuery.Append(htlbInsertData["FolderId"].ToString());
                lstrInstQuery.Append(",'N',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrInstQuery.Append("to_date('" + strSCDateTimeUpLoaded + "','mm-dd-yyyy HH24:MI:SS'),to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrInstQuery.Append("convert(datetime,'" + strSCDateTime + "'),convert(datetime,'" + strSCDateTime + "'),");

                if (htlbAuditData["OprFlag"].ToString() == "m")
                    lstrInstQuery.Append(htlbInsertData["ParentId"].ToString());
                else
                    lstrInstQuery.Append(htlbInsertData["NewVersion"].ToString());

                lstrInstQuery.Append(",");
                lstrInstQuery.Append(intRevNo);
                lstrInstQuery.Append(")");
                //lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString(), dtrDocument);
                lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString());
             
                #endregion "Insert into Document Table"

                if(lintQueryStatus >= 0)
                    lblnStatus = objDocument.UpdateDocAuditLog(pstrTrialName, pstrLoginId, htlbInsertData["SiteId"].ToString(), htlbInsertData["FolderId"].ToString(), htlbInsertData["NewVersion"].ToString(), lstrActionType, strSCDateTime, strVersionMNumber, pstrDestFolderId, pstrDestSiteID);
                
                //dtrDocument.Commit();
                return lblnStatus;
                
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
               return lblnStatus;
            }
            finally
            {
                objDBHelper = null;
                objDocument = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateDocAuditLog
        Description   : This Method is used to update the document audit log
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool UpdateDocAuditLog(string pstrTrialName, string pstrLoginId,string pstrSiteId,string pstrFolderId, string pstrDocId, string pstrAction, string pstrTimeSatmp, string pstrVersion, string pstrDestFld, string pstrDestSite)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            GlobalizationManager objGlobalization = new GlobalizationManager();
            StringBuilder lstrInstQuery = new StringBuilder();
            string strSCDateTime = TimeZoneUtility.GetUTC();
            bool lblnStatus = false;
            string lstrQuery = string.Empty;
            string lstrColValue = string.Empty;
            string lstrSQL = string.Empty;
            string lstrFrom = string.Empty;
            string lstrComments = string.Empty;
            int lintQueryStatus = 0;
            try
            {
                if (pstrAction == "Copy")
                {
                    lstrSQL = "SELECT FILENAME FROM DOCUMENTVERSION WHERE DOCID = " + pstrDocId;
                    lstrColValue = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));
                    lstrComments = "From : " + pstrVersion;
                    lstrComments += lstrColValue;
                }
                else if (pstrAction == "Move")
                {
                     lstrComments = "From : " + pstrVersion;
                    lstrComments += lstrColValue;

                }
                lstrInstQuery.Append("INSERT INTO DOCAUDITTRIALS(LOGINID,SITEID,FOLDERID,DOCID,ACTION,REMARK,TIMESTAMP,AUDITFLAG) VALUES ('");
                lstrInstQuery.Append(pstrLoginId + "',");
                if (pstrSiteId == "")
                    lstrInstQuery.Append("NULL,");
                else
                    lstrInstQuery.Append(pstrSiteId + ",");
                lstrInstQuery.Append(pstrFolderId + ",'");
                lstrInstQuery.Append(pstrDocId + "','");
                lstrInstQuery.Append(pstrAction + "','");
                lstrInstQuery.Append(lstrComments + "',");
                
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrInstQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");

                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrInstQuery.Append("convert(datetime,'" + strSCDateTime + "'),");

                lstrInstQuery.Append("'d')");
                lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString());
                if (lintQueryStatus >= 0)
                    lblnStatus = true;
                else
                    lblnStatus = false;

                return lblnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
            finally
            {
                objDBHelper = null;
                objGlobalization = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : PhysicalOprCopyFile
        Description   : This Method is used to copy the files physically
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool PhysicalOprCopyFile(string pstrTrialName, Hashtable htlbSrcData, Hashtable htlbInsertData, string pstrBasePath)
        {
            string lstrSQL = string.Empty;
            bool lblnStatus = true;
            string lstrDestFldId = string.Empty;
            string strDestFullPath = string.Empty;
            string strSrcFullPath = string.Empty;           
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                    if (htlbInsertData["SiteId"].ToString() == "")
                    {
                        if (Directory.Exists(pstrBasePath) == false)
                            Directory.CreateDirectory(pstrBasePath);
                        //if there is no directory
                        if (Directory.Exists(pstrBasePath + @"\GlobalFolders") == false)
                            Directory.CreateDirectory(pstrBasePath + @"\GlobalFolders");
                        //if there is no directory with the Folder name
                        if (Directory.Exists(pstrBasePath + @"\GlobalFolders\Folder" + htlbInsertData["FolderId"].ToString()) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\GlobalFolders\Folder" + htlbInsertData["FolderId"].ToString());
                        //if there is no directory with the document name
                        if (Directory.Exists(pstrBasePath + @"\GlobalFolders\Folder" + htlbInsertData["FolderId"].ToString() + @"\Doc" + htlbInsertData["Name"].ToString()) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\GlobalFolders\Folder" + htlbInsertData["FolderId"].ToString() + @"\Doc" + htlbInsertData["Name"].ToString());
                        //if there is no directory with the version number
                        if (Directory.Exists(pstrBasePath + @"\GlobalFolders\Folder" + htlbInsertData["FolderId"].ToString() + @"\Doc" + htlbInsertData["Name"].ToString() + @"\Version" + htlbInsertData["NewVersion"].ToString()) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\GlobalFolders\Folder" + htlbInsertData["FolderId"].ToString() + @"\Doc" + htlbInsertData["Name"].ToString() + @"\Version" + htlbInsertData["NewVersion"].ToString());
                        
                    }
                    else
                    {
                        if (Directory.Exists(pstrBasePath) == false)
                            Directory.CreateDirectory(pstrBasePath);
                        //if there is no directory
                        if (Directory.Exists(pstrBasePath + @"\site" + htlbInsertData["SiteId"].ToString()) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\site" + htlbInsertData["SiteId"].ToString());
                       //if there is no directory with the Folder name
                        if (Directory.Exists(pstrBasePath + @"\site" + htlbInsertData["SiteId"].ToString() + @"\Folder" + htlbInsertData["FolderId"].ToString()) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\site" + htlbInsertData["SiteId"].ToString() + @"\Folder" + htlbInsertData["FolderId"].ToString());
                        //if there is no directory with the document name
                        if (Directory.Exists(pstrBasePath + @"\site" + htlbInsertData["SiteId"].ToString() + @"\Folder" + htlbInsertData["FolderId"].ToString() + @"\Doc" + htlbInsertData["Name"].ToString()) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\site" + htlbInsertData["SiteId"].ToString() + @"\Folder" + htlbInsertData["FolderId"].ToString() + @"\Doc" + htlbInsertData["Name"].ToString());
                        //if there is no directory with the version number
                        if (Directory.Exists(pstrBasePath + @"\site" + htlbInsertData["SiteId"].ToString() + @"\Folder" + htlbInsertData["FolderId"].ToString() + @"\Doc" + htlbInsertData["Name"].ToString() + @"\Version" + htlbInsertData["NewVersion"].ToString()) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\site" + htlbInsertData["SiteId"].ToString() + @"\Folder" + htlbInsertData["FolderId"].ToString() + @"\Doc" + htlbInsertData["Name"].ToString() + @"\Version" + htlbInsertData["NewVersion"].ToString());
                    }

                    strDestFullPath = pstrBasePath + @"\site" + htlbInsertData["SiteId"].ToString() + @"\Folder" + htlbInsertData["FolderId"].ToString() + @"\Doc" + htlbInsertData["Name"].ToString() + @"\Version" + htlbInsertData["NewVersion"].ToString();


                    int fileNameLastIndex = Convert.ToString(htlbSrcData["FileName"]).LastIndexOf(".");
                    string strFileName = Convert.ToString(htlbSrcData["FileName"]).Substring(0, fileNameLastIndex);  
                    strSrcFullPath = pstrBasePath;
                    if (htlbSrcData["SiteId"].ToString() == "")
                    {
                        strSrcFullPath += @"\GlobalFolders\";
                    }
                    else
                    {
                        strSrcFullPath += @"\site";
		                strSrcFullPath += htlbSrcData["SiteId"].ToString();
                        strSrcFullPath += "\\";
                    }

                    // folder name....
                    strSrcFullPath += "folder";
	                strSrcFullPath += htlbSrcData["FolderId"].ToString();
	                strSrcFullPath += "\\";

	                // doc name
	                strSrcFullPath += "doc";
                    strSrcFullPath += strFileName.ToString();
	                strSrcFullPath += "\\";

	                /// version number...
	                strSrcFullPath += "version";
                    strSrcFullPath += htlbSrcData["DocId"].ToString();
		            strSrcFullPath += "\\";
	                //strSrcFullPath += htlbSrcData["FileName"].ToString();
                    lblnStatus = CopyDirectory(pstrTrialName,strSrcFullPath, strDestFullPath, true);

                   return lblnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return false;
            }
            finally
            {
                objDBHelper = null;
            }
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CopyDirectory
        Description   : This Method is used to copy the Directory files
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
       private bool CopyDirectory(string pstrTrialName, string pstrSourcePath, string pstrDestinationPath, bool pblnOverWriteExisting)  
       {  
           bool lblnStatus = false;  
           try  
           {  
               pstrSourcePath = pstrSourcePath.EndsWith(@"\") ? pstrSourcePath : pstrSourcePath + @"\";  
               pstrDestinationPath = pstrDestinationPath.EndsWith(@"\") ? pstrDestinationPath : pstrDestinationPath + @"\";  
  
               if (Directory.Exists(pstrSourcePath))  
               {  
                   if (Directory.Exists(pstrDestinationPath) == false)  
                       Directory.CreateDirectory(pstrDestinationPath);  
  
                  foreach (string fls in Directory.GetFiles(pstrSourcePath))  
                   {  
                       FileInfo flinfo = new FileInfo(fls);  
                       flinfo.CopyTo(pstrDestinationPath + flinfo.Name, pblnOverWriteExisting);  
                   }  
                   foreach (string drs in Directory.GetDirectories(pstrSourcePath))  
                   {  
                       DirectoryInfo drinfo = new DirectoryInfo(drs);
                       if (CopyDirectory(pstrTrialName, drs, pstrDestinationPath + drinfo.Name, pblnOverWriteExisting) == false)  
                           lblnStatus = false;  
                   }  
               }  
               lblnStatus = true;  
           }  
           catch (Exception ex)  
           {
               AccLogHandler.LogException(pstrTrialName, ex);
               lblnStatus = false;  
           }  
           return lblnStatus;  
       }  


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : IsFileExist
        Description   : This Method is used to check if the file exist
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private int IsFileExist(string pstrTrialName, string pstrFileName, string pstrDestFldId)
        {
            string lstrSQL = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                lstrSQL = "SELECT COUNT(*) FROM DOCUMENTVERSION WHERE FOLDERID = '"+ pstrDestFldId+"' AND DELETED = 'N' AND FILENAME = '"+ pstrFileName +"'";
                return Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return 0;
            }
            finally
            {
                objDBHelper = null;
            }
        }


      /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : Walkin2ParentNest
      Description   : This Method is used to walk in to Parent Nest to check if any folder already exist
      Author        : R.SaravanaPerumal
      Arguments     : 
      Returns       : bool
      --------------------------------------------------------------------------------------------------------------------------------
      */
        private bool Walkin2ParentNest(string pstrTrialName, string pstrSrcFolderId, string pstrDestFolderId)
        {
            string lstrSQL = string.Empty;
            bool lblnStatus = true;
            bool lblnNestStatus = false;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            DataTable dtblSrcFolder = new DataTable();
            
            try
            {
                lstrSQL = "SELECT FOLDERID FROM FOLDER WHERE DELETED ='N' AND FOLDERID != PARENTFOLDERID AND  PARENTFOLDERID =  " + pstrSrcFolderId;
                dtblSrcFolder = objDBHelper.FillDataTable(lstrSQL);
                if (dtblSrcFolder.Rows.Count > 0)
                {
                    foreach (DataRow dRow in dtblSrcFolder.Rows)
                    {
                        if (dRow["FOLDERID"].ToString() == pstrDestFolderId)
                        {
                            lblnStatus = false;
                            break;
                        }
                        lblnNestStatus = Walkin2ParentNest(pstrTrialName, dRow["FOLDERID"].ToString(), pstrDestFolderId);
                        if (!lblnNestStatus)
                        {
                            lblnStatus = false;
                            break;
                        }

                    }
                }
                return lblnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : IsCopyMoveValid
        Description   : This Method is used to Check if the Move is valid
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool IsCopyMoveValid(string pstrTrialName, string pstrFolderName, string pstrLoginId, string pstrActionType, string pstrSessionID, string pstrDestFolderId, string pstrDestSiteID, int pintDestHeight)
        {
            string lstrSQL = string.Empty;
            bool lblnStatus = true;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            DataTable dtblCopyFolder = new DataTable();
            string lstrSrcFolderId = string.Empty;
            string lstrSrcSiteId = string.Empty;
            string lstrParentFldId = string.Empty;
            string strError = string.Empty;
            try
            {
                lstrSQL = "SELECT FOLDERID,SITEID FROM CLIPPBOARD WHERE DOCID IS NULL AND SESSIONID = '" + pstrSessionID + "'";
                dtblCopyFolder = objDBHelper.FillDataTable(lstrSQL);
                if (dtblCopyFolder.Rows.Count > 0)
                {
                    foreach (DataRow dRow in dtblCopyFolder.Rows)
                    {
                        lstrSrcFolderId = dRow["FOLDERID"].ToString();
                        lstrSrcSiteId = dRow["SITEID"].ToString();

                        if (lstrSrcFolderId == pstrDestFolderId.ToString())
                        {
                            lblnStatus = false;
                            break;
                        }
                        if ((pstrDestFolderId.ToString() == "") && (lstrSrcSiteId == Convert.ToString(pstrDestSiteID)))
                        {
                            lblnStatus = false;
                            break;
                        }

                        lstrParentFldId = GetParentFolderID(pstrTrialName, lstrSrcFolderId);

                        if (Convert.ToString(pstrDestFolderId) == lstrParentFldId)
                        {
                            lblnStatus = false;
                            break;
                        }

                        if (lstrSrcFolderId != string.Empty)
                        {
                            lblnStatus = Walkin2ParentNest(pstrTrialName, lstrSrcFolderId, pstrDestFolderId);
                            if (!lblnStatus)
                                break;
                        }
                    }
                }

                return lblnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : IsDuplicateNames
       Description   : This Method is used to Check if the Move is valid
       Author        : R.SaravanaPerumal
       Arguments     : 
       Returns       : bool
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private bool IsDuplicateNames(string pstrTrialName, string pstrFolderName, string pstrLoginId, string pstrActionType, string pstrSessionID, string pstrDestFolderId, string pstrDestSiteID, int pintDestHeight)
        {
            string lstrSQL = string.Empty;
            bool lblnStatus = true;
            int lintCount = 0;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            DataTable dtblCopyFolder = new DataTable();
            string lstrSrcFolderId = string.Empty;
            string lstrSrcDocId = string.Empty;
            string lstrParentFldId = string.Empty;
            string lstrFileName = string.Empty;
            string lstrFolderName = string.Empty;
            string strError = string.Empty;
            try
            {
                lstrSQL = "SELECT DOCID,FOLDERID FROM CLIPPBOARD WHERE SESSIONID = '" + pstrSessionID + "'";
                dtblCopyFolder = objDBHelper.FillDataTable(lstrSQL);
                if (dtblCopyFolder.Rows.Count > 0)
                {
                    foreach (DataRow dRow in dtblCopyFolder.Rows)
                    {
                        lstrSrcFolderId = dRow["FOLDERID"].ToString();
                        lstrSrcDocId = dRow["DOCID"].ToString();

                        if (lstrSrcDocId != string.Empty)
                        {
                            if (pstrDestFolderId != string.Empty)
                            {
                                lstrFileName = TakeFileName(pstrTrialName, lstrSrcDocId);
                                if (lstrFileName == string.Empty)
                                {
                                    lblnStatus = false;
                                    break;
                                }
                                lintCount = IsFileExist(pstrTrialName, lstrFileName, pstrDestFolderId);
                                if (lintCount > 0)
                                {
                                    lblnStatus = false;
                                    break;
                                }
                            }

                        }
                        else
                        {
                            lstrFolderName = TakeFolderName(pstrTrialName, lstrSrcFolderId);
                            if (lstrFolderName == string.Empty)
                            {
                                lblnStatus = false;
                                break;
                            }
                            lintCount = IsFolderExist(pstrTrialName, lstrFolderName,pstrDestSiteID, pstrDestFolderId);
                            if (lintCount > 0)
                            {
                                lblnStatus = false;
                                break;
                            }

                        }
                       
                    }
                }

                return lblnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
            finally
            {
                objDBHelper = null;
            }
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : OperateParentNest
        Description   : This Method is used to Operate the copy for parent and subfolders
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool OperateParentNest(string pstrTrialName, string pstrLoginId, string pstrSrcFolderID, string pstrSrcSiteID, string pstrSrcDocID, string pstrSrcOpFlag, string pstrFolderName, string pstrDestFolderId, string pstrDestSiteID, string pintDestHeight, string pstrBasePath, string pstrIsParentFolder)
        {
            string lstrSQL = string.Empty;
            string lstrSiteIDSQL = string.Empty;
            bool lblnStatus = true;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            Hashtable htblSrcDetails = new Hashtable();
            Hashtable htblDestDetails = new Hashtable();
            DataTable dtblFolder = new DataTable();
            try
            {
                // Source Details
                htblSrcDetails["FolderId"] = pstrSrcFolderID;
                htblSrcDetails["SiteId"] = pstrSrcSiteID;
                htblSrcDetails["DocId"] = pstrSrcDocID;
                htblSrcDetails["OprFlag"] = pstrSrcOpFlag;


                // Destination Details
                htblDestDetails["FolderId"] = pstrDestFolderId;
                htblDestDetails["SiteId"] = pstrDestSiteID;
                htblDestDetails["BasePath"] = pstrBasePath;


                if (pstrSrcSiteID == "")
                    lstrSiteIDSQL = " AND SITEID IS NULL";
                else
                    lstrSiteIDSQL = " AND SITEID = '" + pstrSrcSiteID + "'";

                lstrSQL = "SELECT FOLDERID FROM FOLDER WHERE DELETED ='N' AND FOLDERID != PARENTFOLDERID AND  PARENTFOLDERID = " + pstrSrcFolderID + lstrSiteIDSQL;
                dtblFolder = objDBHelper.FillDataTable(lstrSQL);

                lblnStatus = OperateChildNest(pstrTrialName,pstrLoginId, htblSrcDetails, htblDestDetails, pstrIsParentFolder, pstrBasePath);

                if (dtblFolder.Rows.Count > 0)
                {
                    foreach (DataRow dRow in dtblFolder.Rows)
                    {
                        lblnStatus = OperateParentNest(pstrTrialName, pstrLoginId, dRow["FOLDERID"].ToString(), pstrSrcSiteID, pstrSrcDocID, pstrSrcOpFlag, pstrFolderName, htblDestDetails["FolderId"].ToString(), pstrDestSiteID, pintDestHeight, pstrBasePath, pstrIsParentFolder);
                    }
                }

                return lblnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : OperateChildNest
      Description   : This Method is used to operate child copy details
      Author        : R.SaravanaPerumal
      Arguments     : 
      Returns       : bool
      --------------------------------------------------------------------------------------------------------------------------------
      */
        private bool OperateChildNest(string pstrTrialName, string pstrLoginId, Hashtable htblSrcDetails, Hashtable htblDestDetails, string pstrIsParentFolder, string pstrBasePath)
        {
            bool lblnStatus = true;
            int lintNewFolderID = 0;
            int lintStatus = 0;
            DataTable dtblFolderDetails = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            string lstrSiteIDSQL = string.Empty;
            DataTable dtblChildNest = new DataTable();
            string lstrLevel = string.Empty;
            string lstrUpdateQry = string.Empty;


            string lstrSQL = string.Empty;
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL = "SELECT DOCID_SEQ.NEXTVAL NEXTVERID FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL = "SELECT NEXT VALUE FOR DOCID_SEQ";

                lintNewFolderID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));
                dtblFolderDetails = GetFolderInfo(pstrTrialName, htblSrcDetails["FolderId"].ToString());
                lblnStatus = CreateFolder(pstrTrialName, pstrLoginId, Convert.ToString(lintNewFolderID), htblDestDetails["FolderId"].ToString(),htblDestDetails["SiteId"].ToString(), dtblFolderDetails, htblSrcDetails["OprFlag"].ToString(), pstrIsParentFolder, ref lstrLevel);
                if (lblnStatus)
                {
                    htblDestDetails["FolderId"] = lintNewFolderID;                
                }
                if (htblSrcDetails["SiteId"].ToString() == "")
                    lstrSiteIDSQL = "AND SITEID IS NULL";
                else
                    lstrSiteIDSQL = "AND SITEID = '" + htblSrcDetails["SiteId"].ToString() + "'";

                if (htblSrcDetails["OprFlag"].ToString() == "c")
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSQL = "SELECT GETLATESTVERID(DOCID) DOCID FROM DOCUMENTVERSION  WHERE PARENTDOCID = DOCID AND DELETED = 'N' AND FOLDERID = " + htblSrcDetails["FolderId"].ToString();
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSQL = "SELECT dbo.GETLATESTVERID(DOCID) DOCID FROM DOCUMENTVERSION  WHERE PARENTDOCID = DOCID AND DELETED = 'N' AND FOLDERID = " + htblSrcDetails["FolderId"].ToString(); // SQL Server 
                }
                else if (htblSrcDetails["OprFlag"].ToString() == "m")
                {
                    lstrSQL = "SELECT DOCID FROM DOCUMENTVERSION WHERE PARENTDOCID = DOCID  AND DELETED = 'N' AND FOLDERID = " + htblSrcDetails["FolderId"].ToString();
                }

                dtblChildNest = objDBHelper.FillDataTable(lstrSQL);

                if (dtblChildNest.Rows.Count > 0)
                {
                    foreach (DataRow dRow in dtblChildNest.Rows)
                    {
                        if (dRow["DOCID"].ToString() != "" && htblSrcDetails["OprFlag"].ToString() == "c")
                        {
                            HandleCopy(pstrTrialName, pstrLoginId, htblSrcDetails["FolderId"].ToString(), htblSrcDetails["SiteId"].ToString(), dRow["DOCID"].ToString(), htblSrcDetails["OprFlag"].ToString(), dtblFolderDetails.Rows[0]["NAME"].ToString(), Convert.ToString(lintNewFolderID), htblDestDetails["SiteId"].ToString(), lstrLevel, pstrBasePath);
                        }
                        else if (dRow["DOCID"].ToString() != "" && htblSrcDetails["OprFlag"].ToString() == "m")
                        {
                            HandleMove(pstrTrialName, pstrLoginId, htblSrcDetails["FolderId"].ToString(), htblSrcDetails["SiteId"].ToString(), dRow["DOCID"].ToString(), htblSrcDetails["OprFlag"].ToString(), dtblFolderDetails.Rows[0]["NAME"].ToString(), Convert.ToString(lintNewFolderID), htblDestDetails["SiteId"].ToString(), lstrLevel, pstrBasePath, false);
                        }

                    }
                }
                if(htblSrcDetails["OprFlag"].ToString() == "m")
		        {
			        lstrUpdateQry = "UPDATE FOLDER SET DELETED = 'Y' WHERE FOLDERID = '"+ htblSrcDetails["FolderId"].ToString() +"'";
                    lstrUpdateQry += " AND PARENTFOLDERID <> '" + htblSrcDetails["FolderId"].ToString() + "'";
                    if (htblSrcDetails["SiteId"].ToString() != "")
                    {
                        lstrUpdateQry += " AND SITEID = " + htblSrcDetails["SiteId"].ToString();
                    }
			        lintStatus = objDBHelper.ExecuteNonQuery(lstrUpdateQry);
                    if (lintStatus <= 0)
                        lblnStatus = false;
  		        }		
                return lblnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
            finally
            {
                objDBHelper = null;
            }

        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : CreateFolder
       Description   : This Method is used to create a folder
       Author        : R.SaravanaPerumal
       Arguments     : 
       Returns       : bool
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private bool CreateFolder(string pstrTrialName, string pstrLoginId, string pstrNewFolderID, string pstrDestFolderId, string pstrDestSiteId, DataTable dtblFolderDetails, string pstrOprFlag, string pstrIsParentFolder, ref string lstrLevel)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            DataTable dtblFolderInfo = new DataTable();
            string strSCDateTime = TimeZoneUtility.GetUTC();
            StringBuilder lstrInstQuery = new StringBuilder();
            IDbConnection dconDocument = objDBHelper.GetConnObject();
            IDbTransaction dtrDocument = dconDocument.BeginTransaction();
            bool lblnStatus = true;
            string lstrFileName = string.Empty;
            string lstrNewFolderName = string.Empty;
            string lstrParentFolderId = string.Empty;
            int lintQueryStatus = 0;
            string lstrClientID = string.Empty;
            string lstrSQL = string.Empty;
            try
            {
                Login objLogin=new Login();
                lstrClientID = objLogin.GetClientIDByTrialName(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrSQL = "SELECT DECODE(MAX(GETFOLDERPATH(FOLDERID)),'',MAX(GETDOCPATH(FOLDERID)),':',MAX(GETDOCPATH(FOLDERID)),MAX(GETFOLDERPATH(FOLDERID)))";
                    lstrSQL += "FILENAME FROM FOLDER WHERE FOLDERID IN(SELECT FOLDERID FROM CLIPPBOARD C,CTADMIN..SESSIONINFO S WHERE C.SESSIONID=S.SESSIONID AND LOGINID='" + pstrLoginId + "' AND S.CLIENTID=" + lstrClientID + ")";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrSQL = " SELECT CASE MAX(dbo.GETFOLDERPATH(FOLDERID)) WHEN '' THEN MAX(dbo.GETDOCPATH(FOLDERID))";
                    lstrSQL += " WHEN ':' THEN MAX(dbo.GETDOCPATH(FOLDERID)) ELSE MAX(dbo.GETFOLDERPATH(FOLDERID)) END AS ";
                    lstrSQL += " FILENAME FROM FOLDER WHERE FOLDERID IN(SELECT FOLDERID FROM CLIPPBOARD C,CTADMIN..SESSIONINFO S WHERE C.SESSIONID=S.SESSIONID AND LOGINID='" + pstrLoginId + "' AND S.CLIENTID=" + lstrClientID + ")";
                }
                lstrFileName = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));

                if (pstrIsParentFolder == "True")
                {
                    lstrNewFolderName = GetFolderName(pstrTrialName, pstrDestFolderId, pstrDestSiteId, dtblFolderDetails.Rows[0]["NAME"].ToString());
                    pstrIsParentFolder = "False";
                }
                if (pstrDestFolderId != "")
                {
                    lstrLevel = GetLevel(pstrTrialName, pstrDestFolderId);
                    lstrParentFolderId = pstrDestFolderId;
                }
                else
                {
                    lstrParentFolderId = pstrNewFolderID;
                }

                if (pstrDestSiteId == "")
                    pstrDestSiteId = null;

                lstrInstQuery.Append("INSERT INTO FOLDER(FOLDERID,NAME,SITEID,CREATEDTIME,PARENTFOLDERID,HEIGHT,DELETED,CREATORNAME) VALUES('");

                lstrInstQuery.Append(pstrNewFolderID);
                lstrInstQuery.Append("','");
                lstrInstQuery.Append(lstrNewFolderName);
                lstrInstQuery.Append("',");
                lstrInstQuery.Append(pstrDestSiteId + ",");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrInstQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");

                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrInstQuery.Append("convert(datetime,'" + strSCDateTime + "'),");

                lstrInstQuery.Append(lstrParentFolderId);
                lstrInstQuery.Append(",");
                lstrInstQuery.Append(lstrLevel);
                lstrInstQuery.Append(",'N',");
                lstrInstQuery.Append("'" + pstrLoginId + "')");

                lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString(), dtrDocument);
                               

                if (lblnStatus)
                {
                    lstrSQL = "UPDATE FOLDER SET LASTMODIFIED =";
                     if (Configuration.DefaultConnection.ToUpper() == strOracle)
                          lstrSQL += "to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                     else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSQL += "convert(datetime,'" + strSCDateTime + "')";

                     lstrSQL += " WHERE FOLDERID = " + pstrDestFolderId;
                     lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrSQL, dtrDocument);
                }

                if (lblnStatus)
                    dtrDocument.Commit();

                lblnStatus = AuditFolders(pstrTrialName, pstrLoginId, pstrDestSiteId, pstrNewFolderID, pstrOprFlag, strSCDateTime, lstrFileName, pstrDestFolderId);

                return lblnStatus;
            }
            catch (Exception ex)
            {
                dtrDocument.Rollback();
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
            finally
            {
                objDBHelper = null;
            }
        }


        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : AuditFolders
       Description   : This Method is used to enter audit trail details
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : bool
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private bool AuditFolders(string pstrTrialName, string pstrLoginId, string pstrDestSiteId, string pstrNewFolderID, string pstrOprFlag, string strSCDateTime, string lstrFileName, string pstrDestFolderId)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            StringBuilder lstrInstQuery = new StringBuilder();
            string lstrSQL = string.Empty;
            string lstrFolderPath = string.Empty;
            string lstrComments = string.Empty;
            string lstrSiteId = string.Empty;
            string lstrActionFlag = string.Empty;
            bool lblnStatus = true;
            int lintQueryStatus = 0;

            try
            {
                if (pstrOprFlag == "c")
                    lstrActionFlag = "Copy";
                else if (pstrOprFlag == "m")
                    lstrActionFlag = "Move";


                if (pstrOprFlag == "c" || pstrOprFlag == "m")
                {
                    lstrFolderPath = GetFolderPath(pstrTrialName, pstrDestFolderId, pstrDestSiteId);
                    if (pstrDestSiteId == "")
                    {
                        lstrComments = "From global";
                        lstrSiteId = "''";
                    }
                    else
                    {
                        lstrComments = "From " + lstrFileName;
                        lstrSiteId = pstrDestSiteId;
                    }
                }
                else if (pstrOprFlag == "Create" || pstrOprFlag == "Delete")
	            {
		            lstrComments = "";		
	            }
	            else if (pstrOprFlag == "Modify property")
	            {
		            lstrComments += "Original name:";
		            lstrComments += lstrFileName;
	            }


                lstrInstQuery.Append("INSERT INTO DOCAUDITTRIALS(LOGINID,SITEID,FOLDERID,ACTION,REMARK,TIMESTAMP,AUDITFLAG) VALUES ('");
                lstrInstQuery.Append(pstrLoginId + "',");
                lstrInstQuery.Append(lstrSiteId + ",");
                lstrInstQuery.Append(pstrNewFolderID + ",'");
                lstrInstQuery.Append(lstrActionFlag + "','");
                lstrInstQuery.Append(lstrComments + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                   lstrInstQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                   lstrInstQuery.Append("convert(datetime,'" + strSCDateTime + "'),");
                lstrInstQuery.Append("'f')");

                lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString());
                if (lintQueryStatus <= 0)
                    lblnStatus = false;
               
                return lblnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
            finally
            {
                objDBHelper = null;
            }
        }

      /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : GetFolderPath
      Description   : This Method gets the Folder Path
      Author        : R.SaravanaPerumal
      Arguments     : 
      Returns       : string
      --------------------------------------------------------------------------------------------------------------------------------
      */
        private string GetFolderPath(string pstrTrialName,string pstrDestFolderId,string pstrDestSiteId)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            int lintPreviousFolderID = 0;
            int lintCurrentFolderID = Convert.ToInt32(pstrDestFolderId);
            string lstrQuery = string.Empty;
            string lstrFolderIds = string.Empty;
            string lstrFullPath = string.Empty;
            DataTable dtblFolderPath = new DataTable();
            try
            {
                lstrFolderIds = pstrDestFolderId;
                while (lintCurrentFolderID != lintPreviousFolderID)
                {
                    lstrQuery = "SELECT PARENTFOLDERID FROM FOLDER WHERE FOLDERID = " + lintCurrentFolderID;
                    lintPreviousFolderID = lintCurrentFolderID;
                    lintCurrentFolderID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                    lstrFolderIds = lintCurrentFolderID.ToString() + "," + lstrFolderIds;
                }
                if (pstrDestSiteId == null || pstrDestSiteId == "")
                    lstrQuery = "select name, folderid from folder where siteid is null and folderId in (" + lstrFolderIds + ")";
                else
                    lstrQuery = "select name, folderid from folder where siteid = " + pstrDestSiteId + " and folderId in (" + lstrFolderIds + ")";
                dtblFolderPath = objDBHelper.FillDataTable(lstrQuery);
                int lintPathLoop = 0;
                for (lintPathLoop = 0; lintPathLoop < dtblFolderPath.Rows.Count; lintPathLoop++)
                {
                    lstrFullPath = lstrFullPath + Convert.ToString(dtblFolderPath.Rows[lintPathLoop]["name"]) + " : ";
                }
                return lstrFullPath;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return "";
            }
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetLevel
        Description   : This Method gets the height for the new folder just before creating it
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetLevel(string pstrTrialName, string pstrDestFolderId)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            string lstrSQL = string.Empty;
            string lstrFldLevel = string.Empty;
            int lintFldLevel = 0;
            try
            {
                lstrSQL = "SELECT HEIGHT FROM FOLDER WHERE FOLDERID = '"+pstrDestFolderId+"' AND DELETED = 'N'";
                lstrFldLevel = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));

                if (lstrFldLevel != string.Empty)
                {
                    lintFldLevel = Convert.ToInt32(lstrFldLevel);
                    lintFldLevel = lintFldLevel + 1;
                    lstrFldLevel = Convert.ToString(lintFldLevel);
                }
                return lstrFldLevel;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return "";
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFolderName
        Description   : This Method is used to check if any duplicates while copying...It renames the name to next automatic number.
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetFolderName(string pstrTrialName, string pstrDestFolderId, string pstrDestSiteId, string pstrFolderName)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            DataTable dtblFolderInfo = new DataTable();
            string lstrSiteIDSQL = string.Empty;
            int lintCount = 0;
            string lstrSQL = string.Empty;
            try
            {
                if (pstrDestSiteId == "")
                    lstrSiteIDSQL = "AND SITEID IS NULL";
                else
                    lstrSiteIDSQL = "AND SITEID = '" + pstrDestSiteId + "'";

                if (pstrDestFolderId != "")
                   lstrSQL = "SELECT COUNT(*) NUM FROM FOLDER WHERE PARENTFOLDERID = '" + pstrDestFolderId + "' AND NAME LIKE '"+ pstrFolderName +" %' AND DELETED = 'N'";
                else
                    lstrSQL = "SELECT COUNT(*) NUM FROM FOLDER WHERE PARENTFOLDERID = FOLDERID AND NAME LIKE '" + pstrFolderName + " %' AND DELETED = 'N'";

                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));

                if (lintCount > 0)
                {
                    lintCount++;
                    GetFolderName(pstrTrialName, pstrDestFolderId, pstrDestSiteId, pstrFolderName + lintCount);
                }
                return pstrFolderName;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return "";
            }
            finally
            {
                objDBHelper = null;
            }
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFolderInfo
        Description   : This Method is used to get the folder details
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private DataTable GetFolderInfo(string pstrTrialName, string pstrFolderId)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            DataTable dtblFolderInfo = new DataTable();

            string lstrSQL = string.Empty;
            try
            {
                lstrSQL = "SELECT NAME,CREATEDTIME,LASTMODIFIED,SITEID FROM FOLDER WHERE FOLDERID = '" + pstrFolderId + "' AND DELETED = 'N'";
                return objDBHelper.FillDataTable(lstrSQL);

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return dtblFolderInfo;
            }
            finally
            {
                objDBHelper = null;
            }
        }

      /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : PasteClipboardInfo
      Description   : This Method is used to paste the clipboard info to destination folder
      Author        : R.SaravanaPerumal
      Arguments     : 
      Returns       : bool
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public bool PasteClipboardInfo(string pstrTrialName, string pstrFolderName, string pstrLoginId, string pstrActionType, string pstrSessionID, string pstrDestFolderId, string pstrDestSiteID, int pintDestHeight, string pstrErrorMsg, string pstrUpdateType,string pstrBasePath,ref string strError)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection dconDocument = objDBHelper.GetConnObject();
            //IDbTransaction dtrDocument = dconDocument.BeginTransaction();
            DataTable dtblCopyFolder = new DataTable();
            DataTable dtblSourceDocDetails = new DataTable();
            DataTable dtblDestFolder = new DataTable();
            DataTable dtblParentFolder = new DataTable();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strSrcSiteId = string.Empty;
            string strDestSiteId = string.Empty;
            string lstrQuery = string.Empty;
            string lstrSQL = string.Empty;
            bool lblnStatus = false;
            string lstrIsParentFolder = string.Empty;
            string lstrSrcFolderID = string.Empty;
            string lstrSrcSiteID = string.Empty;
            string lstrSrcDocID = string.Empty;
            string lstrSrcOpFlag = string.Empty;


            StringBuilder lstrInstQuery = new StringBuilder();
            

            string strSQL = string.Empty;
            try
            {
                strSQL = "SELECT SITEID,FOLDERID,DOCID,OPRFLAG FROM CLIPPBOARD WHERE SESSIONID = '" + pstrSessionID + "' ORDER BY DOCID";
                dtblSourceDocDetails = objDBHelper.FillDataTable(strSQL);

                if (dtblSourceDocDetails.Rows.Count > 0)
                {
                    foreach(DataRow dRow in dtblSourceDocDetails.Rows)
                    {
                        strSrcSiteId = dRow["SITEID"].ToString();
                        strDestSiteId = pstrDestSiteID;
                        if (strSrcSiteId == "" && strDestSiteId == "")
                        {
                            strError = "site to global"; 
                        }
                        if (dRow["OPRFLAG"].ToString() == "m" || dRow["OPRFLAG"].ToString() == "c")
                        {
                            lblnStatus = IsCopyMoveValid(pstrTrialName, pstrFolderName, pstrLoginId, pstrActionType, pstrSessionID, pstrDestFolderId, pstrDestSiteID, pintDestHeight);
                           if (!lblnStatus)
                               break;
                        }
                     }
                    if(!lblnStatus)
                        return lblnStatus;
                }
                // Checking for Duplicate Names

                lblnStatus = IsDuplicateNames(pstrTrialName, pstrFolderName, pstrLoginId, pstrActionType, pstrSessionID, pstrDestFolderId, pstrDestSiteID, pintDestHeight);
                if (!lblnStatus)
                {
                    strError = "Duplicate Exist";
                    return false;
                }

                foreach (DataRow dRowDL in dtblSourceDocDetails.Rows)
                {
                    lstrSrcFolderID = dRowDL["FOLDERID"].ToString();
                    lstrSrcSiteID = dRowDL["SITEID"].ToString();
                    lstrSrcDocID = dRowDL["DOCID"].ToString();
                    lstrSrcOpFlag = dRowDL["OPRFLAG"].ToString();

                    if (lstrSrcOpFlag == "c")
                    {
                        if (lstrSrcDocID != string.Empty)
                        {
                            if (lstrSrcFolderID != string.Empty)
                            {
                                HandleCopy(pstrTrialName, pstrLoginId, lstrSrcFolderID, lstrSrcSiteID, lstrSrcDocID, lstrSrcOpFlag, pstrFolderName, pstrDestFolderId, pstrDestSiteID, Convert.ToString(pintDestHeight), pstrBasePath);
                            }

                        }
                        else
                        {
                            lstrIsParentFolder = "True";
                            lblnStatus = OperateParentNest(pstrTrialName, pstrLoginId, lstrSrcFolderID, lstrSrcSiteID, lstrSrcDocID, lstrSrcOpFlag, pstrFolderName, pstrDestFolderId, pstrDestSiteID, Convert.ToString(pintDestHeight), pstrBasePath, lstrIsParentFolder);
                        }
                    }
                    else if (lstrSrcOpFlag == "m")
                    {
                        if (lstrSrcDocID != string.Empty)
                        {
                            if (lstrSrcFolderID != string.Empty)
                            {
                                HandleMove(pstrTrialName, pstrLoginId, lstrSrcFolderID, lstrSrcSiteID, lstrSrcDocID, lstrSrcOpFlag, pstrFolderName, pstrDestFolderId, pstrDestSiteID, Convert.ToString(pintDestHeight), pstrBasePath,false);
                            }

                        }
                        else
                        {
                            lstrIsParentFolder = "True";
                            lblnStatus = OperateParentNest(pstrTrialName, pstrLoginId, lstrSrcFolderID, lstrSrcSiteID, lstrSrcDocID, lstrSrcOpFlag, pstrFolderName, pstrDestFolderId, pstrDestSiteID, Convert.ToString(pintDestHeight), pstrBasePath, lstrIsParentFolder);
                        }

                    }
                }
                
                return lblnStatus;
            }
            catch (Exception ExGetPermissions)
            {
                //dtrDocument.Rollback();
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
                return false;
            }
            finally
            {
                objDBHelper = null;
            }
        }

        #region GetDocVersions
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetDocVersions
        Description   : This Method is used to get all the document versions
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetDocVersions(string pstrTrialName, string pintFolderID, string pintParentDocId)
        {
            DataTable dtblDocument = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            string lstrQuery = string.Empty;

            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrQuery = "SELECT D.DOCID,D.NAME,D.FILENAME,D.FOLDERID,D.VERSIONCOMMENTS,";
                    lstrQuery += " D.VERSION,TO_CHAR(D.DATEUPLOADED,'mm/dd/yyyy hh24:mi:ss') AS UPLOADEDDATE,";
                    lstrQuery += " D.UPLOADEDBY,D.DELETED,TO_CHAR(D.DATEDELETED,'mm/dd/yyyy hh24:mi:ss'),";
                    lstrQuery += " D.REVNO,C.CHECKSTATE FROM DOCUMENTVERSION D, DOCCHECKOUT C WHERE ";
                    lstrQuery += "D.DOCID=C.DOCID(+) AND D.FOLDERID = "+pintFolderID+" AND D.DELETED ='N' AND D.PARENTDOCID = "+pintParentDocId+" ORDER BY D.DOCID DESC";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrQuery = "SELECT D.DOCID,D.NAME,D.FILENAME,D.FOLDERID,D.VERSIONCOMMENTS, ";
                    lstrQuery += "D.VERSION,CONVERT(VARCHAR,D.DATEUPLOADED,101)+' '+CONVERT(VARCHAR,D.DATEUPLOADED,108) AS UPLOADEDDATE, ";
                    lstrQuery += "D.UPLOADEDBY,D.DELETED,CONVERT(VARCHAR,D.DATEDELETED,101)+' '+CONVERT(VARCHAR,D.DATEDELETED,108), ";
                    lstrQuery += "D.REVNO,C.CHECKSTATE FROM DOCUMENTVERSION D LEFT OUTER JOIN  DOCCHECKOUT C  ON  D.DOCID  = C.DOCID WHERE D.FOLDERID = " + pintFolderID;
                    lstrQuery += " AND D.DELETED ='N' AND D.PARENTDOCID = " + pintParentDocId + " ORDER BY D.DOCID DESC";
                }

                return objDBHelper.FillDataTable(lstrQuery);
               
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPermissions);
                return dtblDocument;
            }
            finally
            {
                objDBHelper = null;
            }
        }
        #endregion

        #region GetDocProperties
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetDocProperties
        Description   : This Method is used to get the document properties
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetDocProperties(string pstrTrialName, string pintParentDocId, string pstrFileName)
        {
            DataTable dtblDocument = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            string lstrQuery = string.Empty;
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrQuery = "SELECT TO_CHAR(DATEUPLOADED,'mm/dd/yyyy hh24:mi:ss') AS UPLOADED,TO_CHAR(DATEDELETED,'mm/dd/yyyy hh24:mi:ss') AS DELETED, VERSION, UPLOADEDBY FROM";
                    lstrQuery += " DOCUMENTVERSION WHERE DOCID = (SELECT MAX(DOCID) FROM DOCUMENTVERSION WHERE PARENTDOCID = "+ pintParentDocId+" )";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrQuery = "SELECT CONVERT(VARCHAR,DATEUPLOADED,110)+' '+CONVERT(VARCHAR,DATEUPLOADED,108) UPLOADED, ";
                    lstrQuery += "CONVERT(VARCHAR,DATEDELETED,110)+' '+CONVERT(VARCHAR,DATEDELETED,108) DELETED, VERSION, UPLOADEDBY FROM ";
                    lstrQuery += "DOCUMENTVERSION WHERE DOCID =(SELECT MAX(DOCID) FROM DOCUMENTVERSION WHERE PARENTDOCID=" + pintParentDocId+" )";
                }

                dtblDocument = objDBHelper.FillDataTable(lstrQuery);

                if (dtblDocument.Rows.Count > 0)
                    return dtblDocument;
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        lstrQuery = "SELECT TO_CHAR(DATEUPLOADED,'mm/dd/yyyy hh24:mi:ss') AS UPLOADED,TO_CHAR(DATEDELETED,'mm/dd/yyyy hh24:mi:ss') AS DELETED, VERSION, UPLOADEDBY FROM";
                        lstrQuery += " DOCUMENTVERSION  WHERE FOLDERID = " + pintParentDocId + " AND FILENAME = '" + pstrFileName + "' ORDER BY UPLOADED DESC";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        lstrQuery = "SELECT CONVERT(VARCHAR,DATEUPLOADED,110)+' '+CONVERT(VARCHAR,DATEUPLOADED,108) AS UPLOADED, ";
                        lstrQuery += "CONVERT(VARCHAR,DATEDELETED,110)+' '+CONVERT(VARCHAR,DATEDELETED,108), VERSION, UPLOADEDBY FROM ";
                        lstrQuery += "DOCUMENTVERSION  WHERE FOLDERID =  " + pintParentDocId + " AND FILENAME = '" + pstrFileName + "' ORDER BY UPLOADED DESC";
                    }
                    dtblDocument = objDBHelper.FillDataTable(lstrQuery);
                }
                return dtblDocument;
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPermissions);
                return dtblDocument;
            }
            finally
            {
                objDBHelper = null;
            }
        }
        #endregion


        #region WriteFileToDisk
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : WriteFileToDisk
        Description   : This Method is used to write the file to disk
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool WriteFileToDisk(string pstrTrialName, int pintSiteID, int pintFolderID, string pstrBasePath, string pstrFName, string pstrDocName, string pstrAttach, string pstrVersionID, string pstrVersionNumber, string pstrFileName, FileUpload fuGlobalFile,string strType, ref string strError)
        {
            bool blnFolderExists = false;
            string strPath = string.Empty;
            string strSite = string.Empty;
            string strlFold = string.Empty;
            if (pintSiteID == 0)
                strPath = pstrBasePath + @"\GlobalFolders\" + pstrFName + @"\" + pstrDocName;
            else
            {
                strSite = "SITE" + pintSiteID;
                strPath = pstrBasePath + @"\" + strSite + @"\" + pstrFName + @"\" + pstrDocName;
            }

            try
            {
                if (pstrAttach == "N")
                    if (pstrVersionID == "")
                        if (strType != "N")
                        {
                            if (!Directory.Exists(strPath))
                                blnFolderExists = true;
                        }
                if (blnFolderExists)
                {
                    strError = "True";
                    return false;
                }
                else
                {
                    if (pintSiteID == 0)
                    {
                        if (Directory.Exists(pstrBasePath) == false)
                            Directory.CreateDirectory(pstrBasePath);
                        //if there is no directory
                        if (Directory.Exists(pstrBasePath + @"\GlobalFolders") == false)
                            Directory.CreateDirectory(pstrBasePath + @"\GlobalFolders");
                        //if there is no directory with the Folder name
                        if (Directory.Exists(pstrBasePath + @"\GlobalFolders\" + pstrFName) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\GlobalFolders" + @"\" + pstrFName);
                        //if there is no directory with the document name
                        if (Directory.Exists(pstrBasePath + @"\GlobalFolders\" + pstrFName + @"\" + pstrDocName) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\GlobalFolders\" + pstrFName + @"\" + pstrDocName);
                        //if there is no directory with the version number
                        if (Directory.Exists(pstrBasePath + @"\GlobalFolders\" + pstrFName + @"\" + pstrDocName + @"\Version" + pstrVersionNumber) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\GlobalFolders\" + pstrFName + @"\" + pstrDocName + @"\Version" + pstrVersionNumber);
                        //if it is not an attachment
                        if (pstrAttach == "N")
                        {
                            strlFold = pstrBasePath + @"\GlobalFolders\" + pstrFName + @"\" + pstrDocName + @"\" + @"Version" + pstrVersionNumber;
                        }
                        else
                        {
                            strlFold = pstrBasePath + @"\GlobalFolders\" + pstrFName + @"\" + pstrDocName + @"\Version" + pstrVersionNumber + @"\Attachments";
                        }
                        //check whether Attachments directory exists
                        if (!Directory.Exists(strlFold))
                            Directory.CreateDirectory(strlFold);
                        if (File.Exists(strlFold + @"\" + pstrFileName))
                        {
                            //strAlert = "The name of the document to be imported is already in use. Please provide a different name.";
                            strError = "True";
                            return false;
                        }
                        else
                        {
                            fuGlobalFile.SaveAs(strlFold + @"\" + pstrFileName);
                            return true;
                        }
                    }
                    else
                    {
                        if (Directory.Exists(pstrBasePath + @"\" + strSite) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\" + strSite);
                        //if there is no directory with the Folder name
                        if (Directory.Exists(pstrBasePath + @"\" + strSite + @"\" + pstrFName) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\" + strSite + @"\" + pstrFName);
                        //if there is no directory with the document name
                        if (Directory.Exists(pstrBasePath + @"\" + strSite + @"\" + pstrFName + @"\" + pstrDocName) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\" + strSite + @"\" + pstrFName + @"\" + pstrDocName);
                        //if there is no directory with the version number
                        if (Directory.Exists(pstrBasePath + @"\" + strSite + @"\" + pstrFName + @"\" + pstrDocName + @"\Version" + pstrVersionNumber) == false)
                            Directory.CreateDirectory(pstrBasePath + @"\" + strSite + @"\" + pstrFName + @"\" + pstrDocName + @"\Version" + pstrVersionNumber);
                        //if it is not an attachment
                        if (pstrAttach == "N")
                        {
                            strlFold = pstrBasePath + @"\" + strSite + @"\" + pstrFName + @"\" + pstrDocName + @"\Version" + pstrVersionNumber;
                        }
                        else
                        {
                            strlFold = pstrBasePath + @"\" + strSite + @"\" + pstrFName + @"\" + pstrDocName + @"\Version" + pstrVersionNumber + @"\Attachments";
                        }
                        //check whether Attachments directory exists
                        if (!Directory.Exists(strlFold))
                            Directory.CreateDirectory(strlFold);
                        if (File.Exists(strlFold + @"\" + pstrFileName))
                        {
                            //strAlert = "The name of the document to be imported is already in use. Please provide a different name.";
                            strError = "True";
                            return false;
                        }
                        else
                        {
                            //Response.Write("<br>strlFold + pstrFileName = " + strlFold + @"\" + pstrFileName);
                            fuGlobalFile.SaveAs(strlFold + @"\" + pstrFileName);
                            return true;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
                return false;
            }
        }

        #endregion

        #region DeleteDocFromDisk()
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteDocFromDisk
        Description   : This Method is used to Delete the file from disc in case of error
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void DeleteDocFromDisk(string pstrTrialName, int gintSiteID, int pintFolderID, string pstrBasePath, string pstrFName, string pstrDocName, string pstrVersionID, string pstrVersionNumber, string pstrFileName)
        {
            string lstrDirPathToDel = string.Empty;
            string strSite = "SITE" + gintSiteID;
            try
            {
                if (pstrVersionID == "")
                {
                    if (gintSiteID == 0)
                        lstrDirPathToDel = pstrBasePath + @"\GlobalFolders\" + pstrFName + @"\" +pstrDocName;
                    else
                        lstrDirPathToDel = pstrBasePath + @"\" + strSite + @"\" + pstrFName + @"\" +pstrDocName;
                }
                else
                {
                    if (gintSiteID == 0)
                        lstrDirPathToDel = pstrBasePath + @"\GlobalFolders\" + pstrDocName + @"\Version" + pstrVersionID + @"\" + pstrFName;
                    else
                        lstrDirPathToDel = pstrBasePath + @"\" + strSite + @"\" + pstrDocName + @"\Version" + pstrVersionID + @"\" + pstrFName;
                }
                Directory.Delete(lstrDirPathToDel, true);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
        }

        #endregion
    }
}

