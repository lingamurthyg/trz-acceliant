/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TaskRecurrence
File Name : CGDBTaskDetails.cs
Type : Business Object 
Description : This class is used to get and set task detials
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 28-May-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/

using System;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.Reflection;
using System.IO;
using System.Text;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.TaskRecurrence
{
    public class CGTaskInterface
    {
        
        private System.String strTrialName;
        private System.String currentDate;
        private System.DateTime utilCurrentDate;
        private CGBPTask objCGBPTask;
        private CGBOTaskMaster objCGBOTaskMaster;
        private System.EnterpriseServices.ContextUtil context;

        public CGTaskInterface()
        {
        }

        public virtual int GenerateTaskReminders(string pstrTrialNames)
        {
            System.String SpecificTrialName = string.Empty;
            int lintReminderREsult = 0;
            try
            {
                //SupportClass.Tokenizer tokenTrial = new SupportClass.Tokenizer(trialNames, ";");
                SupportClass.Tokenizer tokenTrial = new SupportClass.Tokenizer(pstrTrialNames, ",");

                while (tokenTrial.HasMoreTokens())
                {
                    SpecificTrialName = tokenTrial.NextToken();

                    try
                    {
                        lintReminderREsult = GenerateRemindersForaTrial(SpecificTrialName);
                    }
                    catch (System.Exception e)
                    {
                    }
                }
            }
            catch (System.Exception ExGenerateTaskReminders)
            {
                AccLogHandler.LogMessage(SpecificTrialName, ExGenerateTaskReminders.ToString());
                return 0;
            }
            return 1;
        }


        private int GenerateRemindersForaTrial(System.String TrialName)
        {
            try
            {
                strTrialName = TrialName; //trial name being passed
                objCGBPTask = new CGBPTask(strTrialName);
                currentDate = objCGBPTask.CurrentDate;
                utilCurrentDate = Convert.ToDateTime(currentDate);
                repeatTasks();
                return 1;
            }
            catch (System.Exception ExGenerateRemindersForaTrial)
            {
                AccLogHandler.LogMessage(strTrialName, ExGenerateRemindersForaTrial.ToString());
                return 0;
            }
        }
        // end of main()

        internal virtual void repeatTasks()
        {
            int rtnType;
            int taskid;
            System.Collections.IEnumerator enumRepeatableTasks;
            System.Collections.ArrayList assigneeloginid = new System.Collections.ArrayList();

            try
            {
                System.Collections.ArrayList vRepeatableTask = objCGBPTask.getRepeatableTasks(currentDate);
                if (vRepeatableTask.Count == 0)
                    return;
                else
                    enumRepeatableTasks = vRepeatableTask.GetEnumerator();

                while (enumRepeatableTasks.MoveNext())
                {
                    objCGBOTaskMaster = (CGBOTaskMaster)enumRepeatableTasks.Current;

                    if (shouldRepeatToday(objCGBOTaskMaster))
                    {
                        objCGBOTaskMaster.Datesent = Convert.ToDateTime(currentDate);
                        objCGBOTaskMaster.Datecreated = Convert.ToDateTime(currentDate);
                        objCGBOTaskMaster.Acknowledge = 0;
                        objCGBOTaskMaster.Repeatfrequency = null;
                        objCGBOTaskMaster.Repeatfrequencytimeunits = null;
                        objCGBOTaskMaster.Repeatuntildate = System.DateTime.MinValue;
                        assigneeloginid = objCGBPTask.getListOfAssignees(objCGBOTaskMaster.Taskid);
                        if (assigneeloginid != null)
                        {
                            rtnType = objCGBPTask.sendTask(objCGBOTaskMaster, assigneeloginid);
                        }
                        // end of assigneeloginid != null
                    }
                    // end of shouldRepeatToday loop
                }
                // end of while loop
            }
            catch (System.Runtime.InteropServices.COMException ExRepeatTaskCom)
            {
                AccLogHandler.LogMessage(strTrialName, ExRepeatTaskCom.ToString());
                throw ExRepeatTaskCom;
            }
            catch (System.Exception ExRepeatTask)
            {
                AccLogHandler.LogMessage(strTrialName, ExRepeatTask.ToString());
                throw ExRepeatTask;
            }
        }
        // end of repeatTasks()  	

        internal virtual bool shouldRepeatToday(CGBOTaskMaster objCGBOTaskMaster)
        {
            int count = 0;
            System.DateTime repeatDate;
            System.String repeatfrequency = objCGBOTaskMaster.Repeatfrequency;
            System.String repeatfrequencytimeunits = objCGBOTaskMaster.Repeatfrequencytimeunits;
            System.DateTime datesent = objCGBOTaskMaster.Datesent;
            System.DateTime tempDateSent = datesent;
            System.DateTime duedate = objCGBOTaskMaster.Duedate;

            if (repeatfrequency.Equals("Every"))
                count = 1;
            else if (repeatfrequency.Equals("Every 2"))
                count = 2;
            else if (repeatfrequency.Equals("Every 3"))
                count = 3;

            if (repeatfrequencytimeunits.Equals("Day"))
                count *= 1;
            else if (repeatfrequencytimeunits.Equals("Week"))
                count *= 7;
            try
            {
                int loop = 0;
                do
                {
                    loop++;
                    if (repeatfrequencytimeunits.Equals("Month"))
                        repeatDate = addMonth(datesent, count);
                    else
                        repeatDate = addDay(datesent, count);
                    repeatDate = Convert.ToDateTime(((repeatDate.Month - 1) + 1) + "/" + repeatDate.Day + "/" + ((repeatDate.Year - 1900) + 1900));
                    if (repeatDate.Equals(utilCurrentDate))
                    {
                        if (duedate != System.DateTime.MinValue)
                        {
                            if (repeatfrequencytimeunits.Equals("Month"))
                                duedate = addMonth(duedate, count * loop);
                            else
                                duedate = addDay(duedate, count * loop);

                            objCGBOTaskMaster.Duedate = duedate;
                        }
                        System.DateTime currentDateLowerForComparision = Convert.ToDateTime(currentDate);
                        string currentDateLowerString = String.Format("{0:MM/dd/yyyy HH:mm:ss}", currentDateLowerForComparision);
                        System.DateTime currentDateUpperForComparision = System.DateTime.Parse(currentDate);
                        currentDateUpperForComparision = currentDateUpperForComparision.AddMinutes((currentDateUpperForComparision.Minute * -1) + currentDateUpperForComparision.Minute + 30);
                        string currentDateUpperString = String.Format("{0:MM/dd/yyyy HH:mm:ss}", currentDateUpperForComparision);

                        int dateSentHours = 0;
                        dateSentHours = tempDateSent.Hour;


                        System.DateTime dateUpper = System.DateTime.Parse(currentDateUpperString);
                        int dateUpperHours = dateUpper.Hour;
                        int dateUpperMinutes = dateUpper.Minute;


                        System.DateTime dateLower = System.DateTime.Parse(currentDateLowerString);
                        int dateLowerHours = dateLower.Hour;
                        int dateLowerMinutes = dateLower.Minute;

                        if (dateUpperHours == 0 && dateLowerHours != 0)
                        {
                            dateUpperHours = 24;
                            //dateSentHours  = 24;
                        }

                        int dateUpperTotalMinutes = (dateUpperHours * 60) + dateUpperMinutes;
                        int dateLowerTotalMinutes = (dateLowerHours * 60) + dateLowerMinutes;

                        int dateSentMinutes = tempDateSent.Minute;
                        int dateSentTotalMinutes = (dateSentHours * 60) + dateSentMinutes;

                        if ((dateSentTotalMinutes >= dateLowerTotalMinutes) && (dateSentTotalMinutes < dateUpperTotalMinutes))
                        {

                            return true;
                        }
                        else
                        {

                            return false;
                        }
                    }
                    datesent = repeatDate;
                }
                while ((repeatDate < utilCurrentDate));
            }
            catch (System.Exception ExShouldRepeatToday)
            {
                AccLogHandler.LogMessage(strTrialName, ExShouldRepeatToday.ToString());
                throw ExShouldRepeatToday;
            }
            return false;
        }
        // end of shouldRepeatToday()

        internal virtual System.DateTime addDay(System.DateTime date, int days)
        {
            long longDays = days * (24 * 60 * 60 * 1000); // time in miliseconds
            date = date.AddTicks((date.Hour * -1) + ((date.Ticks - 621355968000000000) / 10000) - (long)System.TimeZone.CurrentTimeZone.GetUtcOffset(date).TotalMilliseconds + longDays * 10000 + 621355968000000000);
            return date;
        }
        // end of addDay()

        internal virtual System.DateTime addMonth(System.DateTime date, int months)
        {
            int myDay2 = 0;
            int myMonth2 = 0;
            int myYear2 = 0;

            System.Globalization.Calendar objCalendar = new System.Globalization.GregorianCalendar();
            SupportClass.CalendarManager.manager.SetDateTime(objCalendar, date);

            if (objCalendar != null)
                System.Runtime.InteropServices.Marshal.ReleaseComObject(objCalendar);

            int myMonth1 = SupportClass.CalendarManager.manager.Get(objCalendar, SupportClass.CalendarManager.MONTH) + 1;
            int myDay1 = SupportClass.CalendarManager.manager.Get(objCalendar, SupportClass.CalendarManager.DAY_OF_MONTH);
            int myYear1 = SupportClass.CalendarManager.manager.Get(objCalendar, SupportClass.CalendarManager.YEAR);

            myMonth2 = myMonth1 + months;
            int n = myMonth2 / 12;
            myMonth2 = myMonth2 - n * 12;
            myYear2 = myYear1 + n;
            myDay2 = myDay1;

            switch (myMonth2)
            {

                case 2:
                    if (myDay1 < 29)
                        myDay2 = myDay1;
                    else
                    {
                        if ((myYear2 % 4 == 0 && myYear2 % 100 != 0) || myYear2 % 400 == 0)
                            myDay2 = 29;
                        else
                            myDay2 = 28;
                    }
                    break;

                case 4:
                case 6:
                case 9:
                case 11:
                    if (myDay1 == 31)
                        myDay2 = 30;
                    else
                        myDay2 = myDay1;
                    break;

                default:
                    myDay2 = myDay1;
                    break;

            }

            try
            {
                date = Convert.ToDateTime(myMonth2 + "/" + myDay2 + "/" + myYear2);
            }
            catch (System.Exception ExaddMonth)
            {
                AccLogHandler.LogMessage(strTrialName, ExaddMonth.ToString());
                throw ExaddMonth;
            }

            return date;
        }
        // end of addMonth()
    }
}