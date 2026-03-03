/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TaskRecurrence
File Name : CGBOChecklistDetails.cs
Type : Business Object 
Description : This class provides the Business Object for ChecklistDetails table. 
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
namespace Acceliant.TaskRecurrence
{
    class CGBOChecklistDetails
    {
        virtual internal System.String Loginid
        {
            get
            {
                return loginid;
            }

            set
            {
                this.loginid = value;
            }

        }
        virtual internal int Checklistid
        {
            get
            {
                return checklistid;
            }

            set
            {
                this.checklistid = value;
            }

        }
        virtual internal int OriginalChecklistid
        {
            get
            {
                return originalchecklistid;
            }

            set
            {
                this.originalchecklistid = value;
            }

        }
        virtual internal int Taskid
        {
            get
            {
                return taskid;
            }

            set
            {
                this.taskid = value;
            }

        }
        virtual internal System.String Assigneeloginid
        {
            get
            {
                return assigneeloginid;
            }

            set
            {
                this.assigneeloginid = value;
            }

        }
        virtual internal System.String Assignerloginid
        {
            get
            {
                return assignerloginid;
            }

            set
            {
                this.assignerloginid = value;
            }

        }
        virtual internal System.String Taskname
        {
            get
            {
                return taskname;
            }

            set
            {
                this.taskname = value;
            }

        }
        virtual internal System.DateTime Duedate
        {
            get
            {
                return duedate;
            }

            set
            {
                this.duedate = value;
            }

        }
        virtual internal System.String Completedby
        {
            get
            {
                return completedby;
            }

            set
            {
                this.completedby = value;
            }

        }
        virtual internal System.String Status
        {
            get
            {
                return status;
            }

            set
            {
                this.status = value;
            }

        }
        virtual internal System.String Taskprogress
        {
            get
            {
                return taskprogress;
            }

            set
            {
                this.taskprogress = value;
            }

        }
        virtual internal System.DateTime Datecreated
        {
            get
            {
                return datecreated;
            }

            set
            {
                this.datecreated = value;
            }

        }
        virtual internal System.String Priority
        {
            get
            {
                return priority;
            }

            set
            {
                this.priority = value;
            }

        }
        virtual internal System.DateTime Datesent
        {
            get
            {
                return datesent;
            }

            set
            {
                this.datesent = value;
            }

        }
        private System.String loginid;
        private int checklistid;
        private int originalchecklistid;
        private int taskid;
        private System.String assigneeloginid;
        private System.String assignerloginid;
        private System.String taskname;
        private System.DateTime duedate;
        private System.String completedby;
        private System.String status;
        private System.String taskprogress;
        private System.DateTime datecreated;
        private System.String priority;
        private System.DateTime datesent;

        internal CGBOChecklistDetails()
        {
            this.loginid = "";
            this.checklistid = 0;
            this.originalchecklistid = 0;
            this.taskid = 0;
            this.assigneeloginid = "";
            this.assignerloginid = "";
            this.taskname = "";
            ////this.duedate = null; Commented by SGS
            this.duedate = System.DateTime.MinValue;
            this.completedby = "";
            this.status = "0";
            this.taskprogress = "";
            ////this.datecreated = null; Commented by SGS
            this.datecreated = System.DateTime.MinValue;
            this.priority = "";
            ////this.datesent = null; Commented by SGS
            this.datesent = System.DateTime.MinValue;


        }

        internal CGBOChecklistDetails(System.String loginid, int checklistid, int originalchecklistid, int taskid, System.String assigneeloginid, System.String assignerloginid, System.String taskname, System.DateTime duedate, System.String completedby, System.String status, System.String taskprogress, System.DateTime datecreated, System.String priority, System.DateTime datesent)
        {
            this.loginid = loginid;
            this.checklistid = checklistid;
            this.originalchecklistid = originalchecklistid;
            this.taskid = taskid;
            this.assigneeloginid = assigneeloginid;
            this.assignerloginid = assignerloginid;
            this.taskname = taskname;
            this.duedate = duedate;
            this.completedby = completedby;
            this.status = status;
            this.taskprogress = taskprogress;
            this.datecreated = datecreated;
            this.priority = priority;
            this.datesent = datesent;
        }




























    }
}