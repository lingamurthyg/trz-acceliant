/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : Export.cs
Type : Forum Interface 
Description : This class is used to process export related queries
Author : GOWRISHANKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 14-Aug-2013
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
using Acceliant.EventHandler;
using System.Net;
using System.Xml;
using System.Collections;
using Acceliant.GlobalizationHandler;
namespace Acceliant.CoreLibrary
{
    public class Export
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GetAllSections
Description : To List all the sections
Author : GOWRISHANKAR S
Arguments : pstrTrialName, pblnIncludeHeader
Returns : DataTable
--------------------------------------------------------------------------------------------------------------------------------
*/
        public DataTable GetAllSections(string pstrTrialName, bool pblnIncludeHeader)
        {
            string lstrSelect = string.Empty;
            DBHelper objDBHelper = null;
            DataTable ldtlAllSections = new DataTable();
            string lstrVersionID = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                lstrVersionID = Convert.ToString(objDBHelper.ExecuteScalar("SELECT VERSIONID FROM DEPLOYEDFORMDTLS"));
                if (lstrVersionID != string.Empty)
                {
                    lstrSelect = "SELECT SECTIONID, SECTIONNAME, SECTIONLABEL FROM ALLSECTIONLIST ";
                    if (!pblnIncludeHeader)
                        lstrSelect = lstrSelect + "WHERE SECTIONID <> 0 AND VERSIONID = " + lstrVersionID;
                    ldtlAllSections = objDBHelper.FillDataTable(lstrSelect);
                }
            }
            catch (Exception ExGetAllSections)
            {
                throw ExGetAllSections;
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return ldtlAllSections;
        }


        public string GetSectionNames(string pstrTrialName, string pstrSectionIDs)
        {
            string lstrSectionNames = string.Empty;
            DataTable dtblSections = null;
            int lintSectionLoop = 0;
            DataRow[] drowSection = null;
            string[] lstrarrSections = pstrSectionIDs.Split(',');
            try
            {
                dtblSections = GetAllSections(pstrTrialName, false);
                for (lintSectionLoop = 0; lintSectionLoop < lstrarrSections.Length; lintSectionLoop++)
                {
                    if (lstrarrSections[lintSectionLoop].ToString() == "-100")
                    {
                        lstrSectionNames = lstrSectionNames + "Codelists,";
                    }
                    else if (lstrarrSections[lintSectionLoop].ToString() == "-200")
                    {
                        lstrSectionNames = lstrSectionNames + "Subjectlists,";
                    }
                    else
                    {
                        drowSection = dtblSections.Select("SECTIONID = " + lstrarrSections[lintSectionLoop].ToString());
                        if (drowSection.Length > 0)
                        {
                            lstrSectionNames = lstrSectionNames + drowSection[0]["SECTIONNAME"].ToString() + ",";
                        }
                    }
                }
                lstrSectionNames = lstrSectionNames.TrimEnd(',');
            }
            catch (Exception GetSectionNames)
            {
                AccLogHandler.LogMessage(pstrTrialName, GetSectionNames.ToString());
            }
            finally
            {
            }
            return lstrSectionNames;

        }

        #region GetAllVisits
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllVisits
        Description : To List all the Visits
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName, pblnIncludeHeader
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetAllVisits(string pstrTrialName, bool pblnIncludeHeader)
        {
            string lstrSelect = string.Empty;
            DBHelper objDBHelper = null;
            DataTable ldtlAllVisits = new DataTable();
            string lstrVersionID = string.Empty;
            DataTable lstrSectionIds = new DataTable();
            DataRow drVis;
            DataTable dtblResources = null;
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string[] strarrResourceId = new string[2];

            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                lstrVersionID = Convert.ToString(objDBHelper.ExecuteScalar("SELECT VERSIONID FROM DEPLOYEDFORMDTLS"));
                if (lstrVersionID != string.Empty)
                {
                    lstrSelect = "SELECT VISITID, VISITNAME, VISITORDER FROM ALLVISITLIST ";
                    if (!pblnIncludeHeader)
                        lstrSelect = lstrSelect + "WHERE VISITTYPE IN (0,1,3) AND VISITID <> 99 AND  VERSIONID = " + lstrVersionID;
                    ldtlAllVisits = objDBHelper.FillDataTable(lstrSelect);

                    if (ldtlAllVisits.Rows.Count > 0)
                    {
                        strarrResourceId[0] = "RES_LBL_UNSCHEDULEDVISITS";
                        strarrResourceId[1] = "RES_LBL_FOLLOWUPVISITS";
                        dtblResources = objGlobalization.GetMultipleResourceLabels("ENGLISH", strarrResourceId);
                        drVis = ldtlAllVisits.NewRow();
                        drVis["VISITID"] = "6000";
                        drVis["VISITNAME"] = Convert.ToString(dtblResources.Rows[0]["RESOURCEVALUE"]);                     
                        ldtlAllVisits.Rows.Add(drVis);
                        ldtlAllVisits.AcceptChanges();
                        drVis = ldtlAllVisits.NewRow();
                        drVis["VISITID"] = "8000";
                        drVis["VISITNAME"] = Convert.ToString(dtblResources.Rows[1]["RESOURCEVALUE"]);                      
                        ldtlAllVisits.Rows.Add(drVis);
                        ldtlAllVisits.AcceptChanges();

                        ldtlAllVisits.Columns.Add("SectionIDs", typeof(string));

                        for (var i = 0; i < ldtlAllVisits.Rows.Count; i++)
                        {
                            lstrSelect = "";
                            lstrSelect = "SELECT DISTINCT SECTIONID FROM ALLVISITSECTIONSLIST WHERE VISITID =" + ldtlAllVisits.Rows[i]["VISITID"] + " AND VERSIONID =" + lstrVersionID;
                            lstrSectionIds = objDBHelper.FillDataTable(lstrSelect);

                            string lstrColSectionIs = string.Empty;

                            if (lstrSectionIds.Rows.Count > 0)
                            {
                                for (var j = 0; j < lstrSectionIds.Rows.Count; j++)
                                {
                                    lstrColSectionIs = lstrColSectionIs + lstrSectionIds.Rows[j]["SECTIONID"] + ",";
                                }
                                ldtlAllVisits.Rows[i]["SectionIDs"] = lstrColSectionIs.Remove(lstrColSectionIs.Length - 1);
                            }
                            else
                            {
                                ldtlAllVisits.Rows[i]["SectionIDs"] = lstrColSectionIs;
                            }
                        }
                    }
                }
            }
            catch (Exception ExGetAllVisits)
            {
                throw ExGetAllVisits;
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return ldtlAllVisits;
        }

        #endregion

        #region GetVisitNames
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetVisitNames
        Description : To List all the Visits Names
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName, pstrVisitIDs
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetVisitNames(string pstrTrialName, string pstrVisitIDs)
        {
            string lstrVisitNames = string.Empty;
            DataTable dtblVisits = null;
            int lintVisitLoop = 0;
            DataRow[] drowVisit = null;
            string[] lstrarrVisits = pstrVisitIDs.Split(',');
            try
            {
                dtblVisits = GetAllVisits(pstrTrialName, false);
                for (lintVisitLoop = 0; lintVisitLoop < lstrarrVisits.Length; lintVisitLoop++)
                {
                    if (lstrarrVisits[lintVisitLoop].ToString() == "6000")
                    {
                        drowVisit = null;
                        drowVisit = dtblVisits.Select("VISITID = " + lstrarrVisits[lintVisitLoop].ToString());
                        lstrVisitNames = lstrVisitNames + drowVisit[0]["VISITNAME"].ToString() + ",";
                    }
                    else if (lstrarrVisits[lintVisitLoop].ToString() == "8000")
                    {
                        drowVisit = null;
                        drowVisit = dtblVisits.Select("VISITID = " + lstrarrVisits[lintVisitLoop].ToString());
                        lstrVisitNames = lstrVisitNames + drowVisit[0]["VISITNAME"].ToString() + ",";
                    }
                    else
                    {
                        if (Convert.ToString(lstrarrVisits[lintVisitLoop]) != string.Empty)
                        {
                            drowVisit = null;
                            drowVisit = dtblVisits.Select("VISITID = " + lstrarrVisits[lintVisitLoop].ToString());
                            if (drowVisit.Length > 0)
                            {
                                lstrVisitNames = lstrVisitNames + drowVisit[0]["VISITNAME"].ToString() + ",";
                            }
                        }
                    }
                }
                lstrVisitNames = lstrVisitNames.TrimEnd(',');
            }
            catch (Exception ExGetVisitNames)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExGetVisitNames.ToString());
            }
            finally
            {
            }
            return lstrVisitNames;
        }

        #endregion

        public bool ExportData(string pstrTrialName, string pstrLoginID, Hashtable htblJobDetail)
        {
            string lstrExportDetails = string.Empty;
            EventNotifier objEventNotifier = null;
            string lstrSectionNames = string.Empty;
            string lstrVisitNames = string.Empty;
            bool lblnReturn = false;
            try
            {
                lstrSectionNames = GetSectionNames(pstrTrialName, Convert.ToString(htblJobDetail["SectionIDs"]));
                lstrVisitNames = GetVisitNames(pstrTrialName, Convert.ToString(htblJobDetail["VisitIDs"]));
                lstrExportDetails = "1800;EXPORT;" + pstrLoginID + ";" + pstrTrialName + ";" + Convert.ToString(htblJobDetail["SectionIDs"]) + ";" + lstrSectionNames + ";";
                lstrExportDetails = lstrExportDetails + Convert.ToString(htblJobDetail["FormatType"]).ToString() + ";" + Convert.ToString(htblJobDetail["SiteIDs"]) + ";" + Convert.ToString(htblJobDetail["SubjectIDs"]) + ";";
                lstrExportDetails = lstrExportDetails + Convert.ToString(htblJobDetail["FileType"]) + ";" + Convert.ToString(htblJobDetail["ExportType"]) + ";" + Convert.ToString(htblJobDetail["CompressFile"]) + ";" + Convert.ToString(htblJobDetail["CodeListType"]) + ";" + Convert.ToString(htblJobDetail["VisitIDs"]) + ";" + lstrVisitNames;
                objEventNotifier = new EventNotifier();
                lblnReturn = objEventNotifier.PostMessage(pstrTrialName, QueueName.ExportQueue, lstrExportDetails);
            }
            catch (Exception ExExportData)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExExportData.ToString());
            }
            finally
            {
                if (objEventNotifier != null)
                    objEventNotifier = null;
            }
            return lblnReturn;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllSections
        Description : To List all the sections
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintJobID
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetJobSiteSubjects(string pstrTrialName, int pintJobID, int pintExportBy)
        {
            string lstrSelect = string.Empty;
            DBHelper objDBHelper = null;
            string lstrSiteSubjectIDs = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                //if (Configuration.DefaultConnection.ToUpper() == strOracle)
                //    lstrSelect = "SELECT XMLAGG(XMLELEMENT(e,SITEORSUBJECTID || ',')).EXTRACT('//text()').GetClobVal() SITEORSUBJECTID FROM EXPORTSCHJOBDETAILS WHERE JOBID = " + pintJobID.ToString() + " ";
                //else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                //    lstrSelect = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEORSUBJECTID] AS varchar)  FROM EXPORTSCHJOBDETAILS T WHERE JOBID = " + pintJobID.ToString() + " FOR XML PATH('')),2,200000) AS SingleCol";

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    if (pintExportBy == 0)
                        lstrSelect = "SELECT XMLAGG(XMLELEMENT(e,SITE.SITEIDENTIFIER || ',')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM SITE INNER JOIN EXPORTSCHJOBDETAILS ON SITE.SITEID = EXPORTSCHJOBDETAILS.SITEORSUBJECTID  WHERE JOBID = " + pintJobID.ToString() + " ";
                    else
                        lstrSelect = "SELECT XMLAGG(XMLELEMENT(e,CASE (NVL(CRFDATA.SUBJECTID,'0')) WHEN '0' THEN CRFDATA.SCREENINGID ELSE CRFDATA.SUBJECTID END || ',')).EXTRACT('//text()').GetClobVal() SUBJECTID FROM CRFDATA INNER JOIN EXPORTSCHJOBDETAILS ON CRFDATA.CRFOBJECTID = EXPORTSCHJOBDETAILS.SITEORSUBJECTID  WHERE JOBID = " + pintJobID.ToString() + " ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    if (pintExportBy == 0)
                        lstrSelect = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEIDENTIFIER] AS varchar) FROM SITE T LEFT OUTER JOIN EXPORTSCHJOBDETAILS ON EXPORTSCHJOBDETAILS.SITEORSUBJECTID = T.SITEID WHERE JOBID = " + pintJobID.ToString() + " FOR XML PATH('')),2,200000) AS SingleCol";
                    else
                        lstrSelect = "SELECT SUBSTRING((SELECT ',' + CASE ISNULL(T.[SUBJECTID],'0') WHEN '0' THEN CAST(T.[SCREENINGID] AS varchar) ELSE CAST(T.[SUBJECTID] AS varchar) END FROM CRFDATA T LEFT OUTER JOIN EXPORTSCHJOBDETAILS ON EXPORTSCHJOBDETAILS.SITEORSUBJECTID = T.CRFOBJECTID WHERE JOBID = " + pintJobID.ToString() + " FOR XML PATH('')),2,200000) AS SingleCol";
                }
                lstrSiteSubjectIDs = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelect));
                lstrSiteSubjectIDs = lstrSiteSubjectIDs.Trim().TrimEnd(',');
            }
            catch (Exception ExGetAllSections)
            {
                throw ExGetAllSections;
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return lstrSiteSubjectIDs;
        }

        public string GetJobSiteSubjects(string pstrTrialName, int pintJobID, int pintExportBy, DBHelper pobjDBHelper)
        {
            string lstrSelect = string.Empty;
            string lstrSiteSubjectIDs = string.Empty;
            bool lblnLocalDBHelper = false;
            if (pobjDBHelper == null)
            {
                pobjDBHelper = new DBHelper(pstrTrialName);
                lblnLocalDBHelper = true;
            }
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    if (pintExportBy == 0)
                        lstrSelect = "SELECT XMLAGG(XMLELEMENT(e,SITE.SITEIDENTIFIER || ',')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM SITE INNER JOIN EXPORTSCHJOBDETAILS ON SITE.SITEID = EXPORTSCHJOBDETAILS.SITEORSUBJECTID  WHERE JOBID = " + pintJobID.ToString() + " ";
                    else
                        lstrSelect = "SELECT XMLAGG(XMLELEMENT(e,CASE (NVL(CRFDATA.SUBJECTID,'0')) WHEN '0' THEN CRFDATA.SCREENINGID ELSE CRFDATA.SUBJECTID END || ',')).EXTRACT('//text()').GetClobVal() SUBJECTID FROM CRFDATA INNER JOIN EXPORTSCHJOBDETAILS ON CRFDATA.CRFOBJECTID = EXPORTSCHJOBDETAILS.SITEORSUBJECTID  WHERE JOBID = " + pintJobID.ToString() + " ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    if (pintExportBy == 0)
                        lstrSelect = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEIDENTIFIER] AS varchar) FROM SITE T LEFT OUTER JOIN EXPORTSCHJOBDETAILS ON EXPORTSCHJOBDETAILS.SITEORSUBJECTID = T.SITEID WHERE JOBID = " + pintJobID.ToString() + " FOR XML PATH('')),2,200000) AS SingleCol";
                    else
                        lstrSelect = "SELECT SUBSTRING((SELECT ',' + CASE ISNULL(T.[SUBJECTID],'0') WHEN '0' THEN CAST(T.[SCREENINGID] AS varchar) ELSE CAST(T.[SUBJECTID] AS varchar) END FROM CRFDATA T LEFT OUTER JOIN EXPORTSCHJOBDETAILS ON EXPORTSCHJOBDETAILS.SITEORSUBJECTID = T.CRFOBJECTID WHERE JOBID = " + pintJobID.ToString() + " FOR XML PATH('')),2,200000) AS SingleCol";
                }
                lstrSiteSubjectIDs = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelect));
                lstrSiteSubjectIDs = lstrSiteSubjectIDs.Trim().TrimEnd(',');
            }
            catch (Exception ExGetAllSections)
            {
                throw ExGetAllSections;
            }
            finally
            {
                if (lblnLocalDBHelper)
                {
                    if (pobjDBHelper != null)
                        pobjDBHelper = null;
                }
            }
            return lstrSiteSubjectIDs;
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
            StringBuilder lstrSelectQuery = null;
            string[] strTrials = pstrTrialNames.Split(',');
            string strTrialName = string.Empty;
            DBHelper objDBHelper;
            DataTable dtblCoding;
            string tzDiff = string.Empty;
            string[] HourMins;
            const int NO_OF_MINUTES_TO_ADD = 4;
            DateTime CurrentDateTime = System.DateTime.UtcNow;
            string lstrJobID = string.Empty;
            string lstrFrequencyType = string.Empty;
            string lstrFrequencyDate = string.Empty;
            string lstrFrequency = string.Empty;
            string lstrstartDate = string.Empty;
            string lstrstartTime = string.Empty;
            string lstrLoginID = string.Empty;
            string lstrFormatType = string.Empty;
            string lstrCodelistType = string.Empty;
            string lstrExportType = string.Empty;
            string lstrFileType = string.Empty;
            string lstrCompress = string.Empty;
            string lstrExportBy = string.Empty;
            string lstrSelectedSections = string.Empty;
            string lstrSelectedVisits = string.Empty;
            int CurrentHour = 0;
            int CurrentMins = 0;
            int SchHour = 0;
            int SchMins = 0;
            DateTime CurrentDate;
            string lstrSiteID = string.Empty;
            string lstrSubjectID = string.Empty;
            string lstrTimeZone = string.Empty;
            string lstrSiteSubjectIDs = string.Empty;
            string lstrSelectedSiteIDs = string.Empty;
            string lstrSelectedSubjectIDs = string.Empty;
            Hashtable htblJobDetail = null;
            try
            {
                lstrSelectQuery = new StringBuilder();
                for (int i = 0; i < strTrials.Length; i++)
                {
                    strTrialName = strTrials[i].ToString().Trim();
                    lstrSelectQuery.Length = 0;
                    lstrSelectQuery.Append("SELECT JOBID, JOBNAME, JOBDESCRIPTION, STATUS, FREQUENCYTYPE, FREQUENCY, FREQUENCYDATE, EXPORTSCHJOBS.LOGINID, ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery.Append("TO_CHAR(FREQUENCYDATE, 'MM/DD/YYYY') AS STARTDATE, ");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery.Append("CONVERT(varchar,FREQUENCYDATE,101) AS STARTDATE, ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery.Append("TO_CHAR(FREQUENCYDATE, 'hh24:mi') AS STARTTIME, ");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery.Append("CONVERT(varchar(5),FREQUENCYDATE,108) AS STARTTIME, ");
                    lstrSelectQuery.Append("FORMATTYPE, CODELISTTYPE, EXPORTTYPE, FILETYPE, COMPRESSFILE, EXPORTBY, SELECTEDSECTIONS,SELECTEDVISITS, CTUSER.TIMEZONE FROM EXPORTSCHJOBS ");
                    lstrSelectQuery.Append("INNER JOIN CTUSER ON CTUSER.LOGINID = EXPORTSCHJOBS.LOGINID ");
                    lstrSelectQuery.Append("WHERE STATUS = 1 ");

                    objDBHelper = new DBHelper(strTrialName);
                    dtblCoding = new DataTable();
                    dtblCoding = objDBHelper.FillDataTable(lstrSelectQuery.ToString());
                    for (int j = 0; j < dtblCoding.Rows.Count; j++)
                    {
                        lstrJobID = Convert.ToString(dtblCoding.Rows[j]["JOBID"]);
                        lstrFrequencyType = Convert.ToString(dtblCoding.Rows[j]["FREQUENCYTYPE"]);
                        lstrFrequency = Convert.ToString(dtblCoding.Rows[j]["FREQUENCY"]);
                        lstrFrequencyDate = Convert.ToString(dtblCoding.Rows[j]["FREQUENCYDATE"]);
                        lstrstartDate = string.Format("{0:MM/dd/yyyy}", Convert.ToString(dtblCoding.Rows[j]["STARTDATE"]));
                        lstrstartTime = Convert.ToString(dtblCoding.Rows[j]["STARTDATE"]);
                        lstrLoginID = Convert.ToString(dtblCoding.Rows[j]["LOGINID"]);
                        lstrFormatType = Convert.ToString(dtblCoding.Rows[j]["FORMATTYPE"]);
                        lstrCodelistType = Convert.ToString(dtblCoding.Rows[j]["CODELISTTYPE"]);
                        lstrExportType = Convert.ToString(dtblCoding.Rows[j]["EXPORTTYPE"]);
                        lstrFileType = Convert.ToString(dtblCoding.Rows[j]["FILETYPE"]);
                        lstrCompress = Convert.ToString(dtblCoding.Rows[j]["COMPRESSFILE"]);
                        lstrExportBy = Convert.ToString(dtblCoding.Rows[j]["EXPORTBY"]);
                        lstrSelectedSections = Convert.ToString(dtblCoding.Rows[j]["SELECTEDSECTIONS"]);
                        lstrSelectedVisits = Convert.ToString(dtblCoding.Rows[j]["SELECTEDVISITS"]);
                        lstrTimeZone = Convert.ToString(dtblCoding.Rows[j]["TIMEZONE"]);
                        lstrSiteSubjectIDs = GetJobSiteSubjects(strTrialName, Convert.ToInt32(lstrJobID), Convert.ToInt32(dtblCoding.Rows[j]["EXPORTBY"]), objDBHelper);
                        lstrSelectedSubjectIDs = "N/A";
                        lstrSelectedSiteIDs = "N/A";
                        if (lstrExportBy == "0")
                        {
                            lstrSelectedSubjectIDs = "N/A";
                            if (lstrSiteSubjectIDs != string.Empty)
                                lstrSelectedSiteIDs = lstrSiteSubjectIDs;
                        }
                        else
                        {
                            lstrSelectedSiteIDs = "N/A";
                            if (lstrSiteSubjectIDs != string.Empty)
                                lstrSelectedSubjectIDs = lstrSiteSubjectIDs;

                        }
                        htblJobDetail = new Hashtable();
                        htblJobDetail.Add("SectionIDs", lstrSelectedSections);
                        htblJobDetail.Add("FormatType", lstrFormatType);
                        htblJobDetail.Add("SiteIDs", lstrSelectedSiteIDs);
                        htblJobDetail.Add("SubjectIDs", lstrSelectedSubjectIDs);
                        htblJobDetail.Add("FileType", lstrFileType);
                        htblJobDetail.Add("ExportType", lstrExportType);
                        htblJobDetail.Add("CompressFile", lstrCompress);
                        htblJobDetail.Add("CodeListType", lstrCodelistType);
                        htblJobDetail.Add("VisitIDs", lstrSelectedVisits);

                        tzDiff = TimeZoneUtility.GetUserTimeZone(lstrTimeZone);
                        HourMins = tzDiff.Split('.');
                        CurrentHour = CurrentDateTime.Hour;
                        CurrentMins = CurrentDateTime.Minute;
                        CurrentDate = CurrentDateTime.Date;

                        SchHour = Convert.ToInt32(Convert.ToDateTime(lstrFrequencyDate).Hour);
                        SchMins = Convert.ToInt32(Convert.ToDateTime(lstrFrequencyDate).Minute);

                        if ((CurrentMins + NO_OF_MINUTES_TO_ADD) >= 60)
                        {
                            if (CurrentHour == 23)
                                CurrentHour = 0;
                            else
                                CurrentHour = CurrentHour + 1;
                            CurrentMins = 0;
                        }
                        if (lstrFrequencyType == "D")
                        {
                            if (Convert.ToDateTime(lstrstartDate).Date <= CurrentDate)
                            {
                                if (SchHour == CurrentHour && (SchMins >= CurrentMins && SchMins <= CurrentMins + NO_OF_MINUTES_TO_ADD))
                                {
                                    ExportData(strTrialName, lstrLoginID, htblJobDetail);
                                }
                            }
                        }  // End of Daily schedule check
                        else if (lstrFrequencyType == "W")
                        {
                            string[] Weekly = lstrFrequency.Split(',');
                            if (Weekly.Length > 0)
                            {
                                if (Convert.ToDateTime(lstrstartDate).Date <= CurrentDate)
                                {
                                    for (int loop = 0; loop < Weekly.Length; loop++)
                                    {
                                        if (Convert.ToString(Weekly[loop]) != string.Empty)
                                        {
                                            if (Convert.ToInt32(Weekly[loop]) == Convert.ToInt32(CurrentDate.DayOfWeek))
                                            {
                                                if (SchHour == CurrentHour && (SchMins >= CurrentMins && SchMins <= (CurrentMins + NO_OF_MINUTES_TO_ADD)))
                                                {
                                                    ExportData(strTrialName, lstrLoginID, htblJobDetail);
                                                }  // End of Date Time Check                                                
                                            }  // End of Week Day Check
                                        }  // End empty string check
                                    }  // End of for loop
                                }  // End of Date check
                            }  // End of weekly length check
                        }  // End of Weekly schedule check
                        else if (lstrFrequencyType == "M")
                        {
                            //Following code modified to get current date alone
                            if (Convert.ToDateTime(lstrstartDate).Date <= CurrentDate)
                            {
                                if (Convert.ToInt32(CurrentDate.Day) == Convert.ToInt32(lstrFrequency))
                                {
                                    if (SchHour == CurrentHour && (SchMins >= CurrentMins && SchMins <= CurrentMins + NO_OF_MINUTES_TO_ADD))
                                    {
                                        ExportData(strTrialName, lstrLoginID, htblJobDetail);
                                    }  // End of Date Time Check
                                }  // Day of Month Check
                            }  // Current Date should be >= FreqDate
                        }
                    }
                }
            }
            catch (Exception ExProcessCodingJobs)
            {
                AccLogHandler.LogMessage(strTrialName, ExProcessCodingJobs.ToString());
            }
            finally
            {
                objDBHelper = null;
            }
        }


        # region VerifySelectedSiteSubjects

        /*--------------------------------------------------------------------------------------------------------------------------------
            Function Name : VerifySelectedSiteSubjects
            Description : Method used to verify the Selected Site and Subject
            Author : MOHAMMED KABIR REBAI S
            Arguments : pstrTrialName, pblnSite, pstrSiteSubjects
            Returns : bool
        --------------------------------------------------------------------------------------------------------------------- */

        public bool VerifySelectedSiteSubjects(string pstrTrialName, bool pblnSite, string pstrSiteSubjectIDs)
        {
            string lstrSelect = string.Empty;
            bool lblnReturn = false;
            DBHelper objDBHelper = null;
            int lintCount = 0;
            string lstrSiteSubjectIDs = string.Empty;
            try
            {
                string[] lstrarrSiteSubjectIDs = pstrSiteSubjectIDs.Split(',');
                for (int lintLoop = 0; lintLoop < lstrarrSiteSubjectIDs.Length; lintLoop++)
                {
                    lstrSiteSubjectIDs = lstrSiteSubjectIDs + "'" + lstrarrSiteSubjectIDs[lintLoop].ToString().Trim() + "',";
                }
                lstrSiteSubjectIDs = lstrSiteSubjectIDs.TrimEnd(',');
                objDBHelper = new DBHelper(pstrTrialName);
                if (pblnSite)
                    lstrSelect = "SELECT COUNT(*) FROM SITE WHERE SITEIDENTIFIER IN (" + lstrSiteSubjectIDs + ")";
                else
                    lstrSelect = "SELECT COUNT(*) FROM CRFDATA WHERE SUBJECTID IN (" + lstrSiteSubjectIDs + ") OR SCREENINGID IN (" + lstrSiteSubjectIDs + ")";
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSelect));
                if (lintCount == lstrarrSiteSubjectIDs.Length)
                    lblnReturn = true;
            }
            catch (Exception ExGetAllSections)
            {
                throw ExGetAllSections;
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return lblnReturn;
        }

        # endregion


        # region ScheduleExport

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ScheduleExport
        Description : This Method is used to store the export schedule in Database
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName, pstrLoginID, htblJobDetail, pstrTzdiff
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool ScheduleExport(string pstrTrialName, string pstrLoginID, Hashtable htblJobDetail, string pstrTzdiff)
        {
            DBHelper objDBHelper = null;
            int lintJobID = 0;
            int lintLoop = 0;
            StringBuilder lstrDBQuery = null;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string[] lstrSiteSubjectID = Convert.ToString(htblJobDetail["SITEORSUBJECTID"]).Split(',');
            IDbConnection dconExport = null;
            IDbTransaction dtrExport = null;
            bool lblnReturn = false;
            string lstrSubQuery = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                lstrDBQuery = new StringBuilder();
                lintJobID = Convert.ToInt32(htblJobDetail["JOBID"]);
                dconExport = objDBHelper.GetConnObject();
                dtrExport = dconExport.BeginTransaction();
                if (lintJobID == 0)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrDBQuery.Append("SELECT EXPORTJOBIDSEQ.NEXTVAL FROM DUAL");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrDBQuery.Append("SELECT NEXT VALUE FOR EXPORTJOBIDSEQ");
                    lintJobID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrDBQuery.ToString()));
                    lstrDBQuery.Length = 0;
                    lstrDBQuery.Append("INSERT INTO EXPORTSCHJOBS(JOBID,JOBNAME,JOBDESCRIPTION,STATUS,FREQUENCYTYPE,FREQUENCYDATE,");
                    lstrDBQuery.Append("FREQUENCY,LOGINID,DATEOFCREATION,LASTUPDATEDON,FORMATTYPE,CODELISTTYPE,");
                    lstrDBQuery.Append("EXPORTTYPE,FILETYPE,COMPRESSFILE,EXPORTBY,SELECTEDSECTIONS,SELECTEDVISITS)");
                    lstrDBQuery.Append(" VALUES (");
                    lstrDBQuery.Append("'" + lintJobID.ToString() + "',");
                    lstrDBQuery.Append("'" + Convert.ToString(htblJobDetail["JOBNAME"]) + "',");
                    lstrDBQuery.Append("'" + Convert.ToString(htblJobDetail["JOBDESCRIPTION"]) + "',");
                    lstrDBQuery.Append("'" + Convert.ToString(htblJobDetail["STATUS"]) + "',");
                    lstrDBQuery.Append("'" + Convert.ToString(htblJobDetail["FREQUENCYTYPE"]) + "',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrDBQuery.Append("TO_DATE('" + Convert.ToString(htblJobDetail["FREQUENCYDATE"]) + "','MM-DD-YYYY HH24:MI:SS'),");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrDBQuery.Append("CONVERT(DATETIME,'" + Convert.ToString(htblJobDetail["FREQUENCYDATE"]) + "',110), ");
                    lstrDBQuery.Append("'" + Convert.ToString(htblJobDetail["FREQUENCY"]) + "',");
                    lstrDBQuery.Append("'" + pstrLoginID + "',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrDBQuery.Append("TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrDBQuery.Append("CONVERT(DATETIME,'" + lstrUTCDateTime + "',110), ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrDBQuery.Append("TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrDBQuery.Append("CONVERT(DATETIME,'" + lstrUTCDateTime + "',110), ");
                    lstrDBQuery.Append("'" + Convert.ToString(htblJobDetail["FORMATTYPE"]) + "',");
                    lstrDBQuery.Append("'" + Convert.ToString(htblJobDetail["CODELISTTYPE"]) + "',");
                    lstrDBQuery.Append("'" + Convert.ToString(htblJobDetail["EXPORTTYPE"]) + "',");
                    lstrDBQuery.Append("'" + Convert.ToString(htblJobDetail["FILETYPE"]) + "',");
                    lstrDBQuery.Append("'" + Convert.ToString(htblJobDetail["COMPRESSFILE"]) + "',");
                    lstrDBQuery.Append("'" + Convert.ToString(htblJobDetail["EXPORTBY"]) + "',");
                    lstrDBQuery.Append("'" + Convert.ToString(htblJobDetail["SELECTEDSECTIONS"]) + "' ,");
                    lstrDBQuery.Append("'" + Convert.ToString(htblJobDetail["SELECTEDVISITS"]) + "' ");
                    lstrDBQuery.Append(" )");
                    objDBHelper.ExecuteNonQuery(lstrDBQuery.ToString(), dtrExport);
                    if (lstrSiteSubjectID.Length > 0)
                    {
                        for (lintLoop = 0; lintLoop < lstrSiteSubjectID.Length; lintLoop++)
                        {
                            if (lstrSiteSubjectID[lintLoop].ToString() != string.Empty)
                            {
                                if (Convert.ToString(htblJobDetail["EXPORTBY"]) == "0")
                                {
                                    lstrSubQuery = "(SELECT SITEID FROM SITE WHERE SITEIDENTIFIER = '" + lstrSiteSubjectID[lintLoop].ToString().Trim() + "')";
                                }
                                else
                                {
                                    lstrSubQuery = "(SELECT CRFOBJECTID FROM CRFDATA WHERE SUBJECTID = '" + lstrSiteSubjectID[lintLoop].ToString().Trim() + "' OR SCREENINGID = '" + lstrSiteSubjectID[lintLoop].ToString().Trim() + "')";
                                }
                                lstrDBQuery.Length = 0;
                                lstrDBQuery.Append("INSERT INTO EXPORTSCHJOBDETAILS(JOBID,SITEORSUBJECTID)");
                                lstrDBQuery.Append(" VALUES (");
                                lstrDBQuery.Append("'" + lintJobID.ToString() + "',");
                                //lstrDBQuery.Append("'" + lstrSiteSubjectID[lintLoop].ToString() + "' ");
                                lstrDBQuery.Append(lstrSubQuery);
                                lstrDBQuery.Append(" )");
                                objDBHelper.ExecuteNonQuery(lstrDBQuery.ToString(), dtrExport);
                            }
                        }
                    }
                }
                else
                {
                    //Update
                    lstrDBQuery.Length = 0;
                    lstrDBQuery.Append("UPDATE EXPORTSCHJOBS SET ");
                    lstrDBQuery.Append("JOBNAME = '" + Convert.ToString(htblJobDetail["JOBNAME"]) + "',");
                    lstrDBQuery.Append("JOBDESCRIPTION = '" + Convert.ToString(htblJobDetail["JOBDESCRIPTION"]) + "',");
                    lstrDBQuery.Append("STATUS = '" + Convert.ToString(htblJobDetail["STATUS"]) + "',");
                    lstrDBQuery.Append("FREQUENCYTYPE = '" + Convert.ToString(htblJobDetail["FREQUENCYTYPE"]) + "',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrDBQuery.Append("FREQUENCYDATE = TO_DATE('" + Convert.ToString(htblJobDetail["FREQUENCYDATE"]) + "','MM-DD-YYYY HH24:MI:SS'),");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrDBQuery.Append("FREQUENCYDATE = CONVERT(DATETIME,'" + Convert.ToString(htblJobDetail["FREQUENCYDATE"]) + "',110), ");
                    lstrDBQuery.Append("FREQUENCY = '" + Convert.ToString(htblJobDetail["FREQUENCY"]) + "',");
                    lstrDBQuery.Append("LOGINID = '" + pstrLoginID + "',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrDBQuery.Append("LASTUPDATEDON = TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrDBQuery.Append("LASTUPDATEDON = CONVERT(DATETIME,'" + lstrUTCDateTime + "',110), ");
                    lstrDBQuery.Append("FORMATTYPE = '" + Convert.ToString(htblJobDetail["FORMATTYPE"]) + "',");
                    lstrDBQuery.Append("CODELISTTYPE = '" + Convert.ToString(htblJobDetail["CODELISTTYPE"]) + "',");
                    lstrDBQuery.Append("EXPORTTYPE = '" + Convert.ToString(htblJobDetail["EXPORTTYPE"]) + "',");
                    lstrDBQuery.Append("FILETYPE = '" + Convert.ToString(htblJobDetail["FILETYPE"]) + "',");
                    lstrDBQuery.Append("COMPRESSFILE = '" + Convert.ToString(htblJobDetail["COMPRESSFILE"]) + "',");
                    lstrDBQuery.Append("EXPORTBY = '" + Convert.ToString(htblJobDetail["EXPORTBY"]) + "',");
                    lstrDBQuery.Append("SELECTEDSECTIONS = '" + Convert.ToString(htblJobDetail["SELECTEDSECTIONS"]) + "', ");
                    lstrDBQuery.Append("SELECTEDVISITS = '" + Convert.ToString(htblJobDetail["SELECTEDVISITS"]) + "' ");
                    lstrDBQuery.Append("WHERE JOBID = " + lintJobID.ToString());
                    objDBHelper.ExecuteNonQuery(lstrDBQuery.ToString(), dtrExport);
                    lstrDBQuery.Length = 0;
                    lstrDBQuery.Append("DELETE FROM EXPORTSCHJOBDETAILS WHERE JOBID = " + lintJobID.ToString());
                    objDBHelper.ExecuteNonQuery(lstrDBQuery.ToString(), dtrExport);
                    if (lstrSiteSubjectID.Length > 0)
                    {
                        for (lintLoop = 0; lintLoop < lstrSiteSubjectID.Length; lintLoop++)
                        {
                            if (lstrSiteSubjectID[lintLoop].ToString() != string.Empty)
                            {
                                if (Convert.ToString(htblJobDetail["EXPORTBY"]) == "0")
                                {
                                    lstrSubQuery = "(SELECT SITEID FROM SITE WHERE SITEIDENTIFIER = '" + lstrSiteSubjectID[lintLoop].ToString().Trim() + "')";
                                }
                                else
                                {
                                    lstrSubQuery = "(SELECT CRFOBJECTID FROM CRFDATA WHERE SUBJECTID = '" + lstrSiteSubjectID[lintLoop].ToString().Trim() + "' OR SCREENINGID = '" + lstrSiteSubjectID[lintLoop].ToString().Trim() + "')";
                                }
                                lstrDBQuery.Length = 0;
                                lstrDBQuery.Append("INSERT INTO EXPORTSCHJOBDETAILS(JOBID,SITEORSUBJECTID)");
                                lstrDBQuery.Append(" VALUES (");
                                lstrDBQuery.Append("'" + lintJobID.ToString() + "',");
                                //lstrDBQuery.Append("'" + lstrSiteSubjectID[lintLoop].ToString() + "' ");
                                lstrDBQuery.Append(lstrSubQuery);
                                lstrDBQuery.Append(" )");
                                objDBHelper.ExecuteNonQuery(lstrDBQuery.ToString(), dtrExport);
                            }
                        }
                    }
                }
                dtrExport.Commit();
                lblnReturn = true;
            }
            catch (Exception ExScheduleExport)
            {
                dtrExport.Rollback();
                throw ExScheduleExport;
            }
            finally
            {
                if (dconExport != null)
                    dconExport.Dispose();
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }
            return lblnReturn;
        }

        #endregion
        # region BackupTrial

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ProcessBackup
        Description : This Method is used to backup Trial Databae
        Author : Prakash Natarajan
        Arguments : pstrTrialName
        Returns : none
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void ProcessBackup(string pstrTrialNames)
        {
            StringBuilder lstrSelectQuery = null;
            string[] strTrials = pstrTrialNames.Split(',');
            string strTrialName = string.Empty;
            DBHelper objDBHelper;
            DataTable dtblTrials;
            string tzDiff = string.Empty;
            string[] HourMins;
            const int NO_OF_MINUTES_TO_ADD = 4;
            DateTime CurrentDateTime = System.DateTime.UtcNow;
            string lstrJobID = string.Empty;
            string lstrFrequencyType = string.Empty;
            string lstrFrequencyDate = string.Empty;
            string lstrFrequency = string.Empty;
            string lstrstartDate = string.Empty;
            string lstrstartTime = string.Empty;
            string lstrLoginID = string.Empty;
            int CurrentHour = 0;
            int CurrentMins = 0;
            int SchHour = 0;
            int SchMins = 0;
            DateTime CurrentDate;
            string lstrSiteID = string.Empty;
            string lstrSubjectID = string.Empty;
            string lstrTimeZone = string.Empty;
            string lstrSiteSubjectIDs = string.Empty;
            string lstrSelectedSiteIDs = string.Empty;
            string lstrSelectedSubjectIDs = string.Empty;
            string lstrBackupPath = string.Empty;
            string lstrQuery = string.Empty;
            string lstrClientID = string.Empty;
            string lstrJobQuery = string.Empty;
            int lintResult = 0;
            int lintStatus = 0;
            bool lblnReturn = false;
            try
            {
                lstrSelectQuery = new StringBuilder();
                for (int i = 0; i < strTrials.Length; i++)
                {
                    objDBHelper = new DBHelper();
                    dtblTrials = new DataTable();
                    strTrialName = strTrials[i].ToString().Trim();
                    Login objLogin=new Login();
                    lstrClientID = objLogin.GetClientIDByTrialName(strTrialName);
                    lstrSelectQuery.Length = 0;
                    lstrSelectQuery.Append("SELECT DISTINCT JOBID,BACKUPSTATUS, FREQUENCYTYPE, FREQUENCY, FREQUENCYDATE,BACKUPPATH,");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery.Append("TO_CHAR(FREQUENCYDATE, 'MM/DD/YYYY') AS STARTDATE, ");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery.Append("CONVERT(varchar,FREQUENCYDATE,101) AS STARTDATE, ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery.Append("TO_CHAR(FREQUENCYDATE, 'hh24:mi') AS STARTTIME, ");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery.Append("CONVERT(varchar(5),FREQUENCYDATE,108) AS STARTTIME, ");
                    lstrSelectQuery.Append(" CTTRIALBACKUP.LOGINID AS LOGINID, CTUSER.TIMEZONE FROM CTTRIALBACKUP ");
                    lstrSelectQuery.Append(" INNER JOIN CTTRIALS ON CTTRIALBACKUP.TRIALID = CTTRIALS.TRIALID ");
                    lstrSelectQuery.Append(" INNER JOIN CTUSER ON CTUSER.LOGINID=CTTRIALBACKUP.LOGINID ");
                    lstrSelectQuery.Append(" WHERE CTTRIALS.TRIALNAME= '" + strTrialName + "' AND BACKUPSTATUS = 'Active' AND CTUSER.CLIENTID="+lstrClientID+"");

                    dtblTrials = objDBHelper.FillDataTable(lstrSelectQuery.ToString());
                    for (int j = 0; j < dtblTrials.Rows.Count; j++)
                    {
                        lstrJobID = Convert.ToString(dtblTrials.Rows[j]["JOBID"]).Trim();
                        lstrFrequencyType = Convert.ToString(dtblTrials.Rows[j]["FREQUENCYTYPE"]).Trim();
                        lstrFrequency = Convert.ToString(dtblTrials.Rows[j]["FREQUENCY"]);
                        lstrFrequencyDate = Convert.ToString(dtblTrials.Rows[j]["FREQUENCYDATE"]);
                        lstrstartDate = string.Format("{0:MM/dd/yyyy}", Convert.ToString(dtblTrials.Rows[j]["STARTDATE"]));
                        lstrstartTime = Convert.ToString(dtblTrials.Rows[j]["STARTTIME"]);
                        lstrLoginID = Convert.ToString(dtblTrials.Rows[j]["LOGINID"]);
                        lstrTimeZone = Convert.ToString(dtblTrials.Rows[j]["TIMEZONE"]);
                        lstrBackupPath = Convert.ToString(dtblTrials.Rows[j]["BACKUPPATH"]);

                        tzDiff = TimeZoneUtility.GetUserTimeZone(lstrTimeZone);
                        HourMins = tzDiff.Split('.');
                        CurrentHour = CurrentDateTime.Hour;
                        CurrentMins = CurrentDateTime.Minute;
                        CurrentDate = CurrentDateTime.Date;

                        SchHour = Convert.ToInt32(Convert.ToDateTime(lstrstartTime).Hour);
                        SchMins = Convert.ToInt32(Convert.ToDateTime(lstrstartTime).Minute);

                        //get backupjob date                    
                        
                        lstrJobQuery = "SELECT COUNT(*) FROM CTTRIALBACKUPLOG WHERE CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, TIMESTAMP))) = '" + CurrentDate + "' AND JOBID="+lstrJobID+"";                    
                        lintResult = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrJobQuery));
                        //end backupjob date
                      
                        if ((CurrentMins + NO_OF_MINUTES_TO_ADD) >= 60)
                        {
                            if (CurrentHour == 23)
                                CurrentHour = 0;
                            else
                                CurrentHour = CurrentHour + 1;
                            CurrentMins = 0;
                        }
                        if (lstrFrequency == "D")
                        {
                            lstrQuery = "SELECT COUNT(JOBID) FROM CTTRIALBACKUPLOG WHERE JOBID=" + lstrJobID + "";
                            lintStatus = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                            if (lintStatus == 0)
                                lblnReturn = BackupTrial(lstrJobID, strTrialName, lstrBackupPath);
                        }
                        else if (lstrFrequencyType == "0")
                        {
                            if (Convert.ToDateTime(lstrstartDate).Date <= CurrentDate)
                            {
                                if (SchHour == CurrentHour && (SchMins >= CurrentMins && SchMins <= CurrentMins + NO_OF_MINUTES_TO_ADD))
                                {
                                    if (lintResult == 0)
                                        lblnReturn = BackupTrial(lstrJobID, strTrialName, lstrBackupPath);
                                }
                            }
                        }  // End of Daily schedule check
                        else if (lstrFrequencyType == "1")
                        {
                            string[] Weekly = lstrFrequency.Split(',');
                            if (Weekly.Length > 0)
                            {
                                if (Convert.ToDateTime(lstrstartDate).Date <= CurrentDate)
                                {
                                    for (int loop = 0; loop < Weekly.Length; loop++)
                                    {
                                        if (Convert.ToString(Weekly[loop]) != string.Empty)
                                        {
                                            if (Convert.ToInt32(Weekly[loop]) == Convert.ToInt32(CurrentDate.DayOfWeek))
                                            {
                                                if (SchHour == CurrentHour && (SchMins >= CurrentMins && SchMins <= (CurrentMins + NO_OF_MINUTES_TO_ADD)))
                                                {
                                                    if (lintResult == 0)
                                                        BackupTrial(lstrJobID, strTrialName, lstrBackupPath);
                                                }  // End of Date Time Check                                                
                                            }  // End of Week Day Check
                                        }  // End empty string check
                                    }  // End of for loop
                                }  // End of Date check
                            }  // End of weekly length check
                        }  // End of Weekly schedule check
                        else if (lstrFrequencyType == "2")
                        {
                            //Following code modified to get current date alone
                            if (Convert.ToDateTime(lstrstartDate).Date <= CurrentDate)
                            {
                                if (Convert.ToInt32(CurrentDate.Day) == Convert.ToInt32(lstrFrequency))
                                {
                                    if (SchHour == CurrentHour && (SchMins >= CurrentMins && SchMins <= CurrentMins + NO_OF_MINUTES_TO_ADD))
                                    {
                                        if (lintResult == 0)
                                            BackupTrial(lstrJobID, strTrialName, lstrBackupPath);
                                    }  // End of Date Time Check
                                }  // Day of Month Check
                            }  // Current Date should be >= FreqDate
                        }
                    }
                }
            }
            catch (Exception ExProcessCodingJobs)
            {
                AccLogHandler.LogMessage(strTrialName, ExProcessCodingJobs.ToString());
            }
            finally
            {
                objDBHelper = null;
            }
        }

        #endregion
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : BackupTrial
        Description : This Method is used to backup Trial Databae
        Author : Prakash Natarajan
        Arguments : pstrTrialName, pstrBackupPath
        Returns : none
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public bool BackupTrial(string lstrJobID, string pstrTrialName, string pstrBackupPath)
        {

            string strTrialDatabaseName = string.Empty;
            string strLogDatabaseName = string.Empty;
            string strEproDatabaseName = string.Empty;
            string strTrialSQLBackUp = string.Empty;
            string strEproSQLBackUp = string.Empty;
            string strLogSQLBackUp = string.Empty;
            string strTrialBackUpFileName = string.Empty;
            string strLogBackUpFileName = string.Empty;
            string strEproBackUpFileName = string.Empty;
            int lintCount = 0;
            bool lblnReturn = false;
            DBHelper objDBHelper = null;

            string fileUNQ = "_" + DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString() + "_" + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + "_" + DateTime.Now.Second.ToString();
            strTrialDatabaseName = "cttrial_" + pstrTrialName;
            strLogDatabaseName = "ctepro_" + pstrTrialName;
            strEproDatabaseName = "ctlog_" + pstrTrialName;

            strTrialBackUpFileName = strTrialDatabaseName + fileUNQ + "JobId_" + lstrJobID + ".bak";
            strLogBackUpFileName = strLogDatabaseName + fileUNQ + "JobId_" + lstrJobID + ".bak";
            strEproBackUpFileName = strEproDatabaseName + fileUNQ + "JobId_" + lstrJobID + ".bak";

            strTrialSQLBackUp = "BACKUP DATABASE " + strTrialDatabaseName + " TO DISK = '" + pstrBackupPath + "\\" + strTrialBackUpFileName + "'";
            strLogSQLBackUp = "BACKUP DATABASE " + strEproDatabaseName + " TO DISK = '" + pstrBackupPath + "\\" + strLogBackUpFileName + "'";
            strEproSQLBackUp = "BACKUP DATABASE " + strLogDatabaseName + " TO DISK = '" + pstrBackupPath + "\\" + strEproBackUpFileName + "'";
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                lintCount = objDBHelper.ExecuteNonQuery(strTrialSQLBackUp);
                objDBHelper = null;
                objDBHelper = new DBHelper(pstrTrialName, SchemaName.LOG);
                lintCount = objDBHelper.ExecuteNonQuery(strLogSQLBackUp);
                objDBHelper = null;
                objDBHelper = new DBHelper(pstrTrialName, SchemaName.EPRO);
                lintCount = objDBHelper.ExecuteNonQuery(strEproSQLBackUp);
                if (lintCount == -1)
                    lblnReturn = BackupTrialLog(lstrJobID, strTrialBackUpFileName, "Success", "Backup For Trial Database Successfully Processed");
            }
            catch (Exception ExBackupTrial)
            {
                lblnReturn = BackupTrialLog(lstrJobID, strTrialBackUpFileName, "Failed", ExBackupTrial.Message.ToString());
                AccLogHandler.LogMessage(pstrTrialName, ExBackupTrial.ToString());
            }
            finally
            {
                objDBHelper = null;
            }
            return lblnReturn;
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : BackupTrial
       Description : This Method is used to backup Trial Databae
       Author : Prakash Natarajan
       Arguments : pstrTrialName, pstrBackupPath
       Returns : none
       --------------------------------------------------------------------------------------------------------------------------------
       */

        public bool BackupTrialLog(string pstrJobID, string pstrFileName, string Status, string Remarks)
        {
            string strQuery = string.Empty;
            DBHelper objDBHelper;
            DateTime CurrentDateTime = System.DateTime.UtcNow;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            int intResult = 0;
            bool lblnReturn = false;
            try
            {
                objDBHelper = new DBHelper();
                strQuery = "INSERT INTO CTTRIALBACKUPLOG(JOBID,FILENAME,TIMESTAMP,";
                strQuery = strQuery + " LOGSTATUS,REMARKS) VALUES (";
                strQuery = strQuery + " " + pstrJobID + ", ";
                strQuery = strQuery + " '" + pstrFileName + "', ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = strQuery + "to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = strQuery + "convert(datetime,'" + strUTCDateTime + "'), ";
                strQuery = strQuery + "  '" + Status + "', ";
                strQuery = strQuery + " '" + Remarks + "') ";
                intResult = objDBHelper.ExecuteNonQuery(strQuery);
                lblnReturn = true;
            }
            catch (Exception ExBackupTrial)
            {
                AccLogHandler.LogMessage("CTMSADMIN", ExBackupTrial.ToString());
            }
            finally
            {
                objDBHelper = null;
            }
            return lblnReturn;
        }

        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : GetScheduleLog
      Description : To List Schedule log for a particular page
      Author : GOWRISHANKAR S
      Arguments : pstrTrialName, pstrLoginID, pstrAdditionalWhereCondition, pstrSortExpression, pstrTzdiff, pintStartNum, pintEndNum, intTotalRecords
      Returns : DataTable
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public DataTable GetScheduleLog(string pstrJobID, string pstrTrialName, string pstrLoginID, string pstrAdditionalWhereCondition, string pstrSortExpression, string pstrTzdiff, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblPrintLog = new DataTable();
            string strSelectQuery = string.Empty;
            string strSelectQueryCount = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT JOBID, JOBNAME, JOBDESCRIPTION, STATUS, FREQUENCYTYPETODISP, FREQUENCYTYPE, FREQUENCY, FREQUENCYDATE, FREQUENCYDATETODISP, LOGINID, DATEOFCREATION, LASTUPDATEDON, ";
                strSelectQuery = strSelectQuery + "STARTDATE, STARTTIME, FORMATTYPE, CODELISTTYPE, EXPORTTYPE, FILETYPE, COMPRESSFILE, EXPORTBY, SELECTEDSECTIONS, RANK FROM ";
                strSelectQuery = strSelectQuery + "(SELECT JOBID, JOBNAME, JOBDESCRIPTION, STATUS, CASE FREQUENCYTYPE WHEN 'D' THEN 'DAILY' WHEN 'W' THEN 'WEEKLY' WHEN 'M' THEN 'MONTHLY' END AS FREQUENCYTYPETODISP, FREQUENCYTYPE, FREQUENCY, FREQUENCYDATE, LOGINID, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(FREQUENCYDATE+(" + pstrTzdiff + "/24), 'DD-MON-YYYY HH24:MI') AS FREQUENCYDATETODISP, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),FREQUENCYDATE),106),' ','-') + ' ' + CONVERT(varchar(5), DATEADD(mi,(" + pstrTzdiff + "*60),FREQUENCYDATE),108) AS FREQUENCYDATETODISP, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(DATEOFCREATION+(" + pstrTzdiff + "/24), 'DD-MON-YYYY HH24:MI') AS DATEOFCREATION, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),DATEOFCREATION),106),' ','-') + ' ' + CONVERT(varchar(5), DATEADD(mi,(" + pstrTzdiff + "*60),DATEOFCREATION),108) AS DATEOFCREATION, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(LASTUPDATEDON+(" + pstrTzdiff + "/24), 'DD-MON-YYYY HH24:MI') AS LASTUPDATEDON, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),LASTUPDATEDON),106),' ','-') + ' ' + CONVERT(varchar(5), DATEADD(mi,(" + pstrTzdiff + "*60),LASTUPDATEDON),108) AS LASTUPDATEDON, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(FREQUENCYDATE+(" + pstrTzdiff + "/24), 'MM/DD/YYYY') AS STARTDATE, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "CONVERT(varchar,DATEADD(mi,(" + pstrTzdiff + "*60),FREQUENCYDATE),101) AS STARTDATE, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(FREQUENCYDATE+(" + pstrTzdiff + "/24), 'hh24:mi') AS STARTTIME, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "CONVERT(varchar(5),DATEADD(mi,(" + pstrTzdiff + "*60),FREQUENCYDATE),108) AS STARTTIME, ";
                strSelectQuery = strSelectQuery + "FORMATTYPE, CODELISTTYPE, EXPORTTYPE, FILETYPE, COMPRESSFILE, EXPORTBY, SELECTEDSECTIONS, row_number() OVER(ORDER BY " + pstrSortExpression + ") AS RANK FROM EXPORTSCHJOBS ) A WHERE STATUS = 1 ";
                strSelectQuery = strSelectQuery + " AND LOGINID = '" + pstrLoginID + "' ";
                if (pstrJobID != string.Empty)
                    strSelectQuery = strSelectQuery + " AND JOBID = '" + pstrJobID + "' ";
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                }                
                strSelectQueryCount = strSelectQuery;
                strSelectQuery = strSelectQuery + " AND ";
                strSelectQuery = strSelectQuery + " RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " ORDER BY RANK ASC ";
                dtblPrintLog = objDBHelper.FillDataTable(strSelectQueryCount);
                intTotalRecords = dtblPrintLog.Rows.Count;
                dtblPrintLog.Clear();
                dtblPrintLog = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
                objDBHelper = null;
            }
            return dtblPrintLog;
        }

        /*
       -----------------------------------------------------------------------------
       Function Name : GetTrialNamesHavingJob() 
       Description   : Gets the list of All Trial Names Having Backup Job
       Author        : Prakash Natarajan
       Arguments     : N/A
       Returns       : string
       -----------------------------------------------------------------------------
       */
        public string GetTrialNamesHavingJob()
        {
            string lstrSelectQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            string lstrTrials = string.Empty;
            try
            {                
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,A.TRIALNAME || ',')).EXTRACT('//text()').GetClobVal() TRIALNAME FROM CTTRIALBACKUP,CTTRIALS WHERE CTTRIALBACKUP.TRIALID=CTTRIALS.TRIALID AND CTTRIALS.STATUS ='P'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT SUBSTRING((SELECT  DISTINCT ',' + CAST(A.[TRIALNAME] AS nvarchar) FROM CTTRIALS A,CTTRIALBACKUP B WHERE A.TRIALID=B.TRIALID AND A.STATUS ='P' FOR XML PATH('')),2,200000) AS SingleCol";
                lstrTrials = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                lstrTrials = lstrTrials.Trim().TrimEnd(',');
                return lstrTrials;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage("", ex.Message.ToString());
                return lstrTrials;
            }
        }
        /*
     --------------------------------------------------------------------------------------------------------------------------------
     Function Name : SDTMExportData
     Description : This Method is used to Export SDTM Data
     Author : vasanth M
     Arguments : pstrTrialName, pstrLoginID,htblJobDetail
     Returns : none
     --------------------------------------------------------------------------------------------------------------------------------
     */
        public bool SDTMExportData(string pstrTrialName, string pstrLoginID, Hashtable htblJobDetail)
        {
            string lstrExportDetails = string.Empty;
            EventNotifier objEventNotifier = null;
            string lstrSectionNames = string.Empty;
            string lstrVisitNames = string.Empty;
            bool lblnReturn = false;
            try
            {
                lstrSectionNames = GetSectionNames(pstrTrialName, Convert.ToString(htblJobDetail["SectionIDs"]));
                lstrVisitNames = GetVisitNames(pstrTrialName, Convert.ToString(htblJobDetail["VisitIDs"]));
                lstrExportDetails = "1800;EXPORT;" + pstrLoginID + ";" + pstrTrialName + ";" + Convert.ToString(htblJobDetail["SectionIDs"]) + ";" + lstrSectionNames + ";";
                lstrExportDetails = lstrExportDetails + Convert.ToString(htblJobDetail["FormatType"]).ToString() + ";" + Convert.ToString(htblJobDetail["SiteIDs"]) + ";" + Convert.ToString(htblJobDetail["SubjectIDs"]) + ";";
                lstrExportDetails = lstrExportDetails + "SDTM." + Convert.ToString(htblJobDetail["FileType"]) + ";" + Convert.ToString(htblJobDetail["ExportType"]) + ";" + Convert.ToString(htblJobDetail["CompressFile"]) + ";" + Convert.ToString(htblJobDetail["CodeListType"]) + ";" + Convert.ToString(htblJobDetail["VisitIDs"]) + ";" + lstrVisitNames;
                objEventNotifier = new EventNotifier();
                lblnReturn = objEventNotifier.PostMessage(pstrTrialName, QueueName.ExportQueue, lstrExportDetails);
            }
            catch (Exception ExExportData)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExExportData.ToString());
            }
            finally
            {
                if (objEventNotifier != null)
                    objEventNotifier = null;
            }
            return lblnReturn;
        }
        #region GetAllSections
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllSections
        Description : To List all the sections
        Author : Prakash Natarajan
        Arguments : pstrTrialName, pintRoleID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetAllSections(string pstrTrialName, int pintRoleID)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            DataTable ldtlAllSections = new DataTable();
            string lstrVersionID = string.Empty;
            string lstrTrialType = string.Empty;
            string lstrTYpe = string.Empty;
            try
            {       
                CTAdmin objCTAdmin = new CTAdmin();
                lstrTrialType = objCTAdmin.GetTrialType(pstrTrialName);
                if (lstrTrialType != "No")
                    lstrTYpe = "P";

                objDBHelper = new DBHelper(pstrTrialName);
                lstrVersionID = Convert.ToString(objDBHelper.ExecuteScalar("SELECT VERSIONID FROM DEPLOYEDFORMDTLS"));
                if (lstrVersionID != string.Empty)
                {
                    lstrQuery.Append("SELECT A.SECTIONID, SECTIONNAME, SECTIONLABEL FROM ALLSECTIONLIST A  ");
                    if (lstrTYpe != "P")
                        lstrQuery.Append(" WHERE A.SECTIONID <> 0 AND A.VERSIONID = " + lstrVersionID + "AND A.SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS B WHERE B.ACCESSTYPE=0 AND B.ROLEID=" + pintRoleID + ")");
                    else
                        lstrQuery.Append(" WHERE A.SECTIONID <> 0 AND A.VERSIONID = " + lstrVersionID);                
                    ldtlAllSections = objDBHelper.FillDataTable(lstrQuery.ToString());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return ldtlAllSections;
        }
        #endregion GetAllSections
    }
}
