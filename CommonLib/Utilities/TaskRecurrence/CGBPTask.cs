/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TaskRecurrence
File Name : CGBPTask.cs
Type : Business Object 
Description : This class provides the Business Process Object for Tasks (TaskMaster table).  
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 27-May-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/

using System;
using Acceliant.LogHandler;
namespace Acceliant.TaskRecurrence
{
    class CGBPTask
    {
        virtual internal System.String CurrentDate
        {
            // end of sendTask()
            get
            {
                /*
                * Methodname : getCurrentDate 
                * MethodType : package (or friendly)
                *  
                * Parameter list :
                * Type		Name		Description
                * 
                * Return Value : 
                * Type		Description
                * String	returns current date in mm/dd/yyyy format
                *
                * Process:
                *    gets the date in MM/DD/YYYY format from the util date
                */

                System.DateTime utildate = System.DateTime.UtcNow;
                System.String temp = String.Format("{0:MM/dd/yyyy HH:mm:ss}", utildate);
                return temp; //Current Date in MM/DD/YYYY format
            }

        }
        private CGDBTaskMaster objCGDBTaskMaster;
        private CGDBChecklistDetails objCGDBChecklistDetails;
        //UPGRADE_ISSUE: Class 'java.text.SimpleDateFormat' was not converted. 'ms-help://MS.VSCC.2003/commoner/redir/redirect.htm?keyword="jlca1000_javatextSimpleDateFormat"'
        ////private java.text.SimpleDateFormat sdfdate;
        private System.String strTrialName;

        internal CGBPTask(System.String strTrialName)
        {
            this.strTrialName = strTrialName;
        }

        internal virtual System.Collections.ArrayList getOverDueTasks(System.String currentDate)
        {
            /*
            * Methodname : getOverDueTasks 
            * MethodType : package (or friendly)
            *  
            * Parameter list :
            * Type		Name		Description
            * String	currentDate todays date in MM/DD/YYYY format
            *
            * Return Value : 
            * Type		Description
            * Vector	vector of CGBOChecklistDetails (all overdue tasks)
            *
            * Process:
            *    	calls DB object    
            */

            objCGDBChecklistDetails = new CGDBChecklistDetails(strTrialName);
            return objCGDBChecklistDetails.getOverDueTasks(currentDate);
        }
        // end of getOverDueTasks()

        internal virtual System.Collections.ArrayList getRepeatableTasks(System.String currentDate)
        {
            /*
            * Methodname : getRepeatableTasks 
            * MethodType : package (or friendly)
            *  
            * Parameter list :
            * Type		Name		Description
            * String	currentDate todays date in MM/DD/YYYY format
            *
            * Return Value : 
            * Type			Description
            * Vector		Vector of CGBOTaskMaster - contains all repeatable tasks
            *
            * Process:
            *    calls DB object    
            */

            objCGDBTaskMaster = new CGDBTaskMaster(strTrialName);
            return objCGDBTaskMaster.getRepeatableTasks(currentDate);
        }

        internal virtual System.Collections.ArrayList getListOfAssignees(int taskid)
        {
            CGDBTaskDetails objCGDBTaskDetails = new CGDBTaskDetails(strTrialName);
            return objCGDBTaskDetails.getListOfAssignees(taskid);
        }

        internal virtual int sendTask(CGBOTaskMaster objCGBOTaskMaster, System.Collections.ArrayList assigneeloginid)
        {

            int rtnType = 0;
            CGDBTaskDetails objCGDBTaskDetails;

            try
            {
                objCGDBTaskMaster = new CGDBTaskMaster(strTrialName);

                rtnType = objCGDBTaskMaster.updateDateCreated(objCGBOTaskMaster.Taskid, objCGBOTaskMaster.Datecreated);
                if (rtnType != 1)
                {
                    //SupportClass.TransactionManager.manager.RollBack(con);
                    return -3; //update original task (datecreated) failed
                }

                int taskid = objCGDBTaskMaster.addTask(objCGBOTaskMaster);
                if (taskid == 0)
                {
                    //SupportClass.TransactionManager.manager.RollBack(con);
                    return -1; //Insert into TaskMaster failed
                }
                else
                {
                    objCGBOTaskMaster.Taskid = taskid;
                    objCGDBTaskDetails = new CGDBTaskDetails(strTrialName);
                    if (objCGDBTaskDetails.addRecipients(taskid, assigneeloginid) == -1)
                    {
                        //SupportClass.TransactionManager.manager.RollBack(con);
                        return -1; //Insert into TaskDetails failed
                    }

                    objCGDBChecklistDetails = new CGDBChecklistDetails(strTrialName);

                    //loginid = assigneeloginid for inbox entry
                    //loginid = assignerloginid for outbox entry
                    if (objCGDBChecklistDetails.sendTask(objCGBOTaskMaster, assigneeloginid) == 0)
                    {
                        //SupportClass.TransactionManager.manager.Commit(con);
                        return 0; //successful
                    }
                    else
                    {
                        //SupportClass.TransactionManager.manager.RollBack(con);
                        return -2; //Insert into Inbox/Outbox failed				
                    }
                }
            }
            catch (System.Exception ExSendTask)
            {
                AccLogHandler.LogMessage(strTrialName, "Failed to assign Task and the error message  is " + ExSendTask.ToString());
                System.String TimeStamp = CurrentDate;
                throw ExSendTask;
            }
        }

        internal virtual System.String replaceSingleQuotes(System.String oldValue)
        {
            int i = -1, count = 0, length = 0;
            if (oldValue.Equals("") || oldValue == null)
                return oldValue;
            System.Text.StringBuilder newValue = new System.Text.StringBuilder(oldValue);
            length = oldValue.Length;
            while (i < length)
            {
                i = oldValue.IndexOf("'", i + 1);
                if (i == -1)
                    break;
                else
                    newValue.Insert(i + count++, '\'');
            }

            return newValue.ToString();
        }
        // end of replaceSingleQuotes
    }
    // end of CGBPTask class
}