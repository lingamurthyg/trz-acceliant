/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : CFRules.cs
Type : Business Object 
Description : This class is used to execute CFRules related activities
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 29-Aug-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using System.IO;

namespace Acceliant.CoreLibrary
{
    public class CFRules
    {
        /*
        -------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : ExecuteCFRules
        Description : To execute UI rules
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintQueryID, pintCrfobjectID, pintVisitID, pintSectionID, pintFieldID, pintMRRowID, pstrNewFieldValue, pstrSectionName
        Returns : bool
        -------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public bool ExecuteCFRules(string pstrTrialName, string pstrLoginID, string pstrLanguage, int pintCrfobjectID, int pintVisitID, int pintSectionID, int pintFieldID, int pintMRRowID, string pstrSectionName, int pintVersionID, string pstrDescription, string pstrComments, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            CoreLibrary.Query objQuery = null;
            bool lblnUpdateStatus = false;
            string lstrSelectQuery = string.Empty;
            string[,] lstrarrRule;
            int lintCFFieldLoop = 0;
            DataTable ldtblCFRuleDetail = new DataTable();
            string lstrRuleText = string.Empty;
            int lintRuleResult = 0;
            string lstrMRTableName = string.Empty;
            string lstrRuleResult = string.Empty;
            try
            {
                Acceliant.ExpressionEvalutor.CRuleInterpreter objCFRule = new ExpressionEvalutor.CRuleInterpreter();
                ldtblCFRuleDetail = GetQueryCFRuleDetail(pstrTrialName, pintCrfobjectID, pintVisitID, pintFieldID, pintSectionID, pstrSectionName, pintVersionID, pintMRRowID, pobjDBHelper, pobjTrans);
                if (ldtblCFRuleDetail.Rows.Count > 0)
                {
                    lstrarrRule = new string[3, ldtblCFRuleDetail.Rows.Count];
                    //lstrarrRule = new string[3, ldtblCFRuleDetail.Rows.Count];
                    for (lintCFFieldLoop = 0; lintCFFieldLoop < ldtblCFRuleDetail.Rows.Count; lintCFFieldLoop++)
                    {
                        int lintRuleID = -1;
                        //RULETEXT,RULEID,RULEOPERAND,FIELDVALUE,DATATYPE
                        lintRuleID = Convert.ToInt32(ldtblCFRuleDetail.Rows[lintCFFieldLoop]["RULEID"]);
                        lstrRuleText = ldtblCFRuleDetail.Rows[lintCFFieldLoop]["RULETEXT"].ToString();
                        lstrarrRule[0, lintCFFieldLoop] = ldtblCFRuleDetail.Rows[lintCFFieldLoop]["RULEOPERAND"].ToString();
                        lstrarrRule[1, lintCFFieldLoop] = ldtblCFRuleDetail.Rows[lintCFFieldLoop]["FIELDVALUE"].ToString();
                        lstrarrRule[2, lintCFFieldLoop] = ldtblCFRuleDetail.Rows[lintCFFieldLoop]["DATATYPE"].ToString();

                        objCFRule.ExecuteRule(lstrRuleText, (object)lstrarrRule, out lintRuleResult, out lstrRuleResult);
                        if (lintRuleResult == 1)
                        {
                            //CR#1492 - Cross section queries for SRE and MRE are getting resolved when resolving other queries in the section
                            //bvelu, May 6th,2016.
                            //Removed the entire for loop since this is resolving all queries of fieldlist associated with the query.
                            //Instead we need to resolve the queries specific to the field getting changed (when resolving the query by changing the value)

                            UpdateCFRuleFieldsValue(pstrTrialName, pstrLoginID, pstrLanguage, pintCrfobjectID, pintVisitID, pintFieldID, pintSectionID, pstrSectionName, pintVersionID, pintMRRowID, lintRuleID, pobjDBHelper, pobjTrans);
                        }
                    }
                }
                lblnUpdateStatus = true;
            }
            catch (Exception ExGetPrintedQueryIds)
            {
                throw ExGetPrintedQueryIds;
            }
            finally
            {
                if (objQuery != null)
                    objQuery = null;
            }
            return lblnUpdateStatus;
        }
        public void UpdateCFRuleFieldsValue(string pstrTrialName, string pstrLoginID, string pstrLanguage, int pintCrfObjectID, int pintVisitID, int pintFieldID, int pintSectionID, string pstrSectionName, int pintVersionID, int pintRowID, int pintRuleID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            DataTable ldtblQueryCFRuleDetail = new DataTable();
            DataTable ldtblFieldDtls = new DataTable();
            string lstrSelectQuery = string.Empty;
            string lstrUpdateQuery = string.Empty;
            StringBuilder lstrCRFAuditInsertQuery = new StringBuilder();
            string lstrTableName = "CRF_" + pstrSectionName;
            string lstrDataType = string.Empty;
            int lintLoop = 0;
            string lstrFieldName = string.Empty;
            string lstrUIFieldOldValue = string.Empty;
            int lintExecuteResult = 0;
            string lstrUTCDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            string lstrComments = string.Empty;
            string lstrDescription = "RES_MSG_AFTEREXECUTINGUIRULE";
            try
            {
                AuditTrails objAuditTrials = new AuditTrails();
                lstrSelectQuery = "SELECT distinct CFRULEDISABLEDFIELDS.FIELDID, CFRULESECTIONFILEDLIST.TABLEID, CFRULESECTIONFILEDLIST.TABLENAME, ";
                lstrSelectQuery = lstrSelectQuery + "CFRULESECTIONFILEDLIST.COLUMNID, CFRULESECTIONFILEDLIST.RULEOPERAND, CFRULES.RULETEXT, CFRULESECTIONFILEDLIST.RULEID FROM CFRULESECTIONFILEDLIST ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CFRULEDISABLEDFIELDS ON CFRULEDISABLEDFIELDS.RULEID = CFRULESECTIONFILEDLIST.RULEID ";
                lstrSelectQuery = lstrSelectQuery + "AND CFRULESECTIONFILEDLIST.SECTIONID = CFRULEDISABLEDFIELDS.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND CFRULEDISABLEDFIELDS.VERSIONID =  CFRULESECTIONFILEDLIST.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CFRULES ON CFRULES.RULEID = CFRULESECTIONFILEDLIST.RULEID ";
                lstrSelectQuery = lstrSelectQuery + "AND CFRULES.VERSIONID = CFRULESECTIONFILEDLIST.VERSIONID ";
                if (pintFieldID >= 200)
                    lstrSelectQuery = lstrSelectQuery + "WHERE CFRULESECTIONFILEDLIST.SECTIONID = " + pintSectionID.ToString() + " AND CFRULESECTIONFILEDLIST.FIELDID = " + pintFieldID.ToString();
                else
                    lstrSelectQuery = lstrSelectQuery + "WHERE CFRULESECTIONFILEDLIST.SECTIONID = " + pintSectionID.ToString() + " AND CFRULESECTIONFILEDLIST.COLUMNID = " + pintFieldID.ToString();
                ldtblQueryCFRuleDetail = pobjDBHelper.FillDataTable(lstrSelectQuery);
                if (ldtblQueryCFRuleDetail.Rows.Count > 0)
                {

                    for (lintLoop = 0; lintLoop < ldtblQueryCFRuleDetail.Rows.Count; lintLoop++)
                    {
                        int lintTargeRuleID = Convert.ToInt32(ldtblQueryCFRuleDetail.Rows[lintLoop]["RULEID"]);
                        if (lintTargeRuleID != pintRuleID)
                            continue;
                        string strMRTableName = Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["TABLENAME"]);
                        if (strMRTableName != string.Empty)
                        {
                            lstrTableName = Convert.ToString(ldtblQueryCFRuleDetail.Rows[0]["TABLENAME"]);
                            lstrSelectQuery = "SELECT COLUMNNAME as FIELDNAME,COLUMNDATATYPE as DATATYPE FROM ALLMRTABLECOLUMNDETAILS WHERE COLUMNID = " + Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["FIELDID"]) + " AND TABLEID = " + Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["TABLEID"]) + " AND VERSIONID = " + pintVersionID.ToString();
                        }
                        else
                            lstrSelectQuery = "SELECT FIELDNAME,DATATYPE FROM ALLFIELDLIST WHERE FIELDID = " + Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["FIELDID"]) + " AND SECTIONID = " + pintSectionID.ToString() + " AND VERSIONID = " + pintVersionID.ToString(); ;

                        ldtblFieldDtls = pobjDBHelper.FillDataTable(lstrSelectQuery);

                        lstrFieldName = Convert.ToString(ldtblFieldDtls.Rows[0]["FIELDNAME"]);
                        lstrDataType = Convert.ToString(ldtblFieldDtls.Rows[0]["DATATYPE"]);

                        if (lstrDataType.CompareTo("M") != 0)
                        {
                            lstrSelectQuery = "SELECT " + lstrFieldName + " FROM " + lstrTableName + " WHERE CRFOBJECTID = " + pintCrfObjectID.ToString() + " AND VISITID  = " + pintVisitID.ToString();
                            if (strMRTableName != string.Empty)
                                lstrSelectQuery = lstrSelectQuery + " AND SECTIONID = " + pintSectionID.ToString() + " AND ROW_ID = " + pintRowID.ToString();
                            lstrUIFieldOldValue = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));

                            if (!(lstrUIFieldOldValue == null || lstrUIFieldOldValue == string.Empty || lstrUIFieldOldValue == ""))
                            {
                                //Updating the Empty Value to the Disabled fields as part of UI Rules Execution, bvelu, May 25,2017.

                                lstrUpdateQuery = "UPDATE  " + lstrTableName + " SET " + lstrFieldName + "= NULL  WHERE CRFOBJECTID = " + pintCrfObjectID.ToString() + " AND VISITID  = " + pintVisitID.ToString();
                                if (strMRTableName != string.Empty)  //Updating the CRF_MRE Table
                                    lstrUpdateQuery = lstrUpdateQuery + " AND SECTIONID = " + pintSectionID.ToString() + " AND ROW_ID = " + pintRowID.ToString();
                                int nAffected = pobjDBHelper.ExecuteNonQuery(lstrUpdateQuery, pobjTrans);

                                objAuditTrials.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pintCrfObjectID.ToString(), pintVisitID.ToString(), pintSectionID.ToString(), Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["FIELDID"]),
                                    pintRowID.ToString(), pintVersionID.ToString(), pstrLoginID, "", "Desktop", "", lstrUIFieldOldValue, lstrDescription, lstrComments, pobjDBHelper, pobjTrans);
                            }
                        }
                        else
                        {
                            //Affected UI Rule column is MRE Table. So all MRE Values should be set to NULL and update the audittrail correspondinly.
                            CRFHandler objCRF = new CRFHandler();
                            string strMRETableName = "CRF_" + lstrFieldName;
                            objCRF.MREClearData(pstrTrialName, pstrLanguage, pstrLoginID, pintVersionID.ToString(), pintCrfObjectID.ToString(), pintVisitID.ToString(), pintSectionID.ToString(), strMRETableName, pobjDBHelper, pobjTrans);
                        }
                    }
                }
            }
            catch (Exception ExGetQueryCFRuleDetail)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetQueryCFRuleDetail);
            }
            finally
            {
            }
        }
        public DataTable GetQueryCFRuleDetail(string pstrTrialName, int pintCrfObjectID, int pintVisitID, int pintFieldID, int pintSectionID, string pstrSectionName, int pintVersionID, int pintMRRowID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            DataTable ldtblQueryCFRuleDetail = new DataTable();
            DataTable ldtblCFRuleDetail = new DataTable();
            DataTable ldtblTemp = new DataTable();
            string lstrSelectQuery = string.Empty;
            string lstrFieldName = string.Empty;
            string lstrFieldDataType = string.Empty;
            string lstrUIFieldValue = string.Empty;
            int lintLoop = 0;
            string lstrTableName = "CRF_" + pstrSectionName;
            ldtblCFRuleDetail.Columns.Add("RULETEXT");
            ldtblCFRuleDetail.Columns.Add("RULEID");
            ldtblCFRuleDetail.Columns.Add("RULEOPERAND");
            ldtblCFRuleDetail.Columns.Add("FIELDVALUE");
            ldtblCFRuleDetail.Columns.Add("DATATYPE");
            DataRow drowField;
            try
            {
                //DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT DISTINCT CFRULESECTIONFILEDLIST.FIELDID, CFRULESECTIONFILEDLIST.TABLEID, CFRULESECTIONFILEDLIST.TABLENAME, ";
                lstrSelectQuery = lstrSelectQuery + "CFRULESECTIONFILEDLIST.COLUMNID, CFRULESECTIONFILEDLIST.RULEOPERAND, CFRULES.RULETEXT, CFRULESECTIONFILEDLIST.RULEID FROM CFRULESECTIONFILEDLIST ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CFRULEDISABLEDFIELDS ON CFRULEDISABLEDFIELDS.RULEID = CFRULESECTIONFILEDLIST.RULEID ";
                lstrSelectQuery = lstrSelectQuery + "AND CFRULESECTIONFILEDLIST.SECTIONID = CFRULEDISABLEDFIELDS.SECTIONID ";
                lstrSelectQuery = lstrSelectQuery + "AND CFRULEDISABLEDFIELDS.VERSIONID =  CFRULESECTIONFILEDLIST.VERSIONID ";
                lstrSelectQuery = lstrSelectQuery + "INNER JOIN CFRULES ON CFRULES.RULEID = CFRULESECTIONFILEDLIST.RULEID ";
                lstrSelectQuery = lstrSelectQuery + "AND CFRULES.VERSIONID = CFRULESECTIONFILEDLIST.VERSIONID ";

                if (pintFieldID >= 200)
                    lstrSelectQuery = lstrSelectQuery + "WHERE CFRULESECTIONFILEDLIST.SECTIONID = " + pintSectionID.ToString() + " AND CFRULESECTIONFILEDLIST.FIELDID = " + pintFieldID.ToString();
                else
                    lstrSelectQuery = lstrSelectQuery + "WHERE CFRULESECTIONFILEDLIST.SECTIONID = " + pintSectionID.ToString() + " AND CFRULESECTIONFILEDLIST.COLUMNID = " + pintFieldID.ToString();
                ldtblQueryCFRuleDetail = pobjDBHelper.FillDataTable(lstrSelectQuery);
                if (ldtblQueryCFRuleDetail.Rows.Count > 0)
                {

                    for (lintLoop = 0; lintLoop < ldtblQueryCFRuleDetail.Rows.Count; lintLoop++)
                    {
                        if (Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["TABLENAME"]) != string.Empty)
                        {
                            lstrTableName = Convert.ToString(ldtblQueryCFRuleDetail.Rows[0]["TABLENAME"]);
                            lstrSelectQuery = "SELECT COLUMNNAME AS FIELDNAME, COLUMNFIELDDATATYPE AS DATATYPE FROM ALLMRTABLECOLUMNDETAILS WHERE COLUMNID = " + Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["COLUMNID"]) + " AND TABLEID = " + Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["TABLEID"]) + " AND VERSIONID = " + pintVersionID.ToString();
                        }
                        else
                            lstrSelectQuery = "SELECT FIELDNAME, DATATYPE FROM ALLFIELDLIST WHERE FIELDID = " + Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["FIELDID"]) + " AND SECTIONID = " + pintSectionID.ToString() + " AND VERSIONID = " + pintVersionID.ToString(); ;
                        ldtblTemp.Rows.Clear();
                        ldtblTemp = pobjDBHelper.FillDataTable(lstrSelectQuery);
                        if (ldtblTemp.Rows.Count > 0)
                        {
                            lstrFieldName = ldtblTemp.Rows[0]["FIELDNAME"].ToString();
                            lstrFieldDataType = ldtblTemp.Rows[0]["DATATYPE"].ToString();

                            lstrSelectQuery = "SELECT " + lstrFieldName + " FROM " + lstrTableName + " WHERE CRFOBJECTID = " + pintCrfObjectID.ToString() + " AND VISITID  = " + pintVisitID.ToString();
                            if (Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["TABLENAME"]) != string.Empty)
                                lstrSelectQuery = lstrSelectQuery + " AND SECTIONID = " + pintSectionID.ToString() + " AND ROW_ID = " + pintMRRowID.ToString();
                            lstrUIFieldValue = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));
                            drowField = ldtblCFRuleDetail.NewRow();
                            drowField["RULETEXT"] = Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["RULETEXT"]);
                            drowField["RULEID"] = Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["RULEID"]);
                            drowField["RULEOPERAND"] = Convert.ToString(ldtblQueryCFRuleDetail.Rows[lintLoop]["RULEOPERAND"]);
                            drowField["FIELDVALUE"] = lstrUIFieldValue;
                            drowField["DATATYPE"] = lstrFieldDataType;
                            ldtblCFRuleDetail.Rows.Add(drowField);
                        }
                    }
                }
            }
            catch (Exception ExGetQueryCFRuleDetail)
            {
                throw ExGetQueryCFRuleDetail;
            }
            finally
            {
            }
            return ldtblCFRuleDetail;
        }
        public DataTable GetDisableFieldDetails(string pstrTrialName, int pintRuleID, int pintSectionID, int pintVersionID)
        {
            DataTable ldtbldisabledFields = new DataTable();
            string lstrSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT FIELDID, ENTIREROW, ENTIRECOLUMN, ENTIRETABLE, ROWNAME, COLUMNNAME, ROWIDCF, COLUMNID FROM CFRULEDISABLEDFIELDS ";
                lstrSelectQuery += " WHERE RULEID = '" + pintRuleID.ToString() + "' ";
                lstrSelectQuery += " AND SECTIONID = '" + pintSectionID.ToString() + "' ";
                lstrSelectQuery += " AND VERSIONID = '" + pintVersionID.ToString() + "' ";
                ldtbldisabledFields = objDBHelper.FillDataTable(lstrSelectQuery);
            }
            catch (Exception ExGetDisableFieldDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetDisableFieldDetails);
            }
            finally
            {
            }
            return ldtbldisabledFields;
        }

        public DataTable GetColumnDetails(string pstrTrialName, int pintRuleID, int pintSectionID, string strMRTableName, int pintVersionID)
        {
            DataTable ldtblColumnDetails = new DataTable();
            string lstrSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT COLUMNID FROM ALLMRTABLECOLUMNDETAILS MRCOL, ALLMRTABLEDETAILS MRTAB WHERE MRCOL.TABLEID = MRTAB.TABLEID AND ";
                lstrSelectQuery += " UPPER(MRTAB.TABLENAME) = UPPER('" + strMRTableName + "') AND MR_COL_LABEL IN(SELECT COLUMNNAME FROM CFRULEDISABLEDFIELDS ";
                lstrSelectQuery += " WHERE RULEID = " + pintRuleID.ToString() + " AND SECTIONID = " + pintSectionID.ToString() + ")";
                ldtblColumnDetails = objDBHelper.FillDataTable(lstrSelectQuery);
            }
            catch (Exception ExGetDisableFieldDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetDisableFieldDetails);
            }
            finally
            {
            }
            return ldtblColumnDetails;
        }

        public string[] GetQueryIDList(string pstrTrialName, DataTable dtFieldDetails, int pintCrfObjectID, int pintVisitID, int pintSectionID, int pintSourceFieldID, int pintMRRowID)
        {
            DataTable ldtblColumnDetails = new DataTable();
            string lstrSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT DISTINCT QD.QUERYID FROM QUERYDETAILS QD, QUERYMASTER QM";
                lstrSelectQuery += " WHERE CRFOBJECTID = '" + pintCrfObjectID + "'";
                lstrSelectQuery += " AND VISITID = '" + pintVisitID + "' AND SECTIONID = '" + pintSectionID + "'";
                lstrSelectQuery += " AND MR_ROWID = '" + pintMRRowID.ToString() + "' AND FIELDID in (";
                foreach (DataRow drow in dtFieldDetails.Rows)
                {
                    string strTempSQL = string.Empty;
                    if (pintMRRowID != 0)
                        strTempSQL = drow["columnid"].ToString();
                    else
                    {
                        strTempSQL = drow["fieldid"].ToString();
                        strTempSQL = strTempSQL.Remove(0, pintSectionID.ToString().Length - 1);
                    }
                    lstrSelectQuery += strTempSQL + ",";
                }
                //strSQL = strSQL.TrimEnd(',');
                lstrSelectQuery += "" + pintSourceFieldID + ")";
                //Commented by Satya
                //strSQL += " AND qd.queryid = qm.queryid AND qm.status <> 'F'";
                lstrSelectQuery += " AND QD.QUERYID = QM.QUERYID AND QM.STATUS <> 'S' AND QM.STATUS <> 'E' AND QM.STATUS <> 'F'";
                DataTable dtQueryID = objDBHelper.FillDataTable(lstrSelectQuery);
                string[] strQueryIDs = new string[dtQueryID.Rows.Count];
                for (int i = 0; i < dtQueryID.Rows.Count; i++)
                {
                    strQueryIDs[i] = dtQueryID.Rows[i]["queryid"].ToString();
                }
                return strQueryIDs;
            }
            catch (Exception ExGetDisableFieldDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetDisableFieldDetails);
                return null;
            }
            finally
            {
            }
        }

        public string[] GetQueryIDList(string pstrTrialName, DataTable dtFieldDetails, int pintCrfObjectID, int pintVisitID, int pintSectionID, int pintSourceFieldID, int pintMRRowID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            DataTable ldtblColumnDetails = new DataTable();
            string lstrSelectQuery = string.Empty;
            try
            {
                //DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrSelectQuery = "SELECT DISTINCT QD.QUERYID FROM QUERYDETAILS QD, QUERYMASTER QM";
                lstrSelectQuery += " WHERE CRFOBJECTID = '" + pintCrfObjectID + "'";
                lstrSelectQuery += " AND VISITID = '" + pintVisitID + "' AND SECTIONID = '" + pintSectionID + "'";
                lstrSelectQuery += " AND MR_ROWID = '" + pintMRRowID.ToString() + "' AND FIELDID in (";
                foreach (DataRow drow in dtFieldDetails.Rows)
                {
                    string strTempSQL = string.Empty;
                    if (pintMRRowID != 0)
                        strTempSQL = drow["columnid"].ToString();
                    else
                    {
                        strTempSQL = drow["fieldid"].ToString();
                        strTempSQL = strTempSQL.Remove(0, pintSectionID.ToString().Length - 1);
                    }
                    lstrSelectQuery += strTempSQL + ",";
                }
                //strSQL = strSQL.TrimEnd(',');
                lstrSelectQuery += "" + pintSourceFieldID + ")";
                //Commented by Satya
                //strSQL += " AND qd.queryid = qm.queryid AND qm.status <> 'F'";
                lstrSelectQuery += " AND QD.QUERYID = QM.QUERYID AND QM.STATUS <> 'S' AND QM.STATUS <> 'E' AND QM.STATUS <> 'F'";
                DataTable dtQueryID = new DataTable();
                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(lstrSelectQuery.ToString(), objDBParam, pobjTrans);
                dtQueryID.Load(objIDReader);
                objIDReader.Close();

                string[] strQueryIDs = new string[dtQueryID.Rows.Count];
                for (int i = 0; i < dtQueryID.Rows.Count; i++)
                {
                    strQueryIDs[i] = dtQueryID.Rows[i]["queryid"].ToString();
                }
                return strQueryIDs;
            }
            catch (Exception ExGetDisableFieldDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetDisableFieldDetails);
                return null;
            }
            finally
            {
            }
        }
    }
}