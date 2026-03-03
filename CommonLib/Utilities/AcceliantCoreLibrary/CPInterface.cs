using System;
using System;
using System.IO;
using System.Text;
using System.Data;
using System.Collections.Generic;
using System.Text;
using Acceliant.DataHandler;
using Acceliant.LogHandler;

namespace Acceliant.CoreLibrary
{
    public class CPInterface
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public void getCalendarPersonalizedSummary(string pstrLoginID, string pstrTrialName, string pstrTzdiff, ref int pintAppointments, ref int pintInvitations)
        {
            string sqlQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                Double l_TimeDiff;
                l_TimeDiff = Convert.ToDouble(pstrTzdiff);
                pintAppointments = GetMeetingInvitations(pstrLoginID, pstrTrialName, pstrTzdiff);
                sqlQuery = "SELECT COUNT(MEETINGID) AS MEETINGCOUNT FROM MEETINGDETAILS WHERE INVITEELOGINID = '" + pstrLoginID + "' AND ACCEPTANCESTATUS =1"; ;
                pintInvitations = Convert.ToInt32(objDBHelper.ExecuteScalar(sqlQuery));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.ToString());
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
    ----------------------------------------------------------------------------------------------
    Function Name : GetMeetingInvitations()
    Description   : Method is used to Get the Meeting Invitation for a user
    Author        : R.SaravanaPerumal
    Arguments     : N/A
    Returns       : void
    ----------------------------------------------------------------------------------------------
    */
        private int GetMeetingInvitations(string pstrLoginID, string pstrTrialName, string pstrtzdiff)
        {
            string strTime = string.Empty;
            string strEvent = string.Empty;
            string strEventId = string.Empty;
            int intDuration = 0;
            float fltDuration = 0;
            string strMeetPrivacyType = string.Empty;
            string strRepeatFrequency = string.Empty;
            string strRepeatFrequencyTimeUnits = string.Empty;
            int intStatusRepeat = 1;
            int intMeetingCount = 0;
            string strQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                IDbConnection connection = objDBHelper.GetConnObject();
                IDataReader reader = null;
                string strDate = System.DateTime.UtcNow.ToShortDateString();
                DateTime StartEventDate;

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery = " SELECT to_char(STARTEVENTDATE+(" + pstrtzdiff + "/24),'hh24:mi') as STARTTIME,DURATION,EVENTNAME,TO_CHAR(STARTEVENTDATE,'hh:mm'),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, (STARTEVENTDATE+" + pstrtzdiff + "/24) as STARTEVENTDATE FROM CALENDARSCHEDULE ";
                    strQuery += " WHERE ISDELETED = 0 AND LOGINID='" + pstrLoginID + "' AND ";
                    strQuery += " (((((REPEATUNTILDATE+" + pstrtzdiff + "/24)-TO_DATE('" + strDate + "','MM/DD/YYYY'))>=0 OR ";
                    strQuery += " ((REPEATUNTILDATE+(DURATION-30)/1440+" + pstrtzdiff + "/24)-TO_DATE('" + strDate + "','MM/DD/YYYY'))>=0) AND ";
                    strQuery += " (TO_DATE('" + strDate + "','MM/DD/YYYY')-(STARTEVENTDATE+" + pstrtzdiff + "/24))>=0 ) OR ";
                    strQuery += " (TO_CHAR((STARTEVENTDATE+" + pstrtzdiff + "/24),'MM/DD/YYYY')='" + strDate + "'  OR ";
                    strQuery += " TO_CHAR((STARTEVENTDATE+((DURATION-30)/1440)+" + pstrtzdiff + "/24),'MM/DD/YYYY')='" + strDate + "')) ";
                    strQuery += " ORDER BY (STARTEVENTDATE+" + pstrtzdiff + "/24)";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery = "SELECT CONVERT(varchar(5),DATEADD(mi,(" + pstrtzdiff + "*60),STARTEVENTDATE),108) as STARTTIME,DURATION,EVENTNAME,LEFT(right(CONVERT(datetime,STARTEVENTDATE, 109),8),6),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, DATEADD(mi,(" + pstrtzdiff + "*60),STARTEVENTDATE) as STARTEVENTDATE FROM CALENDARSCHEDULE ";
                    strQuery += "WHERE ISDELETED = 0 AND LOGINID='" + pstrLoginID + "' ";
                    strQuery += "AND ";
                    strQuery += "(((DATEDIFF(dd,CONVERT(DATETIME,'" + strDate + "',110),DATEADD(mi,(" + pstrtzdiff + "*60),REPEATUNTILDATE)) >=0 OR ";
                    strQuery += "DATEDIFF(dd,CONVERT(DATETIME,'" + strDate + "',110),DATEADD(mi,(DURATION-30)+(" + pstrtzdiff + "*60),REPEATUNTILDATE))>=0) AND ";
                    strQuery += "DATEDIFF(dd,DATEADD(mi,(" + pstrtzdiff + "*60),STARTEVENTDATE),CONVERT(DATETIME,'" + strDate + "',110))>=0) OR ";
                    strQuery += "(ISNULL(STARTEVENTDATE,' ')=' ' OR ";
                    strQuery += "CONVERT(Varchar(10),DATEADD(mi,(DURATION-30)+(" + pstrtzdiff + "*60),REPEATUNTILDATE),101)='" + strDate + "')) ";
                    strQuery += "ORDER BY (DATEADD(mi,(" + pstrtzdiff + "*60),STARTEVENTDATE))";
                }

                reader = objDBHelper.ExecuteDataReader(strQuery, connection);
                RepeatFrequency RepeatFreq = new RepeatFrequency();
                while (reader.Read())
                {
                    strTime = reader.GetString(0);
                    intDuration = reader.GetInt32(1);
                    strEvent = reader.GetString(2);
                    strEventId = reader.GetInt64(4).ToString();
                    fltDuration = intDuration;
                    strMeetPrivacyType = reader["TYPE"].ToString();
                    strRepeatFrequency = Convert.ToString(reader["REPEATFREQUENCY"]);
                    strRepeatFrequencyTimeUnits = Convert.ToString(reader["REPEATFREQUENCYTIMEUNITS"]);
                    StartEventDate = Convert.ToDateTime(reader["STARTEVENTDATE"]);
                    intStatusRepeat = RepeatFreq.getRepeatFrequencyTimeUnitsBP(strRepeatFrequency, strRepeatFrequencyTimeUnits, Convert.ToDateTime(strDate), StartEventDate);
                    if (strRepeatFrequency == "" || intStatusRepeat == 0)
                    {
                        intMeetingCount++;
                    }
                }
                return intMeetingCount;
                reader.Close();
                connection.Close();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.ToString());
                return 0;
            }
            finally
            {
                objDBHelper = null;
            }

        }

        public object[] getTasksPersonalizedSummary(string loginid, string strTrialName, string tzdiff)
        {
            DataTable dtTasks = new DataTable();
            object[] strArray = new object[3];
            int checklistid = 1;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            string query = string.Empty;
            string unionQuery = string.Empty;
            try
            {
                DateTime currentDate = DateTime.UtcNow;
                DateTime utilUserDateTime = currentDate;
                Double l_TimeDiff;
                l_TimeDiff = Convert.ToDouble(tzdiff);

                utilUserDateTime.AddMinutes((int)l_TimeDiff * 60);
                string userDate = utilUserDateTime.ToShortDateString();
                string utiluserDateLowerBound = userDate + " 00:00:01";
                string utiluserDateUpperBound = userDate + " 23:59:59";
                string userDateLowerBound = String.Format("{0:MM/dd/yyyy HH:mm:ss}", utiluserDateLowerBound);
                string userDateUpperBound = String.Format("{0:MM/dd/yyyy HH:mm:ss}", utiluserDateUpperBound);
                string strCurrentDate = String.Format("{0:MM/dd/yyyy HH:mm:ss}", currentDate);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    query = "select 1 TOORDER ,count(*) COUNT from checklistdetails where IsDeleted = 0 AND loginid='" + loginid + "' and status = 'n' and checklistid=" + checklistid;
                    query += " UNION select 2 TOORDER,count(*) COUNT from checklistdetails where IsDeleted = 0 AND loginid='" + loginid + "' AND TO_CHAR(duedate,'mm/dd/yyyy') = TO_CHAR(SYSDATE,'mm/dd/yyyy') and originalchecklistid=1 and status = 'n' ";
                    query += " UNION select 3 TOORDER,count(*) COUNT from checklistdetails where IsDeleted = 0 AND loginid='" + loginid + "' and duedate < SYSDATE and originalchecklistid=1 and status = 'd' ";
                    unionQuery = "SELECT COUNT FROM (" + query + ") TEMPTABLE ORDER BY TOORDER";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    query = "select 1 TOORDER ,count(*) COUNT from checklistdetails where IsDeleted = 0 AND loginid='" + loginid + "' and status = 'n' and checklistid=" + checklistid;
                    query += " UNION select 2 TOORDER,count(*) COUNT from checklistdetails where IsDeleted = 0 AND loginid='" + loginid + "' AND CONVERT(DATE,duedate) = CONVERT(DATE,GETDATE()) and originalchecklistid=1 and status = 'n' ";
                    query += " UNION select 3 TOORDER,count(*) COUNT from checklistdetails where IsDeleted = 0 AND loginid='" + loginid + "' and duedate < GETDATE() and originalchecklistid=1 and status = 'd' ";
                    unionQuery = "SELECT COUNT FROM (" + query + ") TEMPTABLE ORDER BY TOORDER";
                }
                dtTasks = objDBHelper.FillDataTable(unionQuery);
                if (dtTasks.Rows.Count > 0)
                {
                    for (int i = 0; i < dtTasks.Rows.Count; i++)
                    {
                        strArray[i] = Convert.ToString(dtTasks.Rows[i][0]);
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.ToString());
            }
            finally
            {
            }
            return strArray;
        }
    }
}
