/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Reports
File Name : ReportManagement.cs
Type : Middle Layer Object Common methods
Description : 
Author : Trianz
Copyright : Trianz
Current Version : 1.0
Created on : 15-Nov-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         15-Nov-2012     Trianz          Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using System.Text;
using Acceliant.GlobalizationHandler;

namespace Acceliant.Reports
{

    public class ReportManagement
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        #region GetAllReports
        /*
         -----------------------------------------------------------------------------
         Function Name : GetAllReports 
         Description   : Gets the list of Reports for a user based on role
         Author        : R.SaravanaPerumal
         Arguments     : pstrTrialName,pstrLoginId,pstrRoleID,pstrSortExpression,pstrWhereCondition,intStartNum,intEndNum. ref intReportCount
         Returns       : DataTable
         -----------------------------------------------------------------------------
         */
        public void GetAllReports(string pstrTrialName, string pstrLoginId, string pstrRoleID, string pstrSortExpression, string pstrWhereCondition, int intStartNum, int intEndNum, ref int intReportCount, ref DataTable dtblReportList)
        {
            string strCountQuery = string.Empty;
            string strReportQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                dtblReportList = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
                strReportQuery = " SELECT REPORTID,REPORTNAME,STARTDATE,REPORTRUNTIME,REPORTMODE,REPORTFREQ,ISDELETED,";
                strReportQuery += " REPORTDEFNID,REPORTDEFNNAME,RPTFILENAME,GENREPORTCOUNT,LATESTREPORTTIMESTAMP,REPORTDATECOUNT,REPORTDAYS,LOGINID,";
                strReportQuery += " ROLEID, RANK FROM (SELECT DISTINCT A.REPORTID,A.REPORTNAME,A.STARTDATE,A.REPORTRUNTIME,A.REPORTMODE,A.REPORTFREQ,A.ISDELETED,";
                strReportQuery += " A.REPORTDEFNID,A.REPORTDEFNNAME,A.RPTFILENAME,A.GENREPORTCOUNT,A.LATESTREPORTTIMESTAMP,A.REPORTDATECOUNT,A.REPORTDAYS,LOGINID,";
                strReportQuery += " C.ROLEID, ROW_NUMBER() OVER (ORDER BY " + pstrSortExpression + " ) AS RANK FROM REPORTSCHEDULEVIEW A,REPORTSCHEDULEINFOROLES C  ";
                strReportQuery += " WHERE 0 < (SELECT COUNT(*) FROM REPORTSCHEDULEINFOROLES REPROLE WHERE ROLEID IN (" + Convert.ToInt32(pstrRoleID) + ") ";
                strReportQuery += " AND A.REPORTID = REPROLE.REPORTID AND C.ROLEID IN (" + Convert.ToInt32(pstrRoleID) + ")) AND A.ISDELETED <> 1 AND C.REPORTID = A.REPORTID ";
                if (pstrWhereCondition != "")
                    strReportQuery += pstrWhereCondition;
                strReportQuery += " ) REPORTLIST WHERE RANK BETWEEN " + intStartNum + " AND " + intEndNum + " ORDER BY RANK ASC ";
                dtblReportList = objDBHelper.FillDataTable(strReportQuery);
                strCountQuery = " SELECT DISTINCT COUNT(*) FROM REPORTSCHEDULEVIEW A,REPORTSCHEDULEINFOROLES C  WHERE 0 < (SELECT COUNT(*) FROM REPORTSCHEDULEINFOROLES REPROLE WHERE ROLEID IN (" + Convert.ToInt32(pstrRoleID) + ") ";
                strCountQuery += " AND A.REPORTID = REPROLE.REPORTID AND C.ROLEID IN (" + Convert.ToInt32(pstrRoleID) + ")) AND A.ISDELETED <> 1 AND C.REPORTID = A.REPORTID ";
                intReportCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strCountQuery.ToString()));
            }
            catch (Exception exReporList)
            {
                AccLogHandler.LogException(pstrTrialName, exReporList);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion

        #region GetReportScheduleInfo
        /*
         -----------------------------------------------------------------------------
         Function Name : GetReportScheduleInfo 
         Description   : Gets the Report Schedule Information
         Author        : R.SaravanaPerumal
         Arguments     : pstrTrialName,pstrReportId
         Returns       : DataTable
         -----------------------------------------------------------------------------
         */
        public void GetReportScheduleInfo(string pstrTrialName, string pstrReportId, ref DataTable dtblReportInfo)
        {
            string strReportQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strReportQuery = "SELECT A.REPORTNAME,A.REPORTMODE,A.REPORTFREQ,TO_CHAR(A.REPORTRUNTIME,'HH24:mi') AS REPTIME,TO_CHAR(A.STARTDATE,'mm/dd/yyyy') AS REPDATE,A.REPORTDAYS,";
                    strReportQuery += " A.REPORTDATECOUNT,B.REPORTDEFNNAME,B.RPTFILENAME, A.REPORTDEFNID,TO_CHAR(A.TIMESTAMP,'mm/dd/yyyy HH24:mi') AS REPTIMESTAMP,C.LATESTREPORTTIMESTAMP";
                    strReportQuery += " FROM REPORTSCHEDULESINFO A,REPORTDEFINITIONS B,REPORTSCHEDULEVIEW C WHERE A.REPORTDEFNID = B.REPORTDEFNID AND A.REPORTDEFNID = C.REPORTDEFNID";
                    strReportQuery += "  AND  A.REPORTID = C.REPORTID AND A.REPORTID = " + pstrReportId + " AND A.ISDELETED = 0";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strReportQuery = "SELECT A.REPORTNAME,A.REPORTMODE,A.REPORTFREQ,CONVERT(VARCHAR,A.REPORTRUNTIME,108) AS REPTIME,CONVERT(VARCHAR,A.STARTDATE,101) AS REPDATE,A.REPORTDAYS,";
                    strReportQuery += " A.REPORTDATECOUNT,B.REPORTDEFNNAME,B.RPTFILENAME, A.REPORTDEFNID,CONVERT(VARCHAR,A.TIMESTAMP,110)+' '+CONVERT(VARCHAR,A.TIMESTAMP,108) AS REPTIMESTAMP,";
                    strReportQuery += " C.LATESTREPORTTIMESTAMP FROM REPORTSCHEDULESINFO A,REPORTDEFINITIONS B,REPORTSCHEDULEVIEW C WHERE A.REPORTDEFNID = B.REPORTDEFNID AND";
                    strReportQuery += " A.REPORTDEFNID = C.REPORTDEFNID AND A.REPORTID = C.REPORTID AND A.REPORTID = " + pstrReportId + " AND A.ISDELETED = 0";
                }
                dtblReportInfo = objDBHelper.FillDataTable(strReportQuery);

            }
            catch (Exception exReportList)
            {
                AccLogHandler.LogException(pstrTrialName, exReportList);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion

        #region GetAllReportDefns

        /*
        -----------------------------------------------------------------------------
        Function Name : GetAllReportDefns 
        Description   : Gets the Report Definitions
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName,pstrWhereCondition,pstrSortExpression,intStartNum,intEndNum, ref intReportCount
        Returns       : DataTable
        -----------------------------------------------------------------------------
        */
        public void GetAllReportDefns(string pstrTrialName, string pstrWhereCondition, string pstrSortExpression, int intStartNum, int intEndNum, ref int intReportCount, ref DataTable dtblReportDefinition)
        {
            string strReportQuery = string.Empty;
            string strReportCount = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strReportQuery = "SELECT DISTINCT REPORTDEFNID,REPORTDEFNNAME,RPTFILENAME,FILEDESC, REPORTDTLSNAMES, RANK FROM ";
                strReportQuery += "(SELECT DISTINCT REPORTDEFNID,REPORTDEFNNAME,RPTFILENAME,FILEDESC, REPORTDTLSNAMES, ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + ")";
                strReportQuery += "AS RANK FROM (SELECT DISTINCT A.REPORTDEFNID,A.REPORTDEFNNAME,A.RPTFILENAME,A.FILEDESC, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strReportQuery += "GETREPORTDEFNFIELDS(A.REPORTDEFNID) AS REPORTDTLSNAMES ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strReportQuery += "dbo.GETREPORTDEFNFIELDS(A.REPORTDEFNID) AS REPORTDTLSNAMES ";

                strReportQuery += "FROM REPORTDEFINITIONS A WHERE ISDELETED = 0 ";
                if (pstrWhereCondition != "")
                    strReportQuery += pstrWhereCondition;
                strReportQuery += ") REPORTLIST) REPORTDEFLIST WHERE RANK BETWEEN " + intStartNum + " AND " + intEndNum + " ORDER BY RANK ASC";

                dtblReportDefinition = objDBHelper.FillDataTable(strReportQuery);
                strReportCount = " SELECT DISTINCT COUNT(*) FROM REPORTDEFINITIONS A WHERE ISDELETED = 0 ";
                intReportCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strReportCount.ToString()));


            }
            catch (Exception exReporList)
            {
                AccLogHandler.LogException(pstrTrialName, exReporList);

            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }

            }
        }
        #endregion

        #region GetReportDefnDetailsForADefn

        /*
        -----------------------------------------------------------------------------
        Function Name : GetReportDefnDetailsForADefn 
        Description   : Gets the Report Definiton Filter Values
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName, pstrReportID
        Returns       : DataTable
        -----------------------------------------------------------------------------
        */
        public void GetReportDefnDetailsForADefn(string pstrTrialName, int pintReportID, ref DataTable dtblReportFilters)
        {
            string strReportQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strReportQuery = "SELECT B.REPORTDEFNID,B.REPORTPARAMETERID,B.FIELDNAME,B.FIELDTYPE FROM REPORTDEFINITIONS A,REPORTDEFINITIONSDTLS B";
                strReportQuery += " WHERE A.REPORTDEFNID = B.REPORTDEFNID  AND A.REPORTDEFNID =" + pintReportID;
                dtblReportFilters = objDBHelper.FillDataTable(strReportQuery);
            }
            catch (Exception exReporList)
            {
                AccLogHandler.LogException(pstrTrialName, exReporList);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }

            }
        }

        #endregion

        #region GetReportParameters

        /*
        -----------------------------------------------------------------------------
        Function Name : GetReportParameters 
        Description   : Gets the report schedule information
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName, pstrReportID, ref DataTable
        Returns       : DataTable
        -----------------------------------------------------------------------------
        */
        public void GetReportParameters(string pstrTrialName, string pstrReportID, ref DataTable dtblReportDefDtls, ref DataTable dtblRoleList)
        {
            string strQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery = " SELECT A.REPORTPARAMETERID,A.FIELDVALUE,B.FIELDNAME,B.FIELDTYPE,A.OPERATORVALUE,A.FIELDTYPE AS DATATYPE FROM REPORTDEFINITIONSDTLS B,";
                strQuery += " REPORTSCHEDULEINFODTLS A,REPORTSCHEDULESINFO C WHERE A.REPORTPARAMETERID = B.REPORTPARAMETERID  AND A.REPORTID = C.REPORTID AND ";
                strQuery += " C.REPORTDEFNID = B.REPORTDEFNID AND A.REPORTID =" + pstrReportID;

                dtblReportDefDtls = objDBHelper.FillDataTable(strQuery);

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = "SELECT DISTINCT A.ROLEID,A.ROLENAME, GETROLESCHEDULECOUNT(" + pstrReportID + ", A.ROLEID) ISPRESENT FROM  CTROLE A, REPORTSCHEDULEINFOROLES C WHERE C.REPORTID = " + pstrReportID + " AND A.ISDELETED = 0 ORDER BY A.ROLENAME";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = "SELECT DISTINCT A.ROLEID,A.ROLENAME,DBO.GETROLESCHEDULECOUNT(" + pstrReportID + ", A.ROLEID) ISPRESENT FROM  CTROLE A, REPORTSCHEDULEINFOROLES C WHERE C.REPORTID = " + pstrReportID + " AND A.ISDELETED = 0 ORDER BY A.ROLENAME";
                dtblRoleList = objDBHelper.FillDataTable(strQuery);

            }
            catch (Exception exReporList)
            {
                AccLogHandler.LogException(pstrTrialName, exReporList);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        #endregion

        #region GetReportScheduleDetail

        /*
        -----------------------------------------------------------------------------
        Function Name : GetReportScheduleDetail 
        Description   : Gets the report schedule information
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName, pstrReportID, ref DataTable
        Returns       : DataTable
        -----------------------------------------------------------------------------
        */
        public void GetReportScheduleDetail(string pstrTrialName, string pstrReportID, ref DataTable dtblReportDetails)
        {
            DBHelper objDBHelper = null;
            string strSQL = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSQL = "SELECT REPORTID,REPORTNAME,STARTDATE,REPORTRUNTIME,REPORTMODE,REPORTFREQ,ISDELETED, ";
                strSQL += "REPORTDEFNID,REPORTDEFNNAME,RPTFILENAME,GENREPORTCOUNT,LATESTREPORTTIMESTAMP,REPORTDATECOUNT, ";
                strSQL += "REPORTDAYS,LOGINID FROM REPORTSCHEDULEVIEW WHERE REPORTID = " + pstrReportID;
                dtblReportDetails = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
                throw ex;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion
    }
}