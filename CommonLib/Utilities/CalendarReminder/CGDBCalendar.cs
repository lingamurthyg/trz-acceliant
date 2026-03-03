/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : CalendarReminder
File Name : CGDBCalendar.cs
Type : Business Object 
Description : This class is used get calendar entries from database
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 28-May-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.IO;
using System.Text;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
namespace Acceliant.CalendarReminder
{
    public class CGDBCalendar
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        internal System.Data.Odbc.OdbcConnection connection = null;

        public CGDBCalendar()
        {
        }

        public virtual System.Collections.ArrayList getNonRepeatEventsToBeReminded(System.String currentDate, string pstrTrialName)
        {
            string sqlQuery = string.Empty;
            System.Collections.ArrayList nonRepeatRemindSetEvents = new System.Collections.ArrayList();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                System.Int32 status = 0;
                nonRepeatRemindSetEvents.Insert(0, status);

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    sqlQuery = "SELECT  EVENTID,TO_CHAR(STARTEVENTDATE,'MM/DD/YYYY'),STARTTIME,REMINDTIME  FROM CALENDARSCHEDULE WHERE ISDELETED = 0 AND (STARTEVENTDATE >=TO_DATE('" + currentDate + "','MM/DD/YYYY'))AND(REMINDTIME IS NOT NULL)AND(REPEATFREQUENCY IS NULL)";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    sqlQuery = "SELECT  EVENTID,convert(varchar,STARTEVENTDATE,101),STARTTIME,REMINDTIME  FROM CALENDARSCHEDULE WHERE ISDELETED = 0 AND (STARTEVENTDATE >=CONVERT(DATETIME,'" + currentDate + "',101))AND(REMINDTIME IS NOT NULL)AND(REPEATFREQUENCY IS NULL)";

                IDbConnection connection = objDBHelper.GetConnObject();
                IDataReader resultSet = null;
                resultSet = objDBHelper.ExecuteDataReader(sqlQuery, connection);
                while (resultSet.Read())
                {

                    int eventid = Convert.ToInt32(resultSet[(1 - 1)]);
                    System.String startEventDate = System.Convert.ToString(resultSet[(2 - 1)]);
                    System.String startTime = System.Convert.ToString(resultSet[(3 - 1)]);
                    int remindTime = Convert.ToInt32(resultSet[(4 - 1)]);

                    CGBOCalendar ObjCGBOCalendar = new CGBOCalendar(eventid, startEventDate, startTime, remindTime);
                    nonRepeatRemindSetEvents.Add(ObjCGBOCalendar);
                }
                resultSet.Close();
                connection.Close();
            }
            catch (System.Exception e)
            {
                AccLogHandler.LogMessage(pstrTrialName, "Error in getNonRepeatEventsToBeReminded : " + e.Message);
                System.Int32 errStatus = 1;
                nonRepeatRemindSetEvents[0] = errStatus;
            }
            finally
            {
                objDBHelper = null;
            }
            return nonRepeatRemindSetEvents;
        }

        public virtual System.Collections.ArrayList getRepeatEventsToBeReminded(System.String currentDate, string pstrTrialName)
        {
            string sqlQuery = string.Empty;
            System.Collections.ArrayList repeatRemindSetEvents = new System.Collections.ArrayList();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                System.Int32 status = 0;
                repeatRemindSetEvents.Insert(0, status);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    sqlQuery = "SELECT  EVENTID,(TO_CHAR(STARTEVENTDATE,'MM/DD/YYYY')),STARTTIME,REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS,REMINDTIME  FROM CALENDARSCHEDULE WHERE ISDELETED = 0 AND (REMINDTIME IS NOT NULL)AND(STARTEVENTDATE >=TO_DATE('" + currentDate + "','MM/DD/YYYY'))AND(REPEATFREQUENCY IS NOT NULL)";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    sqlQuery = "SELECT  EVENTID,(convert(varchar,STARTEVENTDATE,101)),STARTTIME,REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS,REMINDTIME  FROM CALENDARSCHEDULE WHERE ISDELETED = 0 AND (REMINDTIME IS NOT NULL)AND(STARTEVENTDATE >=CONVERT(DATETIME,'" + currentDate + "',101))AND(REPEATFREQUENCY IS NOT NULL)";
                IDbConnection connection = objDBHelper.GetConnObject();
                IDataReader resultSet = null;
                resultSet = objDBHelper.ExecuteDataReader(sqlQuery, connection);

                while (resultSet.Read())
                {
                    int eventid = Convert.ToInt32(resultSet[(1 - 1)]);
                    System.String startEventDate = System.Convert.ToString(resultSet[(2 - 1)]);
                    System.String startTime = System.Convert.ToString(resultSet[(3 - 1)]);
                    System.String repeatFrequency = System.Convert.ToString(resultSet[(4 - 1)]);
                    System.String repeatFrequencyTimeUnits = System.Convert.ToString(resultSet[(5 - 1)]);
                    int remindTime = Convert.ToInt32(resultSet[(6 - 1)]);

                    CGBOCalendarRepeat ObjCGBOCalendarRepeat = new CGBOCalendarRepeat(eventid, startEventDate, startTime, repeatFrequency, repeatFrequencyTimeUnits, remindTime);
                    repeatRemindSetEvents.Add(ObjCGBOCalendarRepeat);
                }
                resultSet.Close();
                connection.Close();
            }
            catch (System.Exception e)
            {
                AccLogHandler.LogMessage(pstrTrialName, "Error in getRepeatEventsToBeReminded : " + e.Message);
                System.Int32 errStatus = 1;
                repeatRemindSetEvents[0] = errStatus;
            }
            finally
            {
                objDBHelper = null;
            }
            return repeatRemindSetEvents;
        }

        public virtual System.Collections.ArrayList getEventDetailsToBeReminded(System.String eventIds, string pstrTrialName)
        {
            string sqlQuery = string.Empty;
            System.Collections.ArrayList eventDetailsToBeReminded = new System.Collections.ArrayList();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                System.Int32 status = 0;
                eventDetailsToBeReminded.Insert(0, status);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    sqlQuery = "SELECT  LOGINID,EVENTNAME,(TO_CHAR(STARTEVENTDATE,'MM/DD/YYYY')),STARTTIME,DURATION,EVENTDESCRIPTION  FROM CALENDARSCHEDULE WHERE ISDELETED = 0 AND (EVENTID IN (" + eventIds + ") )";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    sqlQuery = "SELECT  LOGINID,EVENTNAME,(convert(varchar,STARTEVENTDATE,101)),STARTTIME,DURATION,EVENTDESCRIPTION  FROM CALENDARSCHEDULE WHERE ISDELETED = 0 AND (EVENTID IN (" + eventIds + ") )";
                IDbConnection connection = objDBHelper.GetConnObject();
                IDataReader resultSet = null;
                resultSet = objDBHelper.ExecuteDataReader(sqlQuery, connection);
                while (resultSet.Read())
                {
                    System.String loginid = System.Convert.ToString(resultSet[(1 - 1)]);
                    System.String eventTitle = System.Convert.ToString(resultSet[(2 - 1)]);
                    System.String startEventDate = System.Convert.ToString(resultSet[(3 - 1)]);
                    System.String startTime = System.Convert.ToString(resultSet[(4 - 1)]);
                    int duration = Convert.ToInt32(resultSet[(5 - 1)]);
                    System.String description = System.Convert.ToString(resultSet[(6 - 1)]);

                    CGBOCalendarDetail ObjCGBOCalendarDetail = new CGBOCalendarDetail(loginid, eventTitle, startEventDate, startTime, duration, description);
                    eventDetailsToBeReminded.Add(ObjCGBOCalendarDetail);
                }

                resultSet.Close();
                connection.Close();

            }
            catch (System.Exception e)
            {
                AccLogHandler.LogMessage(pstrTrialName, "Error in getEventDetailsToBeReminded : " + e.Message);
                System.Int32 errStatus = 1;
                eventDetailsToBeReminded[0] = errStatus;
            }
            return eventDetailsToBeReminded;
        }
    }
}