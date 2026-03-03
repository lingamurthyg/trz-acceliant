/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TaskRecurrence
File Name : CGBOTaskDetails.cs
Type : Business Object 
Description : This class provides the Business Object for TaskDetails table. 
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
    class CGBOTaskDetails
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
        private int taskid;
        private System.String assigneeloginid;

        internal CGBOTaskDetails()
        {
            this.taskid = 0;
            this.assigneeloginid = "";
        }

        internal CGBOTaskDetails(int taskid, System.String assigneeloginid)
        {
            this.taskid = taskid;
            this.assigneeloginid = assigneeloginid;
        }




    }
}