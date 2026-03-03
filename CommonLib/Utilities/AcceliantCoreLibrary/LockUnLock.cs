/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : LockUnLock
File Name : LockUnLock.cs
Type : LockUnLock Interface 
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
using Acceliant.GlobalizationHandler;

namespace Acceliant.CoreLibrary
{
    public class LockUnLock
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        AuditTrails objAuditTrial = null;
        string[] strarrResourceId = null;
        string mstrDescription = null;       
           
        public bool LockSubject(string pstrTrialName,string pstrCRFObjectID, string pstrStatus,DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CRFDATA SET LOCKSTATUS ='" + pstrStatus +"' WHERE CRFOBJECTID='"+pstrCRFObjectID +"'");
                int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                LockVisit(pstrTrialName, pstrCRFObjectID, "", pstrStatus,pobjDBHelper, dtrUpdate);
                blnReturn = true;
            }
            catch (Exception ExLockSubject)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExLockSubject);                
            }
            finally
            {                
            }
            return blnReturn;
        }
        public bool LockVisit(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrStatus, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CRFVISITS SET LOCKSTATUS = '" + pstrStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID +"'");
                if (pstrVisitID != "")
                {
                    strQuery.Append(" AND VISITID = '" + pstrVisitID + "'");
                }
                int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                LockSection(pstrTrialName, pstrCRFObjectID, pstrVisitID, "", pstrStatus, pobjDBHelper, dtrUpdate);
                blnReturn = true;
            }
            catch (Exception ExLockVisit)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExLockVisit);                
            }
            finally
            {               
            }
            return blnReturn;
        }
        public bool LockSection(string pstrTrialName,string pstrCRFObjectID, string pstrVisitID,string pstrSectionID, string pstrStatus,DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            DataTable ldtblCRFVISITFIELDS = new DataTable();
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CRFVISITSECTIONS SET LOCKSTATUS = '" + pstrStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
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
                objIDReader.Dispose();
                strQuery.Length = 0;
                strQuery.Append("SELECT VERSIONID FROM DEPLOYEDFORMDTLS");
                string strVersionID = Convert.ToString(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));
                bool lblnUpdateRow = false;
                string lstrSectionIDRowLock = string.Empty;
                string lstrVisitIDRowLock = string.Empty;
                for (int lintLoop = 0; lintLoop < ldtblCRFVISITFIELDS.Rows.Count; lintLoop++)
                {
                    if (lstrVisitIDRowLock != Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]))
                    {
                        lstrVisitIDRowLock = Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]);
                        lblnUpdateRow = false;
                    }
                    if (lstrSectionIDRowLock != Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]))
                    {
                        lstrSectionIDRowLock = Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]);
                        lblnUpdateRow = false;
                    }
                    if (Convert.ToInt32(ldtblCRFVISITFIELDS.Rows[lintLoop]["ROW_ID"]) == 0)
                    {
                        LockField(pstrTrialName, pstrCRFObjectID, Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["FIELDID"]), pstrStatus, pobjDBHelper, dtrUpdate);
                    }
                    else
                    {
                        if (!lblnUpdateRow)
                        {
                            LockRow(pstrTrialName, pstrCRFObjectID, Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]), string.Empty, "L", strVersionID, pobjDBHelper, dtrUpdate);
                            lblnUpdateRow = true;
                        }
                        LockMREField(pstrTrialName, pstrCRFObjectID, Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["FIELDID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["ROW_ID"]), pstrStatus, pobjDBHelper, dtrUpdate);
                    }
                }
                #region "Field Lock for Cancelled Visits"
                strQuery.Length = 0;
                strQuery.Append("select count(*) from crfvisits WHERE CRFOBJECTID = " + pstrCRFObjectID + " and crfvisits.status = 'A'");
                int lintCancelCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));
                if (lintCancelCount > 0)
                {
                    strQuery.Length = 0;
                    strQuery.Append("select crfvisits.visitid, crfvisitsections.sectionid, allfieldlist.fieldid, 0 as Row_ID from crfvisits ");
                    strQuery.Append("inner join crfvisitsections on crfvisitsections.visitid = crfvisits.visitid ");
                    strQuery.Append("inner join allfieldlist on allfieldlist.sectionid = crfvisitsections.sectionid and allfieldlist.datatype <> 'M' ");
                    strQuery.Append("WHERE crfvisitsections.CRFOBJECTID = " + pstrCRFObjectID + " and crfvisits.status = 'A' ");
                    strQuery.Append("UNION ");
                    strQuery.Append("select crfvisits.visitid, crfvisitsections.sectionid, allmrtablecolumndetails.COLUMNID AS FIELDID, 1 AS ROW_ID from crfvisits ");
                    strQuery.Append("inner join crfvisitsections on crfvisitsections.visitid = crfvisits.visitid ");
                    strQuery.Append("inner join allmrtabledetails on allmrtabledetails.sectionid = crfvisitsections.sectionid ");
                    strQuery.Append("inner join allmrtablecolumndetails on allmrtablecolumndetails.tableid = allmrtabledetails.tableid ");
                    strQuery.Append("WHERE crfvisitsections.CRFOBJECTID = " + pstrCRFObjectID + " and crfvisits.status = 'A' ");
                    strQuery.Append("ORDER BY crfvisits.visitid, crfvisitsections.sectionid, fieldid ");
                    IDataReader objIDReader1 = pobjDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParam, dtrUpdate);
                    ldtblCRFVISITFIELDS.Load(objIDReader1);
                    objIDReader1.Close();
                    objIDReader1.Dispose();
                    lblnUpdateRow = false;
                    lstrSectionIDRowLock = string.Empty;
                    lstrVisitIDRowLock = string.Empty;
                    for (int lintLoop = 0; lintLoop < ldtblCRFVISITFIELDS.Rows.Count; lintLoop++)
                    {
                        if (lstrVisitIDRowLock != Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]))
                        {
                            lstrVisitIDRowLock = Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]);
                            lblnUpdateRow = false;
                        }
                        if (lstrSectionIDRowLock != Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]))
                        {
                            lstrSectionIDRowLock = Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]);
                            lblnUpdateRow = false;
                        }
                        if (Convert.ToInt32(ldtblCRFVISITFIELDS.Rows[lintLoop]["ROW_ID"]) == 0)
                        {
                            LockField(pstrTrialName, pstrCRFObjectID, Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["FIELDID"]), pstrStatus, pobjDBHelper, dtrUpdate);
                        }
                        else
                        {
                            if (!lblnUpdateRow)
                            {
                                LockRow(pstrTrialName, pstrCRFObjectID, Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]), string.Empty, "L", strVersionID, pobjDBHelper, dtrUpdate);
                                lblnUpdateRow = true;
                            }
                            LockMREField(pstrTrialName, pstrCRFObjectID, Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["FIELDID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["ROW_ID"]), pstrStatus, pobjDBHelper, dtrUpdate);
                        }
                    }
                }
                #endregion "Field Lock for Cancelled Visits"
                blnReturn = true;
            }
            catch (Exception ExLockSection)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExLockSection);
            }
            finally
            {
            }
            return blnReturn;
        }
        public bool LockField(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrStatus,DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM FIELDLOCK WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='"+pstrFieldID+"'");
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));

                if (intCount > 0)
                {
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE FIELDLOCK SET LOCKSTATUS = '" + pstrStatus + "' WHERE ");
                    strQuery.Append("CRFOBJECTID ='" + pstrCRFObjectID + "' AND ");
                    strQuery.Append("VISITID ='" + pstrVisitID + "' AND ");
                    strQuery.Append("SECTIONID ='" + pstrSectionID + "' AND ");
                    strQuery.Append("FIELDID ='" + pstrFieldID + "'");
                }
                else
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO FIELDLOCK(CRFOBJECTID,VISITID,SECTIONID,FIELDID,LOCKSTATUS)VALUES(");
                    strQuery.Append("'" + pstrCRFObjectID + "',");
                    strQuery.Append("'" + pstrVisitID + "',");
                    strQuery.Append("'" + pstrSectionID + "',");
                    strQuery.Append("'" + pstrFieldID + "',");
                    strQuery.Append("'" + pstrStatus + "')");
                }
                int intResult1 = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                blnReturn = true;
            }
            catch (Exception ExLockField)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExLockField);
            }
            finally
            {                
            }
            return blnReturn;
        }
        public bool LockMREField(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID,string strMRRowID, string pstrStatus,DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM MRFIELDLOCK WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "' AND MR_ROWID='" + strMRRowID + "'");
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));

                if (intCount > 0)
                {
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE MRFIELDLOCK SET LOCKSTATUS = '" + pstrStatus + "' WHERE ");
                    strQuery.Append("CRFOBJECTID ='" + pstrCRFObjectID + "' AND ");
                    strQuery.Append("VISITID ='" + pstrVisitID + "' AND ");
                    strQuery.Append("SECTIONID ='" + pstrSectionID + "' AND ");
                    strQuery.Append("FIELDID ='" + pstrFieldID + "' AND ");
                    strQuery.Append("MR_ROWID ='" + strMRRowID + "'");
                }
                else
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO MRFIELDLOCK(CRFOBJECTID,VISITID,SECTIONID,FIELDID,MR_ROWID,LOCKSTATUS)VALUES(");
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
            catch (Exception ExLockMREField)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExLockMREField);                
            }
            finally
            {                
            }
            return blnReturn;
        }
        public bool LockRow(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRRowID, string pstrStatus,string pstrVersionID, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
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
                    strQuery.Append("UPDATE " + dtblTableName.Rows[0]["TABLENAME"].ToString() + " SET LOCKSTATUS='" + pstrStatus + "' WHERE CRFOBJECTID ='" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' ");
                    if(pstrMRRowID!=string.Empty)
                        strQuery.Append("AND ROW_ID ='" + pstrMRRowID + "'");
                    int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                blnReturn = true;
            }
            catch (Exception ExLockRow)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExLockRow);                
            }
            finally
            {
                if(dtblTableName!=null)
                    dtblTableName.Dispose();
            }
            return blnReturn;
        }
        public bool UnLockSubject(string pstrTrialName, string pstrCRFObjectID, string pstrStatus, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CRFDATA SET LOCKSTATUS ='" + pstrStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
                int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                UnLockVisit(pstrTrialName, pstrCRFObjectID, "", pstrStatus,pobjDBHelper, dtrUpdate);
                blnReturn= true;
            }
            catch (Exception ExUnLockSubject)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExUnLockSubject);
            }
            finally
            {               
            }
            return blnReturn;
        }
        public bool UnLockVisit(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrStatus, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CRFVISITS SET LOCKSTATUS = '" + pstrStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
                if (pstrVisitID != "")
                {
                    strQuery.Append(" AND VISITID = '" + pstrVisitID + "'");
                }
                int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                UnLockSection(pstrTrialName, pstrCRFObjectID, pstrVisitID, "", pstrStatus,pobjDBHelper, dtrUpdate);
                blnReturn= true;
            }
            catch (Exception ExUnLockVisit)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExUnLockVisit);
            }
            finally
            {                
            }
            return blnReturn;
        }
        public bool UnLockSection(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrStatus, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable ldtblCRFVISITFIELDS = new DataTable();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE CRFVISITSECTIONS SET LOCKSTATUS = '" + pstrStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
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
                string lstrSectionIDRowLock = string.Empty;
                string lstrVisitIDRowLock = string.Empty;
                for (int lintLoop = 0; lintLoop < ldtblCRFVISITFIELDS.Rows.Count; lintLoop++)
                {
                    if (lstrVisitIDRowLock != Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]))
                    {
                        lstrVisitIDRowLock = Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]);
                        lblnUpdateRow = false;
                    }
                    if (lstrSectionIDRowLock != Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]))
                    {
                        lstrSectionIDRowLock = Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]);
                        lblnUpdateRow = false;
                    }
                    if (Convert.ToInt32(ldtblCRFVISITFIELDS.Rows[lintLoop]["ROW_ID"]) == 0)
                    {
                        UnLockField(pstrTrialName, pstrCRFObjectID, Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["FIELDID"]), pstrStatus, pobjDBHelper, dtrUpdate);
                    }
                    else
                    {
                        if (!lblnUpdateRow)
                        {
                            UnLockRow(pstrTrialName, pstrCRFObjectID, Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]), string.Empty, "U", strVersionID, pobjDBHelper, dtrUpdate);
                            lblnUpdateRow = true;
                        }
                        UnLockMREField(pstrTrialName, pstrCRFObjectID, Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["VISITID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["SECTIONID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["FIELDID"]), Convert.ToString(ldtblCRFVISITFIELDS.Rows[lintLoop]["ROW_ID"]), pstrStatus, pobjDBHelper, dtrUpdate);
                    }
                }
                blnReturn = true;
            }
            catch (Exception ExUnLockSection)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExUnLockSection);
            }
            finally
            {
            }
            return blnReturn;
        }
        public bool UnLockField(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrStatus, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE FIELDLOCK SET LOCKSTATUS = '" + pstrStatus + "' WHERE ");
                strQuery.Append("CRFOBJECTID ='" + pstrCRFObjectID + "' AND ");
                strQuery.Append("VISITID ='" + pstrVisitID + "' AND ");
                strQuery.Append("SECTIONID ='" + pstrSectionID + "' AND ");
                strQuery.Append("FIELDID ='" + pstrFieldID + "'");
                int intResult1 = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                blnReturn = true;
            }
            catch (Exception ExUnLockField)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExUnLockField);                
            }
            finally
            {                
            }
            return blnReturn;
        }
        public bool UnLockMREField(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string strMRRowID, string pstrStatus, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE MRFIELDLOCK SET LOCKSTATUS = '" + pstrStatus + "' WHERE ");
                strQuery.Append("CRFOBJECTID ='" + pstrCRFObjectID + "' AND ");
                strQuery.Append("VISITID ='" + pstrVisitID + "' AND ");
                strQuery.Append("SECTIONID ='" + pstrSectionID + "' AND ");
                strQuery.Append("FIELDID ='" + pstrFieldID + "' AND ");
                strQuery.Append("MR_ROWID ='" + strMRRowID + "'");
                int intResult1 = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                blnReturn = true;
            }
            catch (Exception ExUnLockMREField)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExUnLockMREField);
            }
            finally
            {               
            }
            return blnReturn;
        }
        public bool UnLockRow(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRRowID, string pstrStatus,string pstrVersionID, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblTableName = null;
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID='" + pstrSectionID + "' AND VERSIONID='" + pstrVersionID + "'");
                dtblTableName = new DataTable();
                dtblTableName = pobjDBHelper.FillDataTable(strQuery.ToString());

                if (dtblTableName.Rows.Count > 0)
                {
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE " + dtblTableName.Rows[0]["TABLENAME"].ToString() + " SET LOCKSTATUS='" + pstrStatus + "' WHERE CRFOBJECTID ='" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' ");
                    if (pstrMRRowID != string.Empty)
                        strQuery.Append("AND ROW_ID ='" + pstrMRRowID + "'");
                    int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                blnReturn = true;
            }
            catch (Exception ExUnLockRow)
            {
                blnReturn =  false;
                AccLogHandler.LogException(pstrTrialName, ExUnLockRow);                
            }
            finally
            {
                if(dtblTableName!=null)
                    dtblTableName.Dispose();                
            }
             return blnReturn;
        }
        public void GetLockUnLockStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, ref string pstrLockStatus)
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
                        strQuery.Append("SELECT LOCKSTATUS FROM FIELDLOCK WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "'");
                    }
                    else
                    {
                        strQuery.Append("SELECT LOCKSTATUS FROM MRFIELDLOCK WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "' AND MR_ROWID='" + pstrRowID + "'");
                    }
                }
                else
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID='" + pstrSectionID + "'");
                    dtblTableName = new DataTable();
                    dtblTableName = objDBHelper.FillDataTable(strQuery.ToString());

                    strQuery.Length = 0;
                    strQuery.Append("SELECT LOCKSTATUS FROM " + dtblTableName.Rows[0]["TABLENAME"].ToString() + " WHERE CRFOBJECTID ='" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID ='" + pstrRowID + "'");
                }
                pstrLockStatus = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
            }
            catch (Exception ExGetLockUnLockStatus)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetLockUnLockStatus);
            }
            finally
            {
            }
        }


        #region Reverse Unlock From Field to Subject
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UnLockFieldSectionVisitSubject
        Description : This Method is used to Unlock field Section Visit Subject  level
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName,pstrLanguage,pstrLoginID,pstrDeviceType, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID,pstrRowID, pstrStatus, pobjDBHelper, dtrUpdate
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UnLockFieldSectionVisitSubject(string pstrTrialName,string pstrLanguage,string pstrLoginID,string pstrDeviceType, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID,string pstrRowID, string pstrStatus, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable ldtblCRFVISITFIELDS = new DataTable();
            bool blnReturn = false;
            objAuditTrial = new AuditTrails();
            string strResourceDesc = string.Empty;           
            try
            {
               strarrResourceId =  new string[4];
                strarrResourceId[0] = "RES_LBL_DATAUNLOCKED";
                strarrResourceId[1] = "RES_LBL_SECTIONUNLOCKED";
                strarrResourceId[2] = "RES_LBL_VISITUNLOCKED";
                strarrResourceId[3] = "RES_LBL_CRFUNLOCKED";           

                GlobalizationManager objGlobal = new GlobalizationManager();
                mstrDescription = objGlobal.GetResourceLabel(pstrLanguage, "RES_LBL_PARENTUNLOCKEDMSG", ref strResourceDesc);
               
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
                string lstrSectionIDRowLock = string.Empty;
                string lstrVisitIDRowLock = string.Empty;

                if (pstrRowID == "0")
                {
                    UnLockFieldLevel(pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrStatus,strVersionID, pobjDBHelper, dtrUpdate);
                }
                else
                 {
                     UnLockRowLevel(pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, "U", strVersionID, pobjDBHelper, dtrUpdate);
                     UnLockMREFieldLevel(pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrStatus, strVersionID, pobjDBHelper, dtrUpdate);
                 }
             
            }
            catch (Exception exUnLockFieldSectionVisitSubject)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, exUnLockFieldSectionVisitSubject);
            }
            return blnReturn;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UnLockFieldLevel
        Description : This Method is used to Unlock field level
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType,  pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrStatus,pstrVersionID,  pobjDBHelper, dtrUpdate
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UnLockFieldLevel(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrDeviceType, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrStatus,string pstrVersionID, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM FIELDLOCK WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "' AND LOCKSTATUS !='U'");
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));
                if (intCount >0)
                {
                    UnLockFieldToSection(pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrStatus, pstrVersionID, pobjDBHelper, dtrUpdate);
                strQuery.Length = 0;
                strQuery.Append("UPDATE FIELDLOCK SET LOCKSTATUS = '" + pstrStatus + "' WHERE ");
                strQuery.Append("CRFOBJECTID ='" + pstrCRFObjectID + "' AND ");
                strQuery.Append("VISITID ='" + pstrVisitID + "' AND ");
                strQuery.Append("SECTIONID ='" + pstrSectionID + "' AND ");
                strQuery.Append("FIELDID ='" + pstrFieldID + "'");
                int intResult1 = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, string.Empty, pstrVersionID, pstrLoginID, "U", pstrDeviceType, "", "", Convert.ToString(strarrResourceId[0]), mstrDescription, pobjDBHelper, dtrUpdate);
               }
                blnReturn = true;
            }
            catch (Exception ExUnLockField)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExUnLockField);
            }
            finally
            {
            }
            return blnReturn;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UnLockMREFieldLevel
        Description : This Method is used to Unlock MREfield level
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, strMRRowID, pstrStatus, pstrVersionID, pobjDBHelper, dtrUpdate
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UnLockMREFieldLevel(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrDeviceType, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string strMRRowID, string pstrStatus, string pstrVersionID, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                 strQuery.Length = 0;
                 strQuery.Append("SELECT COUNT(*) FROM MRFIELDLOCK WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "'AND MR_ROWID='" + strMRRowID + "' AND LOCKSTATUS !='U'");
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));
                if (intCount > 0)
                {
                    UnLockFieldToSection(pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrStatus, pstrVersionID, pobjDBHelper, dtrUpdate);
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE MRFIELDLOCK SET LOCKSTATUS = '" + pstrStatus + "' WHERE ");
                    strQuery.Append("CRFOBJECTID ='" + pstrCRFObjectID + "' AND ");
                    strQuery.Append("VISITID ='" + pstrVisitID + "' AND ");
                    strQuery.Append("SECTIONID ='" + pstrSectionID + "' AND ");
                    strQuery.Append("FIELDID ='" + pstrFieldID + "' AND ");
                    strQuery.Append("MR_ROWID ='" + strMRRowID + "'");
                    int intResult1 = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, string.Empty, pstrVersionID, pstrLoginID, "U", pstrDeviceType, "", "", Convert.ToString(strarrResourceId[0]), mstrDescription, pobjDBHelper, dtrUpdate);
                }
                blnReturn = true;
            }
            catch (Exception ExUnLockMREField)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExUnLockMREField);
            }
            finally
            {
            }
            return blnReturn;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UnLockRowLevel
        Description : This Method is used to Unlock Row level
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrMRRowID, pstrStatus, pstrVersionID, pobjDBHelper, dtrUpdate
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UnLockRowLevel(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrDeviceType, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRRowID, string pstrStatus, string pstrVersionID, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblTableName = null;
            bool blnReturn = false;
            try
            {

                strQuery.Length = 0;
                strQuery.Append("SELECT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID='" + pstrSectionID + "' AND VERSIONID='" + pstrVersionID + "' AND LOCKSTATUS !='U'");
                dtblTableName = new DataTable();
                dtblTableName = pobjDBHelper.FillDataTable(strQuery.ToString());

                if (dtblTableName.Rows.Count > 0)
                {
                    UnLockFieldToSection(pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrStatus, pstrVersionID, pobjDBHelper, dtrUpdate);
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE " + dtblTableName.Rows[0]["TABLENAME"].ToString() + " SET LOCKSTATUS='" + pstrStatus + "' WHERE CRFOBJECTID ='" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' ");
                    if (pstrMRRowID != string.Empty)
                        strQuery.Append("AND ROW_ID ='" + pstrMRRowID + "'");
                    int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, pstrMRRowID, pstrVersionID, pstrLoginID, "U", pstrDeviceType, "", "", Convert.ToString(strarrResourceId[0]), mstrDescription, pobjDBHelper, dtrUpdate);
                }
                blnReturn = true;
            }
            catch (Exception ExUnLockRow)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExUnLockRow);
            }
            finally
            {
                if (dtblTableName != null)
                    dtblTableName.Dispose();
            }
            return blnReturn;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UnLockFieldToSection
        Description : This Method is used to Unlock Section level
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrStatus,pstrVersionID,  pobjDBHelper, dtrUpdate
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UnLockFieldToSection(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrDeviceType, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrStatus,string pstrVersionID,  DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable ldtblCRFVISITFIELDS = new DataTable();
            bool blnReturn = false;
            try
            {
                 strQuery.Length = 0;
                 strQuery.Append("SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND LOCKSTATUS='L'");
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));
                if (intCount > 0)
                {
                    UnLockSectionToVisit(pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, pstrCRFObjectID, pstrVisitID, pstrStatus, pstrVersionID, pobjDBHelper, dtrUpdate);
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE CRFVISITSECTIONS SET LOCKSTATUS = '" + pstrStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
                    if (pstrVisitID != "")
                    {
                        strQuery.Append(" AND VISITID = '" + pstrVisitID + "'");
                    }
                    if (pstrSectionID != "")
                    {
                        strQuery.Append(" AND SECTIONID = '" + pstrSectionID + "'");
                    }
                    int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, string.Empty, pstrVersionID, pstrLoginID, "U", pstrDeviceType, "", "", Convert.ToString(strarrResourceId[1]), mstrDescription, pobjDBHelper, dtrUpdate);
                }
                blnReturn = true;
            }
            catch (Exception ExUnLockSection)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExUnLockSection);
            }
            finally
            {
            }
            return blnReturn;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UnLockSectionToVisit
        Description : This Method is used to Unlock Visit level
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, pstrCRFObjectID, pstrVisitID, pstrStatus,pstrVersionID,  pobjDBHelper, dtrUpdate
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UnLockSectionToVisit(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrDeviceType, string pstrCRFObjectID, string pstrVisitID, string pstrStatus,string pstrVersionID,  DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {              
                 strQuery.Length = 0;
                 strQuery.Append("SELECT COUNT(*) FROM CRFVISITS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND LOCKSTATUS='L'");
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));
                if (intCount > 0)
                {
                    UnLockVisitToSubject(pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, pstrCRFObjectID, pstrStatus, pstrVersionID, pobjDBHelper, dtrUpdate);
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE CRFVISITS SET LOCKSTATUS = '" + pstrStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
                    if (pstrVisitID != "")
                    {
                        strQuery.Append(" AND VISITID = '" + pstrVisitID + "'");
                    }
                    int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, string.Empty, string.Empty, string.Empty, pstrVersionID, pstrLoginID, "U", pstrDeviceType, "", "", Convert.ToString(strarrResourceId[2]), mstrDescription, pobjDBHelper, dtrUpdate);
                }               
                blnReturn = true;
            }
            catch (Exception ExUnLockVisit)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExUnLockVisit);
            }
            finally
            {
            }
            return blnReturn;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UnLockVisitToSubject
        Description : This Method is used to Unlock Subject level
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName, pstrLanguage, pstrLoginID, pstrDeviceType, pstrCRFObjectID, pstrStatus,pstrVersionID,  pobjDBHelper, dtrUpdate
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UnLockVisitToSubject(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrDeviceType, string pstrCRFObjectID, string pstrStatus,string pstrVersionID,  DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            bool blnReturn = false;
            try
            {
                  strQuery.Length = 0;
                  strQuery.Append("SELECT COUNT(*) FROM CRFDATA WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND LOCKSTATUS='L'");
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));
                if (intCount > 0)
                {
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE CRFDATA SET LOCKSTATUS ='" + pstrStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
                    int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, string.Empty, string.Empty, string.Empty, string.Empty, pstrVersionID, pstrLoginID, "U", pstrDeviceType, "", "", Convert.ToString(strarrResourceId[3]), mstrDescription, pobjDBHelper, dtrUpdate);
                }               
                blnReturn = true;
            }
            catch (Exception ExUnLockSubject)
            {
                blnReturn = false;
                AccLogHandler.LogException(pstrTrialName, ExUnLockSubject);
            }
            finally
            {
            }
            return blnReturn;
        }

        # endregion
    }
}
