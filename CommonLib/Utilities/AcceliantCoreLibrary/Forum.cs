/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Forum
File Name : Forum.cs
Type : Forum Interface 
Description : This class is used to display all common methods
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 22-Oct-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;

namespace Acceliant.CoreLibrary
{
    public class Forum
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetTopicList
        Description : This method used to get the topics
        Author : SARANYADEVI G
        Arguments : pstrTrialName, pstrLoginId, pstrActualWhere, pstrSortExpression, pintStartNum, pintEndNum
        Returns : DataTable, intTotalCount
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public DataTable GetTopicList(string pstrTrialName, string pstrLoginID, string pstrActualWhere, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalCount)
        {
            string strSQL = string.Empty;
            DataTable dtblTopicList = null;       
            try
            {
                strSQL = "SELECT COUNT(*) FROM FORUMARTICLE WHERE DELETED ='N' AND SUMMARY IS NOT NULL";
                if (pstrActualWhere.Length > 0)
                {
                    strSQL = strSQL + " " + pstrActualWhere;
                }
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                intTotalCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL.ToString()));

                strSQL = "";
                strSQL = "SELECT ARTICLEID,AUTHORLOGIN,CREATIONTIMESTAMP,PRIVATEFLAG,TEXT,SUMMARY,REPLIESCOUNT,LASTREPLYDATE,USERFULLNAME,TYPE, RANK FROM (";
                strSQL = strSQL + "SELECT ARTICLEID,AUTHORLOGIN,CREATIONTIMESTAMP,PRIVATEFLAG,TEXT,SUMMARY,REPLIESCOUNT,LASTREPLYDATE,USERFULLNAME,TYPE,RANK FROM";
                strSQL = strSQL + " (SELECT A.ARTICLEID ARTICLEID,A.AUTHORLOGIN,A.CREATIONTIMESTAMP,A.PRIVATEFLAG,A.TEXT,A.SUMMARY,";
                strSQL = strSQL + " (SELECT COUNT(B.ARTICLEID)  FROM FORUMARTICLE B WHERE B.PARENTID=A.ARTICLEID AND B.DELETED !='Y') REPLIESCOUNT, ";
                strSQL = strSQL + " (SELECT MAX(C.CREATIONTIMESTAMP) FROM FORUMARTICLE C WHERE C.PARENTID= A.ARTICLEID AND C.DELETED !='Y') LASTREPLYDATE,";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = strSQL + " CT.FIRSTNAME ||' ' || CT.LASTNAME AS USERFULLNAME, ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = strSQL + " CAST(CT.FIRSTNAME AS NVARCHAR) + ' ' + CAST(CT.LASTNAME AS NVARCHAR) AS USERFULLNAME, ";
                }
                strSQL = strSQL + " CASE A.PRIVATEFLAG WHEN 'T' THEN 'Private' ELSE 'Public' END AS TYPE,ROW_NUMBER() ";
                strSQL = strSQL + " OVER(ORDER BY SUMMARY ASC) AS RANK FROM FORUMARTICLE A, CTUSER CT WHERE CT.LOGINID = A.AUTHORLOGIN AND A.DELETED != 'Y'";
                strSQL = strSQL + " AND A.PARENTID IS NULL ";
                if (pstrActualWhere.Length > 0)
                {
                    strSQL = strSQL + " " + pstrActualWhere;
                }
                strSQL = strSQL + " )FORUMTABLE WHERE RANK BETWEEN " + pintStartNum + " AND " + pintEndNum;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = strSQL + " ORDER BY RANK ASC)ORDER BY "+pstrSortExpression;
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = strSQL + " )A ORDER BY " + pstrSortExpression;
                }                
                dtblTopicList = new DataTable(); 
                dtblTopicList = objDBHelper.FillDataTable(strSQL, "TopicList");                
            }
            catch (Exception ExGetTopicList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetTopicList);                
            }
            finally
            {                
            }
            return dtblTopicList;
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetTopic
       Description : This method used to get the particular topic
       Author : SARANYADEVI G
       Arguments : pstrTrialName, pintArticleID
       Returns : DataTable
       --------------------------------------------------------------------------------------------------------------------------------
       */

        public DataTable GetTopic(string pstrTrialName, int pintArticleID, string pstrTzdiff)
        {
            string strSQL = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblTopic = null;
            try
            {

                strQuery.Length = 0;
                strQuery.Append("SELECT ARTICLEID,AUTHORLOGIN,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append(" TO_CHAR(CREATIONTIMESTAMP+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append("Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),CREATIONTIMESTAMP),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),CREATIONTIMESTAMP),108) ");
                strQuery.Append(" AS CREATIONTIMESTAMP,CASE PRIVATEFLAG WHEN 'T' THEN 'Private' ELSE 'Public' END AS TYPE,TEXT,SUMMARY,(SELECT COUNT(ARTICLEID)  FROM FORUMARTICLE B WHERE PARENTID= '" + pintArticleID + "' AND B.DELETED !='Y') REPLIESCOUNT");
                strQuery.Append(" FROM FORUMARTICLE WHERE ARTICLEID= '" + pintArticleID + "' AND DELETED !='Y'");
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dtblTopic = new DataTable();
                dtblTopic = objDBHelper.FillDataTable(strQuery.ToString()); 
            }
            catch (Exception ExGetTopic)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetTopic);                
            }
            finally
            {                            
            }
            return dtblTopic; 
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetTopic
       Description : This method used to get the particular topic
       Author : SARANYADEVI G
       Arguments : pstrTrialName, pintArticleID
       Returns : DataTable
       --------------------------------------------------------------------------------------------------------------------------------
       */

        public DataTable GetTopicReply(string pstrTrialName, int pintArticleID, string pstrTzdiff)
        {
            string strSQL = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblTopic = null;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT A.ARTICLEID,A.AUTHORLOGIN,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append(" TO_CHAR(A.CREATIONTIMESTAMP+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') ");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append("Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),A.CREATIONTIMESTAMP),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),A.CREATIONTIMESTAMP),108) ");                
                strQuery.Append(" AS CREATIONTIMESTAMP, A.TEXT,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("CT.FIRSTNAME ||' ' || CT.LASTNAME AS USERFULLNAME, ");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("CAST(CT.FIRSTNAME AS NVARCHAR) + ' ' + CAST(CT.LASTNAME AS NVARCHAR) AS USERFULLNAME, ");
                }
                strQuery.Append("CT.TIMEZONE FROM FORUMARTICLE A, CTUSER CT WHERE PARENTID='" + pintArticleID + "' AND CT.LOGINID = A.AUTHORLOGIN AND A.DELETED != 'Y' ORDER BY CREATIONTIMESTAMP DESC");
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dtblTopic = new DataTable();
                dtblTopic = objDBHelper.FillDataTable(strQuery.ToString());                
            }
            catch (Exception ExGetTopic)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetTopic);                
            }
            finally
            {                          
            }
            return dtblTopic;
        }
    }
}
