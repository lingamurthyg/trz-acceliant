/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TaskRecurrence
File Name : CGDBTaskMaster.cs
Type : Business Object 
Description : This class is used to get and set task master
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 27-May-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/

using System;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
namespace Acceliant.TaskRecurrence
{
    class CGDBTaskMaster
    {
        private int taskid;
        private System.String query, insertdate, temp;
        private System.DateTime utildate;
        private System.Data.Odbc.OdbcConnection con;
        private System.String strTrialName;
        private CGBOTaskMaster objCGBOTaskMaster;

        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        // This is the  constructor for the interface class the file is opened
        // after the debug flag is checked. And message written into it.

        internal CGDBTaskMaster(System.String strTrialName)
        {
            this.strTrialName = strTrialName;
            objCGBOTaskMaster = new CGBOTaskMaster();
        }
        // end of constructor CGDBTaskMaster(Connection con, String strTrialName)

        internal virtual System.Collections.ArrayList getRepeatableTasks(System.String currentDate)
        {
            System.String temp = "";
            System.Collections.ArrayList vTasks = new System.Collections.ArrayList();
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(this.strTrialName);
                IDbConnection connection = objDBHelper.GetConnObject();
                IDataReader rs = null;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    query = "select taskid, NVL(TO_CHAR(datesent,'MM/DD/YYYY HH24:mi:ss'),'null'), taskname, comments, NVL(TO_CHAR(duedate,'MM/DD/YYYY HH24:mi:ss'),'null'), priority, acknowledge, repeatfrequency, repeatfrequencytimeunits, NVL(TO_CHAR(repeatuntildate,'MM/DD/YYYY HH24:mi:ss'),'null'), receivertype, NVL(TO_CHAR(datecreated,'MM/DD/YYYY HH24:mi:ss'),'null'), assignerloginid from taskmaster where ";
                    query += "repeatfrequency is not null and ";
                    query += "(repeatuntildate >= TO_DATE('" + currentDate + "','MM/DD/YYYY hh24:mi:ss') or repeatuntildate is null)";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    query = "select taskid, ISNULL((convert(varchar,datesent,101)+' '+convert(varchar,datesent,108)),'null'), taskname, comments, ISNULL((convert(varchar,duedate,101)+' '+convert(varchar,duedate,108)),'null'), priority, acknowledge, repeatfrequency, repeatfrequencytimeunits, ISNULL((convert(varchar,repeatuntildate,101)+' '+convert(varchar,repeatuntildate,108)),'null'), receivertype, ISNULL((convert(varchar,datecreated,101)+' '+convert(varchar,datecreated,108)),'null'), assignerloginid from taskmaster where ";
                    query += "repeatfrequency is not null and ";
                    query += "(repeatuntildate >= convert(datetime,'" + currentDate + "') or repeatuntildate is null)";
                }

                rs = objDBHelper.ExecuteDataReader(query, connection);
                while (rs.Read())
                {
                    objCGBOTaskMaster = new CGBOTaskMaster();
                    objCGBOTaskMaster.Taskid = rs.GetInt32(1 - 1);

                    temp = System.Convert.ToString(rs[(2 - 1)]);
                    if (!temp.Equals("null"))
                        objCGBOTaskMaster.Datesent = Convert.ToDateTime(temp);

                    objCGBOTaskMaster.Taskname = System.Convert.ToString(rs[(3 - 1)]);
                    objCGBOTaskMaster.Comments = System.Convert.ToString(rs[(4 - 1)]);

                    temp = System.Convert.ToString(rs[(5 - 1)]);
                    if (!temp.Equals("null"))
                        objCGBOTaskMaster.Duedate = Convert.ToDateTime(temp);

                    objCGBOTaskMaster.Priority = System.Convert.ToString(rs[(6 - 1)]);
                    objCGBOTaskMaster.Acknowledge = rs.GetInt32(7 - 1);
                    objCGBOTaskMaster.Repeatfrequency = System.Convert.ToString(rs[(8 - 1)]);
                    objCGBOTaskMaster.Repeatfrequencytimeunits = System.Convert.ToString(rs[(9 - 1)]);

                    temp = System.Convert.ToString(rs[(10 - 1)]);
                    if (!temp.Equals("null"))
                        objCGBOTaskMaster.Repeatuntildate = Convert.ToDateTime(temp);

                    objCGBOTaskMaster.Receivertype = System.Convert.ToString(rs[(11 - 1)]);

                    temp = System.Convert.ToString(rs[(12 - 1)]);
                    if (!temp.Equals("null"))
                        objCGBOTaskMaster.Datecreated = Convert.ToDateTime(temp);

                    objCGBOTaskMaster.Assignerloginid = System.Convert.ToString(rs[(13 - 1)]);
                    vTasks.Add(objCGBOTaskMaster);
                }
                rs.Close();
                connection.Close();
                return vTasks;
            }
            catch (System.Exception ExgetRepeatableTasks)
            {
                AccLogHandler.LogMessage(strTrialName, ExgetRepeatableTasks.ToString());
                throw ExgetRepeatableTasks;
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }
        // end of getRepeatableTasks()

        internal virtual int updateDateCreated(int taskid, System.DateTime datecreated)
        {
            /*
            * Methodname : updateDateCreated
            * MethodType : package (or friendly)
            *
            * Parameter list :
            * Type		Name			Description
            * int		taskid			identifies a task uniquely in the taskmaster
            * String	datecreated		the date when the task was last repeated (created)
            *
            * Return Value :
            * Type		Description
            * int		0 success, -1 failure
            *
            * Process:
            *    updates the datecreated in the taskmaster for the task being repeated
            */
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(this.strTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    query = "update taskmaster set datecreated=TO_DATE('" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", datecreated) + "','MM/DD/YYYY hh24:mi:ss') where taskid=" + taskid;
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    query = "update taskmaster set datecreated=convert(datetime,'" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", datecreated) + "') where taskid=" + taskid;

                int rtnType = objDBHelper.ExecuteNonQuery(query);
                return rtnType;
            }
            catch (System.Exception ExUpdateDateCreated)
            {
                AccLogHandler.LogMessage(strTrialName, ExUpdateDateCreated.ToString());
                throw ExUpdateDateCreated;
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }            
        }
        // end of updateDateCreated()

        internal virtual int addTask(CGBOTaskMaster objCGBOTaskMaster)
        {
            /*
            * Methodname : addTask
            * MethodType : package (or friendly)
            *
            * Parameter list :
            * Type				Name				Description
            * CGBOTaskMaster	objCGBOTaskMaster	BO object of CGBOTaskMaster
            *
            * Return Value :
            * Type		Description
            * int		taskid - if success, 0 - if not success
            *
            * Process:
            *    adds the new task entry into taskmaster table and returns taskid if success, else 0
            */
            DBHelper objDBHelper = null;
            int linExecuteResult = 0;
            try
            {
                objDBHelper = new DBHelper(this.strTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    query = "insert into taskmaster values(taskidseq.nextval,";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    query = "insert into taskmaster(DateSent,TaskName,Comments,DueDate,Priority,Acknowledge,       RepeatFrequency,RepeatFrequencyTimeUnits,RepeatUntilDate,ReceiverType,DateCreated,AssignerLogInID values(";

                utildate = objCGBOTaskMaster.Datesent;
                if (utildate == System.DateTime.MinValue)
                    query += "'',";
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        insertdate = "TO_DATE('" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", objCGBOTaskMaster.Datesent) + "','MM/DD/YYYY HH24:mi:ss')";
                        query += insertdate + ",";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        insertdate = "convert(datetime,'" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", objCGBOTaskMaster.Datesent) + "')";
                        query += insertdate + ",";
                    }
                }

                temp = objCGBOTaskMaster.Taskname;
                if (temp == null)
                    query += "'',";
                else
                    query += "'" + temp + "',";

                temp = objCGBOTaskMaster.Comments;
                if (temp == null)
                    query += "'',";
                else
                    query += "'" + temp + "',";

                utildate = objCGBOTaskMaster.Duedate;
                if (utildate == System.DateTime.MinValue)
                    query += "'',";
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        insertdate = "TO_DATE('" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", objCGBOTaskMaster.Duedate) + "','MM/DD/YYYY hh24:mi:ss')";
                        query += insertdate + ",";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        insertdate = "convert(datetime,'" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", objCGBOTaskMaster.Duedate) + "')";
                        query += insertdate + ",";
                    }
                }

                temp = objCGBOTaskMaster.Priority;
                if (temp == null)
                    query += "'',";
                else
                    query += "'" + temp + "',";

                query += objCGBOTaskMaster.Acknowledge + ",";

                temp = objCGBOTaskMaster.Repeatfrequency;
                if (temp == null)
                    query += "'',";
                else
                    query += "'" + temp + "',";

                temp = objCGBOTaskMaster.Repeatfrequencytimeunits;
                if (temp == null)
                    query += "'',";
                else
                    query += "'" + temp + "',";

                utildate = objCGBOTaskMaster.Repeatuntildate;
                if (utildate == System.DateTime.MinValue)
                    query += "'',";
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        insertdate = "TO_DATE('" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", objCGBOTaskMaster.Repeatuntildate) + "','MM/DD/YYYY hh24:mi:ss')";
                        query += insertdate + ",";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        insertdate = "convert(datetime,'" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", objCGBOTaskMaster.Repeatuntildate) + "')";
                        query += insertdate + ",";
                    }
                }

                temp = objCGBOTaskMaster.Receivertype;
                if (temp == null)
                    query += "'',";
                else
                    query += "'" + temp + "',";


                utildate = objCGBOTaskMaster.Datecreated;
                if (utildate == System.DateTime.MinValue)
                    query += "'',";
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        insertdate = "TO_DATE('" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", objCGBOTaskMaster.Datecreated) + "','MM/DD/YYYY hh24:mi:ss')";
                        query += insertdate + ",";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        insertdate = "convert(datetime,'" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", objCGBOTaskMaster.Datecreated) + "')";
                        query += insertdate + ",";
                    }
                }

                temp = objCGBOTaskMaster.Assignerloginid;
                if (temp == null)
                    query += "'')";
                else
                    query += "'" + temp + "')";
                taskid = 0;
                linExecuteResult = objDBHelper.ExecuteNonQuery(query);
                query = "select max(taskid) from taskmaster"; //Added for Bug No 13 in ST
                taskid = Convert.ToInt32(objDBHelper.ExecuteScalar(query));
                objDBHelper = null;
                return taskid;
            }
            catch (System.Exception ExAddTask)
            {
                AccLogHandler.LogMessage(strTrialName, ExAddTask.ToString());
                throw ExAddTask;
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }
        // end of addTask(CGBOTaskMaster objCGBOTaskMaster)
    }
    // end of CGDBTaskMaster
}