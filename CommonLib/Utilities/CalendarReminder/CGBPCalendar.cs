/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : CalendarReminder
File Name : CGBPCalendar.cs
Type : Business Object 
Description : This class is used get calendar entries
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
using System.Data;
using System.Data.Odbc;
using System.Configuration;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.Reflection;
using System.IO;
using System.Text;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.CalendarReminder
{
    public class CGBPCalendar 
    {
        public string strTrialName = string.Empty;

        private System.String CurrentDate
        {
            get
            {
                System.DateTime utildate = System.DateTime.Now;
                utildate = utildate.AddMinutes((utildate.Minute * -1) + utildate.Minute + (int)((System.TimeZone.CurrentTimeZone.GetUtcOffset(utildate).TotalMinutes) * -1));
                System.String temp1 = utildate.ToString("r");
                System.String temp = temp1.Substring(4, (7) - (4));

                if (temp.Equals("Jan"))
                {
                    temp = "01";
                }
                else if (temp.Equals("Feb"))
                {
                    temp = "02";
                }
                else if (temp.Equals("Mar"))
                {
                    temp = "03";
                }
                else if (temp.Equals("Apr"))
                {
                    temp = "04";
                }
                else if (temp.Equals("May"))
                {
                    temp = "05";
                }
                else if (temp.Equals("Jun"))
                {
                    temp = "06";
                }
                else if (temp.Equals("Jul"))
                {
                    temp = "07";
                }
                else if (temp.Equals("Aug"))
                {
                    temp = "08";
                }
                else if (temp.Equals("Sep"))
                {
                    temp = "09";
                }
                else if (temp.Equals("Oct"))
                {
                    temp = "10";
                }
                else if (temp.Equals("Nov"))
                {
                    temp = "11";
                }
                else if (temp.Equals("Dec"))
                {
                    temp = "12";
                }

                temp += "/" + temp1.Substring(8, (10) - (8));

                int len = temp1.Length;
                temp += "/" + temp1.Substring(len - 4, (len) - (len - 4));

                return temp; //Current Date in MM/DD/YYYY format
            }

        }
        private System.Collections.ArrayList NonRepeatEventsToBeRemindedNow
        {
            //This method is used to get the events which are set for reminder
            //and which are not repeated.


            get
            {

                //vector to store the eventid's of non repeat events which are to be reminded
                System.Collections.ArrayList eventIDsToBeRemindedNowNonRepeat = new System.Collections.ArrayList();

                //non repeat reminder set events are retrived .		
                System.Collections.ArrayList nonRepeatReminderSetEvents = ObjCGDBCalendar.getNonRepeatEventsToBeReminded(currentDateMMDDYYYYString, strTrialName);
                //	processing all the events to select only those to be reminded now
                for (int i = 1; i < nonRepeatReminderSetEvents.Count; i++)
                {

                    CGBOCalendar ObjCGBOCalendar = (CGBOCalendar)nonRepeatReminderSetEvents[i];
                    System.String startTimeString = ObjCGBOCalendar.StartTime;
                    System.String startDate = ObjCGBOCalendar.StartEventDate;
                    long eventDateTimeStamp = ((currentDateMMDDYYYY.Ticks - 621355968000000000) / 10000) - (long)System.TimeZone.CurrentTimeZone.GetUtcOffset(currentDateMMDDYYYY).TotalMilliseconds;
                    int remindTime = ObjCGBOCalendar.RemindTime;
                    long remindTimeMS = remindTime * 60 * 1000;
                    System.String hoursString = startTimeString.Substring(0, (2) - (0));
                    System.String minutesString = startTimeString.Substring(3, (5) - (3));
                    long hours = (long)System.Int64.Parse(hoursString);
                    long minutes = (long)System.Int64.Parse(minutesString);
                    long startTime = (hours * 60 * 60 * 1000) + (minutes * 60 * 1000);

                    long timeStamp = eventDateTimeStamp + startTime;
                    long timeToBeReminded = timeStamp - remindTimeMS;
                    //to consider the event for remindig now its time at which it has to be reminded
                    //(its actual start time - time before the event when it wants to be reminded) should 
                    //be greater than the current time and should be less than 5 minutes(exe to be scheduled every 5 minutes)
                    //after the current time.
                    //if (((currentTimeStamp-timeToBeReminded)>-360000)&&((currentTimeStamp-timeToBeReminded)<60000))
                    if ((timeToBeReminded >= currentTimeStamp) && (timeToBeReminded < (currentTimeStamp + (5 * 60 * 1000))))
                    {
                        System.Int32 eventId = ObjCGBOCalendar.EventId;
                        eventIDsToBeRemindedNowNonRepeat.Add(eventId);
                    }
                }

                return eventIDsToBeRemindedNowNonRepeat;
            }

        }
        private System.Collections.ArrayList RepeatEventsToBeRemindedNow
        {
            //This method is used to get the events which are set for reminder
            //and which are repeated.
            get
            {
                //  vector to store the eventid's of non repeat events which are to be reminded
                System.Collections.ArrayList eventIDsToBeRemindedNowRepeat = new System.Collections.ArrayList();

                //  Repeat reminder set events are retrived .		
                System.Collections.ArrayList repeatReminderSetEvents = ObjCGDBCalendar.getRepeatEventsToBeReminded(currentDateMMDDYYYYString, strTrialName);

                int numberOfReminderSetEvents = repeatReminderSetEvents.Count;

                //	processing all the events to select only those to be reminded now
                for (int i = 1; i < numberOfReminderSetEvents; i++)
                {
                    CGBOCalendarRepeat ObjCGBOCalendarRepeat = (CGBOCalendarRepeat)repeatReminderSetEvents[i];

                    //this is to check if this event is scheduled for today

                    int toBeRemindedToday = getRepeatFrequencyTimeUnits(ObjCGBOCalendarRepeat, currentDateMMDDYYYYString);

                    //if toBeRemindedToday is 0 it means its scheduled for today

                    if (toBeRemindedToday == 0)
                    {

                        System.String startTimeString = ObjCGBOCalendarRepeat.StartTime;
                        System.String startDate = ObjCGBOCalendarRepeat.StartEventDate;
                        long eventDateTimeStamp = ((currentDateMMDDYYYY.Ticks - 621355968000000000) / 10000) - (long)System.TimeZone.CurrentTimeZone.GetUtcOffset(currentDateMMDDYYYY).TotalMilliseconds;
                        int remindTime = ObjCGBOCalendarRepeat.RemindTime;
                        long remindTimeMS = remindTime * 60 * 1000;
                        System.String hoursString = startTimeString.Substring(0, (2) - (0));
                        System.String minutesString = startTimeString.Substring(3, (5) - (3));
                        long hours = (long)System.Int64.Parse(hoursString);
                        long minutes = (long)System.Int64.Parse(minutesString);
                        long startTime = (hours * 60 * 60 * 1000) + (minutes * 60 * 1000);
                        long timeStamp = eventDateTimeStamp + startTime;
                        long timeToBeReminded = timeStamp - remindTimeMS;

                        //to check if its to be reminded now.
                        //to consider the event for remindig now its time at which it has to be reminded
                        //(its actual start time - time before the event when it wants to be reminded) should 
                        //be greater than the current time and should be less than 5 minutes(exe to be scheduled every 5 minutes)
                        //after the current time.				

                        //if( (timeToBeReminded > currentTimeStamp ) && (timeToBeReminded < (currentTimeStamp +(5*60*1000) )) )
                        if ((timeToBeReminded >= currentTimeStamp) && (timeToBeReminded < (currentTimeStamp + (5 * 60 * 1000))))
                        {
                            System.Int32 eventId = ObjCGBOCalendarRepeat.EventId;
                            eventIDsToBeRemindedNowRepeat.Add(eventId);
                        }
                    }
                }


                return eventIDsToBeRemindedNowRepeat;
            }

        }
        private System.Collections.ArrayList eventIDsToBeRemindedNow = null;
        ////private System.DateTime currentDate = null; Commented by SGS
        private System.DateTime currentDate;
        ////private System.DateTime currentDateMMDDYYYY = null; Commented by SGS
        private System.DateTime currentDateMMDDYYYY;
        //private CGDBCalendar ObjCGDBCalendar = null;
        private CGDBCalendar ObjCGDBCalendar = new CGDBCalendar();
        private long currentTimeStamp = 0;
        private System.String currentDateMMDDYYYYString = "";
        private System.Data.Odbc.OdbcConnection connection = null;
        private System.String strCurrentDate = "";
        private System.EnterpriseServices.ContextUtil context;



        //this method is used to retrieve the details of the events which are
        //to be reminded now.

        private System.Collections.ArrayList getEventDetialsToBeReminded(System.String eventids, string pstrTrialName)
        {

            //  vector to store the detaisl of the events which are to be reminded now.

            System.Collections.ArrayList eventDetialsToBeReminded = new System.Collections.ArrayList();

            eventDetialsToBeReminded = ObjCGDBCalendar.getEventDetailsToBeReminded(eventids, pstrTrialName);

            return eventDetialsToBeReminded;
        }


        //Interface method which controls the flow of the aplication

        public virtual int GenerateCalendarReminders(string trialNames)
        {
            int lintReturn = 0;
            try
            {

                currentDate = System.DateTime.Now;

                //Convert to GMT
                currentDate = currentDate.AddMinutes((currentDate.Minute * -1) + currentDate.Minute + (int)((System.TimeZone.CurrentTimeZone.GetUtcOffset(currentDate).TotalMinutes) * -1));
                //

                currentTimeStamp = ((((currentDate.Ticks - 621355968000000000) / 10000) - (long)System.TimeZone.CurrentTimeZone.GetUtcOffset(currentDate).TotalMilliseconds) / (1000 * 60)) * (1000 * 60);
                currentDateMMDDYYYYString = currentDate.ToString("MM-dd-yyyy");
                strCurrentDate = currentDate.ToString("r");
                currentDateMMDDYYYY = System.DateTime.Parse(currentDateMMDDYYYYString);
                //SupportClass.Tokenizer tokenTrial = new SupportClass.Tokenizer(trialNames, ";");
                SupportClass.Tokenizer tokenTrial = new SupportClass.Tokenizer(trialNames, ",");
                System.String SpecificTrialName;
                while (tokenTrial.HasMoreTokens())
                {
                    SpecificTrialName = tokenTrial.NextToken();
                    try
                    {
                        if (GenerateRemindersForaTrial(SpecificTrialName) != 1)
                        {
                            //						return 0;
                        }
                    }
                    catch (System.Exception e)
                    {
                        AccLogHandler.LogMessage(SpecificTrialName, e.ToString());
                    }
                }
                lintReturn = 1;
            }
            catch (System.Exception ExGenerateCalendarReminders)
            {
                AccLogHandler.LogMessage("", "GenerateCalendarReminders Error 1 : " + ExGenerateCalendarReminders.Message);
                throw ExGenerateCalendarReminders;
            }
            return lintReturn;
        }

        private int GenerateRemindersForaTrial(System.String pstrTrialName)
        {
            strTrialName = pstrTrialName;
            System.Collections.ArrayList nonRepeatEvents = NonRepeatEventsToBeRemindedNow;
            System.Collections.ArrayList repeatEvents = RepeatEventsToBeRemindedNow;
            System.Text.StringBuilder eventIds = new System.Text.StringBuilder();
            int lintReturn = 0;
            try
            {
                for (int i = 0; i < nonRepeatEvents.Count; i++)
                {
                    eventIds.Append(nonRepeatEvents[i]);
                    eventIds.Append(",");
                }
                for (int j = 0; j < repeatEvents.Count; j++)
                {
                    eventIds.Append(repeatEvents[j]);
                    eventIds.Append(",");
                }
                System.String StrEventids1 = eventIds.ToString();
                if (!(StrEventids1.Equals("")))
                {
                    Mail objMail = new Mail();
                    int len = StrEventids1.Length;
                    System.String StrEventids = StrEventids1.Substring(0, (len - 1) - (0));
                    System.Collections.ArrayList remindEventDetails = getEventDetialsToBeReminded(StrEventids, strTrialName);
                    // sending mails for all the evnts to be reminded.	
                    for (int k = 1; k < remindEventDetails.Count; k++)
                    {
                        CGBOCalendarDetail ObjCGBOCalendarDetail = (CGBOCalendarDetail)remindEventDetails[k];
                        System.String sessionID = null;
                        System.String loginid = "SYSTEM";
                        System.String to = ObjCGBOCalendarDetail.LogInId;
                        DateTime DD = System.DateTime.Now;
                        DD = Convert.ToDateTime(ObjCGBOCalendarDetail.StartEventDate.Trim());
                        string StartDate = String.Format("{0:dd-MMM-yyyy}", DD);
                        System.String msgSubject = "Reminder for event " + ObjCGBOCalendarDetail.EventTitle + " " + StartDate + " " + ObjCGBOCalendarDetail.StartTime + " GMT";
                        System.String msgBody = "Reminder for event: " + ObjCGBOCalendarDetail.EventTitle + "\n " + StartDate + " " + ObjCGBOCalendarDetail.StartTime + " GMT" + "  " + ObjCGBOCalendarDetail.EventDescription;
                        //senddate feild required its format to be mm/dd/yyyy h24:mm:ss		
                        //System.String hhmmss = strCurrentDate.Substring(11, (19) - (11));
                        System.String hhmmss = currentDate.ToString("hh:mm:ss");
                        System.String sendDate = currentDateMMDDYYYYString + " " + hhmmss;
                        int sendMailStatus = objMail.SendMailFromCTForms(sessionID, pstrTrialName, loginid, to, msgSubject, msgBody, sendDate);
                    }
                }
                lintReturn = 1;
            }
            catch (Exception ExGenerateRemindersForaTrial)
            {
                AccLogHandler.LogMessage(strTrialName, ExGenerateRemindersForaTrial.ToString());
                throw ExGenerateRemindersForaTrial;
            }
            return lintReturn;
        }


        // Method Name     :: getRepeatFrequencyTimeUnits
        //
        // Input           :: CGBOCalendar objCGBOCalendar,String date	          
        //
        // Output 	       ::  int
        //
        // Return Value    ::  int
        //
        // Process  	   :: This method returns  an int to find the repeat Frequency Time Units.
        //

        private int getRepeatFrequencyTimeUnits(CGBOCalendarRepeat objCGBOCalendarRepeat, System.String date)
        {
            int i = 0;

            try
            {
                string repeatFrequencyTimeUnits = objCGBOCalendarRepeat.RepeatFrequencyTimeUnits;
                string repeatFrequency = objCGBOCalendarRepeat.RepeatFrequency;
                DateTime SelectedDate1 = Convert.ToDateTime(date);
                DateTime StartEventDate1 = Convert.ToDateTime(objCGBOCalendarRepeat.StartEventDate);

                DateTime SelectedDate = Convert.ToDateTime(SelectedDate1.ToShortDateString());
                DateTime StartEventDate = Convert.ToDateTime(StartEventDate1.ToShortDateString());
                if (repeatFrequencyTimeUnits.Equals("day"))
                {
                    i = repeatDayEvent(repeatFrequency, SelectedDate, StartEventDate);
                }
                else if (repeatFrequencyTimeUnits.Equals("Week"))
                {
                    i = repeatWeekEvent(repeatFrequency, SelectedDate, StartEventDate);
                }
                else if (repeatFrequencyTimeUnits.Equals("Month"))
                {
                    i = repeatMonthEvent(repeatFrequency, SelectedDate, StartEventDate);
                }
                else if (repeatFrequencyTimeUnits.Equals("Year"))
                {
                    i = repeatYearEvent(repeatFrequency, SelectedDate, StartEventDate);
                }
                else if (repeatFrequencyTimeUnits.Equals("Mon thru Fri"))
                {
                    i = repeatMonToFri(repeatFrequency, SelectedDate, StartEventDate);
                }
                else if (repeatFrequencyTimeUnits.Equals("Sat and Sun"))
                {
                    i = repeatSatAndSun(repeatFrequency, SelectedDate, StartEventDate);
                }
            }
            catch (System.Exception ExgetRepeatFrequencyTimeUnits)
            {
                AccLogHandler.LogMessage(strTrialName, ExgetRepeatFrequencyTimeUnits.ToString());
                throw ExgetRepeatFrequencyTimeUnits;
            }
            return i;
        }

        public int repeatDayEvent(string repeatFrequency, DateTime SelectedDate, DateTime StartEventDate)
        {
            int i = 1;
            int numOfDays = 0;
            numOfDays = getDayDifference(StartEventDate, SelectedDate);
            if (repeatFrequency.Equals("Every"))
            {
                i = 0;
            }
            else if (repeatFrequency.Equals("EveryOther"))
            {
                if (numOfDays % 2 == 0)
                    i = 0;
                else
                    i = 1;
            }
            else if (repeatFrequency.Equals("EveryThird"))
            {
                if (numOfDays % 3 == 0)
                    i = 0;
                else
                    i = 1;
            }
            else if (repeatFrequency.Equals("EveryFourth"))
            {
                if (numOfDays % 4 == 0)
                    i = 0;
                else
                    i = 1;
            }

            return i;
        }


        public int repeatWeekEvent(string repeatFrequency, DateTime SelectedDate, DateTime StartEventDate)
        {
            int i = 1;
            int numOfDays = 0;
            //checking for every week.
            numOfDays = getDayDifference(StartEventDate, SelectedDate);
            if (repeatFrequency.Equals("Every"))
            {
                if (numOfDays % 7 == 0)
                    i = 0;
                else
                    i = 1;

                //checking for every other 
            }
            else if (repeatFrequency.Equals("EveryOther"))
            {
                if (numOfDays % 14 == 0)
                    i = 0;
                else
                    i = 1;

                //checking for every third 
            }
            else if (repeatFrequency.Equals("EveryThird"))
            {
                if (numOfDays % 21 == 0)
                    i = 0;
                else
                    i = 1;

                //checking for fourth week.
            }
            else if (repeatFrequency.Equals("EveryFourth"))
            {
                if (numOfDays % 28 == 0)
                    i = 0;
                else
                    i = 1;
            }
            return i;
        }


        public int repeatMonthEvent(string repeatFrequency, DateTime SelectedDate, DateTime StartEventDate)
        {
            int i = 1;
            int monthStartEventDate = StartEventDate.Month;
            int monthDate = SelectedDate.Month;
            int yearDate = SelectedDate.Year;
            int yearStartEventDate = StartEventDate.Year;
            int monthDifference = monthDate - monthStartEventDate;
            if (yearDate > yearStartEventDate)
            {
                monthDifference = 12 * (yearDate - yearStartEventDate) - monthStartEventDate + monthDate;
            }
            DateTime newDate = StartEventDate.AddMonths(monthDifference);
            //To check for every month
            if (repeatFrequency.Equals("Every"))
            {
                if (newDate.Equals(SelectedDate))
                    i = 0;
                else
                    i = 1;

                //check for EveryOther month
            }
            else if (repeatFrequency.Equals("EveryOther"))
            {

                if (monthDifference % 2 == 0)
                {
                    if (newDate.Equals(SelectedDate))
                        i = 0;
                    else
                        i = 1;
                }
                else
                    i = 1;

                //for checking every third month.	 	
            }
            else if (repeatFrequency.Equals("EveryThird"))
            {

                if (monthDifference % 3 == 0)
                {
                    if (newDate.Equals(SelectedDate))
                        i = 0;
                    else
                        i = 1;

                }
                else
                    i = 1;

                //for checking every fourth month.	
            }
            else if (repeatFrequency.Equals("EveryFourth"))
            {

                if (monthDifference % 4 == 0)
                {
                    if (newDate.Equals(SelectedDate))
                        i = 0;
                    else
                        i = 1;

                }
                else
                    i = 1;
            }
            return i;
        }


        public int repeatYearEvent(string repeatFrequency, DateTime SelectedDate, DateTime StartEventDate)
        {
            int i = 1;
            int monthStartEventDate = StartEventDate.Month;
            int monthDate = SelectedDate.Month;

            int yearStartEventDate = StartEventDate.Year;
            int yearDate = SelectedDate.Year;

            int monthDifference = monthDate - monthStartEventDate;
            int yearDifference = yearDate - yearStartEventDate;

            int difference = (yearDifference * 12) + monthDifference;

            DateTime newDate = StartEventDate.AddMonths(difference);

            //checking for every year
            if (repeatFrequency.Equals("Every"))
            {
                if (difference % 12 == 0)
                {
                    if (newDate.Equals(SelectedDate))
                        i = 0;
                    else
                        i = 1;
                }
                else
                    i = 1;

                //checking for every other year.	 
            }
            else if (repeatFrequency.Equals("EveryOther"))
            {
                if (difference % 24 == 0)
                {
                    if (newDate.Equals(SelectedDate))
                        i = 0;
                    else
                        i = 1;
                }
                else
                    i = 1;

                //checking for every third year	
            }
            else if (repeatFrequency.Equals("EveryThird"))
            {
                if (difference % 36 == 0)
                {
                    if (newDate.Equals(SelectedDate))
                        i = 0;
                    else
                        i = 1;
                }
                else
                {
                    i = 1;
                }
                //checking for every fourth	year.
            }
            else if (repeatFrequency.Equals("EveryFourth"))
            {
                if (difference % 48 == 0)
                {
                    if (newDate.Equals(SelectedDate))
                        i = 0;
                    else
                        i = 1;
                }
                else
                {
                    i = 1;
                }
            }
            return i;
        }


        public int repeatMonToFri(string repeatFrequency, DateTime SelectedDate, DateTime StartEventDate)
        {
            int i = 1;
            DateTime CurrentDate = SelectedDate;
            System.DateTime utilStartEventDate;
            utilStartEventDate = StartEventDate;
            System.DateTime calendarStartEventDate;
            calendarStartEventDate = utilStartEventDate;
            int intStartEventDate = (int)calendarStartEventDate.DayOfWeek;
            int dayDifference = (7 - intStartEventDate);
            calendarStartEventDate.AddDays((int)CurrentDate.DayOfWeek + dayDifference);
            DateTime saturdayUtilDate = calendarStartEventDate;
            DateTime saturdayStartEventDate = saturdayUtilDate;
            calendarStartEventDate.AddDays((int)CurrentDate.DayOfWeek - 6);
            DateTime sundayPreviousUtilDate = calendarStartEventDate;
            DateTime sundayPreviousStartEventDate = sundayPreviousUtilDate;
            calendarStartEventDate.AddDays((int)CurrentDate.DayOfWeek + 6);
            DateTime sundayNextUtilDate = calendarStartEventDate;
            DateTime sundayNextStartEventDate = sundayNextUtilDate;

            int numOfDays = getDayDifference(sundayNextStartEventDate, SelectedDate);
            int weekDay = 0;
            weekDay = (int)CurrentDate.DayOfWeek;
            if (repeatFrequency.Equals("Every"))
            {
                if (weekDay != 0 && weekDay != 6)
                {
                    i = 0;
                }
                else
                {
                    i = 1;
                }
            }
            else if (repeatFrequency.Equals("EveryOther"))
            {
                if (weekDay != 0 && weekDay != 6)
                {
                    if (numOfDays % 14 == 8 || numOfDays % 14 == 9 || numOfDays % 14 == 10 || numOfDays % 14 == 11 || numOfDays % 14 == 12)
                    {
                        i = 0;
                    }
                    else
                    {
                        i = 1;
                    }
                }
            }
            else if (repeatFrequency.Equals("EveryThird"))
            {
                if (weekDay != 0 && weekDay != 6)
                {
                    if (numOfDays % 21 == 15 || numOfDays % 21 == 16 || numOfDays % 21 == 17 || numOfDays % 21 == 18 || numOfDays % 21 == 19)
                    {
                        i = 0;
                    }
                    else
                    {
                        i = 1;
                    }
                }
            }
            else if (repeatFrequency.Equals("EveryFourth"))
            {
                if (weekDay != 0 && weekDay != 6)
                {
                    if (numOfDays % 28 == 22 || numOfDays % 28 == 23 || numOfDays % 28 == 24 || numOfDays % 28 == 25 || numOfDays % 28 == 26)
                    {
                        i = 0;
                    }
                    else
                    {
                        i = 1;
                    }
                }
            }
            return i;
        }


        public int repeatSatAndSun(string repeatFrequency, DateTime SelectedDate, DateTime StartEventDate)
        {
            int i = 1;

            int intStartEventDate = (int)StartEventDate.DayOfWeek;
            int dayDifference = (7 - intStartEventDate);
            int numOfDays = 0;
            numOfDays = getDayDifference(StartEventDate, SelectedDate);
            numOfDays = numOfDays - dayDifference;
            int weekDay = 0;
            weekDay = (int)SelectedDate.DayOfWeek;
            if (repeatFrequency.Equals("Every"))
            {
                if (weekDay == 0 || weekDay == 6)
                {
                    i = 0;
                }
                else
                {
                    i = 1;
                }
            }
            else if (repeatFrequency.Equals("EveryOther"))
            {
                if (weekDay == 0 || weekDay == 6)
                {
                    if (numOfDays % 14 == 0 || numOfDays % 14 == 13)
                    {
                        i = 0;
                    }
                    else
                    {
                        i = 1;
                    }
                }
            }
            else if (repeatFrequency.Equals("EveryThird"))
            {
                if (weekDay == 0 || weekDay == 6)
                {
                    if (numOfDays % 21 == 0 || numOfDays % 21 == 20)
                    {
                        i = 0;
                    }
                    else
                    {
                        i = 1;
                    }
                }
            }
            else if (repeatFrequency.Equals("EveryFourth"))
            {
                if (weekDay == 0 || weekDay == 6)
                {
                    if (numOfDays % 28 == 0 || numOfDays % 28 == 27)
                    {
                        i = 0;
                    }
                    else
                    {
                        i = 1;
                    }
                }
            }
            return i;
        }

        // Method Name     :: getDayDifference  
        //
        // Input           :: String EventId		          
        //
        // Output 	       ::  integer
        //
        // Return Value    ::  Integer
        //
        // Process  	   :: This method returns  the number of days between two Dates.
        //
        public int getDayDifference(DateTime startEventDate, DateTime SelectedDate)
        {
            int numOfDays = 0;
            System.TimeSpan span = SelectedDate - startEventDate;
            numOfDays = Convert.ToInt32(span.TotalDays);
            return numOfDays;
        }




        private int getDifferenceOfMonths(System.String StartEventDate, System.String date)
        {
            System.String monthStartEventDate = StartEventDate.Substring(0, (2) - (0));
            System.String monthDate = date.Substring(0, (2) - (0));
            int intMonthStartEventDate = System.Int32.Parse(monthStartEventDate);
            int intMonthDate = System.Int32.Parse(monthDate);

            System.String yearStartEventDate = StartEventDate.Substring(6, (10) - (6));
            System.String yearDate = date.Substring(6, (10) - (6));
            int intYearStartEventDate = System.Int32.Parse(yearStartEventDate);
            int intYearDate = System.Int32.Parse(yearDate);

            int yearDifference = intYearDate - intYearStartEventDate;

            int monthDifference = ((intYearDate * 12) + intMonthDate) - ((intYearStartEventDate * 12) + intMonthStartEventDate);

            return monthDifference;
        }


        // Method Name     :: addMonth  
        //
        // Input           :: String startEventDate,int i      
        //
        // Output 	       ::  String
        //
        // Return Value    ::  String
        //
        // Process  	   :: This method adds the consecutive month.
        //

        private System.String addMonth(System.String startEventDate, int i)
        {
            System.String stringDate = "";

            try
            {
                //initialising the values.
                int day2 = 0;
                int month2 = 0;
                int year2 = 0;


                System.String strMonth1 = startEventDate.Substring(0, (2) - (0));
                System.String strDay1 = startEventDate.Substring(3, (5) - (3));
                System.String strYear1 = startEventDate.Substring(6, (10) - (6));

                int month1 = System.Int32.Parse(strMonth1);
                int day1 = System.Int32.Parse(strDay1);
                int year1 = System.Int32.Parse(strYear1);

                //To add the no. of months.
                month2 = month1 + i;
                int n = month2 / 12;
                month2 = month2 - (n * 12);
                year2 = year1 + n;
                day2 = day1;

                switch (month2)
                {

                    case 2:
                        if (day1 < 29)
                        {
                            day2 = day1;
                        }
                        else
                        {
                            if ((year2 % 4 == 0 && year2 % 100 != 0) || year2 % 400 == 0)
                            {
                                day2 = 29;
                            }
                            else
                            {
                                day2 = 28;
                            }
                        }
                        break;

                    case 4:
                    case 6:
                    case 9:
                    case 11:
                        if (day1 == 31)
                        {
                            day2 = 30;
                        }
                        else
                        {
                            day2 = day1;
                        }
                        break;


                    default:
                        day2 = day1;
                        break;

                }


                System.String month = "";
                System.String day = "";
                if (month2 < 10)
                {
                    month = "0" + month2;
                }
                else
                {
                    month = "" + month2;
                }

                if (day2 < 10)
                {
                    day = "0" + day2;
                }
                else
                {
                    day = "" + day2;
                }

                stringDate = month + "/" + day + "/" + year2;
            }
            catch (System.Exception e)
            {
                //System.out.println("BP108 CALENDAREXE->" +e.toString());
            }
            return stringDate;
        }



    }
}