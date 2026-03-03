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

namespace Acceliant.CoreLibrary
{
    public class LockUnLock
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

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

    }
}
