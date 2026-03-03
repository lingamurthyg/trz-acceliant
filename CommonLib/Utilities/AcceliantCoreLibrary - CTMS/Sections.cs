/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Sections.cs
Type : Business Object 
Description : This class is helps to do operations related to CRF sections.
Author : Prabhakaran.K 
Copyright : Trianz
Current Version : 0.00
Created on : 12-Jul-2013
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
using Acceliant.ExpressionEvalutor;

namespace Acceliant.CoreLibrary
{
    public class SectionManagement
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

  #region DeleteUndeleteSection
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteUndeleteSection
        Description : To delete the section details by moving it to respective _DELETE TABLE
        Author : R.SaravanaPerumal
        Arguments : string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSectionName, string pstrComments, string pstrDescription, string pstrLogComments, string pstrVersionID, string pstrFlag, string pstrType, string pstrSectionType, string pstrDeleteType, IDbTransaction dtrUpdate, ref bool blnStatus
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void DeleteUndeleteSection(string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSectionName, string pstrVersionID, string pstrSiteType, string pstrSectionType, string pstrDeleteType, string pstrOperFlag, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, ref bool blnStatus)
        {
            string strSQL = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            string strHeaderSecName = string.Empty;
            string strMRETableName = string.Empty;
            string strMRETableID = string.Empty;
            int intCount = 0;
            try
            {   // Move the CRF_SECTION table details to CRF_SECTION_DELETE table
                if (pstrOperFlag == "Delete")
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(CRFOBJECTID) FROM CRF_" + pstrSectionName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID);
                    intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(),dtrUpdate));

                    if (intCount > 0)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("DELETE FROM CRF_" + pstrSectionName + "_DELETE  WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CRF_" + pstrSectionName + "_DELETE SELECT * FROM CRF_" + pstrSectionName + " WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                    if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                else
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CRF_" + pstrSectionName + " SELECT * FROM CRF_" + pstrSectionName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                    if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                    if (pstrSiteType == "P")
                    {
                        if (pstrSectionID != "0")
                        {
                            strQuery.Length = 0;
                            strQuery.Append("INSERT INTO CRF_" + pstrSectionName + "_PASS SELECT * FROM CRF_" + pstrSectionName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                            if (pstrDeleteType == "Visit")
                                strQuery.Append(" AND VISITID = " + pstrVisitID);
                            pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        }                        
                    }
                }
                

                // Delete the main section data after moving the data to delete table
                strQuery.Length = 0;
                if (pstrOperFlag == "Delete")
                {
                    strQuery.Append("DELETE FROM CRF_" + pstrSectionName + "  WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                    if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    strQuery.Length = 0;
                    if (pstrSiteType == "P")
                    {
                        strQuery.Append("DELETE FROM CRF_" + pstrSectionName + "_PASS WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        if (pstrDeleteType == "Visit")
                            strQuery.Append(" AND VISITID = " + pstrVisitID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }
                }
                else
                {
                    strQuery.Append("DELETE FROM CRF_" + pstrSectionName + "_DELETE  WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                    if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }

                // If section type MRE/PUREMRE
                if (pstrSectionType == "MRE" || pstrSectionType == "PUREMRE")
                {
                    GetMRTableNameAndID(pstrTrialName, pstrSectionID, pstrVersionID, ref strMRETableName, ref strMRETableID);
                    strQuery.Length = 0;
                    if (pstrOperFlag == "Delete")
                    {
                        intCount=0;
                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(CRFOBJECTID) FROM " + strMRETableName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID);
                        intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(),dtrUpdate));

                        if (intCount > 0)
                        {
                            strQuery.Length = 0;
                            strQuery.Append("DELETE FROM " + strMRETableName + "_DELETE  WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                            strQuery.Append(" AND VISITID = " + pstrVisitID);
                            pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        }

                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO " + strMRETableName + "_DELETE SELECT * FROM " + strMRETableName + " WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        if (pstrDeleteType == "Visit")
                            strQuery.Append(" AND VISITID = " + pstrVisitID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }
                    else
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO " + strMRETableName + " SELECT * FROM " + strMRETableName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        if (pstrDeleteType == "Visit")
                            strQuery.Append(" AND VISITID = " + pstrVisitID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);


                        if (pstrSiteType == "P")
                        {
                            strQuery.Length = 0;
                            strQuery.Append("INSERT INTO " + strMRETableName + "_PASS SELECT * FROM " + strMRETableName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                            if (pstrDeleteType == "Visit")
                                strQuery.Append(" AND VISITID = " + pstrVisitID);
                            pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        }
                    }

                    strQuery.Length = 0;
                    if (pstrOperFlag == "Delete")
                    {
                        strQuery.Append("DELETE FROM " + strMRETableName + " WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        if (pstrDeleteType == "Visit")
                            strQuery.Append(" AND VISITID = " + pstrVisitID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                        strQuery.Length = 0;
                        if (pstrSiteType == "P")
                        {
                            strQuery.Append("DELETE FROM " + strMRETableName + "_PASS WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                            if (pstrDeleteType == "Visit")
                                strQuery.Append(" AND VISITID = " + pstrVisitID);
                            pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        }
                    }
                    else
                    {
                        strQuery.Append("DELETE FROM " + strMRETableName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        if (pstrDeleteType == "Visit")
                            strQuery.Append(" AND VISITID = " + pstrVisitID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }
                }

                //if (pstrSiteType == "P")
                //{
                //    // Delete the main section data after moving the data to delete table
                //    strSQL = string.Empty;
                //    strSQL = "SELECT SECTIONNAME FROM ALLSECTIONLIST WHERE SECTIONID = 0";
                //    strHeaderSecName = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL));
                //    strQuery.Length = 0;
                //    if (pstrOperFlag == "Delete")
                //    {
                //        intCount = 0;
                //        strQuery.Length = 0;
                //        strQuery.Append("SELECT COUNT(CRFOBJECTID) FROM CRF_" + strHeaderSecName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID);
                //        intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(),dtrUpdate));

                //        if (intCount > 0) 
                //        {
                //            strQuery.Length = 0;
                //            strQuery.Append("DELETE FROM CRF_" + strHeaderSecName + "_DELETE  WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                //            strQuery.Append(" AND VISITID = " + pstrVisitID);
                //            pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                //        }

                //        strQuery.Length = 0;
                //        strQuery.Append("INSERT INTO CRF_" + strHeaderSecName + "_DELETE SELECT * FROM CRF_" + strHeaderSecName + " WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                //        if (pstrDeleteType == "Visit")
                //            strQuery.Append(" AND VISITID = " + pstrVisitID);
                //        else if (pstrDeleteType == "Section")
                //            strQuery.Append(" AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID);
                //        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                //    }
                //    else
                //    {
                //        strQuery.Length = 0;
                //        strQuery.Append("INSERT INTO CRF_" + strHeaderSecName + " SELECT * FROM CRF_" + strHeaderSecName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                //        if (pstrDeleteType == "Visit")
                //            strQuery.Append(" AND VISITID = " + pstrVisitID);
                //        else if (pstrDeleteType == "Section")
                //            strQuery.Append(" AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID);
                //        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                //        if (pstrSiteType == "P")
                //        {
                //            strQuery.Length = 0;
                //            strQuery.Append("INSERT INTO CRF_" + strHeaderSecName + "_PASS SELECT * FROM CRF_" + strHeaderSecName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                //            if (pstrDeleteType == "Visit")
                //                strQuery.Append(" AND VISITID = " + pstrVisitID);
                //            else if (pstrDeleteType == "Section")
                //                strQuery.Append(" AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID);
                //            pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                //        }

                //    }
                    
                    
                //    strQuery.Length = 0;
                //    if (pstrOperFlag == "Delete")
                //    {
                //        strQuery.Append("DELETE FROM CRF_" + strHeaderSecName + " WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                //        if (pstrDeleteType == "Visit")
                //            strQuery.Append(" AND VISITID = " + pstrVisitID);
                //        else if (pstrDeleteType == "Section")
                //            strQuery.Append(" AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID);
                //        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                //        strQuery.Length = 0;
                //        if (pstrSiteType == "P")
                //        {
                //            strQuery.Append("DELETE FROM CRF_" + strHeaderSecName + "_PASS WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                //            if (pstrDeleteType == "Visit")
                //                strQuery.Append(" AND VISITID = " + pstrVisitID);
                //            else if (pstrDeleteType == "Section")
                //                strQuery.Append(" AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID);
                //            pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                //        }
                //    }
                //    else
                //    {
                //        strQuery.Append("DELETE FROM CRF_" + strHeaderSecName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                //        if (pstrDeleteType == "Visit")
                //            strQuery.Append(" AND VISITID = " + pstrVisitID);
                //        else if (pstrDeleteType == "Section")
                //            strQuery.Append(" AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID);
                //        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                //    }
                //}

                // Move from CRFMISSINGFIELDS details
                strQuery.Length = 0;
                if (pstrOperFlag == "Delete")
                {
                    intCount = 0;
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(CRFOBJECTID) FROM CRFMISSINGFIELDS_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID);
                    intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(),dtrUpdate));

                    if (intCount > 0)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("DELETE FROM CRFMISSINGFIELDS_DELETE  WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }
                    strQuery.Length = 0;

                    strQuery.Append("INSERT INTO CRFMISSINGFIELDS_DELETE (CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE) SELECT CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE FROM CRFMISSINGFIELDS WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                    if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                    else if (pstrDeleteType == "Section")
                        strQuery.Append(" AND SECTIONID = " + pstrSectionID);

                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                else
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CRFMISSINGFIELDS (CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE) SELECT CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE FROM CRFMISSINGFIELDS_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                    if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                    else if (pstrDeleteType == "Section")
                        strQuery.Append(" AND SECTIONID = " + pstrSectionID);

                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                    if (pstrSiteType == "P")
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO CRFMISSINGFIELDS_PASS (CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE) SELECT CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE FROM CRFMISSINGFIELDS_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        if (pstrDeleteType == "Visit")
                            strQuery.Append(" AND VISITID = " + pstrVisitID);
                        else if (pstrDeleteType == "Section")
                            strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }
                }


                

                // Delete from CRFMISSINGFIELDS table
                strQuery.Length = 0;
                if (pstrOperFlag == "Delete")
                {
                    strQuery.Append("DELETE FROM CRFMISSINGFIELDS WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                    if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                    else if (pstrDeleteType == "Section")
                        strQuery.Append(" AND SECTIONID = " + pstrSectionID);

                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    strQuery.Length = 0;
                    if (pstrSiteType == "P")
                    {
                        strQuery.Append("DELETE FROM CRFMISSINGFIELDS_PASS WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        if (pstrDeleteType == "Visit")
                            strQuery.Append(" AND VISITID = " + pstrVisitID);
                        else if (pstrDeleteType == "Section")
                            strQuery.Append(" AND SECTIONID = " + pstrSectionID);

                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }
                }
                else
                {
                    strQuery.Append("DELETE FROM CRFMISSINGFIELDS_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);

                    if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                    else if (pstrDeleteType == "Section")
                        strQuery.Append(" AND SECTIONID = " + pstrSectionID);

                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }

                //Delete from CRFPASSDETAIL table

                strQuery.Length = 0;
                if (pstrOperFlag == "Delete")
                {
                    strQuery.Append("DELETE FROM CRFPASSDETAIL WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }


                blnStatus = true;

            }
            catch (Exception ex)
            {
                blnStatus = false;
                throw ex;
            }
            finally
            {
                if (strQuery != null)
                {
                    strQuery = null;
                }
            }
        }
        #endregion
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SectionLevelDelete
        Description : To delete the section
        Author : Bhavya .D
        Arguments : string strTrialName, string strLoginID, string strLanguage,string pstrSectionID,string pstrDeleteType,string pstrVerionID, 
         *          string pstrCRFObjectID,string pstrVisitID,string pstrSiteType,string pstrSectionName,string pstrDeviceType, 
         *          string pstrSectionDelete,string pstrSectionUnDelete,string pstrQueryClosedMsg,string pstrComments
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool SectionLevelDelete(string pstrTrialName, string pstrLoginID, string pstrLanguage,string pstrSectionID,string pstrDeleteType,string pstrVerionID, string pstrCRFObjectID,string pstrVisitID,string pstrSiteType,string pstrSectionName,string pstrDeviceType, string pstrSectionDelete,string pstrSectionUnDelete,string pstrQueryClosedMsg,string pstrComments)
        {
            DBHelper objDBHelper = null;
            Subject objSubject = null;
            Query objQuery = null;
            AuditTrails objAuditTrail = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            string lstrSectionType = string.Empty;
            string lstrSecType = string.Empty;
            string lstrComment = string.Empty;
            string lstrFlag = string.Empty;
            bool blnStatus = false;
            NotifyGroup objNotifyGroup = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                objQuery = new Query();
                objAuditTrail = new AuditTrails();
                objNotifyGroup = new NotifyGroup();
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                if (pstrDeleteType == "Delete")
                {
                    lstrComment = "RES_LBL_SECTIONDELETED";
                    lstrFlag = "Delete";

                }
                else
                {
                    lstrComment = "RES_LBL_SECTIONUNDELETED";
                    lstrFlag = "UnDelete";
                }
                GetSectionType(pstrTrialName, pstrSectionID, pstrVerionID, ref lstrSectionType);
                if (lstrSectionType == Convert.ToString(SectionType.SRE))
                    lstrSecType = "SRE";
                else if (lstrSectionType == Convert.ToString(SectionType.MRE))
                    lstrSecType = "MRE";
                else if (lstrSectionType == Convert.ToString(SectionType.PUREMRE))
                    lstrSecType = "PUREMRE";

                if (pstrDeleteType == "Delete")
                {
                    objQuery.DeleteQuery(pstrTrialName, pstrLanguage, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrComments, pstrSectionDelete, pstrQueryClosedMsg, pstrSiteType, "Section", objDBHelper, dtrUpdate, ref blnStatus);
                }
                else
                {
                    objQuery.UnDeleteQuery(pstrTrialName, pstrLanguage, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrComments, pstrSectionUnDelete, pstrQueryClosedMsg, pstrSiteType, "Section", objDBHelper, dtrUpdate, ref blnStatus);
                }
                DeleteUndeleteSection(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrSectionName, pstrVerionID, pstrSiteType, lstrSecType, "Section", pstrDeleteType, objDBHelper, dtrUpdate, ref blnStatus);
                UpdateVisitStatusForDelete(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, "H", "Section", lstrFlag, objDBHelper, dtrUpdate, ref blnStatus);
                //objSection.UpdateVisitSectionStatus(strTrialName, strLoginID, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), "H", "Section", strFlag, objDBHelper, dtrUpdate, ref blnStatus);
                objAuditTrail.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, string.Empty, pstrVerionID,
                                                  pstrLoginID, "U", pstrDeviceType, string.Empty, string.Empty, lstrComment, pstrComments, objDBHelper, dtrUpdate);

                if (pstrDeleteType == "Delete")
                {
                    objNotifyGroup.NotifyGroupSection(pstrSectionID, pstrVisitID, pstrCRFObjectID, string.Empty, "H", pstrTrialName);
                }
                else
                {
                    objNotifyGroup.NotifyGroupSection(pstrSectionID, pstrVisitID, pstrCRFObjectID, string.Empty, "S", pstrTrialName);
                }

                UpdateSubjectStatusBasedOnSection(pstrTrialName, pstrCRFObjectID, objDBHelper, dtrUpdate);

                // Getting Subject Delete Status
                string strSubjectDeleteStatus = string.Empty;
                string strSQL = string.Empty;
                string strOracle = "ORACLE";
                string strSqlServer = "SQLSERVER";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "Select  Getsubjectdeletedstatus(" + pstrCRFObjectID + ") from dual";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "Select  dbo.Getsubjectdeletedstatus(" + pstrCRFObjectID + ") ";
                }
                strSubjectDeleteStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL, dtrUpdate));

                if (strSubjectDeleteStatus.Trim() == string.Empty)
                {
                    objSubject = new Subject();
                    int CRFVisitId = Convert.ToInt32(pstrVisitID);
                    objSubject.UpdateSubjectStatus(pstrTrialName, pstrCRFObjectID, CRFVisitId, objDBHelper, dtrUpdate);
                }

                if (blnStatus)
                {
                    dtrUpdate.Commit();
                    return true;
                }
                else
                {
                    dtrUpdate.Rollback();
                    return false;
                }
            }
            catch (Exception ExSectionLevelDetete)
            {
                dtrUpdate.Rollback();
                throw ExSectionLevelDetete;
                return false;
            }

        }
        public void GetPaperSubjectSectionPassStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref string pstrSecPassStatus)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT PASSSTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pstrSecPassStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
            }
            catch (Exception ExGetPaperSubjectSectionPassStatus)
            {
                throw ExGetPaperSubjectSectionPassStatus;
            }
        }

        public void GetSectionStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref string pstrSecStatus, ref int pintCurrentSec)
        {
           
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT STATUS,LOCKSTATUS,MONITORSTATUS,ESIGSTATUS,ISCURRENT,CRFTRACKPAGESTATUS,PASSSTATUS, FREEZESTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                DataTable dtblStatus = objDBHelper.FillDataTable(strSQL);
                if (dtblStatus != null)
                {
                    switch(dtblStatus.Rows[0]["STATUS"].ToString().Trim())
                    {
                        case "I":
                            pstrSecStatus = SectionStatus.Submitted.ToString();
                            break;
                        case "C":
                            pstrSecStatus = SectionStatus.Submitted.ToString();
                            break;
                        case "H":
                            pstrSecStatus = SectionStatus.Deleted.ToString();
                            break;
                        case "O":
                            pstrSecStatus = SectionStatus.Optional.ToString();
                            break;
                        case "K":
                            pstrSecStatus = SectionStatus.Hidden.ToString();
                            break;
                        default:
                            pstrSecStatus = SectionStatus.Incomplete.ToString();
                            break;
                    }

                    if (pstrSecStatus == SectionStatus.Submitted.ToString())
                    {
                        if (dtblStatus.Rows[0]["ESIGSTATUS"].ToString() == "RQ" || dtblStatus.Rows[0]["ESIGSTATUS"].ToString() == "IV")
                            pstrSecStatus = SectionStatus.SignatureRequired.ToString();

                        if (dtblStatus.Rows[0]["ESIGSTATUS"].ToString() == "SD")
                            pstrSecStatus = SectionStatus.Signed.ToString();

                        if (dtblStatus.Rows[0]["MONITORSTATUS"].ToString() == "M")
                            pstrSecStatus = SectionStatus.Monitored.ToString();

                        if (dtblStatus.Rows[0]["FREEZESTATUS"].ToString() == "Z")
                            pstrSecStatus = SectionStatus.Freeze.ToString();

                        if (dtblStatus.Rows[0]["LOCKSTATUS"].ToString() == "L")
                            pstrSecStatus = SectionStatus.Locked.ToString();
                    }

                    pintCurrentSec = Convert.ToInt32(dtblStatus.Rows[0]["ISCURRENT"]);
                }
            }
            catch (Exception ExGetSectionStatus)
            {
                throw ExGetSectionStatus;
            }
        }

        public void GetSectionType(string pstrTrialName, string pstrSectionID, string pstrVersionID, ref string pstrSectionType)
        {
            
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT SECTIONTYPE FROM ALLSECTIONLIST WHERE SECTIONID='" + pstrSectionID + "' AND VERSIONID = '"+pstrVersionID+"'";
                object objSecType = objDBHelper.ExecuteScalar(strSQL);
                if (objSecType != null)
                {
                    switch (Convert.ToInt64(objSecType))
                    {
                        case 0:
                            pstrSectionType = SectionType.SRE.ToString();
                            break;
                        case 1:
                            pstrSectionType = SectionType.MRE.ToString();
                            break;
                        case 2:
                            pstrSectionType = SectionType.PUREMRE.ToString();
                            break;
                        default:
                            pstrSectionType = SectionType.SRE.ToString();
                            break;
                    }
                }
            }
            catch (Exception ExGetSectionType)
            {
                throw ExGetSectionType;
            }
        }

        public void UpdateCurrentSection(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string strSQL = " UPDATE CRFVISITSECTIONS SET ISCURRENT = 0, STATUS='M' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pobjDBHelper.ExecuteNonQuery(strSQL,pobjTrans);
            }
            catch (Exception exUpdateCurrentSection)
            {
                throw exUpdateCurrentSection;
            }
        }

        public void UpdateSectionStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSecStatus)
        {
         
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " UPDATE CRFVISITSECTIONS SET ISCURRENT = 1, PREVSTATUS = STATUS, STATUS = '" + pstrSecStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                objDBHelper.ExecuteNonQuery(strSQL);
            }
            catch (Exception exUpdateSectionStatus)
            {
                throw exUpdateSectionStatus;
            }
        }

        public void UpdateSectionStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSecStatus,DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string strSQL = string.Empty;               
                strSQL = " UPDATE CRFVISITSECTIONS SET ISCURRENT = 1, PREVSTATUS = STATUS, STATUS = '" + pstrSecStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pobjDBHelper.ExecuteNonQuery(strSQL,pobjTrans);
                
                //Notify section 
                NotifyGroup objNotify = new NotifyGroup();
                if (pstrSecStatus.Equals("I") || pstrSecStatus.Equals("C"))
                {
                    pstrSecStatus = "S";
                    SectionManagement objSecMgmt = new SectionManagement();
                    bool blnAdjPresent = objSecMgmt.IsAdjPresentForSection(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pobjDBHelper, pobjTrans);
                    if (!blnAdjPresent)
                        objNotify.NotifyGroupSection(pstrSectionID, pstrVisitID, pstrCRFObjectID, string.Empty, pstrSecStatus, pstrTrialName);
                }
            }
            catch (Exception exUpdateSectionStatus)
            {
                throw exUpdateSectionStatus;
            }
        }

        public void GetLockStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref string pstrLockStatus)
        {
            
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT LOCKSTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                object objLockStatus = objDBHelper.ExecuteScalar(strSQL);
                if (objLockStatus != null)
                {
                    pstrLockStatus = objLockStatus.ToString() == "L" ? "LOCKED" : "UNLOCKED";
                }
            }
            catch (Exception exGetLockStatus)
            {
                throw exGetLockStatus;
            }
        }

        public void GetFreezeStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref string pstrLockStatus)
        {

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT FREEZESTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                object objLockStatus = objDBHelper.ExecuteScalar(strSQL);
                if (objLockStatus != null)
                {
                    pstrLockStatus = objLockStatus.ToString() == "Z" ? "FREEZE" : "UNFREEZE";
                }
            }
            catch (Exception exGetLockStatus)
            {
                throw exGetLockStatus;
            }
        }

        public void GetSectionPassStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref string pstrPassStatus, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                DBHelper objDBHelper;
                if (pobjDBHelper == null)
                    objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                else
                    objDBHelper = pobjDBHelper;
                string strSQL = " SELECT PASSSTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                object objPassStatus;
                if(pobjTrans==null)
                    objPassStatus = objDBHelper.ExecuteScalar(strSQL);
                else
                    objPassStatus = objDBHelper.ExecuteScalar(strSQL, pobjTrans);
                if (objPassStatus != null)
                {
                    pstrPassStatus = objPassStatus.ToString();
                }
            }
            catch (Exception exGetLockStatus)
            {
                throw exGetLockStatus;
            }
        }

        public void GetNotesAttachementInfo(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref int pintNotesCount,ref int pintAttachmentCount)
        {
           
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT COUNT(*) FROM SECTIONNOTES WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pintNotesCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));

                strSQL = " SELECT COUNT(*) FROM SECTIONATTACHMENTS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pintAttachmentCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
            }
            catch (Exception exGetLockStatus)
            {
                throw exGetLockStatus;
            }
        }

        public bool IsAllSectionSubmitted(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID)
        {
            string strSQL = string.Empty;
            int intCount = 0;
            int lintRemainingSectionsToSubmit = 0;
            bool blnAllSectionSubmitted = false;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strSQL = " SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' "+
                                " AND STATUS NOT IN ('I','C','O','K')";
                intCount  = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (intCount == 0)
                    return true;
                strSQL = "SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND ISCURRENT = 0";
                lintRemainingSectionsToSubmit = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (lintRemainingSectionsToSubmit==0)
                    blnAllSectionSubmitted = true;
                return blnAllSectionSubmitted;
            }
            catch (Exception ExIsAllSectionSubmitted)
            {
                AccLogHandler.LogException(pstrTrialName,ExIsAllSectionSubmitted);
                return blnAllSectionSubmitted;
            }
        }
       
        public string GetPaperType(string pstrTrialName)
        {
           
            try
            {
                CTAdmin objCTAdmin = new CTAdmin();
                return objCTAdmin.GetAttribDetails(pstrTrialName, "CTTRIALTERMS", "TRIALPAPER").ToUpper().Trim();
            }
            catch (Exception exGetLockStatus)
            {
                throw exGetLockStatus;
            }
        }

        public void GetPassDetails(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref string strPass, ref string strPassLoginID)
        {
            
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT PASSENTERED,LOGINID FROM CRFPASSDETAIL WHERE CRFOBJECTID = " + pstrCRFObjectID +
                                " AND VISITID= " + pstrVisitID + " AND SECTIONID = " + pstrSectionID;
                DataTable dtblPassDet = objDBHelper.FillDataTable(strSQL);

                if (dtblPassDet.Rows.Count == 1)
                {
                    strPass = dtblPassDet.Rows[0]["PASSENTERED"].ToString();
                    strPassLoginID = dtblPassDet.Rows[0]["LOGINID"].ToString();
                }
                else
                {
                    
                    strSQL = strSQL + " AND LOGINID = '" + strPassLoginID + "'";
                    dtblPassDet = objDBHelper.FillDataTable(strSQL);
                    if (dtblPassDet.Rows.Count>0)
                        strPass = Convert.ToString(dtblPassDet.Rows[0]["PASSENTERED"]);
                    strPassLoginID = string.Empty;
                }
            }
            catch (Exception exGetLockStatus)
            {
                throw exGetLockStatus;
            }
        }

        public void GetUserForPassEntered(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrPass, ref string pstrPassLoginID)
        {

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string lstrQuery = " SELECT LOGINID FROM CRFPASSDETAIL WHERE CRFOBJECTID = " + pstrCRFObjectID +
                                " AND VISITID= " + pstrVisitID + " AND SECTIONID = " + pstrSectionID +
                                " AND PASSENTERED = '" + pstrPass + "'";
                pstrPassLoginID = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));
            }
            catch (Exception ExGetUserForPassEntered)
            {
                throw ExGetUserForPassEntered;
            }
        }

        public void UpdateSectionPassStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, PassStatus penumPassStatus, string pstrLoginID)
        {
            IDbTransaction objTrans = null;
            string strSQL = string.Empty;
            string strPassStatus = string.Empty;
            try
            { 
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                IDbConnection objConn = objDBHelper.GetConnObject();
                objTrans = objConn.BeginTransaction();

                UpdateSectionPassStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, penumPassStatus, pstrLoginID, objDBHelper, objTrans);
                objTrans.Commit();
            }
            catch (Exception exUpdateSectionPassStatus)
            {
                objTrans.Rollback();
                throw exUpdateSectionPassStatus;
            }
        }

        public void UpdateSectionPassStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, PassStatus penumPassStatus, 
                                            string pstrLoginID, DBHelper pobjDBHelper, IDbTransaction pIDbTrans)
        {
            string strSQL = string.Empty;
            string strPassStatus = string.Empty;
            string strTrackPageStatus = string.Empty;
            string strStatus = string.Empty;
            try
            {
                if (penumPassStatus == PassStatus.NoPass)
                {
                    strPassStatus = "R";
                    strTrackPageStatus = "6";
                }
                else if (penumPassStatus == PassStatus.FirstPass)
                {
                    strPassStatus = "O";
                    strTrackPageStatus = "5";
                    strStatus = "M";
                }
                else if (penumPassStatus == PassStatus.SecondPass)
                {
                    strPassStatus = "T";
                    strTrackPageStatus = "5";
                }

                if (penumPassStatus != PassStatus.NoPass)
                {
                    strSQL = " INSERT INTO CRFPASSDETAIL (CRFOBJECTID,VISITID,SECTIONID,PASSENTERED,LOGINID) VALUES ('" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "'," +
                             " '" + strPassStatus + "','" + pstrLoginID + "')";
                    pobjDBHelper.ExecuteNonQuery(strSQL, pIDbTrans);
                }
                if (strStatus == string.Empty)
                {
                    strSQL = " UPDATE CRFVISITSECTIONS SET CRFTRACKPAGESTATUS='" + strTrackPageStatus + "', PASSSTATUS = '" + strPassStatus + "' WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "'" +
                             " AND SECTIONID = '" + pstrSectionID + "'";
                    pobjDBHelper.ExecuteNonQuery(strSQL, pIDbTrans);
                }
                else
                {
                    strSQL = " UPDATE CRFVISITSECTIONS SET CRFTRACKPAGESTATUS='" + strTrackPageStatus + "', PASSSTATUS = '" + strPassStatus + "', STATUS = '" + strStatus + "' WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "'" +
                             " AND SECTIONID = '" + pstrSectionID + "'";
                    pobjDBHelper.ExecuteNonQuery(strSQL, pIDbTrans);
                    strSQL = " UPDATE CRFVISITSECTIONS SET CRFTRACKPAGESTATUS='" + strTrackPageStatus + "', PASSSTATUS = '" + strPassStatus + "', STATUS = '" + strStatus + "' WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '99' AND SECTIONID = '0'";
                    pobjDBHelper.ExecuteNonQuery(strSQL, pIDbTrans);
                }
                
            }
            catch (Exception exUpdateSectionPassStatus)
            {
                throw exUpdateSectionPassStatus;
            }
        }

        public void ResetSectionPassStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, 
                                            DBHelper pobjDBHelper, IDbTransaction pIDbTrans)
        {
            string strSQL = string.Empty;
            string strPassStatus = string.Empty;
            string strTrackPageStatus = string.Empty;
            try
            {
                strSQL = " UPDATE CRFVISITSECTIONS SET STATUS=PREVSTATUS, PREVSTATUS=STATUS , CRFTRACKPAGESTATUS='5', PASSSTATUS = 'O' WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "'" +
                         " AND SECTIONID = '" + pstrSectionID + "'";
                pobjDBHelper.ExecuteNonQuery(strSQL, pIDbTrans);
            }
            catch (Exception ExResetSectionPassStatus)
            {
                throw ExResetSectionPassStatus;
            }
        }

        public void GetSectionNotes()
        {

        }

        public void GetSREData(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSRETableName, ref DataTable pdtSREData, ref DataTable pdtblMissing)
        {
            
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT * FROM " + pstrSRETableName + " WHERE CRFOBJECTID = " + pstrCRFObjectID +
                                " AND VISITID= " + pstrVisitID ;
                pdtSREData = objDBHelper.FillDataTable(strSQL);

                GetMissingValueForSection(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref pdtblMissing);
            }
            catch (Exception exGetMRTableAndXMLName)
            {
                throw exGetMRTableAndXMLName;
            }
        }

        public void GetSubjectVisitSecInfo(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, 
                                           ref string pstrSubjectID, ref string pstrVisitName, ref string pstrSectionLabel)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT SUBJECTID FROM CRFDATA WHERE CRFOBJECTID= " + pstrCRFObjectID;
                pstrSubjectID = objDBHelper.ExecuteScalar(strSQL).ToString();

                strSQL = " SELECT VISITNAME FROM CRFVISITS WHERE CRFOBJECTID= " + pstrCRFObjectID + " AND VISITID="+pstrVisitID;
                pstrVisitName = objDBHelper.ExecuteScalar(strSQL).ToString();

                strSQL = " SELECT SECTIONLABEL FROM ALLSECTIONLIST WHERE SECTIONID= " + pstrSectionID + " AND VERSIONID=" + pstrVersionID; 
                pstrSectionLabel = objDBHelper.ExecuteScalar(strSQL).ToString();
            }
            catch (Exception exGetMRTableAndXMLName)
            {
                throw exGetMRTableAndXMLName;
            }
        }
        public void GetSREHeaderData(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrHeaderTableName, 
                                     string strLoginID, ref DataTable pdtSREData, ref DataTable pdtblMissing)
        {
            string strSQL = string.Empty;
            string lstrPassStatus = string.Empty;
            string lstrHeaderTable = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                DataTable dtblPassData = new DataTable();
                
                strSQL = "SELECT PASSSTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID = " + pstrCRFObjectID +
                    "  AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID;

                lstrPassStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL)).Trim().ToUpper();

                if (lstrPassStatus == "R")
                {
                    if (pstrHeaderTableName.Contains("_PASS"))
                    {
                        lstrHeaderTable = pstrHeaderTableName.Replace("_PASS", "");
                    }
                    else
                    {
                        lstrHeaderTable = pstrHeaderTableName;
                    }
                    strSQL = " SELECT * FROM " + lstrHeaderTable.Trim() + " WHERE CRFOBJECTID = " + pstrCRFObjectID +
                    " AND VISITID= " + pstrVisitID + " AND SECTIONID= " + pstrSectionID;
                    pdtSREData = objDBHelper.FillDataTable(strSQL);
                }
                else
                {
                    strSQL = " SELECT * FROM " + pstrHeaderTableName + " WHERE CRFOBJECTID = " + pstrCRFObjectID +
                                    " AND VISITID= " + pstrVisitID + " AND SECTIONID= " + pstrSectionID;

                    pdtSREData = objDBHelper.FillDataTable(strSQL);

                    //Condition to fetch the previously submitted section header 
                    if (pdtSREData.Rows.Count == 0)
                    {
                        strSQL = "SELECT VISITID,SECTIONID FROM CRFPASSDETAIL WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND LOGINID='" + strLoginID + "' ";
                        if (pstrHeaderTableName.Contains("_PASS"))
                        {
                            strSQL = strSQL + " AND PASSENTERED = 'T' ";
                        }
                        else
                        {
                            strSQL = strSQL + " AND PASSENTERED = 'O' ";
                        }
                        dtblPassData = objDBHelper.FillDataTable(strSQL);
                        int intPassCount = dtblPassData.Rows.Count;
                        if (intPassCount > 0)
                        {
                            strSQL = " SELECT * FROM " + pstrHeaderTableName + " WHERE CRFOBJECTID = " + pstrCRFObjectID +
                                    " AND VISITID= " + dtblPassData.Rows[intPassCount - 1]["VISITID"].ToString() + " AND SECTIONID= " + dtblPassData.Rows[intPassCount - 1]["SECTIONID"].ToString();
                            pdtSREData = objDBHelper.FillDataTable(strSQL);
                        }
                    }
                }
                GetMissingValueForSection(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref pdtblMissing);
            }
            catch (Exception exGetMRTableAndXMLName)
            {
                throw exGetMRTableAndXMLName;
            }
        }

        public void GetDataForField(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, int pintMRRowID,
                                    string pstrFieldName, string pstrFieldID, string pstrVersionID, ref string pstrData, ref string pstrMissingData, ref string pstrMissingReason)
        {
          
            string strTableName = string.Empty;
            string strMRTableID = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                if (pintMRRowID == 0)
                {
                    strTableName = "CRF_" + GetSectionNameForSectionID(pstrTrialName, pstrSectionID, pstrVersionID);
                }
                else
                {
                    GetMRTableNameAndID(pstrTrialName, pstrSectionID, pstrVersionID, ref strTableName, ref strMRTableID);
                }

                if (Convert.ToInt32(pstrFieldID) > 700)
                {
                    strTableName = "CRF_" + GetSectionNameForSectionID(pstrTrialName, "0", pstrVersionID);
                }

                string strSQL = " SELECT " + pstrFieldName + " FROM " + strTableName + " WHERE CRFOBJECTID = " + pstrCRFObjectID +
                               " AND VISITID= " + pstrVisitID;

                if (Convert.ToInt32(pstrFieldID) > 700)
                {
                    strSQL += " AND SECTIONID = "+ pstrSectionID;
                }
                if (pintMRRowID > 0)
                {
                    strSQL += " AND ROW_ID = " + Convert.ToString(pintMRRowID);
                }

                pstrData = objDBHelper.ExecuteScalar(strSQL).ToString();

                if(pstrData.Trim().Equals(""))
                {
                    GetMissingValueForField(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pintMRRowID.ToString(), ref pstrMissingData, ref pstrMissingReason);
                }
            }
            catch (Exception exGetDataForField)
            {
                throw exGetDataForField;
            }
        }

        public void GetMissingValueForField(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrMRRowID,
                                    ref string pstrMissingData, ref string pstrMissingReason)
        {
           
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT MISSINGVALUE,MISSINGREASON FROM CRFMISSINGFIELDS WHERE CRFOBJECTID = " + pstrCRFObjectID +
                               " AND VISITID= " + pstrVisitID + " AND SECTIONID = " + pstrSectionID +
                               " AND FIELDID = " + pstrFieldID + " AND ROW_ID=" + pstrMRRowID;
                
                DataTable dtblMissing = objDBHelper.FillDataTable(strSQL);
                if (dtblMissing.Rows.Count > 0)
                {
                    pstrMissingData = dtblMissing.Rows[0]["MISSINGVALUE"].ToString();
                    pstrMissingReason = dtblMissing.Rows[0]["MISSINGREASON"].ToString();
                }
            }
            catch(Exception exGetMissingValue)
            {
                throw exGetMissingValue;
            }
        }

        public void GetMissingValueForSection(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref DataTable pdtblMissing )
        {
           
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT FIELDID,MISSINGVALUE,MISSINGREASON FROM CRFMISSINGFIELDS WHERE CRFOBJECTID = " + pstrCRFObjectID +
                               " AND VISITID= " + pstrVisitID + " AND SECTIONID = " + pstrSectionID;

                pdtblMissing = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetMissingValue)
            {
                throw exGetMissingValue;
            }
        }

        public void GetMREData(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrMRETableName, string pstrSearchString, ref DataTable pdtMREData)
        {
           
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT * FROM " + pstrMRETableName + " WHERE CRFOBJECTID = " + pstrCRFObjectID +
                                " AND VISITID= " + pstrVisitID + " AND DELETED = 'N' "+ pstrSearchString + " ORDER BY ROW_ID ASC";
                pdtMREData = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetMRTableAndXMLName)
            {
                throw exGetMRTableAndXMLName;
            }
        }

        public void GetMRTableNameAndID(string pstrTrialName, string pstrSectionID, string pstrVersionID, ref string pstrMRTableName, ref string pstrMRTableID)
        {
            
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT TABLENAME,TABLEID FROM ALLMRTABLEDETAILS WHERE SECTIONID =" + pstrSectionID + " AND VERSIONID=" + pstrVersionID;
                DataTable dtMRDet = objDBHelper.FillDataTable(strSQL);
                pstrMRTableName = dtMRDet.Rows[0]["TABLENAME"].ToString();
                pstrMRTableID = dtMRDet.Rows[0]["TABLEID"].ToString();
            }
            catch (Exception exGetMRTableAndXMLName)
            {
                throw exGetMRTableAndXMLName;
            }
        }

        public void GetMRTypeAndFixedRows(string pstrTrialName, string pstrSectionID, string pstrVersionID, ref string pstrMRType, ref string pstrFixedRows)
        {
           
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT MRETYPE,NOOFROWS FROM ALLMRTABLEDETAILS WHERE SECTIONID =" + pstrSectionID + " AND VERSIONID=" + pstrVersionID;
                DataTable dtMRDet = objDBHelper.FillDataTable(strSQL);
                pstrMRType = dtMRDet.Rows[0]["MRETYPE"].ToString();
                pstrFixedRows = dtMRDet.Rows[0]["NOOFROWS"].ToString();
                switch (Convert.ToInt64(pstrMRType))
                {
                    case 1:
                        pstrMRType = MREType.Blank.ToString();
                        break;
                    case 2:
                            pstrMRType = MREType.DefinedSeries.ToString();
                        break;
                    case 3:
                            pstrMRType = MREType.BlankWithDefined.ToString();
                        break;
                }
            }
            catch (Exception exGetMRTypeAndFixedRows)
            {
                throw exGetMRTypeAndFixedRows;
            }
        }

        public string GetSectionNameForSectionID(string pstrTrialName, string pstrSectionID, string pstrVersionID)
        {
           
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT SECTIONNAME FROM ALLSECTIONLIST WHERE SECTIONID =" + pstrSectionID + " AND VERSIONID=" + pstrVersionID;
                return objDBHelper.ExecuteScalar(strSQL).ToString();
            }
            catch (Exception exGetVisitHideFlag)
            {
                throw exGetVisitHideFlag;
            }
        }

        public void GetSectionNameAndLabelForSectionID(string pstrTrialName, string pstrSectionID, string pstrVersionID, ref string pstrSectionName, ref string pstrSectionLabel)
        {
            
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT SECTIONNAME,SECTIONLABEL FROM ALLSECTIONLIST WHERE SECTIONID =" + pstrSectionID + " AND VERSIONID=" + pstrVersionID;
                DataTable dtSecDetails = objDBHelper.FillDataTable(strSQL);
                pstrSectionName = dtSecDetails.Rows[0]["SECTIONNAME"].ToString();
                pstrSectionLabel = dtSecDetails.Rows[0]["SECTIONLABEL"].ToString();
            }
            catch (Exception exGetVisitHideFlag)
            {
                throw exGetVisitHideFlag;
            }
        }

        public void GetCSRules(string pstrTrialName, string pstrVisitID, string pstrSectionID, string pstrVersionID, DBHelper pobjDBHelper, ref DataTable pdtblCSRules)
        {
            string strSQL = string.Empty;
            string strRuleIDs = string.Empty;
            try
            {
                strSQL = "SELECT DISTINCT A.RULEID,RULETEXT FROM CSRULES A ,CSSOURCEFIELDS B WHERE A.RULEID=B.RULEID AND B.SECTIONID = " + pstrSectionID + " AND B.VISITID =" + pstrVisitID + " AND A.VERSIONID=" + pstrVersionID;
                
                pdtblCSRules = pobjDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetCSRules)
            {
                throw exGetCSRules;
            }
        }

        public void ExecuteCSRules(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, 
                                   string pstrVersionID, DataTable pdtblCSRules, DataTable pdtblFieldList,
                                   DataTable pdtblData,  DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string strSQL = string.Empty;
            string strRuleID = string.Empty;
            string strRuleText = string.Empty;
            int lintResult = 0;
            string strTempFieldName = string.Empty;
            string strTempDataType = string.Empty;
            string lstrRuleResult = string.Empty;
            string lstrStatus = string.Empty;
            string lstrWhereCond = string.Empty;
            try
            {
                strSQL = "SELECT RULEID,FIELDID,RULEOPERAND FROM CSSOURCEFIELDS WHERE VISITID =" + pstrVisitID +" AND SECTIONID="+pstrSectionID+" AND VERSIONID="+pstrVersionID;
                DataTable dtblSourceFields = pobjDBHelper.FillDataTable(strSQL);
                string[,] lstrarrRule = new string[3,dtblSourceFields.Rows.Count];

                foreach(DataRow drow in pdtblCSRules.Rows)
                {                 
                    DataRow[] drowColl = dtblSourceFields.Select(" RULEID = "+drow["RULEID"].ToString());
                    for (int lintIter = 0; lintIter < drowColl.Length; lintIter++)
                    {
                        lstrarrRule[0, lintIter] = drowColl[lintIter]["RULEOPERAND"].ToString();
                        strTempFieldName = pdtblFieldList.Select(" FIELDID = '" + drowColl[lintIter]["FIELDID"].ToString() + "'")[0]["FIELDNAME"].ToString();
                        lstrarrRule[1, lintIter] = pdtblData.Rows[0][strTempFieldName].ToString();
                        strTempDataType = pdtblFieldList.Select(" FIELDID = '" + drowColl[lintIter]["FIELDID"].ToString() + "'")[0]["DATATYPE"].ToString();
                        lstrarrRule[2, lintIter] = strTempDataType;
                    }

                    CRuleInterpreter objRuleInterpret = new CRuleInterpreter();
                    objRuleInterpret.ExecuteRule(drow["RULETEXT"].ToString(), (object)lstrarrRule, out lintResult, out lstrRuleResult);

                    strSQL = "SELECT SECTIONID,VISITID,RULEID FROM CSHIDDENSECTIONS WHERE RULEID =" + drow["RULEID"].ToString() + " AND VERSIONID=" + pstrVersionID;
                    DataTable dtblHiddenSec = pobjDBHelper.FillDataTable(strSQL);

                    DataRow[] drowHidColl = dtblHiddenSec.Select(" RULEID = " + drow["RULEID"].ToString());

                    if (lintResult == 1)
                    {
                        lstrStatus = "M";
                        lstrWhereCond = " AND STATUS IN ('K')";
                    }
                    else
                    {
                        lstrStatus = "K";
                        lstrWhereCond = string.Empty;
                    }
                    foreach (DataRow drowTemp in drowHidColl)
                    {
                        strSQL = " UPDATE CRFVISITSECTIONS SET PREVSTATUS = STATUS, STATUS= '"+ lstrStatus +"' WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID=" + drowTemp["VISITID"].ToString() +
                                 " AND SECTIONID = " + drowTemp["SECTIONID"].ToString() + lstrWhereCond;
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                    }
                }
            }
            catch (Exception exExecuteCSRules)
            {
                throw exExecuteCSRules;
            }
        }

        public void GetEsignInfoForSection(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrTzdiff, ref DataTable pdtblEsigInfo)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT ESIGINFO.LOGINID,CONTEXT,";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = strSQL + "CTUSER.FIRSTNAME ||' ' || CTUSER.LASTNAME AS SIGNERNAME, TO_CHAR(TIMESTAMP+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') AS TIMESTAMP ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = strSQL + "CTUSER.LASTNAME + ' ' + CTUSER.FIRSTNAME AS SIGNERNAME, Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),TIMESTAMP),108) AS TIMESTAMP ";
                }
                strSQL = strSQL + "FROM ESIGINFO LEFT OUTER JOIN CTUSER ON CTUSER.LOGINID = ESIGINFO.LOGINID WHERE ESIGINFO.CRFOBJECTID =" + pstrCRFObjectID + " AND VISITID =" + pstrVisitID + " AND SECTIONID =" + pstrSectionID;

                pdtblEsigInfo = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetEsignInfoForSection)
            {
                throw exGetEsignInfoForSection;
            }
        }

        public bool IsAdjPresentForSection(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            int lintReturn = 0;
            try
            {
                DBHelper objDBHelper;
                if (pobjDBHelper == null)
                    objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                else
                    objDBHelper = pobjDBHelper;

                string strPassStatus = string.Empty;
                GetSectionPassStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref strPassStatus, pobjDBHelper, pobjTrans);
                if (strPassStatus == "R") // Resolved
                {
                    return false;
                }
                string strSQL = "SELECT SUM(RECCOUNT) FROM( " +
                                " SELECT COUNT(*) RECCOUNT FROM CRFADJUDICATIONLOG WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND " +
                                " VISITID =" + pstrVisitID + " AND SECTIONID =" + pstrSectionID +
                                " UNION " +
                                " SELECT COUNT(*) RECCOUNT FROM CRFMREADJUDICATIONLOG WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND " +
                                " VISITID =" + pstrVisitID + " AND SECTIONID =" + pstrSectionID + ") ADJLOG";
                if (pobjTrans == null)
                    lintReturn = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                else
                    lintReturn = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL,pobjTrans));

                return lintReturn > 0 ? true : false;
            }
            catch (Exception exGetEsignInfoForSection)
            {
                throw exGetEsignInfoForSection;
            }
        }

        public void UpdateSectionEsignStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrEsignStatus, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string strSQL = " UPDATE CRFVISITSECTIONS SET ESIGSTATUS='"+pstrEsignStatus+"' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pobjDBHelper.ExecuteNonQuery(strSQL,pobjTrans);
            }
            catch (Exception ExUpdateSectionEsignStatus)
            {
                throw ExUpdateSectionEsignStatus;
            }
        }

        public void GetDeployedVersionID(string pstrTrialName, ref string strVersionID)
        {
            DBHelper objDBHelper = null;
            string strQuery = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery = "SELECT VERSIONID FROM DEPLOYEDFORMDTLS";
                strVersionID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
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

        public void GetAllSectionNames(string pstrTrialName, string pstrVersionId, ref DataTable dtblSection)
        {
            DBHelper objDBHelper = null;
            string strQuery = string.Empty;

            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery = "SELECT SECTIONID,SECTIONNAME,SECTIONLABEL FROM ALLSECTIONLIST WHERE SECTIONID <> 0 AND VERSIONID = '" + pstrVersionId +"'";
                dtblSection = objDBHelper.FillDataTable(strQuery);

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


        public int GetMaxRowCount(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRTableName)
        {
            int intMaxRowCount = 0;

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strRowID = Convert.ToString(objDBHelper.ExecuteScalar(" SELECT MAX(ROW_ID) FROM " + pstrMRTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                                           " AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'"));
                if (strRowID != string.Empty)
                    intMaxRowCount = Convert.ToInt32(strRowID);

                return intMaxRowCount;
            }
            catch(Exception exGetMaxRowCount)
            {
                throw exGetMaxRowCount;
            }
        }

        public void GetQueryCompleteStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref int pintQueryComplete)
        {
            try
            {
                pintQueryComplete = 0;
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                pintQueryComplete = Convert.ToInt32(objDBHelper.ExecuteScalar(" SELECT QUERYCOMPLETE FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                                           " AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'"));
            }
            catch (Exception exGetQueryCompleteStatus)
            {
                throw exGetQueryCompleteStatus;
            }
        }

        
        #region UpdateVisitSectionStatus
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateVisitSectionStatus
        Description : To update the delete status of visit and sections
        Author : R.SaravanaPerumal
        Arguments : string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSecStatus, string pstrDeleteType, IDbTransaction dtrUpdate, ref bool blnStatus
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void UpdateVisitStatusForDelete(string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSecStatus, string pstrDeleteType, string pstrDeleteUnDeleteFlag, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, ref bool blnStatus)
        {
            string strSQL = string.Empty;
            string pstrVisitStatus = string.Empty;
            string strSQLUnDelete = string.Empty;
            string strSQLUnDeleteVisit = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                pstrVisitStatus = "E";
                if (pstrDeleteUnDeleteFlag == "Delete")
                {
                    if (pstrDeleteType == "Visit")
                    {
                        pstrVisitStatus = pstrSecStatus;
                    }
                    else
                    {
                        pstrVisitStatus = "E";
                    }

                    strSQLUnDelete = "";
                    strSQLUnDelete = "SELECT STATUS FROM CRFVISITS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID = " + pstrVisitID;
                    IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(strSQLUnDelete, new DBParameterCollection(), dtrUpdate);
                    DataTable dtblVisitStatus = new DataTable();
                    dtblVisitStatus.Load(objIDReader);
                    objIDReader.Close();

                    //DataTable dtblVisitStatus = new DataTable();
                    //objDBHelper = new DBHelper(pstrTrialName);
                    //dtblVisitStatus = objDBHelper.FillDataTable(strSQLUnDelete.ToString());
                    if (dtblVisitStatus.Rows.Count > 0)
                    {                        
                        if (dtblVisitStatus.Rows[0]["STATUS"].ToString() == "C")
                        {
                            strSQL = " UPDATE CRFVISITS SET PREVSTATUS = STATUS, STATUS = '" + pstrVisitStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID = " + pstrVisitID;                            
                            pobjDBHelper.ExecuteNonQuery(strSQL, dtrUpdate);
                        }
                    }
                }
                else
                {
                    strSQL = " UPDATE CRFVISITS SET PREVSTATUS = '', STATUS = '" + pstrVisitStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID = " + pstrVisitID;                    
                    pobjDBHelper.ExecuteNonQuery(strSQL, dtrUpdate);
                }
                UpdateSectionStatusForDeleteUnDelete(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrSecStatus, pstrDeleteType, pstrDeleteUnDeleteFlag, pobjDBHelper, dtrUpdate, ref blnStatus);                
                blnStatus = true;
            }
            catch (Exception exUpdateVisitSectionStatus)
            {                
                throw exUpdateVisitSectionStatus;
            }
            finally
            {
                pobjDBHelper = null;
            }
        }
        public void UpdateSectionStatusForDeleteUnDelete(string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSecStatus, string pstrDeleteType, string pstrDeleteUnDeleteFlag, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, ref bool blnStatus)
        {
            string strSQL = string.Empty;
            string strSQLUnDelete = string.Empty;
            string strSQLUnDeleteVisit = string.Empty;
            DBHelper objDBHelper = null;
            try
            {                
                strSQL = "";
                if (pstrDeleteUnDeleteFlag == "Delete")
                {    
                    
                    strSQL = " UPDATE CRFVISITSECTIONS SET CRFTRACKPAGESTATUS=8, PREVSTATUS = STATUS, STATUS = '" + pstrSecStatus + "' WHERE CRFOBJECTID=" + pstrCRFObjectID;
                    if (pstrVisitID != "")
                    {
                        strSQL += " AND VISITID = " + pstrVisitID;
                    }
                    if (pstrSectionID != "")
                    {
                        strSQL += " AND SECTIONID = " + pstrSectionID;
                    }                    
                    pobjDBHelper.ExecuteNonQuery(strSQL, dtrUpdate);
                }
                else
                {

                    strSQL = " UPDATE CRFVISITSECTIONS SET CRFTRACKPAGESTATUS=6, STATUS = PREVSTATUS, PREVSTATUS = '' WHERE CRFOBJECTID=" + pstrCRFObjectID;
                    if (pstrVisitID != "")
                    {
                        strSQL += " AND VISITID = " + pstrVisitID;
                    }
                    if (pstrSectionID != "")
                    {
                        strSQL += " AND SECTIONID = " + pstrSectionID;
                    }
                    pobjDBHelper.ExecuteNonQuery(strSQL, dtrUpdate);

                    strSQLUnDelete = "";
                    objDBHelper = new DBHelper(pstrTrialName);
                    strSQLUnDelete = "SELECT COUNT(STATUS) FROM CRFVISITSECTIONS WHERE  CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND STATUS='H'";
                    int intStatusCount = Convert.ToInt16(objDBHelper.ExecuteScalar(strSQLUnDelete.ToString(),dtrUpdate));                    
                    if (intStatusCount == 0)
                    {
                        strSQLUnDeleteVisit = "UPDATE CRFVISITS SET PREVSTATUS = '',STATUS = 'C' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID = " + pstrVisitID;
                        pobjDBHelper.ExecuteNonQuery(strSQLUnDeleteVisit, dtrUpdate);
                    }
                }               
                blnStatus = true;
            }
            catch (Exception exUpdateVisitSectionStatus)
            {                
                throw exUpdateVisitSectionStatus;
            }
            finally
            {
                pobjDBHelper = null;
            }
        }

        public void UpdateVisitSectionStatus(string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSecStatus, string pstrDeleteType, string pstrDeleteUnDeleteFlag, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, ref bool blnStatus)
        {
            string strSQL = string.Empty;
            string strSQLUnDelete = string.Empty;

            DBHelper objDBHelper = null;
            try
            {

                if (pstrDeleteType == "Visit")
                {
                    if (pstrDeleteUnDeleteFlag == "Delete")
                        strSQL = " UPDATE CRFVISITS SET PREVSTATUS = STATUS, STATUS = '" + pstrSecStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID = " + pstrVisitID;
                    else
                        strSQL = " UPDATE CRFVISITS SET STATUS = PREVSTATUS, PREVSTATUS = '" + pstrSecStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID = " + pstrVisitID;

                    pobjDBHelper.ExecuteNonQuery(strSQL, dtrUpdate);
                }

                strSQL = "";
                if (pstrDeleteUnDeleteFlag == "Delete")

                    strSQL = " UPDATE CRFVISITSECTIONS SET PREVSTATUS = STATUS, STATUS = '" + pstrSecStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";

                else
                {
                    string strStatus = string.Empty;
                    objDBHelper = new DBHelper();
                    strSQLUnDelete = "";
                    strSQLUnDelete = "SELECT STATUS FROM CRFVISITS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID = " + pstrVisitID;
                    strStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQLUnDelete));



                    strSQL = " UPDATE CRFVISITSECTIONS SET STATUS = PREVSTATUS, PREVSTATUS = '" + pstrSecStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                    if (strStatus == "H")
                    {
                        strSQLUnDelete = "UPDATE CRFVISITS SET STATUS = PREVSTATUS, PREVSTATUS = '" + pstrSecStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID = " + pstrVisitID;
                        pobjDBHelper.ExecuteNonQuery(strSQLUnDelete, dtrUpdate);
                    }
                }

                if (pstrDeleteType == "Visit" || pstrDeleteType == "Section")
                    strSQL += " AND VISITID = " + pstrVisitID;
                if (pstrDeleteType == "Section")
                    strSQL += " AND SECTIONID = " + pstrSectionID;


                pobjDBHelper.ExecuteNonQuery(strSQL, dtrUpdate);


                blnStatus = true;
            }
            catch (Exception exUpdateVisitSectionStatus)
            {
                throw exUpdateVisitSectionStatus;
            }
            finally
            {
                pobjDBHelper = null;
            }
        }
        #endregion



        #region Update SubjectStatus Based on Section
        public void UpdateSubjectStatusBasedOnSection(string pstrTrialName, string pstrCRFObjectID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            DBHelper objDBHelper = null;
            string strSQL = string.Empty;
            string strSubjectStatus = string.Empty;
            string strSubjectDeleteStatus = string.Empty;
            try
            {
                if (pobjDBHelper == null)
                {
                    objDBHelper = new DBHelper(pstrTrialName);
                }
                else
                    objDBHelper = pobjDBHelper;
                // Getting Subject Status
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "Select  getsubjectstatus(" + pstrCRFObjectID + ") from dual";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "Select  dbo.getsubjectstatus(" + pstrCRFObjectID + ") ";
                }
                if (pobjTrans == null)
                    strSubjectStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                else
                    strSubjectStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL, pobjTrans));

                strSQL = string.Empty;

                // Getting Subject Delete Status
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "Select  Getsubjectdeletedstatus(" + pstrCRFObjectID + ") from dual";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "Select  dbo.Getsubjectdeletedstatus(" + pstrCRFObjectID + ") ";
                }
                if (pobjTrans == null)
                    strSubjectDeleteStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                else
                    strSubjectDeleteStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL, pobjTrans));
                strSQL = string.Empty;
                if ((strSubjectStatus.ToUpper().Trim() == "COMPLETED" || strSubjectStatus.ToUpper().Trim() == "SIGNED")  && strSubjectDeleteStatus.ToUpper().Trim() == "DELETED")
                {
                    strSQL = " UPDATE CRFDATA SET STATUS ='Q',SUBJECTSTATUS='Enrolled' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                }
                if (strSubjectStatus.ToUpper().Trim() == "ENROLLED" && strSubjectDeleteStatus.ToUpper().Trim() == "DELETED")
                {
                    strSQL = " UPDATE CRFDATA SET STATUS ='Q',SUBJECTSTATUS='Enrolled' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                }
                if (strSQL != string.Empty)
                {
                    if (pobjTrans == null)
                        objDBHelper.ExecuteNonQuery(strSQL);
                    else
                        objDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                }
            }
            catch (Exception ExResetSectionPassStatus)
            {
                throw ExResetSectionPassStatus;
            }
        }
        #endregion
    }
}
