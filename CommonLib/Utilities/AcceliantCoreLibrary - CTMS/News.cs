/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : User.cs
Type : Business Object 
Description : This class is used to get and set User related activities
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 23-Aug-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
0.1         11-Sep-2012     GOWRISHANKAR S      GetAddressBookUsers method added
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
    public class News
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetReadNewsList
        Description : To List selected GetReadNewsList
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pdbltzdiff, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords, dtblMail
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetReadNewsList(string pstrTrialName, double pdbltzdiff, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords, ref DataTable dtblMail)
        {
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                strSelectQuery = "SELECT NEWSITEMID, NEWSTITLE, PUBLISHDATE, LOGINID, Rank from (SELECT NEWSITEMID, NEWSTITLE, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + " TO_CHAR(PUBLISHDATE+(" + pdbltzdiff.ToString() + "/24),'dd-Mon-yyyy hh24:mi:ss') PUBLISHDATE, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff.ToString() + "*60),PUBLISHDATE),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff.ToString() + "*60),PUBLISHDATE),108) AS PUBLISHDATE, ";
                strSelectQuery = strSelectQuery + " LOGINID, row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM NEWSPAGEPUBLISHED ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery + ") A ";
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                //dtblUsers = objDBHelper.FillDataTable(strSelectQuery, "UserList");
                objDBHelper = new DBHelper(pstrTrialName);
                dtblMail = objDBHelper.FillDataTable(strSelectQuery);
                strSelectQuery = "Select COUNT(NEWSITEMID) as COUNT FROM NEWSPAGEPUBLISHED ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
            }
            catch (Exception ExGetMailList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetMailList);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }
        /*
             --------------------------------------------------------------------------------------------------------------------------------
             Function Name : GetReadNewsList
             Description : To List selected GetReadNewsList
             Author : GOWRISHANKAR S
             Arguments : pstrTrialName, pdbltzdiff, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords, dtblMail
             Returns : void
             --------------------------------------------------------------------------------------------------------------------------------
             */
        public void GetDraftNewsList(string pstrTrialName, string pstrLoginID, double pdbltzdiff, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords, ref DataTable dtblMail)
        {
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT NEWSITEMID, NEWSTITLE, NEWSDATE, Rank from (SELECT NEWSITEMID, NEWSTITLE, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + " TO_CHAR(NEWSDATE+(" + pdbltzdiff.ToString() + "/24),'dd-Mon-yyyy hh24:mi:ss') NEWSDATE, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff.ToString() + "*60),NEWSDATE),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff.ToString() + "*60),NEWSDATE),108) AS NEWSDATE, ";
                strSelectQuery = strSelectQuery + " row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM NEWSPAGEMASTERS WHERE LOGINID='" + pstrLoginID + "' AND STATUS ='n' AND ISDELETED = '0' ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery + ") A ";
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                //dtblUsers = objDBHelper.FillDataTable(strSelectQuery, "UserList");
                dtblMail = objDBHelper.FillDataTable(strSelectQuery);
                strSelectQuery = "Select COUNT(NEWSITEMID) as COUNT FROM NEWSPAGEMASTERS WHERE LOGINID='" + pstrLoginID + "' AND STATUS ='n' AND ISDELETED = '0' ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
            }
            catch (Exception ExGetMailList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetMailList);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetUnPublishedNewsList
         Description : To List selected GetReadNewsList
         Author : GOWRISHANKAR S
         Arguments : pstrTrialName, pdbltzdiff, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords, dtblMail
         Returns : void
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public void GetUnPublishedNewsList(string pstrTrialName, double pdbltzdiff, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords, ref DataTable dtblMail)
        {
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT NEWSITEMID, NEWSTITLE, NEWSDATE, LOGINID, Rank from (SELECT NEWSITEMID, NEWSTITLE, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + " TO_CHAR(NEWSDATE+(" + pdbltzdiff.ToString() + "/24),'dd-Mon-yyyy hh24:mi:ss') NEWSDATE, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff.ToString() + "*60),NEWSDATE),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff.ToString() + "*60),NEWSDATE),108) AS NEWSDATE, ";
                strSelectQuery = strSelectQuery + "LOGINID, row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM NEWSPAGEMASTERS WHERE ISDELETED='0' AND STATUS='y' AND NEWSITEMID NOT IN(SELECT DISTINCT NEWSITEMID FROM NEWSPAGEPUBLISHED) ";
                strSelectQuery = strSelectQuery + ") A ";
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                //dtblUsers = objDBHelper.FillDataTable(strSelectQuery, "UserList");
                dtblMail = objDBHelper.FillDataTable(strSelectQuery);
                strSelectQuery = "Select COUNT(NEWSITEMID) as COUNT FROM NEWSPAGEMASTERS WHERE ISDELETED='0' AND STATUS='y' AND NEWSITEMID NOT IN(SELECT DISTINCT NEWSITEMID FROM NEWSPAGEPUBLISHED)";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
            }
            catch (Exception ExGetMailList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetMailList);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }
    }
}
