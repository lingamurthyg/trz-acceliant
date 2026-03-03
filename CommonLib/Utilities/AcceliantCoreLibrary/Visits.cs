/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Visits.cs
Type : Business Object 
Description : This class is helps to do operations related to CRF visits.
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
using System.IO;
namespace Acceliant.CoreLibrary
{
    public class VisitManagement
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetVisitSectionList
         Description : To Get Visit and section list of the CRF
         Author : Prabhakaran.K
         Arguments : 
         Returns : 
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public DataTable GetVisitSectionList(string pstrTrialName, string pstrCRFObjectID, string pstrSiteType, string pstrDelView, int pintRoleID)
        {

            string strSQL = string.Empty;
            string strFlowSQL = string.Empty;
            string lstrTrialType=string.Empty;
            string lstrType=string.Empty;

            try
            {
                CTAdmin objCTAdmin = new CTAdmin();
                lstrTrialType = objCTAdmin.GetTrialType(pstrTrialName);
                if (lstrTrialType != "No")
                    lstrType = "P";
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                //strSQL = " SELECT A.VISITID, A.VISITNAME, A.VISITTYPE, A.STATUS AS VISITSTATUS, A.LOCKSTATUS VISITLOCKSTATUS, A.FREEZESTATUS AS VISITFREEZESTATUS, B.SECTIONID, " +
                //         " B.SECTIONNAME, B.SECTIONLABEL, B.STATUS, B.ISCURRENT, B.CRFTRACKPAGESTATUS," +
                //         " B.PASSSTATUS, B.LOCKSTATUS, B.ESIGSTATUS,B.MONITORSTATUS, A.VISITORDER, B.TABORDER, B.FREEZESTATUS " +
                //         " FROM CRFVISITS A, CRFVISITSECTIONS B " +
                //         " WHERE A.CRFOBJECTID = " + pstrCRFObjectID + " AND {0} AND A.CRFOBJECTID = B.CRFOBJECTID AND " +
                //         " A.VISITID = B.VISITID ORDER BY VISITORDER, TABORDER ASC";
                
                //Fetching the Current Version ID for the given subject
                strSQL = " SELECT CURRVERSIONID FROM CRFDATA where crfobjectid = " + pstrCRFObjectID;
                string strCurrVersionID = objDBHelper.ExecuteScalar(strSQL).ToString();

                if (Configuration.DefaultConnection.Equals(strOracle))
                {
                    strSQL = "SELECT DISTINCT CRFVISITS.VISITID, CRFVISITS.VISITNAME AS VNAME, CRFVISITS.VISITTYPE, CRFVISITS.STATUS AS VISITSTATUS, CRFVISITS.LOCKSTATUS VISITLOCKSTATUS,GETSECTIONNOTES(CRFVISITS.CRFOBJECTID,CRFVISITS.VISITID,CRFVISITSECTIONS.SECTIONID) NOTES," +
                       " GETSECTIONATTACHMENTS(CRFVISITS.CRFOBJECTID,CRFVISITS.VISITID,CRFVISITSECTIONS.SECTIONID) ATTACHMENTS, CRFVISITS.FREEZESTATUS AS VISITFREEZESTATUS, CRFVISITSECTIONS.SECTIONID, " +
                       " CRFVISITSECTIONS.SECTIONNAME, CRFVISITSECTIONS.SECTIONLABEL, CRFVISITSECTIONS.STATUS, CRFVISITSECTIONS.ISCURRENT, " +
                       " CRFVISITSECTIONS.CRFTRACKPAGESTATUS, CRFVISITSECTIONS.PASSSTATUS, CRFVISITSECTIONS.LOCKSTATUS, " +
                       " CRFVISITSECTIONS.ESIGSTATUS,CRFVISITSECTIONS.FORCECOMPLETE,CRFVISITSECTIONS.MONITORSTATUS, CRFVISITS.VISITORDER, CRFVISITSECTIONS.TABORDER, CRFVISITSECTIONS.FREEZESTATUS, " +
                       " CASE WHEN CRFVISITS.VISITID < 6000 THEN ALLVISITLIST.VISITLABEL ELSE CRFVISITS.VISITNAME END AS VISITNAME " +
                       " FROM CRFVISITS " +
                       " INNER JOIN CRFVISITSECTIONS ON CRFVISITS.CRFOBJECTID = CRFVISITSECTIONS.CRFOBJECTID " +
                       " LEFT OUTER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = CRFVISITS.VISITID AND ALLVISITLIST.VERSIONID = " + strCurrVersionID ;
                    if (lstrType != "P")
                    {
                        strSQL = strSQL + " WHERE CRFVISITS.CRFOBJECTID = " + pstrCRFObjectID + " AND {0} AND CRFVISITS.VISITID = CRFVISITSECTIONS.VISITID AND CRFVISITSECTIONS.SECTIONID " +
                        " NOT IN (SELECT SECTIONID FROM FORMACCESS WHERE FORMACCESS.ACCESSTYPE=0 AND FORMACCESS.ROLEID=" + pintRoleID + ") ORDER BY VISITORDER, TABORDER ASC ";
                    }
                    else
                    {
                        strSQL = strSQL + " WHERE CRFVISITS.CRFOBJECTID = " + pstrCRFObjectID + " AND {0} AND " +
                            " CRFVISITS.VISITID = CRFVISITSECTIONS.VISITID  ORDER BY VISITORDER, TABORDER ASC ";
                    }
                }
                else if (Configuration.DefaultConnection.Equals(strSqlServer))
                {
                    strSQL = "SELECT DISTINCT CRFVISITS.VISITID, CRFVISITS.VISITNAME AS VNAME, CRFVISITS.VISITTYPE, CRFVISITS.STATUS AS VISITSTATUS, CRFVISITS.LOCKSTATUS VISITLOCKSTATUS,  dbo.GETSECTIONNOTES(CRFVISITS.CRFOBJECTID,CRFVISITS.VISITID,CRFVISITSECTIONS.SECTIONID) NOTES," +
                        " dbo.GETSECTIONATTACHMENTS(CRFVISITS.CRFOBJECTID,CRFVISITS.VISITID,CRFVISITSECTIONS.SECTIONID) ATTACHMENTS, CRFVISITS.FREEZESTATUS AS VISITFREEZESTATUS, CRFVISITSECTIONS.SECTIONID, " +
                        " CRFVISITSECTIONS.SECTIONNAME, CRFVISITSECTIONS.SECTIONLABEL, CRFVISITSECTIONS.STATUS, CRFVISITSECTIONS.ISCURRENT, " +
                        " CRFVISITSECTIONS.CRFTRACKPAGESTATUS, CRFVISITSECTIONS.PASSSTATUS, CRFVISITSECTIONS.LOCKSTATUS, " +
                        " CRFVISITSECTIONS.ESIGSTATUS,CRFVISITSECTIONS.FORCECOMPLETE,CRFVISITSECTIONS.MONITORSTATUS, CRFVISITS.VISITORDER, CRFVISITSECTIONS.TABORDER, CRFVISITSECTIONS.FREEZESTATUS, " +
                        " CASE WHEN CRFVISITS.VISITID < 6000 THEN ALLVISITLIST.VISITLABEL ELSE CRFVISITS.VISITNAME END AS VISITNAME " +
                        " FROM CRFVISITS " +
                        " INNER JOIN CRFVISITSECTIONS ON CRFVISITS.CRFOBJECTID = CRFVISITSECTIONS.CRFOBJECTID " +
                        " LEFT OUTER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = CRFVISITS.VISITID AND ALLVISITLIST.VERSIONID = " + strCurrVersionID ;
                    if (lstrType != "P")
                    {
                        strSQL = strSQL + " WHERE CRFVISITS.CRFOBJECTID = " + pstrCRFObjectID + " AND {0} AND CRFVISITS.VISITID = CRFVISITSECTIONS.VISITID AND CRFVISITSECTIONS.SECTIONID " +
                         " NOT IN (SELECT SECTIONID FROM FORMACCESS WHERE FORMACCESS.ACCESSTYPE=0 AND FORMACCESS.ROLEID=" + pintRoleID + ") ORDER BY VISITORDER, TABORDER ASC ";
                    }
                    else
                    {
                        strSQL = strSQL + " WHERE CRFVISITS.CRFOBJECTID = " + pstrCRFObjectID + " AND {0} AND " +
                            " CRFVISITS.VISITID = CRFVISITSECTIONS.VISITID  ORDER BY VISITORDER, TABORDER ASC ";
                    }
                }

                if (pstrDelView == "N")
                {
                    strSQL = string.Format(strSQL, " CRFVISITSECTIONS.STATUS NOT IN ('O','K')  AND CRFVISITSECTIONS.SECTIONID != 0 ");
                }
                else
                {
                    strSQL = string.Format(strSQL, " CRFVISITSECTIONS.STATUS IN ('H') ");
                }
                DataTable objDTVisits = objDBHelper.FillDataTable(strSQL);


                SectionManagement objSectionMgmt = new SectionManagement();
                Query objQueryStatus = new Query();
                if (objDTVisits.Rows.Count > 0)
                {
                    objDTVisits.Columns.Add(new DataColumn("SECSTATUS", typeof(string)));
                    objDTVisits.Columns.Add(new DataColumn("QUERYSTATUS", typeof(bool)));
                    foreach (DataRow row in objDTVisits.Rows)
                    {
                        string lstrSecStatus = objSectionMgmt.GetSectionStatus(Convert.ToString(row["STATUS"]), Convert.ToString(row["ESIGSTATUS"]), Convert.ToString(row["MONITORSTATUS"]), Convert.ToString(row["LOCKSTATUS"]), Convert.ToString(row["FREEZESTATUS"]), Convert.ToString(row["FORCECOMPLETE"]));
                        bool lblnQueryStatus = objQueryStatus.IsOpenQueryExist(pstrTrialName, pstrCRFObjectID, Convert.ToString(row["VISITID"]), Convert.ToString(row["SECTIONID"]), pstrSiteType);
                        row["SECSTATUS"] = lstrSecStatus;
                        row["QUERYSTATUS"] = lblnQueryStatus;
                    }
                }

                return objDTVisits;
            }
            catch (Exception exGetVisitSectionList)
            {
                throw exGetVisitSectionList;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllVisitSection
        Description : To Get visit and section for offline mobile app using trial  name
        Author : Bhavya D
        Arguments : pstrTrialName
        Returns : 
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public void GetAllVisitSection(string pstrTrialName, ref DataTable dtblSection)
        {
            DBHelper objDBHelper = null;
            string strQuery = string.Empty;

            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery = "SELECT A.VISITID,C.VISITNAME,C.VISITTYPE,B.SECTIONID,B.SECTIONNAME,B.SECTIONLABEL FROM ALLVISITSECTIONSLIST A JOIN ALLSECTIONLIST B ON A.SECTIONID = B.SECTIONID JOIN ALLVISITLIST C ON A.VISITID = C.VISITID WHERE A.VISITID!= 99";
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


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetNextVisitSectionInFormFlow
        Description : To Get Next visit and section in formflow
        Author : Prabhakaran.K
        Arguments : 
        Returns : 
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetNextVisitSectionInFormFlow(string pstrTrialName, string pstrCRFObjectID, string pstrCurrVisitID, string pstrCurrSectionID,string pstrLoginID,string pstrVersionID, DBHelper pobjDBHelper,
                                                  IDbTransaction pobjTrans, ref string pstrNextVisitID, ref string pstrNextSectionID, ref string strCurrentSectionID)
        {
            {
                try
                {
                    string lstrTrialType = string.Empty;
                    string lstrType = string.Empty;
                    int lintRoleID = 0;    
                    object objSectionID;
                    string lstrSectionSQL = string.Empty;
                    string lstrQuery = string.Empty;

                    CTAdmin objCTAdmin = new CTAdmin();
                    lstrTrialType = objCTAdmin.GetTrialType(pstrTrialName);
                    if (lstrTrialType != "No")
                        lstrType = "P";                             
                    lstrSectionSQL = "SELECT ROLEID FROM CTUSER WHERE LOGINID='" + pstrLoginID + "'";
                    lintRoleID = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSectionSQL, pobjTrans));


                    lstrSectionSQL = " SELECT TOP 1  SECTIONID FROM CRFVISITSECTIONS WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND " +
                                    " VISITID =" + pstrCurrVisitID + " AND TABORDER > (SELECT TABORDER FROM CRFVISITSECTIONS " +
                                    " WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND " +
                                    " VISITID ={0} AND" +
                                    " SECTIONID =" + pstrCurrSectionID + " AND STATUS NOT IN('O','K')) AND STATUS NOT IN('K')  order by TABORDER ASC";
                    strCurrentSectionID = Convert.ToString(pobjDBHelper.ExecuteScalar(string.Format(lstrSectionSQL, pstrCurrVisitID), pobjTrans));

                    if (lstrType != "P")
                    {
                        lstrQuery = " SELECT TOP 1 SECTIONID FROM CRFVISITSECTIONS WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND " +
                               " VISITID =" + pstrCurrVisitID + " AND TABORDER > (SELECT TABORDER FROM CRFVISITSECTIONS " +
                               " WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND " +
                               " VISITID =" + pstrCurrVisitID + " AND" +
                               " SECTIONID =" + pstrCurrSectionID + " AND STATUS NOT IN('O','K')) AND SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS F WHERE F.ACCESSTYPE=0 AND F.ROLEID=" + lintRoleID + ") AND STATUS NOT IN('K') order by TABORDER ASC";
                        objSectionID = pobjDBHelper.ExecuteScalar(string.Format(lstrQuery, pstrCurrVisitID), pobjTrans);
                    }
                    else {
                        objSectionID = pobjDBHelper.ExecuteScalar(string.Format(lstrSectionSQL, pstrCurrVisitID), pobjTrans);
                    }

                    if (objSectionID != null && pstrCurrSectionID != pstrNextSectionID)
                    {
                        pstrNextVisitID = pstrCurrVisitID;
                        pstrNextSectionID = objSectionID.ToString();
                    }
                    else
                    {
                        string strVisitSQL = " SELECT VISITID FROM CRFVISITS WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND " +
                                    "  VISITORDER = (SELECT VISITORDER + 1 FROM CRFVISITS " +
                                    " WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND " +
                                    " VISITID =" + pstrCurrVisitID + "" +
                                    " AND VISITTYPE NOT IN (2,3,4))";

                        object objVisitID = pobjDBHelper.ExecuteScalar(strVisitSQL, pobjTrans);
                        if (objVisitID != null)
                        {
                            pstrNextVisitID = objVisitID.ToString();

                            lstrSectionSQL = " SELECT SECTIONID FROM CRFVISITSECTIONS A,CRFVISITS B WHERE A.CRFOBJECTID=" + pstrCRFObjectID + " AND " +
                                    " A.VISITID =" + pstrNextVisitID + " AND A.STATUS NOT IN('O','K') AND B.VISITTYPE NOT IN (3,4) AND A.CRFOBJECTID = B.CRFOBJECTID ORDER BY A.TABORDER ASC";
                            objSectionID = pobjDBHelper.ExecuteScalar(string.Format(lstrSectionSQL, pstrNextVisitID), pobjTrans);
                            if (objSectionID != null)
                            {
                                pstrNextSectionID = objSectionID.ToString();
                            }
                        }
                    }
                }
                catch (Exception GetNextVisitSectionInFormFlow)
                {
                    throw GetNextVisitSectionInFormFlow;
                }
            }
        }

        public void UpdateVisitStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrVisitStatus)
        {
           
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " UPDATE CRFVISITS SET PREVSTATUS = STATUS, STATUS = '" + pstrVisitStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'";
                objDBHelper.ExecuteNonQuery(strSQL);
            }
            catch (Exception exUpdateSectionStatus)
            {
                throw exUpdateSectionStatus;
            }
        }

        public void UpdateVisitDate(string pstrTrialName, string pstrLanguage, string pstrDeviceType, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID,
                                    string pstrVisitDate, string pstrVersionID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                AuditTrails objAudit = new AuditTrails();
                string strSQL = " SELECT {0} VISITDATE FROM CRFVISITS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'";
                
                if (Configuration.DefaultConnection.Equals(strOracle))
                    strSQL = string.Format(strSQL, "to_char(VISITDATE,'DD-MON-YYYY')");
                else if (Configuration.DefaultConnection.Equals(strSqlServer))
                    strSQL = string.Format(strSQL, "Replace(CONVERT(varchar, VISITDATE,106),' ','-')");

                string strDBVisitDate = pobjDBHelper.ExecuteScalar(strSQL, pobjTrans).ToString();
                string strResourceID = string.Empty;
                string strActionType = string.Empty;
                if (strDBVisitDate == string.Empty && pstrVisitDate == string.Empty)
                {
                    return;
                }
                strSQL = " UPDATE CRFVISITS SET VISITDATE = '" + pstrVisitDate + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'";
                pobjDBHelper.ExecuteNonQuery(strSQL,pobjTrans);

                if (strDBVisitDate == string.Empty)
                {
                    strResourceID = "RES_VISIT_VISITDATEADD";
                    strActionType = "A";
                }
                else
                {
                    strResourceID = "RES_VISIT_VISITDATEUPDATE";
                    strActionType = "U";
                }
                objAudit.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, string.Empty, string.Empty, string.Empty, pstrVersionID, pstrLoginID, 
                                           strActionType, pstrDeviceType, pstrVisitDate, strDBVisitDate, strResourceID, string.Empty, pobjDBHelper, pobjTrans);
            }
            catch (Exception exUpdateSectionStatus)
            {
                throw exUpdateSectionStatus;
            }
        }

        public void UpdateVisitStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string strSQL = "SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND STATUS NOT IN ('I','C','O','K')";
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                if (intCount == 0)
                {
                    strSQL = " UPDATE CRFVISITS SET PREVSTATUS = STATUS, STATUS = 'C' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'";
                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
     
                    //Notify visit 
                    NotifyGroup objNotify = new NotifyGroup();
                    objNotify.NotifyGroupVisit(pstrVisitID, pstrCRFObjectID, string.Empty, "C" , pstrTrialName);
                }
            }
            catch (Exception exUpdateSectionStatus)
            {
                throw exUpdateSectionStatus;
            }
        }

        public void GetFollowupVisitNames()
        {

        }

        public void GetVisitStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, ref string pstrVisitStatus)
        {            
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT STATUS,LOCKSTATUS, FREEZESTATUS FROM CRFVISITS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID ='" + pstrVisitID + "'";
                DataTable dtblVisitStatus = objDBHelper.FillDataTable(strSQL.ToString());                
                if (dtblVisitStatus.Rows.Count > 0)
                {
                    switch (dtblVisitStatus.Rows[0]["STATUS"].ToString())
                    {
                        case "A":
                            pstrVisitStatus = VisitStatus.Cancelled.ToString();
                            break;
                        default:
                            pstrVisitStatus = VisitStatus.Incomplete.ToString();
                            break;
                    }

                    if (dtblVisitStatus.Rows[0]["FREEZESTATUS"].ToString() == "Z")
                    {
                        pstrVisitStatus = FreezeStatus.Freeze.ToString();
                    }

                    if (dtblVisitStatus.Rows[0]["LOCKSTATUS"].ToString() == "L")
                    {
                        pstrVisitStatus = LockStatus.Locked.ToString();
                    }
                }

            }
            catch (Exception exGetVisitStatus)
            {
                throw exGetVisitStatus;
            }
        }
        public void GetVisitFreezeStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, ref string pstrVisitFreezeStatus)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT FREEZESTATUS FROM CRFVISITS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID ='" + pstrVisitID + "'";
                DataTable dtblVisitStatus = objDBHelper.FillDataTable(strSQL.ToString());
                if (dtblVisitStatus.Rows.Count > 0)
                {
                    pstrVisitFreezeStatus = Convert.ToString(dtblVisitStatus.Rows[0]["FREEZESTATUS"].ToString());
                }

            }
            catch (Exception exGetVisitStatus)
            {
                throw exGetVisitStatus;
            }
        }

        public int GetVisitHideFlag(string pstrTrialName, int pintCRFObjectID, string pstrLoginID)
        {
           
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT HIDEFLAG FROM CRFVISITFLOW WHERE CRFOBJECTID = " + pintCRFObjectID + " AND LOGINID ='" + pstrLoginID.Trim() + "'";
                object objHideFlag= objDBHelper.ExecuteScalar(strSQL);
                int intHideFlag = 0;
                if(objHideFlag != null)
                   intHideFlag = Convert.ToInt32(objHideFlag);

                return intHideFlag;
            }
            catch (Exception exGetVisitHideFlag)
            {
                throw exGetVisitHideFlag;
            }
        }

        public void GetVisitNameForVisitID(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, ref string pstrVisitname)
        {
            
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT VISITNAME FROM CRFVISITS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID =" + pstrVisitID ;
                pstrVisitname = objDBHelper.ExecuteScalar(strSQL).ToString();
            }
            catch (Exception exGetVisitNameForVisitID)
            {
                throw exGetVisitNameForVisitID;
            }
        }

        public bool EnableEsign(string pstrTrialName, string pstrCRFObjectID, string pstrSiteType)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                Query objQuery = new Query();
                string strSQL = "SELECT ESIGSTATUS FROM CRFDATA WHERE CRFOBJECTID = " + pstrCRFObjectID;
                string strESigStaus = objDBHelper.ExecuteScalar(strSQL).ToString();

                if (strESigStaus == "NA")
                {
                    return false;
                }

                strSQL = "SELECT COUNT(*) FROM CRFVISITSECTIONS A, CRFVISITS B  WHERE A.CRFOBJECTID = " + pstrCRFObjectID + " AND B.STATUS <> 'A' AND (( A.STATUS NOT IN('I','C','O','K') AND A.FORCECOMPLETE != 'Y')" +
                         " OR (A.ESIGSTATUS NOT IN ('NA','SD') AND A.STATUS NOT IN('O')) OR A.LOCKSTATUS = 'L' OR A.FREEZESTATUS = 'z') AND A.CRFOBJECTID = B.CRFOBJECTID AND A.VISITID=B.VISITID";
                int intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));

                if (intCount > 0)
                    return false;

                bool blnOpenQueryExist = objQuery.IsOpenQueryExistForSubject(pstrTrialName, pstrCRFObjectID, pstrSiteType);
                if (blnOpenQueryExist)
                    return false;

                return true;
            }
            catch (Exception exEnableEsign)
            {
                AccLogHandler.LogException(pstrTrialName, exEnableEsign);
                return false;
            }
        }


        public void GetVisitInfoForVisitID(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, ref DataTable dtblVisitInfo)
        {
            try
            {
                string lstrSQL = string.Empty;
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                if (Convert.ToInt32(pstrVisitID) > 5999)
                    lstrSQL = "SELECT CRFVISITS.VISITNAME,{0} VISITDATE,NUMDAYSFROMENROLLMENT,CRFVISITS.VISITWINDOW,CRFVISITS.VISITNAME AS VISITLABEL FROM CRFVISITS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND CRFVISITS.VISITID =" + pstrVisitID;
                else
                    lstrSQL = "SELECT CRFVISITS.VISITNAME,{0} VISITDATE,NUMDAYSFROMENROLLMENT,CRFVISITS.VISITWINDOW,VISITLABEL FROM CRFVISITS INNER JOIN  ALLVISITLIST ON CRFVISITS.VISITID = ALLVISITLIST.VISITID WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND CRFVISITS.VISITID =" + pstrVisitID;
                if (Configuration.DefaultConnection.Equals(strOracle))
                    lstrSQL = string.Format(lstrSQL, "to_char(VISITDATE,'DD-MON-YYYY')");
                else if (Configuration.DefaultConnection.Equals(strSqlServer))
                    lstrSQL = string.Format(lstrSQL, "Replace(CONVERT(varchar, VISITDATE,106),' ','-')");

                dtblVisitInfo = objDBHelper.FillDataTable(lstrSQL);
            }
            catch (Exception exGetVisitNameForVisitID)
            {
                throw exGetVisitNameForVisitID;
            }
        }
        public void GetVisitInfoFromAllVisits(string pstrTrialName, string pstrVisitID, ref DataTable dtblVisitInfo)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT VISITID,VISITNAME,DAYSFROMENROLLMENT,VISITWINDOW,FIELDID,REMINDERVISITID FROM ALLVISITLIST WHERE VISITID = 0";
                dtblVisitInfo = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetVisitNameForVisitID)
            {
                throw exGetVisitNameForVisitID;
            }
        }

        public void UpdateVisitHideFlag(string pstrTrialName, int pintCRFObjectID, int pintHideFlag, string pstrLoginID)
        {
            
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT COUNT(*) FROM CRFVISITFLOW WHERE CRFOBJECTID = " + pintCRFObjectID + " AND LOGINID ='" + pstrLoginID.Trim() + "'";
                int intRecCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (intRecCount != 0)
                {
                    strSQL = "UPDATE CRFVISITFLOW SET HIDEFLAG=" + pintHideFlag + " WHERE CRFOBJECTID = " + pintCRFObjectID + " AND LOGINID ='" + pstrLoginID.Trim() + "'";
                }
                else
                {
                    strSQL = "INSERT INTO CRFVISITFLOW (CRFOBJECTID,LOGINID,HIDEFLAG) VALUES ('"+ pintCRFObjectID + "','"+ pstrLoginID+"','"+ pintHideFlag +"')";
                }
                objDBHelper.ExecuteNonQuery(strSQL);
            }
            catch (Exception exGetVisitHideFlag)
            {
                throw exGetVisitHideFlag;
            }
        }


        public int GetTreeHideFlag(string pstrTrialName, string pstrLoginID)
        {

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT HIDEFLAG FROM CRFTREEHIDE WHERE LOGINID ='" + pstrLoginID.Trim() + "'";
                object objHideFlag = objDBHelper.ExecuteScalar(strSQL);
                int intHideFlag = 0;
                if (objHideFlag != null)
                    intHideFlag = Convert.ToInt32(objHideFlag);

                return intHideFlag;
            }
            catch (Exception exGetTreeHideFlag)
            {
                throw exGetTreeHideFlag;
            }
        }


        public void UpdateTreeHideFlag(string pstrTrialName, int pintHideFlag, string pstrLoginID)
        {

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT COUNT(*) FROM CRFTREEHIDE WHERE LOGINID ='" + pstrLoginID.Trim() + "'";
                int intRecCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (intRecCount != 0)
                {
                    strSQL = "UPDATE CRFTREEHIDE SET HIDEFLAG=" + pintHideFlag + " WHERE LOGINID ='" + pstrLoginID.Trim() + "'";
                }
                else
                {
                    strSQL = "INSERT INTO CRFTREEHIDE (LOGINID,HIDEFLAG) VALUES ('" + pstrLoginID + "','" + pintHideFlag + "')";
                }
                objDBHelper.ExecuteNonQuery(strSQL);
            }
            catch (Exception exUpdateTreeHideFlag)
            {
                throw exUpdateTreeHideFlag;
            }
        }

        public void UpdateLastVisitAndSection(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID)
        {
            
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "UPDATE CRFDATA SET LASTVISITID=" + pstrVisitID + ",LASTSECTIONID=" + pstrSectionID + " WHERE CRFOBJECTID = " + pstrCRFObjectID;
                objDBHelper.ExecuteNonQuery(strSQL);
            }
            catch (Exception exUpdateLastVisitAndSection)
            {
                throw exUpdateLastVisitAndSection;
            }
        }

        public void UpdateLastVisitAndSection(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID,DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string strSQL = "UPDATE CRFDATA SET LASTVISITID=" + pstrVisitID + ",LASTSECTIONID=" + pstrSectionID + " WHERE CRFOBJECTID = " + pstrCRFObjectID;
                pobjDBHelper.ExecuteNonQuery(strSQL,pobjTrans);
            }
            catch (Exception exUpdateLastVisitAndSection)
            {
                throw exUpdateLastVisitAndSection;
            }
        }

        public void GetVisitType(string pstrTrialName, string pstrVisitID, string pstrVersionID, ref string pstrVisitType)
        {
            
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT VISITTYPE FROM ALLVISITLIST WHERE VISITID='" + pstrVisitID + "' AND VERSIONID = '" + pstrVersionID + "'";
                object objVisitType = objDBHelper.ExecuteScalar(strSQL);
                if (objVisitType != null)
                {
                    switch (Convert.ToInt64(objVisitType))
                    {
                        case 0:
                            pstrVisitType = VisitType.Screening.ToString();
                            break;
                        case 1:
                            pstrVisitType = VisitType.Scheduled.ToString();
                            break;
                        case 2:
                            pstrVisitType = VisitType.Unscheduled.ToString();
                            break;
                        case 3:
                            pstrVisitType = VisitType.Ongoing.ToString();
                            break;
                        case 4:
                            pstrVisitType = VisitType.Followup.ToString();
                            break;
                    }


                }
            }
            catch (Exception exUpdateSectionStatus)
            {
                throw exUpdateSectionStatus;
            }
        }

        public void GetLastVisitAndSection(string pstrTrialName, string pstrCRFObjectID, ref string pstrVisitID, ref string pstrSectionID)
        {
           
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT LASTVISITID, LASTSECTIONID FROM CRFDATA WHERE CRFOBJECTID = " + pstrCRFObjectID;
                DataTable dtVisit = objDBHelper.FillDataTable(strSQL);
                pstrVisitID = dtVisit.Rows[0]["LASTVISITID"].ToString();
                pstrSectionID = dtVisit.Rows[0]["LASTSECTIONID"].ToString();
                if (pstrVisitID == string.Empty || pstrSectionID == string.Empty)
                {
                    dtVisit.Rows.Clear();
                    strSQL = "SELECT VISITID FROM CRFVISITS WHERE CRFOBJECTID = " + pstrCRFObjectID + " ORDER BY VISITORDER ASC ";
                    string strVisitID = objDBHelper.ExecuteScalar(strSQL).ToString();

                    strSQL = "SELECT VISITID , SECTIONID FROM CRFVISITSECTIONS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND STATUS NOT IN ('O','K') AND VISITID = " + strVisitID;
                    dtVisit = objDBHelper.FillDataTable(strSQL);

                    pstrVisitID = dtVisit.Rows[0]["LASTVISITID"].ToString();
                    pstrSectionID = dtVisit.Rows[0]["LASTSECTIONID"].ToString();
                }
            }
            catch (Exception exUpdateLastVisitAndSection)
            {
                throw exUpdateLastVisitAndSection;
            }
        }

        /*
    --------------------------------------------------------------------------------------------------------------------------------
    Function Name : CancelSubjectVisit
    Description   : This method is used to delete the subject visit
    Author        : R.SaravanaPerumal
    Arguments     : pstrTrialName,pstrLanguage,pstrLoginId,pstrDeviceType,pintCRFObjectID,pintVisitID,intFlag,pstrComment,pstrVersionID
    Returns       : N/A
    --------------------------------------------------------------------------------------------------------------------------------
    */
        public bool CancelUnCancelVisit(string pstrTrialName, string pstrLanguage, string pstrLoginId, string pstrDeviceType, string pstrCRFObjectID, string pstrVisitID, string pstrFlag, string pstrComment, string pstrVersionID)
        {
            string strSQL = string.Empty;
            string strStatus = string.Empty;
            int intStatus = -1;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            AuditTrails objAuditTrail = null;
            string strResource = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                objAuditTrail = new AuditTrails();
                if (pstrFlag == "CV") // Cancel Visit
                {
                    strStatus = "A";
                    strResource = "RES_AUDIT_CANCELVISIT";
                }
                else
                {
                    strStatus = "E";
                    strResource = "RES_LBL_UNCANCELLEDVISIT";
                }

                strSQL = "UPDATE CRFVISITS SET PREVSTATUS = STATUS, STATUS = '"+ strStatus+"' WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID;
                intStatus = Convert.ToInt32(objDBHelper.ExecuteNonQuery(strSQL, dtrUpdate));
                Subject objSubject = new Subject();
                objSubject.UpdateSubjectStatus(pstrTrialName, pstrCRFObjectID, Convert.ToInt32(pstrVisitID), objDBHelper, dtrUpdate);
                objAuditTrail.LogCRFAuditTrails(pstrTrialName,pstrLanguage, pstrCRFObjectID, pstrVisitID, string.Empty, string.Empty,string.Empty, pstrVersionID,
                  pstrLoginId, "U", pstrDeviceType, string.Empty, string.Empty, strResource, string.Empty, objDBHelper, dtrUpdate);
                dtrUpdate.Commit();
                return true;
               
            }
            catch (Exception ex)
            {
                dtrUpdate.Rollback();
                AccLogHandler.LogException(pstrTrialName, ex);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtrUpdate != null)
                {
                    dtrUpdate = null;
                }
                if (dconUpdate != null)
                {
                    dconUpdate = null;
                }
                if (objAuditTrail != null)
                {
                    objAuditTrail = null;
                }
            }
        }

        /*
     --------------------------------------------------------------------------------------------------------------------------------
     Function Name : CreateUnschVisit
     Description   : This Method is used to create the UnScheduled Visit
     Author        : R.SaravanaPerumal
     Arguments     : Trial Name
     Returns       : bool
     --------------------------------------------------------------------------------------------------------------------------------
     */
        public void CreateUnschVisit(string pstrTrialName, string pstrLanguage, string pstrLoginId, string pstrDeviceType, string pstrCRFObjectID, string pstrVersionID, string pstrVisitName, string pstrReason, string pstrSelectedSecID, string pstrAuditLogMsg, ref bool blnStatus)
        {
            DBHelper objDBHelper = null;
            DataTable dtblVisitID = null;
            int intExecuteStatus = 0;
            string strQuery = string.Empty;
            string strNewSequence = string.Empty;
            string strNewVisitName = string.Empty;
            string strOrginalVisitName = string.Empty;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            AuditTrails objAuditTrail = null;
            try
            {
                StringBuilder strSQL = new StringBuilder();
                objDBHelper = new DBHelper(pstrTrialName);
                dtblVisitID = new DataTable();
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                objAuditTrail = new AuditTrails();

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = "SELECT UNSCHEDULEDVISITID_SEQ.NEXTVAL NEXTVERID FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = "SELECT NEXT VALUE FOR UNSCHEDULEDVISITID_SEQ";

                strNewSequence = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                strSQL.Length = 0;
                strSQL.Append("INSERT INTO CRFVISITS(CRFOBJECTID,VISITID,VISITNAME,STATUS,VISITTYPE,REMINDERREQUIRED,CREATIONDETAILS,VISITORDER,SUBVISITORDER) VALUES( ");
                strSQL.Append(pstrCRFObjectID + ",");
                strSQL.Append(strNewSequence + ",");
                strSQL.Append("'" + pstrVisitName + "',");
                strSQL.Append("'E',2,0,'" + pstrReason + "',0,0)");
                objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);

                strSQL.Length = 0;
                strSQL.Append("INSERT INTO CRFVISITSECTIONS(SECTIONID,VISITID,CRFOBJECTID,SECTIONNAME,SECTIONLABEL,REMINDERREQUIRED,STATUS,ISCURRENT,LOCKSTATUS,ESIGSTATUS,MONITORSTATUS,QUERYCOMPLETE,PAGENO) SELECT SECTIONID, ");
                strSQL.Append(strNewSequence + ",");
                strSQL.Append(pstrCRFObjectID + ",");
                strSQL.Append("SECTIONNAME,SECTIONLABEL,0,'E',1,NULL,ESIGREQ,'N',0,0 ");
                strSQL.Append("FROM ALLSECTIONLIST WHERE VERSIONID = " + pstrVersionID + " AND SECTIONID IN (" + pstrSelectedSecID + ")");
                intExecuteStatus = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);

                strSQL.Length = 0;
                strSQL.Append("INSERT INTO ESIGINFO (CRFOBJECTID,VISITID,SECTIONID,CONTEXT) ");
                strSQL.Append("SELECT " + pstrCRFObjectID + ", " + strNewSequence + ", SECTIONID, ESIGTEXT FROM ");
                strSQL.Append("ALLSECTIONLIST WHERE SECTIONID IN (" + pstrSelectedSecID + ") AND ESIGREQ = 'RQ' AND VERSIONID=" + pstrVersionID + " ");
                intExecuteStatus = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);

                objAuditTrail.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, strNewSequence, string.Empty, string.Empty, string.Empty, pstrVersionID,
                                                     pstrLoginId, "U", pstrDeviceType, string.Empty, string.Empty, "RES_AUDIT_CREATEUNHVISIT", string.Empty, objDBHelper, dtrUpdate);
                
                dtrUpdate.Commit();
                blnStatus = true;
            }
            catch (Exception ex)
            {
                blnStatus = false;
                dtrUpdate.Rollback();
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtrUpdate != null)
                {
                    dtrUpdate = null;
                }
                if (dconUpdate != null)
                {
                    dconUpdate = null;
                }
                if (objAuditTrail != null)
                {
                    objAuditTrail = null;
                }
                if (dtblVisitID != null)
                {
                    dtblVisitID.Dispose();
                }
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : AddFollowUpVisit
        Description   : This Method is used to create the followupvisit
        Author        : R.SaravanaPerumal
        Arguments     : Trial Name
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void AddFollowupVisit(string pstrTrialName, string pstrLanguage, string pstrLoginId, string pstrDeviceType, string pstrCRFObjectID, string pstrNewVisitName, 
                                     string pstrCboInsertVisitList, string pstrCboFVisitList, string pstrAuditLogMsg, string pstrVersionID, string pstrOrginalVisitName, 
                                     ref bool blnStatus)
        {
            DBHelper objDBHelper = null;
            DataTable dtblVisitID = null;
            int intCurrVisitOrder = -1;
            int intExecuteStatus = 0;
            string strQuery = string.Empty;
            string strNewSequence = string.Empty;
            string strAfterVisitID = string.Empty;
            string strVisitIDList = string.Empty;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            AuditTrails objAuditTrail = null;
            try
            {
                StringBuilder strSQL = new StringBuilder();
                objDBHelper = new DBHelper(pstrTrialName);
                dtblVisitID = new DataTable();
                dconUpdate = objDBHelper.GetConnObject();
                objAuditTrail = new AuditTrails();
                dtrUpdate = dconUpdate.BeginTransaction();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = "SELECT FOLLOWUPSEQ.NEXTVAL NEXTVERID FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = "SELECT NEXT VALUE FOR FOLLOWUPSEQ";

                strNewSequence = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                //strOrginalVisitName = cboFVisitList.SelectedItem.Text;

                strSQL.Append("INSERT INTO FOLLOWUPVISITDTLS(CRFOBJECTID,VISITID,VISITNAME,ORGVISITNAME) VALUES(");
                strSQL.Append(pstrCRFObjectID + ",");
                strSQL.Append(strNewSequence + ",");
                strSQL.Append("'" + pstrNewVisitName + "',");
                strSQL.Append("'" + pstrOrginalVisitName + "')");
                objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);
                strQuery = "";
                strQuery = " SELECT VISITID,VISITORDER FROM CRFVISITS WHERE VISITORDER >= (SELECT VISITORDER FROM CRFVISITS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND  VISITID = " + pstrCboInsertVisitList + " )" +
                           " AND CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID <> 99 ORDER BY VISITORDER ASC";
                dtblVisitID = objDBHelper.FillDataTable(strQuery);
                intCurrVisitOrder = Convert.ToInt32(dtblVisitID.Rows[0]["VISITORDER"]);
                foreach (DataRow dRow in dtblVisitID.Rows)
                {
                    strVisitIDList += dRow["VISITID"].ToString() + ",";
                }
                if (!strVisitIDList.Equals(""))
                    strVisitIDList = strVisitIDList.Remove(0, strVisitIDList.IndexOf(',') + 1);

                strVisitIDList = strVisitIDList.TrimEnd(',');
                strQuery = "";
                if (strVisitIDList != "")
                {
                    strQuery = "UPDATE CRFVISITS SET VISITORDER = VISITORDER + 1 WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID IN(" + strVisitIDList + ")";
                    objDBHelper.ExecuteNonQuery(strQuery, dtrUpdate);
                }
                
                strSQL.Length = 0;
                strSQL.Append("INSERT INTO CRFVISITS(CRFOBJECTID,VISITID,VISITNAME,VISITWINDOW,STATUS,NUMDAYSFROMENROLLMENT,VISITTYPE,REMINDERREQUIRED,LOCKSTATUS,PREVSTATUS,VISITORDER) SELECT ");
                strSQL.Append(pstrCRFObjectID + ",");
                strSQL.Append(strNewSequence + ",");
                strSQL.Append("'" + pstrNewVisitName + "',");
                strSQL.Append("VISITWINDOW,'E',DAYSFROMENROLLMENT,4,REMINDERREQUIRED,'O','',");
                strSQL.Append(intCurrVisitOrder + 1);
                strSQL.Append(" FROM ALLVISITLIST WHERE VISITID = " + pstrCboFVisitList + " AND VERSIONID = " + pstrVersionID);
                objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);

                strSQL.Length = 0;
                strSQL.Append("INSERT INTO CRFVISITSECTIONS(SECTIONID,VISITID,CRFOBJECTID,TABORDER,SECTIONNAME,SECTIONLABEL,REMINDERREQUIRED,STATUS,ISCURRENT,LOCKSTATUS,ESIGSTATUS,MONITORSTATUS,QUERYCOMPLETE,PAGENO) SELECT A.SECTIONID, ");
                strSQL.Append(strNewSequence + ",");
                strSQL.Append(pstrCRFObjectID + ",");
                strSQL.Append("A.TABORDER,B.SECTIONNAME,B.SECTIONLABEL,A.SECREMINDERREQUIRED,CASE B.HIDDEN WHEN 1 THEN 'K' ELSE 'M' END,1,NULL,B.ESIGREQ,'N',0,0 ");
                strSQL.Append("FROM ALLVISITSECTIONSLIST A, ALLSECTIONLIST B WHERE A.VISITID = " + pstrCboFVisitList + " AND A.VERSIONID = " + pstrVersionID + " AND A.SECTIONID = B.SECTIONID AND A.VERSIONID = B.VERSIONID");
                intExecuteStatus = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);

                strSQL.Length = 0;
                strSQL.Append("INSERT INTO ESIGINFO (CRFOBJECTID,VISITID,SECTIONID,CONTEXT) ");
                strSQL.Append("SELECT " + pstrCRFObjectID + ", " + strNewSequence + ", A.SECTIONID, B.ESIGTEXT ");
                strSQL.Append("FROM ALLVISITSECTIONSLIST A, ALLSECTIONLIST B WHERE B.ESIGREQ='RQ' AND A.VISITID = " + pstrCboFVisitList + " AND A.VERSIONID = " + pstrVersionID + " AND A.SECTIONID = B.SECTIONID AND A.VERSIONID = B.VERSIONID");                
                intExecuteStatus = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);

                if (intExecuteStatus != -1)
                {
                    objAuditTrail.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, strNewSequence, string.Empty, string.Empty, string.Empty, pstrVersionID,
                                                    pstrLoginId, "U", pstrDeviceType, string.Empty, string.Empty, "RES_LBL_ADDEDFOLLOWUPVISIT", string.Empty, objDBHelper, dtrUpdate);
                }
                dtrUpdate.Commit();
                blnStatus = true;
                dconUpdate.Close();

            }
            catch (Exception ex)
            {
                dtrUpdate.Rollback();
                dconUpdate.Close();
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtrUpdate != null)
                {
                    dtrUpdate = null;
                }
                if (dconUpdate != null)
                {
                    dconUpdate = null;
                }
                if (objAuditTrail != null)
                {
                    objAuditTrail = null;
                }
                if (dtblVisitID != null)
                {
                    dtblVisitID.Dispose();
                }
            }
        }

        public int GetFormFlowInfo(string pstrTrialName, string pstrVersionID)
        {
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                string strSQL = "SELECT FORMFLOWAPPLICABLE FROM DEPLOYEDFORMDTLS WHERE VERSIONID = " + pstrVersionID;
                return Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
            }
            catch (Exception exGetFormFlowInfo)
            {
                throw exGetFormFlowInfo;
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
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : GetSectionsForVisit
      Description   : This Method is used to get all the section names for a visit
      Author        : R.SaravanaPerumal
      Arguments     : pstrTrialName,pstrCrfObjectID
      Returns       : DataTable
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public DataTable GetSectionsForVisit(string pstrTrialName, string strCrfObjectID, string strVisitID, string strTrialType)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            DataTable dtblVisitSectionInfo = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dtblVisitSectionInfo = new DataTable();
                if (Configuration.DefaultConnection.Equals(strOracle))
                {
                    strSQL = " SELECT DISTINCT SECTIONID, SECTIONNAME, STATUS, SECTIONLABEL,LOCKSTATUS,GETSECTIONNOTES(CRFOBJECTID,VISITID,SECTIONID) NOTES,";
                    strSQL += " GETSECTIONATTACHMENTS(CRFOBJECTID,VISITID,SECTIONID) ATTACHMENTS, GETOUTSTANDINGQUERIES(CRFOBJECTID,VISITID,SECTIONID,'" + strTrialType + "') QUERIES,QUERYSTATUSUPDATE(CRFOBJECTID) QUERYSTATUS,GETCODINGSTATUS(CRFOBJECTID) AS CODINGSTATUS,";
                    strSQL += " ESIGSTATUS,GETSECTIONSTATUS(CRFOBJECTID,VISITID,SECTIONID) SECSTATUS,FREEZESTATUS, MONITORSTATUS,PASSSTATUS,CRFTRACKPAGESTATUS FROM";
                    strSQL += " CRFVISITSECTIONS CRFVS WHERE CRFOBJECTID = " + strCrfObjectID + " AND VISITID = " + strVisitID;
                }
                else if (Configuration.DefaultConnection.Equals(strSqlServer))
                {
                    strSQL = " SELECT DISTINCT SECTIONID, SECTIONNAME, STATUS, SECTIONLABEL,LOCKSTATUS,dbo.GETSECTIONNOTES(CRFOBJECTID,VISITID,SECTIONID) NOTES,";
                    strSQL += " dbo.GETSECTIONATTACHMENTS(CRFOBJECTID,VISITID,SECTIONID) ATTACHMENTS, dbo.GETOUTSTANDINGQUERIES(CRFOBJECTID,VISITID,SECTIONID,'" + strTrialType + "') QUERIES,dbo.QUERYSTATUSUPDATE(CRFOBJECTID) QUERYSTATUS,dbo.GETCODINGSTATUS(CRFOBJECTID) AS CODINGSTATUS,";
                    strSQL += " ESIGSTATUS,dbo.GETSECTIONSTATUS(CRFOBJECTID,VISITID,SECTIONID) SECSTATUS, FREEZESTATUS, MONITORSTATUS,PASSSTATUS,CRFTRACKPAGESTATUS FROM";
                    strSQL += " CRFVISITSECTIONS CRFVS WHERE CRFOBJECTID = " + strCrfObjectID + " AND VISITID = " + strVisitID;
                }
                dtblVisitSectionInfo = objDBHelper.FillDataTable(strSQL);
                return dtblVisitSectionInfo;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
                return dtblVisitSectionInfo;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        public DataTable GetSectionsForVisitForDelete(string pstrTrialName, string strCrfObjectID, string strVisitID, string strTrialType, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            DataTable dtblVisitSectionInfo = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dtblVisitSectionInfo = new DataTable();
                if (Configuration.DefaultConnection.Equals(strOracle))
                {
                    strSQL = " SELECT DISTINCT SECTIONID, SECTIONNAME, STATUS, SECTIONLABEL,LOCKSTATUS,GETSECTIONNOTES(CRFOBJECTID,VISITID,SECTIONID) NOTES,";
                    strSQL += " GETSECTIONATTACHMENTS(CRFOBJECTID,VISITID,SECTIONID) ATTACHMENTS, GETOUTSTANDINGQUERIES(CRFOBJECTID,VISITID,SECTIONID,'" + strTrialType + "') QUERIES,QUERYSTATUSUPDATE(CRFOBJECTID) QUERYSTATUS,GETCODINGSTATUS(CRFOBJECTID) AS CODINGSTATUS,";
                    strSQL += " ESIGSTATUS,GETSECTIONSTATUS(CRFOBJECTID,VISITID,SECTIONID) SECSTATUS,MONITORSTATUS,PASSSTATUS,CRFTRACKPAGESTATUS FROM";
                    strSQL += " CRFVISITSECTIONS CRFVS WHERE CRFOBJECTID = " + strCrfObjectID + " AND (VISITID = " + strVisitID + " or VISITID = " + "'" + 99 + "')";
                }
                else if (Configuration.DefaultConnection.Equals(strSqlServer))
                {
                    strSQL = " SELECT DISTINCT SECTIONID, SECTIONNAME, STATUS, SECTIONLABEL,LOCKSTATUS,dbo.GETSECTIONNOTES(CRFOBJECTID,VISITID,SECTIONID) NOTES,";
                    strSQL += " dbo.GETSECTIONATTACHMENTS(CRFOBJECTID,VISITID,SECTIONID) ATTACHMENTS, dbo.GETOUTSTANDINGQUERIES(CRFOBJECTID,VISITID,SECTIONID,'" + strTrialType + "') QUERIES,dbo.QUERYSTATUSUPDATE(CRFOBJECTID) QUERYSTATUS,dbo.GETCODINGSTATUS(CRFOBJECTID) AS CODINGSTATUS,";
                    strSQL += " ESIGSTATUS,dbo.GETSECTIONSTATUS(CRFOBJECTID,VISITID,SECTIONID) SECSTATUS,MONITORSTATUS,PASSSTATUS,CRFTRACKPAGESTATUS FROM";
                    strSQL += " CRFVISITSECTIONS CRFVS WHERE CRFOBJECTID = " + strCrfObjectID + " AND (VISITID = " + strVisitID + " or VISITID = "+ "'" + 99 + "')";
                }
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(strSQL.ToString(), new DBParameterCollection(), dtrUpdate);
                dtblVisitSectionInfo = new DataTable();
                dtblVisitSectionInfo.Load(objIDReader);
                objIDReader.Close();

                //dtblVisitSectionInfo = objDBHelper.FillDataTable(strSQL);
                return dtblVisitSectionInfo;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
                return dtblVisitSectionInfo;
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
       -----------------------------------------------------------------------------
       Function Name : GetVisitInfo 
       Description   : Gets the Visit Information
       Author        : R.SaravanaPerumal
       Arguments     : pstrTrialName,pstrCrfObjectID,pstrVisitID
       Returns       : DataTable
       -----------------------------------------------------------------------------
       */
        public DataTable GetVisitInfo(string pstrTrialName, string pstrCrfObjectID, string pstrVisitID)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            DataTable dtblVisitInfo = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dtblVisitInfo = new DataTable();
                strSQL = @"SELECT DISTINCT CV.CRFOBJECTID,CV.VISITID,CV.VISITNAME,
                         CASE CV.STATUS
                            WHEN 'A' THEN 'Cancelled'
                            WHEN 'E' THEN 'Incomplete'
                            WHEN 'H' THEN 'Deleted'    
                            WHEN 'C' THEN 'Submitted' 
                            WHEN 'I' THEN 'Incomplete'
                         END AS STATUS,
                         CV.VISITTYPE ,
                         CASE CV.LOCKSTATUS
                         WHEN 'L' THEN 'Locked'
                         WHEN 'U' THEN 'UnLocked'
                         END AS LOCKSTATUS,
                         CASE CV.FREEZESTATUS
                         WHEN 'Z' THEN 'Frozen'
                         WHEN 'X' THEN 'UnFreeze'
                         END AS FREEZESTATUS,
                         CD.SUBJECTINITIALS,
                         CD.SUBJECTID,
                         CD.SCREENINGID
                         FROM CRFVISITS CV,CRFDATA CD
                         WHERE CV.CRFOBJECTID = " + pstrCrfObjectID + " AND CV.VISITID = " + pstrVisitID + " AND  CD.CRFOBJECTID = CV.CRFOBJECTID";

                dtblVisitInfo = objDBHelper.FillDataTable(strSQL);
                return dtblVisitInfo;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
                return dtblVisitInfo;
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
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllVisitNamesForFollowup
        Description   : This Method is used to get all the visit names for followup
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName,pstrCrfObjectID
        Returns       : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetAllVisitNamesForFollowup(string pstrTrialName, string pstrCRFObjectID, ref DataTable pdtVisits)
        {
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                string strSQL = "SELECT VISITID,VISITNAME FROM CRFVISITS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND  VISITTYPE IN ( 1,4) AND VISITID <> 99 ORDER BY VISITORDER ASC";
                pdtVisits = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetAllVisitNamesForFollowup)
            {
                throw exGetAllVisitNamesForFollowup;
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
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetAllVisitsForASubject
       Description   : This Method is used to get all the visit names and visit ids for a subject
       Author        : R.SaravanaPerumal
       Arguments     : pstrTrialName,pstrCrfObjectID
       Returns       : DataTable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public void GetAllVisitsForASubject(string pstrTrialName, string pstrCRFObjectID, int pintRoleID, double pintTimeZoneDiff,ref DataTable dtblVisitList, ref DataTable dtblSectionList, ref DataTable dtblEsigInfo, ref DataTable dtblFieldInfo)
        {
            DBHelper objDBHelper = null;
            try
            {
                string strSQL = string.Empty;
                string lstrTrialType = string.Empty;
                string lstrType = string.Empty;
                string lstrTime = string.Empty;              
                objDBHelper = new DBHelper(pstrTrialName);
                CTAdmin objCTAdmin = new CTAdmin();
                lstrTrialType = objCTAdmin.GetTrialType(pstrTrialName);
                if (lstrTrialType != "No")
                    lstrType = "P";

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrTime = "TO_CHAR((A.TIMESTAMP + " + pintTimeZoneDiff + "/24), 'DD-MON-YYYY HH24:MI:SS') TIMESTAMP";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrTime = "REPLACE(CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),A.TIMESTAMP),106),' ','-') + ' ' + CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),A.TIMESTAMP),108) AS TIMESTAMP ";
                }
                strSQL = " SELECT Versionid FROM DeployedFormDtls";
                string strVersionID = objDBHelper.ExecuteScalar(strSQL).ToString();
                if (pstrCRFObjectID != "000")
                {                    
                    strSQL = "SELECT CRFVISITS.VISITID, CASE WHEN CRFVISITS.VISITID < 6000 THEN ALLVISITLIST.VISITLABEL ELSE CRFVISITS.VISITNAME END AS VISITNAME  ";
                    strSQL = strSQL + " FROM CRFDATA INNER JOIN  CRFVISITS  ";
                    strSQL = strSQL + " ON  CRFDATA.CRFobjectid=CRFVISITS.CRFobjectid   ";
                    strSQL = strSQL + " LEFT JOIN ALLVISITLIST on CRFVISITS.VISITID= ALLVISITLIST.VISITID  and  ";
                    strSQL = strSQL + " ALLVISITLIST.VERSIONID=CRFDATA.CURRVERSIONID  AND CRFDATA.CRFOBJECTID = " + pstrCRFObjectID;
                    strSQL = strSQL + " WHERE CRFVISITS.CRFOBJECTID = " + pstrCRFObjectID;
                    dtblVisitList = objDBHelper.FillDataTable(strSQL);

                    strSQL = "SELECT VISITID,A.SECTIONID,SECTIONNAME,ESIGSTATUS,SECTIONLABEL FROM CRFVISITSECTIONS A";
                    if (lstrType != "P")
                        strSQL = strSQL + " WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND A.SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS B WHERE B.ACCESSTYPE=0 AND B.ROLEID= " + pintRoleID + ") ORDER BY TABORDER ASC ";
                    else
                        strSQL = strSQL + " WHERE CRFOBJECTID = " + pstrCRFObjectID + " ORDER BY TABORDER ASC ";
                    dtblSectionList = objDBHelper.FillDataTable(strSQL);


                    strSQL = "SELECT A.LOGINID,SIGNERNAME," + lstrTime + ",CONTEXT,VISITID,A.SECTIONID FROM ESIGINFO A ";
                    if (lstrType != "P")
                        strSQL = strSQL + " WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND A.SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS B WHERE B.ACCESSTYPE=0 AND B.ROLEID= " + pintRoleID +")";
                    else
                        strSQL = strSQL + " WHERE CRFOBJECTID = " + pstrCRFObjectID ;

                    dtblEsigInfo = objDBHelper.FillDataTable(strSQL);
                }
                else
                {
                    
                    strSQL = "SELECT VISITID, VISITLABEL AS VISITNAME FROM ALLVISITLIST WHERE Versionid=" + strVersionID;
                    dtblVisitList = objDBHelper.FillDataTable(strSQL);
                    strSQL = " SELECT A.VISITID,B.SECTIONID,B.SECTIONNAME,B.ESIGREQ as ESIGSTATUS,B.SECTIONLABEL FROM ALLVISITSECTIONSLIST A JOIN ALLSECTIONLIST B";
                    strSQL = strSQL + " ON A.SECTIONID = B.SECTIONID JOIN ALLVISITLIST C ON A.VISITID = C.VISITID ";
                    if (lstrType != "P")
                        strSQL = strSQL + " WHERE A.VISITID!= 99 AND A.SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS D WHERE D.ACCESSTYPE=0 AND D.ROLEID= " + pintRoleID + ") and A.versionid=" + strVersionID + " and B.versionid=" + strVersionID + " and C.versionid=" + strVersionID + " ORDER BY VISITORDER,TABORDER ASC";
                    else
                        strSQL = strSQL + " WHERE A.VISITID!= 99 ORDER BY VISITORDER,TABORDER ASC";
                    dtblSectionList = objDBHelper.FillDataTable(strSQL);

                    strSQL = "SELECT LOGINID,SIGNERNAME,TIMESTAMP,CONTEXT,VISITID,SECTIONID FROM ESIGINFO WHERE CRFOBJECTID =" + pstrCRFObjectID;
                    dtblEsigInfo = objDBHelper.FillDataTable(strSQL);
                }
                strSQL = "SELECT A.SECTIONID,FIELDLABEL,FIELDNAME,COLUMNNAME FROM ALLFIELDLIST A WHERE ";
                if (lstrType != "P")
                    strSQL = strSQL + "A.SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS B WHERE B.ACCESSTYPE=0 AND B.ROLEID= " + pintRoleID + ") AND";
                strSQL = strSQL + " A.Versionid=" + strVersionID;
                dtblFieldInfo = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetAllVisitNamesForFollowup)
            {
                throw exGetAllVisitNamesForFollowup;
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
        -----------------------------------------------------------------------------
        Function Name : GetFollowupVisitNames 
        Description   : Gets the Visit Information
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName,pstrCrfObjectID,pstrVersionID,
        Returns       : DataTable
        -----------------------------------------------------------------------------
        */
        public void GetFollowupVisitNames(string pstrTrialName, string pstrCRFObjectID, string pstrVersionID, ref DataTable pdtVisits)
        {
            DBHelper objDBHelper = null;
            string strSeriesType = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                string strSQL = " SELECT  A.VISITID,VISITNAME, B.SERIESTYPE, (SELECT count(*) +1 FROM FOLLOWUPVISITDTLS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND " +
                                " ORGVISITNAME= A.VISITNAME) NEWVISITCOUNT FROM ALLVISITLIST A, ALLFOLLOWUPVISITDETAILS B WHERE " +
                                " A.VERSIONID = " + pstrVersionID + " AND A.VISITID = B.VISITID AND A.VERSIONID = B.VERSIONID ";
                pdtVisits = objDBHelper.FillDataTable(strSQL);
                if (pdtVisits.Rows.Count > 0)
                {
                    DataColumn objDC = new DataColumn("SEQVISITNAME");
                    pdtVisits.Columns.Add(objDC);
                }
                for (int iterVisit = 0; iterVisit < pdtVisits.Rows.Count; iterVisit++)
                {
                    strSeriesType = pdtVisits.Rows[iterVisit]["SERIESTYPE"].ToString();
                    if (strSeriesType.Equals("1")) // "1" for alphabets & "0" for Numeric.
                        pdtVisits.Rows[iterVisit]["SEQVISITNAME"] = pdtVisits.Rows[iterVisit]["VISITNAME"].ToString() + GetFollowupSeqInfo(Convert.ToInt32(pdtVisits.Rows[iterVisit]["NEWVISITCOUNT"]));
                    else
                        pdtVisits.Rows[iterVisit]["SEQVISITNAME"] = pdtVisits.Rows[iterVisit]["VISITNAME"].ToString() + Convert.ToInt32(pdtVisits.Rows[iterVisit]["NEWVISITCOUNT"]);
                }
                pdtVisits.AcceptChanges();
            }
            catch (Exception exGetAllVisitNamesForFollowup)
            {
                throw exGetAllVisitNamesForFollowup;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        public string GetFollowupSeqInfo(int pintVal)
        {
            int intLowChar;
            StringBuilder strResult = new StringBuilder();
            do
            {
                intLowChar = (pintVal - 1) % 26;
                pintVal = (pintVal - 1) / 26;
                strResult.Insert(0, (char)(intLowChar + 65));
            } while (pintVal > 0);
            return strResult.ToString();
        }

       /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetNotesForPrintPreview
       Description   : This Method is used to get all the notes in CRF
       Author        : R.SaravanaPerumal
       Arguments     : pstrTrialName,pstrCrfObjectID,pstrVisitID,pstrSectionID
       Returns       : DataTable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public void GetNotesForPrintPreview(string pstrTrialName, string pstrCRFObjectID,string pstrVisitID, string pstrSectionID, string pstrType,string pstrSelectedOption,double pintTimeZoneDiff, ref DataTable pdtblNotes)
        {
            DBHelper objDBHelper = null;
            string strTableName = string.Empty;
            string strSQL = string.Empty;
            string lstrTime = string.Empty;
            string lstrSectionID = "-1";
            if (pstrSectionID != string.Empty)
                lstrSectionID = pstrSectionID;
            if (pstrCRFObjectID == string.Empty)
                pstrCRFObjectID = "000";
            if (pstrSectionID == string.Empty)
                pstrSectionID = "000";
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                switch (pstrType)
                {
                    case "CRF":
                        strTableName = "FORMNOTES";
                        break;
                    case "VISIT":
                        strTableName = "VISITNOTES";
                        break;
                    case "SECTION":
                        strTableName = "SECTIONNOTES";
                        break;
                }
                
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrTime = "TO_CHAR((TIMESTAMP + " + pintTimeZoneDiff + "/24), 'DD-MON-YYYY HH24:MI:SS') TIMESTAMP";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrTime = "REPLACE(CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),TIMESTAMP),106),' ','-') + ' ' + CONVERT(VARCHAR, DATEADD(mi,(" + pintTimeZoneDiff + "*60),TIMESTAMP),108) AS TIMESTAMP ";
                }

                if (strTableName == "FORMNOTES")
                    strSQL = "SELECT LOGINID," + lstrTime + ",NOTES FROM " + strTableName + " WHERE CRFOBJECTID = " + pstrCRFObjectID;
                else if (strTableName == "VISITNOTES")
                    strSQL = "SELECT LOGINID," + lstrTime + ",NOTES,VISITID FROM " + strTableName + " WHERE CRFOBJECTID = " + pstrCRFObjectID;
                else if (strTableName == "SECTIONNOTES")
                    strSQL = "SELECT LOGINID," + lstrTime + ",REPLACE(NOTES,'$#%$',' ; ') AS NOTES,VISITID,SECTIONID,PRIORITY FROM " + strTableName + " WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND SECTIONID IN (" + pstrSectionID + ")";

               // WriteToLog(strSQL);
                pdtblNotes = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetAllVisitNamesForFollowup)
            {
                throw exGetAllVisitNamesForFollowup;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        public bool IsFollowupVisitPresent(string pstrTrialName, string pstrVersionID)
        {
            DBHelper objDBHelper = null;
            int intCount = 0;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                string strSQL = "SELECT COUNT(*) FROM ALLVISITLIST WHERE VISITTYPE = 4 AND VERSIONID = " + pstrVersionID;
                intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                return intCount > 0 ? true : false;
            }
            catch (Exception exGetFormFlowInfo)
            {
                throw exGetFormFlowInfo;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        public DataTable GetAllVisits(string pstrTrialName, string pstrCRFObjectID)
        {
           
            DataTable dtblVisits = null;
            DBHelper objDBHelper = null;
            IDbConnection connection = null;
            IDataReader objIDReader = null;
            try
            {
                StringBuilder strQuery = new StringBuilder();            
                objDBHelper = new DBHelper(pstrTrialName);
                connection = objDBHelper.GetConnObject();
                strQuery.Length = 0;
                strQuery.Append("SELECT VISITID,VISITNAME FROM CRFVISITS WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
                objIDReader = objDBHelper.ExecuteDataReader(Convert.ToString(strQuery), connection);            
                dtblVisits = new DataTable();
                dtblVisits.Load(objIDReader);
                objIDReader.Close();           
                return dtblVisits;
            }
            catch (Exception ExGetAllVisits)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetAllVisits);
                return null;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        public void GetCurrentVisitandSection(string pstrTrialName, string pstrCRFObjectID, ref string pstrVisitID, ref string pstrSectionID)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            string strQuery = string.Empty;
            DataTable ldtblVisitSection = new DataTable();
            try
            {
                strQuery = "SELECT VISITID, SECTIONID FROM CRFVISITSECTIONS WHERE CRFOBJECTID='"+pstrCRFObjectID+"' AND ISCURRENT = 0";
                ldtblVisitSection = objDBHelper.FillDataTable(strQuery);
                if (ldtblVisitSection.Rows.Count > 0)
                {
                    pstrVisitID = Convert.ToString(ldtblVisitSection.Rows[0][0]);
                    pstrSectionID = Convert.ToString(ldtblVisitSection.Rows[0][1]);
                }
            }
            catch (Exception exGetFormFlowInfo)
            {
                throw exGetFormFlowInfo;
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
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetSubjectVisitsToMarkComplete
         Description   : This Method is used to get all the visits for a subjectid to mark complete
         Author        : R.SaravanaPerumal
         Arguments     : pstrTrialName,pstrCrfObjectID,pdtblVisits
         Returns       : N/A
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public void GetSubjectVisitsToMarkComplete(string pstrTrialName, string pstrCRFObjectID, char pchrSelected, ref DataTable pdtblVisits, string pstrRoleID = "0")
        {
            DBHelper objDBHelper = null;
            string strSQL = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                if (pchrSelected == 'M')
                {
                    strSQL = "SELECT DISTINCT CRFVISITS.CRFOBJECTID, CRFVISITS.VISITID, CRFVISITS.VISITNAME FROM CRFVISITS ";
                    strSQL = strSQL + "INNER JOIN CRFVISITSECTIONS ON CRFVISITSECTIONS.CRFOBJECTID = CRFVISITS.CRFOBJECTID ";
                    strSQL = strSQL + "AND CRFVISITSECTIONS.VISITID = CRFVISITS.VISITID ";
                    strSQL = strSQL + "AND CRFVISITS.STATUS NOT IN ('C')  AND CRFVISITSECTIONS.STATUS NOT IN ('I','C') AND CRFVISITSECTIONS.ESIGSTATUS <> ('SD') AND ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSQL = strSQL + " NVL";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = strSQL + " ISNULL";
                    strSQL = strSQL + "(CRFVISITSECTIONS.FREEZESTATUS,' ') <> ('Z') AND CRFVISITSECTIONS.LOCKSTATUS <> 'L' AND ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSQL = strSQL + " NVL";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = strSQL + " ISNULL";
                    strSQL = strSQL + "(CRFVISITSECTIONS.FORCECOMPLETE, ' ') <> 'Y' ";
                    strSQL = strSQL + "WHERE CRFVISITS.CRFOBJECTID = " + pstrCRFObjectID;
                }
                else
                {
                    strSQL = "SELECT DISTINCT CRFVISITS.CRFOBJECTID, CRFVISITS.VISITID, CRFVISITS.VISITNAME FROM CRFVISITS ";
                    strSQL = strSQL + "INNER JOIN CRFVISITSECTIONS ON CRFVISITSECTIONS.CRFOBJECTID = CRFVISITS.CRFOBJECTID ";
                    strSQL = strSQL + "AND CRFVISITSECTIONS.VISITID = CRFVISITS.VISITID AND CRFVISITSECTIONS.FORCECOMPLETE = 'Y' ";
                    strSQL = strSQL + "WHERE CRFVISITS.CRFOBJECTID = " + pstrCRFObjectID;
                }
                if (!string.IsNullOrEmpty(pstrRoleID) && pstrRoleID != "0")
                    strSQL = strSQL + "AND CRFVISITSECTIONS.SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS D WHERE D.ACCESSTYPE=0 AND D.ROLEID=" + pstrRoleID + ")";
                pdtblVisits = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ExGetSubjectVisitstoMonitor)
            {
                throw ExGetSubjectVisitstoMonitor;
            }
        }
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetVisitSectionsToMarkComplete
         Description   : This Method is used to get all the visit sections for a subjectid to mark complete
         Author        : R.SaravanaPerumal
         Arguments     : pstrTrialName,pstrCrfObjectID,pstrVisitID,pdtblVisitSections
         Returns       : N/A
         --------------------------------------------------------------------------------------------------------------------------------
         */

        public void GetVisitSectionsToMarkComplete(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, char pchrSelected, ref DataTable pdtblVisitSections, string pstrRoleID = "0")
        {
            DBHelper objDBHelper = null;
            string strSQL = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSQL = "SELECT CRFOBJECTID, VISITID, SECTIONID, SECTIONLABEL FROM CRFVISITSECTIONS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID;
                if (pchrSelected == 'M')
                {
                    /*Allow deleted sections to markcomplete*/
                    strSQL = strSQL + " AND STATUS NOT IN ('I','C','O','K') AND ESIGSTATUS <> ('SD') ";
                   // strSQL = strSQL + " AND STATUS NOT IN ('I','C','H','O','K') AND ESIGSTATUS <> ('SD') ";
                    strSQL = strSQL + " AND {0}(FREEZESTATUS,' ') <> ('Z') AND LOCKSTATUS <> 'L' AND {1}(FORCECOMPLETE,' ') <> 'Y' ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSQL = string.Format(strSQL, "nvl", "nvl");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSQL = string.Format(strSQL, "isnull", "isnull");
                }
                else
                {
                    strSQL = strSQL + " AND FORCECOMPLETE = 'Y'";
                }
                if (!string.IsNullOrEmpty(pstrRoleID) && pstrRoleID != "0")
                    strSQL = strSQL + " AND SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS D WHERE D.ACCESSTYPE=0 AND D.ROLEID=" + pstrRoleID + ")";
                pdtblVisitSections = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ExGetSubjectVisitstoMonitor)
            {
                throw ExGetSubjectVisitstoMonitor;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetVisitNotesAttachments
        Description   : This method is used to get the Visit Notes and Attachment
        Author        : Bhavya D
        Arguments     : pstrTrialName,pstrCRFObjectID
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetVisitNotesAttachments(string pstrTrialName, string pstrCRFObjectID, string pstrCurrVersionID, ref int lintTotalRecord)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            DataTable ldtblVisit = new DataTable();
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSQL = "SELECT DISTINCT A.VISITID,CASE WHEN A.VISITID < 6000 THEN ALLVISITLIST.VISITLABEL ELSE A.VISITNAME END AS VISITNAME, A.VISITTYPE, A.STATUS, (SELECT COUNT(*) FROM VISITNOTES WHERE A.CRFOBJECTID = " + pstrCRFObjectID;
                strSQL = strSQL + " AND VISITNOTES.VISITID = A.VISITID) HASNOTES, (SELECT COUNT(*) FROM VISITATTACHMENTS  WHERE A.CRFOBJECTID = " + pstrCRFObjectID + " AND VISITATTACHMENTS.VISITID = A.VISITID) HASATTACHMENT  from  CRFVISITS A";
                strSQL = strSQL + " INNER JOIN CRFVISITSECTIONS ON A.CRFOBJECTID = CRFVISITSECTIONS.CRFOBJECTID AND A.VISITID = CRFVISITSECTIONS.VISITID AND A.CRFOBJECTID =" + pstrCRFObjectID;
                strSQL = strSQL + " LEFT OUTER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = A.VISITID AND ALLVISITLIST.VERSIONID = " + pstrCurrVersionID + " AND A.VISITID = CRFVISITSECTIONS.VISITID AND A.VISITTYPE = ALLVISITLIST.VISITTYPE AND A.CRFOBJECTID =" + pstrCRFObjectID;
                ldtblVisit = objDBHelper.FillDataTable(strSQL);
                lintTotalRecord = ldtblVisit.Rows.Count;
            }
            catch (Exception exGetVisitNotesAttachments)
            {
                AccLogHandler.LogException(pstrTrialName, exGetVisitNotesAttachments);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
            return ldtblVisit;
        }

        #region GetAllVisitSection
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetAllVisitSection
       Description : To Get all the visit and sections for the trial 
       Author : Prakash Natarajan
       Arguments : pstrTrialName,pintRoleID
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */

        public void GetAllVisitSection(string pstrTrialName, int pintRoleID, ref DataTable dtblSection)
        {
            DBHelper objDBHelper = null;
            StringBuilder lstrQuery = new StringBuilder();
            string lstrTrialType = string.Empty;
            string lstrType = string.Empty;            
            try
            {
                CTAdmin objCTAdmin = new CTAdmin();
                lstrTrialType = objCTAdmin.GetTrialType(pstrTrialName);
                if (lstrTrialType != "No")
                    lstrType = "P";
                objDBHelper = new DBHelper(pstrTrialName);
                if (lstrType != "P")
                {
                    string strQuery = " SELECT Versionid FROM DeployedFormDtls";
                    string strVersionID = objDBHelper.ExecuteScalar(strQuery).ToString();
                    lstrQuery.Append("SELECT A.VISITID,C.VISITLABEL AS VISITNAME,C.VISITTYPE,B.SECTIONID,B.SECTIONNAME,B.SECTIONLABEL FROM ALLVISITSECTIONSLIST A JOIN ALLSECTIONLIST B");
                    lstrQuery.Append(" ON A.SECTIONID = B.SECTIONID JOIN ALLVISITLIST C ON A.VISITID = C.VISITID WHERE A.VISITID!= 99 AND ");
                    lstrQuery.Append(" B.SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS D WHERE D.ACCESSTYPE=0 AND D.ROLEID=" + pintRoleID + ") and A.versionid=" + strVersionID + " and B.versionid=" + strVersionID + " and c.versionid=" + strVersionID );
                    dtblSection = objDBHelper.FillDataTable(lstrQuery.ToString());
                }
                else
                {
                    lstrQuery.Append("SELECT A.VISITID,C.VISITLABEL AS VISITNAME,C.VISITTYPE,B.SECTIONID,B.SECTIONNAME,B.SECTIONLABEL FROM ALLVISITSECTIONSLIST A JOIN ALLSECTIONLIST B");
                    lstrQuery.Append(" ON A.SECTIONID = B.SECTIONID JOIN ALLVISITLIST C ON A.VISITID = C.VISITID WHERE A.VISITID!= 99");                   
                    dtblSection = objDBHelper.FillDataTable(lstrQuery.ToString());
                
                }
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
        #endregion GetAllVisitSection

        #region GetVisitDataStatus
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetVisitDataStatus
        Description   : This Method is used to get all the visit data status whether data is entered or not
        Author        : Prakash Natarajan
        Arguments     : pstrTrialName,pstrSubjectID
        Returns       : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetVisitDataStatus(string pstrTrialName, string pstrSubjectID)
        {

            DataTable ldtblScreening = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                StringBuilder strQuery = new StringBuilder();
                strQuery.Length = 0;
                strQuery.Append("SELECT * FROM CHECKVISITDATAVIEW WHERE SUBJECTID ='" + pstrSubjectID + "'");
                ldtblScreening = objDBHelper.FillDataTable(strQuery.ToString());
                return ldtblScreening;
            }
            catch (Exception ExGetAllVisits)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetAllVisits);
                return null;
            }
        }
        #endregion GetVisitDataStatus

        #region GetVisitLastSection
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetVisitLastSection
        Description   : This Method is used to get visitlastsection
        Author        : Prakash Natarajan
        Arguments     : pstrTrialName,pstrCRFObjectID,pstrVisitID
        Returns       : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public int GetVisitLastSection(string pstrTrialName, string pstrCRFObjectID, int pstrVisitID)
        {
            int lintSectionID = 0;
            DataTable ldtblScreening = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                StringBuilder strQuery = new StringBuilder();
                strQuery.Length = 0;
                strQuery.Append("SELECT MAX(SECTIONID) AS SECTIONID FROM CRFVISITSECTIONS WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND  VISITID=" + pstrVisitID + "");
                lintSectionID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                return lintSectionID;
            }
            catch (Exception ExGetAllVisits)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetAllVisits);
                return lintSectionID;
            }
        }
        #endregion GetVisitLastSection

        public int GetScreenFailureStatus(string pstrTrialName, string pstrSubjectID)
        {
            int iStatusCount = 0;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                StringBuilder strQuery = new StringBuilder();
                strQuery.Append(" SELECT COUNT(SUBJECTID) FROM ( ");
                strQuery.Append(" SELECT  A.SUBJECTID, B.VISITID, B.VISITORDER, B.VISITNAME, B.VISITTYPE,  ROW_NUMBER() OVER ( ORDER BY A.SUBJECTID ) RANK, ");
                strQuery.Append(" CASE WHEN COUNT(C.STATUS) >0 THEN 'YES' ELSE 'NO' END AS STATUS  FROM CRFDATA  A  ");
                strQuery.Append(" INNER JOIN SITE D ON A.SITEID = D.SITEID AND D.SITETYPE = 'E' ");
                strQuery.Append(" INNER JOIN CRFVISITS  B ON B.CRFOBJECTID = A.CRFOBJECTID AND B.VISITID <> 99  ");
                strQuery.Append(" LEFT OUTER JOIN CRFVISITSECTIONS C ON B.CRFOBJECTID = C.CRFOBJECTID AND B.VISITID=C.VISITID");
                strQuery.Append(" AND C.STATUS NOT IN  ('M','H','K')  WHERE SUBJECTID='" + pstrSubjectID + "'");
                strQuery.Append(" GROUP BY A.SUBJECTID, B.VISITID, B.VISITORDER, B.VISITNAME, B.VISITTYPE ) A");
                strQuery.Append("  WHERE ((RANK=1 AND VISITTYPE=0 AND STATUS='YES') AND (RANK> 1 AND STATUS='YES' AND VISITTYPE <> 0) ) ");
                strQuery.Append("  OR (RANK> 1 AND STATUS='YES' AND VISITTYPE <> 0)  ");

                iStatusCount = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery.ToString()));
            }
            catch (Exception ExGetAllVisits)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetAllVisits);

            } return iStatusCount;
        }

        private void WriteToLog(string p_logMessage)
        {

            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText(@"C:\\abcdefgh.txt");
                logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), p_logMessage);
                logStreamWriter.Close();
            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }

        }
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetVisitSectionListForSpeVisit
         Description : To Get Visit and section list of the CRF
         Author : Vasanth.M
         Arguments : 
         Returns : 
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public DataTable GetVisitSectionListForSpeVisit(string pstrTrialName, string pstrCRFObjectID, string pstrSiteType, string pstrDelView, int pintRoleID,string pstrVisitid)
        {

            string strSQL = string.Empty;
            string strFlowSQL = string.Empty;
            string lstrTrialType = string.Empty;
            string lstrType = string.Empty;

            try
            {
                CTAdmin objCTAdmin = new CTAdmin();
                lstrTrialType = objCTAdmin.GetTrialType(pstrTrialName);
                if (lstrTrialType != "No")
                    lstrType = "P";
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                //strSQL = " SELECT A.VISITID, A.VISITNAME, A.VISITTYPE, A.STATUS AS VISITSTATUS, A.LOCKSTATUS VISITLOCKSTATUS, A.FREEZESTATUS AS VISITFREEZESTATUS, B.SECTIONID, " +
                //         " B.SECTIONNAME, B.SECTIONLABEL, B.STATUS, B.ISCURRENT, B.CRFTRACKPAGESTATUS," +
                //         " B.PASSSTATUS, B.LOCKSTATUS, B.ESIGSTATUS,B.MONITORSTATUS, A.VISITORDER, B.TABORDER, B.FREEZESTATUS " +
                //         " FROM CRFVISITS A, CRFVISITSECTIONS B " +
                //         " WHERE A.CRFOBJECTID = " + pstrCRFObjectID + " AND {0} AND A.CRFOBJECTID = B.CRFOBJECTID AND " +
                //         " A.VISITID = B.VISITID ORDER BY VISITORDER, TABORDER ASC";

                //Fetching the Current Version ID for the given subject
                strSQL = " SELECT CURRVERSIONID FROM CRFDATA where crfobjectid = " + pstrCRFObjectID;
                string strCurrVersionID = objDBHelper.ExecuteScalar(strSQL).ToString();

                if (Configuration.DefaultConnection.Equals(strOracle))
                {
                    strSQL = "SELECT DISTINCT CRFVISITS.VISITID, CRFVISITS.VISITNAME AS VNAME, CRFVISITS.VISITTYPE, CRFVISITS.STATUS AS VISITSTATUS, CRFVISITS.LOCKSTATUS VISITLOCKSTATUS,GETSECTIONNOTES(CRFVISITS.CRFOBJECTID,CRFVISITS.VISITID,CRFVISITSECTIONS.SECTIONID) NOTES," +
                       " GETSECTIONATTACHMENTS(CRFVISITS.CRFOBJECTID,CRFVISITS.VISITID,CRFVISITSECTIONS.SECTIONID) ATTACHMENTS, CRFVISITS.FREEZESTATUS AS VISITFREEZESTATUS, CRFVISITSECTIONS.SECTIONID, " +
                       " CRFVISITSECTIONS.SECTIONNAME, CRFVISITSECTIONS.SECTIONLABEL, CRFVISITSECTIONS.STATUS, CRFVISITSECTIONS.ISCURRENT, " +
                       " CRFVISITSECTIONS.CRFTRACKPAGESTATUS, CRFVISITSECTIONS.PASSSTATUS, CRFVISITSECTIONS.LOCKSTATUS, " +
                       " CRFVISITSECTIONS.ESIGSTATUS,CRFVISITSECTIONS.FORCECOMPLETE,CRFVISITSECTIONS.MONITORSTATUS, CRFVISITS.VISITORDER, CRFVISITSECTIONS.TABORDER, CRFVISITSECTIONS.FREEZESTATUS, " +
                       " CASE WHEN CRFVISITS.VISITID < 6000 THEN ALLVISITLIST.VISITLABEL ELSE CRFVISITS.VISITNAME END AS VISITNAME " +
                       " FROM CRFVISITS " +
                       " INNER JOIN CRFVISITSECTIONS ON CRFVISITS.CRFOBJECTID = CRFVISITSECTIONS.CRFOBJECTID and CRFVISITS.VISITID=" + pstrVisitid +
                       " LEFT OUTER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = CRFVISITS.VISITID AND ALLVISITLIST.VERSIONID = " + strCurrVersionID;
                    if (lstrType != "P")
                    {
                        strSQL = strSQL + " WHERE CRFVISITS.CRFOBJECTID = " + pstrCRFObjectID + " AND {0} AND CRFVISITS.VISITID = CRFVISITSECTIONS.VISITID AND CRFVISITSECTIONS.SECTIONID " +
                        " NOT IN (SELECT SECTIONID FROM FORMACCESS WHERE FORMACCESS.ACCESSTYPE=0 AND FORMACCESS.ROLEID=" + pintRoleID + ") ORDER BY VISITORDER, TABORDER ASC ";
                    }
                    else
                    {
                        strSQL = strSQL + " WHERE CRFVISITS.CRFOBJECTID = " + pstrCRFObjectID + " AND {0} AND " +
                            " CRFVISITS.VISITID = CRFVISITSECTIONS.VISITID  ORDER BY VISITORDER, TABORDER ASC ";
                    }
                }
                else if (Configuration.DefaultConnection.Equals(strSqlServer))
                {
                    strSQL = "SELECT DISTINCT CRFVISITS.VISITID, CRFVISITS.VISITNAME AS VNAME, CRFVISITS.VISITTYPE, CRFVISITS.STATUS AS VISITSTATUS, CRFVISITS.LOCKSTATUS VISITLOCKSTATUS,  dbo.GETSECTIONNOTES(CRFVISITS.CRFOBJECTID,CRFVISITS.VISITID,CRFVISITSECTIONS.SECTIONID) NOTES," +
                        " dbo.GETSECTIONATTACHMENTS(CRFVISITS.CRFOBJECTID,CRFVISITS.VISITID,CRFVISITSECTIONS.SECTIONID) ATTACHMENTS, CRFVISITS.FREEZESTATUS AS VISITFREEZESTATUS, CRFVISITSECTIONS.SECTIONID, " +
                        " CRFVISITSECTIONS.SECTIONNAME, CRFVISITSECTIONS.SECTIONLABEL, CRFVISITSECTIONS.STATUS, CRFVISITSECTIONS.ISCURRENT, " +
                        " CRFVISITSECTIONS.CRFTRACKPAGESTATUS, CRFVISITSECTIONS.PASSSTATUS, CRFVISITSECTIONS.LOCKSTATUS, " +
                        " CRFVISITSECTIONS.ESIGSTATUS,CRFVISITSECTIONS.FORCECOMPLETE,CRFVISITSECTIONS.MONITORSTATUS, CRFVISITS.VISITORDER, CRFVISITSECTIONS.TABORDER, CRFVISITSECTIONS.FREEZESTATUS, " +
                        " CASE WHEN CRFVISITS.VISITID < 6000 THEN ALLVISITLIST.VISITLABEL ELSE CRFVISITS.VISITNAME END AS VISITNAME " +
                        " FROM CRFVISITS " +
                        " INNER JOIN CRFVISITSECTIONS ON CRFVISITS.CRFOBJECTID = CRFVISITSECTIONS.CRFOBJECTID and CRFVISITS.VISITID=" + pstrVisitid +
                        " LEFT OUTER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = CRFVISITS.VISITID AND ALLVISITLIST.VERSIONID = " + strCurrVersionID;
                    if (lstrType != "P")
                    {
                        strSQL = strSQL + " WHERE CRFVISITS.CRFOBJECTID = " + pstrCRFObjectID + " AND {0} AND CRFVISITS.VISITID = CRFVISITSECTIONS.VISITID AND CRFVISITSECTIONS.SECTIONID " +
                         " NOT IN (SELECT SECTIONID FROM FORMACCESS WHERE FORMACCESS.ACCESSTYPE=0 AND FORMACCESS.ROLEID=" + pintRoleID + ") ORDER BY VISITORDER, TABORDER ASC ";
                    }
                    else
                    {
                        strSQL = strSQL + " WHERE CRFVISITS.CRFOBJECTID = " + pstrCRFObjectID + " AND {0} AND " +
                            " CRFVISITS.VISITID = CRFVISITSECTIONS.VISITID  ORDER BY VISITORDER, TABORDER ASC ";
                    }
                }

                if (pstrDelView == "N")
                {
                    strSQL = string.Format(strSQL, " CRFVISITSECTIONS.STATUS NOT IN ('O','K')  AND CRFVISITSECTIONS.SECTIONID != 0 ");
                }
                else
                {
                    strSQL = string.Format(strSQL, " CRFVISITSECTIONS.STATUS IN ('H') ");
                }
                DataTable objDTVisits = objDBHelper.FillDataTable(strSQL);


                SectionManagement objSectionMgmt = new SectionManagement();
                Query objQueryStatus = new Query();
                if (objDTVisits.Rows.Count > 0)
                {
                    objDTVisits.Columns.Add(new DataColumn("SECSTATUS", typeof(string)));
                    objDTVisits.Columns.Add(new DataColumn("QUERYSTATUS", typeof(bool)));
                    foreach (DataRow row in objDTVisits.Rows)
                    {
                        string lstrSecStatus = objSectionMgmt.GetSectionStatus(Convert.ToString(row["STATUS"]), Convert.ToString(row["ESIGSTATUS"]), Convert.ToString(row["MONITORSTATUS"]), Convert.ToString(row["LOCKSTATUS"]), Convert.ToString(row["FREEZESTATUS"]), Convert.ToString(row["FORCECOMPLETE"]));
                        bool lblnQueryStatus = objQueryStatus.IsOpenQueryExist(pstrTrialName, pstrCRFObjectID, Convert.ToString(row["VISITID"]), Convert.ToString(row["SECTIONID"]), pstrSiteType);
                        row["SECSTATUS"] = lstrSecStatus;
                        row["QUERYSTATUS"] = lblnQueryStatus;
                    }
                }

                return objDTVisits;
            }
            catch (Exception exGetVisitSectionList)
            {
                throw exGetVisitSectionList;
            }
        }
         /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetVisitSectionList
         Description : To Get Visit and section list of the CRF
         Author : Vasanth.M
         Arguments : 
         Returns : 
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public DataTable GetAllVisitForCRFObject(string pstrTrialName, string pstrCRFObjectID)
        {
            string strSQL = string.Empty;
            string strFlowSQL = string.Empty;
            string lstrTrialType = string.Empty;
            string lstrType = string.Empty;

            try
            {
                CTAdmin objCTAdmin = new CTAdmin();
                lstrTrialType = objCTAdmin.GetTrialType(pstrTrialName);
                if (lstrTrialType != "No")
                    lstrType = "P";
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);

                //Fetching the Current Version ID for the given subject
                strSQL = " SELECT CURRVERSIONID FROM CRFDATA where crfobjectid = " + pstrCRFObjectID;
                string strCurrVersionID = objDBHelper.ExecuteScalar(strSQL).ToString();

                strSQL = "Select CRFVST.VISITID,CRFVST.VISITTYPE,CASE WHEN CRFVST.VISITID < 6000 THEN ALLVISITLIST.VISITLABEL ELSE CRFVST.VISITNAME END AS VISITNAME,CRFVST.VISITORDER  FROM(" +
                "Select VISITID,VISITNAME,VISITTYPE,VISITORDER from CRFVISITS where CRFVISITS.CRFOBJECTID = " + pstrCRFObjectID + " and CRFVISITS.VISITID<>99)CRFVST " +
                 "LEFT OUTER JOIN ALLVISITLIST ON ALLVISITLIST.VISITID = CRFVST.VISITID AND ALLVISITLIST.VERSIONID = " + strCurrVersionID + " and ALLVISITLIST.VISITID <>99";
                DataTable objDTVisits = objDBHelper.FillDataTable(strSQL);
                return objDTVisits;
            }
            catch (Exception exGetVisitSectionList)
            {
                throw exGetVisitSectionList;
            }
        }

        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetEsignRevokeListForVisit
         Description : To Get all Esign and Revoke List for a Visit
         Author : Giridharan
         Arguments : pstrTrialName, pstrCRFObjectID, pstrVisitID
         Returns : dtblEsignRevoke
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public DataTable GetEsignRevokeListForVisit(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            DataTable dtblEsignRevoke = null;
            try
            {
                dtblEsignRevoke = new DataTable();
                strSQL = "SELECT * FROM (SELECT DISTINCT CRFVS.SECTIONID, SECTIONNAME, CRFVS.STATUS,CRFVS.LOCKSTATUS,";
                strSQL += " dbo.GETOUTSTANDINGQUERIES(CRFVS.CRFOBJECTID,CRFVS.VISITID,CRFVS.SECTIONID,'E') QUERIES, CRFVS.ESIGSTATUS,";
                strSQL += " dbo.GETSECTIONSTATUS(CRFVS.CRFOBJECTID,CRFVS.VISITID,CRFVS.SECTIONID) SECSTATUS, CRFVS.FREEZESTATUS, CRFVS.FORCECOMPLETE,A.VERSIONID ,ES.CONTEXT,CRFVS.CRFOBJECTID,B.VISITID";
                strSQL += " FROM (SELECT * FROM CRFVISITSECTIONS WHERE (STATUS IN ('I','C') OR (STATUS NOT IN ('H','K') AND FORCECOMPLETE='Y')) AND LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL) ) CRFVS INNER JOIN ( SELECT * FROM CRFDATA WHERE SUBJECTSTATUS NOT IN ('Terminated','Deleted') AND LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL)  ) A ON A.CRFOBJECTID = CRFVS.CRFOBJECTID";
                strSQL += " INNER JOIN ( SELECT * FROM CRFVISITS WHERE STATUS <> 'A' AND LOCKSTATUS <> 'L' AND (FREEZESTATUS <> 'Z' OR FREEZESTATUS IS NULL) ) B ON B.CRFOBJECTID = CRFVS.CRFOBJECTID AND B.VISITID = CRFVS.VISITID";
                strSQL += " INNER JOIN (SELECT * FROM ESIGINFO) ES ON ES.CRFOBJECTID=CRFVS.CRFOBJECTID AND ES.VISITID=CRFVS.VISITID AND ES.SECTIONID=CRFVS.SECTIONID";
                strSQL += " INNER JOIN  SITE ON A.SITEID = SITE.SITEID AND SITETYPE='E' WHERE CRFVS.CRFOBJECTID = " + pstrCRFObjectID + " AND CRFVS.VISITID = " + pstrVisitID;
                strSQL += " AND CRFVS.ESIGSTATUS IN ('RQ','SD')) NA where QUERIES = 0 ";
                objDBHelper = new DBHelper(pstrTrialName);
                dtblEsignRevoke = objDBHelper.FillDataTable(strSQL.ToString());

            }
            catch (Exception ex)
            {
                dtblEsignRevoke = null;
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return dtblEsignRevoke;

        }
    }
}
