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
        StringBuilder strQuery = new StringBuilder();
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
                strSelectQuery = "Select Count(ROLEID) as Count FROM CTRole WHERE IsDeleted = 0 AND CLIENTID='" + pstrClientID + "'";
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
            string lstrClientID = string.Empty;
            try
            {
                Login objLogin = new Login();
                lstrClientID = objLogin.GetClientIDByTrialName(pstrTrialName);
                dtblPrivilege = GetGlobalPrivilege(pintRoleId, lstrClientID, pstrPrivilegeIds);
            }
            catch (Exception ExGetPrivilege)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrivilege);
            }
            return dtblPrivilege;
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
        public static string GetGlobalPrivilege(int pintRoleId, string pstrClientID, int pintPrivilegeId)
        {
            string lstrSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            string lstrPermission = "0";
            try
            {
                objDBHelper = new DBHelper();
                lstrSelectQuery = "SELECT PERMISSION FROM CTROLERESOURCE WHERE ROLEID = '" + pintRoleId.ToString() + "' AND CLIENTID=" + pstrClientID + " AND PRIVILEGEID = " + pintPrivilegeId.ToString();
                lstrPermission = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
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

        public static DataTable GetGlobalPrivilege(int pintRoleId, string pstrClientID, string pstrPrivilegeIds)
        {

            DataTable dtblPrivilege = new DataTable();
            DataTable dtblPrivilegeinOrder = new DataTable();
            dtblPrivilegeinOrder.Columns.Add("PRIVILEGEID");
            dtblPrivilegeinOrder.Columns.Add("PERMISSION");
            string lstrSelectQuery = string.Empty;
            string[] lstrIds = pstrPrivilegeIds.Split(',');
            int lintLoop = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                lstrSelectQuery = "SELECT PRIVILEGEID, PERMISSION FROM CTROLERESOURCE WHERE ROLEID = '" + pintRoleId.ToString() + "' AND CLIENTID ='" + pstrClientID + "' AND PRIVILEGEID IN (" + pstrPrivilegeIds + ") order by PRIVILEGEID";
                dtblPrivilege = objDBHelper.FillDataTable(lstrSelectQuery);

                if (dtblPrivilege != null && dtblPrivilege.Rows.Count > 0)
                {
                    for (lintLoop = 0; lintLoop < lstrIds.Length; lintLoop++)
                    {
                        DataRow drPriv = dtblPrivilegeinOrder.NewRow();
                        DataRow[] filteredRows = dtblPrivilege.Select("PRIVILEGEID = " + lstrIds[lintLoop].ToString());

                        if (filteredRows.Length > 0)
                        {
                            drPriv["PRIVILEGEID"] = filteredRows[0]["PRIVILEGEID"].ToString();
                            drPriv["PERMISSION"] = filteredRows[0]["PERMISSION"].ToString();
                        }
                        else
                        {
                            drPriv["PRIVILEGEID"] = lstrIds[lintLoop].ToString();
                            drPriv["PERMISSION"] = "0";
                        }
                        dtblPrivilegeinOrder.Rows.Add(drPriv);

                    }
                }
                dtblPrivilegeinOrder.AcceptChanges();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrClientID, ex);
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
                        if (!VerifyRoleName(strRoleName.Trim(), strClientID, objDBHelper, intRoleID, strLanguage, ref strMessage))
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

        /*
     --------------------------------------------------------------------------------------------------------------------------------
    Function Name : VerifyRoleName
    Description : To verify the rolename
    Author : PRAKASH NATARAJAN
    Arguments : pstrRoleName,pstrClientID, pobjDBHelper,intRoleId,strLanguage,ref strMessage
    Returns : bool
     --------------------------------------------------------------------------------------------------------------------------------
     */
        private bool VerifyRoleName(string pstrRoleName, string pstrClientID, DBHelper pobjDBHelper, int intRoleId, string strLanguage, ref string strMessage)
        {
            int lintCount = 0;
            StringBuilder lstrQuery = new StringBuilder();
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
        private void LogNonCRFMessage(string pstrComponentName, string pstrMessageType, string pstrEventType, string pstrIdentityID, string[] pstrarrContent, string strLogMessage, string strClientID, string strLoginID, string strLanguage, ref string strMessage)
        {
            EventNotifier objEventNotifier = null;
            Common objCommon = null;
            string strUTCDateTime = string.Empty;
            GlobalizationManager objGlobalization = null;
            objGlobalization = new GlobalizationManager();
            string strResourceDesc = string.Empty;
            string lstrTrialName = "CTADMIN";
            pstrComponentName = "CTMS_" + strClientID;
            pstrIdentityID = Common.CheckDeviceType();
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objEventNotifier = new EventNotifier();
                objCommon = new Common();
                strMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_AUDIT_USERDETAILS", ref strResourceDesc);
                if (strLogMessage == string.Empty)
                    strLogMessage = objCommon.ReplaceLocalizedText(lstrTrialName, Convert.ToString(strMessage), pstrarrContent);
                objEventNotifier.LogNonCRFMessage(lstrTrialName, pstrComponentName, pstrMessageType, strLoginID, strUTCDateTime, pstrEventType, pstrIdentityID, strLogMessage, QueueName.AuditLogQueue);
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
            string lstrClientID = string.Empty;
            try
            {
                Login objLogin = new Login();
                lstrClientID = objLogin.GetClientIDByTrialName(pstrTrialName);
                DBHelper objDBHelper = new DBHelper();
                strSelectQuery = "SELECT CTRESOURCE.SUBGROUPID, CTROLERESOURCE.PRIVILEGEID, CTROLERESOURCE.PERMISSION FROM CTROLERESOURCE ";
                strSelectQuery = strSelectQuery + " INNER JOIN CTRESOURCE ON CTROLERESOURCE.PRIVILEGEID = CTRESOURCE.PRIVILEGEID ";
                strSelectQuery = strSelectQuery + " WHERE ROLEID = " + pintRoleId.ToString() + " AND CLIENTID=" + lstrClientID + " AND GROUPID = " + pintGroupId.ToString();
                strSelectQuery = strSelectQuery + " AND CTRESOURCE.DELETED = 'N'";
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
                strSelectQuery = strSelectQuery + " AND CTRESOURCE.DELETED = 'N' ";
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
                objGlobalization = new GlobalizationManager();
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
        public DataTable GetSubGroupPrivilege(string pstrTrialName, string pstrClientID, int pintRoleId, int pintSubGroupId)
        {
            DataTable dtblPrivilege = new DataTable();
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                strSelectQuery = "SELECT CTROLERESOURCE.PRIVILEGEID, CTROLERESOURCE.PERMISSION FROM CTROLERESOURCE ";
                strSelectQuery = strSelectQuery + " INNER JOIN CTRESOURCE ON CTROLERESOURCE.PRIVILEGEID = CTRESOURCE.PRIVILEGEID ";
                strSelectQuery = strSelectQuery + " WHERE ROLEID = " + pintRoleId.ToString() + " AND  CLIENTID=" + pstrClientID + "  AND SUBGROUPID = " + pintSubGroupId.ToString();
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
       Arguments : pstrRoleID, pstrRoleTimeStamp, pstrRoleName, pstrLastUpdatedLoginId, pstrClientID
       Returns : DataTable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public bool UpdateTrialsRole(string pstrRoleID, string pstrRoleTimeStamp, string pstrRoleName, string pstrLastUpdatedLoginId, string pstrClientID)
        {
            string lstrTrialName = string.Empty;
            DBHelper objDBHelper = null;
            DBHelper objDBHelperTrial = null;
            IDbConnection ldconUpdateRole = null;
            string strQuery = string.Empty;
            int lintCount = 0;
            int lintResult = 0;
            try
            {
                objDBHelper = new DBHelper();
                DataTable dtblTrials = objDBHelper.FillDataTable("SELECT TRIALID,TRIALNAME FROM CTTRIALS WHERE STATUS='P' AND CLIENTID=" + pstrClientID + " ORDER BY TRIALNAME");
                if (dtblTrials.Rows.Count > 0)
                {
                    for (int i = 0; i < dtblTrials.Rows.Count; i++)
                    {
                        lstrTrialName = Convert.ToString(dtblTrials.Rows[i]["TRIALNAME"]);
                        objDBHelperTrial = new DBHelper(lstrTrialName);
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
                            strQuery = strQuery + "INSERT INTO CTROLE(ROLEID,ROLETIMESTAMP,ROLENAME,ISDELETED,LASTUPDATEDLOGINID) VALUES(" + pstrRoleID + "," + pstrRoleTimeStamp + ",'" + pstrRoleName + "',0,'" + pstrLastUpdatedLoginId + "')";
                            lintResult = objDBHelperTrial.ExecuteNonQuery(strQuery);
                        }

                        ldconUpdateRole.Close();
                    }
                }
            }
            catch (Exception ExUpdateTrialsRole)
            {
                AccLogHandler.LogException(lstrTrialName, ExUpdateTrialsRole);
            }
            return true;
        }



        /*
     --------------------------------------------------------------------------------------------------------------------------------
     Function Name : DeleteTrialsRole
     Description : To update or insert the role in trials
     Author :  PRAKASH NATARAJAN
     Arguments : pstrRoleID, pstrClientID
     Returns : DataTable
     --------------------------------------------------------------------------------------------------------------------------------
     */
        public bool DeleteTrialsRole(string pstrRoleID, string pstrClientID)
        {
            string lstrTrialName = string.Empty;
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
                        lstrTrialName = Convert.ToString(dtblTrials.Rows[i]["TRIALNAME"]);
                        objDBHelperTrial = new DBHelper(lstrTrialName);
                        ldconUpdateRole = objDBHelperTrial.GetConnObject();
                        lintResult = objDBHelperTrial.ExecuteNonQuery("UPDATE CTROLE SET ISDELETED = 1 WHERE ROLEID = " + pstrRoleID + " AND ISDELETED = 0");
                        ldconUpdateRole.Close();
                    }
                }
            }
            catch (Exception ExUpdateTrialsRole)
            {
                AccLogHandler.LogException(lstrTrialName, ExUpdateTrialsRole);
            }
            return true;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetRoleResource
        Description : To List all the Roles resources for the particular client Id
        Author : Bhavya D
        Arguments : pstrClientID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetRoleResource(string pstrClientID)
        {
            DataTable dtblRoleResource = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper();
                dtblRoleResource = objDBHelper.FillDataTable("SELECT GROUPID,GROUPNAME,SUBGROUPID,SUBGROUPNAME,PRIVILEGEID,DISPLAYORDER,DESCRIPTION,CONTROLTYPE FROM CTRESOURCE WHERE DELETED = 'N'");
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

        #region GetAllTrialRoles
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetAllTrialRoles
       Description : To get all the trial roles
       Author :  PRAKASH NATARAJAN
       Arguments : pstrTrialName, pstrAdditionalWhereCondition,  pstrSortExpression,  pintStartNum,  pintEndNum, int intTotalRecords
       Returns : DataTable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DataTable GetAllTrialRoles(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable ldtblRole = new DataTable();
            try
            {
                strQuery = null;
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Append("SELECT ROLEID, ROLENAME, Rank from (Select distinct ROLEID, ROLENAME, row_number() over(Order BY " + pstrSortExpression + ") as Rank");
                strQuery.Append(" FROM CTRole Where  IsDeleted = 0 ");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" " + pstrAdditionalWhereCondition);
                strQuery.Append(") A ");
                strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By Rank ASC ");
                ldtblRole = objDBHelper.FillDataTable(strQuery.ToString());
                strQuery = null;
                strQuery.Append("Select Count(ROLEID) as Count FROM CTRole WHERE IsDeleted = 0 ");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(pstrAdditionalWhereCondition);
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }

            return ldtblRole;
        }
        #endregion GetAllTrialRoles


        #region InsertFormAccess
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : InsertFormAccess
        Description : This Method is used to Insert FormAccess Permission for all the roles 
        Author : Prakash Natarajan
        Arguments : pstrTrialName,pstrLoginID
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void InsertFormAccess(string pstrTrialName, string pstrLoginID)
        {
            DataTable ldtblRole = new DataTable();
            DataTable ldtblSections = new DataTable();
            SectionManagement objSection = new SectionManagement();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            string lstrUserSubTimeStamp = string.Empty;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            int lintStartNum = 0;
            int lintEndNum = 100;
            int lintTotalRecords = 0;
            int lintResult = 0;
            int lintSecResult = 0;
            try
            {
                strQuery.Clear();
                strQuery.Append("SELECT COUNT(*) FROM ALLSECTIONLIST");
                lintSecResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (lintSecResult > 0)
                {
                    strQuery.Clear();
                    strQuery.Append("SELECT COUNT(*) FROM FORMACCESS");
                    lintResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));

                    if (lintResult == 0)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                            lstrUserSubTimeStamp = " to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'), ";
                        else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                            lstrUserSubTimeStamp = " convert(datetime,'" + lstrUTCDateTime + "')";
                        ldtblRole = GetAllRoles(pstrTrialName, String.Empty);
                        DataView dv = ldtblRole.DefaultView;
                        dv.Sort = "ROLEID ASC";
                        DataTable ldtblRoles = dv.ToTable();
                        ldtblSections = objSection.GetSectionList(pstrTrialName, String.Empty, "SECTIONID ASC", lintStartNum, lintEndNum, ref lintTotalRecords);
                        if (ldtblRoles.Rows.Count > 0 && ldtblSections.Rows.Count > 0)
                        {
                            for (int i = 0; i < ldtblRoles.Rows.Count; i++)
                            {
                                for (int j = 0; j < ldtblSections.Rows.Count; j++)
                                {
                                    strQuery.Clear();
                                    strQuery.Append("INSERT INTO FORMACCESS (ROLEID,VERSIONID,SECTIONID,ACCESSTYPE,LOGINID,TRIALUSERTIMESTAMP) VALUES(" + Convert.ToString(ldtblRoles.Rows[i]["ROLEID"]) + "," + Convert.ToString(ldtblSections.Rows[j]["VERSIONID"]) + ",");
                                    strQuery.Append(Convert.ToString(ldtblSections.Rows[j]["SECTIONID"]) + ",1,'" + pstrLoginID + "'," + lstrUserSubTimeStamp + ")");
                                    objDBHelper.ExecuteNonQuery(strQuery.ToString());
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
        }
        #endregion InsertFormAccess

        #region GetRolesWithFormAccess
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetRolesWithFormAccess
        Description : To List the roles specific to a page
        Author : Prakash Natarajan
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetRolesWithFormAccess(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable ldtblRole = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Clear();
                strQuery.Append("SELECT ROLEID,ROLENAME,SECTIONNAME,SECTIONID,RANK,TOTALROWCOUNT FROM(SELECT ROLEID, ROLENAME, ");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append(" (SELECT LISTAGG(B.SECTIONNAME, ',') WITHIN GROUP (ORDER BY B.SECTIONID) ");
                    strQuery.Append(" FROM ALLSECTIONLIST B WHERE B.SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS WHERE ROLEID IN (C.ROLEID))) AS SECTIONNAME, ");
                    strQuery.Append(" (SELECT LISTAGG(B.SECTIONID, ',') WITHIN GROUP (ORDER BY B.SECTIONID) ");
                    strQuery.Append(" FROM ALLSECTIONLIST B WHERE B.SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS WHERE ROLEID IN (C.ROLEID))) AS SECTIONID, ");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("SUBSTRING((SELECT ',' + B.SECTIONNAME FROM ALLSECTIONLIST B WHERE SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS WHERE ROLEID IN (C.ROLEID)) FOR XML PATH('')),2,10000) AS SECTIONNAME,  ");
                    strQuery.Append("SUBSTRING( (SELECT ',' + CAST(B.SECTIONID AS NVARCHAR)FROM  ALLSECTIONLIST B  WHERE  SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS WHERE ROLEID IN (C.ROLEID)) FOR XML PATH('')),2,10000) AS SECTIONID, ");
                }
                strQuery.Append("ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + ") AS RANK, ");
                strQuery.Append("COUNT(ROLEID) OVER( ORDER BY ROLEID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING ) TOTALROWCOUNT ");
                strQuery.Append("FROM CTROLE C WHERE ISDELETED = 0 ");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(pstrAdditionalWhereCondition);
                strQuery.Append(") A");
                strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" ORDER BY RANK ASC ");
                ldtblRole = objDBHelper.FillDataTable(Convert.ToString(strQuery));
                if (ldtblRole != null && ldtblRole.Rows.Count > 0)
                {
                    intTotalRecords = Convert.ToInt32(ldtblRole.Rows[0]["TOTALROWCOUNT"]);
                    ldtblRole.Columns.Remove("TOTALROWCOUNT");
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }

            return ldtblRole;
        }
        #endregion GetRolesWithFormAccess

        #region UpdateFormAccess
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateFormAccess
        Description : This Method is used to Update the FormAccess Permission for specific role
        Author : Prakash Natarajan
        Arguments : pstrTrialName,pstrSections,pintRoleID,pstrAccessType,pstrLoginID,strError
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateFormAccess(string pstrTrialName, string pstrSections, int pintRoleID, string pstrAccessType, string pstrLoginID, ref string strError)
        {
            int lintResult = 0;
            bool lblnResult = false;
            DBHelper objDBHelper = null;
            string lstrUserSubTimeStamp = string.Empty;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string[] lstrarrSectionID = pstrSections.Split(',');
            string lstrQuery = string.Empty;
            string lstrVersionID = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    lstrUserSubTimeStamp = " to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ";
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    lstrUserSubTimeStamp = " convert(datetime,'" + lstrUTCDateTime + "')";
                lstrVersionID = Convert.ToString(objDBHelper.ExecuteScalar("SELECT VERSIONID FROM DEPLOYEDFORMDTLS"));

                for (int i = 0; i < lstrarrSectionID.Length; i++)
                {
                    lstrQuery = "SELECT COUNT(*) FROM FORMACCESS WHERE ROLEID=" + pintRoleID + " AND SECTIONID=" + lstrarrSectionID[i];
                    lintResult = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                    if (pstrAccessType == "0")
                    {
                        strQuery.Clear();
                        strQuery.Append("INSERT INTO FORMACCESS (ROLEID,VERSIONID,SECTIONID,ACCESSTYPE,LOGINID,TRIALUSERTIMESTAMP) VALUES(" + pintRoleID + "," + lstrVersionID + ",");
                        strQuery.Append(lstrarrSectionID[i] + "," + pstrAccessType + ",'" + pstrLoginID + "'," + lstrUserSubTimeStamp + ")");
                        lintResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                        if (lintResult > 0)
                            lblnResult = true;
                    }
                    else if (pstrAccessType == "1")
                    {
                        strQuery.Clear();
                        strQuery.Append("DELETE FROM FORMACCESS WHERE SECTIONID =" + lstrarrSectionID[i] + " AND ROLEID= " + pintRoleID + "");
                        lintResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                        if (lintResult > 0)
                            lblnResult = true;
                    }
                }
            }
            catch (Exception ex)
            {
                strError = ex.Message;
                lblnResult = false;
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return lblnResult;
        }
        #endregion UpdateFormAccess
 /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : IsRoleHaveFormAccess
        Description : This Method is check whether the role have the FormAccess enabled
        Author : PY 
        Arguments : pstrTrialName,pintRoleID
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool IsRoleHaveFormAccess(string pstrTrialName, string pstrRoleID)
        {
            DBHelper objDBHelper = null;
            string lstrQuery = string.Empty;
            int lintResult = 0;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                lstrQuery = "SELECT COUNT(ROLEID) FROM FORMACCESS WHERE ROLEID=" + pstrRoleID;
                lintResult = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                if (lintResult > 0)
                    return true;
                else
                    return false;
            }

            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
                return false;
            }
        }
    }
}
