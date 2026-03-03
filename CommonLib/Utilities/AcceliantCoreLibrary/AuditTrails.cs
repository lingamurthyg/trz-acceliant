/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : AuditTrails.cs
Type : Business Object 
Description : This class is helps to do operations related to Audit Trails.
Author : Prabhakaran.K 
Copyright : Trianz
Current Version : 0.00
Created on : 10-Feb-2013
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
using Acceliant.GlobalizationHandler;

namespace Acceliant.CoreLibrary
{
    public class AuditTrails
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LogCRFAuditTrails
        Description : To enter Audit log for CRF
        Author : Prabhakaran.K
        Arguments : None
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void LogCRFAuditTrails(string pstrTrialName, string pstrLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID,
                                        string pstrFieldID, string pstrMRRowID, string pstrVersionID, string pstrLoginID,
                                        string pstrActionType, string pstrDeviceType, string pstrNewValue, string pstrOldValue,
                                        string pstrResourceID, string pstrComments, DBHelper pobjDBHelper, IDbTransaction pdbTrans)
        {
            string strSQL = string.Empty;
            string strQuery = string.Empty;
            string strResourceDesc = string.Empty;
            try
            {
                string strDataType = string.Empty;
                GlobalizationManager objGlobal = new GlobalizationManager();
                string strCurrentTime = TimeZoneUtility.GetUTC();
                string strDescription = objGlobal.GetResourceLabel(pstrLanguage, pstrResourceID, ref strResourceDesc);

                if(pstrNewValue.Contains("''") == false)
                    pstrNewValue = pstrNewValue != null ? pstrNewValue.Replace("'", "''") : string.Empty;
                if (pstrOldValue.Contains("''") == false)
                    pstrOldValue = pstrOldValue != null ? pstrOldValue.Replace("'", "''") : string.Empty;
                
                pstrComments = pstrComments != null ? pstrComments.Replace("'", "''") : string.Empty;

                strSQL = " INSERT INTO CRFAUDITTRAILS (TIMESTAMP, CRFOBJECTID,VISITID,SECTIONID,FIELDID, MR_ROWID, VERSIONID, LOGINID, ACTIONTYPE, DEVICETYPE, VALUE, OLDVALUE,";
                strSQL += " DESCRIPTION,COMMENTS) VALUES(";
                strSQL += "{0},";
                strSQL += "" + pstrCRFObjectID == string.Empty ? "NULL," : pstrCRFObjectID + ",";
                strSQL += "" + pstrVisitID == string.Empty ? "NULL," : pstrVisitID + ",";
                strSQL += "" + pstrSectionID == string.Empty ? "NULL," : pstrSectionID + ",";
                strSQL += "" + pstrFieldID == string.Empty ? "NULL," : pstrFieldID + ",";
                strSQL += "" + pstrMRRowID == string.Empty ? "NULL," : pstrMRRowID + ",";
                strSQL += "" + pstrVersionID == string.Empty ? "NULL," : pstrVersionID + ",";
                strSQL += "'" + pstrLoginID + "',";
                strSQL += "'" + pstrActionType + "',";
                strSQL += "'" + pstrDeviceType + "',";
                if (pstrFieldID != string.Empty)
                {
                    if (pstrMRRowID == "0" || pstrMRRowID == "")
                    {
                        strQuery = "SELECT DATATYPE from allfieldlist where sectionid = " + pstrSectionID + " and fieldid = " + pstrFieldID;
                        strDataType = Convert.ToString(pobjDBHelper.ExecuteScalar(strQuery));
                    }
                    else
                    {
                        strQuery = "SELECT COLUMNFIELDDATATYPE from allmrtablecolumndetails where tableid in (SELECT tableid from allmrtabledetails where sectionid = " + pstrSectionID + " ) and columnid = " + pstrFieldID;
                        strDataType = Convert.ToString(pobjDBHelper.ExecuteScalar(strQuery));
                    }
                }
                
                if (pstrFieldID != string.Empty && (strDataType == "I" || strDataType == "F"))
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSQL += "GetDecodeValue('" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "','" + pstrFieldID + "','" + pstrNewValue + "')," +
                                    "GetDecodeValue('" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "','" + pstrFieldID + "','" + pstrOldValue + "'),";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSQL += "dbo.GetDecodeValue('" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "','" + pstrFieldID + "','" + pstrNewValue + "')," +
                                    "dbo.GetDecodeValue('" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "','" + pstrFieldID + "','" + pstrOldValue + "'),";
                }
                else
                {
                    strSQL += "'" + pstrNewValue + "',";
                    strSQL += "'" + pstrOldValue + "',";
                }

                strSQL +="'" + strDescription + "'," +
                    "'" + pstrComments + "'"+
                    ")";

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = string.Format(strSQL, "to_date('" + strCurrentTime + "','mm-dd-yyyy HH24:MI:SS')");
                else
                    strSQL = string.Format(strSQL , "CONVERT(DATETIME,'" + strCurrentTime + "')");


                if (pobjDBHelper == null)
                {
                   
                    pobjDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                    pobjDBHelper.ExecuteNonQuery(strSQL, pdbTrans);
                }
                else
                    pobjDBHelper.ExecuteNonQuery(strSQL,pdbTrans);
            }
            catch (Exception ExLogCRFAuditTrails)
            {
                AccLogHandler.LogException(pstrTrialName + " : " + strSQL, ExLogCRFAuditTrails);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LogInCRFTrackAuditTrails
        Description : To enter Audit log for CRF Track Page status
        Author : R.SaravanaPerumal
        Arguments : 
        Returns : 
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void LogInCRFTrackAuditTrails(string pstrTrialName, string pstrCRFObjectID,string pstrVisitID, string pstrVisitName,string pstrSectionID, string pstrSectionName, string pstrPrevStatus, int pintActionType,string pstrActionStatus, string pstrLoginID, string pstrComments, string pstrPageNo, DBHelper pstrDBObject, IDbTransaction dtrTrans, ref bool blnStatus)
        {
            StringBuilder strQuery = null;
            string strUTCDateTime = null;
            try
            {
                strQuery = new StringBuilder();
                strUTCDateTime = TimeZoneUtility.GetUTC();
                strQuery.Length = 0;
                strQuery.Append("INSERT INTO CRFTRACKAUDITTRIALS( CRFOBJECTID,VISITID, VISITNAME, SECTIONID,SECTIONNAME, PREVSTATUS, ACTIONTYPE,ACTIONSTATUS,USERID, ACTIONDATE, APPLYDATE, COMMENTS, PAGENO) VALUES(");
                strQuery.Append("'" + pstrCRFObjectID + "',");
                strQuery.Append("'" + pstrVisitID + "',");
                strQuery.Append("'" + pstrVisitName + "',");
                strQuery.Append("'" + pstrSectionID + "',");
                strQuery.Append("'" + pstrSectionName + "',");
                strQuery.Append("'" + pstrPrevStatus + "',");
                strQuery.Append("'" + pintActionType + "',");
                strQuery.Append("'" + pstrActionStatus + "',");
                strQuery.Append("'" + pstrLoginID + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'), ");
                    strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'), ");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("convert(datetime,'" + strUTCDateTime + "'), ");
                    strQuery.Append("convert(datetime,'" + strUTCDateTime + "'), ");
                }
                strQuery.Append("'" + pstrComments + "',");
                strQuery.Append("'" + pstrPageNo + "'");
                strQuery.Append(")");

                int intResult = pstrDBObject.ExecuteNonQuery(strQuery.ToString(), dtrTrans);
                if (intResult != -1)
                    blnStatus = true;
                else
                    blnStatus = false;
            }
            catch (Exception ExLogInAuditTrials)
            {
                throw ExLogInAuditTrials;
            }
            finally
            {
                if (strQuery != null)
                {
                    strQuery = null;
                }
            }
        }

        /*
        -------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFieldAuditTrail
        Description : To Get field level audit trail entries
        Author : Prabhakaran.K
        Arguments : 
        Returns : 
        -------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetFieldAuditTrail(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID,
                            string pstrFieldID, string pstrMRRowID, ref DataTable pdtblFieldAuditTrail)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT * FROM (SELECT B.LASTNAME, B.FIRSTNAME, A.LOGINID, A.TIMESTAMP, A.DEVICETYPE,A.VERSIONID, A.OLDVALUE,A.VALUE,A.DESCRIPTION,A.COMMENTS, A.MR_ROWID,A.FIELDID FROM CRFAUDITTRAILS A," +
                                " CTUSER B WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID = '" + pstrSectionID + "' " +
                                " AND FIELDID IN(" + pstrFieldID + ") AND MR_ROWID='" + pstrMRRowID + "' AND A.LOGINID = B.LOGINID " +
                                " UNION " +
                                " SELECT B.LASTNAME, B.FIRSTNAME, A.LOGINID, A.TIMESTAMP, A.DEVICETYPE,A.VERSIONID, A.OLDVALUE,A.VALUE,A.DESCRIPTION,A.COMMENTS, A.MR_ROWID,A.FIELDID FROM CRFAUDITTRAILS A, EPRO_CTUSER B " +
                                " WHERE A.CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID = '" + pstrSectionID + "' " +
                                " AND FIELDID IN(" + pstrFieldID + ") AND MR_ROWID='" + pstrMRRowID + "' AND A.LOGINID = B.LOGINID " +
                                " ) AUDITTRAIL ORDER BY TIMESTAMP DESC ";
                pdtblFieldAuditTrail = objDBHelper.FillDataTable(strSQL);
            }
            catch(Exception exGetFieldAuditTrail)
            {
                AccLogHandler.LogException(pstrTrialName, exGetFieldAuditTrail);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAuditTrailForBulkPrint
        Description : To get Audit Trail for Bulk Print
        Author : R.SaravanaPerumal
        Arguments : pstrTrialName,pstrCRFObjectID,pstrTzdiff, ref dtblAuditTrail
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetAuditTrailForBulkPrint(string pstrTrialName, string pstrCRFObjectID, string pstrTzdiff, ref DataTable dtblAuditTrail)
        {
            DBHelper objDBHelper = null;
            string strSQL = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSQL = " SELECT  CTUSER.FIRSTNAME, CTUSER.LASTNAME,CRFAUDITTRAILS.LOGINID, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = strSQL + "TO_CHAR(TIMESTAMP+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = strSQL + "Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),108) ";

                strSQL += " AS TIMESTAMP,Crfaudittrails.Devicetype, Crfaudittrails.Versionid, Crfaudittrails.Crfobjectid,Allvisitlist.Visitname, Allsectionlist.Sectionlabel,";
                strSQL += " ALLFIELDLIST.FIELDNAME,CRFAUDITTRAILS.OLDVALUE,CRFAUDITTRAILS.VALUE,CRFAUDITTRAILS.DESCRIPTION,CRFAUDITTRAILS.COMMENTS,";
                strSQL += " CRFAUDITTRAILS.MR_ROWID FROM CTUSER INNER JOIN CRFAUDITTRAILS ON CTUSER.LOGINID =  CRFAUDITTRAILS.LOGINID LEFT OUTER JOIN ALLVISITLIST";
                strSQL += " ON ALLVISITLIST.VISITID = CRFAUDITTRAILS.VISITID AND ALLVISITLIST.VERSIONID = CRFAUDITTRAILS.VERSIONID LEFT OUTER JOIN ALLSECTIONLIST";
                strSQL += " ON ALLSECTIONLIST.SECTIONID = CRFAUDITTRAILS.SECTIONID AND ALLSECTIONLIST.VERSIONID = CRFAUDITTRAILS.VERSIONID ";
                strSQL += " LEFT OUTER JOIN ALLFIELDLIST ON ALLFIELDLIST.FIELDID = CRFAUDITTRAILS.FIELDID AND ";
                strSQL += " Allfieldlist.Sectionid = Crfaudittrails.Sectionid And Allfieldlist.Versionid = Crfaudittrails.Versionid ";
                strSQL += " WHERE CRFAUDITTRAILS.CRFOBJECTID='" + pstrCRFObjectID + "' ORDER BY TIMESTAMP DESC";
                dtblAuditTrail = objDBHelper.FillDataTable(strSQL);
            }
            catch(Exception ex)
            {
                AccLogHandler.LogServiceException(pstrTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

    }
}
