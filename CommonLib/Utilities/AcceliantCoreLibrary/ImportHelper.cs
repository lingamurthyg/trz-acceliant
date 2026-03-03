/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : UTBImport
File Name : ImportHelper.cs
Type : Helper Class 
Description : This class is used to Help the VerifyData and SubmitData functionalities.
Author : Balamurugan Velu
Copyright : Trianz
Current Version : 0.00
Created on : 10-Oct-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using Acceliant;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.EventHandler;

namespace Acceliant.CoreLibrary
{
    public class ImportHelper
    {
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strConnection = string.Empty;
        const string strOracle = "ORACLE";
        const string strSqlServer = "SQLSERVER";

        DBHelper objDBHelper = null;
        DataTable dtblImportTable = null;
        public ImportHelper(string pstrTrialName, string pstrLoginID)
        {
            strTrialName = pstrTrialName;
            strLoginID = pstrLoginID;
            objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
            dtblImportTable = new DataTable();
            strConnection = DataHandler.Configuration.DefaultConnection;
        }

        #region Common For Verification and Submission
        // Verify Related Functionalities
        /*
       --------------------------------------------------------------------
       Function Name    : GetSiteDetails
       Description      : This method used to Get the Site Details for the given Site
       Author           : Balamurugan Velu
       Arguments        : pstrSite
       Returns          : DataRow
       --------------------------------------------------------------------
       */
        public DataRow GetSiteDetails(string pstrSite, ref string strError)
        {
            try
            {
                string strquery = "SELECT DISTINCT(B.SITEID),B.SITECRFVERSION, B.SITEIDENTIFIER, B.STATUS,B.SITETYPE FROM CTUSERSITE A, SITE B,CTUSER C ";
                strquery += "WHERE A.LOGINID = '" + strLoginID + "' AND B.SITEIDENTIFIER = '" + pstrSite + "' AND A.LOGINID = C.LOGINID AND C.ISACTIVE = 1 AND ";
                strquery += "((A.SITEID = B.SITEID AND A.SITEID <> -10000) OR (A.SITEID = -10000))";
                DataTable dtblTemp = new DataTable();
                dtblTemp = objDBHelper.FillDataTable(strquery);
                if (dtblTemp.Rows.Count <= 0)
                {
                    strError = "User not associated with site";
                    return null;
                }
                DataRow dtRow = dtblTemp.Rows[0];
                return dtRow;
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException(strTrialName, excp);
                return null;
            }
        }

        /*
       --------------------------------------------------------------------
       Function Name    : GetSubjectDetails
       Description      : This method used to Get the Subject Details for the given pstrSubject
       Author           : Balamurugan Velu
       Arguments        : pstrSiteID, pstrSubject,pstrFormFlow
       Returns          : DataRow
       --------------------------------------------------------------------
       */
        public DataRow GetSubjectDetails(string pstrSiteID, string pstrSubject,string pstrFormFlow, ref string strError)
        {
            string strquery = string.Empty;
            try
            {
                if(pstrFormFlow.ToUpper() != "YES")
                    strquery = "SELECT DISTINCT CRFOBJECTID,SUBJECTID, STATUS, SITEID, LOCKSTATUS,ESIGSTATUS FROM CRFDATA WHERE SITEID = '" + pstrSiteID + "' AND SUBJECTID = '" + pstrSubject + "'";
                else
                    strquery = "SELECT DISTINCT CRFOBJECTID,SCREENINGID, STATUS, SITEID, LOCKSTATUS,ESIGSTATUS FROM CRFDATA WHERE SITEID = '" + pstrSiteID + "' AND SCREENINGID = '" + pstrSubject + "'";

                dtblImportTable = objDBHelper.FillDataTable(strquery);
                if (dtblImportTable.Rows.Count <= 0)
                {
                    strError = "Subject not present";
                    return null;
                }
                DataRow dtRow = dtblImportTable.Rows[0];
                strError = "SUCCESS";
                return dtRow;
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException(strTrialName, excp);
                return null;
            }
        }

        /*
        --------------------------------------------------------------------
        Function Name    : GetSubjectDetails
        Description      : This method used to Get the Visit Details for the given VisitID
        Author           : Balamurugan Velu
        Arguments        : pstrCRFObjectID, pstrVisitID
        Returns          : DataRow
        --------------------------------------------------------------------
        */
        public DataRow GetVisitDetails(string pstrCRFObjectID, string pstrVisitID, ref string strError)
        {
            try
            {
                string strquery = "SELECT A.CRFOBJECTID,A.VISITID,A.STATUS,A.LOCKSTATUS FROM CRFVISITS A , CRFDATA B WHERE A.CRFOBJECTID = B.CRFOBJECTID  AND A.CRFOBJECTID = '" + pstrCRFObjectID + "' AND A.VISITID = '" + pstrVisitID + "'";
                dtblImportTable = objDBHelper.FillDataTable(strquery);
                if (dtblImportTable.Rows.Count <= 0)
                {
                    strError = "No Visit Details";
                    return null;
                }
                DataRow dtRow = dtblImportTable.Rows[0];
                strError = "SUCCESS";
                return dtRow;
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException(strTrialName, excp);
                return null;
            }
        }

        /*
        --------------------------------------------------------------------
        Function Name    : VerifyImportSection
        Description      : This method used to Verify the Importing Section
        Author           : Balamurugan Velu
        Arguments        : pstrSiteType, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrSectionName, pstrHeaderSectionName, pstrInFormFlow
        Returns          : string
        --------------------------------------------------------------------
        */
        public string VerifyImportSection(string pstrSiteType, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSectionName, string pstrHeaderSectionName, string pstrInFormFlow, ref string pstrSectionStatus)
        {
            string strquery = "";
            try
            {
                strquery = "SELECT ISCURRENT, STATUS, CRFTRACKPAGESTATUS, PASSSTATUS, LOCKSTATUS, ESIGSTATUS,MONITORSTATUS FROM CRFVISITSECTIONS ";
                strquery = strquery + string.Format("WHERE CRFOBJECTID = {0} AND VISITID = {1} AND SECTIONID = {2}", pstrCRFObjectID, pstrVisitID, pstrSectionID);
                dtblImportTable = objDBHelper.FillDataTable(strquery);

                
                //Verifying Section Existence, bvelu, Aug 08,2013
                if (dtblImportTable.Rows.Count <= 0)
                {
                    pstrSectionStatus = "Section does not exist";
                    return "FAILURE";
                }
                else
                {
                    //Section is Existence, but verify all Status
                    string SectionStatus = dtblImportTable.Rows[0]["STATUS"].ToString();
                    string lockStatus = dtblImportTable.Rows[0]["LOCKSTATUS"].ToString();
                    string MonitorStatus = dtblImportTable.Rows[0]["MONITORSTATUS"].ToString();
                    string ESigStatus = dtblImportTable.Rows[0]["ESIGSTATUS"].ToString();
                    string isCurrent = dtblImportTable.Rows[0]["ISCURRENT"].ToString();

                    if (SectionStatus == "H")   //Deleted
                    {
                        pstrSectionStatus = "Section is deleted";
                        return "FAILURE";
                    }

                    if (lockStatus == "L")      //Locked
                    {
                        pstrSectionStatus = "Section is locked";
                        return "FAILURE";
                    }

                    if (MonitorStatus == "M")   //Monitored
                    {
                        pstrSectionStatus = "Section is monitored";
                        return "FAILURE";
                    }

                    if (pstrSiteType == "E")  //For EDC Subject
                    {
                        if (ESigStatus == "SD")
                        {
                            pstrSectionStatus = "Section is esigned";
                            return "FAILURE";
                        }
                        if (pstrInFormFlow == "YES")
                        {
                            if (isCurrent != "0")
                            {
                                if (SectionStatus != "C" && SectionStatus != "I")
                                {
                                    pstrSectionStatus = "Not the current section";
                                    return "FAILURE";
                                }
                            }
                        }
                    }
                    else if (pstrSiteType == "P")     //For Paper Subject
                    {
                        if (dtblImportTable.Rows[0]["CRFTRACKPAGESTATUS"].ToString().Length <= 0)
                        {
                            pstrSectionStatus = "Section not received";
                            return "FAILURE";
                        }
                        if ((string)dtblImportTable.Rows[0]["PASSSTATUS"].ToString() == "O")
                        {
                            pstrSectionStatus = "Section is one pass completed";
                            return "FAILURE";
                        }
                        if (SectionStatus == "N")
                        {
                            string VisitLockStatus = "A";
                            //Get VisitLockStatus from CRFVISITS
                            if (VisitLockStatus == "A")
                            {
                                pstrSectionStatus = "Section is part of cancel visit";
                                return "FAILURE";
                            }
                        }

                        if (pstrHeaderSectionName != "")
                        {
                            strquery = string.Format("SELECT COUNT(*) FROM CRF_{0} WHERE CRFOBJECTID = {1} AND VISITID = 99 AND SECTIONID = 0", pstrHeaderSectionName, pstrCRFObjectID);
                            int intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strquery));
                            if (intCount == 0)
                            {
                                pstrSectionStatus = "Track Header not defined";
                                return "FAILURE";
                            }
                        }
                    }

                }

                //Verifying whether any field in the section is locked or not. //bvelu, Aug 07,2013.
                strquery = string.Format("SELECT COUNT(*) AS CNT FROM FIELDLOCK WHERE CRFOBJECTID = {0} AND VISITID = {1} AND SECTIONID = {2} AND LOCKSTATUS = 'L'", pstrCRFObjectID, pstrVisitID, pstrSectionID);
                int intCntVisitFields = Convert.ToInt32(objDBHelper.ExecuteScalar(strquery));
                if (intCntVisitFields > 0)
                {
                    pstrSectionStatus = "Fields in the section are locked";
                    return "FAILURE";
                }

                strquery = "SELECT COUNT(*) FROM CRF_" + pstrSectionName.Trim() + " WHERE  CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID;
                int intCntCRF = Convert.ToInt32(objDBHelper.ExecuteScalar(strquery));
                if (intCntCRF == 0)
                {
                    pstrSectionStatus = "Data does not exist for section";
                    return "SUCCESS";
                }
                else
                {
                    pstrSectionStatus = "Data exist for section";
                    return "SUCCESS";
                }
            }
            catch (Exception excp)
            {
                string strEx = " Exception in VerifyImportSection - " + excp.ToString();
                AccLogHandler.LogException(strTrialName, excp);
                return strEx;
            }
        }

        /*
        --------------------------------------------------------------------
        Function Name    : GetRowIDStatus
        Description      : This method used to Get the RowID Status
        Author           : Balamurugan Velu
        Arguments        : pstrTableName, pstrSite, pstrSubject, pstrVisit, pstrSection, pstrRow
        Returns          : string
        --------------------------------------------------------------------
        */
        public string GetRowIDStatus(string pstrTableName, string pstrSite, string pstrSubject, string pstrVisit, string pstrSection, string pstrRow, ref string pstrRowIDStatus)
        {
            string strquery = "";
            try
            {
                strquery = string.Format("SELECT COUNT(*) FROM {0} WHERE CRFOBJECTID = {1} AND VISITID = {2} AND  SECTIONID = {3} AND ROW_ID = {4} AND DELETED ='N' ", pstrTableName, pstrSubject, pstrVisit, pstrSection, pstrRow);
                
                int intTempCnt = Convert.ToInt32(objDBHelper.ExecuteScalar(strquery));

                //Verifying Section Existence, bvelu, Aug 08,2013
                if (intTempCnt > 0)
                {
                    pstrRowIDStatus = "MRRowid  exist";
                    return "SUCCESS";
                }
                else
                {
                    pstrRowIDStatus = "MRRowid does not exist";
                    return "SUCCESS";
                }
            }
            catch (Exception excp)
            {
                string strEx = "Execption in GetRowIDStatus - " + excp.ToString();
                AccLogHandler.LogException(strTrialName, excp);
                return strEx;
            }
        }
        /*
       --------------------------------------------------------------------
       Function Name    : IsPureMRE
       Description      : This method used to verify the Section is pure mre or not
       Author           : Balamurugan Velu
       Arguments        : pstrTableName, pstrSite, pstrSubject, pstrVisit, pstrSection, pstrRow
       Returns          : string
       --------------------------------------------------------------------
       */
        public int GetSRECountForSection(long plSectionID,long plVersionID)
        {
            string strquery = "";
            try
            {
                //SELECT COUNT(*) from allfieldlist where sectionid  = 11 and datatype <> 'M' and versionid = 1
                strquery = string.Format("SELECT COUNT(*) from allfieldlist where sectionid = {0} and datatype <> 'M' and versionid = {1}", plSectionID, plVersionID);

                int intTempCnt = Convert.ToInt32(objDBHelper.ExecuteScalar(strquery));
                return intTempCnt;
            }
            catch (Exception excp)
            {
                string strEx = "Execption in GetSRECountForSection - " + excp.ToString();
                return -1;
            }
        }
        #endregion

        #region Importing CRF related functions, bvelu

        /*
        ---------------------------------------------------------------------------------------------------------------------------
        Function Name    : UpdateQueryForImport
        Description      : This method used to Update Query status for the Import
        Author           : Balamurugan Velu
        Arguments        : pstrSubjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrMRRowID, pstrMRPage, pstrSiteType
        Returns          : string
        ---------------------------------------------------------------------------------------------------------------------------
        */
        public string UpdateQueryForImport(string pstrSubjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrMRRowID, string pstrMRPage, string pstrSiteType)
        {
            
            string strUpdateSQL = string.Empty;
            string o_Error = string.Empty;
            try
            {
                string strquery = string.Format("SELECT A.QUERYID,A.STATUS FROM QUERYMASTER A,QUERYDETAILS B WHERE B.SECTIONID = {0} AND B.CRFOBJECTID = {1} AND B.VISITID = {2} AND  ", pstrSectionID, pstrSubjectID, pstrVisitID);
                strquery = strquery + " A.QUERYID = B.QUERYID  AND A.STATUS NOT IN ('F','J') ";

                dtblImportTable = objDBHelper.FillDataTable(strquery);
                if (dtblImportTable.Rows.Count <= 0)
                {
                    o_Error = "UpdateQueryForImport - No data";
                    return o_Error;
                }

                foreach (DataRow dtRow in dtblImportTable.Rows)
                {
                    if (dtRow["STATUS"] != System.DBNull.Value && dtRow["STATUS"].ToString().Length > 0)
                    {
                        string newStatus = "";
                        string status = dtRow["STATUS"].ToString();
                        string queryID = dtRow["QUERYID"].ToString();

                        if (pstrSiteType == "P")
                        {
                            if (status == "A" || status == "Q" || status == "D" || status == "U" || status == "S" || status == "B")
                                newStatus = "S";
                            else if (status == "M" || status == "P")
                                newStatus = "J";
                        }
                        else
                        {
                            if (status == "A" || status == "P" || status == "U" || status == "R" || status == "S" || status == "B")
                                newStatus = "S";
                        }

                        if (newStatus.Length > 0)
                        {
                            strquery = "UPDATE QUERYMASTER SET STATUS = '" + newStatus + "' WHERE QUERYID = " + queryID;
                            int sta = objDBHelper.ExecuteNonQuery(strquery);
                            if (sta == 1)
                            {
                                strUpdateSQL = "INSERT INTO QUERYTRAILS(TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) ";
                                strUpdateSQL += " VALUES( ";
                                string tempDate = System.DateTime.Now.ToString("MM-dd-yyyy HH:mm:ss");

                                if (strConnection.Equals(strOracle))
								    strUpdateSQL += "TO_DATE('" + tempDate + "','MM-DD-YYYY HH24:MI:SS'), '";
                                if (strConnection.Equals(strSqlServer))
                                    strUpdateSQL += "CONVERT(DATETIME,'" + tempDate + "',110), '";

                                strUpdateSQL += queryID;
                                strUpdateSQL += "','Query Closed','Query closed during Import','System')";
                                objDBHelper.ExecuteNonQuery(strUpdateSQL);
                                strUpdateSQL = "";
                            }
                        }
                    }
                }

                return o_Error;
            }
            catch (Exception excp)
            {
                o_Error = "UpdateQueryForImport - Error Occured " + excp.ToString();
                AccLogHandler.LogException(strTrialName, excp);
                return o_Error;
            }
        }

        /*
        ---------------------------------------------------------------------------------------------------------------------------
        Function Name    : GetHeaderSectionName
        Description      : This method used to Get the Header Section name
        Author           : Balamurugan Velu
        Arguments        : pstrTrialName, pstrVersionId
        Returns          : void
        ---------------------------------------------------------------------------------------------------------------------------
        */
        public void GetHeaderSectionName(string pstrTrialName, string pstrVersionId, ref string pstrHeaderSectionName)
        {
            DBHelper objDBHelper = null;
            string strQuery = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery = "SELECT SECTIONNAME FROM ALLSECTIONLIST WHERE SECTIONID = 0 AND VERSIONID = " + pstrVersionId;
                pstrHeaderSectionName = objDBHelper.ExecuteScalar(strQuery).ToString();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        /*
        ---------------------------------------------------------------------------------------------------------------------------
        Function Name    : GetFollowupVisitID
        Description      : This method used to Get the Followup Visit ID
        Author           : Balamurugan Velu
        Arguments        : pstrCRFObjectID, pstrVisitName
        Returns          : bool
        ---------------------------------------------------------------------------------------------------------------------------
        */
        public bool GetFollowupVisitID(string pstrCRFObjectID, string pstrVisitName, ref string pstrVisitID)
        {
            string strquery = string.Empty;
            try
            {
                strquery = "SELECT VISITID FROM CRFVISITS WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' and UPPER(VISITNAME) = '" + pstrVisitName.ToUpper() + "'";
                pstrVisitID = Convert.ToString(objDBHelper.ExecuteScalar(strquery));
                return true;
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException(strTrialName, excp);
                return false;
            }
        }

        /*
        ---------------------------------------------------------------------------------------------------------------------------
        Function Name    : GetCRFObjectID
        Description      : This method used to Get the CRFObjectid for the given SubjectID or ScreeningID
        Author           : Balamurugan Velu
        Arguments        : pstrSubjectID, pstrVersionID,pstrFormFlow
        Returns          : bool
        ---------------------------------------------------------------------------------------------------------------------------
        */
        public bool GetCRFObjectID(string pstrSubjectID, string pstrVersionID,string pstrFormFlow, ref long plCRFObjectID)
        {
            string strquery = string.Empty;
            try
            {
                if(pstrFormFlow.ToUpper() != "YES")
                    strquery = "SELECT CRFOBJECTID FROM CRFDATA WHERE SUBJECTID = '" + pstrSubjectID + "' AND VERSIONID = " + pstrVersionID + "";
                else
                    strquery = "SELECT CRFOBJECTID FROM CRFDATA WHERE SCREENINGID = '" + pstrSubjectID + "' AND VERSIONID = " + pstrVersionID + "";
                plCRFObjectID = Convert.ToInt64(objDBHelper.ExecuteScalar(strquery));
                return true;
            }
            catch (Exception excp)
            {
                plCRFObjectID = 0;
                AccLogHandler.LogException(strTrialName, excp);
                return false;
            }
        }

        /*
        ---------------------------------------------------------------------------------------------------------------------------
        Function Name    : InsertImportDataDetails
        Description      : This method used to Insert the Import Data Details
        Author           : Balamurugan Velu
        Arguments        : pstrImportID, pstrVisitID,pstrSectionID,pstrCrfObjectId
        Returns          : string
        ---------------------------------------------------------------------------------------------------------------------------
        */
        public string InsertImportDataDetails(string pstrImportID, string pstrVisitID, string pstrSectionID, string pstrCrfObjectId)
        {
            string strquery = string.Empty;
            try
            {
                strquery = "INSERT INTO IMPORTDATAIDENTITY (IMPORTID, VISITID, SECTIONID,CRFOBJECTID ) VALUES (";
                strquery = strquery + pstrImportID + "," + pstrVisitID + "," + pstrSectionID + "," + pstrCrfObjectId + ")";
                objDBHelper.ExecuteNonQuery(strquery);
                return "SUCCESS";
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException(strTrialName, excp);
                string o_Error = " Exception in InsertImportDataDetails - " + excp.ToString();
                return o_Error;
            }
        }

        /*
        ---------------------------------------------------------------------------------------------------------------------------
        Function Name    : CreateImportLogs
        Description      : This method used to Create the Import Logs
        Author           : Balamurugan Velu
        Arguments        : pstrCrfObjectId,pstrVisitID,pstrSectionID,pstrImportJobID
        Returns          : string
        ---------------------------------------------------------------------------------------------------------------------------
        */
        public string CreateImportLogs(string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrImportJobID, string pstrEOF)
        {
            string o_Error = "";
            string strquery = string.Empty;
            try
            {
                strquery = string.Format("SELECT COUNT(*) AS CNT FROM CRFIMPORTLOG WHERE CRFOBJECTID={0}" +
                    " AND VISITID = {1} AND SECTIONID={2} AND IMPORTJOBID={3}", pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrImportJobID);


                long l_visitSec = Convert.ToInt64(objDBHelper.ExecuteScalar(strquery));
                if (l_visitSec == 0)
                {
                    strquery = string.Format("INSERT INTO CRFIMPORTLOG (CRFOBJECTID,IMPORTJOBID,VISITID,SECTIONID,TRIALNAME)" +
                        " VALUES ({0},{1},{2},{3},{4})", pstrCRFObjectID, pstrImportJobID, pstrVisitID, pstrSectionID, "'" + strTrialName + "'");

                    objDBHelper.ExecuteNonQuery(strquery);
                }
                o_Error = string.Empty;
                return "SUCCESS";
            }
            catch (Exception excp)
            {
                o_Error = "Exception in ImportedSubjects - " + excp.ToString();
                AccLogHandler.LogException(strTrialName, excp);
                return o_Error;
            }
        }

        /*
        ---------------------------------------------------------------------------------------------------------------------------
        Function Name    : CheckMRRowCount
        Description      : This method used to Check MR Row Count
        Author           : Balamurugan Velu
        Arguments        : pstrMRTableName,pstrCRFObjectID
        Returns          : bool
        ---------------------------------------------------------------------------------------------------------------------------
        */
        public bool CheckMRRowCount(string pstrMRTableName, string pstrCRFObjectID)
        {
            bool blnreturn = false;
            string StrSections = string.Empty;

            StringBuilder StrQuery = new StringBuilder();
            StrQuery.Append("SELECT COUNT(ROW_ID) AS CNT FROM " + pstrMRTableName);
            StrQuery.Append(" WHERE CRFOBJECTID=" + pstrCRFObjectID);

            try
            {
                int intRowCnt = Convert.ToInt32(objDBHelper.ExecuteScalar(StrQuery.ToString()));
                if (intRowCnt >= 1000)
                    blnreturn = true;
                else
                    blnreturn = false;

                return blnreturn;
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException(strTrialName, excp);
                return true;
            }
        }
        #endregion

        /*
        --------------------------------------------------------------------
        Function Name    : GetImportMapPath
        Description      : This method used to Get the Import Map Path
        Author           : Balamurugan Velu
        Arguments        : pstrTrialName
        Returns          : void
        --------------------------------------------------------------------
        */
        public void GetImportMapPath(string pstrTrialName, ref string pstrImportMapPath)
        {
            string strBasePath = string.Empty;
            try
            {
                CTAdmin objAdmin = new CTAdmin();
                strBasePath = objAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strBasePath = strBasePath + pstrTrialName + "\\ImportData";
                pstrImportMapPath = strBasePath;
            }
            catch (Exception ExGetXMLDeploymentPath)
            {
                pstrImportMapPath = "";
                AccLogHandler.LogException(pstrTrialName, ExGetXMLDeploymentPath);
            }
            finally
            {
            }
        }
    }
}
