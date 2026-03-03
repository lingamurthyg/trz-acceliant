/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Export
File Name : DBExport.cs
Type : Business Object 
Description : This class is used to list and update export related activities
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 06-Aug-2013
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
using System.Collections;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using Acceliant.GlobalizationHandler;
namespace Acceliant.Export
{
    public class DBExport
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ShowImportLog
        Description : To List Import log for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable ShowImportLog(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblPrintLog = new DataTable();
            string strSelectQuery = string.Empty;
            string strSelectQueryCount = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT IMPORTID, CREATIONDATE, CREATEDBY, SUBMITTEDBY, STATUS, FILENAME, MAPNAME, CTVERSION, COMMENTS, RANK FROM ";

                strSelectQuery = strSelectQuery + "(SELECT IMPORTID, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(CREATIONDATE, 'DD-MON-YYYY HH24:MI') AS CREATIONDATE, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "CONVERT(VARCHAR,CREATIONDATE,110) + ' ' +  CONVERT(VARCHAR,CREATIONDATE,108) CREATIONDATE, ";
                strSelectQuery = strSelectQuery + "CREATEDBY, SUBMITTEDBY, STATUS, FILENAME, MAPNAME, CTVERSION, COMMENTS, row_number() OVER(ORDER BY " + pstrSortExpression + ") AS RANK FROM IMPORTJOBLOG ";
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                }
                strSelectQuery = strSelectQuery + " ) A ";
                strSelectQueryCount = strSelectQuery;
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " ORDER BY RANK ASC ";
                dtblPrintLog = objDBHelper.FillDataTable(strSelectQueryCount);
                intTotalRecords = dtblPrintLog.Rows.Count;
                dtblPrintLog.Clear();
                dtblPrintLog = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
                objDBHelper = null;
            }
            return dtblPrintLog;
        }

      
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteData
        Description : This Method is used to Delete Imported Subject Data
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginID, pstrLanguage, pstrImportIds
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool DeleteData(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrImportIds, ref string pstrErrorMessage)
        {
            DBHelper objDBHelper = null;
            IDbConnection objConn = null;
            IDbTransaction objTrans = null;

            SectionManagement objSection = null;
            bool lblnDeleteStatus = false;
            StringBuilder lstrSelectQuery = null;
            DataTable ldtblImportSubjectDetails = null;
            DataTable ldtblImportSubjectSections = null;
            int lintSubjectLoop = 0;
            int lintSectionLoop = 0;
            int lintCrfObjectID = 0;
            int lintVisitID = 0;
            int lintSectionID = 0;
            int lintVersionID = 0;
            int lintSectionType = 0;
            int lintFormVisitSectionID = 0;
            string lstrSectionStatus = string.Empty;
            string lstrMonitorStatus = string.Empty;
            string lstrLockStatus = string.Empty;
            string lstrSectionESignStatus = string.Empty;
            string lstrSectionName = string.Empty;
            string lstrTableNametoDelete = string.Empty;
            string lstrMRTableName = string.Empty;
            string lstrMRTableID = string.Empty;
            string lstrFileXMLMRFileName = string.Empty;
            string lstrSiteType = string.Empty;
            string lstrResourceDesc = string.Empty;
            string lstrMsgSectionDeleted = string.Empty;
            string lstrMsgDeletedByImport = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                //lstrMsgSectionDeleted = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_SECTIONDELETED", ref lstrResourceDesc);
                lstrMsgSectionDeleted = "RES_LBL_SECTIONDELETED";
                lstrMsgDeletedByImport = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_IMPORTDELETE", ref lstrResourceDesc);
                objSection = new SectionManagement();
                objDBHelper = new DBHelper(pstrTrialName);
                Query objQuery = new Query();
                lstrSelectQuery = new StringBuilder();
                lstrSelectQuery.Length = 0;
                lstrSelectQuery.Append("SELECT DISTINCT IMPORTDATAIDENTITY.CRFOBJECTID, IMPORTDATAIDENTITY.VISITID, IMPORTDATAIDENTITY.SECTIONID, ");
                lstrSelectQuery.Append("ALLSECTIONLIST.SECTIONTYPE, ALLSECTIONLIST.SECTIONNAME, CRFDATA.VERSIONID, SITE.SITETYPE FROM IMPORTDATAIDENTITY ");
                lstrSelectQuery.Append("INNER JOIN ALLSECTIONLIST ON ALLSECTIONLIST.SECTIONID = IMPORTDATAIDENTITY.SECTIONID ");
                lstrSelectQuery.Append("INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = IMPORTDATAIDENTITY.CRFOBJECTID ");
                lstrSelectQuery.Append("INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ");
		        lstrSelectQuery.Append("WHERE IMPORTID  IN (");
                lstrSelectQuery.Append(pstrImportIds);
		        lstrSelectQuery.Append(")");
                ldtblImportSubjectDetails = objDBHelper.FillDataTable(lstrSelectQuery.ToString());
                if (ldtblImportSubjectDetails.Rows.Count > 0)
                {
                    objConn = objDBHelper.GetConnObject();
                    objTrans = objConn.BeginTransaction();
                    for (lintSubjectLoop = 0; lintSubjectLoop < ldtblImportSubjectDetails.Rows.Count; lintSubjectLoop++)
                    {
                        lintCrfObjectID = Convert.ToInt32(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["CRFOBJECTID"]);
                        lintVisitID = Convert.ToInt32(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["VISITID"]);
                        lintSectionID = Convert.ToInt32(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["SECTIONID"]);
                        lintSectionType = Convert.ToInt32(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["SECTIONTYPE"]);
                        lstrSectionName = Convert.ToString(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["SECTIONNAME"]);
                        lintVersionID = Convert.ToInt32(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["VERSIONID"]);
                        lstrSiteType = Convert.ToString(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["SITETYPE"]);
                            lstrSelectQuery.Length = 0;
                            lstrSelectQuery.Append("SELECT CRFVISITSECTIONS.SECTIONID, ESIGSTATUS, STATUS, LOCKSTATUS, MONITORSTATUS, ALLSECTIONLIST.SECTIONNAME, "); 
                            lstrSelectQuery.Append("CASE ALLSECTIONLIST.SECTIONTYPE WHEN 0 THEN 'SRE' WHEN 1 THEN 'MRE' WHEN 2 THEN 'PUREMRE' END AS SECTIONTYPE FROM CRFVISITSECTIONS "); 
                            lstrSelectQuery.Append("INNER JOIN ALLSECTIONLIST ON ALLSECTIONLIST.SECTIONID = CRFVISITSECTIONS.SECTIONID "); 
	                        lstrSelectQuery.Append(" WHERE CRFVISITSECTIONS.CRFOBJECTID=");
                            lstrSelectQuery.Append(lintCrfObjectID.ToString());
	                        lstrSelectQuery.Append(" AND CRFVISITSECTIONS.VISITID=");
                            lstrSelectQuery.Append(lintVisitID.ToString());
                            ldtblImportSubjectSections = objDBHelper.FillDataTable(lstrSelectQuery.ToString());
                            if (ldtblImportSubjectSections.Rows.Count > 0)
                            {
                                for (lintSectionLoop = 0; lintSectionLoop < ldtblImportSubjectSections.Rows.Count; lintSectionLoop++)
                                {
                                    lintFormVisitSectionID = Convert.ToInt32(ldtblImportSubjectSections.Rows[lintSectionLoop]["SECTIONID"]);
                                    lstrSectionESignStatus = Convert.ToString(ldtblImportSubjectSections.Rows[lintSectionLoop]["ESIGSTATUS"]);
                                    lstrSectionStatus = Convert.ToString(ldtblImportSubjectSections.Rows[lintSectionLoop]["STATUS"]);
                                    lstrLockStatus = Convert.ToString(ldtblImportSubjectSections.Rows[lintSectionLoop]["LOCKSTATUS"]);
                                    lstrMonitorStatus = Convert.ToString(ldtblImportSubjectSections.Rows[lintSectionLoop]["MONITORSTATUS"]);
                                    if (lstrSectionESignStatus != "SD" && (lstrSectionStatus == "I" || lstrSectionStatus == "C") && (lstrMonitorStatus == "N") && (lstrLockStatus != "L"))
                                    {
                                        //Call section delete method
                                        objSection.DeleteUndeleteSection(pstrTrialName, pstrLoginID, lintCrfObjectID.ToString(), lintVisitID.ToString(),
                                            lintFormVisitSectionID.ToString(), Convert.ToString(ldtblImportSubjectSections.Rows[lintSectionLoop]["SECTIONNAME"]),
                                            lintVersionID.ToString(), lstrSiteType, Convert.ToString(ldtblImportSubjectSections.Rows[lintSectionLoop]["SECTIONTYPE"]),
                                            "Visit", "Delete", objDBHelper, objTrans, ref lblnDeleteStatus);

                                        objQuery.DeleteQuery(pstrTrialName, pstrLanguage, pstrLoginID, lintCrfObjectID.ToString(), lintVisitID.ToString(), lintFormVisitSectionID.ToString(), lstrMsgDeletedByImport, lstrMsgSectionDeleted, lstrMsgDeletedByImport, lstrSiteType, "Subject", objDBHelper, objTrans, ref lblnDeleteStatus);
                                    }
                                    else
                                    {
                                        if (lstrLockStatus == "L")
                                        {
                                            pstrErrorMessage = "LOCKED";
                                            objTrans.Rollback();
                                            lblnDeleteStatus = false;
                                            return lblnDeleteStatus;
                                        }
                                    }
                                }
                            }
                    } // end of for Subject loop
                } // end of if -- ldtblImportSubjectDetails.Rows.Count > 0
                lstrSelectQuery.Length = 0;
                lstrSelectQuery.Append("UPDATE IMPORTJOBLOG SET STATUS = 'DELETED' WHERE IMPORTID IN ("+pstrImportIds+")");
                objDBHelper.ExecuteNonQuery(lstrSelectQuery.ToString(), objTrans);
                objTrans.Commit();
                lblnDeleteStatus = true;
            }
            catch (Exception ExDeleteData)
            {
                objTrans.Rollback();
                lblnDeleteStatus = false;
                AccLogHandler.LogException(pstrTrialName, ExDeleteData);
            }
            finally
            {
                objDBHelper = null;
                objSection = null;
            }
            return lblnDeleteStatus;
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteSchedule
        Description : This Method is used to Delete Imported Subject Data
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginID, pstrJobIDs
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool DeleteSchedule(string pstrTrialName, string pstrLoginID, string pstrJobIDs)
        {
            DBHelper objDBHelper = null;
            IDbConnection objConn = null;
            IDbTransaction objTrans = null;
            bool lblnDeleteStatus = false;
            StringBuilder lstrSelectQuery = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = new StringBuilder();
                objConn = objDBHelper.GetConnObject();
                objTrans = objConn.BeginTransaction();
                lstrSelectQuery.Length = 0;
                lstrSelectQuery.Append("UPDATE EXPORTSCHJOBS SET STATUS = 0 WHERE JOBID IN ("+pstrJobIDs+")");
                objDBHelper.ExecuteNonQuery(lstrSelectQuery.ToString(), objTrans);
                objTrans.Commit();
                lblnDeleteStatus = true;
            }
            catch (Exception ExDeleteSchedule)
            {
                objTrans.Commit();
                lblnDeleteStatus = true;
                AccLogHandler.LogException(pstrTrialName, ExDeleteSchedule);
            }
            finally
            {
                objDBHelper = null;
            }
            return lblnDeleteStatus;
        }

    }
}