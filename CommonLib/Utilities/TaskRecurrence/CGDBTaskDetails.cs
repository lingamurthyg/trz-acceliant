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
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
namespace Acceliant.TaskRecurrence
{
    class CGDBTaskDetails
    {

        private System.String query;
        private System.String strTrialName;

        // This is the  constructor for the interface class the file is opened
        // after the debug flag is checked. And message written into it.	

        internal CGDBTaskDetails(System.String pstrTrialName)
        {
            this.strTrialName = pstrTrialName;
        }
        // end of constructor CGDBTaskDetails(Connection con, String strTrialName)

        internal virtual System.Collections.ArrayList getListOfAssignees(int taskid)
        {
            System.Collections.ArrayList assigneeloginid = new System.Collections.ArrayList();
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(this.strTrialName);
                IDbConnection connection = objDBHelper.GetConnObject();
                IDataReader rs = null;
                query = "select assigneeloginid from taskdetails where ";
                query += "taskid=" + taskid + " and isdeleted = 0 ";
                rs = objDBHelper.ExecuteDataReader(query, connection);
                while (rs.Read())
                {
                    assigneeloginid.Add(System.Convert.ToString(rs[(1 - 1)]));
                }
                if (assigneeloginid.Count == 0)
                    return null;
                else
                    return assigneeloginid;
            }
            catch (System.Exception ExGetListOfAssignees)
            {
                AccLogHandler.LogMessage(strTrialName, ExGetListOfAssignees.ToString());
                throw ExGetListOfAssignees;
            }
            finally
            {
                if (objDBHelper!=null)
                    objDBHelper = null;
            }
        }
        // end of getListOfAssignees(int taskid, Vector assigneeloginid)

        internal virtual int addRecipients(int taskid, System.Collections.ArrayList assigneeloginid)
        {
            System.Collections.IEnumerator enumloginid;
            DBHelper objDBHelper = null;
            int lintExecuteResult = 0;
            try
            {
                objDBHelper = new DBHelper(this.strTrialName);
                enumloginid = assigneeloginid.GetEnumerator();
                // Add recipient name to TaskDetails

                while (enumloginid.MoveNext())
                {
                    query = "insert into taskdetails (taskid,assigneeloginid,Isdeleted) values(" + taskid + ",";
                    query += "'" + enumloginid.Current + "',0)";
                    lintExecuteResult = objDBHelper.ExecuteNonQuery(query);
                }
                return 0;
            }
            catch (System.Exception ExAddRecipeitents)
            {
                AccLogHandler.LogMessage(strTrialName, ExAddRecipeitents.ToString());
                throw ExAddRecipeitents;
            }
            finally
            {
                if(objDBHelper != null)
                    objDBHelper = null;
            }
        }
        // end of addRecipients(int taskid, Vector assigneeloginid)
    }
    // end of CGDBTaskDetails
}