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
using System.Data.SqlClient;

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
        public void DeleteUndeleteSection(string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSectionName, 
            string pstrVersionID, string pstrSiteType, string pstrSectionType, string pstrDeleteType, string pstrOperFlag, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, ref bool blnStatus)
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
                    intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));

                    if (intCount > 0)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("DELETE FROM CRF_" + pstrSectionName + "_DELETE  WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CRF_" + pstrSectionName + "_DELETE SELECT * FROM CRF_" + pstrSectionName + " WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                    // if (pstrDeleteType == "Visit")
                    strQuery.Append(" AND VISITID = " + pstrVisitID);
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                else
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CRF_" + pstrSectionName + " SELECT * FROM CRF_" + pstrSectionName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                    // if ((pstrDeleteType == "Visit") || (pstrDeleteType =="Section"))
                    strQuery.Append(" AND VISITID = " + pstrVisitID);
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                    if (pstrSiteType == "P")
                    {
                        if (pstrSectionID != "0")
                        {
                            strQuery.Length = 0;
                            strQuery.Append("INSERT INTO CRF_" + pstrSectionName + "_PASS SELECT * FROM CRF_" + pstrSectionName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                            // if ((pstrDeleteType == "Visit") || (pstrDeleteType == "Section"))
                            strQuery.Append(" AND VISITID = " + pstrVisitID);
                            pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        }
                    }
                }
                CRFHandler objCRFhandler = new CRFHandler();
                objCRFhandler.UpdateCRFDataDeleteStatus(pstrCRFObjectID, pstrVisitID, pstrSectionID, "", "", pobjDBHelper, dtrUpdate, pstrOperFlag);

                // Delete the main section data after moving the data to delete table
                strQuery.Length = 0;
                if (pstrOperFlag == "Delete")
                {
                    strQuery.Append("DELETE FROM CRF_" + pstrSectionName + "  WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                   // if (pstrDeleteType == "Visit")
                     strQuery.Append(" AND VISITID = " + pstrVisitID);
                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    strQuery.Length = 0;
                    if (pstrSiteType == "P")
                    {
                        strQuery.Append("DELETE FROM CRF_" + pstrSectionName + "_PASS WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                       // if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }
                }
                else
                {
                    strQuery.Append("DELETE FROM CRF_" + pstrSectionName + "_DELETE  WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                    //if (pstrDeleteType == "Visit")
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
                       // if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }
                    else
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO " + strMRETableName + " SELECT * FROM " + strMRETableName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                       // if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);


                        if (pstrSiteType == "P")
                        {
                            strQuery.Length = 0;
                            strQuery.Append("INSERT INTO " + strMRETableName + "_PASS SELECT * FROM " + strMRETableName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                            //if (pstrDeleteType == "Visit")
                            strQuery.Append(" AND VISITID = " + pstrVisitID);
                            pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        }
                    }

                    strQuery.Length = 0;
                    if (pstrOperFlag == "Delete")
                    {
                        strQuery.Append("DELETE FROM " + strMRETableName + " WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        // if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                        strQuery.Length = 0;
                        if (pstrSiteType == "P")
                        {
                            strQuery.Append("DELETE FROM " + strMRETableName + "_PASS WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                            // if (pstrDeleteType == "Visit")
                            strQuery.Append(" AND VISITID = " + pstrVisitID);
                            pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        }
                    }
                    else
                    {
                        strQuery.Append("DELETE FROM " + strMRETableName + "_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        // if (pstrDeleteType == "Visit")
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
                    intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));

                    if (intCount > 0)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("DELETE FROM CRFMISSINGFIELDS_DELETE  WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }
                    strQuery.Length = 0;

                    strQuery.Append("INSERT INTO CRFMISSINGFIELDS_DELETE (CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE) SELECT CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE FROM CRFMISSINGFIELDS WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                    // if (pstrDeleteType == "Visit")
                    strQuery.Append(" AND VISITID = " + pstrVisitID);
                    // else if (pstrDeleteType == "Section")
                    strQuery.Append(" AND SECTIONID = " + pstrSectionID);

                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                else
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CRFMISSINGFIELDS (CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE) SELECT CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE FROM CRFMISSINGFIELDS_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                   // if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                   // else if (pstrDeleteType == "Section")
                        strQuery.Append(" AND SECTIONID = " + pstrSectionID);

                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                    if (pstrSiteType == "P")
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO CRFMISSINGFIELDS_PASS (CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE) SELECT CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE FROM CRFMISSINGFIELDS_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        // if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                        //  else if (pstrDeleteType == "Section")
                        strQuery.Append(" AND SECTIONID = " + pstrSectionID);
                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }
                }


                

                // Delete from CRFMISSINGFIELDS table
                strQuery.Length = 0;
                if (pstrOperFlag == "Delete")
                {
                    strQuery.Append("DELETE FROM CRFMISSINGFIELDS WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                    //if (pstrDeleteType == "Visit")
                    strQuery.Append(" AND VISITID = " + pstrVisitID);
                    // else if (pstrDeleteType == "Section")
                    strQuery.Append(" AND SECTIONID = " + pstrSectionID);

                    pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    strQuery.Length = 0;
                    if (pstrSiteType == "P")
                    {
                        strQuery.Append("DELETE FROM CRFMISSINGFIELDS_PASS WHERE CRFOBJECTID =  " + pstrCRFObjectID);
                        // if (pstrDeleteType == "Visit")
                        strQuery.Append(" AND VISITID = " + pstrVisitID);
                        // else if (pstrDeleteType == "Section")
                        strQuery.Append(" AND SECTIONID = " + pstrSectionID);

                        pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }
                }
                else
                {
                    strQuery.Append("DELETE FROM CRFMISSINGFIELDS_DELETE WHERE CRFOBJECTID =  " + pstrCRFObjectID);

                    // if (pstrDeleteType == "Visit")
                    strQuery.Append(" AND VISITID = " + pstrVisitID);
                    // else if (pstrDeleteType == "Section")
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
                string strSQL = " SELECT STATUS,LOCKSTATUS,MONITORSTATUS,ESIGSTATUS,ISCURRENT,CRFTRACKPAGESTATUS,PASSSTATUS, FREEZESTATUS,FORCECOMPLETE FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                DataTable dtblStatus = objDBHelper.FillDataTable(strSQL);
                if (dtblStatus != null)
                {
                    pstrSecStatus = GetSectionStatus(dtblStatus.Rows[0]["STATUS"].ToString(), dtblStatus.Rows[0]["ESIGSTATUS"].ToString(), dtblStatus.Rows[0]["MONITORSTATUS"].ToString(), dtblStatus.Rows[0]["LOCKSTATUS"].ToString(), dtblStatus.Rows[0]["FREEZESTATUS"].ToString(), dtblStatus.Rows[0]["FORCECOMPLETE"].ToString());
                    pintCurrentSec = Convert.ToInt32(dtblStatus.Rows[0]["ISCURRENT"]);
                }
            }
            catch (Exception ExGetSectionStatus)
            {
                throw ExGetSectionStatus;
            }
        }

        public void GetMonitorStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref string pstrMonitorStatus)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT MONITORSTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID = '" + pstrSectionID + "'";
                DataTable dtblStatus = objDBHelper.FillDataTable(strSQL);
                if (dtblStatus != null)
                    pstrMonitorStatus = Convert.ToString(dtblStatus.Rows[0]["MONITORSTATUS"]);
            }
            catch (Exception ExGetMonitorStatus)
            {
                throw ExGetMonitorStatus;
            }
        }

        public void GetlastSubmittedHeader(string pstrTrialName, string pstrCRFObjectID, string pstrHeaderTable, ref string pstrVisitID, ref string pstrSectionID)
        {
            try
            {
                string strSRETableName = "";
                if (pstrHeaderTable.Contains("CRF_"))
                {
                    strSRETableName = pstrHeaderTable;
                }
                else
                {
                 strSRETableName = "CRF_" + pstrHeaderTable;
                }
                string strSQL = "";
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = " SELECT TOP  1 " + strSRETableName + ".SECTIONID," + strSRETableName + ".VISITID FROM " + strSRETableName + " " +
                                       "INNER JOIN CRFAUDITTRAILS ON CRFAUDITTRAILS.CRFOBJECTID = " + strSRETableName + ".CRFOBJECTID " +
                                       "AND CRFAUDITTRAILS.VISITID = " + strSRETableName + ".VISITID AND CRFAUDITTRAILS.SECTIONID = " + strSRETableName + ".SECTIONID " +
                                       "WHERE " + strSRETableName + ".CRFOBJECTID = " + pstrCRFObjectID + " AND " + strSRETableName + ".VISITID !=99 ORDER BY CRFAUDITTRAILS.TIMESTAMP DESC ";

                }
                else if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = " SELECT  " + strSRETableName + ".SECTIONID," + strSRETableName + ".VISITID FROM " + strSRETableName + " " +
                                       "INNER JOIN CRFAUDITTRAILS ON CRFAUDITTRAILS.CRFOBJECTID = " + strSRETableName + ".CRFOBJECTID " +
                                       "AND CRFAUDITTRAILS.VISITID = " + strSRETableName + ".VISITID AND CRFAUDITTRAILS.SECTIONID = " + strSRETableName + ".SECTIONID " +
                                       "WHERE " + strSRETableName + ".CRFOBJECTID = " + pstrCRFObjectID + " AND " + strSRETableName + ".VISITID !=99 AND ROWNUM = 1 ORDER BY CRFAUDITTRAILS.TIMESTAMP DESC ";

                }  
                DataTable dtblStatus = objDBHelper.FillDataTable(strSQL);
                if (dtblStatus.Rows.Count >= 1)
                {
                    pstrVisitID = Convert.ToString(dtblStatus.Rows[0]["VISITID"]);
                    pstrSectionID = Convert.ToString(dtblStatus.Rows[0]["SECTIONID"]);
                }
                else
                {
                    pstrVisitID = "0";
                    pstrSectionID = "99";
                }
            }
            catch (Exception ExGetlastSubmittedHeader)
            {
                throw ExGetlastSubmittedHeader;
            }
        }

        public string GetSectionStatus(string pstrStatus, string pstrESigStatus, string pstrMonitorStatus, string pstrLockStatus, string pstrFreezeStatus,string pstrForceComplete)
        {
            string pstrSectionStatus = string.Empty;
            try
            {
                switch (pstrStatus)
                {
                    case "I":
                        pstrSectionStatus = SectionStatus.Submitted.ToString();
                        break;
                    case "C":
                        pstrSectionStatus = SectionStatus.Submitted.ToString();
                        break;
                    case "H":
                        pstrSectionStatus = SectionStatus.Deleted.ToString();
                        break;
                    case "O":
                        pstrSectionStatus = SectionStatus.Optional.ToString();
                        break;
                    case "K":
                        pstrSectionStatus = SectionStatus.Hidden.ToString();
                        break;
                    default:
                        pstrSectionStatus = SectionStatus.Incomplete.ToString();
                        break;
                }

                if (pstrSectionStatus == SectionStatus.Submitted.ToString())
                {
                    if (pstrESigStatus == "RQ" || pstrESigStatus == "IV")
                        pstrSectionStatus = SectionStatus.SignatureRequired.ToString();
                    else if (pstrESigStatus == "SD")
                        pstrSectionStatus = SectionStatus.Signed.ToString();
                    else if (pstrMonitorStatus == "M")
                        pstrSectionStatus = SectionStatus.Monitored.ToString();
                }
                
                if ((pstrStatus == "M" || pstrStatus == "K") && pstrForceComplete == "Y" &&  (pstrESigStatus == "RQ"  || pstrESigStatus == "IV"))
                    pstrSectionStatus = SectionStatus.SignatureRequired.ToString();
                else if ((pstrStatus == "M" || pstrStatus == "K") && pstrForceComplete == "Y" &&  pstrESigStatus == "SD")
                    pstrSectionStatus = SectionStatus.Signed.ToString();
                else if ((pstrStatus == "M" || pstrStatus == "K") && pstrForceComplete == "Y" &&  pstrESigStatus == "NA")
                    pstrSectionStatus = SectionStatus.Submitted.ToString();

                if (pstrLockStatus == "L")
                    pstrSectionStatus = SectionStatus.Locked.ToString();
                else if (pstrFreezeStatus == "Z")
                    pstrSectionStatus = SectionStatus.Freeze.ToString();
            }
            catch
            {
            }
            return pstrSectionStatus;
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
                    {
                        strSQL = string.Empty;
                        strSQL = "  SELECT COUNT(*) FROM ALLSECTIONLIST WHERE SECTIONID = " + pstrSectionID + " AND NOTIFY=0";
                        int lintResult = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL));
                        if (lintResult > 0)
                            objNotify.NotifyGroupSection(pstrSectionID, pstrVisitID, pstrCRFObjectID, string.Empty, pstrSecStatus, pstrTrialName);
                    }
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

        public string GetEsignStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID)
        {
            string strSecEsig = "";
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT ESIGSTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                strSecEsig =  Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                return strSecEsig;
                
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
                string strSQL = " SELECT COUNT(*) FROM SECTIONNOTES WHERE PRIORITY = 'S' AND CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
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
                                     string strLoginID,ref DataTable pdtSREData, ref DataTable pdtblMissing)
        {
            string strSQL = string.Empty;
            string lstrPassStatus = string.Empty;
            string lstrHeaderTable = string.Empty;
            string strSectionName = string.Empty;
            string strSectionLabel = string.Empty;
            string strvisitid = string.Empty;
            string strsectionid = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                DataTable dtblPassData = new DataTable();
                
                strSQL = "SELECT PASSSTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID = " + pstrCRFObjectID +
                    "  AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID;

                lstrPassStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL)).Trim().ToUpper();

                string strpapertype = GetPaperType(pstrTrialName);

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
                        else
                        {//To get header data when section not submitted
                            //GetSectionNameAndLabelForSectionID(pstrTrialName, "0", strversionID, ref strSectionName, ref strSectionLabel);
                            GetlastSubmittedHeader(pstrTrialName, pstrCRFObjectID, pstrHeaderTableName, ref strvisitid, ref strsectionid);

                            strSQL = " SELECT * FROM " + pstrHeaderTableName + " WHERE CRFOBJECTID = " + pstrCRFObjectID +
                                    " AND VISITID= " + strvisitid + " AND SECTIONID= " + strsectionid;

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

                //pstrData = objDBHelper.ExecuteScalar(strSQL).ToString();
                pstrData = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));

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
                //if (dtMRDet.Rows.Count > 0)
                //{
                    pstrMRTableName = dtMRDet.Rows[0]["TABLENAME"].ToString();
                    pstrMRTableID = dtMRDet.Rows[0]["TABLEID"].ToString();
                //}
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
                if (dtMRDet.Rows.Count > 0)
                {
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
                if (dtSecDetails.Rows.Count > 0)
                {
                    pstrSectionName = dtSecDetails.Rows[0]["SECTIONNAME"].ToString();
                    pstrSectionLabel = dtSecDetails.Rows[0]["SECTIONLABEL"].ToString();
                }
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
            SectionManagement objSecMgmt = new SectionManagement();
            FieldManagement objFldMgmt = new FieldManagement();
            DataTable ldtblMissing = new DataTable();
            string lstrSRETableName = string.Empty;
            try
            {
                strSQL = "SELECT RULEID,FIELDID,RULEOPERAND FROM CSSOURCEFIELDS WHERE VISITID =" + pstrVisitID +" AND SECTIONID="+pstrSectionID+" AND VERSIONID="+pstrVersionID;
                DataTable dtblSourceFields = pobjDBHelper.FillDataTable(strSQL);
                string[,] lstrarrRule = new string[3,dtblSourceFields.Rows.Count];
                if (pdtblFieldList == null)
                {
                    objFldMgmt.GetFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref pdtblFieldList, pobjDBHelper);
                    lstrSRETableName = GetSectionNameForSectionID(pstrTrialName, pstrSectionID, pstrVersionID);
                    lstrSRETableName = "CRF_" + lstrSRETableName;
                    strSQL = " SELECT * FROM " + lstrSRETableName + " WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID= " + pstrVisitID;
                    DBParameterCollection objDBParam = new DBParameterCollection();
                    IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(strSQL, objDBParam, pobjTrans);
                    pdtblData.Load(objIDReader);
                    objIDReader.Close();
                 }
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
                    strSQLUnDelete = "SELECT PREVSTATUS FROM CRFVISITS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID = " + pstrVisitID;
                    string lstrPrevStatus = string.Empty;
                    lstrPrevStatus = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQLUnDelete.ToString(), dtrUpdate));
                    if (lstrPrevStatus == "C")
                    {
                        strSQL = " UPDATE CRFVISITS SET PREVSTATUS = '', STATUS = '" + lstrPrevStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID = " + pstrVisitID;
                        pobjDBHelper.ExecuteNonQuery(strSQL, dtrUpdate);
                    }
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
            string strESignStatus = string.Empty;
            try
            {                
                strSQL = "";
                if (pstrDeleteUnDeleteFlag == "Delete")
                {
                    if (pstrVisitID != "" && pstrSectionID != "")
                    {
                        strSQL = "SELECT ESIGSTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + "  AND SECTIONID = " + pstrSectionID;
                        strESignStatus = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL, dtrUpdate));

                        if (strESignStatus == "SD")
                        {
                            strESignStatus = "IV";
                        }
                        strSQL = " UPDATE CRFVISITSECTIONS SET CRFTRACKPAGESTATUS=8, PREVSTATUS = STATUS, CURRENTPAGE=1, ESIGSTATUS ='" + strESignStatus + "',STATUS = '" + pstrSecStatus + "' WHERE CRFOBJECTID=" + pstrCRFObjectID;
                    }
                    else
                        strSQL = " UPDATE CRFVISITSECTIONS SET CRFTRACKPAGESTATUS=8, PREVSTATUS = STATUS, CURRENTPAGE=1, STATUS = '" + pstrSecStatus + "' WHERE CRFOBJECTID=" + pstrCRFObjectID;
                                        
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
                    strSQLUnDelete = "SELECT COUNT(STATUS) FROM CRFVISITSECTIONS WHERE  CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND STATUS IN('H','M')";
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

        /*------------------ Section Name Mapping Start----------------------*/
        #region GetSDTMSectionMapping

        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetSDTMSectionMappings
         Description : This method used to get SDTM Section Mapping table details
         Author : Vasanth.M
         Arguments : pstrtrialname,pstrAdditionalWhereCondition,pstrSortExpression,pintStartNum,pintEndNum,pstrpatient,intTotalRecords,pstrVersionID
         Returns : DataSet
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public DataSet GetSDTMSectionMappings(string pstrtrialname, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int pintTotalRecords,string pstrVersionID)
        {
            DataSet dsSdtm = new DataSet();
            DataTable ldtblTrials = null;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrtrialname);
            try
            {                
                strQuery.Length = 0;
                strQuery.Append("SELECT  SECTIONNAME,RANK,VersionID FROM");
                strQuery.Append(" ( SELECT RTRIM(LTRIM(ALLSECTIONLIST.SECTIONNAME)) AS SECTIONNAME,");
                strQuery.Append(" ROW_NUMBER() OVER (ORDER BY " + pstrSortExpression + ") AS RANK,VersionID FROM ALLSECTIONLIST)A");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" " + pstrAdditionalWhereCondition);                
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                pintTotalRecords = ldtblTrials.Rows.Count;
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" AND RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                else
                    strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By Rank ASC ");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                dsSdtm.Tables.Add(ldtblTrials);

                strQuery.Length = 0;
                strQuery.Append("SELECT  SDTMID,TrialSecName,SDTMSecName,MAPPEDSTATUS,EDITEDSTATUS,VariableMapStatus,RANK FROM ");
                strQuery.Append("( SELECT SDTMID as SDTMID,RTRIM(LTRIM(SDTMMappedSec.TrialSecName)) AS TrialSecName,RTRIM(LTRIM(SDTMMappedSec.SDTMSecName)) AS SDTMSecName,MappedStatus AS MAPPEDSTATUS,EditedStatus AS EDITEDSTATUS,VariableMapStatus,");
                strQuery.Append(" ROW_NUMBER() OVER (ORDER BY SDTMMappedSec.TrialSecName ASC) AS RANK FROM SDTMMappedSec)S");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());

                if (ldtblTrials.Rows.Count > 0 && ldtblTrials.Rows.Count == pintTotalRecords)
                    dsSdtm.Tables.Add(ldtblTrials);
                else
                {
                    objDBHelper = new DBHelper();
                    strQuery.Length = 0;
                    if(ldtblTrials.Rows.Count==0)
                    {
                    strQuery.Append("SELECT tab1.TrialSecName,tab2.DataSetName as SDTMSecName,");
                    strQuery.Append("case when tab2.DataSetName is null and tab1.TrialSecName is null then 0 ");
                    strQuery.Append("when tab1.TrialSecName=tab2.DataSetName then 1 else 0 end as MappedStatus,0 as EditedStatus ");
                    strQuery.Append("FROM (SELECT RTRIM(LTRIM(ALLSECTIONLIST.SECTIONNAME)) AS TrialSecName FROM cttrial_" + pstrtrialname + "..ALLSECTIONLIST where VersionID=" + pstrVersionID + ") tab1 ");
                    strQuery.Append("left JOIN SDTM_ALLSECTIONLIST tab2 ON tab1.TrialSecName = tab2.DataSetName");                    
                    }
                    else if (ldtblTrials.Rows.Count > 0 && ldtblTrials.Rows.Count != pintTotalRecords)
                    {
                        strQuery.Append("SELECT tab1.TrialSecName,tab2.DataSetName as SDTMSecName, ");
                        strQuery.Append("case when tab2.DataSetName is null and tab1.TrialSecName is null then 0 ");
                        strQuery.Append("when tab1.TrialSecName=tab2.DataSetName then 1 else 0 end as MappedStatus,0 as EditedStatus ");
                        strQuery.Append("FROM (SELECT RTRIM(LTRIM(ALLSECTIONLIST.SECTIONNAME)) AS TrialSecName FROM cttrial_" + pstrtrialname + "..ALLSECTIONLIST ");
                        strQuery.Append("where ALLSECTIONLIST.SECTIONNAME not in (Select TrialSecName from cttrial_" + pstrtrialname + "..SDTMMappedSec) and VersionID=" + pstrVersionID + ") tab1 ");
                        strQuery.Append("left JOIN SDTM_ALLSECTIONLIST tab2 ON tab1.TrialSecName = tab2.DataSetName");
                    }
                    ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                    ldtblTrials.TableName = "SDTMMappedSec";

                    objDBHelper = new DBHelper(pstrtrialname);
                    using (var bulkCopy = new SqlBulkCopy(objDBHelper.ConnectionString, SqlBulkCopyOptions.KeepIdentity))
                    {
                        foreach (DataColumn col in ldtblTrials.Columns)
                        {
                            bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                        }
                        bulkCopy.DestinationTableName = "SDTMMappedSec";
                        bulkCopy.BulkCopyTimeout = 600;
                        bulkCopy.WriteToServer(ldtblTrials);
                    }
                    //
                    strQuery.Length = 0;
                    if (ldtblTrials.Rows.Count> 0 && ldtblTrials.Rows.Count == pintTotalRecords)
                        strQuery.Append("SELECT * FROM SDTMMappedSec");
                    else if (ldtblTrials.Rows.Count > 0 && ldtblTrials.Rows.Count != pintTotalRecords)
                    {
                        List<string> lststrAddTrialSecName = ldtblTrials.AsEnumerable().Select(a => a.Field<string>("TrialSecName").ToString()).ToList();
                        strQuery.Append("SELECT * FROM SDTMMappedSec where TrialSecName in('" + string.Join("','", lststrAddTrialSecName) + "')");
                    }
                    DataTable ldtblTrialsList = objDBHelper.FillDataTable(strQuery.ToString());
                    
                    for (int rowIndex = 0; rowIndex < ldtblTrialsList.Rows.Count; rowIndex++)
                    {                        
                        string pTrialSecName = ldtblTrialsList.Rows[rowIndex]["TrialSecName"].ToString();
                        string pSDTMSecName = ldtblTrialsList.Rows[rowIndex]["SDTMSecName"].ToString();
                        string pSDTMID = ldtblTrialsList.Rows[rowIndex]["SDTMID"].ToString();                       
                        strQuery.Length = 0;
                        strQuery.Append("SELECT * FROM SDTMMappedSecVariable where SDTMSecID=" + pSDTMID);
                        ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                        if (ldtblTrials.Rows.Count == 0)
                        {
                            bool check = InsertSDTMMapSecVariableTab(pstrtrialname, pTrialSecName, pSDTMSecName, pSDTMID, pstrVersionID);
                            

                        }
                        
                    }
                    objDBHelper = new DBHelper(pstrtrialname);  
                    strQuery.Length = 0;
                    strQuery.Append("SELECT  SDTMID,TrialSecName,SDTMSecName,MAPPEDSTATUS,EDITEDSTATUS,VariableMapStatus,RANK FROM ");
                    strQuery.Append("( SELECT SDTMID as SDTMID,RTRIM(LTRIM(SDTMMappedSec.TrialSecName)) AS TrialSecName,RTRIM(LTRIM(SDTMMappedSec.SDTMSecName)) AS SDTMSecName,MappedStatus AS MAPPEDSTATUS,EditedStatus AS EDITEDSTATUS,VariableMapStatus,");
                    strQuery.Append(" ROW_NUMBER() OVER (ORDER BY SDTMMappedSec.TrialSecName ASC) AS RANK FROM SDTMMappedSec)S");
                    ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                    dsSdtm.Tables.Add(ldtblTrials);
                }

                objDBHelper = new DBHelper();
                strQuery.Length = 0;
                strQuery.Append("SELECT  SDTMSECTIONNAME,RANK FROM ");
                strQuery.Append("( SELECT RTRIM(LTRIM(SDTM_ALLSECTIONLIST.DataSetName)) AS SDTMSECTIONNAME,");
                strQuery.Append(" ROW_NUMBER() OVER (ORDER BY SDTM_ALLSECTIONLIST.DataSetName ASC) AS RANK FROM SDTM_ALLSECTIONLIST)S");                
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                dsSdtm.Tables.Add(ldtblTrials);

                return dsSdtm;
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrtrialname, ExGetAllClientList);
            }
            finally
                {
                    if (objDBHelper != null)
                        objDBHelper = null;
                }
            return null;
        }
        #endregion GetSDTMSectionMapping
        #region UpdateSDTMSectionMapping
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : UpdateSDTMMappedSec
      Description : Method used to Update SDTM Mapped Section details
      Author : vasanth
      Arguments : pstrTrialName,pdtblSections,pstrVersionID
      Returns : boolean
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public bool UpdateSDTMMappedSec(string pstrTrialName, DataTable pdtblSections,string pstrVersionID)
        {
            StringBuilder lstrQuery = new StringBuilder();

            IDbConnection ldconUpdate = null;
            IDbTransaction ldtrUpdate = null;
            DataTable ldtblTrials = null;
            int lintExeucteResult = 0;
            try
            {

                for (int i = 0; i < pdtblSections.Rows.Count; i++)
                {
                    DBHelper objDBHelper = new DBHelper();
                    lstrQuery.Length = 0;
                    //lstrQuery.Append("SELECT SDTMSecID,TrialSecVariableName,SDTMSecVariableName,'' as Origin,Role,Core,'' as VariableGroup,'' as CodeSubmissionValue,0 as VerticalGroup,'' as Comments,");
                    //lstrQuery.Append("case when TrialSecVariableName=SDTMSecVariableName then 1 else 0 end As MappedStatus,0 as EditedStatus ");
                    //lstrQuery.Append("FROM (SELECT (select SDTMID from cttrial_" + pstrTrialName + "..SDTMMappedSec where TrialSecName='" + pdtblSections.Rows[i]["TrialSecName"].ToString() + "') as SDTMSecID,tab1.TrialSecVariableName,tab2.SDTMSecVariableName,tab2.Role,tab2.Core ");
                    //lstrQuery.Append("FROM (SELECT FIELDNAME as TrialSecVariableName FROM cttrial_" + pstrTrialName + "..ALLFIELDLIST where sectionid=(SELECT SECTIONID FROM cttrial_" + pstrTrialName + "..ALLSECTIONLIST where SECTIONNAME='" + pdtblSections.Rows[i]["TrialSecName"].ToString() + "' and  VersionID=" + pstrVersionID + ") and  VersionID=" + pstrVersionID + ") tab1 ");
                    //lstrQuery.Append("left JOIN (select VariableNAME as SDTMSecVariableName,UPPER(FldRole) as Role,Core as Core from SDTM_ALLFIELDLIST where SECID=(SELECT SECID FROM SDTM_ALLSECTIONLIST where DataSetName='" + pdtblSections.Rows[i]["SDTMSecName"].ToString() + "')) tab2 ON tab1.TrialSecVariableName = tab2.SDTMSecVariableName)tab3");
                    lstrQuery.Append("SELECT SDTMSecID,TrialSecVariableName,SDTMSecVariableName,'' as Origin,Role,Core,'' as VariableGroup,'' as CodeSubmissionValue,0 as VerticalGroup,'' as Comments,DATATYPE as DataType,CODELIST as CodeList,MAXLEN as MaxLength,FieldLabel as FieldLabel,");
                    lstrQuery.Append("case when TrialSecVariableName=SDTMSecVariableName then 1 else 0 end As MappedStatus,0 as EditedStatus ");
                    lstrQuery.Append("FROM (SELECT (select SDTMID from cttrial_" + pstrTrialName + "..SDTMMappedSec where TrialSecName='" + pdtblSections.Rows[i]["TrialSecName"].ToString() + "') as SDTMSecID,tab1.TrialSecVariableName,tab1.DATATYPE,tab1.CODELIST,tab1.MAXLEN,tab1.FieldLabel,tab2.SDTMSecVariableName,tab2.Role,tab2.Core ");
                    lstrQuery.Append("FROM (SELECT FIELDNAME as TrialSecVariableName,DATATYPE,CODELIST,MAXLEN,FieldLabel FROM cttrial_" + pstrTrialName + "..ALLFIELDLIST where sectionid=( ");
                    lstrQuery.Append("SELECT SECTIONID FROM cttrial_" + pstrTrialName + "..ALLSECTIONLIST where SECTIONNAME='" + pdtblSections.Rows[i]["TrialSecName"].ToString() + "' and  VersionID=" + pstrVersionID + ") and  VersionID=" + pstrVersionID + " and DATATYPE<>'M' ");
                    lstrQuery.Append("union select COLUMNNAME ,COLUMNFIELDDATATYPE,COLUMNCODELISTNAME,COLUMNMAXLENGTH,ColumnLabel  from cttrial_" + pstrTrialName + "..ALLMRTABLECOLUMNDETAILS where ");
                    lstrQuery.Append("TABLEID in(SELECT TABLEID from cttrial_" + pstrTrialName + "..ALLMRTABLEDETAILS where TABLENAME in (SELECT 'CRF_'+COLUMNNAME FROM cttrial_" + pstrTrialName + "..ALLFIELDLIST where sectionid=(SELECT SECTIONID FROM cttrial_" + pstrTrialName + "..ALLSECTIONLIST where SECTIONNAME='" + pdtblSections.Rows[i]["TrialSecName"].ToString() + "' and  VersionID=" + pstrVersionID + ") and  VersionID=" + pstrVersionID + " and DATATYPE='M') and VersionID=" + pstrVersionID + ") and VersionID=" + pstrVersionID + ") tab1 ");
                    lstrQuery.Append("left JOIN (select VariableNAME as SDTMSecVariableName,UPPER(FldRole) as Role,Core as Core from SDTM_ALLFIELDLIST where SECID=(SELECT SECID FROM SDTM_ALLSECTIONLIST where DataSetName='" + pdtblSections.Rows[i]["SDTMSecName"].ToString() + "') and VariableNAME not in('STUDYID','DOMAIN','USUBJID')) tab2 ON tab1.TrialSecVariableName = tab2.SDTMSecVariableName)tab3 ");

                    ldtblTrials = objDBHelper.FillDataTable(lstrQuery.ToString());
                    objDBHelper = new DBHelper(pstrTrialName);
                    ldconUpdate = objDBHelper.GetConnObject();
                    ldtrUpdate = ldconUpdate.BeginTransaction();
                    lstrQuery.Clear();
                    lstrQuery.Length = 0;
                    lstrQuery.Append("UPDATE SDTMMappedSec SET SDTMSecName='");
                    lstrQuery.Append(pdtblSections.Rows[i]["SDTMSecName"].ToString() + "',MappedStatus=");
                    lstrQuery.Append(pdtblSections.Rows[i]["MappedStatus"].ToString() + ",EditedStatus=");
                    lstrQuery.Append(pdtblSections.Rows[i]["EditedStatus"].ToString() + " WHERE TrialSecName='");
                    lstrQuery.Append(pdtblSections.Rows[i]["TrialSecName"].ToString() + "'");
                    lintExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);
                    string pSDTMID=string.Empty;
                    for (int iRowcount = 0; iRowcount < ldtblTrials.Rows.Count; iRowcount++)
                    {
                        pSDTMID = ldtblTrials.Rows[0]["SDTMSecID"].ToString();
                        lstrQuery.Clear();
                        lstrQuery.Length = 0;
                        //lstrQuery.Append("UPDATE SDTMMappedSecVariable SET SDTMSecVariableName='" + ldtblTrials.Rows[iRowcount]["SDTMSecVariableName"] + "', MappedStatus=" + ldtblTrials.Rows[iRowcount]["MappedStatus"] + ", EditedStatus=" + ldtblTrials.Rows[iRowcount]["EditedStatus"] + " where TrialSecVariableName='" + ldtblTrials.Rows[iRowcount]["TrialSecVariableName"] + "'");
                        lstrQuery.Append("UPDATE SDTMMappedSecVariable SET SDTMSecVariableName='" + ldtblTrials.Rows[iRowcount]["SDTMSecVariableName"] + "', Origin='" + ldtblTrials.Rows[iRowcount]["Origin"] + "', Role='" + ldtblTrials.Rows[iRowcount]["Role"] + "', VariableGroup='" + ldtblTrials.Rows[iRowcount]["VariableGroup"] + "', CodeSubmissionValue='" + ldtblTrials.Rows[iRowcount]["CodeSubmissionValue"] + "', VerticalGroup=" + ldtblTrials.Rows[iRowcount]["VerticalGroup"] + ", Core='" + ldtblTrials.Rows[iRowcount]["Core"] + "', Comments='" + ldtblTrials.Rows[iRowcount]["Comments"] + "', MappedStatus=" + ldtblTrials.Rows[iRowcount]["MappedStatus"] + ", EditedStatus=" + ldtblTrials.Rows[iRowcount]["EditedStatus"] + " where TrialSecVariableName='" + ldtblTrials.Rows[iRowcount]["TrialSecVariableName"] + "' and SDTMSecID=" + ldtblTrials.Rows[iRowcount]["SDTMSecID"]);
                        objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);
                    }
                    ldtrUpdate.Commit();
                    ldtrUpdate = ldconUpdate.BeginTransaction();
                    if (pSDTMID != string.Empty)
                        UpdateVariableMappedStatus(pstrTrialName, pSDTMID, ldtrUpdate);
                    ldtrUpdate.Commit();
                    ldtrUpdate.Dispose();
                }

                return true;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
                ldtrUpdate.Rollback();
                return false;
            }
        }
        #endregion UpdateSDTMSectionMapping    
        #region UpdateVariableMappedStatus
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : UpdateVariableMappedStatus
      Description : Method used to Update SDTM Mapped Section details
      Author : vasanth
      Arguments : pstrTrialName,pdtblSections,pstrVersionID
      Returns : boolean
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public void UpdateVariableMappedStatus(string pstrtrialname, string pSDTMID, IDbTransaction ldtrUpdate)
        {
            DBHelper objDBHelper = new DBHelper(pstrtrialname);
            StringBuilder strQuery = new StringBuilder();
            DataTable ldtblTrials = null;
            //IDbConnection ldconUpdate = null;
            //IDbTransaction ldtrUpdate = null;
           // bool Updatestatus = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT (SELECT COUNT(SDTMSecID) FROM SDTMMappedSecVariable where SDTMSecID=" + pSDTMID + " and (MappedStatus=1 or EditedStatus=1)) as MappedCount,(");
                strQuery.Append("SELECT COUNT(SDTMSecID) FROM SDTMMappedSecVariable where SDTMSecID=" + pSDTMID + ")  as TotalCount ");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                int intTotalStatusCount = Convert.ToInt16(ldtblTrials.AsEnumerable().Select(a => a.Field<int>("TotalCount").ToString()).ToList()[0]);
                int intMappedStatusCount = Convert.ToInt16(ldtblTrials.AsEnumerable().Select(a => a.Field<int>("MappedCount").ToString()).ToList()[0]);
                strQuery.Length = 0;
                if (intTotalStatusCount != intMappedStatusCount)
                    strQuery.Append("UPDATE SDTMMappedSec SET VariableMapStatus=0 where SDTMID=" + pSDTMID);
                else if (intTotalStatusCount == intMappedStatusCount)
                    strQuery.Append("UPDATE SDTMMappedSec SET VariableMapStatus=1 where SDTMID=" + pSDTMID);
                objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrUpdate);
                //ldconUpdate = objDBHelper.GetConnObject();
                //ldtrUpdate = ldconUpdate.BeginTransaction();
            //    int StatusCount=objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrUpdate);
             //   Updatestatus=StatusCount > 0 ? true : false;
                //ldtrUpdate.Commit();
                //ldtrUpdate.Dispose();
                //return Updatestatus;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrtrialname, Ex);
                //ldtrUpdate.Rollback();
               // Updatestatus = false;
               // return Updatestatus;
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }

        }
        #endregion UpdateVariableMappedStatus

        /*------------------ Section Name Mapping End----------------------*/

        /*------------------ Section Variable Mapping Start----------------------*/
        #region GetSDTMSecVariableMapping

        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetSDTMSecVariableMapping
         Description : This method used to get Code List Value Mapping table details
         Author : Vasanth.M
         Arguments : pstrtrialname,pTrialCodeListName,pSDTMCodeListName, pCodeListID,pSDTMMappedStatus,pstrVersionID,pbMapstatus
         Returns : DataSet
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public DataSet GetSDTMSecVariableMapping(string pstrtrialname, string pTrialSecVariable, string pSDTMSecVariable, string pCodeListID, string pSDTMMappedStatus, string pstrVersionID, ref bool pbMapstatus)
        {
            DataSet dsSdtm = new DataSet(); ;
            DataTable ldtblTrials = null;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrtrialname);
            try
            {
                strQuery.Length = 0;
                //strQuery.Append("SELECT TrialSecVariableName FROM");
                //strQuery.Append(" ( SELECT FIELDNAME as TrialSecVariableName FROM ALLFIELDLIST where sectionid=(SELECT SECTIONID FROM ALLSECTIONLIST where SECTIONNAME='" + pTrialSecVariable + "' and VersionID=" + pstrVersionID + ") and VersionID=" + pstrVersionID + ")A");
                strQuery.Append("SELECT TrialSecVariableName,rowid FROM (");
                strQuery.Append("SELECT FIELDNAME as TrialSecVariableName,0 as rowid FROM ALLFIELDLIST where sectionid=( ");
                strQuery.Append("SELECT SECTIONID FROM ALLSECTIONLIST where SECTIONNAME='" + pTrialSecVariable + "' and  VersionID=" + pstrVersionID + ") and  VersionID=" + pstrVersionID + " and DATATYPE<>'M' ");
                strQuery.Append("union select COLUMNNAME,1 as rowid  from ALLMRTABLECOLUMNDETAILS where TABLEID in( ");
                strQuery.Append("SELECT TABLEID from ALLMRTABLEDETAILS where TABLENAME in (SELECT 'CRF_'+COLUMNNAME FROM ALLFIELDLIST where sectionid=( ");
                strQuery.Append("SELECT SECTIONID FROM ALLSECTIONLIST where SECTIONNAME='" + pTrialSecVariable + "' and  VersionID=" + pstrVersionID + ") and  VersionID=" + pstrVersionID + " and DATATYPE='M') and VersionID=" + pstrVersionID + ") and VersionID=" + pstrVersionID + ")A order by rowid");
                
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                dsSdtm.Tables.Add(ldtblTrials);
                int iTrialSecVarCount = ldtblTrials.Rows.Count;

                strQuery.Length = 0;
                strQuery.Append("SELECT * FROM SDTMMappedSecVariable where SDTMSecID=" + pCodeListID);
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                if (ldtblTrials.Rows.Count == iTrialSecVarCount)
                {
                    dsSdtm.Tables.Add(ldtblTrials);
                    int intSDTMMappedcount = ldtblTrials.AsEnumerable().Where(r => r.Field<int>("MappedStatus") == 1 || r.Field<int>("EditedStatus") == 1).Count();
                    pbMapstatus = intSDTMMappedcount == iTrialSecVarCount ? true : false;
                }
                else
                {
                    objDBHelper = new DBHelper();
                    strQuery.Length = 0;
                    //strQuery.Append("SELECT SDTMSecID,TrialSecVariableName,SDTMSecVariableName,'' as Origin,Role,Core,'' as VariableGroup,'' as CodeSubmissionValue,0 as VerticalGroup,'' as Comments,");
                    //strQuery.Append("case when TrialSecVariableName=SDTMSecVariableName then 1 else 0 end As MappedStatus,0 as EditedStatus ");
                    //strQuery.Append("FROM (SELECT " + pCodeListID + " as SDTMSecID,tab1.TrialSecVariableName,tab2.SDTMSecVariableName,tab2.Role,tab2.Core ");
                    //strQuery.Append("FROM (select a.TrialSecVariableName from ");
                    //strQuery.Append("(SELECT FIELDNAME as TrialSecVariableName FROM cttrial_" + pstrtrialname + "..ALLFIELDLIST where ALLFIELDLIST.sectionid=(SELECT SECTIONID FROM cttrial_" + pstrtrialname + "..ALLSECTIONLIST where SECTIONNAME='" + pTrialSecVariable + "' and VersionID=" + pstrVersionID + ") and VersionID=" + pstrVersionID + ")a ");
                    //strQuery.Append("where a.TrialSecVariableName not in (select TrialSecVariableName from cttrial_" + pstrtrialname + "..SDTMMappedSecVariable where sdtmsecid=" + pCodeListID + ")) tab1 ");
                    //strQuery.Append("left JOIN (select VariableNAME as SDTMSecVariableName,UPPER(FldRole) as Role, Core as Core from ");
                    //strQuery.Append("SDTM_ALLFIELDLIST where SECID=(SELECT SECID FROM SDTM_ALLSECTIONLIST where DataSetName='" + pSDTMSecVariable + "')) tab2 ");
                    //strQuery.Append("ON tab1.TrialSecVariableName = tab2.SDTMSecVariableName)tab3");
                    strQuery.Append("SELECT SDTMSecID,TrialSecVariableName,SDTMSecVariableName,'' as Origin,Role,Core,'' as VariableGroup,'' as CodeSubmissionValue,0 as VerticalGroup,'' as Comments,DATATYPE as DataType,CODELIST as CodeList,MAXLEN as MaxLength,FieldLabel as FieldLabel,");
                    strQuery.Append("case when TrialSecVariableName=SDTMSecVariableName then 1 else 0 end As MappedStatus,0 as EditedStatus ");
                    strQuery.Append("FROM (SELECT " + pCodeListID + " as SDTMSecID,tab1.TrialSecVariableName,tab1.DATATYPE,tab1.CODELIST,tab1.MAXLEN,tab1.FieldLabel,tab2.SDTMSecVariableName,tab2.Role,tab2.Core ");
                    strQuery.Append("FROM (select a.TrialSecVariableName,a.DATATYPE,a.CODELIST,a.MAXLEN,a.FieldLabel from (");
                    strQuery.Append("SELECT FIELDNAME as TrialSecVariableName,DATATYPE,CODELIST,MAXLEN,FieldLabel FROM cttrial_" + pstrtrialname + "..ALLFIELDLIST where sectionid=(");
                    strQuery.Append("SELECT SECTIONID FROM cttrial_" + pstrtrialname + "..ALLSECTIONLIST where SECTIONNAME='" + pTrialSecVariable + "' and  VersionID=" + pstrVersionID + ") and  VersionID=" + pstrVersionID + " and DATATYPE<>'M' ");
                    strQuery.Append("union select COLUMNNAME,COLUMNFIELDDATATYPE,COLUMNCODELISTNAME,COLUMNMAXLENGTH,ColumnLabel  from cttrial_" + pstrtrialname + "..ALLMRTABLECOLUMNDETAILS where TABLEID in( ");
                    strQuery.Append("SELECT TABLEID from cttrial_" + pstrtrialname + "..ALLMRTABLEDETAILS where TABLENAME in (SELECT 'CRF_'+COLUMNNAME FROM cttrial_" + pstrtrialname + "..ALLFIELDLIST where sectionid=( ");
                    strQuery.Append("SELECT SECTIONID FROM cttrial_" + pstrtrialname + "..ALLSECTIONLIST where SECTIONNAME='" + pTrialSecVariable + "' and  VersionID=" + pstrVersionID + ") and  VersionID=" + pstrVersionID + " and DATATYPE='M') and VersionID=" + pstrVersionID + ") and VersionID=" + pstrVersionID );
                    strQuery.Append(")a where a.TrialSecVariableName not in (select TrialSecVariableName from cttrial_" + pstrtrialname + "..SDTMMappedSecVariable where sdtmsecid=" + pCodeListID + ")) tab1 ");
                    strQuery.Append("left JOIN (select VariableNAME as SDTMSecVariableName,UPPER(FldRole) as Role, Core as Core from ");
                    strQuery.Append("SDTM_ALLFIELDLIST where SECID=(SELECT SECID FROM SDTM_ALLSECTIONLIST where DataSetName='" + pSDTMSecVariable + "') and VariableNAME not in('STUDYID','DOMAIN','USUBJID')) tab2 ");
                    strQuery.Append("ON tab1.TrialSecVariableName = tab2.SDTMSecVariableName)tab3");
                    ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());

                    ldtblTrials.TableName = "SDTMMappedSecVariable";
                    objDBHelper = new DBHelper(pstrtrialname);
                    IDbConnection ldconUpdate = null;
                    //IDbTransaction ldtrUpdate = null;
                    ldconUpdate = objDBHelper.GetConnObject();
                    // ldtrUpdate = ldconUpdate.BeginTransaction();
                    using (IDbTransaction ldtrUpdate = ldconUpdate.BeginTransaction())
                    {
                        try
                        {
                    using (var bulkCopy = new SqlBulkCopy(objDBHelper.ConnectionString, SqlBulkCopyOptions.KeepIdentity))
                    {
                        foreach (DataColumn col in ldtblTrials.Columns)
                        {
                            bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                        }
                        bulkCopy.DestinationTableName = "SDTMMappedSecVariable";
                        bulkCopy.BulkCopyTimeout = 600;
                        bulkCopy.WriteToServer(ldtblTrials);
                        UpdateVariableMappedStatus(pstrtrialname, pCodeListID, ldtrUpdate);
                        ldtrUpdate.Commit();
                        ldtrUpdate.Dispose();
                    }
                     }
                    catch (Exception Ex)
                    {
                        AccLogHandler.LogException(pstrtrialname, Ex);
                        ldtrUpdate.Rollback();
                    }
                }
                    strQuery.Length = 0;
                    strQuery.Append("SELECT * FROM SDTMMappedSecVariable where SDTMSecID=" + pCodeListID);
                    ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                    dsSdtm.Tables.Add(ldtblTrials);
                    int intSDTMMappedcount = ldtblTrials.AsEnumerable().Where(r => r.Field<int>("MappedStatus") == 1 || r.Field<int>("EditedStatus") == 1).Count();
                    pbMapstatus = intSDTMMappedcount == iTrialSecVarCount ? true : false;
                }
                
                if (pSDTMMappedStatus != "0")
                {
                    objDBHelper = new DBHelper();
                    strQuery.Length = 0;
                    strQuery.Append("select distinct(a.SDTMSECVARIABLE),concat(SDTMSECVARIABLE,'|',UPPER(RTRIM(LTRIM(FldRole))),'|',Core) as OriginRole,a.FLDROLE ");
                    strQuery.Append("from(select replace(VariableNAME,'--','" + pSDTMSecVariable + "') as SDTMSECVARIABLE ,UPPER(RTRIM(LTRIM(FldRole))) as FLDROLE,Core as Core from SDTM_ALLFIELDLIST ");
                    strQuery.Append("inner join SDTM_ALLSECTIONLIST on SDTM_ALLSECTIONLIST.SECID = SDTM_ALLFIELDLIST.SECID ");
                    strQuery.Append("where DataSetName in('" + pSDTMSecVariable + "','') and SDTM_ALLFIELDLIST.VariableNAME not in('STUDYID','DOMAIN','USUBJID'))a");
                    ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                }
                else
                {
                    ldtblTrials = new DataTable();
                }
                 dsSdtm.Tables.Add(ldtblTrials);
                 objDBHelper = new DBHelper();
                 strQuery.Length = 0;
                // strQuery.Append("SELECT distinct(SDTMCodeListName) FROM SDTMMappedCodeList where SDTMCodeListName is not null and SDTMCodeListName <>'' and status=1");
                 strQuery.Append("SELECT SDTMCODELISTNAME,RANK FROM ");
                 strQuery.Append("( SELECT RTRIM(LTRIM(SDTM_CODELISTS.CDISCSubmissionValue)) AS SDTMCODELISTNAME, ");
                 strQuery.Append("ROW_NUMBER() OVER (ORDER BY SDTM_CODELISTS.CDISCSubmissionValue ASC) AS RANK FROM SDTM_CODELISTS)S");
                 ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                 dsSdtm.Tables.Add(ldtblTrials);
                return dsSdtm;
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrtrialname, ExGetAllClientList);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return null;
        }
        #endregion GetSDTMSecVariableMapping
        #region InsertSDTMMapSecVariableTab
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : InsertSDTMMapSecVariableTab
      Description : Method used to Insert SDTM Variable
      Author : vasanth
      Arguments : pstrtrialname,pTrialSecName,pSDTMSecName,pSDTMID
      Returns : DataTable
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public bool InsertSDTMMapSecVariableTab(string pstrtrialname, string pTrialSecName, string pSDTMSecName, string pSDTMID, string pstrVersionID)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper();
                StringBuilder strQuery = new StringBuilder();
                DataTable ldtblTrials = null;
                strQuery.Length = 0;
                //strQuery.Append("SELECT SDTMSecID,TrialSecVariableName,SDTMSecVariableName,'' as Origin,Role,Core,'' as VariableGroup,'' as CodeSubmissionValue,0 as VerticalGroup,'' as Comments,");
                //strQuery.Append("case when TrialSecVariableName=SDTMSecVariableName then 1 else 0 end As MappedStatus,0 as EditedStatus ");
                //strQuery.Append("FROM (SELECT " + pSDTMID + " as SDTMSecID,tab1.TrialSecVariableName,tab2.SDTMSecVariableName,tab2.Role,tab2.Core ");
                //strQuery.Append("FROM (SELECT FIELDNAME as TrialSecVariableName FROM cttrial_" + pstrtrialname + "..ALLFIELDLIST where sectionid=(SELECT SECTIONID FROM cttrial_" + pstrtrialname + "..ALLSECTIONLIST where SECTIONNAME='" + pTrialSecName + "' and VersionID=" + pstrVersionID + ") and VersionID=" + pstrVersionID + ") tab1 ");
                //strQuery.Append("left JOIN (select VariableNAME as SDTMSecVariableName,UPPER(FldRole) as Role,Core as Core from SDTM_ALLFIELDLIST where SECID=(SELECT SECID FROM SDTM_ALLSECTIONLIST where DataSetName='" + pSDTMSecName + "')) tab2 ON tab1.TrialSecVariableName = tab2.SDTMSecVariableName)tab3");
                strQuery.Append("SELECT SDTMSecID,TrialSecVariableName,SDTMSecVariableName,'' as Origin,Role,Core,'' as VariableGroup,'' as CodeSubmissionValue,0 as VerticalGroup,'' as Comments,DATATYPE as DataType,CODELIST as CodeList,MAXLEN as MaxLength,FieldLabel as FieldLabel,");
                strQuery.Append("case when TrialSecVariableName=SDTMSecVariableName then 1 else 0 end As MappedStatus,0 as EditedStatus ");
                strQuery.Append("FROM (SELECT " + pSDTMID + " as SDTMSecID,tab1.TrialSecVariableName,tab1.DATATYPE,tab1.CODELIST,tab1.MAXLEN,tab1.FieldLabel,tab2.SDTMSecVariableName,tab2.Role,tab2.Core FROM (");
                strQuery.Append("SELECT FIELDNAME as TrialSecVariableName,DATATYPE,CODELIST,MAXLEN,FieldLabel  FROM cttrial_" + pstrtrialname + "..ALLFIELDLIST where sectionid=(");
                strQuery.Append("SELECT SECTIONID FROM cttrial_" + pstrtrialname + "..ALLSECTIONLIST where SECTIONNAME='" + pTrialSecName + "' and  VersionID=" + pstrVersionID + ") and  VersionID=" + pstrVersionID + " and DATATYPE<>'M'");
                strQuery.Append("union select COLUMNNAME,COLUMNFIELDDATATYPE,COLUMNCODELISTNAME,COLUMNMAXLENGTH,ColumnLabel  from cttrial_" + pstrtrialname + "..ALLMRTABLECOLUMNDETAILS where TABLEID in(");
                strQuery.Append("SELECT TABLEID from cttrial_" + pstrtrialname + "..ALLMRTABLEDETAILS where TABLENAME in (SELECT 'CRF_'+COLUMNNAME FROM cttrial_" + pstrtrialname + "..ALLFIELDLIST where sectionid=(");
                strQuery.Append("SELECT SECTIONID FROM cttrial_" + pstrtrialname + "..ALLSECTIONLIST where SECTIONNAME='" + pTrialSecName + "' and  VersionID=" + pstrVersionID + ") and  VersionID=" + pstrVersionID + " and DATATYPE='M') and VersionID=" + pstrVersionID + ") and VersionID=" + pstrVersionID +")tab1 ");
                strQuery.Append("left JOIN (select VariableNAME as SDTMSecVariableName,UPPER(FldRole) as Role,Core as Core from SDTM_ALLFIELDLIST where SECID=(SELECT SECID FROM SDTM_ALLSECTIONLIST where DataSetName='" + pSDTMSecName + "') and VariableNAME not in('STUDYID','DOMAIN','USUBJID')) tab2 ON tab1.TrialSecVariableName = tab2.SDTMSecVariableName)tab3");

                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                ldtblTrials.TableName = "SDTMMappedSecVariable";
                objDBHelper = new DBHelper(pstrtrialname);
                IDbConnection ldconUpdate = null;
                //IDbTransaction ldtrUpdate = null;
                ldconUpdate = objDBHelper.GetConnObject();
               // ldtrUpdate = ldconUpdate.BeginTransaction();
                using (IDbTransaction ldtrUpdate = ldconUpdate.BeginTransaction())
                {
                    try
                    {
                        using (var bulkCopy = new SqlBulkCopy(objDBHelper.ConnectionString, SqlBulkCopyOptions.KeepIdentity))
                        {
                            foreach (DataColumn col in ldtblTrials.Columns)
                            {
                                bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                            }
                            bulkCopy.DestinationTableName = "SDTMMappedSecVariable";
                            bulkCopy.BulkCopyTimeout = 600;
                            bulkCopy.WriteToServer(ldtblTrials);
                            UpdateVariableMappedStatus(pstrtrialname, pSDTMID, ldtrUpdate);
                            ldtrUpdate.Commit();
                            ldtrUpdate.Dispose();
                            return true;
                        }
                    }
                    catch (Exception Ex)
                    {
                        AccLogHandler.LogException(pstrtrialname, Ex);
                        ldtrUpdate.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrtrialname, Ex);
                return false;
            }
        }
        #endregion InsertSDTMMapSecVariableTab
        #region UpdateSDTMSecVariableMapping
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : UpdateSDTMSecVariableMapping
      Description : Method used to Update SDTM Code Value Mapped details
      Author : vasanth
      Arguments : pstrTrialName,pdtbSDTM
      Returns : boolean
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public bool UpdateSDTMSecVariableMapping(string pstrTrialName, DataTable pdtbSDTM)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection ldconUpdate = null;
            IDbTransaction ldtrUpdate = null;
            string CodeListID = string.Empty;
            try
            {
                ldconUpdate = objDBHelper.GetConnObject();
                ldtrUpdate = ldconUpdate.BeginTransaction();
                string pSDTMID = string.Empty;
                for (int iRowcount = 0; iRowcount < pdtbSDTM.Rows.Count; iRowcount++)
                {
                    pSDTMID=pdtbSDTM.Rows[0]["SDTMSecID"].ToString();
                    lstrQuery.Clear();
                    lstrQuery.Length = 0;
                    lstrQuery.Append("UPDATE SDTMMappedSecVariable SET SDTMSecVariableName='" + pdtbSDTM.Rows[iRowcount]["SDTMSecVariableName"] + "', Origin='" + pdtbSDTM.Rows[iRowcount]["Origin"] + "', Role='" + pdtbSDTM.Rows[iRowcount]["Role"] + "', VariableGroup='" + pdtbSDTM.Rows[iRowcount]["VariableGroup"] + "', CodeSubmissionValue='" + pdtbSDTM.Rows[iRowcount]["CodeSubmissionValue"] + "', VerticalGroup=" + pdtbSDTM.Rows[iRowcount]["VerticalGroup"] + ", Core='" + pdtbSDTM.Rows[iRowcount]["Core"] + "', Comments='" + pdtbSDTM.Rows[iRowcount]["Comments"] + "', MappedStatus=" + pdtbSDTM.Rows[iRowcount]["MappedStatus"] + ", EditedStatus=" + pdtbSDTM.Rows[iRowcount]["EditedStatus"] + " where TrialSecVariableName='" + pdtbSDTM.Rows[iRowcount]["TrialSecVariableName"] + "' and SDTMSecID=" + pdtbSDTM.Rows[iRowcount]["SDTMSecID"]);
                    objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);                   
                }
                ldtrUpdate.Commit();
                ldtrUpdate = ldconUpdate.BeginTransaction();
                if (pSDTMID!=string.Empty)
                    UpdateVariableMappedStatus(pstrTrialName, pSDTMID, ldtrUpdate);
                ldtrUpdate.Commit();
                ldtrUpdate.Dispose();
                return true;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
                ldtrUpdate.Rollback();
                return false;
            }
        }
        #endregion UpdateSDTMSecVariableMapping
        /*------------------ Section Variable Mapping end----------------------*/

        /*------------------ Section Code list Name Mapping Start----------------------*/
        #region GetCodeListMappings
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetCodeListMappings
         Description : This method used to get Code List Mapping table details
         Author : Vasanth.M
         Arguments : pstrtrialname,pstrAdditionalWhereCondition,pstrSortExpression,pintStartNum,pintEndNum,pstrpatient,pintTotalRecords
         Returns : DataSet
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public DataSet GetCodeListMappings(string pstrtrialname, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int pintTotalRecords)
        {
            DataSet dsSdtm = new DataSet(); 
            DataTable ldtblTrials = null;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrtrialname);
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT CODELISTNAME,RANK from (");
                strQuery.Append("SELECT *, ROW_NUMBER() OVER (ORDER BY CODELISTNAME) AS RANK FROM ");
                strQuery.Append("(SELECT DISTINCT RTRIM(LTRIM(CodeListName)) AS CODELISTNAME FROM CODELISTS) A )B");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" " + pstrAdditionalWhereCondition);
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                pintTotalRecords = ldtblTrials.Rows.Count;
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" AND RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                else
                    strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By RANK ASC ");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                dsSdtm.Tables.Add(ldtblTrials);

                strQuery.Length = 0;
                strQuery.Append("SELECT * FROM SDTMMappedCodeList");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());

                if (ldtblTrials.Rows.Count > 0 && ldtblTrials.Rows.Count == pintTotalRecords)
                {
                    ldtblTrials.TableName = "SDTMMappedCodeList";
                    dsSdtm.Tables.Add(ldtblTrials);
                }
                else
                {
                    objDBHelper = new DBHelper();
                    strQuery.Length = 0;
                    if(ldtblTrials.Rows.Count==0)
                    {
                        strQuery.Append("SELECT tab1.TrialCodeListName,tab2.CDISCSubmissionValue As SDTMCodeListName, 0 As Status ");
                    strQuery.Append("FROM (SELECT DISTINCT RTRIM(LTRIM(CodeListName)) AS TrialCodeListName FROM cttrial_" + pstrtrialname + "..CODELISTS) tab1 ");
                    strQuery.Append("left JOIN SDTM_CODELISTS tab2 ");
                    strQuery.Append("ON tab1.TrialCodeListName = tab2.CDISCSubmissionValue");
                    }
                    else if (ldtblTrials.Rows.Count > 0 && ldtblTrials.Rows.Count != pintTotalRecords)
                    {
                        strQuery.Append("SELECT tab1.TrialCodeListName,tab2.CDISCSubmissionValue As SDTMCodeListName, 0 As Status ");
                        strQuery.Append("FROM (SELECT DISTINCT RTRIM(LTRIM(CodeListName)) AS TrialCodeListName FROM cttrial_" + pstrtrialname + "..CODELISTS ");
                        strQuery.Append("where CodeListName not in (Select TrialCodeListName from cttrial_" + pstrtrialname + "..SDTMMappedCodeList)) tab1 ");
                        strQuery.Append("left JOIN SDTM_CODELISTS tab2 ON tab1.TrialCodeListName = tab2.CDISCSubmissionValue");
                    }
                    ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                    ldtblTrials.TableName = "SDTMMappedCodeList";

                    objDBHelper = new DBHelper(pstrtrialname);
                    using (var bulkCopy = new SqlBulkCopy(objDBHelper.ConnectionString, SqlBulkCopyOptions.KeepIdentity))
                    {
                        foreach (DataColumn col in ldtblTrials.Columns)
                        {
                            bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                        }
                        bulkCopy.DestinationTableName = "SDTMMappedCodeList";
                        bulkCopy.BulkCopyTimeout = 600;
                        bulkCopy.WriteToServer(ldtblTrials);
                    }
                    //
                    strQuery.Length = 0;
                    if (ldtblTrials.Rows.Count > 0 && ldtblTrials.Rows.Count == pintTotalRecords)
                        strQuery.Append("SELECT * FROM SDTMMappedCodeList");
                    else if (ldtblTrials.Rows.Count > 0 && ldtblTrials.Rows.Count != pintTotalRecords)
                    {
                        List<string> lststrAddTrialCodeListName = ldtblTrials.AsEnumerable().Select(a => a.Field<string>("TrialCodeListName").ToString()).ToList();
                        strQuery.Append("SELECT * FROM SDTMMappedCodeList where TrialCodeListName in('" +string.Join("','",lststrAddTrialCodeListName) + "')");
                    }
                    DataTable ldtblTrialsList = objDBHelper.FillDataTable(strQuery.ToString());
                    for (int rowIndex = 0; rowIndex < ldtblTrialsList.Rows.Count; rowIndex++)
                    {
                        string pTrialCodeListName = ldtblTrialsList.Rows[rowIndex]["TrialCodeListName"].ToString();
                        string pSDTMCodeListName = ldtblTrialsList.Rows[rowIndex]["SDTMCodeListName"].ToString();
                        string pCodeListID = ldtblTrialsList.Rows[rowIndex]["CodeListID"].ToString();
                        strQuery.Length = 0;
                        strQuery.Append("Select Count(CodeName) as CODELISTVALUECOUNT from CODELISTS where CodeListName='" + pTrialCodeListName + "'");
                        int intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                        strQuery.Length = 0;
                        strQuery.Append("SELECT * FROM SDTMMappedCodeListValue where CodeListID=" + pCodeListID);
                        ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                        if (ldtblTrials.Rows.Count == 0)
                        {
                            ldtblTrials = InsertSDTMMapCodeListTab(pstrtrialname, pTrialCodeListName, pSDTMCodeListName, pCodeListID);
                            bool pbMapstatus = false;
                            UpdateSDTMMappedCodelListMapStatus(pstrtrialname, pCodeListID, intCount, ref pbMapstatus);
                        }
                    }
                    //
                    strQuery.Length = 0;
                    strQuery.Append("SELECT * FROM SDTMMappedCodeList");
                    ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                    ldtblTrials.TableName = "SDTMMappedCodeList";
                    dsSdtm.Tables.Add(ldtblTrials);

                }
                
                objDBHelper = new DBHelper();
                strQuery.Length = 0;
                strQuery.Append("SELECT SDTMCODELISTNAME,EXTENSIBLE,RANK FROM ");
                strQuery.Append("( SELECT RTRIM(LTRIM(SDTM_CODELISTS.CDISCSubmissionValue)) AS SDTMCODELISTNAME,RTRIM(LTRIM(CodelistExtensible)) AS EXTENSIBLE,");
                strQuery.Append("ROW_NUMBER() OVER (ORDER BY SDTM_CODELISTS.CDISCSubmissionValue ASC) AS RANK FROM SDTM_CODELISTS)S");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                dsSdtm.Tables.Add(ldtblTrials);
                return dsSdtm;
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrtrialname, ExGetAllClientList);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return null;
        }
        #endregion GetCodeListMappings
        #region UpdateSDTMCodeNameMapping
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : UpdateSDTMCodeNameMapped
      Description : Method used to Update SDTM Code name Mappeds details
      Author : vasanth
      Arguments : pstrTrialName,pdtblSections
      Returns : boolean
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public bool UpdateSDTMCodeNameMapped(string pstrTrialName, string pTrialCodeListName,string pSDTMCodeListName)
        {
            StringBuilder lstrQuery = new StringBuilder();            
            IDbConnection ldconUpdate = null;
            IDbTransaction ldtrUpdate = null;
            DataTable ldtblTrials = null;
            int lintExeucteResult = 0;
            string CodeListID = string.Empty;
            bool bMatchSDTMValueEmpty = false;
            try
            {               
               DBHelper objDBHelper = new DBHelper();
               lstrQuery.Clear();
               lstrQuery.Length = 0;
               lstrQuery.Append("SELECT CodeListID,TrialCodeListValue,SDTMCodeListValue,TrialCodeSubmissionValue,SDTMCodeSubmissionValue,");
               lstrQuery.Append("case when CONVERT(varchar,TrialCodeSubmissionValue)<>'' and SDTMCodeSubmissionValue<>'' then 1 else 0 end As Status ");
               lstrQuery.Append("FROM (SELECT(SELECT CodeListID from cttrial_" + pstrTrialName + "..SDTMMappedCodeList WHERE TrialCodeListName='" + pTrialCodeListName + "') as CodeListID,");
               lstrQuery.Append("tab1.TrialCodeListValue,tab2.SDTMCodeListValue,tab1.TrialCodeSubmissionValue,tab2.SDTMCodeSubmissionValue ");
               lstrQuery.Append("FROM (Select RTRIM(LTRIM(CodeName)) as TrialCodeListValue,CodeValue as TrialCodeSubmissionValue from cttrial_" + pstrTrialName + "..CODELISTS where CodeListName='" + pTrialCodeListName + "') tab1 ");
               lstrQuery.Append("left JOIN (Select RTRIM(LTRIM(NCIPreferredTerm)) as SDTMCodeListValue, RTRIM(LTRIM(CDISCSubmissionValue))as SDTMCodeSubmissionValue from SDTM_CODENAMES where CLID ");
               lstrQuery.Append("in(SELECT CLID FROM SDTM_CODELISTS where CDISCSubmissionValue='" + pSDTMCodeListName + "')) tab2 ");
               lstrQuery.Append("ON tab1.TrialCodeListValue = tab2.SDTMCodeListValue)tab3");
               ldtblTrials = objDBHelper.FillDataTable(lstrQuery.ToString());
                //
               string lstrExtensible = string.Empty;
               if (pSDTMCodeListName != string.Empty)
               {
                   lstrQuery.Length = 0;
                   lstrQuery.Append("SELECT CodelistExtensible from SDTM_CODELISTS WHERE CDISCSubmissionValue='" + pSDTMCodeListName + "'");
                   lstrExtensible = objDBHelper.ExecuteScalar(lstrQuery.ToString()).ToString();
               }
               if (lstrExtensible.ToUpper() == "NO")
               {
                   int RowCount = ldtblTrials.AsEnumerable().Where(r => r.Field<int>("Status") == 0).Count();
                   if (RowCount > 0 && RowCount < ldtblTrials.Rows.Count)
                   {
                       for (int lstRowindex = 0; lstRowindex < ldtblTrials.Rows.Count; lstRowindex++)
                       {
                           ldtblTrials.Rows[lstRowindex]["Status"] = 0;
                       }
                   }
               }
                //
               objDBHelper = new DBHelper(pstrTrialName);
               ldconUpdate = objDBHelper.GetConnObject();
               ldtrUpdate = ldconUpdate.BeginTransaction();
               for (int iRowcount = 0; iRowcount < ldtblTrials.Rows.Count; iRowcount++)
               {
                   if (iRowcount == 0)
                       CodeListID = ldtblTrials.Rows[iRowcount]["CodeListID"].ToString();
                   if (ldtblTrials.Rows[iRowcount]["SDTMCodeListValue"].ToString() == string.Empty && ldtblTrials.Rows[iRowcount]["SDTMCodeSubmissionValue"].ToString() == string.Empty && bMatchSDTMValueEmpty == false)
                       bMatchSDTMValueEmpty=true;
                   lstrQuery.Clear();
                   lstrQuery.Length = 0;
                   lstrQuery.Append("UPDATE SDTMMappedCodeListValue SET SDTMCodeListValue='" + ldtblTrials.Rows[iRowcount]["SDTMCodeListValue"] + "', SDTMCodeSubmissionValue='" + ldtblTrials.Rows[iRowcount]["SDTMCodeSubmissionValue"] + "', Status=" + ldtblTrials.Rows[iRowcount]["Status"] + " where TrialCodeListValue='" + ldtblTrials.Rows[iRowcount]["TrialCodeListValue"] + "'");
                   objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);
               }
                //
               string lstrstatus = bMatchSDTMValueEmpty == false ? "1" : "0";
                lstrQuery.Clear();
                lstrQuery.Length = 0;
                lstrQuery.Append("UPDATE SDTMMappedCodeList SET SDTMCodeListName='");
                lstrQuery.Append(pSDTMCodeListName.Trim() + "',Status=" + lstrstatus + " WHERE TrialCodeListName='");
                lstrQuery.Append(pTrialCodeListName.Trim() + "'");                 
                lintExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);  
                ldtrUpdate.Commit();
                ldtrUpdate.Dispose();
                return true;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
                ldtrUpdate.Rollback();
                return false;
            }
        }
        #endregion UpdateSDTMCodeNameMapping
        #region UpdateSDTMMappedCodelListMapStatus
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : UpdateSDTMMappedCodelListMapStatus
      Description : Method used to Update SDTM Code List Map Status
      Author : vasanth
      Arguments : pstrtrialname,pCodeListID,pintTotalRecords,pbMapstatus
      Returns : 
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public void UpdateSDTMMappedCodelListMapStatus(string pstrtrialname, string pCodeListID, int pintTotalRecords, ref bool pbMapstatus)
        {
            DBHelper objDBHelper = new DBHelper(pstrtrialname);
            StringBuilder strQuery = new StringBuilder();
            DataTable ldtblTrials = null;
            strQuery.Append("SELECT * FROM SDTMMappedCodeListValue where CodeListID=" + pCodeListID + " and SDTMCodeListValue <>'' and SDTMCodeSubmissionValue <>''");
            ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
            int intSDTMMappedcount = ldtblTrials.Rows.Count;
            int intStatus = 0;
            if (intSDTMMappedcount == pintTotalRecords)
            {
                intStatus = 1;
            }
            
            IDbConnection ldconUpdate = null;
            IDbTransaction ldtrUpdate = null;
            int lintExeucteResult = 0;
            try
            {
                ldconUpdate = objDBHelper.GetConnObject();
                ldtrUpdate = ldconUpdate.BeginTransaction();
                strQuery.Clear();
                strQuery.Length = 0;
                strQuery.Append("UPDATE SDTMMappedCodeList SET Status="+intStatus);
                strQuery.Append("WHERE CodelistID=" + pCodeListID);
                lintExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrUpdate);
                ldtrUpdate.Commit();
                ldtrUpdate.Dispose();
                pbMapstatus = true;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrtrialname, Ex);
                ldtrUpdate.Rollback();
                pbMapstatus = false;
            }
        }
        #endregion UpdateSDTMMappedCodelListMapStatus
        /*------------------ Section Code list Name Mapping end----------------------*/

        /*------------------ Section Code list Value Mapping Start----------------------*/
        #region GetCodeListValueMapping
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetCodeListValueMapping
         Description : This method used to get Code List Value Mapping table details
         Author : Vasanth.M
         Arguments : pstrtrialname,pTrialCodeListName,pSDTMCodeListName, pCodeListID,pintTotalRecords,pbMapstatus
         Returns : DataSet
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public DataSet GetCodeListValueMapping(string pstrtrialname, string pTrialCodeListName, string pSDTMCodeListName, string pCodeListID, ref int pintTotalRecords, ref bool pbMapstatus)
        {
            DataSet dsSdtm = new DataSet(); ;
            DataTable ldtblTrials = null;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrtrialname);
            try
            {                
                strQuery.Length = 0;
                strQuery.Append("SELECT CODELISTVALUE,CODESUBVALUE FROM");
                strQuery.Append(" ( Select RTRIM(LTRIM(CodeName)) as CODELISTVALUE,CodeValue as CODESUBVALUE from CODELISTS where CodeListName='" + pTrialCodeListName + "')A");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                pintTotalRecords = ldtblTrials.Rows.Count;
                dsSdtm.Tables.Add(ldtblTrials);

                strQuery.Length = 0;
                strQuery.Append("SELECT * FROM SDTMMappedCodeListValue where CodeListID=" + pCodeListID);
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());

                if (pintTotalRecords != ldtblTrials.Rows.Count)
                {
                    objDBHelper = new DBHelper();
                    DataTable ldtblSemiTrials = null;
                    strQuery.Length = 0;
                    strQuery.Append("SELECT CodeListID,TrialCodeListValue,TrialCodeSubmissionValue,SDTMCodeListValue,SDTMCodeSubmissionValue,");
                    strQuery.Append("case when CONVERT(varchar,TrialCodeSubmissionValue)<>'' and SDTMCodeSubmissionValue<>'' then 1 else 0 end As Status ");
                    strQuery.Append("FROM (SELECT " + pCodeListID + " as CodeListID,tab1.TrialCodeListValue,tab2.SDTMCodeListValue,tab1.TrialCodeSubmissionValue,tab2.SDTMCodeSubmissionValue ");
                    strQuery.Append("FROM (SELECT TrialCodeListValue,TrialCodeSubmissionValue FROM ");
                    strQuery.Append("( Select RTRIM(LTRIM(CodeName)) as TrialCodeListValue,CodeValue as TrialCodeSubmissionValue from cttrial_" + pstrtrialname + "..CODELISTS where CodeListName='" + pTrialCodeListName + "')A ");
                    strQuery.Append("where A.TrialCodeListValue not in(SELECT TrialCodeListValue FROM cttrial_" + pstrtrialname + "..SDTMMappedCodeListValue where CodeListID=" + pCodeListID + ")) tab1 ");
                    strQuery.Append("left JOIN (Select RTRIM(LTRIM(NCIPreferredTerm)) as SDTMCodeListValue, RTRIM(LTRIM(CDISCSubmissionValue))as SDTMCodeSubmissionValue from SDTM_CODENAMES where CLID ");
                    strQuery.Append("in(SELECT CLID FROM SDTM_CODELISTS where CDISCSubmissionValue='" + pSDTMCodeListName + "')) tab2 ");
                    strQuery.Append("ON tab1.TrialCodeListValue = tab2.SDTMCodeListValue)tab3 ");

                    ldtblSemiTrials = objDBHelper.FillDataTable(strQuery.ToString());
                    ldtblSemiTrials.TableName = "SDTMMappedCodeListValue";
                    string lstrExtensible = string.Empty;
                    if (pSDTMCodeListName != string.Empty)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("SELECT CodelistExtensible from SDTM_CODELISTS WHERE CDISCSubmissionValue='" + pSDTMCodeListName + "'");
                        lstrExtensible = objDBHelper.ExecuteScalar(strQuery.ToString()).ToString();
                    }
                    if (lstrExtensible.ToUpper() == "NO")
                    {
                        int RowSemiCount = ldtblSemiTrials.AsEnumerable().Where(r => r.Field<int>("Status") == 0).Count();
                        int RowActualCount=ldtblTrials.AsEnumerable().Where(r => r.Field<int>("Status") == 0).Count();
                        int RowCount = RowSemiCount + RowActualCount;
                        int TabRowCount = ldtblTrials.Rows.Count + ldtblSemiTrials.Rows.Count;
                        if (RowCount > 0 && RowCount < TabRowCount)
                        {
                            DataRow[] drow = ldtblTrials.Select("CodeListID=" + pCodeListID);
                            for (int seccodeindex = 0; seccodeindex < drow.Length; seccodeindex++)
                            {
                                ldtblSemiTrials.Rows.Add(drow[seccodeindex].ItemArray);
                                
                            }
                            //
                            for (int lstRowindex = 0; lstRowindex < ldtblSemiTrials.Rows.Count; lstRowindex++)
                            {
                                if (ldtblSemiTrials.Rows[lstRowindex]["SDTMCodeListValue"].ToString().Trim() != null && ldtblSemiTrials.Rows[lstRowindex]["SDTMCodeListValue"].ToString().Trim() != string.Empty && ldtblSemiTrials.Rows[lstRowindex]["SDTMCodeSubmissionValue"].ToString().Trim() != null && ldtblSemiTrials.Rows[lstRowindex]["SDTMCodeSubmissionValue"].ToString().Trim() != string.Empty)
                                {
                                    ldtblSemiTrials.Rows[lstRowindex]["Status"] = 1;
                                }
                                else
                                {
                                    ldtblSemiTrials.Rows[lstRowindex]["Status"] = 0;
                                }
                            }
                            RowCount = ldtblSemiTrials.AsEnumerable().Where(r => r.Field<int>("Status") == 0).Count();
                            //
                            if (RowCount > 0 && RowCount < ldtblSemiTrials.Rows.Count)
                            {
                                for (int lstRowindex = 0; lstRowindex < ldtblSemiTrials.Rows.Count; lstRowindex++)
                                {
                                    ldtblSemiTrials.Rows[lstRowindex]["Status"] = 0;
                                }
                            }

                            IDbConnection ldconUpdate = null;
                            IDbTransaction ldtrUpdate = null;
                            int lintExeucteResult = 0;
                            try
                            {
                                objDBHelper = new DBHelper(pstrtrialname);
                                ldconUpdate = objDBHelper.GetConnObject();
                                ldtrUpdate = ldconUpdate.BeginTransaction();
                                strQuery.Clear();
                                strQuery.Length = 0;
                                strQuery.Append("Delete from SDTMMappedCodeListValue ");
                                strQuery.Append("WHERE CodelistID=" + pCodeListID);
                                lintExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrUpdate);
                                ldtrUpdate.Commit();
                                ldtrUpdate.Dispose();
                            }
                            catch (Exception Ex)
                            {
                                AccLogHandler.LogException(pstrtrialname, Ex);
                                ldtrUpdate.Rollback();
                            }

                        }
                        
                    }
                    objDBHelper = new DBHelper(pstrtrialname);
                    using (var bulkCopy = new SqlBulkCopy(objDBHelper.ConnectionString, SqlBulkCopyOptions.KeepIdentity))
                    {
                        foreach (DataColumn col in ldtblSemiTrials.Columns)
                        {
                            bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                        }
                        bulkCopy.DestinationTableName = "SDTMMappedCodeListValue";
                        bulkCopy.BulkCopyTimeout = 600;
                        bulkCopy.WriteToServer(ldtblSemiTrials);
                    }
                    strQuery.Length = 0;
                    strQuery.Append("SELECT * FROM SDTMMappedCodeListValue where CodeListID=" + pCodeListID);
                    ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                    pbMapstatus = false;
                    UpdateSDTMMappedCodelListMapStatus(pstrtrialname, pCodeListID, pintTotalRecords, ref pbMapstatus);
                }


                if (ldtblTrials.Rows.Count > 0)
                {
                    ldtblTrials.TableName = "SDTMMappedCodeListValue";
                    dsSdtm.Tables.Add(ldtblTrials);

                    int intSDTMMappedcount = ldtblTrials.AsEnumerable().Where(r => r.Field<string>("SDTMCodeListValue") != null && r.Field<string>("SDTMCodeListValue") != string.Empty && r.Field<string>("SDTMCodeSubmissionValue") != null && r.Field<string>("SDTMCodeSubmissionValue") != string.Empty).Count();
                    pbMapstatus = intSDTMMappedcount == pintTotalRecords ? true : false;
                }
                objDBHelper = new DBHelper();
                strQuery.Length = 0;
                strQuery.Append("SELECT SDTMCODELISTVALUE,SDTMCODESUBMISSIONVALUE FROM ");
                strQuery.Append("(Select RTRIM(LTRIM(NCIPreferredTerm)) as SDTMCODELISTVALUE,RTRIM(LTRIM(CDISCSubmissionValue)) as SDTMCODESUBMISSIONVALUE from SDTM_CODENAMES where CLID ");
                strQuery.Append("in(SELECT CLID FROM SDTM_CODELISTS where CDISCSubmissionValue='" + pSDTMCodeListName + "'))S");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                dsSdtm.Tables.Add(ldtblTrials);
                return dsSdtm;
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrtrialname, ExGetAllClientList);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return null;
        }
        #endregion GetSDTMSectionMapping
        #region InsertSDTMMapCodeListTab
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : InsertSDTMMapCodeListTab
      Description : Method used to Insert SDTM Code Value
      Author : vasanth
      Arguments : pstrTrialName,pTrialCodeListName,pSDTMCodeListName,pCodeListID
      Returns : DataTable
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public DataTable InsertSDTMMapCodeListTab(string pstrtrialname, string pTrialCodeListName, string pSDTMCodeListName, string pCodeListID)
        {
            DBHelper objDBHelper = new DBHelper();
            StringBuilder strQuery = new StringBuilder();
            DataTable ldtblTrials = null;
            strQuery.Length = 0;
            strQuery.Append("SELECT CodeListID,TrialCodeListValue,SDTMCodeListValue,TrialCodeSubmissionValue,SDTMCodeSubmissionValue, ");
            strQuery.Append("case when CONVERT(varchar,TrialCodeSubmissionValue)<>'' and SDTMCodeSubmissionValue<>'' then 1 else 0 end As Status ");
            strQuery.Append("FROM (SELECT " + pCodeListID + " as CodeListID,tab1.TrialCodeListValue,tab2.SDTMCodeListValue,tab1.TrialCodeSubmissionValue,tab2.SDTMCodeSubmissionValue ");
            strQuery.Append("FROM (Select RTRIM(LTRIM(CodeName)) as TrialCodeListValue,CodeValue as TrialCodeSubmissionValue from cttrial_" + pstrtrialname + "..CODELISTS where CodeListName='" + pTrialCodeListName + "') tab1 ");
            strQuery.Append("left JOIN (Select RTRIM(LTRIM(NCIPreferredTerm)) as SDTMCodeListValue, RTRIM(LTRIM(CDISCSubmissionValue))as SDTMCodeSubmissionValue from SDTM_CODENAMES where CLID ");
            strQuery.Append("in(SELECT CLID FROM SDTM_CODELISTS where CDISCSubmissionValue='" + pSDTMCodeListName + "')) tab2 ");
            strQuery.Append("ON tab1.TrialCodeListValue = tab2.SDTMCodeListValue)tab3 ");
            ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
            ldtblTrials.TableName = "SDTMMappedCodeListValue";
            string lstrExtensible = string.Empty;
            if (pSDTMCodeListName != string.Empty)
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT CodelistExtensible from SDTM_CODELISTS WHERE CDISCSubmissionValue='" + pSDTMCodeListName + "'");
                lstrExtensible = objDBHelper.ExecuteScalar(strQuery.ToString()).ToString();
            }
            if (lstrExtensible.ToUpper() == "NO")
            {
                int RowCount = ldtblTrials.AsEnumerable().Where(r => r.Field<int>("Status") == 0).Count();
                if (RowCount > 0 && RowCount < ldtblTrials.Rows.Count)
                {
                    for (int lstRowindex = 0; lstRowindex < ldtblTrials.Rows.Count; lstRowindex++)
                    {
                        ldtblTrials.Rows[lstRowindex]["Status"] = 0;
                    }
                }
            }
            objDBHelper = new DBHelper(pstrtrialname);
            using (var bulkCopy = new SqlBulkCopy(objDBHelper.ConnectionString, SqlBulkCopyOptions.KeepIdentity))
            {
                foreach (DataColumn col in ldtblTrials.Columns)
                {
                    bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                }
                bulkCopy.DestinationTableName = "SDTMMappedCodeListValue";
                bulkCopy.BulkCopyTimeout = 600;
                bulkCopy.WriteToServer(ldtblTrials);
            }
            strQuery.Length = 0;
            strQuery.Append("SELECT * FROM SDTMMappedCodeListValue where CodeListID=" + pCodeListID);
            ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
            return ldtblTrials;
        }
        #endregion InsertSDTMMapCodeListTab
        #region UpdateSDTMCodeValueMapped
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : UpdateSDTMCodeValueMapped
      Description : Method used to Update SDTM Code Value Mapped details
      Author : vasanth
      Arguments : pstrTrialName,pdtblSections,pbMapStatuschange
      Returns : boolean
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public bool UpdateSDTMCodeValueMapped(string pstrTrialName, DataTable pdtbSDTM, bool pbMapStatuschange, int pintTotalRecords)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection ldconUpdate = null;
            IDbTransaction ldtrUpdate = null;
            string CodeListID=string.Empty;
            try
            {
                ldconUpdate = objDBHelper.GetConnObject();
                ldtrUpdate = ldconUpdate.BeginTransaction();                
                for (int iRowcount = 0; iRowcount < pdtbSDTM.Rows.Count; iRowcount++)
                {
                    if (iRowcount == 0)
                        CodeListID = pdtbSDTM.Rows[iRowcount]["CodeListID"].ToString();
                    lstrQuery.Clear();
                    lstrQuery.Length = 0;
                    lstrQuery.Append("UPDATE SDTMMappedCodeListValue SET SDTMCodeListValue='" + pdtbSDTM.Rows[iRowcount]["SDTMCodeListValue"] + "', SDTMCodeSubmissionValue='" + pdtbSDTM.Rows[iRowcount]["SDTMCodeSubmissionValue"] + "', Status=" + pdtbSDTM.Rows[iRowcount]["Status"] + " where TrialCodeListValue='" + pdtbSDTM.Rows[iRowcount]["TrialCodeListValue"] + "' and CodeListID=" + pdtbSDTM.Rows[iRowcount]["CodeListID"]);
                    objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);
                }
                if (pbMapStatuschange == true && CodeListID != string.Empty)
                {
                lstrQuery.Clear();
                lstrQuery.Length = 0;
                lstrQuery.Append("UPDATE SDTMMappedCodeList SET Status=0 where CodelistID=" + CodeListID);
                objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrUpdate);  
                }
                ldtrUpdate.Commit();
                ldtrUpdate.Dispose();
                if (pbMapStatuschange == false)
                {
                    bool pbMapstatus = false;
                    UpdateSDTMMappedCodelListMapStatus(pstrTrialName, CodeListID, pintTotalRecords, ref pbMapstatus);
                }
                return true;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
                ldtrUpdate.Rollback();
                return false;
            }
        }
        #endregion UpdateSDTMCodeValueMapped   
        
        #region GetCodeListValue
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : GetCodeListValue
      Description : Method used to Get SDTM Code Value Mapped details
      Author : vasanth
      Arguments : pstrTrialName,pdtblSections,pbMapStatuschange
      Returns : DataTable
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public DataTable GetCodeListValue(string pstrtrialname, string pSDTMCodeListName)
        {
            DataTable ldtblTrials = null;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strQuery.Length = 0;
                //strQuery.Append("select distinct(SDTMCodeSubmissionValue) from SDTMMappedCodeListValue ");
                //strQuery.Append("inner join SDTMMappedCodeList on SDTMMappedCodeListValue.CodeListID=SDTMMappedCodeList.CodelistID ");
                //strQuery.Append("where SDTMMappedCodeList.SDTMCodeListName='" + pSDTMCodeListName + "'");
                ////strQuery.Append("SELECT SDTMCODELISTVALUE,SDTMCODESUBMISSIONVALUE FROM ");
                ////strQuery.Append("(Select RTRIM(LTRIM(NCIPreferredTerm)) as SDTMCODELISTVALUE,concat(RTRIM(LTRIM(NCIPreferredTerm)),'|',RTRIM(LTRIM(CDISCSubmissionValue))) as SDTMCODESUBMISSIONVALUE ");
                ////strQuery.Append("from SDTM_CODENAMES where CLID in(SELECT CLID FROM SDTM_CODELISTS where CDISCSubmissionValue='" + pSDTMCodeListName + "'))S ");
                strQuery.Append("SELECT SDTMCODELISTVALUE,SDTMCODESUBMISSIONVALUE FROM ");
                strQuery.Append("(Select RTRIM(LTRIM(NCIPreferredTerm)) as SDTMCODELISTVALUE,RTRIM(LTRIM(CDISCSubmissionValue)) as SDTMCODESUBMISSIONVALUE ");
                strQuery.Append("from SDTM_CODENAMES where CLID in(SELECT CLID FROM SDTM_CODELISTS where CDISCSubmissionValue='" + pSDTMCodeListName + "'))S ");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                return ldtblTrials;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrtrialname, Ex);
            }
            return null;
        }
        #endregion GetCodeListValue
        /*------------------ Section Code list Value Mapping end----------------------*/
        
         #region GetVariableDetails
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetVariableDetails
         Description : This method used to get Variable details
         Author : Vasanth.M
         Arguments : pSDTMVaraiableName,pstrSDTMSectionName,SDTMCore
         Returns : DataSet
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public string GetVariableDetails(string pstrSDTMVaraiableName, string pstrSDTMSectionName, string SDTMCore)
        {
            DBHelper objDBHelper = new DBHelper();     
            StringBuilder strQuery = new StringBuilder();
            DataTable ldtblTrials = null;
            strQuery.Length = 0;
            //strQuery.Append("SELECT VariableLabel,DataType,ControlledTermsCodelist,Core,CDISCNOTES "); 
            strQuery.Append("SELECT VariableLabel,DataType,ControlledTermsCodelist,CDISCNOTES "); 
            strQuery.Append("FROM SDTM_ALLFIELDLIST inner join SDTM_ALLSECTIONLIST ");
            strQuery.Append("on SDTM_ALLFIELDLIST.SECID=SDTM_ALLSECTIONLIST.SECID ");
            strQuery.Append("where VariableName='" + pstrSDTMVaraiableName + "' and DataSetName='" + pstrSDTMSectionName + "' and Core='" + SDTMCore + "'");
            ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
            if (ldtblTrials.Rows.Count== 0)            
            {
                int intSeclength = pstrSDTMSectionName.Length;
                string strSdtmsec="";
                if (pstrSDTMVaraiableName.Substring(0, intSeclength) == pstrSDTMSectionName)
                    strSdtmsec = "--" + pstrSDTMVaraiableName.Substring(intSeclength);
                else
                    strSdtmsec = pstrSDTMVaraiableName;
                strQuery.Length = 0;
                //strQuery.Append("SELECT VariableLabel,DataType,ControlledTermsCodelist,Core,CDISCNOTES ");
                strQuery.Append("SELECT VariableLabel,DataType,ControlledTermsCodelist,CDISCNOTES ");
                strQuery.Append("FROM SDTM_ALLFIELDLIST inner join SDTM_ALLSECTIONLIST ");
                strQuery.Append("on SDTM_ALLFIELDLIST.SECID=SDTM_ALLSECTIONLIST.SECID ");
                strQuery.Append("where VariableName='" + strSdtmsec + "' and DataSetName='' and Core='" + SDTMCore + "'");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
            }
            if (ldtblTrials.Rows.Count > 0)
            {
                //string strVarTypeControl = ldtblTrials.Rows[0]["VariableLabel"] + "|" + ldtblTrials.Rows[0]["DataType"] + "|" + ldtblTrials.Rows[0]["ControlledTermsCodelist"] + "|" + ldtblTrials.Rows[0]["Core"] + "|" + ldtblTrials.Rows[0]["CDISCNOTES"];
                string strVarTypeControl = ldtblTrials.Rows[0]["VariableLabel"] + "|" + ldtblTrials.Rows[0]["DataType"] + "|" + ldtblTrials.Rows[0]["ControlledTermsCodelist"] + "|"+ ldtblTrials.Rows[0]["CDISCNOTES"];
                return strVarTypeControl;
            }
           
            return "";
        }
#endregion
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : MappingCheck
         Description : This method used to get table data
         Author : Vasanth.M
         Arguments : 
         Returns : DataSet
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public bool MappingCheck()
        {
            bool exists;
            DBHelper objDBHelper = new DBHelper();
            string strQuery = string.Empty;
            try
            {
                // ANSI SQL way.  Works in PostgreSQL, MSSQL, MySQL.  
                //// var cmd = new OdbcCommand("select case when exists((select * from information_schema.tables where table_name = '" + tableName + "')) then 1 else 0 end");
               
                int strDataType = 0;
               // SDTM_ALLFIELDLIST,SDTM_ALLSECTIONLIST,SDTM_CODELISTS,SDTM_CODENAMES
                strQuery = "select case when exists((select * from information_schema.tables where table_name = 'SDTM_ALLFIELDLIST')) then 1 else 0 end";
                strDataType = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery));                
                exists = strDataType == 1;
                strQuery = "select case when exists((select * from information_schema.tables where table_name = 'SDTM_ALLSECTIONLIST')) then 1 else 0 end";
                strDataType = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery));
                exists = strDataType == 1;
                strQuery = "select case when exists((select * from information_schema.tables where table_name = 'SDTM_CODELISTS')) then 1 else 0 end";
                strDataType = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery));
                exists = strDataType == 1;
                strQuery = "select case when exists((select * from information_schema.tables where table_name = 'SDTM_CODENAMES')) then 1 else 0 end";
                strDataType = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery));
                exists = strDataType == 1;
                if (exists)
                {
                    bool bSDTM_ALLFIELDLISTstatus = false;
                    bool bSDTM_ALLSECTIONLISTstatus = false;
                    bool bSDTM_CODELISTSstatus = false;
                    bool bSDTM_CODENAMESstatus = false;
                        strQuery = "  SELECT COUNT(*) FROM SDTM_ALLFIELDLIST";
                        int lintResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                        if (lintResult > 0)
                            bSDTM_ALLFIELDLISTstatus = true;
                        strQuery = "  SELECT COUNT(*) FROM SDTM_ALLSECTIONLIST";
                        lintResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                        if (lintResult > 0)
                            bSDTM_ALLSECTIONLISTstatus = true;
                        strQuery = "  SELECT COUNT(*) FROM SDTM_CODELISTS";
                        lintResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                        if (lintResult > 0)
                            bSDTM_CODELISTSstatus = true;
                        strQuery = "  SELECT COUNT(*) FROM SDTM_CODENAMES";
                        lintResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                        if (lintResult > 0)
                            bSDTM_CODENAMESstatus = true;
                        if (bSDTM_ALLFIELDLISTstatus && bSDTM_ALLSECTIONLISTstatus && bSDTM_CODELISTSstatus && bSDTM_CODENAMESstatus)
                            exists = true;
                        else
                            exists = false;
                        
                }

                return exists;
            }
            catch
            {
                try
                {
                    // Other RDBMS.  Graceful degradation
                    exists = true;
                    ////var cmdOthers = new OdbcCommand("select 1 from " + tableName + " where 1 = 0");
                    ////cmdOthers.ExecuteNonQuery();
                    strQuery = "select case when exists((select * from information_schema.tables where table_name = 'SDTM_ALLFIELDLIST')) then 1 else 0 end";
                    objDBHelper.ExecuteNonQuery(strQuery);
                    strQuery = "select case when exists((select * from information_schema.tables where table_name = 'SDTM_ALLSECTIONLIST')) then 1 else 0 end";
                    objDBHelper.ExecuteNonQuery(strQuery);
                    strQuery = "select case when exists((select * from information_schema.tables where table_name = 'SDTM_CODELISTS')) then 1 else 0 end";
                    objDBHelper.ExecuteNonQuery(strQuery);
                    strQuery = "select case when exists((select * from information_schema.tables where table_name = 'SDTM_CODENAMES')) then 1 else 0 end";
                    objDBHelper.ExecuteNonQuery(strQuery);
                    if (exists)
                    {
                        bool bSDTM_ALLFIELDLISTstatus = false;
                        bool bSDTM_ALLSECTIONLISTstatus = false;
                        bool bSDTM_CODELISTSstatus = false;
                        bool bSDTM_CODENAMESstatus = false;
                        strQuery = "  SELECT COUNT(*) FROM SDTM_ALLFIELDLIST";
                        int lintResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                        if (lintResult > 0)
                            bSDTM_ALLFIELDLISTstatus = true;
                        strQuery = "  SELECT COUNT(*) FROM SDTM_ALLSECTIONLIST";
                        lintResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                        if (lintResult > 0)
                            bSDTM_ALLSECTIONLISTstatus = true;
                        strQuery = "  SELECT COUNT(*) FROM SDTM_CODELISTS";
                        lintResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                        if (lintResult > 0)
                            bSDTM_CODELISTSstatus = true;
                        strQuery = "  SELECT COUNT(*) FROM SDTM_CODENAMES";
                        lintResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                        if (lintResult > 0)
                            bSDTM_CODENAMESstatus = true;
                        if (bSDTM_ALLFIELDLISTstatus && bSDTM_ALLSECTIONLISTstatus && bSDTM_CODELISTSstatus && bSDTM_CODENAMESstatus)
                            exists = true;
                        else
                            exists = false;

                    }
                    return exists;
                }
                catch
                {
                    exists = false;
                    return exists;
                }
            }
        }

        #region GetSectionList
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : GetSectionList
      Description   : Method to get the SectionList 
      Author        : PRAKASH NATARAJAN
      Arguments     : strTrialName,pstrAdditionalWhereCondition,pstrSortExpression,pintStartNum,pintEndNum,ref intTotalRecords
      Returns       : DataTable
      ----------------------------------------------------------------------------------------------
      */
        public DataTable GetSectionList(string strTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable ldtblSectionList = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                StringBuilder lstrQuery = new StringBuilder();
                string lstrVersionID = string.Empty;
                lstrVersionID = Convert.ToString(objDBHelper.ExecuteScalar("SELECT VERSIONID FROM DEPLOYEDFORMDTLS"));
                if (lstrVersionID != string.Empty)
                {
                    lstrQuery.Length = 0;
                    lstrQuery.Append("SELECT SECTIONID,SECTION_NAME,VERSIONID,RANK,TOTALROWCOUNT FROM ( SELECT SECTIONID,S.SECTIONNAME AS SECTION_NAME,S.VERSIONID,ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + ") AS RANK,");
                    lstrQuery.Append("COUNT(SECTIONID) OVER ( ORDER BY SECTIONID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING ) TOTALROWCOUNT ");
                    lstrQuery.Append("FROM ALLSECTIONLIST S  WHERE S.VERSIONID = " + lstrVersionID);
                    if (pstrAdditionalWhereCondition.Length > 0)
                        lstrQuery.Append(pstrAdditionalWhereCondition);
                    lstrQuery.Append(" )A");
                    lstrQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                    lstrQuery.Append(" ORDER BY RANK ASC ");
                    ldtblSectionList = objDBHelper.FillDataTable(Convert.ToString(lstrQuery));
                    if (ldtblSectionList != null && ldtblSectionList.Rows.Count > 0)
                    {
                        intTotalRecords = Convert.ToInt32(ldtblSectionList.Rows[0]["TOTALROWCOUNT"]);
                        ldtblSectionList.Columns.Remove("TOTALROWCOUNT");
                    }
                }
                return ldtblSectionList;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException("strTrialName", ex);
            }
            return new DataTable();
        }


        public void GetMREDataForDeletedRows(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrMRETableName, string pstrSearchString, ref DataTable pdtMREData)
        {

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT * FROM " + pstrMRETableName + " WHERE CRFOBJECTID = " + pstrCRFObjectID +
                                " AND VISITID= " + pstrVisitID + " AND DELETED = 'Y' " + pstrSearchString + " ORDER BY ROW_ID ASC";
                pdtMREData = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetMREDataForDeletedRows)
            {
                throw exGetMREDataForDeletedRows;
            }
        }

        public void UpdateCurrentPage(string pstrTrialName, string pstrCurrentPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            int intCurrentPage = 1;
            try
            {
                if (pstrCurrentPage == string.Empty)
                    intCurrentPage = 1;
                else
                    Int32.TryParse(pstrCurrentPage, out intCurrentPage);

                string strSQL = " UPDATE CRFVISITSECTIONS SET CURRENTPAGE=" + intCurrentPage + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
            }
            catch (Exception exUpdateCurrentPage)
            {
                throw exUpdateCurrentPage;
            }
        }

        public void GetCurrentPage(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref int pintCurrentPage)
        {
            int intDefaultCurrentPage = 1;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT CURRENTPAGE FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                object lobjResult = objDBHelper.ExecuteScalar(strSQL);
                pintCurrentPage = (lobjResult == DBNull.Value) ? intDefaultCurrentPage : Convert.ToInt32(lobjResult);
            }
            catch (Exception ExGetCurrentPage)
            {
                throw ExGetCurrentPage;
            }
        }

        public bool IsTableMREType(string pstrTrialName, string pstrSectionID, string pstrVersionID)
        {
            bool lblnReturn = false;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT TABLEID FROM ALLMRTABLEDETAILS WHERE MRETYPE = 1 AND SECTIONID='" + pstrSectionID + "' AND VERSIONID='" + pstrVersionID + "'";
                object lobjResult = objDBHelper.ExecuteScalar(strSQL);
                lblnReturn = (lobjResult == DBNull.Value) ? false : true;
            }
            catch (Exception ExIsTableMREType)
            {
                throw ExIsTableMREType;
            }
            return lblnReturn;
        }

        #endregion GetTrialsBackupLog
    }
}
