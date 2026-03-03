/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : GlobalUpdate
File Name : DBGlobalUpdate.cs
Type : Business Object 
Description : This class is used to get and set global update related activities
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 19-Aug-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Acceliant.CoreLibrary;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using System.Collections;
using Acceliant.GlobalizationHandler;

namespace Acceliant.GlobalUpdate
{
    public class DBGlobalUpdate
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSubjectSiteID
        Description : This Method is used to get selected Subjects site Id
        Author : GOWRISHANKAR S
        Arguments : pstrLanguage, pobjDBHelper, pobjTrans
        Returns : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public int GetSubjectSiteID(string pstrTrialName, string pstrCRFObjectID)
        {
            string lstrSelectQuery = string.Empty;
            int lintSiteID = 0;
            Hashtable htblGlobalUpdateAuditTrial = new Hashtable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT SITEID FROM CRFDATA WHERE CRFOBJECTID = " + pstrCRFObjectID;
                lintSiteID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSelectQuery));
            }
            catch (Exception ExGetGlobalUpdateID)
            {
                throw ExGetGlobalUpdateID;
            }
            return lintSiteID;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalUpdateID
        Description : This Method is used to get global update sequence ID
        Author : GOWRISHANKAR S
        Arguments : pstrLanguage, pobjDBHelper, pobjTrans
        Returns : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public int GetGlobalUpdateID(string pstrTrialName, string pstrLoginID, string pstrComments, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            int lintGlobalUpdateID = 0;
            Hashtable htblGlobalUpdateAuditTrial =new Hashtable();
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT GLOBALUPDATEIDSEQ.NEXTVAL NEXTGLOBALUPDATEID FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT NEXT VALUE FOR GLOBALUPDATEIDSEQ AS NEXTGLOBALUPDATEID";
                lintGlobalUpdateID = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSelectQuery.ToString(), pobjTrans));
            }
            catch(Exception ExGetGlobalUpdateID)
            {
                throw ExGetGlobalUpdateID;
            }
            return lintGlobalUpdateID;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GlobalUpdteAuditTrial
        Description : This Method is used to get global update sequence ID
        Author : GOWRISHANKAR S
        Arguments : pobjDBHelper
        Returns : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GlobalUpdteAuditTrial(string pstrTrialName, string pstrLoginID, string pstrLanguage, Hashtable phtblGlobalUpdateAuditTrial, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            StringBuilder lstrInsertQuery = new StringBuilder();
            string lstrDescription = string.Empty;
            string lstrResourceDesc = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                lstrDescription = objGlobalization.GetResourceLabel(pstrLanguage, phtblGlobalUpdateAuditTrial["DESCRIPTION"].ToString(), ref lstrResourceDesc);
                
                lstrInsertQuery.Append("INSERT INTO GLOBALUPDATEAUDITTRIALS (GLOBALUPDATEID,DESCRIPTION,TIMESTAMP,LOGINID,COMMENTS) VALUES ( ");
                lstrInsertQuery.Append("'" + phtblGlobalUpdateAuditTrial["GLOBALUPDATEID"].ToString() + "',");
                lstrInsertQuery.Append("'" + lstrDescription + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrInsertQuery.Append("to_date('" + phtblGlobalUpdateAuditTrial["UTCDATETIME"].ToString() + "','mm-dd-yyyy HH24:MI:SS')");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrInsertQuery.Append("convert(datetime,'" + phtblGlobalUpdateAuditTrial["UTCDATETIME"].ToString() + "')");
                lstrInsertQuery.Append(",'" + pstrLoginID + "',");
                lstrInsertQuery.Append("'" + phtblGlobalUpdateAuditTrial["COMMENTS"].ToString() + "'");
                lstrInsertQuery.Append(" ) ");
                pobjDBHelper.ExecuteNonQuery(lstrInsertQuery.ToString(), pobjTrans);
            }
            catch (Exception ExGlobalUpdteAuditTrial)
            {
                throw ExGlobalUpdteAuditTrial;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SaveGlobalUpdateList
        Description : This Method is used to save global update list
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName,pstrLoginID, pstrLanguage, phtblGlobalUpdate, phtblGlobalUpdateList, pobjDBHelper, pobjTrans
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void SaveGlobalUpdateList(string pstrTrialName, string pstrLoginID, string pstrLanguage, Hashtable phtblGlobalUpdate, Hashtable phtblGlobalUpdateList, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            StringBuilder lstrInsertQuery = new StringBuilder();
            Hashtable htblGlobalUpdateAuditTrial = new Hashtable();
            try
            {
                lstrInsertQuery.Append("INSERT INTO GLOBALUPDATEJOBLIST(GLOBALUPDATEID,VISITID,SECTIONID,FIELDID,NEWVALUE,DESCRIPTION,ALLORSOMESITES,LOGINID,");
                lstrInsertQuery.Append("TIMESTAMP,STATUS,MR_ROWID,PAGENUM)");
                lstrInsertQuery.Append("VALUES ( ");
                lstrInsertQuery.Append("'" + phtblGlobalUpdateList["GLOBALUPDATEID"].ToString() + "',");
                lstrInsertQuery.Append("'"+phtblGlobalUpdate["VISITID"].ToString()+"',");
                lstrInsertQuery.Append("'"+phtblGlobalUpdate["SECTIONID"].ToString()+"',");
                lstrInsertQuery.Append("'" + phtblGlobalUpdateList["FIELDID"].ToString() + "',");
                lstrInsertQuery.Append("'" + phtblGlobalUpdateList["NEWVALUE"].ToString() + "',");
                lstrInsertQuery.Append("'" + phtblGlobalUpdate["COMMENTS"].ToString() + "',");
                lstrInsertQuery.Append("'"+phtblGlobalUpdate["ALLORSOMESITES"].ToString()+"',");
                lstrInsertQuery.Append("'"+pstrLoginID+"',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrInsertQuery.Append("to_date('" + phtblGlobalUpdate["UTCDATETIME"].ToString() + "','mm-dd-yyyy HH24:MI:SS')");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrInsertQuery.Append("convert(datetime,'" + phtblGlobalUpdate["UTCDATETIME"].ToString() + "')");
                lstrInsertQuery.Append(",'InProgress',");
                lstrInsertQuery.Append("'"+phtblGlobalUpdate["MRROWID"].ToString()+"',");
                lstrInsertQuery.Append("'"+phtblGlobalUpdate["PAGENUM"].ToString()+"'");
                lstrInsertQuery.Append(" ) ");
                pobjDBHelper.ExecuteNonQuery(lstrInsertQuery.ToString(),pobjTrans);

                htblGlobalUpdateAuditTrial.Add("GLOBALUPDATEID", phtblGlobalUpdateList["GLOBALUPDATEID"].ToString());
                htblGlobalUpdateAuditTrial.Add("DESCRIPTION", "RES_MSG_CREATED");
                htblGlobalUpdateAuditTrial.Add("UTCDATETIME", phtblGlobalUpdate["UTCDATETIME"].ToString());
                htblGlobalUpdateAuditTrial.Add("COMMENTS", phtblGlobalUpdate["COMMENTS"].ToString());
                GlobalUpdteAuditTrial(pstrTrialName, pstrLoginID, pstrLanguage, htblGlobalUpdateAuditTrial, pobjDBHelper, pobjTrans);
                htblGlobalUpdateAuditTrial.Clear();
                htblGlobalUpdateAuditTrial.Add("GLOBALUPDATEID", phtblGlobalUpdateList["GLOBALUPDATEID"].ToString());
                htblGlobalUpdateAuditTrial.Add("DESCRIPTION", "RES_MSG_INPROGRESS");
                htblGlobalUpdateAuditTrial.Add("UTCDATETIME", phtblGlobalUpdate["UTCDATETIME"].ToString());
                htblGlobalUpdateAuditTrial.Add("COMMENTS", phtblGlobalUpdate["COMMENTS"].ToString());
                GlobalUpdteAuditTrial(pstrTrialName, pstrLoginID, pstrLanguage, htblGlobalUpdateAuditTrial, pobjDBHelper, pobjTrans);
            }
            catch (Exception ExSaveGlobalUpdateList)
            {
                throw ExSaveGlobalUpdateList;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SaveGlobalUpdateSites
        Description : This Method is used to save global update sites
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName,pstrLoginID, pstrLanguage, phtblGlobalUpdate, phtblGlobalUpdateList, pobjDBHelper, pobjTrans
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void SaveGlobalUpdateSites(string pstrTrialName, string pstrLoginID, string pstrLanguage, Hashtable phtblGlobalUpdateSite, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            StringBuilder lstrSQLQuery = new StringBuilder();
            int lintSiteCount = 0;
            try
            {
                lstrSQLQuery.Append("SELECT COUNT(*) AS COUNT FROM GLOBALUPDATESITES WHERE GLOBALUPDATEID = '" + phtblGlobalUpdateSite["GLOBALUPDATEID"].ToString() + "' AND SITEID = '"+phtblGlobalUpdateSite["SITEID"].ToString()+"'");
                lintSiteCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSQLQuery.ToString(),pobjTrans));
                lstrSQLQuery.Length=0;
                if (lintSiteCount == 0)
                {
                    lstrSQLQuery.Append("INSERT INTO GLOBALUPDATESITES(GLOBALUPDATEID, SITEID, APPROVALREQUIRED, ALLORSOME, QUERYID, HEADERFLAG, SECTIONID)");
                    lstrSQLQuery.Append("VALUES (");
                    lstrSQLQuery.Append("'" + phtblGlobalUpdateSite["GLOBALUPDATEID"].ToString() + "',");
                    lstrSQLQuery.Append("'" + phtblGlobalUpdateSite["SITEID"].ToString() + "',");
                    lstrSQLQuery.Append("'" + phtblGlobalUpdateSite["APPROVALREQUIRED"].ToString() + "',");
                    lstrSQLQuery.Append("'" + phtblGlobalUpdateSite["ALLORSOME"].ToString() + "',");
                    lstrSQLQuery.Append("'" + phtblGlobalUpdateSite["QUERYID"].ToString() + "',");
                    lstrSQLQuery.Append("'" + phtblGlobalUpdateSite["HEADERFLAG"].ToString() + "',");
                    lstrSQLQuery.Append("'" + phtblGlobalUpdateSite["SECTIONID"].ToString() + "'");
                    lstrSQLQuery.Append(")");
                    pobjDBHelper.ExecuteNonQuery(lstrSQLQuery.ToString(), pobjTrans);
                }
            }
            catch (Exception ExSaveGlobalUpdateSites)
            {
                throw ExSaveGlobalUpdateSites;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SaveGlobalUpdateSites
        Description : This Method is used to save global update sites
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName,pstrLoginID, pstrLanguage, phtblGlobalUpdateSiteSubjects, pobjDBHelper, pobjTrans
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void SaveGlobalUpdateSiteSubjects(string pstrTrialName, string pstrLoginID, string pstrLanguage, Hashtable phtblGlobalUpdateSiteSubjects, DBHelper pobjDBHelper, IDbTransaction pobjTrans, ref object objOriginalFieldValue, string pstrSectionType)
        {
            StringBuilder lstrInsertQuery = new StringBuilder();
            string lstrOldValue = null;
            string lstrCRFObjectID = string.Empty;
            string lstrVisitID = string.Empty;
            string lstrSectionID = string.Empty;
            string lstrVersionID = string.Empty;
            string lstrFieldName = string.Empty;
            string lstrMRTableName = string.Empty;
            string lstrMRTableID = string.Empty;
            string lstrMRRowID = string.Empty;
            string strSelectQuery = string.Empty;
            object lobjOldValue = null;
            object lobjOldMissingValue = null;
            object lobjOldMissingReason = null;
            string lstrOldMissingFieldValue = string.Empty;
            string lstrOldMissingFieldReason = string.Empty;
            string lstrFieldID = string.Empty;
            int lintCount = 0;
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                lstrCRFObjectID = phtblGlobalUpdateSiteSubjects["CRFOBJECTID"].ToString();
                lstrVisitID = phtblGlobalUpdateSiteSubjects["VISITID"].ToString();
                lstrSectionID = phtblGlobalUpdateSiteSubjects["SECTIONID"].ToString();
                lstrFieldName = phtblGlobalUpdateSiteSubjects["FIELDNAME"].ToString();
                lstrFieldID = phtblGlobalUpdateSiteSubjects["FIELDID"].ToString();
                lstrMRRowID = phtblGlobalUpdateSiteSubjects["MRROWID"].ToString();
                lstrVersionID = phtblGlobalUpdateSiteSubjects["VERSIONID"].ToString();
                string strSectionName = string.Empty;
                if(pstrSectionType!="HEADER")
                    strSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, lstrSectionID, lstrVersionID);
                else
                    strSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, "0", lstrVersionID);
                if (Convert.ToInt32(lstrMRRowID) == 0)
                {
                    strSelectQuery = "SELECT " + lstrFieldName + " FROM CRF_" + strSectionName + " WHERE CRFOBJECTID='" + lstrCRFObjectID + "' AND VISITID='" + lstrVisitID + "'";
                    if (pstrSectionType == "HEADER")
                    {
                        strSelectQuery = strSelectQuery + " AND SECTIONID = " + lstrSectionID;
                    }
                }
                else
                {
                    objSecMgmt.GetMRTableNameAndID(pstrTrialName,lstrSectionID, lstrVersionID, ref lstrMRTableName, ref lstrMRTableID);
                    strSelectQuery = "SELECT " + lstrFieldName + " FROM " + lstrMRTableName + " WHERE CRFOBJECTID='" + lstrCRFObjectID + "' " +
                             " AND VISITID='" + lstrVisitID + "' AND SECTIONID='" + lstrSectionID + "' AND ROW_ID='" + lstrMRRowID + "'";
                }
                lobjOldValue = pobjDBHelper.ExecuteScalar(strSelectQuery, pobjTrans);
                strSelectQuery = "SELECT MISSINGVALUE FROM  CRFMISSINGFIELDS WHERE CRFOBJECTID = " + lstrCRFObjectID + " AND VISITID = " + lstrVisitID + " ";
                strSelectQuery += " AND SECTIONID = " + lstrSectionID + " AND FIELDID = " + lstrFieldID + " AND ROW_ID = " + lstrMRRowID;
                lobjOldMissingValue = pobjDBHelper.ExecuteScalar(strSelectQuery, pobjTrans);
                strSelectQuery = "SELECT MISSINGREASON FROM  CRFMISSINGFIELDS WHERE CRFOBJECTID = " + lstrCRFObjectID + " AND VISITID = " + lstrVisitID + " ";
                strSelectQuery += " AND SECTIONID = " + lstrSectionID + " AND FIELDID = " + lstrFieldID + " AND ROW_ID = " + lstrMRRowID;
                lobjOldMissingReason = pobjDBHelper.ExecuteScalar(strSelectQuery, pobjTrans);

                if (lobjOldValue!=null)
                    lstrOldValue = lobjOldValue.ToString();
                if (lobjOldMissingValue != null)
                    lstrOldMissingFieldValue = lobjOldMissingValue.ToString();
                if (lobjOldMissingReason != null)
                    lstrOldMissingFieldReason = lobjOldMissingReason.ToString();

                strSelectQuery = "SELECT COUNT(*) AS COUNT FROM GLOBALUPDATESITESUBJECTS WHERE GLOBALUPDATEID = " + phtblGlobalUpdateSiteSubjects["GLOBALUPDATEID"].ToString();
                strSelectQuery = strSelectQuery + " AND SITEID = " + phtblGlobalUpdateSiteSubjects["SITEID"].ToString();
                strSelectQuery = strSelectQuery + " AND CRFOBJECTID = " + lstrCRFObjectID;
                lintCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSelectQuery, pobjTrans));
                if (lintCount == 0)
                {
                    lstrInsertQuery.Append("INSERT INTO GLOBALUPDATESITESUBJECTS(GLOBALUPDATEID, SITEID, CRFOBJECTID, OLDVALUE, OLDMISSINGREASON, OLDMISSINGVALUE)");
                    lstrInsertQuery.Append("VALUES (");
                    lstrInsertQuery.Append("'" + phtblGlobalUpdateSiteSubjects["GLOBALUPDATEID"].ToString() + "',");
                    lstrInsertQuery.Append("'" + phtblGlobalUpdateSiteSubjects["SITEID"].ToString() + "',");
                    lstrInsertQuery.Append("'" + lstrCRFObjectID + "',");
                    if (lobjOldValue != null)
                        lstrInsertQuery.Append("'" + lstrOldValue + "'");
                    else
                        lstrInsertQuery.Append("NULL");

                    if (lobjOldMissingReason != null)
                        lstrInsertQuery.Append(",'" + lstrOldMissingFieldReason + "'");
                    else
                        lstrInsertQuery.Append(",NULL");

                    if (lobjOldMissingValue != null)
                        lstrInsertQuery.Append(",'" + lstrOldMissingFieldValue + "'");
                    else
                        lstrInsertQuery.Append(",NULL");
                    lstrInsertQuery.Append(")");
                    pobjDBHelper.ExecuteNonQuery(lstrInsertQuery.ToString(), pobjTrans);
                }
                objOriginalFieldValue = lobjOldValue;
            }
            catch (Exception ExSaveGlobalUpdateSiteSubjects)
            {
                throw ExSaveGlobalUpdateSiteSubjects;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SaveHeaderGlobalUpdateDetail
        Description : This Method is used to save global update sites
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName,pstrLoginID, pstrLanguage, phtblHeaderGlobalUpdateDetail,  pobjDBHelper, pobjTrans
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void SaveHeaderGlobalUpdateDetail(string pstrTrialName, string pstrLoginID, string pstrLanguage, Hashtable phtblHeaderGlobalUpdateDetail, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            StringBuilder lstrInsertQuery = new StringBuilder();
            string lstrOldValue = null;
            string lstrGlobalUpdateID = string.Empty;
            string lstrSiteID = string.Empty;
            string lstrCRFObjectID = string.Empty;
            string lstrVisitID = string.Empty;
            string lstrSectionID = string.Empty;
            string lstrVersionID = string.Empty;
            string lstrFieldName = string.Empty;
            string lstrHeaderFlag = string.Empty;
            string strSelectQuery = string.Empty;
            object lobjOldValue = null;
            object lobjOldMissingValue = null;
            object lobjOldMissingReason = null;
            string lstrOldMissingFieldValue = string.Empty;
            string lstrOldMissingFieldReason = string.Empty;
            string lstrFieldID = string.Empty;
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                lstrGlobalUpdateID = phtblHeaderGlobalUpdateDetail["GLOBALUPDATEID"].ToString();
                lstrSiteID = phtblHeaderGlobalUpdateDetail["SITEID"].ToString();
                lstrCRFObjectID = phtblHeaderGlobalUpdateDetail["CRFOBJECTID"].ToString();
                lstrVisitID = phtblHeaderGlobalUpdateDetail["VISITID"].ToString();
                lstrSectionID = phtblHeaderGlobalUpdateDetail["SECTIONID"].ToString();
                lstrFieldName = phtblHeaderGlobalUpdateDetail["FIELDNAME"].ToString();
                lstrFieldID = phtblHeaderGlobalUpdateDetail["FIELDID"].ToString();
                lstrHeaderFlag = phtblHeaderGlobalUpdateDetail["HEADERFLAG"].ToString();
                lstrVersionID = phtblHeaderGlobalUpdateDetail["VERSIONID"].ToString();
                string strSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, "0", lstrVersionID);
                strSelectQuery = "SELECT " + lstrFieldName + " FROM CRF_" + strSectionName + " WHERE CRFOBJECTID='" + lstrCRFObjectID + "' AND VISITID='" + lstrVisitID + "' AND SECTIONID = " + lstrSectionID;
                lobjOldValue = pobjDBHelper.ExecuteScalar(strSelectQuery, pobjTrans);

                strSelectQuery = "SELECT MISSINGVALUE FROM  CRFMISSINGFIELDS WHERE CRFOBJECTID = " + lstrCRFObjectID + " AND VISITID = " + lstrVisitID + " ";
                strSelectQuery += " AND SECTIONID = " + lstrSectionID + " AND FIELDID = " + lstrFieldID;
                lobjOldMissingValue = pobjDBHelper.ExecuteScalar(strSelectQuery, pobjTrans);
                strSelectQuery = "SELECT MISSINGREASON FROM  CRFMISSINGFIELDS WHERE CRFOBJECTID = " + lstrCRFObjectID + " AND VISITID = " + lstrVisitID + " ";
                strSelectQuery += " AND SECTIONID = " + lstrSectionID + " AND FIELDID = " + lstrFieldID;
                lobjOldMissingReason = pobjDBHelper.ExecuteScalar(strSelectQuery, pobjTrans);

                if (lobjOldValue != null)
                    lstrOldValue = lobjOldValue.ToString();
                if (lobjOldMissingValue != null)
                    lstrOldMissingFieldValue = lobjOldMissingValue.ToString();
                if (lobjOldMissingReason != null)
                    lstrOldMissingFieldReason = lobjOldMissingReason.ToString();

                lstrInsertQuery.Append("INSERT INTO HEADERGLOBALUPDATEDETAILS(GLOBALUPDATEID, SITEID, CRFOBJECTID, HEADERFLAG, HDRSECTIONID, HDRVISITID, HDRFLDOLDVALUE, HDRFLDOLDMISSINGREASON, HDRFLDOLDMISSINGVALUE)");
                lstrInsertQuery.Append("VALUES (");
                lstrInsertQuery.Append("'" + lstrGlobalUpdateID + "',");
                lstrInsertQuery.Append("'" + lstrSiteID + "',");
                lstrInsertQuery.Append("'" + lstrCRFObjectID + "',");
                lstrInsertQuery.Append("'" + lstrHeaderFlag + "',");
                lstrInsertQuery.Append("'" + lstrSectionID + "',");
                lstrInsertQuery.Append("'" + lstrVisitID + "',");
                if (lobjOldValue != null)
                    lstrInsertQuery.Append("'" + lstrOldValue + "'");
                else
                    lstrInsertQuery.Append("NULL");
                if (lobjOldMissingReason != null)
                    lstrInsertQuery.Append(",'" + lstrOldMissingFieldReason + "'");
                else
                    lstrInsertQuery.Append(",NULL");

                if (lobjOldMissingValue != null)
                    lstrInsertQuery.Append(",'" + lstrOldMissingFieldValue + "'");
                else
                    lstrInsertQuery.Append(",NULL");
                lstrInsertQuery.Append(")");
                pobjDBHelper.ExecuteNonQuery(lstrInsertQuery.ToString(), pobjTrans);
            }
            catch (Exception ExSaveHeaderGlobalUpdateDetail)
            {
                throw ExSaveHeaderGlobalUpdateDetail;
            }
        }




        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetExistingQueryforSite
        Description : This Method is used to get global update subject list
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetExistingQueryforSiteSubject(string pstrTrialName, string pstrVisitID, string pstrCRFObjectID, string pstrSectionID, string pstrFieldID, string pstrMRROWID, string pstrPageNum, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            DataTable ldtblSubjectFieldQuery = new DataTable();
            StringBuilder lstrSelectQuery =new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery.Append("SELECT QUERYMASTER.QUERYID, QUERYMASTER.STATUS, GLOBALUPDATEQUERYDETAILS.GLOBALUPDATEID AS PREVSGLOBALUPDATEID FROM QUERYMASTER ");
                lstrSelectQuery.Append("INNER JOIN QUERYDETAILS ON QUERYMASTER.QUERYID = QUERYDETAILS.QUERYID ");
                if(pstrCRFObjectID!=string.Empty)
                    lstrSelectQuery.Append("AND QUERYDETAILS.CRFOBJECTID = " + pstrVisitID + " ");
                lstrSelectQuery.Append("AND QUERYDETAILS.VISITID = " + pstrVisitID + " AND QUERYDETAILS.SECTIONID = " + pstrSectionID + " ");
                lstrSelectQuery.Append("AND QUERYDETAILS.FIELDID = " + pstrFieldID + " AND QUERYDETAILS.MR_ROWID = " + pstrMRROWID + " AND QUERYDETAILS.PAGENUM = "+pstrPageNum+" ");
                lstrSelectQuery.Append("LEFT OUTER JOIN GLOBALUPDATEQUERYDETAILS ON GLOBALUPDATEQUERYDETAILS.QUERYID = QUERYMASTER.QUERYID ");
                //ldtblSubjectFieldQuery = objDBHelper.FillDataTable(lstrSelectQuery.ToString());
                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(lstrSelectQuery.ToString(), objDBParam, pobjTrans);
                ldtblSubjectFieldQuery.Load(objIDReader);
                objIDReader.Close();
            }
            catch (Exception ExGetExistingQueryforSite)
            {
                throw ExGetExistingQueryforSite;
            }
            return ldtblSubjectFieldQuery;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SaveGlobalUpdateQueryDetail
        Description : This Method is used to save global update sites
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName,pstrLoginID, pstrLanguage, phtblGlobalUpdateQueryDetail,  pobjDBHelper, pobjTrans
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void SaveGlobalUpdateQueryDetail(string pstrTrialName, string pstrLoginID, string pstrLanguage, Hashtable phtblGlobalUpdateQueryDetail, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            StringBuilder lstrInsertQuery = new StringBuilder();
            try
            {
                lstrInsertQuery.Append("INSERT INTO GLOBALUPDATEQUERYDETAILS(GLOBALUPDATEID, SITEID, CRFOBJECTID, QUERYID, QUERYSTATUS, PREVSGLOBALUPDATEID)");
                lstrInsertQuery.Append("VALUES (");
                lstrInsertQuery.Append("'" + phtblGlobalUpdateQueryDetail["GLOBALUPDATEID"].ToString() + "',");
                lstrInsertQuery.Append("'" + phtblGlobalUpdateQueryDetail["SITEID"].ToString() + "',");
                lstrInsertQuery.Append("'" + phtblGlobalUpdateQueryDetail["CRFOBJECTID"].ToString() + "',");
                lstrInsertQuery.Append("'" + phtblGlobalUpdateQueryDetail["QUERYID"].ToString() + "',");
                lstrInsertQuery.Append("'" + phtblGlobalUpdateQueryDetail["QUERYSTATUS"].ToString() + "',");
                lstrInsertQuery.Append("'" + phtblGlobalUpdateQueryDetail["PREVSGLOBALUPDATEID"].ToString() + "'");
                lstrInsertQuery.Append(")");
                pobjDBHelper.ExecuteNonQuery(lstrInsertQuery.ToString(), pobjTrans);
            }
            catch (Exception ExSaveHeaderGlobalUpdateDetail)
            {
                throw ExSaveHeaderGlobalUpdateDetail;
            }
        }

        
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalUpdateSubjectList
        Description : This Method is used to get global update subject list
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, ref intTotalRecords, pstrFromPage, pstrLoginID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetGlobalUpdateSubjectList(string pstrTrialName, string pstrAdditionalWhereCondition, int pintStartNum, int pintEndNum, ref int intTotalRecords, string pstrFromPage, string pstrLoginID)
        {
            DataTable ldtblGUSubjects = new DataTable();
            StringBuilder lstrSelectQuery = new StringBuilder();
            string lstrCountSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery.Append("SELECT CRFOBJECTID, CURRVERSIONID, SITEID, RANK FROM ");
                lstrSelectQuery.Append("(SELECT CRFDATA.CRFOBJECTID, CRFDATA.CURRVERSIONID, CRFDATA.SITEID, row_number() over(Order BY CRFDATA.CRFOBJECTID ASC) AS RANK FROM CRFDATA ");
                lstrSelectQuery.Append("WHERE CRFDATA.LOCKSTATUS <> 'L' AND CRFDATA.STATUS NOT IN ('T','H') ");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery.Append("AND NVL(CRFDATA.ESIGSTATUS,' ') <> 'SD' ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery.Append("AND ISNULL(CRFDATA.ESIGSTATUS,' ') <> 'SD' ");
                if (pstrAdditionalWhereCondition.Length > 0)
                    lstrSelectQuery.Append(pstrAdditionalWhereCondition);
                lstrSelectQuery.Append( " ) A  ");
                lstrCountSelectQuery = lstrSelectQuery.ToString();
                lstrSelectQuery.Append( " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                lstrSelectQuery.Append( " Order By Rank ASC ");
                ldtblGUSubjects = objDBHelper.FillDataTable(lstrSelectQuery.ToString());
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrCountSelectQuery));
            }
            catch (Exception ExGetGlobalUpdateSubjectList)
            {
                throw ExGetGlobalUpdateSubjectList;
            }
            return ldtblGUSubjects;
        }
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetGlobalUpdateSubjectList
         Description : This Method is used to get global update subject list
         Author : GOWRISHANKAR S
         Arguments : pstrTrialName
         Returns : DataTable
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public DataTable GetGlobalUpdateSubjectList(string pstrTrialName)
        {
            DataTable ldtblGUSubjects = new DataTable();
            StringBuilder lstrSelectQuery =new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery.Append("SELECT DISTINCT CRFDATA.CRFOBJECTID, CRFDATA.CURRVERSIONID, CRFDATA.SITEID, B.SECTIONID, B.VISITID FROM CRFDATA, CRFVISITSECTIONS B ");
                lstrSelectQuery.Append("WHERE CRFDATA.LOCKSTATUS <> 'L' AND CRFDATA.STATUS NOT IN ('T','H') ");
                lstrSelectQuery.Append("AND B.STATUS IN ('I','C') AND B.ESIGSTATUS <> 'SD' AND B.LOCKSTATUS <> 'L' AND CRFDATA.CRFOBJECTID = B.CRFOBJECTID ");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery.Append("AND NVL(CRFDATA.ESIGSTATUS,' ') <> 'SD' ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery.Append("AND ISNULL(CRFDATA.ESIGSTATUS,' ') <> 'SD' ");
                ldtblGUSubjects = objDBHelper.FillDataTable(lstrSelectQuery.ToString());
            }
            catch(Exception ExGetGlobalUpdateSubjectList)
            {
                throw ExGetGlobalUpdateSubjectList;
            }
            return ldtblGUSubjects;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSubjectListforaSite
        Description : This Method is used to get global update subject list for a site
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintSiteID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetSubjectListforaSite(string pstrTrialName, int pintSiteID, string pstrSectionID, string pstrVisitID)
        {
            DataTable ldtblGUSubjects = new DataTable();
            DataView ldviwGUSubjects = new DataView();
            StringBuilder lstrSelectQuery =new StringBuilder();
            try
            {
                ldviwGUSubjects = GetGlobalUpdateSubjectList(pstrTrialName).DefaultView;
                ldviwGUSubjects.RowFilter = "SITEID = " + pintSiteID.ToString() + " AND SECTIONID = " + pstrSectionID + " AND VISITID = " + pstrVisitID;
                ldtblGUSubjects = ldviwGUSubjects.ToTable();
            }
            catch (Exception ExGetSubjectListforaSite)
            {
                throw ExGetSubjectListforaSite;
            }
            return ldtblGUSubjects;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalUpdateFieldInfo
        Description : This Method is used to get global update subject list
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetGlobalUpdateSubjectInfo(string pstrTrialName, int pintSiteID, string pstrCRFObjectID, ref string pstrCurrentVersionID)
        {
            DataTable ldtblGUSubjects = new DataTable();
            try
            {
                ldtblGUSubjects = GetGlobalUpdateSubjectList(pstrTrialName);
                pstrCurrentVersionID = ldtblGUSubjects.Select("CRFOBJECTID = '" + pstrCRFObjectID + "'")[0]["CURRVERSIONID"].ToString();
            }
            catch (Exception ExGetSubjectListforaSite)
            {
                throw ExGetSubjectListforaSite;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalUpdateFieldInfo
        Description : This Method is used to get fields info
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrSectionID, pstrFieldIDs, pstrVersionID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetGlobalUpdateFieldInfo(string pstrTrialName, string pstrSectionID, string pstrFieldIDs, string pstrVersionID)
        {
            DataTable ldtblFieldDetail = new DataTable();
            StringBuilder lstrSelectQuery  = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery.Append("SELECT ALLFIELDLIST.FIELDID, ALLFIELDLIST.FIELDNAME, ALLFIELDLIST.FIELDLABEL, ALLFIELDLIST.CODELIST, ");
                lstrSelectQuery.Append("ALLFIELDLIST.DATATYPE FROM ALLFIELDLIST ");
                lstrSelectQuery.Append("WHERE ALLFIELDLIST.FIELDID IN (" + pstrFieldIDs + ") AND ALLFIELDLIST.SECTIONID = " + pstrSectionID + " AND ALLFIELDLIST.VERSIONID = " + pstrVersionID + " ");
                lstrSelectQuery.Append(" UNION ALL ");
                lstrSelectQuery.Append("SELECT ALLMRTABLECOLUMNDETAILS.COLUMNID AS FIELDID, ALLMRTABLECOLUMNDETAILS.COLUMNNAME AS FIELDNAME, ");
                lstrSelectQuery.Append("ALLMRTABLECOLUMNDETAILS.COLUMNLABEL AS FIELDLABEL, ALLMRTABLECOLUMNDETAILS.COLUMNCODELISTNAME AS CODELIST, ");
                lstrSelectQuery.Append("ALLMRTABLECOLUMNDETAILS.COLUMNFIELDDATATYPE AS DATATYPE ");
                lstrSelectQuery.Append("FROM ALLMRTABLECOLUMNDETAILS ");
                lstrSelectQuery.Append("INNER JOIN ALLMRTABLEDETAILS ON ALLMRTABLECOLUMNDETAILS.TABLEID = ALLMRTABLEDETAILS.TABLEID ");
                lstrSelectQuery.Append("AND ALLMRTABLECOLUMNDETAILS.COLUMNID IN (" + pstrFieldIDs + ") ");
                lstrSelectQuery.Append("AND ALLMRTABLEDETAILS.SECTIONID = " + pstrSectionID + " AND ALLMRTABLECOLUMNDETAILS.VERSIONID = " + pstrVersionID + " ");
                ldtblFieldDetail = objDBHelper.FillDataTable(lstrSelectQuery.ToString());
            }
            catch (Exception ExGetGlobalUpdateFieldInfo)
            {
                throw ExGetGlobalUpdateFieldInfo;
            }
            return ldtblFieldDetail;
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetNextQueryID
        Description : This Method is used to get next query ID
        Author : GOWRISHANKAR S
        Arguments : pobjDBHelper,pobjTrans
        Returns : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public int GetNextQueryID(DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            int lintQueryID = 0;
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT QUERYID_SEQ.NEXTVAL NEXTQUERYID FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT NEXT VALUE FOR QUERYID_SEQ AS NEXTQUERYID";
                lintQueryID = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSelectQuery.ToString()));
            }
            catch (Exception ExGetGlobalUpdateID)
            {
                throw ExGetGlobalUpdateID;
            }
            return lintQueryID;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SaveQueryMaster
        Description : This Method is used to save query master information
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginID, pstrLanguage, pstrQueryID, pstrComments, pstrUTCDateTime, pobjDBHelper,pobjTrans
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void SaveQueryMaster(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrQueryID, string pstrStatus, string pstrDescription, string pstrComments, string pstrUTCDateTime, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            StringBuilder lstrSQLQuery = new StringBuilder();
            //string lstrDescription = string.Empty;
            string lstrResourceID = string.Empty;
            int lintCount = 0;
            try
            {
                lstrSQLQuery.Append("SELECT COUNT(*) AS COUNT FROM QUERYMASTER WHERE QUERYID = " + pstrQueryID);
                lintCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSQLQuery.ToString(),pobjTrans));
                lstrSQLQuery.Length = 0;
                if (lintCount == 0)
                {
                    Query objQuery = new Query();
                    lstrSQLQuery.Append("INSERT INTO QUERYMASTER(QUERYID, RULEID, QUERYDESCRIPTION, STATUS, QRYENTRYTIMESTAMP) VALUES (");
                    lstrSQLQuery.Append(pstrQueryID);
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSQLQuery.Append(",''");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSQLQuery.Append(",NULL");
                    lstrSQLQuery.Append(",'");
                    lstrSQLQuery.Append(pstrComments);
                    lstrSQLQuery.Append("','" + pstrStatus + "',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSQLQuery.Append("TO_DATE('" + pstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSQLQuery.Append("CONVERT(DATETIME,'" + pstrUTCDateTime + "',110)");
                    lstrSQLQuery.Append(")");
                    pobjDBHelper.ExecuteNonQuery(lstrSQLQuery.ToString(), pobjTrans);
                    objQuery.LogQueryTrails(pstrTrialName, Convert.ToInt32(pstrQueryID), pstrDescription, pstrComments, pstrLoginID, pobjDBHelper, pobjTrans);
                }
            }
            catch (Exception ExSaveQueryMaster)
            {
                throw ExSaveQueryMaster;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SaveQueryDetails
        Description : This Method is used to save query details
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginID, pstrQueryID, pstrCRFObjectID, pstrVisitID, pstrSectionID,  pstrVersionID, pstrFieldID, pstrMRRowID, pstrPageNumber, pstrFieldValue, pobjDBHelper,pobjTrans
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void SaveQueryDetails(string pstrTrialName, string pstrLoginID, string pstrQueryID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string pstrFieldID, string pstrMRRowID, string pstrPageNumber, object pobjOriginalFieldValue, object pobjNewFieldValue, DBHelper pobjDBHelper, IDbTransaction pobjTrans, string pstrSectionType)
        {
            StringBuilder lstrInsertQuery = new StringBuilder();
            try
            {
                lstrInsertQuery.Append("INSERT INTO QUERYDETAILS(QUERYID, CRFOBJECTID, VISITID, SECTIONID , FIELDID, MR_ROWID, PAGENUM, ORIGINALVALUE,NEWVALUE) VALUES (");
                lstrInsertQuery.AppendFormat("{0},{1},{2},{3},{4},", pstrQueryID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID);
                lstrInsertQuery.AppendFormat("{0},{1}", pstrMRRowID, pstrPageNumber);
                if (pobjOriginalFieldValue!=null)
                    lstrInsertQuery.Append(",'" + pobjOriginalFieldValue .ToString()+ "'");
                else
                    lstrInsertQuery.Append(",NULL");
                if (pobjNewFieldValue != null)
                    lstrInsertQuery.Append(",'" + pobjNewFieldValue.ToString() + "'");
                else
                    lstrInsertQuery.Append(",NULL");
                lstrInsertQuery.Append(")");
                pobjDBHelper.ExecuteNonQuery(lstrInsertQuery.ToString(), pobjTrans);
            }
            catch (Exception ExSaveQueryDetails)
            {
                throw ExSaveQueryDetails;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateQueryStatus
        Description : This Method is used to update close query status
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginID, pstrLanguage, pstrQueryID, pstrNewQueryStatus, pobjDBHelper, pobjTrans
        Returns : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void UpdateQueryStatus(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrQueryID,  string pstrNewQueryStatus, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            int lintExecuteResult = 0;
            string lstrResourceDesc = string.Empty;
            string lstrDescription = string.Empty;
            string lstrComments = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                lstrDescription = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_CLOSEDQUERY", ref lstrResourceDesc);
                lstrComments = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_GLOBALUPDATEDONE", ref lstrResourceDesc); 
                Query objQuery = new Query();
                lstrSelectQuery = "UPDATE QUERYMASTER SET STATUS = '" + pstrNewQueryStatus + "' WHERE QueryID = " + pstrQueryID;
                lintExecuteResult = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);
                objQuery.LogQueryTrails(pstrTrialName, Convert.ToInt32(pstrQueryID), lstrDescription, lstrComments, pstrLoginID, pobjDBHelper, pobjTrans);
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrintedQueryIds);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetHeaderSectionInfoforSubject
        Description : This Method is used to get header section info for subject 
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrSectionID, pstrCRFObjectID, pstrHeaderTableName, pstrHeaderFlag, pstrVersionID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetHeaderSectionInfoforSubject(string pstrTrialName, string pstrSectionID, string pstrCRFObjectID, string pstrHeaderTableName, string pstrHeaderFlag, string pstrVersionID)
        {
            DataTable ldtblHeaderSectionDetail = new DataTable();
            StringBuilder lstrSelectQuery = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery.Append(" SELECT CRFVISITSECTIONS.CRFOBJECTID, CRFVISITSECTIONS.VISITID, CRFVISITSECTIONS.SECTIONID FROM " + pstrHeaderTableName + " ");
                lstrSelectQuery.Append(" INNER JOIN CRFVISITSECTIONS ON CRFVISITSECTIONS.CRFOBJECTID = "+pstrHeaderTableName+".CRFOBJECTID ");
                lstrSelectQuery.Append(" AND CRFVISITSECTIONS.VISITID = "+pstrHeaderTableName+".VISITID ");
                lstrSelectQuery.Append(" AND CRFVISITSECTIONS.SECTIONID = "+pstrHeaderTableName+".SECTIONID ");
                lstrSelectQuery.Append(" AND CRFVISITSECTIONS.STATUS IN ('I','C') ");
                lstrSelectQuery.Append(" AND CRFVISITSECTIONS.ESIGSTATUS !='SD' ");
                lstrSelectQuery.Append(" AND CRFVISITSECTIONS.LOCKSTATUS !='L' ");
                lstrSelectQuery.Append(" AND CRFVISITSECTIONS.CRFOBJECTID = " + pstrCRFObjectID);
                if (pstrHeaderFlag == "2")
                {
                    lstrSelectQuery.Append(" AND CRFVISITSECTIONS.SECTIONID = " + pstrSectionID);
                }
                ldtblHeaderSectionDetail = objDBHelper.FillDataTable(lstrSelectQuery.ToString());
            }
            catch (Exception ExGetGlobalUpdateFieldInfo)
            {
                throw ExGetGlobalUpdateFieldInfo;
            }
            return ldtblHeaderSectionDetail;
        }

    }
}