/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Query
File Name : Query.cs
Type : Query Interface 
Description : This class is used to display all common methods
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 20-May-2013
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
using System.Collections;
using Acceliant.GlobalizationHandler;
namespace Acceliant.CoreLibrary
{
    public class Query
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strNeedReview = string.Empty;
        public Query()
        {
        }

        public Query(string pstrNeedReview)
        {
            strNeedReview = pstrNeedReview;
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : CheckOpenQueries
       Description : This method used to check the open queries for a subject
       Author : SARANYADEVI G
       Arguments : pstrTrialName, pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrQuerylevel
       Returns : string
       --------------------------------------------------------------------------------------------------------------------------------
       */

        public string CheckOpenQueries(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrQuerylevel, ref string pstrHasQueries, ref string pstrHasAnswerQueries)
        {
            StringBuilder strQuery = new StringBuilder();
            StringBuilder strQuery1 = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(QUERYD_ALIAS.QUERYID) QRYCOUNT FROM QUERYDETAILS QUERYD_ALIAS ,");
                strQuery.Append("QUERYMASTER QUERYM_ALIAS WHERE QUERYD_ALIAS.QUERYID = QUERYM_ALIAS.QUERYID AND QueryD_Alias.CRFOBJECTID =");

                strQuery1.Length = 0;
                strQuery1.Append("SELECT COUNT(QUERYD_ALIAS.QUERYID) QRYCOUNT FROM QUERYDETAILS QUERYD_ALIAS ,");
                strQuery1.Append("QUERYMASTER QUERYM_ALIAS WHERE QUERYD_ALIAS.QUERYID = QUERYM_ALIAS.QUERYID AND QueryD_Alias.CRFOBJECTID = ");

                if (pstrQuerylevel == "0")
                {
                    strQuery.Append("'" + pstrCRFObjectID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "'");
                }
                else if (pstrQuerylevel == "1")
                {
                    strQuery.Append("'" + pstrCRFObjectID + "' AND QueryD_Alias.VISITID = '" + pstrVisitID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "' AND QueryD_Alias.VISITID = '" + pstrVisitID + "'");
                }
                else if (pstrQuerylevel == "2")
                {
                    strQuery.Append("'" + pstrCRFObjectID + "' AND QueryD_Alias.VISITID = '" + pstrVisitID + "' AND QueryD_Alias.SECTIONID ='" + pstrSectionID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "' AND QueryD_Alias.VISITID = '" + pstrVisitID + "' AND QueryD_Alias.SECTIONID ='" + pstrSectionID + "'");
                }
                else if (pstrQuerylevel == "3")
                {
                    strQuery.Append("'" + pstrCRFObjectID + "' AND QueryD_Alias.VISITID = '" + pstrVisitID + "' AND QueryD_Alias.SECTIONID ='" + pstrSectionID + "' AND QueryD_Alias.FIELDID ='" + pstrFieldID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "' AND QueryD_Alias.VISITID = '" + pstrVisitID + "' AND QueryD_Alias.SECTIONID ='" + pstrSectionID + "' AND QueryD_Alias.FIELDID ='" + pstrFieldID + "'");
                }
                else if (pstrQuerylevel == "4")
                {
                    strQuery.Append("'" + pstrCRFObjectID + "' AND QueryD_Alias.VISITID = '" + pstrVisitID + "' AND QueryD_Alias.SECTIONID ='" + pstrSectionID + "' AND QueryD_Alias.MR_ROWID ='" + pstrRowID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "' AND QueryD_Alias.VISITID = '" + pstrVisitID + "' AND QueryD_Alias.SECTIONID ='" + pstrSectionID + "' AND QueryD_Alias.MR_ROWID ='" + pstrRowID + "'");
                }
                else if (pstrQuerylevel == "5")
                {
                    strQuery.Append("'" + pstrCRFObjectID + "' AND QueryD_Alias.VISITID = '" + pstrVisitID + "' AND QueryD_Alias.SECTIONID ='" + pstrSectionID + "' AND QueryD_Alias.FIELDID ='" + pstrFieldID + "' AND QueryD_Alias.MR_ROWID ='" + pstrRowID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "' AND QueryD_Alias.VISITID = '" + pstrVisitID + "' AND QueryD_Alias.SECTIONID ='" + pstrSectionID + "' AND QueryD_Alias.FIELDID ='" + pstrFieldID + "' AND QueryD_Alias.MR_ROWID ='" + pstrRowID + "'");
                }
                strQuery.Append(" AND QueryM_Alias.STATUS IN ('A','P','S','B','Q','D','P','M','E','U','R')");
                int intResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (intResult == 0)
                {
                    pstrHasQueries = "false";

                }
                else
                {
                    pstrHasQueries = "true";

                }

                strQuery1.Append(" AND QueryM_Alias.STATUS IN('U','R')");
                int intResult1 = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery1.ToString()));

                if (intResult1 == 0)
                {
                    pstrHasAnswerQueries = "false";
                }
                else
                {
                    pstrHasAnswerQueries = "true";

                }
                return "Success";
            }
            catch (Exception ExCheckOpenQueries)
            {
                AccLogHandler.LogException(pstrTrialName, ExCheckOpenQueries);
                return null;
            }
            finally
            {
                objDBHelper = null;
            }
        }
        public bool CloseQueriesDuringLock(string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrMRRowID, string pstrFormPage, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            string strDescription = string.Empty;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            DataTable dtblQueryID = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            StringBuilder strQuery1 = new StringBuilder();
            string strSCDateTime = null;
            int intDBStatus = -1;

            try
            {
                strSCDateTime = TimeZoneUtility.GetUTC();
                dtblQueryID = new DataTable();
                // Update Query Status in QUERYMASTER table
                strQuery.Append("UPDATE QUERYMASTER SET PREVSTATUS = STATUS, STATUS = 'F' WHERE QUERYID IN ");
                strQuery.Append("(SELECT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = ");
                if (pstrFormPage == "SUBJECT")
                {
                    strDescription = "Query Closed when the subject data was locked";
                    strQuery.Append("'" + pstrCRFObjectID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "'");
                }
                else if (pstrFormPage == "VISIT")
                {
                    strDescription = "Query Closed when the visit was locked";
                    strQuery.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "'");
                }
                else if (pstrFormPage == "SECTION")
                {
                    strDescription = "Query Closed when the section was locked";
                    strQuery.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'");
                }
                else if (pstrFormPage == "FIELD")
                {
                    strDescription = "Query Closed when the field was locked";
                    strQuery.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND FIELDID = '" + pstrFieldID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND FIELDID = '" + pstrFieldID + "'");
                }
                else if (pstrFormPage == "ROW")
                {
                    strDescription = "Query closed due to locking of row";
                    strQuery.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND MR_ROWID = '" + pstrMRRowID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND MR_ROWID = '" + pstrMRRowID + "'");
                }

                strQuery.Append(")");
                intDBStatus = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                // Insert into Query Auditrail table - QUERYTRAILS
                strQuery.Length = 0;
                strQuery.Append("(SELECT DISTINCT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = ");
                strQuery.Append(strQuery1);
                strQuery.Append(")");
                dtblQueryID = pobjDBHelper.FillDataTable(strQuery.ToString());
                foreach (DataRow dRow in dtblQueryID.Rows)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES(");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strSCDateTime + "')");

                    strQuery.Append(",'" + dRow["QUERYID"].ToString() + "',");
                    strQuery.Append("'" + strDescription + "','Query Closed',");
                    strQuery.Append("'" + pstrLoginID + "')");
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                return true;
            }
            catch (Exception ExCloseQueriesDuringLock)
            {
                AccLogHandler.LogException(pstrTrialName, ExCloseQueriesDuringLock);
                return false;
            }
            finally
            {
            }
        }

        /*
        ------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : CloseQueriesDuringFreeze
        Description : to close queries during freeze
        Author : GOWRISHANKAR S
        Arguments : string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrMRRowID, string pstrFormPage, DBHelper pobjDBHelper, IDbTransaction dtrUpdate
        Returns : int
        ------------------------------------------------------------------------------------------------------------------------------------------
        */
        public bool CloseQueriesDuringFreeze(string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrMRRowID, string pstrFormPage, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            string strDescription = string.Empty;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            DataTable dtblQueryID = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            StringBuilder strQuery1 = new StringBuilder();
            string strSCDateTime = null;
            int intDBStatus = -1;

            try
            {
                strSCDateTime = TimeZoneUtility.GetUTC();
                dtblQueryID = new DataTable();
                // Update Query Status in QUERYMASTER table
                strQuery.Append("UPDATE QUERYMASTER SET PREVSTATUS = STATUS, STATUS = 'F' WHERE QUERYID IN ");
                strQuery.Append("(SELECT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = ");
                if (pstrFormPage == "SUBJECT")
                {
                    strDescription = "Query Closed when the subject data was froze";
                    strQuery.Append("'" + pstrCRFObjectID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "'");
                }
                else if (pstrFormPage == "VISIT")
                {
                    strDescription = "Query Closed when the visit was froze";
                    strQuery.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "'");
                }
                else if (pstrFormPage == "SECTION")
                {
                    strDescription = "Query Closed when the section was froze";
                    strQuery.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'");
                }
                else if (pstrFormPage == "FIELD")
                {
                    strDescription = "Query Closed when the field was froze";
                    strQuery.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND FIELDID = '" + pstrFieldID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND FIELDID = '" + pstrFieldID + "'");
                }
                else if (pstrFormPage == "ROW")
                {
                    strDescription = "Query closed due to freezing of row";
                    strQuery.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND MR_ROWID = '" + pstrMRRowID + "'");
                    strQuery1.Append("'" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND MR_ROWID = '" + pstrMRRowID + "'");
                }

                strQuery.Append(")");
                intDBStatus = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                // Insert into Query Auditrail table - QUERYTRAILS
                strQuery.Length = 0;
                strQuery.Append("(SELECT DISTINCT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = ");
                strQuery.Append(strQuery1);
                strQuery.Append(")");
                dtblQueryID = pobjDBHelper.FillDataTable(strQuery.ToString());
                foreach (DataRow dRow in dtblQueryID.Rows)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES(");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strSCDateTime + "')");

                    strQuery.Append(",'" + dRow["QUERYID"].ToString() + "',");
                    strQuery.Append("'" + strDescription + "','Query Closed',");
                    strQuery.Append("'" + pstrLoginID + "')");
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                return true;
            }
            catch (Exception ExCloseQueriesDuringLock)
            {
                AccLogHandler.LogException(pstrTrialName, ExCloseQueriesDuringLock);
                return false;
            }
        }

        /*
       ------------------------------------------------------------------------------------------------------------------------------------------
       Function Name : CloseQueriesDuringMREMissing
       Description : to close queries during freeze
       Author : venkatesan k
       Arguments : string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrMRRowID, string pstrFormPage, DBHelper pobjDBHelper, IDbTransaction dtrUpdate
       Returns : int
       ------------------------------------------------------------------------------------------------------------------------------------------
       */
        public bool CloseQueriesDuringMREMissing(string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrMRRowID, string pstrFormPage, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            string strDescription = string.Empty;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            DataTable dtblQueryID = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            StringBuilder strQuery1 = new StringBuilder();
            string strSCDateTime = null;
            int intDBStatus = -1;
            try
            {
                strSCDateTime = TimeZoneUtility.GetUTC();
                dtblQueryID = new DataTable();


                //Select the list of queries not in Closed status
                strQuery.Append("SELECT QD.QUERYID FROM QUERYDETAILS QD INNER JOIN  QUERYMASTER QM ON QD.QUERYID=QM.QUERYID  WHERE QD.CRFOBJECTID = ");
                if (pstrFormPage == "FIELD")
                {
                    strDescription = "Query Closed when the field was set Missing";
                    strQuery.Append("'" + pstrCRFObjectID + "' AND QD.VISITID = '" + pstrVisitID + "' AND QD.SECTIONID ='" + pstrSectionID + "' AND QD.FIELDID = '" + pstrFieldID + "' AND QM.STATUS <> 'F'");
                }
                else if (pstrFormPage == "ROW")
                {
                    if (pstrFieldID != string.Empty)
                    {
                        strDescription = "Query Closed When the field for the row is set as Missing";
                        strQuery.Append("'" + pstrCRFObjectID + "' AND QD.VISITID = '" + pstrVisitID + "' AND QD.SECTIONID ='" + pstrSectionID + "' AND QD.MR_ROWID = '" + pstrMRRowID + "' AND QD.FIELDID ='" + pstrFieldID + "' AND QM.STATUS <> 'F'");
                    }
                    else
                    {
                        strDescription = "Query Closed When the given row is set as Missing";
                        strQuery.Append("'" + pstrCRFObjectID + "' AND QD.VISITID = '" + pstrVisitID + "' AND QD.SECTIONID ='" + pstrSectionID + "' AND QD.MR_ROWID = '" + pstrMRRowID + "' AND QM.STATUS <> 'F'");
                    }
                }

                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParam, dtrUpdate);
                dtblQueryID.Load(objIDReader);
                objIDReader.Close();
                // dtblQueryID = pobjDBHelper.FillDataTable(strQuery.ToString());

                //Update the query to close status and insert to querytrials
                foreach (DataRow dRow in dtblQueryID.Rows)
                {
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE QUERYMASTER SET PREVSTATUS = STATUS, STATUS = 'F' WHERE QUERYID = '" + dRow["QUERYID"].ToString() + "'");
                    intDBStatus = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES(");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strSCDateTime + "')");

                    strQuery.Append(",'" + dRow["QUERYID"].ToString() + "',");
                    strQuery.Append("'" + strDescription + "','Query Closed',");
                    strQuery.Append("'" + pstrLoginID + "')");
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                return true;

            }
            catch (Exception ExCloseQueriesDuringLock)
            {
                throw ExCloseQueriesDuringLock;
            }
        }
        public bool BulkSubjectQueryClose(string pstrTrialName, string pstrLoginID, string pstrSiteID, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            string strSiteID = string.Empty;
            string strCRFObjectID = string.Empty;
            string strQueryID = string.Empty;
            DataTable dtblCRFObjectID = new DataTable();
            DataTable dtblQryID = new DataTable();
            string[] QryID1;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM CRFDATA WHERE SITEID IN(" + pstrSiteID + ") AND (subjectstatus = 'Enrolled' or subjectstatus = 'Signature Required')");
                int intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                //intCount = 0;
                if (intCount == 0)
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT CRFOBJECTID FROM CRFDATA WHERE SITEID IN(" + pstrSiteID + ") ");
                    dtblCRFObjectID = objDBHelper.FillDataTable(strQuery.ToString());
                    for (int icrfobjectid = 0; icrfobjectid < dtblCRFObjectID.Rows.Count; icrfobjectid++)
                    {
                        strCRFObjectID = strCRFObjectID + dtblCRFObjectID.Rows[icrfobjectid]["CRFOBJECTID"].ToString() + ",";
                    }

                    strCRFObjectID = strCRFObjectID.TrimEnd(',');

                    strQuery.Length = 0;
                    strQuery.Append("SELECT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID IN(" + strCRFObjectID + ")");
                    dtblQryID = objDBHelper.FillDataTable(strQuery.ToString());
                    for (int iQryid = 0; iQryid < dtblQryID.Rows.Count; iQryid++)
                    {
                        strQueryID = strQueryID + dtblQryID.Rows[iQryid]["QUERYID"].ToString() + ",";
                    }
                    strQueryID = strQueryID.TrimEnd(',');

                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(QueryD_Alias.QUERYID)QryCount FROM QUERYDETAILS QueryD_Alias ,QUERYMASTER QueryM_Alias WHERE QueryD_Alias.QUERYID = QueryM_Alias.QUERYID AND QueryD_Alias.CRFOBJECTID in (" + strCRFObjectID + ") AND QueryM_Alias.STATUS IN ('A', 'P', 'S', 'B', 'Q', 'D', 'P','M', 'E')");
                    int intCount1 = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));

                    if (intCount1 > 0)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("UPDATE QUERYMASTER SET STATUS = 'F' WHERE QUERYMASTER.QUERYID IN(" + strQueryID + ")");
                        int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                        string tempDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
                        StringBuilder query = new StringBuilder();
                        //Audit Trial Entry
                        QryID1 = strQueryID.Split(',');
                        for (int i = 1; i <= intCount1; i++)
                        {
                            query.Length = 0;
                            query.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES( ");
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            {
                                query.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'), ");
                            }
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            {
                                query.Append("convert(datetime,'" + strUTCDateTime + "'), ");
                            }
                            query.Append("'" + QryID1[i - 1] + "', ");
                            query.Append("'Closed Query', 'Close', ");
                            query.Append("'" + pstrLoginID + "'");
                            query.Append(")");

                            int intUpdate = objDBHelper.ExecuteNonQuery(query.ToString(), dtrUpdate);
                        }
                    }
                }
                return true;
            }
            catch (Exception ExBulkSubjectQueryClose)
            {
                AccLogHandler.LogException(pstrTrialName, ExBulkSubjectQueryClose);
                return false;
            }
            finally
            {
                objDBHelper = null;
                dtblCRFObjectID.Dispose();
                dtblQryID.Dispose();
            }
        }

        public void RaiseHeaderQuery(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string pstrFieldID, string pstrFieldValue, string pstrSectionName, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            string lstrTableName = "CRF_" + pstrSectionName;
            string lstrUTCDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            string lstrFieldName = string.Empty;
            string lstrTrackHeaderFieldValue = string.Empty;
            string lstrSectionheaderFieldValue = string.Empty;
            IDbConnection objConn = null;
            try
            {
                if (pobjDBHelper == null)
                {
                    pobjDBHelper = new DBHelper(pstrTrialName);
                    objConn = pobjDBHelper.GetConnObject();
                    pobjTrans = objConn.BeginTransaction();
                }
                lstrSelectQuery = "SELECT FIELDNAME FROM ALLFIELDLIST WHERE SECTIONID = 0 AND FIELDID = " + pstrFieldID;
                lstrFieldName = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));

                lstrSelectQuery = "SELECT " + lstrFieldName + " FROM " + lstrTableName + " WHERE VISITID = 99 AND SECTIONID = 0 AND CRFOBJECTID = " + pstrCRFObjectID;
                lstrTrackHeaderFieldValue = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));

                lstrSelectQuery = "SELECT " + lstrFieldName + " FROM " + lstrTableName + " WHERE VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID + " AND CRFOBJECTID = " + pstrCRFObjectID;
                lstrSectionheaderFieldValue = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));
                if (lstrTrackHeaderFieldValue != lstrSectionheaderFieldValue)
                {
                    Acceliant.GlobalizationHandler.GlobalizationManager objGlobalization = new GlobalizationHandler.GlobalizationManager();
                    string lstrResourceDesc = string.Empty;
                    string lstrAction = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_FIELDVALUEDIFFERSFROMBASEHEADER", ref lstrResourceDesc); //"Comment";
                    RaiseQuery(pstrTrialName, pstrLoginID, "", pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID,
                                    pstrFieldID, "A", lstrAction, null, null, "--", "0", pstrFieldValue,
                                    pstrSectionName, pobjDBHelper, pobjTrans);
                }
            }
            catch (Exception exRaiseHeaderQuery)
            {
                throw exRaiseHeaderQuery;
            }
        }

        public void RaiseQuery(string pstrTrialName, string pstrLoginID, string pstrRoleID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID,
                               string pstrFieldID, string pstrQueryStatus, string pstrComments, string pstrDescription, string pstrRuleID, string pstrRuleText, string pstrMRRowID,
                               string pstrFieldValue, string pstrSectionName, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            StringBuilder lstrSelectQuery = new StringBuilder();
            string lstrUTCDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            long lQueryID = 0;
            IDbConnection objConn = null;
            bool lblnNullObjectPassed = false;
            try
            {
                if (pobjDBHelper == null)
                {
                    lblnNullObjectPassed = true;
                    pobjDBHelper = new DBHelper(pstrTrialName);
                    objConn = pobjDBHelper.GetConnObject();
                    pobjTrans = objConn.BeginTransaction();
                }
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery.Append("SELECT QUERYID_SEQ.nextval NextQueryID from dual");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery.Append("SELECT next value for QUERYID_SEQ AS NextQueryID");
                lQueryID = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSelectQuery.ToString()));
                if (pstrRuleID == null || pstrRuleID == string.Empty)
                    pstrRuleID = "NULL";

                lstrSelectQuery.Length = 0;

                lstrSelectQuery.Append("INSERT INTO QUERYMASTER(QUERYID, RULEID, QUERYDESCRIPTION, ");
                if (strNeedReview != string.Empty)
                {
                    lstrSelectQuery.Append("NEEDSREVIEW, ");
                }
                if (pstrRuleID == "NULL")
                {
                    lstrSelectQuery.Append("ROLEID, ");
                }
                lstrSelectQuery.Append("STATUS, QRYENTRYTIMESTAMP) VALUES (");
                lstrSelectQuery.Append(lQueryID);
                lstrSelectQuery.Append(",");
                lstrSelectQuery.Append(pstrRuleID);
                lstrSelectQuery.Append(",'");
                lstrSelectQuery.Append(pstrDescription);
                lstrSelectQuery.Append("','");
                if (strNeedReview != string.Empty)
                {
                    lstrSelectQuery.Append(strNeedReview);
                    lstrSelectQuery.Append("','");
                }
                if (pstrRuleID == "NULL")
                {
                    if (pstrRoleID == "" || pstrRoleID == string.Empty)
                        pstrRoleID = "0";
                    lstrSelectQuery.Append(pstrRoleID);
                    lstrSelectQuery.Append("','");
                }
                lstrSelectQuery.Append(pstrQueryStatus);
                lstrSelectQuery.Append("',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery.Append("TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery.Append("CONVERT(DATETIME,'" + lstrUTCDateTime + "',110)");
                lstrSelectQuery.Append(")");
                pobjDBHelper.ExecuteNonQuery(lstrSelectQuery.ToString(), pobjTrans);

                string[] strarrFieldIDs = pstrFieldID.Split(',');
                foreach (string strFieldID in strarrFieldIDs)
                {
                    lstrSelectQuery.Length = 0;
                    lstrSelectQuery.Append("INSERT INTO QUERYDETAILS(QUERYID, CRFOBJECTID, VISITID, SECTIONID , FIELDID, MR_ROWID, PAGENUM, ORIGINALVALUE) VALUES (");
                    lstrSelectQuery.AppendFormat("{0},{1},{2},{3},{4},", lQueryID, pstrCRFObjectID, pstrVisitID, pstrSectionID, strFieldID);
                    lstrSelectQuery.AppendFormat("{0},'{1}','{2}'", pstrMRRowID, "0", pstrFieldValue);
                    lstrSelectQuery.Append(")");
                    pobjDBHelper.ExecuteNonQuery(lstrSelectQuery.ToString(), pobjTrans);
                }
                LogQueryTrails(pstrTrialName, Convert.ToInt32(lQueryID), pstrComments, pstrDescription, pstrLoginID, pobjDBHelper, pobjTrans);
                if (lblnNullObjectPassed)
                {
                    pobjTrans.Commit();
                    objConn.Close();
                    pobjDBHelper = null;
                    pobjTrans.Dispose();
                }
            }
            catch (Exception exRaiseHeaderQuery)
            {
                if (lblnNullObjectPassed)
                {
                    pobjTrans.Rollback();
                    objConn.Close();
                    pobjDBHelper = null;
                    pobjTrans.Dispose();
                }
                throw exRaiseHeaderQuery;
            }
        }


        public void RaiseManualQuery(string pstrTrialName,string pstrLoginID ,string pstrRoleID,string pstrCRFObjectID, string pstrVisitID, string pstrSectionID,
                                    string pstrVersionID, string pstrFieldID, string pstrComments, string pstrDescription, string pstrMRRowID, string pstrFieldValue,
                                    DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                bool blnCommitFlag = false;
                if (pobjDBHelper == null)
                {
                    pobjDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                    IDbConnection objConn = pobjDBHelper.GetConnObject();
                    pobjTrans = objConn.BeginTransaction();
                    blnCommitFlag = true;
                }

                //Fixing the Raising Query Issue for both Raised and Pending
                //GetSite Type for the given Subject
                string strSiteType = string.Empty;
                GetSiteTypeForSubject(pstrCRFObjectID, pobjDBHelper, ref strSiteType);
                DataTable dtblQueryFlowStatus = new DataTable();
                GetQueryWorkFlowForSite(strSiteType, pobjDBHelper, ref dtblQueryFlowStatus);

                string lstrStatus = string.Empty;
                for (int i = 0; i < dtblQueryFlowStatus.Rows.Count; i++)
                {
                    lstrStatus = lstrStatus + dtblQueryFlowStatus.Rows[i]["STATUS"].ToString() + ",";
                }
                string strQueryStartingStatus = string.Empty;
                if (lstrStatus.Contains("P") == true)
                {
                    strQueryStartingStatus = "P";
                }
                else if (lstrStatus.Contains("A") == true)
                {
                    strQueryStartingStatus = "A";
                }

                RaiseQuery(pstrTrialName, pstrLoginID,pstrRoleID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, pstrFieldID, strQueryStartingStatus, pstrComments, pstrDescription,
                           string.Empty, string.Empty, pstrMRRowID, pstrFieldValue, string.Empty, pobjDBHelper, pobjTrans);

                if (blnCommitFlag)
                    pobjTrans.Commit();
            }
            catch (Exception ExRaiseManualQuery)
            {
                if (pobjTrans != null)
                    pobjTrans.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExRaiseManualQuery);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LogQueryTrails
        Description : To log query audit trial
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrQueryIDs, pstrDescription, pstrComments, pstrLoginID
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void LogQueryTrails(string pstrTrialName, int pintQueryID, string pstrDescription, string pstrComments, string pstrLoginID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            //DBHelper objDBHelper = new DBHelper(pstrTrialName);
            int lintExecuteResult = 0;
            string strUTCDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            try
            {
                lstrSelectQuery = "INSERT INTO QUERYTRAILS(TIMESTAMP,QUERYID,DESCRIPTION,COMMENTS,LOGINID) VALUES (";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + "to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + "convert(datetime,'" + strUTCDateTime + "')";
                lstrSelectQuery = lstrSelectQuery + "," + pintQueryID.ToString() + ",'" + pstrDescription + "','" + pstrComments + "','" + pstrLoginID + "')";
                lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
        }

        public void GetSiteTypeForSubject(string pstrCrfObjectID, DBHelper pobjDBHelper, ref string pstrSiteType)
        {
            try
            {
                String lstrSelectQuery = string.Empty;
                lstrSelectQuery = "SELECT ST.SITETYPE FROM SITE ST, CRFDATA CRF where CRF.SITEID = ST.SITEID and CRF.CRFOBJECTID = '" + pstrCrfObjectID + "'";
                pstrSiteType = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));
            }
            catch (Exception GetSiteTypeForSubject)
            {
                throw GetSiteTypeForSubject;
            }
        }

        public void GetQueryWorkFlowForSite(string pstrSiteType, DBHelper pobjDBHelper, ref DataTable pdtblQueryStatus)
        {
            try
            {
                String lstrSelectQuery = string.Empty;
                lstrSelectQuery = "SELECT DISTINCT STATUS FROM QUERYWORKFLOW WHERE ISCHECKED = 1 and TRIALTYPE in ('" + pstrSiteType + "')";
                pdtblQueryStatus = pobjDBHelper.FillDataTable(lstrSelectQuery.ToString());
            }
            catch (Exception ExGetQueryWorkFlowForSite)
            {
                throw ExGetQueryWorkFlowForSite;
            }
        }

        public void GetOpenQueriesForSubject(string pstrTrialName, string pstrCRFObjectID, string pstrSiteType, ref DataTable pdtblQueryTable)
        {
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strFinalStatus = GetFinalQueryStatus(pstrTrialName, pstrSiteType, objDBHelper);
                strSQL = " SELECT CRFOBJECTID,VISITID,SECTIONID,COUNT(*) QRYCOUNT FROM QUERYMASTER A, QUERYDETAILS B WHERE B.CRFOBJECTID='" + pstrCRFObjectID + "' AND " +
                         " A.STATUS NOT IN ('F','J', '" + strFinalStatus + "','J') AND A.QUERYID = B.QUERYID  GROUP BY CRFOBJECTID,VISITID,SECTIONID";

                pdtblQueryTable = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetOpenQueriesForSubject)
            {
                throw exGetOpenQueriesForSubject;
            }
        }

        public string GetFinalQueryStatus(string pstrTrialName, string pstrSiteType, DBHelper pobjDBHelper)
        {
            string strSQL = string.Empty;
            try
            {
                if (pobjDBHelper == null)
                    pobjDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);

                strSQL = "SELECT STATUS FROM QUERYWORKFLOW WHERE TRIALTYPE='" + pstrSiteType + "' AND ISCHECKED = 1 ORDER BY STATUSID DESC ";
                return pobjDBHelper.ExecuteScalar(strSQL).ToString();
            }
            catch (Exception exGetFinalQueryStatus)
            {
                throw exGetFinalQueryStatus;
            }
        }

        public bool IsOpenQueryExist(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSiteType)
        {
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strFinalStatus = GetFinalQueryStatus(pstrTrialName, pstrSiteType, objDBHelper);
                strSQL = " SELECT COUNT(*) FROM QUERYMASTER A, QUERYDETAILS B WHERE B.CRFOBJECTID='" + pstrCRFObjectID + "' AND " +
                         " B.VISITID='" + pstrVisitID + "' AND B.SECTIONID='" + pstrSectionID + "' AND A.STATUS NOT IN ('F','J', '" + strFinalStatus + "') AND A.QUERYID = B.QUERYID";

                return Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL)) > 0 ? true : false;
            }
            catch (Exception exIsOpenQueryExist)
            {
                throw exIsOpenQueryExist;
            }
        }
        public bool IsOpenQueryExistForSubject(string pstrTrialName, string pstrCRFObjectID, string pstrSiteType)
        {
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strFinalStatus = GetFinalQueryStatus(pstrTrialName, pstrSiteType, objDBHelper);
                strSQL = " SELECT COUNT(*) FROM QUERYMASTER A, QUERYDETAILS B WHERE B.CRFOBJECTID='" + pstrCRFObjectID + "' " +
                         " AND A.STATUS NOT IN ('F','J', '" + strFinalStatus + "') AND A.QUERYID = B.QUERYID";

                return Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL)) > 0 ? true : false;
            }
            catch (Exception exIsOpenQueryExistForSubject)
            {
                throw exIsOpenQueryExistForSubject;
            }
        }
        public void CheckOpenQueryandCloseforField(string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrMRRowID, string pstrSiteType, string pstrCloseComments, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string strSQL = string.Empty;
            string lstrUpdateSQL = string.Empty;
            string lstrQueryIDs = string.Empty;
            int lintQueryLoop = 0;
            try
            {
                DataTable ldtblQueryTable = new DataTable();
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strFinalStatus = GetFinalQueryStatus(pstrTrialName, pstrSiteType, objDBHelper);
                strSQL = " SELECT DISTINCT A.QUERYID FROM QUERYMASTER A, QUERYDETAILS B WHERE B.CRFOBJECTID='" + pstrCRFObjectID + "' " +
                         " AND A.RULEID IS NOT NULL AND A.STATUS NOT IN ('F','J', '" + strFinalStatus + "') AND A.QUERYID = B.QUERYID " +
                         " AND B.VISITID = '" + pstrVisitID + "' AND B.SECTIONID = '" + pstrSectionID + "' AND B.FIELDID = '" + pstrFieldID + "'";
                if (pstrMRRowID != "0")
                {
                    strSQL = strSQL + " AND B.MR_ROWID = " + pstrMRRowID;
                }
                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = objDBHelper.ExecuteDataReader(strSQL.ToString(), objDBParam, pobjTrans);
                ldtblQueryTable.Load(objIDReader);
                objIDReader.Close();
                //ldtblQueryTable = objDBHelper.FillDataTable(strSQL);
                lstrUpdateSQL = "UPDATE QUERYMASTER SET PREVSTATUS=STATUS,STATUS='F' WHERE QUERYID IN(";
                if (ldtblQueryTable.Rows.Count > 0)
                {
                    for (lintQueryLoop = 0; lintQueryLoop < ldtblQueryTable.Rows.Count; lintQueryLoop++)
                    {
                        lstrQueryIDs = lstrQueryIDs + Convert.ToString(ldtblQueryTable.Rows[lintQueryLoop]["QUERYID"]) + ",";
                    }
                    lstrQueryIDs = lstrQueryIDs.Trim().TrimEnd(',');
                    lstrUpdateSQL = lstrUpdateSQL + lstrQueryIDs + ")";
                    pobjDBHelper.ExecuteNonQuery(lstrUpdateSQL, pobjTrans);
                    for (lintQueryLoop = 0; lintQueryLoop < ldtblQueryTable.Rows.Count; lintQueryLoop++)
                    {
                        LogQueryTrails(pstrTrialName, Convert.ToInt32(ldtblQueryTable.Rows[lintQueryLoop]["QUERYID"]), pstrCloseComments, string.Empty, pstrLoginID, pobjDBHelper, pobjTrans);
                    }
                }
            }
            catch (Exception ExCheckOpenQueryandCloseforField)
            {
                throw ExCheckOpenQueryandCloseforField;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : IsOpenQueryExistForSite
        Description : This method used to get the open query count for a site
        Author : Gowrishankar S
        Arguments : pstrTrialName,pstrSiteID,,pstrSiteType
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool IsOpenQueryExistForSite(string pstrTrialName, string pstrSiteID, string pstrSiteType)
        {
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strFinalStatus = GetFinalQueryStatus(pstrTrialName, pstrSiteType, objDBHelper);

                strSQL = "SELECT COUNT(*) FROM QUERYMASTER INNER JOIN QUERYDETAILS ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID ";
                strSQL = strSQL + " AND QUERYMASTER.STATUS NOT IN ('F','J', '" + strFinalStatus + "') ";
                strSQL = strSQL + " INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID AND CRFDATA.SITEID = '" + pstrSiteID + "'";

                return Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL)) > 0 ? true : false;
            }
            catch (Exception exIsOpenQueryExistForSubject)
            {
                throw exIsOpenQueryExistForSubject;
            }
        }

        public bool IsOpenQueryExistForRow(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRRowID, string pstrSiteType)
        {
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strFinalStatus = GetFinalQueryStatus(pstrTrialName, pstrSiteType, objDBHelper);
                strSQL = " SELECT COUNT(*) FROM QUERYMASTER A, QUERYDETAILS B WHERE B.CRFOBJECTID='" + pstrCRFObjectID + "' AND " +
                           " B.VISITID='" + pstrVisitID + "' AND B.SECTIONID='" + pstrSectionID + "' AND B.MR_ROWID = " + pstrMRRowID +
                           " AND A.STATUS NOT IN ('F','J', '" + strFinalStatus + "') AND A.QUERYID = B.QUERYID";

                return Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL)) > 0 ? true : false;
            }
            catch (Exception exIsOpenQueryExistForRow)
            {
                throw exIsOpenQueryExistForRow;
            }
        }

        public void GetQueriesForSectionID(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref DataTable pdtblQueryTable, bool pblnHeader)
        {
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                if (!pblnHeader)
                {
                    //strSQL = " SELECT FIELDID, STATUS  FROM QUERYMASTER A, QUERYDETAILS B WHERE B.CRFOBJECTID='" + pstrCRFObjectID + "' AND " +
                    //         " B.VISITID='" + pstrVisitID + "' AND B.SECTIONID='" + pstrSectionID + "' AND A.QUERYID = B.QUERYID";
                    strSQL = "SELECT QUERYDETAILS.FIELDID, QUERYMASTER.STATUS, QUERYWORKFLOW.STATUSNAME, QUERYWORKFLOW.STATUSID FROM QUERYMASTER " +
                    "INNER JOIN QUERYDETAILS ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID " +
                     "INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID " +
                    "INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID " +
                    "INNER JOIN QUERYWORKFLOW ON QUERYMASTER.STATUS = QUERYWORKFLOW.STATUS AND SITE.SITETYPE = QUERYWORKFLOW.TRIALTYPE " +
                    "WHERE QUERYDETAILS.CRFOBJECTID='" + pstrCRFObjectID + "' AND  QUERYDETAILS.VISITID='" + pstrVisitID + "' AND QUERYDETAILS.SECTIONID='" + pstrSectionID + "' " +
                    "UNION " +
                    "SELECT FIELDID, STATUS, CASE STATUS WHEN 'J' THEN 'DELETED' WHEN 'F' THEN 'CLOSED' END AS STATUSNAME, 100 AS STATUSID " +
                    "FROM QUERYMASTER A, QUERYDETAILS B WHERE B.CRFOBJECTID='" + pstrCRFObjectID + "' AND " +
                    "B.VISITID='" + pstrVisitID + "' AND B.SECTIONID='" + pstrSectionID + "' AND A.QUERYID = B.QUERYID AND A.STATUS IN('F','J') " +
                    "ORDER BY STATUSID ASC ";
                }
                else
                {
                    //strSQL = " SELECT B.FIELDID, A.STATUS  FROM QUERYMASTER A, QUERYDETAILS B, HEADERGLOBALUPDATEDETAILS H, GLOBALUPDATEJOBLIST G WHERE B.CRFOBJECTID='" + pstrCRFObjectID + "' AND  " +
                    // " B.VISITID='" + pstrVisitID + "' AND B.SECTIONID='" + pstrSectionID + "' AND A.QUERYID = B.QUERYID " +
                    // " AND H.HDRSECTIONID = '" + pstrSectionID + "' AND H.HDRVISITID = '" + pstrVisitID + "'  AND H.CRFOBJECTID = B.CRFOBJECTID " +
                    // " AND G.FIELDID = B.FieldID AND H.GLOBALUPDATEID = G.GLOBALUPDATEID";
                    strSQL = " SELECT QUERYDETAILS.FIELDID, QUERYMASTER.STATUS, QUERYWORKFLOW.STATUSNAME, QUERYWORKFLOW.STATUSID  FROM " +
                    "QUERYMASTER " +
                    "INNER JOIN QUERYDETAILS ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID " +
                    "INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID " +
                    "INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID " +
                    "INNER JOIN QUERYWORKFLOW ON QUERYMASTER.STATUS = QUERYWORKFLOW.STATUS AND SITE.SITETYPE = QUERYWORKFLOW.TRIALTYPE " +
                    "INNER JOIN HEADERGLOBALUPDATEDETAILS ON HEADERGLOBALUPDATEDETAILS.CRFOBJECTID = QUERYDETAILS.CRFOBJECTID " +
                    "LEFT OUTER JOIN GLOBALUPDATEJOBLIST ON GLOBALUPDATEJOBLIST.FIELDID = QUERYDETAILS.FIELDID " +
                    "AND HEADERGLOBALUPDATEDETAILS.GLOBALUPDATEID = GLOBALUPDATEJOBLIST.GLOBALUPDATEID " +
                    "WHERE QUERYDETAILS.CRFOBJECTID='" + pstrCRFObjectID + "' AND QUERYDETAILS.VISITID='" + pstrVisitID + "' AND QUERYDETAILS.SECTIONID='" + pstrSectionID + "' " +
                    "AND HEADERGLOBALUPDATEDETAILS.HDRSECTIONID = '" + pstrSectionID + "' AND HEADERGLOBALUPDATEDETAILS.HDRVISITID = '" + pstrVisitID + "' " +
                    "UNION " +
                    "SELECT B.FIELDID, A.STATUS, CASE A.STATUS WHEN 'J' THEN 'DELETED' WHEN 'F' THEN 'CLOSED' END AS STATUSNAME, 100 AS STATUSID  FROM QUERYMASTER A, QUERYDETAILS B, HEADERGLOBALUPDATEDETAILS H, GLOBALUPDATEJOBLIST G " +
                    "WHERE B.CRFOBJECTID='" + pstrCRFObjectID + "' AND " +
                    "B.VISITID='" + pstrVisitID + "' AND B.SECTIONID='" + pstrSectionID + "' AND A.QUERYID = B.QUERYID " +
                    "AND H.HDRSECTIONID = '" + pstrSectionID + "' AND H.HDRVISITID = '" + pstrVisitID + "'  AND H.CRFOBJECTID = B.CRFOBJECTID " +
                    "AND G.FIELDID = B.FieldID AND H.GLOBALUPDATEID = G.GLOBALUPDATEID AND A.STATUS IN('F','J') " +
                    "ORDER BY STATUSID ASC";
                }
                pdtblQueryTable = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetQueriesForSectionID)
            {
                throw exGetQueriesForSectionID;
            }
        }

        public void GetMREQueriesForSectionID(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref DataTable pdtblQueryTable)
        {
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strSQL = " SELECT FIELDID, MR_ROWID ROW_ID, STATUS  FROM QUERYMASTER A, QUERYDETAILS B WHERE B.CRFOBJECTID='" + pstrCRFObjectID + "' AND " +
                         " B.VISITID='" + pstrVisitID + "' AND B.SECTIONID='" + pstrSectionID + "' AND MR_ROWID > 0 AND A.QUERYID = B.QUERYID";

                pdtblQueryTable = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetMREQueriesForSectionID)
            {
                throw exGetMREQueriesForSectionID;
            }
        }
        public void GetMREFieldQueriesForRowID(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID,
                                               string pstrMRRowID, ref DataTable pdtblQueryTable)
        {
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strSQL = " SELECT FIELDID, STATUS  FROM QUERYMASTER A, QUERYDETAILS B WHERE B.CRFOBJECTID='" + pstrCRFObjectID + "' AND " +
                         " B.VISITID='" + pstrVisitID + "' AND B.SECTIONID='" + pstrSectionID + "' AND MR_ROWID = " + pstrMRRowID + " AND A.QUERYID = B.QUERYID";

                pdtblQueryTable = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetMREFieldQueriesForRowID)
            {
                throw exGetMREFieldQueriesForRowID;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteQuery
        Description : This method used to delete the queries during Subject,Visit and Section delete
        Author : R.SaravanaPerumal
        Arguments : pstrTrialName,pstrLoginID,pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrSectionName,pstrComments,pstrDescription,pstrLogComments,pstrVersionID,pstrSectionType,pstrDeleteType,pstrSiteType
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void DeleteQuery(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrComments, string pstrResourceID, string pstrLogComments, string pstrSiteType, string pstrDeleteType, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, ref bool blnStatus)
        {
            string strSQL = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            string strHeaderSecName = string.Empty;
            DataTable dtblQueryID = null;
            string strSCDateTime = null;
            int intDBStatus = -1;
            string strStatus = "J";
            string strResourceDesc = string.Empty;
            string strDescription = string.Empty;
            string strManualQuery = string.Empty;
            try
            {
                GlobalizationManager objGlobal = new GlobalizationManager();
                string strCurrentTime = TimeZoneUtility.GetUTC();
                if (pstrResourceID.Contains("RES_"))
                    strDescription = objGlobal.GetResourceLabel(pstrLanguage, pstrResourceID, ref strResourceDesc);
                else
                    strDescription = pstrResourceID;

                strSCDateTime = TimeZoneUtility.GetUTC();
                dtblQueryID = new DataTable();
                if (pstrDeleteType == "RESUBMIT")
                {
                    strStatus = "F";
                    pstrDeleteType = "Section";
                    strManualQuery = " AND QUERYDETAILS.QUERYID NOT IN (SELECT DISTINCT QueryTrails.QUERYID FROM QueryTrails INNER JOIN QUERYDETAILS ON QUERYDETAILS.QueryID = QueryTrails.QueryID";
                    strManualQuery = strManualQuery + " WHERE  CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID + " AND";
                    strManualQuery = strManualQuery + " DESCRIPTION = 'Manual Query Raised.')";
                }

                if (strManualQuery != string.Empty)
                {

                    strQuery.Append("(SELECT DISTINCT QUERYDETAILS.QUERYID FROM QUERYDETAILS INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID  WHERE CRFOBJECTID = " + pstrCRFObjectID);
                    if (pstrDeleteType == "Visit" || pstrDeleteType == "Section")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                    if (pstrDeleteType == "Section")
                        strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                    strQuery.Append(" AND QUERYMASTER.STATUS NOT IN ('F','J','S','U','R','E')");
                    if (strManualQuery != string.Empty)
                        strQuery.Append(strManualQuery);
                    strQuery.Append(")");
                }
                else
                {
                    strQuery.Append("SELECT DISTINCT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = " + pstrCRFObjectID);
                    if (pstrDeleteType == "Visit" || pstrDeleteType == "Section")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                    if (pstrDeleteType == "Section")
                        strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                }

                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParam, dtrUpdate);
                dtblQueryID.Load(objIDReader);
                objIDReader.Close();


                strQuery.Length = 0;


                // Update Query Status in QUERYMASTER table
                strQuery.Append("UPDATE QUERYMASTER SET PREVSTATUS = STATUS, STATUS = '" + strStatus + "' WHERE QUERYID IN ");
                strQuery.Append("(SELECT  DISTINCT QUERYDETAILS.QUERYID FROM QUERYDETAILS INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID WHERE CRFOBJECTID = " + pstrCRFObjectID);
                if (pstrDeleteType == "Visit" || pstrDeleteType == "Section")
                    strQuery.Append(" AND VISITID = " + pstrVisitID);
                if (pstrDeleteType == "Section")
                    strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                strQuery.Append(" AND QUERYMASTER.STATUS NOT IN ('F','J','S','U','R','E')");
                if (strManualQuery != string.Empty)
                    strQuery.Append(strManualQuery);
                strQuery.Append(")");

                intDBStatus = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                // Insert into Query Auditrail table - QUERYTRAILS

                foreach (DataRow dRow in dtblQueryID.Rows)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES(");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strSCDateTime + "')");

                    strQuery.Append(",'" + dRow["QUERYID"].ToString() + "',");
                    strQuery.Append("'" + strDescription + "',");
                    strQuery.Append("'" + pstrLogComments + "',");
                    strQuery.Append("'" + pstrLoginID + "'");
                    strQuery.Append(")");
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                blnStatus = true;
            }
            catch (Exception ex)
            {
                blnStatus = false;
                throw ex;
            }
            finally
            {
                if (dtblQueryID != null)
                {
                    dtblQueryID.Dispose();
                }
            }
        }

        public void DeleteRowQuery(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRRowID, string pstrResourceID, string pstrLogComments, string pstrSiteType, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, ref bool blnStatus, char pchrStatustoUpdate)
        {
            string strSQL = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            string strHeaderSecName = string.Empty;
            DataTable dtblQueryID = null;
            string strSCDateTime = null;
            int intDBStatus = -1;
            string strResourceDesc = string.Empty;
            string strDescription = string.Empty;
            try
            {
                GlobalizationManager objGlobal = new GlobalizationManager();
                string strCurrentTime = TimeZoneUtility.GetUTC();
                if (pstrResourceID.Contains("RES_"))
                    strDescription = objGlobal.GetResourceLabel(pstrLanguage, pstrResourceID, ref strResourceDesc);
                else
                    strDescription = pstrResourceID;

                strSCDateTime = TimeZoneUtility.GetUTC();
                dtblQueryID = new DataTable();
                // Update Query Status in QUERYMASTER table
                strQuery.Append("UPDATE QUERYMASTER SET PREVSTATUS = STATUS, STATUS = '" + pchrStatustoUpdate + "' WHERE QUERYID IN ");
                strQuery.Append("(SELECT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = " + pstrCRFObjectID);
                strQuery.Append(" AND VISITID = " + pstrVisitID);
                strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                strQuery.Append(" AND MR_ROWID = " + pstrMRRowID);

                strQuery.Append(")");
                intDBStatus = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                // Insert into Query Auditrail table - QUERYTRAILS
                strQuery.Length = 0;
                strQuery.Append("SELECT DISTINCT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = " + pstrCRFObjectID);
                strQuery.Append(" AND VISITID = " + pstrVisitID);
                strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                strQuery.Append(" AND MR_ROWID = " + pstrMRRowID);

                dtblQueryID = pobjDBHelper.FillDataTable(strQuery.ToString());
                foreach (DataRow dRow in dtblQueryID.Rows)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES(");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strSCDateTime + "')");

                    strQuery.Append(",'" + dRow["QUERYID"].ToString() + "',");
                    strQuery.Append("'" + strDescription + "',");
                    strQuery.Append("'" + pstrLogComments + "',");
                    strQuery.Append("'" + pstrLoginID + "'");
                    strQuery.Append(")");
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                blnStatus = true;
            }
            catch (Exception ex)
            {
                blnStatus = false;
                throw ex;
            }
            finally
            {
                if (dtblQueryID != null)
                {
                    dtblQueryID.Dispose();
                }
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UnDeleteQuery
        Description : This method used to undelete the queries during Subject,Visit and Section delete
        Author : R.SaravanaPerumal
        Arguments : pstrTrialName,pstrLoginID,pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrSectionName,pstrComments,pstrDescription,pstrLogComments,pstrVersionID,pstrSectionType,pstrDeleteType,pstrSiteType
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void UnDeleteQuery(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrComments, string pstrResourceID, string pstrLogComments, string pstrSiteType, string pstrDeleteType, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, ref bool blnStatus)
        {
            string strSQL = string.Empty;
            StringBuilder strQuery = new StringBuilder();

            string strHeaderSecName = string.Empty;
            DataTable dtblQueryID = null;
            string strSCDateTime = TimeZoneUtility.GetUTC();
            int intDBStatus = -1;
            string strResourceDesc = string.Empty;
            string strDescription = string.Empty;
            try
            {
                GlobalizationManager objGlobal = new GlobalizationManager();
                string strCurrentTime = TimeZoneUtility.GetUTC();
                if (pstrResourceID.Contains("RES_"))
                    strDescription = objGlobal.GetResourceLabel(pstrLanguage, pstrResourceID, ref strResourceDesc);
                else
                    strDescription = pstrResourceID;

                dtblQueryID = new DataTable();
                // Update Query Status in QUERYMASTER table
                strQuery.Append("UPDATE QUERYMASTER SET STATUS = PREVSTATUS, PREVSTATUS = 'J'  WHERE QUERYID IN ");
                strQuery.Append("(SELECT DISTINCT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = " + pstrCRFObjectID);
                if (pstrDeleteType == "Visit" || pstrDeleteType == "Section")
                    strQuery.Append("AND VISITID = " + pstrVisitID);
                if (pstrDeleteType == "Section")
                    strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                strQuery.Append(")");
                //MessageBox.Show("1="+strQuery.ToString());
                intDBStatus = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);


                // Insert into Query Auditrail table - QUERYTRAILS
                strQuery.Length = 0;
                strQuery.Append("(SELECT DISTINCT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = " + pstrCRFObjectID);
                if (pstrDeleteType == "Visit" || pstrDeleteType == "Section")
                    strQuery.Append("AND VISITID = " + pstrVisitID);
                if (pstrDeleteType == "Section")
                    strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                strQuery.Append(")");
                //MessageBox.Show("2=" + strQuery.ToString());
                dtblQueryID = pobjDBHelper.FillDataTable(strQuery.ToString());
                foreach (DataRow dRow in dtblQueryID.Rows)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES(");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strSCDateTime + "')");

                    strQuery.Append(",'" + dRow["QUERYID"].ToString() + "',");
                    strQuery.Append("'" + strDescription + "',");
                    strQuery.Append("'" + pstrLogComments + "',");
                    strQuery.Append("'" + pstrLoginID + "')");
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }

            }
            catch (Exception ex)
            {
                //MessageBox.Show("Catch=" + ex.ToString());
                blnStatus = false;
                //throw ex;
            }
            finally
            {
                if (dtblQueryID != null)
                {
                    dtblQueryID.Dispose();
                }
            }
        }

        /*
       ------------------------------------------------------------------------------------------------------------------------------------------
       Function Name : FaxLog
       Description : to Store Fax Log entries into Database
       Author : GOWRISHANKAR S
       Arguments : string pstrTrialName, string pstrFaxedBy, int pintFaxType, string pstrDocumentName, string pstrSiteorSubjectorQueryIDs, string pstrFaxEventID, DBHelper pobjDBHelper, IDbTransaction pobjTrans
       Returns : void
       ------------------------------------------------------------------------------------------------------------------------------------------
       */
        public void FaxLog(string pstrTrialName, string pstrFaxedBy, int pintFaxType, string pstrDocumentName, string pstrSiteorSubjectorQueryIDs, string pstrFaxEventID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            bool retVal = true;
            DataTable dtSiteIdentifier = new DataTable();
            string strQuery = string.Empty;
            string strFaxLogId = string.Empty;
            string sentDate = string.Format("{0:MM/dd/yyyy HH:mm:ss}", System.DateTime.Now.ToUniversalTime());
            try
            {
                //pstrSiteorSubjectorQueryIDs = pstrSiteorSubjectorQueryIDs.Substring(0, pstrSiteorSubjectorQueryIDs.Length - 2);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = "SELECT FAXLOG_SEQUENCE.NEXTVAL FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = "SELECT NEXT VALUE FOR FAXLOG_SEQUENCE";
                strFaxLogId = Convert.ToString(pobjDBHelper.ExecuteScalar(strQuery));

                #region "Get Site Identifier"
                if (pintFaxType == 2 || pintFaxType == 3)
                {
                    strQuery = "select siteidentifier from siteview1 where STATUS='A' AND siteid in (" + pstrSiteorSubjectorQueryIDs + ")";
                    dtSiteIdentifier = pobjDBHelper.FillDataTable(strQuery);
                    if (dtSiteIdentifier.Rows.Count > 0)
                    {
                        pstrSiteorSubjectorQueryIDs = "";
                        for (int i = 0; i < dtSiteIdentifier.Rows.Count; i++)
                        {
                            pstrSiteorSubjectorQueryIDs = pstrSiteorSubjectorQueryIDs + dtSiteIdentifier.Rows[i]["siteidentifier"].ToString() + ",";
                        }
                        if (pstrSiteorSubjectorQueryIDs.Length > 0)
                            pstrSiteorSubjectorQueryIDs = pstrSiteorSubjectorQueryIDs.Substring(0, pstrSiteorSubjectorQueryIDs.Length - 1);
                    }
                }
                #endregion "Get Site Identifier"


                #region "Insert Fax Log"

                strQuery = "INSERT INTO FAXLOG (FaxLogID, FaxedBy, FaxedDateTime, FaxType, FaxedQueries) ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = strQuery + "VALUES(" + strFaxLogId + ",'" + pstrFaxedBy + "',TO_DATE('" + sentDate + "','MM-DD-YYYY HH24:MI:SS'),'" + pintFaxType.ToString() + "', '" + pstrSiteorSubjectorQueryIDs + "')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = strQuery + "VALUES(" + strFaxLogId + ",'" + pstrFaxedBy + "',CONVERT(DATETIME,'" + sentDate + "',110),'" + pintFaxType.ToString() + "', '" + pstrSiteorSubjectorQueryIDs + "')";
                pobjDBHelper.ExecuteNonQuery(strQuery);
                #endregion "Insert Fax Log"
            }
            catch (Exception ExFaxLog)
            {
                throw ExFaxLog;
            }
        }
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetQueryIdsforSiteorSubject
        Description : to get query ids for selected site or subject
        Author : GOWRISHANKAR S
        Arguments : string pstrLoginID, string pstrTrialName, string pstrSiteorSubjectID, int pintFaxType, DBHelper pobjDBHelper, IDbTransaction pobjTrans
        Returns : bool
        ------------------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetQueryIdsforSiteorSubject(string pstrLoginID, string pstrTrialName, string pstrSiteorSubjectID, int pintFaxType, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string strValue = string.Empty;
            string strQuery = string.Empty;
            string strStatusTypes = string.Empty;
            string strSiteType = string.Empty;
            DataTable dtQueryIds;
            string strCRFObjectId = string.Empty;
            //pintFaxType
            //1 - Selected Queries
            //2 - All sites with all queries
            //3 - Selected Sites 
            //4 - Subject Based
            try
            {
                if (pintFaxType != 4)
                    strQuery = "SELECT SITETYPE FROM SITE WHERE SITEID = " + pstrSiteorSubjectID;
                else
                {
                    strQuery = "SELECT CRFOBJECTID FROM CRFDATA WHERE SUBJECTID = '" + pstrSiteorSubjectID + "'";
                    strCRFObjectId = Convert.ToString(pobjDBHelper.ExecuteScalar(strQuery));
                    strQuery = "SELECT SITETYPE FROM SITE INNER JOIN CRFDATA ON CRFDATA.SITEID = SITE.SITEID WHERE CRFDATA.CRFOBJECTID = " + strCRFObjectId;
                }
                strSiteType = Convert.ToString(pobjDBHelper.ExecuteScalar(strQuery));

                if (strSiteType == "E")
                {
                    strQuery = "SELECT DISTINCT QUERYID FROM QueryView ";
                    if (pintFaxType != 4)
                        strQuery = strQuery + " WHERE SITEID= " + pstrSiteorSubjectID;
                    else
                        strQuery = strQuery + " WHERE CRFOBJECTID = " + strCRFObjectId;
                }
                else if (strSiteType == "P")
                {
                    strQuery = "SELECT DISTINCT QUERYID FROM QueryView WHERE STATUS IN('A','P','D','M','U','B') ";
                    if (pintFaxType != 4)
                        strQuery = strQuery + " AND SITEID = " + pstrSiteorSubjectID;
                    else
                        strQuery = strQuery + " AND CRFOBJECTID = " + strCRFObjectId;
                }

                dtQueryIds = new DataTable();
                dtQueryIds = pobjDBHelper.FillDataTable(strQuery);
                if (dtQueryIds.Rows.Count > 0)
                {
                    for (int i = 0; i < dtQueryIds.Rows.Count; i++)
                    {
                        strValue = strValue + dtQueryIds.Rows[i]["QUERYID"].ToString() + ",";
                    }
                    //if (strValue != string.Empty)
                    //    strValue = strValue + "0";
                    strValue = strValue.Trim().TrimEnd(',');
                }
                dtQueryIds = null;
                return strValue;
            }
            catch (Exception EXGetQueryIdsforSiteorSubject)
            {
                throw EXGetQueryIdsforSiteorSubject;
            }
        }

        /*
        ------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : InsertBulkFaxMasterInfo
        Description : to insert fax master info
        Author : GOWRISHANKAR S
        Arguments : string pstrLoginID, string pstrTrialName, string pstrSiteorSubjectID, int pintFaxType, DBHelper pobjDBHelper, IDbTransaction pobjTrans
        Returns : bool
        ------------------------------------------------------------------------------------------------------------------------------------------
        */
        public string InsertBulkFaxMasterInfo(string pstrLoginID, string pstrTrialName, string pstrSiteorSubjectID, int pintFaxType, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string strValue = string.Empty;
            string strQuery = string.Empty;
            string strTranId = string.Empty;
            string strSiteId = string.Empty;
            string strSubjectId = string.Empty;
            string strFaxEventId = string.Empty;
            string strCRFObjectId = string.Empty;
            string sentDate = sentDate = string.Format("{0:MM/dd/yyyy HH:mm:ss}", System.DateTime.Now.ToUniversalTime());
            StringBuilder strSplittedSiteIds = new StringBuilder();
            int AllowedSites = 300;
            bool NeedToInsert = false;
            int i = 0;
            int remainder;
            int quotient;
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = "SELECT FAXEVENT_SEQUENCE.NEXTVAL FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = "SELECT NEXT VALUE FOR FAXEVENT_SEQUENCE";
                strFaxEventId = Convert.ToString(pobjDBHelper.ExecuteScalar(strQuery));

                #region "Insert Fax info into Database"

                strQuery = string.Empty;
                if (pintFaxType == 1)
                {
                    strQuery = "INSERT INTO FAXEVENT (FAXEVENTID, ACTIONDATE, LOGINID) ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery = strQuery + "VALUES(" + strFaxEventId + ",TO_DATE('" + sentDate + "','MM-DD-YYYY HH24:MI:SS'),'" + pstrLoginID + "')";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery = strQuery + "VALUES(" + strFaxEventId + ",CONVERT(DATETIME,'" + sentDate + "',110),'" + pstrLoginID + "')";
                    pobjDBHelper.ExecuteNonQuery(strQuery);
                }
                else if (pintFaxType == 4)
                { // Subject Based Entry
                    string[] SubjectIds = pstrSiteorSubjectID.Split(',');
                    strSubjectId = SubjectIds[0].ToString();
                    strQuery = "SELECT CRFOBJECTID FROM CRFDATA WHERE SUBJECTID = '" + strSubjectId + "'";
                    strCRFObjectId = Convert.ToString(pobjDBHelper.ExecuteScalar(strQuery));
                    strQuery = "INSERT INTO FAXEVENT (FAXEVENTID, CRFOBJECTID, ACTIONDATE, LOGINID) ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery = strQuery + "VALUES(" + strFaxEventId + ",'" + strCRFObjectId + "',TO_DATE('" + sentDate + "','MM-DD-YYYY HH24:MI:SS'),'" + pstrLoginID + "')";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery = strQuery + "VALUES(" + strFaxEventId + ",'" + strCRFObjectId + "',CONVERT(DATETIME,'" + sentDate + "',110),'" + pstrLoginID + "')";
                    pobjDBHelper.ExecuteNonQuery(strQuery);
                }
                else
                { // Site Based Entry
                    strQuery = "INSERT INTO FAXEVENT (FAXEVENTID, ACTIONDATE, LOGINID) ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery = strQuery + "VALUES(" + strFaxEventId + ",TO_DATE('" + sentDate + "','MM-DD-YYYY HH24:MI:SS'),'" + pstrLoginID + "')";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery = strQuery + "VALUES(" + strFaxEventId + ",CONVERT(DATETIME,'" + sentDate + "',110),'" + pstrLoginID + "')";
                    pobjDBHelper.ExecuteNonQuery(strQuery);

                    #region "FAXED SITES INSERTION"
                    string[] strSiteIds = pstrSiteorSubjectID.Split(',');
                    if (strSiteIds.Length <= AllowedSites)
                    {
                        strQuery = "INSERT INTO FAXEDSITES(FAXEVENTID,SITES) VALUES(" + strFaxEventId + ",'" + pstrSiteorSubjectID + "')";
                        pobjDBHelper.ExecuteNonQuery(strQuery);
                    }
                    else
                    {
                        for (i = 0; i < strSiteIds.Length - 1; i++)  // -1 used to avoid 0 at the end
                        {
                            NeedToInsert = true;
                            strSplittedSiteIds.Append(strSiteIds[i].ToString() + ",");
                            quotient = System.Math.DivRem(i, AllowedSites, out remainder);
                            if (remainder == 0 && i != 0)
                            {
                                strQuery = "INSERT INTO FAXEDSITES(FAXEVENTID,SITES) VALUES(" + strFaxEventId + ",'" + strSplittedSiteIds.ToString(0, strSplittedSiteIds.Length - 1) + "')";
                                pobjDBHelper.ExecuteNonQuery(strQuery);
                                strSplittedSiteIds.Length = 0;
                                NeedToInsert = false;
                            }
                        }
                        if (NeedToInsert)
                        {
                            strQuery = "INSERT INTO FAXEDSITES(FAXEVENTID,SITES) VALUES(" + strFaxEventId + ",'" + strSplittedSiteIds.ToString(0, strSplittedSiteIds.Length - 1) + "')";
                            pobjDBHelper.ExecuteNonQuery(strQuery);
                            strSplittedSiteIds.Length = 0;
                        }
                    }

                    #endregion "FAXED SITES INSERTION"
                }
                #endregion "Insert Fax info into Database"
                return strFaxEventId;
            }
            catch (Exception ExInsertBulkFaxMasterInfo)
            {
                throw ExInsertBulkFaxMasterInfo;
            }
        }

        public void InsertBulkFaxInfo(string pstrTrialName, string pstrUserLoginID, string pstrSiteorSubjectID, int pstrSubjectorSiteBased, string pstrDocumentName, string pstrQueryIDs, string pstrFaxEventID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrValue = string.Empty;
            string lstrQuery = string.Empty;
            string lstrSiteID = string.Empty;
            string lstrSubjectID = string.Empty;
            string lstrSentStatus = "N";
            string lstrCRFObjectID = string.Empty;
            StringBuilder lstrSplittedQueryIDs = new StringBuilder();
            bool lblnNeedToInsert = false;
            int lintQueryLoop = 0;
            int lintAllowedQueries = 300;
            int lintRemainder;
            int lintQuotient;
            try
            {
                lstrCRFObjectID = "0";
                if (pstrSubjectorSiteBased == 1)
                {
                    lstrSubjectID = "0";
                    lstrQuery = "SELECT SITEID FROM QueryView where QUERYID IN(" + pstrQueryIDs + ") order by queryid ";
                }
                else if (pstrSubjectorSiteBased == 4)
                {
                    string[] SubjectIds = pstrSiteorSubjectID.Split(',');
                    lstrSubjectID = SubjectIds[0].ToString();
                    lstrQuery = "SELECT CRFOBJECTID FROM CRFDATA WHERE SUBJECTID = '" + lstrSubjectID + "'";
                    lstrCRFObjectID = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrQuery));
                    lstrQuery = "SELECT SITEID FROM CRFDATA WHERE CRFOBJECTID = " + lstrCRFObjectID;
                }
                else
                {
                    lstrQuery = "SELECT SITEID FROM SITE WHERE SITEID = " + pstrSiteorSubjectID;
                    lstrSubjectID = "0";

                }
                lstrSiteID = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrQuery));

                #region "Insert Fax info into Database"
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = "SELECT FAXSTATUS_SEQUENCE.NEXTVAL FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = "SELECT NEXT VALUE FOR FAXSTATUS_SEQUENCE";


                string strFaxId = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrQuery));
                lstrQuery = string.Empty;
                lstrQuery = "INSERT INTO FAXSTATUS(FAXEVENTID, FAXID, SITEID, CRFOBJECTID, DOCUMENT, NOOFATTEMPTS, ";
                lstrQuery = lstrQuery + "SENTSTATUS) VALUES(" + pstrFaxEventID + "," + strFaxId + "," + lstrSiteID;
                lstrQuery = lstrQuery + ",'" + lstrCRFObjectID + "','" + pstrDocumentName + "',0,'" + lstrSentStatus + "')";
                pobjDBHelper.ExecuteNonQuery(lstrQuery);
                lstrQuery = string.Empty;
                #endregion "Insert Fax info into Database"
                #region "FAXED QUERIES INSERTION"
                string[] strQueryId = pstrQueryIDs.Split(',');
                if (strQueryId.Length <= lintAllowedQueries)
                {
                    lstrQuery = "INSERT INTO FAXEDQUERIES(FAXID,QUERIES) VALUES(" + strFaxId + ",'" + pstrQueryIDs + "')";
                    pobjDBHelper.ExecuteNonQuery(lstrQuery);
                }
                else
                {
                    for (lintQueryLoop = 0; lintQueryLoop < strQueryId.Length - 1; lintQueryLoop++)  // -1 used to avoid 0 at the end
                    {
                        lblnNeedToInsert = true;
                        lstrSplittedQueryIDs.Append(strQueryId[lintQueryLoop].ToString() + ",");
                        lintQuotient = System.Math.DivRem(lintQueryLoop, lintAllowedQueries, out lintRemainder);
                        if (lintRemainder == 0 && lintQueryLoop != 0)
                        {
                            lstrQuery = "INSERT INTO FAXEDQUERIES(FAXID,QUERIES) VALUES(" + strFaxId + ",'" + lstrSplittedQueryIDs.ToString(0, lstrSplittedQueryIDs.Length - 1) + "')";
                            pobjDBHelper.ExecuteNonQuery(lstrQuery);
                            lstrSplittedQueryIDs.Length = 0;
                            lblnNeedToInsert = false;
                        }
                    }
                    if (lblnNeedToInsert)
                    {
                        lstrQuery = "INSERT INTO FAXEDQUERIES(FAXID,QUERIES) VALUES(" + strFaxId + ",'" + lstrSplittedQueryIDs.ToString(0, lstrSplittedQueryIDs.Length - 1) + "')";
                        pobjDBHelper.ExecuteNonQuery(lstrQuery);
                        lstrSplittedQueryIDs.Length = 0;
                    }
                }
                #endregion "FAXED QUERIES INSERTION"
            }
            catch (Exception ExInsertBulkFaxInfo)
            {
                throw ExInsertBulkFaxInfo;
            }
        }


        public void ProcessFaxMessage(string pstrTrialName, string pstrLoginID, string pstrLanguage, int pintFaxType, string pstrSelectedReport, string pstrSiteorSiubjectorQueryIDs)
        {
            int lintSiteorSubjectCount = 0;
            string lstrQuertIDs = string.Empty;
            Hashtable htblQueries = new Hashtable();
            DBHelper objDBHelper = null;
            IDbConnection objConn = null;
            IDbTransaction objTrans = null;
            string lstrFaxEventID = string.Empty;
            int lintLoop = 0;
            string lstrFilter = string.Empty;
            string lstrFileLoadPath = string.Empty;
            string lstrFileGenName = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                objConn = objDBHelper.GetConnObject();
                objTrans = objConn.BeginTransaction();

                if (pintFaxType == 2)
                {
                    pstrSiteorSiubjectorQueryIDs = string.Empty;
                    Site objSite = new Site();
                    DataTable ldtblSites = new DataTable();
                    ldtblSites = objSite.GetAllSites(pstrTrialName, pstrLoginID);
                    for (int lintSiteLoop = 0; lintSiteLoop < ldtblSites.Rows.Count; lintSiteLoop++)
                    {
                        pstrSiteorSiubjectorQueryIDs = pstrSiteorSiubjectorQueryIDs + Convert.ToString(ldtblSites.Rows[lintSiteLoop]["SITEID"]) + ",";
                    }
                    pstrSiteorSiubjectorQueryIDs = pstrSiteorSiubjectorQueryIDs.Trim().TrimEnd(',');
                }
                string[] lstrarrSiteorSubjectArray = pstrSiteorSiubjectorQueryIDs.Split(',');
                lintSiteorSubjectCount = lstrarrSiteorSubjectArray.Length;
                if (pintFaxType == 1)
                {
                    lstrQuertIDs = pstrSiteorSiubjectorQueryIDs;
                    htblQueries.Add("0", lstrQuertIDs);
                }
                else
                {
                    for (lintLoop = 0; lintLoop < lintSiteorSubjectCount; lintLoop++)
                    {
                        lstrQuertIDs = GetQueryIdsforSiteorSubject(pstrLoginID, pstrTrialName, Convert.ToString(lstrarrSiteorSubjectArray[lintLoop]), pintFaxType, objDBHelper, objTrans);
                        htblQueries.Add(lintLoop.ToString(), lstrQuertIDs);
                    }
                }

                lstrFaxEventID = InsertBulkFaxMasterInfo(pstrLoginID, pstrTrialName, pstrSiteorSiubjectorQueryIDs, pintFaxType, objDBHelper, objTrans);
                Report objReport = new Report();

                for (lintLoop = 0; lintLoop < htblQueries.Count; lintLoop++)
                {
                    lstrFileGenName = string.Empty;
                    if (Convert.ToString(htblQueries[lintLoop.ToString()]) != string.Empty)
                    {
                        lstrFilter = "{QUERYVIEW.QUERYID} IN [" + Convert.ToString(htblQueries[lintLoop.ToString()]) + "]";
                        objReport.GenerateReportFile(pstrTrialName, pstrLoginID, "1", "word", lstrFilter, "0", "PrintQueue", pstrSelectedReport, pstrLanguage, "0", "APP", ref lstrFileLoadPath, ref lstrFileGenName);
                    }
                    InsertBulkFaxInfo(pstrLoginID, pstrTrialName, Convert.ToString(lstrarrSiteorSubjectArray[lintLoop]), pintFaxType, lstrFileGenName, Convert.ToString(htblQueries[lintLoop.ToString()]), lstrFaxEventID, objDBHelper, objTrans);
                }

                FaxLog(pstrTrialName, pstrLoginID, pintFaxType, lstrFileGenName, pstrSiteorSiubjectorQueryIDs, lstrFaxEventID, objDBHelper, objTrans);
                objTrans.Commit();
            }
            catch (Exception ExProcessFaxMessage)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                AccLogHandler.LogServiceException(pstrTrialName, ExProcessFaxMessage);
            }
        }
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetOpenQueryCount
        Description : to get open query count
        Author : GOWRISHANKAR S
        Arguments : string pstrTrialName, string pstrLoginID
        Returns : int
        ------------------------------------------------------------------------------------------------------------------------------------------
        */
        public int GetOpenQueryCount(string pstrTrialName, string pstrLoginID)
        {
            int querycount = 0;
            string strSQL = string.Empty;
            try
            {
                strSQL = "SELECT COUNT(*) " +
                         " QRYCOUNT FROM QUERYDETAILS QUERYD_ALIAS ,QUERYMASTER QUERYM_ALIAS, CRFDATA C WHERE QUERYD_ALIAS.QUERYID = QUERYM_ALIAS.QUERYID AND " +
                         " QUERYM_ALIAS.STATUS NOT IN ('S','F','J')  AND C.CRFOBJECTID = QUERYD_ALIAS.CRFOBJECTID AND C.SITEID IN ( " +
                         " SELECT A.SITEID FROM SITE A, CTUSERSITE B,CTUSER C WHERE A.STATUS <> 'Y' AND B.LOGINID='" + pstrLoginID + "'" +
                         " AND B.LOGINID = C.LOGINID AND C.ISACTIVE = 1 AND((A.SITEID = B.SITEID AND B.SITEID != -10000) OR (B.SITEID = -10000))" +
                         " ) ";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                querycount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
            }
            catch (Exception ExGetOpenQueryCount)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetOpenQueryCount);
            }
            return querycount;
        }

        /*
        ------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : CloseSourceQueries
        Description : to close the Queries associated with fields
        Author : Balamurugan Velu
        Arguments : string pstrTrialName, string pstrQueryID, string pstrComments, string pstrLoginID, DBHelper pobjDBHelper,ref string strQueueMessage
        Returns : void
        ------------------------------------------------------------------------------------------------------------------------------------------
        */
        public void CloseSourceQueries(string pstrTrialName, string pstrQueryID, string pstrComments, string pstrLoginID, DBHelper pobjDBHelper, ref string strQueueMessage)
        {
            try
            {
                string lstrSelectQuery = string.Empty;

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrSelectQuery = "SELECT CRFOBJECTID,VISITID,SECTIONID,FIELDID,MR_ROWID FROM QUERYDETAILS ";
                    lstrSelectQuery += "WHERE  NVL(COALESCE(ORIGINALVALUE, ''),'#!#!#') <> NVL(COALESCE(NEWVALUE, ''),'#!#!#') AND  (ORIGINALVALUE  IS NOT NULL OR NEWVALUE IS NOT NULL) AND QUERYID = " + pstrQueryID;
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrSelectQuery = "SELECT CRFOBJECTID,VISITID,SECTIONID,FIELDID,MR_ROWID FROM QUERYDETAILS ";
                    lstrSelectQuery += "WHERE  ISNULL(COALESCE(ORIGINALVALUE, ''),'#!#!#') <> ISNULL(COALESCE(NEWVALUE, ''),'#!#!#') AND  (ORIGINALVALUE  IS NOT NULL OR NEWVALUE IS NOT NULL) AND QUERYID = " + pstrQueryID;
                }

                DataTable dtChangedFields = null;
                dtChangedFields = pobjDBHelper.FillDataTable(lstrSelectQuery.ToString());

                if (dtChangedFields == null)
                {
                    strQueueMessage = string.Empty;
                    return;
                }

                int nChangedFieldList = dtChangedFields.Rows.Count;
                if (nChangedFieldList > 0)
                {
                    //to resolve the queries specific to the field getting changed (when resolving the query by changing the value)
                    //Close the source queries for changed fields
                    strQueueMessage = CloseSourceQueriesForChangedFieldOnly(pstrTrialName, dtChangedFields, pstrComments, pstrLoginID, pobjDBHelper);
                }
                //else
                {
                    //Since no change in the field value.
                    //Resolve all queries related to the fields (associated with the given query) irrespective of change in field Value.
                    //lstrSelectQuery = "SELECT CRFOBJECTID,VISITID,SECTIONID,FIELDID,MR_ROWID FROM QUERYDETAILS ";
                    //lstrSelectQuery += "WHERE  ISNULL(COALESCE(ORIGINALVALUE, ''),'#!#!#') = ISNULL(COALESCE(NEWVALUE, ''),'#!#!#') AND  (ORIGINALVALUE  IS NOT NULL OR NEWVALUE IS NOT NULL) AND QUERYID = " + pstrQueryID;

                    //DataTable dtAllFields = null;
                    //dtAllFields = pobjDBHelper.FillDataTable(lstrSelectQuery.ToString());
                    //if (dtAllFields == null)
                    //{
                    //    strQueueMessage = string.Empty;
                    //    return;
                    //}
                    //strQueueMessage = CloseSourceQueriesForChangedFieldOnly(pstrTrialName,false,pstrQueryID, dtAllFields, pstrComments, pstrLoginID, pobjDBHelper);
                }

            }
            catch (Exception ExGetDisableFieldDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetDisableFieldDetails);
            }
            finally
            {
            }
        }

        //CR#1484 - Resolving cross section queries should not close other queries in the section and refire them
        //bvelu, Apr 1,2016
        //Closing the Queries for Changed Fields only
        private string CloseSourceQueriesForChangedFieldOnly(string pstrTrialName, DataTable dtQueryFields, string pstrComments, string pstrLoginID, DBHelper pobjDBHelper)
        {
            string strCrfObjectId = string.Empty;
            string strVisitId = string.Empty;
            string strSectionId = string.Empty;
            string strFieldId = string.Empty;
            string strMRRowID = string.Empty;
            long lintExecuteResult = 0;

            List<String> lstQueryIDs = new List<String>();

            string strUpdateSQL = "update querymaster set prevstatus=status,status='S' ";
            strUpdateSQL += " where queryid in(";

            try
            {
                for (int i = 0; i < dtQueryFields.Rows.Count; i++)
                {
                    strCrfObjectId = dtQueryFields.Rows[i][0].ToString();
                    strVisitId = dtQueryFields.Rows[i][1].ToString();
                    strSectionId = dtQueryFields.Rows[i][2].ToString();
                    strFieldId = dtQueryFields.Rows[i][3].ToString();
                    strMRRowID = dtQueryFields.Rows[i][4].ToString();

                    string strSQL = " SELECT qd.queryid FROM querydetails qd, querymaster qm";
                    strSQL += " WHERE CRFOBJECTID = '" + strCrfObjectId + "'";
                    strSQL += " AND VISITID = '" + strVisitId + "' AND SECTIONID = '" + strSectionId + "'";
                    strSQL += " AND FIELDID = '" + strFieldId + "'";
                    strSQL += " AND MR_ROWID = '" + strMRRowID + "'";
                    strSQL += " AND qd.queryid = qm.queryid AND qm.status not in ('S','E','F','U') AND RuleID IS NOT NULL";//Adding Answered queries also

                    DataTable dtQueryID = null;
                    dtQueryID = pobjDBHelper.FillDataTable(strSQL.ToString());

                    if (dtQueryID == null || dtQueryID.Rows.Count <= 0)
                    {
                        continue;
                    }

                    for (int j = 0; j < dtQueryID.Rows.Count; j++)
                    {
                        //Verify the queryid is already existing with the fieldid iterated.
                        //if not, add into the list of queryids to be resolved.
                        string strCurrentQueryID = dtQueryID.Rows[j]["queryid"].ToString();
                        bool bExistAlready = lstQueryIDs.Contains(strCurrentQueryID);
                        if (bExistAlready == true)
                            continue;
                        lstQueryIDs.Add(strCurrentQueryID);
                        strUpdateSQL += strCurrentQueryID + ",";
                    }
                }

                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                IDbConnection objConn = objDBHelper.GetConnObject();
                IDbTransaction objTrans = null;
                try
                {
                    objTrans = objConn.BeginTransaction();
                    strUpdateSQL = strUpdateSQL.TrimEnd(',');
                    strUpdateSQL += ")";
                    if (lstQueryIDs.Count() != 0)
                    {
                        lintExecuteResult = Convert.ToInt32(pobjDBHelper.ExecuteNonQuery(strUpdateSQL));
                        for (int iQueryLoop = 0; iQueryLoop < lstQueryIDs.Count(); iQueryLoop++)
                        {
                            LogQueryTrails(pstrTrialName, Convert.ToInt32(lstQueryIDs[iQueryLoop]), pstrComments, "", pstrLoginID, pobjDBHelper, objTrans);
                        }
                    }
                    objTrans.Commit();
                    string strQueueMessage = string.Empty;
                    //if (lstQueryIDs.Count() != 0 )
                    {
                        for (int i = 0; i < dtQueryFields.Rows.Count; i++)
                        {
                            strCrfObjectId = dtQueryFields.Rows[i][0].ToString();
                            strVisitId = dtQueryFields.Rows[i][1].ToString();
                            strSectionId = dtQueryFields.Rows[i][2].ToString();
                            strFieldId = dtQueryFields.Rows[i][3].ToString();
                            strMRRowID = dtQueryFields.Rows[i][4].ToString();
                            //Modified the Processing Message according to Field Level Change
                            string strNewFormatFldiD = string.Empty;
                            if (strMRRowID != "0")
                                strNewFormatFldiD = String.Format("{0}.{1}.{2}.{3}", strVisitId, strSectionId, strFieldId, strMRRowID);
                            else
                                strNewFormatFldiD = String.Format("{0}.{1}.{2}", strVisitId, strSectionId, strFieldId);
                            strQueueMessage = strQueueMessage + "1000;EDITCHECKS;" + strCrfObjectId + ";" + pstrTrialName + ";" + strVisitId + ";" + strSectionId;
                            strQueueMessage = strQueueMessage + ";" + strNewFormatFldiD + ";2#";
                            //if (strMRRowID != "0")
                            //{
                            //    long lintMRRowID = Convert.ToInt32(strMRRowID);
                            //    strQueueMessage = strQueueMessage + ";" + strFieldId + ";" + 2 + "#";
                            //}

                        }
                    }
                    return strQueueMessage;
                }
                catch (Exception ExUpdateQuery)
                {
                    AccLogHandler.LogException(pstrTrialName, ExUpdateQuery);
                    objTrans.Rollback();
                    return "";
                }

            }
            catch (Exception ExCloseSourceQuery)
            {
                AccLogHandler.LogException(pstrTrialName, ExCloseSourceQuery);
                return "";
            }
            finally
            {
            }
        }

        #region LogQueryTrails
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : LogQueryTrails
       Description : To log query audit trial
       Author : Prakash Natarajan
       Arguments : pstrTrialName, pstrQueryIDs, pstrDescription, pstrComments, pstrLoginID,pstrRespProv
       Returns : None
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public void LogQueryTrails(string pstrTrialName, int pintQueryID, string pstrDescription, string pstrComments, string pstrLoginID, string pstrRespProv, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            //DBHelper objDBHelper = new DBHelper(pstrTrialName);
            int lintExecuteResult = 0;
            string strUTCDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            try
            {
                lstrSelectQuery = "INSERT INTO QUERYTRAILS(TIMESTAMP,QUERYID,DESCRIPTION,COMMENTS,LOGINID,RESPONSEPROVIDED) VALUES (";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + "to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + "convert(datetime,'" + strUTCDateTime + "')";
                lstrSelectQuery = lstrSelectQuery + "," + pintQueryID.ToString() + ",'" + pstrDescription + "','" + pstrComments + "','" + pstrLoginID + "','" + pstrRespProv + "')";
                lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
        }
        #endregion LogQueryTrails
        #region UpdateFieldLevelQuery
        /*
     --------------------------------------------------------------------------------------------------------------------------------
     Function Name : UpdateFieldLevelQuery
     Description : This method used to update the queries during field level change data without query
     Author : Prakash Natarajan
     Arguments : pstrTrialName,pstrLoginID,pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrSectionName,pstrComments,pstrDescription,pstrLogComments,pstrVersionID,pstrSectionType,pstrDeleteType,pstrSiteType
     Returns : bool
     --------------------------------------------------------------------------------------------------------------------------------
     */
        public void UpdateFieldLevelQuery(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrResourceID, string pstrLogComments, string pstrSiteType, string pstrDeleteType, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, ref bool blnStatus)
        {
            string strSQL = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            string strHeaderSecName = string.Empty;
            DataTable dtblQueryID = null;
            string strSCDateTime = null;
            int intDBStatus = -1;
            string strStatus = "J";
            string strResourceDesc = string.Empty;
            string strDescription = string.Empty;
            string strManualQuery = string.Empty;
            try
            {
                GlobalizationManager objGlobal = new GlobalizationManager();
                string strCurrentTime = TimeZoneUtility.GetUTC();
                if (pstrResourceID.Contains("RES_"))
                    strDescription = objGlobal.GetResourceLabel(pstrLanguage, pstrResourceID, ref strResourceDesc);
                else
                    strDescription = pstrResourceID;

                strSCDateTime = TimeZoneUtility.GetUTC();
                dtblQueryID = new DataTable();
                if (pstrDeleteType == "RESUBMIT")
                {
                    strStatus = "F";
                    pstrDeleteType = "Section";
                    strManualQuery = " AND QUERYDETAILS.QUERYID NOT IN (SELECT DISTINCT QueryTrails.QUERYID FROM QueryTrails INNER JOIN QUERYDETAILS ON QUERYDETAILS.QueryID = QueryTrails.QueryID";
                    strManualQuery = strManualQuery + " WHERE  CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID + " AND FIELDID=" + pstrFieldID + " AND ";
                    strManualQuery = strManualQuery + " DESCRIPTION = 'Manual Query Raised.')";
                }

                if (strManualQuery != string.Empty)
                {

                    strQuery.Append("(SELECT DISTINCT QUERYDETAILS.QUERYID FROM QUERYDETAILS INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID  WHERE CRFOBJECTID = " + pstrCRFObjectID);
                    strQuery.Append(" AND VISITID = " + pstrVisitID);
                    strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                    strQuery.Append(" AND FIELDID=" + pstrFieldID);
                    strQuery.Append(" AND QUERYMASTER.STATUS NOT IN ('F','J','S','U','R','E')");
                    if (strManualQuery != string.Empty)
                        strQuery.Append(strManualQuery);
                    strQuery.Append(")");
                }
                else
                {
                    strQuery.Append("SELECT DISTINCT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = " + pstrCRFObjectID);
                    strQuery.Append(" AND VISITID = " + pstrVisitID);
                    strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                    strQuery.Append(" AND FIELDID=" + pstrFieldID);
                }
                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParam, dtrUpdate);
                dtblQueryID.Load(objIDReader);
                objIDReader.Close();


                strQuery.Length = 0;


                // Update Query Status in QUERYMASTER table
                strQuery.Append("UPDATE QUERYMASTER SET PREVSTATUS = STATUS, STATUS = '" + strStatus + "' WHERE QUERYID IN ");
                strQuery.Append("(SELECT  DISTINCT QUERYDETAILS.QUERYID FROM QUERYDETAILS INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID WHERE CRFOBJECTID = " + pstrCRFObjectID);
                strQuery.Append(" AND VISITID = " + pstrVisitID);
                strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                strQuery.Append(" AND FIELDID=" + pstrFieldID);
                strQuery.Append(" AND QUERYMASTER.STATUS NOT IN ('F','J','S','U','R','E')");
                if (strManualQuery != string.Empty)
                    strQuery.Append(strManualQuery);
                strQuery.Append(")");

                intDBStatus = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                // Insert into Query Auditrail table - QUERYTRAILS

                foreach (DataRow dRow in dtblQueryID.Rows)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES(");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strSCDateTime + "')");

                    strQuery.Append(",'" + dRow["QUERYID"].ToString() + "',");
                    strQuery.Append("'" + strDescription + "',");
                    strQuery.Append("'" + pstrLogComments + "',");
                    strQuery.Append("'" + pstrLoginID + "'");
                    strQuery.Append(")");
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                blnStatus = true;
            }
            catch (Exception ex)
            {
                blnStatus = false;
                throw ex;
            }
            finally
            {
                if (dtblQueryID != null)
                {
                    dtblQueryID.Dispose();
                }
            }
        }

        #endregion UpdateFieldLevelQuery

        #region UpdateRowFieldLevelQuery
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : UpdateRowFieldLevelQuery
       Description : This method used to update the queries during row field level change data without query
       Author :  Prakash Natarajan
       Arguments : pstrTrialName,pstrLoginID,pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrSectionName,pstrComments,pstrDescription,pstrLogComments,pstrVersionID,pstrSectionType,pstrDeleteType,pstrSiteType
       Returns : bool
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public void UpdateRowFieldLevelQuery(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRRowID, string pstrFieldID, string pstrResourceID, string pstrLogComments, string pstrSiteType, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, ref bool blnStatus, char pchrStatustoUpdate)
        {
            string strSQL = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            string strHeaderSecName = string.Empty;
            DataTable dtblQueryID = null;
            string strSCDateTime = null;
            int intDBStatus = -1;
            string strResourceDesc = string.Empty;
            string strDescription = string.Empty;
            try
            {
                GlobalizationManager objGlobal = new GlobalizationManager();
                string strCurrentTime = TimeZoneUtility.GetUTC();
                if (pstrResourceID.Contains("RES_"))
                    strDescription = objGlobal.GetResourceLabel(pstrLanguage, pstrResourceID, ref strResourceDesc);
                else
                    strDescription = pstrResourceID;

                strSCDateTime = TimeZoneUtility.GetUTC();
                dtblQueryID = new DataTable();
                // Update Query Status in QUERYMASTER table
                strQuery.Append("UPDATE QUERYMASTER SET PREVSTATUS = STATUS, STATUS = '" + pchrStatustoUpdate + "' WHERE QUERYID IN ");
                strQuery.Append("(SELECT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = " + pstrCRFObjectID);
                strQuery.Append(" AND VISITID = " + pstrVisitID);
                strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                strQuery.Append(" AND MR_ROWID = " + pstrMRRowID);
                strQuery.Append(" AND FIELDID = " + pstrFieldID);

                strQuery.Append(")");
                intDBStatus = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                // Insert into Query Auditrail table - QUERYTRAILS
                strQuery.Length = 0;
                strQuery.Append("SELECT DISTINCT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = " + pstrCRFObjectID);
                strQuery.Append(" AND VISITID = " + pstrVisitID);
                strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                strQuery.Append(" AND MR_ROWID = " + pstrMRRowID);
                strQuery.Append(" AND FIELDID = " + pstrFieldID);

                dtblQueryID = pobjDBHelper.FillDataTable(strQuery.ToString());
                foreach (DataRow dRow in dtblQueryID.Rows)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES(");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strSCDateTime + "')");

                    strQuery.Append(",'" + dRow["QUERYID"].ToString() + "',");
                    strQuery.Append("'" + strDescription + "',");
                    strQuery.Append("'" + pstrLogComments + "',");
                    strQuery.Append("'" + pstrLoginID + "'");
                    strQuery.Append(")");
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                blnStatus = true;
            }
            catch (Exception ex)
            {
                blnStatus = false;
                throw ex;
            }
            finally
            {
                if (dtblQueryID != null)
                {
                    dtblQueryID.Dispose();
                }
            }
        }

        #endregion UpdateRowFieldLevelQuery

        #region GetFieldCodeName
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFieldCodeName
        Description : To get the codename for the field
        Author : Prakash Natarajan
        Arguments : pstrTrialName, pstrCodeListName,pstrCodeValue
        Returns : lstrCodeName
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetFieldCodeName(string pstrTrialName, string pstrCodeListName, string pstrCodeValue, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrQuery = string.Empty;
            string lstrCodeName = string.Empty;
            try
            {
                lstrQuery = "SELECT CODENAME FROM CODELISTS WHERE CODELISTNAME = '" + pstrCodeListName + "' AND CODEVALUE= " + pstrCodeValue;
                lstrCodeName = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrQuery, pobjTrans));
            }
            catch (Exception)
            {
                throw;
            }
            return lstrCodeName;
        }
        #endregion GetFieldCodeName

        #region GetAnsweredandApprovedQueriesForSubject
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAnsweredandApprovedQueriesForSubject
        Description : To get the codename for the field
        Author : Vasanth Manoharan
        Arguments : pstrTrialName, pstrCRFObjectID,pstrVisitID,pstrSectionID,,
        Returns : lstrCodeName
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetAnsweredandApprovedQueriesForSubject(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID,string pstrFieldID,string MRRowID)
        {
            string lstrSQL = string.Empty;
            string lstrQueryIDs = string.Empty;
            string lstrAddWhereConditions = string.Empty;
            if (pstrFieldID != string.Empty)
                lstrAddWhereConditions += " AND FIELDID in (" + pstrFieldID+") ";
            if (MRRowID != string.Empty)
                lstrAddWhereConditions += " AND MRRowID in (" + MRRowID+") ";
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);

                 if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                 {
                     lstrSQL = "SELECT XMLAGG(XMLELEMENT(e, QUERYID || ',')).EXTRACT('//text()').GetClobVal() QUERYID "
                                + "from (SELECT DISTINCT QUERYDETAILS.QUERYID AS QUERYID FROM QUERYDETAILS "
                                + "INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID "
                                + "WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID;
                     if (lstrAddWhereConditions != string.Empty)
                         lstrSQL += lstrAddWhereConditions;
                            lstrSQL +=" AND QUERYMASTER.STATUS IN ('U','R')) a ";
                 }
                 else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                 {

                     lstrSQL = "SELECT SUBSTRING((SELECT ',' + CAST( QUERYID AS nvarchar) from (SELECT DISTINCT QUERYDETAILS.QUERYID AS QUERYID FROM QUERYDETAILS "
                    + "INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID "
                     + "WHERE CRFOBJECTID =  " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID;
                     if (lstrAddWhereConditions != string.Empty)
                         lstrSQL += lstrAddWhereConditions;
                     lstrSQL += " AND QUERYMASTER.STATUS IN ('U','R')) a FOR XML PATH('')),2,200000) AS QUERYID";
                 }
                 lstrQueryIDs = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));
                 lstrQueryIDs = lstrQueryIDs.Trim().TrimEnd(',');
                 return lstrQueryIDs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CloseBlankQueryForEnteredData
        Description : This method used to close the queries during Subject,Visit and Section delete
        Author : Vasanth Manoharan
        Arguments : pstrTrialName,pstrLoginID,pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrSectionName,pstrComments,pstrDescription,pstrLogComments,pstrVersionID,pstrSectionType,pstrDeleteType,pstrSiteType
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void CloseBlankQueryForEnteredData(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrComments, string pstrResourceID, string pstrLogComments, string pstrSiteType, string pstrDeleteType, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, ref bool blnStatus)
        {
            string strSQL = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            string strHeaderSecName = string.Empty;
            DataTable dtblQueryID = null;
            string strSCDateTime = null;
            int intDBStatus = -1;
            string strStatus = "J";
            string strResourceDesc = string.Empty;
            string strDescription = string.Empty;
            string strManualQuery = string.Empty;
            try
            {
                GlobalizationManager objGlobal = new GlobalizationManager();
                string strCurrentTime = TimeZoneUtility.GetUTC();
                if (pstrResourceID.Contains("RES_"))
                    strDescription = objGlobal.GetResourceLabel(pstrLanguage, pstrResourceID, ref strResourceDesc);
                else
                    strDescription = pstrResourceID;

                strSCDateTime = TimeZoneUtility.GetUTC();
                dtblQueryID = new DataTable();
                if (pstrDeleteType == "RESUBMIT")
                {
                    strStatus = "F";
                    pstrDeleteType = "Section";
                    strManualQuery = " AND QUERYDETAILS.QUERYID NOT IN (SELECT DISTINCT QueryTrails.QUERYID FROM QueryTrails INNER JOIN QUERYDETAILS ON QUERYDETAILS.QueryID = QueryTrails.QueryID";
                    strManualQuery = strManualQuery + " WHERE  CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID + " AND";
                    strManualQuery = strManualQuery + " DESCRIPTION = 'Manual Query Raised.')";
                }

                    strQuery.Append("(SELECT DISTINCT QUERYDETAILS.QUERYID FROM QUERYDETAILS INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID  WHERE CRFOBJECTID = " + pstrCRFObjectID);
                    if (pstrDeleteType == "Visit" || pstrDeleteType == "Section")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                    if (pstrDeleteType == "Section")
                        strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                    strQuery.Append(" AND QUERYMASTER.STATUS NOT IN ('F','J','S','U','R','E')");
                    if (strManualQuery != string.Empty)
                        strQuery.Append(strManualQuery);
                    strQuery.Append(" AND QUERYMASTER.QueryDescription='Row added after submission'");
                    strQuery.Append(")");

                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParam, dtrUpdate);
                dtblQueryID.Load(objIDReader);
                objIDReader.Close();


                strQuery.Length = 0;


                // Update Query Status in QUERYMASTER table
                strQuery.Append("UPDATE QUERYMASTER SET PREVSTATUS = STATUS, STATUS = '" + strStatus + "' WHERE QUERYID IN ");
                strQuery.Append("(SELECT  DISTINCT QUERYDETAILS.QUERYID FROM QUERYDETAILS INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID WHERE CRFOBJECTID = " + pstrCRFObjectID);
                if (pstrDeleteType == "Visit" || pstrDeleteType == "Section")
                    strQuery.Append(" AND VISITID = " + pstrVisitID);
                if (pstrDeleteType == "Section")
                    strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                strQuery.Append(" AND QUERYMASTER.STATUS NOT IN ('F','J','S','U','R','E')");
                if (strManualQuery != string.Empty)
                    strQuery.Append(strManualQuery);
                strQuery.Append(" AND QUERYMASTER.QueryDescription='Row added after submission'");
                strQuery.Append(")");

                intDBStatus = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                // Insert into Query Auditrail table - QUERYTRAILS

                foreach (DataRow dRow in dtblQueryID.Rows)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES(");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strSCDateTime + "')");

                    strQuery.Append(",'" + dRow["QUERYID"].ToString() + "',");
                    strQuery.Append("'" + strDescription + "',");
                    strQuery.Append("'" + pstrLogComments + "',");
                    strQuery.Append("'" + pstrLoginID + "'");
                    strQuery.Append(")");
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                blnStatus = true;
            }
            catch (Exception ex)
            {
                blnStatus = false;
                throw ex;
            }
            finally
            {
                if (dtblQueryID != null)
                {
                    dtblQueryID.Dispose();
                }
            }
        }

        public void CloseBlankQueryForEnteredDataRow(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRRowID, string pstrResourceID, string pstrLogComments, string pstrSiteType, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, ref bool blnStatus, char pchrStatustoUpdate)
        {
            string strSQL = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            string strHeaderSecName = string.Empty;
            DataTable dtblQueryID = null;
            string strSCDateTime = null;
            int intDBStatus = -1;
            string strResourceDesc = string.Empty;
            string strDescription = string.Empty;
            try
            {
                GlobalizationManager objGlobal = new GlobalizationManager();
                string strCurrentTime = TimeZoneUtility.GetUTC();
                if (pstrResourceID.Contains("RES_"))
                    strDescription = objGlobal.GetResourceLabel(pstrLanguage, pstrResourceID, ref strResourceDesc);
                else
                    strDescription = pstrResourceID;

                strSCDateTime = TimeZoneUtility.GetUTC();
                dtblQueryID = new DataTable();

                // Update Query Status in QUERYMASTER table
                strQuery.Append("UPDATE QUERYMASTER SET PREVSTATUS = STATUS, STATUS = '" + pchrStatustoUpdate + "' WHERE QUERYID IN ");
                strQuery.Append("(SELECT  DISTINCT QUERYDETAILS.QUERYID FROM QUERYDETAILS INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID WHERE CRFOBJECTID = " + pstrCRFObjectID);
                strQuery.Append(" AND VISITID = " + pstrVisitID);
                strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                strQuery.Append(" AND MR_ROWID = " + pstrMRRowID);
                strQuery.Append(" AND QUERYMASTER.STATUS NOT IN ('F','J','S','U','R','E')");
                strQuery.Append(" AND QUERYMASTER.QueryDescription='Row added after submission'");
                strQuery.Append(")");

                intDBStatus = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                // Insert into Query Auditrail table - QUERYTRAILS
                strQuery.Length = 0;
                strQuery.Append("(SELECT DISTINCT QUERYDETAILS.QUERYID FROM QUERYDETAILS INNER JOIN QUERYMASTER ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID  WHERE CRFOBJECTID = " + pstrCRFObjectID);
                strQuery.Append(" AND VISITID = " + pstrVisitID);
                strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                strQuery.Append(" AND MR_ROWID = " + pstrMRRowID);
                strQuery.Append(" AND QUERYMASTER.STATUS NOT IN ('F','J','S','U','R','E')");
                strQuery.Append(" AND QUERYMASTER.QueryDescription='Row added after submission'");
                strQuery.Append(")");

                //dtblQueryID = pobjDBHelper.FillDataTable(strQuery.ToString());

                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParam, dtrUpdate);
                dtblQueryID.Load(objIDReader);
                objIDReader.Close();

                foreach (DataRow dRow in dtblQueryID.Rows)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES(");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strSCDateTime + "')");

                    strQuery.Append(",'" + dRow["QUERYID"].ToString() + "',");
                    strQuery.Append("'" + strDescription + "',");
                    strQuery.Append("'" + pstrLogComments + "',");
                    strQuery.Append("'" + pstrLoginID + "'");
                    strQuery.Append(")");
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                blnStatus = true;
            }
            catch (Exception ex)
            {
                blnStatus = false;
                throw ex;
            }
            finally
            {
                if (dtblQueryID != null)
                {
                    dtblQueryID.Dispose();
                }
            }
        }
    }
}
