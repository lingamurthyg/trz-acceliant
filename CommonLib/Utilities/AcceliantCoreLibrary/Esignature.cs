/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Esignature.cs
Type : Business Object 
Description : This class is helps to do operations related to esignature.
Author : Prabhakaran.K 
Copyright : Trianz
Current Version : 0.00
Created on : 10-Jul-2013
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
using Acceliant.LogHandler;
using Acceliant.DataHandler;


namespace Acceliant.CoreLibrary
{
    public class Esignature
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        public enum SectionType
        {
            SRE = 1,
            MRE = 2,
            PUREMRE = 3,
        };


        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GenerateHashCode
        Description   : Method is used to get the hash code for the data
        Author        : R.SaravanaPerumal
        Arguments     : TrialName,pstrHashStr,ref pstrHashCode
        Returns       : long
        ----------------------------------------------------------------------------------------------
        */
        public long GenerateHashCode(string pstrTrialName, string pstrHashStr, ref string pstrHashCode)
        {
            try
            {
                const int BITS_IN_INT = (sizeof(int) * 8);
                const int THREE_QUARTERS = ((int)((BITS_IN_INT * 3) / 4));
                const int ONE_EIGHTH = ((int)(BITS_IN_INT / 8));
                const uint HIGH_BITS = (~((int)(~0) >> ONE_EIGHTH));

                if (pstrHashStr.Length < 1)
                    return -1;

                char[] chrArrl = pstrHashStr.ToCharArray();

                uint hash_value = 0, i;
                foreach (char datum in chrArrl)
                {
                    hash_value = (hash_value << ONE_EIGHTH) + datum;
                    if ((i = hash_value & HIGH_BITS) != 0)
                        hash_value = (hash_value ^ (i >> THREE_QUARTERS)) & ~HIGH_BITS;
                }

                pstrHashCode = hash_value.ToString();
                return 0;
            }
            catch (Exception ex)
            {
              throw ex;
            }
        }

        /*
       ----------------------------------------------------------------------------------------------
       Function Name : SignSubject
       Description   : Method is used to get sign Subject level
       Author        : R.SaravanaPerumal
       Arguments     : pstrTrialName,pstrLanguage,pstrLoginId,pstrEsigStatus,pstrCrfStatus,pintCRFObjectId,pstrDescription,pstrDeviceType,pstrVersionId,pstrContext
       Returns       : bool
       ----------------------------------------------------------------------------------------------
       */
        public bool SignSubject(string pstrTrialName,string pstrLanguage, string pstrLoginId, string pstrEsigStatus, string pstrCrfStatus, int pintCRFObjectId, string pstrDescription,string pstrDeviceType, string pstrVersionId, string pstrContext)
        {
            string strSQL = string.Empty;
            DataTable dtblEsigInfo = null;
            DBHelper objDBHelper = null;
            AuditTrails objAuditTrail = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            StringBuilder strQuery = new StringBuilder();
            string strSCDateTime = null;
            int intDBStatus = -1;
            bool blnStatus = false;

            try
            {
                strSCDateTime = TimeZoneUtility.GetUTC();
                dtblEsigInfo = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
                objAuditTrail = new AuditTrails();
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                strSQL = "UPDATE CRFDATA SET ESIGSTATUS = '" + pstrEsigStatus + "',SUBJECTSTATUS = '" + pstrCrfStatus + "' WHERE CRFOBJECTID = " + pintCRFObjectId;
                intDBStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrUpdate);

                #region "Update ESIGINFO Table

                strQuery.Append("UPDATE ESIGINFO SET LOGINID='" + pstrLoginId + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("TIMESTAMP = to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                    strQuery.Append("SIGNERNAME = GETUSERNAME('" + pstrLoginId + "')");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("TIMESTAMP = convert(datetime,'" + strSCDateTime + "'),");
                    strQuery.Append("SIGNERNAME = dbo.GETUSERNAME('" + pstrLoginId + "')");
                }
                strQuery.Append(" WHERE CRFOBJECTID = '" + pintCRFObjectId + "'");
                strQuery.Append(" AND VISITID IS NULL AND SECTIONID IS NULL");
                intDBStatus = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                strQuery.Length = 0;
                if (pstrEsigStatus == "RQ")
                {
                    strQuery.Append("INSERT INTO ESIGREVOKEINFO(CRFOBJECTID,LOGINID,TIMESTAMP) VALUES(");
                    strQuery.Append("'" + pintCRFObjectId + "',");
                    strQuery.Append("'" + pstrLoginId + "',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                       strQuery.Append("to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'))");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                       strQuery.Append("convert(datetime,'" + strSCDateTime + "'))");

                    intDBStatus = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }

                #endregion
                objAuditTrail.LogCRFAuditTrails(pstrTrialName,pstrLanguage, Convert.ToString(pintCRFObjectId), "", "", "","",pstrVersionId, pstrLoginId,"E",pstrDeviceType,"","","",pstrDescription,objDBHelper,dtrUpdate);
                blnStatus = true;
                dtrUpdate.Commit();
                return blnStatus;
            }
            catch (Exception ex)
            {
                dtrUpdate.Rollback();
                throw ex;
            }
            finally
            {
                if (dtblEsigInfo != null)
                {
                    dtblEsigInfo.Dispose();
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconUpdate != null)
                {
                    dconUpdate = null;
                }
                if (dtrUpdate != null)
                {
                    dtrUpdate = null;
                }
                if (objAuditTrail != null)
                {
                    objAuditTrail = null;
                }
            } 
        }

      
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetEsignatureInfoForSection
       Description   : Method is used to get esignature info for section
       Author        : R.SaravanaPerumal
       Arguments     : TrialName,Crfobjectid,Visitid,Sectionid, TimeDiff
       Returns       : bool
       ----------------------------------------------------------------------------------------------
       */
        public DataTable GetEsignatureInfo(string pstrTrialName, int intCrfObjectId, int intVisitId, int intSectionId, double pstrTzdiff)
        {
            string strSQL = string.Empty;
            DataTable dtblEsigInform = null;
            DBHelper objDBHelper = null;
            try
            {
                dtblEsigInform = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);

                strSQL = "SELECT ESIGINFO.LOGINID,CONTEXT,";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = strSQL + "CTUSER.FIRSTNAME ||' ' || CTUSER.LASTNAME AS SIGNERNAME,TO_CHAR(TIMESTAMP+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') TSTAMP ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = strSQL + "CTUSER.LASTNAME + ' ' + CTUSER.FIRSTNAME AS SIGNERNAME,Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),108) TSTAMP ";
                }
                strSQL = strSQL + "FROM ESIGINFO LEFT OUTER JOIN CTUSER ON CTUSER.LOGINID = ESIGINFO.LOGINID WHERE ESIGINFO.CRFOBJECTID ="+intCrfObjectId+" AND VISITID ="+intVisitId+" AND SECTIONID ="+intSectionId;

                return objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ex)
            {
              throw ex;
            }
            finally
            {
                if (dtblEsigInform != null)
                {
                    dtblEsigInform.Dispose();
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        /*
      ----------------------------------------------------------------------------------------------
      Function Name : GetEsignatureInfoForForm
      Description   : Method is used to get esignature info for form
      Author        : R.SaravanaPerumal
      Arguments     : TrialName,Crfobjectid,Visitid,Sectionid, TimeDiff
      Returns       : bool
      ----------------------------------------------------------------------------------------------
      */
        public DataTable GetEsignatureInfoForForm(string pstrTrialName, int intCrfObjectId, double pstrTzdiff)
        {
            string strSQL = string.Empty;
            DataTable dtblEsigInform = null;
            DBHelper objDBHelper = null;
            try
            {
                dtblEsigInform = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);

                strSQL = "SELECT CONTEXT, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = strSQL + "CTUSER.FIRSTNAME ||' ' || CTUSER.LASTNAME AS SIGNERNAME,TO_CHAR(TIMESTAMP+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') TSTAMP ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = strSQL + "CTUSER.LASTNAME + ' ' + CTUSER.FIRSTNAME AS SIGNERNAME,Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),108) TSTAMP ";
                }
                strSQL = strSQL + "FROM  ESIGINFO ESIG LEFT OUTER JOIN CTUSER ON CTUSER.LOGINID = ESIG.LOGINID AND ESIG.VISITID  IS NULL AND ESIG.SECTIONID  IS NULL WHERE ESIG.CRFOBJECTID =" + intCrfObjectId;
                
                return objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (dtblEsigInform != null)
                {
                    dtblEsigInform.Dispose();
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }


        public string GetSectionEsignStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSQL = "SELECT ESIGSTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'";
                return objDBHelper.ExecuteScalar(strSQL).ToString();
            }
            catch (Exception ExGetSectionEsignStatus)
            {
                throw ExGetSectionEsignStatus;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        public bool ValidateSign(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrDeviceType, string pstrCRFObjectID, string pstrVisitID, 
                                   string pstrSectionID, string pstrSectionName, string pstrVersionID)
        {
            string strSQL = string.Empty;
            string strCurrentHashKey = string.Empty;
            IDbTransaction objTrans = null;
            bool blnValidate = true;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                SectionManagement objSecMgmt = new SectionManagement();
                Subject objSubject = new Subject();
                AuditTrails objAudit = new AuditTrails();
                IDbConnection dconUpdate = objDBHelper.GetConnObject();

                objTrans = dconUpdate.BeginTransaction();

                strSQL = "SELECT HASHKEY FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'";
                string strStoredHashKey = objDBHelper.ExecuteScalar(strSQL).ToString();
                GenerateHashValueForSectionData(pstrTrialName, pstrCRFObjectID, pstrSectionID, pstrVisitID, pstrSectionName, pstrVersionID, ref strCurrentHashKey);
                if (strStoredHashKey != strCurrentHashKey)
                {
                    objSecMgmt.UpdateSectionEsignStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, "IV", objDBHelper, objTrans);
                    objSubject.UpdateSubjectStatus(pstrTrialName, pstrCRFObjectID, -1, objDBHelper, objTrans);
                    objAudit.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, string.Empty, pstrVersionID, pstrLoginID, "U", pstrDeviceType,
                                               string.Empty, string.Empty, "RES_LBL_SECTIONTAMPERED", string.Empty, objDBHelper, objTrans);
                    blnValidate = false;
                }
                objTrans.Commit();
                return blnValidate;
            }
            catch (Exception ExInvalidateSign)
            {
                objTrans.Rollback();
                throw ExInvalidateSign;
            }
        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : SignUnsignSection
        Description   : Method is used to sign or unsign a section
        Author        : R.SaravanaPerumal
        Arguments     : TrialName,pstrLanguage,UserName,pstrLoginId,strTypeFlag,pstrEsigStatus,pstrHashedString,intCRFObjectId,intVisitId,pstrDescription,pstrDeviceType,pstrVersionId,pstrContext
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        public bool SignUnsignSection(string pstrTrialName,string pstrLanguage, string pstrLoginId, string strTypeFlag, string pstrEsigStatus, string pstrHashedString, int intCRFObjectId, int intVisitId, int intSectionID, string pstrDescription,string pstrDeviceType, string pstrVersionId, string pstrContext)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            StringBuilder strQuery = new StringBuilder();
            string strSCDateTime = null;
            AuditTrails objAuditTrail = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            int intDBStatus = -1;
            bool blnStatus = false;
            try
            {
                strSCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(pstrTrialName);
                objAuditTrail = new AuditTrails();
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                strSQL = "UPDATE CRFVISITSECTIONS SET ESIGSTATUS = '" + pstrEsigStatus + "',HASHKEY = '" + pstrHashedString + "' WHERE CRFOBJECTID = " + intCRFObjectId + " AND VISITID = " + intVisitId + " AND SECTIONID = " + intSectionID;
                intDBStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrUpdate);

                #region "Update ESIGINFO Table

                strQuery.Append("UPDATE ESIGINFO SET LOGINID='" + pstrLoginId + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("TIMESTAMP = to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                    strQuery.Append("SIGNERNAME = GETUSERNAME('" + pstrLoginId + "')");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("TIMESTAMP = convert(datetime,'" + strSCDateTime + "'),");
                    strQuery.Append("SIGNERNAME = dbo.GETUSERNAME('" + pstrLoginId + "')");
                }
                strQuery.Append(" WHERE CRFOBJECTID = '" + intCRFObjectId + "'");
                strQuery.Append(" AND VISITID = ");
                strQuery.Append(intVisitId);
                strQuery.Append(" AND SECTIONID = ");
                strQuery.Append(intSectionID);
                intDBStatus = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                strQuery = null;

                #endregion

                if (intDBStatus != -1)
                {
                    objAuditTrail.LogCRFAuditTrails(pstrTrialName, pstrLanguage, Convert.ToString(intCRFObjectId), Convert.ToString(intVisitId), Convert.ToString(intSectionID), "", "", pstrVersionId, pstrLoginId, "E", pstrDeviceType, "", "", "", pstrDescription, objDBHelper, dtrUpdate);
                    blnStatus = true;
                }
                dtrUpdate.Commit();
                return blnStatus;
            }
            catch (Exception ex)
            {
                dtrUpdate.Rollback();
                throw ex;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconUpdate != null)
                {
                    dconUpdate = null;
                }
                if (dtrUpdate != null)
                {
                    dtrUpdate = null;
                }
                if (objAuditTrail != null)
                {
                    objAuditTrail = null;
                }
            }
        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GenerateHashValueForSectionData
        Description   : Method is used to get the hash coded value for the data
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */

        public void GenerateHashValueForSectionData(string pstrTrialName, string pstrCRFObjectID, string pstrSectionID, string pstrVisitID, string pstrSectionName, string pstrVersionID, ref string strHashedString)
        {
            string strSectionType = string.Empty;
            string strSRESectionData = string.Empty;
            string strMRESectionData = string.Empty;
            string strMissingData = string.Empty;
            string strEntireSectionData = string.Empty;
            string strMRTableName = string.Empty;
            string strMRTableID = string.Empty;
            SectionManagement objSecMgmt = null;
            DataTable dtblSRESectionData = null;
            DataTable dtblMissing = null;
            DataTable dtblMRESectionData = null;

            try
            {
                objSecMgmt = new SectionManagement();
                dtblSRESectionData = new DataTable();
                dtblMissing = new DataTable();
                dtblMRESectionData = new DataTable();
                string strSRETableName = "CRF_" + pstrSectionName;
                objSecMgmt.GetSectionType(pstrTrialName, pstrSectionID, pstrVersionID, ref strSectionType);
                if (strSectionType == Convert.ToString(SectionType.SRE))
                {
                    objSecMgmt.GetSREData(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, strSRETableName, ref dtblSRESectionData, ref dtblMissing);
                }
                else
                {
                    
                    objSecMgmt.GetMRTableNameAndID(pstrTrialName,pstrSectionID,pstrVersionID,ref strMRTableName, ref strMRTableID);
                    objSecMgmt.GetMREData(pstrTrialName, pstrCRFObjectID, pstrVisitID, strMRTableName, string.Empty, ref dtblMRESectionData);
                }

                if (dtblMissing.Rows.Count > 0)
                {
                    for (int colCount = 0; colCount < dtblMissing.Columns.Count; colCount++)
                    {
                        if (strMissingData == string.Empty)
                        {
                            strMissingData = dtblMissing.Rows[0][colCount].ToString();
                        }
                        else
                            strMissingData = strMissingData + dtblMissing.Rows[0][colCount].ToString();
                    }
                }

                if (dtblSRESectionData.Rows.Count > 0)
                {
                    for (int colCount = 0; colCount < dtblSRESectionData.Columns.Count; colCount++)
                    {
                        if (strSRESectionData == string.Empty)
                        {
                            strSRESectionData = dtblSRESectionData.Rows[0][colCount].ToString();
                        }
                        else
                            strSRESectionData = strSRESectionData + dtblSRESectionData.Rows[0][colCount].ToString();
                    }
                }
                if (dtblMRESectionData.Rows.Count > 0)
                {
                    for (int colCount = 0; colCount < dtblMRESectionData.Columns.Count; colCount++)
                    {
                        if (strMRESectionData == string.Empty)
                        {
                            strMRESectionData = dtblMRESectionData.Rows[0][colCount].ToString();
                        }
                        else
                            strMRESectionData = strMRESectionData + dtblMRESectionData.Rows[0][colCount].ToString();
                    }
                }

                strEntireSectionData = strSRESectionData + strMissingData + strMRESectionData;
                GenerateHashCode(pstrTrialName, strEntireSectionData, ref strHashedString);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objSecMgmt != null)
                {
                    objSecMgmt = null;
                }
                if (dtblSRESectionData != null)
                {
                    dtblSRESectionData.Dispose();
                }
                if (dtblMissing != null)
                {
                    dtblMissing.Dispose();
                }
                if (dtblMRESectionData != null)
                {
                    dtblMRESectionData.Dispose();
                }

            }
        }
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateEsigInfo
        Description   : Method is used to update the esignature
        Author        : Bhavya D
        Arguments     : string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrSectionID, 
                    *      string pstrSectionName, string pstrVisitID, string pstrVersionId, string pstrESignStatus, 
                    *      string pstrEsignType, string pstrDeviceType, string pstrContext, string pstrAuditLogMsgSection, string pstrAuditLogECRF, string pstrESignature
        Returns       : bool
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateEsigInfo(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrSectionID, string pstrSectionName, string pstrVisitID, string pstrVersionID, string pstrESignStatus, string pstrEsignType, string pstrDeviceType, string pstrContext, string pstrAuditLogMsgSection, string pstrAuditLogECRF, string pstrESignature)
        {
            DBHelper objDBHelper = null;
            SectionManagement objSecMgmt = null;
            StringBuilder strQuery = null;
            bool blnStatus = false;
            string lstrDescription = string.Empty;
            string lstrCrfStatus = string.Empty;
            string lstrHashedString = string.Empty;
            string lstrEsigStatus = string.Empty;
            try
            {
                string strSCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(pstrTrialName);
                objSecMgmt = new SectionManagement();
                strQuery = new StringBuilder();
                strSCDateTime = TimeZoneUtility.GetUTC();

                if (pstrESignStatus == "Revoke")
                {
                    lstrEsigStatus = "RQ";
                    lstrCrfStatus = "Signature Required";
                }
                else
                {
                    lstrEsigStatus = "SD";
                    lstrCrfStatus = "Signed";
                }

                if (pstrEsignType == "SECTION")
                {
                    GenerateHashValueForSectionData(pstrTrialName, pstrCRFObjectID, pstrSectionID, pstrVisitID, pstrSectionName, pstrVersionID, ref lstrHashedString);

                    lstrDescription = pstrAuditLogMsgSection;
                    blnStatus = SignUnsignSection(pstrTrialName, pstrLanguage, pstrLoginID, "Sign", lstrEsigStatus, lstrHashedString, Convert.ToInt32(pstrCRFObjectID), Convert.ToInt32(pstrVisitID), Convert.ToInt32(pstrSectionID), lstrDescription, pstrDeviceType, pstrVersionID, pstrContext);
                }
                else
                {
                    lstrDescription = pstrAuditLogECRF;
                    blnStatus = SignSubject(pstrTrialName, pstrLanguage, pstrLoginID, lstrEsigStatus, lstrCrfStatus, Convert.ToInt32(pstrCRFObjectID), lstrDescription, pstrDeviceType, pstrVersionID, pstrESignature);
                }
            }
            catch (Exception ExUpdateEsigInfo)
            {
                AccLogHandler.LogPageException(pstrTrialName, ExUpdateEsigInfo);
            }
            return blnStatus;
        }
    }
}
