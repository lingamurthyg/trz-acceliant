/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : Coding.cs
Type : Forum Interface 
Description : This class is used to display all common methods
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 08-Nov-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using System.Net;
using System.Xml;
using System.ServiceModel;
using Acceliant.CoreLibrary.CodingServiceImp;
using System.IO;

namespace Acceliant.CoreLibrary
{
    public class Coding
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        int JobID = 0;
        string JobName = string.Empty;
        string strStatus = string.Empty;
        string strReviews = string.Empty;
        string strconfidenceLevel = string.Empty;
        string strFrequency = string.Empty;
        string FrequencyDate = string.Empty;
        string FreqDate = string.Empty;
        string FreqWeek = string.Empty;
        string FreqMonth = string.Empty;
        string strUpdateCRF = string.Empty;
        string strJobstatus = string.Empty;
        string strLoginID = string.Empty;
        string strJobType = string.Empty;
        string strCodingStatus = string.Empty;
        string strDeletedStatus = string.Empty;
        string strSuggestions = string.Empty;
        string strSuggStrength = string.Empty;
        string strManualCoding = string.Empty;
        string strTermsforJob = string.Empty;
        string strDictStrategy = string.Empty;
        string strUpdateStatus = string.Empty;
        string strLastActivityDate = string.Empty;
        int CurrentHour = 0;
        int CurrentMins = 0;
        int SchHour = 0;
        int SchMins = 0;
        DateTime CurrentDate;
        string strSiteID = string.Empty;
        string strSubjectID = string.Empty;
        string strTimeZone = string.Empty;


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateJobStatus
        Description : This method used to update the job status
        Author : SARANYADEVI G
        Arguments : pstrTrialName,pstrJobID,pstrPaceJobID
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public bool InsertCodingTerms(string pstrTrialName, int pintJobID, string pstrSiteIDs, string pstrCrfObjectIDs, string pstrNoOfTermsToCode)
        {           
            int intResult = 0;
            int intCount = 0;
            int intNoofTerms = 0;
            string strSQL = string.Empty;
            string strSectionId = string.Empty;
            string strDictId = string.Empty;
            string strDictName = string.Empty;
            string strFieldId = string.Empty;
            string strSectionName = string.Empty;
            string strMRSectionName = string.Empty;
            string strFieldName = string.Empty;
            DataTable dtblDelList = null;
            DataTable dtblTermList = null;
            DataTable dtblSiteList = null;
            DBHelper objDBHelper = null;
            string strTempSiteID = string.Empty;
            try
            {
                strSQL = "SELECT A.JOBID, A.SECTIONID, A.DICTID, A.DICTNAME, A.FIELDID, B.FLDNAME, B.SECTIONNAME SECTIONNAME,";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = strSQL + "NVL(REPLACE(B.MRETABLENAME, 'MR_', 'CRF_'), '') MRETABLENAME ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = strSQL + "ISNULL(REPLACE(B.MRETABLENAME, 'MR_', 'CRF_'), '') MRETABLENAME ";
                }
                strSQL = strSQL + "FROM JOBLISTTRAN A, CODEDTERMS B WHERE B.DICTID = A.DICTID AND B.SECTIONID = A.SECTIONID AND B.FLDID = A.FIELDID AND A.JOBID = '" + pintJobID + "'";
                if (pstrSiteIDs != "ALL")
                {
                    strSQL = strSQL + " AND A.JOBID IN (SELECT JOBID FROM JOBLISTSITESUBJECTS WHERE SITEID IN (" + pstrSiteIDs + "))";
                }
                dtblDelList = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
                dtblDelList = objDBHelper.FillDataTable(strSQL.ToString());

                strSQL = "";
                for (int i = 0; i < dtblDelList.Rows.Count; i++)
                {
                    strSectionId = dtblDelList.Rows[i]["SECTIONID"].ToString();
                    strDictId = dtblDelList.Rows[i]["DICTID"].ToString();
                    strDictName = dtblDelList.Rows[i]["DICTNAME"].ToString();
                    strFieldId = dtblDelList.Rows[i]["FIELDID"].ToString();
                    strSectionName = dtblDelList.Rows[i]["SECTIONNAME"].ToString();
                    strMRSectionName = dtblDelList.Rows[i]["MRETABLENAME"].ToString();
                    strFieldName = dtblDelList.Rows[i]["FLDNAME"].ToString();

                    if (strMRSectionName == string.Empty)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strSQL = "SELECT * FROM (SELECT DISTINCT A.CRFOBJECTID, CASE WHEN C.SUBJECTID <> NULL THEN C.SUBJECTID ELSE C.SCREENINGID END as SUBJECTID, '" + strFieldId + "' FIELDID, TO_CHAR(A.VISITID) VISITID, TRIM(UPPER(A." + strFieldName + ")) TERM, '" + strSectionId + "' SECTIONID, CASE WHEN C.SUBJECTID <> NULL THEN C.SUBJECTID ELSE C.SCREENINGID END as SUBNAME, '" + strFieldName + "' FIELDNAME, B.VISITNAME, '" + strSectionName + "' SECTIONNAME, '0' MRROWID ";
                            strSQL = strSQL + "FROM CRF_" + strSectionName + " A, CRFVISITS B, CRFDATA C ";
                            strSQL = strSQL + "WHERE ";
                            strSQL = strSQL + "B.VISITID = A.VISITID AND ";
                            strSQL = strSQL + "A.CRFOBJECTID = B.CRFOBJECTID AND ";
                            strSQL = strSQL + "A.CRFOBJECTID = C.CRFOBJECTID AND ";
                            strSQL = strSQL + "B.CRFOBJECTID = C.CRFOBJECTID AND A." + strFieldName + " IS NOT NULL ";
                            if (pstrCrfObjectIDs != string.Empty)
                            {
                                strSQL = strSQL + " AND C.CRFOBJECTID IN(" + pstrCrfObjectIDs + ") ";
                            }
                            if (pstrSiteIDs != "ALL")
                            {
                                //strSQL = strSQL + " AND C.SITEID = " + strTempSiteID;
                                strSQL = strSQL + " AND C.SITEID IN(" + pstrSiteIDs + ")";
                            }
                            strSQL = strSQL + " MINUS ";
                            strSQL = strSQL + " SELECT CRFOBJECTID, SUBID SUBJECTID, FIELDID, VISITID, TRIM(TERM) TERM, SECTIONID, SUBNAME, FIELDNAME, VISITNAME, SECTIONNAME, MRROWID FROM TERMVALUE WHERE SECTIONID = '" + strSectionId + "' AND FIELDID = '" + strFieldId + "' And Changestatus is null ";
                            strSQL = strSQL + " ORDER BY CRFOBJECTID) WHERE ROWNUM <= " + Convert.ToString(Convert.ToInt16(pstrNoOfTermsToCode) - intCount);
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            strSQL = "SELECT TOP " + Convert.ToString(Convert.ToInt16(pstrNoOfTermsToCode) - intNoofTerms) + " CRFOBJECTID, SUBJECTID, FIELDID, VISITID, TERM, SECTIONID, SUBNAME, FIELDNAME, VISITNAME, SECTIONNAME, MRROWID FROM ";
                            strSQL = strSQL + " (SELECT DISTINCT A.CRFOBJECTID,CASE WHEN C.SUBJECTID <> NULL THEN C.SUBJECTID ELSE C.SCREENINGID END as SUBJECTID,'" + strFieldId + "' FIELDID,CONVERT(VARCHAR(23), A.VISITID) VISITID,LTRIM(RTRIM(UPPER(A." + strFieldName + "))) TERM,'" + strSectionId + "' SECTIONID,CASE WHEN C.SUBJECTID <> NULL THEN C.SUBJECTID ELSE C.SCREENINGID END as SUBNAME,'" + strFieldName + "' FIELDNAME,B.VISITNAME,'" + strSectionName + "' SECTIONNAME,'0' MRROWID ";
                            strSQL = strSQL + " FROM CRF_" + strSectionName + " A, CRFVISITS B, CRFDATA C ";
                            strSQL = strSQL + " WHERE ";
                            strSQL = strSQL + " B.VISITID  = A.VISITID AND	A.CRFOBJECTID  = B.CRFOBJECTID ";
                            strSQL = strSQL + " AND A.CRFOBJECTID  = C.CRFOBJECTID AND	B.CRFOBJECTID  = C.CRFOBJECTID AND A." + strFieldName + " IS NOT NULL";
                            if (pstrCrfObjectIDs != string.Empty)
                            {
                                strSQL = strSQL + " AND C.CRFOBJECTID IN(" + pstrCrfObjectIDs + ") ";
                            }
                            if (pstrSiteIDs != "ALL")
                            {
                                //strSQL = strSQL + " AND C.SITEID = " + strTempSiteID;
                                strSQL = strSQL + " AND C.SITEID IN(" + pstrSiteIDs + ")";
                            }
                            strSQL = strSQL + " EXCEPT";
                            strSQL = strSQL + " SELECT CRFOBJECTID, SUBID SUBJECTID, FIELDID, VISITID, TERM, SECTIONID, SUBNAME, FIELDNAME, VISITNAME, SECTIONNAME, MRROWID FROM TERMVALUE WHERE SECTIONID = '" + strSectionId + "' ";
                            strSQL = strSQL + " AND FIELDID = '" + strFieldId + "' And Changestatus is null) AS TEST ";                           
                        }
                    }
                    else
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strSQL = "SELECT * FROM (SELECT DISTINCT A.CRFOBJECTID, CASE WHEN C.SUBJECTID <> NULL THEN C.SUBJECTID ELSE C.SCREENINGID END as SUBJECTID, '" + strFieldId + "' FIELDID, TO_CHAR(A.VISITID) VISITID, TRIM(UPPER(A." + strFieldName + ")) TERM, ";
                            strSQL = strSQL + "'" + strSectionId + "' SECTIONID, CASE WHEN C.SUBJECTID <> NULL THEN C.SUBJECTID ELSE C.SCREENINGID END as SUBNAME, '" + strFieldName + "' FIELDNAME, B.VISITNAME, '" + strSectionName + "' SECTIONNAME, ";
                            strSQL = strSQL + "TO_CHAR(A.ROW_ID) MRROWID  FROM " + strMRSectionName + " A, CRFVISITS B, CRFDATA C WHERE B.VISITID = A.VISITID AND A.CRFOBJECTID = B.CRFOBJECTID ";
                            strSQL = strSQL + "AND A.CRFOBJECTID = C.CRFOBJECTID AND B.CRFOBJECTID = C.CRFOBJECTID AND A." + strFieldName + " IS NOT NULL  AND Deleted <> 'Y' ";

                            if (pstrCrfObjectIDs != string.Empty)
                                strSQL = strSQL + " AND C.CRFOBJECTID IN(" + pstrCrfObjectIDs + ") ";
                            if (pstrSiteIDs != "ALL")
                                strSQL = strSQL + " AND C.SITEID IN(" + pstrSiteIDs + ")";

                            strSQL = strSQL + " MINUS ";
                            strSQL = strSQL + "SELECT CRFOBJECTID, SUBID SUBJECTID, FIELDID, VISITID, TRIM(TERM) TERM, SECTIONID, SUBNAME, FIELDNAME, VISITNAME, SECTIONNAME, MRROWID FROM TERMVALUE WHERE SECTIONID = '" + strSectionId + "' AND FIELDID = '" + strFieldId + "' And Changestatus is null ";
                            strSQL = strSQL + "ORDER BY CRFOBJECTID) WHERE ROWNUM <= " + Convert.ToString(Convert.ToInt16(pstrNoOfTermsToCode) - intCount);
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            strSQL = "SELECT TOP " + Convert.ToString(Convert.ToInt16(pstrNoOfTermsToCode)) + " CRFOBJECTID, SUBJECTID, FIELDID, VISITID, TERM, SECTIONID, SUBNAME, FIELDNAME, VISITNAME, SECTIONNAME, MRROWID FROM ";
                            strSQL = strSQL + " (SELECT DISTINCT A.CRFOBJECTID, CASE WHEN C.SUBJECTID <> NULL THEN C.SUBJECTID ELSE C.SCREENINGID END as SUBJECTID, '" + strFieldId + "' FIELDID, CONVERT(VARCHAR(23), A.VISITID) VISITID,LTRIM(RTRIM(UPPER(A." + strFieldName + "))) TERM, '" + strSectionId + "' SECTIONID, CASE WHEN C.SUBJECTID <> NULL THEN C.SUBJECTID ELSE C.SCREENINGID END as SUBNAME, '" + strFieldName + "' FIELDNAME, B.VISITNAME, '" + strSectionName + "' SECTIONNAME, CONVERT(VARCHAR(23), A.ROW_ID) MRROWID ";
                            strSQL = strSQL + " FROM  " + strMRSectionName + " A, CRFVISITS B, CRFDATA C WHERE B.VISITID = A.VISITID AND A.CRFOBJECTID = B.CRFOBJECTID AND A.CRFOBJECTID = C.CRFOBJECTID AND B.CRFOBJECTID = C.CRFOBJECTID AND A." + strFieldName + " IS NOT NULL AND Deleted <> 'Y' ";

                            if (pstrCrfObjectIDs != string.Empty)
                                strSQL = strSQL + " AND C.CRFOBJECTID IN(" + pstrCrfObjectIDs + ") ";
                            if (pstrSiteIDs != "ALL")
                                strSQL = strSQL + " AND C.SITEID IN(" + pstrSiteIDs + ")";

                            strSQL = strSQL + " EXCEPT ";
                            strSQL = strSQL + " SELECT CRFOBJECTID, SUBID SUBJECTID, FIELDID, VISITID, TERM, SECTIONID, SUBNAME, FIELDNAME, VISITNAME, SECTIONNAME, MRROWID FROM TERMVALUE WHERE SECTIONID = '" + strSectionId + "' AND FIELDID = '" + strFieldId + "' And Changestatus is null ";
                            strSQL = strSQL + ") AS TEST ";                           
                        }
                    }
                    dtblTermList = new DataTable();
                    dtblTermList = objDBHelper.FillDataTable(strSQL.ToString());               
                    for (int j = 0; j < dtblTermList.Rows.Count; j++)
                    {
                        intCount = intCount + 1;
                        strSQL = "INSERT INTO TERMVALUE " +
                                " (JOBID, CRFOBJECTID, SUBID, FIELDID, VISITID, TERM, SECTIONID, SUBNAME, FIELDNAME, VISITNAME, SECTIONNAME, MRROWID) VALUES " +
                                "('" + pintJobID + "', '" + dtblTermList.Rows[j]["CRFOBJECTID"].ToString() + "', '" + dtblTermList.Rows[j]["SUBJECTID"].ToString() + "', '" +
                                dtblTermList.Rows[j]["FIELDID"].ToString() + "', '" + dtblTermList.Rows[j]["VISITID"].ToString() + "', '" + dtblTermList.Rows[j]["TERM"].ToString().Replace("'", "''") + "', '" +
                                dtblTermList.Rows[j]["SECTIONID"].ToString() + "', '" + dtblTermList.Rows[j]["SUBNAME"].ToString() + "', '" + dtblTermList.Rows[j]["FIELDNAME"].ToString() + "', '" +
                                dtblTermList.Rows[j]["VISITNAME"].ToString() + "', '" + dtblTermList.Rows[j]["SECTIONNAME"].ToString() + "', '" + dtblTermList.Rows[j]["MRROWID"].ToString() + "')";
                     
                        intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                    }
                }
                return true;
            }
            catch (Exception ExCreateJob)
            {              
                AccLogHandler.LogException(pstrTrialName, ExCreateJob);
                return false;
            }
            finally
            {
                if (dtblDelList != null)
                    dtblDelList.Dispose();
                if (dtblTermList != null)
                    dtblTermList.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ProcessSchedule
        Description : To process jobs 
        Author : SARANYADEVI G
        Arguments : pstrTrialNames
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void ProcessSchedule(string pstrTrialNames)
        {
            StringBuilder strQuery = new StringBuilder();
            string[] strTrials = pstrTrialNames.Split(',');
            string strTrialName = string.Empty;
            DBHelper objDBHelper = null;
            DataTable dtblCoding = null;
            string tzDiff = string.Empty;
            string[] HourMins;
            const int NO_OF_MINUTES_TO_ADD = 4;
            DateTime CurrentDateTime = System.DateTime.UtcNow;
            DateTime CurrentDateTimeTemp = CurrentDateTime;
            int intCount = 0;

            try
            {
                for (int i = 0; i < strTrials.Length; i++)
                {
                    strTrialName = strTrials[i].ToString().Trim();
                    strQuery.Length = 0;
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strQuery.Append("SELECT JOBID, JOBNAME, JOBDESCRIPTION, STATUS, REVIEWS, CONFIDENCELEVEL, FREQUENCY, TO_DATE(FREQUENCYDATE,'MM-DD-YYYY HH24:MI:SS') as FREQUENCYDATE, FREQWEEK, FREQMONTH, ");
                        strQuery.Append("UPDATECRF, DATEOFCREATION, JOBSTATUS, tbljoblist.LOGINID, JOBTYPE, PACEJOBID, CODING_STATUS, LAST_ACTIVITY_DATE,  ");
                        strQuery.Append("DELETE_STATUS, SUGGESTIONS, SUGGESTION_STRENGTH, MANUAL_CODING, TERMSFORJOB, SITEIDENTIFIER, SUBJECTID,  DICT_STRATEGY, UPDATESTATUS, TO_DATE(FREQUENCYDATE,'MM-DD-YYYY HH24:MI:SS') as FREQDATE, TIMEZONE  ");
                        strQuery.Append("FROM TBLJOBLIST ");
                        strQuery.Append("INNER JOIN CTUSER ON TBLJOBLIST.LOGINID = CTUSER.LOGINID ");
                        strQuery.Append("WHERE PACEJOBID = 0 AND FREQUENCY = 'R' AND UPPER(STATUS) = 'ACTIVE'");
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strQuery.Append("SELECT JOBID, JOBNAME, JOBDESCRIPTION, STATUS, REVIEWS, CONFIDENCELEVEL, FREQUENCY, ");
                        strQuery.Append("FREQUENCYDATE as FREQUENCYDATE, FREQWEEK, FREQMONTH, UPDATECRF, ");
                        strQuery.Append("DATEOFCREATION, JOBSTATUS, tbljoblist.LOGINID, JOBTYPE, PACEJOBID, CODING_STATUS, ");
                        strQuery.Append("LAST_ACTIVITY_DATE, DELETE_STATUS, SUGGESTIONS, SUGGESTION_STRENGTH, MANUAL_CODING, ");
                        strQuery.Append("TERMSFORJOB, SITEIDENTIFIER, SUBJECTID, DICT_STRATEGY, UPDATESTATUS, ");
                        strQuery.Append("FREQUENCYDATE as FREQDATE, TIMEZONE FROM tbljoblist ");
                        strQuery.Append("INNER JOIN ctuser ON tbljoblist.loginid  = ctuser.loginid  ");
                        strQuery.Append("WHERE PACEJOBID  = 0 AND FREQUENCY  = 'R' AND UPPER(STATUS) = 'ACTIVE'");
                    }
                    objDBHelper = new DBHelper(strTrialName);
                    dtblCoding = new DataTable();
                    dtblCoding = objDBHelper.FillDataTable(strQuery.ToString());
                    for (int j = 0; j < dtblCoding.Rows.Count; j++)
                    {
                        JobID = Convert.ToInt32(dtblCoding.Rows[j]["JOBID"]);
                        JobName = Convert.ToString(dtblCoding.Rows[j]["JOBNAME"]);
                        FreqWeek = Convert.ToString(dtblCoding.Rows[j]["FREQWEEK"]);
                        FreqMonth = Convert.ToString(dtblCoding.Rows[j]["FREQMONTH"]);
                        FrequencyDate = Convert.ToString(dtblCoding.Rows[j]["FREQUENCYDATE"]);

                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            FreqDate = string.Format("{0:MM/dd/yyyy}", Convert.ToString(dtblCoding.Rows[j]["FREQDATE"]));
                            SchHour = Convert.ToInt32(Convert.ToDateTime(FrequencyDate).Hour);
                            SchMins = Convert.ToInt32(Convert.ToDateTime(FrequencyDate).Minute);
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            string[] lstrarrFreqencyDate = FrequencyDate.Split(' ');
                            FreqDate = string.Format("{0:MM/dd/yyyy}", lstrarrFreqencyDate[0].ToString());
                            SchHour = Convert.ToInt32(lstrarrFreqencyDate[1].ToString());
                            SchMins = Convert.ToInt32(lstrarrFreqencyDate[2].ToString());

                        }
                        strStatus = Convert.ToString(dtblCoding.Rows[j]["STATUS"]);
                        strReviews = Convert.ToString(dtblCoding.Rows[j]["REVIEWS"]);
                        strconfidenceLevel = Convert.ToString(dtblCoding.Rows[j]["CONFIDENCELEVEL"]);
                        strFrequency = "D";
                        strUpdateCRF = Convert.ToString(dtblCoding.Rows[j]["UPDATECRF"]);
                        strJobstatus = Convert.ToString(dtblCoding.Rows[j]["JOBSTATUS"]);
                        strLoginID = Convert.ToString(dtblCoding.Rows[j]["LOGINID"]);
                        strJobType = Convert.ToString(dtblCoding.Rows[j]["JOBTYPE"]);
                        strCodingStatus = Convert.ToString(dtblCoding.Rows[j]["CODING_STATUS"]);
                        strDeletedStatus = Convert.ToString(dtblCoding.Rows[j]["DELETE_STATUS"]);
                        strSuggestions = Convert.ToString(dtblCoding.Rows[j]["SUGGESTIONS"]);
                        strSuggStrength = Convert.ToString(dtblCoding.Rows[j]["SUGGESTION_STRENGTH"]);
                        strManualCoding = Convert.ToString(dtblCoding.Rows[j]["MANUAL_CODING"]);
                        strTermsforJob = Convert.ToString(dtblCoding.Rows[j]["TERMSFORJOB"]);
                        strSiteID = Convert.ToString(dtblCoding.Rows[j]["SITEIDENTIFIER"]);
                        strSubjectID = Convert.ToString(dtblCoding.Rows[j]["SUBJECTID"]);
                        strDictStrategy = Convert.ToString(dtblCoding.Rows[j]["DICT_STRATEGY"]);
                        strUpdateStatus = Convert.ToString(dtblCoding.Rows[j]["UPDATESTATUS"]);
                        strLastActivityDate = Convert.ToString(dtblCoding.Rows[j]["LAST_ACTIVITY_DATE"]);
                        strTimeZone = Convert.ToString(dtblCoding.Rows[j]["TIMEZONE"]);

                        string strTimeZoneText = string.Empty;
                        string[] TimeDiffwithDate;
                        strTimeZoneText = TimeZoneUtility.GetUserTimeZone(strTimeZone);

                        tzDiff = TimeZoneConversions.fn_GetTimeZone(strTimeZoneText);
                        TimeDiffwithDate = tzDiff.Split('|');

                        HourMins = TimeDiffwithDate[1].ToString().Split('.');
                        CurrentDateTime = CurrentDateTimeTemp;
                        CurrentDateTime = CurrentDateTime.AddHours(Convert.ToInt32(HourMins[0].ToString()));
                        if (HourMins.Length > 1)
                            CurrentDateTime = CurrentDateTime.AddMinutes(Convert.ToInt32(HourMins[1].ToString()) * 6);

                        CurrentHour = CurrentDateTime.Hour;
                        CurrentMins = CurrentDateTime.Minute;
                        CurrentDate = CurrentDateTime.Date;



                        if ((CurrentMins + NO_OF_MINUTES_TO_ADD) >= 60)
                        {
                            if (CurrentHour == 23)
                                CurrentHour = 0;
                            else
                                CurrentHour = CurrentHour + 1;
                            CurrentMins = 0;
                        }

                        if (FreqWeek == "0")
                        {
                            if (Convert.ToDateTime(FreqDate).Date <= CurrentDate)
                            {
                                if (SchHour == CurrentHour && (SchMins >= CurrentMins && SchMins <= CurrentMins + NO_OF_MINUTES_TO_ADD))
                                {
                                    SchedulePACE(strTrialName, strLoginID, intCount);
                                }
                            }
                        }  // End of Daily schedule check
                        else if (FreqWeek == "1")
                        {
                            string[] Weekly = FreqMonth.Split(',');
                            if (Weekly.Length > 0)
                            {
                                if (Convert.ToDateTime(FreqDate).Date <= CurrentDate)
                                {
                                    for (int loop = 0; loop < Weekly.Length; loop++)
                                    {
                                        if (Convert.ToString(Weekly[loop]) != string.Empty)
                                        {
                                            if (Convert.ToInt32(Weekly[loop]) == Convert.ToInt32(CurrentDate.DayOfWeek))
                                            {
                                                if (SchHour == CurrentHour && (SchMins >= CurrentMins && SchMins <= (CurrentMins + NO_OF_MINUTES_TO_ADD)))
                                                {
                                                    SchedulePACE(strTrialName, strLoginID, intCount);
                                                }  // End of Date Time Check                                                
                                            }  // End of Week Day Check
                                        }  // End empty string check
                                    }  // End of for loop
                                }  // End of Date check
                            }  // End of weekly length check
                        }  // End of Weekly schedule check
                        else if (FreqWeek == "2")
                        {
                            //Following code modified to get current date alone
                            if (Convert.ToDateTime(FreqDate).Date <= CurrentDate)
                            {
                                if (Convert.ToInt32(CurrentDate.Day) == Convert.ToInt32(FreqMonth))
                                {
                                    if (SchHour == CurrentHour && (SchMins >= CurrentMins && SchMins <= CurrentMins + NO_OF_MINUTES_TO_ADD))
                                    {
                                        SchedulePACE(strTrialName, strLoginID, intCount);
                                    }  // End of Date Time Check
                                }  // Day of Month Check
                            }  // Current Date should be >= FreqDate
                        }
                    }
                }
            }
            catch (Exception ExProcessCodingJobs)
            {
                AccLogHandler.LogMessage("", ExProcessCodingJobs.ToString());
            }
            finally
            {
                if (dtblCoding != null)
                    dtblCoding = null;
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SchedulePACE
        Description : To schedule jobs
        Author : SARANYADEVI G
        Arguments : pstrTrialNames,pstrLoginID,intCount
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SchedulePACE(string pstrTrialName, string pstrLoginID, int intCount)
        {
            string lstrCodingEngine = string.Empty;
            int intNewJobId = 0;
            string strdictID = string.Empty;
            string strdictCode = string.Empty;
            string strdictClass = string.Empty;
            string strthessId = string.Empty;
            string JobDescription = string.Empty;
            string strschDate = string.Format("{0:MM/dd/yyyy}", Convert.ToString(CurrentDate));
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconSchedule = null;
            IDbTransaction dtrSchedule = null;
            string strDate = string.Empty;
            DataTable dtbDate = new DataTable();
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append("Select Max(JOBID)+1 from tbljoblist");
                intNewJobId = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                strschDate = string.Format("{0:MM/dd/yyyy}", CurrentDate);
                strschDate = strschDate + " " + Convert.ToString(SchHour) + " " + Convert.ToString(SchMins);
                strDate = "";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strDate = "SELECT SYSDATE AS DATES FROM DUAL";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strDate = "SELECT Replace(CONVERT(varchar, GETDATE(),6),' ','-') AS DATES";
                }

                dtbDate = objDBHelper.FillDataTable(strDate.ToString());
                JobDescription = JobName + " - Sch job - " + dtbDate.Rows[0]["DATES"].ToString();
                JobName = JobName + "-" + dtbDate.Rows[0]["DATES"].ToString();
                #region "INSERT INTO TBLJOBLIST"
                strQuery.Length = 0;
                strQuery.Append("Insert into tbljoblist(JOBID, JOBNAME, JOBDESCRIPTION, STATUS, REVIEWS, CONFIDENCELEVEL, FREQUENCY, FREQUENCYDATE, ");
                strQuery.Append("UPDATECRF, DATEOFCREATION, JOBSTATUS, LOGINID, JOBTYPE, PACEJOBID, CODING_STATUS, LAST_ACTIVITY_DATE, ");
                strQuery.Append("DELETE_STATUS, SUGGESTIONS, SUGGESTION_STRENGTH, MANUAL_CODING, DICT_STRATEGY, UPDATESTATUS, TERMSFORJOB, SITEIDENTIFIER, SUBJECTID)  ");
                strQuery.Append(" VALUES ( ");
                strQuery.Append("'" + intNewJobId + "','" + JobName + "','" + JobDescription + "', '" + strStatus + "','" + strReviews + "', '" + strconfidenceLevel + "', 'D', '" + strschDate + "','" + strUpdateCRF + "', ");

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append(" SYSDATE, ");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append(" GETDATE(), ");
                }
                strQuery.Append(" '" + strJobstatus + "', '" + strLoginID + "','" + strJobType + "','0','" + strCodingStatus + "','" + strLastActivityDate + "', ");
                strQuery.Append(" '" + strDeletedStatus + "', '" + strSuggestions + "','" + strSuggStrength + "', '" + strManualCoding + "', '" + strDictStrategy + "','" + strUpdateStatus + "','" + strTermsforJob + "' , '" + strSiteID + "', '" + strSubjectID + "'");
                strQuery.Append(" )");
                dconSchedule = objDBHelper.GetConnObject();
                dtrSchedule = dconSchedule.BeginTransaction();
                int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrSchedule);
                #endregion "INSERT INTO TBLJOBLIST"

                #region "INSERT INTO TERMJOBLOG"
                strQuery.Length = 0;
                strQuery.Append("INSERT INTO TERMJOBLOG (JOBID, JOBSTATUS ,LOGDATE,LOGINID) VALUES(");
                strQuery.Append(" '" + Convert.ToString(intNewJobId) + "', ");
                strQuery.Append(" '" + strJobstatus + "', ");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append(" SYSDATE, ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append(" GETDATE(), ");
                strQuery.Append(" '" + strLoginID + "') ");
                int intResult1 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrSchedule);
                #endregion "INSERT INTO TERMJOBLOG"         
              


                #region "INSERT INTO JOBLISTTRAN"
                strQuery.Length = 0;
                strQuery.Append("SELECT SECTIONID, DICTID,DICTNAME,FIELDID FROM JOBLISTTRAN WHERE JOBID = " + JobID);
                DataTable dtbljoblist = new DataTable();
                dtbljoblist = objDBHelper.FillDataTable(strQuery.ToString());

                for (int k = 0; k < dtbljoblist.Rows.Count; k++)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO JOBLISTTRAN (JOBID, SECTIONID ,DICTID,DICTNAME,FIELDID) VALUES( ");
                    strQuery.Append("'" + intNewJobId + "', '" + dtbljoblist.Rows[k]["sectionid"].ToString() + "','" + dtbljoblist.Rows[k]["dictid"].ToString() + "','" + dtbljoblist.Rows[k]["dictname"].ToString() + "','" + dtbljoblist.Rows[k]["fieldid"].ToString() + "' ");
                    strQuery.Append(" )");
                    int intResult2 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrSchedule);
                }
                #endregion "INSERT INTO JOBLISTTRAN"
                dtrSchedule.Commit();

                strQuery.Length = 0;
                strQuery.Append("SELECT THESSID,DICTID, DICT_CLASS, DICT_CODE FROM CODEDTERMS WHERE DICTID IN(Select DICTID from joblisttran Where jobid =" + intNewJobId + ")");
                DataTable dtblDict = new DataTable();
                dtblDict = objDBHelper.FillDataTable(strQuery.ToString());
                strthessId = dtblDict.Rows[0]["THESSID"].ToString();
                strdictID = dtblDict.Rows[0]["DICTID"].ToString();
                strdictCode = dtblDict.Rows[0]["DICT_CODE"].ToString();
                strdictClass = dtblDict.Rows[0]["DICT_CLASS"].ToString();             

                InsertCodingTerms(pstrTrialName, intNewJobId, strSiteID, strSubjectID, strTermsforJob);
               
                string lstrdefaultConfigFile = string.Empty;
                XmlDocument lxmlConfigFile = new XmlDocument();            
                string strAssemblyName = System.Reflection.Assembly.GetExecutingAssembly().Location;
                strAssemblyName = Path.GetDirectoryName(strAssemblyName);              
                strAssemblyName = strAssemblyName.Replace("bin\\Debug", "");
                strAssemblyName = strAssemblyName.Replace("bin\\Release", "");
                strAssemblyName = strAssemblyName.Replace("\\bin", "\\");
                lstrdefaultConfigFile = strAssemblyName + "TrialConfigFiles\\";        
                if (File.Exists(lstrdefaultConfigFile + pstrTrialName + ".Config"))
                    lstrdefaultConfigFile = lstrdefaultConfigFile + pstrTrialName+".Config";
                else
                    lstrdefaultConfigFile = lstrdefaultConfigFile + "Default.Config";            
                lxmlConfigFile.Load(lstrdefaultConfigFile);
                XmlNode lobjXmlNode = lxmlConfigFile.SelectSingleNode("configuration/CodingRequestPath");
             
                if (lobjXmlNode != null)
                {
                    lstrCodingEngine = Convert.ToString(lobjXmlNode.InnerText).ToUpper();
                }
                string strServerID = "http://" + lstrCodingEngine + "/Acceliant/Coding/";            
                PaceCall(pstrTrialName, pstrLoginID, intNewJobId, strdictID, strdictCode, strdictClass, strthessId, strServerID, strconfidenceLevel, strSuggestions, strSuggStrength, strManualCoding);
            }
            catch (Exception ExSchedulePACE)
            {              
                dtrSchedule.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExSchedulePACE);
            }
            finally
            {
                dtrSchedule = null;
                if (objDBHelper != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : PaceCall
        Description : To call the pace
        Author : SARANYADEVI G
        Arguments : pstrTrialNames,pstrLoginID,intJobID,pstrDictID,pstrDictCode,pstrDictClass,pstrThessid,pstrURL, pstrConfidenceLevel, pstrSuggestion, pstrSuggStrength, pstrManualCoding
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool PaceCall(string pstrTrialName, string pstrLoginID, int intJobID, string pstrDictID, string pstrDictCode, string pstrDictClass, string pstrThessid, string pstrURL, string pstrConfidenceLevel, string pstrSuggestion, string pstrSuggStrength, string pstrManualCoding)
        {
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string strXMLPaceResponse = string.Empty;
            string filecontent = string.Empty;
            string strReponseStatus = string.Empty;
            CTAdmin objAdmin = new CTAdmin();
            int intPaceJobId = 0;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                #region "GETS PACEJOBID"
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>SUBMIT-CODING-JOB</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "<compatible>1.3</compatible>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<submit-coding-job>";
                strXMLRequest = strXMLRequest + "<acceliant-trial-id>" + pstrTrialName + "</acceliant-trial-id>";
                strXMLRequest = strXMLRequest + "<acceliant-job-id>" + intJobID + "</acceliant-job-id>";
                strXMLRequest = strXMLRequest + "<dict-id>" + pstrDictID + "</dict-id>";
                strXMLRequest = strXMLRequest + "<dict-code>" + pstrDictCode + "</dict-code>";
                strXMLRequest = strXMLRequest + "<dict-class>" + pstrDictClass + "</dict-class>";
                strXMLRequest = strXMLRequest + "<thesaurus-id>" + pstrThessid + "</thesaurus-id>";
                strXMLRequest = strXMLRequest + "<job-data-url><![CDATA[" + pstrURL + "SubmitTerm.aspx?JobId=" + intJobID + "&TrialName=" + pstrTrialName + "]]></job-data-url>";
                strXMLRequest = strXMLRequest + "<coding-confidence-level>" + pstrConfidenceLevel + "</coding-confidence-level>";
                strXMLRequest = strXMLRequest + "<suggestions-always-yn>" + pstrSuggestion + "</suggestions-always-yn>";
                strXMLRequest = strXMLRequest + "<default-suggestion-strength>" + pstrSuggStrength + "</default-suggestion-strength>";
                strXMLRequest = strXMLRequest + "<defalut-coding-status>" + pstrManualCoding + "</defalut-coding-status>";
                strXMLRequest = strXMLRequest + "<dict-version-strategy>FIXED</dict-version-strategy>";
                strXMLRequest = strXMLRequest + "</submit-coding-job>";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";
                             
                strPacePath = objAdmin.GetAttribDetails(pstrTrialName, "cttrialterms", "PACEPATH");              
                Common objCommon = new Common();
                string pstrCodingEngine = string.Empty;
                XmlDocument objXMLDoc = new XmlDocument();
                objCommon.GetDataFromConfig(pstrTrialName, ref objXMLDoc);
                XmlNode objXmlNode = objXMLDoc.SelectSingleNode("configuration/coding");
                if (objXmlNode != null)
                    pstrCodingEngine = Convert.ToString(objXmlNode.FirstChild.InnerText).ToUpper();

                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    strXMLPaceResponse = proxy.SubmitCodingJob(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/SUBMIT-CODING-JOB.ashx";
                    using (var client = new WebClient())
                    {
                        strXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                    }
                }

                XmlDocument objXMLResponse = new XmlDocument();
                objXMLResponse.LoadXml(strXMLPaceResponse);
                XmlNode objXMLTerms = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb");
                int intDictCount = objXMLTerms.ChildNodes.Count;
                if (intDictCount > 0)
                {
                    foreach (XmlNode objXMLTerm in objXMLTerms.ChildNodes)
                    {
                        intPaceJobId = Convert.ToInt32(objXMLTerm.Attributes["pace-job-id"].Value);
                    }
                }
                #endregion "GETS PACEJOBID"

                #region "INSERT PACEJOBID"
                strQuery.Length = 0;
                strQuery.Append("UPDATE TBLJOBLIST SET PACEJOBID = '" + intPaceJobId + "' WHERE JOBID = '" + intJobID + "'");
                int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                #endregion "INSERT INTO PACEJOBID"

                return true;
            }
            catch (Exception ExPaceCall)
            {
                AccLogHandler.LogException(pstrTrialName, ExPaceCall);
                return false;
            }
            finally
            {
                objDBHelper = null;
                objAdmin = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CheckCodingStatus
        Description : This Method is used to verfiy coding status
        Author : GOWRISHANKAR S
        Arguments : string strTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionIDs, string pstrRowID, string pstrFieldID, string pstrFromPage, ref string strJobStatusCompleted
        Returns :N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void CheckCodingStatus(string strTrialName, string pstrCRFObjectID, string pstrSectionIDs, string pstrVisitID, string pstrRowID, string pstrFieldID, string pstrFromPage, ref string strJobStatusCompleted)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            DataTable dtblSections = null;
            DataTable dtblCodedTerms = null;
            int intHasCoding = 0;
            int intjobcount = 0;
            int intStatusCount = 0;
            int intValueCount = 0;
            string strTableName = string.Empty;
            bool lblnSubjectorVisitHasCoding = false;
            try
            {
                objDBHelper = new DBHelper(strTrialName);

                if (pstrFromPage == "SUBJECT" || pstrFromPage == "VISIT")
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT DISTINCT(SECTIONID) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
                    if (pstrFromPage == "VISIT")
                    {
                        strQuery.Append(" AND VISITID='" + pstrVisitID + "'");
                    }
                    dtblSections = new DataTable();
                    dtblSections = objDBHelper.FillDataTable(strQuery.ToString());
                    for (int iSections = 0; iSections < dtblSections.Rows.Count; iSections++)
                    {
                        pstrSectionIDs = pstrSectionIDs + dtblSections.Rows[iSections]["SECTIONID"].ToString() + ",";
                    }
                    pstrSectionIDs = pstrSectionIDs.TrimEnd(',');
                }

                strQuery.Length = 0;
                strQuery.Append("SELECT SECTIONNAME,FLDNAME,MRETABLENAME FROM CODEDTERMS WHERE SECTIONID IN (" + pstrSectionIDs + ")");
                dtblCodedTerms = new DataTable();
                dtblCodedTerms = objDBHelper.FillDataTable(strQuery.ToString());
                intHasCoding = dtblCodedTerms.Rows.Count;

                for (int iTerms = 0; iTerms < dtblCodedTerms.Rows.Count; iTerms++)
                {
                    if (dtblCodedTerms.Rows[iTerms]["MRETABLENAME"].ToString() != "")
                    {
                        strTableName = dtblCodedTerms.Rows[iTerms]["MRETABLENAME"].ToString().Replace("MR_", "CRF_");
                    }
                    else
                    {
                        strTableName = "CRF_" + dtblCodedTerms.Rows[iTerms]["SECTIONNAME"].ToString();
                    }

                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(" + dtblCodedTerms.Rows[iTerms]["FLDNAME"].ToString() + ") FROM " + strTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID+ "'");
                    if (pstrFromPage != "SUBJECT")
                    {
                        if (pstrFromPage != "ROW")
                        {
                            strQuery.Append(" AND VISITID='" + pstrVisitID + "'");
                        }
                        else
                        {
                            strQuery.Append(" AND VISITID='" + pstrVisitID + "'");
                            strQuery.Append(" AND ROW_ID='" + pstrRowID + "'");
                        }
                    }
                    intValueCount = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    if (intValueCount > 0)
                        lblnSubjectorVisitHasCoding = true;
                }

                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(JOBID) FROM TERMVALUE WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
                if (pstrFromPage != "SUBJECT")
                {
                    if (pstrFromPage == "FIELD")
                    {
                        if (Convert.ToInt32(pstrRowID) == 0)
                        {
                            strQuery.Append(" AND VISITID='" + pstrVisitID + "' AND FIELDID='" + pstrFieldID + "'");
                        }
                        else
                        {
                            strQuery.Append(" AND VISITID='" + pstrVisitID + "' AND FIELDID='" + pstrFieldID + "' AND MRROWID='" + pstrRowID + "'");
                        }
                    }
                    else if (pstrFromPage == "ROW")
                    {
                        strQuery.Append(" AND VISITID='" + pstrVisitID + "' AND MRROWID='" + pstrRowID + "'");
                    }
                    else
                    {
                        strQuery.Append(" AND VISITID='" + pstrVisitID + "'");
                    }
                }
                strQuery.Append(" AND SECTIONID IN (" + pstrSectionIDs + ")");
                intjobcount = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (intjobcount > 0)
                {

                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM TBLJOBLIST WHERE JOBID IN (SELECT JOBID FROM TERMVALUE WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
                if (pstrFromPage != "SUBJECT")
                {
                    if (pstrFromPage == "FIELD")
                    {
                        if (Convert.ToInt32(pstrRowID) == 0)
                        {
                            strQuery.Append(" AND VISITID='" + pstrVisitID + "' AND FIELDID='" + pstrFieldID + "'");
                        }
                        else
                        {
                            strQuery.Append(" AND VISITID='" + pstrVisitID + "' AND FIELDID='" + pstrFieldID + "' AND MRROWID='" + pstrRowID + "'");
                        }
                    }
                    else if (pstrFromPage == "ROW")
                    {
                        strQuery.Append(" AND VISITID='" + pstrVisitID + "' AND MRROWID='" + pstrRowID + "'");
                    }
                    else
                    {
                        strQuery.Append(" AND VISITID='" + pstrVisitID + "'");
                    }
                }
                strQuery.Append(" AND SECTIONID IN (" + pstrSectionIDs + ")) AND JOBSTATUS='COMPLETED'");
                intStatusCount = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery.ToString()));

                if (lblnSubjectorVisitHasCoding)
                {
                    if ((intHasCoding == 0 && intStatusCount == 0) || (intHasCoding > 0 && intStatusCount > 0))
                    {
                        strJobStatusCompleted = "YES";
                    }
                    else
                    {
                        strJobStatusCompleted = "NO";
                    }
                }
                else
                {
                    strJobStatusCompleted = "YES";
                }
                }
                else
                {
                    strJobStatusCompleted = "YES";
                }
            }
            catch (Exception ExCheckCodingStatus)
            {
                AccLogHandler.LogException(strTrialName, ExCheckCodingStatus);
            }
            finally
            {
                if (dtblCodedTerms != null)
                    dtblCodedTerms.Dispose();
                if (dtblSections != null)
                    dtblSections.Dispose();
                objDBHelper = null;
            }
        }

      }
}
