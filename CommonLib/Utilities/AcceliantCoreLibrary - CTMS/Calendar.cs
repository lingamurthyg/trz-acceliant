/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Calendar.cs
Type : Business Object 
Description : This class is used to get and set Calendar related activities
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Jan-2013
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
    public class Calendar
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetMeetingList
        Description : To List selected meetings for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, intTotalRecords, intTotalRecords, pstrLoginId, pstrTzdiff
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetMeetingList(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords, string pstrLoginId, string pstrTzdiff)
        {
            DataTable dtblMeetings = new DataTable();
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT meetingid, meetingtitle, senderloginid, meetingdate, starttime, duration, ";
                strSelectQuery = strSelectQuery + "Rank from (SELECT meetingmaster.meetingid, meetingtitle,senderloginid, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSelectQuery = strSelectQuery +"TO_CHAR(meetingdate,'MM/DD/YYYY')meetingdate,to_char(MEETINGMASTER.MEETINGDATE+("+pstrTzdiff+"/24),'hh24:mi')as starttime ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSelectQuery = strSelectQuery + "CONVERT(varchar,meetingdate,101) meetingdate, CONVERT(varchar(5),DATEADD(mi,(" + pstrTzdiff + "*60),MEETINGMASTER.MEETINGDATE),108)as starttime ";
                }
                strSelectQuery = strSelectQuery + ", duration, row_number() over(Order BY " + pstrSortExpression + ") as Rank ";
                strSelectQuery = strSelectQuery + " from meetingmaster inner join meetingdetails on meetingmaster.meetingid = meetingdetails.meetingid where meetingdetails.inviteeloginid='" + pstrLoginId + "' and meetingmaster.senderloginid <> '" + pstrLoginId + "' and isdeleted='0' and meetingdetails.ACCEPTANCESTATUS = 1 ";

                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                }
                strSelectQuery = strSelectQuery + " ) A ";
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                dtblMeetings = objDBHelper.FillDataTable(strSelectQuery);
                strSelectQuery = "Select COUNT(*) as COUNT from meetingmaster inner join meetingdetails on meetingmaster.meetingid = meetingdetails.meetingid where meetingdetails.inviteeloginid='" + pstrLoginId + "' and meetingmaster.senderloginid <> '" + pstrLoginId + "' and isdeleted='0' and meetingdetails.ACCEPTANCESTATUS = 1 ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
            }
            catch (Exception ExGetMeetingList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetMeetingList);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return dtblMeetings;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteMeetingStatus
        Description : To List selected Users for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginId, pstrEventId
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void DeleteMeetingStatus(string pstrTrialName, string pstrLoginId, string pstrEventId)
        {
            int lintExeucteResult = 0;
            DBHelper objDBHelper = null;
            IDbConnection dconMeeting = null;
            IDbTransaction dtrMeeting = null;
            string lstrQuery = string.Empty;
            int lintCount = 0;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconMeeting = objDBHelper.GetConnObject();
                dtrMeeting = dconMeeting.BeginTransaction();
                lstrQuery = "Select Count(senderloginid) from meetingmaster where senderloginid = '" + pstrLoginId + "' and meetingid in(select meetingid from calendarschedule where eventid in('" + pstrEventId + "'))";
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery,dtrMeeting));
                if (lintCount > 0)
                {
                    lstrQuery = "UPDATE CALENDARSCHEDULE SET ISDELETED = '1' WHERE meetingid in(select meetingid from calendarschedule where eventid in('" + pstrEventId + "'))";
                    lintExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(lstrQuery, dtrMeeting));
                    lstrQuery = "UPDATE MEETINGDETAILS SET ACCEPTANCESTATUS = '4' WHERE meetingid in(select meetingid from calendarschedule where eventid in('" + pstrEventId + "'))";
                    lintExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(lstrQuery, dtrMeeting));
                }
                else
                {
                    lstrQuery = "UPDATE MEETINGDETAILS SET ACCEPTANCESTATUS = '4' WHERE INVITEELOGINID = '" + pstrLoginId + "' AND MEETINGID IN(SELECT MEETINGID FROM CALENDARSCHEDULE WHERE EVENTID IN ('" + pstrEventId + "') )";
                    lintExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(lstrQuery, dtrMeeting));
                    lstrQuery = "UPDATE CALENDARSCHEDULE SET ISDELETED = '1' WHERE EVENTID IN ('" + pstrEventId + "')";
                    lintExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(lstrQuery, dtrMeeting));
                }
                dtrMeeting.Commit();
            }
            catch (Exception ExDeleteMeetingStatus)
            {
                dtrMeeting.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExDeleteMeetingStatus);
            }
            finally
            {
                if (dtrMeeting != null)
                    dtrMeeting.Dispose();
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSubjectInfo
        Description : To List selected Users for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginId, pstrEventId, strCRFObjectId, strSubjectId, strSiteId
        Returns : SiteCount
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public int GetSubjectInfo(string pstrTrialName, string pstrLoginId, string pstrEventId, ref string pstrCRFObjectId, ref string pstrSubjectId, ref string pstrSiteId)
        {
            DBHelper objDBHelper = null;
            IDbConnection dconMail = null;
            IDataReader drdrMail = null;
            int SiteCount = 0;
            StringBuilder strQuery = new StringBuilder();
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconMail = objDBHelper.GetConnObject();
                strQuery.Append("SELECT CALENDARSCHEDULE.CRFOBJECTID, CALENDARSCHEDULE.VISITID, CRFDATA.SUBJECTID, SITE.SITEIDENTIFIER FROM CALENDARSCHEDULE ");
                strQuery.Append("INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = CALENDARSCHEDULE.CRFOBJECTID ");
                strQuery.Append("INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ");
                strQuery.Append("WHERE EVENTID = " + pstrEventId.Trim());
                drdrMail = objDBHelper.ExecuteDataReader(strQuery.ToString(), dconMail);
                while (drdrMail.Read())
                {
                    pstrCRFObjectId = drdrMail["CRFOBJECTID"].ToString();
                    pstrSubjectId = drdrMail["SUBJECTID"].ToString();
                    pstrSiteId = drdrMail["SITEIDENTIFIER"].ToString();
                }
                drdrMail.Close();
                strQuery.Length = 0;
                if (pstrCRFObjectId != string.Empty)
                {
                    strQuery.Append("SELECT Count(b.siteid) as RecCount FROM CTUSERSITE a, SITE b, CTUSER c, crfdata d  ");
                    strQuery.Append("WHERE a.LoginID = '" + pstrLoginId + "' AND b.Status <> 'Y' AND a.loginid = c.loginid AND c.isactive = 1 ");
                    strQuery.Append("AND ((a.SITEID = b.SITEID AND a.siteid <> -10000) OR (a.siteid = -10000)) ");
                    strQuery.Append("AND (d.SITEID=b.siteid) AND d.crfobjectid = '" + pstrCRFObjectId + "' ");
                    SiteCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    if (SiteCount == 0)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("SELECT Count(g.siteid) as RecCount FROM GROUPSITES G, CTUSERSITEGROUP a, SITE b, CTUSER c, crfdata d  ");
                        strQuery.Append("WHERE g.groupid = a.sitegroupid and a.LoginID = '" + pstrLoginId + "' AND b.Status <> 'Y' AND a.loginid = c.loginid AND c.isactive = 1 ");
                        strQuery.Append("AND (d.SITEID=b.siteid) AND d.crfobjectid = '" + pstrCRFObjectId + "' ");
                        SiteCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    }
                }
            }
            catch (Exception ExGetSubjectInfo)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSubjectInfo);
            }
            finally
            {
                if (dconMail!=null)
                    dconMail.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return SiteCount;
        }
    }
}
