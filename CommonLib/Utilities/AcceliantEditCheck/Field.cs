/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Edit Checks
File Name : Field.cs
Type : Enum
Description : Contains methods for accessing and parsing field information.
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
// using System.IO;

namespace Acceliant.EditChecks
{
    class Field : AcceliantConsts
    {
        public Field() { }
        ~Field() { }


        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFieldInfo
        Description : Function to get field info.
        Author : Tarlana Suresh Kumar
        Arguments : 
        pobjDBHelper[in] - Database helper object.
        plngSectionID[in]: Subject ID.
        plngFieldID[in]: Field ID.
        plngCRFObjectID[in] = CRF object ID.
        pstrFieldName[out]: Field Name.
        pstrFieldLable[out]: Field Lable
        pstrFieldCodeList[out]: Code List.
        Returns : None.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        static public void GetFieldInfo(string pstrTrialName, ref DBHelper pobjDBHelper, long plngVersionID, long plngSectionID, long plngFieldID, ref string pstrFieldName, ref string pstrFieldLable, ref string pstrFieldCodeList)
        {
            string lstrSQL = string.Format("select FIELDNAME,FIELDLABEL,CODELIST from allfieldlist where SECTIONID={0} and FIELDID={1} and VERSIONID={2}", plngSectionID, plngFieldID,plngVersionID);
            try
            {
                using (IDataReader drFldInfo = pobjDBHelper.ExecuteDataReader(lstrSQL, pobjDBHelper.GetConnObject()))
                {
                    while (drFldInfo.Read()) //if (drFldInfo.HasRows)
                    {
                        pstrFieldName = (drFldInfo[0] == DBNull.Value ? "" : Convert.ToString(drFldInfo[0]));
                        pstrFieldLable = (drFldInfo[1] == DBNull.Value ? "" : Convert.ToString(drFldInfo[1]));
                        pstrFieldCodeList = (drFldInfo[2] == DBNull.Value ? "" : Convert.ToString(drFldInfo[2]));
                    }
                    drFldInfo.Close();
                }
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(pstrTrialName, e);
            }
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFieldAttributesList
        Description : Function to parse comma separated fields list.
        Author : Tarlana Suresh Kumar
        Arguments : 
        pstrChangedFieldIDs[in] : Comma separated changed Fields list.
        lstFieldAttributes[out]: List of FieldAttributes.
        Returns : None.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        static public void GetFieldAttributesList(string pstrTrialName, string pstrChangedFieldIDs, ref List<FieldAttributes> lstFieldAttributes)
        {
            try
            {
                FieldAttributes l_FieldAttributes = new FieldAttributes();
                // To change "Commas" to "Dots"
                string[] strFlds = pstrChangedFieldIDs.Split(',');
                foreach (string strFldDtls in strFlds)
                {
                    string str1 = strFldDtls.Trim();
                    if (str1.Length > 0)
                    {
                        string[] strVisitSectionFiledIDs = str1.Split('.');
                        int iCnt = 1;
                        l_FieldAttributes.lngRowID2 = -1;
                        foreach (string strIDs in strVisitSectionFiledIDs)
                        {
                            if (strIDs.Trim().Length > 0)
                            {
                                long llngVal = Convert.ToInt32(strIDs.Trim());
                                switch (iCnt)
                                {
                                    case 1:
                                        l_FieldAttributes.lngVisitID = llngVal;
                                        break;
                                    case 2:
                                        l_FieldAttributes.lngSectionID = llngVal;
                                        break;
                                    case 3:
                                        l_FieldAttributes.lngFieldID = llngVal;
                                        break;
                                    case 4:
                                        l_FieldAttributes.lngRowID2 = llngVal;
                                        break;
                                }
                                iCnt++;
                            }
                        } // end of for loop

                        if (iCnt == 4 || iCnt == 5)
                        {
                            if (lstFieldAttributes.Contains(l_FieldAttributes) == false)
                                lstFieldAttributes.Add(l_FieldAttributes);
                        }
                        else
                        {
                            LogHandler.AccLogHandler.LogMessage(pstrTrialName, "Invalide Changed Fields" + pstrChangedFieldIDs);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(pstrTrialName, e);
            }
        }

        static int GetCodeValue(string pstrTrialName, ref DBHelper pobjDBHelper, string pstrCodeName, string pstrCodeListName)
        {
            StringBuilder l_bstrCodeListSQL = new StringBuilder();
            l_bstrCodeListSQL.AppendFormat("SELECT  DISTINCT CODEVALUE FROM  CODELISTS  where CODENAME ='{0}' and CODELISTNAME='{1}'", pstrCodeName, pstrCodeListName);
            object objVal = null;
            try
            {
                objVal = pobjDBHelper.ExecuteScalar(l_bstrCodeListSQL.ToString());
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(pstrTrialName, e);
                throw;
            }

            if (objVal != null)
            {
                int iRetVal;
                if (int.TryParse(objVal.ToString(), out iRetVal) == true)
                    return iRetVal;
            }
            return -1;
        }

        static public bool GetMissingFieldString(string pstrMissingVal, out string pstrOutVal)
        {
            pstrOutVal = "";
            pstrMissingVal = pstrMissingVal.ToUpper();
            if (pstrMissingVal == "UNK")
                pstrOutVal = "--2";
            else if (pstrMissingVal == "NA")
                pstrOutVal = "--3";
            else if (pstrMissingVal == "ND")
                pstrOutVal = "--4";
            else if (pstrMissingVal == "OTH")
                pstrOutVal = "--5";
            else
                return false;

            return true;
        }

        static public void GetMisingFieldsDtls(string pstrTrialName, ref DBHelper pobjDBHelper, long plngCRFObjID, out Dictionary<string, string> dicMissingFiled)
        {
            dicMissingFiled = new Dictionary<string, string>();
            string strSQL = string.Format("select (RTRIM(VISITID) + '.' + RTRIM(SECTIONID) + '.' + RTRIM(FIELDID) + '.' + RTRIM(ROW_ID)) as DicKey, MISSINGVALUE from CRFMISSINGFIELDS WHERE CRFOBJECTID = {0}", plngCRFObjID);
            string lstrDicVal = string.Empty;
            string lstrMissingFldVal = string.Empty;
            using (DataTable dtMreFldVal = pobjDBHelper.FillDataTable(strSQL))
            {
                if (dtMreFldVal != null && dtMreFldVal.Rows != null)
                {
                    foreach (DataRow r in dtMreFldVal.Rows)
                    {
                        if (r[1] != DBNull.Value)
                        {
                            lstrDicVal = Convert.ToString(r[1]);
                            if (GetMissingFieldString(lstrDicVal, out lstrMissingFldVal))
                            {
                                if (lstrMissingFldVal.Length > 0)
                                {
                                    if (DBNull.Value != r[0])
                                        dicMissingFiled[Convert.ToString(r[0])] = lstrDicVal;
                                }
                            }
                        }
                    }
                }
            }
        }

        static public void GetAllVisitIDs(string pstrTrialName, ref DBHelper pobjDBHelper, ref Dictionary<long, long> pdicVisitIDFlags, long plngFlag)
        {
            string strSQL = string.Format("SELECT VISITID FROM ALLVISITLIST where visitid<>99");
            try
            {
                long lngVisitID = 0;
                long lngKeyVal = 0;
                using (IDataReader drFldInfo = pobjDBHelper.ExecuteDataReader(strSQL, pobjDBHelper.GetConnObject()))
                {
                    while (drFldInfo.Read()) //if (drFldInfo.HasRows)
                    {
                        if(drFldInfo[0] != DBNull.Value)
                        {
                            lngVisitID = Convert.ToInt64(drFldInfo[0]);
                            if (pdicVisitIDFlags.TryGetValue(lngVisitID, out lngKeyVal)==false)
                                pdicVisitIDFlags.Add(lngVisitID, plngFlag);
                        }
                    }
                    drFldInfo.Close();
                }
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(pstrTrialName, e);
            }
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFieldValues
        Description : Function to get the field value.
        Author : Tarlana Suresh Kumar
        Arguments : 
        pobjDBHelper[in] - Database helper object.
        plngCRFObjectID[in] = CRF object ID.
        lstRules [in/out] - List of Rule and its operands list. Feaches the field value for all rule operands.
        Returns : None.
        --------------------------------------------------------------------------------------------------------------------------------
        */
        static public void GetFieldValues(string pstrTrialName, ref DBHelper pobjDBHelper, long plngCRFObjID, ref List<RuleInfo> lstRules)
        {
            Dictionary<string, string> dicSREFldVal = new Dictionary<string, string>(); // to fetch field values only once from the database for SRE field.
            string strVisitName, strSectionName, strFieldName, strRowLabel, strColLabel;
            Dictionary<string, string> dicMissingFiled = null;
            GetMisingFieldsDtls(pstrTrialName, ref pobjDBHelper, plngCRFObjID, out dicMissingFiled);
            foreach (RuleInfo  objRule in lstRules)
            {
                    foreach (RuleOperand ruleOperand in objRule.lstRuleOperands)
                    {
                        if (ruleOperand.blnHasFldVal == true && ruleOperand.blnVisitPresent == true)
                            continue;

                        try
                        {
                        if (GetVisitSectionFieldNames(pstrTrialName, ruleOperand.strRuleOperand, out strVisitName, out strSectionName, out strFieldName, out strColLabel, out strRowLabel) == false)
                        {
                            //WriteToFile(" *** Failed to Get GetVisitSectionFieldNames *** =>", objRule.strRuleText);
                            LogHandler.AccLogHandler.LogMessage(pstrTrialName, ruleOperand.strRuleOperand);
                            ruleOperand.IsSecSubmitted = false;
                            break;
                        }

                        if (strVisitName.Length < 1) // Reviewed
                            ruleOperand.blnVisitPresent = false;

                        if (strRowLabel.Length < 1) // SRE Rules
                        {
                            string strKeySREFldVal = string.Format("{0}_{1}_{2}", ruleOperand.lngVisitID, ruleOperand.lngSectionID, ruleOperand.lngFieldID);
                            if (dicSREFldVal.TryGetValue(strKeySREFldVal, out ruleOperand.strFieldValue) == false)// check whether the field value already retrived.
                            {
                                ruleOperand.blnIsMissingFld = false;
                                ruleOperand.strFieldValue = string.Empty;
                                string strSQL = string.Format(@"{0}.{1}.{2}.0", ruleOperand.lngVisitID, ruleOperand.lngSectionID, ruleOperand.lngFieldID);
                                if (dicMissingFiled.TryGetValue(strSQL, out ruleOperand.strFieldValue))
                                    ruleOperand.blnIsMissingFld = true;
                                else
                                {
                                    strSQL = string.Format(@"SELECT {0} ActVal FROM CRF_{1} WHERE CRFOBJECTID = {2} AND VISITID = {3}",
                                    strFieldName, strSectionName, plngCRFObjID, ruleOperand.lngVisitID);

                                //WriteToFile("GetFieldValue SQLText(SRE) => {0}", strSQL);
                                object objVal = pobjDBHelper.ExecuteScalar(strSQL);
                                
                                ruleOperand.strFieldValue = (objVal == DBNull.Value ? "" : Convert.ToString(objVal));
                                }

                                dicSREFldVal.Add(strKeySREFldVal, ruleOperand.strFieldValue);
                            }
                            ruleOperand.blnHasFldVal = true;
                            if (ruleOperand.strFieldValue != null && ruleOperand.strFieldValue != "" && ((ruleOperand.chrFieldDataType == "C") || (ruleOperand.chrFieldDataType == "D") || (ruleOperand.chrFieldDataType == "Y") || (ruleOperand.chrFieldDataType == "E")))
                            {   // Check partial date field data and exclude the rule from processing.
                                if (IsPartialDate(pstrTrialName, ruleOperand.strFieldValue, ruleOperand.chrFieldDataType) == true)
                                {
                                    //WriteToFile(" *** IsPartialDate1 *** =>", string.Format("FieldValue-{0}, FieldType-{1}, RuleOperand-{2}", ruleOperand.strFieldValue, ruleOperand.chrFieldDataType, ruleOperand.strRuleOperand));
                                    ruleOperand.IsSecSubmitted = false; // Set section is not submitted to false so that it will remove it from execute rule list
                                    break;
                                }
                            }
                        }
                        else
                        {   // get the MR field value and datatype, rowid
                            ruleOperand.IsMRRule = true;
                            ruleOperand.lngFieldID = ruleOperand.lngColumnID;

                            StringBuilder strbSQL = new StringBuilder();
                            if (strRowLabel == ALLROWS)
                            {
                                ruleOperand.IsAllRows = true;
                                strbSQL.AppendFormat("SELECT {0}, ROW_ID, PAGENUM FROM CRF_{1} WHERE DELETED <> 'Y' AND CRFOBJECTID={2} AND VISITID={3} AND SECTIONID={4} ORDER BY ROW_ID",
                                            strColLabel, strFieldName, plngCRFObjID, ruleOperand.lngVisitID, ruleOperand.lngSectionID);
                            }
                            else
                                strbSQL.AppendFormat("SELECT {0}, ROW_ID, PAGENUM FROM CRF_{1} WHERE DELETED <> 'Y' AND CRFOBJECTID={2} AND VISITID={3} AND SECTIONID={4} AND ROW_LABEL='{5}'",
                                            strColLabel, strFieldName, plngCRFObjID, ruleOperand.lngVisitID, ruleOperand.lngSectionID, strRowLabel);

                            //WriteToFile(" *** GetFieldValue(MRE) SQLText *** =>", strbSQL.ToString());

                            using (DataTable dtMreFldVal = pobjDBHelper.FillDataTable(strbSQL.ToString()))
                            {                                
                                //string strSQL = strbSQL.ToString(); // for debugging
                                //strSQL = strSQL + " ";
                                ruleOperand.blnHasFldVal = true;
                                if (dtMreFldVal != null && dtMreFldVal.Rows != null)
                                {
                                    int iRowCnt = 0;
                                    ruleOperand.lstMRRows.Clear(); // safe to clear because same method gets called for each distinct visit in case of change data without query and commit query scenarios
                                    foreach (DataRow r in dtMreFldVal.Rows)
                                    {
                                        RuleOperandMRRows rmRow = new RuleOperandMRRows();
                                        rmRow.blnIsMissingFld = false;
                                        rmRow.strMRFieldValue = (r[0] == DBNull.Value ? "" : Convert.ToString(r[0]));
                                        /*if (rmRow.strMRFieldValue.Trim().Length > 0) //992: 7.0 onwards only code value will be stored in the database for Combo,list,radion and checkbox group
                                        {
                                            if (ruleOperand.strColDataType == "R" || ruleOperand.strColDataType == "C" || ruleOperand.strColDataType == "L" || ruleOperand.strColDataType == "K")
                                            {
                                                int iVal = GetCodeValue(pstrTrialName, ref pobjDBHelper, rmRow.strMRFieldValue, ruleOperand.strColCodeList);
                                                if (iVal != -1)
                                                    rmRow.strMRFieldValue = iVal.ToString();
                                                else
                                                    rmRow.strMRFieldValue = "";
                                            }
                                        }*/

                                        if (rmRow.strMRFieldValue != null && rmRow.strMRFieldValue != "" && ((ruleOperand.chrFieldDataType == "C") || (ruleOperand.chrFieldDataType == "D") || (ruleOperand.chrFieldDataType == "Y") || (ruleOperand.chrFieldDataType == "E")))
                                        {   // Check partial date field data and exclude the rule from processing.
                                            if (IsPartialDate(pstrTrialName, rmRow.strMRFieldValue, ruleOperand.chrFieldDataType) == true)
                                            {
                                                //WriteToFile(" *** IsPartialDate2 *** =>", string.Format("FieldValue-{0}, FieldType-{1}, RuleOperand-{2}", ruleOperand.strFieldValue, ruleOperand.chrFieldDataType, ruleOperand.strRuleOperand));
                                                ruleOperand.IsSecSubmitted = false; // Set section is not submitted to false so that it will remove it from execute rule list
                                                break;
                                            }
                                        }
                                        
                                        /*Missing Field Code Here*/
                                        rmRow.lngRowID = (r[1] == DBNull.Value ? 0 : Convert.ToInt32(r[1])); // Default value
                                        rmRow.lngPageNum = (r[2] == DBNull.Value ? 0 : Convert.ToInt32(r[2])); // Default value

                                        // Row level Missing Field handling code.
                                        string strMFCellVal = string.Empty;
                                        string strDicKey = string.Format(@"{0}.{1}.{2}.{3}", ruleOperand.lngVisitID, ruleOperand.lngSectionID, ruleOperand.lngMRFieldID, rmRow.lngRowID);
                                        if (dicMissingFiled.TryGetValue(strDicKey, out strMFCellVal))
                                        {
                                            rmRow.strMRFieldValue = strMFCellVal;
                                            rmRow.blnIsMissingFld = true;
                                        }
                                        else
                                        {
                                            strDicKey = string.Format(@"{0}.{1}.{2}.{3}", ruleOperand.lngVisitID, ruleOperand.lngSectionID, ruleOperand.lngColumnID, rmRow.lngRowID);
                                            if (dicMissingFiled.TryGetValue(strDicKey, out strMFCellVal))
                                            {
                                                rmRow.strMRFieldValue = strMFCellVal;
                                                rmRow.blnIsMissingFld = true;
                                            }
                                        }

                                        ruleOperand.lstMRRows.Add(rmRow);
                                        iRowCnt++;
                                    }
                                    dtMreFldVal.Clear();
                                    objRule.lngTotalMRRowCnt = iRowCnt;
                                    if (ruleOperand.IsSecSubmitted == false)// to break from outer loop if the section is not submitted flag is set to true
                                        break;
                                }
                            }
                        } // else of MRE rule
                    } // end of try
                    catch (Exception e)
                    {
                        LogHandler.AccLogHandler.LogException(pstrTrialName, e);
                        //WriteToFile(" ***  IsSecSubmitted Exception *** =>", ruleOperand.strRuleOperand);
                        ruleOperand.IsSecSubmitted = false; // set the flag to exclude the rule.
                        break; // break because no need to process other operands
                    }
                } // end of rule operand
            }// end of rule list
        } // end of the function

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
    };
}
