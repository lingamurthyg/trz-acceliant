/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : GlobalUpdate
File Name : GlobalUpdate.cs
Type : GlobalUpdate Interface 
Description : This class is used to display all common methods
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 21-May-2013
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
    public class GlobalUpdate
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        public string CheckGlobalUpdate(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrQuerylevel, ref string pstrHasGlobalUpdate)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) as QryCount FROM GLOBALUPDATEJOBLIST gujl, GLOBALUPDATESITESUBJECTS gusu WHERE gujl.GLOBALUPDATEID = gusu. GLOBALUPDATEID AND gujl.STATUS = 'InProgress' AND gusu.CRFOBJECTID = ");                    
                    
                if (pstrQuerylevel == "0")
                {
                    strQuery.Append("'" + pstrCRFObjectID + "'");
                             
                }
                else if (pstrQuerylevel == "1")
                {
                    strQuery.Append("'" + pstrCRFObjectID + "'");
                    strQuery.Append(" AND gujl.VISITID = ");
                    strQuery.Append("'" + pstrVisitID + "'");
                }
                else if (pstrQuerylevel == "2")
                {
                    strQuery.Append("'" + pstrCRFObjectID + "'");
                    strQuery.Append(" AND gujl.VISITID = ");
                    strQuery.Append("'" + pstrVisitID + "'");
                    strQuery.Append(" AND gujl.SECTIONID = ");
                    strQuery.Append("'" + pstrSectionID + "'");
                }
                else if (pstrQuerylevel == "3")
                {
                    strQuery.Append("'" + pstrCRFObjectID + "'");
                    strQuery.Append(" AND gujl.VISITID = ");
                    strQuery.Append("'" + pstrVisitID + "'");
                    strQuery.Append(" AND gujl.SECTIONID = ");
                    strQuery.Append("'" + pstrSectionID + "'");
                    strQuery.Append(" AND gujl.FIELDID = ");
                    strQuery.Append("'" + pstrFieldID + "'");
                }               
                int intResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (intResult == 0)
                {
                    pstrHasGlobalUpdate = "false";
                }
                else
                {
                    pstrHasGlobalUpdate = "true";
                }          
                return "Success";
            }
            catch (Exception ExCheckGlobalUpdate)
            {
                AccLogHandler.LogException(pstrTrialName, ExCheckGlobalUpdate);
                return null;
            }
            finally
            {
                objDBHelper = null;
            }
        }

        public int CheckGlobalUpdate(string pstrTrialName, string pstrSiteIDs)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            int intResult = 0;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) AS QRYCOUNT FROM GLOBALUPDATEJOBLIST ");
                strQuery.Append("INNER JOIN GLOBALUPDATESITESUBJECTS ");
                strQuery.Append("ON GLOBALUPDATEJOBLIST.GLOBALUPDATEID = GLOBALUPDATESITESUBJECTS.GLOBALUPDATEID  ");
                strQuery.Append("AND GLOBALUPDATEJOBLIST.STATUS = 'InProgress' AND GLOBALUPDATESITESUBJECTS.CRFOBJECTID IN ");
                strQuery.Append("(SELECT CRFOBJECTID FROM CRFDATA WHERE SITEID IN ("+pstrSiteIDs+")) ");
                intResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
            }
            catch (Exception ExCheckGlobalUpdate)
            {
                AccLogHandler.LogException(pstrTrialName, ExCheckGlobalUpdate);
            }
                return intResult;        
        }

        
        public void UpdateGlobalUpdateStatus(string pstrTrialName, string pstrLanguage, string pstrQueryID, string pstrLoginID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            int lintGlobalQueryCount = 0;
            int lintQueryMasterCount = 0;
            string lstrGlobalUpdateID = string.Empty;
            string lstrSelectQuery = string.Empty;
            string lstrResourceDesc = string.Empty;
            string lstrGlobalUpdateCompelted = string.Empty;
            string lstrGlobalUpdateCompeltedByResolve = string.Empty;
            try
            {
                lstrSelectQuery = "SELECT COUNT(*) AS COUNT FROM QUERYMASTER WHERE  STATUS IN ('S','E','F') AND QUERYID IN (SELECT QUERYID FROM GLOBALUPDATESITES ";
                lstrSelectQuery = lstrSelectQuery + "WHERE GLOBALUPDATEID = (SELECT GLOBALUPDATEID FROM GLOBALUPDATESITES WHERE QUERYID = " + pstrQueryID + "))";
                lintQueryMasterCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));
		        lstrSelectQuery = "SELECT COUNT(*) AS COUNT FROM  GLOBALUPDATESITES WHERE globalupdateid = (SELECT GLOBALUPDATEID FROM GLOBALUPDATESITES ";
                lstrSelectQuery = lstrSelectQuery +" WHERE QUERYID = "+ pstrQueryID + ")";
                lintGlobalQueryCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));
                if (lintGlobalQueryCount == lintQueryMasterCount)
                {
			        lstrSelectQuery = "UPDATE GLOBALUPDATEJOBLIST SET STATUS = 'Completed' WHERE GLOBALUPDATEID = (SELECT GLOBALUPDATEID FROM GLOBALUPDATESITES ";
                    lstrSelectQuery = lstrSelectQuery + "WHERE QUERYID = " + pstrQueryID + ")";
                    pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);
                    lstrSelectQuery = "SELECT GLOBALUPDATEID FROM GLOBALUPDATESITES WHERE QUERYID = " + pstrQueryID;
                    lstrGlobalUpdateID = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));
                    if (lstrGlobalUpdateID == string.Empty)
                        lstrGlobalUpdateID = "0";
                    Acceliant.GlobalizationHandler.GlobalizationManager objGlobalization = new GlobalizationHandler.GlobalizationManager();
                    lstrGlobalUpdateCompelted = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_GLOBALUPDATECOMPLETE", ref lstrResourceDesc);
                    lstrGlobalUpdateCompeltedByResolve = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_GLOBALUPDATECOMPLETEBYRESOLVE", ref lstrResourceDesc);
                    LogInGlobalUpdateAuditTrial(pstrTrialName, pstrLoginID, lstrGlobalUpdateID, lstrGlobalUpdateCompelted, lstrGlobalUpdateCompeltedByResolve, pobjDBHelper, pobjTrans);
                }
            }
            catch (Exception exUpdateGlobalUpdateStatus)
            {
                throw exUpdateGlobalUpdateStatus;
            }
        }

        public void LogInGlobalUpdateAuditTrial(string pstrTrialName, string pstrLoginID, string pstrGlobalUpdateID, string pstrDescription, string pstrComments, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            string lstrUTCDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            try
            {
                lstrSelectQuery = "INSERT INTO GlobalUpdateAuditTrials(GlobalUpdateID,Description,TimeStamp,LoginID,Comments) VALUES(";
                lstrSelectQuery = lstrSelectQuery + pstrGlobalUpdateID;
                lstrSelectQuery = lstrSelectQuery + ",'" + pstrDescription + "',";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery +"TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery +"CONVERT(DATETIME,'" + lstrUTCDateTime + "',110)";
                lstrSelectQuery = lstrSelectQuery + ",'" + pstrLoginID + "'";
                lstrSelectQuery = lstrSelectQuery + ",'" + pstrComments + "'";
                lstrSelectQuery = lstrSelectQuery + ")";
                pobjDBHelper.ExecuteNonQuery(lstrSelectQuery, pobjTrans);
            }
            catch (Exception exLogInGlobalUpdateAuditTrial)
            {
                throw exLogInGlobalUpdateAuditTrial;
            }

        }
    }
}
