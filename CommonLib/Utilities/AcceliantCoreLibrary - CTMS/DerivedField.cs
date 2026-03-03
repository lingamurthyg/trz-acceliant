/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : DerivedFieldParser.cs
Type : Business Object 
Description : This class is used to verify and update the derived field value.
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 23-Jul-2013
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
using System.IO;
using System.Collections;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;

namespace Acceliant.CoreLibrary
{
    public class DerivedField
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string mstrFormulaName = string.Empty;
        string mstrFormulaParameters = string.Empty;
        string mstrCrfObjectID = string.Empty;
        string mstrLoginID = string.Empty;
        string mstrVersionID = string.Empty;
        string mstrNewValue = string.Empty;
        string mstrDFFormulaVisitID = string.Empty;
        string mstrDFFormulaSectionID = string.Empty;
        string mstrDFFormulaFieldID = string.Empty;
        string mstrCurVisitID = string.Empty;
        string mstrCurSectionID = string.Empty;
        string mstrCurFieldID = string.Empty;
        string mstrCurSecName = string.Empty;
        string mstrDFFldName = string.Empty;
        string mstrDFFldSecId = string.Empty;
        string mstrDFFldID = string.Empty;
        string mstrDFFldDataType = string.Empty;
        string mstrOldValue = string.Empty;
        bool mblnLogOldValInAuditTrail = true;
        string mstrRowID = string.Empty;
        string mstrAllOrEachRow = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string lstrTableName = string.Empty;
        string strDeviceType = string.Empty;

        public DerivedField()
        {
        }
        public DerivedField(string pstrDeviceType)
        {
            strDeviceType = pstrDeviceType;
        }
        public bool IsDerivedFieldFormulaSourceField(string pstrTrialName, string pstrFleldID, string pstrSectionID, string pstrVisitID, int pintMRRowID, string pstrVersionID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            bool lblnDerivedField = false;
            string lstrSelectQuery = string.Empty;
            //DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                    //lstrSelectQuery = "SELECT DERIVEDFIELD,FORMULA FROM DERIVEDFORMULA WHERE ISMR = '0' AND FORMULAID IN ";
                    lstrSelectQuery = "SELECT COUNT(DERIVEDFIELD) FROM DERIVEDFORMULA WHERE ";
                    if(pintMRRowID==0)
                        lstrSelectQuery = lstrSelectQuery + "ISMR = '0' "; 
                    else
                        lstrSelectQuery = lstrSelectQuery + "ISMR = '1' ";
                    lstrSelectQuery = lstrSelectQuery + "AND FORMULAID IN (SELECT FORMULAID FROM DERIVEDFLDDETAILS WHERE DFSOURCEFIELDID = " + pstrFleldID + " AND SECTIONID = " + pstrSectionID + " AND VERSIONID = " + pstrVersionID + ")";
                    if (Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans)) > 0)
                        lblnDerivedField = true;
            }
            catch (Exception exIsDFFormulaSrcField)
            {
                AccLogHandler.LogMessage(pstrTrialName, exIsDFFormulaSrcField.ToString());
            }
            return lblnDerivedField;
        }

        public bool IsDerivedField(string pstrTrialName, string pstrFleldID, string pstrSectionID, int pintMRRowID, string pstrVersionID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            bool lblnDerivedField = false;
            string lstrSelectQuery = string.Empty;
            //DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                //lstrSelectQuery = "SELECT DERIVEDFIELD,FORMULA FROM DERIVEDFORMULA WHERE ISMR = '0' AND FORMULAID IN ";
                lstrSelectQuery = "SELECT COUNT(*) FROM DERIVEDFORMULA WHERE SECTIONID = " + pstrSectionID + " AND FIELDID = " + pstrFleldID + " AND VERSIONID = " + pstrVersionID + " ";
                if (pintMRRowID == 0)
                    lstrSelectQuery = lstrSelectQuery + " AND ISMR = '0' ";
                else
                    lstrSelectQuery = lstrSelectQuery + "AND ISMR = '1' ";
                if (Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSelectQuery)) > 0)
                    lblnDerivedField = true;
            }
            catch (Exception exIsDFFormulaSrcField)
            {
                AccLogHandler.LogMessage(pstrTrialName, exIsDFFormulaSrcField.ToString());
            }
            return lblnDerivedField;
        }

        public string GetDateFormat(string objDateparam, string DateType)
        {
            string oDate = "";
            string oMonth = "";
            string oYear = "";
            string info = objDateparam.ToString().Trim();


            if (DateType == "C")
            {
                string[] arInfo = new string[2];
                char[] splitter = { '/' };
                arInfo = info.Split(splitter);
                oDate = arInfo[0].ToString().Trim();
                oMonth = arInfo[1].ToString().Trim();
                oYear = arInfo[2].ToString().Trim();
            }
            else if (DateType == "E")
            {
                string[] arInfo = new string[2];
                char[] splitter1 = { '-' };
                arInfo = info.Split(splitter1);
                oDate = arInfo[0].ToString().Trim();
                oMonth = arInfo[1].ToString().Trim();
                oYear = arInfo[2].ToString().Trim();

            }
            else if (DateType == "Y")
            {
                string[] arInfo = new string[2];
                char[] splitter1 = { '/' };
                arInfo = info.Split(splitter1);
                oYear = arInfo[0].ToString().Trim();
                oMonth = arInfo[1].ToString().Trim();
                oDate = arInfo[2].ToString().Trim();

            }
            if (DateType == "E")
            {
                oMonth = oMonth.ToUpper();
                oMonth = GetMonth(oMonth);
            }
            //WriteToLog("TestDateType : " + oMonth+"/"+oDate+"/"+oYear);
            return oMonth + "/" + oDate + "/" + oYear;

        }

        public string GetMonth(string pMonth)
        {
            string r_Value = "";
            switch (pMonth)
            {
                case "JAN": r_Value = "01"; break;
                case "FEB": r_Value = "02"; break;
                case "MAR": r_Value = "03"; break;
                case "APR": r_Value = "04"; break;
                case "MAY": r_Value = "05"; break;
                case "JUN": r_Value = "06"; break;
                case "JUL": r_Value = "07"; break;
                case "AUG": r_Value = "08"; break;
                case "SEP": r_Value = "09"; break;
                case "OCT": r_Value = "10"; break;
                case "NOV": r_Value = "11"; break;
                case "DEC": r_Value = "12"; break;
            }
            return r_Value;
        }

        public bool UpdateDerivedFieldValue(string pstrTrialName, string pstrFieldID, string pstrSectionID, string pstrVisitID, string pstrVersionID, string pstrSectionName, string pstrNewValue, string pstrLoginID, string pstrCrfObjectID, int pintMRRowID, bool pblnLogOldValInAuditTrail, string pstrLanguage, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            DataTable dtblFormulas = new DataTable();
            string lstrSelectQuery = string.Empty;
            //DBHelper objDBHelper = new DBHelper(pstrTrialName);
            bool lblnUpdate = false;
            char cDateType = ' ';
            int lintLoop = 0;
            string lstrDFFormula = string.Empty;
            bool lblnStatus = false;
            //int lintFormulaID = 0;
            try
            {
                strTrialName = pstrTrialName;
                strLanguage = pstrLanguage;
                if (pintMRRowID > 0)
                {
                    lstrSelectQuery = "SELECT DISTINCT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID = " + pstrSectionID;
                    lstrTableName = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));
                }
                else
                    lstrTableName = "CRF_" + pstrSectionName;
                if (pintMRRowID == 0)
                    lstrSelectQuery = "Select DATATYPE from ALLFIELDLIST where FIELDID="+ pstrFieldID + " and SECTIONID=" + pstrSectionID;
                else
                {
                    lstrSelectQuery = "SELECT COLUMNFIELDDATATYPE FROM ALLMRTABLECOLUMNDETAILS WHERE TABLEID = (SELECT TABLEID FROM ALLMRTABLEDETAILS WHERE SECTIONID =  ";
                    lstrSelectQuery = lstrSelectQuery + pstrSectionID + ") AND COLUMNID = '" + pstrFieldID + "'";
                }
                cDateType = Convert.ToChar(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));
                if ((cDateType == 'E' || cDateType == 'C' || cDateType == 'Y') && pstrNewValue.Trim() != "")
                    pstrNewValue = GetDateFormat(Convert.ToString(pstrNewValue), Convert.ToString(cDateType));
                mblnLogOldValInAuditTrail = pblnLogOldValInAuditTrail;
                mstrCrfObjectID = pstrCrfObjectID;
                mstrLoginID = pstrLoginID;
                mstrVersionID = pstrVersionID;
                mstrNewValue = pstrNewValue;
                mstrCurVisitID = pstrVisitID;
                mstrCurSectionID = pstrSectionID;
                mstrCurFieldID = pstrFieldID;
                mstrCurSecName = pstrSectionName;
                mstrRowID = pintMRRowID.ToString();

                lstrSelectQuery = "SELECT DERIVEDFIELD,FORMULA,FLDDATATYPE,FIELDID,SECTIONID FROM DERIVEDFORMULA WHERE ";
                if(pintMRRowID==0)
                    lstrSelectQuery = lstrSelectQuery + " ISMR = 0 ";
                else
                    lstrSelectQuery = lstrSelectQuery + " ISMR = 1 ";
                lstrSelectQuery = lstrSelectQuery + " AND FORMULAID IN (SELECT FORMULAID FROM DERIVEDFLDDETAILS WHERE DFSOURCEFIELDID = " + pstrFieldID;
                lstrSelectQuery = lstrSelectQuery + " AND SECTIONID = " + pstrSectionID;
                lstrSelectQuery = lstrSelectQuery + " AND VERSIONID = " + pstrVersionID + ")";
                dtblFormulas = pobjDBHelper.FillDataTable(lstrSelectQuery);
                if (dtblFormulas.Rows.Count > 0)
                {
                    for (lintLoop = 0; lintLoop < dtblFormulas.Rows.Count;lintLoop++)
                    {
                        lstrDFFormula = string.Empty;
                        mstrDFFldName = Convert.ToString(dtblFormulas.Rows[lintLoop]["DERIVEDFIELD"]);
                        lstrDFFormula = dtblFormulas.Rows[lintLoop]["FORMULA"].ToString();
                        mstrDFFldDataType = dtblFormulas.Rows[lintLoop]["FLDDATATYPE"].ToString();
                        mstrDFFldID = dtblFormulas.Rows[lintLoop]["FIELDID"].ToString();
                        mstrDFFldSecId = dtblFormulas.Rows[lintLoop]["SECTIONID"].ToString();
                        lblnStatus = GetDerivedFormulaName(pstrTrialName,pstrLoginID, pstrLanguage, lstrDFFormula, pstrSectionName, pobjDBHelper, pobjTrans);
                        //lblnStatus = UpdateFieldValue(pstrTrialName, lstrDFFormula, lintFormulaID, pstrSectionName, pintMRRowID, lstrTableName);
                        //return lblnStatus;
                    }
                }
                lblnUpdate = true;
            }
            catch (Exception exIsDFFormulaSrcField)
            {
                AccLogHandler.LogMessage(pstrTrialName, exIsDFFormulaSrcField.ToString());
            }
            return lblnUpdate;
        }

        private bool GetDerivedFormulaName(string pstrTrialName, string pstrLoginID, string pstrLanguage, string strDerivedFormula, string strSecName, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            DerivedFieldParser objDFParser = new DerivedFieldParser(strTrialName, strLanguage);
            try
            {
                int iIndex1, iIndex2 = 0;
                string strFormulaWithParms = "";
                string strSRcFldValue = "";
                iIndex1 = strDerivedFormula.IndexOf("(") + 1;
                mstrFormulaName = strDerivedFormula.Substring(0, iIndex1);

                iIndex2 = strDerivedFormula.IndexOf(")");
                mstrFormulaParameters = strDerivedFormula.Substring(iIndex1, iIndex2 - iIndex1);


                string[] strDFParmersSplit = mstrFormulaParameters.Split(',');
                int iSplitCnt = 0;
                iSplitCnt = strDFParmersSplit.GetUpperBound(0);
                strFormulaWithParms = mstrFormulaName;
                int intFlag = 0;
                for (int i = 0; i <= iSplitCnt; i++)
                {
                    if (mstrFormulaName == "DATECONVERT(")
                    {
                        strFormulaWithParms = strFormulaWithParms + strDFParmersSplit[i].ToString().Trim() + ",";
                        i++;
                    }
                    strSRcFldValue = GetDerivedSrcFieldValue(strDFParmersSplit[i].ToString(), pobjDBHelper, pobjTrans);
                    if (strSRcFldValue == "" && intFlag == 0)
                    {
                        strSRcFldValue = mstrNewValue;
                        intFlag = 1;
                    }
                    if (strSRcFldValue == "Error")
                    {
                        return false;
                    }
                    if (strSRcFldValue == "")
                    {
                        strSRcFldValue = "0";
                    }
                    if (strSRcFldValue == "UNK" || strSRcFldValue == "ND" || strSRcFldValue == "NA" || strSRcFldValue == "OTH")
                    {
                        strSRcFldValue = "0";
                    }

                    if ((mstrDFFormulaVisitID == mstrCurVisitID) && (mstrDFFormulaSectionID == mstrCurSectionID) && (mstrDFFormulaFieldID == mstrCurFieldID))
                    {
                        strFormulaWithParms = strFormulaWithParms + mstrNewValue;
                    }
                    else
                    {
                        strFormulaWithParms = strFormulaWithParms + strSRcFldValue;
                    }
                    if ((iSplitCnt > 0) && i < iSplitCnt)
                        strFormulaWithParms = strFormulaWithParms + ",";
                }
                strFormulaWithParms = strFormulaWithParms + ")";
                // Now call the FieldValue update method to update the derived Field value.
                // Now call the FielDerived Field Parser to calculate the formula and get the value
                string strFldValue = string.Empty;

                if (mstrNewValue.Trim() == "UNK" || mstrNewValue.Trim() == "ND" || mstrNewValue.Trim() == "NA" || mstrNewValue.Trim() == "OTH")
                {
                    strSRcFldValue = "0";
                }
                if (mstrNewValue.Trim() != "")
                {
                    if (strSRcFldValue != "0")
                    {
                        strFldValue = objDFParser.FormulaParser(strFormulaWithParms);
                    }
                    else
                    {
                        strFldValue = "";
                    }

                }
                else
                {
                    strFldValue = "";
                }

                if (strFldValue.IndexOf("Err-") == 0)
                    return false;
                bool bValue = UpdateFieldValue(pstrTrialName, pstrLoginID, pstrLanguage,strFldValue, pobjDBHelper, pobjTrans);

                if (!bValue)
                    return false;
                return true;
            }
            catch (Exception excp)
            {
                AccLogHandler.LogMessage(strTrialName, excp.ToString());
                return false;
            }
            finally
            {
                objDFParser = null;
            }
        }

        private string GetDerivedSrcFieldValue(string strDFFldParm, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string strDFSrcFldValue = string.Empty;
            string strVisitID = string.Empty;
            string strSectionID = string.Empty;
            string strFldID = string.Empty;
            string lstrSelectQuery = string.Empty;
            //DBHelper objDBHelper = new DBHelper(strTrialName);
            DataTable dtblFieldInfo = new DataTable();
            string strVisitName = string.Empty;
            string strSectionName = string.Empty;
            string strFieldName = string.Empty;
            string strMRSectionName = string.Empty;
            string strAllOrEachRow = string.Empty;
            try
            {
                string[] strSplit = strDFFldParm.Split('.');
                int iSplitDim = strSplit.GetUpperBound(0);

                if (iSplitDim > 1)
                {
                    strVisitName = strSplit[0].ToString();
                    strSectionName = strSplit[1].ToString();
                    strFieldName = strSplit[2].ToString();
                    if (iSplitDim > 3)
                    {

                        strFieldName = strSplit[3].ToString();
                        strAllOrEachRow = strSplit[4].ToString();
                        mstrAllOrEachRow = strAllOrEachRow; // Not to make audit trail entry for  allrows
                    }
                }
                else
                {
                    strSectionName = strSplit[0].ToString();
                    strFieldName = strSplit[1].ToString();
                    if (Convert.ToInt32(mstrRowID) != 0)
                    {
                        strFieldName = strSplit[2].ToString();
                        strAllOrEachRow = strSplit[3].ToString();
                        mstrAllOrEachRow = strAllOrEachRow;// Not to make audit trail entry for  allrows
                    }
                }

                lstrSelectQuery = "SELECT  DISTINCT VISITID,SECTIONID,FIELDID FROM CRFVISITFIELDS WHERE FIELDNAME = '";
                lstrSelectQuery = lstrSelectQuery + strFieldName + "' AND VISITID = " + mstrCurVisitID;
                lstrSelectQuery = lstrSelectQuery + " AND SECTIONID = (SELECT  DISTINCT SECTIONID FROM CRFVISITSECTIONS WHERE SECTIONNAME = '";
                lstrSelectQuery = lstrSelectQuery + strSectionName + "' AND VISITID = " + mstrCurVisitID + ")";

                lstrSelectQuery = "SELECT  DISTINCT SECTIONID,FIELDID FROM ALLFIELDLIST WHERE FIELDNAME = '";
                lstrSelectQuery = lstrSelectQuery + strFieldName + "' ";
                lstrSelectQuery = lstrSelectQuery + " AND SECTIONID = (SELECT  DISTINCT SECTIONID FROM CRFVISITSECTIONS WHERE SECTIONNAME = '";
                lstrSelectQuery = lstrSelectQuery + strSectionName + "' AND VISITID = " + mstrCurVisitID + ")";

                dtblFieldInfo = pobjDBHelper.FillDataTable(lstrSelectQuery);

                if (dtblFieldInfo == null || dtblFieldInfo.Rows.Count <= 0)
                {
                    return strDFSrcFldValue;
                }

                //strVisitID = dtblFieldInfo.Rows[0]["VISITID"].ToString();
                strVisitID = mstrCurVisitID;
                strSectionID = dtblFieldInfo.Rows[0]["SECTIONID"].ToString();
                strFldID = dtblFieldInfo.Rows[0]["FIELDID"].ToString();

                mstrDFFormulaVisitID = strVisitID;
                mstrDFFormulaSectionID = strSectionID;
                mstrDFFormulaFieldID = strFldID;

                lstrSelectQuery = "SELECT " + strFieldName + " FROM CRF_";
                if (Convert.ToInt32(mstrRowID) != 0)
                    lstrSelectQuery = lstrSelectQuery + strMRSectionName;
                else
                    lstrSelectQuery = lstrSelectQuery + strSectionName;
                lstrSelectQuery = lstrSelectQuery + " WHERE VISITID =";
                lstrSelectQuery = lstrSelectQuery + strVisitID + " AND CRFOBJECTID = " + mstrCrfObjectID;
                if (Convert.ToInt32(mstrRowID) != 0)
                    lstrSelectQuery = lstrSelectQuery +" AND ROW_ID = " + mstrRowID;
                strDFSrcFldValue = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery,pobjTrans));

                return strDFSrcFldValue;
            }
            catch (Exception excp)
            {
                AccLogHandler.LogMessage(strTrialName, excp.ToString());
                strDFSrcFldValue = "Error";
                return strDFSrcFldValue;
            }
        }

        private bool UpdateFieldValue(string pstrTrialName, string pstrLoginID, string pstrLanguage, string strUpdateFldValue, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            //DBHelper objDBHelper = new DBHelper(strTrialName);
            string strTempUpdateFldValue = string.Empty;
            int lintRowsAffected = 0;
            string tempDate = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            string strTimeStamp = string.Empty;
            string strFieldLabel = string.Empty;
            long iRowCount = 0;
            string strComments = "DerivedField Value Updated";
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strResourceIDs = { "RES_LBL_DERIVEDFLD", "RES_LBL_RPTVALUE", "RES_LBL_UPDATED" };
                DataTable dtLabels = objGlobalization.GetMultipleResourceLabels(pstrLanguage, strResourceIDs);
                strComments = dtLabels.Select("RESOURCEID = 'RES_LBL_DERIVEDFLD'")[0][1].ToString();
                strComments = strComments + " " + dtLabels.Select("RESOURCEID = 'RES_LBL_RPTVALUE'")[0][1].ToString();
                strComments = strComments + " " + dtLabels.Select("RESOURCEID = 'RES_LBL_UPDATED'")[0][1].ToString();

                if (Convert.ToInt32(mstrRowID) != 0)
                    strComments = ":Row" + mstrRowID + ":" + mstrDFFldName + ":"+strComments;
                    
                if (mblnLogOldValInAuditTrail)
                {
                    lstrSelectQuery = "Select " + mstrDFFldName + " From " + lstrTableName + " Where CrfObjectID = ";
                    lstrSelectQuery = lstrSelectQuery + mstrCrfObjectID + " And VisitID = " + mstrCurVisitID;
                    if (Convert.ToInt32(mstrRowID) != 0)
                        lstrSelectQuery = lstrSelectQuery + " AND Row_ID = " + mstrRowID;
                    //mstrOldValue = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));
                    mstrOldValue = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));

                    if (mstrOldValue.IndexOf("Error") > 0)
                        return false;
                }
                else
                {
                    mstrOldValue = "";
                }

                if ((mstrDFFldDataType != "I") && (mstrDFFldDataType != "F"))
                {
                    strTempUpdateFldValue = "'" + strUpdateFldValue + "'";
                }
                else
                {
                    if (strUpdateFldValue == "")
                    {
                        strUpdateFldValue = "null";
                    }
                    strTempUpdateFldValue = strUpdateFldValue;
                }

                if (strTempUpdateFldValue == String.Empty)
                    strTempUpdateFldValue = "''";

                lstrSelectQuery = "Update " + lstrTableName + " Set " + mstrDFFldName + "= " + strTempUpdateFldValue + " Where CrfObjectID = ";
                lstrSelectQuery = lstrSelectQuery + mstrCrfObjectID + " And VisitID = " + mstrCurVisitID;
                if (Convert.ToInt32(mstrRowID) != 0)
                    lstrSelectQuery = lstrSelectQuery + " AND Row_ID = " + mstrRowID;

                lintRowsAffected = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strTimeStamp = "TO_DATE('" + tempDate + "','MM-DD-YYYY HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strTimeStamp = "CONVERT(DATETIME,'" + tempDate + "',110)";

                if (lintRowsAffected == 1)
                {
                    if (strDeviceType == string.Empty)
                        strDeviceType = "Desktop";
                    AuditTrails objAudit = new AuditTrails();
                    objAudit.LogCRFAuditTrails(pstrTrialName, pstrLanguage, mstrCrfObjectID, mstrCurVisitID, mstrDFFldSecId, mstrDFFldID, "0", mstrVersionID, pstrLoginID, "A",
                                               strDeviceType, strUpdateFldValue, mstrOldValue, "RES_LBL_DERIVEDFLD", strComments, pobjDBHelper, pobjTrans);
                    
                    if (Convert.ToInt32(mstrRowID) == 0)
                    {
                        lstrSelectQuery = "SELECT COUNT(*) FROM CRFVISITFIELDS WHERE CRFOBJECTID = " + mstrCrfObjectID + " AND VISITID = " + mstrCurVisitID + " AND SECTIONID = " + mstrDFFldSecId + "AND FIELDID = " + mstrDFFldID;
                        if (Convert.ToInt32(mstrRowID) != 0)
                        lstrSelectQuery = lstrSelectQuery + " AND MRROWID = " + mstrRowID;
                        iRowCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));
                        if (iRowCount == 0)
                        {
                            lstrSelectQuery = "SELECT FIELDLABEL FROM ALLFIELDLIST WHERE FIELDNAME = '" + mstrDFFldName.ToString() + "' AND FIELDID = " + mstrDFFldSecId + mstrDFFldID;
                            strFieldLabel = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));
                            lstrSelectQuery = "INSERT INTO CRFVISITFIELDS(CRFOBJECTID,VISITID,SECTIONID,FIELDID,FIELDNAME,STATUS,LOCKSTATUS,FIELDLABEL,MONITORSTATUS) VALUES(";
                            lstrSelectQuery = lstrSelectQuery + mstrCrfObjectID + "," + mstrCurVisitID + "," + mstrDFFldSecId + ", " + mstrDFFldID + ",'" + mstrDFFldName + "'," + "'U'" + "," + "'O'" + ",'" + strFieldLabel.ToString() + "','N')";
                            lintRowsAffected = pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);
                        }
                    }
                }
                else
                {
                    return false;
                }
                return true;
            }
            catch (Exception excp)
            {
                AccLogHandler.LogMessage(strTrialName, excp.ToString());
                return false;
            }
        }

        //private bool UpdateFieldValue(string pstrTrialName, string pstrDFFormula, int pintFormulaID, string pstrSectionName, int pintMRRowID, string pstrTableName)
        //{
        //    string lstrSelectQuery = string.Empty;
        //    DBHelper objDBHelper = new DBHelper(pstrTrialName);
        //    string strUpdateFldValue = string.Empty;
        //    string lstrTempUpdateFldValue = string.Empty;
        //    bool lblnUpdate = false;
        //    DerivedFieldParserOld objDFParser = new DerivedFieldParserOld();
        //    try
        //    {
        //        strUpdateFldValue = objDFParser.FormulaParser(pstrTrialName, pintFormulaID, pstrDFFormula);
        //        if (mblnLogOldValInAuditTrail)
        //        {
        //            lstrSelectQuery = "SELECT " + mstrDFFldName + " FROM " + pstrTableName + " WHERE CRFOBJECTID = ";
        //            lstrSelectQuery = lstrSelectQuery + mstrCrfObjectID + " AND VISITID = " + mstrCurVisitID;
        //            mstrOldValue = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
        //        }
        //        else
        //            mstrOldValue = "";
        //        if ((mstrDFFldDataType != "I") && (mstrDFFldDataType != "F"))
        //        {
        //            lstrTempUpdateFldValue = "'" + strUpdateFldValue + "'";
        //        }
        //        else
        //        {
        //            if (strUpdateFldValue == "")
        //            {
        //                strUpdateFldValue = "null";
        //            }
        //            lstrTempUpdateFldValue = strUpdateFldValue;
        //        }
        //        if (lstrTempUpdateFldValue == String.Empty)
        //            lstrTempUpdateFldValue = "''";
        //        //lstrSelectQuery = "Update CRF_" + m_strCurSecName + " Set " + m_strDFFldName + "= " + strTempUpdateFldValue + " Where CrfObjectID = ";
        //        //lstrSelectQuery = lstrSelectQuery + m_strCrfObjectID + " And VisitID = " + m_strCurVisitID;
        //        lstrSelectQuery = "UPDATE " + pstrTableName + " SET " + mstrDFFldName + "= " + lstrTempUpdateFldValue + " WHERE CRFOBJECTID = ";
        //        lstrSelectQuery = lstrSelectQuery + mstrCrfObjectID + " AND VISITID = " + mstrCurVisitID;
        //        if (pintMRRowID > 0)
        //            lstrSelectQuery = lstrSelectQuery + " AND ROW_ID = " + pintMRRowID.ToString();
        //    }
        //    catch (Exception exIsDFFormulaSrcField)
        //    {
        //        AccLogHandler.LogMessage(pstrTrialName, exIsDFFormulaSrcField.ToString());
        //    }
        //    return lblnUpdate;
        //}
    }
}
