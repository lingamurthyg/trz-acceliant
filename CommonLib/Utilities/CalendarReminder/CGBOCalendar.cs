/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : CalendarReminder
File Name : CGBOCalendar.cs
Type : Business Object 
Description : This class is used to get and set calendar values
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
    public class CGBOCalendar
    {
        virtual public int EventId
        {
            //To get the EventId

            get
            {
                return EventId_Renamed_Field;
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
        virtual public int RemindTime
        {
            //To get RemindTime

            get
            {
                return RemindTime_Renamed_Field;
            }

        }
        private int EventId_Renamed_Field;
        private System.String StartEventDate_Renamed_Field;
        private System.String StartTime_Renamed_Field;
        private int RemindTime_Renamed_Field;


        //constructor for CGBOCalendar
        public CGBOCalendar(int EventId, System.String StartEventDate, System.String StartTime, int RemindTime)
        {
            this.EventId_Renamed_Field = EventId;
            this.StartEventDate_Renamed_Field = StartEventDate;
            this.StartTime_Renamed_Field = StartTime;
            this.RemindTime_Renamed_Field = RemindTime;
        }








    }
}