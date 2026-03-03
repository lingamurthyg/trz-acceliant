/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Edit Checks
File Name : Query.cs
Type : Enum
Description : Class contains methods for Query operation.
Author : Tarlana Suresh Kumar
Copyright :   2012 Trianz Inc.
Current Version : 0.1
Created on : 24 - May -2013
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.EditChecks
{
    public struct QueryMaster
    {
        public long lngQueryID;
        public string strQueryDescription;
        public string strQueryStatus;
        public long lngRuleID;
    }

    public struct QueryTrails
    {
        public string strTimestamp;
        public long lngQueryID;
        public string strDescription;
        public string strComments;
        public string strLoginID;
    }

    class Query : AcceliantConsts
    {
        private long m_lngInvokeFlag;
        private string m_strTrialName = "";
        private IDbTransaction m_dtrTran = null;
        private DBHelper mobjDBTran = null;
        public Query(long plngFlag, string pstrTrialName, DBHelper pobjDBTran, IDbTransaction dtrUpdate) 
        {
            mobjDBTran = pobjDBTran;
            m_dtrTran = dtrUpdate;
            m_strTrialName = pstrTrialName;
            m_lngInvokeFlag = plngFlag;
        }
        ~Query() { }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CloseQueries
        Description : Function to close the specified query.
        Author : Tarlana Suresh Kumar
        Arguments :         
        pobjDBHelper[in] - Database helper object.
        strQueryIDs[in] = Query ID to close.
        Returns : 0 on sucess otherwise error code.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        long CloseQueries(ref DBHelper pobjDBHelper, string  pstrQueryIDs)
        {
            // Build the SQL string
            try
            {
                string bstrSQL = string.Format("UPDATE QUERYMASTER SET STATUS = 'F' WHERE QueryID = {0} AND STATUS IN('A','P','B','Q','D','P','M','U')", pstrQueryIDs);
                // Execute the Query
                object l_vNoofRecsAffected = pobjDBHelper.ExecuteScalar(bstrSQL);
                if (l_vNoofRecsAffected != null)
                {
                    if (Convert.ToInt32(l_vNoofRecsAffected) == 0) //if (l_vNoofRecsAffected.lVal == 0)
                        return 2044;
                }
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(m_strTrialName, e);
            }
            return 0; //SUCCESS
        }

        /* 
            --------------------------------------------------------------------------------------------------------------------------------
            Function Name : ApppendDate
            Description : Function to Append date field value as per the current database configuration.
            Author : Tarlana Suresh Kumar
            Arguments :
            strTimeStamp[in] - Date field value.
            pstrbDate[out] - String builder to append the text. 
            Returns : None.
            --------------------------------------------------------------------------------------------------------------------------------
            */
        protected void ApppendDate(string strTimeStamp, ref StringBuilder pstrbDate)
        {
            if (pstrbDate == null)
                return;
            if (Configuration.DefaultConnection.ToUpper() == strOracle)
            {
                pstrbDate.Append("to_date('");
                pstrbDate.Append(strTimeStamp);
                pstrbDate.Append("','mm/dd/yyyy hh24:mi:ss')");
            }
            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
            {
                pstrbDate.Append("CONVERT(datetime,'");
                pstrbDate.Append(strTimeStamp);
                pstrbDate.Append("')");
            }
            else
            {
                LogHandler.AccLogHandler.LogMessage(m_strTrialName, "Default Database not support");
            }
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CreateQueryTrail
        Description : Function to create a query trial entry.
        Author : Tarlana Suresh Kumar
        Arguments :         
        pobjDBHelper[in] - Database helper object.
        objWBOQueryTrails[in] = Query trial details.
        Returns : 0 on sucess otherwise error code.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        long CreateQueryTrail(ref DBHelper pobjDBHelper, QueryTrails objWBOQueryTrails)
        {
            try
            {
                objWBOQueryTrails.strTimestamp = GetTimeStamp();
                objWBOQueryTrails.strLoginID = "System";
                StringBuilder lstrbQueryEx = new StringBuilder("INSERT INTO QUERYTRAILS(TIMESTAMP,QUERYID,DESCRIPTION,COMMENTS,LOGINID) VALUES (");
                ApppendDate(objWBOQueryTrails.strTimestamp, ref lstrbQueryEx);
                lstrbQueryEx.AppendFormat(",{0},'{1}','{2}','{3}')",
                    objWBOQueryTrails.lngQueryID, objWBOQueryTrails.strDescription, objWBOQueryTrails.strComments, objWBOQueryTrails.strLoginID);
                if(m_dtrTran==null)
                    pobjDBHelper.ExecuteScalar(lstrbQueryEx.ToString());
                else
                    pobjDBHelper.ExecuteScalar(lstrbQueryEx.ToString(), m_dtrTran);
                return 0;
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(m_strTrialName, e);
            }
            return 1;
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : HandleUnResolvedQuery
        Description : Function to handle unresolved queries.
        Author : Tarlana Suresh Kumar
        Arguments :         
        pobjDBHelper[in] - Database helper object.
        plngCRFObjectID[in] = CRF object ID.
        plngRuleID[in] = Rule ID.
        strChangedFieldIDs[in] : Comma separated changed Fields list.
        pintRuleResult[in]: Rule result indicating true or false.
        objWBOQueryTrails[in] = Query trial details.
        pintHasChangeStatus[in] = Change status flag.
        Returns : 0 on sucess otherwise error code.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public long HandleUnResolvedQuery(ref DBHelper pobjDBHelper, long plngCRFObjectID, long plngRuleID, String pstrChangedFieldIDs, int pintRuleResult, ref int pintHasChangeStatus) 
        {
            if (pstrChangedFieldIDs.Length < 1)
                return -1;
            try
            {
                StringBuilder lstrSQLText = new StringBuilder();
                lstrSQLText.Append("SELECT QM.QUERYID FROM QUERYMASTER QM WHERE ");
                lstrSQLText.AppendFormat(" QM.RULEID={0} AND QM.STATUS = 'A' AND", plngRuleID);
                lstrSQLText.AppendFormat(" QM.QUERYID IN (SELECT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID ={0} AND (", plngCRFObjectID);

                QueryTrails objWBOQueryTrails = new QueryTrails();
                int intFldCnt = 0;
                string[] Tokens = pstrChangedFieldIDs.Split(new char[] { ',' });
                string[] lstrDotCnt = null;
                char[] lchArr = new char[] { '.' };
                foreach(string l_strFld in Tokens)
                {
                    if (l_strFld.Trim().Length > 0)
                    {
                        if (intFldCnt != 0)
                            lstrSQLText.Append(" OR ");

                        lstrDotCnt = l_strFld.Split(lchArr);
                        if (lstrDotCnt.Length > 3)
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrSQLText.AppendFormat(" VISITID||'.'||SECTIONID||'.'||FIELDID||'.'||MR_ROWID = '{0}'", l_strFld);
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrSQLText.AppendFormat(" CONVERT(VARCHAR,VISITID,10)+'.'+CONVERT(VARCHAR,SECTIONID,10)+'.'+CONVERT(VARCHAR,FIELDID,10)+'.'+CONVERT(VARCHAR,MR_ROWID,10) = '{0}'", l_strFld);
                        }
                        else
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrSQLText.AppendFormat(" VISITID||'.'||SECTIONID||'.'||FIELDID = '{0}'", l_strFld);
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrSQLText.AppendFormat(" CONVERT(VARCHAR,VISITID,10)+'.'+CONVERT(VARCHAR,SECTIONID,10)+'.'+CONVERT(VARCHAR,FIELDID,10) = '{0}'", l_strFld);
                        }

                        intFldCnt++;
                    }
                }

                if (intFldCnt == 0)
                    return -1;
                int lintRowCnt = 0;
                lstrSQLText.Append("))");
                List<long?> lstQueryID = new List<long?>(); // Automatic query close - SQLServer 

                using(DataTable dtQueryIDs = pobjDBHelper.FillDataTable(lstrSQLText.ToString()))//  There is some pending query for this rule for this object (in visit)
                {
                    lintRowCnt = dtQueryIDs.Rows.Count;
                    foreach (DataRow dr in dtQueryIDs.Rows) //while(vbool != VARIANT_TRUE)
                    {
                        long? lngQueryID = Convert.ToUInt32(dr["QUERYID"]); //        dtQueryIDs->Fields->GetItem("QUERYID")->get_Value(&l_vQueryIDs);
                        if (lngQueryID==null)
                            return -1;
                        objWBOQueryTrails.lngQueryID = (long)lngQueryID;
                        if(pintRuleResult == 1)//PendingQuery and rule result = true - Don't do anything  
                        {
                            pintHasChangeStatus = 0;
                            objWBOQueryTrails.strComments = "This was a pending query and rule result is True";
                        }
                        else//PendingQuery and rule result = false - Close this query  
                        {
                            lstQueryID.Add(lngQueryID);
                        }
                    }
                    dtQueryIDs.Clear();
                }

                if(lintRowCnt<1)
                {
                    if(pintRuleResult == 1)//Not Pending  and rule result =true - Raise a Query  
                    {
                        pintHasChangeStatus = 1;
                        objWBOQueryTrails.strComments = "This was not a pending query and rule result is True";
                    }
                    else//Not Pending  and rule result =false - Don't do anything  
                    {
                        pintHasChangeStatus= 0;
                        objWBOQueryTrails.strComments = "This was not a pending query and rule result is False";
                    }
                }

                //Check With Suresh.   943
                //foreach (long? lngQueryID1 in lstQueryID) //while(vbool != VARIANT_TRUE)
                //{
                    //if (lngQueryID1 != null)
                    //{
                    //    CloseQueries(ref pobjDBHelper, lngQueryID1.ToString()); // calling Close Queries 
                    //    objWBOQueryTrails.strComments = "Closed upon resolution of another query."; //objWBOQueryTrails.strComments = "This was a pending query and rule result is False.";
                    //    objWBOQueryTrails.strDescription = "Closed query";
                    //    pintHasChangeStatus = 0;
                    //}
                //}
                CreateQueryTrail(ref pobjDBHelper, objWBOQueryTrails);
            }
            catch(Exception e)
            {
                LogHandler.AccLogHandler.LogException(m_strTrialName, e);
                throw;
            }
            return 0;
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NotToRunRule
        Description : Function to check closed and resolved queries for the rule.
        Author : Tarlana Suresh Kumar
        Arguments :         
        pobjDBHelper[in] - Database helper object.
        plngCRFObjectID[in] = CRF object ID.
        plngRuleID[in] = Rule ID.
        plngVisitID[in] : Visit ID.
        pblnVisitPresent[in] : True indicates visit present otherwise false.
        pintNotToRerunRuleFlag[out] : 0 indicates no closed or resolved rules and 1 indicates closed and resolved queries.
        Returns : 0 on sucess otherwise error code.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public long NotToRunRule(ref DBHelper pobjDBHelper, long plngCRFObjectID, long plngRuleID, long plngVisitID, bool pblnVisitPresent, ref int pintNotToRerunRuleFlag)
        {
            try
            {
                StringBuilder lstrSQLText = new StringBuilder();
                // check Queries that were Force closed / Auto closed. these rule should not be executed
                lstrSQLText.AppendFormat("SELECT count(*) FROM QUERYMASTER QM WHERE QM.RULEID={0}  AND QM.STATUS IN ('J','F') AND QM.QUERYID ", plngRuleID);
                lstrSQLText.AppendFormat("IN (SELECT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID ={0} ", plngCRFObjectID);
                if (pblnVisitPresent == false)
                    lstrSQLText.AppendFormat(" AND VISITID = {0} ", plngVisitID);
                lstrSQLText.Append(")");
                object objCnt;
                if (m_dtrTran == null)
                    objCnt = pobjDBHelper.ExecuteScalar(lstrSQLText.ToString());
                else
                    objCnt = pobjDBHelper.ExecuteScalar(lstrSQLText.ToString(), m_dtrTran);
                if (objCnt != null)
                {
                    long lintCnt = Convert.ToInt32(objCnt);
                    pintNotToRerunRuleFlag = 0;
                    if (lintCnt > 0)  // There are some Queries that were Force closed / Auto closed so the rule should not be executed
                    {
                        pintNotToRerunRuleFlag = 1;
                        return SUCCESS;
                    }
                }

                //  CHECK TO FIND IF THERE ARE ANY RESOLVED QRYS FOR THIS RULE AND 
                //  CRFOBJECT AND VISIT ALL THE SET OF FIELDS WITH ANY CHANGE IN VALUES
                lstrSQLText.Clear();
                lstrSQLText.AppendFormat("SELECT count(*) FROM QUERYMASTER QM WHERE QM.RULEID={0}  AND QM.STATUS ='S' AND QM.QUERYID ", plngRuleID);
                lstrSQLText.AppendFormat("IN (SELECT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID ={0} AND ", plngCRFObjectID);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)//#ifndef SQLSERVER
                    lstrSQLText.AppendFormat("NVL(ORIGINALVALUE,'~') <> NVL(NEWVALUE,'~') ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQLText.AppendFormat("isnull(ORIGINALVALUE,'~') <> isnull(NEWVALUE,'~') ");
                if (pblnVisitPresent == false)
                    lstrSQLText.AppendFormat(" AND VISITID = {0} ", plngVisitID);
                lstrSQLText.Append(")");
                if (m_dtrTran == null)
                    objCnt = pobjDBHelper.ExecuteScalar(lstrSQLText.ToString());
                else
                    objCnt = pobjDBHelper.ExecuteScalar(lstrSQLText.ToString(), m_dtrTran);
                if (objCnt != null)
                {
                    long lintCnt = Convert.ToInt32(objCnt);
                    pintNotToRerunRuleFlag = 1;
                    //There is some resolved query for this rule for this object with change in value So the rule should be executed
                    if (lintCnt > 0)
                    {
                        pintNotToRerunRuleFlag = 0;
                        return SUCCESS;
                    }
                }
                pintNotToRerunRuleFlag = 1;
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(m_strTrialName, e);
                return -1;
            }
            return SUCCESS;
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetOpenQueries
        Description : Function to return open queries.
        Author : Tarlana Suresh Kumar
        Arguments :         
        pobjDBHelper[in] - Database helper object.
        pobjRule[in] - Rule to check for oper queries.
        plngCRFObjectID[in] = CRF object ID.
        plngRuleID[in] = Rule ID.
        p_bOpenQueries[out] - returns number of oper quries.
        Returns : 0 on sucess otherwise exception is thrown.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        long GetOpenQueries(ref DBHelper pobjDBHelper, ref RuleInfo pobjRule, long p_lCRFObjectID, long p_lRuleID, ref bool p_bOpenQueries)
        {
	        try
	        {
		        int lintAlias = 1;
                long lngVisitID, lngSectionID, lngFieldID, lngRowID = 0, lngPageNum = 0;
                string lstrTempFldVal = string.Empty;
                StringBuilder bstrSQL = new StringBuilder("SELECT COUNT(QM.QUERYID) NumRecs FROM QUERYMASTER QM,");
		        StringBuilder lstrbFromString = new StringBuilder();
                StringBuilder lstrsWhereString = new StringBuilder();
		        StringBuilder lstrbSubWhere = new StringBuilder();
                string lstrTempFldValTmp = string.Empty;
		        string strUId = "";

                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
		            strUId = "dbo.";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
		            strUId = " ";

                foreach (RuleOperand ruleOperand in pobjRule.lstRuleOperands) //while (l_iterWBOQueryDetails != p_lstWBOQueryDetails.end())     //List<CWBOQueryDetails>::iterator l_iterWBOQueryDetails = p_lstWBOQueryDetails.begin();
		        {
                    lngVisitID = ruleOperand.lngVisitID;
                    lngSectionID = ruleOperand.lngSectionID;
                    lngFieldID = ruleOperand.lngFieldID;
                    if (ruleOperand.IsMRRule == false)
                    {
                        lngRowID = 0;
                        lngPageNum = 0;
                        lstrTempFldVal = Convert.ToString(ruleOperand.strFieldValue); //OLE2W_S(l_iterWBOQueryDetails->m_vOriginalValue.bstrVal);
                    }
                    else
                    {
						//lngRowID = ruleOperand.lstMRRows[pobjRule.intCurRowIdx].lngRowID;
                        //lngPageNum = ruleOperand.lstMRRows[pobjRule.intCurRowIdx].lngPageNum;
                        //lstrTempFldVal = Convert.ToString(ruleOperand.lstMRRows[pobjRule.intCurRowIdx].strMRFieldValue);

                        foreach (RuleOperandMRRows row2 in ruleOperand.lstMRRows)
                        {
                            if (row2.lngRowID == pobjRule.intCurRowIdx || ruleOperand.IsAllRows == false) //no need to consider RowID matching if rule type is not AllRows, bvelu, Apr 11,2019.
                            {
                                lngRowID = row2.lngRowID;
                                lngPageNum = row2.lngPageNum;
                                lstrTempFldVal = Convert.ToString(row2.strMRFieldValue);
                                break;
                            }
                        }
                    }
                    lstrTempFldValTmp = GetMissingFieldValue("'" + lstrTempFldVal + "'"); //Convert missing value
			        if (m_lngInvokeFlag == RERUNRUNALLRULES || m_lngInvokeFlag == OPENQUERIES)
                        lstrbFromString.AppendFormat("(SELECT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID={0} AND VISITID={1} AND SECTIONID={2} AND FIELDID={3} AND MR_ROWID = {4} AND PAGENUM = {5}) DQD{6},", p_lCRFObjectID, lngVisitID, lngSectionID, lngFieldID, lngRowID, lngPageNum, lintAlias);
			        else if (m_lngInvokeFlag == SUBMIT_SECTION)
                        lstrbFromString.AppendFormat("(SELECT QUERYID,{0}CmpOldNewCurr(ORIGINALVALUE,NEWVALUE,{1},0,UPDATESTATUS) CmpRes, MR_ROWID FROM QUERYDETAILS WHERE CRFOBJECTID={2} AND VISITID={3} AND SECTIONID={4} AND FIELDID={5} AND MR_ROWID = {6} AND PAGENUM = {7}) DQD{8},", strUId, lstrTempFldValTmp, p_lCRFObjectID, lngVisitID, lngSectionID, lngFieldID, lngRowID, lngPageNum, lintAlias);
			        else if (m_lngInvokeFlag == ONGOINGVISIT)//condition added for Ongoing visit 				        
                        lstrbFromString.AppendFormat("(SELECT QUERYID,{0}CmpOldNewCurr(ORIGINALVALUE,NEWVALUE,{1},8,UPDATESTATUS) CmpRes, MR_ROWID FROM QUERYDETAILS WHERE CRFOBJECTID={2} AND VISITID={3} AND SECTIONID={4} AND FIELDID={5} AND MR_ROWID = {6} AND PAGENUM = {7}) DQD{8},", strUId, lstrTempFldValTmp, p_lCRFObjectID, lngVisitID, lngSectionID, lngFieldID, lngRowID, lngPageNum, lintAlias);
			        else
                        lstrbFromString.AppendFormat("(SELECT QUERYID,{0}CmpOldNewCurr(ORIGINALVALUE,NEWVALUE,{1},1,UPDATESTATUS) CmpRes, MR_ROWID FROM QUERYDETAILS WHERE CRFOBJECTID={2} AND VISITID={3} AND SECTIONID={4} AND FIELDID={5} AND MR_ROWID = {6} AND PAGENUM = {7}) DQD{8},", strUId, lstrTempFldValTmp, p_lCRFObjectID, lngVisitID, lngSectionID, lngFieldID, lngRowID, lngPageNum, lintAlias);

                    lstrbSubWhere.AppendFormat("DQD{0}.CmpRes = 1 AND ", lintAlias);
                    if (lintAlias == 1)
                        lstrsWhereString.AppendFormat(" WHERE QM.RULEID={0}  AND DQD1.QUERYID=QM.QUERYID AND ", p_lRuleID);
			        else
                        lstrsWhereString.AppendFormat(" DQD1.QUERYID=DQD{0}.QUERYID AND ", lintAlias);

                    lintAlias++;
		        }

		        // To take out the last ","
                lstrbFromString.Remove(lstrbFromString.Length - 1, 1);
                bstrSQL.Append(lstrbFromString);

		        // Take out the last " and " from the WHERE statement
                lstrsWhereString.Remove(lstrsWhereString.Length - 5, 5);
                bstrSQL.Append(lstrsWhereString);

		        // Take out the last " and " from the WHERE statement
                lstrbSubWhere.Remove(lstrbSubWhere.Length - 5, 5); //lstrbSubWhere = lstrbSubWhere.substr(0,lstrbSubWhere.length()-5);
		        if (m_lngInvokeFlag == RERUNRUNALLRULES )
			        bstrSQL.Append(" AND ( QM.STATUS <> 'S'  AND QM.STATUS <> 'E'  AND QM.STATUS <> 'J'  AND  QM.STATUS <> 'F'   )");
		        else if (m_lngInvokeFlag == OPENQUERIES )
		        {
		        }
		        else
		        {
                    //CR#1492 - Cross section queries for SRE and MRE are getting resolved when resolving other queries in the section
                    //bvelu, May 6th,2016
                    bstrSQL.Append(" AND ( QM.STATUS NOT IN ( 'S','E','F','J') OR (QM.STATUS IN( 'S','E','F','J') AND (");
                    bstrSQL.Append(lstrbSubWhere);
			        bstrSQL.Append(")))");
		        }
                object objNumRecs;
                if(m_dtrTran==null)
                    objNumRecs = pobjDBHelper.ExecuteScalar(bstrSQL.ToString());
                else
                    objNumRecs = pobjDBHelper.ExecuteScalar(bstrSQL.ToString(), m_dtrTran);
                p_bOpenQueries = false;
                
                if (objNumRecs != null)
                {
                    long l_lNumRecs = Convert.ToInt32(objNumRecs);
                    if (l_lNumRecs != 0)
                        p_bOpenQueries = true;
                }
	        }
	        catch(Exception e)
	        {
                LogHandler.AccLogHandler.LogException(m_strTrialName, e);
                throw;
	        }
            return 0;
        }

        internal static long GetManuallyClosedQueries(string strTrialName, ref DBHelper pobjDBHelper, RuleInfo pobjRule, long p_lCRFObjectID, long p_lRuleID, ref bool p_bManuallyClosedQueryExists)
        {
            p_bManuallyClosedQueryExists = false;

            // if (lngInvokeFlag != SUBMIT_SECTION)
            //     return 0;

            try
            {
                long lngVisitID, lngSectionID, lngFieldID, lngRowID = 0, lngPageNum = 0;
                string lstrTempFldVal = string.Empty;
                StringBuilder bstrSQL = new StringBuilder();
                bstrSQL.AppendFormat(@"SELECT QM.PREVSTATUS, QM.STATUS, QM.QUERYID, QM.RULEID FROM QUERYMASTER QM WHERE QM.RULEID={0} AND QM.QUERYID IN (SELECT distinct QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID ={1} and (", p_lRuleID, p_lCRFObjectID);

                StringBuilder lstrbFromString = new StringBuilder();
                StringBuilder lstrsWhereString = new StringBuilder();
                StringBuilder lstrbSubWhere = new StringBuilder();
                string lstrTempFldValTmp = string.Empty;
                int iOpendCnt = 0;

                {
                    foreach (RuleOperand ruleOperand in pobjRule.lstRuleOperands) //while (l_iterWBOQueryDetails != p_lstWBOQueryDetails.end())     //List<CWBOQueryDetails>::iterator l_iterWBOQueryDetails = p_lstWBOQueryDetails.begin();
                    {
                        lngVisitID = ruleOperand.lngVisitID;
                        lngSectionID = ruleOperand.lngSectionID;
                        lngFieldID = ruleOperand.lngFieldID;
                        bool bFound = false;
                        if (ruleOperand.IsMRRule == false)
                        {
                            bFound = true;
                            lngRowID = 0;
                            lngPageNum = 0;
                            lstrTempFldVal = Convert.ToString(ruleOperand.strFieldValue); //OLE2W_S(l_iterWBOQueryDetails->m_vOriginalValue.bstrVal);
                        }
                        else
                        {
                            foreach (RuleOperandMRRows row2 in ruleOperand.lstMRRows)
                            {
                                if (row2.lngRowID == pobjRule.intCurRowIdx)
                                {
                                    bFound = true;
                                    lngRowID = row2.lngRowID;
                                    lngPageNum = row2.lngPageNum;
                                    lstrTempFldVal = Convert.ToString(row2.strMRFieldValue);
                                    break;
                                }
                            }
                        }

                        if (bFound)
                        {
                            if (iOpendCnt != 0)
                                lstrbFromString.Append(" AND ");

                            lstrbFromString.AppendFormat(" (VISITID={0} AND SECTIONID={1} AND FIELDID={2} AND MR_ROWID = {3} AND PAGENUM = {4}) ", lngVisitID, lngSectionID, lngFieldID, lngRowID, lngPageNum);

                            iOpendCnt++;
                        }
                    }

                    // To take out the last ","
                    if (iOpendCnt != 0)
                    {
                        bstrSQL.Append(lstrbFromString);
                        bstrSQL.Append(")) order by QM.RULEID asc, QUERYID desc");
                        string strSQL = bstrSQL.ToString();
                        IDataReader drRules = pobjDBHelper.ExecuteDataReader(strSQL, pobjDBHelper.GetConnObject()); // data reader should be used here.
                        int PREVSTATUS = -1;
                        int STATUS = 0;
                        string strStatus = string.Empty;
                        while (drRules.Read())
                        {
                            if (PREVSTATUS == -1)
                            {
                                PREVSTATUS = drRules.GetOrdinal("PREVSTATUS");
                                STATUS = drRules.GetOrdinal("STATUS");
                            }

                            if (drRules.IsDBNull(PREVSTATUS))
                            {
                                strStatus = (drRules.IsDBNull(STATUS) ? "" : drRules.GetString(STATUS));
                                if (strStatus == "F" || strStatus == "f")
                                {
                                    p_bManuallyClosedQueryExists = true;
                                }
                            }
                            break;
                        }
                    }
                }
                return 0;
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, e);
            }
            return -1;
        }

        /* 
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetNextQueryID
         Description : Function to generate new query id.
         Author : Tarlana Suresh Kumar
         Arguments :         
         pobjDBHelper[in] - Database helper object.
         pLngNextQueryID[out] - returns new query id.
         Returns : 0 on sucess otherwise -1 or exception is thrown.
         --------------------------------------------------------------------------------------------------------------------------------
         */
        long GetNextQueryID(ref DBHelper pobjDBHelper, ref long plngNextQueryID)
        {
	        // First get the next QueryID sequence as the same value has to be inserted into QueryMaster and QueryDetails table
	        try
	        {	
                StringBuilder lstrbSQL = new StringBuilder();
		        //get the queryid
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrbSQL.Append("SELECT QUERYID_SEQ.nextval NextQueryID from dual");		
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrbSQL.Append("SELECT next value for QUERYID_SEQ AS NextQueryID");

                object objNumRecs;
                if(m_dtrTran==null)
                    objNumRecs = pobjDBHelper.ExecuteScalar(lstrbSQL.ToString());
                else
                    objNumRecs = pobjDBHelper.ExecuteScalar(lstrbSQL.ToString(), m_dtrTran);
                if (objNumRecs != null)
                {
                    plngNextQueryID = Convert.ToInt32(objNumRecs);
                    return 0;
                }
	        }
	        catch(Exception e)
	        {
                LogHandler.AccLogHandler.LogException(m_strTrialName, e);
	        }
	        return -1;
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CreateAutomaticQuery
        Description : Function to check and create a query for the specified rule.
        Author : Tarlana Suresh Kumar
        Arguments :         
        pobjDBHelper[in] - Database helper object.
        objWBOQueryMaster[in] - Query information.
        pobjRule[in] - Rule information.
        plngCRFObjectID[in] = CRF object ID.
        plngPrevQueryID[in] : Previous Query ID.
        Returns : 0 on sucess otherwise exception is thrown.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        long CreateAutomaticQuery(ref DBHelper pobjDBHelper, ref QueryMaster objWBOQueryMaster, RuleInfo pobjRule, ref CRFObjectInfo lobjCrfObjInfo, long plngPrevQueryID)
        {
	        QueryTrails objWBOQueryTrailsForPrevious = new QueryTrails();
            string strTimeStamp = GetTimeStamp();
	        StringBuilder lstrbQueryEx = new StringBuilder();
	        // For Automatic Queries - Build the SQL string to insert a record into QueryMaster		
            if(objWBOQueryMaster.strQueryStatus == PRINTQUEUE || objWBOQueryMaster.strQueryStatus == MANUALQUERY)
                lstrbQueryEx.Append("INSERT INTO QUERYMASTER(NEEDSREVIEW,QUERYID, RULEID, QUERYDESCRIPTION, STATUS,  QRYENTRYTIMESTAMP) VALUES ('0', ");
	        else
                lstrbQueryEx.Append("INSERT INTO QUERYMASTER(QUERYID, RULEID, QUERYDESCRIPTION, STATUS,  QRYENTRYTIMESTAMP) VALUES (");
            // append QueryID, RuleID and QueryDescription.
            lstrbQueryEx.AppendFormat("{0},{1},{2},'", objWBOQueryMaster.lngQueryID, objWBOQueryMaster.lngRuleID, GetDBValue(objWBOQueryMaster.strQueryDescription));
            // append status
	        if(objWBOQueryMaster.strQueryStatus == PRINTQUEUE)
                lstrbQueryEx.Append(PRINTQUEUE);
	        else if(objWBOQueryMaster.strQueryStatus == MANUALQUERY)
                lstrbQueryEx.Append(MANUALQUERY);
	        else
                lstrbQueryEx.Append(PENDINGQUERY);

            // append timestamp
            lstrbQueryEx.Append("',");
            ApppendDate(strTimeStamp, ref lstrbQueryEx);
            lstrbQueryEx.Append(")");

            if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
            {
                // m_piConnection->CommandTimeout = 0; //000
            }
            if (m_dtrTran == null)
                pobjDBHelper.ExecuteScalar(lstrbQueryEx.ToString());
            else
                pobjDBHelper.ExecuteScalar(lstrbQueryEx.ToString(), m_dtrTran);
            // updated the querydetails tables
            foreach (RuleOperand ruleOperand in pobjRule.lstRuleOperands) 
            {
                {
                    lstrbQueryEx.Clear();
                    // Build the SQL string to insert a record into QueryDetails
                    lstrbQueryEx.Append("INSERT INTO QUERYDETAILS(QUERYID, CRFOBJECTID, VISITID, SECTIONID , FIELDID, MR_ROWID, PAGENUM, ORIGINALVALUE) VALUES (");
                    lstrbQueryEx.AppendFormat("{0},{1},{2},{3},{4},", objWBOQueryMaster.lngQueryID, lobjCrfObjInfo.lngCRFObjectID, ruleOperand.lngVisitID, ruleOperand.lngSectionID, ruleOperand.lngFieldID);
                    string lstrFldVal = "";
                    long lngRowID = 0;
                    long lngPageNum = 0;
                    bool bFound = false;
                    if (ruleOperand.IsMRRule == true)
                    {
                        //lngRowID = ruleOperand.lstMRRows[pobjRule.intCurRowIdx].lngRowID;
                        //lngPageNum = ruleOperand.lstMRRows[pobjRule.intCurRowIdx].lngPageNum;
                        //lstrFldVal = GetDBValue(ruleOperand.lstMRRows[pobjRule.intCurRowIdx].strMRFieldValue.ToString());

                        foreach (RuleOperandMRRows row2 in ruleOperand.lstMRRows)
                        {
                            if (row2.lngRowID == pobjRule.intCurRowIdx || ruleOperand.IsAllRows == false) //no need to consider RowID matching if rule type is not AllRows, bvelu, Apr 11,2019.
                            {
                                lngRowID = row2.lngRowID;
                                lngPageNum = row2.lngPageNum;
                                lstrFldVal = GetDBValue(row2.strMRFieldValue.ToString());
                                bFound = true;
                                break;
                            }
                        }
                    }
                    else
                    {
                        lstrFldVal = GetDBValue(ruleOperand.strFieldValue.ToString());
                        bFound = true;
                    }

                    if (bFound)
                    {
                    lstrbQueryEx.AppendFormat("{0},{1},", lngRowID, lngPageNum);
                    // Convert Missing field value(Numeric to String)
                        if (lstrFldVal == "")
                            lstrFldVal = "NULL";
                    string lstrMissingVal = GetMissingFieldValue(lstrFldVal);
                    lstrbQueryEx.Append(lstrMissingVal);
                    lstrbQueryEx.Append(")");
                    try
                    {   // Executes the prepared SQL statement
                        if (m_dtrTran == null)
                            pobjDBHelper.ExecuteScalar(lstrbQueryEx.ToString());
                        else
                            pobjDBHelper.ExecuteScalar(lstrbQueryEx.ToString(), m_dtrTran);

                        // Code to unfreeze and/or unlock field and its parent heirarchy.
                      /*  try
                        {
                            FreezeUnFreeze objfree = new FreezeUnFreeze();
                            objfree.UnFreezeFieldSectionVisitSubject(m_strTrialName, "English", "Admin", "Desktop", Convert.ToString(lobjCrfObjInfo.lngCRFObjectID),
                                Convert.ToString(ruleOperand.lngVisitID),
                                Convert.ToString(ruleOperand.lngSectionID),
                                Convert.ToString(ruleOperand.lngFieldID),
                                Convert.ToString(lngRowID), "X", pobjDBHelper, m_dtrTran); // x-unfreeze.
                            LockUnLock objlock = new LockUnLock();
                            objlock.UnLockFieldSectionVisitSubject(m_strTrialName, "English", "Admin", "Desktop", Convert.ToString(lobjCrfObjInfo.lngCRFObjectID),
                               Convert.ToString(ruleOperand.lngVisitID),
                               Convert.ToString(ruleOperand.lngSectionID),
                               Convert.ToString(ruleOperand.lngFieldID),
                               Convert.ToString(lngRowID), "U", pobjDBHelper, m_dtrTran); // x-unfreeze.
                        }
                        catch (Exception)
                        {
                        }*/
                    }
                    catch (Exception e)
                    {
                        LogHandler.AccLogHandler.LogException(m_strTrialName, e);

                        // ErrorsPtr Errs;
                        // m_piConnection->get_Errors(&Errs);
                        // CComVariant vIndex(0);
                        // ErrorPtr Err = Errs->GetItem(&vIndex);
                        long pl = 0, lngErrCode = 0;
                        // Err->get_NativeError(&pl); // 000 - discussed the Prab regarding the error code.
                        // Code added for sql migration on 01-10-2001 for checking native error no
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lngErrCode = 2291;
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lngErrCode = 547;

                        if (pl == lngErrCode)
                        {
                            string lstrFieldName = "";
                            string lstrFieldLable = "";
                            string lstrFieldCodeList = "";
                            Field.GetFieldInfo(m_strTrialName, ref pobjDBHelper, lobjCrfObjInfo.lngVersionID, ruleOperand.lngSectionID, ruleOperand.lngFieldID, ref lstrFieldName, ref lstrFieldLable, ref lstrFieldCodeList);

                            // Insertion into CRFVisitFields table
                            StringBuilder bstrSQL_AddField = new StringBuilder();
                            bstrSQL_AddField.Append("INSERT INTO CRFVISITFIELDS (CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,STATUS,MONITORSTATUS,CODELISTNAME) VALUES(");
                            bstrSQL_AddField.Append(lobjCrfObjInfo.lngCRFObjectID);
                            bstrSQL_AddField.AppendFormat(",{0},", ruleOperand.lngVisitID);
                            bstrSQL_AddField.Append(ruleOperand.lngSectionID);
                            bstrSQL_AddField.Append(",");
                            bstrSQL_AddField.Append(ruleOperand.lngFieldID);
                            bstrSQL_AddField.Append(",");
                            bstrSQL_AddField.Append(lngRowID);
                            bstrSQL_AddField.Append(",");
                            bstrSQL_AddField.Append(SAVE);
                            bstrSQL_AddField.Append("','");
                            bstrSQL_AddField.Append("'N',");
                            bstrSQL_AddField.Append(lstrFieldCodeList);
                            bstrSQL_AddField.Append("')");

                            //Executes the prepared SQL statement - Add field in CRFVisitFields
                            if (m_dtrTran == null)
                            {
                                pobjDBHelper.ExecuteScalar(bstrSQL_AddField.ToString()); // EXEC_SQL_CON_SP(m_piConnection, bstrSQL_AddField.m_str, &l_vNoofRecsAffected, -1, hr3);
                                // Add record in QueryDetails
                                pobjDBHelper.ExecuteScalar(lstrbQueryEx.ToString()); // EXEC_SQL_CON_SP(m_piConnection,lstrbQueryEx.m_str, &l_vNoofRecsAffected, -1,hr3);
                            }
                            else
                            {
                                pobjDBHelper.ExecuteScalar(bstrSQL_AddField.ToString(), m_dtrTran); // EXEC_SQL_CON_SP(m_piConnection, bstrSQL_AddField.m_str, &l_vNoofRecsAffected, -1, hr3);
                                // Add record in QueryDetails
                                pobjDBHelper.ExecuteScalar(lstrbQueryEx.ToString(), m_dtrTran); // EXEC_SQL_CON_SP(m_piConnection,lstrbQueryEx.m_str, &l_vNoofRecsAffected, -1,hr3);
                            }
                        }
                        else
                        {
                            throw e;
                        }
                    } // end catch
                }
                }
            }	// end of foreach loop

            if(objWBOQueryMaster.strQueryStatus == PENDINGQUERY || objWBOQueryMaster.strQueryStatus == MANUALQUERY)
            {
                if (plngPrevQueryID > 0)
                {
                    string lstrSelectSQL = "";
                    //go for getting all details about the given queryid and refire once again.
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectSQL = string.Format("SELECT qd.CRFOBJECTID,qd.VISITID,qd.SECTIONID,qd.FIELDID,TO_CHAR(qd.ORIGINALVALUE) as ORIGINALVALUE,TO_CHAR(qd.NEWVALUE) as NEWVALUE, qd.MR_ROWID,qm.ruleid,qm.querydescription from querydetails qd, querymaster qm where qm.queryid = qd.queryid and qd.queryid = {0}", plngPrevQueryID);
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectSQL = string.Format("SELECT QD.CRFOBJECTID,QD.VISITID,QD.SECTIONID,QD.FIELDID,CONVERT(VARCHAR(23), QD.ORIGINALVALUE) AS ORIGINALVALUE,CONVERT(VARCHAR(23), QD.NEWVALUE) AS NEWVALUE,QD.MR_ROWID,QM.RULEID,QM.QUERYDESCRIPTION FROM QUERYDETAILS QD,QUERYMASTER QM WHERE qm.queryid  = qd.queryid and qd.queryid = {0}", plngPrevQueryID);

                    using (DataTable dtTblTmp = pobjDBHelper.FillDataTable(lstrSelectSQL))
                    {
                        if (dtTblTmp == null) return SUCCESS;
                        if (dtTblTmp.Rows.Count < 1) return SUCCESS;
                        // Verifying the same query for the given ruleid is already exising or not..insert into querymaster only when there is no query
                        long lLngCntAlready = 0;
                        StringBuilder strbSQLText = new StringBuilder();
                        strbSQLText.Append("SELECT COUNT(*) as COUNT from querydetails qd, querymaster qm where qm.queryid = qd.queryid and STATUS = 'A' and qm.ruleid = ");
                        strbSQLText.Append(dtTblTmp.Rows[0]["RULEID"]); //objquery[0].ruleid
                        strbSQLText.Append(" and qd.crfobjectid = ");
                        strbSQLText.Append(dtTblTmp.Rows[0]["CRFOBJECTID"]);//objquery[0].crfobjectid
                         object objRuleIDCnt;
                        if(m_dtrTran==null)
                         objRuleIDCnt = pobjDBHelper.ExecuteScalar(strbSQLText.ToString()); //        OPEN_SQL_RS_SP(l_pAdoRecordSetSelect, &l_vSelect, _variant_t( ( IDispatch * ) m_piConnection,true ),adOpenForwardOnly, adLockReadOnly, adCmdText, l_hResult);
                        else
                            objRuleIDCnt = pobjDBHelper.ExecuteScalar(strbSQLText.ToString(), m_dtrTran); 
                        if (objRuleIDCnt != null)
                            lLngCntAlready = Convert.ToInt32(objRuleIDCnt);
                        if (lLngCntAlready <= 0)
                        {
                            objWBOQueryTrailsForPrevious.lngQueryID = plngPrevQueryID;
                            objWBOQueryTrailsForPrevious.strDescription = "Committed to Database";
                            objWBOQueryTrailsForPrevious.strComments = "";
                            CreateQueryTrail(ref pobjDBHelper, objWBOQueryTrailsForPrevious);

                            lstrbQueryEx.Clear();
                            lstrbQueryEx.Append("INSERT INTO QUERYMASTER(QUERYID, RULEID, QUERYDESCRIPTION, STATUS,  QRYENTRYTIMESTAMP) VALUES (");
                            long lQueryID = 0;
                            GetNextQueryID(ref pobjDBHelper, ref lQueryID);
                            lstrbQueryEx.Append(lQueryID);
                            lstrbQueryEx.Append(",");
                            lstrbQueryEx.Append(dtTblTmp.Rows[0]["RULEID"]);
                            lstrbQueryEx.Append(",'");
                            lstrbQueryEx.Append(dtTblTmp.Rows[0]["QUERYDESCRIPTION"]);
                            lstrbQueryEx.Append("','");
                            if (objWBOQueryMaster.strQueryStatus == PRINTQUEUE)
                                lstrbQueryEx.Append(PRINTQUEUE);
                            else if (objWBOQueryMaster.strQueryStatus == MANUALQUERY)
                                lstrbQueryEx.Append(MANUALQUERY);
                            else
                                lstrbQueryEx.Append(PENDINGQUERY);
                            //lstrbQueryEx.Append(PENDINGQUERY);
                            lstrbQueryEx.Append("',");
                            ApppendDate(strTimeStamp, ref lstrbQueryEx);
                            lstrbQueryEx.Append(")");
                            //Executes the prepared SQL statement
                            // Add field in CRFVisitFields
                            if (m_dtrTran == null)
                            objRuleIDCnt = pobjDBHelper.ExecuteScalar(lstrbQueryEx.ToString());
                            else
                                objRuleIDCnt = pobjDBHelper.ExecuteScalar(lstrbQueryEx.ToString(), m_dtrTran);
                            if (objRuleIDCnt != null && Convert.ToInt32(objRuleIDCnt) != 0)
                            {
                                foreach (DataRow r in dtTblTmp.Rows) // while(!vbool)
                                {
                                    lstrbQueryEx.Clear();
                                    //Proceed with Inserting into QueryDetails table.
                                    lstrbQueryEx.Append("INSERT INTO QUERYDETAILS(QUERYID, CRFOBJECTID, VISITID, SECTIONID, FIELDID, MR_ROWID, PAGENUM, ORIGINALVALUE) VALUES (");
                                    lstrbQueryEx.Append(lQueryID);
                                    lstrbQueryEx.Append(",");
                                    lstrbQueryEx.Append(r["CRFOBJECTID"]);
                                    lstrbQueryEx.Append(",");
                                    lstrbQueryEx.Append(r["VISITID"]);
                                    lstrbQueryEx.Append(",");
                                    lstrbQueryEx.Append(r["SECTIONID"]);
                                    lstrbQueryEx.Append(",");
                                    lstrbQueryEx.Append(r["FIELDID"]);
                                    lstrbQueryEx.Append(",");
                                    lstrbQueryEx.Append(r["ROWID"]);
                                    lstrbQueryEx.AppendFormat(",{0},'", r["PAGENUM"]);

                                    object objNewVal = r["NEWVALUE"];
                                    if (objNewVal == null || objNewVal.ToString().Length < 1)
                                    {
                                        object objOriVal = r["ORIGINALVALUE"];
                                        if (objOriVal == null || objOriVal.ToString().Length < 1)
                                            lstrbQueryEx.Append("NULL");
                                        else
                                            lstrbQueryEx.Append(objOriVal);
                                    }
                                    else
                                        lstrbQueryEx.Append(objNewVal);
                                    lstrbQueryEx.Append("')");
                                    try
                                    {
                                        //Executes the prepared SQL statement
                                        if (m_dtrTran == null)
                                            pobjDBHelper.ExecuteScalar(lstrbQueryEx.ToString());
                                        else
                                            pobjDBHelper.ExecuteScalar(lstrbQueryEx.ToString(), m_dtrTran);

                                        // UnFreeze/Unlock
                                      /*  try
                                        {
                                            FreezeUnFreeze objfree = new FreezeUnFreeze();
                                            objfree.UnFreezeFieldSectionVisitSubject(m_strTrialName, "English", "Admin", "Desktop",
                                                Convert.ToString(r["CRFOBJECTID"]),
                                                Convert.ToString(r["VISITID"]),
                                                Convert.ToString(r["SECTIONID"]),
                                                Convert.ToString(r["FIELDID"]),
                                                Convert.ToString(r["ROWID"]), 
                                                "X", pobjDBHelper, m_dtrTran); // x-unfreeze.
                                            LockUnLock objlock = new LockUnLock();
                                            objlock.UnLockFieldSectionVisitSubject(m_strTrialName, "English", "Admin", "Desktop",
                                                Convert.ToString(r["CRFOBJECTID"]),
                                                Convert.ToString(r["VISITID"]),
                                                Convert.ToString(r["SECTIONID"]),
                                                Convert.ToString(r["FIELDID"]),
                                                Convert.ToString(r["ROWID"]), 
                                               "U", pobjDBHelper, m_dtrTran); // x-unfreeze.
                                        }
                                        catch (Exception)
                                        {
                                        } */
                                    }
                                    catch (Exception e)
                                    {
                                        LogHandler.AccLogHandler.LogException(m_strTrialName, e);
                                        throw;
                                    }
                                }
                                lstrbQueryEx.Clear();
                                objWBOQueryTrailsForPrevious.lngQueryID = lQueryID;
                                objWBOQueryTrailsForPrevious.strDescription = "Edit Check Fired";
                                objWBOQueryTrailsForPrevious.strComments = dtTblTmp.Rows[0]["QUERYDESCRIPTION"].ToString();
                                dtTblTmp.Clear();
                                CreateQueryTrail(ref pobjDBHelper, objWBOQueryTrailsForPrevious);
                            }
                        }
                    }
                }
            }
            return SUCCESS;
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CreateAQEditCheck
        Description : Function to check and create a query for the specified rule.
        Author : Tarlana Suresh Kumar
        Arguments :         
        pobjDBHelper[in] - Database helper object.
        CRFObjectInfo[in] - CRF object info.
        pobjRule[in] - Rule information.
        plngPrevQueryID[in] : Previous Query ID.
        pstrStatus[out] : returns status text indicating "fired"  or "Already Exists".
        Returns : 0 on sucess otherwise exception is thrown.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public long CreateAQEditCheck(ref DBHelper pobjDBHelper, RuleInfo pobjRule, ref CRFObjectInfo lobjCrfObjInfo, long plngPrevQueryID, ref string pstrStatus) //, ref object p_varInQueryDetails
        {
            long llngRetVal = 0;
            QueryTrails objWBOQueryTrails = new QueryTrails();
            try
            {
                bool l_bOpenQueries = false;
                QueryMaster    objWBOQueryMaster = new QueryMaster();
                objWBOQueryMaster.strQueryDescription = pobjRule.strRuleDesc; //Fill the BOObject of QueryMaster
                objWBOQueryMaster.lngRuleID = pobjRule.lngRuleID; //objWBOQueryMaster.strQueryStatus.Append(PENDINGQUERY);
                objWBOQueryTrails.strDescription = "Edit Check Fired";// Modified by Kumar on Mar 11 - CR 3795
                if (Convert.ToString(lobjCrfObjInfo.chrPendStaus) == "0" && lobjCrfObjInfo.chrSiteType == 'E')
                    objWBOQueryMaster.strQueryStatus = MANUALQUERY;
                else if (lobjCrfObjInfo.chrPendStaus == 0 && lobjCrfObjInfo.chrSiteType == 'P')
                    objWBOQueryMaster.strQueryStatus = PRINTQUEUE;
                else
                    objWBOQueryMaster.strQueryStatus = PENDINGQUERY;

                GetOpenQueries(ref pobjDBHelper, ref pobjRule, lobjCrfObjInfo.lngCRFObjectID, pobjRule.lngRuleID, ref l_bOpenQueries); //objWBOQueryMaster.m_lstWBOQueryDetails, 
                if(l_bOpenQueries == false)
                {
                    if(pobjRule.bytNoQuery==1)
                    {
                        llngRetVal = 1;
                        try
                        {
                            do
                            {
                                m_dtrTran = mobjDBTran.BeginTransaction();
                                if (0 != GetNextQueryID(ref mobjDBTran, ref objWBOQueryMaster.lngQueryID)) //fill the queryid
                                    break;
                                CreateAutomaticQuery(ref mobjDBTran, ref objWBOQueryMaster, pobjRule, ref lobjCrfObjInfo, plngPrevQueryID); //Vishnu changed this method to reduce complexity
                                objWBOQueryTrails.lngQueryID = objWBOQueryMaster.lngQueryID;
                                objWBOQueryTrails.strComments = pobjRule.strRuleDesc;
                                if (0 != CreateQueryTrail(ref mobjDBTran, objWBOQueryTrails))
                                    break;
                                if (m_dtrTran != null)
                                {
                                    m_dtrTran.Commit();
                                   // NotifyGroup objNotify = new NotifyGroup();
                                   //objNotify.NotifyGroupRuleNewMRR(pobjRule.lngRuleID.ToString(), lobjCrfObjInfo.lngSectionID.ToString(), lobjCrfObjInfo.lngVisitID.ToString(),
                                   //lobjCrfObjInfo.lngCRFObjectID.ToString(), "", lobjCrfObjInfo.strTrialName, "", pobjRule.intCurRowIdx.ToString()); 
                                }
                                llngRetVal = 0;
                            } while (false);
                        }
                        catch (Exception)
                        {
                            if(m_dtrTran!=null)
                                m_dtrTran.Rollback();
                            m_dtrTran = null;
                            llngRetVal = 1;
                            throw;
                        }
                        m_dtrTran = null;
                    }
                    pstrStatus = "Fired";
                    
                    // Notify Group rule
                    NotifyGroup objNotify2 = new NotifyGroup();
                    objNotify2.NotifyGroupRuleNewMRR(pobjRule.lngRuleID.ToString(), lobjCrfObjInfo.lngSectionID.ToString(), lobjCrfObjInfo.lngVisitID.ToString(),
                        lobjCrfObjInfo.lngCRFObjectID.ToString(), "", lobjCrfObjInfo.strTrialName, "", pobjRule.intCurRowIdx.ToString()); 
                }
                else
                    pstrStatus = "Already Exists"; 
            } //end try block
            catch(Exception e)
            {
                LogHandler.AccLogHandler.LogException(m_strTrialName, e);
                throw;
            }
            return llngRetVal;
        }
    }
}
