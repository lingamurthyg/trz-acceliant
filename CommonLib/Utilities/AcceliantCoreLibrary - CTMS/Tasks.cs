/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Tasks.cs
Type : Business Object 
Description : This class is used to access task details
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 21-Dec-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;

namespace Acceliant.CoreLibrary
{
    public class Tasks
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        int intTaskId = 0;

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetMailList
        Description : To List Mail for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords, pstrFromPage
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetTaskList(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords, string pstrFromPage, string pstrTzdiff, int pintFolderId, string pstrLoginId, int pintChecklistID, int pintFolderType)
        {
            DataTable dtblTasks = new DataTable();
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            int lintResult = 0;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "UPDATE CHECKLISTDETAILS SET STATUS = 'd' WHERE Status NOT IN('1') AND IsDeleted = '0' AND  loginid = '" + pstrLoginId + "' AND ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + " To_DATE(TO_CHAR(duedate,'mm/dd/yyyy'),'mm/dd/yyyy') < To_DATE(TO_CHAR(SYSDATE,'mm/dd/yyyy'),'mm/dd/yyyy')";//AND originalchecklistid= '1'";			    
                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + " Convert(date,duedate,110) < Convert(date,GETDATE(),110)";//AND originalchecklistid= '1'";			
                lintResult = objDBHelper.ExecuteNonQuery(strSelectQuery);
                if (pintFolderType == 0)
                {
                    strSelectQuery = "SELECT loginid, checklistid, originalchecklistid, taskid, assigneeloginid,assignerloginid, taskname, ";
                    strSelectQuery = strSelectQuery + "duedateToDisp, completedby, STATUS, taskprogress, datecreatedToDisp, PRIORITY, datesentToDisp, completeddateToDisp,  Rank FROM ";
                    strSelectQuery = strSelectQuery + "(SELECT loginid, checklistid, originalchecklistid, taskid, assigneeloginid,assignerloginid, taskname, PRIORITY, completedby, STATUS, taskprogress,";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSelectQuery = strSelectQuery + "TO_CHAR(duedate,'dd-Mon-yyyy') duedateToDisp, TO_CHAR(datecreated,'dd-Mon-yyyy') datecreatedToDisp, ";
                        strSelectQuery = strSelectQuery + " TO_CHAR(datesent,'dd-Mon-yyyy') datesentToDisp,TO_CHAR(completeddate,'dd-Mon-yyyy') completeddateToDisp, ";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSelectQuery = strSelectQuery + "REPLACE(CONVERT(Varchar,duedate,106),' ','-') duedateToDisp, REPLACE(CONVERT(Varchar,datecreated,106),' ','-') datecreatedToDisp, ";
                        strSelectQuery = strSelectQuery + "REPLACE(CONVERT(Varchar,datesent,106),' ','-') datesentToDisp, REPLACE(CONVERT(Varchar,completeddate,106),' ','-') completeddateToDisp, ";
                    }
                    strSelectQuery = strSelectQuery + "datecreated,duedate,DateSent,CompletedDate, row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM CHECKLISTDETAILS WHERE IsDeleted = '0' AND ";
                    strSelectQuery = strSelectQuery + "ASSIGNEELOGINID = '" + pstrLoginId + "' AND ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = strSelectQuery + " TO_CHAR(duedate,'mm/dd/yyyy') = TO_CHAR(SYSDATE,'mm/dd/yyyy') ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = strSelectQuery + " CONVERT(date,duedate,110) = CONVERT(date,GETDATE(),110) ";
                    strSelectQuery = strSelectQuery + "AND status IN ('n','0') AND CHECKLISTDETAILS.CHECKLISTID <> 2 ";
                    if (pstrAdditionalWhereCondition.Length > 0)
                        strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                    strSelectQuery = strSelectQuery + " ) A ";
                    strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                    strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                    dtblTasks = objDBHelper.FillDataTable(strSelectQuery);
                    strSelectQuery = "Select COUNT(LOGINID) as COUNT FROM CHECKLISTDETAILS WHERE ISDELETED= 0 AND ";
                    strSelectQuery = strSelectQuery + "ASSIGNEELOGINID = '" + pstrLoginId + "' AND ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = strSelectQuery + " TO_CHAR(duedate,'mm/dd/yyyy') = TO_CHAR(SYSDATE,'mm/dd/yyyy') ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = strSelectQuery + " CONVERT(date,duedate,110) = CONVERT(date,GETDATE(),110) ";
                    strSelectQuery = strSelectQuery + " AND status IN ('n','0') AND CHECKLISTDETAILS.CHECKLISTID <> 2 ";
                    if (pstrAdditionalWhereCondition.Length > 0)
                        strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                    intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
                }
                else if (pintFolderType == -1)
                {
                    strSelectQuery = "SELECT loginid, checklistid, originalchecklistid, taskid, assigneeloginid,assignerloginid, taskname, ";
                    strSelectQuery = strSelectQuery + "duedateToDisp, completedby, STATUS, taskprogress, datecreatedToDisp, PRIORITY, datesentToDisp, completeddateToDisp,  Rank FROM ";
                    strSelectQuery = strSelectQuery + "(SELECT loginid, checklistid, originalchecklistid, taskid, assigneeloginid,assignerloginid, taskname, PRIORITY, completedby, STATUS, taskprogress,";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSelectQuery = strSelectQuery + "TO_CHAR(duedate,'dd-Mon-yyyy') duedateToDisp, TO_CHAR(datecreated,'dd-Mon-yyyy') datecreatedToDisp, ";
                        strSelectQuery = strSelectQuery + " TO_CHAR(datesent,'dd-Mon-yyyy') datesentToDisp,TO_CHAR(completeddate,'dd-Mon-yyyy') completeddateToDisp, ";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSelectQuery = strSelectQuery + "REPLACE(CONVERT(Varchar,duedate,106),' ','-') duedateToDisp, REPLACE(CONVERT(Varchar,datecreated,106),' ','-') datecreatedToDisp, ";
                        strSelectQuery = strSelectQuery + "REPLACE(CONVERT(Varchar,datesent,106),' ','-') datesentToDisp, REPLACE(CONVERT(Varchar,completeddate,106),' ','-') completeddateToDisp, ";
                    }
                    strSelectQuery = strSelectQuery + "datecreated,duedate,DateSent,CompletedDate, row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM CHECKLISTDETAILS WHERE IsDeleted = '0' AND ";
                    strSelectQuery = strSelectQuery + "ASSIGNEELOGINID = '" + pstrLoginId + "' AND  ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = strSelectQuery + " TO_CHAR(duedate,'mm/dd/yyyy') < TO_CHAR(SYSDATE,'mm/dd/yyyy') ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = strSelectQuery + " CONVERT(date,duedate,110) < CONVERT(date,GETDATE(),110) ";
                    strSelectQuery = strSelectQuery + "AND status IN ('d') AND CHECKLISTDETAILS.CHECKLISTID <> 2 ";
                    if (pstrAdditionalWhereCondition.Length > 0)
                        strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                    strSelectQuery = strSelectQuery + " ) A ";
                    strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                    strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                    dtblTasks = objDBHelper.FillDataTable(strSelectQuery);
                    strSelectQuery = "Select COUNT(LOGINID) as COUNT FROM CHECKLISTDETAILS WHERE ISDELETED= 0 AND ";
                    strSelectQuery = strSelectQuery + "ASSIGNEELOGINID = '" + pstrLoginId + "' AND ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = strSelectQuery + " TO_CHAR(duedate,'mm/dd/yyyy') < TO_CHAR(SYSDATE,'mm/dd/yyyy') ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = strSelectQuery + " CONVERT(date,duedate,110) < CONVERT(date,GETDATE(),110) ";
                    strSelectQuery = strSelectQuery + " AND status IN ('d') AND CHECKLISTDETAILS.CHECKLISTID <> 2 ";
                    if (pstrAdditionalWhereCondition.Length > 0)
                        strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                    intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
                }
                else if (pintChecklistID > 2)
                {
                    strSelectQuery = "SELECT loginid, checklistid, originalchecklistid, taskid, assigneeloginid,assignerloginid, taskname, ";
                    strSelectQuery = strSelectQuery + "duedateToDisp, completedby, STATUS, taskprogress, datecreatedToDisp, PRIORITY, datesentToDisp, completeddateToDisp,  Rank FROM ";
                    strSelectQuery = strSelectQuery + "(SELECT loginid, checklistid, originalchecklistid, taskid, assigneeloginid,assignerloginid, taskname, PRIORITY, completedby, STATUS, taskprogress,";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSelectQuery = strSelectQuery + "TO_CHAR(duedate,'dd-Mon-yyyy') duedateToDisp, TO_CHAR(datecreated,'dd-Mon-yyyy') datecreatedToDisp, ";
                        strSelectQuery = strSelectQuery + " TO_CHAR(datesent,'dd-Mon-yyyy') datesentToDisp,TO_CHAR(completeddate,'dd-Mon-yyyy') completeddateToDisp, ";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSelectQuery = strSelectQuery + "REPLACE(CONVERT(Varchar,duedate,106),' ','-') duedateToDisp, REPLACE(CONVERT(Varchar,datecreated,106),' ','-') datecreatedToDisp, ";
                        strSelectQuery = strSelectQuery + "REPLACE(CONVERT(Varchar,datesent,106),' ','-') datesentToDisp, REPLACE(CONVERT(Varchar,completeddate,106),' ','-') completeddateToDisp, ";
                    }
                    strSelectQuery = strSelectQuery + "datecreated,duedate,DateSent,CompletedDate, row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM CHECKLISTDETAILS WHERE IsDeleted = '0' AND ";
                    strSelectQuery = strSelectQuery + " checklistid= '" + pintChecklistID.ToString() + "' AND  (ASSIGNEELOGINID  = '" + pstrLoginId + "' OR (ASSIGNERLOGINID = '" + pstrLoginId + "' AND ORIGINALCHECKLISTID = 2)) "; 
                    if (pstrAdditionalWhereCondition.Length > 0)
                        strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                    strSelectQuery = strSelectQuery + " ) A ";
                    strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                    strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                    dtblTasks = objDBHelper.FillDataTable(strSelectQuery);
                    strSelectQuery = "Select COUNT(LOGINID) as COUNT FROM CHECKLISTDETAILS WHERE ISDELETED= 0 AND ";
                    strSelectQuery = strSelectQuery + " checklistid= '" + pintChecklistID.ToString() + "' AND  (ASSIGNEELOGINID  = '" + pstrLoginId + "' OR (ASSIGNERLOGINID = '" + pstrLoginId + "' AND ORIGINALCHECKLISTID = 2)) ";
                    if (pstrAdditionalWhereCondition.Length > 0)
                        strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                    intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
                }
                else
                {
                    strSelectQuery = "SELECT loginid, checklistid, originalchecklistid, taskid, assigneeloginid,assignerloginid, taskname, ";
                    strSelectQuery = strSelectQuery + "duedateToDisp, completedby, STATUS, taskprogress, datecreatedToDisp, PRIORITY, datesentToDisp, completeddateToDisp,  Rank FROM ";
                    strSelectQuery = strSelectQuery + "(SELECT loginid, checklistid, originalchecklistid, taskid, assigneeloginid,assignerloginid, taskname, PRIORITY, completedby, STATUS, taskprogress,";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSelectQuery = strSelectQuery + "TO_CHAR(duedate,'dd-Mon-yyyy') duedateToDisp, TO_CHAR(datecreated,'dd-Mon-yyyy') datecreatedToDisp, ";
                        strSelectQuery = strSelectQuery + " TO_CHAR(datesent,'dd-Mon-yyyy') datesentToDisp,TO_CHAR(completeddate,'dd-Mon-yyyy') completeddateToDisp, ";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSelectQuery = strSelectQuery + "REPLACE(CONVERT(Varchar,duedate,106),' ','-') duedateToDisp, REPLACE(CONVERT(Varchar,datecreated,106),' ','-') datecreatedToDisp, ";
                        strSelectQuery = strSelectQuery + "REPLACE(CONVERT(Varchar,datesent,106),' ','-') datesentToDisp, REPLACE(CONVERT(Varchar,completeddate,106),' ','-') completeddateToDisp, ";
                    }
                    strSelectQuery = strSelectQuery + "datecreated,duedate,DateSent,CompletedDate, row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM CHECKLISTDETAILS WHERE IsDeleted = '0' AND ";
                    if (pintChecklistID == 2)
                        strSelectQuery = strSelectQuery + " ASSIGNERLOGINID ";
                    else
                        strSelectQuery = strSelectQuery + " ASSIGNEELOGINID ";
                    strSelectQuery = strSelectQuery + " = '" + pstrLoginId + "' and checklistid= '" + pintChecklistID.ToString() + "' ";
                    if (pstrAdditionalWhereCondition.Length > 0)
                        strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                    strSelectQuery = strSelectQuery + " ) A ";
                    strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                    strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                    dtblTasks = objDBHelper.FillDataTable(strSelectQuery);
                    strSelectQuery = "Select COUNT(LOGINID) as COUNT FROM CHECKLISTDETAILS WHERE ISDELETED= 0 AND ";
                    if (pintChecklistID == 2)
                        strSelectQuery = strSelectQuery + " ASSIGNERLOGINID ";
                    else
                        strSelectQuery = strSelectQuery + " ASSIGNEELOGINID ";
                    strSelectQuery = strSelectQuery + " = '" + pstrLoginId + "' and checklistid= '" + pintChecklistID.ToString() + "' ";
                    if (pstrAdditionalWhereCondition.Length > 0)
                        strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                    intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
                }

            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return dtblTasks;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ShowFolders
        Description : This method used to Retrieve Task Folders information
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable ShowFolders(string pstrTrialName, string pstrLoginID)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            DataTable dtblFolder = new DataTable();
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dtblFolder = objDBHelper.FillDataTable("SELECT ChecklistID, CHECKLISTNAME FROM CHECKLISTMASTER WHERE LOGINID = '" + pstrLoginID + "' AND ISDELETED = '0' AND CHECKLISTID > '2'");
            }
            catch (Exception exshowFolders)
            {
                AccLogHandler.LogException(pstrTrialName, exshowFolders);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return dtblFolder;
        }
    }
}
