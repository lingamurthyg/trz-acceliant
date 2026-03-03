/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TaskRecurrence
File Name : CGDBChecklistDetails.cs
Type : Business Object 
Description : This class provides the Database Object for ChecklistDetails table.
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
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
namespace Acceliant.TaskRecurrence
{
    class CGDBChecklistDetails
    {
        private System.String query;
        private System.String strTrialName;
        private CGBOChecklistDetails objCGBOChecklistDetails;

        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        internal CGDBChecklistDetails(System.String strTrialName)
        {
            this.strTrialName = strTrialName;
        }
        // end of constructor CGDBChecklistDetails(Connection con, String strTrialName)

        internal virtual System.Collections.ArrayList getOverDueTasks(System.String currentDate)
        {
            System.DateTime utildate8, utildate12, utildate14;
            System.String temp = "";
            System.String str1, str5, str6, str7, str9, str10, str11, str13;
            int int2, int3, int4;
            System.Collections.ArrayList vTasks = new System.Collections.ArrayList();

            System.DateTime currentDateLowerForComparision = System.DateTime.Parse(currentDate);
            System.String currentDateLowerString = String.Format("{0:MM/dd/yyyy HH:mm:ss}", currentDateLowerForComparision);
            System.DateTime currentDateUpperForComparision = System.DateTime.Parse(currentDate);
            currentDateUpperForComparision = currentDateUpperForComparision.AddMinutes((currentDateUpperForComparision.Minute * -1) + currentDateUpperForComparision.Minute + 30);
            System.String currentDateUpperString = String.Format("{0:MM/dd/yyyy HH:mm:ss}", currentDateUpperForComparision);

            DBHelper objDBHelper = new DBHelper(this.strTrialName);

            try
            {
                IDbConnection connection = objDBHelper.GetConnObject();
                IDataReader rs = null;
                query = "select loginid, checklistid, originalchecklistid, taskid, assigneeloginid, assignerloginid, taskname, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    query += "NVL(TO_CHAR(duedate,'mm/dd/yyyy hh24:mi:ss'),'null'), ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    query += "ISNULL((convert(varchar,duedate,101)+' '+convert(varchar,duedate,108)),'null'),";
                query += "completedby, status, taskprogress, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    query += "NVL(TO_CHAR(datecreated,'mm/dd/yyyy hh24:mi:ss'),'null'), ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    query += "ISNULL((convert(varchar,datecreated,101)+' '+convert(varchar,datecreated,108)),'null'),";
                query += "priority, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    query += "NVL(TO_CHAR(datesent,'mm/dd/yyyy hh24:mi:ss'),'null')  ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    query += "ISNULL((convert(varchar,datesent,101)+' '+convert(varchar,datesent,108)),'null') ";                
                query += " from checklistdetails where  status='0' and originalchecklistid=1 and isdeleted=0 and ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    query += "duedate < TO_DATE('" + currentDate + "','mm/dd/yyyy hh24:mi:ss') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    query += "duedate < convert(datetime,'" + currentDate + "')";

                rs = objDBHelper.ExecuteDataReader(query, connection);

                while (rs.Read())
                {
                    str1 = System.Convert.ToString(rs[(1 - 1)]);
                    int2 = rs.GetInt32(2 - 1);
                    int3 = rs.GetInt32(3 - 1);
                    int4 = rs.GetInt32(4 - 1);
                    str5 = System.Convert.ToString(rs[(5 - 1)]);
                    str6 = System.Convert.ToString(rs[(6 - 1)]);
                    str7 = System.Convert.ToString(rs[(7 - 1)]);
                    temp = System.Convert.ToString(rs[(8 - 1)]);
                    if (temp.Trim() != "null")
                    {
                        if (Convert.ToDateTime(temp) == System.DateTime.MinValue)
                            utildate8 = System.DateTime.MinValue;
                        else
                            utildate8 = Convert.ToDateTime(temp);
                    }
                    else
                        utildate8 = System.DateTime.MinValue;

                    str9 = System.Convert.ToString(rs[(9 - 1)]);
                    str10 = System.Convert.ToString(rs[(10 - 1)]);
                    str11 = System.Convert.ToString(rs[(11 - 1)]);
                    temp = System.Convert.ToString(rs[(12 - 1)]);
                    if (temp.Trim() != "null")
                    {
                        if (Convert.ToDateTime(temp) == System.DateTime.MinValue)
                            utildate12 = System.DateTime.MinValue;
                        else
                            utildate12 = Convert.ToDateTime(temp);
                    }
                    else
                        utildate12 = System.DateTime.MinValue;

                    /*if (temp.Equals("null"))
                        utildate12 = null;
                    else
                        utildate12 = Convert.ToDateTime(temp);
                    */
                    // Commented by SGS
                    str13 = System.Convert.ToString(rs[(13 - 1)]);
                    temp = System.Convert.ToString(rs[(14 - 1)]);

                    if (temp.Trim() != "null")
                    {
                        if (Convert.ToDateTime(temp) == System.DateTime.MinValue)
                            utildate14 = System.DateTime.MinValue;
                        else
                            utildate14 = Convert.ToDateTime(temp);
                    }
                    else
                        utildate14 = System.DateTime.MinValue;
                    /*if (temp.Equals("null"))
                        utildate14 = null;
                    else
                        utildate14 = Convert.ToDateTime(temp); */
                    // Commented by SGS
                    ///
                    int dueDateHours = 0;
                    if (utildate8 != System.DateTime.MinValue)
                    {
                        dueDateHours = utildate8.Hour;
                    }
                    System.DateTime dateUpper = System.DateTime.Parse(currentDateUpperString);
                    int dateUpperHours = dateUpper.Hour;
                    int dateUpperMinutes = dateUpper.Minute;


                    System.DateTime dateLower = System.DateTime.Parse(currentDateLowerString);
                    int dateLowerHours = dateLower.Hour;
                    int dateLowerMinutes = dateLower.Minute;

                    if (dateUpperHours == 0 && dateLowerHours != 0)
                    {
                        dateUpperHours = 24;
                        dueDateHours = 24;
                    }

                    int dateUpperTotalMinutes = (dateUpperHours * 60) + dateUpperMinutes;
                    int dateLowerTotalMinutes = (dateLowerHours * 60) + dateLowerMinutes;
                    if (utildate8 != System.DateTime.MinValue)
                    {
                        int dueDateMinutes = utildate8.Minute;
                        int dueDateTotalMinutes = (dueDateHours * 60) + dueDateMinutes;

                        if ((dueDateTotalMinutes >= dateLowerTotalMinutes) && (dueDateTotalMinutes < dateUpperTotalMinutes))
                        {
                            ///
                            objCGBOChecklistDetails = new CGBOChecklistDetails(str1, int2, int3, int4, str5, str6, str7, utildate8, str9, str10, str11, utildate12, str13, utildate14);
                            vTasks.Add(objCGBOChecklistDetails);
                        }
                    }
                }
                return vTasks;
            }
            catch (System.Exception ExgetOverDueTasks)
            {
                AccLogHandler.LogMessage(strTrialName, ExgetOverDueTasks.ToString());
                throw ExgetOverDueTasks;
            }
            finally
            {
                if(objDBHelper!=null)
                    objDBHelper = null;
            }
        }
        // end of getOverDueTasks(String currentDate)

        internal virtual int sendTask(CGBOTaskMaster objCGBOTaskMaster, System.Collections.ArrayList assigneeloginid)
        {
            System.Collections.IEnumerator enumloginid;
            System.String strloginid, insertdate, temp;
            System.DateTime utildate;
            DBHelper objDBHelper = null;
            int linExecuteResult = 0;
            try
            {
                objDBHelper = new DBHelper(this.strTrialName);
                enumloginid = assigneeloginid.GetEnumerator();

                while (enumloginid.MoveNext())
                {
                    query = "insert into checklistdetails (loginid, checklistid, originalchecklistid, taskid, assigneeloginid, assignerloginid, taskname, duedate, completedby, status, taskprogress, datecreated, priority, datesent,Isdeleted) values(";
                    strloginid = enumloginid.Current.ToString();
                    query += "'" + strloginid + "',"; //loginid = assigneeloginid for INBOX entry
                    query += "1,"; //checklistid for INBOX
                    query += "1,"; //originalchecklistid for INBOX
                    query += objCGBOTaskMaster.Taskid + ",";
                    query += "'" + strloginid + "',"; //assigneeloginid for INBOX entry

                    temp = objCGBOTaskMaster.Assignerloginid;
                    if (temp == null)
                        query += "'',";
                    else
                        query += "'" + temp + "',";

                    temp = objCGBOTaskMaster.Taskname;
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
				            insertdate = "TO_DATE('" + String.Format("{0:MM/dd/yyyy HH:mm:ss}",utildate) + "','MM/DD/YYYY hh24:mi:ss')";
				            query += insertdate + ",";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            insertdate = "convert(datetime,'" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", utildate) + "')";
                            query += insertdate + ",";
                        }
                    }

                    query += "'',";
                    query += "'n',";
                    query += "'',";

                    utildate = objCGBOTaskMaster.Datecreated;
                    if (utildate == System.DateTime.MinValue)
                        query += "'',";
                    else
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
					        insertdate = "TO_DATE('" + String.Format("{0:MM/dd/yyyy HH:mm:ss}",utildate) + "','MM/DD/YYYY hh24:mi:ss')";
					        query += insertdate + ",";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            insertdate = "convert(datetime,'" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", utildate) + "')";
                            query += insertdate + ",";
                        }
                    }

                    query += "'" + objCGBOTaskMaster.Priority + "',";

                    utildate = objCGBOTaskMaster.Datesent;
                    if (utildate == System.DateTime.MinValue)
                        //query += "'')";
                        query += "'',";
                    else
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
					        insertdate = "TO_DATE('" + String.Format("{0:MM/dd/yyyy HH:mm:ss}",utildate) + "','MM/DD/YYYY hh24:mi:ss')";
					        query += insertdate + ",";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            insertdate = "convert(datetime,'" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", utildate) + "')";
                            query += insertdate + ",";
                        }
                    }

                    //added on Mar 01 2001
                    query += 0 + ")";

                    linExecuteResult = objDBHelper.ExecuteNonQuery(query);

                    //Second part of the Transaction - OUTBOX entry
                    //commented on Mar 01 2001
                    query = "insert into checklistdetails (loginid, checklistid, originalchecklistid, taskid, assigneeloginid, assignerloginid, taskname, duedate, completedby, status, taskprogress, datecreated, priority, datesent,Isdeleted) values(";
                    query += "'" + objCGBOTaskMaster.Assignerloginid + "',"; //loginid = assignerloginid for OUTBOX entry
                    query += "2,"; //checklistid for OUTBOX
                    query += "2,"; //originalchecklistid for OUTBOX
                    query += objCGBOTaskMaster.Taskid + ",";

                    query += "'" + strloginid + "',"; //assigneeloginid, private task

                    temp = objCGBOTaskMaster.Assignerloginid;
                    if (temp == null)
                        query += "'',";
                    else
                        query += "'" + temp + "',";

                    temp = objCGBOTaskMaster.Taskname;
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
					        insertdate = "TO_DATE('" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", utildate) + "','MM/DD/YYYY hh24:mi:ss')";
					        query += insertdate + ",";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            insertdate = "convert(datetime,'" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", utildate) + "')";
                            query += insertdate + ",";
                        }
                    }

                    query += "'',";
                    query += "'n',";
                    query += "'',";

                    utildate = objCGBOTaskMaster.Datecreated;
                    if (utildate == System.DateTime.MinValue)
                        query += "'',";
                    else
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            insertdate = "TO_DATE('" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", utildate) + "','MM/DD/YYYY hh24:mi:ss')";
					        query += insertdate + ",";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            insertdate = "(datetime,'" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", utildate) + "')";
                            query += insertdate + ",";
                        }
                    }

                    query += "'" + objCGBOTaskMaster.Priority + "',";

                    utildate = objCGBOTaskMaster.Datesent;
                    if (utildate == System.DateTime.MinValue)
                        //query += "'')";
                        query += "'',";
                    else
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            insertdate = "TO_DATE('" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", utildate) + "','MM/DD/YYYY hh24:mi:ss')";
					        query += insertdate + ",";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            insertdate = "convert(varchar,'" + String.Format("{0:MM/dd/yyyy HH:mm:ss}", utildate) + "')";
                            query += insertdate + ",";
                        }
                    }
                    query += 0 + ")";
                    linExecuteResult = objDBHelper.ExecuteNonQuery(query);
                }
                return 0; //successful
            }
            catch (System.Exception ExsendTask)
            {
                AccLogHandler.LogMessage(strTrialName, ExsendTask.ToString());
                throw ExsendTask;
            }
            finally
            {
                if (objDBHelper!=null)
                    objDBHelper = null;
            }
        }
        // end of sendTask
    }
    // end of CGDBChecklistDetails class
}