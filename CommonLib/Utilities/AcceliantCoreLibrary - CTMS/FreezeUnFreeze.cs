/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : FreezeUnFreeze
File Name : FreezeUnFreeze.cs
Type : FreezeUnFreeze Interface 
Description : This class helps to update freeze and unfreeze status
Author : GOWRISHANKAR S
Copyright : Trianz
Current Version : 0.00
Created on : 14-Oct-2015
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

namespace Acceliant.CoreLibrary
{
    public class FreezeUnFreeze
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FreezeSubject
        Description : This Method is used to freeze/unfreeze subject level
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrCRFObjectID, pstrStatus, pobjDBHelper, dtrUpdate
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool FreezeSubject(string pstrTrialName,string pstrCRFObjectID, string pstrStatus,DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CRFDATA SET FREEZESTATUS ='" + pstrStatus +"' WHERE CRFOBJECTID='"+pstrCRFObjectID +"'");
                int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                FreezeVisit(pstrTrialName, pstrCRFObjectID, "", pstrStatus,pobjDBHelper, dtrUpdate);
                blnReturn = true;
            }
            catch (Exception ExFreezeSubject)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExFreezeSubject);                
            }
            return blnReturn;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FreezeVisit
        Description : This Method is used to freeze/unfreeze visit level
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrStatus, pobjDBHelper, dtrUpdate
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool FreezeVisit(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrStatus, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CRFVISITS SET FREEZESTATUS = '" + pstrStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID +"'");
                if (pstrVisitID != "")
                {
                    strQuery.Append(" AND VISITID = '" + pstrVisitID + "'");
                }
                int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                FreezeSection(pstrTrialName, pstrCRFObjectID, pstrVisitID, "", pstrStatus, pobjDBHelper, dtrUpdate);
                blnReturn = true;
            }
            catch (Exception ExFreezeVisit)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExFreezeVisit);                
            }
            return blnReturn;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FreezeSection
        Description : This Method is used to freeze/unfreeze section level
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrStatus, pobjDBHelper, dtrUpdate
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool FreezeSection(string pstrTrialName,string pstrCRFObjectID, string pstrVisitID,string pstrSectionID, string pstrStatus,DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            DataTable ldtblCRFVISITFIELDS = new DataTable();
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CRFVISITSECTIONS SET FREEZESTATUS = '" + pstrStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
                if (pstrVisitID != "")
                {
                    strQuery.Append(" AND VISITID = '" + pstrVisitID + "'");
                }
                if (pstrSectionID != "")
                {
                    strQuery.Append(" AND SECTIONID = '" + pstrSectionID + "'");
                }
                int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                strQuery.Length = 0;
                strQuery.Append("SELECT VISITID, SECTIONID, FIELDID, ROW_ID FROM CRFVISITFIELDS WHERE CRFOBJECTID = " + pstrCRFObjectID);
                if (pstrVisitID != "")
                {
                    strQuery.Append(" AND VISITID = '" + pstrVisitID + "'");
                }
                if (pstrSectionID != "")
                {
                    strQuery.Append(" AND SECTIONID = '" + pstrSectionID + "'");
                }
                strQuery.Append(" ORDER BY VISITID, SECTIONID, ROW_ID, FIELDID");
                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParam, dtrUpdate);
                ldtblCRFVISITFIELDS.Load(objIDReader);
                objIDReader.Close();
                strQuery.Length = 0;
                strQuery.Append("SELECT VERSIONID FROM DEPLOYEDFORMDTLS");
                string strVersionID = Convert.ToString(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));
                bool lblnUpdateRow = false;
                string lstrSectionIDRowFreeze = string.Empty;
                string lstrVisitIDRowFreeze = string.Empty;
                for (int lintLoop = 0; lintLoop < ldtblCRFVISITFIELDS.Rows.Count; lintLoop++)
                {
                    if (lstrVisitIDRowFreeze != Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]))
                    {
                        lstrVisitIDRowFreeze = Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]);
                        lblnUpdateRow = false;
                    }
                    if (lstrSectionIDRowFreeze != Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]))
                    {
                        lstrSectionIDRowFreeze = Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]);
                        lblnUpdateRow = false;
                    }
                    if (Convert.ToInt32(ldtblCRFVISITFIELDS.Rows[lintLoop]["ROW_ID"]) == 0)
                    {
                        FreezeField(pstrTrialName, pstrCRFObjectID, Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["FIELDID"]), pstrStatus, pobjDBHelper, dtrUpdate);
                    }
                    else
                    {
                        if (!lblnUpdateRow)
                        {
                            FreezeRow(pstrTrialName, pstrCRFObjectID, Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]), string.Empty, pstrStatus, strVersionID, pobjDBHelper, dtrUpdate);
                            lblnUpdateRow = true;
                        }
                        FreezeMREField(pstrTrialName, pstrCRFObjectID, Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["FIELDID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["ROW_ID"]), pstrStatus, pobjDBHelper, dtrUpdate);
                    }
                }
                blnReturn = true;
            }
            catch (Exception ExFreezeSection)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExFreezeSection);
            }
            return blnReturn;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FreezeField
        Description : This Method is used to freeze/unfreeze field level
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrStatus, pobjDBHelper, dtrUpdate
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool FreezeField(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrStatus,DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM FIELDFREEZE WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='"+pstrFieldID+"'");
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));

                if (intCount > 0)
                {
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE FIELDFreeze SET FREEZESTATUS = '" + pstrStatus + "' WHERE ");
                    strQuery.Append("CRFOBJECTID ='" + pstrCRFObjectID + "' AND ");
                    strQuery.Append("VISITID ='" + pstrVisitID + "' AND ");
                    strQuery.Append("SECTIONID ='" + pstrSectionID + "' AND ");
                    strQuery.Append("FIELDID ='" + pstrFieldID + "'");
                }
                else
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO FIELDFREEZE(CRFOBJECTID,VISITID,SECTIONID,FIELDID,FreezeSTATUS)VALUES(");
                    strQuery.Append("'" + pstrCRFObjectID + "',");
                    strQuery.Append("'" + pstrVisitID + "',");
                    strQuery.Append("'" + pstrSectionID + "',");
                    strQuery.Append("'" + pstrFieldID + "',");
                    strQuery.Append("'" + pstrStatus + "')");
                }
                int intResult1 = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                blnReturn = true;
            }
            catch (Exception ExFreezeField)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExFreezeField);
            }
            return blnReturn;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FreezeMREField
        Description : This Method is used to freeze/unfreeze mre field level
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, strMRRowID, pstrStatus, pobjDBHelper, dtrUpdate
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool FreezeMREField(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID,string strMRRowID, string pstrStatus,DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM MRFIELDFREEZE WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "' AND MR_ROWID='" + strMRRowID + "'");
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));

                if (intCount > 0)
                {
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE MRFIELDFREEZE SET FreezeSTATUS = '" + pstrStatus + "' WHERE ");
                    strQuery.Append("CRFOBJECTID ='" + pstrCRFObjectID + "' AND ");
                    strQuery.Append("VISITID ='" + pstrVisitID + "' AND ");
                    strQuery.Append("SECTIONID ='" + pstrSectionID + "' AND ");
                    strQuery.Append("FIELDID ='" + pstrFieldID + "' AND ");
                    strQuery.Append("MR_ROWID ='" + strMRRowID + "'");
                }
                else
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO MRFIELDFREEZE(CRFOBJECTID,VISITID,SECTIONID,FIELDID,MR_ROWID,FreezeSTATUS)VALUES(");
                    strQuery.Append("'" + pstrCRFObjectID + "',");
                    strQuery.Append("'" + pstrVisitID + "',");
                    strQuery.Append("'" + pstrSectionID + "',");
                    strQuery.Append("'" + pstrFieldID + "',");
                    strQuery.Append("'" + strMRRowID + "',");
                    strQuery.Append("'" + pstrStatus + "')");
                }
                int intResult1 = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                blnReturn = true;
            }
            catch (Exception ExFreezeMREField)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExFreezeMREField);                
            }
            return blnReturn;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FreezeRow
        Description : This Method is used to freeze/unfreeze mre row level
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, strMRRowID, pstrStatus, pobjDBHelper, dtrUpdate
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool FreezeRow(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRRowID, string pstrStatus,string pstrVersionID, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblTableName = null;
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID='"+pstrSectionID+"' AND VERSIONID='"+pstrVersionID+"'");
                dtblTableName = new DataTable();
                dtblTableName = pobjDBHelper.FillDataTable(strQuery.ToString());
                
                if (dtblTableName.Rows.Count > 0)
                {
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE " + dtblTableName.Rows[0]["TABLENAME"].ToString() + " SET FreezeSTATUS='" + pstrStatus + "' WHERE CRFOBJECTID ='" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' ");
                    if(pstrMRRowID!=string.Empty)
                        strQuery.Append("AND ROW_ID ='" + pstrMRRowID + "'");
                    int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                blnReturn = true;
            }
            catch (Exception ExFreezeRow)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExFreezeRow);                
            }
            finally
            {
                if(dtblTableName!=null)
                    dtblTableName.Dispose();
            }
            return blnReturn;
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetFreezeUnFreezeStatus
       Description : This Method is used to get freeze/unfreeze status
       Author : GOWRISHANKAR S
       Arguments : pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, strMRRowID, pstrFreezeStatus
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public void GetFreezeUnFreezeStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, ref string pstrFreezeStatus)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblTableName = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                if (pstrFieldID != "")
                {
                    if (pstrRowID == "0")
                    {
                        strQuery.Append("SELECT FREEZESTATUS FROM FIELDFREEZE WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "'");
                    }
                    else
                    {
                        strQuery.Append("SELECT FREEZESTATUS FROM MRFIELDFREEZE WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "' AND MR_ROWID='" + pstrRowID + "'");
                    }
                }
                else
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID='" + pstrSectionID + "'");
                    dtblTableName = new DataTable();
                    dtblTableName = objDBHelper.FillDataTable(strQuery.ToString());

                    strQuery.Length = 0;
                    strQuery.Append("SELECT FREEZESTATUS FROM " + dtblTableName.Rows[0]["TABLENAME"].ToString() + " WHERE CRFOBJECTID ='" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID ='" + pstrRowID + "'");
                }
                pstrFreezeStatus = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
            }
            catch (Exception ExGetFreezeUnFreezeStatus)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetFreezeUnFreezeStatus);
            }
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetFreezeUnFreezeStatus
       Description : This Method is used to get Bulk Freeze Audit List
       Author : GOWRISHANKAR S
       Arguments : pstrTrialName, pintTimeZoneDiff
       Returns : DataTable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DataTable GetBulkFreezeAuditList(string pstrTrialName, double pintTimeZoneDiff)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblAuditList = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT A.LOGINID,B.FIRSTNAME,B.LASTNAME,A.SITELIST,A.ACTIONTYPE,A.COMMENTS,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("TO_CHAR((A.TIMESTAMP + " + pintTimeZoneDiff + "/24), 'DD-MON-YYYY HH24:MI:SS') TSTAMP");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("REPLACE(CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),A.TIMESTAMP),106),' ','-') + ' ' + CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),A.TIMESTAMP),108) AS TSTAMP");
                }
                strQuery.Append(" FROM CRFBULKFRZEUNFRZEAUDITTRAILS A, CTUSER B WHERE A.LOGINID=B.LOGINID ORDER BY TIMESTAMP DESC");
                dtblAuditList = new DataTable();
                dtblAuditList = objDBHelper.FillDataTable(strQuery.ToString());
                
            }
            catch (Exception ExGetBulkFreezeAuditList)
            {
                AccLogHandler.LogPageException(pstrTrialName, ExGetBulkFreezeAuditList);
            }
            return dtblAuditList;
         }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetSubjectCount
       Description : This Method is used to get Subject Count to Freeze/UnFreeze
       Author : GOWRISHANKAR S
       Arguments : pstrTrialName, lstrSiteIDs
       Returns : int
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public int GetOpenSubjectCount(string pstrTrialName, string lstrSiteIDs)
        {
            string lstrQuery = string.Empty;
            int lintCount = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrQuery = "SELECT COUNT(*) FROM CRFDATA WHERE SITEID IN (" + lstrSiteIDs + ") AND (UPPER(SUBJECTSTATUS) like UPPER('ENROLLED') OR UPPER(SUBJECTSTATUS) like UPPER('SIGNATURE REQUIRED') OR UPPER(SUBJECTSTATUS) like UPPER('SCREENING'))";
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
            }
            catch (Exception ExGetSubjectCount)
            {
                AccLogHandler.LogPageException(pstrTrialName, ExGetSubjectCount);
            }
            return lintCount;
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetSubjectCount
       Description : This Method is used to get Subject Count to Freeze/UnFreeze
       Author : GOWRISHANKAR S
       Arguments : pstrTrialName, pstrStatus, lstrSiteIDs
       Returns : DataTable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DataTable GetSubjectsforFreeze(string pstrTrialName, string pstrStatus, string pstrSiteIDs)
        {
            string lstrQuery =string.Empty;
            DataTable dtblCRFObjectID = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrQuery = "SELECT CRFOBJECTID FROM CRFDATA WHERE ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = lstrQuery + "NVL(FREEZESTATUS,' ') <> '" + pstrStatus + "' ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = lstrQuery + "ISNULL(FREEZESTATUS,' ') <> '" + pstrStatus + "' ";
                lstrQuery = lstrQuery + "AND SITEID IN (" + pstrSiteIDs + ")";
                dtblCRFObjectID = objDBHelper.FillDataTable(lstrQuery);
            }
            catch (Exception ExGetSubjectsforFreeze)
            {
                AccLogHandler.LogPageException(pstrTrialName, ExGetSubjectsforFreeze);
            }
            return dtblCRFObjectID;
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetSubjectCount
       Description : This Method is used to Log CRF Bulk Freeze Audit Trial
       Author : GOWRISHANKAR S
       Arguments : pstrTrialName, strLoginID, pstrStatus, pstrSiteIdentifiers, pstrComments, pobjDBHelper, dtrUpdate
       Returns : n/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public void LogCRFBulkFreezeAuditTrial(string pstrTrialName, string strLoginID, string pstrStatus, string pstrSiteIdentifiers, string pstrComments,  DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder lstrQuery = new StringBuilder();
            string strCurrentTime = TimeZoneUtility.GetUTC();            
            try
            {
                lstrQuery.Length = 0;
                lstrQuery.Append("INSERT INTO CRFBULKFRZEUNFRZEAUDITTRAILS(LOGINID,TIMESTAMP,SITELIST,ACTIONTYPE,COMMENTS)VALUES(");
                lstrQuery.Append("'" + strLoginID + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrQuery.Append("to_date('" + strCurrentTime + "','mm-dd-yyyy HH24:MI:SS'), ");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrQuery.Append("convert(datetime,'" + strCurrentTime + "'), ");
                }
                lstrQuery.Append("'" + pstrSiteIdentifiers + "',");
                lstrQuery.Append("'" + pstrStatus + "',");
                lstrQuery.Append("'" + pstrComments + "')");
                int intResults = pobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrUpdate);

            }
            catch (Exception ExFreezeSubject)
            {
                AccLogHandler.LogException(pstrTrialName, ExFreezeSubject);
            }
        }
    }
}
