/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Role.cs
Type : Business Object
Description : This class is used to get and set Role related activities
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 23-Aug-2012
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
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.EventHandler;
namespace Acceliant.CoreLibrary
{
    public class Role
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllRoles
        Description : To List all the Roles
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetAllRoles(string pstrClientID)
        {
            DataTable dtblRole = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper();
                dtblRole = objDBHelper.FillDataTable("SELECT ROLEID, ROLENAME FROM CTROLE WHERE ROLEID <> 11 AND ISDELETED = 0 AND CLIENTID='" + pstrClientID + "' ORDER BY UPPER(ROLENAME)");
            }
            catch (Exception ExGetAllRoles)
            {
                AccLogHandler.LogException(pstrClientID, ExGetAllRoles);
            }
            finally
            {
            }
            return dtblRole;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllRoles
        Description : To List selected roles
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetAllRoles(string pstrTrialName, string pstrAdditionalWhereCondition)
        {
            DataTable dtblRole = new DataTable();
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT ROLEID, ROLENAME, Rank from (Select distinct ROLEID, ROLENAME, row_number() over(Order BY ROLENAME ASC) as Rank FROM CTRole Where IsDeleted = 0) A ";
                strSelectQuery = strSelectQuery + " WHERE RANK > 0 ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                dtblRole = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExGetAllRoles)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetAllRoles);
            }
            finally
            {
            }
            return dtblRole;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllRoles
        Description : To List the roles specific to a page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetAllRoles(string pstrClientID, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblRole = new DataTable();
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                strSelectQuery = "SELECT ROLEID, ROLENAME, Rank from (Select distinct ROLEID, ROLENAME, row_number() over(Order BY " + pstrSortExpression + ") as Rank";
                strSelectQuery = strSelectQuery + " FROM CTRole Where CLIENTID='" + pstrClientID + "' AND IsDeleted = 0 ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery + ") A ";
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                dtblRole = objDBHelper.FillDataTable(strSelectQuery);
                strSelectQuery = "Select Count(ROLEID) as Count FROM CTRole WHERE IsDeleted = 0 ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + pstrAdditionalWhereCondition;
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
            }
            catch (Exception ExGetAllRoles)
            {
                AccLogHandler.LogException(pstrClientID, ExGetAllRoles);
            }
            finally
            {
            }
            return dtblRole;
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPrivilege
        Description : To List the roles specific Privileges
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintRoleId, pstrPrivilegeIds
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetPrivilege(string pstrTrialName, int pintRoleId, int pintPrivilegeId)
        {
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            string lstrPermission = "0";
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT PERMISSION FROM CTROLERESOURCE WHERE ROLEID = '" + pintRoleId.ToString() + "' AND PRIVILEGEID = " + pintPrivilegeId.ToString();
                lstrPermission = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
            }
            catch (Exception ExGetPrivilege)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrivilege);
            }
            finally
            {
                objDBHelper = null;
            }
            return lstrPermission;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPrivilege
        Description : To List the roles specific Privileges
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintRoleId, pstrPrivilegeIds
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetPrivilege(string pstrTrialName, int pintRoleId, string pstrPrivilegeIds)
        {
            DataTable dtblPrivilege = new DataTable();
            DataTable dtblPrivilegeinOrder = new DataTable();
            dtblPrivilegeinOrder.Columns.Add("PRIVILEGEID");
            dtblPrivilegeinOrder.Columns.Add("PERMISSION");
            string strSelectQuery = string.Empty;
            string[] lstrIds = pstrPrivilegeIds.Split(',');
            int lintLoop = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strSelectQuery = "SELECT PRIVILEGEID, PERMISSION FROM CTROLERESOURCE WHERE ROLEID = '" + pintRoleId.ToString() + "' AND PRIVILEGEID IN (" + pstrPrivilegeIds + ") order by PRIVILEGEID";
                dtblPrivilege = objDBHelper.FillDataTable(strSelectQuery);
                for (lintLoop = 0; lintLoop < lstrIds.Length; lintLoop++)
                {
                    DataRow drPriv = dtblPrivilegeinOrder.NewRow();
                    DataRow[] filteredRows = dtblPrivilege.Select("PRIVILEGEID = " + lstrIds[lintLoop].ToString());
                    drPriv["PRIVILEGEID"] = filteredRows[0]["PRIVILEGEID"].ToString();
                    drPriv["PERMISSION"] = filteredRows[0]["PERMISSION"].ToString();
                    dtblPrivilegeinOrder.Rows.Add(drPriv);
                }
                dtblPrivilegeinOrder.AcceptChanges();
            }
            catch (Exception ExGetPrivilege)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrivilege);
            }
            finally
            {
                dtblPrivilege.Dispose();
            }
            return dtblPrivilegeinOrder;
        }
        /*
      --------------------------------------------------------------------------------------------------------------------------------
     Function Name : GetGlobalPrivilege
     Description : To List the roles specific Privileges
     Author : PRAKASH NATARAJAN
     Arguments : pintRoleId,pstrClientID, pintPrivilegeId
     Returns : String
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public string GetGlobalPrivilege(int pintRoleId, string pstrClientID, int pintPrivilegeId)
        {
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            string lstrPermission = "0";
            try
            {
                objDBHelper = new DBHelper();
                strSelectQuery = "SELECT PERMISSION FROM CTROLERESOURCE WHERE ROLEID = '" + pintRoleId.ToString() + "' AND PRIVILEGEID = " + pintPrivilegeId.ToString();
                lstrPermission = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
            }
            catch (Exception ExGetPrivilege)
            {
                AccLogHandler.LogException(pstrClientID, ExGetPrivilege);
            }
            finally
            {
                objDBHelper = null;
            }
            return lstrPermission;
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetGlobalPrivilege
       Description : To List the roles specific Privileges
       Author : PRAKASH NATARAJAN
       Arguments : pintRoleId,pstrClientID, pstrPrivilegeIds
       Returns : DataTable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DataTable GetGlobalPrivilege(int pintRoleId, string pstrClientID, string pstrPrivilegeIds)
        {
            DataTable dtblPrivilege = new DataTable();
            DataTable dtblPrivilegeinOrder = new DataTable();
            dtblPrivilegeinOrder.Columns.Add("PRIVILEGEID");
            dtblPrivilegeinOrder.Columns.Add("PERMISSION");
            string strSelectQuery = string.Empty;
            string[] lstrIds = pstrPrivilegeIds.Split(',');
            int lintLoop = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                strSelectQuery = "SELECT PRIVILEGEID, PERMISSION FROM CTROLERESOURCE WHERE ROLEID = '" + pintRoleId.ToString() + "' AND CLIENTID ='" + pstrClientID + "' AND PRIVILEGEID IN (" + pstrPrivilegeIds + ") order by PRIVILEGEID";
                dtblPrivilege = objDBHelper.FillDataTable(strSelectQuery);

                for (lintLoop = 0; lintLoop < lstrIds.Length; lintLoop++)
                {
                    DataRow drPriv = dtblPrivilegeinOrder.NewRow();
                    DataRow[] filteredRows = dtblPrivilege.Select("PRIVILEGEID = " + lstrIds[lintLoop].ToString());
                    drPriv["PRIVILEGEID"] = filteredRows[0]["PRIVILEGEID"].ToString();
                    drPriv["PERMISSION"] = filteredRows[0]["PERMISSION"].ToString();
                    dtblPrivilegeinOrder.Rows.Add(drPriv);
                }
                dtblPrivilegeinOrder.AcceptChanges();
            }
            catch (Exception ExGetPrivilege)
            {
                AccLogHandler.LogException(pstrClientID, ExGetPrivilege);
            }
            finally
            {
                dtblPrivilege.Dispose();
            }
            return dtblPrivilegeinOrder;
        }


        /*
 --------------------------------------------------------------------------------------------------------------------------------
 Function Name : CreateRole()
 Description : This method is used to Add New Role
 Author : Bhavya D
 Arguments : strTrialName, strRoleName, strLoginID, strLanguage, pstrarrPrivelageID, pstrarrPermission  
 Returns : bool
 --------------------------------------------------------------------------------------------------------------------------------
 */
        public bool CreateRole(string strRoleName, string strLoginID, string strClientID, string strLanguage, string[] pstrarrPrivelageID, string[] pstrarrPermission, string strInsertUpdateFlag, int intRoleID, ref string strMessage)
        {
            bool blnRetVal = true;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconRole = null;
            IDbTransaction dtrRole = null;
            int intExeucteResult = 0;
            string strUTCDateTime = string.Empty;
            string strPrivilegeIds = string.Empty;
            string strPrivilegeValues = string.Empty;
            int intLoop = 0;
            string strUpdateRoleResult = string.Empty;
            GlobalizationManager objGlobalization = null;
            Common objCommon = new Common();
            string strLogMessage = string.Empty;
            string[] strarrContent = null;
            string[] strarrRoleContent = null;
            string strResourceDesc = string.Empty;
            string strLocalizedMsg = string.Empty;          
            string UserSubTimeStamp = string.Empty;
            try
            {

                strUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper();
                objGlobalization = new GlobalizationManager();
                dconRole = objDBHelper.GetConnObject();
                dtrRole = dconRole.BeginTransaction();
                if (strRoleName.Trim() != string.Empty)
                {
                    if (strInsertUpdateFlag == "Insert")
                    {
                        #region "Verify RoleName"
                        if (!VerifyRoleName(strRoleName.Trim(), strClientID, objDBHelper, intRoleID,strLanguage, ref strMessage))
                            return false;
                        #endregion "Verify RoleName"


                        #region "Create New Role"
                        strQuery.Length = 0;
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            intRoleID = Convert.ToInt32(objDBHelper.ExecuteScalar("SELECT CTROLE_ROLEID_SEQ.NEXTVAL FROM DUAL"));
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            intRoleID = Convert.ToInt32(objDBHelper.ExecuteScalar("SELECT NEXT VALUE FOR DBO.CTROLE_ROLEID_SEQ"));

                        strQuery.Append("insert into ctrole(ROLEID,ROLETIMESTAMP,ROLENAME,ISDELETED,LASTUPDATEDLOGINID,CLIENTID) Values (" + intRoleID.ToString());
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append(",to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append(",convert(datetime,'" + strUTCDateTime + "')");
                        strQuery.Append(",'" + strRoleName + "',0,'");
                        strQuery.Append(strLoginID + "',");
                        strQuery.Append("'" + strClientID + "'");
                        strQuery.Append(")");
                        intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrRole);
                        #endregion "Create New Role"
                    }
                    else
                    {
                        #region "Update Role"
                        strQuery.Length = 0;
                        strQuery.Append("UPDATE CTROLE SET ROLENAME = '" + strRoleName.Trim() + "',");
                        strQuery.Append("LASTUPDATEDLOGINID = '" + strLoginID + "' WHERE ROLEID = '" + intRoleID + "' AND CLIENTID = '" + strClientID + "'");
                        intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrRole);
                        #endregion "Update Role"

                        #region "Delete CtRoleResource"
                        intExeucteResult = objDBHelper.ExecuteNonQuery("DELETE FROM CTROLERESOURCE WHERE CLIENTID = '" + strClientID + "' AND ROLEID = " + intRoleID.ToString(), dtrRole);
                        #endregion "Delete CtRoleResource"


                    }

                    #region "Insert CtRoleResource"
                    for (int index = 0; index < pstrarrPrivelageID.Length; index++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO CTROLERESOURCE(ROLEID, CLIENTID,PRIVILEGEID, PERMISSION) VALUES(");
                        strQuery.Append(intRoleID.ToString() + "," + strClientID + "," + pstrarrPrivelageID[index].ToString() + "," + pstrarrPermission[index].ToString());
                        strQuery.Append(")");
                        intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrRole);
                    }
                    dtrRole.Commit();
                    dtrRole.Dispose();
                    #endregion "Insert CtRoleResource"

                    #region Insert or Update Role In Trials

                    if (intRoleID > 12)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            UserSubTimeStamp = " to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            UserSubTimeStamp = " convert(datetime,'" + strUTCDateTime + "')";
                        blnRetVal = UpdateTrialsRole(intRoleID.ToString(), UserSubTimeStamp, strRoleName, strLoginID, strClientID);
                    }
                    #endregion

                    try
                    {

                        #region "LMS WebService Call"
                        /*if (Convert.ToString(Session["LMSActive"]) == "YES")
                        {
                            LMSUpdateRole(strTrialName, intRoleId, txtRoleName.Text.Trim());
                        }*/
                        #endregion "LMS WebService Call"

                        #region "Non CRF Audit Log"
                        strarrRoleContent = new string[1];
                        strarrContent = new string[2];
                        strarrRoleContent[0] = strRoleName.Trim();
                        strLogMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_AUDIT_ROLENAMEWITHACTIVITIESPERM_1", ref strResourceDesc);
                        strLogMessage = objCommon.ReplaceLocalizedText(strClientID, strLogMessage, strarrRoleContent);
                        strLocalizedMsg = objGlobalization.GetResourceLabel(strLanguage, "RES_AUDIT_ROLENAMEWITHACTIVITIESPERM_2", ref strResourceDesc);
                        for (intLoop = 0; intLoop < pstrarrPrivelageID.Length; intLoop++)
                        {
                            strarrContent[0] = pstrarrPrivelageID[intLoop].ToString();
                            strarrContent[1] = pstrarrPermission[intLoop].ToString();
                            strLogMessage = strLogMessage + objCommon.ReplaceLocalizedText(strClientID, strLocalizedMsg, strarrContent);
                        }
                        LogNonCRFMessage("Administration", "S", "Add", intRoleID.ToString(), strarrContent, strLogMessage, strClientID, strLoginID, strLanguage, ref strMessage);
                        #endregion "Non CRF Audit Log"

                    }
                    catch (Exception ExLMSandNonCRFLog)
                    {
                        AccLogHandler.LogException(strClientID, ExLMSandNonCRFLog);
                    }
                }
                blnRetVal = true;
            }
            catch (Exception ExAddRole)
            {
                if (dtrRole != null)
                    dtrRole.Rollback();
                try
                {
                    strarrContent = new string[] { strRoleName.Trim(), ExAddRole.Message };
                    strLogMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_AUDIT_USERDETAILS", ref strResourceDesc);
                    strLogMessage = objCommon.ReplaceLocalizedText(strClientID, strLogMessage, strarrContent);
                    LogNonCRFMessage("Administration", "F", "Add", intRoleID.ToString(), strarrContent, strLogMessage, strClientID, strLoginID, strLanguage, ref strMessage);
                }
                catch (Exception ExLMSandNonCRFLog)
                {
                    AccLogHandler.LogException(strClientID, ExLMSandNonCRFLog);
                }
                AccLogHandler.LogException(strClientID, ExAddRole);
                blnRetVal = false;
            }
            finally
            {
                if (objGlobalization != null)
                    objGlobalization = null;
                if (objCommon != null)
                    objCommon = null;
                if (dtrRole != null)
                    dtrRole.Dispose();
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }
            return blnRetVal;
        }


        private bool VerifyRoleName(string pstrRoleName, string pstrClientID, DBHelper pobjDBHelper, int intRoleId, string strLanguage, ref string strMessage)
        {
            StringBuilder lstrQuery = new StringBuilder();
            int lintCount = 0;
            GlobalizationManager objGlobalization = null;
            objGlobalization = new GlobalizationManager();
            string strResourceDesc = string.Empty;
            try
            {

                lstrQuery.Append("select count(*) rolecount from ctrole where isdeleted=0 and CLIENTID='" + pstrClientID + "'");
                if (intRoleId != 0)
                    lstrQuery.Append("and RoleId <> " + intRoleId.ToString());
                lstrQuery.Append(" and UPPER(rolename) = UPPER('");
                lstrQuery.Append(pstrRoleName);
                lstrQuery.Append("')");
                lintCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrQuery.ToString()));
                if (lintCount > 0)
                {
                    strMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ROLEALREADYEXISTS", ref strResourceDesc);
                    return false;
                }
                return true;
            }
            catch (Exception ExVerifyRoleName)
            {
                AccLogHandler.LogException(pstrClientID, ExVerifyRoleName);
                return false;
            }
            finally
            {
            }
        }



        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LogNonCRFMessage
        Description : This Method is used to update user in LMS
        Author : Bhavya D
        Arguments : pstrComponentName, pstrMessageType, pstrEventType, pstrIdentityID, pstrarrContent, pblnUserStatus, pstrRoleID, pstrSiteIDs
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void LogNonCRFMessage(string pstrComponentName, string pstrMessageType, string pstrEventType, string pstrIdentityID, string[] pstrarrContent, string strLogMessage, string strTrialName, string strLoginID, string strLanguage, ref string strMessage)
        {
            EventNotifier objEventNotifier = null;
            Common objCommon = null;
            string strUTCDateTime = string.Empty;
            GlobalizationManager objGlobalization = null;
            objGlobalization = new GlobalizationManager();
            string strResourceDesc = string.Empty;
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objEventNotifier = new EventNotifier();
                objCommon = new Common();
                strMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_AUDIT_USERDETAILS", ref strResourceDesc);
                if (strLogMessage == string.Empty)
                    strLogMessage = objCommon.ReplaceLocalizedText(strTrialName, Convert.ToString(strMessage), pstrarrContent);
                objEventNotifier.LogNonCRFMessage(strTrialName, pstrComponentName, pstrMessageType, strLoginID, strUTCDateTime, pstrEventType, pstrIdentityID, strLogMessage, QueueName.AuditLogQueue);
            }
            catch (Exception ExLogNonCRFMessage)
            {
                throw ExLogNonCRFMessage;
            }
            finally
            {
                if (objEventNotifier != null)
                    objEventNotifier = null;
                if (objCommon != null)
                    objCommon = null;
            }

        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGroupPrivilege
        Description : To List the roles specific Privileges
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintRoleId, intGroupId
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetGroupPrivilege(string pstrTrialName, int pintRoleId, int pintGroupId)
        {
            DataTable dtblPrivilege = new DataTable();
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT CTRESOURCE.SUBGROUPID, CTROLERESOURCE.PRIVILEGEID, CTROLERESOURCE.PERMISSION FROM CTROLERESOURCE ";
                strSelectQuery = strSelectQuery + " INNER JOIN CTRESOURCE ON CTROLERESOURCE.PRIVILEGEID = CTRESOURCE.PRIVILEGEID ";
                strSelectQuery = strSelectQuery + " WHERE ROLEID = " + pintRoleId.ToString() + " AND GROUPID = " + pintGroupId.ToString();
                dtblPrivilege = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExGetGroupPrivilege)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetGroupPrivilege);
            }
            finally
            {
            }
            return dtblPrivilege;
        }



        /*
 --------------------------------------------------------------------------------------------------------------------------------
 Function Name : GetGroupPrivilege
 Description : To List the roles specific Privileges
 Author : Bhavya D
 Arguments : pstrTrialName, pintRoleId, intGroupIds
 Returns : DataTable
 --------------------------------------------------------------------------------------------------------------------------------
 */
        public DataTable GetSubGroupPrivilege(string pstrTrialName, int pintRoleId, string pstrSubGroupIds)
        {
            DataTable dtblPrivilege = new DataTable();
            DataTable dtblPrivilegeinOrder = new DataTable();
            dtblPrivilegeinOrder.Columns.Add("PRIVILEGEID");
            dtblPrivilegeinOrder.Columns.Add("PERMISSION");
            string strSelectQuery = string.Empty;
            string[] lstrIds = pstrSubGroupIds.Split(',');
            int lintLoop = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.ADMIN);
                strSelectQuery = "SELECT CTROLERESOURCE.PRIVILEGEID, CTROLERESOURCE.PERMISSION FROM CTROLERESOURCE ";
                strSelectQuery = strSelectQuery + " INNER JOIN CTRESOURCE ON CTROLERESOURCE.PRIVILEGEID = CTRESOURCE.PRIVILEGEID ";
                strSelectQuery = strSelectQuery + " WHERE ROLEID = " + pintRoleId.ToString() + " AND SUBGROUPID = " + pstrSubGroupIds;
                dtblPrivilege = objDBHelper.FillDataTable(strSelectQuery);
                for (lintLoop = 0; lintLoop < lstrIds.Length; lintLoop++)
                {
                    DataRow drPriv = dtblPrivilegeinOrder.NewRow();
                    DataRow[] filteredRows = dtblPrivilege.Select("PRIVILEGEID = " + lstrIds[lintLoop].ToString());
                    drPriv["PRIVILEGEID"] = filteredRows[0]["PRIVILEGEID"].ToString();
                    drPriv["PERMISSION"] = filteredRows[0]["PERMISSION"].ToString();
                    dtblPrivilegeinOrder.Rows.Add(drPriv);
                }
                dtblPrivilegeinOrder.AcceptChanges();
            }
            catch (Exception ExGetPrivilege)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrivilege);
            }
            finally
            {
                dtblPrivilege.Dispose();
            }
            return dtblPrivilegeinOrder;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteRole()
        Description : This method is used to Delete a Role which is not assigned to the users
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool DeleteRole(string strClientID, string strLanguage, string strLoginID, int intRoleID, string strRoleName, ref string strMessage)
        {
            DBHelper objDBHelper = null;
            int intExeucteResult = 0;
            int intCount = 0;
            string strUTCDateTime = string.Empty;
            GlobalizationManager objGlobalization = null;
            Common objCommon = null;
            string strLogMessage = string.Empty;
            string[] strarrContent = null;
            string strResourceDesc = string.Empty;
            string strLocalizedMsg = string.Empty;
            bool blnRetVal = true;
            StringBuilder strQuery = new StringBuilder();
            try
            {
                objDBHelper = new DBHelper();
                strUTCDateTime = TimeZoneUtility.GetUTC();
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM CTUSER WHERE ISACTIVE<>2 AND CLIENTID='" + strClientID + "' AND ROLEID = " + intRoleID + "");
                intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (intCount > 0)
                {
                    strMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_CANNOTDELROLEWITHASSIGNEDUSERS", ref strResourceDesc);
                    return false;
                }
                else
                {
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE CTROLE SET ISDELETED = 1 WHERE ROLEID = " + intRoleID.ToString() + " AND CLIENTID='" + strClientID + "' AND ISDELETED = 0");
                    intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                    #region Delete Role In Trials
                    blnRetVal = DeleteTrialsRole(intRoleID.ToString(), strClientID);
                    #endregion

                    #region "Non CRF Log"
                    try
                    {
                        objGlobalization = new GlobalizationManager();
                        objCommon = new Common();
                        strarrContent = new string[] { strRoleName.Trim(), intRoleID.ToString() };
                        strLogMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_AUDIT_ROLEWITHROLEID", ref strResourceDesc);
                        strLogMessage = objCommon.ReplaceLocalizedText(strClientID, strLogMessage, strarrContent);
                        LogNonCRFMessage("Administration", "S", "Delete", intRoleID.ToString(), strarrContent, strLogMessage, strClientID, strLoginID, strLanguage, ref strMessage);
                    }
                    catch (Exception ExLMSandNonCRFLog)
                    {
                        AccLogHandler.LogException(strClientID, ExLMSandNonCRFLog);
                    }
                    #endregion "Non CRF Log"
                    return blnRetVal;
                }
            }
            catch (Exception ExDeleteRole)
            {
                try
                {
                    if (objCommon == null)
                        objCommon = new Common();
                    strarrContent = new string[] { strRoleName.Trim(), intRoleID.ToString(), ExDeleteRole.Message };
                    strLogMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_AUDIT_FAILEDTODELROLEWITHID", ref strResourceDesc);
                    strLogMessage = objCommon.ReplaceLocalizedText(strClientID, strLogMessage, strarrContent);
                    LogNonCRFMessage("Administration", "F", "Delete", intRoleID.ToString(), strarrContent, strLogMessage, strClientID, strLoginID, strLanguage, ref strMessage);
                }
                catch (Exception ExLMSandNonCRFLog)
                {
                    AccLogHandler.LogException(strClientID, ExLMSandNonCRFLog);
                }
                AccLogHandler.LogException(strClientID, ExDeleteRole);
                return false;
            }
            finally
            {
                if (objGlobalization != null)
                    objGlobalization = null;
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSubGroupPrivilege
        Description : To List the roles specific Privileges
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginId, pintRoleId, intGroupId
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetSubGroupPrivilege(string pstrTrialName, int pintRoleId, int pintSubGroupId)
        {
            DataTable dtblPrivilege = new DataTable();
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.ADMIN);
                strSelectQuery = "SELECT CTROLERESOURCE.PRIVILEGEID, CTROLERESOURCE.PERMISSION FROM CTROLERESOURCE ";
                strSelectQuery = strSelectQuery + " INNER JOIN CTRESOURCE ON CTROLERESOURCE.PRIVILEGEID = CTRESOURCE.PRIVILEGEID ";
                strSelectQuery = strSelectQuery + " WHERE ROLEID = " + pintRoleId.ToString() + " AND SUBGROUPID = " + pintSubGroupId.ToString();
                dtblPrivilege = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExSubGetPrivilege)
            {
                AccLogHandler.LogException(pstrTrialName, ExSubGetPrivilege);
            }
            finally
            {
            }
            return dtblPrivilege;
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : UpdateTrialsRole
       Description : To update or insert the role in trials
       Author : PRAKASH NATARAJAN
       Arguments : pstrTrialName, pstrLoginId, pintRoleId, intGroupId
       Returns : DataTable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public bool UpdateTrialsRole(string pstrRoleID, string pstrRoleTimeStamp, string pstrRoleName, string pstrLastUpdatedLoginId, string pstrClientID)
        {
            string pstrTrialName = string.Empty;
            DBHelper objDBHelper = null;
            DBHelper objDBHelperTrial = null;
            IDbConnection ldconUpdateRole = null;
            string strQuery = string.Empty;
            int lintCount = 0;
            int lintResult = 0;
            try
            {
                objDBHelper = new DBHelper();
                DataTable dtblTrials = objDBHelper.FillDataTable("SELECT TRIALID,TRIALNAME FROM CTTRIALS  WHERE CLIENTID=" + pstrClientID + " ORDER BY TRIALNAME");
                if (dtblTrials.Rows.Count > 0)
                {
                    for (int i = 0; i < dtblTrials.Rows.Count; i++)
                    {
                        pstrTrialName = Convert.ToString(dtblTrials.Rows[i]["TRIALNAME"]);
                        objDBHelperTrial = new DBHelper(pstrTrialName);
                        ldconUpdateRole = objDBHelperTrial.GetConnObject();
                        strQuery = string.Empty;
                        strQuery = "SELECT COUNT(*) FROM CTROLE WHERE ROLEID=" + pstrRoleID + "";
                        lintCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery));
                        if (lintCount > 0)
                        {
                            strQuery = string.Empty;
                            strQuery = strQuery + "UPDATE CTROLE SET ROLETIMESTAMP=" + pstrRoleTimeStamp + ",ROLENAME='" + pstrRoleName + "',LASTUPDATEDLOGINID='" + pstrLastUpdatedLoginId + "' WHERE ROLEID=" + pstrRoleID + "";
                            lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery);
                        }
                        else
                        {
                            strQuery = string.Empty;
                            strQuery = strQuery + "INSERT INTO CTROLE(ROLEID,ROLETIMESTAMP,ROLENAME,LASTUPDATEDLOGINID) VALUES(" + pstrRoleID + "," + pstrRoleTimeStamp + ",'" + pstrRoleName + "','" + pstrLastUpdatedLoginId + "')";
                            lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery);
                        }

                        ldconUpdateRole.Close();
                    }
                }
            }
            catch (Exception ExUpdateTrialsRole)
            {
                AccLogHandler.LogException(pstrTrialName, ExUpdateTrialsRole);
            }
            finally
            {
            }
            return true;
        }

        
      
        /*
     --------------------------------------------------------------------------------------------------------------------------------
     Function Name : DeleteTrialsRole
     Description : To update or insert the role in trials
     Author :  PRAKASH NATARAJAN
     Arguments : pstrTrialName, pstrLoginId, pintRoleId, intGroupId
     Returns : DataTable
     --------------------------------------------------------------------------------------------------------------------------------
     */
        public bool DeleteTrialsRole(string pstrRoleID, string pstrClientID)
        {
            string pstrTrialName = string.Empty;
            DBHelper objDBHelper = null;
            DBHelper objDBHelperTrial = null;
            IDbConnection ldconUpdateRole = null;
            string strQuery = string.Empty;
            int lintResult = 0;
            try
            {
                objDBHelper = new DBHelper();
                DataTable dtblTrials = objDBHelper.FillDataTable("SELECT TRIALID,TRIALNAME FROM CTTRIALS  WHERE CLIENTID=" + pstrClientID + " ORDER BY TRIALNAME");
                if (dtblTrials.Rows.Count > 0)
                {
                    for (int i = 0; i < dtblTrials.Rows.Count; i++)
                    {
                        pstrTrialName = Convert.ToString(dtblTrials.Rows[i]["TRIALNAME"]);
                        objDBHelperTrial = new DBHelper(pstrTrialName);
                        ldconUpdateRole = objDBHelperTrial.GetConnObject();
                        lintResult = objDBHelperTrial.ExecuteNonQuery("UPDATE CTROLE SET ISDELETED = 1 WHERE ROLEID = " + pstrRoleID + " AND ISDELETED = 0");
                        ldconUpdateRole.Close();
                    }
                }
            }
            catch (Exception ExUpdateTrialsRole)
            {
                AccLogHandler.LogException(pstrTrialName, ExUpdateTrialsRole);
            }
            finally
            {
            }
            return true;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetRoleResource
        Description : To List all the Roles resources for the particular client Id
        Author : Bhavya D
        Arguments : pstrTrialName
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetRoleResource(string pstrClientID)
        {
            DataTable dtblRoleResource = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper();
                dtblRoleResource = objDBHelper.FillDataTable("SELECT GROUPID,GROUPNAME,SUBGROUPID,SUBGROUPNAME,PRIVILEGEID,DISPLAYORDER,DESCRIPTION,CONTROLTYPE FROM CTRESOURCE WHERE DELETED = 'N' AND CLIENTID='" + pstrClientID + "'");
            }
            catch (Exception ExGetAllRoles)
            {
                AccLogHandler.LogException(pstrClientID, ExGetAllRoles);
            }
            finally
            {
            }
            return dtblRoleResource;
        }

    }
}
