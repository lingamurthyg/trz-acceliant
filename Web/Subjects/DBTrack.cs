/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Track
File Name : DBTrack.cs
Type : Track Interface 
Description : 
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 20-Aug-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Xml;
using System.Text;
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Subjects
{
    public class DBTrack
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        public void GetUnscheduleVisitList(string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, ref DataTable dtblVisitList)
        {
            StringBuilder strQuery = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT VISITID,VISITNAME FROM CRFVISITS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITTYPE IN('2','4')");
                dtblVisitList = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
        }
        public void GetTrackSectionList(string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, ref DataTable dtblSectionList)
        {
            StringBuilder strQuery = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT SECTIONNAME,SECTIONID, SECTIONLABEL, CRFTRACKPAGESTATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID=" + pstrVisitID);
                dtblSectionList = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
        }
        public void GetTrackList(string pstrTrialName, string pstrLoginID, string pstrActualWhere, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int pintTotalRecords, ref DataTable dtblTrackList)
        {
            StringBuilder strQuery = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append(" SELECT CRFOBJECTID,SITE,SITETYPE,SITEID,SUBJECTID,VERSIONID,RANK,TOTALROWCOUNT FROM   ");
                strQuery.Append(" (SELECT C.CRFOBJECTID, S.SITEIDENTIFIER SITE, S.SITETYPE SITETYPE, ");
                strQuery.Append(" S.SITEID SITEID,C.SUBJECTID, S.SITECRFVERSION VERSIONID, ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + "  ) AS RANK, ");
                strQuery.Append(" COUNT(SITEIDENTIFIER) OVER (ORDER BY SITEIDENTIFIER RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) TOTALROWCOUNT ");
                strQuery.Append(" FROM CRFDATA C,SITE S WHERE S.SITETYPE='P' AND S.SITEID= C.SITEID  ");
                if (pstrActualWhere.Length > 0)
                {
                    strQuery.Append(pstrActualWhere);
                }
                strQuery.Append(" )SUBJECTTABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum);
                //  strQuery.Append(" ORDER BY SUBJECTID ASC ");
                dtblTrackList = objDBHelper.FillDataTable(strQuery.ToString());
                if (dtblTrackList != null && dtblTrackList.Rows.Count > 0)
                {
                    pintTotalRecords = Convert.ToInt32(dtblTrackList.Rows[0]["TOTALROWCOUNT"]);
                    dtblTrackList.Columns.Remove("TOTALROWCOUNT");
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
        }
        public void GetAllTrackVisits(string pstrTrialName, ref DataTable dtblVisits)
        {
            StringBuilder strQuery = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT VISITID, VISITNAME FROM ALLVISITLIST WHERE VISITID !='99' AND VISITTYPE!='4' ORDER BY VISITID");
                dtblVisits = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
        }
        public DataTable GetAuditList(string pstrTrialName, string pstrSortExpression, string pstrCRFObjectID, int pintStartNum, int pintEndNum, ref int pintTotalRecords)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblAudits = null;
            pintTotalRecords = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append(" SELECT VISITNAME, SECTIONNAME,ACTIONSTATUS,ACTIONDATE,APPLYDATE,USERID,RANK,TOTALROWCOUNT FROM ");
                strQuery.Append(" (SELECT VISITNAME, SECTIONNAME,ACTIONSTATUS,ACTIONDATE,APPLYDATE,USERID,ROW_NUMBER() ");
                strQuery.Append(" OVER(ORDER BY  " + pstrSortExpression + " ) AS RANK,COUNT(CRFOBJECTID) OVER (ORDER BY CRFOBJECTID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) TOTALROWCOUNT ");
                strQuery.Append(" FROM CRFTRACKAUDITTRIALS WHERE CRFOBJECTID=");
                strQuery.Append(" '" + pstrCRFObjectID + "' ");
                strQuery.Append(" )SUBJECTTABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum + "  ORDER BY RANK ASC ");
                dtblAudits = new DataTable();
                dtblAudits = objDBHelper.FillDataTable(strQuery.ToString());
                if (dtblAudits != null && dtblAudits.Rows.Count > 0)
                {
                    pintTotalRecords = Convert.ToInt32(dtblAudits.Rows[0]["TOTALROWCOUNT"]);
                    dtblAudits.Columns.Remove("TOTALROWCOUNT");
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return dtblAudits;
        }
    }
}