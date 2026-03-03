/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Edit Checks
File Name : ProcessRule.cs
Type : Enum
Description : Contains methods for processing rules.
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
using Acceliant.ExpressionEvalutor;
using System.Reflection; // for registering component
using Microsoft.Win32; // for registry related calls
using System.Runtime.InteropServices;
//using System.IO;
using Acceliant.CoreLibrary;

namespace Acceliant.EditChecks
{    
    public struct CRFObjectInfo
    {
        public long lngCRFObjectID;
        public long lngVisitID;
        public long lngSectionID;
        public long lngVersionID;
        public char chrSiteType;
        public char chrPendStaus;
        public string strTrialName;
    };

    public struct RuleOperandMRRows
    {
        public bool blnIsMissingFld;
        public long lngRowID;
        public long lngPageNum;
        public string strMRFieldValue;
    }

    public enum RuleOperandsType
    {
        None = 0,
        AllVisitIdsPresent = 1, // V1.S1.F1 == null || V2.S2.F2==null - all rule operands have valid visit id.
        AllVisitIdsNotPresent = 2, // S1.F1 == null || S2.F2==null - all rule operands does not have visit id.
        MixedOperands = 3 // V1.S1.F1 == null || S2.F2==null - combination.
    }

    public class RuleOperand
    {
        public RuleOperand()
        {
            IsMRRule = false;
            IsSecSubmitted = false;
            blnVisitPresent = true;
            blnHasFldVal = false;
            blnIsMissingFld = false;
        }
        public long lngVisitID;
        public long lngSectionID;
        public long lngFieldID;
        public long lngMRFieldID;
        public bool blnIsMissingFld;
        public long lngColumnID;
        public string strColDataType;
        public string strColCodeList;
        public bool IsSecSubmitted;
        public string strRuleOperand;
        public string chrFieldDataType;
        public string strFieldValue;
        public bool IsMRRule;
        public bool IsAllRows;
        public bool blnVisitPresent;
        public bool blnHasFldVal;
       
        public List<RuleOperandMRRows> lstMRRows = new List<RuleOperandMRRows>();
    };

    public class RuleInfo
    {
        public RuleInfo()
        {
            ruleOCTy = RuleOperandsType.None;
            lngTotalMRRowCnt = 0;
        }

        public long lngRuleID;
        public string strRuleText;
        public string strRuleDesc;
        public byte bytNoQuery;
        public long lngTotalMRRowCnt;
        public int intCurRowIdx;
        public Dictionary<int, bool> dicMRRowRuleResult = new Dictionary<int, bool>();
        public List<RuleOperand> lstRuleOperands = new List<RuleOperand>();
        public RuleOperandsType ruleOCTy;
    };

	/// <summary>
	/// Explicit  interface for methods
	/// Added by Anand.D
	/// </summary>
    [Guid("5A390F66-08E3-5A73-87AA-F564147CA627")]
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    public interface IProcessRule
    {
        long ProcessRuleForSREMRE(long plngCRFObjectID, long plngVisitID, long plngSectionID, string pstrTrialName, string pstrChangedFieldIDs, long plngFlag, long plngPrevQueryID);
    }

    //public class ProcessRule
    [GuidAttribute("73E3315A-AD95-5FFB-BF5C-FA3273A7DE9E")]
    [ProgId("Acceliant.EditChecks")]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    //public class ProcessRule
    public class ProcessRule : IProcessRule
    {
        const int IDS_CTW_NEWQRY_CRF_LOCKED = -2041;

        const int SUBMIT_SECTION = 0;
        const int CHANGE_DATA_WITHOUT_QUERY = 1;
        const int COMMIT_QUERY = 2;
        const int DONOTRUNRULES = 3;
        const int RUNALLRULES = 4;
        const int OPENQUERIES = 6;
        const int ONGOINGVISIT = 8;

        [ComRegisterFunction()]
        public static void RegisterClass(string key)
        {
            // Strip off HKEY_CLASSES_ROOT\ from the passed key as I don't need it
            StringBuilder sb = new StringBuilder(key);
            sb.Replace(@"HKEY_CLASSES_ROOT\", "");

            // Open the CLSID\{guid} key for write access
            RegistryKey k = Registry.ClassesRoot.OpenSubKey(sb.ToString(), true);

            // And create	the	'Control' key -	this allows	it to show up in
            // the ActiveX control container
            RegistryKey ctrl = k.CreateSubKey("Control");
            ctrl.Close();

            // Next create the CodeBase entry	- needed if	not	string named and GACced.
            RegistryKey inprocServer32 = k.OpenSubKey("InprocServer32", true);
            inprocServer32.SetValue("CodeBase", Assembly.GetExecutingAssembly().CodeBase);
            inprocServer32.Close();

            // Finally close the main	key
            k.Close();
        }

        ///	<summary>
        ///	Called to unregister the control
        ///	</summary>
        ///	<param name="key">Tke registry key</param>
        [ComUnregisterFunction()]
        public static void UnregisterClass(string key)
        {
            StringBuilder sb = new StringBuilder(key);
            sb.Replace(@"HKEY_CLASSES_ROOT\", "");

            // Open	HKCR\CLSID\{guid} for write	access
            RegistryKey k = Registry.ClassesRoot.OpenSubKey(sb.ToString(), true);

            // Delete the 'Control'	key, but don't throw an	exception if it	does not exist
            k.DeleteSubKey("Control", false);

            // Next	open up	InprocServer32
            RegistryKey inprocServer32 = k.OpenSubKey("InprocServer32", true);

            // And delete the CodeBase key,	again not throwing if missing
            k.DeleteSubKey("CodeBase", false);

            // Finally close the main key
            k.Close();
        }

//    #pragma warning disable 169 
        // Public members
        public ProcessRule() { }
        ~ProcessRule() { }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DoNotRunClosedOrResolvedRules
        Description : Function to check and set exclude rule flag if any closed and resolved queries are presend for the rule.
        Author : Tarlana Suresh Kumar
        Arguments : 
        lstRules [in/out] - Rule to check the flag. If closed or resolved queries are there then it sets the flag to exclue the rule for process.
        pobjDBHelper[in] - Database helper object.
        plngCRFObjectID[in] = CRF object ID.
        Returns : None.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private long DoNotRunClosedOrResolvedRules(ref List<RuleInfo> lstRules, ref DBHelper pobjDBHelper, long plngCRFObjectID, ref Query pobjModify)
        {
            Dictionary<string, int> dic = new Dictionary<string, int>();
            foreach (RuleInfo  objRule in lstRules)
            {
                dic.Clear();
                foreach (RuleOperand ruleOperand in objRule.lstRuleOperands)
                {
                    int lintNotToRerunRuleFlag = -1;
                    string strKey = string.Format("{0}_{1}_{2}_{3}", plngCRFObjectID, objRule.lngRuleID, ruleOperand.lngVisitID, ruleOperand.blnVisitPresent);
                    if (dic.ContainsKey(strKey) == false)
                    {
                        pobjModify.NotToRunRule(ref pobjDBHelper, plngCRFObjectID, objRule.lngRuleID, ruleOperand.lngVisitID, ruleOperand.blnVisitPresent, ref lintNotToRerunRuleFlag);
                        if (lintNotToRerunRuleFlag != 0)
                        {
                            ruleOperand.IsSecSubmitted = false; // exclude the rules that are resolved or closed(Auto,force).
                            break;
                        }
                        dic[strKey] = lintNotToRerunRuleFlag;
                    }
                }
            }
            return 0;
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ExecuteRules
        Description : Function execute rules and set the result.
        Author : Tarlana Suresh Kumar
        Arguments : 
        lstRuless [in/out] - List of Rule to execute. Result(true/false) will be stored in dicMRRowRuleResult member.
        Returns : None.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        static private void ExecuteRules(ref List<RuleInfo> lstRules)
        {
            string strRuleText;
            long llngRowCnt = 1;
            bool bMissingFld = false;
            foreach (RuleInfo  objRule in lstRules)
            {
                strRuleText = objRule.strRuleText;
                object[,] lobjVariableInfo = new object[3, objRule.lstRuleOperands.Count]; //idx0-name,idx1-val,idx2-type
                llngRowCnt = Math.Max(1, objRule.lngTotalMRRowCnt);
                int lintRowID = 0;
                for (int cn = 1; cn <= llngRowCnt; cn++)
                {
                    lintRowID = cn - 1;
                    int row3 = 0;
                    // papulate the operands in object array
                    bool lblFoundAllOperandVals = true;
                    bMissingFld = false;
                    foreach (RuleOperand ruleOperand in objRule.lstRuleOperands)
                    {
                        if (ruleOperand.IsMRRule)
                        {
                            if(cn <= ruleOperand.lstMRRows.Count)
                            {
                                lintRowID = (int)ruleOperand.lstMRRows[cn - 1].lngRowID;
                                lobjVariableInfo[1, row3] = ruleOperand.lstMRRows[cn - 1].strMRFieldValue;
                                if(ruleOperand.lstMRRows[cn - 1].blnIsMissingFld)
                                {
                                    bMissingFld = true;
                                    lobjVariableInfo[2, row3] = "M";
                                }
                                else
                                    lobjVariableInfo[2, row3] = ruleOperand.chrFieldDataType;
                            }
                            else
                            {
                                lblFoundAllOperandVals = false;
                                break;
                            }
                        }
                        else
                        {
                            if (cn == 1) // optimization code to eliminate boxing and unboxing
                            {
                                lobjVariableInfo[1, row3] = ruleOperand.strFieldValue;

                                if (ruleOperand.blnIsMissingFld)
                                {
                                    bMissingFld = true;
                                    lobjVariableInfo[2, row3] = "M";
                                }
                                else
                                    lobjVariableInfo[2, row3] = ruleOperand.chrFieldDataType;
                            }
                        }
                        if (cn == 1) // optimization code to eliminate boxing and unboxing
                        {
                            lobjVariableInfo[0, row3] = ruleOperand.strRuleOperand;
                            //lobjVariableInfo[2, row3] = ruleOperand.chrFieldDataType;
                        }
                        row3++;
                    }

                    if (lblFoundAllOperandVals == true)
                    {
                        // Execute the rule
                        CRuleInterpreter objExe = new CRuleInterpreter();
                        string strErrorText;
                        int intErrorCode;
                        objExe.ExecuteRule(strRuleText, (object)lobjVariableInfo, out intErrorCode, out strErrorText);
                        // store the rule result for raising query
                        if (intErrorCode < 0)
                        {
                            // Error - Log the rule text here.
                        }
                        if (bMissingFld)
                            objRule.dicMRRowRuleResult[lintRowID] = false;
                        else
                        objRule.dicMRRowRuleResult[lintRowID] = (strErrorText.ToUpper() == "TRUE");
                    }
                    else
                    {
                        if (cn <= objRule.dicMRRowRuleResult.Count)
                            objRule.dicMRRowRuleResult[lintRowID] = false;
                    }
                } //  end of for - llngRowCnt
            } // end of for - lstRules
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCRFObjectInfo
        Description : Function to get CRF object detais.
        Author : Tarlana Suresh Kumar
        Arguments : 
        pobjDBHelper[in] - Database helper object.
        plngCRFObjectID[in] = CRF object ID.
        Returns : returns IDS_CTW_NEWQRY_CRF_LOCKED if CRF object is locked else returns CRFobject info.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        static private long GetCRFObjectInfo(ref DBHelper pobjDBHelper, ref CRFObjectInfo pobjCrfObjInfo)
        {
            string strSql = string.Empty;
            try
            {
                strSql = string.Format("SELECT c.CURRVERSIONID, s.SITETYPE, q.ISCHECKED FROM CRFDATA c, SITE s , QUERYWORKFLOW q WHERE c.CRFOBJECTID = {0} AND c.LOCKSTATUS != 'T' and c.SITEID = s.SITEID and (q.TRIALTYPE=s.SiteTYPE and STATUSNAME = 'PENDING')", pobjCrfObjInfo.lngCRFObjectID);
                using(IDataReader drCRFInfo = pobjDBHelper.ExecuteDataReader(strSql, pobjDBHelper.GetConnObject()))
                {
                    int lintRecCnt = 0;
                    while (drCRFInfo.Read())
                    {
                        pobjCrfObjInfo.lngVersionID = Convert.ToInt32(drCRFInfo[0]);
                        pobjCrfObjInfo.chrSiteType = Convert.ToChar(drCRFInfo[1]);
                        pobjCrfObjInfo.chrPendStaus = Convert.ToChar(drCRFInfo[2]);
                        lintRecCnt++;
                    }
                    drCRFInfo.Close();

                    if (lintRecCnt == 1)
                        return 0;

                    if (lintRecCnt > 1)
                    {
                        LogHandler.AccLogHandler.LogMessage(pobjCrfObjInfo.strTrialName, "Error in GetCRFObjectInfo():" + "Row count should be always one." + pobjCrfObjInfo.lngCRFObjectID.ToString());
                        //return lintRecCnt; //000 need to discuss with Prob because newdb70 has more than 1 row 
                        return 0;
                    }
                    return IDS_CTW_NEWQRY_CRF_LOCKED;
                }
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(pobjCrfObjInfo.strTrialName, e);
                return -1; // Unable to get subject status
            }
            //return IDS_CTW_NEWQRY_CRF_LOCKED;
        }

        /* 
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : ProcessRuleForSREMRE
          Description : Function to Prcess Rules for the specified section or fields.
          Author : Tarlana Suresh Kumar
          Arguments : 
          pobjDBHelper[in] - Database helper object.
         * plngCRFObjectID[in] = CRF object ID.
         * plngVisitID[in] : Visit ID.
         * plngSectionID[in]: Subject ID.
         * pstrTrialName[in] : Trial Name.
         * pstrChangedFieldIDs[in] : Comma separated changed Fields list.
         * plngFlag[in] : Flag specifying  SUBMIT_SECTION, CHANGE_DATA_WITHOUT_QUERY, COMMIT_QUERY etc scenarios.
         * plngPrevQueryID[in] : Previous Query ID.
          Returns : returns 0 on success otherwise -1.
          --------------------------------------------------------------------------------------------------------------------------------
          */
        public long ProcessRuleForSREMRE(long plngCRFObjectID, long plngVisitID, long plngSectionID, string pstrTrialName, string pstrChangedFieldIDs, long plngFlag, long plngPrevQueryID)
        {
            Dictionary<SectionInfo, bool> dicSubmittedSections = new Dictionary<SectionInfo, bool>();
            //DBRuleLog objRuleLog = new DBRuleLog(dconCon);
            IDbTransaction dtrTranRules = null;
            List<long> lstDistinctVisitIDs = new List<long>();
            // List of rules.
            List<RuleInfo> lstRules = new List<RuleInfo>();
            List<RuleInfo> lstExcludedRules = new List<RuleInfo>();
            Rule lobjRule = new Rule(pstrTrialName);

            CRFObjectInfo lobjCrfObjInfo = new CRFObjectInfo();
            lobjCrfObjInfo.lngCRFObjectID = plngCRFObjectID;
            lobjCrfObjInfo.lngVisitID = plngVisitID;
            lobjCrfObjInfo.lngSectionID = plngSectionID;
            lobjCrfObjInfo.strTrialName = pstrTrialName;

            //WriteToFile("ProcessRuleForSREMRE =>1 Parameters => ", string.Format("CRFObjID-{0},VisID-{1},SecID-{2},ChangedFldID-{3},Flag-{4},PrevQueryID-{5}",plngCRFObjectID, plngVisitID, plngSectionID, pstrChangedFieldIDs, plngFlag, plngPrevQueryID));
            try
            {
                DBHelper lobjDBHelper = new DBHelper(pstrTrialName);

                long lngRetVal = GetCRFObjectInfo(ref lobjDBHelper, ref lobjCrfObjInfo);
                //WriteToFile("ProcessRuleForSREMRE =>2", pstrChangedFieldIDs);
                // <CheckCRFLockStatus>
                //lngRetVal = CheckCRFLockStatus(plngCRFObjectID, ref lobjDBHelper);
                if (IDS_CTW_NEWQRY_CRF_LOCKED == lngRetVal)
                    return 0;

                if (lngRetVal != 0) // Unable to get subject status - some other error
                    return -1;// so that it will be posted to error queue.
                // </CheckCRFLockStatus>

                //<Get ALL Rules>
                //WriteToFile("ProcessRuleForSREMRE =>3", pstrChangedFieldIDs);
                if (lobjRule.GetAllRules(ref lobjDBHelper, lobjCrfObjInfo.lngVersionID, plngVisitID, plngSectionID, pstrChangedFieldIDs, plngFlag, ref lstRules) != 0)
                    return -1;
                //WriteToFile("ProcessRuleForSREMRE =>4", pstrChangedFieldIDs);
                if (lstRules.Count < 1) // No rules for this section
                    return 0;
                //</Get All Rules>
                //WriteToFile("ProcessRuleForSREMRE =>5", pstrChangedFieldIDs);
                List<FieldAttributes> lstFieldAttributes = new List<FieldAttributes>();
                if ((plngFlag == CHANGE_DATA_WITHOUT_QUERY) || (plngFlag == COMMIT_QUERY))
                {
                    lobjRule.GetChangedFieldRules(pstrChangedFieldIDs, ref lstRules, ref lstFieldAttributes);
                    //WriteToFile("ProcessRuleForSREMRE => RulesCnt0", lstRules.Count);
                    // Get the distinct visit ids
                    foreach (FieldAttributes FldAtt in lstFieldAttributes)
                    {
                        if (lstDistinctVisitIDs.Contains(FldAtt.lngVisitID) == false)
                            lstDistinctVisitIDs.Add(FldAtt.lngVisitID);
                    }
                }

                if (lstDistinctVisitIDs.Count < 1) // for all other scenarios and invalide parameter values for CHANGE_DATA_WITHOUT_QUERY and COMMIT_QUERY flags
                    lstDistinctVisitIDs.Add(plngVisitID);

                // V.S.F only rules - Single Pass
                // S.F only fules - Single Pass
                // V.S.F and S.F rules - All Visit Pass
                // Remove single pass rule after first visit id process
                // if VisitID == ruleoperand.VisitID - Process the rule for all visits

                 // unlock and unfreeze

                //SELECT VISITID FROM [cttrial_AccSupport1].[dbo].[ALLVISITLIST] where visitid<>99
                Dictionary<long, long> ldicVisitIDFlags = new Dictionary<long, long>(); // Key:VisitID, Value:OriginalVisit(1) - 0(Appended Visit)
                foreach (long lViId in lstDistinctVisitIDs)
                    ldicVisitIDFlags.Add(lViId, 1);

                Field.GetAllVisitIDs(pstrTrialName, ref lobjDBHelper, ref ldicVisitIDFlags, 0);

                int lintDisViCnt = ldicVisitIDFlags.Count;//counter to tract last iteration to release memory
                //WriteToFile("ProcessRuleForSREMRE =>lintDisViCnt", lintDisViCnt);
                int iCnt2 = 0;
                long llngVisitID = 0;


                DBHelper lobjDBHelperTran = new DBHelper(pstrTrialName);
                IDbConnection dconUpdate = null;
                dconUpdate = lobjDBHelperTran.GetConnObject();
                //dtrTranRules = lobjDBHelperTran.BeginTransaction();
                Query objModify = new Query(plngFlag, pstrTrialName, lobjDBHelperTran, dtrTranRules);

                foreach (var v in ldicVisitIDFlags)
                {
                    lintDisViCnt--;
                    llngVisitID = v.Key;

                    lobjRule.CopyRules(ref lstExcludedRules, ref lstRules); //Copy rules that are not processed previously

                    //Move all visit only operand rules - exclude from the processed list
                    if (iCnt2 == 1)// Remove rules - all rules that have valid visit ids in all. These rules needs to be executed only once.
                        lobjRule.RemoveRules(ref lstRules, RuleOperandsType.AllVisitIdsPresent);
                    
                    if (v.Value == 0) //if it is a appended visit id - then remove missingVisit rules i.e. all rule operand doesn't have visit id.
                        lobjRule.RemoveRules(ref lstRules, RuleOperandsType.AllVisitIdsNotPresent);

                    iCnt2++;

                    //WriteToFile("ProcessRuleForSREMRE => RulesCnt1", lstRules.Count);
                    //<Validatation>
                    // Step 1 - Papulate missing visit ids, and initailizes the fields to default values.
                    lobjRule.SetDefaulValues(llngVisitID, ref lstRules);
                    //WriteToFile("ProcessRuleForSREMRE => RulesCnt2", lstRules.Count);

                    // Step 2 - Verify all the operand's section are submitted or not.
    lobjRule.GetSectionSubmittedStatus(ref lobjDBHelper, plngCRFObjectID, ref lstRules, ref dicSubmittedSections);
                    //WriteToFile("ProcessRuleForSREMRE => RulesCnt3", lstRules.Count);

                    // Mark all rules that 
                    // if rule type is combinationType and one of ruleoperand's visit ID(All VisitIds Present) is matching the 'llngVisitID' then process that rule, 
                    // else mark the rule as invalide to process(SectionSubmitted=false.
                    if (v.Value==0) //if it is a appended visit id
                        Rule.MarkNonVisitRules(ref lstRules, plngVisitID);

                    // Step 2.1 - Remove RuleIDS
                    lobjRule.MoveUnSubmittedRules(ref lstRules, ref lstExcludedRules, ldicVisitIDFlags.Count > 1);
                    //WriteToFile("ProcessRuleForSREMRE => RulesCnt4", lstRules.Count);
                    if (lstRules.Count < 1)
                    {
                        //WriteToFile("ProcessRuleForSREMRE =>R1", pstrChangedFieldIDs);
                        //return 0; //no rules to process 000
                        continue;
                    }

                    // Step 3 - Exclude Closed and Resolved rules.
                    if (plngFlag == DONOTRUNRULES) //Do not run rules that are closed or resolved without a changed value
                    {
    DoNotRunClosedOrResolvedRules(ref lstRules, ref lobjDBHelper, plngCRFObjectID, ref objModify);
                        //WriteToFile("ProcessRuleForSREMRE => RulesCnt4.1", lstRules.Count);
                        // Step 3.1 - Remove Excluded Rules
                 /*       lobjRule.RemoveUnSubmittedRules(ref lstRules);
                        //WriteToFile("ProcessRuleForSREMRE => RulesCnt4.2", lstRules.Count);
                        if (lstRules.Count < 1)
                        {
                            //WriteToFile("ProcessRuleForSREMRE =>R2", pstrChangedFieldIDs);
                            return 0; //no rules to process
                        } */
                        lobjRule.MoveUnSubmittedRules(ref lstRules, ref lstExcludedRules, ldicVisitIDFlags.Count > 1);
                        //WriteToFile("ProcessRuleForSREMRE => RulesCnt4", lstRules.Count);
                        if (lstRules.Count < 1)
                        {
                            //WriteToFile("ProcessRuleForSREMRE =>R1", pstrChangedFieldIDs);
                            //return 0; //no rules to process 000
                            continue;
                        }
                    }

                    // Step 4 - Get Field Values for SRE and MRE.
    Field.GetFieldValues(pstrTrialName, ref lobjDBHelper, plngCRFObjectID, ref lstRules);

                    // Step 4.1 - Exclude Partial date field operand rules and Missing field operand rules.
                    lobjRule.MoveUnSubmittedRules(ref lstRules, ref lstExcludedRules, ldicVisitIDFlags.Count > 1);
                    //WriteToFile("ProcessRuleForSREMRE => RulesCnt5", lstRules.Count);
                    if (lstRules.Count < 1)
                    {
                        //WriteToFile("ProcessRuleForSREMRE =>R3", pstrChangedFieldIDs);
                        //return 0; //no rules to process
                        continue;
                    }

                    // Release memory for Dictionary so that other operations will be performed without any side effects.
                    if (lintDisViCnt == 0) // last visit so clear the memory. Performance fix.
                    {
                        dicSubmittedSections.Clear();                        
                        lstExcludedRules.Clear();
                    }

                    // build the object array by filled value conversion and call mf_bExecuteRule
                    //WriteToFile("ProcessRuleForSREMRE =>6", pstrChangedFieldIDs);
                    ExecuteRules(ref lstRules);
                    //WriteToFile("ProcessRuleForSREMRE =>7", lstRules.Count);

                    //if(plngFlag == SUBMIT_SECTION    ||  plngFlag  == RUNALLRULES || plngFlag == OPENQUERIES || plngFlag == ONGOINGVISIT)   //OnGoingVisit Added
                    foreach (RuleInfo objRule in lstRules) //for (int row = 0; row < dtRules.Rows.Count; row++) //foreach(DataRow r in dtRules.Rows)
                    {
                        //Remove unmodified Rows.
                        if (plngFlag == COMMIT_QUERY)
                        {
                            List<int> lstRemoveRows = null;
                            foreach (FieldAttributes FldAtt in lstFieldAttributes)
                            {
                                if (FldAtt.lngRowID2 >= 0)
                                {
                                    if (lstRemoveRows == null)
                                    {
                                        lstRemoveRows = new List<int>();
                                        foreach (var tmp in objRule.dicMRRowRuleResult)
                                            lstRemoveRows.Add(tmp.Key);
                                    }
                                    lstRemoveRows.Remove((int)FldAtt.lngRowID2); // exclude the row modified
                                }
                            }

                            if (lstRemoveRows != null)
                            {
                                foreach (int iKey in lstRemoveRows)
                                    objRule.dicMRRowRuleResult.Remove(iKey);
                            }
                        }

                        //for (int idx = 0; idx < objRule.dicMRRowRuleResult.Count; idx++)
                        foreach(var a in objRule.dicMRRowRuleResult)
                        {
                            int pintHasChangeStatus = 1;
                            int intRuldResult = 0; // default value
                            objRule.intCurRowIdx = a.Key;
                            if (a.Value == true) //if (objRule.blnRuleResult == true)
                                intRuldResult = 1;

    if (plngFlag == COMMIT_QUERY)
        objModify.HandleUnResolvedQuery(ref lobjDBHelper, plngCRFObjectID, objRule.lngRuleID, pstrChangedFieldIDs, intRuldResult, ref pintHasChangeStatus);


    bool blnManClosedQuExists = false;
    if (plngFlag == SUBMIT_SECTION)
        Query.GetManuallyClosedQueries(pstrTrialName, ref lobjDBHelper, objRule, plngCRFObjectID, objRule.lngRuleID, ref blnManClosedQuExists);

    if (blnManClosedQuExists == true)
        intRuldResult = 0;

                            if (pintHasChangeStatus == 1 && intRuldResult == 1)
                            {
    string pstrStatus = ""; // out parameter.
    objModify.CreateAQEditCheck(ref lobjDBHelper, objRule, ref lobjCrfObjInfo, plngPrevQueryID, ref pstrStatus);
                            }
                        } // end of for loop - MR Rows
                    } // end of for loop - Rules
                } // end of for loop -visitID

                if (dtrTranRules != null)
                    dtrTranRules.Commit();
            }
            catch (Exception ex)
            {
                if (dtrTranRules != null)
                    dtrTranRules.Rollback();
                //LogHandler.AccLogHandler.LogException(pstrTrialName, e);
                //WriteToFile("Exception - ProcessRuleForSREMRE =>", e.Message);
                return -1;
            }
            return 0;
        } //end of ProcessRuleForSREMRE function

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
    } // end of EditChecks class
}

