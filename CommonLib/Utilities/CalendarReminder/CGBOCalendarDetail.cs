/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : CalendarReminder
File Name : CGBOCalendarDetail.cs
Type : Business Object 
Description : This class is used to get and set calendar detail values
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
namespace Acceliant.CalendarReminder
{
    public class CGBOCalendarDetail
    {
        virtual public System.String LogInId
        {
            //To reurn the logInId

            get
            {
                return logInId;
            }

        }
        virtual public System.String EventTitle
        {
            //To get the EventTitle

            get
            {
                return EventTitle_Renamed_Field;
            }

        }
        virtual public System.String StartEventDate
        {
            //To get the StartEventDate

            get
            {
                return StartEventDate_Renamed_Field;
            }

        }
        virtual public System.String StartTime
        {
            //To get StartTime

            get
            {
                return StartTime_Renamed_Field;
            }

        }
        virtual public int Duration
        {
            //To get Duration

            get
            {
                return Duration_Renamed_Field;
            }

        }
        virtual public System.String EventDescription
        {
            //To get EventDescription

            get
            {
                return EventDescription_Renamed_Field;
            }

        }
        private System.String logInId;
        private System.String EventTitle_Renamed_Field;
        private System.String StartEventDate_Renamed_Field;
        private System.String StartTime_Renamed_Field;
        private int Duration_Renamed_Field;
        private System.String EventDescription_Renamed_Field;

        //constructor for CGBOCalendarDetail
        public CGBOCalendarDetail(System.String logInId, System.String EventTitle, System.String StartEventDate, System.String StartTime, int Duration, System.String EventDescription)
        {

            this.logInId = logInId;
            this.EventTitle_Renamed_Field = EventTitle;
            this.StartEventDate_Renamed_Field = StartEventDate;
            this.StartTime_Renamed_Field = StartTime;
            this.Duration_Renamed_Field = Duration;
            this.EventDescription_Renamed_Field = EventDescription;
        }








    }
}