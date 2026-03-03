/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Edit Checks
File Name : Query.cs
Type : Enum
Description : Class contains methods for parsing, accessing and operations on rule and its operands.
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
//using System.IO;

namespace Acceliant.EditChecks
{
    public struct FieldAttributes
    {
        public long lngVisitID;
        public long lngSectionID;
        public long lngFieldID;
        public long lngRowID2;
    };

    public struct SectionInfo
    {
        public long lngVisitID;
        public long lngSectionID;
    }

    class AcceliantConsts
    {
        protected const string strOracle = "ORACLE";
        protected const string strSqlServer = "SQLSERVER";

        protected const string ALLROWS = "ALLROWS";

        protected const int SUBMIT_SECTION = 0;
        protected const int CHANGE_DATA_WITHOUT_QUERY = 1;
        protected const int COMMIT_QUERY = 2;
        protected const int DONOTRUNRULES = 3;
        protected const int RUNALLRULES = 4;
        protected const int OPENQUERIES = 6;
        protected const int ONGOINGVISIT = 8;

        protected const int RERUNRUNALLRULES = 4;
        protected const string SAVE = "S";
        protected const string OPEN_STATUS = "O";

        //Status for Query
        protected const string PRINTQUEUE = "Q";//Changed from C

        // Defination's of Query Status
        protected const string PENDINGQUERY = "A";// - AUTOQUERY 
        protected const string MANUALQUERY = "P";// - PENDINGQUERY 

        protected const int SUCCESS = 0;

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetVisitSectionFieldNames
        Description : Function to parse rule operand.
        Author : Tarlana Suresh Kumar
        Arguments :         
        strRuleOperand[in] - Rule Operand Text.
         * pstrVisitName[out] - Visit Name.
         * pstrSectionName[out] - Section Name.
         * pstrFieldName[out] - Field Name.
         * pstrColLabel[out] - column Name.
         * pstrRowLabel[out] - Row Name.
        Returns : returns true on  success otherwise false
        --------------------------------------------------------------------------------------------------------------------------------
        */
        static protected bool GetVisitSectionFieldNames(string pstrTrialName, string strRuleOperand, out string pstrVisitName, out string pstrSectionName, out string pstrFieldName, out string pstrColLabel, out string pstrRowLabel)
        {
            int nDotCnt = 0;// strRuleOperand.Count(f => f == '.');
            int idx = 0;
            int[] dotIdx = new int[6];
            pstrVisitName = "";
            pstrSectionName = "";
            pstrFieldName = "";
            pstrRowLabel = "";
            pstrColLabel = "";
            try
            {
                // Count the dots in rule operand
                foreach (char c in strRuleOperand)
                {
                    if (c == '.')
                    {
                        dotIdx[nDotCnt] = idx;
                        nDotCnt = Math.Min(nDotCnt + 1, 5);
                    }
                    idx++;
                }

                if (nDotCnt == 1) // Section level SRE i.e. Sec1.Fld1
                {
                    pstrSectionName = strRuleOperand.Substring(0, dotIdx[0]);
                    pstrFieldName = strRuleOperand.Substring(dotIdx[0] + 1);
                }
                else if (nDotCnt == 2) // Visit level SRE i.e. V1.Sec1.Fld1
                {
                    pstrVisitName = strRuleOperand.Substring(0, dotIdx[0]);
                    pstrSectionName = strRuleOperand.Substring(dotIdx[0] + 1, (dotIdx[1] - dotIdx[0] - 1));
                    pstrFieldName = strRuleOperand.Substring(dotIdx[1] + 1);
                }
                else if (nDotCnt == 3) // Section level MRE i.e. Sec1.MRE1.Col1.AllRows or Sec1.MRE1.Col1.Row1
                {
                    pstrSectionName = strRuleOperand.Substring(0, dotIdx[0]);
                    pstrFieldName = strRuleOperand.Substring(dotIdx[0] + 1, (dotIdx[1] - dotIdx[0] - 1));
                    pstrColLabel = strRuleOperand.Substring(dotIdx[1] + 1, (dotIdx[2] - dotIdx[1] - 1));
                    pstrRowLabel = strRuleOperand.Substring(dotIdx[2] + 1, (strRuleOperand.Length - dotIdx[2] - 1));
                    pstrRowLabel = pstrRowLabel.Trim().ToUpper();
                }
                else if (nDotCnt == 4) // Visit level MR i.e. V1.Sec1.MRE1.Col1.AllRows or V1.Sec1.MRE1.Col1.Row1
                {
                    pstrVisitName = strRuleOperand.Substring(0, dotIdx[0]);
                    pstrSectionName = strRuleOperand.Substring(dotIdx[0] + 1, (dotIdx[1] - dotIdx[0] - 1));
                    pstrFieldName = strRuleOperand.Substring(dotIdx[1] + 1, (dotIdx[2] - dotIdx[1] - 1));
                    pstrColLabel = strRuleOperand.Substring(dotIdx[2] + 1, (dotIdx[3] - dotIdx[2] - 1));
                    pstrRowLabel = strRuleOperand.Substring(dotIdx[3] + 1, (strRuleOperand.Length - dotIdx[3] - 1));
                    pstrRowLabel = pstrRowLabel.Trim().ToUpper();
                }
                else
                {
                    LogHandler.AccLogHandler.LogMessage(pstrTrialName, "GetVisitSectionFieldNames : " + strRuleOperand);
                    return false;
                }
                return true;
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(pstrTrialName, e);
                throw;
            }
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : IsPartialDate
        Description : Function to check partial date.
        Author : Tarlana Suresh Kumar
        Arguments :         
        pstrFieldVal[in] - Field Value.
        pstrFieldType[in] - Field Data Type.
        Returns : True if it is a partial date otherwise fale.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        static protected bool IsPartialDate(string pstrTrialName, string pstrFieldVal, string pstrFieldType)
        { // 000 - need review.
            if (pstrFieldVal.Length < 1)
                return false;

            int lingPosvalF = 0, lingPosvalS, lintPosLen;
            try
            {
                //checking the Type of the date				
                if ((pstrFieldType == "C") || (pstrFieldType == "D") || (pstrFieldType == "Y"))
                {
                    lingPosvalF = pstrFieldVal.IndexOf("/");
                    pstrFieldType = (lingPosvalF < 0) ? "-" : "/";
                    lintPosLen = 2;
                }
                else
                {
                    lingPosvalF = pstrFieldVal.IndexOf("-");
                    pstrFieldType = "-";
                    lintPosLen = 3;
                }
                //get the position of the date string
                lingPosvalF = (lingPosvalF < 0) ? pstrFieldVal.IndexOf(pstrFieldType) : lingPosvalF;
                //second position of the string
                lingPosvalS = pstrFieldVal.IndexOf(pstrFieldType, lingPosvalF + 1);
                //getting the value            
                pstrFieldType = pstrFieldVal.Substring(0, lingPosvalF);
                //checking the condition if having 9's ----> This type is partial date
                if (pstrFieldType == "99" || pstrFieldType == "9999")
                    return true;
                pstrFieldType = pstrFieldVal.Substring((lingPosvalF + 1), lintPosLen);
                if (pstrFieldType == "99" || pstrFieldType == "999")
                    return true;
                pstrFieldType = pstrFieldVal.Substring((lingPosvalS + 1), pstrFieldVal.Length - (lingPosvalS + 1));
                if (pstrFieldType == "9999" || pstrFieldType == "99")
                    return true;
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogMessage(pstrTrialName, pstrFieldVal);
                LogHandler.AccLogHandler.LogException(pstrTrialName, e);
                return true;// so that the rule will be exculded from execution.
            }
            return false;
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetTimeStamp
        Description : Function to returns timestamp as string.
        Author : Tarlana Suresh Kumar
        Arguments : None
        Returns : returns current server timestamp as string.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected string GetTimeStamp()
        {
            DateTime tm = DateTime.UtcNow;
            return string.Format("{0}/{1}/{2} {3}:{4}:{5}", tm.Month, tm.Day, tm.Year, tm.Hour, tm.Minute, tm.Second);
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetDBValue
        Description : Function to return database field value for text fields.
        Author : Tarlana Suresh Kumar
        Arguments :
        p_strValue[in] - Field value.
        Returns : Field value for text field.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected string GetDBValue(string p_strValue)
        {
            if (p_strValue == "" || p_strValue == null || p_strValue == string.Empty)
                return "NULL";
            return string.Format("'{0}'", p_strValue);
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetMissingFieldValue
        Description : Function to return missing field value.
        Author : Tarlana Suresh Kumar
        Arguments :
        pstrValue[in] - Field value.
        Returns : returns missing field value.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected string GetMissingFieldValue(string pstrValue)
        {
            // Check the type of data and accordingly prepare the query string
            if (pstrValue == "'--2'")
                return "'UNK'";
            else if (pstrValue == "'--3'")
                return "'NA'";
            else if (pstrValue == "'--4'")
                return "'ND'";
            else if (pstrValue == "'--5'")
                return "'OTH'";
            return pstrValue;
        }
    };

    class Rule : AcceliantConsts
    {
        private string m_strTrialName = "";
        public Rule(string pstrTrialName)
        {
            m_strTrialName = pstrTrialName;
        }
        ~Rule() { }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllRules
        Description : Function to get all rules for the specified visit section.
        Author : Tarlana Suresh Kumar
        Arguments :
        pobjDBHelper[in] - Database helper object.
        plngVersionID[in] - Version ID.
        plngVisit[in] - Visit ID.
        plngSection[in] - Section ID.
        pstrChangedFieldIDs[in] : Comma separated changed Fields list.
        plngFlag[in] : Flag specifying scenarios like SUBMIT_SECTION, CHANGE_DATA_WITHOUT_QUERY, COMMIT_QUERY etc.
        lstRules[out] : List of Rules and its operands.
        Returns : returns 0 on success otherwise exception.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public long GetAllRules(ref DBHelper pobjDBHelper, long plngVersionID, long plngVisit, long plngSection, String pstrChangedFieldIDs, long l_Flag, ref List<RuleInfo> lstRules)
        {
            //plngVersionID = 1000;
            // RULEFIELDATTRIBUTES2 table will contain all the ruleinfo(ruletext,rule decription and its type) and field attributes.
            // lRules = new List<RULEINFO>(10);
            // FldVal, Flag(Whether To Process or not),
            string strSql = "";
            if ((l_Flag == SUBMIT_SECTION) || (l_Flag == CHANGE_DATA_WITHOUT_QUERY) || (l_Flag == DONOTRUNRULES) || (l_Flag == RUNALLRULES) || (l_Flag == OPENQUERIES) || (l_Flag == ONGOINGVISIT))
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSql = string.Format(@"SELECT distinct rownum, rfa.Rule_ID, rfa.SECTION_ID, rfa.FIELD_ID, rfa.RULEOPERAND, DECODE(rfa.columnid, null, fld.DATATYPE,mfldlst.COLUMNFIELDDATATYPE) FLD_DATA_TYPE,rd.VERSIONID, rd.ISMRRULE, rd.ruledesc, rd.RULETEXT, rd.NOQUERY, rfa.COLUMNID, rfa.VISIT_ID, COLUMNDATATYPE, COLUMNCODELISTNAME 
                                        FROM RULEVISITSECTIONFILEDLIST rfa, RULEDETAILS rd, allfieldlist fld, allMRTABLECOLUMNDETAILS mfldlst
                                        WHERE (rfa.TABLEID=mfldlst.TABLEID(+)) and (rfa.COLUMNID=mfldlst.COLUMNID(+)) and rd.RuleID = rfa.Rule_ID AND 
                                        ( rfa.versionid  = fld.versionid OR rfa.versionid  = mfldlst.versionid ) AND rfa.versionid  = rd.versionid AND rd.VERSIONID = {0}
                                        and rd.ISRULERETIRED = 'N' and fld.FIELDID=rfa.field_id and fld.SECTIONID =rfa.SECTION_ID
                                        AND (rfa.Rule_ID in (SELECT distinct(Rule_ID) FROM RULEVISITSECTIONFILEDLIST where (VISIT_ID={1} OR VISIT_ID=-1) AND Section_ID={2})) order by rule_id, VISIT_ID, rfa.SECTION_ID", plngVersionID, plngVisit, plngSection);
                }
                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSql = string.Format(@"SELECT distinct NULL rownum ,rfa.Rule_ID, rfa.SECTION_ID, rfa.FIELD_ID, rfa.RULEOPERAND, CASE WHEN rfa.COLUMNID IS NULL THEN fld.DATATYPE ELSE mfldlst.COLUMNFIELDDATATYPE 
                                            END FLD_DATA_TYPE, rd.VERSIONID, rd.ISMRRULE, rd.ruledesc, rd.RULETEXT, rd.NOQUERY, rfa.COLUMNID, rfa.VISIT_ID, COLUMNDATATYPE,
                                            COLUMNCODELISTNAME	FROM  RULEVISITSECTIONFILEDLIST rfa  LEFT OUTER JOIN  allMRTABLECOLUMNDETAILS mfldlst  ON  rfa.TABLEID  = mfldlst.TABLEID
                                            AND	rfa.COLUMNID  = mfldlst.COLUMNID , RULEDETAILS rd, allfieldlist fld WHERE	 rd.RuleID  = rfa.Rule_ID 
                                            AND (rfa.versionid  = fld.versionid OR rfa.versionid  = mfldlst.versionid ) AND rfa.versionid  = rd.versionid AND rd.VERSIONID  = {0} 
                                             AND	rd.ISRULERETIRED  = 'N'	 AND	fld.FIELDID  = rfa.field_id	 AND	fld.SECTIONID  = rfa.SECTION_ID	 AND	(rfa.Rule_ID  in
                                            (	 	SELECT DISTINCT (Rule_ID)		FROM  RULEVISITSECTIONFILEDLIST 		WHERE	 (VISIT_ID  = {1}		 OR	VISIT_ID  = - 1)
                                            AND	Section_ID  = {2}))	ORDER BY rule_id,		 VISIT_ID,		 rfa.SECTION_ID ", plngVersionID, plngVisit, plngSection);
                }
            }
            else if (l_Flag == COMMIT_QUERY)
            {
                List<FieldAttributes> lstFieldAttributes = new List<FieldAttributes>();
                Field.GetFieldAttributesList(m_strTrialName, pstrChangedFieldIDs, ref lstFieldAttributes);
                List<SectionInfo> dicVisitSecs = new List<SectionInfo>();
                SectionInfo vs = new SectionInfo();
                foreach (FieldAttributes fldAtt in lstFieldAttributes)
                {
                    vs.lngVisitID = fldAtt.lngVisitID;
                    vs.lngSectionID = fldAtt.lngSectionID;
                    if (dicVisitSecs.Contains(vs) == false)
                        dicVisitSecs.Add(vs);
                }

                if (dicVisitSecs.Count < 1)
                {
                    vs.lngVisitID = plngVisit;
                    vs.lngSectionID = plngSection;
                    dicVisitSecs.Add(vs);
                }

                //RD.ISMRRULE=1 for SRE rules and RD.ISMRRULE=0 for MRE rules
                StringBuilder strbSQLText = new StringBuilder();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strbSQLText.AppendFormat(@"SELECT distinct rownum, rfa.Rule_ID, rfa.SECTION_ID, rfa.FIELD_ID, rfa.RULEOPERAND, DECODE(rfa.columnid, null, fld.DATATYPE,mfldlst.COLUMNFIELDDATATYPE) FLD_DATA_TYPE,rd.VERSIONID, rd.ISMRRULE, rd.ruledesc, rd.RULETEXT, rd.NOQUERY, rfa.COLUMNID, rfa.VISIT_ID, COLUMNDATATYPE, COLUMNCODELISTNAME 
                                        FROM RULEVISITSECTIONFILEDLIST rfa, RULEDETAILS rd, allfieldlist fld, allMRTABLECOLUMNDETAILS mfldlst WHERE
                                        (rfa.TABLEID=mfldlst.TABLEID(+)) and (rfa.COLUMNID=mfldlst.COLUMNID(+))
                                        and rd.RuleID = rfa.Rule_ID and rd.VERSIONID = {0} AND 
                                        (rfa.versionid  = fld.versionid OR rfa.versionid  = mfldlst.versionid) AND rfa.versionid  = rd.versionid 
                                        and rd.ISRULERETIRED = 'N' and fld.FIELDID=rfa.field_id and fld.SECTIONID =rfa.SECTION_ID ", plngVersionID);
                }

                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strbSQLText.AppendFormat(@"SELECT distinct NULL rownum ,rfa.Rule_ID, rfa.SECTION_ID, rfa.FIELD_ID, rfa.RULEOPERAND, CASE WHEN rfa.COLUMNID IS NULL THEN fld.DATATYPE ELSE mfldlst.COLUMNFIELDDATATYPE 
                                            END FLD_DATA_TYPE, rd.VERSIONID, rd.ISMRRULE, rd.ruledesc, rd.RULETEXT, rd.NOQUERY, rfa.COLUMNID, rfa.VISIT_ID, COLUMNDATATYPE,
                                            COLUMNCODELISTNAME	FROM  RULEVISITSECTIONFILEDLIST rfa  LEFT OUTER JOIN  allMRTABLECOLUMNDETAILS mfldlst  ON  rfa.TABLEID  = mfldlst.TABLEID
                                            AND	rfa.COLUMNID  = mfldlst.COLUMNID , RULEDETAILS rd, allfieldlist fld WHERE	 rd.RuleID  = rfa.Rule_ID AND	rd.VERSIONID  = {0} AND 
                                            (rfa.versionid  = fld.versionid OR rfa.versionid  = mfldlst.versionid ) AND rfa.versionid  = rd.versionid 
                                            AND	rd.ISRULERETIRED  = 'N'	 AND	fld.FIELDID  = rfa.field_id	 AND	fld.SECTIONID  = rfa.SECTION_ID ", plngVersionID);
                }
                int iCnt = 0;
                foreach (SectionInfo ViSec in dicVisitSecs)
                {
                    strbSQLText.Append((iCnt == 0) ? "AND ( " : "OR ");
                    strbSQLText.AppendFormat("((rfa.VISIT_ID={0} OR rfa.VISIT_ID=-1) AND rfa.Section_ID={1}) ", ViSec.lngVisitID, ViSec.lngSectionID);
                    iCnt++;
                }

                if (iCnt != 0)
                    strbSQLText.Append(") ");

                strbSQLText.Append("order by rule_id, VISIT_ID, rfa.SECTION_ID");
                strSql = strbSQLText.ToString();
            }
            try
            {
                //WriteToFile("Exception - GetAllRules =>", strSql);
                IDataReader drRules = pobjDBHelper.ExecuteDataReader(strSql, pobjDBHelper.GetConnObject()); // data reader should be used here.
                // Copy datareader to list
                CopyRulesToRuleDetails(ref lstRules, ref drRules);
                drRules.Close();
                drRules.Dispose(); // don't use using statement becuse drRules is passed as ref.
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(m_strTrialName, e);
				return -1;
            }
            return 0;
        }

        private static void WriteToFile(object strFn, object pObj)
        {
            try
            {
              // StreamWriter strmWriter = new StreamWriter("c:\\_EditChecks.txt", true);
              // strmWriter.WriteLine(DateTime.Now.ToString() + " : " + pObj.ToString() + " Fn: " + strFn.ToString());
              // strmWriter.Flush();
               // strmWriter.Close();
            }
            catch { }
        }

        protected static long Convert2Int(object oVal, long iDefVal)
        {
            try
            {
                if (oVal == DBNull.Value)
                    return iDefVal;

                string strVal = oVal.ToString();
                if (strVal.Length < 1)
                    return iDefVal;

                return Convert.ToInt32(oVal);
            }
            catch (Exception)
            {
                return iDefVal;
            }
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CopyRulesToRuleDetails
        Description : Function copy the rule info and operand info from data reader to List(RuleIno).
        Author : Tarlana Suresh Kumar
        Arguments :
        dr[in] - List of rules in Data Reader.
        lstRules[out] : List of Rules and its operands.
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void CopyRulesToRuleDetails(ref List<RuleInfo> lstRules, ref IDataReader drRules)
        {
            try
            {
                long lngRuleID = -1;
                RuleInfo lobjRule = null;
                // Always access columns by column ordinal for better performance.
                // intitialize all member variables with default values

                string strKey = string.Empty; //RuleID.Operand
                bool bFound = false;
                int intCORuleID = -1, intCORuleTxt = -1, intCORuleDesc = -1, intCONoQuery = -1, intCOVisitID = -1, intCOSecID = -1, intCOFldID = -1, intCORuleOperand = -1, intCOFldDataType = -1, intCOColID = -1, intCOColDataType = -1, intCOColCodeList = -1;
                while (drRules.Read())
                {
                    if (intCORuleID == -1)
                    {
                        intCORuleID = drRules.GetOrdinal("Rule_ID");
                        intCORuleTxt = drRules.GetOrdinal("RULETEXT");
                        intCORuleDesc = drRules.GetOrdinal("ruledesc");
                        intCONoQuery = drRules.GetOrdinal("NOQUERY");

                        intCOVisitID = drRules.GetOrdinal("VISIT_ID");
                        intCOSecID = drRules.GetOrdinal("SECTION_ID");

                        intCOFldID = drRules.GetOrdinal("FIELD_ID");
                        
                        intCORuleOperand = drRules.GetOrdinal("RULEOPERAND");
                        intCOFldDataType = drRules.GetOrdinal("FLD_DATA_TYPE");
                        intCOColID = drRules.GetOrdinal("COLUMNID");
                        intCOColDataType = drRules.GetOrdinal("COLUMNDATATYPE");
                        intCOColCodeList = drRules.GetOrdinal("COLUMNCODELISTNAME");
                    }
                    long lngRuleIDTmp = Convert.ToInt32(drRules.GetValue(intCORuleID).ToString());

                    if (lngRuleID != lngRuleIDTmp) // Add
                    {
                        if (lngRuleID != -1)
                            lstRules.Add(lobjRule);
                        lobjRule = new RuleInfo();
                        lobjRule.lngRuleID = lngRuleIDTmp;
                        if(drRules.IsDBNull(intCORuleTxt))
                            LogHandler.AccLogHandler.LogMessage(m_strTrialName, "RuleTxt is Null");
                        if (drRules.IsDBNull(intCORuleDesc))
                            LogHandler.AccLogHandler.LogMessage(m_strTrialName, "RuleDesc is Null");
                        if (drRules.IsDBNull(intCONoQuery))
                            LogHandler.AccLogHandler.LogMessage(m_strTrialName, "NoQuery is Null");
                        lobjRule.strRuleText = drRules.GetString(intCORuleTxt);
                        lobjRule.strRuleDesc = drRules.GetString(intCORuleDesc);
                        lobjRule.bytNoQuery = Convert.ToByte(drRules.GetValue(intCONoQuery)); // ; Convert.ToByte(drRules["NOQUERY"])
                    }
                    // fill and store the rule operand details
                    RuleOperand ruleOperand = new RuleOperand();
                    if (drRules.IsDBNull(intCOVisitID))
                        LogHandler.AccLogHandler.LogMessage(m_strTrialName, "VisitID is Null");
                    if (drRules.IsDBNull(intCOSecID))
                        LogHandler.AccLogHandler.LogMessage(m_strTrialName, "SecID is Null");
                    if (drRules.IsDBNull(intCOFldID))
                        LogHandler.AccLogHandler.LogMessage(m_strTrialName, "FldID is Null");
                    if (drRules.IsDBNull(intCORuleOperand))
                        LogHandler.AccLogHandler.LogMessage(m_strTrialName, "RuleOperand is Null");
                    if (drRules.IsDBNull(intCOFldDataType))
                        LogHandler.AccLogHandler.LogMessage(m_strTrialName, "FldDataType is Null");
                    
                    ruleOperand.lngVisitID = Convert2Int(drRules.GetValue(intCOVisitID), -1);
                    if (ruleOperand.lngVisitID < 0)
                        ruleOperand.blnVisitPresent = false;

                    ruleOperand.lngSectionID = Convert.ToInt32(drRules.GetValue(intCOSecID).ToString());

                    string strFieldID = drRules.GetValue(intCOFldID).ToString().Trim();
                    //strFieldID = strFieldID.Substring(ruleOperand.lngSectionID.ToString().Trim().Length);
                    ruleOperand.lngFieldID = Convert.ToInt32(strFieldID);
                    ruleOperand.lngMRFieldID = ruleOperand.lngFieldID;

                    ruleOperand.strRuleOperand = drRules.GetString(intCORuleOperand);
                    ruleOperand.chrFieldDataType = drRules.GetString(intCOFldDataType);
                    ruleOperand.lngColumnID = (drRules.IsDBNull(intCOColID) ? 0 : Convert.ToInt32(drRules.GetValue(intCOColID).ToString()));
                    ruleOperand.strColDataType = (drRules.IsDBNull(intCOColDataType) ? "" : drRules.GetString(intCOColDataType));
                    ruleOperand.strColCodeList = (drRules.IsDBNull(intCOColCodeList) ? "" : drRules.GetString(intCOColCodeList));

                    //Code to remove duplicate operands in rules
                    bFound = false;
                    strKey = ruleOperand.strRuleOperand.Trim().ToUpper();
                    foreach (var lobjOperand in lobjRule.lstRuleOperands)
                    {
                        if (strKey == lobjOperand.strRuleOperand.Trim().ToUpper())
                        {
                            bFound = true;
                            break;
                        }
                    }
                    if (bFound == false)
                    lobjRule.lstRuleOperands.Add(ruleOperand);
                    // assign for next reference.
                    lngRuleID = lobjRule.lngRuleID;
                }
                if (lngRuleID != -1)
                    lstRules.Add(lobjRule);// 000 - check double operand single rule in a trial.
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(m_strTrialName, e);
            }
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SetDefaulValues
        Description : Function to set rule operands member to default values.
        Author : Tarlana Suresh Kumar
        Arguments :
        plngVisitID[in] - Visit ID.
        lstRules[out] : List of Rules and its operands which needs to be set with default values.
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void SetDefaulValues(long plngVisitID, ref List<RuleInfo> lstRules)
        {
            try
            {
                foreach (RuleInfo objRule in lstRules)
                {
                    foreach (RuleOperand ruleOperand in objRule.lstRuleOperands)
                    {
                        if (ruleOperand.blnVisitPresent == false)
                        {
                            ruleOperand.IsSecSubmitted = false; // initialize to defaul value so that it will fetch field value.
                            ruleOperand.blnHasFldVal = false;
                            ruleOperand.lngVisitID = plngVisitID;
                        }
                    }

                    //  initialize ruleOperandCombinationType
                    if (objRule.ruleOCTy == RuleOperandsType.None)
                    {
                        int lintBF = 0;
                        foreach (RuleOperand ruleO in objRule.lstRuleOperands)
                        {
                            if (ruleO.blnVisitPresent)
                                lintBF = lintBF | (int)RuleOperandsType.AllVisitIdsPresent;
                            else
                                lintBF = lintBF | (int)RuleOperandsType.AllVisitIdsNotPresent;

                            if(lintBF==3) //no need to loop other items as it is the max value.
                                break;
                        }
                        objRule.ruleOCTy = (RuleOperandsType)lintBF;
                    }
                }
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(m_strTrialName, e);
            }
        }

        /* 
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetSectionSubmittedStatus
         Description : Function to get and set the section submitted status for rule operands.
         Author : Tarlana Suresh Kumar
         Arguments :
         pobjDBHelper[in] - Database helper object.
         plngCRFObjectID[in] = CRF object ID.
         lstRules[out] : List of Rules and its operands which needs to be set with section submitted member.
         dicSubmittedSections[out] - Distinct list of sections and its submitted status for subsequent reference.
         Returns : returns 0 on success otherwise false.
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public bool GetSectionSubmittedStatus(ref DBHelper pobjDBHelper, long plngCRFObjectID, ref List<RuleInfo> lstRules, ref Dictionary<SectionInfo, bool> dicSubmittedSections)
        {
            try
            {
                List<SectionInfo> lstVistiSections = new List<SectionInfo>();
                // Get the Distinct lstVistiSections list
                SectionInfo section = new SectionInfo();
                foreach (RuleInfo objRule in lstRules)
                {
                    foreach (RuleOperand ruleOperand in objRule.lstRuleOperands)
                    {
                        if (ruleOperand.blnHasFldVal == true && ruleOperand.blnVisitPresent == true)
                            continue;

                        section.lngVisitID = ruleOperand.lngVisitID;
                        section.lngSectionID = ruleOperand.lngSectionID;
                        if (dicSubmittedSections.TryGetValue(section, out ruleOperand.IsSecSubmitted) == false)
                        {
                            lstVistiSections.Add(section);
                            dicSubmittedSections.Add(section, false);
                        }
                    }
                }

                if (lstVistiSections.Count < 1)
                    return false;

                // Get the submitted status of sections sql statments
                StringBuilder strbSQL = new StringBuilder(string.Format(@"SELECT VISITID, SECTIONID FROM CRFVISITSECTIONS WHERE 
                                        STATUS NOT IN ('N','M','E') AND (PASSSTATUS NOT IN ('T','O') OR PASSSTATUS IS NULL) AND CRFOBJECTID = {0} AND ", plngCRFObjectID));
                int iCnt = 0;
                string strTmp;
                foreach (SectionInfo sec in lstVistiSections)
                {
                    if (iCnt == 0)
                        strTmp = string.Format("((VISITID = {0} AND SECTIONID = {1})", sec.lngVisitID, sec.lngSectionID);
                    else
                        strTmp = string.Format("OR (VISITID = {0} AND SECTIONID = {1})", sec.lngVisitID, sec.lngSectionID);

                    strbSQL.Append(strTmp);
                    iCnt++;
                }
                strbSQL.Append(")");
                using (IDataReader drSubmittedSec = pobjDBHelper.ExecuteDataReader(strbSQL.ToString(), pobjDBHelper.GetConnObject()))
                {
                    // Iterate through the table
                    while (drSubmittedSec.Read()) //if (drSubmittedSec.HasRows)
                    {
                        section.lngVisitID = Convert.ToInt32(drSubmittedSec[0]);
                        section.lngSectionID = Convert.ToInt32(drSubmittedSec[1]);
                        dicSubmittedSections[section] = true;
                        // update the value in rule operand as well.
                        foreach (RuleInfo objRule in lstRules)
                        {
                            foreach (RuleOperand ruleOperand in objRule.lstRuleOperands)
                            {
                                if ((ruleOperand.lngVisitID == section.lngVisitID) && (ruleOperand.lngSectionID == section.lngSectionID))
                                    ruleOperand.IsSecSubmitted = true;
                            }
                        }
                    }
                    drSubmittedSec.Close();
                }
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(m_strTrialName, e);
            }
            return true;
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : RemoveUnSubmittedRules
        Description : Function to remove rules which has at least one un-submitted operand.
        Author : Tarlana Suresh Kumar
        Arguments :        
        lstRules[in/out] : List of Rules and its operands.
        Returns : none
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void RemoveUnSubmittedRules(ref List<RuleInfo> lstRules)
        { // completed all scenario testing with debugging.
            for (int idx = 0; idx < lstRules.Count; idx++) // Don't use "foreach" here because "Collection was modified; enumeration operation may not execute" and it will throw exception of type 'System.InvalidOperationException'.
            {
                bool lblnSubmitted = true;
                foreach (RuleOperand ruleOperand in lstRules[idx].lstRuleOperands)
                {   // if any one of the operand is not submitted then no need to process the rule.
                    if (ruleOperand.IsSecSubmitted == false)
                    {
                        lblnSubmitted = false;
                        break;
                    }
                }
                if (lblnSubmitted == false)
                {
                    lstRules.RemoveAt(idx);
                    idx--;
                }
            }
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetChangedFieldRules
        Description : Function to get the rules that are part of changed field list. If it is not part of changed field list then those rules will be deleted.
        Author : Tarlana Suresh Kumar
        Arguments :
        pstrChangedFieldIDs[in] : Comma separated changed Fields list.
        lstRules[in/out] : List of Rules and its operands.
        lstFieldAttributes[out] : List of sections and its visitId's.
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetChangedFieldRules(string pstrChangedFieldIDs, ref List<RuleInfo> lstRules, ref List<FieldAttributes> lstFieldAttributes)
        {
            //WriteToFile("GetChangedFieldRules Called", pstrChangedFieldIDs);

            Field.GetFieldAttributesList(m_strTrialName, pstrChangedFieldIDs, ref lstFieldAttributes);
            // check and remove the fields that are not in the rule operands

            for (int idx2 = 0; idx2 < lstRules.Count; idx2++)
            {
                bool blnFound = false;
                foreach (FieldAttributes FldAtt in lstFieldAttributes) //for (int idx = 0; idx < lstFieldAttributes.Count; idx++)
                {
                    foreach (RuleOperand ruleOperand in lstRules[idx2].lstRuleOperands)
                    {
                        if (ruleOperand.blnVisitPresent == true && ruleOperand.lngVisitID != -1) //added one more check for Verifiying the Visit Level Rule, bvelu,
                        {
                            if ((FldAtt.lngVisitID == ruleOperand.lngVisitID) && (FldAtt.lngSectionID == ruleOperand.lngSectionID))
                            {
                                if (ruleOperand.lngColumnID > 0 && (FldAtt.lngFieldID == ruleOperand.lngColumnID))
                                {
                                    blnFound = true;
                                    break;
                                }
                                else if (FldAtt.lngFieldID == ruleOperand.lngFieldID)
                                {
                                    blnFound = true;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            //Verify for MRE Columns separately.
                            if (FldAtt.lngSectionID == ruleOperand.lngSectionID)
                            {
                                if (ruleOperand.lngColumnID > 0 && (FldAtt.lngFieldID == ruleOperand.lngColumnID)) //ruleOperand.IsMRRule == false && 
                                {
                                    blnFound = true;
                                    break;
                                }
                                else if (FldAtt.lngFieldID == ruleOperand.lngFieldID)
                                {
                                    blnFound = true;
                                    break;
                                }
                            }
                        }
                    } // end of rule operands
                    if (blnFound == true) // if one of the field exits in the ruleoperand then exit the loop
                        break;
                } // end of changed Field list
                //if any one changed field doesn't exits in the rule then exclue the rule.
                if (blnFound == false)
                {
                    lstRules.RemoveAt(idx2);
                    idx2--;
                }
            } // end of rules loop
        }

        /* 
     --------------------------------------------------------------------------------------------------------------------------------
     Function Name : RemoveRules
     Description : Function to Remove rules of specific type from the list.
     Author : Tarlana Suresh Kumar
     Arguments : 
         *  lstRules[in/out] : Source list of rules to verify for the flag.
         *  ruleCombinationTy[in] - rule type to be removed.
     Returns : returns IDS_CTW_NEWQRY_CRF_LOCKED if CRF object is locked else returns CRFobject info.
     --------------------------------------------------------------------------------------------------------------------------------
     */
        internal void RemoveRules(ref List<RuleInfo> lstRules, RuleOperandsType ruleCombinationTy)
        { // completed all scenario testing with debugging.
            try
            {
                int iCnt = lstRules.Count;
                for (int idx = 0; idx < iCnt; idx++) // Don't use "foreach" here because "Collection was modified; enumeration operation may not execute" and it will throw exception of type 'System.InvalidOperationException'.
                {
                    if (ruleCombinationTy == lstRules[idx].ruleOCTy)
                    {
                        lstRules.RemoveAt(idx);
                        idx--;
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        /* 
   --------------------------------------------------------------------------------------------------------------------------------
   Function Name : MarkNonVisitRules
   Description : Function to Mark non-visit rules to exclude it from processing.
   Author : Tarlana Suresh Kumar
   Arguments : 
       *  lstRules[in/out] : Source list of rules to verify for the flag.
         *  plngVisitID[in] : Visit Identifier
   Returns : void.
   --------------------------------------------------------------------------------------------------------------------------------
   */
        static public void MarkNonVisitRules(ref List<RuleInfo> plstRules, long plngVisitID)
        {
           // if rule type is combinationType and one of ruleoperand's visit ID(All Visit IdsPresent) is matching the 'plngVisitID' then process that rule, 
           // else mark that rule as invalid to process(SectionSubmitted=false.
            foreach (RuleInfo rule in plstRules) // Don't use "foreach" here because "Collection was modified; enumeration operation may not execute" and it will throw exception of type 'System.InvalidOperationException'.
            {
                if (rule.ruleOCTy == RuleOperandsType.MixedOperands)
                {
                    bool lblnVisitOperandPresent = false;
                    foreach (RuleOperand ruleOperand in rule.lstRuleOperands)
                    {   // if any one of the visit rule operand matches with plngVisitID.
                        if (ruleOperand.blnVisitPresent == true && ruleOperand.lngVisitID == plngVisitID)
                        {
                            lblnVisitOperandPresent = true;
                            break;
                        }
                    }

                    if (lblnVisitOperandPresent == false)
                        rule.lstRuleOperands[0].IsSecSubmitted = false; //mark one operan as not submitted so that this rule will be excluded from processing.
                }
            }
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : MoveUnSubmittedRules
        Description : Function to move rules to destination rule list in case a rule with at least one un-submitted operand.
        Author : Tarlana Suresh Kumar
        Arguments :        
        lstRules[in/out] : Source list of rules to verify for the flag.
        lstRules[in/out] : Target list of rules to store the moved rules.
        blnMove[in]: Flag to tell either move and store the rule in destination rule list.
        Returns : none
        --------------------------------------------------------------------------------------------------------------------------------
        */
        // based on the flag it moves section level rules to dst rule list. if it is a visit level rule then it deletes
        public void MoveUnSubmittedRules(ref List<RuleInfo> lstRules1, ref List<RuleInfo> lstDstRules, bool blnMove)
        { // completed all scenario testing with debugging.
            for (int idx = 0; idx < lstRules1.Count; idx++) // Don't use "foreach" here because "Collection was modified; enumeration operation may not execute" and it will throw exception of type 'System.InvalidOperationException'.
            {
                bool lblnSubmitted = true;
                foreach (RuleOperand ruleOperand in lstRules1[idx].lstRuleOperands)
                {   // if any one of the operand section is not submitted then no need to process the rule.
                    if (ruleOperand.IsSecSubmitted == false)
                    {
                        lblnSubmitted = false;
                        break;
                    }
                }

                if (lblnSubmitted == false)
                {
                    blnMove = true;
                    if (blnMove)
                    {
                        bool IsSecLevelRule = false;
                        // check for section level RuleOperand
                        foreach (RuleOperand ro in lstRules1[idx].lstRuleOperands)
                        {
                            if (ro.blnVisitPresent == false)
                            {
                                IsSecLevelRule = true;
                                break;
                            }
                        }
                        if (IsSecLevelRule == true) // move section level rule because it is needed for next time evalution for commit query and change data without query
                            lstDstRules.Add(lstRules1[idx]); // Add to list to dst list
                    }

                    //WriteToFile(" *** Rule Removed(Start) *** =>", string.Format("RuleText=>{0}, ", lstRules1[idx].strRuleText));
                  //  foreach (RuleOperand ruleOperand in lstRules1[idx].lstRuleOperands)
                  //  {   // if any one of the operand section is not submitted then no need to process the rule.
                  //      //WriteToFile(" *** Rule Operands *** =>", string.Format("RuleOperand=>{0}, IsSecSubmitted=>{1}, FieldValue=>{2}, All Visit IdsPresent=>{3}, VisitID=>{4}, lngSectionID=>{5}, FieldID=>{6}, ColumnID=>{7}, HasFldVal=>{8}, FieldDataType=>{9}, ColDataType=>{10}, IsAllRows=>{11}, IsMRRule=>{12}, ColCodeList=>{13}", 
                  //          ruleOperand.strRuleOperand, ruleOperand.IsSecSubmitted, ruleOperand.strFieldValue, 
                   //         ruleOperand.blnVisit Present, ruleOperand.lngVisitID, ruleOperand.lngSectionID, ruleOperand.lngFieldID, ruleOperand.lngColumnID, 
                   //         ruleOperand.blnHasFldVal, ruleOperand.chrFieldDataType, ruleOperand.strColDataType,
                   //         ruleOperand.IsAllRows, ruleOperand.IsMRRule, ruleOperand.strColCodeList));
                   // }
                    //WriteToFile(" *** Rule Removed(End) *** =>", string.Format("RuleText=>{0}, ", lstRules1[idx].strRuleText));

                    lstRules1.RemoveAt(idx); // remove from the src list
                    idx--;
                }
            }
        }

        /* 
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : CopyRules
         Description : Function to copy list of rules from one list to other.
         Author : Tarlana Suresh Kumar
         Arguments :        
         lstRules[in/out] : Source list of rules.
         lstRules[in/out] : Target list of rules.
         Returns : none
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public void CopyRules(ref List<RuleInfo> lstRulesSrc, ref List<RuleInfo> lstRulesDst)
        {
            while (lstRulesSrc.Count > 0)// Don't use "foreach" here because "Collection was modified; enumeration operation may not execute" and it will throw exception of type 'System.InvalidOperationException'.
            {
                lstRulesDst.Add(lstRulesSrc[0]);// Add to list to dst list
                lstRulesSrc.RemoveAt(0); // remove from the src list
            }
        }
    } // end of Rules class
}
