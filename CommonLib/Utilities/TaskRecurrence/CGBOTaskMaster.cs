/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TaskRecurrence
File Name : CGBOTaskMaster.cs
Type : Business Object 
Description : This class provides the Business Object for TaskMaster table. 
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
    class CGBOTaskMaster
    {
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
        virtual internal System.String Comments
        {
            get
            {
                return comments;
            }

            set
            {
                this.comments = value;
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
        virtual internal int Acknowledge
        {
            get
            {
                return acknowledge;
            }

            set
            {
                this.acknowledge = value;
            }

        }
        virtual internal System.String Repeatfrequency
        {
            get
            {
                return repeatfrequency;
            }

            set
            {
                this.repeatfrequency = value;
            }

        }
        virtual internal System.String Repeatfrequencytimeunits
        {
            get
            {
                return repeatfrequencytimeunits;
            }

            set
            {
                this.repeatfrequencytimeunits = value;
            }

        }
        virtual internal System.DateTime Repeatuntildate
        {
            get
            {
                return repeatuntildate;
            }

            set
            {
                this.repeatuntildate = value;
            }

        }
        virtual internal System.String Receivertype
        {
            get
            {
                return receivertype;
            }

            set
            {
                this.receivertype = value;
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
        private int taskid;
        private System.DateTime datesent;
        private System.String taskname;
        private System.String comments;
        private System.DateTime duedate;
        private System.String priority;
        private int acknowledge;
        private System.String repeatfrequency;
        private System.String repeatfrequencytimeunits;
        private System.DateTime repeatuntildate;
        private System.String receivertype;
        private System.DateTime datecreated;
        private System.String assignerloginid;

        internal CGBOTaskMaster()
        {
            this.taskid = 0;
            ////this.datesent = null; Commented by SGS
            this.datesent = System.DateTime.MinValue;
            this.taskname = "";
            this.comments = "";
            ////this.duedate = null; Commented by SGS
            this.duedate = System.DateTime.MinValue;
            this.priority = "";
            this.acknowledge = 0;
            this.repeatfrequency = "";
            this.repeatfrequencytimeunits = "";
            ////this.repeatuntildate = null; Commented by SGS
            this.repeatuntildate = System.DateTime.MinValue;
            this.receivertype = "";
            ////this.datecreated = null; Commented by SGS
            this.datecreated = System.DateTime.MinValue;
            this.assignerloginid = "";
        }

        internal CGBOTaskMaster(int taskid, System.DateTime datesent, System.String taskname, System.String comment, System.DateTime duedate, System.String priority, int acknowledge, System.String repeatfrequency, System.String repeatfrequencytimeunits, System.DateTime repeatuntildate, System.String receivertype, System.DateTime datecreated, System.String assignerloginid)
        {
            this.taskid = taskid;
            this.datesent = datesent;
            this.taskname = taskname;
            this.comments = comments;
            this.duedate = duedate;
            this.priority = priority;
            this.acknowledge = acknowledge;
            this.repeatfrequency = repeatfrequency;
            this.repeatfrequencytimeunits = repeatfrequencytimeunits;
            this.repeatuntildate = repeatuntildate;
            this.receivertype = receivertype;
            this.datecreated = datecreated;
            this.assignerloginid = assignerloginid;
        }


























    }
}